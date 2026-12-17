using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

sealed partial class RouteTracking
{
    // Optional extension to getdatas.api?registers. V1.34 does not expose this
    // contract: register history must never be substituted for current status.
    static void ApplyModuleStatus(JsonObject run,JsonObject body,List<JsonObject>? lubricators)
    {
        if(body["moduleStatus"] is null){run["liveModuleStatus"]=null;return;}
        if(body["moduleStatus"] is not JsonObject status)throw new ApiError(400,"Status do módulo inválido.");
        string Required(string key,int max){
            if(status[key] is not JsonValue v||!v.TryGetValue<string>(out var text)||string.IsNullOrWhiteSpace(text)||text.Length>max||text.Any(char.IsControl))throw new ApiError(400,"Status do módulo inválido: "+key);
            return text;
        }
        long Counter(string key){if(status[key] is not JsonValue v||!v.TryGetValue<long>(out var n)||n<0||n>9007199254740991L)throw new ApiError(400,"Contador inválido no status: "+key);return n;}
        if(status["version"]?.ToString() is "2" or "3" or "4"){ApplyDirectSnapshot(run,body,status);return;}
        if(status["version"]?.ToString()!="1")throw new ApiError(400,"Versão de telemetria não suportada.");
        var serial=Required("serial",19);
        if(body["serial"]?.ToString()!=serial||serial!=Text(run,"serial"))throw new ApiError(409,"A série do status não corresponde ao módulo associado.");
        var boot=Required("bootId",64);if(!Regex.IsMatch(boot,@"\A[A-Za-z0-9_-]{8,64}\z"))throw new ApiError(400,"Identidade de inicialização inválida.");
        var sequence=Counter("sequence");var uptime=Counter("uptimeMs");
        if(status["lubricating"] is not JsonValue flag||!flag.TryGetValue<bool>(out var lubricating))throw new ApiError(400,"Estado de lubrificação inválido.");
        var mode=Required("mode",8);if(mode is not ("route" or "plant" or "idle"))throw new ApiError(400,"Modo do módulo inválido.");
        string? userId=null,userName=null;
        if(status["userId"]!=null){userId=Required("userId",36);if(!Guid.TryParse(userId,out _)&&!Regex.IsMatch(userId,@"\A[0-9A-Fa-f]{10}\z"))throw new ApiError(400,"Identificação do lubrificador inválida.");}
        if(status["userName"]!=null)userName=Required("userName",120);
        // An unidentified device must not supply a name that looks identified.
        if(userId==null)userName=null;
        else{
            var normal=SqlReadStore.ModuleNormalize(userId);
            var matches=(lubricators??[]).Where(l=>SqlReadStore.ModuleNormalize(ModuleOperations.UserId(Int(l,"IdLubricator"),Text(l,"RFID")))==normal||SqlReadStore.ModuleNormalize(SqlReadStore.ModuleUuid("User",Int(l,"IdLubricator"),Text(l,"RFID")))==normal).ToArray();
            if(matches.Length==1)userName=Text(matches[0],"LubricatorName");
            else if(matches.Length>1)userName=null;
        }
        var now=DateTimeOffset.UtcNow;
        // Offline queue replay must not revive old telemetry as live activity.
        if(!DateTimeOffset.TryParse(Text(body,"moduleStatusCollectedAt"),out var sampled)||sampled<now.AddSeconds(-15)||sampled>now.AddSeconds(5))return;
        var previous=run["liveModuleStatus"] as JsonObject;
        if(previous!=null&&Text(previous,"bootId")==boot){
            if(sequence<=previous["sequence"]!.GetValue<long>()||uptime<previous["uptimeMs"]!.GetValue<long>())return;
        }
        run["liveModuleStatus"]=new JsonObject{["userId"]=userId,["userName"]=userName,["lubricating"]=lubricating,["mode"]=mode,["bootId"]=boot,["sequence"]=sequence,["uptimeMs"]=uptime,["collectedAt"]=sampled.ToUniversalTime().ToString("O"),["receivedAt"]=now.ToString("O")};
    }
    static void ApplyDirectSnapshot(JsonObject run,JsonObject body,JsonObject status)
    {
        // The audited binary extension samples directly for each HTTP response.
        // Do not invent UUID, uptime, mode, boot ID or sequence for this firmware.
        var pointSupported=status["version"]?.ToString()=="4";
        if(status["source"]?.ToString()!=(pointSupported?"direct-point-v134":"direct-snapshot-v134")||status["mode"]?.ToString()!="unknown")throw new ApiError(400,"Origem de telemetria incompatível.");
        if(body["serial"] is not JsonValue serial||!serial.TryGetValue<string>(out var actual)||actual!=Text(run,"serial"))throw new ApiError(409,"A telemetria exige a série física consultada do módulo associado.");
        bool Flag(string key){if(status[key] is not JsonValue flag||!flag.TryGetValue<bool>(out var value))throw new ApiError(400,"Estado inválido na telemetria: "+key);return value;}
        var identified=Flag("userIdentified");var armed=Flag("applicationActive");var flow=Flag("flowDetected");var applying=Flag("lubricating");
        if(applying!=(armed&&flow))throw new ApiError(400,"Estados de aplicação e fluxo inconsistentes.");
        // V1.37/version3 exposed the cached lubricant UUID, not the point.
        // Keep its operator/flow feedback, but never trust its point identity.
        string? activePointUuid=null;
        if(pointSupported){
            if(!status.ContainsKey("activePointUuid"))throw new ApiError(400,"Identificação do ponto ausente na telemetria.");
            if(status["activePointUuid"]!=null){
                if(!armed||status["activePointUuid"] is not JsonValue point||!point.TryGetValue<string>(out var identity)||!Guid.TryParseExact(identity,"D",out var uuid))throw new ApiError(400,"Identificação do ponto incompatível com a aplicação.");
                if(uuid!=Guid.Empty)activePointUuid=uuid.ToString().ToUpperInvariant();
            }
        }
        string? name=null;
        if(status["userName"]!=null){
            if(!identified||status["userName"] is not JsonValue user||!user.TryGetValue<string>(out var text)||System.Text.Encoding.UTF8.GetByteCount(text)>31)throw new ApiError(400,"Nome do módulo incompatível com a telemetria.");
            // JSON escaping preserves control characters without interpreting
            // them as markup. Display whitespace controls as spaces.
            name=new string(text.Select(c=>char.IsControl(c)?' ':c).ToArray()).Trim();if(name.Length==0)name=null;
        }
        var now=DateTimeOffset.UtcNow;
        if(!DateTimeOffset.TryParse(Text(body,"moduleStatusCollectedAt"),out var sampled)||sampled<now.AddSeconds(-15)||sampled>now.AddSeconds(5))return;
        if(run["liveModuleStatus"] is JsonObject previous&&DateTimeOffset.TryParse(Text(previous,"collectedAt"),out var prior)&&sampled<=prior)return;
        run["liveModuleStatus"]=new JsonObject{["version"]=pointSupported?4:2,["userId"]=null,["userName"]=name,["userIdentified"]=identified,["lubricating"]=applying,["applicationActive"]=armed,["flowDetected"]=flow,["activePointUuid"]=activePointUuid,["pointIdentitySupported"]=pointSupported,["mode"]="unknown",["source"]=pointSupported?"direct-point-v134":"direct-snapshot-v134",["collectedAt"]=sampled.ToUniversalTime().ToString("O"),["receivedAt"]=now.ToString("O")};
    }
    static JsonObject ModuleStatusView(JsonObject run)
    {
        var status=run["liveModuleStatus"] as JsonObject;
        var fresh=status!=null&&run["collectionActive"]?.GetValue<bool>()==true&&DateTimeOffset.TryParse(Text(status,"collectedAt"),out var sampled)&&sampled>DateTimeOffset.UtcNow.AddSeconds(-15);
        var pointSupported=status?["version"]?.ToString()=="4"&&status?["pointIdentitySupported"]?.GetValue<bool>()==true;
        var identity=fresh&&pointSupported?Text(status!,"activePointUuid"):"";
        var matches=identity.Length==0?[]:(run["points"] as JsonArray??new()).OfType<JsonObject>().Where(p=>Normal(Text(p,"uuid"))==Normal(identity)).ToArray();
        JsonObject? activePoint=null;
        if(matches.Length==1){var p=matches[0];activePoint=new JsonObject{["pointId"]=p["pointId"]?.DeepClone(),["name"]=p["name"]?.DeepClone(),["equipmentId"]=p["equipmentId"]?.DeepClone(),["equipment"]=p["equipment"]?.DeepClone(),["areaId"]=p["areaId"]?.DeepClone(),["area"]=p["area"]?.DeepClone(),["uuid"]=identity};}
        return new JsonObject{["supported"]=status!=null,["fresh"]=fresh,["state"]=status==null?"unsupported":!fresh?"stale":status["lubricating"]!.GetValue<bool>()?"lubricating":"idle",
            ["pointIdentitySupported"]=pointSupported,["activePointUuid"]=identity.Length>0?identity:null,["activePoint"]=activePoint,
            ["pointMatch"]=!pointSupported?"unsupported":!fresh?"stale":identity.Length==0?"none":matches.Length==1?"matched":matches.Length==0?"outside-route":"ambiguous",
            ["applicationActive"]=fresh?status?["applicationActive"]?.DeepClone():null,["flowDetected"]=fresh?status?["flowDetected"]?.DeepClone():null,
            ["userIdentified"]=fresh?(status?["userIdentified"]?.DeepClone()??JsonValue.Create(status?["userId"]!=null)):null,
            ["userId"]=fresh?status?["userId"]?.DeepClone():null,["userName"]=fresh?status?["userName"]?.DeepClone():null,
            ["lastKnownUserName"]=status?["userName"]?.DeepClone(),["mode"]=fresh?status?["mode"]?.DeepClone():null,["collectedAt"]=status?["collectedAt"]?.DeepClone(),["source"]=status?["source"]?.DeepClone()??JsonValue.Create("module:ModuleStatus")};
    }
}
