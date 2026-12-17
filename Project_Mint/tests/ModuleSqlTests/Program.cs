using Microsoft.Data.SqlClient;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

if(args.Contains("--inventory-readonly")){
    Environment.SetEnvironmentVariable("MINT_SQL_USE_LEGACY_CONFIG","true");
    var idArg=args.SingleOrDefault(a=>a.StartsWith("--planning="));
    if(!int.TryParse(idArg?.Split('=')[1],out var planningId)||planningId<=0)throw new Exception("Informe --planning=ID para levantamento somente leitura.");
    var inventoryStore=new SqlReadStore(Path.Combine(Directory.GetCurrentDirectory(),"web"));
    var selection=await inventoryStore.ModuleTransferSelection(planningId);
    var ids=selection["items"]!.AsArray().Select(p=>p!["TransponderID"]!.GetValue<int>()).Take(256).ToArray();
    var inventory=await inventoryStore.ModuleTransferPlan(ids);
    Console.WriteLine(JsonSerializer.Serialize(new{readOnly=true,planningId,availablePlanningPoints=selection["total"]!.GetValue<int>(),routePoints=ids.Length,plantPoints=inventory["plantPointCount"]!.GetValue<int>(),catalogue=inventory["items"]!.AsArray().GroupBy(i=>i!["kind"]!.ToString()).ToDictionary(g=>g.Key,g=>g.Count())}));
    var serialArg=args.SingleOrDefault(a=>a.StartsWith("--serial="));
    if(serialArg!=null){
        var serialText=serialArg.Split('=')[1];if(!long.TryParse(serialText,out var serial)||serial<=0)throw new Exception("Série inválida para consulta do histórico.");
        var builder=new SqlConnectionStringBuilder(SqlTestConnection.Read(Directory.GetCurrentDirectory())){Encrypt=SqlConnectionEncryptOption.Optional,ConnectTimeout=5,ApplicationName="SLI read-only transfer inventory"};
        await using var inventoryConnection=new SqlConnection(builder.ConnectionString);await inventoryConnection.OpenAsync();
        await using var historyCommand=new SqlCommand("SELECT IdTagSend,IdPlanning,NomPlanification FROM dbo.HISTORY_SEND_DATA WHERE NumSerieModule=@serial ORDER BY IdTagSend",inventoryConnection);historyCommand.Parameters.AddWithValue("@serial",serial);
        await using var historyReader=await historyCommand.ExecuteReaderAsync();var sent=new List<object>();var sentIds=new List<int>();
        while(await historyReader.ReadAsync()){sentIds.Add(Convert.ToInt32(historyReader.GetValue(0)));sent.Add(new{pointId=historyReader.GetValue(0),planningId=historyReader.GetValue(1),planningName=historyReader.GetValue(2)});}
        Console.WriteLine(JsonSerializer.Serialize(new{readOnly=true,associatedSerial=serialText,lastConfirmedRoute=sent}));
        var readbackArg=args.SingleOrDefault(a=>a.StartsWith("--verify-readback-dir="));
        if(readbackArg!=null){
            var directory=Path.GetFullPath(readbackArg.Split('=',2)[1]);
            var plantReadback=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(directory,"USB-getdatas.api.json")))!;
            var routeReadback=JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(directory,"USB-getdatas.api_route.json")))!;
            var sentPlan=await inventoryStore.ModuleTransferPlan(sentIds.ToArray());
            ModuleOperations.VerifyRoutes(sentPlan["routes"]!.AsArray(),routeReadback["result"]!["Route"]!.AsArray(),plantReadback["result"]!["LubrificationPoint"]!.AsArray());
            Console.WriteLine(JsonSerializer.Serialize(new{readOnly=true,realReadbackVerified=true,routePoints=sentIds.Count,screenVerified=false}));
        }
    }
    return;
}
if(!args.Contains("--isolated")){Console.WriteLine("Use --isolated: teste cria e remove somente schema aleatório, nunca cadastros dbo.");return;}
var root=Directory.GetCurrentDirectory();var schema="SLI_ModuleTest_"+Guid.NewGuid().ToString("N");var scratch=Path.Combine(Path.GetTempPath(),schema);Directory.CreateDirectory(scratch);
Environment.SetEnvironmentVariable("MINT_SQL_USE_LEGACY_CONFIG","true");Environment.SetEnvironmentVariable("MINT_SQL_TREE_WRITES","true");Environment.SetEnvironmentVariable("MINT_SQL_CHANGE_DIR",scratch);
var raw=SqlTestConnection.Read(root);
var b=new SqlConnectionStringBuilder(raw){Encrypt=SqlConnectionEncryptOption.Optional,ConnectTimeout=5,ApplicationName="SLI isolated module tests"};if(b.DataSource.StartsWith(Environment.MachineName,StringComparison.OrdinalIgnoreCase))b.DataSource="lpc:"+b.DataSource;
await using var cn=new SqlConnection(b.ConnectionString);await cn.OpenAsync();
string[] tables=["MACHINERY","COMPONENTS","LUBRICANTS","TRANSPONDERS","LUBRICATOR","MODULE","HISTORY","HISTORY_REPORT","HISTORY_REPORT_COMMENT","HISTORY_SEND_DATA","SCHEDULES","GROUP_TRANSPONDERS","ERROR_MSG"];
int checks=0;bool created=false;
void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("OK "+name);}
async Task Exec(string sql){await using var c=new SqlCommand(sql,cn);await c.ExecuteNonQueryAsync();}
async Task<object?> Scalar(string sql){await using var c=new SqlCommand(sql,cn);return await c.ExecuteScalarAsync();}
async Task Denied(Func<Task> f,int code,string name){try{await f();throw new Exception("Accepted: "+name);}catch(ApiError e){Check(e.Status==code,name);}}
try
{
    await Exec($"CREATE SCHEMA [{schema}]");created=true;foreach(var t in tables)await Exec($"SELECT TOP(0) * INTO [{schema}].[{t}] FROM dbo.[{t}]");
    await Exec($"INSERT [{schema}].MACHINERY(MachineNumber,MachineName,MachineStatut) VALUES(1,'Plant fixture','ACTIVATED'); INSERT [{schema}].COMPONENTS(ComponentName,MachineryID,ComponentStatus) VALUES('Machine fixture',1,'ACTIVATED'); INSERT [{schema}].LUBRICANTS(LubricantName,LubricantStatus,LubricantDensity) VALUES('Grease fixture','ACTIVATED',0.9); INSERT [{schema}].LUBRICATOR(LubricatorName,RFID,Status) VALUES('Operator fixture','6000000001','ACTIVATED'); INSERT [{schema}].MODULE(ModuleName,NumSerie,Statut) VALUES('Module fixture','123456','ACTIVATED'); INSERT [{schema}].TRANSPONDERS(TransponderName,RFID,ComponentID,LubricantsID,GreaseQuantity,GreaseTolerance,PressureTolerance,RefPressure,Status,AnomalieBouchon,AnomalieFuite,Interval,IntervalUnit) VALUES('Point fixture','AABBCCDDEE',1,1,10,2,5,35,'ACTIVATED',0,0,20,'Semaine(s)')");
    await Exec($"INSERT [{schema}].GROUP_TRANSPONDERS(Nom,ListeNumMachine,NumLubrifiant,EtatMachine,Status) VALUES('Group fixture','1;',1,'Stopped','ACTIVATED'); UPDATE [{schema}].TRANSPONDERS SET RoadsID=1; INSERT [{schema}].SCHEDULES(SchedulesName,PlannedDate,Status,GroupTransponderID) VALUES('Planning fixture',GETDATE(),'ACTIVATED','1;'); INSERT [{schema}].ERROR_MSG(ErrorMsg) VALUES('Reason fixture');");
    var store=new SqlReadStore(Path.Combine(root,"web"),schema);var plan=await store.ModuleTransferPlan([1]);
    Check(plan["items"]!.AsArray().Count==5,"Five current module hierarchy types");Check(plan["users"]![0]!["uuid"]!.ToString()=="6000000001","Real operator RFID, no USERS credentials");Check(!plan.ToJsonString().Contains("Password",StringComparison.OrdinalIgnoreCase),"No login password in plan");Check(plan["routes"]![0]!["uuid"]!.ToString()==SqlReadStore.ModuleUuid("Point",1,"AABBCCDDEE"),"Point UUID identical to current legacy");
    Check(plan["items"]![2]!["values"]![1]!.ToString()!=plan["items"]![0]!["values"]![1]!.ToString()&&plan["items"]![2]!["values"]![2]!.ToString()==plan["items"]![0]!["values"]![1]!.ToString(),"Machine identity is distinct while plant parent reference is preserved");
    Check(plan["items"]![0]!["id"]!.GetValue<int>()==10&&plan["items"]![4]!["id"]!.GetValue<int>()==3001,"RPC identifiers preserve legacy offsets");
    await Exec($"INSERT [{schema}].TRANSPONDERS(TransponderName,RFID,ComponentID,LubricantsID,GreaseQuantity,RefPressure,Status) VALUES('Outside planning','AABBCCDDEF',1,1,5,20,'ACTIVATED'),('Disabled point','AABBCCDDF0',1,1,5,20,'DISABLED')");
    var fullCatalogue=await store.ModuleTransferPlan([1],1,1);
    Check(fullCatalogue["plantPointCount"]!.GetValue<int>()==2&&fullCatalogue["routes"]!.AsArray().Count==1&&fullCatalogue["items"]!.AsArray().Count(i=>i!["kind"]!.ToString()=="LubrificationPoint")==2,"SQL plant includes active point outside planning but route excludes it and disabled points");
    Check((await store.ModuleTransferSelection(1))["total"]!.GetValue<int>()==1,"route grid remains restricted to planning groups after full plant separation");
    var choices=await store.ModuleChoices();Check(choices["planning"]!.AsArray().Count==1&&choices["errors"]![0]!["name"]!.ToString()=="Reason fixture"&&choices["modules"]![0]!["serial"]!.ToString()=="123456","Choices planning operators errors modules, no passwords");
    await Exec($"INSERT [{schema}].MODULE(ModuleName,NumSerie,Statut) VALUES('Disabled duplicate','123456','DISABLED')");
    var contextual=await store.ModuleTransferPlan([1],1,1);await store.ModuleTransferCompleted("123456",[1],1,1,contextual["version"]!.ToString());Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY_SEND_DATA WHERE IdPlanning=1 AND IdTagSend=1"))==1,"Confirmed transfer records actual planning and point");Check(Convert.ToString(await Scalar($"SELECT NomGraisseur FROM [{schema}].HISTORY_SEND_DATA"))=="Operator fixture","Planned operator recorded in transfer history");
    Check(await Scalar($"SELECT DateLastTransfert FROM [{schema}].MODULE WHERE Statut='DISABLED'") is DBNull,"Disabled duplicate does not invalidate active transfer or change its date");
    await store.ModuleTransferCompleted("123456",[1],1,1,contextual["version"]!.ToString());Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY_SEND_DATA"))==1,"Transfer metadata retry replaces rather than duplicates");
    await Denied(async()=>{await store.ModuleTransferPlan([1],999,1);},409,"Unknown planning rejected");await Denied(async()=>{await store.ModuleTransferPlan([1],1,999);},409,"Unknown selected operator rejected");await Exec($"UPDATE [{schema}].TRANSPONDERS SET RoadsID=NULL");await Denied(async()=>{await store.ModuleTransferPlan([1],1,1);},409,"Point outside selected planning groups rejected");await Exec($"UPDATE [{schema}].TRANSPONDERS SET RoadsID=1");
    await Denied(async()=>{await store.ModuleTransferPlan([1,1]);},400,"Duplicate selected point rejected");await Denied(async()=>{await store.ModuleTransferPlan([999]);},409,"Missing selected point rejected");
    JsonArray Records(decimal qty=10,string tag="AABBCCDDEE")=>new(new JsonObject{["Tag"]=tag,["Usuario"]="6000000001",["Quantidade"]=qty,["Pressao Maxima"]=40,["Tempo"]=5});
    var preview=await store.ModuleDownloadPreview(Records(),"123456","tester");Check(preview["rows"]![0]!["type"]!.GetValue<int>()==0,"Within absolute quantity tolerance");Check(preview["rows"]![0]!["user"]!.ToString()=="Operator fixture","Operator RFID resolves name");
    var testRecords=Records();testRecords[0]!["Usuario"]=ModuleTestRecords.User;testRecords[0]!["Flags"]=2147483649;
    var testPreview=await store.ModuleDownloadPreview(testRecords,"123456","tester");
    Check(testPreview["containsTestRecords"]!.GetValue<bool>()&&testPreview["testReportHtml"]!.ToString().Contains("TESTE"),"Synthetic download has dedicated downloadable TESTE report");
    await Denied(async()=>{await store.ModuleDownloadCommit(testPreview["token"]!.ToString(),"tester","");},409,"Synthetic download cannot write production history");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY"))==0,"Synthetic preview and refused commit create no history");
    var anomaly=await store.ModuleDownloadPreview(Records(13),"123456","tester");Check(anomaly["rows"]![0]!["type"]!.GetValue<int>()==1,"Anomaly quantity tolerance");
    var unknown=await store.ModuleDownloadPreview(Records(10,"UNKNOWN"),"123456","tester");Check(unknown["unresolved"]!.GetValue<int>()==1,"Unknown tag exposed for association");await Denied(async()=>{await store.ModuleDownloadCommit(unknown["token"]!.ToString(),"tester","");},409,"Unknown tag never silently dropped or fabricated");
    await Denied(async()=>{await store.ModuleDownloadPreview(Records(),"999","tester");},409,"Unregistered serial rejected");await Denied(async()=>{await store.ModuleDownloadCommit(preview["token"]!.ToString(),"other","");},403,"Preview bound to operator session");
    var missing=Records();missing[0]!.AsObject().Remove("Quantidade");await Denied(async()=>{await store.ModuleDownloadPreview(missing,"123456","tester");},400,"Missing quantity never becomes zero");
    await Denied(async()=>{await store.ModuleDownloadPreview(Records(10," "),"123456","tester");},400,"Empty tag rejected");var invalid=Records();invalid[0]!["Quantidade"]="NaN";await Denied(async()=>{await store.ModuleDownloadPreview(invalid,"123456","tester");},400,"Non-finite quantity rejected");
    var tooLong=Records();tooLong[0]!["Tempo"]=decimal.MaxValue;await Denied(async()=>{await store.ModuleDownloadPreview(tooLong,"123456","tester");},400,"Duration bounded before conversion");
    await Exec($"UPDATE [{schema}].MODULE SET Statut='DISABLED' WHERE IdModule=1");await Denied(async()=>{await store.ModuleDownloadCommit(preview["token"]!.ToString(),"tester","");},409,"Module status revalidated at commit");await Exec($"UPDATE [{schema}].MODULE SET Statut='ACTIVATED' WHERE IdModule=1");
    var comments=new JsonArray(new JsonObject{["index"]=0,["comment"]="Individual fixture comment"});
    await Denied(async()=>{await store.ModuleDownloadCommit(preview["token"]!.ToString(),"tester","",new JsonArray(new JsonObject{["index"]=0,["idError"]=1}));},400,"Normal record cannot receive anomaly reason");
    await Denied(async()=>{await store.ModuleDownloadCommit(preview["token"]!.ToString(),"tester","",new JsonArray(new JsonObject{["index"]=0,["quantity"]=999}));},400,"Adjustments cannot change equipment quantities");
    var saved=JsonSerializer.SerializeToNode(await store.ModuleDownloadCommit(preview["token"]!.ToString(),"tester","Fixture report",comments))!;Check(saved["inserted"]!.GetValue<int>()==1,"Confirmed history insert");Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY_REPORT"))==1,"Report committed atomically");Check(Convert.ToString(await Scalar($"SELECT LubricatorName FROM [{schema}].HISTORY"))=="Operator fixture","Real operator stored in history");Check(Convert.ToDateTime(await Scalar($"SELECT LastLubricationDate FROM [{schema}].TRANSPONDERS"))==DateTime.Today,"Last lubrication updated only on positive quantity");Check(Convert.ToString(await Scalar($"SELECT Comment FROM [{schema}].HISTORY"))=="Individual fixture comment","Individual point comment persisted");
    var replay=JsonSerializer.SerializeToNode(await store.ModuleDownloadCommit(preview["token"]!.ToString(),"tester","Fixture report",comments))!;Check(replay["replayed"]!.GetValue<bool>()&&Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY"))==1,"Lost response retry never duplicates history");
    await Denied(async()=>{await store.ModuleDownloadCommit(preview["token"]!.ToString(),"tester","Changed after commit",comments);},409,"Replay cannot silently change committed annotations");
    var reportId=saved["reportId"]!.GetValue<int>();var reports=await store.ModuleReports();var detail=await store.ModuleReport(reportId);Check(reports["items"]!.AsArray().Count==1&&detail["counts"]!["normal"]!.GetValue<int>()==1,"Actual execution report lists persisted history");Check(detail["header"]!["name"]!.ToString()=="Planning fixture"&&detail["rows"]![0]!["machineName"]!.ToString()=="Plant fixture","Execution report resolves names and planning context");Check(detail["comment"]!.ToString()=="Fixture report","Global report comment exposed");Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY_SEND_DATA"))==0,"Confirmed download clears transfer tracking like current legacy");
    await Denied(async()=>{await store.ModuleDownloadCommit(anomaly["token"]!.ToString(),"tester","");},412,"Stale catalogue preview rejected");
    var next=await store.ModuleDownloadPreview(Records(13),"123456","tester");var edits=new JsonArray(new JsonObject{["index"]=0,["idError"]=1,["action"]="Corrective action fixture",["comment"]="Anomaly point comment"});
    await Denied(async()=>{await store.ModuleDownloadCommit(next["token"]!.ToString(),"tester","",new JsonArray(new JsonObject{["index"]=0,["idError"]=999}));},400,"Unregistered anomaly reason rejected");
    await Denied(async()=>{await store.ModuleDownloadCommit(next["token"]!.ToString(),"tester","",new JsonArray(new JsonObject{["index"]=0},new JsonObject{["index"]=0}));},400,"Duplicate adjustment indices rejected");
    await Exec($"UPDATE [{schema}].ERROR_MSG SET ErrorMsg='Changed reason'");await Denied(async()=>{await store.ModuleDownloadCommit(next["token"]!.ToString(),"tester","",edits);},412,"Reason catalogue change invalidates preview");await Exec($"UPDATE [{schema}].ERROR_MSG SET ErrorMsg='Reason fixture'");
    await store.ModuleDownloadCommit(next["token"]!.ToString(),"tester","",edits);Check(Convert.ToInt32(await Scalar($"SELECT Type FROM [{schema}].HISTORY WHERE QtyInjected=13"))==1,"Anomaly history has legacy type 1");Check(Convert.ToInt32(await Scalar($"SELECT IdError FROM [{schema}].HISTORY WHERE QtyInjected=13"))==1&&Convert.ToString(await Scalar($"SELECT CommentError FROM [{schema}].HISTORY WHERE QtyInjected=13"))=="Corrective action fixture","Selected reason and corrective action persisted");
    await store.ModuleTransferCompleted("123456");Check(await Scalar($"SELECT DateLastTransfert FROM [{schema}].MODULE") is DateTime,"Transfer date persisted for confirmed existing serial");
    Check(Convert.ToInt32(await Scalar($"SELECT COUNT(*) FROM [{schema}].HISTORY"))==2,"Only two intended records persisted in isolated schema");
    Console.WriteLine($"PASS {checks} module SQL checks; no hardware contacted.");
}
finally
{
    if(created){foreach(var table in tables.Reverse())await Exec($"DROP TABLE [{schema}].[{table}]");await Exec($"DROP SCHEMA [{schema}]");}
    if(Path.GetFullPath(scratch).StartsWith(Path.GetTempPath(),StringComparison.OrdinalIgnoreCase))Directory.Delete(scratch,true);
}
