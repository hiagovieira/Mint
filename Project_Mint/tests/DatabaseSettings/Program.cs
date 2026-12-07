using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;

if(args.Contains("--verify-saved-connection")){
    var configured=new SqlReadStore(Path.Combine(Directory.GetCurrentDirectory(),"web"));
    var status=JsonSerializer.SerializeToNode(await configured.Status())!;
    if(status["connected"]?.GetValue<bool>()!=true)throw new Exception("Conexão protegida não confirmada.");
    Console.WriteLine("PASS conexão SQL protegida confirmada com SELECT de metadados, sem alterar dados ou credenciais.");
    return;
}
var root=Path.Combine(Path.GetTempPath(),"mint-database-settings-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
foreach(var name in new[]{"MINT_SQL_CONNECTION_STRING","MINT_SQL_USE_LEGACY_CONFIG","MINT_WEB_DATA_DIR"})Environment.SetEnvironmentVariable(name,null);
Environment.SetEnvironmentVariable("MINT_WEB_DATA_DIR",root);
var checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var store=new SqlReadStore(root);
JsonObject Body()=>new(){["server"]="example.invalid,1433",["database"]="SLI",["integratedSecurity"]=false,["user"]="tester",["password"]="secret;not=an-option"};
var body=Body();var connection=store.BuildDatabaseConnection(body);var built=new SqlConnectionStringBuilder(connection);
Check(built.Password=="secret;not=an-option"&&built.InitialCatalog=="SLI","Builder escapes credentials");Check(built.Encrypt==SqlConnectionEncryptOption.Mandatory&&!built.TrustServerCertificate,"New targets validate TLS");
foreach(var key in new[]{"server","database","password"}){var invalid=Body();invalid[key]="";try{store.BuildDatabaseConnection(invalid);throw new Exception("Accepted missing "+key);}catch(ApiError e){Check(e.Status==400,"Reject blank "+key);}}
var unknown=Body();unknown["connectionString"]="unsafe";try{store.BuildDatabaseConnection(unknown);throw new Exception("Unknown accepted");}catch(ApiError e){Check(e.Status==400,"Reject arbitrary options");}
var context=new DefaultHttpContext();context.Request.Path="/api/database/connection";context.User=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim("right","ConfigSite")},"test"));try{AccessPolicy.Demand(context);throw new Exception("Non-admin accepted");}catch(ApiError e){Check(e.Status==403,"Only administrator can configure connection");}
context.User=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim("right","ConfigSite"),new Claim("right","AdminPassword")},"test"));AccessPolicy.Demand(context);checks++;
if(OperatingSystem.IsWindows()){
 var file=Path.Combine(root,"database-connection.protected");await File.WriteAllBytesAsync(file,ProtectedData.Protect(Encoding.UTF8.GetBytes(connection),null,DataProtectionScope.CurrentUser));
 Check(!Encoding.UTF8.GetString(await File.ReadAllBytesAsync(file)).Contains(built.Password),"No plaintext password on disk");
 var loaded=new SqlReadStore(root);Check(loaded.Configured&&loaded.ConfigurationSource=="web-settings","Saved connection loaded on restart");
 var metadata=JsonSerializer.Serialize(loaded.DatabaseSettings());Check(!metadata.Contains(built.Password)&&!metadata.Contains("\"password\""),"GET never exposes password");Check(!JsonNode.Parse(metadata)!["restartRequired"]!.GetValue<bool>(),"Restart clears pending state");
 body["password"]="";Check(new SqlConnectionStringBuilder(loaded.BuildDatabaseConnection(body)).Password==built.Password,"Blank preserves password for same destination");body["server"]="another.invalid";try{loaded.BuildDatabaseConnection(body);throw new Exception("Password reused across servers");}catch(ApiError e){Check(e.Status==400,"No password reuse across destinations");}
}
Console.WriteLine($"PASS {checks} database configuration checks. No SQL connections. Isolated files: {root}");
