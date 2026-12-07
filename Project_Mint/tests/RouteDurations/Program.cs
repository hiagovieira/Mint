using System.Text.Json.Nodes;
if(args.Contains("--audit-module")){
    try{
        var result=System.Text.Json.JsonSerializer.SerializeToNode(await new ModuleOperations(Path.GetFullPath("web")).Read("registers"))!;
        var records=result["records"]!.AsArray();
        Console.WriteLine(new JsonObject{["at"]=DateTimeOffset.UtcNow.ToString("O"),["operation"]="read registers only; no commit/clear",["total"]=records.Count,["keys"]=new JsonArray(records.OfType<JsonObject>().SelectMany(r=>r.Select(k=>k.Key)).Distinct().Select(k=>(JsonNode?)JsonValue.Create(k)).ToArray()),["withDuration"]=records.OfType<JsonObject>().Count(r=>RouteTiming.Register(r)["seconds"]!=null)}.ToJsonString());
    }catch(Exception e){Console.WriteLine("PENDENTE leitura física: "+e.Message);Environment.ExitCode=1;}
    return;
}
int checks=0;
void Check(bool ok,string text){if(!ok)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
JsonObject Obj(string json)=>JsonNode.Parse(json)!.AsObject();
double? Seconds(JsonNode? n)=>n?["seconds"]?.GetValue<double>();
Check(Seconds(RouteTiming.Register(Obj("{\"Tempo\":728}")))==728,"documented module seconds");
Check(Seconds(RouteTiming.Register(Obj("{\"Tempo\":0}")))==0,"explicit zero is not missing");
foreach(var raw in new[]{"{}","{\"Tempo\":-1}","{\"Tempo\":\"NaN\"}","{\"Tempo\":12,\"Duracao\":13}","{\"Tempo\":999999999999}"})Check(Seconds(RouteTiming.Register(Obj(raw)))==null,"invalid/missing/conflicting duration "+raw);
Check(Seconds(RouteTiming.Register(Obj("{\"Duracao\":9.5}")))==9.5,"fractional seconds");
var now=DateTimeOffset.Parse("2026-12-05T03:05:00Z");
Check(Seconds(RouteTiming.Interval("2026-12-04T23:55:00-03:00","2026-12-05T00:05:00-03:00",true,now,"test-device"))==600,"midnight and explicit timezone");
Check(Seconds(RouteTiming.Interval("2026-12-05T03:00:00Z",null,false,now,"test-device"))==300,"running interval from absolute anchor");
foreach(var pair in new[]{("2026-12-05T03:00:00",(string?)null),("2026-12-05T03:06:00Z",(string?)null),("2026-12-05T03:00:00Z","2026-12-05T02:59:00Z")})Check(Seconds(RouteTiming.Interval(pair.Item1,pair.Item2,false,now,"test"))==null,"inconsistent timestamps rejected");
Check(Seconds(RouteTiming.Interval("2026-12-05T03:00:00Z",null,true,now,"test"))==null,"completed requires end");
var dir=Path.Combine(Path.GetTempPath(),"sli-duration-"+Guid.NewGuid().ToString("N"));
var store=new RouteTracking(dir);
var data=new Dictionary<string,List<JsonObject>>{
 ["SCHEDULES"]=[Obj("{\"PlanningID\":1,\"SchedulesName\":\"Test\",\"GroupTransponderID\":\"1\",\"Status\":\"ACTIVATED\"}")],
 ["MODULE"]=[Obj("{\"IdModule\":1,\"NumSerie\":\"777\",\"Statut\":\"ACTIVATED\"}")],
 ["GROUP_TRANSPONDERS"]=[Obj("{\"NumGroupTransponder\":1}")],
 ["MACHINERY"]=[Obj("{\"MachineID\":1,\"MachineName\":\"Line\"}")],
 ["COMPONENTS"]=[Obj("{\"ComponentID\":1,\"ComponentName\":\"Area 1\",\"MachineryID\":1}"),Obj("{\"ComponentID\":2,\"ComponentName\":\"Area 2\",\"MachineryID\":1}")],
 ["TRANSPONDERS"]=[Obj("{\"TransponderID\":1,\"TransponderName\":\"A\",\"RoadsID\":1,\"ComponentID\":1,\"RFID\":\"101\",\"GreaseQuantity\":10}"),Obj("{\"TransponderID\":2,\"TransponderName\":\"B\",\"RoadsID\":1,\"ComponentID\":2,\"RFID\":\"102\",\"GreaseQuantity\":10}")]
};
var run=await store.Start(data,1,1,"local","test");var id=run["id"]!.ToString();
var device="12345678-1234-1234-1234-123456789abc";
await store.Bind("local",id,"test",new(){["deviceId"]=device,["deviceName"]="isolated test"});
async Task<JsonObject> Ingest(string records)=>await store.Ingest("local",id,"test",new(){["deviceId"]=device,["beginCollection"]=true,["records"]=JsonNode.Parse(records)});
Check(Seconds((await store.Get("local",id))["timing"]!["route"])==null,"GPS/binding alone never starts collection timers");
var queued=await store.Ingest("local",id,"test",new(){["deviceId"]=device,["records"]=new JsonArray()});
Check(queued["collectionStartedAt"]==null,"Replaying an offline queue cannot start collection timers");
run=await Ingest("[]");Check(Seconds(run["timing"]!["route"])!=null,"Successful synchronized collection starts operational route time");
var collectionStart=run["collectionStartedAt"]!.ToString();
Check(run["lubricator"]==null&&run["performingLubrication"]!.GetValue<bool>(),"No module user never falls back to authenticated admin");
await store.Pause("local",id,"test",new(){["deviceId"]=device});
Check(!(await store.Get("local",id))["performingLubrication"]!.GetValue<bool>(),"pause removes performing label");
Check(run["timing"]!["points"]!["1"]!["startedAt"]!.ToString()==collectionStart,"First point starts together with route");
Check(run["timing"]!["areas"]!["component:1"]!["startedAt"]!.ToString()==collectionStart,"First area starts together with route");
Check(Seconds(run["timing"]!["points"]!["2"])==null,"Later points do not start prematurely");
run=await Ingest("[{\"Tag\":\"101\",\"Quantidade\":10,\"Tempo\":120}]");
Check(Seconds(run["timing"]!["points"]!["1"]!["moduleDuration"])==120,"real module register integrated");
Check(Seconds(run["timing"]!["points"]!["2"])!=null,"Next point starts when previous completes");
Check(run["timing"]!["averagePointSeconds"]!.GetValue<double>()==120,"mean excludes planned pending points");
Check(run["timing"]!["areas"]!["component:1"]!["completedAt"]!=null,"Area clock stops after its final point");
var count=run["eventCount"]!.GetValue<int>();
run=await Ingest("[{\"Tempo\":120,\"Quantidade\":10,\"Tag\":\"101\"}]");Check(run["eventCount"]!.GetValue<int>()==count,"duplicate replay idempotent");
run=await Ingest("[{\"Tag\":\"102\",\"Quantidade\":10,\"Tempo\":60},{\"Tag\":\"101\",\"Quantidade\":10,\"Tempo\":120}]");
Check(run["timing"]!["averagePointSeconds"]!.GetValue<double>()==90,"out-of-order buffer and mean of valid completed durations");
Check(run["timing"]!["remainingSeconds"]==null,"no arbitrary forecast");
var reloaded=await new RouteTracking(dir).Get("local",id);
Check(reloaded["timing"]!["averagePointSeconds"]!.GetValue<double>()==90,"durations survive server reconstruction/browser reload");
Check(reloaded["collectionStartedAt"]!.ToString()==collectionStart&&reloaded["timing"]!["route"]!["completedAt"]!=null,"Operational clock persists on reload, freezes at completion, and never resets on sync");
Check(reloaded["timing"]!["accumulatedPointSeconds"]!.GetValue<double>()==180,"completed measured durations accumulated separately");
Check(reloaded["events"]![0]!["raw"]==null&&reloaded["events"]![0]!["timing"]!=null,"public API gets timing without raw register");
Console.WriteLine($"PASS {checks} checks. Isolated evidence retained: {dir}");
var moduleStore=new RouteTracking(dir+"-module-user");var moduleRun=await moduleStore.Start(data,1,1,"local","admin");var moduleRunId=moduleRun["id"]!.ToString();await moduleStore.Bind("local",moduleRunId,"admin",new(){["deviceId"]=device,["deviceName"]="Phone"},operatorName:"Administrador");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",new(){["deviceId"]=device,["beginCollection"]=true,["records"]=JsonNode.Parse("[{\"Tag\":\"101\",\"Quantidade\":10,\"Usuario\":\"6000000001\"}]")},lubricators:[Obj("{\"IdLubricator\":1,\"LubricatorName\":\"Carlos do módulo\",\"RFID\":\"6000000001\"}")]);
Check(moduleRun["lubricator"]!.ToString()=="Carlos do módulo","Module Usuario resolves lubricator, never logged admin");
var pmes=new JsonArray(Obj("{\"id\":\"pme1\"}"),Obj("{\"id\":\"pme2\"}"));var planBody=Obj("{\"confirmed\":true,\"links\":[{\"equipmentId\":1,\"pmeId\":\"pme1\"},{\"equipmentId\":2,\"pmeId\":\"pme2\"}]}");
moduleRun=await moduleStore.AssignPMEs("local",moduleRunId,"admin",planBody,pmes);Check(moduleRun["pmePlan"]!.AsArray().Count==2,"PME equipment links saved");
Check((await new RouteTracking(dir+"-module-user").Get("local",moduleRunId))["pmePlan"]!.AsArray().Count==2,"PME plan persists across reload");
try{await moduleStore.AssignPMEs("local",moduleRunId,"intruder",planBody,pmes);throw new Exception("Accepted intruder");}catch(ApiError e){Check(e.Status==403,"PME plan owner permission");}
foreach(var invalid in new[]{"{\"confirmed\":false,\"links\":[]}","{\"confirmed\":true,\"links\":[{\"equipmentId\":99,\"pmeId\":\"pme1\"}]}","{\"confirmed\":true,\"links\":[{\"equipmentId\":1,\"pmeId\":\"absent\"}]}","{\"confirmed\":true,\"links\":[{\"equipmentId\":1,\"pmeId\":\"pme1\"},{\"equipmentId\":2,\"pmeId\":\"pme1\"}]}"}){try{await moduleStore.AssignPMEs("local",moduleRunId,"admin",Obj(invalid),pmes);throw new Exception("Invalid plan accepted");}catch(ApiError e){Check(e.Status==400,"Invalid PME mapping rejected");}}
