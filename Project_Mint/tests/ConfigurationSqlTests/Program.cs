using Microsoft.Data.SqlClient;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Claims;
using System.Xml.Linq;

if(!args.Contains("--isolated")){Console.WriteLine("Use --isolated para criar/excluir somente um esquema de teste exclusivo, sem alterar dbo.");return;}
var root=Directory.GetCurrentDirectory();var web=Path.Combine(root,"web");var schema="SLI_ConfigTest_"+Guid.NewGuid().ToString("N");
var scratch=Path.Combine(Path.GetTempPath(),schema);Directory.CreateDirectory(scratch);
Environment.SetEnvironmentVariable("MINT_SQL_USE_LEGACY_CONFIG","true");Environment.SetEnvironmentVariable("MINT_SQL_TREE_WRITES","true");Environment.SetEnvironmentVariable("MINT_SQL_CHANGE_DIR",Path.Combine(scratch,"changes"));
var raw=SqlTestConnection.Read(root);
var builder=new SqlConnectionStringBuilder(raw){Encrypt=SqlConnectionEncryptOption.Optional,ApplicationName="SLI isolated configuration tests",ConnectTimeout=5};
if(builder.DataSource.StartsWith(Environment.MachineName,StringComparison.OrdinalIgnoreCase))builder.DataSource="lpc:"+builder.DataSource;
await using var cn=new SqlConnection(builder.ConnectionString);await cn.OpenAsync();
string[] tables=[..ConfigurationSchema.Tabs.Select(t=>t.Table),"USER_RIGHT","LANGUAGES","TRANSPONDERS","DATE_MODIF","HISTORY","HISTORY_SEND_DATA","MACHINERY","COMPONENTS","SCHEDULES","GROUP_TRANSPONDERS","PERIODICITY"];
int count=0;bool created=false;
void Check(bool yes,string name){if(!yes)throw new Exception(name);count++;Console.WriteLine("OK "+name);}
async Task Exec(string sql){await using var cmd=new SqlCommand(sql,cn){CommandTimeout=30};await cmd.ExecuteNonQueryAsync();}
async Task<object?> Scalar(string sql){await using var cmd=new SqlCommand(sql,cn);return await cmd.ExecuteScalarAsync();}
JsonObject Defaults(ConfigurationTab tab)
{
    var v=new JsonObject();foreach(var f in tab.Fields.Where(f=>f.Type!="readonly"))v[f.Name]=f.Type switch
    {"boolean"=>JsonValue.Create(true),"integer"=>JsonValue.Create(f.Min??1),"decimal"=>JsonValue.Create(0.9m),"numeric-string"=>JsonValue.Create("655"),"days"=>JsonValue.Create("1;2;3;4;5"),"two-days"=>JsonValue.Create("2;4"),"day"=>JsonValue.Create("1"),_=>JsonValue.Create(f.Options?.Split('|')[0].Split('=')[0]??"Fixture")};
    if(tab.Table=="CONFIG"){v["LanguageUsed"]="Português";v["TimeOutLogOut"]=300;v["TimeOutModule"]=5;}
    if(tab.Table=="MODULE"){v["P0ref"]="0";v["PMAXref"]="4095";v["PMAX"]="70000";v["NumSerie"]="2606282";}
    return v;
}
var principal=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,"tester"),new Claim("right","ConfigSite"),new Claim("right","AdminPassword")},"test"));
var store=new SqlReadStore(web,schema);
async Task<JsonObject> Snapshot()=>JsonSerializer.SerializeToNode(await store.ConfigurationSnapshot(),new JsonSerializerOptions(JsonSerializerDefaults.Web))!.AsObject();
async Task<JsonObject> Apply(string tab,string action,JsonObject? values=null,string? id=null,string? image=null,ClaimsPrincipal? user=null,bool preview=false)
{
    var before=await Snapshot();var body=new JsonObject{["tab"]=tab,["action"]=action,["values"]=values?.DeepClone()??new JsonObject(),["confirmed"]=true,["id"]=id};if(image!=null)body["image"]=image;
    return JsonSerializer.SerializeToNode(await store.ConfigurationAction(body,before["version"]!.ToString(),user??principal,preview),new JsonSerializerOptions(JsonSerializerDefaults.Web))!.AsObject();
}
async Task Denied(Func<Task> action,int code,string name)
{var before=await Snapshot();try{await action();throw new Exception("Operação aceita: "+name);}catch(ApiError e){Check(e.Status==code,name);}var after=await Snapshot();Check(before["version"]!.ToString()==after["version"]!.ToString(),"Falha atômica: "+name);}
try
{
    await Exec($"CREATE SCHEMA [{schema}]");created=true;
    foreach(var table in tables)await Exec($"SELECT TOP(0) * INTO [{schema}].[{table}] FROM dbo.[{table}]");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM sys.tables t JOIN sys.schemas s ON t.schema_id=s.schema_id WHERE s.name='{schema}'"))==tables.Length,"Esquema exclusivo clonado sem linhas reais");
    await Exec($"INSERT [{schema}].GROUPES(GroupeName) VALUES ('Administradores fixture'),('Operadores fixture'); INSERT [{schema}].LANGUAGES(LanguageName) VALUES ('Fixture'); INSERT [{schema}].LUBRICANTS(LubricantName,LubricantStatus,LubricantDensity) VALUES ('Fixture','ACTIVATED',0.9); INSERT [{schema}].NIPPLES(ImgPath) VALUES (''); INSERT [{schema}].USERS(Login,Password,Status,GroupesID) VALUES ('admin','fixture-secret','ACTIVATED',1),('tester','fixture-secret','ACTIVATED',1); INSERT [{schema}].DATE_MODIF(IDDateModif,DateModifString,DateModifArborescence,DateModifGraisseurs) VALUES(1,GETDATE(),GETDATE(),GETDATE());");
    var rightNames=ConfigurationSchema.Get("Groupes").Fields.Where(f=>f.Type=="boolean").Select(f=>f.Name).ToArray();
    await Exec($"INSERT [{schema}].USER_RIGHT(GroupesID,{string.Join(',',rightNames.Select(n=>"["+n+"]"))}) VALUES (1,{string.Join(',',rightNames.Select(_=>"1"))}),(2,{string.Join(',',rightNames.Select(_=>"0"))})");
    await Exec($"INSERT [{schema}].TRANSPONDERS(TransponderName,GreaseQuantity,GreaseUnit,LubricantsID,ProgrammedRFID,NippleRef,AnomalieBouchon,AnomalieFuite) VALUES('Fixture point',10,'gr',1,0,'1',0,0)");
    // Geral vazio: inicialização e edição, sem depender dos dados/configurações reais.
    await Apply("tabPage1","save",Defaults(ConfigurationSchema.Get("tabPage1")));Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].CONFIG"))==1,"Inicializar Geral vazio");
    var general=Defaults(ConfigurationSchema.Get("tabPage1"));general["Company"]="Nova planta fixture";await Apply("tabPage1","save",general);Check(Convert.ToString(await Scalar($"SELECT Company FROM [{schema}].CONFIG"))=="Nova planta fixture","Editar Geral");
    var unsupported=(JsonObject)general.DeepClone();unsupported["Company"]="Planta 🚀";await Denied(async()=>{await Apply("tabPage1","save",unsupported);},400,"Caracteres incompatíveis com varchar não são corrompidos");
    await Apply("tabPage2","save",Defaults(ConfigurationSchema.Get("tabPage2")));Check(Convert.ToInt32(await Scalar($"SELECT IdConfigPlanning FROM [{schema}].CONFIG_PLANNING"))==1,"Inicializar Planejado com ID legado 1");
    var planning=Defaults(ConfigurationSchema.Get("tabPage2"));planning["Hebdo"]="5";await Apply("tabPage2","save",planning,"1");Check(Convert.ToString(await Scalar($"SELECT Hebdo FROM [{schema}].CONFIG_PLANNING"))=="5","Editar Planejado");
    // Usuários: criação, senha preservada/trocada, status e proteções.
    var user=Defaults(ConfigurationSchema.Get("tabPage3"));user["Login"]="novo";user["GroupesID"]=2;user["Password"]="fixture-new";var newUser=(await Apply("tabPage3","create",user))["id"]!.ToString();
    user["Password"]="";user["UserName"]="Nome editado";await Apply("tabPage3","save",user,newUser);Check(Convert.ToString(await Scalar($"SELECT Password FROM [{schema}].USERS WHERE UserID={newUser}"))=="fixture-new","Senha vazia preserva credencial");
    user["Password"]="fixture-changed";await Apply("tabPage3","save",user,newUser);Check(Convert.ToString(await Scalar($"SELECT Password FROM [{schema}].USERS WHERE UserID={newUser}"))=="fixture-changed","Trocar senha fictícia");
    await Apply("tabPage3","delete",id:newUser);Check(Convert.ToString(await Scalar($"SELECT Status FROM [{schema}].USERS WHERE UserID={newUser}"))=="DISABLED","Desativar usuário");
    user["Password"]="";user["Status"]="ACTIVATED";await Apply("tabPage3","save",user,newUser);Check(Convert.ToString(await Scalar($"SELECT Status FROM [{schema}].USERS WHERE UserID={newUser}"))=="ACTIVATED","Reativar usuário");
    await Denied(async()=>{await Apply("tabPage3","delete",id:"1");},409,"ADMIN protegido");await Denied(async()=>{await Apply("tabPage3","delete",id:"2");},409,"Usuário conectado protegido");
    var noAdmin=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,"sem-direito"),new Claim("right","ConfigSite")},"test"));await Denied(async()=>{await Apply("tabPage3","create",user,user:noAdmin);},403,"AdminPassword exigido");
    // Perfis: todos os direitos e proibição de perder o último administrador válido.
    var group=Defaults(ConfigurationSchema.Get("Groupes"));group["GroupeName"]="Perfil editado";await Apply("Groupes","save",group,"2");Check(Convert.ToBoolean(await Scalar($"SELECT ModBootLoader FROM [{schema}].USER_RIGHT WHERE GroupesID=2")),"Gravar ModBootLoader e matriz de direitos");
    group["ConfigSite"]=false;group["AdminPassword"]=false;await Apply("Groupes","save",group,"2");group["GroupeName"]="Administrador alterado";
    await Denied(async()=>{await Apply("Groupes","save",group,"1");},409,"Último perfil administrativo protegido");
    await Exec($"INSERT [{schema}].USER_RIGHT(GroupesID,ConfigSite,AdminPassword) VALUES(2,1,1),(2,1,1)");
    await Denied(async()=>{await Apply("Groupes","save",group,"1");},409,"Perfil administrativo ambíguo não libera remoção do último válido");
    await Exec($"DELETE [{schema}].USER_RIGHT WHERE GroupesID=2 AND ConfigSite=1 AND AdminPassword=1; UPDATE [{schema}].USERS SET GroupesID=2 WHERE Login='admin'");
    var external=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,"auditor"),new Claim("right","ConfigSite"),new Claim("right","AdminPassword")},"test"));
    await Denied(async()=>{await Apply("tabPage3","delete",id:"2",user:external);},409,"Último usuário administrativo válido protegido");
    await Exec($"UPDATE [{schema}].USERS SET GroupesID=1 WHERE Login='admin'");
    // Lubrificadores: RFID e ciclo de status.
    var lubricator=Defaults(ConfigurationSchema.Get("tabGreaseUser"));var lubricatorId=(await Apply("tabGreaseUser","create",lubricator))["id"]!.ToString();Check(Convert.ToString(await Scalar($"SELECT RFID FROM [{schema}].LUBRICATOR WHERE IdLubricator={lubricatorId}"))==(0x6000000000L+int.Parse(lubricatorId)).ToString("X10"),"Gerar RFID de lubrificador");
    lubricator["LubricatorName"]="Lubrificador editado";await Apply("tabGreaseUser","save",lubricator,lubricatorId);await Apply("tabGreaseUser","delete",id:lubricatorId);lubricator["Status"]="ACTIVATED";await Apply("tabGreaseUser","save",lubricator,lubricatorId);Check(Convert.ToString(await Scalar($"SELECT Status FROM [{schema}].LUBRICATOR WHERE IdLubricator={lubricatorId}"))=="ACTIVATED","Editar/desativar/reativar lubrificador");
    // Imagem: criação, leitura e remoção de tipo sem vínculos; tipo em uso é protegido.
    var image=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAusB9Y9Zl1sAAAAASUVORK5CYII=");
    var nippleId=(await Apply("tabPage5","create",new JsonObject{["ImgPath"]=""},image:Convert.ToBase64String(image)))["id"]!.ToString();Check((await store.ConfigurationImage(int.Parse(nippleId))).Bytes.SequenceEqual(image),"Upload e leitura de imagem");
    var imagePath=Convert.ToString(await Scalar($"SELECT ImgPath FROM [{schema}].NIPPLES WHERE NumNipple={nippleId}"));await Apply("tabPage5","save",new JsonObject{["ImgPath"]=imagePath},nippleId,image:Convert.ToBase64String(image));await Apply("tabPage5","delete",id:nippleId);Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].NIPPLES WHERE NumNipple={nippleId}"))==0,"Trocar imagem e remover associação");
    await Denied(async()=>{await Apply("tabPage5","delete",id:"1");},409,"Tipo usado por ponto protegido");
    // Módulo: valida a inserção da data como datetime, não string ISO com fuso.
    var module=Defaults(ConfigurationSchema.Get("tabPage6"));var moduleId=(await Apply("tabPage6","create",module))["id"]!.ToString();Check(await Scalar($"SELECT DateLastTransfert FROM [{schema}].MODULE WHERE IdModule={moduleId}") is DateTime,"Criar módulo com datetime válido");
    module["ModuleName"]="Modulo editado";await Apply("tabPage6","save",module,moduleId);await Apply("tabPage6","delete",id:moduleId);module["Statut"]="ACTIVATED";await Apply("tabPage6","save",module,moduleId);Check(Convert.ToString(await Scalar($"SELECT Statut FROM [{schema}].MODULE WHERE IdModule={moduleId}"))=="ACTIVATED","Editar/desativar/reativar módulo");
    // Lubrificante: criação, edição, status e substituição dos vínculos reais da fixture.
    var lubricant=Defaults(ConfigurationSchema.Get("tabPage4"));lubricant["LubricantName"]="Outra graxa";var lubricantId=(await Apply("tabPage4","create",lubricant))["id"]!.ToString();lubricant["LubricantDensity"]=0.8m;await Apply("tabPage4","save",lubricant,lubricantId);await Apply("tabPage4","delete",id:lubricantId);lubricant["LubricantStatus"]="ACTIVATED";await Apply("tabPage4","save",lubricant,lubricantId);Check(Convert.ToDecimal(await Scalar($"SELECT LubricantDensity FROM [{schema}].LUBRICANTS WHERE LubricantID={lubricantId}"))==0.8m,"CRUD/status/densidade do lubrificante");
    var tinyDensity=(JsonObject)lubricant.DeepClone();tinyDensity["LubricantDensity"]=0.001m;await Denied(async()=>{await Apply("tabPage4","save",tinyDensity,lubricantId);},400,"Densidade não pode arredondar para zero no banco");
    await Apply("tabPage1","convert",new JsonObject{["GreaseUnity"]="cm³"});Check(Convert.ToDecimal(await Scalar($"SELECT GreaseQuantity FROM [{schema}].TRANSPONDERS"))==11.11m,"Converter massa para volume");await Apply("tabPage1","convert",new JsonObject{["GreaseUnity"]="gr"});Check(Convert.ToDecimal(await Scalar($"SELECT GreaseQuantity FROM [{schema}].TRANSPONDERS"))==10m,"Converter volume para massa");
    // Exclusao definitiva: apenas fixtures, sem tocar nos cadastros reais.
    await Apply("tabPage6","remove",id:moduleId,preview:true);
    await Denied(async()=>{await Apply("tabPage4","remove",id:"1");},400,"Exclusao definitiva restrita a modulos");
    await Apply("tabPage6","delete",id:moduleId);
    await Exec($"INSERT [{schema}].HISTORY(NumSerieModule) VALUES ('2606282')");
    await Apply("tabPage6","remove",id:moduleId,preview:true);
    await Exec($"DELETE [{schema}].HISTORY WHERE NumSerieModule='2606282'; INSERT [{schema}].HISTORY_SEND_DATA(NumSerieModule) VALUES (2606282)");
    await Apply("tabPage6","remove",id:moduleId,preview:true);
    await Exec($"INSERT [{schema}].MODULE(ModuleName,NumSerie,Statut) VALUES ('Duplicado legado fixture','2606282','DISABLED')");
    var duplicateModuleId=Convert.ToString(await Scalar($"SELECT IdModule FROM [{schema}].MODULE WHERE ModuleName='Duplicado legado fixture'"))!;
    await Apply("tabPage6","remove",id:duplicateModuleId);
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].MODULE WHERE IdModule={duplicateModuleId}"))==0,"Duplicado legado pode ser excluido");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY_SEND_DATA WHERE NumSerieModule=2606282"))==1,"Excluir duplicado preserva a rota enviada");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].MODULE WHERE IdModule={moduleId}"))==1,"Excluir duplicado preserva outro cadastro da serie");
    await Apply("tabPage6","remove",id:moduleId,preview:true);
    await Exec($"DELETE [{schema}].HISTORY_SEND_DATA WHERE NumSerieModule=2606282");
    await Apply("tabPage6","remove",id:moduleId,preview:true);
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].MODULE WHERE IdModule={moduleId}"))==1,"Preview nao exclui modulo");
    var disposable=(JsonObject)module.DeepClone();disposable["ModuleName"]="Excluir fixture";disposable["NumSerie"]="987654321";disposable["Statut"]="ACTIVATED";
    var disposableId=(await Apply("tabPage6","create",disposable))["id"]!.ToString();
    await Exec($"INSERT [{schema}].HISTORY(NumSerieModule) VALUES ('987654321'); INSERT [{schema}].HISTORY_SEND_DATA(NumSerieModule) VALUES (987654321)");
    await Apply("tabPage6","remove",id:disposableId);
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY WHERE NumSerieModule='987654321'"))==1,"Exclusao de ultimo cadastro ativo preserva historico");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY_SEND_DATA WHERE NumSerieModule=987654321"))==1,"Exclusao de ultimo cadastro ativo preserva rota enviada");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].MODULE WHERE IdModule={disposableId}"))==0,"Exclusao remove apenas cadastro selecionado");
    await Apply("tabPage6","save",module,moduleId);
    lubricant["LubricantName"]="Substituta";await Apply("tabPage4","replace",lubricant,"1");var replacement=Convert.ToInt32(await Scalar($"SELECT LubricantID FROM [{schema}].LUBRICANTS WHERE LubricantName='Substituta'"));Check(Convert.ToInt32(await Scalar($"SELECT LubricantsID FROM [{schema}].TRANSPONDERS"))==replacement&&Convert.ToInt32(await Scalar($"SELECT IdLubrifiant FROM [{schema}].MODULE WHERE IdModule={moduleId}"))==replacement,"Substituição atualiza pontos e módulos");Check(Convert.ToString(await Scalar($"SELECT LubricantStatus FROM [{schema}].LUBRICANTS WHERE LubricantID=1"))=="DISABLED","Substituição desativa anterior");
    var anomaly=new JsonObject{["ErrorMsg"]="Anomalia fixture"};var anomalyId=(await Apply("tabPage7","create",anomaly))["id"]!.ToString();anomaly["ErrorMsg"]="Anomalia editada";await Apply("tabPage7","save",anomaly,anomalyId);await Apply("tabPage7","delete",id:anomalyId);Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].ERROR_MSG"))==0,"Criar/editar/remover anomalia");
    var beforePreview=(await Snapshot())["version"]!.ToString();general["Company"]="Nao persistir";await Apply("tabPage1","save",general,preview:true);Check((await Snapshot())["version"]!.ToString()==beforePreview,"Preview executa rollback");
    await Exec($"INSERT [{schema}].GROUP_TRANSPONDERS(Nom,ListeNumMachine,NumLubrifiant,EtatMachine,Status) VALUES('Fixture group','1',{replacement},'Stopped','ACTIVATED')");
    var recurrence=new RecurrenceRequest("Serie fixture","2027-01-01","monthly",1,3,[1],[1],UseConfiguration:true);
    var planned=JsonSerializer.SerializeToNode(await store.GenerateSql(recurrence,"fixture-operation", "tester",true))!;Check(planned["count"]!.GetValue<int>()==3,"Prévia SQL aplica configuração mensal F2");Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].SCHEDULES"))==0,"Prévia não grava ocorrências");
    await store.GenerateSql(recurrence,"fixture-operation","tester",false);Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].SCHEDULES"))==3,"Gerar ocorrências no SQL");Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].PERIODICITY"))==1,"Gravar PERIODICITY compatível com legado");
    var replay=JsonSerializer.SerializeToNode(await store.GenerateSql(recurrence,"fixture-operation","tester",false))!;Check(replay["replayed"]!.GetValue<bool>(),"Série SQL idempotente");
    await Denied(async()=>{await store.GenerateSql(recurrence,"fixture-other-key","tester",false);},409,"Série equivalente não duplica com outra chave");
    await Exec($"DELETE [{schema}].DATE_MODIF");await Apply("tabPage1","save",general);Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].DATE_MODIF WHERE IDDateModif=1"))==1,"Inicializar marcador de sincronização ausente ao salvar");
    foreach(var file in Directory.GetFiles(Path.Combine(scratch,"changes"),"config-*.json")){var audit=JsonNode.Parse(await File.ReadAllTextAsync(file))!;foreach(var u in audit["before"]!["USERS"]!.AsArray())Check(!u!.AsObject().ContainsKey("Password")&&!u.AsObject().ContainsKey("__credential"),"Auditoria sem credencial");}
    Console.WriteLine($"PASSOU: {count} verificações SQL isoladas; nove abas, CRUD, vínculos, perfis, imagem, conversão e rollback. Evidências: {scratch}");
}
finally
{
    if(created)
    {
        // Apenas objetos sob o identificador aleatório criado neste processo, nunca dbo.
        if(!schema.StartsWith("SLI_ConfigTest_",StringComparison.Ordinal)||schema.Length!=47)throw new Exception("Guard de limpeza de esquema falhou.");
        foreach(var table in tables.Reverse())await Exec($"IF OBJECT_ID('[{schema}].[{table}]','U') IS NOT NULL DROP TABLE [{schema}].[{table}]");
        await Exec($"DROP SCHEMA [{schema}]");Console.WriteLine("Esquema de teste removido; tabelas dbo preservadas.");
    }
}
