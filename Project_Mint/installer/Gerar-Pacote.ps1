param([string]$ChavePublica,[string]$Saida)
$ErrorActionPreference='Stop'
$repo=Split-Path -Parent $PSScriptRoot
if(-not $Saida){$Saida=Join-Path $repo ('artifacts\SLI-Cliente-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))}
$Saida=[IO.Path]::GetFullPath($Saida)
if(Test-Path -LiteralPath $Saida){throw 'Destino ja existe; escolha uma pasta nova. Nenhum pacote sera sobrescrito.'}
New-Item -ItemType Directory -Path $Saida|Out-Null
$payload=Join-Path $Saida 'payload'
dotnet publish (Join-Path $repo 'web\Mint.Web.csproj') -c Release -r win-x64 --self-contained true -o $payload -p:PublishTrimmed=false -p:IsTransformWebConfigDisabled=true
if($LASTEXITCODE -ne 0){throw 'Publicacao falhou.'}
foreach($name in @('Instalar-SLI.ps1','Instalar-SLI.cmd','Backup-SLI.ps1','LEIA-ME.txt','STATUS.txt')){Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $Saida}
New-Item -ItemType Directory -Path (Join-Path $Saida 'tools'),(Join-Path $Saida 'database')|Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'tools\Database.ps1') -Destination (Join-Path $Saida 'tools')
Copy-Item -Path (Join-Path $PSScriptRoot 'database\*') -Destination (Join-Path $Saida 'database')
if($ChavePublica){
    if([IO.File]::ReadAllText($ChavePublica) -notmatch '-----BEGIN PUBLIC KEY-----' -or [IO.File]::ReadAllText($ChavePublica) -match 'PRIVATE KEY'){throw 'Use apenas chave publica PEM. Chaves privadas nunca entram no pacote.'}
    Copy-Item -LiteralPath $ChavePublica -Destination (Join-Path $Saida 'vija-public-key.pem')
}
$forbidden=@(Get-ChildItem -LiteralPath $payload -Recurse -File|Where-Object {$_.Name -match '\.(protected|bak|mdf|ldf|pem)$' -or $_.FullName -match '[\\/]App_Data[\\/]'})
if($forbidden.Count){throw 'Dados privados detectados no payload. Pacote rejeitado; nao distribua.'}
$manifest=@(Get-ChildItem -LiteralPath $Saida -File -Recurse|ForEach-Object {@{path=$_.FullName.Substring($Saida.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}})
[IO.File]::WriteAllText((Join-Path $Saida 'package-manifest.json'),($manifest|ConvertTo-Json -Depth 4),(New-Object Text.UTF8Encoding($false)))
Write-Output "Pacote gerado: $Saida"
Write-Output 'Nao inclui SQL Server, dados reais, licencas de cliente ou chave privada. Homologacao em Windows limpo obrigatoria antes de distribuir.'
