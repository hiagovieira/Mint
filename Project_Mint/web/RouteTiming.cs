using System.Globalization;
using System.Text.Json.Nodes;

// Module durations describe physical lubrication. Explicit collectionStartedAt and
// receipt transitions describe operational collection elapsed time, never physical work.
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
        var areaTimes=new JsonObject();
        foreach(var g in points.GroupBy(p=>p["equipmentId"]!=null?"component:"+p["equipmentId"]:"unassigned:"+p["pointId"]))
            areaTimes[g.Key]=Unavailable("Não há eventos confirmados de início/conclusão da área. A soma dos pontos não representa sua duração.");
        var routeTime=Unavailable("Aguardando início da coleta com leitura válida do módulo.");
        var now=DateTimeOffset.UtcNow;
        if(DateTimeOffset.TryParse(run["collectionStartedAt"]?.ToString(),out var start)&&start<=now){
            const string source="collection:tempo operacional sincronizado; não é duração física de lubrificação";
            string? cursor=start.ToString("O");
            var operational=new Dictionary<string,JsonObject>();
            foreach(var p in points){
                var id=p["pointId"]!.ToString();latest.TryGetValue(id,out var e);
                var done=e?["status"]?.ToString()=="done";
                var finish=done?e?["receivedAt"]?.ToString():null;
                var interval=cursor==null?Unavailable("Aguardando a conclusão dos pontos anteriores."):Interval(cursor,finish,done,now,source);
                operational[id]=interval;
                // Duração física fornecida pelo módulo é preservada separadamente.
                var physical=pointTimes[id]!.DeepClone();
                if(interval["seconds"]!=null){pointTimes[id]=interval.DeepClone();pointTimes[id]!["moduleDuration"]=physical;}
                cursor=done&&interval["completedAt"]!=null?interval["completedAt"]!.ToString():null;
            }
            foreach(var g in points.GroupBy(p=>p["equipmentId"]!=null?"component:"+p["equipmentId"]:"unassigned:"+p["pointId"])){
                var times=g.Select(p=>operational[p["pointId"]!.ToString()]).ToArray();
                var begin=times.First()["startedAt"]?.ToString();
                var done=times.All(t=>t["completedAt"]!=null);
                areaTimes[g.Key]=Interval(begin,done?times.Last()["completedAt"]?.ToString():null,done,now,source);
            }
            routeTime=Interval(start.ToString("O"),completed==points.Length&&points.Length>0?cursor:null,completed==points.Length&&points.Length>0,now,source);
            routeTime["reason"]="Tempo operacional desde o início confirmado da coleta. As transições usam a recepção dos registros; não representam o início físico da lubrificação. A duração medida pelo módulo permanece separada em moduleDuration.";
        }
        foreach(var e in visibleEvents.OfType<JsonObject>())if(e["pointId"]!=null)e["timing"]=pointTimes[e["pointId"]!.ToString()]?.DeepClone();
        return new JsonObject{
            ["route"]=routeTime,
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
