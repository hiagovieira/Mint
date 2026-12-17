param([switch]$SqlIsolated,[switch]$PhysicalReadOnly)
# Never invokes module_live_authorized_transfer.ps1 or any destructive device endpoint.
$ErrorActionPreference='Stop'
$workspace=Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
Push-Location $workspace
try{
    $directory=Join-Path $workspace ('output/communication-validation/suite-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
    [IO.Directory]::CreateDirectory($directory)|Out-Null
    & dotnet build web/Mint.Web.csproj -o web/build-validation --no-restore
    if($LASTEXITCODE -ne 0){throw 'Web validation build failed.'}
    & dotnet build vija-admin/Vija.Admin.csproj -o vija-admin/build --no-restore
    if($LASTEXITCODE -ne 0){throw 'VIJA validation build failed.'}
    $cases=[Collections.Generic.List[object]]::new()
    function Add-Case($name,$file,[string[]]$arguments){$cases.Add([PSCustomObject]@{name=$name;file=$file;arguments=$arguments})}
    Add-Case 'module-operations' 'dotnet' @('run','--project','tests/ModuleOperations')
    Add-Case 'module-licensing' 'dotnet' @('run','--project','tests/ModuleLicensing')
    Add-Case 'configuration-rules' 'dotnet' @('run','--project','tests/ConfigurationRules')
    if($SqlIsolated){
        Add-Case 'module-sql' 'dotnet' @('run','--project','tests/ModuleSqlTests','--','--isolated')
        Add-Case 'configuration-sql' 'dotnet' @('run','--project','tests/ConfigurationSqlTests','--','--isolated')
    }
    foreach($item in @('module_web','module_identity','module_calendar_web','module_monitor_web','module_license_notice','configuration_web','configuration_legacy_coverage','system_license_http')){
        Add-Case $item 'node' @('web/tests/'+$item+'.test.cjs')
    }
    $results=[Collections.Generic.List[object]]::new()
    foreach($case in $cases){
        $log=Join-Path $directory ($case.name+'.log');$watch=[Diagnostics.Stopwatch]::StartNew()
        $file=$case.file;$arguments=$case.arguments
        $previousPreference=$ErrorActionPreference;$ErrorActionPreference='Continue'
        try{& $file @arguments *> $log;$exitCode=$LASTEXITCODE}finally{$ErrorActionPreference=$previousPreference}
        $entry=[ordered]@{name=$case.name;exitCode=$exitCode;seconds=[Math]::Round($watch.Elapsed.TotalSeconds,2);log=$log}
        $results.Add($entry);Write-Output ($entry|ConvertTo-Json -Compress)
        if($entry.exitCode -ne 0){Get-Content -LiteralPath $log -Tail 12}
    }
    [IO.File]::WriteAllText((Join-Path $directory 'results.json'),($results.ToArray()|ConvertTo-Json -Depth 6),[Text.UTF8Encoding]::new($false))
    if($PhysicalReadOnly){
        $settings=Get-Content -LiteralPath 'web/App_Data/module-connection.json' -Raw|ConvertFrom-Json
        & (Join-Path $PSScriptRoot 'module_transport_readonly.ps1') -Port $settings.port -BaudRate $settings.baudRate -Ip $settings.ip -EvidenceDirectory (Join-Path $directory 'physical-readonly')
    }
    Write-Output ('Evidence: '+$directory)
    if(@($results|Where-Object {$_.exitCode -ne 0}).Count){throw 'Communication suite has failed cases. Inspect results.json; no device writes were performed.'}
}finally{Pop-Location}
