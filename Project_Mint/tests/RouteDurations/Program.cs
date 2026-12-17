using System.Text.Json.Nodes;
var physicalTestReport=args.SingleOrDefault(a=>a.StartsWith("--physical-test-report="));
if(physicalTestReport!=null){
    var file=Path.GetFullPath(physicalTestReport.Split('=',2)[1]);
    var response=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();
    var records=response["result"]!["Registers"]!.AsArray();
    if(records.Count!=2||!records.OfType<JsonObject>().All(ModuleTestRecords.IsTest))throw new Exception("Expected exactly two physically read TESTE records; nothing committed.");
    Environment.SetEnvironmentVariable("MINT_SQL_USE_LEGACY_CONFIG","true");
    var preview=await new SqlReadStore(Path.GetFullPath("web")).ModuleDownloadPreview(records,"2606284","operator-authorized-test-validation");
    if(preview["containsTestRecords"]?.GetValue<bool>()!=true)throw new Exception("Synthetic isolation failed");
    var output=Path.GetDirectoryName(file)!;
    await File.WriteAllTextAsync(Path.Combine(output,"download-preview-TESTE.json"),preview.ToJsonString());
    await File.WriteAllTextAsync(Path.Combine(output,"relatorio-TESTE-modulo-2606284.html"),preview["testReportHtml"]!.ToString());
    Console.WriteLine(new JsonObject{["moduleSerial"]="2606284",["records"]=records.Count,["rows"]=preview["rows"]!.DeepClone(),["report"]=Path.Combine(output,"relatorio-TESTE-modulo-2606284.html"),["historyCommitted"]=false,["moduleWrites"]=false}.ToJsonString());return;
}
if(args.Contains("--prepare-test-report")){
    var output=Path.GetFullPath("output/firmware-audit/report-test-v139");
    var records=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(output,"registers-TESTE-emulated.json")))!.AsArray();
    var catalogue=new Dictionary<string,List<JsonObject>>{
        ["TRANSPONDERS"]=[new(){["TransponderID"]=5,["TransponderName"]="MACACO MEC/JACK DS EN",["GreaseQuantity"]=60,["GreaseTolerance"]=35},new(){["TransponderID"]=6,["TransponderName"]="MACACO MEC/JACK WS EN",["GreaseQuantity"]=60,["GreaseTolerance"]=35}],
        ["LUBRICATOR"]=[]
    };
    var rows=SqlReadStore.ResolveModuleRecords(catalogue,records);
    if(rows.Count!=2||rows[0]!["type"]!.GetValue<int>()!=0||rows[1]!["type"]!.GetValue<int>()!=1||!rows.All(r=>r!["simulated"]!.GetValue<bool>()))throw new Exception("Native emulation cases did not resolve as expected");
    await File.WriteAllTextAsync(Path.Combine(output,"relatorio-TESTE-emulado.html"),ModuleTestRecords.ReportHtml(rows,"2606284 — EMULAÇÃO, não lido do equipamento"));
    await File.WriteAllTextAsync(Path.Combine(output,"report-preview-TESTE-emulated.json"),rows.ToJsonString());
    Console.WriteLine("PASS: native emulated bytes -> standard SLI resolver -> two TESTE report cases, no hardware or SQL access.");return;
}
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
var synthetic=Obj("{\"Tag\":\"101\",\"Quantidade\":10,\"Tempo\":20,\"Flags\":2147483649}");synthetic["Usuario"]=ModuleTestRecords.User;
Check(ModuleTestRecords.IsTest(synthetic)&&ModuleTestRecords.HasFlag(synthetic),"Native diagnostic user and flag recognized");
var previewData=data.ToDictionary(x=>x.Key,x=>x.Value);previewData["LUBRICATOR"]=[];
var syntheticRows=SqlReadStore.ResolveModuleRecords(previewData,new JsonArray(synthetic.DeepClone()));
Check(syntheticRows[0]!["simulated"]!.GetValue<bool>()&&syntheticRows[0]!["user"]!.ToString().StartsWith("TESTE"),"Synthetic preview never claims real lubricator");
Check(syntheticRows[0]!["type"]!.GetValue<int>()==0,"Test uses same quantity validation as normal download");
syntheticRows[0]!["name"]="<script>alert(1)</script>";
var diagnosticHtml=ModuleTestRecords.ReportHtml(syntheticRows,"777<script>");
Check(!diagnosticHtml.Contains("<script>")&&diagnosticHtml.Contains("&lt;script&gt;")&&diagnosticHtml.Contains("TESTE"),"Test report escapes module and point names");
synthetic.Remove("Flags");
Check(ModuleTestRecords.IsTest(synthetic)&&!ModuleTestRecords.HasFlag(synthetic),"Synthetic identity remains blocked if old reader drops flag");
try{ModuleTestRecords.DemandProduction(new JsonArray(synthetic.DeepClone()));throw new Exception("Test record accepted in production");}catch(ApiError e){Check(e.Status==409,"Test records rejected from production history");}
var beforeSynthetic=await File.ReadAllTextAsync(Path.Combine(dir,"local",id+".json"));
try{await store.Ingest("local",id,"test",new JsonObject{["records"]=new JsonArray(synthetic.DeepClone())});throw new Exception("Test record completed real route");}catch(ApiError e){Check(e.Status==409,"Synthetic ingestion rejected before route mutation");}
Check(beforeSynthetic==await File.ReadAllTextAsync(Path.Combine(dir,"local",id+".json")),"Rejected synthetic ingestion leaves run unchanged");
var ordinary=synthetic.DeepClone().AsObject();ordinary["Usuario"]="6000000001";ordinary["Flags"]=2147483649;
ModuleTestRecords.DemandProduction(new JsonArray(ordinary));Check(!ModuleTestRecords.IsTest(ordinary),"Flag alone never reclassifies a real operator as synthetic");
var device="12345678-1234-1234-1234-123456789abc";
await store.Bind("local",id,"test",new(){["deviceId"]=device,["deviceName"]="isolated test"});
async Task<JsonObject> Ingest(string records)=>await store.Ingest("local",id,"test",new(){["deviceId"]=device,["beginCollection"]=true,["records"]=JsonNode.Parse(records)});
Check(Seconds((await store.Get("local",id))["timing"]!["route"])==null,"GPS/binding alone never starts collection timers");
var queued=await store.Ingest("local",id,"test",new(){["deviceId"]=device,["records"]=new JsonArray()});
Check(queued["collectionStartedAt"]==null,"Replaying an offline queue cannot start collection timers");
run=await Ingest("[]");Check(Seconds(run["timing"]!["route"])!=null,"Successful synchronized collection starts operational route time");
var collectionStart=run["collectionStartedAt"]!.ToString();
Check(run["lubricator"]==null&&run["performingLubrication"]==null,"No module user never falls back to authenticated admin");
await store.Pause("local",id,"test",new(){["deviceId"]=device});
Check((await store.Get("local",id))["performingLubrication"]==null,"pause removes performing label");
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
Check(moduleRun["lubricator"]==null&&moduleRun["lastRecordLubricator"]!.ToString()=="Carlos do módulo","Module Usuario resolves lubricator, never logged admin");
var pmes=new JsonArray(Obj("{\"id\":\"pme1\"}"),Obj("{\"id\":\"pme2\"}"));var planBody=Obj("{\"confirmed\":true,\"links\":[{\"equipmentId\":1,\"pmeId\":\"pme1\"},{\"equipmentId\":2,\"pmeId\":\"pme2\"}]}");
var moduleUsers=new List<JsonObject>{new(){["IdLubricator"]=1,["RFID"]="6000000001",["LubricatorName"]="Carlos"},new(){["IdLubricator"]=2,["RFID"]="6000000002",["LubricatorName"]="Joao"}};
JsonObject LiveBody(long seq,bool applying=true,string? user="6000000001",string? at=null)=>new(){["deviceId"]=device,["serial"]="777",["records"]=JsonNode.Parse("[{\"Tag\":\"101\",\"Quantidade\":10,\"Usuario\":\"6000000001\"}]"),["moduleStatusCollectedAt"]=at??DateTimeOffset.UtcNow.ToString("O"),["moduleStatus"]=new JsonObject{["version"]=1,["serial"]="777",["bootId"]="boot0001",["sequence"]=seq,["uptimeMs"]=seq*1000,["userId"]=user,["userName"]="Ignored admin name",["lubricating"]=applying,["mode"]="route"}};
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",LiveBody(1),lubricators:moduleUsers);
Check(moduleRun["lubricator"]!.ToString()=="Carlos"&&moduleRun["performingLubrication"]!.GetValue<bool>(),"Explicit live module status resolves current operator and active application");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",LiveBody(2,false),lubricators:moduleUsers);
Check(moduleRun["lubricator"]!.ToString()=="Carlos"&&!moduleRun["performingLubrication"]!.GetValue<bool>(),"Logged operator and stopped application are separate states");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",LiveBody(3,true,"6000000002"),lubricators:moduleUsers);
Check(moduleRun["lubricator"]!.ToString()=="Joao"&&moduleRun["lastRecordLubricator"]!.ToString()=="Carlos","Current operator can differ from last register operator");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",LiveBody(4,false,null),lubricators:moduleUsers);
Check(moduleRun["lubricator"]==null&&!moduleRun["performingLubrication"]!.GetValue<bool>(),"Logout never inherits admin or previous user name");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",LiveBody(3),lubricators:moduleUsers);
Check(moduleRun["lubricator"]==null,"Regressing sequence cannot revive a logged out user");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",LiveBody(5,true,"6000000001",DateTimeOffset.UtcNow.AddMinutes(-5).ToString("O")),lubricators:moduleUsers);
Check(moduleRun["lubricator"]==null,"Offline queue does not revive old activity");
var invalidStatus=LiveBody(6);invalidStatus["moduleStatus"]!["serial"]="888";
try{await moduleStore.Ingest("local",moduleRunId,"admin",invalidStatus,lubricators:moduleUsers);throw new Exception("Wrong module accepted");}catch(ApiError e){Check(e.Status==409,"Telemetry cannot cross module serials");}
invalidStatus=LiveBody(6);invalidStatus["moduleStatus"]!["lubricating"]="true";
try{await moduleStore.Ingest("local",moduleRunId,"admin",invalidStatus,lubricators:moduleUsers);throw new Exception("Wrong flag accepted");}catch(ApiError e){Check(e.Status==400,"Telemetry requires an actual boolean");}
var savedRunPath=Path.Combine(dir+"-module-user","local",moduleRunId+".json");
var savedRun=JsonNode.Parse(await File.ReadAllTextAsync(savedRunPath))!;savedRun["liveModuleStatus"]!["collectedAt"]=DateTimeOffset.UtcNow.AddMinutes(-1).ToString("O");await File.WriteAllTextAsync(savedRunPath,savedRun.ToJsonString());
moduleRun=await moduleStore.Get("local",moduleRunId);Check(moduleRun["performingLubrication"]==null&&moduleRun["moduleStatus"]!["state"]!.ToString()=="stale","Activity expires without fresh module samples even while collector remains bound");
Check((await moduleStore.List("local"))[0]!["moduleStatus"]!["state"]!.ToString()=="stale","Fleet and selected route use the same freshness state");
var snapshotTime=0;
var scopeStore=new RouteTracking(dir+"-scope");var scopeRun=await scopeStore.Start(data,1,1,"local","tester");var scopeId=scopeRun["id"]!.ToString();
await scopeStore.Bind("local",scopeId,"tester",new(){["deviceId"]=device,["deviceName"]="scope test"});
JsonObject Scope(params int[] ids)=>new(){["version"]=1,["serial"]="777",["source"]="module:getdatas.api?route",["collectedAt"]=DateTimeOffset.UtcNow.ToString("O"),["pointUuids"]=new JsonArray(ids.Select(i=>(JsonNode?)JsonValue.Create(SqlReadStore.ModuleUuid("Point",i))).ToArray())};
scopeRun=await scopeStore.SynchronizeModuleRoute("local",scopeId,Scope(2));
Check(scopeRun["points"]!.AsArray().Count==1&&scopeRun["points"]![0]!["pointId"]!.GetValue<int>()==2,"Only loaded route points appear, not all planning or plant points");
Check(scopeRun["plannedPointCount"]!.GetValue<int>()==2&&scopeRun["moduleRoute"]!["total"]!.GetValue<int>()==1,"Planning size is distinct from physical route size");
await scopeStore.Ingest("local",scopeId,"tester",new(){["deviceId"]=device,["records"]=new JsonArray()});
scopeRun=await scopeStore.Ingest("local",scopeId,"tester",new(){["deviceId"]=device,["records"]=JsonNode.Parse("[{\"Tag\":\"101\",\"Quantidade\":10}]")});
Check(scopeRun["events"]!.AsArray().Count==0,"Register for a planned point outside loaded route does not complete a displayed point");
scopeRun=await scopeStore.SynchronizeModuleRoute("local",scopeId,Scope());
Check(scopeRun["points"]!.AsArray().Count==0&&scopeRun["moduleRoute"]!["total"]!.GetValue<int>()==0,"Empty physical route stays empty, no fallback to planning");
var rawScopeRun=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(dir+"-scope","local",scopeId+".json")))!;
Check(rawScopeRun["points"]!.AsArray().Count==2&&rawScopeRun["events"]!.AsArray().Count==1,"Filtering never deletes frozen planning or historical records");
scopeRun=await scopeStore.SynchronizeModuleRoute("local",scopeId,Scope(2,1));
Check(scopeRun["points"]![0]!["pointId"]!.GetValue<int>()==2&&scopeRun["points"]![1]!["pointId"]!.GetValue<int>()==1,"Displayed order follows physical module route, not sorted planning");
var wrongScope=Scope(1);wrongScope["serial"]="888";
try{await scopeStore.SynchronizeModuleRoute("local",scopeId,wrongScope);throw new Exception("Wrong module scope accepted");}catch(ApiError e){Check(e.Status==409,"Loaded route cannot cross module serial");}
try{await scopeStore.SynchronizeModuleRoute("local",scopeId,Scope(1,1));throw new Exception("Duplicated scope accepted");}catch(ApiError e){Check(e.Status==400,"Duplicate module UUIDs rejected");}
var staleScope=Scope();staleScope["collectedAt"]=DateTimeOffset.UtcNow.AddMinutes(-2).ToString("O");
Check((await scopeStore.SynchronizeModuleRoute("local",scopeId,staleScope))["points"]!.AsArray().Count==2,"Old offline route snapshot cannot revive cleared or old selection");
// Point telemetry is resolved by UUID, never by route order or a display name.
var pointStore=new RouteTracking(dir+"-live-point");var pointRun=await pointStore.Start(data,1,1,"local","tester");var pointRunId=pointRun["id"]!.ToString();
await pointStore.Bind("local",pointRunId,"tester",new(){["deviceId"]=device,["deviceName"]="point test"});
var pointSequence=0;
JsonObject PointBody(string? uuid,bool armed=true,bool flow=true,string records="[]")=>new(){["deviceId"]=device,["serial"]="777",["records"]=JsonNode.Parse(records),["moduleStatusCollectedAt"]=DateTimeOffset.UtcNow.AddMilliseconds(++pointSequence).ToString("O"),["moduleStatus"]=new JsonObject{["version"]=4,["source"]="direct-point-v134",["userName"]="Lucas",["userIdentified"]=true,["applicationActive"]=armed,["flowDetected"]=flow,["lubricating"]=armed&&flow,["mode"]="unknown",["activePointUuid"]=uuid}};
var pointUuid2=SqlReadStore.ModuleUuid("Point",2,"102");
var unsafeV137=PointBody(pointUuid2);unsafeV137["moduleStatus"]!["version"]=3;unsafeV137["moduleStatus"]!["source"]="direct-snapshot-v134";
pointRun=await pointStore.Ingest("local",pointRunId,"tester",unsafeV137);
Check(pointRun["moduleStatus"]!["activePoint"]==null&&!pointRun["moduleStatus"]!["pointIdentitySupported"]!.GetValue<bool>(),"Known-bad V1.37 cannot identify a point even when its supplied UUID matches the route");
pointRun=await pointStore.Ingest("local",pointRunId,"tester",PointBody(pointUuid2));
Check(pointRun["moduleStatus"]!["activePoint"]!["pointId"]!.GetValue<int>()==2,"Physical point UUID overrides first pending point; respects direct equipment parent");
Check(pointRun["moduleStatus"]!["activePoint"]!["equipmentId"]!.GetValue<int>()==2&&pointRun["performingLubrication"]!.GetValue<bool>(),"Real flow belongs to exact matched point and operational area");
Check(pointRun["eventCount"]!.GetValue<int>()==0,"Starting application does not fabricate a completion record");
pointRun=await pointStore.Ingest("local",pointRunId,"tester",PointBody(pointUuid2,flow:false));
Check(pointRun["moduleStatus"]!["activePoint"]!["pointId"]!.GetValue<int>()==2&&!pointRun["performingLubrication"]!.GetValue<bool>()&&pointRun["eventCount"]!.GetValue<int>()==0,"Stopping flow keeps identified point but never completes it");
pointRun=await pointStore.Ingest("local",pointRunId,"tester",PointBody("50000000-0000-4000-8000-000000000099"));
Check(pointRun["moduleStatus"]!["activePoint"]==null&&pointRun["moduleStatus"]!["pointMatch"]!.ToString()=="outside-route","Unknown physical point never maps to next planned point");
foreach(var invalidPointBody in new[]{PointBody("not-a-uuid"),PointBody(pointUuid2,armed:false),PointBody(pointUuid2)}){
    if(invalidPointBody["moduleStatus"]!["activePointUuid"]!.ToString()==pointUuid2&&invalidPointBody["moduleStatus"]!["applicationActive"]!.GetValue<bool>())invalidPointBody["moduleStatus"]!.AsObject().Remove("activePointUuid");
    try{await pointStore.Ingest("local",pointRunId,"tester",invalidPointBody);throw new Exception("Invalid point telemetry accepted");}catch(ApiError e){Check(e.Status==400,"Invalid, inactive or missing physical point rejected");}
}
pointRun=await pointStore.Ingest("local",pointRunId,"tester",PointBody(null,armed:false,flow:false,records:"[{\"Tag\":\"102\",\"Quantidade\":10,\"Tempo\":3}]"));
Check(pointRun["events"]!.AsArray().Single()!["pointId"]!.GetValue<int>()==2&&pointRun["events"]![0]!["status"]!.ToString()=="done","Only real completion register marks exact point done");
Check(pointRun["moduleStatus"]!["activePoint"]==null&&pointRun["moduleStatus"]!["pointMatch"]!.ToString()=="none","After completion, cleared identity permits planned next point display");
pointRun=await pointStore.Ingest("local",pointRunId,"tester",PointBody(null,armed:false,flow:false,records:"[{\"Tag\":\"102\",\"Quantidade\":10,\"Tempo\":3}]"));
Check(pointRun["eventCount"]!.GetValue<int>()==1,"Repeated register does not advance a second point");
var pointFile=Path.Combine(dir+"-live-point","local",pointRunId+".json");
var pointSaved=JsonNode.Parse(await File.ReadAllTextAsync(pointFile))!;
pointSaved["points"]![0]!["uuid"]=pointUuid2;await File.WriteAllTextAsync(pointFile,pointSaved.ToJsonString());
pointRun=await pointStore.Ingest("local",pointRunId,"tester",PointBody(pointUuid2,records:"[{\"Tag\":\"102\",\"Quantidade\":10,\"Tempo\":3}]"));
Check(pointRun["moduleStatus"]!["activePoint"]==null&&pointRun["moduleStatus"]!["pointMatch"]!.ToString()=="ambiguous","Duplicate UUID is explicit ambiguity, never name/order fallback");
pointSaved=JsonNode.Parse(await File.ReadAllTextAsync(pointFile))!;pointSaved["liveModuleStatus"]!["collectedAt"]=DateTimeOffset.UtcNow.AddMinutes(-1).ToString("O");await File.WriteAllTextAsync(pointFile,pointSaved.ToJsonString());
Check((await pointStore.Get("local",pointRunId))["moduleStatus"]!["pointMatch"]!.ToString()=="stale","Lost telemetry cannot leave a point marked currently lubricating");
JsonObject SnapshotBody(string? name,bool identified,bool armed,bool flow){var body=LiveBody(7);body["moduleStatusCollectedAt"]=DateTimeOffset.UtcNow.AddMilliseconds(++snapshotTime).ToString("O");body["moduleStatus"]=new JsonObject{["version"]=2,["source"]="direct-snapshot-v134",["userName"]=name,["userIdentified"]=identified,["applicationActive"]=armed,["flowDetected"]=flow,["lubricating"]=armed&&flow,["mode"]="unknown"};return body;}
var oldSnapshot=SnapshotBody("José",true,true,true);
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",oldSnapshot,lubricators:moduleUsers);
Check(moduleRun["lubricator"]!.ToString()=="José"&&moduleRun["performingLubrication"]!.GetValue<bool>(),"Binary snapshot v2 exposes actual module public name without guessing UUID");
Check(moduleRun["moduleStatus"]!["mode"]!.ToString()=="unknown"&&moduleRun["moduleStatus"]!["source"]!.ToString()=="direct-snapshot-v134","Binary snapshot preserves explicit source and unknown mode");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",SnapshotBody("José",true,true,false),lubricators:moduleUsers);
Check(!moduleRun["performingLubrication"]!.GetValue<bool>(),"Armed application without sensor flow is not reported lubricating");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",SnapshotBody(null,false,false,false),lubricators:moduleUsers);
Check(moduleRun["lubricator"]==null,"Binary snapshot logout suppresses previous operator");
moduleRun=await moduleStore.Ingest("local",moduleRunId,"admin",oldSnapshot,lubricators:moduleUsers);
Check(moduleRun["lubricator"]==null,"Reordered direct snapshot does not revive previous operator");
foreach(var fault in new[]{"name","identity","source","flags","mode"}){
 var broken=SnapshotBody("Carlos",true,true,true);
 if(fault=="name")broken["moduleStatus"]!["userName"]=new string('x',32);
 if(fault=="identity")broken.Remove("serial");
 if(fault=="source")broken["moduleStatus"]!["source"]="unverified";
 if(fault=="flags")broken["moduleStatus"]!["lubricating"]=false;
 if(fault=="mode")broken["moduleStatus"]!["mode"]="route";
 try{await moduleStore.Ingest("local",moduleRunId,"admin",broken,lubricators:moduleUsers);throw new Exception("Invalid binary snapshot accepted: "+fault);}catch(ApiError e){Check(e.Status==(fault=="identity"?409:400),"Binary snapshot validates "+fault);}
}
moduleRun=await moduleStore.AssignPMEs("local",moduleRunId,"admin",planBody,pmes);Check(moduleRun["pmePlan"]!.AsArray().Count==2,"PME equipment links saved");
Check((await new RouteTracking(dir+"-module-user").Get("local",moduleRunId))["pmePlan"]!.AsArray().Count==2,"PME plan persists across reload");
try{await moduleStore.AssignPMEs("local",moduleRunId,"intruder",planBody,pmes);throw new Exception("Accepted intruder");}catch(ApiError e){Check(e.Status==403,"PME plan owner permission");}
foreach(var invalid in new[]{"{\"confirmed\":false,\"links\":[]}","{\"confirmed\":true,\"links\":[{\"equipmentId\":99,\"pmeId\":\"pme1\"}]}","{\"confirmed\":true,\"links\":[{\"equipmentId\":1,\"pmeId\":\"absent\"}]}","{\"confirmed\":true,\"links\":[{\"equipmentId\":1,\"pmeId\":\"pme1\"},{\"equipmentId\":2,\"pmeId\":\"pme1\"}]}"}){try{await moduleStore.AssignPMEs("local",moduleRunId,"admin",Obj(invalid),pmes);throw new Exception("Invalid plan accepted");}catch(ApiError e){Check(e.Status==400,"Invalid PME mapping rejected");}}
