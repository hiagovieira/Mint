using System.Text.Json;
using System.Text.Json.Nodes;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("OK "+label);}
async Task Denied(Func<Task> task,int status,string label){try{await task();throw new Exception("Accepted "+label);}catch(ApiError e){Check(e.Status==status,label);}}
JsonObject Obj(object value)=>JsonSerializer.SerializeToNode(value)!.AsObject();
var root=Path.Combine(Path.GetTempPath(),"SLI-module-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
var requests=new List<string>();var listed=new HashSet<string>();bool incomplete=false,denyClear=false,malformed=false,missingRoute=false;int clearReads=0,insertFailure=0,clearFailure=0;string tag="A";
JsonNode Reply(string key,string state)=>new JsonObject{["result"]=new JsonObject{[key]=state}};
Task<JsonNode> Get(string path,int timeout){requests.Add(path);
    if(path=="users.api")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["UserQtd"]=listed.Count,["Users"]=new JsonArray(listed.Select(x=>(JsonNode)new JsonArray("User",x)).ToArray())}});
    if(path=="getdatas.api?route")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Route"]=new JsonArray(missingRoute?"OtherPoint":"Factory/Point")}});
    if(path.StartsWith("user.api")){if(!incomplete)listed.Add("6000000001");return Task.FromResult(Reply("User","Done"));}
    if(path=="getdatas.api?registers")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["RegisterQtd"]=malformed?1:0,["Registers"]=new JsonArray()}});
    if(path=="clearroute.api"){clearReads++;if(clearFailure==2)throw new ModuleHttpError(404);if(clearFailure==3)throw new ModuleHttpError(405);if(clearFailure==4)throw new ApiError(504,"indeterminate timeout");if(clearFailure==5)throw new ApiError(502,"indeterminate transport");if(clearFailure==6)throw new ModuleHttpError(500);return Task.FromResult(Reply("ClearRoutes",denyClear||clearFailure==1?"Error":"Done"));}
    if(path=="clearplant.api")return Task.FromResult(Reply("ClearPlant",denyClear?"Error":"Done"));
    if(path=="readtag.api"||path=="tag.api")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Tag"]="Detected",["uuid"]=tag}});
    if(path=="erasetag.api")return Task.FromResult(Reply("EraseTag","Started"));
    if(path.StartsWith("plant.api?")){if(insertFailure==2)throw new ModuleHttpError(404);if(insertFailure==3)throw new ModuleHttpError(405);if(insertFailure==4)throw new ApiError(504,"indeterminate timeout");if(insertFailure==5)throw new ApiError(502,"indeterminate transport");if(insertFailure==6)throw new ModuleHttpError(500);if(insertFailure==1)return Task.FromResult(Reply("Plant","NotSupported"));}
    foreach(var (prefix,key) in new[]{("plant.api?","Plant"),("lubrificant.api?","Lubrificant"),("machine.api?","Machine"),("component.api?","Component"),("point.api?","LubrificationPoint"),("route.api?","Route")})if(path.StartsWith(prefix))return Task.FromResult(Reply(key,"Done"));
    return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject()});
}
Task<JsonNode> Rpc(string method,JsonNode parameters,int id,int timeout){requests.Add("RPC:"+method+":"+parameters.ToJsonString());
    if(method=="get"){Check(parameters.ToJsonString()=="[\"NS_IOT\"]"&&id==2,"serial uses NS_IOT exact RPC");return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["NS_IOT"]=12345}});}
    if(method=="command"&&parameters[0]!.ToString()=="ClearUsers"){listed.Clear();return Task.FromResult(Reply("ClearUsers",denyClear?"Error":"Done"));}
    if(method=="command")return Task.FromResult(Reply("ClearRoutes",denyClear?"Error":"Done"));
    if(method=="insert"){Check(id==10&&parameters["Plant"] is JsonArray values&&values.Count==2&&values[0]!.ToString()=="Factory"&&values[1]!.ToString()==ModuleOperations.Uuid("Plant",1),"RPC insert exact legacy kind values and stable ID");return Task.FromResult(Reply("Plant","Done"));}
    if(method=="read")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["RegisterQtd"]=malformed?-1:0}});
    throw new Exception("Unexpected RPC");
}
var http=new ModuleGateway(Path.Combine(root,"Audit"),settingsPath:Path.Combine(root,"ip.txt"));var operations=new ModuleOperations(root,http,get:Get,rpc:Rpc,delay:_=>Task.CompletedTask);
await Denied(()=>http.Upload("192.168.25.35","test.ota",new byte[]{1},"ENVIAR FIRMWARE PARA 192.168.25.35","tester",()=>throw new ApiError(409,"USB guard")),409,"firmware maintenance guard runs before HTTP");
await Denied(()=>http.Reboot("192.168.25.35","REINICIAR MODULO 192.168.25.35","tester",()=>throw new ApiError(409,"USB guard")),409,"reboot maintenance guard runs before RPC");
await operations.SaveConnection(new JsonObject{["transport"]="Wi-Fi",["ip"]="192.168.25.35",["port"]="COM3",["baudRate"]=115200});
JsonObject Settings()=>Obj(operations.Settings());
JsonObject Payload()=>new(){["_connectionVersion"]=Settings()["connectionVersion"]!.DeepClone()};
string Phrase(string action)=>Settings()["confirmations"]![action]!.ToString();
Check(Settings()["target"]!.ToString()=="192.168.25.35","connection persisted privately");
await Denied(()=>operations.SaveConnection(new JsonObject{["transport"]="Wi-Fi",["baudRate"]="115200"}),400,"connection rejects string baud instead of 500");
Check(ModuleSerialGateway.EncodeCommand("route.api?uuid=A")=="route.api?uuid=A\r\n","USB current protocol preserves path query plus CRLF");
await Denied(()=>Task.FromResult(ModuleSerialGateway.EncodeCommand("route.api\r\nclearplant.api")),400,"USB rejects injected command lines");
Check(Obj(await operations.Read("serial"))["serial"]!.ToString()=="12345","serial true NS_IOT no constant");
requests.Clear();await Denied(()=>operations.Execute("clearPlant","wrong","tester",Payload()),400,"confirmation required");Check(requests.Count==0,"denied confirmation sends no command");
await Denied(()=>operations.Execute("clearPlant",Phrase("clearPlant"),"tester",new JsonObject()),428,"connection precondition required");
var stale=Payload();stale["_connectionVersion"]="old";await Denied(()=>operations.Execute("clearPlant",Phrase("clearPlant"),"tester",stale),412,"connection changed stops command");
var uuid=ModuleOperations.Uuid("Point",1);JsonObject Plan()=>new(){["_connectionVersion"]=Settings()["connectionVersion"]!.DeepClone(),["users"]=new JsonArray(new JsonObject{["uuid"]="6000000001",["name"]="Alice"}),["items"]=new JsonArray(new JsonObject{["kind"]="Plant",["id"]=10,["values"]=new JsonArray("Factory",ModuleOperations.Uuid("Plant",1))}),["routes"]=new JsonArray(new JsonObject{["uuid"]=uuid,["name"]="Point"})};
requests.Clear();var result=Obj(await operations.Execute("transfer",Phrase("transfer"),"tester",Plan()));Check(result["confirmed"]!.GetValue<bool>()&&result["serial"]!.ToString()=="12345","transfer fully confirmed returns actual serial");
int userIndex=requests.FindIndex(x=>x.StartsWith("user.api")),plantIndex=requests.FindIndex(x=>x.StartsWith("plant.api")),clearIndex=requests.IndexOf("clearroute.api"),routeIndex=requests.FindIndex(x=>x.StartsWith("route.api"));Check(userIndex>=0&&userIndex<plantIndex&&plantIndex<clearIndex&&clearIndex<routeIndex,"users before base before clear before route");
Check(requests.Skip(userIndex+1).Take(plantIndex-userIndex-1).Count(x=>x=="users.api")>=2,"users listing confirmed before base transfer");
missingRoute=true;await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",Plan()),502,"Done without final route membership is not complete");missingRoute=false;
listed.Clear();incomplete=true;requests.Clear();await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",Plan()),504,"unconfirmed user aborts load");Check(!requests.Any(x=>x.StartsWith("plant.api")||x.StartsWith("route.api")||x=="clearroute.api"),"unconfirmed user prevents base and clear and route");incomplete=false;
denyClear=true;await Denied(()=>operations.Execute("clearPlant",Phrase("clearPlant"),"tester",Payload()),502,"clear plant no Done cannot succeed");await Denied(()=>operations.Execute("clearUsers",Phrase("clearUsers"),"tester",Payload()),502,"clear users no Done cannot succeed");denyClear=false;
listed.Add("old");Check(Obj(await operations.Execute("clearUsers",Phrase("clearUsers"),"tester",Payload()))["confirmed"]!.GetValue<bool>(),"persistent clear users plus two empty list confirmations");
var wrongSerial=Plan();wrongSerial["expectedSerial"]="999999";requests.Clear();await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",wrongSerial),409,"Selected serial mismatch stops transfer before writes");Check(!requests.Any(x=>x.StartsWith("plant.api")||x.StartsWith("user.api")||x=="clearroute.api"),"Wrong serial never sends physical writes");
var preview=Obj(await operations.Read("readTag"));var erase=Payload();erase["expectedTag"]=preview["expectedTag"]!.DeepClone();tag="B";requests.Clear();await Denied(()=>operations.Execute("eraseTag",Phrase("eraseTag"),"tester",erase),412,"changed tag blocked");Check(!requests.Contains("erasetag.api"),"different tag never erased");tag="A";
var accepted=Obj(await operations.Execute("eraseTag",Phrase("eraseTag"),"tester",erase));Check(accepted["accepted"]!.GetValue<bool>()&&!accepted["confirmed"]!.GetValue<bool>(),"erase Started not falsely reported Done");
malformed=true;await Denied(()=>operations.Read("registers"),502,"malformed download count never silently accepted");malformed=false;
for(int mode=1;mode<=3;mode++){insertFailure=mode;requests.Clear();Check(Obj(await operations.Execute("transfer",Phrase("transfer"),"tester",Plan()))["confirmed"]!.GetValue<bool>(),"GET insert refusal or HTTP404/405 falls back RPC "+mode);Check(requests.Count(x=>x.StartsWith("RPC:insert:"))==1,"one RPC insert no duplicate "+mode);}insertFailure=0;
for(int mode=4;mode<=6;mode++){insertFailure=mode;requests.Clear();await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",Plan()),mode==4?504:502,"GET insert timeout transport or HTTP500 is indeterminate "+mode);Check(!requests.Any(x=>x.StartsWith("RPC:insert:")),"no RPC insert after indeterminate GET "+mode);}insertFailure=0;
for(int mode=1;mode<=3;mode++){clearFailure=mode;requests.Clear();Check(Obj(await operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()))["confirmed"]!.GetValue<bool>(),"clear routes semantic or HTTP404/405 falls back RPC "+mode);Check(requests.Count(x=>x.StartsWith("RPC:command:"))==1,"one RPC clear no duplicate "+mode);}clearFailure=0;
for(int mode=4;mode<=6;mode++){clearFailure=mode;requests.Clear();await Denied(()=>operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()),mode==4?504:502,"GET clear timeout transport or HTTP500 is indeterminate "+mode);Check(!requests.Any(x=>x.StartsWith("RPC:command:")),"no RPC clear after indeterminate GET "+mode);}clearFailure=0;
var http404=new ModuleGateway(Path.Combine(root,"Audit"),new FixedStatusHandler(404),Path.Combine(root,"fake-ip.txt"));try{await http404.Send("192.168.25.35","plant.api",HttpMethod.Get);throw new Exception("HTTP404 accepted");}catch(ModuleHttpError e){Check(e.HttpStatus==404&&e.Status==502,"gateway preserves original HTTP status for typed fallback");}
await operations.SaveConnection(new JsonObject{["transport"]="USB",["ip"]="192.168.25.35",["port"]="COM3",["baudRate"]=115200});requests.Clear();await Denied(()=>operations.Read("serial"),502,"USB without identity reports unsupported firmware, not a fictitious serial");Check(requests.SequenceEqual(new[]{"getdatas.api"}),"USB serial reads getdatas only, never RPC");requests.Clear();await Denied(()=>operations.Execute("clearUsers",Phrase("clearUsers"),"tester",Payload()),409,"USB persistent clear users blocked");Check(requests.Count==0,"USB unsupported RPC operations send nothing");
Check(ModuleOperations.UsbSerial(JsonNode.Parse("{\"result\":{\"NS_IOT\":2606282}}")!)=="2606282","USB reads actual NS_IOT");
Check(ModuleOperations.UsbSerial(JsonNode.Parse("{\"result\":{\"serial\":\"12345\"}}")!)=="12345","USB accepts explicit serial field");
await Denied(()=>Task.FromResult(ModuleOperations.UsbSerial(JsonNode.Parse("{\"result\":{\"serial\":123,\"NS_IOT\":456}}")!)),502,"USB conflicting identities rejected");
await Denied(()=>Task.FromResult(ModuleOperations.UsbSerial(JsonNode.Parse("{\"result\":{\"Users\":[{\"serial\":123}]}}")!)),502,"USB never mistakes user/record serial for device identity");
requests.Clear();var usbIdentity=Obj(await operations.Identify("USB","192.168.25.71","COM3",115200));
Check(usbIdentity["connected"]!.GetValue<bool>()&&!usbIdentity["serialVerified"]!.GetValue<bool>()&&usbIdentity["serial"]==null,"USB responds without serial: connected, unverified, no invented number");
Check(requests.SequenceEqual(new[]{"getdatas.api"}),"USB identification uses only known read command");
var usbVerified=new ModuleOperations(Path.Combine(root,"usb-verified"),http,get:(p,t)=>Task.FromResult(JsonNode.Parse("{\"result\":{\"NS_IOT\":12345}}")!));
var verifiedIdentity=Obj(await usbVerified.Identify("USB","192.168.25.71","COM3",115200));
Check(verifiedIdentity["connected"]!.GetValue<bool>()&&verifiedIdentity["serialVerified"]!.GetValue<bool>()&&verifiedIdentity["serial"]!.ToString()=="12345","USB exposed serial is verified");
var usbError=new ModuleOperations(Path.Combine(root,"usb-error"),http,get:(p,t)=>Task.FromResult(JsonNode.Parse("{\"error\":{\"code\":-1}}")!));
await Denied(()=>usbError.Identify("USB","192.168.25.71","COM3",115200),502,"USB error response never confirms connection");
requests.Clear();var beforeIdentity=Settings().ToJsonString();Check(Obj(await operations.Identify("Wi-Fi","192.168.25.71","",115200))["serial"]!.ToString()=="12345","draft Wi-Fi identity uses true NS_IOT");Check(beforeIdentity==Settings().ToJsonString(),"draft identity does not save/change active connection");Check(requests.Count==1&&requests[0].StartsWith("RPC:get:"),"identity sends read command only");
clearFailure=2;requests.Clear();await Denied(()=>operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()),409,"USB does not fall back to Wi-Fi RPC on missing GET endpoint");Check(!requests.Any(x=>x.StartsWith("RPC:")),"USB fallback never silently selects Wi-Fi");clearFailure=0;
var downloaded=Obj(await operations.Read("registers"));Check(downloaded["serial"]==null&&downloaded["records"] is JsonArray,"USB download never invents serial");
Check(ModuleOperations.Text(new string('x',40)).Length==31,"legacy firmware text bound31");Check(ModuleOperations.UserId(2,"bad")=="6000000002","legacy user RFID generation");
var selectionData=new Dictionary<string,List<JsonObject>>{
 ["SCHEDULES"]=[new(){["PlanningID"]=9,["Status"]="ACTIVATED",["GroupTransponderID"]="4;",["Comment"]="Route comment"}],
 ["TRANSPONDERS"]=[new(){["TransponderID"]=1,["Status"]="ACTIVATED",["RoadsID"]=4,["ComponentID"]=2,["LubricantsID"]=3},new(){["TransponderID"]=2,["Status"]="ACTIVATED",["RoadsID"]=5},new(){["TransponderID"]=3,["Status"]="DISABLED",["RoadsID"]=4}],
 ["COMPONENTS"]=[new(){["ComponentID"]=2,["MachineryID"]=7,["ComponentName"]="Equipment"}],
 ["MACHINERY"]=[new(){["MachineID"]=7,["MachineName"]="Line"}],
 ["LUBRICANTS"]=[new(){["LubricantID"]=3,["LubricantName"]="Grease",["LubricantDensity"]=0.9m}],
 ["GROUP_TRANSPONDERS"]=[new(){["NumGroupTransponder"]=4,["Nom"]="Group"}]
};
var selectedPlan=SqlReadStore.ModuleSelection(selectionData,9);
Check(selectedPlan["items"]!.AsArray().Count==1,"legacy transfer selection excludes inactive and out-of-group points");
Check(selectedPlan["items"]![0]!["lineName"]!.ToString()=="Line"&&selectedPlan["items"]![0]!["machineName"]!.ToString()=="Equipment","transfer grid resolves actual hierarchy names");
Check(selectedPlan["planning"]!["Comment"]!.ToString()=="Route comment","planning comment preserved");
selectionData["SCHEDULES"][0]["GroupTransponderID"]="";
Check(SqlReadStore.ModuleSelection(selectionData,9)["items"]!.AsArray().Count==0,"empty planning groups never expose all plant points");
// USB monitor: all presence/protocol interactions below are simulated.
var monitorTime=DateTimeOffset.UtcNow;var monitorConfig=new UsbMonitorConfig("USB","COM6","v1");
string[] monitorPorts=[];int monitorReads=0;int monitorError=0;
var monitor=new UsbModuleMonitor(()=>monitorConfig,()=>monitorPorts,_=>{monitorReads++;if(monitorError!=0)throw new ApiError(monitorError,"Simulated handshake error");return Task.CompletedTask;},()=>monitorTime);
Check((await monitor.Poll()).State=="disconnected"&&monitorReads==0,"absent USB never opens port");
monitorPorts=["COM6"];Check((await monitor.Poll()).State=="connected"&&monitorReads==1,"USB arrival requires successful protocol handshake");
await monitor.Poll();Check(monitorReads==1,"connected presence polling never repeatedly opens port");
monitorPorts=[];Check((await monitor.Poll()).State=="disconnected","USB removal detected");
monitorPorts=["COM6"];monitorError=502;Check((await monitor.Poll()).State=="unrecognized","COM presence alone never means module recognized");
var failedReads=monitorReads;await monitor.Poll();Check(monitorReads==failedReads,"failed probe retries throttled");
monitorTime=monitorTime.AddSeconds(16);monitorError=409;Check((await monitor.Poll()).State=="waiting","occupied operation defers recognition");
monitorTime=monitorTime.AddSeconds(4);monitorError=0;Check((await monitor.Poll()).State=="connected","recognition retries after operation completes");
monitorConfig=new("Wi-Fi","COM6","v2");var wifiReads=monitorReads;Check((await monitor.Poll()).State=="disabled"&&monitorReads==wifiReads,"Wi-Fi configuration never auto probes USB");
monitorConfig=new("USB","COM6","v3");Check((await monitor.Poll()).State=="connected"&&monitorReads==wifiReads+1,"configuration change requires new recognition");
Console.WriteLine($"Passed {checks} module checks; only fake transports used. Scratch: {root}");
sealed class FixedStatusHandler(int status):HttpMessageHandler{protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)=>Task.FromResult(new HttpResponseMessage((System.Net.HttpStatusCode)status){Content=new StringContent("not supported")});}
