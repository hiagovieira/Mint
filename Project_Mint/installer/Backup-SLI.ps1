param([Parameter(Mandatory=$true)][string]$Config,[Parameter(Mandatory=$true)][string]$Destino)
$ErrorActionPreference='Stop';Add-Type -AssemblyName System.Security
$json=[Security.Cryptography.ProtectedData]::Unprotect([IO.File]::ReadAllBytes($Config),$null,[Security.Cryptography.DataProtectionScope]::LocalMachine)
$settings=[Text.Encoding]::UTF8.GetString($json)|ConvertFrom-Json
$b=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($settings.ConnectionString)
if(-not $b.IntegratedSecurity -or -not $b.DataSource.StartsWith('lpc:')){throw 'Este backup automatico e exclusivo do SQL local. Banco remoto exige backup no servidor remoto.'}
$db=$b.InitialCatalog;if($db -notmatch '\A[A-Za-z][A-Za-z0-9_]{0,62}\z'){throw 'Banco invalido.'}
if(-not (Test-Path -LiteralPath $Destino -PathType Container)){throw 'Pasta de backup ausente.'}
$file=Join-Path $Destino ($db+'-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'-'+[Guid]::NewGuid().ToString('N')+'.bak')
$cn=New-Object System.Data.SqlClient.SqlConnection($b.ConnectionString);$cn.Open()
try{
    $cmd=$cn.CreateCommand();$cmd.CommandTimeout=600
    $cmd.CommandText="BACKUP DATABASE [$db] TO DISK=@file WITH COPY_ONLY,CHECKSUM;"
    [void]$cmd.Parameters.AddWithValue('@file',$file);[void]$cmd.ExecuteNonQuery();$cmd.Dispose()
    Write-Output "Backup SQL com CHECKSUM: $file"
}finally{$cn.Dispose()}
# No retention deletion. Installation/license/DPAPI state requires a separate cold backup.
