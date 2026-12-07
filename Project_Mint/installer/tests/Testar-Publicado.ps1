param([Parameter(Mandatory=$true)][string]$Pacote)
$ErrorActionPreference='Stop';Add-Type -AssemblyName System.Security
$Pacote=[IO.Path]::GetFullPath($Pacote)
$root=Join-Path ([IO.Path]::GetTempPath()) ('sli-published-test-'+[Guid]::NewGuid().ToString('N'))
$runtime=Join-Path $root 'runtime';New-Item -ItemType Directory -Path $runtime|Out-Null
$listener=New-Object Net.Sockets.TcpListener([Net.IPAddress]::Loopback,0);$listener.Start();$port=$listener.LocalEndpoint.Port;$listener.Stop()
$url='http://127.0.0.1:'+$port
$config=@{RuntimeRoot=$runtime;ConnectionString='Server=lpc:.SLI_TEST_NOT_FOUND;Database=SLI_Test;Integrated Security=true;Encrypt=false;Connect Timeout=1';Url=$url;TreeWrites=$true;TrustedKeyFile=(Join-Path $root 'not-configured.pem')}
$file=Join-Path $root 'service.protected'
[IO.File]::WriteAllBytes($file,[Security.Cryptography.ProtectedData]::Protect([Text.Encoding]::UTF8.GetBytes(($config|ConvertTo-Json)),$null,[Security.Cryptography.DataProtectionScope]::LocalMachine))
$start=New-Object Diagnostics.ProcessStartInfo;$start.FileName=Join-Path $Pacote 'payload\Mint.Web.exe';$start.WorkingDirectory=$runtime;$start.UseShellExecute=$false;$start.CreateNoWindow=$true
$start.EnvironmentVariables['MINT_INSTALL_CONFIG']=$file
$server=[Diagnostics.Process]::Start($start)
try{
    $ready=$false
    for($i=0;$i -lt 60;$i++){Start-Sleep -Milliseconds 250;try{$session=Invoke-WebRequest -UseBasicParsing ($url+'/api/session') -TimeoutSec 2;if($session.StatusCode -eq 200){$ready=$true;break}}catch{}}
    if(-not $ready){throw 'Executavel publicado nao iniciou.'}
    $info=$session.Content|ConvertFrom-Json
    if($info.mode -ne 'sqlserver' -or $info.authenticated){throw 'Modo de autenticacao incorreto.'}
    $page=Invoke-WebRequest -UseBasicParsing ($url+'/') -TimeoutSec 3
    if($page.StatusCode -ne 200 -or $page.Content -notmatch 'login-form'){throw 'Arquivos estaticos nao carregaram do diretorio de binarios.'}
    if(-not (Test-Path -LiteralPath (Join-Path $runtime 'App_Data\RouteTracking\system.json'))){throw 'Identidade da instalacao nao foi gerada na pasta de dados.'}
    if(Test-Path -LiteralPath (Join-Path $Pacote 'payload\App_Data')){throw 'Dados foram escritos junto dos binarios.'}
    Write-Output "PASS executavel autocontido, configuracao DPAPI, raiz de dados separada, arquivos estaticos, identidade inicial e login sem licenca. Nenhum SQL acessado. $root"
}finally{if(-not $server.HasExited){$server.Kill();$server.WaitForExit()};$server.Dispose()}
