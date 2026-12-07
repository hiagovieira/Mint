using System.Text.Json.Nodes;

static class PmePlant
{
    static int Id(JsonObject o,string key)=>int.TryParse(o[key]?.ToString(),out var id)?id:0;
    static string Text(JsonObject o,string key)=>o[key]?.ToString()??"";
    static bool Active(JsonObject o)=>!new[]{"MachineStatut","ComponentStatus","Status"}.Any(k=>new[]{"DISABLED","CANCELLED"}.Contains(Text(o,k).Trim(),StringComparer.OrdinalIgnoreCase));
    static Dictionary<int,JsonObject> Unique(List<JsonObject> rows,string key)=>rows.Where(Active).GroupBy(o=>Id(o,key)).Where(g=>g.Key>0&&g.Count()==1).ToDictionary(g=>g.Key,g=>g.Single());
    public static JsonObject Catalog(Dictionary<string,List<JsonObject>> data){
        var areas=Unique(data["MACHINERY"],"MachineID");var equipment=Unique(data["COMPONENTS"],"ComponentID");var points=Unique(data["TRANSPONDERS"],"TransponderID");
        var items=new JsonArray();
        foreach(var p in points.Values.OrderBy(p=>Id(p,"TransponderID"))){
            if(!equipment.TryGetValue(Id(p,"ComponentID"),out var e)||!areas.TryGetValue(Id(e,"MachineryID"),out var a))continue;
            items.Add(new JsonObject{["pointId"]=Id(p,"TransponderID"),["point"]=Text(p,"TransponderName"),["equipmentId"]=Id(e,"ComponentID"),["equipment"]=Text(e,"ComponentName"),["areaId"]=Id(a,"MachineID"),["area"]=Text(a,"MachineName")});
        }
        return new JsonObject{["items"]=items};
    }
    public static JsonObject Resolve(Dictionary<string,List<JsonObject>> data,JsonObject request){
        if(request["pointId"] is not JsonValue value||!value.TryGetValue<int>(out var id)||id<=0)throw new ApiError(400,"Selecione um ponto cadastrado na Planta.");
        var match=Catalog(data)["items"]!.AsArray().OfType<JsonObject>().SingleOrDefault(p=>Id(p,"pointId")==id)??throw new ApiError(409,"O ponto ou seus pais foram desativados ou alterados. Atualize a Planta antes de confirmar.");
        var result=(JsonObject)request.DeepClone();foreach(var entry in match)result[entry.Key]=entry.Value?.DeepClone();return result;
    }
}
