using System.Text.Json;
using System.Text.Json.Nodes;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("OK "+label);}
async Task Denied(Func<Task> task,int status,string label){try{await task();throw new Exception("Accepted "+label);}catch(ApiError e){Check(e.Status==status,label);}}
JsonObject Obj(object value)=>JsonSerializer.SerializeToNode(value)!.AsObject();
var root=Path.Combine(Path.GetTempPath(),"SLI-module-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
if(args.Contains("--sync-loaded-route=2606284")){
    var path=Path.GetFullPath("web/App_Data/RouteTracking");var id="127f1e91-cb55-462f-897c-cb9da941e4e2";
    var evidence=Path.GetFullPath(Path.Combine("output","communication-validation","loaded-route-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss'Z'")));Directory.CreateDirectory(evidence);
    File.Copy(Path.Combine(path,"sqlserver",id+".json"),Path.Combine(evidence,"run-before.json"));
    var scope=await new ModuleOperations(root).ReadLoadedRouteWifi("192.168.25.71","2606284");
    var view=await new RouteTracking(path).SynchronizeModuleRoute("sqlserver",id,scope);
    await File.WriteAllTextAsync(Path.Combine(evidence,"module-route.json"),scope.ToJsonString());
    Console.WriteLine(new JsonObject{["moduleWrites"]=false,["serial"]=view["serial"]?.DeepClone(),["scope"]=view["moduleRoute"]?.DeepClone(),["points"]=new JsonArray(view["points"]!.AsArray().Select(p=>(JsonNode?)new JsonObject{["id"]=p!["pointId"]?.DeepClone(),["name"]=p["name"]?.DeepClone()}).ToArray()),["evidence"]=evidence}.ToJsonString());return;
}
if(args.Contains("--physical-wifi-route=2606284")){
    var physical=new ModuleOperations(root);
    var evidence=Path.GetFullPath(Path.Combine("output","communication-validation","wifi-bridge-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss'Z'")));
    Directory.CreateDirectory(evidence);
    var probe=Obj(await physical.ReadRouteWifi("192.168.25.71","2606284",true));
    var reading=Obj(await physical.ReadRouteWifi("192.168.25.71","2606284"));
    await File.WriteAllTextAsync(Path.Combine(evidence,"probe.json"),probe.ToJsonString());
    await File.WriteAllTextAsync(Path.Combine(evidence,"reading.json"),reading.ToJsonString());
    Console.WriteLine(new JsonObject{["readOnly"]=true,["serial"]=reading["serial"]?.DeepClone(),["records"]=reading["total"]?.DeepClone(),["moduleStatusSupported"]=reading["moduleStatus"]!=null,["evidence"]=evidence}.ToJsonString());return;
}
// Explicit local-maintenance workflow: preserve history and use normal enrollment.
if(args.Contains("--authorized-rebind-phone=2606284")){
    var content=Path.GetFullPath("web/App_Data");
    var tracking=new RouteTracking(Path.Combine(content,"RouteTracking"));
    var pairings=new PhonePairings(Path.Combine(content,"PhonePairings"),tracking.SystemId);
    var oldRun=await tracking.Get("sqlserver","7728b0af-c326-487f-94d7-a0d566fbb180");
    var nextRun=await tracking.Get("sqlserver","127f1e91-cb55-462f-897c-cb9da941e4e2");
    if(oldRun["serial"]?.ToString()!="2606282"||nextRun["serial"]?.ToString()!="2606284")throw new Exception("Unexpected route identities; no enrollment changed");
    await new ModuleOperations(root).ReadRouteWifi("192.168.25.71","2606284",true);
    if(await pairings.ModuleStatus("sqlserver",nextRun)!=null)throw new Exception("Target already has an enrolled phone; no enrollment changed");
    var backup=Path.GetFullPath(Path.Combine("output","hardware-backups","phone-rebind-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss'Z'")));
    Directory.CreateDirectory(backup);
    foreach(var module in new[]{"1","2002"})File.Copy(Path.Combine(content,"PhonePairings","sqlserver",module+".json"),Path.Combine(backup,"pairing-"+module+".json"));
    await pairings.Revoke("sqlserver",oldRun,oldRun["actor"]!.ToString());await tracking.DetachPhone("sqlserver",1);
    await pairings.SaveConnection("sqlserver",nextRun,nextRun["actor"]!.ToString(),new JsonObject{["moduleIp"]="192.168.25.71",["mode"]="server"});
    var issued=await pairings.Issue("sqlserver",nextRun,nextRun["actor"]!.ToString());
    Console.WriteLine(issued.ToJsonString());Console.WriteLine("Enrollment backup: "+backup);return;
}
// Bench-only destructive test. Never part of the suite. Requires explicit operator approval.
// Exercises the production gateway/cleanup implementation, not HTTP authentication or SQL licensing.
if(args.Contains("--authorized-clear-routes-usb=COM6")){
    var contentRoot=Path.GetFullPath("web");
    var evidence=Path.GetFullPath(Path.Combine("output","hardware-backups","clearroutes-authorized-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss'Z'")));
    Directory.CreateDirectory(evidence);
    var serialGateway=new ModuleSerialGateway();var before=new Dictionary<string,JsonNode>();
    var paths=new Dictionary<string,string>{{"plant","getdatas.api"},{"route","getdatas.api?route"},{"users","users.api"},{"registers","getdatas.api?registers"},{"lubricants","getdatas.api?lubrificant"}};
    foreach(var pair in paths){
        var response=await serialGateway.Request("COM6",115200,pair.Value,15000);
        if(response["error"]!=null||response["result"] is not JsonObject)throw new Exception("Invalid backup "+pair.Key);
        before[pair.Key]=response;await File.WriteAllTextAsync(Path.Combine(evidence,"before-"+pair.Key+".json"),response.ToJsonString());
    }
    if(before["route"]["result"]?["Route"] is not JsonArray||before["plant"]["result"]?["LubrificationPoint"] is not JsonArray||before["users"]["result"]?["Users"] is not JsonArray||before["registers"]["result"]?["Registers"] is not JsonArray)throw new Exception("Incomplete backup; no erase sent");
    var connectionPath=Path.Combine(contentRoot,"App_Data","module-connection.json");
    var connection=JsonNode.Parse(await File.ReadAllTextAsync(connectionPath))!.AsObject();
    await File.WriteAllTextAsync(Path.Combine(evidence,"connection-before.json"),connection.ToJsonString());
    connection["transport"]="USB";connection["port"]="COM6";connection["baudRate"]=115200;
    var physical=new ModuleOperations(contentRoot,usb:serialGateway);
    await physical.SaveConnection(connection);var settings=Obj(physical.Settings());
    Console.WriteLine("SENDING ONCE: clearroute.api on USB COM6. Only route deletion authorized.");
    var erased=await physical.Execute("clearRoutes",settings["confirmations"]!["clearRoutes"]!.ToString(),"operator-authorized-bench-test",new JsonObject{["_connectionVersion"]=settings["connectionVersion"]!.DeepClone()});
    await File.WriteAllTextAsync(Path.Combine(evidence,"cleanup-result.json"),JsonSerializer.Serialize(erased));
    var checksAfter=new JsonObject();
    foreach(var pair in paths){
        var response=await serialGateway.Request("COM6",115200,pair.Value,15000);
        await File.WriteAllTextAsync(Path.Combine(evidence,"after-"+pair.Key+".json"),response.ToJsonString());
        checksAfter[pair.Key]=pair.Key=="route"?response["result"]?["Route"] is JsonArray route&&route.Count==0:JsonNode.DeepEquals(before[pair.Key]["result"],response["result"]);
    }
    var report=new JsonObject{["command"]="clearroute.api",["target"]="USB COM6",["beforeRouteCount"]=before["route"]["result"]!["Route"]!.AsArray().Count,["checksAfter"]=checksAfter,["persistenceAfterRestartVerified"]=false,["httpAuthenticationAndLicenseValidationTested"]=false};
    await File.WriteAllTextAsync(Path.Combine(evidence,"summary.json"),report.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine(report.ToJsonString());Console.WriteLine("Evidence: "+evidence);
    if(checksAfter.Any(x=>x.Value?.GetValue<bool>()!=true))throw new Exception("Post-cleanup verification failed. No automatic retry.");
    return;
}
// Explicit opt-in: real gateways, isolated settings, read-only fixed action list.
if(args.Contains("--physical-readonly")){
    var evidence=Path.GetFullPath(Path.Combine("output","communication-validation","gateway-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")));
    Directory.CreateDirectory(evidence);
    var physicalHttp=new ModuleGateway(Path.Combine(root,"Audit"),settingsPath:Path.Combine(root,"ip.txt"));
    var physical=new ModuleOperations(root,physicalHttp);
    var results=new JsonArray();
    foreach(var transport in new[]{"USB","Wi-Fi"}){
        await physical.SaveConnection(new JsonObject{["transport"]=transport,["ip"]="192.168.25.71",["port"]="COM6",["baudRate"]=115200});
        foreach(var action in new[]{"probe","data","route","users","registers","identify"}){
            var timer=System.Diagnostics.Stopwatch.StartNew();
            try{
                var response=action=="identify"?await physical.Identify(transport,"192.168.25.71","COM6",115200):await physical.Read(action);
                await File.WriteAllTextAsync(Path.Combine(evidence,transport.Replace("-","")+"-"+action+".json"),JsonSerializer.Serialize(response));
                results.Add(new JsonObject{["transport"]=transport,["action"]=action,["status"]="pass",["milliseconds"]=timer.ElapsedMilliseconds});
            }catch(ApiError e){results.Add(new JsonObject{["transport"]=transport,["action"]=action,["status"]="fail",["httpStatus"]=e.Status,["message"]=e.Message});break;}
        }
    }
    await File.WriteAllTextAsync(Path.Combine(evidence,"summary.json"),new JsonObject{["readOnly"]=true,["physicalWritesPerformed"]=false,["results"]=results}.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine(results.ToJsonString());Console.WriteLine("Evidence: "+evidence);
    return;
}
var requests=new List<string>();var listed=new HashSet<string>();bool incomplete=false,denyClear=false,malformed=false,missingRoute=false,missingPlant=false,routeCleared=false,plantCleared=false,clearReadbackFailure=false;int clearReads=0,insertFailure=0,clearFailure=0;string tag="A";JsonNode? bulkStatus=null;
JsonNode Reply(string key,string state)=>new JsonObject{["result"]=new JsonObject{[key]=state}};
Task<JsonNode> Get(string path,int timeout){requests.Add(path);
    if(path=="getdatas.api")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["LubrificationPoint"]=missingPlant||plantCleared&&!clearReadbackFailure?new JsonArray():new JsonArray(new JsonArray("Factory/Point",ModuleOperations.Uuid("Point",1)),new JsonArray("Factory/Other",ModuleOperations.Uuid("Point",2)))}});
    if(path=="getdatas.api?lubrificant")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Lubrificant"]=plantCleared?new JsonArray():new JsonArray(new JsonArray("Grease",1,0))}});
    if(path=="users.api")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["UserQtd"]=listed.Count,["Users"]=new JsonArray(listed.Select(x=>(JsonNode)new JsonArray("User",x)).ToArray())}});
    if(path=="getdatas.api?route")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Route"]=routeCleared&&!clearReadbackFailure?new JsonArray():new JsonArray(missingRoute?"OtherPoint":"Factory/Point")}});
    if(path.StartsWith("user.api")){if(!incomplete)listed.Add("6000000001");return Task.FromResult(Reply("User","Done"));}
    if(path=="getdatas.api?registers")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["RegisterQtd"]=malformed?1:0,["Registers"]=new JsonArray(),["ModuleStatus"]=bulkStatus?.DeepClone(),["NS_IOT"]=bulkStatus?["serial"]?.DeepClone()}});
    if(path=="clearroute.api"){clearReads++;if(clearFailure==2)throw new ModuleHttpError(404);if(clearFailure==3)throw new ModuleHttpError(405);if(clearFailure==4)throw new ApiError(504,"indeterminate timeout");if(clearFailure==5)throw new ApiError(502,"indeterminate transport");if(clearFailure==6)throw new ModuleHttpError(500);if(clearFailure==7)return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["ClearRoutes"]="Fail",["Code"]=-2}});if(clearFailure==8)return Task.FromResult(Reply("ClearRoutes","Error"));if(!denyClear&&clearFailure!=1)routeCleared=true;return Task.FromResult(Reply("ClearRoutes",denyClear?"Error":clearFailure==1?"NotSupported":"Done"));}
    if(path=="clearplant.api"){if(!denyClear)plantCleared=routeCleared=true;return Task.FromResult(Reply("ClearPlant",denyClear?"Error":"Done"));}
    if(path=="readtag.api"||path=="tag.api")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Tag"]="Detected",["uuid"]=tag}});
    if(path=="erasetag.api")return Task.FromResult(Reply("EraseTag","Started"));
    if(path.StartsWith("plant.api?")){if(insertFailure==2)throw new ModuleHttpError(404);if(insertFailure==3)throw new ModuleHttpError(405);if(insertFailure==4)throw new ApiError(504,"indeterminate timeout");if(insertFailure==5)throw new ApiError(502,"indeterminate transport");if(insertFailure==6)throw new ModuleHttpError(500);if(insertFailure==7)return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Plant"]="Fail",["Code"]=-2}});if(insertFailure==8)return Task.FromResult(Reply("Plant","Error"));if(insertFailure==1)return Task.FromResult(Reply("Plant","NotSupported"));}
    foreach(var (prefix,key) in new[]{("plant.api?","Plant"),("lubrificant.api?","Lubrificant"),("machine.api?","Machine"),("component.api?","Component"),("point.api?","LubrificationPoint"),("route.api?","Route")})if(path.StartsWith(prefix)){if(key=="Route")routeCleared=false;if(key=="Plant")plantCleared=false;return Task.FromResult(Reply(key,"Done"));}
    return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject()});
}
Task<JsonNode> Rpc(string method,JsonNode parameters,int id,int timeout){requests.Add("RPC:"+method+":"+parameters.ToJsonString());
    if(method=="get"){Check(parameters.ToJsonString()=="[\"NS_IOT\"]"&&id==2,"serial uses NS_IOT exact RPC");return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["NS_IOT"]=12345}});}
    if(method=="command"&&parameters[0]!.ToString()=="ClearUsers"){listed.Clear();return Task.FromResult(Reply("ClearUsers",denyClear?"Error":"Done"));}
    if(method=="command"){if(!denyClear)routeCleared=true;return Task.FromResult(Reply("ClearRoutes",denyClear?"Error":"Done"));}
    if(method=="insert"){Check(id==10&&parameters["Plant"] is JsonArray values&&values.Count==2&&values[0]!.ToString()=="Factory"&&values[1]!.ToString()==ModuleOperations.Uuid("Plant",1),"RPC insert exact legacy kind values and stable ID");return Task.FromResult(Reply("Plant","Done"));}
    if(method=="read")return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["RegisterQtd"]=malformed?-1:0}});
    throw new Exception("Unexpected RPC");
}
var routePlant=JsonNode.Parse("[[\"Factory/Line/Area/DS EN\",\"50000000-0000-4000-8000-000000000005\"],[\"Factory/Line/Area/DS SA\",\"50000000-0000-4000-8000-000000000007\"],[\"Factory/Line/Area/WS EN\",\"50000000-0000-4000-8000-000000000006\"]]")!.AsArray();
var resolvedRoute=ModuleOperations.ResolveRouteUuids(new JsonArray("Factory/Line/Area/WS EN","Factory/Line/Area/DS EN"),routePlant);
Check(resolvedRoute.Count==2&&resolvedRoute[0]!.ToString().EndsWith("000006")&&resolvedRoute[1]!.ToString().EndsWith("000005"),"Physical route full paths resolve exact UUID subset and preserve order");
Check(ModuleOperations.ResolveRouteUuids(new JsonArray(),routePlant).Count==0,"Empty module route never falls back to all plant points");
foreach(var badRoute in new[]{new JsonArray("DS EN"),new JsonArray("Factory/Line/Area/DS EN","Factory/Line/Area/DS EN")})await Denied(()=>Task.FromResult(ModuleOperations.ResolveRouteUuids(badRoute,routePlant)),502,"Reject suffix matching and duplicate physical route points");
var ambiguousRouteCatalog=(JsonArray)routePlant.DeepClone();ambiguousRouteCatalog.Add(new JsonArray("Factory/Line/Area/DS EN","50000000-0000-4000-8000-000000000099"));
await Denied(()=>Task.FromResult(ModuleOperations.ResolveRouteUuids(new JsonArray("Factory/Line/Area/DS EN"),ambiguousRouteCatalog)),502,"Duplicate full path cannot identify module route point");
var http=new ModuleGateway(Path.Combine(root,"Audit"),settingsPath:Path.Combine(root,"ip.txt"));var operations=new ModuleOperations(root,http,get:Get,rpc:Rpc,delay:_=>Task.CompletedTask);
var wifiScoped=Obj(await operations.ReadRouteWifi("192.168.25.35","12345"));
Check(wifiScoped["serial"]?.ToString()=="12345"&&wifiScoped["records"] is JsonArray,"Route-scoped Wi-Fi bridge uses verified serial and read-only protocol");
requests.Clear();await Denied(()=>operations.ReadRouteWifi("192.168.25.35","99999"),412,"Wi-Fi bridge rejects identity mismatch before reading route records");
Check(requests.Count==1&&requests[0].StartsWith("RPC:get:"),"Wrong route identity sends only physical serial query, no records or writes");
requests.Clear();Check(Obj(await operations.ReadRouteWifi("192.168.25.35","12345",true))["connected"]!.GetValue<bool>(),"Route-scoped probe confirms physical module identity");
foreach(var invalidIp in new[]{"127.0.0.1","8.8.8.8","192.168.1.0","192.168.1.255","::1","host.invalid"})await Denied(()=>Task.FromResult(ModuleGateway.ValidateIp(invalidIp)),400,"Reject invalid/non-private module target "+invalidIp);
var framedPayload=new JsonObject{["result"]=new JsonObject{["Route"]=new JsonArray(),["name"]="ç { } [ ] \\\""}}.ToJsonString();
var framed="noise\r\n"+framedPayload;int frameIndex=0;
Check(ModuleSerialGateway.ReadJson(_=>frameIndex<framed.Length?framed[frameIndex++]:-1,1000)==framedPayload,"USB framing handles noise, Unicode, nested arrays and escaped quotes");
await Denied(()=>Task.FromResult(ModuleSerialGateway.ReadJson(_=>throw new TimeoutException(),100)),504,"USB incomplete response times out");
var oversized="{\"result\":{}}";int sizeIndex=0;await Denied(()=>Task.FromResult(ModuleSerialGateway.ReadJson(_=>oversized[sizeIndex++],100,4)),502,"USB framing enforces response size bound");
var malformedFrame="{broken}";int malformedIndex=0;await Denied(()=>Task.FromResult(ModuleSerialGateway.ReadJson(_=>malformedFrame[malformedIndex++],100)),502,"USB malformed JSON is rejected");
var diagnosticHttp=new ModuleGateway(Path.Combine(root,"http-probe"),new JsonReplyHandler("{\"result\":{\"Users\":[{\"serial\":999}]}}",request=>Check(request.Version==System.Net.HttpVersion.Version10&&request.Headers.ConnectionClose==true&&request.RequestUri!.AbsolutePath=="/getdatas.api","HTTP compatibility uses version 1.0 and closes connection")),Path.Combine(root,"http-probe-ip.txt"));
var noDeviceIdentity=Obj(await diagnosticHttp.Probe("192.168.25.35"));
Check(noDeviceIdentity["serial"]==null&&!noDeviceIdentity.ContainsKey("legacyIdentifier"),"Diagnostic never invents a legacy serial or reads identity from user records");
var identifiedHttp=new ModuleGateway(Path.Combine(root,"http-identity"),new JsonReplyHandler("{\"result\":{\"NS_IOT\":12345}}"),Path.Combine(root,"http-identity-ip.txt"));
Check(Obj(await identifiedHttp.Probe("192.168.25.35"))["serial"]!.ToString()=="12345","HTTP diagnostic accepts explicit physical NS_IOT");
var invalidHttp=new ModuleGateway(Path.Combine(root,"http-invalid"),new JsonReplyHandler("{\"error\":{\"code\":1}}"),Path.Combine(root,"http-invalid-ip.txt"));
await Denied(()=>invalidHttp.Probe("192.168.25.35"),502,"HTTP diagnostic rejects device error responses");
foreach(var readOnly in new[]{true,false}){
    var timeoutGateway=new ModuleGateway(Path.Combine(root,"http-timeout"),new FailureReplyHandler(true));
    try{await timeoutGateway.Send("192.168.25.71","rpc.api",HttpMethod.Post,readOnly:readOnly);throw new Exception("Timeout accepted");}
    catch(ApiError e){Check(e.Status==504&&(readOnly?e.Message.Contains("consulta de leitura")&&e.Message.Contains("192.168.25.71")&&!e.Message.Contains("indeterminado"):e.Message.Contains("indeterminado")),"Timeout distinguishes read query from uncertain write "+readOnly);}
    var interruptedGateway=new ModuleGateway(Path.Combine(root,"http-interrupted"),new FailureReplyHandler(false));
    try{await interruptedGateway.Send("192.168.25.71","getdatas.api",HttpMethod.Get,readOnly:readOnly);throw new Exception("Interrupted response accepted");}
    catch(ApiError e){Check(e.Status==502&&(readOnly?e.Message.Contains("resposta de leitura"):e.Message.Contains("indeterminado")),"Interrupted I/O returns structured transport error "+readOnly);}
}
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
foreach(var badId in new JsonNode?[]{JsonValue.Create(999),null}){
    var rpcAttempts=0;var wrongRpcId=new ModuleOperations(root,http,rpc:(method,parameters,id,timeout)=>{rpcAttempts++;return Task.FromResult<JsonNode>(new JsonObject{["id"]=badId?.DeepClone(),["result"]=new JsonObject{["NS_IOT"]=12345}});});
    await Denied(()=>wrongRpcId.Identify("Wi-Fi","192.168.25.35","",115200),502,"explicit wrong/null RPC response id is rejected");
    Check(rpcAttempts==1,"RPC correlation failure never triggers an automatic retry");
}
requests.Clear();await Denied(()=>operations.Execute("clearPlant","wrong","tester",Payload()),400,"confirmation required");Check(requests.Count==0,"denied confirmation sends no command");
await Denied(()=>operations.Execute("clearPlant",Phrase("clearPlant"),"tester",new JsonObject()),428,"connection precondition required");
var stale=Payload();stale["_connectionVersion"]="old";await Denied(()=>operations.Execute("clearPlant",Phrase("clearPlant"),"tester",stale),412,"connection changed stops command");
var uuid=ModuleOperations.Uuid("Point",1);JsonObject Plan()=>new(){["_connectionVersion"]=Settings()["connectionVersion"]!.DeepClone(),["users"]=new JsonArray(new JsonObject{["uuid"]="6000000001",["name"]="Alice"}),["items"]=new JsonArray(new JsonObject{["kind"]="Plant",["id"]=10,["values"]=new JsonArray("Factory",ModuleOperations.Uuid("Plant",1))}),["routes"]=new JsonArray(new JsonObject{["uuid"]=uuid,["name"]="Point"})};
var transferProgress=new List<ModuleTransferProgress>();
requests.Clear();var result=Obj(await operations.Execute("transfer",Phrase("transfer"),"tester",Plan(),transferProgress.Add));Check(result["confirmed"]!.GetValue<bool>()&&result["serial"]!.ToString()=="12345","transfer fully confirmed returns actual serial");
Check(transferProgress[0].Completed==0&&transferProgress[0].Total==9,"progress starts with exact confirmed-work total");
Check(transferProgress.Zip(transferProgress.Skip(1)).All(p=>p.First.Completed<=p.Second.Completed),"progress is monotonic");
Check(transferProgress[^1].Completed==8&&transferProgress[^1].Stage=="metadata"&&transferProgress.All(p=>p.Percent<100),"device progress reserves final step for API metadata completion");
Check(transferProgress.Any(p=>p.Stage=="verification")&&transferProgress.Any(p=>p.Stage=="routes"&&p.Message.Contains("1 de 1")),"route progress reports actual confirmations and readback");
Check(new ModuleTransferProgress("completed",8,8,"Done","completed").Percent==100,"only completed status reaches 100 percent");
int userIndex=requests.FindIndex(x=>x.StartsWith("user.api")),plantIndex=requests.FindIndex(x=>x.StartsWith("plant.api")),clearIndex=requests.IndexOf("clearroute.api"),routeIndex=requests.FindIndex(x=>x.StartsWith("route.api"));Check(userIndex>=0&&userIndex<plantIndex&&plantIndex<clearIndex&&clearIndex<routeIndex,"users before base before clear before route");
Check(requests.Skip(userIndex+1).Take(plantIndex-userIndex-1).Count(x=>x=="users.api")>=2,"users listing confirmed before base transfer");
transferProgress.Clear();missingRoute=true;await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",Plan(),transferProgress.Add),502,"Done without final route membership is not complete");missingRoute=false;
Check(transferProgress[^1].Stage=="verification"&&transferProgress[^1].Completed==7&&transferProgress.All(p=>p.Percent<100),"failed readback never advances final verification or claims completion");
var fullPlantPlan=Plan();
foreach(var id in new[]{1,2})fullPlantPlan["items"]!.AsArray().Add(new JsonObject{["kind"]="LubrificationPoint",["id"]=3000+id,["values"]=new JsonArray("Point "+id,ModuleOperations.Uuid("Point",id),ModuleOperations.Uuid("Lubrificant",1),ModuleOperations.Uuid("Component",id),10,35)});
requests.Clear();var fullPlantResult=Obj(await operations.Execute("transfer",Phrase("transfer"),"tester",fullPlantPlan));
Check(fullPlantResult["plantPoints"]!.GetValue<int>()==2&&fullPlantResult["routes"]!.GetValue<int>()==1,"plant confirms all points while route remains only scheduled selection");
Check(requests.Count(p=>p.StartsWith("point.api?"))==2&&requests.Count(p=>p.StartsWith("route.api?"))==1,"transport sends complete plant separately from selected route");
missingPlant=true;requests.Clear();await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",fullPlantPlan),502,"missing plant readback blocks route replacement");missingPlant=false;
Check(!requests.Contains("clearroute.api")&&!requests.Any(p=>p.StartsWith("route.api?")),"unconfirmed plant never clears or replaces existing route");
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
for(int mode=7;mode<=8;mode++){
    insertFailure=mode;requests.Clear();await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",Plan()),502,"firmware insert Fail/Error never authorizes RPC retry "+mode);
    Check(!requests.Any(p=>p.StartsWith("RPC:insert:")),"no RPC insert after firmware refusal "+mode);
    clearFailure=mode;requests.Clear();await Denied(()=>operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()),502,"firmware clear Fail/Error never authorizes RPC retry "+mode);
    Check(!requests.Any(p=>p.StartsWith("RPC:command:")),"no RPC clear after firmware refusal "+mode);
}insertFailure=clearFailure=0;

clearReadbackFailure=true;requests.Clear();
await Denied(()=>operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()),502,"ClearRoutes Done with nonempty readback cannot report confirmed");
Check(requests.Count(p=>p=="clearroute.api")==1&&!requests.Any(p=>p.StartsWith("RPC:")),"failed clear-route readback never repeats the erase or invokes RPC");
requests.Clear();await Denied(()=>operations.Execute("transfer",Phrase("transfer"),"tester",Plan()),502,"transfer stops when route clearing is not confirmed empty");
Check(!requests.Any(p=>p.StartsWith("route.api?")),"unverified empty route prevents new route insertion");
requests.Clear();await Denied(()=>operations.Execute("clearPlant",Phrase("clearPlant"),"tester",Payload()),502,"ClearPlant Done with points still present is not complete");
Check(requests.Count(p=>p=="clearplant.api")==1&&!requests.Any(p=>p.StartsWith("RPC:")),"failed plant readback never repeats the erase or invokes RPC");
clearReadbackFailure=false;requests.Clear();
var clearedPlant=Obj(await operations.Execute("clearPlant",Phrase("clearPlant"),"tester",Payload()));
Check(clearedPlant["verifiedEmpty"]!.GetValue<bool>()&&!clearedPlant["persistenceVerified"]!.GetValue<bool>(),"plant success distinguishes empty readback from persistence after reboot");
Check(new[]{"getdatas.api","getdatas.api?lubrificant","getdatas.api?route"}.All(requests.Contains)&&!requests.Contains("erasetag.api")&&!requests.Contains("clearroute.api"),"plant clear checks points, lubricants and route without extra destructive commands");
var clearedRoute=Obj(await operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()));
Check(clearedRoute["verifiedEmpty"]!.GetValue<bool>()&&!clearedRoute["persistenceVerified"]!.GetValue<bool>(),"route success distinguishes empty readback from persistence after reboot");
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
var invalidIdentity=new ModuleOperations(root,http,get:(p,t)=>Task.FromResult(JsonNode.Parse("{\"result\":{\"NS_IOT\":123,\"serial\":456}}")!));
await Denied(()=>invalidIdentity.Identify("USB","192.168.25.71","COM3",115200),502,"Conflicting USB identity is an error, not an unsupported firmware result");
Check(Obj(await operations.Read("probe"))["connected"]!.GetValue<bool>(),"Connection probe validates native route response");
foreach(var badProbe in new[]{"{\"result\":{}}","{\"error\":{\"code\":1}}","{\"result\":{\"Route\":\"Fail\"}}"}){
    var wrongDevice=new ModuleOperations(root,http,get:(p,t)=>Task.FromResult(JsonNode.Parse(badProbe)!));
    await Denied(()=>wrongDevice.Read("probe"),502,"Arbitrary JSON never proves module connection");
    await Denied(()=>wrongDevice.Identify("USB","192.168.25.71","COM3",115200),502,"USB identity rejects arbitrary JSON without catalogue or physical serial");
}
var blockedRoot=Path.Combine(root,"blocked-cleanup");int blockedCommands=0;
var blockedCleanup=new ModuleOperations(blockedRoot,http,get:(p,t)=>{blockedCommands++;throw new Exception("No native erase permitted");},rpc:(m,p,i,t)=>{blockedCommands++;Check(m=="get","Only identity read before blocked cleanup");throw new ApiError(504,"Identity read timed out");},licenseGuard:_=>{});
await blockedCleanup.SaveConnection(new JsonObject{["transport"]="Wi-Fi",["ip"]="192.168.25.71",["port"]="COM3",["baudRate"]=115200});
var blockedSettings=Obj(blockedCleanup.Settings());
foreach(var action in new[]{"clearRoutes","clearPlant","clearUsers","eraseTag"}){
    try{await blockedCleanup.Execute(action,blockedSettings["confirmations"]![action]!.ToString(),"tester",new JsonObject{["_connectionVersion"]=blockedSettings["connectionVersion"]!.DeepClone()});throw new Exception("Cleanup accepted without identity");}
    catch(ApiError e){Check(e.Status==504&&e.Message.Contains("Limpeza não iniciada")&&e.Message.Contains("Nenhum comando de apagamento"),"Identity timeout reports cleanup never started: "+action);}
}
Check(blockedCommands==4,"Blocked cleanup sent only four identity queries, no erases or retries");
Check(Directory.GetFiles(Path.Combine(blockedRoot,"App_Data","Audit")).Select(File.ReadAllText).All(x=>x.Contains("blocked-before-write")),"Blocked cleanup is audited separately from an indeterminate erase");
int identityLicenseChecks=0;
void DenyIdentityLicense(string serial){identityLicenseChecks++;throw new ApiError(403,"Unlicensed module");}
var unlicensedUsb=new ModuleOperations(Path.Combine(root,"unlicensed-usb"),http,get:Get,licenseGuard:DenyIdentityLicense);
var unlicensedUsbIdentity=Obj(await unlicensedUsb.Identify("USB","192.168.25.71","COM3",115200));
Check(unlicensedUsbIdentity["connected"]!.GetValue<bool>()&&!unlicensedUsbIdentity["serialVerified"]!.GetValue<bool>(),"USB without serial remains connected without license popup");
var unlicensedWifi=new ModuleOperations(Path.Combine(root,"unlicensed-wifi"),http,rpc:Rpc,licenseGuard:DenyIdentityLicense);
Check(Obj(await unlicensedWifi.Identify("Wi-Fi","192.168.25.71","",115200))["serial"]!.ToString()=="12345","Wi-Fi identity remains readable without registration license");
Check(identityLicenseChecks==0,"Automatic identification never validates registration licensing");
JsonNode? usbIdentityResponse=null;bool associationLicensed=true;string? checkedAssociation=null;
var associationOperations=new ModuleOperations(root,http,
    get:(path,timeout)=>{if(path=="getdatas.api"&&usbIdentityResponse!=null){requests.Add(path);return Task.FromResult(usbIdentityResponse.DeepClone());}return Get(path,timeout);},
    rpc:Rpc,delay:_=>Task.CompletedTask,licenseGuard:serial=>{checkedAssociation=serial;if(!associationLicensed)throw new ApiError(403,"Unlicensed selection");});
JsonObject AssociationPlan(){var p=Plan();p["expectedSerial"]="12345";p["_allowUsbSerialAssociation"]=true;return p;}
requests.Clear();var associated=Obj(await associationOperations.Execute("transfer",Phrase("transfer"),"tester",AssociationPlan()));
Check(associated["confirmed"]!.GetValue<bool>()&&associated["serial"]==null&&checkedAssociation=="12345","USB missing identity uses licensed selected registration without claiming physical serial");
var noAssociation=AssociationPlan();noAssociation.Remove("_allowUsbSerialAssociation");requests.Clear();
await Denied(()=>associationOperations.Execute("transfer",Phrase("transfer"),"tester",noAssociation),502,"USB missing serial requires explicit server association");
Check(requests.SequenceEqual(new[]{"getdatas.api"}),"Missing association never writes hardware");
associationLicensed=false;requests.Clear();await Denied(()=>associationOperations.Execute("transfer",Phrase("transfer"),"tester",AssociationPlan()),403,"Manual USB association still requires valid license");
Check(requests.SequenceEqual(new[]{"getdatas.api"}),"Unlicensed association never writes hardware");associationLicensed=true;
usbIdentityResponse=JsonNode.Parse("{\"result\":{\"NS_IOT\":99999}}");requests.Clear();
await Denied(()=>associationOperations.Execute("transfer",Phrase("transfer"),"tester",AssociationPlan()),412,"USB reported different serial never falls back to selected registration");
Check(requests.SequenceEqual(new[]{"getdatas.api"}),"Physical identity mismatch never writes hardware");
usbIdentityResponse=JsonNode.Parse("{\"result\":{\"NS_IOT\":\"invalid\"}}");requests.Clear();
await Denied(()=>associationOperations.Execute("transfer",Phrase("transfer"),"tester",AssociationPlan()),502,"USB invalid serial never falls back to selected registration");
Check(requests.SequenceEqual(new[]{"getdatas.api"}),"Invalid USB identity never writes hardware");
usbIdentityResponse=null;requests.Clear();
await Denied(()=>associationOperations.Execute("clearPlant",Phrase("clearPlant"),"tester",AssociationPlan()),502,"USB manual association is not allowed for independent erase actions");
Check(requests.SequenceEqual(new[]{"getdatas.api"}),"Independent erase without physical identity never writes hardware");
JsonObject CleanupAssociation(){var p=Payload();p["expectedSerial"]="12345";p["_allowUsbCleanupAssociation"]=true;return p;}
associationLicensed=false;requests.Clear();
await Denied(()=>associationOperations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",CleanupAssociation()),403,"Cleanup association still requires a valid license");
Check(!requests.Contains("clearroute.api"),"Unlicensed cleanup never erases hardware");associationLicensed=true;
usbIdentityResponse=JsonNode.Parse("{\"result\":{\"NS_IOT\":99999}}");requests.Clear();
await Denied(()=>associationOperations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",CleanupAssociation()),412,"Cleanup rejects physical serial different from association");
Check(!requests.Contains("clearroute.api"),"Mismatched cleanup never erases hardware");usbIdentityResponse=null;
requests.Clear();var cleanedAssociated=Obj(await associationOperations.Execute("clearPlant",Phrase("clearPlant"),"tester",CleanupAssociation()));
Check(cleanedAssociated["verifiedEmpty"]!.GetValue<bool>()&&checkedAssociation=="12345","Licensed USB cleanup association verifies empty plant and route");
Check(requests.Count(p=>p=="clearplant.api")==1&&!requests.Any(p=>p.StartsWith("RPC:")),"USB cleanup sends one native command and never RPC");
plantCleared=routeCleared=false;
requests.Clear();var beforeIdentity=Settings().ToJsonString();Check(Obj(await operations.Identify("Wi-Fi","192.168.25.71","",115200))["serial"]!.ToString()=="12345","draft Wi-Fi identity uses true NS_IOT");Check(beforeIdentity==Settings().ToJsonString(),"draft identity does not save/change active connection");Check(requests.Count==1&&requests[0].StartsWith("RPC:get:"),"identity sends read command only");
clearFailure=2;requests.Clear();await Denied(()=>operations.Execute("clearRoutes",Phrase("clearRoutes"),"tester",Payload()),502,"USB does not fall back to Wi-Fi RPC on missing GET endpoint");Check(!requests.Any(x=>x.StartsWith("RPC:")),"USB fallback never silently selects Wi-Fi");clearFailure=0;
insertFailure=1;requests.Clear();
try{await operations.Execute("transfer",Phrase("transfer"),"tester",Plan());throw new Exception("USB refusal accepted");}
catch(ApiError e){Check(e.Status==502&&e.Message.Contains("Plant")&&e.Message.Contains("NotSupported"),"USB insertion refusal reports actual stage and firmware state");}
Check(!requests.Any(x=>x.StartsWith("RPC:"))&&!requests.Any(x=>x=="clearroute.api"),"USB insertion refusal never calls RPC or advances to route clearing");insertFailure=0;
var plantLimitOperations=new ModuleOperations(root,http,get:(path,timeout)=>{
    if(path.StartsWith("plant.api?")){requests.Add(path);return Task.FromResult<JsonNode>(new JsonObject{["result"]=new JsonObject{["Plant"]="Fail",["Code"]=-2}});}
    return Get(path,timeout);
},rpc:Rpc,delay:_=>Task.CompletedTask);
requests.Clear();
try{await plantLimitOperations.Execute("transfer",Phrase("transfer"),"tester",Plan());throw new Exception("Plant limit ignored");}
catch(ApiError e){Check(e.Status==502&&e.Message.Contains("código -2")&&e.Message.Contains("sem limpar a planta")&&e.Message.Contains("rota ainda não foi substituída"),"Plant -2 gives recovery guidance without claiming a known firmware cause");}
Check(requests.Count(p=>p.StartsWith("plant.api?"))==1&&!requests.Any(p=>p.StartsWith("RPC:")||p=="clearroute.api"||p=="clearplant.api"||p.Contains("reboot")),"Plant -2 never clears, reboots, retries or falls back automatically");

var selectedRoute=new JsonArray(new JsonObject{["uuid"]=ModuleOperations.Uuid("Point",1),["name"]="Point"});
var plantReadback=new JsonArray(new JsonArray("Factory A/Machine/Point",ModuleOperations.Uuid("Point",1)),new JsonArray("Factory B/Machine/Point",ModuleOperations.Uuid("Point",2)));
ModuleOperations.VerifyRoutes(selectedRoute,new JsonArray("Factory A/Machine/Point"),plantReadback);Check(true,"route confirms full unique path from physical plant readback");
ModuleOperations.VerifyRoutes(selectedRoute,new JsonArray(ModuleOperations.Uuid("Point",1)),plantReadback);Check(true,"route confirms explicit point UUID");
await Denied(()=>{ModuleOperations.VerifyRoutes(selectedRoute,new JsonArray("Factory B/Machine/Point"),plantReadback);return Task.CompletedTask;},502,"same leaf name in another hierarchy is not a route confirmation");
await Denied(()=>{ModuleOperations.VerifyRoutes(selectedRoute,new JsonArray("Point"),plantReadback);return Task.CompletedTask;},502,"bare point name cannot confirm full-path route");
var ambiguousPlant=new JsonArray(new JsonArray("Same/Point",ModuleOperations.Uuid("Point",1)),new JsonArray("Same/Point",ModuleOperations.Uuid("Point",2)));
await Denied(()=>{ModuleOperations.VerifyRoutes(selectedRoute,new JsonArray("Same/Point"),ambiguousPlant);return Task.CompletedTask;},502,"ambiguous full path cannot substitute for a UUID");
ModuleOperations.VerifyRoutes(selectedRoute,new JsonArray(ModuleOperations.Uuid("Point",1)),ambiguousPlant);Check(true,"explicit UUID remains verifiable when path names are ambiguous");
Check(result["screenVerified"]!.GetValue<bool>()==false&&result["routeVerification"]!.ToString()=="api-uuid-or-full-path","API confirmation never claims physical screen validation");
var downloaded=Obj(await operations.Read("registers"));Check(downloaded["serial"]==null&&downloaded["records"] is JsonArray,"USB download never invents serial");
Check(downloaded["moduleStatus"]==null,"Legacy registers never invent current module status");
bulkStatus=new JsonObject{["version"]=1,["serial"]="12345",["userId"]="6000000001",["lubricating"]=true};
var liveDownload=Obj(await operations.Read("registers"));Check(liveDownload["serial"]?.ToString()=="12345"&&JsonNode.DeepEquals(liveDownload["moduleStatus"],bulkStatus)&&DateTimeOffset.TryParse(liveDownload["moduleStatusCollectedAt"]?.ToString(),out _),"Server collector forwards explicit status and acquisition timestamp without extra commands");bulkStatus=null;
Check(ModuleOperations.Text(new string('x',40)).Length==31,"legacy firmware text bound31");Check(ModuleOperations.UserId(2,"bad")=="6000000002","legacy user RFID generation");
var unicodeText=ModuleOperations.Text(new string('é',40));Check(System.Text.Encoding.UTF8.GetByteCount(unicodeText)<=31&&unicodeText==new string('é',15),"Firmware names fit 31 UTF-8 bytes without splitting characters");
var blockedRead=new TaskCompletionSource<JsonNode>(TaskCreationOptions.RunContinuationsAsynchronously);
var concurrent=new ModuleOperations(root,http,get:(p,t)=>blockedRead.Task);var activeRead=concurrent.Read("data");
await Denied(()=>concurrent.Read("probe"),409,"Concurrent hardware access is blocked by the shared operation gate");
blockedRead.SetResult(JsonNode.Parse("{\"result\":{}}")!);await activeRead;
var selectionData=new Dictionary<string,List<JsonObject>>{
 ["SCHEDULES"]=[new(){["PlanningID"]=9,["Status"]="ACTIVATED",["GroupTransponderID"]="4;",["Comment"]="Route comment"}],
 ["TRANSPONDERS"]=[new(){["TransponderID"]=1,["Status"]="ACTIVATED",["RoadsID"]=4,["ComponentID"]=2,["LubricantsID"]=3},new(){["TransponderID"]=2,["Status"]="ACTIVATED",["RoadsID"]=5},new(){["TransponderID"]=3,["Status"]="DISABLED",["RoadsID"]=4}],
 ["COMPONENTS"]=[new(){["ComponentID"]=2,["MachineryID"]=7,["ComponentName"]="Equipment"}],
 ["MACHINERY"]=[new(){["MachineID"]=7,["MachineName"]="Line"}],
 ["LUBRICANTS"]=[new(){["LubricantID"]=3,["LubricantName"]="Grease",["LubricantDensity"]=0.9m}],
 ["GROUP_TRANSPONDERS"]=[new(){["NumGroupTransponder"]=4,["Nom"]="Group"}]
};
var selectedPlan=SqlReadStore.ModuleSelection(selectionData,9);
var hierarchyData=new Dictionary<string,List<JsonObject>>{
 ["MACHINERY"]=[new(){["MachineID"]=1,["MachineName"]="Plant"}],
 ["COMPONENTS"]=[new(){["ComponentID"]=1,["ComponentName"]="Machine A",["MachineryID"]=1},new(){["ComponentID"]=2,["ComponentName"]="Machine B",["MachineryID"]=1}],
 ["LUBRICANTS"]=[new(){["LubricantID"]=1,["LubricantName"]="Grease",["LubricantDensity"]=0.9m}],
 ["LUBRICATOR"]=[new(){["IdLubricator"]=1,["LubricatorName"]="Operator",["RFID"]="6000000001",["Status"]="ACTIVATED"}],
 ["TRANSPONDERS"]=[new(){["TransponderID"]=1,["TransponderName"]="Point A",["ComponentID"]=1,["LubricantsID"]=1,["Status"]="ACTIVATED"},new(){["TransponderID"]=2,["TransponderName"]="Point B",["ComponentID"]=2,["LubricantsID"]=1,["Status"]="ACTIVATED"}]
};
var hierarchy=SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1,2]);var hierarchyItems=hierarchy["items"]!.AsArray();
Check(hierarchyItems.Count==8,"Two machines and two components never collapse into parent identity");
Check(hierarchyItems.Select(i=>i!["values"]![1]!.ToString()).Distinct().Count()==8,"Every hierarchy entity has its own typed UUID");
Check(hierarchyItems.Where(i=>i!["kind"]!.ToString()=="Machine").All(i=>i!["values"]![2]!.ToString()==SqlReadStore.ModuleUuid("Plant",1)),"Machine parent remains a reference to plant, not its identity");
Check(SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1,2]).ToJsonString()==hierarchy.ToJsonString(),"Generated hierarchy identifiers are stable across previews");
var oneRoute=SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1]);
Check(oneRoute["items"]!.AsArray().Count==8&&oneRoute["plantPointCount"]!.GetValue<int>()==2&&oneRoute["routes"]!.AsArray().Count==1,"planning selection never truncates the plant catalogue");
Check(SqlReadStore.BuildModuleTransferPlan(hierarchyData,[2,1])["routes"]![0]!["pointId"]!.GetValue<int>()==2,"route preserves operator order independently of plant order");
hierarchyData["TRANSPONDERS"].Add(new(){["TransponderID"]=3,["Status"]="DISABLED"});
Check(SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1])["plantPointCount"]!.GetValue<int>()==2,"inactive points never enter full plant");
hierarchyData["MACHINERY"].Add(new(){["MachineID"]=2,["MachineName"]="Empty line",["MachineStatut"]="ACTIVATED"});
hierarchyData["COMPONENTS"].Add(new(){["ComponentID"]=3,["ComponentName"]="Empty equipment",["MachineryID"]=2,["ComponentStatus"]="ACTIVATED"});
hierarchyData["LUBRICANTS"].Add(new(){["LubricantID"]=2,["LubricantName"]="Unused active grease",["LubricantStatus"]="ACTIVATED"});
Check(SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1])["items"]!.AsArray().Count==11,"complete catalogue includes active empty branches and unused lubricants");
for(int id=4;id<=260;id++)hierarchyData["TRANSPONDERS"].Add(new(){["TransponderID"]=id,["TransponderName"]="Extra "+id,["ComponentID"]=1,["LubricantsID"]=1,["Status"]="ACTIVATED"});
var largePlant=SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1]);
Check(largePlant["plantPointCount"]!.GetValue<int>()==259&&largePlant["routes"]!.AsArray().Count==1,"256-point route bound never truncates the full plant");
hierarchyData["TRANSPONDERS"][1]["RFID"]=ModuleOperations.Uuid("Point",1);
await Denied(()=>Task.FromResult(SqlReadStore.BuildModuleTransferPlan(hierarchyData,[1])),409,"duplicate UUID outside route is rejected before plant transmission");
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
sealed class JsonReplyHandler(string payload,Action<HttpRequestMessage>? inspect=null):HttpMessageHandler{protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){inspect?.Invoke(request);return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK){Content=new StringContent(payload)});}}

sealed class FailureReplyHandler(bool timeout):HttpMessageHandler{protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)=>throw (timeout?new OperationCanceledException():new IOException("Simulated interrupted transport"));}
