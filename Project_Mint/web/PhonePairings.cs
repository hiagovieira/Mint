using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

sealed record PhoneGrant(string SystemId,string Source,int ModuleId,int AreaId,string DeviceId,string Name)
{
    public bool Matches(string system,string source,JsonObject run,string device)=>SystemId==system&&Source==source&&ModuleId==WorkflowRules.Int(run,"moduleId")&&AreaId==WorkflowRules.Int(run,"areaId")&&DeviceId==device;
}

// A code enrolls a browser, not an authenticated session. Password and legacy
// permissions remain mandatory. The durable bearer secret lives only in HttpOnly.
sealed class PhonePairings(string directory,string systemId)
{
    public const string CookieName="SLI.Phone.v1";
    readonly SemaphoreSlim gate=new(1,1);
    static string Text(JsonObject o,string k)=>o[k]?.ToString()??"";
    static int Int(JsonObject o,string k)=>WorkflowRules.Int(o,k);
    static string Hash(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    static bool Equal(string a,string b){try{return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(a),Convert.FromHexString(b));}catch(FormatException){return false;}}
    string FileName(string source,int module){if(source is not ("local" or "sqlserver")||module<=0)throw new ApiError(400,"Vínculo inválido.");return Path.Combine(directory,source,module+".json");}
    async Task<JsonObject?> Read(string source,int module){var path=FileName(source,module);return File.Exists(path)?JsonNode.Parse(await File.ReadAllTextAsync(path))!.AsObject():null;}
    async Task Save(string source,int module,JsonObject row){var path=FileName(source,module);Directory.CreateDirectory(Path.GetDirectoryName(path)!);var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";try{await File.WriteAllTextAsync(temp,row.ToJsonString());File.Move(temp,path,true);}finally{if(File.Exists(temp))File.Delete(temp);}}
    IEnumerable<string> Files()=>new[]{"local","sqlserver"}.SelectMany(s=>Directory.Exists(Path.Combine(directory,s))?Directory.EnumerateFiles(Path.Combine(directory,s),"*.json"):[]);
    static bool Linked(JsonObject row)=>row["phone"] is JsonObject phone&&phone["revoked"]?.GetValue<bool>()!=true;
    static bool Scope(JsonObject row,JsonObject run)=>Int(row,"moduleId")==Int(run,"moduleId")&&Int(row,"areaId")==Int(run,"areaId")&&Text(row,"serial")==Text(run,"serial");
    static bool CodeMatches(JsonObject row,string code)=>row["code"] is JsonObject c&&DateTimeOffset.TryParse(Text(c,"expiresAt"),out var expires)&&expires>DateTimeOffset.UtcNow&&Equal(Text(c,"hash"),Hash(Text(c,"salt")+code));
    static (string Source,int Module,string Secret)? Parse(string? cookie){if(cookie==null||cookie.Length>150)return null;var p=cookie.Split('~');return p.Length==3&&(p[0] is "local" or "sqlserver")&&int.TryParse(p[1],out var id)&&id>0&&p[2].Length==64&&p[2].All(Uri.IsHexDigit)?(p[0],id,p[2]):null;}
    async Task<JsonObject?> Resolve(string? cookie){var p=Parse(cookie);if(p==null)return null;var row=await Read(p.Value.Source,p.Value.Module);return row!=null&&Text(row,"systemId")==systemId&&Linked(row)&&Equal(Text(row["phone"]!.AsObject(),"tokenHash"),Hash(p.Value.Secret))?row:null;}
    static JsonObject Public(JsonObject row,bool includeDevice=false){
        var phone=row["phone"]!.AsObject();var result=new JsonObject{["linked"]=true,["systemId"]=Text(row,"systemId"),["source"]=Text(row,"source"),["moduleId"]=Int(row,"moduleId"),["serial"]=Text(row,"serial"),["areaId"]=Int(row,"areaId"),["areaName"]=Text(row,"areaName"),["routeId"]=Text(row,"routeId"),["name"]=Text(phone,"name"),["linkedAt"]=Text(phone,"linkedAt")};if(includeDevice)result["deviceId"]=Text(phone,"deviceId");return result;
    }
    public async Task<JsonObject?> Status(string? cookie){await gate.WaitAsync();try{var row=await Resolve(cookie);return row==null?null:Public(row,true);}finally{gate.Release();}}
    public async Task<JsonObject?> ModuleStatus(string source,JsonObject run){await gate.WaitAsync();try{var row=await Read(source,Int(run,"moduleId"));if(row==null||!Linked(row))return null;var result=Public(row);result["scopeMatches"]=Scope(row,run);return result;}finally{gate.Release();}}
    public async Task<PhoneGrant?> Authorize(string? cookie,string source,JsonObject run,string device){await gate.WaitAsync();try{
        var row=await Resolve(cookie);if(row==null||Text(row,"source")!=source||!Scope(row,run))return null;var p=row["phone"]!.AsObject();if(Text(p,"deviceId")!=device)return null;
        return new(systemId,source,Int(row,"moduleId"),Int(row,"areaId"),device,Text(p,"name"));
    }finally{gate.Release();}}
    public async Task<JsonObject> Issue(string source,JsonObject run,string actor){
        if(Text(run,"actor")!=actor)throw new ApiError(403,"Somente quem iniciou esta rota pode gerar o vínculo do telefone.");
        if(Int(run,"areaId")<=0)throw new ApiError(409,"Inicie uma rota de uma área específica antes de gerar o vínculo.");
        await gate.WaitAsync();try{
            var old=await Read(source,Int(run,"moduleId"));if(old!=null&&Linked(old))throw new ApiError(409,"Este módulo já possui um telefone cadastrado. Desvincule o anterior antes de gerar outro número.");
            var existing=new List<JsonObject>();foreach(var file in Files())existing.Add(JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject());
            string code;do{code=RandomNumberGenerator.GetInt32(0,100000000).ToString("D8",CultureInfo.InvariantCulture);}while(existing.Any(r=>CodeMatches(r,code)));
            var expires=DateTimeOffset.UtcNow.AddMinutes(10).ToString("O");var salt=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            var row=new JsonObject{["systemId"]=systemId,["source"]=source,["moduleId"]=Int(run,"moduleId"),["serial"]=Text(run,"serial"),["areaId"]=Int(run,"areaId"),["areaName"]=Text(run,"areaName"),["routeId"]=Text(run,"id"),["issuedBy"]=actor,["code"]=new JsonObject{["hash"]=Hash(salt+code),["salt"]=salt,["expiresAt"]=expires}};
            if(old?["connection"]!=null)row["connection"]=old["connection"]!.DeepClone();
            await Save(source,Int(run,"moduleId"),row);return new JsonObject{["code"]=code,["expiresAt"]=expires,["serial"]=Text(run,"serial"),["areaName"]=Text(run,"areaName")};
        }finally{gate.Release();}
    }
    public async Task<(string Cookie,JsonObject Binding)> Enroll(string code,string device,string name,string actor){
        if(code.Length!=8||code.Any(c=>c<'0'||c>'9'))throw new ApiError(400,"Informe os 8 dígitos do número vinculador gerado no computador.");
        if(!Guid.TryParseExact(device,"D",out _)||name.Length is <1 or >80)throw new ApiError(400,"Identificação do telefone inválida.");
        await gate.WaitAsync();try{
            foreach(var file in Files()){
                var row=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();if(Text(row,"systemId")!=systemId||!CodeMatches(row,code))continue;
                if(Linked(row))throw new ApiError(409,"Número já utilizado. Gere outro vínculo no computador.");
                var secret=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));row["phone"]=new JsonObject{["tokenHash"]=Hash(secret),["deviceId"]=device,["name"]=name,["operator"]=actor,["linkedAt"]=DateTimeOffset.UtcNow.ToString("O"),["revoked"]=false};row.Remove("code");
                var source=Text(row,"source");await Save(source,Int(row,"moduleId"),row);return(source+"~"+Int(row,"moduleId")+"~"+secret,Public(row,true));
            }
            throw new ApiError(409,"Número vinculador inválido, expirado ou já utilizado. Gere um novo no computador.");
        }finally{gate.Release();}
    }
    public async Task Revoke(string source,JsonObject run,string actor){
        if(Text(run,"actor")!=actor)throw new ApiError(403,"Somente quem iniciou esta rota pode desvincular o telefone.");
        await gate.WaitAsync();try{var row=await Read(source,Int(run,"moduleId"));if(row==null)return;row.Remove("code");if(row["phone"] is JsonObject p){p["revoked"]=true;p["revokedAt"]=DateTimeOffset.UtcNow.ToString("O");p["revokedBy"]=actor;}await Save(source,Int(run,"moduleId"),row);}finally{gate.Release();}
    }
    public async Task<JsonObject?> Connection(string source,JsonObject run){
        await gate.WaitAsync();try{return (await Read(source,Int(run,"moduleId")))?["connection"]?.DeepClone() as JsonObject;}finally{gate.Release();}
    }
    public async Task<JsonObject> SaveConnection(string source,JsonObject run,string actor,JsonObject body){
        if(Text(run,"actor")!=actor)throw new ApiError(403,"Somente quem atribuiu esta rota pode configurar a conexão.");
        if(body.Any(p=>p.Key is not ("moduleIp" or "mode")))throw new ApiError(400,"Configuração de conexão inválida.");
        var ip=ModuleGateway.ValidateIp(Text(body,"moduleIp"));var mode=Text(body,"mode");if(mode is not ("browser" or "server"))throw new ApiError(400,"Selecione a origem da coleta.");
        await gate.WaitAsync();try{
            var row=await Read(source,Int(run,"moduleId"))??new JsonObject{["systemId"]=systemId,["source"]=source,["moduleId"]=Int(run,"moduleId"),["serial"]=Text(run,"serial"),["areaId"]=Int(run,"areaId"),["areaName"]=Text(run,"areaName"),["routeId"]=Text(run,"id")};
            var settings=new JsonObject{["moduleIp"]=ip,["mode"]=mode,["updatedBy"]=actor,["updatedAt"]=DateTimeOffset.UtcNow.ToString("O")};row["connection"]=settings.DeepClone();await Save(source,Int(run,"moduleId"),row);return settings;
        }finally{gate.Release();}
    }
    public static void SetCookie(HttpContext c,string value){
        var secure=c.Request.IsHttps||Uri.TryCreate(c.Request.Headers.Origin,UriKind.Absolute,out var origin)&&origin.Scheme=="https";
        c.Response.Cookies.Append(CookieName,value,new CookieOptions{HttpOnly=true,Secure=secure,SameSite=SameSiteMode.Strict,Path="/",Expires=DateTimeOffset.UtcNow.AddYears(1),IsEssential=true});
    }
}
