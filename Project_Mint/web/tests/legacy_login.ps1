param([switch]$UsarCredencialExistente,[switch]$TestarEscritaComRollback,[switch]$TestarConfiguracao)
$ErrorActionPreference='Stop'
$web=Split-Path $PSScriptRoot -Parent
$dll=Join-Path $web 'build-validation/Mint.Web.dll'
if(-not(Test-Path $dll)){throw 'Compile para web/build-validation antes do teste.'}
$listener=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0)
$listener.Start();$port=$listener.LocalEndpoint.Port;$listener.Stop()
$base="http://127.0.0.1:$port"
$dir=Join-Path ([IO.Path]::GetTempPath()) ('mint-legacy-auth-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $dir | Out-Null
$saved=@{};foreach($key in @('MINT_WEB_URL','MINT_WEB_DATA_DIR','MINT_SQL_USE_LEGACY_CONFIG','MINT_WEB_PASSWORD','MINT_SQL_TREE_WRITES','MINT_SQL_CHANGE_DIR')){$saved[$key]=[Environment]::GetEnvironmentVariable($key)}
$process=$null;$cn=$null
function Check($ok,$label){if(-not $ok){throw "Falhou: $label"};Write-Host "OK $label"}
function Request($method,$path,$body=$null){
    $options=@{Uri=($base+$path);Method=$method;WebSession=$script:session;UseBasicParsing=$true;Headers=@{Origin=$base;'X-Mint-Request'='1'}}
    if($null -ne $body){$options.Body=[Text.Encoding]::UTF8.GetBytes((ConvertTo-Json $body -Compress -Depth 20));$options.ContentType='application/json; charset=utf-8'}
    try{$r=Invoke-WebRequest @options;
        if($path -eq '/api/runtime'){
            # PS 5 ConvertFrom-Json rejeita chaves de tradução que diferem apenas em maiúsculas.
            Add-Type -AssemblyName System.Web.Extensions
            $parser=New-Object System.Web.Script.Serialization.JavaScriptSerializer;$parser.MaxJsonLength=16777216
            $parsed=$parser.DeserializeObject($r.Content)
            $result=[pscustomobject]@{idleSeconds=$parsed['idleSeconds'];locale=[pscustomobject]@{language=$parsed['locale']['language']}}
        }else{$result=$r.Content|ConvertFrom-Json}
        return @{Code=[int]$r.StatusCode;Data=$result}}
    catch{if($_.Exception.Response){$errorData=$null;try{$errorData=$_.ErrorDetails.Message|ConvertFrom-Json}catch{};if(-not $errorData){try{$sr=New-Object IO.StreamReader($_.Exception.Response.GetResponseStream());$errorData=$sr.ReadToEnd()|ConvertFrom-Json;$sr.Dispose()}catch{}};return @{Code=[int]$_.Exception.Response.StatusCode;Data=$errorData}};throw}
}
try{
    $env:MINT_WEB_URL=$base;$env:MINT_WEB_DATA_DIR=Join-Path $dir 'data';$env:MINT_SQL_USE_LEGACY_CONFIG='true'
    $env:MINT_SQL_TREE_WRITES=if($TestarEscritaComRollback -or $TestarConfiguracao){'true'}else{'false'}
    $env:MINT_SQL_CHANGE_DIR=Join-Path $dir 'sql-changes'
    $env:MINT_WEB_PASSWORD=[Guid]::NewGuid().ToString('N')
    $process=Start-Process dotnet -ArgumentList @('"'+$dll+'"') -WorkingDirectory $web -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $dir 'server.log') -RedirectStandardError (Join-Path $dir 'error.log')
    $script:session=New-Object Microsoft.PowerShell.Commands.WebRequestSession
    for($i=0;$i -lt 80;$i++){try{$r=Request GET '/api/session';break}catch{Start-Sleep -Milliseconds 250}}
    Check ($r.Data.mode -eq 'legado' -and -not $r.Data.authenticated) 'Modo legado sem autenticar'
    Check ((Request GET '/api/catalog').Code -eq 401) 'API anonima bloqueada'
    Check ((Request POST '/api/session/login' @{password=$env:MINT_WEB_PASSWORD}).Code -eq 400) 'Senha local nao substitui usuario legado'
    Check ((Request POST '/api/session/login' @{username="inexistente-$([Guid]::NewGuid())";password='incorreta'}).Code -eq 401) 'Credenciais invalidas rejeitadas'
    if($UsarCredencialExistente){
        # Teste explicitamente solicitado: reutiliza uma conta local somente em memoria.
        # Nao imprime, grava ou modifica login/senha/usuarios.
        [xml]$cfg=Get-Content (Join-Path (Split-Path $web -Parent) 'app.config')
        $entry=@($cfg.configuration.connectionStrings.add)|Where-Object {$_.name -eq 'Project_Mint.Properties.Settings.MINTConnectionString'}
        $b=New-Object System.Data.SqlClient.SqlConnectionStringBuilder($entry.connectionString)
        $b['Connect Timeout']=5
        $cn=New-Object System.Data.SqlClient.SqlConnection($b.ConnectionString);$cn.Open()
        $cmd=$cn.CreateCommand();$cmd.CommandText="SELECT TOP(1) [Login],[Password] FROM dbo.USERS u WHERE RTRIM([Status])='ACTIVATED' AND (SELECT COUNT(*) FROM dbo.USERS v WHERE v.Login=u.Login)=1"
        $reader=$cmd.ExecuteReader();if(-not $reader.Read()){throw 'Nao ha conta ativa unica para teste.'}
        $credentials=@{username=[string]$reader[0];password=[string]$reader[1]};$reader.Close()
        Check ((Request POST '/api/session/login' $credentials).Code -eq 200) 'Conta ativa do legado autenticada'
        $r=Request GET '/api/session'
        Check ($r.Data.authenticated -and $r.Data.username -eq $credentials.username) 'Sessao revalidada no SQL'
        $catalog=Request GET '/api/catalog'
        Check ($catalog.Code -eq 200) 'Catalogo autorizado por grupo'
        $plant=Request GET '/api/plant-tree'
        if($r.Data.permissions -contains 'MachConsult'){
            Check ($plant.Code -eq 200 -and $plant.Data.source -eq 'local') 'Arvore local autenticada'
            $script:session.Headers['X-Mint-Source']='sqlserver'
            $plant=Request GET '/api/plant-tree'
            Check ($plant.Code -eq 200 -and $plant.Data.source -eq 'sqlserver' -and $plant.Data.company) 'Arvore SQL e nome da planta'
            if($TestarEscritaComRollback -or $TestarConfiguracao){
                $before=$plant.Data;$row=$before.tables.MACHINERY|Select-Object -First 1
                if(-not $row){throw 'Nao ha linha para validar edicao transacional.'}
                $script:session.Headers['If-Match']=$before.version
                $values=@{};foreach($property in $row.PSObject.Properties){$values[$property.Name]=$property.Value}
                $values.MachineName='SLI validacao transacional'
                $edit=Request POST '/api/plant-tree/action?preview=true' @{action='edit';entity='MACHINERY';id=$row.MachineID;values=$values}
                if($edit.Code -ne 200){throw ('Falha no preview de edicao: '+($edit.Data|ConvertTo-Json -Compress))}
                Check ($edit.Data.preview -and -not $edit.Data.committed) 'UPDATE SQL executado e revertido'
                $after=Request GET '/api/plant-tree';Check ($after.Data.version -eq $before.version) 'Dados SQL preservados apos UPDATE com rollback'
                $remove=Request POST '/api/plant-tree/action?preview=true' @{action='deactivate';entity='MACHINERY';id=$row.MachineID;cascade=$true}
                if($remove.Code -ne 200){throw ('Falha no preview de cascata: '+($remove.Data|ConvertTo-Json -Compress))}
                Check ($remove.Data.preview -and -not $remove.Data.committed) 'Desativacao SQL em cascata executada e revertida'
                $after=Request GET '/api/plant-tree';Check ($after.Data.version -eq $before.version) 'Dados SQL preservados apos cascata com rollback'
                $script:session.Headers.Remove('If-Match')|Out-Null
            }else{Check ((Request POST '/api/plant-tree/action' @{action='deactivate';entity='MACHINERY';id=1;cascade=$true}).Code -eq 403) 'Acoes da arvore bloqueadas no SQL real'}
            $script:session.Headers.Remove('X-Mint-Source')|Out-Null
        }else{Check ($plant.Code -eq 403) 'Arvore restrita pelo perfil'}
        $prefix=@{MACHINERY='Mach';COMPONENTS='Comp';TRANSPONDERS='Nipple';GROUP_TRANSPONDERS='Groupe';SCHEDULES='Plan'}
        foreach($entity in $catalog.Data.entities){
            $right=if($prefix.ContainsKey($entity.name)){$prefix[$entity.name]+'Consult'}else{'ConfigSite'}
            Check ($r.Data.permissions -contains $right) 'Entidade visivel exige direito de consulta'
        }
        foreach($entity in @('MACHINERY','COMPONENTS','TRANSPONDERS','GROUP_TRANSPONDERS','SCHEDULES','LUBRICANTS','LUBRICATOR','MODULE')){
            if($catalog.Data.entities.name -notcontains $entity){Check ((Request GET "/api/$entity").Code -eq 403) 'Consulta direta sem direito bloqueada'}
        }

        if($TestarConfiguracao){
            $script:session.Headers['X-Mint-Source']='sqlserver'
            $runtime=Request GET '/api/runtime'
            Check ($runtime.Code -eq 200 -and $runtime.Data.locale.language) 'Runtime autenticado com idioma e timeout'
            $conf=Request GET '/api/configuration'
            if($r.Data.permissions -notcontains 'ConfigSite'){Check ($conf.Code -eq 403) 'Configuracao protegida por ConfigSite'}else{
                if($conf.Code -ne 200){throw ('GET configuracao: '+($conf.Data|ConvertTo-Json -Compress))}
                Check ($conf.Data.tabs.Count -eq 9) 'Nove abas de configuracao mapeadas'
                Check ((Request GET '/api/configuration/hardware/serial/ports').Code -eq 200) 'Listar portas USB sem abrir equipamento'
                Check ((Request POST '/api/configuration/hardware/serial/probe' @{port='INVALID';baudRate=115200}).Code -eq 400) 'Porta USB invalida rejeitada sem acessar equipamento'
                $moduleSettings=Request GET '/api/module/settings'
                Check ($moduleSettings.Code -eq 200 -and $moduleSettings.Data.connectionVersion) 'F8 estado compartilhado autenticado sem acessar equipamento'
                if($r.Data.permissions -contains 'ModTranfert'){
                    Check ((Request GET '/api/module/points?take=1').Code -eq 200) 'F8 consulta operacional sem depender do cadastro generico'
                    Check ((Request GET '/api/module/choices').Code -eq 200) 'F8 planejamento lubrificador motivos e modulos reais'
                }
                if($r.Data.permissions -contains 'RappConsult'){
                    Check ((Request GET '/api/module/reports?take=1').Code -eq 200) 'F8 consulta historico de execucao SQL'
                    Check ((Request GET '/api/module/reports?take=0').Code -eq 400) 'Relatorios validam paginacao'
                }
                Check ((Request POST '/api/module/read' @{action='INVALID'}).Code -eq 400) 'F8 consulta desconhecida nao acessa equipamento'
                Check ((Request POST '/api/module/action' @{action='erase-tag';confirmation='INVALID';connectionVersion=$moduleSettings.Data.connectionVersion}).Code -eq 400) 'F8 apagamento sem frase nao acessa equipamento'
                Check ((Request POST '/api/module/transfer/preview' @{pointIds=@(1,1)}).Code -eq 400) 'F8 bloqueia pontos repetidos antes de transmitir'
                Check ((Request POST '/api/module/transfer' @{version='INVALID';confirmation='INVALID'}).Code -eq 412) 'F8 exige previa privada antes de transmitir'
                Check ((Request POST '/api/module/download/commit' @{token='INVALID';confirmation='INVALID'}).Code -eq 400) 'F8 descarga exige confirmacao antes de gravar'
                Check ($conf.Data.writable -eq $true) 'Configuracao com escrita habilitada'
                $translations=Request GET '/api/configuration/translations'
                Check ($translations.Code -eq 200 -and $translations.Data.entries.Count -gt 0) 'Catalogo de traducoes reais autorizado'
                if($r.Data.permissions -contains 'ModBootLoader'){
                    Check ((Request POST '/api/configuration/hardware/reboot' @{ip='192.168.25.33';confirmation='nao-confirmado'}).Code -eq 400) 'Reboot sem frase rejeitado sem acessar equipamento'
                }
                foreach($u in $conf.Data.tables.USERS){Check ($u.PSObject.Properties.Name -notcontains 'Password' -and $u.PSObject.Properties.Name -notcontains '__credential') 'Senhas e fingerprints ausentes da resposta'}
                $before=$conf.Data.version;$script:session.Headers['If-Match']=$before
                foreach($tab in $conf.Data.tabs){
                    $rows=@($conf.Data.tables.($tab.table));if($rows.Count -eq 0 -or $tab.table -in @('USERS','NIPPLES')){continue}
                    if($tab.table -eq 'GROUPES' -and $r.Data.permissions -notcontains 'AdminPassword'){continue}
                    $row=$rows[0];$values=@{}
                    foreach($f in $tab.fields){if($f.type -ne 'readonly'){$values[$f.name]=$row.($f.name)}}
                    if($tab.table -eq 'GROUPES'){
                        $rights=$conf.Data.tables.USER_RIGHT|Where-Object {$_.GroupesID -eq $row.GroupeID}|Select-Object -First 1
                        foreach($f in $tab.fields){if($f.type -eq 'boolean'){$values[$f.name]=[bool]$rights.($f.name)}}
                    }
                    if($tab.table -eq 'CONFIG'){$values.TransfertAllData=$true}
                    if($tab.table -eq 'CONFIG_PLANNING'){$values=@{Quotidiennement='1;2;3;4;5';Hebdo='1';DeuxHebdo='2;4';Mensuel_Annuel='1';WeekMensuel_Annuel='0'}}
                    if($tab.table -eq 'MODULE'){$values.IncremGrease='655';$values.P0ref='0';$values.PMAXref='4095';$values.PMAX='70000';$values.NumSerie='SLI-TEST-'+[Guid]::NewGuid().ToString('N')}
                    if($tab.display -ne $tab.key){$values[$tab.display]='SLI validacao '+[Guid]::NewGuid().ToString('N')}
                    $body=@{tab=$tab.id;action='save';id=$row.($tab.key);values=$values;confirmed=$true}
                    $change=Request POST '/api/configuration/action?preview=true' $body
                    if($change.Code -ne 200){throw ('Preview '+$tab.table+': '+($change.Data|ConvertTo-Json -Compress))}
                    Check ($change.Data.preview -eq $true) ('SQL configuracao executado com rollback: '+$tab.table)
                    $after=Request GET '/api/configuration';Check ($after.Data.version -eq $before) ('Banco preservado: '+$tab.table)
                }
                $general=$conf.Data.tables.CONFIG[0];$values=@{};foreach($f in $conf.Data.tabs[0].fields){$values[$f.name]=$general.($f.name)};$values.TransfertAllData=$true
                $body=@{tab='tabPage1';action='save';values=$values;confirmed=$true}
                $script:session.Headers.Remove('If-Match')|Out-Null
                Check ((Request POST '/api/configuration/action?preview=true' $body).Code -eq 428) 'Configuracao exige If-Match'
                $script:session.Headers['If-Match']='"obsoleto"'
                Check ((Request POST '/api/configuration/action?preview=true' $body).Code -eq 412) 'Configuracao obsoleta rejeitada'
                $script:session.Headers['If-Match']=$before;$body.confirmed=$false
                Check ((Request POST '/api/configuration/action?preview=true' $body).Code -eq 400) 'Configuracao exige confirmacao explicita'
                $body.confirmed=$true;$body.values.TimeOutLogOut=7201
                Check ((Request POST '/api/configuration/action?preview=true' $body).Code -eq 400) 'Limite legado de logout validado'
                $body.values.TimeOutLogOut=300;$body.values.Injetar='SQL'
                Check ((Request POST '/api/configuration/action?preview=true' $body).Code -eq 400) 'Campos nao mapeados rejeitados'
                foreach($unit in @('gr',('cm'+[char]0xB3))){
                    $body=@{tab='tabPage1';action='convert';id='';values=@{GreaseUnity=$unit};confirmed=$true}
                    $convert=Request POST '/api/configuration/action?preview=true' $body
                    if($convert.Code -ne 200){throw ('Conversao preview: '+($convert.Data|ConvertTo-Json -Compress))}
                    Check ($convert.Data.preview) 'Conversao de quantidades executada com rollback'
                    Check ((Request GET '/api/configuration').Data.version -eq $before) 'Quantidades e configuracoes preservadas'
                }
                foreach($file in Get-ChildItem $env:MINT_SQL_CHANGE_DIR -Filter 'config-*.json'){
                    $audit=Get-Content $file.FullName -Raw|ConvertFrom-Json
                    foreach($u in $audit.before.USERS){Check ($u.PSObject.Properties.Name -notcontains 'Password' -and $u.PSObject.Properties.Name -notcontains '__credential') 'Auditoria sem senha ou fingerprint'}
                }
                $script:session.Headers.Remove('If-Match')|Out-Null
            }
            $script:session.Headers.Remove('X-Mint-Source')|Out-Null
        }

        Check ((Request POST '/api/session/logout' @{}).Code -eq 200) 'Logout'
        Check ((Request GET '/api/catalog').Code -eq 401) 'Sessao encerrada'
        $credentials=$null
    }
    Write-Host "PASSOU: login legado. Nenhuma alteracao SQL confirmada. Logs: $dir"
}finally{
    if($cn){$cn.Dispose()}
    if($process -and -not $process.HasExited){Stop-Process -Id $process.Id; $process.WaitForExit()}
    foreach($key in $saved.Keys){[Environment]::SetEnvironmentVariable($key,$saved[$key])}
}
