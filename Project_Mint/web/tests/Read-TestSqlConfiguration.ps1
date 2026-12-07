function Read-TestSqlConfiguration([string]$Workspace){
    if($env:MINT_SQL_CONNECTION_STRING){return $env:MINT_SQL_CONNECTION_STRING}
    Add-Type -AssemblyName System.Security
    $file=Join-Path $Workspace 'web\App_Data\database-connection.protected'
    if(-not (Test-Path -LiteralPath $file)){throw 'Configure a conexao protegida do SLI para executar testes SQL opcionais.'}
    return [Text.Encoding]::UTF8.GetString([Security.Cryptography.ProtectedData]::Unprotect([IO.File]::ReadAllBytes($file),$null,[Security.Cryptography.DataProtectionScope]::CurrentUser))
}
