using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Claims;
// Explicit test-fixture provisioning only; this utility is not shipped with the SLI.
if(args.Length>=5&&args[0]=="--seed-client"){
 var dataDirectory=Path.GetFullPath(args[1]);var install=args[2];var keyPath=Path.GetFullPath(args[3]);using var rsa=RSA.Create(3072);
 Directory.CreateDirectory(Path.GetDirectoryName(keyPath)!);File.WriteAllText(keyPath,rsa.ExportSubjectPublicKeyInfoPem());
 var keyId=Convert.ToHexString(SHA256.HashData(rsa.ExportSubjectPublicKeyInfo()))[..16];var issued=DateTimeOffset.UtcNow;
 var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);var g=new ModuleLicensing.Grant("vija.sli.license.v1","VIJA",keyId,"synthetic-http-fixture","synthetic-customer",install,args[4..],issued,issued,issued.AddDays(30),30,1,["sli.module.operations"]);
 var payload=Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(g,json));var envelope=new ModuleLicensing.Envelope("RSA-PSS-SHA256",keyId,payload,Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(payload),HashAlgorithmName.SHA256,RSASignaturePadding.Pss)));
 using var seedClient=new ModuleLicensing(dataDirectory,install,keyPath);seedClient.Import(JsonSerializer.Serialize(envelope,json));Console.WriteLine("Seeded isolated synthetic licensing fixture.");return;
}
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("OK "+label);checks++;}
void Denied(Action action,string label){try{action();throw new Exception("Accepted: "+label);}catch(ApiError){Check(true,label);}}
async Task DeniedAsync(Func<Task> action,string label){try{await action();throw new Exception("Accepted: "+label);}catch(ApiError){Check(true,label);}}
var root=Path.Combine(Path.GetTempPath(),"mint-licenses-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
var installation=Guid.NewGuid().ToString();var keyFile=Path.Combine(root,"issuer.pem");var now=DateTimeOffset.UtcNow;
var issuerDir=Path.Combine(root,"issuer");Directory.CreateDirectory(issuerDir);
using var issuer=new Registry(issuerDir,DataProtectionProvider.Create(new DirectoryInfo(Path.Combine(root,"issuer-keys"))));
var customer=await issuer.AddCustomer(new CustomerInput("Synthetic licensing test"),"test");
await issuer.AddDevice(new DeviceInput(customer.Id,"12345"),"test");
var license=await issuer.AddLicense(new LicenseInput(customer.Id,installation,["12345"],DateOnly.FromDateTime(now.UtcDateTime.AddDays(60)).ToString("yyyy-MM-dd"),5),"test");
string Envelope(object value)=>JsonSerializer.Serialize(value,Registry.Json);
var original=Envelope(await issuer.Envelope(license.Id));
var clientDir=Path.Combine(root,"client");var client=new ModuleLicensing(clientDir,installation,keyFile,()=>now);
Check(!client.Access().Active,"Whole system blocked with no license or trusted key");
foreach(var (path,method) in new[]{("/api/session","GET"),("/api/session/login","POST"),("/api/session/logout","POST"),("/api/session/activity","POST"),("/api/licensing","GET"),("/api/licensing/import","POST")})Check(ModuleLicensing.RecoveryRequest(path,method),"Recovery remains available: "+method+" "+path);
foreach(var (path,method) in new[]{("/api/summary","GET"),("/api/catalog","GET"),("/api/module/reports/dashboard","GET"),("/api/tracking/events","POST"),("/api/database/connection","GET"),("/api/runtime","GET"),("/api/licensing/anything","GET"),("/api/licensing/import","GET"),("/api/session","PUT")})Check(!ModuleLicensing.RecoveryRequest(path,method),"Whole-system policy covers: "+method+" "+path);
Denied(()=>client.Import(original),"Missing trusted issuer blocks import");
File.WriteAllText(keyFile,issuer.PublicKey);now=DateTimeOffset.UtcNow;
client.Import(original);client.Demand("12345");Check(true,"Actual VIJA issuer file imports and authorizes physical serial");
Check(client.Access().Active&&client.Access().ValidUntil!=null,"Valid signed license unlocks system");
client.DemandRegistration(new JsonObject{["NumSerie"]="12345"});Check(true,"Licensed serial can be registered");
Denied(()=>client.DemandRegistration(new JsonObject{["NumSerie"]="99999"}),"Another module cannot use the licensed serial grant for registration");
Denied(()=>client.DemandRegistration(new JsonObject()),"Missing serial cannot be registered");
try{client.Demand("99999");throw new Exception("Unlicensed module accepted");}catch(ApiError e){Check(e.Message.StartsWith("Esse módulo não tem licença válida."),"Specific unlicensed-module message");}
Denied(()=>client.Demand("99999"),"Unlicensed serial denied");
var altered=JsonNode.Parse(original)!.AsObject();altered["payload"]=Convert.ToBase64String(Encoding.UTF8.GetBytes("{}"));Denied(()=>client.Import(altered.ToJsonString()),"Altered signed payload denied");
Denied(()=>client.Import("{}"),"Missing fields denied");Denied(()=>client.Import("not-json"),"Malformed JSON denied");
var other=new ModuleLicensing(Path.Combine(root,"wrong-installation"),Guid.NewGuid().ToString(),keyFile,()=>now);Denied(()=>other.Import(original),"Wrong installation denied");
using(var fake=RSA.Create(3072)){File.WriteAllText(Path.Combine(root,"fake.pem"),fake.ExportSubjectPublicKeyInfoPem());var wrong=new ModuleLicensing(Path.Combine(root,"wrong-key"),installation,Path.Combine(root,"fake.pem"),()=>now);Denied(()=>wrong.Import(original),"Different pinned issuer denied");}
try{using var duplicate=new ModuleLicensing(clientDir,installation,keyFile);throw new Exception("Duplicate accepted");}catch(IOException){Check(true,"Second process cannot overwrite licensing state");}
client.Dispose();client=new ModuleLicensing(clientDir,installation,keyFile,()=>now);client.Demand("12345");Check(true,"Protected license survives restart");
var revision=await issuer.Revalidate(license.Id,1,"test");Check(revision.Revision==2&&revision.ExpiresOn==license.ExpiresOn,"Revalidation increments revision without extending commercial expiry");
now=DateTimeOffset.UtcNow;var renewed=Envelope(await issuer.Envelope(license.Id));client.Import(renewed);Denied(()=>client.Import(original),"Revision downgrade denied");
var second=await issuer.AddCustomer(new CustomerInput("Other synthetic customer"),"test");await issuer.AddDevice(new DeviceInput(second.Id,"67890"),"test");var secondLicense=await issuer.AddLicense(new LicenseInput(second.Id,installation,["67890"],DateOnly.FromDateTime(now.UtcDateTime.AddDays(30)).ToString("yyyy-MM-dd"),5),"test");now=DateTimeOffset.UtcNow;var secondFile=Envelope(await issuer.Envelope(secondLicense.Id));Denied(()=>client.Import(secondFile),"Another customer cannot take over installation");
var expiryClient=new ModuleLicensing(Path.Combine(root,"expiry-client"),installation,keyFile,()=>now);expiryClient.Import(renewed);
now=now.AddDays(6);Denied(()=>expiryClient.Demand("12345"),"Offline window blocks new operation before commercial expiry");Denied(()=>expiryClient.Import(renewed),"Old file cannot reset offline window");
Check(!expiryClient.Access().Active,"Offline expiry blocks entire system, not only modules");
now=DateTimeOffset.UtcNow;Denied(()=>expiryClient.Demand("12345"),"Rollback after denied expired operation cannot revive license");
now=DateTimeOffset.UtcNow;client.Demand("12345");now=now.AddDays(-1);Denied(()=>client.Demand("12345"),"Server clock rollback denied");now=DateTimeOffset.UtcNow;
// Physical mutation test: fake firmware handlers only, no COM/network/module access.
var mutations=0;var physicalSerial="99999";Task<JsonNode> Get(string path,int timeout){if(path=="clearplant.api"){mutations++;return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["ClearPlant"]="Done"}});}var key=path switch{"getdatas.api"=>"LubrificationPoint","getdatas.api?route"=>"Route","getdatas.api?lubrificant"=>"Lubrificant",_=>throw new Exception("Unexpected physical path "+path)};return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{[key]=new JsonArray()}});}
Task<JsonNode> Rpc(string method,JsonNode parameters,int id,int timeout)=>Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["NS_IOT"]=physicalSerial}});
var opsRoot=Path.Combine(root,"operations");var gateway=new ModuleGateway(Path.Combine(root,"audit"),settingsPath:Path.Combine(root,"ip.txt"));
var ops=new ModuleOperations(opsRoot,gateway,get:Get,rpc:Rpc,licenseGuard:client.Demand);
await ops.SaveConnection(new JsonObject{["transport"]="Wi-Fi",["ip"]="192.168.25.35",["port"]="",["baudRate"]=115200});
var version=JsonSerializer.SerializeToNode(ops.Settings())!["connectionVersion"]!.ToString();
await DeniedAsync(()=>ops.Execute("clearPlant","LIMPAR PLANTA EM 192.168.25.35","test",new JsonObject{["_connectionVersion"]=version}),"Unlicensed physical serial blocked at execution gate");Check(mutations==0,"No physical mutation when licensing fails");
await ops.Read("serial");Check(true,"Read-only diagnostics remain available without module license");
await ops.Identify("Wi-Fi","192.168.25.35","",115200);Check(true,"Read-only identity remains available without registration license");
Check(mutations==0,"Module identification and reads never mutate hardware");
physicalSerial="12345";await ops.Execute("clearPlant","LIMPAR PLANTA EM 192.168.25.35","test",new JsonObject{["_connectionVersion"]=version});Check(mutations==1,"Licensed physical serial permits confirmed operation through fake transport");
await ops.Read("serial");await ops.Identify("Wi-Fi","192.168.25.35","",115200);Check(true,"Licensed module can be identified and read");
await DeniedAsync(()=>gateway.Reboot("192.168.25.35","REINICIAR MODULO 192.168.25.35","test",licenseGuard:()=>throw new ApiError(403,"No license")),"Maintenance license gate runs before network");
await DeniedAsync(()=>gateway.Upload("192.168.25.35","test.ota",[1],"ENVIAR FIRMWARE PARA 192.168.25.35","test",licenseGuard:()=>throw new ApiError(403,"No license")),"Firmware license gate runs before network");
var usbRoot=Path.Combine(root,"usb-no-identity");var usbOps=new ModuleOperations(usbRoot,gateway,get:(p,t)=>Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject()}),licenseGuard:client.Demand);
await usbOps.SaveConnection(new JsonObject{["transport"]="USB",["ip"]="192.168.25.35",["port"]="COM3",["baudRate"]=115200});
var usbVersion=JsonSerializer.SerializeToNode(usbOps.Settings())!["connectionVersion"]!.ToString();await DeniedAsync(()=>usbOps.Execute("clearPlant","LIMPAR PLANTA EM USB COM3","test",new JsonObject{["_connectionVersion"]=usbVersion}),"USB without firmware identity cannot authorize mutation");
var administrator=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim("right","ConfigSite"),new Claim("right","AdminPassword")},"test"));AccessPolicy.DemandDatabaseConnection(administrator);Check(true,"Administrator rights authorize licensing settings");Denied(()=>AccessPolicy.DemandDatabaseConnection(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim("right","ConfigSite")},"test"))),"Configuration right alone cannot administer licenses");
// Correctly signed but semantically invalid claims must also be rejected.
using(var signer=RSA.Create(3072)){
 var semanticKey=Path.Combine(root,"semantic.pem");File.WriteAllText(semanticKey,signer.ExportSubjectPublicKeyInfoPem());var kid=Convert.ToHexString(SHA256.HashData(signer.ExportSubjectPublicKeyInfo()))[..16];
 var semantic=new ModuleLicensing(Path.Combine(root,"semantic"),installation,semanticKey,()=>now);var opts=new JsonSerializerOptions(JsonSerializerDefaults.Web);
 var basis=JsonSerializer.Deserialize<ModuleLicensing.Grant>(Convert.FromBase64String(JsonNode.Parse(renewed)!["payload"]!.ToString()),opts)! with{KeyId=kid};
 string Signed(ModuleLicensing.Grant g){var payload=Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(g,opts));return JsonSerializer.Serialize(new ModuleLicensing.Envelope("RSA-PSS-SHA256",kid,payload,Convert.ToBase64String(signer.SignData(Encoding.UTF8.GetBytes(payload),HashAlgorithmName.SHA256,RSASignaturePadding.Pss))),opts);}
 foreach(var (g,label) in new[]{(basis with{Schema="other"},"Unsupported schema"),(basis with{Issuer="other"},"Unexpected issuer"),(basis with{Features=[]},"Missing operational feature"),(basis with{Serials=["12345","12345"]},"Duplicate serials"),(basis with{OfflineDays=0},"Invalid offline duration"),(basis with{Revision=0},"Invalid revision"),(basis with{ExpiresAt=now,NotBefore=now.AddDays(-1),IssuedAt=now.AddDays(-1)},"Commercial expiry"),(basis with{IssuedAt=now.AddDays(1),NotBefore=now.AddDays(1)},"Not yet valid"),(basis with{KeyId="OTHER"},"Payload key identifier mismatch")})Denied(()=>semantic.Import(Signed(g)),label);
 semantic.Import(Signed(basis));Denied(()=>semantic.Import(Signed(basis with{Serials=["99999"]})),"Conflicting same revision denied");
}
var publicStatus=JsonSerializer.SerializeToNode(client.Status())!;Check(publicStatus["installationId"]!.ToString()==installation,"Status supplies stable installation id");
client.Dispose();File.WriteAllText(Path.Combine(clientDir,"licenses.protected"),"tampered");var corrupted=new ModuleLicensing(clientDir,installation,keyFile,()=>now);Denied(()=>corrupted.Demand("12345"),"Corrupted protected state fails closed");
Console.WriteLine($"PASS {checks} licensing checks; all fixtures isolated, no hardware or customer database. {root}");
