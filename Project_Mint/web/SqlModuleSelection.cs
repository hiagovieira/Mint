using System.Data;
using System.Text.Json.Nodes;

sealed partial class SqlReadStore
{
    internal static JsonObject ModuleSelection(Dictionary<string,List<JsonObject>> data,int planningId)
    {
        var plan=data["SCHEDULES"].SingleOrDefault(p=>ModuleInt(p,"PlanningID")==planningId&&ModuleString(p,"Status").Trim()=="ACTIVATED")??throw new ApiError(409,"Selecione um planejamento ativo.");
        var groups=ModuleString(plan,"GroupTransponderID").Split(';',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries).Select(s=>int.TryParse(s,out var id)&&id>0?id:throw new ApiError(409,"Grupo inválido no planejamento.")).ToHashSet();
        var rows=new JsonArray();
        foreach(var p in data["TRANSPONDERS"].Where(p=>ModuleString(p,"Status").Trim()=="ACTIVATED"&&groups.Contains(ModuleInt(p,"RoadsID"))))
        {
            var row=(JsonObject)p.DeepClone();
            var component=data["COMPONENTS"].SingleOrDefault(c=>ModuleInt(c,"ComponentID")==ModuleInt(p,"ComponentID"));
            var machine=component==null?null:data["MACHINERY"].SingleOrDefault(m=>ModuleInt(m,"MachineID")==ModuleInt(component,"MachineryID"));
            var lubricant=data["LUBRICANTS"].SingleOrDefault(l=>ModuleInt(l,"LubricantID")==ModuleInt(p,"LubricantsID"));
            var group=data["GROUP_TRANSPONDERS"].SingleOrDefault(g=>ModuleInt(g,"NumGroupTransponder")==ModuleInt(p,"RoadsID"));
            row["lineName"]=machine==null?"":ModuleString(machine,"MachineName");
            row["machineName"]=component==null?"":ModuleString(component,"ComponentName");
            row["lubricantName"]=lubricant==null?"":ModuleString(lubricant,"LubricantName");
            row["density"]=lubricant?["LubricantDensity"]?.DeepClone();
            row["groupName"]=group==null?"":ModuleString(group,"Nom");
            row["lastDuration"]=null;
            rows.Add(row);
        }
        return new JsonObject{["planning"]=plan.DeepClone(),["items"]=rows,["total"]=rows.Count};
    }
    public async Task<JsonObject> ModuleTransferSelection(int planningId)
    {
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        var data=await ReadModuleData(cn,tx);var result=ModuleSelection(data,planningId);var rows=result["items"]!.AsArray();
        // Same history rule as SelectLastGreaseTimeFromIdNipple: latest Type=0.
        foreach(var batch in rows.OfType<JsonObject>().Chunk(500))
        {
            var parameters=batch.Select((row,i)=>("@p"+i,(object)ModuleInt(row,"TransponderID"))).ToArray();
            var ids=string.Join(',',parameters.Select(p=>p.Item1));
            var durations=await ModuleQuery(cn,tx,"SELECT p.TransponderID AS id,h.DureeGraissage AS duration FROM dbo.TRANSPONDERS p WITH(HOLDLOCK) OUTER APPLY (SELECT TOP(1) DureeGraissage FROM dbo.HISTORY WITH(HOLDLOCK) WHERE IdNipple=p.TransponderID AND Type=0 ORDER BY LubrifiantDate DESC,IdHistory DESC) h WHERE p.TransponderID IN ("+ids+")",parameters);
            var values=durations.OfType<JsonObject>().ToDictionary(r=>ModuleInt(r,"id"));
            foreach(var row in batch)if(values.TryGetValue(ModuleInt(row,"TransponderID"),out var value))row["lastDuration"]=value["duration"]?.DeepClone();
        }
        result["version"]=ConfigurationVersion(data);tx.Commit();return result;
    }
}
