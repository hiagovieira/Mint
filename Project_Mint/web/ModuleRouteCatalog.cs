using System.Text.Json.Nodes;

sealed partial class ModuleOperations
{
    readonly Dictionary<string,(DateTimeOffset At,JsonObject Data)> routeCatalogCache=new();
    internal static JsonArray ResolveRouteUuids(JsonArray route,JsonArray plant)
    {
        if(route.Count>10000)throw new ApiError(502,"Rota do módulo excede o limite de leitura.");
        var paths=new Dictionary<string,List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach(var row in plant){
            if(row is not JsonArray a||a.Count<2||!Guid.TryParse(a[1]?.ToString(),out var id)||id==Guid.Empty||string.IsNullOrWhiteSpace(a[0]?.ToString()))throw new ApiError(502,"Catálogo da planta inválido para identificar os pontos da rota.");
            var path=a[0]!.ToString().Trim();if(!paths.TryGetValue(path,out var ids))paths[path]=ids=new();ids.Add(id.ToString().ToUpperInvariant());
        }
        var found=new HashSet<string>();var result=new JsonArray();
        foreach(var item in route){
            if(item is not JsonValue v||!v.TryGetValue<string>(out var text)||string.IsNullOrWhiteSpace(text))throw new ApiError(502,"Lista de rota inválida no módulo.");
            string uuid;
            if(Guid.TryParse(text.Trim(),out var id)&&id!=Guid.Empty)uuid=id.ToString().ToUpperInvariant();
            else if(paths.TryGetValue(text.Trim(),out var ids)&&ids.Count==1)uuid=ids[0];
            else throw new ApiError(502,"Um ponto da rota não possui UUID ou caminho completo único na planta. Nenhum nome foi usado por aproximação.");
            if(!found.Add(uuid))throw new ApiError(502,"UUID repetido na rota do módulo.");result.Add(uuid);
        }
        return result;
    }
    async Task<JsonObject> LoadedRoute(Connection c,string serial,bool force=false)
    {
        var key=c.Transport+"|"+c.Target+"|"+serial;
        if(!force&&routeCatalogCache.TryGetValue(key,out var cached)&&cached.At>DateTimeOffset.UtcNow.AddSeconds(-5))return (JsonObject)cached.Data.DeepClone();
        var first=Result(await Get(c,"getdatas.api?route"))["Route"] as JsonArray??throw new ApiError(502,"O módulo não informou a rota carregada.");
        var plant=first.Count==0?new JsonArray():Result(await Get(c,"getdatas.api"))["LubrificationPoint"] as JsonArray??throw new ApiError(502,"O módulo não informou o catálogo para conferir a rota.");
        var ids=ResolveRouteUuids(first,plant);
        var last=Result(await Get(c,"getdatas.api?route"))["Route"] as JsonArray;
        if(last==null||!JsonNode.DeepEquals(first,last))throw new ApiError(409,"A rota do módulo mudou durante a leitura. Aguarde terminar a carga e atualize o acompanhamento.");
        var now=DateTimeOffset.UtcNow;
        var data=new JsonObject{["version"]=1,["serial"]=serial,["pointUuids"]=ids,["collectedAt"]=now.ToString("O"),["source"]="module:getdatas.api?route"};
        routeCatalogCache[key]=(now,data);return (JsonObject)data.DeepClone();
    }
    public async Task<JsonObject> ReadLoadedRouteWifi(string ip,string expectedSerial)
    {
        var c=new Connection("Wi-Fi",ModuleGateway.ValidateIp(ip),"",115200);
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{
            if(await Serial(c)!=expectedSerial)throw new ApiError(412,"O IP não corresponde à série deste acompanhamento.");
            var scope=await LoadedRoute(c,expectedSerial,true);
            if(await Serial(c)!=expectedSerial)throw new ApiError(412,"A série mudou durante a leitura da rota.");return scope;
        }finally{ModuleGateway.OperationGate.Release();}
    }
}
