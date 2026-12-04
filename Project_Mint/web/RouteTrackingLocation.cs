using System.Globalization;
using System.Text.Json.Nodes;

sealed partial class RouteTracking
{
    static bool FreshLocation(JsonObject run,string device){
        var sharing=run["locationSharing"] as JsonObject;var location=run["location"] as JsonObject;
        return sharing?["active"]?.GetValue<bool>()==true&&Text(sharing,"deviceId")==device&&location!=null
            &&DateTimeOffset.TryParse(Text(location,"capturedAt"),out var captured)&&captured>DateTimeOffset.UtcNow.AddSeconds(-90)
            &&DateTimeOffset.TryParse(Text(location,"receivedAt"),out var received)&&received>DateTimeOffset.UtcNow.AddSeconds(-90);
    }
    static JsonObject ValidateLocation(JsonObject body){
        if(body["locationConsent"] is not JsonValue consent||!consent.TryGetValue<bool>(out var accepted)||!accepted)
            throw new ApiError(400,"Compartilhamento da localização exige consentimento explícito.");
        if(body["location"] is not JsonObject location)throw new ApiError(400,"Informe uma localização atual do telefone.");
        double Coordinate(string key,double min,double max){
            if(location[key] is not JsonValue v||!v.TryGetValue<double>(out var n)||!double.IsFinite(n)||n<min||n>max)throw new ApiError(400,"Localização inválida: "+key);
            return n;
        }
        var latitude=Coordinate("latitude",-90,90);var longitude=Coordinate("longitude",-180,180);var accuracy=Coordinate("accuracy",0,100000);
        if(location["capturedAt"] is not JsonValue time||!time.TryGetValue<string>(out var text)||!DateTimeOffset.TryParse(text,CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind,out var captured)
            ||captured<DateTimeOffset.UtcNow.AddSeconds(-90)||captured>DateTimeOffset.UtcNow.AddSeconds(10))throw new ApiError(400,"Localização antiga ou com horário inválido. Solicite uma nova posição ao GPS.");
        return new JsonObject{["latitude"]=latitude,["longitude"]=longitude,["accuracy"]=accuracy,["capturedAt"]=captured.ToUniversalTime().ToString("O"),["receivedAt"]=DateTimeOffset.UtcNow.ToString("O")};
    }
    static void ApplyLocation(JsonObject run,string device,JsonObject location){
        var previous=run["location"] as JsonObject;
        if(previous!=null&&DateTimeOffset.Parse(Text(previous,"capturedAt"),CultureInfo.InvariantCulture)>DateTimeOffset.Parse(Text(location,"capturedAt"),CultureInfo.InvariantCulture))
            throw new ApiError(409,"Uma posição mais recente já foi recebida; descarte a leitura antiga.");
        var sharing=run["locationSharing"] as JsonObject;
        var consentAt=sharing!=null&&Text(sharing,"deviceId")==device&&sharing["active"]?.GetValue<bool>()==true?Text(sharing,"consentAt"):DateTimeOffset.UtcNow.ToString("O");
        run["locationSharing"]=new JsonObject{["active"]=true,["deviceId"]=device,["consentAt"]=consentAt,["actor"]=run["collector"]?["actor"]?.ToString()??Text(run,"actor")};
        location["deviceName"]=run["collector"]?["name"]?.DeepClone();run["location"]=location;
        var trail=run["locations"] as JsonArray;if(trail==null){trail=new JsonArray();run["locations"]=trail;}
        // Keep a bounded route history; never append every stationary GPS callback.
        var last=trail.LastOrDefault() as JsonObject;
        if(last==null||(DateTimeOffset.Parse(Text(location,"capturedAt"),CultureInfo.InvariantCulture)-DateTimeOffset.Parse(Text(last,"capturedAt"),CultureInfo.InvariantCulture)).TotalSeconds>=15){
            trail.Add(location.DeepClone());while(trail.Count>1000)trail.RemoveAt(0);
        }
        var cutoff=DateTimeOffset.UtcNow.AddHours(-24);while(trail.Count>0&&DateTimeOffset.Parse(Text(trail[0]!.AsObject(),"capturedAt"),CultureInfo.InvariantCulture)<cutoff)trail.RemoveAt(0);
    }
    public async Task<JsonObject> Location(string source,string id,string actor,JsonObject body,bool stop=false,PhoneGrant? phone=null){
        var device=Device(body);var location=stop?null:ValidateLocation(body);
        await gate.WaitAsync();try{
            var run=await Read(source,id);var binding=run["collector"] as JsonObject;
            if(binding==null||Text(binding,"deviceId")!=device)throw new ApiError(409,"Este telefone não está vinculado ao acompanhamento.");
            DemandCollector(run,source,actor,device,phone,true);
            if(stop){if(run["locationSharing"] is JsonObject sharing&&Text(sharing,"deviceId")==device){sharing["active"]=false;sharing["stoppedAt"]=DateTimeOffset.UtcNow.ToString("O");}}
            else{
                if(binding["requiresLocation"]?.GetValue<bool>()!=true||run["locationSharing"] is not JsonObject sharing||sharing["active"]?.GetValue<bool>()!=true||Text(sharing,"deviceId")!=device)
                    throw new ApiError(409,"Compartilhamento interrompido. Vincule novamente com sua autorização de localização.");
                await CheckOtherCollector(source,run,device);ApplyLocation(run,device,location!);binding["lastSeenAt"]=DateTimeOffset.UtcNow.ToString("O");
            }
            await Save(source,run);return View(run);
        }finally{gate.Release();}
    }
}
