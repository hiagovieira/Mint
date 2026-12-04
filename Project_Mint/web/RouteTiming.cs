using System.Globalization;
using System.Text.Json.Nodes;

// Only the documented register duration has a verified device contract today.
// createdAt, baseline, receivedAt, GPS and SQL import dates are NOT execution events.
static class RouteTiming
{
    static readonly string[] DurationKeys=["Tempo","Duração","Duracao","Duration","Time","Duree","DureeGraissage","Tempo Lubrificacao","Tempo Lubrificação"];
    internal static JsonObject Unavailable(string reason)=>new(){["classification"]="unavailable",["seconds"]=null,["startedAt"]=null,["completedAt"]=null,["source"]=null,["reason"]=reason,["plannedSeconds"]=null};

    internal static JsonObject Register(JsonObject? raw)
    {
        var missing=Unavailable("Módulo sem duração válida em segundos; início e conclusão não informados.");
        if(raw==null)return missing;
        var supplied=DurationKeys.Where(k=>raw[k]!=null).ToArray();
        if(supplied.Length==0)return missing;
        decimal? duration=null;
        foreach(var key in supplied){
            if(!decimal.TryParse(raw[key]!.ToString(),NumberStyles.Float,CultureInfo.InvariantCulture,out var value)||value<0||value>315576000||duration.HasValue&&duration.Value!=value)
                return Unavailable("Duração inválida ou campos de duração conflitantes no registro do módulo.");
            duration=value;
        }
        var result=Unavailable("Horários de início e conclusão não fornecidos pelo protocolo; duração medida pelo módulo.");
        result["classification"]="real";result["seconds"]=(double)duration!.Value;result["source"]="module:"+string.Join("/",supplied);return result;
    }

    // Shared calculation for a future verified start/end adapter. Never infer these
    // anchors from communication times. Explicit offsets are mandatory.
    internal static JsonObject Interval(string? start,string? end,bool completed,DateTimeOffset now,string source)
    {
        static bool Parse(string? value,out DateTimeOffset time){time=default;return value!=null&&System.Text.RegularExpressions.Regex.IsMatch(value,@"T.*(?:Z|[+-]\d{2}:\d{2})$")&&DateTimeOffset.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.None,out time);}
        if(!Parse(start,out var begin)||begin>now||completed&&!Parse(end,out _))return Unavailable("Evento de início/conclusão ausente ou inconsistente.");
        var finish=now;if(end!=null&&(!Parse(end,out finish)||finish>now))return Unavailable("Horário de conclusão inconsistente.");
        if(finish<begin)return Unavailable("Conclusão anterior ao início.");
        return new JsonObject{["classification"]="real",["seconds"]=(finish-begin).TotalSeconds,["startedAt"]=begin.ToString("O"),["completedAt"]=end==null?null:finish.ToString("O"),["source"]=source,["plannedSeconds"]=null};
    }

    internal static JsonObject Build(JsonObject run,JsonArray visibleEvents)
    {
        var points=(run["points"] as JsonArray??new()).OfType<JsonObject>().ToArray();
        var all=(run["events"] as JsonArray??new()).OfType<JsonObject>().ToArray();
        var latest=all.Where(e=>e["pointId"]!=null).GroupBy(e=>e["pointId"]!.ToString()).ToDictionary(g=>g.Key,g=>g.Last());
        var pointTimes=new JsonObject();var valid=new List<double>();int completed=0;
        foreach(var p in points){
            var id=p["pointId"]!.ToString();latest.TryGetValue(id,out var e);
            var timing=e==null?Unavailable("Ponto não iniciado; a posição na sequência não confirma execução."):Register(e["raw"] as JsonObject);
            pointTimes[id]=timing;
            if(e?["status"]?.ToString()=="done"){completed++;if(timing["seconds"]!=null)valid.Add(timing["seconds"]!.GetValue<double>());}
        }
        foreach(var e in visibleEvents.OfType<JsonObject>())if(e["pointId"]!=null)e["timing"]=pointTimes[e["pointId"]!.ToString()]?.DeepClone();
        var areaTimes=new JsonObject();
        foreach(var g in points.GroupBy(p=>p["equipmentId"]!=null?"component:"+p["equipmentId"]:"unassigned:"+p["pointId"]))
            areaTimes[g.Key]=Unavailable("Não há eventos confirmados de início/conclusão da área. A soma dos pontos não representa sua duração.");
        return new JsonObject{
            ["route"]=Unavailable("Não há evento confiável de início da rota. Criação, conexão e primeira leitura não comprovam o início físico."),
            ["areas"]=areaTimes,["points"]=pointTimes,["serverNow"]=DateTimeOffset.UtcNow.ToString("O"),
            ["completedWithDuration"]=valid.Count,["completedPoints"]=completed,
            ["accumulatedPointSeconds"]=valid.Count>0?valid.Sum():null,
            ["averagePointSeconds"]=valid.Count>0?valid.Average():null,
            ["remainingSeconds"]=null,["unassignedSeconds"]=null,
            ["longestPointSeconds"]=valid.Count>0?valid.Max():null,["shortestPointSeconds"]=valid.Count>0?valid.Min():null,
            ["reason"]="Estimativas indisponíveis: sem histórico confiável nem horários das coletas. Datas do recebimento não são usadas como execução."
        };
    }
}
