using System.Text.Json.Nodes;

sealed partial class RouteTracking
{
    static void ApplyModuleRoute(JsonObject run,JsonObject body)
    {
        if(body["moduleRoute"] is null)return;
        if(body["moduleRoute"] is not JsonObject scope||scope["version"]?.ToString()!="1"||Text(scope,"source")!="module:getdatas.api?route"||scope["pointUuids"] is not JsonArray ids||ids.Count>10000)throw new ApiError(400,"Rota informada pelo módulo inválida.");
        if(Text(scope,"serial")!=Text(run,"serial")||Text(body,"serial")!=Text(run,"serial"))throw new ApiError(409,"A rota lida pertence a outro módulo.");
        var seen=new HashSet<Guid>();foreach(var item in ids){if(item is not JsonValue v||!v.TryGetValue<string>(out var text)||!Guid.TryParseExact(text,"D",out var id)||id==Guid.Empty||!seen.Add(id))throw new ApiError(400,"UUID inválido ou duplicado na rota do módulo.");}
        var now=DateTimeOffset.UtcNow;
        if(!DateTimeOffset.TryParse(Text(scope,"collectedAt"),out var at)||at<now.AddSeconds(-15)||at>now.AddSeconds(5))return;
        if(run["confirmedModuleRoute"] is JsonObject old&&DateTimeOffset.TryParse(Text(old,"collectedAt"),out var prior)&&at<prior)return;
        run["confirmedModuleRoute"]=scope.DeepClone();run["enforceModuleRoute"]=true;
    }
    public async Task<JsonObject> SynchronizeModuleRoute(string source,string id,JsonObject scope)
    {
        await gate.WaitAsync();try{var run=await Read(source,id);ApplyModuleRoute(run,new JsonObject{["serial"]=Text(run,"serial"),["moduleRoute"]=scope.DeepClone()});await Save(source,run);return View(run);}finally{gate.Release();}
    }
    static JsonObject ScopeRun(JsonObject original)
    {
        if(original["enforceModuleRoute"]?.GetValue<bool>()!=true)return original;
        var run=(JsonObject)original.DeepClone();
        var uuids=(run["confirmedModuleRoute"]?["pointUuids"] as JsonArray??new()).Select(n=>Normal(n!.ToString())).ToHashSet();
        var order=(run["confirmedModuleRoute"]?["pointUuids"] as JsonArray??new()).Select((n,i)=>(Uuid:Normal(n!.ToString()),Index:i)).ToDictionary(x=>x.Uuid,x=>x.Index);
        run["points"]=new JsonArray(run["points"]!.AsArray().OfType<JsonObject>().GroupBy(p=>Normal(Text(p,"uuid"))).Where(g=>g.Count()==1&&uuids.Contains(g.Key)).Select(g=>g.First()).OrderBy(p=>order[Normal(Text(p,"uuid"))]).Select(p=>(JsonNode?)p.DeepClone()).ToArray());
        var ids=run["points"]!.AsArray().OfType<JsonObject>().Select(p=>Int(p,"pointId")).ToHashSet();
        run["events"]=new JsonArray(run["events"]!.AsArray().OfType<JsonObject>().Where(e=>e["pointId"]==null||ids.Contains(Int(e,"pointId"))).Select(e=>(JsonNode?)e.DeepClone()).ToArray());
        return run;
    }
}
