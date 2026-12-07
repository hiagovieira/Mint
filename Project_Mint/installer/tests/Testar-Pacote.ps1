$ErrorActionPreference='Stop';$root=Split-Path -Parent $PSScriptRoot;$checks=0
function Check([bool]$Ok,[string]$Name){if(-not $Ok){throw $Name};$script:checks++;Write-Output "OK $Name"}
foreach($file in Get-ChildItem -LiteralPath $root -Filter '*.ps1' -Recurse){
    $tokens=$null;$errors=$null;[void][Management.Automation.Language.Parser]::ParseFile($file.FullName,[ref]$tokens,[ref]$errors)
    Check ($errors.Count -eq 0) ('Sintaxe PowerShell: '+$file.Name)
}
$sql=Join-Path $root 'database\001-baseline.sql';$text=[IO.File]::ReadAllText($sql)
$manifest=Get-Content -LiteralPath (Join-Path $root 'database\schema-manifest.json') -Raw|ConvertFrom-Json
Check ($manifest.schemaOnly -eq $true -and $manifest.tables.Count -eq 40) 'Manifesto de 40 tabelas, somente estrutura'
Check ((Get-FileHash -LiteralPath $sql -Algorithm SHA256).Hash -eq $manifest.sha256) 'Checksum do esquema'
Check ($text -notmatch '(?im)^\s*(INSERT|UPDATE|DELETE|DROP|TRUNCATE)\s') 'Baseline nao inclui registros nem comandos destrutivos'
Check ($text -notmatch '(?i)CREATE\s+(LOGIN|USER|DATABASE)') 'Baseline nao distribui contas SQL nem banco de cliente'
foreach($mode in @('Local','Online')){
    $args=@{Modo=$mode;Banco='SLI_Test';Plano=$true}
    if($mode -eq 'Online'){$args.Servidor='sql.example.invalid'}
    $before=@(Get-Service -Name 'VijaSLI','MSSQL$SLI' -ErrorAction SilentlyContinue|Select-Object -ExpandProperty Status)
    & (Join-Path $root 'Instalar-SLI.ps1') @args
    $after=@(Get-Service -Name 'VijaSLI','MSSQL$SLI' -ErrorAction SilentlyContinue|Select-Object -ExpandProperty Status)
    Check (($before -join ',') -eq ($after -join ',')) ("Plano $mode nao altera servicos")
}
Write-Output "PASS $checks verificacoes. Nenhuma instancia SQL instalada, nenhum banco criado ou alterado."
