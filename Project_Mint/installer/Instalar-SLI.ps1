[CmdletBinding()]
param([ValidateSet('Local','Online')][string]$Modo,[string]$Servidor,[string]$Banco='SLI',[string]$Empresa,[string]$MidiaSql,[switch]$Plano)
$ErrorActionPreference='Stop';Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'tools\Database.ps1')
if(-not $Modo){$Modo=Read-Host 'Banco Local ou Online';if($Modo -notin @('Local','Online')){throw 'Escolha Local ou Online.'}}
Assert-SliName $Banco
$program=Join-Path $env:ProgramFiles 'VIJA\SLI'
$data=Join-Path $env:ProgramData 'VIJA\SLI'
$payload=Join-Path $PSScriptRoot 'payload'
if(-not $Servidor){if($Modo -eq 'Local'){$Servidor='lpc:'+ $env:COMPUTERNAME+'\SLI'}else{$Servidor=Read-Host 'Servidor SQL remoto (nome DNS do certificado, opcionalmente porta)'}}
Write-Host "Modo: $Modo | Banco: $Banco | Servidor: $Servidor"
Write-Host "Aplicacao: $program | Dados privados: $data | Acesso: http://127.0.0.1:5080"
if($Modo -eq 'Local'){Write-Host 'Criara um banco NOVO e um administrador. Bancos existentes nunca serao sobrescritos.'}else{Write-Host 'Somente validara o banco remoto existente; nao criara tabelas, usuarios SQL ou dados.'}
Write-Host 'Criara o servico Windows VijaSLI. Nao abrira portas no firewall.'
if($Plano){Write-Host 'PLANO: nenhuma alteracao realizada.';return}
if(-not [Environment]::Is64BitOperatingSystem){throw 'Requer Windows x64.'}
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
if(-not (New-Object Security.Principal.WindowsPrincipal($identity)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)){throw 'Execute como administrador.'}
if((Get-Service VijaSLI -ErrorAction SilentlyContinue)-or (Test-Path -LiteralPath $program)-or (Test-Path -LiteralPath $data)){throw 'Instalacao existente detectada. Este pacote e exclusivo para clientes novos; nao substitui nem migra dados.'}
if(-not (Test-Path -LiteralPath (Join-Path $payload 'Mint.Web.exe'))){throw 'Payload ausente. Execute Gerar-Pacote.ps1 no ambiente de desenvolvimento.'}
$package=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'package-manifest.json') -Raw|ConvertFrom-Json
foreach($entry in $package){
    $file=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot $entry.path))
    if(-not $file.StartsWith(([IO.Path]::GetFullPath($PSScriptRoot)+[IO.Path]::DirectorySeparatorChar),[StringComparison]::OrdinalIgnoreCase)){throw 'Caminho fora do pacote no manifesto.'}
    if(-not (Test-Path -LiteralPath $file -PathType Leaf)-or (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $entry.sha256){throw "Arquivo ausente ou alterado no pacote: $($entry.path)"}
}
$port=Get-NetTCPConnection -LocalPort 5080 -State Listen -ErrorAction SilentlyContinue
if($port){throw 'Porta 5080 ocupada. Nenhum servico foi interrompido.'}
$b=New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$b['Data Source']=$Servidor;$b['Initial Catalog']=$Banco;$b['Connect Timeout']=15;$b['Application Name']='VIJA SLI';$b['Persist Security Info']=$false
if($Modo -eq 'Local'){
    if($Servidor -cne ('lpc:'+$env:COMPUTERNAME+'\SLI')){throw 'Modo Local cria apenas a instancia dedicada SLI desta maquina.'}
    if(-not $Empresa){$Empresa=Read-Host 'Nome da planta do novo cliente'}
    $initial=Read-Host 'Defina a senha inicial do ADMIN (minimo 12 caracteres)' -AsSecureString
    $repeat=Read-Host 'Repita a senha inicial' -AsSecureString
    $password=[Net.NetworkCredential]::new('',$initial).Password
    if($password -cne [Net.NetworkCredential]::new('',$repeat).Password -or $password.Length -lt 12 -or $password.Length -gt 200){throw 'Senhas diferentes ou fora do limite de 12 a 200 caracteres.'}
    # All DB text columns use the existing legacy varchar schema. Do not silently corrupt a password.
    if($password.ToCharArray()|Where-Object {[int]$_ -lt 33 -or [int]$_ -gt 126}){throw 'Nesta versao legada use caracteres ASCII visiveis na senha inicial.'}
    $b['Integrated Security']=$true;$b['Encrypt']=$false
}else{
    if($Servidor.StartsWith('lpc:',[StringComparison]::OrdinalIgnoreCase)){throw 'Modo Online exige servidor remoto com TLS.'}
    $b['Integrated Security']=$false;$b['Encrypt']=$true;$b['TrustServerCertificate']=$false
    $b['User ID']=Read-Host 'Usuario SQL da aplicacao, previamente provisionado no servidor remoto'
    $secret=Read-Host 'Senha SQL (nao sera exibida nem gravada em texto)' -AsSecureString
    $b['Password']=[Net.NetworkCredential]::new('',$secret).Password
    Test-SliDatabase $b.ConnectionString (Join-Path $PSScriptRoot 'database')
}
if((Read-Host 'Digite SIM para executar a instalacao descrita acima') -cne 'SIM'){Write-Host 'Instalacao cancelada sem alteracoes.';return}
if($Modo -eq 'Local' -and -not (Get-Service 'MSSQL$SLI' -ErrorAction SilentlyContinue)){
    if(-not $MidiaSql -or -not (Test-Path -LiteralPath $MidiaSql -PathType Leaf)){throw 'Informe -MidiaSql com setup.exe da midia completa Microsoft SQL Server Express 2022/2025 extraida. O bootstrapper de download nao e aceito.'}
    $signature=Get-AuthenticodeSignature -LiteralPath $MidiaSql
    if($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft Corporation'){throw 'Midia SQL sem assinatura Microsoft valida.'}
    $terms=Join-Path (Split-Path -Parent $MidiaSql) 'License Terms'
    Write-Host "Revise os termos Microsoft da midia em $terms ou https://aka.ms/useterms"
    if((Read-Host 'Apos ler os termos, digite ACEITO para instalar o SQL Server Express') -cne 'ACEITO'){throw 'Licenca Microsoft nao aceita; instalacao cancelada.'}
    $argsSql=@('/Q','/ACTION=Install','/FEATURES=SQLEngine','/INSTANCENAME=SLI','/IACCEPTSQLSERVERLICENSETERMS','/SQLSVCSTARTUPTYPE=Automatic','/TCPENABLED=0','/NPENABLED=0',('/SQLSYSADMINACCOUNTS="'+$identity.Name+'"'))
    $setup=Start-Process -FilePath $MidiaSql -ArgumentList $argsSql -WindowStyle Hidden -Wait -PassThru
    if($setup.ExitCode -eq 3010){throw 'SQL instalado, mas requer reiniciar o Windows. Reinicie e execute novamente.'}
    if($setup.ExitCode -ne 0){throw "Instalacao SQL falhou (codigo $($setup.ExitCode)). Consulte o Summary.txt do Setup Microsoft."}
}
New-Item -ItemType Directory -Path $program,$data,(Join-Path $data 'Runtime\App_Data') -Force|Out-Null
function Set-SliAcl([string]$Path,[string[]]$Entries){
    & icacls.exe $Path /inheritance:r /grant:r @Entries|Out-Null
    if($LASTEXITCODE -ne 0){throw "Falha ao proteger $Path"}
}
# Language-independent SIDs for SYSTEM and Administrators.
Set-SliAcl $program @('*S-1-5-18:(OI)(CI)F','*S-1-5-32-544:(OI)(CI)F')
Set-SliAcl $data @('*S-1-5-18:(OI)(CI)F','*S-1-5-32-544:(OI)(CI)F')
Copy-Item -Path (Join-Path $payload '*') -Destination $program -Recurse
& sc.exe create VijaSLI binPath= ('"'+(Join-Path $program 'Mint.Web.exe')+'"') start= auto obj= 'NT SERVICE\VijaSLI' DisplayName= 'VIJA - Sistema de Lubrificacao Inteligente'|Out-Null
if($LASTEXITCODE -ne 0){throw 'Falha ao criar o servico. Nenhum banco foi criado ainda.'}
& sc.exe sidtype VijaSLI unrestricted|Out-Null
if($LASTEXITCODE -ne 0){throw 'Falha ao configurar identidade do servico.'}
Set-SliAcl $program @('*S-1-5-18:(OI)(CI)F','*S-1-5-32-544:(OI)(CI)F','NT SERVICE\VijaSLI:(OI)(CI)RX')
Set-SliAcl $data @('*S-1-5-18:(OI)(CI)F','*S-1-5-32-544:(OI)(CI)F','NT SERVICE\VijaSLI:(OI)(CI)RX')
$runtime=Join-Path $data 'Runtime'
Set-SliAcl $runtime @('*S-1-5-18:(OI)(CI)F','*S-1-5-32-544:(OI)(CI)F','NT SERVICE\VijaSLI:(OI)(CI)M')
if($Modo -eq 'Local'){
    New-SliDatabase $b.ConnectionString $Banco (Join-Path $PSScriptRoot 'database') $Empresa $password -ProvisionService
    $password=$null;$initial=$null;$repeat=$null
}
$config=@{RuntimeRoot=$runtime;ConnectionString=$b.ConnectionString;Url='http://127.0.0.1:5080';TreeWrites=$true;TrustedKeyFile=(Join-Path $data 'vija-public-key.pem')}
$public=Join-Path $PSScriptRoot 'vija-public-key.pem'
if(Test-Path -LiteralPath $public){Copy-Item -LiteralPath $public -Destination $config.TrustedKeyFile}
$configPath=Join-Path $data 'service.protected'
$bytes=[Text.Encoding]::UTF8.GetBytes(($config|ConvertTo-Json -Compress))
Add-Type -AssemblyName System.Security
[IO.File]::WriteAllBytes($configPath,[Security.Cryptography.ProtectedData]::Protect($bytes,$null,[Security.Cryptography.DataProtectionScope]::LocalMachine))
New-ItemProperty -LiteralPath 'HKLM:\SYSTEM\CurrentControlSet\Services\VijaSLI' -Name Environment -PropertyType MultiString -Value @("MINT_INSTALL_CONFIG=$configPath") -Force|Out-Null
if($Modo -eq 'Local'){
    $backup=Join-Path $data 'Backups';New-Item -ItemType Directory -Path $backup|Out-Null
    Set-SliAcl $backup @('*S-1-5-18:(OI)(CI)F','*S-1-5-32-544:(OI)(CI)F','NT SERVICE\MSSQL$SLI:(OI)(CI)M')
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Backup-SLI.ps1') -Destination (Join-Path $data 'Backup-SLI.ps1')
    $arguments='-NoProfile -NonInteractive -File "'+(Join-Path $data 'Backup-SLI.ps1')+'" -Config "'+$configPath+'" -Destino "'+$backup+'"'
    $action=New-ScheduledTaskAction -Execute 'powershell.exe' -Argument $arguments
    $trigger=New-ScheduledTaskTrigger -Daily -At '03:00'
    Register-ScheduledTask -TaskName 'VIJA-SLI-Backup' -Action $action -Trigger $trigger -User 'SYSTEM' -RunLevel Highest -Description 'Backup SQL diario SLI, sem limpeza automatica de arquivos.'|Out-Null
}
Start-Service VijaSLI
$ready=$false
for($i=0;$i -lt 40;$i++){Start-Sleep -Milliseconds 500;try{$r=Invoke-WebRequest -UseBasicParsing 'http://127.0.0.1:5080/api/session' -TimeoutSec 2;if($r.StatusCode -eq 200){$session=$r.Content|ConvertFrom-Json;if($session.mode -eq 'sqlserver'){$ready=$true;break}}}catch{}}
if(-not $ready){throw 'Servico nao confirmou inicializacao. Verifique o Visualizador de Eventos; nao reinstale apagando os dados.'}
$shell=New-Object -ComObject WScript.Shell;$shortcut=$shell.CreateShortcut((Join-Path ([Environment]::GetFolderPath('CommonDesktopDirectory')) 'SLI.lnk'));$shortcut.TargetPath='http://127.0.0.1:5080';$shortcut.Save()
Write-Host 'Instalacao concluida. Abra http://127.0.0.1:5080. Modo local: entre como ADMIN com a senha definida.'
Write-Host 'Nenhum modulo foi inserido. Configure a chave publica e importe as licencas para cadastrar as series autorizadas.'
