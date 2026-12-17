param([string]$Port='COM6',[int]$BaudRate=115200,[string]$Ip='192.168.25.71',[string]$EvidenceDirectory='')
# Direct transport validation. No login, SQL mutation, device writes or automatic fallback.
$ErrorActionPreference='Stop'
if($Port -notmatch '^COM[1-9][0-9]{0,3}$'){throw 'Invalid COM port.'}
$address=$null
if(-not [Net.IPAddress]::TryParse($Ip,[ref]$address)){throw 'Invalid IP.'}
if($BaudRate -lt 1200 -or $BaudRate -gt 3000000){throw 'Invalid baud rate.'}
$workspace=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
if(-not $EvidenceDirectory){$EvidenceDirectory=Join-Path $workspace ('output/communication-validation/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))}
[IO.Directory]::CreateDirectory($EvidenceDirectory)|Out-Null
$checks=[Collections.Generic.List[object]]::new()
$commands=@('getdatas.api','getdatas.api?route','getdatas.api?registers','getdatas.api?lubrificant','users.api','tag.api')
function Assert-Response($data,$command){
    if($null -eq $data.result -or $null -ne $data.error){throw 'Missing result or device returned an error.'}
    switch($command){
        'getdatas.api' {if($data.result.LubrificationPoint -isnot [Array]){throw 'Missing LubrificationPoint array.'}}
        'getdatas.api?route' {if($data.result.Route -isnot [Array]){throw 'Missing Route array.'}}
        'getdatas.api?registers' {if($data.result.Registers -isnot [Array] -or $null -eq $data.result.RegisterQtd -or @($data.result.Registers).Count -ne [int]$data.result.RegisterQtd){throw 'Invalid register count or array.'}}
        'getdatas.api?lubrificant' {if($data.result.Lubrificant -isnot [Array]){throw 'Missing Lubrificant array.'}}
        'users.api' {if($data.result.Users -isnot [Array] -or $null -eq $data.result.UserQtd -or @($data.result.Users).Count -ne [int]$data.result.UserQtd){throw 'Invalid user count or array.'}}
        'tag.api' {if($data.result.Tag -notin @('Detected','Wrong','NotDetected','Fail','Error')){throw 'Unknown tag state.'}}
    }
}
function Save-Check($transport,$command,$raw,$elapsed,$errorMessage=$null){
    $entry=[ordered]@{transport=$transport;command=$command;milliseconds=$elapsed;status='pass';error=$errorMessage}
    if($errorMessage){$entry.status='fail'}
    else{
        $safe=($transport+'-'+$command) -replace '[^A-Za-z0-9.-]','_'
        [IO.File]::WriteAllText((Join-Path $EvidenceDirectory ($safe+'.json')),$raw,[Text.UTF8Encoding]::new($false))
        try{$data=ConvertFrom-Json -InputObject $raw;Assert-Response $data $command;if($command -eq 'tag.api'){$entry.tagState=$data.result.Tag}}catch{$entry.status='fail';$entry.error=$_.Exception.Message}
        if($command -eq 'getdatas.api' -and $entry.status -eq 'pass'){
            $serials=@($data.result.PSObject.Properties|Where-Object {$_.Name -in @('NS_IOT','serial','serialnumber','numserie','serial_number')}|ForEach-Object {[string]$_.Value}|Select-Object -Unique)
            $entry.serial=if($serials.Count -eq 1){$serials[0]}else{$null}
            $entry.serialStatus=if($serials.Count -eq 1 -and $serials[0] -match '^\d+$' -and [long]$serials[0] -gt 0){'reported'}else{'not-reported-or-invalid'}
        }
    }
    $checks.Add($entry);Write-Output ($entry|ConvertTo-Json -Compress)
}
$serial=[IO.Ports.SerialPort]::new($Port,$BaudRate,[IO.Ports.Parity]::None,8,[IO.Ports.StopBits]::One)
$serial.DtrEnable=$false;$serial.RtsEnable=$false;$serial.Handshake=[IO.Ports.Handshake]::None
$serial.Encoding=[Text.UTF8Encoding]::new($false);$serial.WriteTimeout=3000
try{
    $serial.Open()
    foreach($command in $commands){
        $watch=[Diagnostics.Stopwatch]::StartNew();$raw='';$problem=$null
        try{
            # Only literal commands from the read-only whitelist above can reach the device.
            $serial.DiscardInBuffer();$serial.Write($command+"`r`n")
            $complete=$false
            while($watch.Elapsed.TotalSeconds -lt 8){
                $raw+=$serial.ReadExisting()
                if($raw.Length -gt 16777216){throw 'Response exceeds 16 MB.'}
                if($raw.Contains('{')){try{$raw=$raw.Substring($raw.IndexOf('{'));$null=ConvertFrom-Json -InputObject $raw -ErrorAction Stop;$complete=$true;break}catch{}}
                Start-Sleep -Milliseconds 50
            }
            if(-not $complete){throw 'USB read timeout. No write or retry performed.'}
        }catch{$problem=$_.Exception.Message}
        Save-Check 'USB' $command $raw $watch.ElapsedMilliseconds $problem
    }
}catch{Save-Check 'USB' 'open-port' '' 0 $_.Exception.Message}
finally{if($serial.IsOpen){$serial.Close()};$serial.Dispose()}
function Http-Read($path,$body=$null){
    $request=[Net.HttpWebRequest]::Create('http://'+$Ip+'/'+$path)
    $request.Proxy=$null;$request.ProtocolVersion=[Version]'1.0';$request.KeepAlive=$false;$request.Timeout=5000;$request.ReadWriteTimeout=5000
    $request.ServicePoint.Expect100Continue=$false;$request.SendChunked=$false
    if($null -ne $body){
        $bytes=[Text.Encoding]::UTF8.GetBytes($body);$request.Method='POST';$request.ContentType='application/json';$request.ContentLength=$bytes.Length
        $stream=$request.GetRequestStream();try{$stream.Write($bytes,0,$bytes.Length)}finally{$stream.Dispose()}
    }
    $response=$request.GetResponse()
    try{
        $reader=[IO.StreamReader]::new($response.GetResponseStream(),[Text.Encoding]::UTF8)
        try{[char[]]$buffer=New-Object char[] 8192;$text=[Text.StringBuilder]::new();while(($count=$reader.Read($buffer,0,$buffer.Length)) -gt 0){if($text.Length+$count -gt 16777216){throw 'Response exceeds 16 MB.'};$null=$text.Append($buffer,0,$count)};return $text.ToString()}finally{$reader.Dispose()}
    }finally{$response.Dispose()}
}
$wifiAvailable=$true
foreach($command in $commands){
    if(-not $wifiAvailable){$checks.Add([ordered]@{transport='Wi-Fi';command=$command;status='not-tested';error='Configured IP unavailable; no network scan or transport switch performed.'});continue}
    $watch=[Diagnostics.Stopwatch]::StartNew();$raw='';$problem=$null
    try{$raw=Http-Read $command}catch{$problem=$_.Exception.Message;$wifiAvailable=$false}
    Save-Check 'Wi-Fi' $command $raw $watch.ElapsedMilliseconds $problem
}
if($wifiAvailable){
    $watch=[Diagnostics.Stopwatch]::StartNew()
    try{
        $raw=Http-Read 'rpc.api' '{"jsonrpc":"2.0.0","method":"get","params":["NS_IOT","PVersion","PName"],"id":0}'
        [IO.File]::WriteAllText((Join-Path $EvidenceDirectory 'wifi-identity.json'),$raw,[Text.UTF8Encoding]::new($false))
        $identity=ConvertFrom-Json -InputObject $raw
        if([string]$identity.result.NS_IOT -notmatch '^\d+$' -or [long]$identity.result.NS_IOT -le 0){throw 'Invalid NS_IOT.'}
        $checks.Add([ordered]@{transport='Wi-Fi';command='RPC get NS_IOT';status='pass';serial=$identity.result.NS_IOT;firmware=$identity.result.PVersion;milliseconds=$watch.ElapsedMilliseconds})
    }catch{$checks.Add([ordered]@{transport='Wi-Fi';command='RPC get NS_IOT';status='fail';error=$_.Exception.Message})}
}
$report=[ordered]@{observedAt=[DateTimeOffset]::Now.ToString('o');readOnly=$true;port=$Port;baudRate=$BaudRate;ip=$Ip;checks=@($checks.ToArray());physicalWritesPerformed=$false}
[IO.File]::WriteAllText((Join-Path $EvidenceDirectory 'summary.json'),($report|ConvertTo-Json -Depth 12),[Text.UTF8Encoding]::new($false))
Write-Output ('Evidence: '+$EvidenceDirectory)
