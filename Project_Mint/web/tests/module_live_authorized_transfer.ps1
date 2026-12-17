param(
    [switch]$Authorized,[Management.Automation.PSCredential]$Credential,
    [int]$PlanningId,[int]$LubricatorId,[int[]]$PointIds,[string]$Serial,
    [ValidateSet('USB','Wi-Fi')][string]$Transport='USB',[string]$Target='USB COM6',
    [string]$Confirmation,[string]$Base='http://127.0.0.1:5080'
)
# Never run as part of the automatic suite. Replaces device routes after explicit consent.
$ErrorActionPreference='Stop'
if(-not $Authorized){throw 'Physical transfer requires explicit operator consent and -Authorized.'}
if(-not $Credential){throw 'Supply -Credential (Get-Credential). No SQL passwords are read by this test.'}
if($PlanningId -le 0 -or $LubricatorId -le 0 -or @($PointIds).Count -lt 1 -or @($PointIds).Count -gt 256 -or @($PointIds|Where-Object {$_ -le 0}).Count -or @($PointIds|Select-Object -Unique).Count -ne $PointIds.Count){throw 'Supply valid planning, lubricator and 1-256 distinct point IDs.'}
if($Serial -notmatch '^[0-9]+$' -or [long]$Serial -le 0){throw 'Supply the selected registration serial.'}
$phrase='SUBSTITUIR ROTAS '+$Target+' SERIE '+$Serial+' PONTOS '+($PointIds -join ',')
if($Confirmation -cne $phrase){throw ('Explicit confirmation required: -Confirmation "'+$phrase+'"')}
$session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
$headers=@{Origin=$Base;'X-Mint-Request'='1';'X-Mint-Source'='sqlserver'}
function Call($method,$path,$body=$null){
    $options=@{Uri=$Base+$path;Method=$method;WebSession=$session;UseBasicParsing=$true;Headers=$headers;TimeoutSec=300}
    if($null -ne $body){$options.Body=[Text.Encoding]::UTF8.GetBytes(($body|ConvertTo-Json -Depth 20 -Compress));$options.ContentType='application/json;charset=utf-8'}
    try{$r=Invoke-WebRequest @options;return ($r.Content|ConvertFrom-Json)}
    catch{throw ('Request failed at '+$path+'. No automatic retry. Verify the device and SLI audit before another transfer.')}
}
$sent=$false;$loggedIn=$false
try{
    $login=@{username=$Credential.UserName;password=$Credential.GetNetworkCredential().Password}
    $null=Call POST '/api/session/login' $login;$login=$null;$loggedIn=$true
    $settings=Call GET '/api/module/settings'
    if($settings.transport -cne $Transport -or $settings.target -cne $Target){throw 'Saved transport/target differs from the explicitly authorized destination.'}
    $choices=Call GET '/api/module/choices'
    if(@($choices.modules|Where-Object {$_.serial -ceq $Serial}).Count -ne 1){throw 'Choose exactly one active module registration with the selected serial.'}
    $null=Call POST '/api/module/read' @{action='probe'}
    $preview=Call POST '/api/module/transfer/preview' @{pointIds=$PointIds;planningId=$PlanningId;lubricatorId=$LubricatorId;serial=$Serial}
    if($preview.target -cne $Target -or $preview.summary.points -ne $PointIds.Count -or -not $preview.version -or -not $preview.confirmation){throw 'Preview differs from the authorized destination or points.'}
    Write-Output ('SENDING ONCE: '+$phrase+'. Existing device routes will be replaced; execution records are not erased.')
    $sent=$true
    $result=Call POST '/api/module/transfer' @{pointIds=$PointIds;version=$preview.version;confirmation=$preview.confirmation}
    $result|Select-Object confirmed,routes,serialSource,associatedSerial,metadataWarning|ConvertTo-Json -Depth 5
    if(-not $result.confirmed){throw 'Device did not confirm the complete transfer.'}
    $readback=Call POST '/api/module/read' @{action='routes'}
    if(@($readback.data.result.Route).Count -ne $PointIds.Count){throw 'Read-back route count differs. Do not repeat the transfer automatically.'}
    Write-Output 'Confirmed route read-back.'
}catch{if($sent){Write-Output 'Transfer was invoked. Inspect device state before any retry.'};throw}
finally{if($loggedIn){try{$null=Call POST '/api/session/logout' @{}}catch{}}}
