using System.Text.Json.Nodes;
sealed class ApiError(int status,string message):Exception(message){public int Status=>status;}
static class Program{
static async Task Main(){
 var dir=Path.Combine(Path.GetTempPath(),"mint-pme-tests-"+Guid.NewGuid().ToString("N"));var store=new MapReferences(dir);int checks=0;
 void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
 JsonObject Payload()=>new(){["id"]=Guid.NewGuid().ToString("D"),["area"]="Área A",["equipment"]="Equipamento 1",["locationConsent"]=true,["location"]=new JsonObject{["latitude"]=-19.47,["longitude"]=-42.53,["accuracy"]=12d,["capturedAt"]=DateTimeOffset.UtcNow.ToString("O")}};
 async Task Reject(JsonObject b,int code,string label){try{await store.Create("local","tester",b);throw new Exception("Accepted: "+label);}catch(ApiError e){Check(e.Status==code,label);}}
 Check((await store.List("local")).Count==0,"empty list");var body=Payload();var row=await store.Create("local","tester",body);Check(row["area"]!.ToString()=="Área A"&&row["accuracy"]!.GetValue<double>()==12,"names, position and precision persisted");
 await store.Create("local","tester",body);Check((await store.List("local")).Count==1,"retry is idempotent");Check((await store.List("sqlserver")).Count==0,"source isolation");
 var duplicate=Payload();duplicate["area"]="  area   A ";duplicate["equipment"]=" EQUIPAMENTO  1 ";await Reject(duplicate,409,"duplicates ignore case accents and repeated spaces");
 var parallel=Payload();parallel["equipment"]="Equipamento concorrente";var second=(JsonObject)parallel.DeepClone();second["id"]=Guid.NewGuid().ToString("D");await store.Create("sqlserver","tester",parallel);try{await store.Create("sqlserver","tester",second);throw new Exception("Duplicate accepted");}catch(ApiError e){Check(e.Status==409,"second ID cannot duplicate registered equipment");}
 var changed=(JsonObject)body.DeepClone();changed["equipment"]="Outro";await Reject(changed,409,"conflicting retry rejected");
 foreach(var field in new[]{"area","equipment"}){var invalid=Payload();invalid[field]=" ";await Reject(invalid,400,"required "+field);invalid[field]=new string('a',121);await Reject(invalid,400,"length "+field);}
 var noConsent=Payload();noConsent["locationConsent"]=false;await Reject(noConsent,400,"GPS consent required");
 foreach(var (field,value) in new[]{("latitude",91d),("longitude",181d),("accuracy",101d),("accuracy",-1d)}){var invalid=Payload();invalid["location"]![field]=value;await Reject(invalid,400,"invalid "+field+" "+value);}
 var stale=Payload();stale["location"]!["capturedAt"]=DateTimeOffset.UtcNow.AddMinutes(-2).ToString("O");await Reject(stale,400,"fresh position required");
 var reloaded=new MapReferences(dir);Check((await reloaded.List("local")).Count==1,"survives reload");Check(Directory.GetFiles(dir,"*.json",SearchOption.AllDirectories).Length==2,"invalid submissions write nothing");
 Console.WriteLine($"PASS {checks} PME checks. Isolated files: {dir}");
 var plant=new Dictionary<string,List<JsonObject>>{["MACHINERY"]=[new(){["MachineID"]=1,["MachineName"]="Área real"}],["COMPONENTS"]=[new(){["ComponentID"]=2,["ComponentName"]="Bomba real",["MachineryID"]=1}],["TRANSPONDERS"]=[new(){["TransponderID"]=3,["TransponderName"]="Ponto A",["ComponentID"]=2},new(){["TransponderID"]=4,["TransponderName"]="Ponto B",["ComponentID"]=2}]};
 Check(PmePlant.Catalog(plant)["items"]!.AsArray().Count==2,"Full plant hierarchy exposed without requiring route");
 var request=Payload();request["pointId"]=3;request["area"]="Nome falso";request["equipment"]="Nome falso";
 var resolved=PmePlant.Resolve(plant,request);Check(resolved["area"]!.ToString()=="Área real"&&resolved["equipment"]!.ToString()=="Bomba real"&&resolved["point"]!.ToString()=="Ponto A","Names and parents resolved by authoritative plant IDs");
 await store.Create("local","tester",resolved);request["id"]=Guid.NewGuid().ToString("D");request["pointId"]=4;await store.Create("local","tester",PmePlant.Resolve(plant,request));Check((await store.List("local")).Count==3,"Two points of same equipment can have separate PMEs");
 request["id"]=Guid.NewGuid().ToString("D");request["pointId"]=3;await Reject(PmePlant.Resolve(plant,request),409,"Repeated plant point blocked by ID");
 plant["TRANSPONDERS"][0]["Status"]="DISABLED";Check(PmePlant.Catalog(plant)["items"]!.AsArray().Count==1,"Inactive points excluded");try{PmePlant.Resolve(plant,request);throw new Exception("Disabled point accepted");}catch(ApiError e){Check(e.Status==409,"Stale selection rejected after deactivation");}
 plant["COMPONENTS"][0]["ComponentStatus"]="DISABLED";Check(PmePlant.Catalog(plant)["items"]!.AsArray().Count==0,"Inactive parent removes descendant points");
}
}
