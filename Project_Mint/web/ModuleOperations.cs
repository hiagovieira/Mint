using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

// Current firmware API only. No retired WinUSB packet protocol is used here.
sealed class ModuleOperations
{
    readonly ModuleGateway http; readonly ModuleSerialGateway usb; readonly string settingsPath,auditPath;
    readonly Func<string,int,Task<JsonNode>>? fakeGet;
    readonly Func<string,JsonNode,int,int,Task<JsonNode>>? fakeRpc;
    readonly Func<int,Task> pause;
    readonly Action<string>? licenseGuard;
    sealed record Connection(string Transport,string Ip,string Port,int BaudRate)
    {public string Target=>Transport=="USB"?"USB "+Port:Ip;public string Version=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{Transport,Ip,Port,BaudRate}))));}
    public ModuleOperations(string contentRoot,ModuleGateway? http=null,ModuleSerialGateway? usb=null,
        Func<string,int,Task<JsonNode>>? get=null,Func<string,JsonNode,int,int,Task<JsonNode>>? rpc=null,Func<int,Task>? delay=null,Action<string>? licenseGuard=null)
    {this.licenseGuard=licenseGuard;this.http=http??new ModuleGateway(Path.Combine(contentRoot,"App_Data","Audit"));this.usb=usb??new();settingsPath=Path.Combine(contentRoot,"App_Data","module-connection.json");auditPath=Path.Combine(contentRoot,"App_Data","Audit");fakeGet=get;fakeRpc=rpc;pause=delay??(ms=>Task.Delay(ms));}
    Connection Current()
    {
        if(!File.Exists(settingsPath))return new("Wi-Fi",http.Ip,"",115200);
        try{var o=JsonNode.Parse(File.ReadAllText(settingsPath))!;var mode=o["transport"]!.ToString();var ip=ModuleGateway.ValidateIp(o["ip"]!.ToString());var port=o["port"]!.ToString();var baud=o["baudRate"]!.GetValue<int>();if(mode=="USB")ModuleSerialGateway.Validate(port,baud);else if(mode!="Wi-Fi")throw new FormatException();return new(mode,ip,port,baud);}
        catch{throw new ApiError(503,"Configuração de conexão inválida. Salve novamente a conexão no F8.");}
    }
    public object Settings(){var c=Current();return new{transport=c.Transport,ip=c.Ip,port=c.Port,baudRate=c.BaudRate,target=c.Target,connectionVersion=c.Version,ports=usb.Ports(),confirmations=Confirmations(c)};}
    public UsbMonitorConfig MonitorConfiguration(){var c=Current();return new(c.Transport,c.Port,c.Version);}
    public string[] UsbPorts()=>usb.Ports();
    public async Task ProbeUsb(string version)
    {
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra opera\u00e7\u00e3o do m\u00f3dulo est\u00e1 em andamento.");
        try{
            var c=Current();if(c.Transport!="USB"||c.Version!=version)throw new ApiError(409,"A conex\u00e3o mudou.");
            var result=Result(await Get(c,"getdatas.api?route",5000));
            if(result["Route"] is not JsonArray)throw new ApiError(502,"O dispositivo n\u00e3o respondeu ao protocolo do m\u00f3dulo.");
        }finally{ModuleGateway.OperationGate.Release();}
    }
    static Dictionary<string,string> Confirmations(Connection c)=>new(){["transfer"]="TRANSFERIR PARA "+c.Target,["eraseTag"]="APAGAR TAG EM "+c.Target,["clearRoutes"]="LIMPAR ROTAS EM "+c.Target,["clearPlant"]="LIMPAR PLANTA EM "+c.Target,["clearUsers"]="LIMPAR USUARIOS EM "+c.Target};
    public async Task<object> SaveConnection(JsonObject o)
    {
        static string Str(JsonObject o,string key,string fallback="")=>o[key]==null?fallback:o[key] is JsonValue v&&v.TryGetValue<string>(out var text)?text:throw new ApiError(400,"Campo "+key+" deve ser texto.");
        var mode=Str(o,"transport");if(mode=="WiFi"||mode=="wifi")mode="Wi-Fi";
        if(mode is not ("Wi-Fi" or "USB"))throw new ApiError(400,"Selecione Wi-Fi ou USB.");
        var ip=ModuleGateway.ValidateIp(Str(o,"ip",http.Ip));var port=Str(o,"port");var baud=o["baudRate"]==null?115200:o["baudRate"] is JsonValue b&&b.TryGetValue<int>(out var speed)?speed:throw new ApiError(400,"Velocidade USB deve ser inteira.");
        if(mode=="USB"||port!="")ModuleSerialGateway.Validate(port,baud);
        else if(baud<1200||baud>3000000)throw new ApiError(400,"Velocidade USB entre 1200 e 3000000 baud.");
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{Directory.CreateDirectory(Path.GetDirectoryName(settingsPath)!);var temp=settingsPath+"."+Guid.NewGuid().ToString("N")+".tmp";await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(new{transport=mode,ip,port,baudRate=baud}));File.Move(temp,settingsPath,true);await http.SaveIp(ip);return Settings();}finally{ModuleGateway.OperationGate.Release();}
    }
    async Task<JsonNode> Get(Connection c,string path,int timeout=15000)
    {
        if(fakeGet!=null)return await fakeGet(path,timeout);
        if(c.Transport=="USB")return await usb.Request(c.Port,c.BaudRate,path,timeout);
        try{return JsonNode.Parse(await http.Send(c.Ip,path,HttpMethod.Get,seconds:(int)Math.Ceiling(timeout/1000d)))??throw new JsonException();}catch(JsonException){throw new ApiError(502,"Resposta JSON inválida do módulo.");}
    }
    async Task<JsonNode> Rpc(Connection c,string method,JsonNode parameters,int id,int timeout=30000)
    {
        if(c.Transport=="USB")throw new ApiError(409,"Esta operação usa POST rpc.api, disponível apenas por Wi-Fi no legado atual.");
        if(fakeRpc!=null)return await fakeRpc(method,parameters,id,timeout);
        var body=JsonSerializer.SerializeToUtf8Bytes(new{jsonrpc="2.0.0",method,@params=parameters,id});
        try{return JsonNode.Parse(await http.Send(c.Ip,"rpc.api",HttpMethod.Post,body,"application/json",seconds:(int)Math.Ceiling(timeout/1000d)))??throw new JsonException();}catch(JsonException){throw new ApiError(502,"Resposta RPC inválida do módulo.");}
    }
    static JsonObject Result(JsonNode response)=>response is JsonObject o&&o["error"]==null&&o["result"] is JsonObject result?result:throw new ApiError(502,"O módulo não retornou resultado válido.");
    static bool Is(JsonNode response,string key,string state)=>string.Equals(Result(response)[key]?.ToString(),state,StringComparison.OrdinalIgnoreCase);
    static bool ResponseDone(JsonNode response,string key)=>response is JsonObject o&&o["error"]==null&&o["result"] is JsonObject result&&string.Equals(result[key]?.ToString(),"Done",StringComparison.OrdinalIgnoreCase);
    static void Done(JsonNode response,string key){if(!Is(response,key,"Done"))throw new ApiError(502,"O módulo não confirmou "+key+". Não houve reenvio automático.");}
    internal static string UsbSerial(JsonNode response)
    {
        var r=Result(response);var names=new HashSet<string>(new[]{"NS_IOT","serial","serialnumber","numserie","serial_number"},StringComparer.OrdinalIgnoreCase);
        var values=r.Where(p=>names.Contains(p.Key)&&p.Value is JsonValue).Select(p=>p.Value!.ToString().Trim()).Distinct().ToArray();
        if(values.Length!=1||values[0].Length>255||!long.TryParse(values[0],out var n)||n<=0)throw new ApiError(502,"O firmware USB não informou um número de série válido em getdatas.api. Nenhum número será inventado ou copiado de outro cadastro.");
        return values[0];
    }
    async Task<string> Serial(Connection c)
    {if(c.Transport=="USB")return UsbSerial(await Get(c,"getdatas.api",5000));var r=Result(await Rpc(c,"get",new JsonArray("NS_IOT"),2));var serial=r["NS_IOT"]?.ToString();if(string.IsNullOrWhiteSpace(serial)||serial.Length>255||!long.TryParse(serial,out var value)||value<=0)throw new ApiError(502,"O módulo não informou NS_IOT válido; nenhum número fictício foi utilizado.");return serial;}
    // Called by the gateway while it already owns OperationGate; do not acquire it again.
    public async Task DemandMaintenanceLicense(){if(licenseGuard!=null)licenseGuard(await Serial(Current()));}
    public async Task<object> Identify(string transport,string ip,string port,int baudRate)
    {
        if(transport is not ("Wi-Fi" or "USB"))throw new ApiError(400,"Selecione Wi-Fi ou USB.");
        if(transport=="USB")ModuleSerialGateway.Validate(port,baudRate);
        var c=new Connection(transport,transport=="Wi-Fi"?ModuleGateway.ValidateIp(ip):http.Ip,port,baudRate);
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento. Aguarde e tente novamente.");
        try
        {
            if(c.Transport=="USB")
            {
                var response=await Get(c,"getdatas.api",5000);
                Result(response); // Só confirma a conexão após uma resposta válida do módulo.
                string? serial=null;string? message=null;
                try{serial=UsbSerial(response);}
                catch(ApiError e) when(e.Status==502){message="USB conectada. O firmware não forneceu uma série única e válida. Informe a série manualmente; ela ficará não verificada.";}
                if(licenseGuard!=null){if(serial==null)throw new ApiError(403,"Esse módulo não tem licença válida. Não foi possível verificar a série física do equipamento.");licenseGuard(serial);}
                return new{connected=true,serial,serialVerified=serial!=null,message,transport=c.Transport,target=c.Target,connectionVersion=c.Version};
            }
            var actual=await Serial(c);licenseGuard?.Invoke(actual);
            return new{connected=true,serial=actual,serialVerified=true,transport=c.Transport,target=c.Target,connectionVersion=c.Version};
        }
        finally{ModuleGateway.OperationGate.Release();}
    }
    public async Task<object> Read(string action)
    {
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{var c=Current();return action switch{
            "serial"=>new{serial=await Serial(c),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            "registers"=>await Registers(c),
            "readTag"=>await TagPreview(c),
            "probe"=>new{connected=true,data=await Get(c,"getdatas.api?route",5000),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            "data"=>new{data=await Get(c,"getdatas.api"),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            "route"=>new{data=await Get(c,"getdatas.api?route"),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            "users"=>new{data=await Get(c,"users.api"),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            _=>throw new ApiError(400,"Leitura de módulo desconhecida.")};}finally{ModuleGateway.OperationGate.Release();}
    }
    static (int Total,JsonArray Rows) RegisterRows(JsonNode response)
    {
        var r=Result(response);if(!int.TryParse(r["RegisterQtd"]?.ToString(),out var count)||count<0||count>10000||r["Registers"] is not JsonArray rows||rows.Count!=count||rows.Any(n=>n is not JsonObject))throw new ApiError(502,"Lista de registros incompleta ou inválida (máximo 10.000). Nenhum registro foi descartado silenciosamente.");return(count,rows);
    }
    async Task<object> Registers(Connection c)
    {
        JsonArray? rows=null;int total=0;ApiError? first=null;
        try{(total,rows)=RegisterRows(await Get(c,"getdatas.api?registers",30000));}catch(ApiError e){first=e;}
        if((rows==null||total==0)&&c.Transport!="USB")
        {
            try{
                var r=Result(await Rpc(c,"read",new JsonArray("RegisterQtd"),7000));if(!int.TryParse(r["RegisterQtd"]?.ToString(),out var count)||count<0||count>10000)throw new ApiError(502,"RegisterQtd inválido (máximo 10.000).");
                var fallback=new JsonArray();for(int i=0;i<count;i++){var data=Result(await Rpc(c,"getdata",new JsonObject{["Data"]=i},7100+i))["Data"] as JsonObject??throw new ApiError(502,"Registro RPC incompleto.");fallback.Add(data.DeepClone());}total=count;rows=fallback;
            }catch(ApiError){if(rows==null)throw;}
        }
        if(rows==null)throw first??new ApiError(502,"Registros não disponíveis.");
        string? serial=c.Transport=="USB"?null:await Serial(c);
        return new{records=rows,total,serial,transport=c.Transport,target=c.Target,connectionVersion=c.Version};
    }
    async Task<JsonNode> ReadTag(Connection c)
    {
        JsonNode? last=null;for(int i=0;i<3;i++){
            try{last=await Get(c,"readtag.api",7000);if(!new[]{"Detected","Wrong","NotDetected","Fail","Error"}.Any(v=>Is(last,"Tag",v)))last=await Get(c,"tag.api",3000);}catch(ApiError){last=await Get(c,"tag.api",3000);}
            if(Is(last,"Tag","Detected")||Is(last,"Tag","Wrong")||Is(last,"Tag","Fail"))return last;await pause(300);
        }return last!;
    }
    async Task<object> TagPreview(Connection c){var tag=await ReadTag(c);return new{data=tag,expectedTag=Result(tag).ToJsonString(),transport=c.Transport,target=c.Target,connectionVersion=c.Version};}
    async Task Audit(string actor,string action,Connection c,string outcome,string? hash=null)
    {Directory.CreateDirectory(auditPath);await File.WriteAllTextAsync(Path.Combine(auditPath,"module-"+Guid.NewGuid().ToString("N")+".json"),JsonSerializer.Serialize(new{actor,action,target=c.Target,transport=c.Transport,connectionVersion=c.Version,outcome,hash,at=DateTimeOffset.UtcNow}));}
    public async Task<object> Execute(string action,string confirmation,string actor,JsonObject? payload=null)
    {
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{
            var c=Current();if(!Confirmations(c).TryGetValue(action,out var phrase))throw new ApiError(400,"Operação de módulo desconhecida.");
            if(confirmation!=phrase)throw new ApiError(400,"Confirme digitando exatamente: "+phrase);
            if(payload?["_connectionVersion"]==null)throw new ApiError(428,"Atualize a conexão antes de confirmar a operação.");
            if(payload["_connectionVersion"]!.ToString()!=c.Version)throw new ApiError(412,"A conexão mudou. Confira o equipamento e confirme novamente.");
            if(action=="clearUsers"&&c.Transport=="USB")throw new ApiError(409,"A limpeza persistente de usuários está disponível apenas por Wi-Fi no legado atual.");
            string? hash=action=="transfer"?Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload.ToJsonString()))):null;
            if(action=="transfer")ValidateTransfer(payload);
            if(licenseGuard!=null){var actual=await Serial(c);licenseGuard(actual);if(action=="transfer"&&payload["expectedSerial"]?.ToString()!=actual)throw new ApiError(412,"O número de série físico difere do módulo selecionado.");}
            await Audit(actor,action,c,"attempt",hash);
            try{
                object result;
                if(action=="transfer")result=await Transfer(c,payload);
                else if(action=="eraseTag"){
                    if(payload["expectedTag"] is not JsonValue expected||!expected.TryGetValue<string>(out var expectedText)||expectedText.Length>65536)throw new ApiError(428,"Leia a tag antes de confirmar o apagamento.");
                    var tag=await ReadTag(c);if(!Is(tag,"Tag","Detected")&&!Is(tag,"Tag","Wrong"))throw new ApiError(409,"Nenhuma tag detectada para apagar.");
                    JsonNode? expectedData;try{expectedData=JsonNode.Parse(expectedText);}catch(JsonException){throw new ApiError(400,"Prévia da tag inválida.");}
                    if(!JsonNode.DeepEquals(expectedData,Result(tag)))throw new ApiError(412,"A tag mudou. Leia e confira novamente antes de apagar.");
                    var erased=await Get(c,"erasetag.api",15000);if(!Is(erased,"EraseTag","Started")&&!Is(erased,"EraseTag","Done"))throw new ApiError(502,"Apagamento da tag não confirmado.");
                    result=new{accepted=true,confirmed=Is(erased,"EraseTag","Done"),data=erased,message="Confira a tag no equipamento. Started indica apenas operação iniciada."};
                }else if(action=="clearUsers")result=await ClearUsers(c);
                else{var key=action=="clearRoutes"?"ClearRoutes":"ClearPlant";var response=action=="clearRoutes"?await ClearRoutes(c,90000):await Get(c,"clearplant.api",90000);
                    Done(response,key);result=new{confirmed=true,data=response};}
                var outcome=JsonSerializer.SerializeToNode(result)?["confirmed"]?.ToString()=="true"?"confirmed":"accepted-not-complete";
                await Audit(actor,action,c,outcome,hash);return result;
            }catch{await Audit(actor,action,c,"failed-or-indeterminate",hash);throw;}
        }finally{ModuleGateway.OperationGate.Release();}
    }
    static HashSet<string> Users(JsonNode response)
    {
        var r=Result(response);if(r["Users"] is not JsonArray rows||!int.TryParse(r["UserQtd"]?.ToString(),out var count)||count!=rows.Count)throw new ApiError(502,"Lista de lubrificadores incompleta.");
        var ids=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var row in rows){var id=row is JsonArray a&&a.Count>=2?a[1]?.ToString():null;if(string.IsNullOrWhiteSpace(id)||!ids.Add(id))throw new ApiError(502,"Identificadores vazios ou duplicados nos lubrificadores do módulo.");}return ids;
    }
    async Task<object> ClearUsers(Connection c)
    {
        var response=await Rpc(c,"command",new JsonArray("ClearUsers"),9000,60000);Done(response,"ClearUsers");
        int empty=0;var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<30&&clock.ElapsedMilliseconds<60000;i++){await pause(1000);empty=Users(await Get(c,"users.api",Math.Min(15000,Math.Max(1,60000-(int)clock.ElapsedMilliseconds)))).Count==0?empty+1:0;if(empty==2)return new{confirmed=true,data=response};}
        throw new ApiError(504,"ClearUsers aceito, mas cadastro vazio não foi confirmado em duas leituras. Não houve reenvio.");
    }
    static string Value(JsonNode? n)=>n?.ToString()??"";
    static string UserUuid(JsonNode user)=>Value(user["uuid"]??user["rfid"]);
    static string ItemKind(JsonNode item)=>Value(item["kind"]??item["key"]);
    static JsonArray Items(JsonObject payload)=>(payload["items"]??payload["inserts"]) as JsonArray??throw new ApiError(400,"Cadastros da transferência ausentes.");
    static void ValidateTransfer(JsonObject payload)
    {
        if(payload["users"] is not JsonArray users||payload["routes"] is not JsonArray routes||routes.Count is <1 or >256||users.Count>10000||Items(payload).Count>1280)throw new ApiError(400,"Seleção inválida. O módulo aceita no máximo 256 pontos na rota.");
        var ids=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var user in users){if(user==null||string.IsNullOrWhiteSpace(UserUuid(user))||!ids.Add(UserUuid(user))||UserUuid(user).Length>100)throw new ApiError(400,"Lubrificadores sem identificador ou duplicados.");}
        ids.Clear();foreach(var route in routes){var id=route?["uuid"]?.ToString();if(!Guid.TryParse(id,out _)||!ids.Add(id))throw new ApiError(400,"Pontos da rota vazios ou duplicados.");}
        foreach(var item in Items(payload)){if(item is not JsonObject||item["values"] is not JsonArray values)throw new ApiError(400,"Cadastro inválido.");_ = InsertPath(ItemKind(item),values);}
    }
    static string InsertPath(string kind,JsonArray values)
    {
        var def=kind switch{"Plant"=>("plant.api",new[]{"name","uuid"}),"Lubrificant"=>("lubrificant.api",new[]{"name","uuid","density","viscosity"}),"Machine"=>("machine.api",new[]{"name","uuid","plant"}),"Component"=>("component.api",new[]{"name","uuid","machine"}),"LubrificationPoint"=>("point.api",new[]{"name","uuid","lubrificant","component","amount","pressure"}),_=>throw new ApiError(400,"Tipo de cadastro de módulo inválido.")};
        if(values.Count!=def.Item2.Length||values.Any(v=>v is not JsonValue||v.ToString().Length>500))throw new ApiError(400,"Valores de cadastro inválidos.");
        return def.Item1+"?"+string.Join("&",def.Item2.Select((key,i)=>key+"="+Uri.EscapeDataString(i==0?Text(Value(values[i])):Value(values[i]))));
    }
    async Task<JsonNode> ClearRoutes(Connection c,int timeout)
    {
        JsonNode? response=null;
        try{response=await Get(c,"clearroute.api",timeout);}
        catch(ModuleHttpError error) when(error.HttpStatus is 404 or 405){ }
        // Only a complete semantic refusal or explicit missing endpoint allows the legacy fallback.
        // Timeout, malformed JSON, HTTP 5xx and transport failures may have executed the write.
        if(response==null||!ResponseDone(response,"ClearRoutes"))response=await Rpc(c,"command",new JsonArray("ClearRoutes"),9000,60000);
        Done(response,"ClearRoutes");return response;
    }
    async Task Insert(Connection c,JsonNode item)
    {
        var kind=ItemKind(item);var values=(JsonArray)item["values"]!;JsonNode? response=null;
        try{response=await Get(c,InsertPath(kind,values));}
        catch(ModuleHttpError error) when(error.HttpStatus is 404 or 405){ }
        if(response!=null&&ResponseDone(response,kind)){await pause(400);return;}
        if(item["id"] is not JsonValue value||!value.TryGetValue<int>(out var id)||id<1)throw new ApiError(409,"O cadastro não possui identificador RPC estável. Gere outra prévia antes de transmitir.");
        var normalized=(JsonArray)values.DeepClone();normalized[0]=Text(Value(normalized[0]));
        await pause(400);Done(await Rpc(c,"insert",new JsonObject{[kind]=normalized},id),kind);await pause(400);
    }
    async Task<object> Transfer(Connection c,JsonObject payload)
    {
        var users=(JsonArray)payload["users"]!;var routes=(JsonArray)payload["routes"]!;string? serial=c.Transport=="USB"?null:await Serial(c);
        if(serial!=null&&payload["expectedSerial"] is JsonValue expected&&expected.TryGetValue<string>(out var selectedSerial)&&selectedSerial!=serial)throw new ApiError(409,"A série lida não corresponde ao módulo selecionado. Nenhuma carga foi enviada.");
        await Get(c,"getdatas.api",5000);await pause(400);
        var present=Users(await Get(c,"users.api"));var required=new HashSet<string>(present,StringComparer.OrdinalIgnoreCase);
        foreach(var user in users){var id=UserUuid(user!);if(present.Contains(id))continue;
            Done(await Get(c,"user.api?name="+Uri.EscapeDataString(Text(Value(user!["name"])))+"&uuid="+Uri.EscapeDataString(id)+"&password="),"User");await pause(400);
            bool confirmed=false;var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<30&&clock.ElapsedMilliseconds<60000;i++){
                await pause(2000);present=Users(await Get(c,"users.api",Math.Min(15000,Math.Max(1,60000-(int)clock.ElapsedMilliseconds))));if(present.Contains(id)&&required.IsSubsetOf(present)){confirmed=true;break;}}
            if(!confirmed)throw new ApiError(504,"Lubrificador não confirmado na lista do módulo. Próximo usuário e rota não foram enviados.");required.Add(id);
        }
        if(!required.IsSubsetOf(Users(await Get(c,"users.api"))))throw new ApiError(502,"Um lubrificador desapareceu na confirmação final. A rota não foi enviada.");
        await Get(c,"getdatas.api",5000);await pause(400);
        foreach(var item in Items(payload))await Insert(c,item!);
        await Get(c,"getdatas.api",5000);await pause(400);
        await ClearRoutes(c,15000);await pause(400);
        int sent=0;foreach(var route in routes){Done(await Get(c,"route.api?uuid="+Uri.EscapeDataString(Value(route!["uuid"])),5000),"Route");await pause(400);sent++;if(sent%100==0){await pause(5000);await Get(c,"getdatas.api",5000);await pause(400);}}
        await Get(c,"getdatas.api",5000);await pause(400);
        var confirmedRoute=Result(await Get(c,"getdatas.api?route",10000))["Route"] as JsonArray??throw new ApiError(502,"Envio aceito, mas firmware não retornou a rota para conferência. Confira o módulo antes de repetir.");
        if(confirmedRoute.Count!=routes.Count||confirmedRoute.Any(n=>n is not JsonValue))throw new ApiError(502,"Quantidade da rota recebida difere da seleção. Confira o módulo antes de repetir.");
        var remaining=confirmedRoute.Select(n=>Value(n).Trim().ToUpperInvariant()).ToList();
        foreach(var route in routes){var uuid=Value(route!["uuid"]).Trim().ToUpperInvariant();var name=Text(Value(route["name"])).ToUpperInvariant();var index=remaining.FindIndex(n=>n==uuid||n==name||n.EndsWith("/"+name,StringComparison.Ordinal));if(index<0)throw new ApiError(502,"Um ponto não foi localizado na rota recebida. Confira o módulo antes de repetir.");remaining.RemoveAt(index);}
        return new{confirmed=true,serial,users=users.Count,items=Items(payload).Count,routes=sent,target=c.Target,connectionVersion=c.Version,message="Cadastros e rota confirmados pelo módulo. Nenhum registro de descarga foi apagado."};
    }
    public static string Text(string value){value=value.Trim();return value.Length<=31?value:value[..31];}
    public static string Uuid(string kind,long id,string? preferred=null)
    {if(Guid.TryParse(preferred,out var guid))return guid.ToString().ToUpperInvariant();var prefix=kind switch{"Plant"=>"10000000","Machine"=>"20000000","Component"=>"30000000","Lubrificant"=>"40000000","Point"=>"50000000","User"=>"60000000",_=>"90000000"};return prefix+"-0000-4000-8000-"+(id&0xFFFFFFFFFFFF).ToString("X12");}
    public static string UserId(long id,string? rfid){var normalized=(rfid??"").Replace("-","").Trim().ToUpperInvariant();return normalized.Length==10&&normalized.All(Uri.IsHexDigit)?normalized:(0x6000000000L+Math.Max(0,id)).ToString("X10");}
}
