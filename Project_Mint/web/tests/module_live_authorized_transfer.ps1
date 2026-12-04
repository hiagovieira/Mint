param([switch]$Authorized)
if(-not $Authorized){throw 'Execucao fisica exige autorizacao explicita do operador e -Authorized.'}
$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$base='http://127.0.0.1:5080';$session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
$headers=@{Origin=$base;'X-Mint-Request'='1';'X-Mint-Source'='sqlserver'}
$events=[System.Collections.Generic.List[object]]::new();$cn=$null;$sent=$false
function Call($method,$path,$body=$null){
    $options=@{Uri=$base+$path;Method=$method;WebSession=$session;UseBasicParsing=$true;Headers=$headers;TimeoutSec=300}
    if($null -ne $body){$options.Body=[Text.Encoding]::UTF8.GetBytes(($body|ConvertTo-Json -Depth 20 -Compress));$options.ContentType='application/json;charset=utf-8'}
    try{$r=Invoke-WebRequest @options;return @{code=[int]$r.StatusCode;data=($r.Content|ConvertFrom-Json)}}catch{
        if(-not $_.Exception.Response){throw 'Falha de transporte. Nao repetir automaticamente: confira equipamento e auditoria.'}
        $reader=[IO.StreamReader]::new($_.Exception.Response.GetResponseStream());try{$content=$reader.ReadToEnd()}finally{$reader.Dispose()}
        try{$data=$content|ConvertFrom-Json}catch{$data=@{error='Erro HTTP sem JSON'}}
        return @{code=[int]$_.Exception.Response.StatusCode;data=$data}
    }
}
function RequireOk($result,$operation){
    $event=[ordered]@{operation=$operation;http=$result.code};if($result.data.error){$event.error=$result.data.error};$events.Add($event);Write-Output ($event|ConvertTo-Json -Compress)
    if($result.code -ne 200){throw ($operation+': '+$result.data.error)}
}
try{
    [xml]$cfg=Get-Content (Join-Path $workspace 'app.config');$entry=@($cfg.configuration.connectionStrings.add)|Where-Object {$_.name -eq 'Project_Mint.Properties.Settings.MINTConnectionString'}
    $cn=[Data.SqlClient.SqlConnection]::new($entry.connectionString);$cn.Open();$cmd=$cn.CreateCommand();$cmd.CommandText="SELECT TOP(1) u.Login,u.Password FROM dbo.USERS u JOIN dbo.USER_RIGHT r ON r.GroupesID=u.GroupesID WHERE RTRIM(u.Status)='ACTIVATED' AND r.ConfigSite=1 AND r.ModTranfert=1 AND (SELECT COUNT(*) FROM dbo.USERS v WHERE v.Login=u.Login)=1"
    $reader=$cmd.ExecuteReader();if(-not $reader.Read()){throw 'Conta autorizada nao disponivel.'};$credentials=@{username=[string]$reader[0];password=[string]$reader[1]};$reader.Close()
    RequireOk (Call POST '/api/session/login' $credentials) 'login-existing-authorized-account';$credentials=$null
    $settings=Call GET '/api/module/settings';RequireOk $settings 'read-saved-connection'
    if($settings.data.transport -ne 'USB' -or $settings.data.port -ne 'COM6' -or $settings.data.baudRate -ne 115200){throw 'Destino diferente da USB COM6 autorizada. Operacao interrompida.'}
    RequireOk (Call POST '/api/module/read' @{action='probe'}) 'probe-authorized-target'
    $snapshot=Call GET '/api/configuration';RequireOk $snapshot 'configuration-before-deduplication'
    $main=@($snapshot.data.tables.MODULE|Where-Object {$_.IdModule -eq 1 -and $_.NumSerie -eq '2606282' -and $_.Statut -eq 'ACTIVATED'})
    if($main.Count -ne 1){throw 'Cadastro SLI ID 1 nao corresponde ao modulo autorizado.'}
    foreach($id in @(1003,1004)){
        $snapshot=Call GET '/api/configuration';RequireOk $snapshot ('reload-before-module-'+$id)
        $record=@($snapshot.data.tables.MODULE|Where-Object {$_.IdModule -eq $id})
        if($record.Count -ne 1 -or $record[0].NumSerie -ne '2606282'){throw 'Cadastro duplicado mudou; nenhuma nova alteracao sera feita.'}
        if($record[0].Statut -eq 'ACTIVATED'){
            $headers['If-Match']=$snapshot.data.version
            RequireOk (Call POST '/api/configuration/action' @{tab='tabPage6';action='delete';id=$id;confirmed=$true}) ('deactivate-duplicate-module-'+$id)
            $headers.Remove('If-Match')|Out-Null
        }
    }
    $choices=Call GET '/api/module/choices';RequireOk $choices 'choices-after-deduplication'
    if(@($choices.data.modules|Where-Object {$_.serial -eq '2606282'}).Count -ne 1){throw 'A serie ainda nao e unica.'}
    if(-not @($choices.data.planning|Where-Object {$_.id -eq 1 -and $_.name -eq 'TESTE'}).Count){throw 'Planejamento TESTE mudou.'}
    if(-not @($choices.data.lubricators|Where-Object {$_.id -eq 1 -and $_.name -eq 'Hiago Henrique'}).Count){throw 'Lubrificador autorizado mudou.'}
    $points=@(5,6,7,8)
    $preview=Call POST '/api/module/transfer/preview' @{pointIds=$points;planningId=1;lubricatorId=1;serial='2606282';serialConfirmation='ASSOCIAR CARGA AO MODULO 2606282'};RequireOk $preview 'review-authorized-load'
    if($preview.data.summary.points -ne 4 -or $preview.data.target -ne 'USB COM6'){throw 'Previa diferente da carga autorizada.'}
    $events.Add(@{operation='physical-transfer-starting';pointIds=$points;planning='TESTE';lubricator='Hiago Henrique';target='USB COM6';associatedSerial='2606282'})
    Write-Output 'TRANSFERINDO UMA UNICA VEZ: substituicao das rotas atuais pelos quatro pontos autorizados.'
    $sent=$true
    $result=Call POST '/api/module/transfer' @{pointIds=$points;version=$preview.data.version;confirmation=$preview.data.confirmation}
    RequireOk $result 'physical-transfer-result'
    $events.Add(@{operation='physical-transfer-confirmation';confirmed=$result.data.confirmed;routes=$result.data.routes;serialSource=$result.data.serialSource;associatedSerial=$result.data.associatedSerial;metadataWarning=$result.data.metadataWarning})
    Write-Output (@{confirmed=$result.data.confirmed;routes=$result.data.routes;associatedSerial=$result.data.associatedSerial;metadataWarning=$result.data.metadataWarning}|ConvertTo-Json -Compress)
    $routes=Call POST '/api/module/read' @{action='routes'};RequireOk $routes 'read-back-physical-routes'
    $routeNames=@($routes.data.data.result.Route);Write-Output ('Rotas conferidas: '+($routeNames -join '; '));$events.Add(@{operation='route-readback';routes=$routeNames})
    $cmd=$cn.CreateCommand();$cmd.CommandText="SELECT COUNT(*) FROM dbo.HISTORY_SEND_DATA WHERE NumSerieModule=2606282 AND IdPlanning=1 AND IdTagSend IN (5,6,7,8)";$count=[int]$cmd.ExecuteScalar();Write-Output ('Vinculos de envio gravados: '+$count);$events.Add(@{operation='sql-transfer-tracking';rows=$count})
}catch{
    $events.Add(@{operation='stopped';physicalTransferInvoked=$sent;error=$_.Exception.Message});Write-Output ('INTERROMPIDO: '+$_.Exception.Message);if($sent){Write-Output 'Nao repetir a carga automaticamente. Pode ter havido alteracao parcial no modulo.'};throw
}finally{
    if($cn){$cn.Dispose()};try{Call POST '/api/session/logout' @{}|Out-Null}catch{}
    $directory=Join-Path $workspace 'web/App_Data/Validation';[IO.Directory]::CreateDirectory($directory)|Out-Null
    $file=Join-Path $directory ('module-authorized-transfer-'+[DateTime]::Now.ToString('yyyyMMdd-HHmmss')+'.json')
    [IO.File]::WriteAllText($file,($events|ConvertTo-Json -Depth 10),[Text.UTF8Encoding]::new($false));Write-Output ('Evidencia sem credenciais: '+$file)
}
