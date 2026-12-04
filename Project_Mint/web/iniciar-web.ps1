param([int]$Porta = 5080,[switch]$Banco,[switch]$SomenteLeitura)
$ErrorActionPreference = 'Stop'
if ($Porta -lt 1024 -or $Porta -gt 65535) { throw 'Use uma porta de 1024 a 65535.' }
if($Banco){$env:MINT_SQL_USE_LEGACY_CONFIG='true'}
$legado=$env:MINT_SQL_USE_LEGACY_CONFIG -eq 'true' -or [bool]$env:MINT_SQL_CONNECTION_STRING
if($legado){$env:MINT_SQL_TREE_WRITES=if($SomenteLeitura){'false'}else{'true'}}
if (-not $legado -and (-not $env:MINT_WEB_PASSWORD -or $env:MINT_WEB_PASSWORD.Length -lt 12)) {
    $secure = Read-Host 'Defina a senha local (mínimo 12 caracteres, não será salva)' -AsSecureString
    $env:MINT_WEB_PASSWORD = [System.Net.NetworkCredential]::new('', $secure).Password
}
if (-not $legado -and $env:MINT_WEB_PASSWORD.Length -lt 12) { throw 'A senha precisa ter pelo menos 12 caracteres.' }
$env:MINT_WEB_URL = "http://127.0.0.1:$Porta"
Write-Host "MINT Web: $env:MINT_WEB_URL (Ctrl+C para parar)"
if($legado){Write-Host 'Entre com o mesmo usuario e senha do legado. Edicao da planta conforme perfil; -SomenteLeitura bloqueia gravacoes.'}
try { dotnet run --project (Join-Path $PSScriptRoot 'Mint.Web.csproj') }
finally { Remove-Item Env:MINT_WEB_PASSWORD -ErrorAction SilentlyContinue }
