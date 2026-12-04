using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

sealed partial class DemoStore
{
    public async Task<Dictionary<string,List<JsonObject>>> Snapshot()
    {
        await gate.WaitAsync();
        try { return data.ToDictionary(p=>p.Key,p=>p.Value.Select(r=>(JsonObject)r.DeepClone()).ToList()); }
        finally { gate.Release(); }
    }
    public async Task<object> Generate(RecurrenceRequest request, string key, bool preview)
    {
        if (key.Length is <8 or >100 || key.Any(c=>!char.IsAsciiLetterOrDigit(c) && c!='-' && c!='_'))
            throw new ApiError(400,"Informe uma chave de operação válida (8–100 caracteres).");
        var dates=Recurrence.Expand(request);
        var normalized=request with {Name=request.Name.Trim().Normalize(NormalizationForm.FormC),Groups=request.Groups.Order().ToArray(),Weekdays=(request.Weekdays??[]).Order().ToArray(),Until=string.IsNullOrEmpty(request.Until)?null:request.Until};
        var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(normalized))));
        await gate.WaitAsync();
        try
        {
            var previous=data["__requests"].FirstOrDefault(r=>r["Key"]?.GetValue<string>()==key);
            if(previous is not null)
            {
                if(previous["Hash"]?.GetValue<string>()!=hash) throw new ApiError(409,"Chave de operação já utilizada com outro conteúdo.");
                return new {replayed=true,created=0,dates=dates.Select(d=>d.ToString("yyyy-MM-dd")).ToArray(),ids=previous["Ids"]?.DeepClone()};
            }
            WorkflowRules.CompatibleGroups(request.Groups,data);
            foreach(var point in data["TRANSPONDERS"].Where(p=>request.Groups.Contains(WorkflowRules.Int(p,"RoadsID")) && WorkflowRules.Active(p)))
                WorkflowRules.Validate("TRANSPONDERS",point,data);
            if(preview) return new {preview=true,dates=dates.Select(d=>d.ToString("yyyy-MM-dd")).ToArray(),count=dates.Length};
            if(data["__requests"].Count>=5000) throw new ApiError(409,"Limite de séries atingido para este armazenamento local.");
            var next=data.ToDictionary(p=>p.Key,p=>new List<JsonObject>(p.Value));
            var ids=new JsonArray();
            int nextId=checked(data["SCHEDULES"].Select(r=>Id(r,"PlanningID")).DefaultIfEmpty(0).Max()+1);
            foreach(var date in dates)
            {
                var input=new JsonObject { ["SchedulesName"]=normalized.Name,["PlannedDate"]=date.ToString("yyyy-MM-dd"),
                    ["Status"]="ACTIVATED",["Comment"]=request.Comment,["GroupTransponderID"]=string.Join(";",normalized.Groups),["TypePlanning"]=1 };
                // Impede série equivalente recriada com chave diferente, inclusive em chamadas concorrentes.
                if(next["SCHEDULES"].Any(r=>WorkflowRules.Text(r,"SchedulesName").Equals(normalized.Name,StringComparison.OrdinalIgnoreCase)
                    && WorkflowRules.Text(r,"PlannedDate")==date.ToString("yyyy-MM-dd") && WorkflowRules.Text(r,"GroupTransponderID")==string.Join(";",normalized.Groups)))
                    throw new ApiError(409,"Já existe planejamento com este nome, data e grupos. Nenhuma ocorrência foi criada.");
                var row=Validate(Schema.Get("SCHEDULES"),input,nextId); next["SCHEDULES"].Add(row); ids.Add(nextId++);
            }
            next["__requests"].Add(new JsonObject { ["Key"]=key,["Hash"]=hash,["Ids"]=ids.DeepClone() });
            await Commit(next);
            return new {replayed=false,created=dates.Length,dates=dates.Select(d=>d.ToString("yyyy-MM-dd")).ToArray(),ids};
        }
        finally { gate.Release(); }
    }
    public async Task<JsonObject> SetStatus(string entity,int id,bool active,string version)
    {
        var e=Schema.Get(entity); var snap=await Snapshot();
        var row=snap[e.Name].FirstOrDefault(r=>Id(r,e.IdField)==id) ?? throw new ApiError(404,"Registro não encontrado.");
        string field=e.Name switch {"MACHINERY"=>"MachineStatut","COMPONENTS"=>"ComponentStatus","LUBRICANTS"=>"LubricantStatus","MODULE"=>"Statut",_=>"Status"};
        row[field]=active?"ACTIVATED":"DISABLED";
        return await Save(e.Name,id,row,version);
    }
    public async Task<object> Import(string entity, List<JsonObject> inputs)
    {
        var e=Schema.Get(entity);
        if(inputs.Count is <1 or >2000) throw new ApiError(400,"Importe de 1 a 2000 linhas por arquivo.");
        await gate.WaitAsync();
        var original=data;
        try
        {
            var next=data.ToDictionary(p=>p.Key,p=>new List<JsonObject>(p.Value));
            // Validação passa a enxergar linhas anteriores do lote, ainda sem gravar em disco.
            data=next; int created=0,skipped=0;
            foreach(var input in inputs)
            {
                var suppliedId=input[e.IdField];
                if(suppliedId is not null)
                {
                    int id=Id(input,e.IdField);
                    var existing=next[e.Name].FirstOrDefault(r=>Id(r,e.IdField)==id);
                    if(existing is null) throw new ApiError(409,"ID importado não existe. Use o modelo sem ID para novos cadastros.");
                    var cleaned=(JsonObject)input.DeepClone();
                    foreach(var field in e.Fields.Where(f=>f.Type=="text"))
                        if(cleaned[field.Name] is JsonValue textValue && textValue.TryGetValue<string>(out var text) && text.StartsWith('\'')
                            && existing[field.Name] is JsonValue oldValue && oldValue.TryGetValue<string>(out var oldText) && text[1..]==oldText)
                            cleaned[field.Name]=oldText; // Remove apenas proteção de fórmula comprovada pelo ID existente.
                    var candidate=Validate(e,cleaned,id);
                    if(!e.Fields.All(f=>Same(existing[f.Name],candidate[f.Name]))) throw new ApiError(409,"Importação não sobrescreve IDs existentes com conteúdo diferente.");
                    skipped++; continue;
                }
                int nextId=checked(next[e.Name].Select(r=>Id(r,e.IdField)).DefaultIfEmpty(0).Max()+1);
                // Primeiro compara todos os campos normalizáveis; duplicatas exatas são idempotentes.
                var matching=next[e.Name].FirstOrDefault(r=>e.Fields.All(f=>f.Name=="RoadsID" && input[f.Name] is null || Same(r[f.Name],input[f.Name])));
                if(matching is not null) {skipped++;continue;}
                var row=Validate(e,input,nextId);
                if(e.Name=="SCHEDULES" && row["GroupTransponderID"] is not null)
                    WorkflowRules.CompatibleGroups(WorkflowRules.ParseIds(WorkflowRules.Text(row,"GroupTransponderID")),next);
                next[e.Name].Add(row);WorkflowRules.Apply(next,e.Name,row);created++;
            }
            ValidatePlantLinks(next);
            await Commit(next);
            return new {created,skipped,total=next[e.Name].Count};
        }
        catch {data=original;throw;}
        finally {gate.Release();}
    }
}

static class WebReports
{
    public static object Route(Dictionary<string,List<JsonObject>> data,int id)
    {
        var schedule=data["SCHEDULES"].SingleOrDefault(r=>WorkflowRules.Int(r,"PlanningID")==id) ?? throw new ApiError(404,"Planejamento não encontrado.");
        var groupText=WorkflowRules.Text(schedule,"GroupTransponderID");
        var groups=groupText=="" ? [] : WorkflowRules.ParseIds(groupText);
        groups=groups.Where(id=>data["GROUP_TRANSPONDERS"].Any(g=>WorkflowRules.Int(g,"NumGroupTransponder")==id && WorkflowRules.Active(g))).ToArray();
        var points=data["TRANSPONDERS"].Where(p=>groups.Contains(WorkflowRules.Int(p,"RoadsID")) && WorkflowRules.Active(p))
            .Where(p=>{
                var c=data["COMPONENTS"].Single(r=>WorkflowRules.Int(r,"ComponentID")==WorkflowRules.Int(p,"ComponentID"));
                var m=data["MACHINERY"].Single(r=>WorkflowRules.Int(r,"MachineID")==WorkflowRules.Int(c,"MachineryID"));
                return WorkflowRules.Active(c)&&WorkflowRules.Active(m);
            }).OrderBy(p=>WorkflowRules.Int(p,"TransponderID")).Select(p=>
            {
                var c=data["COMPONENTS"].Single(r=>WorkflowRules.Int(r,"ComponentID")==WorkflowRules.Int(p,"ComponentID"));
                var m=data["MACHINERY"].Single(r=>WorkflowRules.Int(r,"MachineID")==WorkflowRules.Int(c,"MachineryID"));
                var l=data["LUBRICANTS"].Single(r=>WorkflowRules.Int(r,"LubricantID")==WorkflowRules.Int(p,"LubricantsID"));
                return new {pointId=WorkflowRules.Int(p,"TransponderID"),machine=WorkflowRules.Text(m,"MachineName"),component=WorkflowRules.Text(c,"ComponentName"),
                    name=WorkflowRules.Text(p,"TransponderName"),rfid=WorkflowRules.Text(p,"RFID"),lubricant=WorkflowRules.Text(l,"LubricantName"),
                    quantity=WorkflowRules.Number(p,"GreaseQuantity"),unit=WorkflowRules.Text(p,"GreaseUnit"),pressure=WorkflowRules.Number(p,"RefPressure")};
            }).ToArray();
        return new {kind="rota-planejada",notice="Quantidades e pressões de referência, não consumo ou execução medidos.",schedule=schedule.DeepClone(),points,
            totals=points.GroupBy(p=>new{p.lubricant,p.unit}).Select(g=>new{g.Key.lubricant,g.Key.unit,quantity=g.Sum(p=>p.quantity),points=g.Count()}).ToArray()};
    }
    public static object Calendar(Dictionary<string,List<JsonObject>> data,string month)
    {
        if(!DateOnly.TryParseExact(month+"-01","yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var start) || start.Year>=9999)
            throw new ApiError(400,"Mês inválido; utilize AAAA-MM.");
        var end=start.AddMonths(1);
        return new{month,items=data["SCHEDULES"].Where(r=>DateOnly.TryParseExact(WorkflowRules.Text(r,"PlannedDate"),"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date) && date>=start && date<end)
            .OrderBy(r=>WorkflowRules.Text(r,"PlannedDate")).Select(r=>r.DeepClone()).ToArray()};
    }
}
