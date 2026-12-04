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
async Task<JsonObject> Ingest(string records)=>await store.Ingest("local",id,"test",new(){["deviceId"]=device,["records"]=JsonNode.Parse(records)});
run=await Ingest("[]");Check(Seconds(run["timing"]!["route"])==null,"baseline never becomes physical route start");
run=await Ingest("[{\"Tag\":\"101\",\"Quantidade\":10,\"Tempo\":120}]");
Check(Seconds(run["timing"]!["points"]!["1"])==120,"real module register integrated");
Check(Seconds(run["timing"]!["points"]!["2"])==null,"pending point has no fictional timer");
Check(run["timing"]!["averagePointSeconds"]!.GetValue<double>()==120,"mean excludes planned pending points");
Check(Seconds(run["timing"]!["areas"]!["component:1"])==null,"point sum is not area duration");
var count=run["eventCount"]!.GetValue<int>();
run=await Ingest("[{\"Tempo\":120,\"Quantidade\":10,\"Tag\":\"101\"}]");Check(run["eventCount"]!.GetValue<int>()==count,"duplicate replay idempotent");
run=await Ingest("[{\"Tag\":\"102\",\"Quantidade\":10,\"Tempo\":60},{\"Tag\":\"101\",\"Quantidade\":10,\"Tempo\":120}]");
Check(run["timing"]!["averagePointSeconds"]!.GetValue<double>()==90,"out-of-order buffer and mean of valid completed durations");
Check(run["timing"]!["remainingSeconds"]==null,"no arbitrary forecast");
var reloaded=await new RouteTracking(dir).Get("local",id);
Check(reloaded["timing"]!["averagePointSeconds"]!.GetValue<double>()==90,"durations survive server reconstruction/browser reload");
Check(Seconds(reloaded["timing"]!["route"])==null,"receipt times never substitute execution events");
Check(reloaded["timing"]!["accumulatedPointSeconds"]!.GetValue<double>()==180,"completed measured durations accumulated separately");
Check(reloaded["events"]![0]!["raw"]==null&&reloaded["events"]![0]!["timing"]!=null,"public API gets timing without raw register");
Console.WriteLine($"PASS {checks} checks. Isolated evidence retained: {dir}");
