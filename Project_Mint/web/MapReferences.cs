using System.Text.Json.Nodes;
using System.Globalization;

// PME references are independent of routes, transponder programming and SQL history.
sealed class MapReferences(string directory)
{
    static string Normal(string value)=>System.Text.RegularExpressions.Regex.Replace(string.Concat(value.Normalize(System.Text.NormalizationForm.FormD).Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark)),@"\s+"," ").Trim().ToUpperInvariant();
    readonly SemaphoreSlim gate=new(1,1);
    string Folder(string source)=>source is "local" or "sqlserver"?Path.Combine(directory,source):throw new ApiError(400,"Fonte inválida.");
    public async Task<JsonArray> List(string source){await gate.WaitAsync();try{
        var path=Folder(source);var rows=new JsonArray();if(Directory.Exists(path))foreach(var file in Directory.EnumerateFiles(path,"*.json").OrderByDescending(File.GetLastWriteTimeUtc).Take(5000))rows.Add(JsonNode.Parse(await File.ReadAllTextAsync(file)));return rows;
    }finally{gate.Release();}}
    public async Task<JsonObject> Create(string source,string actor,JsonObject body){
        string Text(string key){var value=body[key] is JsonValue v&&v.TryGetValue<string>(out var text)?text.Trim():"";var max=body["pointId"]!=null?255:120;if(value.Length<1||value.Length>max||value.Any(char.IsControl))throw new ApiError(400,"Informe "+key+" com até "+max+" caracteres.");return value;}
        var area=Text("area");var equipment=Text("equipment");
        var pointId=body["pointId"]?.GetValue<int>();
        if(pointId.HasValue&&pointId<=0)throw new ApiError(400,"Ponto inválido.");
        if(!Guid.TryParseExact(body["id"]?.ToString(),"D",out var id))throw new ApiError(400,"Identificador PME inválido.");
        if(body["locationConsent"]?.ToString()!="true"||body["location"] is not JsonObject gps)throw new ApiError(400,"Autorize a localização para cadastrar o PME.");
        double Number(string name,double min,double max){if(gps[name] is not JsonValue v||!v.TryGetValue<double>(out var number)||!double.IsFinite(number)||number<min||number>max)throw new ApiError(400,"Coordenada ou precisão inválida: "+name);return number;}
        var lat=Number("latitude",-90,90);var lon=Number("longitude",-180,180);var accuracy=Number("accuracy",0,100);
        if(!DateTimeOffset.TryParse(gps["capturedAt"]?.ToString(),CultureInfo.InvariantCulture,DateTimeStyles.None,out var captured)||captured<DateTimeOffset.UtcNow.AddSeconds(-90)||captured>DateTimeOffset.UtcNow.AddSeconds(10))throw new ApiError(400,"GPS desatualizado. Capture novamente a posição.");
        var row=new JsonObject{["id"]=id.ToString("D"),["area"]=area,["equipment"]=equipment,["latitude"]=lat,["longitude"]=lon,["accuracy"]=accuracy,["capturedAt"]=captured.ToString("O"),["createdAt"]=DateTimeOffset.UtcNow.ToString("O"),["actor"]=actor};
        if(pointId.HasValue){row["pointId"]=pointId;row["equipmentId"]=body["equipmentId"]?.DeepClone();row["areaId"]=body["areaId"]?.DeepClone();row["point"]=Text("point");}
        await gate.WaitAsync();try{
            var folder=Folder(source);Directory.CreateDirectory(folder);var file=Path.Combine(folder,id.ToString("D")+".json");
            if(File.Exists(file)){var previous=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();if(previous["pointId"]?.ToString()!=body["pointId"]?.ToString()||previous["actor"]?.ToString()!=actor||previous["area"]?.ToString()!=area||previous["equipment"]?.ToString()!=equipment||previous["latitude"]?.GetValue<double>()!=lat||previous["longitude"]?.GetValue<double>()!=lon)throw new ApiError(409,"Identificador PME já utilizado por outro cadastro.");return previous;}
            foreach(var saved in Directory.EnumerateFiles(folder,"*.json")){
                var previous=JsonNode.Parse(await File.ReadAllTextAsync(saved))!.AsObject();
                if(pointId.HasValue?previous["pointId"]?.ToString()==pointId.ToString():previous["pointId"]==null&&Normal(previous["area"]?.ToString()??"")==Normal(area)&&Normal(previous["equipment"]?.ToString()??"")==Normal(equipment))throw new ApiError(409,"Já existe um PME para este ponto. Consulte os cadastros existentes; nenhum novo ponto foi criado.");
            }
            if(Directory.EnumerateFiles(folder,"*.json").Take(5000).Count()>=5000)throw new ApiError(409,"Limite de referências PME atingido.");
            var temp=file+".tmp";try{await File.WriteAllTextAsync(temp,row.ToJsonString());File.Move(temp,file,false);}finally{if(File.Exists(temp))File.Delete(temp);}return row;
        }finally{gate.Release();}
    }
}
