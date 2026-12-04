using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

sealed partial class DemoStore : IDisposable, IReadStore
{
    readonly SemaphoreSlim gate = new(1, 1);
    readonly string path;
    readonly FileStream? processLock;
    readonly bool memoryOnly;
    Dictionary<string, List<JsonObject>> data;
    public DemoStore(string directory)
    {
        Directory.CreateDirectory(directory);
        try { processLock = new FileStream(Path.Combine(directory, "demo-data.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
        catch (IOException e) { throw new InvalidOperationException("Outra instância já utiliza este diretório de demonstração, ou o lock está indisponível.", e); }
        path = Path.Combine(directory, "demo-data.json");
        try
        {
        data = File.Exists(path) ? JsonSerializer.Deserialize<Dictionary<string, List<JsonObject>>>(File.ReadAllText(path))
            ?? throw new InvalidDataException("Arquivo de demonstração inválido.") : new();
        if (data.Keys.Any(k => k is not ("__requests" or "__plant") && !Schema.Entities.Any(e => e.Name == k))) throw new InvalidDataException("Entidade desconhecida na persistência.");
        foreach (var entry in data)
            if (entry.Value is null || entry.Value.Any(row => row is null))
                throw new InvalidDataException($"Persistência inválida em {entry.Key}: lista ou registro nulo.");
        foreach (var e in Schema.Entities) data.TryAdd(e.Name, []);
        data.TryAdd("__requests", []);
        data.TryAdd("__plant", []);
        var operationKeys=new HashSet<string>(StringComparer.Ordinal);
        foreach(var operation in data["__requests"])
        {
            if(operation["Key"] is not JsonValue k || !k.TryGetValue<string>(out var key) || string.IsNullOrWhiteSpace(key)
                || !operationKeys.Add(key) || operation["Hash"] is not JsonValue h || !h.TryGetValue<string>(out var hash)
                || hash.Length!=64 || hash.Any(c=>!Uri.IsHexDigit(c)) || operation["Ids"] is not JsonArray ids || ids.Count is <1 or >366
                || ids.Any(n=>n is not JsonValue v || !v.TryGetValue<int>(out var id) || id<=0 || !data["SCHEDULES"].Any(r=>Id(r,"PlanningID")==id)))
                throw new InvalidDataException("Metadados de idempotência inválidos; dados preservados.");
        }
        foreach (var e in Schema.Entities)
        {
            var ids = new HashSet<int>();
            foreach (var row in data[e.Name])
            {
                var id = Id(row, e.IdField);
                if (id <= 0 || !ids.Add(id)) throw new InvalidDataException("ID persistido inválido.");
                Validate(e, row, id, false);
            }
        }
        ValidatePlantLinks(data);
        }
        catch { processLock.Dispose(); throw; }
    }
    internal DemoStore(Dictionary<string,List<JsonObject>> snapshot)
    {
        path="";memoryOnly=true;data=snapshot.ToDictionary(p=>p.Key,p=>p.Value.Select(r=>(JsonObject)r.DeepClone()).ToList());
        foreach(var e in Schema.Entities)data.TryAdd(e.Name,[]);data.TryAdd("__requests",[]);data.TryAdd("__plant",[]);
    }
    public void Dispose() => processLock?.Dispose();
    public async Task<object> Counts()
    {
        await gate.WaitAsync();
        try { return Schema.Entities.ToDictionary(e => e.Name, e => data[e.Name].Count); }
        finally { gate.Release(); }
    }
    public async Task<object> List(string entity, int skip, int take)
    {
        var e = Schema.Get(entity);
        await gate.WaitAsync();
        try
        {
            var selected = data[e.Name].Skip(skip).Take(take).ToArray();
            return new { total = data[e.Name].Count, items = selected.Select(r => r.DeepClone()).ToArray(),
                versions = selected.ToDictionary(r => Id(r, e.IdField).ToString(CultureInfo.InvariantCulture), ETag) };
        }
        finally { gate.Release(); }
    }
    public async Task<JsonObject> Save(string entity, int? id, JsonObject input, string? expectedVersion = null)
    {
        var e = Schema.Get(entity);
        await gate.WaitAsync();
        try
        {
            var rows = data[e.Name];
            var index = id.HasValue ? rows.FindIndex(r => Id(r, e.IdField) == id.Value) : -1;
            if (id.HasValue && index < 0) throw new ApiError(404, "Registro não encontrado.");
            if (id.HasValue)
            {
                if (string.IsNullOrWhiteSpace(expectedVersion)) throw new ApiError(428, "Recarregue o registro antes de editar.");
                if (!string.Equals(expectedVersion, ETag(rows[index]), StringComparison.Ordinal))
                    throw new ApiError(412, "Registro alterado por outra sessão. Recarregue a página antes de salvar.");
            }
            if (!id.HasValue && input.ContainsKey(e.IdField)) throw new ApiError(400, "O identificador é gerado pelo servidor.");
            if (id.HasValue && input.ContainsKey(e.IdField) && Id(input, e.IdField) != id) throw new ApiError(400, "Identificador divergente da URL.");
            int nextId = id ?? checked(rows.Select(r => Id(r, e.IdField)).DefaultIfEmpty(0).Max() + 1);
            var row = Validate(e, input, nextId);
            if(e.Name=="SCHEDULES" && row["GroupTransponderID"] is not null && (!id.HasValue
                || !Same(row["GroupTransponderID"],rows[index]["GroupTransponderID"])
                || WorkflowRules.Active(row) && !WorkflowRules.Active(rows[index])))
                WorkflowRules.CompatibleGroups(WorkflowRules.ParseIds(WorkflowRules.Text(row,"GroupTransponderID")),data);
            var next = data.ToDictionary(p => p.Key, p => new List<JsonObject>(p.Value));
            if (index < 0) next[e.Name].Add(row); else next[e.Name][index] = row;
            WorkflowRules.Apply(next, e.Name, row);
            ValidatePlantLinks(next);
            await Commit(next);
            return (JsonObject)data[e.Name].Single(r=>Id(r,e.IdField)==nextId).DeepClone();
        }
        finally { gate.Release(); }
    }
    JsonObject Validate(Entity e, JsonObject input, int id, bool domainRules=true)
    {
        if (input.Any(p => p.Key != e.IdField && !e.Fields.Any(f => f.Name == p.Key))) throw new ApiError(400, "Campo desconhecido.");
        var row = new JsonObject { [e.IdField] = id };
        foreach (var f in e.Fields)
        {
            var node = input[f.Name];
            if (node is null)
            {
                if (f.Required) throw new ApiError(400, $"{f.Label}: obrigatório.");
                row[f.Name] = null; continue;
            }
            if (node is not JsonValue v) throw new ApiError(400, $"{f.Label}: tipo inválido.");
            if (f.Type is "text" or "date" or "id-list")
            {
                if (!v.TryGetValue<string>(out var text)) throw new ApiError(400, $"{f.Label}: use texto.");
                text = text.Trim();
                if ((f.Required && text.Length == 0) || text.Length > f.MaxLength
                    || text.Any(ch => char.IsControl(ch) && ch != '\n' && ch != '\r' && ch != '\t'))
                    throw new ApiError(400, $"{f.Label}: texto vazio, longo ou inválido.");
                if (f.Type == "date" && text.Length > 0 && !DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    throw new ApiError(400, $"{f.Label}: utilize AAAA-MM-DD.");
                if (f.Options is not null && text.Length > 0 && !f.Options.Contains(text)) throw new ApiError(400, $"{f.Label}: opção inválida.");
                if (f.Type == "id-list" && text.Length > 0)
                {
                    var ids = WorkflowRules.ParseIds(text);
                    if (f.Reference is not null && ids.Any(n => !data[f.Reference].Any(r => Id(r, Schema.Get(f.Reference).IdField) == n)))
                        throw new ApiError(400, $"{f.Label}: referência inexistente.");
                    text = string.Join(";", ids.Order());
                }
                row[f.Name] = text.Length == 0 ? null : JsonValue.Create(text);
            }
            else if (f.Type == "integer")
            {
                if (!v.TryGetValue<int>(out var n) || n < 0) throw new ApiError(400, $"{f.Label}: use inteiro não negativo.");
                if (n == 0 && f.Reference is not null && !f.Required) { row[f.Name] = null; continue; }
                if (f.Reference is not null && !data[f.Reference].Any(r => Id(r, Schema.Get(f.Reference).IdField) == n))
                    throw new ApiError(400, $"{f.Label}: referência inexistente.");
                row[f.Name] = n;
            }
            else
            {
                if (!v.TryGetValue<decimal>(out var n) || n < 0) throw new ApiError(400, $"{f.Label}: use número não negativo.");
                row[f.Name] = n;
            }
            if (f.Unique && row[f.Name] is not null && data[e.Name].Any(r => Id(r, e.IdField) != id && Same(r[f.Name], row[f.Name])
                && !(e.Name=="TRANSPONDERS"&&f.Name=="RFID"&&RfidOwner(id)==RfidOwner(Id(r,e.IdField)))))
                throw new ApiError(409, $"{f.Label}: valor já cadastrado.");
        }
        if (data[e.Name].Any(r => Id(r, e.IdField) != id && e.Fields.All(f => Same(r[f.Name], row[f.Name])))) throw new ApiError(409, "Registro duplicado.");
        if(domainRules) WorkflowRules.Validate(e.Name, row, data);
        return row;
    }
    int RfidOwner(int id){var link=data["__plant"].SingleOrDefault(l=>Id(l,"Child")==id);return link is not null&&Id(link,"Parent")>0?Id(link,"Parent"):id;}
    async Task Commit(Dictionary<string, List<JsonObject>> next)
    {
        if(memoryOnly){data=next;return;}
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(next));
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
        data = next;
    }
    static bool Same(JsonNode? a, JsonNode? b)
    {
        if (a is JsonValue av && b is JsonValue bv && av.TryGetValue<string>(out var at) && bv.TryGetValue<string>(out var bt))
            return string.Equals(at.Normalize(NormalizationForm.FormC), bt.Normalize(NormalizationForm.FormC), StringComparison.OrdinalIgnoreCase);
        return JsonNode.DeepEquals(a, b);
    }
    static string ETag(JsonObject row) => "\"" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(row.ToJsonString()))) + "\"";
    static int Id(JsonObject row, string field) => row[field] is JsonValue v && v.TryGetValue<int>(out var id) ? id : -1;
}
