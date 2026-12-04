param([string]$Base='http://127.0.0.1:5080')
$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
$headers=@{Origin=$Base;'X-Mint-Request'='1';'X-Mint-Source'='sqlserver'}
$evidence=[System.Collections.Generic.List[object]]::new()
function Call($method,$path,$body=$null){
    $options=@{Uri=$Base+$path;Method=$method;WebSession=$session;UseBasicParsing=$true;Headers=$headers;TimeoutSec=120}
    if($null -ne $body){$options.Body=[Text.Encoding]::UTF8.GetBytes(($body|ConvertTo-Json -Depth 20 -Compress));$options.ContentType='application/json;charset=utf-8'}
    try{$r=Invoke-WebRequest @options;return @{code=[int]$r.StatusCode;data=($r.Content|ConvertFrom-Json)}}catch{
        if(-not $_.Exception.Response){throw}
        $code=[int]$_.Exception.Response.StatusCode;$reader=[IO.StreamReader]::new($_.Exception.Response.GetResponseStream());try{$content=$reader.ReadToEnd()}finally{$reader.Dispose()}
        try{$data=$content|ConvertFrom-Json}catch{$data=@{error='Resposta HTTP sem JSON'}}
        return @{code=$code;data=$data}
    }
}
function Record($operation,$r){$safe=[ordered]@{operation=$operation;http=$r.code};if($r.data.error){$safe.error=$r.data.error};if($r.data.serial){$safe.serial=$r.data.serial};if($r.data.target){$safe.target=$r.data.target};if($null -ne $r.data.total){$safe.records=$r.data.total};$evidence.Add($safe);Write-Output ($safe|ConvertTo-Json -Compress)}
$cn=$null
try{
    [xml]$cfg=Get-Content (Join-Path $workspace 'app.config');$entry=@($cfg.configuration.connectionStrings.add)|Where-Object {$_.name -eq 'Project_Mint.Properties.Settings.MINTConnectionString'}
    $builder=[System.Data.SqlClient.SqlConnectionStringBuilder]::new($entry.connectionString);$builder['Connect Timeout']=5
    $cn=[System.Data.SqlClient.SqlConnection]::new($builder.ConnectionString);$cn.Open();$cmd=$cn.CreateCommand()
    $cmd.CommandText="SELECT TOP(1) u.Login,u.Password FROM dbo.USERS u JOIN dbo.USER_RIGHT r ON r.GroupesID=u.GroupesID WHERE RTRIM(u.Status)='ACTIVATED' AND r.ConfigSite=1 AND r.ModLoadData=1 AND (SELECT COUNT(*) FROM dbo.USERS v WHERE v.Login=u.Login)=1"
    $reader=$cmd.ExecuteReader();if(-not $reader.Read()){throw 'Nenhuma conta ativa autorizada disponivel para validar o modulo.'}
    $credentials=@{username=[string]$reader[0];password=[string]$reader[1]};$reader.Close();$login=Call POST '/api/session/login' $credentials;$credentials=$null
    if($login.code -ne 200){throw 'Falha ao autenticar conta existente; nenhuma credencial foi alterada.'}
    $settings=Call GET '/api/module/settings';if($settings.code -ne 200){throw 'Configuracao de conexao indisponivel.'}
    $probe=Call POST '/api/module/read' @{action='probe'};Record 'probe-saved-connection' $probe
    if($probe.code -ne 200){
        $ports=@(Get-CimInstance Win32_SerialPort|Where-Object {$_.PNPDeviceID -like 'USB*'})
        if($ports.Count -eq 1){
            $usb=Call POST '/api/configuration/hardware/serial/probe' @{port=$ports[0].DeviceID;baudRate=115200};Record 'probe-usb-detected' $usb
            if($usb.code -eq 200){
                $saved=Call POST '/api/module/settings' @{transport='USB';port=$ports[0].DeviceID;baudRate=115200;ip=$settings.data.ip}
                Record 'save-confirmed-usb-connection' $saved;$settings=$saved
                $probe=Call POST '/api/module/read' @{action='probe'};Record 'probe-shared-usb' $probe
            }
        }
    }
    if($probe.code -eq 200){
        $routes=Call POST '/api/module/read' @{action='routes'};Record 'read-routes' $routes
        if($settings.data.transport -eq 'Wi-Fi'){Record 'read-actual-serial' (Call POST '/api/module/read' @{action='serial'})}
        else{Write-Output 'USB: serie RPC nao disponivel no protocolo atual; nenhuma serie ficticia usada.'}
        Record 'read-registers-without-commit' (Call POST '/api/module/read' @{action='download'})
    }
}finally{
    if($cn){$cn.Dispose()}
    try{Call POST '/api/session/logout' @{}|Out-Null}catch{}
    $dir=Join-Path $workspace 'web/App_Data/Validation';[IO.Directory]::CreateDirectory($dir)|Out-Null
    $file=Join-Path $dir ('module-readonly-'+[DateTime]::Now.ToString('yyyyMMdd-HHmmss')+'.json')
    [IO.File]::WriteAllText($file,($evidence|ConvertTo-Json -Depth 8),[Text.UTF8Encoding]::new($false));Write-Output ('Evidencia sem credenciais/valores de registros: '+$file)
}
