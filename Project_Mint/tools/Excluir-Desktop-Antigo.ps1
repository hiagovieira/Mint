param([switch]$Executar)
$ErrorActionPreference='Stop';Set-StrictMode -Version Latest
$root=[IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot)).TrimEnd('\')
if(-not (Test-Path -LiteralPath (Join-Path $root 'web\Mint.Web.csproj')) -or -not (Test-Path -LiteralPath (Join-Path $root 'vija-admin\Vija.Admin.csproj'))){throw 'Raiz do projeto nao reconhecida. Nada foi excluido.'}
$manifest=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'desktop-antigo-alvos.json') -Raw|ConvertFrom-Json
if($manifest.root -cne $root){throw 'Manifesto pertence a outra pasta. Nada foi excluido.'}
$alvos=@()
foreach($entry in $manifest.targets){
    $path=[IO.Path]::GetFullPath((Join-Path $root $entry.relativePath))
    if(-not $path.StartsWith($root+'\',[StringComparison]::OrdinalIgnoreCase)){throw "Alvo fora do projeto: $path"}
    if(Test-Path -LiteralPath $path){
        $item=Get-Item -LiteralPath $path -Force
        if($item.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Link simbolico recusado: $path"}
        if($item.PSIsContainer){
            foreach($child in Get-ChildItem -LiteralPath $path -Recurse -Force){
                if($child.Attributes -band [IO.FileAttributes]::ReparsePoint){throw "Link simbolico recusado: $($child.FullName)"}
                if(-not $child.PSIsContainer -and $child.Extension -in @('.mdf','.ldf','.bak','.protected','.pem')){throw "Dado de banco/seguranca encontrado no alvo: $($child.FullName). Nada foi excluido."}
            }
        }elseif((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $entry.sha256){throw "Arquivo mudou depois da revisao: $path. Nada foi excluido."}
        $alvos+=$path
    }
}
Write-Output "Raiz validada: $root"
Write-Output "Alvos revisados: $($alvos.Count) arquivos/pastas."
if(-not $Executar){$alvos|ForEach-Object {Write-Output $_};Write-Output 'PLANO: nenhum arquivo excluido. -Executar exige confirmacao humana previa.';return}
# Refuse to remove the desktop while the migrated runtime still reads its sources.
if(-not (Test-Path -LiteralPath (Join-Path $root 'web\Localization\catalog.json'))){throw 'Traducoes ainda nao foram migradas. Nada foi excluido.'}
$locales=[IO.File]::ReadAllText((Join-Path $root 'web\WebLocales.cs'))
$store=[IO.File]::ReadAllText((Join-Path $root 'web\SqlReadStore.cs'))
if($locales.Contains('*.pt.resx') -or $store.Contains('app.config')){throw 'Dependencias do desktop ainda existem no runtime. Nada foi excluido.'}
if(-not (Test-Path -LiteralPath (Join-Path $root 'web\App_Data\database-connection.protected'))){throw 'Conexao do banco ainda nao foi preservada na configuracao protegida. Nada foi excluido.'}
# All recursive targets are absolute, enumerated above, and checked inside this workspace.
Write-Output 'EXCLUINDO DEFINITIVAMENTE os alvos revisados do desktop antigo.'
foreach($path in $alvos){Remove-Item -LiteralPath $path -Recurse -Force}
Write-Output 'Exclusao concluida. Banco SQL, web/App_Data, painel VIJA, instalador, testes e divulgacao preservados.'
