param([Parameter(Mandatory=$true)][string]$ConfiguracaoProtegida,[string]$OutputDirectory)
$ErrorActionPreference='Stop'
if(-not $OutputDirectory){$OutputDirectory=Join-Path $PSScriptRoot '..\database'}
# Developer tool: metadata only. Never exports table contents or credentials.
$sdk='C:\Program Files\Microsoft SQL Server\110\SDK\Assemblies'
foreach($name in @('Microsoft.SqlServer.ConnectionInfo','Microsoft.SqlServer.Management.Sdk.Sfc','Microsoft.SqlServer.Smo','Microsoft.SqlServer.SqlEnum','Microsoft.SqlServer.SmoExtended')){
    [void][Reflection.Assembly]::LoadFrom((Join-Path $sdk ($name+'.dll')))
}
Add-Type -AssemblyName System.Security
$raw=[Text.Encoding]::UTF8.GetString([Security.Cryptography.ProtectedData]::Unprotect([IO.File]::ReadAllBytes($ConfiguracaoProtegida),$null,[Security.Cryptography.DataProtectionScope]::CurrentUser))
$cn=New-Object System.Data.SqlClient.SqlConnection($raw)
$server=New-Object Microsoft.SqlServer.Management.Smo.Server (New-Object Microsoft.SqlServer.Management.Common.ServerConnection($cn))
try{
    $database=$server.Databases[$cn.Database]
    if(-not $database){throw 'Banco de origem nao encontrado.'}
    $tables=@($database.Tables|Where-Object {-not $_.IsSystemObject -and $_.Schema -eq 'dbo'})
    if($tables.Count -lt 10){throw 'Esquema inesperado; exportacao cancelada.'}
    $scripter=New-Object Microsoft.SqlServer.Management.Smo.Scripter($server)
    $scripter.Options.ScriptData=$false;$scripter.Options.ScriptSchema=$true
    $scripter.Options.DriAll=$true;$scripter.Options.Indexes=$true;$scripter.Options.Triggers=$true
    $scripter.Options.IncludeDatabaseContext=$false;$scripter.Options.SchemaQualify=$true
    $scripter.Options.ScriptDrops=$false;$scripter.Options.WithDependencies=$false
    $urns=[Microsoft.SqlServer.Management.Sdk.Sfc.Urn[]]@($tables|ForEach-Object {$_.Urn})
    $batches=$scripter.Script($urns)
    New-Item -ItemType Directory -Path $OutputDirectory -Force|Out-Null
    $sql="-- SLI baseline: schema only; no customer records.`r`n"+($batches -join "`r`nGO`r`n")+"`r`nGO`r`n"
    $file=Join-Path $OutputDirectory '001-baseline.sql'
    [IO.File]::WriteAllText($file,$sql,(New-Object Text.UTF8Encoding($false)))
    $manifest=@{version=1;schemaOnly=$true;sha256=(Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash;tables=@($tables|ForEach-Object {@{name=$_.Name;columns=@($_.Columns|ForEach-Object {$_.Name})}})}
    [IO.File]::WriteAllText((Join-Path $OutputDirectory 'schema-manifest.json'),($manifest|ConvertTo-Json -Depth 8),(New-Object Text.UTF8Encoding($false)))
    Write-Output "Exportadas apenas estruturas: $($tables.Count) tabelas. Nenhuma linha de cliente copiada."
}finally{$server.ConnectionContext.Disconnect();$cn.Dispose();$raw=$null}
