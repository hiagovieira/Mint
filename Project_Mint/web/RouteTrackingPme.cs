using System.Text.Json.Nodes;

sealed partial class RouteTracking
{
    public async Task<JsonObject> AssignPMEs(string source,string id,string actor,JsonObject body,JsonArray references){
        if(body["confirmed"]?.ToString()!="true"||body["links"] is not JsonArray links||links.Count>256)throw new ApiError(400,"Confirme os vínculos PME (até 256 equipamentos).");
        await gate.WaitAsync();try{
            var run=await Read(source,id);
            if(Text(run,"actor")!=actor)throw new ApiError(403,"Somente quem atribuiu a rota pode configurar seus PMEs.");
            var equipment=run["points"]!.AsArray().OfType<JsonObject>().Select(p=>Int(p,"equipmentId")).ToHashSet();
            var ids=references.OfType<JsonObject>().Select(p=>Text(p,"id")).ToHashSet();
            var used=new HashSet<string>();var pmes=new HashSet<string>();var validated=new JsonArray();
            foreach(var item in links){
                if(item is not JsonObject link||link["equipmentId"] is not JsonValue number||!number.TryGetValue<int>(out var eid)||!equipment.Contains(eid))throw new ApiError(400,"Equipamento inválido na rota PME.");
                int? pointId=null;if(link["pointId"]!=null){if(link["pointId"] is not JsonValue pv||!pv.TryGetValue<int>(out var pid)||!run["points"]!.AsArray().OfType<JsonObject>().Any(p=>Int(p,"pointId")==pid&&Int(p,"equipmentId")==eid))throw new ApiError(400,"Ponto não pertence ao equipamento da rota.");pointId=pid;}
                if(!used.Add(pointId.HasValue?"point:"+pointId:"equipment:"+eid))throw new ApiError(400,"Ponto ou equipamento repetido.");
                var pme=Text(link,"pmeId");if(!ids.Contains(pme)||!pmes.Add(pme))throw new ApiError(400,"PME ausente ou repetido. Cada equipamento deve ter sua própria referência.");
                var reference=references.OfType<JsonObject>().Single(p=>Text(p,"id")==pme);if(reference["pointId"]!=null&&(!pointId.HasValue||Int(reference,"pointId")!=pointId||Int(reference,"equipmentId")!=eid))throw new ApiError(400,"O PME já está vinculado a outro ponto da Planta.");
                var entry=new JsonObject{["equipmentId"]=eid,["pmeId"]=pme};if(pointId.HasValue)entry["pointId"]=pointId;validated.Add(entry);
            }
            run["pmePlan"]=validated;run["pmePlanUpdatedAt"]=DateTimeOffset.UtcNow.ToString("O");run["pmePlanUpdatedBy"]=actor;
            await Save(source,run);return View(run);
        }finally{gate.Release();}
    }
}
