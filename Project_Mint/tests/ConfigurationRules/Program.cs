using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
if(args.Contains("--catalog")){Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(ConfigurationSchema.Tabs,new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)));return;}
int count=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);count++;}
JsonObject Defaults(ConfigurationTab t)
{
    var row=new JsonObject();foreach(var f in t.Fields.Where(f=>f.Type!="readonly"))row[f.Name]=f.Type switch
    {"boolean"=>JsonValue.Create(true),"integer"=>JsonValue.Create(f.Min??1),"numeric-string"=>JsonValue.Create("1"),"decimal"=>JsonValue.Create(0.9m),"days"=>JsonValue.Create("1;2;3;4;5"),"two-days"=>JsonValue.Create("2;4"),"day"=>JsonValue.Create("1"),_=>JsonValue.Create(f.Options?.Split('|')[0].Split('=')[0]??"Teste")};return row;
}
void Invalid(ConfigurationTab t,JsonObject values,string label,bool create=false){try{ConfigurationSchema.Validate(t,values,create);throw new Exception("Aceitou: "+label);}catch(ApiError e){Check(e.Status==400,label);}}
Check(ConfigurationSchema.Tabs.Length==9,"Nove abas");
foreach(var t in ConfigurationSchema.Tabs)
{
    var valid=Defaults(t);ConfigurationSchema.Validate(t,valid,true);count++;
    Check(t.Fields.Select(f=>f.Name).Distinct().Count()==t.Fields.Length,"Sem campos duplicados: "+t.Id);
    valid["SQL"]="DROP";Invalid(t,valid,"Campos extras bloqueados: "+t.Id);
    foreach(var f in t.Fields.Where(f=>f.Required)){var missing=Defaults(t);missing.Remove(f.Name);Invalid(t,missing,"Obrigatorio: "+f.Name);}
    foreach(var f in t.Fields.Where(f=>f.Type=="boolean")){var invalid=Defaults(t);invalid[f.Name]="true";Invalid(t,invalid,"Booleano tipado: "+f.Name);}
}
var general=ConfigurationSchema.Get("tabPage1");
foreach(var (name,value) in new[]{("TimeOutLogOut",-1),("TimeOutLogOut",7201),("TimeOutModule",-1),("TimeOutModule",256),("NivMsgSecurite",3)}){var v=Defaults(general);v[name]=value;Invalid(general,v,"Limite: "+name);}
var planning=ConfigurationSchema.Get("tabPage2");
foreach(var (name,value) in new[]{("Quotidiennement","1;1"),("Quotidiennement","8"),("Quotidiennement","01"),("Quotidiennement","1;;2"),("Quotidiennement","1;"),("Hebdo","1;2"),("DeuxHebdo","1"),("DeuxHebdo","1;2;3"),("Mensuel_Annuel","0"),("WeekMensuel_Annuel","5")}){var v=Defaults(planning);v[name]=value;Invalid(planning,v,"Dia invalido: "+name);}
var users=ConfigurationSchema.Get("tabPage3");var user=Defaults(users);user["Password"]="";Invalid(users,user,"Criacao sem senha",true);var unchanged=ConfigurationSchema.Validate(users,user,false);Check(!unchanged.ContainsKey("Password"),"Senha vazia preserva credencial existente");
var longLogin=Defaults(users);longLogin["Login"]=new string('a',201);Invalid(users,longLogin,"Login respeita limite da autenticação");
var lub=ConfigurationSchema.Get("tabPage4");foreach(var density in new[]{"0","-1","10000","NaN","1,2","0.001","0.901"}){var v=Defaults(lub);v["LubricantDensity"]=density;Invalid(lub,v,"Densidade: "+density);}
foreach(var bad in new JsonNode[]{new JsonObject{["campo"]="texto"},new JsonArray(1,2),JsonValue.Create(true)!,JsonValue.Create(123)!}){var v=Defaults(users);v["Login"]=bad;Invalid(users,v,"Texto tipado");}
Check(ConfigurationSchema.ConvertQuantity(1.005m,1m,"gr")==1m,"Arredondamento par inferior");
Check(ConfigurationSchema.ConvertQuantity(1.015m,1m,"gr")==1.02m,"Arredondamento par superior");
Check(ConfigurationSchema.ConvertQuantity(10m,0.8m,"cm³")==12.5m,"Conversao volume");
Check(ConfigurationSchema.ConvertQuantity(10m,0.8m,"gr")==8m,"Conversao massa");
try{ConfigurationSchema.ConvertQuantity(9999999999999999m,2m,"gr");throw new Exception("Overflow SQL aceito");}catch(ApiError e){Check(e.Status==400,"Limite decimal(18,2) na conversão");}
foreach(var path in new[]{"/api/configuration","/api/configuration/action","/api/configuration/image/1"})
{
    var c=new DefaultHttpContext();c.Request.Path=path;c.Request.Method="GET";
    try{LegacyPermissions.Demand(c);throw new Exception("ConfigSite ausente aceito");}catch(ApiError e){Check(e.Status==403,"ConfigSite exigido: "+path);}
    c.User=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim("right","ConfigSite")},"test"));LegacyPermissions.Demand(c);count++;
}
Console.WriteLine($"PASSOU: {count} verificações das configurações, tipos, limites e permissões.");
