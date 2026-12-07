Set-StrictMode -Version Latest
function Invoke-SliSql {
    param([System.Data.SqlClient.SqlConnection]$Connection,[string]$Sql,[hashtable]$Parameters=@{},[System.Data.SqlClient.SqlTransaction]$Transaction)
    $cmd=$Connection.CreateCommand();$cmd.CommandText=$Sql;$cmd.CommandTimeout=120
    if($Transaction){$cmd.Transaction=$Transaction}
    try{foreach($k in $Parameters.Keys){[void]$cmd.Parameters.AddWithValue($k,$Parameters[$k])};return $cmd.ExecuteScalar()}finally{$cmd.Dispose()}
}
function Assert-SliName([string]$Name){if($Name -notmatch '\A[A-Za-z][A-Za-z0-9_]{0,62}\z'){throw 'Nome do banco invalido: use letras, numeros e sublinhado.'}}
function New-SliDatabase {
    param([string]$ConnectionString,[string]$Database,[string]$SchemaDirectory,[string]$Company,[string]$AdminPassword,[switch]$ProvisionService)
    Assert-SliName $Database
    if($AdminPassword.Length -lt 12 -or $AdminPassword.Length -gt 200){throw 'Senha inicial deve ter entre 12 e 200 caracteres.'}
    if([string]::IsNullOrWhiteSpace($Company)-or $Company.Length -gt 200){throw 'Informe o nome da planta (ate 200 caracteres).'}
    $manifest=Get-Content -LiteralPath (Join-Path $SchemaDirectory 'schema-manifest.json') -Raw|ConvertFrom-Json
    $script=Join-Path $SchemaDirectory '001-baseline.sql'
    if((Get-FileHash -LiteralPath $script -Algorithm SHA256).Hash -ne $manifest.sha256){throw 'Checksum do esquema invalido.'}
    $b=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($ConnectionString);$b['Initial Catalog']='master'
    $cn=New-Object System.Data.SqlClient.SqlConnection($b.ConnectionString);$cn.Open()
    try{
        $existing=Invoke-SliSql $cn 'SELECT DB_ID(@name)' @{'@name'=$Database}
        if($null -ne $existing -and $existing -isnot [DBNull]){throw 'Banco ja existe. Instalacao de cliente novo nunca sobrescreve ou altera um banco existente.'}
        Write-Host "Criando banco novo [$Database] (sem copiar dados de clientes)."
        [void](Invoke-SliSql $cn "CREATE DATABASE [$Database] COLLATE Latin1_General_CI_AS")
        $cn.ChangeDatabase($Database);$tx=$cn.BeginTransaction()
        try{
            foreach($batch in [regex]::Split([IO.File]::ReadAllText($script),'(?im)^\s*GO\s*\r?$')){if($batch.Trim()){[void](Invoke-SliSql $cn $batch @{} $tx)}}
            $group=Invoke-SliSql $cn "INSERT dbo.GROUPES(GroupeName) OUTPUT INSERTED.GroupeID VALUES('Administrador')" @{} $tx
            $rights=@($manifest.tables|Where-Object name -eq 'USER_RIGHT'|ForEach-Object {$_.columns}|Where-Object {$_ -notin @('UserRightID','GroupesID')})
            $columns=($rights|ForEach-Object {'['+$_+']'}) -join ',';$ones=($rights|ForEach-Object {'1'}) -join ','
            [void](Invoke-SliSql $cn "INSERT dbo.USER_RIGHT(GroupesID,$columns) VALUES(@group,$ones)" @{'@group'=$group} $tx)
            $readRights=@('MachConsult','CompConsult','GroupeConsult','NippleConsult','PlanConsult','RappConsult')
            foreach($profile in @(@{name='Operacao';rights=($readRights+@('ModLoadData','ModTranfert'))},@{name='Consulta';rights=$readRights})){
                $profileId=Invoke-SliSql $cn 'INSERT dbo.GROUPES(GroupeName) OUTPUT INSERTED.GroupeID VALUES(@name)' @{'@name'=$profile.name} $tx
                $bits=($rights|ForEach-Object {if($_ -in $profile.rights){'1'}else{'0'}})-join ','
                [void](Invoke-SliSql $cn "INSERT dbo.USER_RIGHT(GroupesID,$columns) VALUES(@group,$bits)" @{'@group'=$profileId} $tx)
            }
            [void](Invoke-SliSql $cn "INSERT dbo.USERS(Login,Password,Status,GroupesID,UserName) VALUES('ADMIN',@password,'ACTIVATED',@group,@name)" @{'@password'=$AdminPassword;'@group'=$group;'@name'='Administrador inicial'} $tx)
            [void](Invoke-SliSql $cn "INSERT dbo.CONFIG(Company,LanguageUsed,TimeOutLogOut,TimeOutModule,LogStatus,LogPath,NivMsgSecurite,TransfertAllData,GreaseUnity,MsgDefault,MsgLvl1,MsgLvl2,MsgLvl3,MsgLvl4,MsgLvl5) VALUES(@company,@language,900,30,0,'',2,0,'gr','','','','','','')" @{'@company'=$Company;'@language'='Português'} $tx)
            [void](Invoke-SliSql $cn "INSERT dbo.CONFIG_PLANNING(Quotidiennement,Hebdo,DeuxHebdo,Mensuel_Annuel,WeekMensuel_Annuel) VALUES('1;2;3;4;5','1','1;4','1','0'); INSERT dbo.DATE_MODIF(IDDateModif,DateModifString,DateModifArborescence,DateModifGraisseurs) VALUES(1,GETDATE(),GETDATE(),GETDATE()); INSERT dbo.LANGUAGES(LanguageName,ID) VALUES('Português',0),('English',1),('Français',2); SET IDENTITY_INSERT dbo.ERROR_MSG ON; INSERT dbo.ERROR_MSG(IdError,ErrorMsg) VALUES(-1,'Nenhuma'); SET IDENTITY_INSERT dbo.ERROR_MSG OFF; CREATE TABLE dbo.SLI_SCHEMA_VERSION(Version int NOT NULL PRIMARY KEY,SchemaHash varchar(64) NOT NULL,InstalledAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME());" @{} $tx)
            [void](Invoke-SliSql $cn 'INSERT dbo.SLI_SCHEMA_VERSION(Version,SchemaHash) VALUES(1,@hash)' @{'@hash'=$manifest.sha256} $tx)
            $tx.Commit()
        }catch{$tx.Rollback();throw 'Falha na inicializacao. O banco novo foi preservado para diagnostico; nenhum banco anterior foi alterado.'}finally{$tx.Dispose()}
        if($ProvisionService){
            $cn.ChangeDatabase('master')
            [void](Invoke-SliSql $cn "IF SUSER_ID(N'NT SERVICE\VijaSLI') IS NULL CREATE LOGIN [NT SERVICE\VijaSLI] FROM WINDOWS; IF SUSER_ID(N'NT AUTHORITY\SYSTEM') IS NULL CREATE LOGIN [NT AUTHORITY\SYSTEM] FROM WINDOWS;")
            $cn.ChangeDatabase($Database)
            [void](Invoke-SliSql $cn 'CREATE USER [NT SERVICE\VijaSLI] FOR LOGIN [NT SERVICE\VijaSLI]; CREATE USER [NT AUTHORITY\SYSTEM] FOR LOGIN [NT AUTHORITY\SYSTEM]; ALTER ROLE db_backupoperator ADD MEMBER [NT AUTHORITY\SYSTEM];')
            foreach($table in $manifest.tables){$name=$table.name;if($name -notmatch '\A[A-Za-z_][A-Za-z0-9_]*\z'){throw 'Tabela invalida no manifesto.'};[void](Invoke-SliSql $cn "GRANT SELECT,INSERT,UPDATE,DELETE ON dbo.[$name] TO [NT SERVICE\VijaSLI]")}
        }
        Write-Host 'Estrutura e administrador criados. Tabelas operacionais vazias; nenhuma senha padrao.'
    }finally{$cn.Dispose();$AdminPassword=$null}
}
function Test-SliDatabase {
    param([string]$ConnectionString,[string]$SchemaDirectory)
    $manifest=Get-Content -LiteralPath (Join-Path $SchemaDirectory 'schema-manifest.json') -Raw|ConvertFrom-Json
    $cn=New-Object System.Data.SqlClient.SqlConnection($ConnectionString);$cn.Open()
    try{foreach($table in $manifest.tables){foreach($column in $table.columns){
        $exists=Invoke-SliSql $cn 'SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID(@table) AND name=@column' @{'@table'=('dbo.'+$table.name);'@column'=$column}
        if($exists -ne 1){throw "Estrutura incompativel: $($table.name).$column"}
    }};Write-Host "Estrutura compativel: $($manifest.tables.Count) tabelas verificadas, sem alteracoes."}finally{$cn.Dispose()}
}
