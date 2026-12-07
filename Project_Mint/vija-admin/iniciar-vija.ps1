param([ValidateRange(1024,65535)][int]$Porta=5081)
$ErrorActionPreference='Stop'
$env:VIJA_ADMIN_URL="http://127.0.0.1:$Porta"
Write-Host "Painel VIJA: $env:VIJA_ADMIN_URL"
Write-Host 'Em instalação nova: login admin; a senha temporária será mostrada neste terminal.'
Write-Host 'Depois configure o administrador responsável e o Gmail em Usuários e aprovações.'
Write-Host 'Contas existentes são preservadas. O painel é separado do SLI e dos bancos dos clientes.'
dotnet run --project (Join-Path $PSScriptRoot 'Vija.Admin.csproj')
