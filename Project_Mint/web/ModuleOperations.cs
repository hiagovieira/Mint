using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

sealed record ModuleTransferProgress(string Stage,int Completed,int Total,string Message,string Status="running")
{
    public int Percent=>Status=="completed"?100:Math.Min(99,Total>0?Completed*100/Total:0);
}

// Current firmware API only. No retired WinUSB packet protocol is used here.
sealed partial class ModuleOperations
{
    sealed class UsbIdentityUnavailable():ApiError(502,"O firmware USB não informou o número de série. Selecione o cadastro do módulo para associar a carga.");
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
        try{return JsonNode.Parse(await http.Send(c.Ip,path,HttpMethod.Get,seconds:(int)Math.Ceiling(timeout/1000d),readOnly:path.Split('?')[0] is "getdatas.api" or "users.api" or "readtag.api" or "tag.api"))??throw new JsonException();}catch(JsonException){throw new ApiError(502,"Resposta JSON inválida do módulo.");}
    }
    async Task<JsonNode> Rpc(Connection c,string method,JsonNode parameters,int id,int timeout=30000)
    {
        if(c.Transport=="USB")throw new ApiError(409,"Esta operação usa POST rpc.api, disponível apenas por Wi-Fi no legado atual.");
        JsonNode response;
        if(fakeRpc!=null)response=await fakeRpc(method,parameters,id,timeout);
        else{
            var body=JsonSerializer.SerializeToUtf8Bytes(new{jsonrpc="2.0.0",method,@params=parameters,id});
            try{response=JsonNode.Parse(await http.Send(c.Ip,"rpc.api",HttpMethod.Post,body,"application/json",seconds:(int)Math.Ceiling(timeout/1000d),readOnly:method is "get" or "read"))??throw new JsonException();}catch(JsonException){throw new ApiError(502,"Resposta RPC inválida do módulo.");}
        }
        if(response is not JsonObject rpcResponse)throw new ApiError(502,"Resposta RPC não contém objeto válido.");
        // Some legacy replies omit id. When present, it must belong to this request.
        if(rpcResponse.ContainsKey("id")&&(rpcResponse["id"]==null||rpcResponse["id"]!.ToString()!=id.ToString(System.Globalization.CultureInfo.InvariantCulture)))throw new ApiError(502,"O identificador da resposta RPC difere da requisição. O resultado de uma escrita pode ser indeterminado; não houve repetição automática.");
        return response;
    }
    static JsonObject Result(JsonNode response)=>response is JsonObject o&&o["error"]==null&&o["result"] is JsonObject result?result:throw new ApiError(502,"O módulo não retornou resultado válido.");
    static bool Is(JsonNode response,string key,string state)=>string.Equals(Result(response)[key]?.ToString(),state,StringComparison.OrdinalIgnoreCase);
    static bool ResponseDone(JsonNode response,string key)=>response is JsonObject o&&o["error"]==null&&o["result"] is JsonObject result&&string.Equals(result[key]?.ToString(),"Done",StringComparison.OrdinalIgnoreCase);
    static bool EndpointUnsupported(JsonNode response,string key)=>response is JsonObject o&&o["error"]==null&&o["result"] is JsonObject result&&result["Code"]==null&&string.Equals(result[key]?.ToString(),"NotSupported",StringComparison.OrdinalIgnoreCase);
    static void Done(JsonNode response,string key){if(!Is(response,key,"Done")){var result=Result(response);var state=result[key]?.ToString()??"sem confirmação";var code=result["Code"]?.ToString();throw new ApiError(502,"O módulo não confirmou "+key+" ("+state+(code==null?"":", código "+code)+"). Não houve reenvio automático.");}}
    internal static string UsbSerial(JsonNode response)
    {
        var r=Result(response);var names=new HashSet<string>(new[]{"NS_IOT","serial","serialnumber","numserie","serial_number"},StringComparer.OrdinalIgnoreCase);
        var values=r.Where(p=>names.Contains(p.Key)&&p.Value is JsonValue).Select(p=>p.Value!.ToString().Trim()).Distinct().ToArray();
        if(!r.Any(p=>names.Contains(p.Key)))throw new UsbIdentityUnavailable();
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
                catch(UsbIdentityUnavailable){if(Result(response)["LubrificationPoint"] is not JsonArray)throw new ApiError(502,"O dispositivo respondeu, mas não retornou o catálogo esperado do módulo.");message="USB conectada. O firmware não informou a série. Informe a série manualmente; ela ficará não verificada.";}
                return new{connected=true,serial,serialVerified=serial!=null,message,transport=c.Transport,target=c.Target,connectionVersion=c.Version};
            }
            var actual=await Serial(c);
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
            "tracking"=>await Registers(c,true),
            "readTag"=>await TagPreview(c),
            "probe"=>await ProbeConnection(c),
            "data"=>new{data=await Get(c,"getdatas.api"),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            "route"=>new{data=await Get(c,"getdatas.api?route"),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            "users"=>new{data=await Get(c,"users.api"),transport=c.Transport,target=c.Target,connectionVersion=c.Version},
            _=>throw new ApiError(400,"Leitura de módulo desconhecida.")};}finally{ModuleGateway.OperationGate.Release();}
    }
    async Task<object> ProbeConnection(Connection c)
    {
        var data=await Get(c,"getdatas.api?route",5000);
        if(Result(data)["Route"] is not JsonArray)throw new ApiError(502,"O dispositivo respondeu, mas não retornou a lista de rotas esperada do módulo.");
        return new{connected=true,data,transport=c.Transport,target=c.Target,connectionVersion=c.Version};
    }
    static (int Total,JsonArray Rows) RegisterRows(JsonNode response)
    {
        var r=Result(response);if(!int.TryParse(r["RegisterQtd"]?.ToString(),out var count)||count<0||count>10000||r["Registers"] is not JsonArray rows||rows.Count!=count||rows.Any(n=>n is not JsonObject))throw new ApiError(502,"Lista de registros incompleta ou inválida (máximo 10.000). Nenhum registro foi descartado silenciosamente.");return(count,rows);
    }
    public async Task<object> ReadRouteWifi(string ip,string expectedSerial,bool probe=false)
    {
        if(!long.TryParse(expectedSerial,out var expected)||expected<=0)throw new ApiError(400,"Série da rota inválida.");
        var c=new Connection("Wi-Fi",ModuleGateway.ValidateIp(ip),"",115200);
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{
            var actual=await Serial(c);
            if(actual!=expectedSerial)throw new ApiError(412,"O IP "+c.Ip+" respondeu com a série "+actual+", mas a rota pertence ao módulo "+expectedSerial+". Corrija o vínculo; nenhum dado foi atribuído à rota.");
            if(probe)return new{connected=true,serial=actual,transport="Wi-Fi",target=c.Target,communicationPath="server-wifi-bridge"};
            var result=await Registers(c,true);
            if(JsonSerializer.SerializeToNode(result)?["serial"]?.ToString()!=expectedSerial)throw new ApiError(412,"A identidade do módulo mudou durante a leitura. Nenhum dado foi atribuído à rota.");
            return result;
        }finally{ModuleGateway.OperationGate.Release();}
    }
    async Task<object> Registers(Connection c,bool includeRoute=false)
    {
        JsonArray? rows=null;JsonNode? registerSnapshot=null,moduleStatus=null;string? moduleStatusCollectedAt=null,usbReportedSerial=null;int total=0;ApiError? first=null;
        try{var bulk=await Get(c,"getdatas.api?registers",30000);(total,rows)=RegisterRows(bulk);registerSnapshot=bulk;moduleStatus=Result(bulk)["ModuleStatus"]?.DeepClone();moduleStatusCollectedAt=DateTimeOffset.UtcNow.ToString("O");}catch(ApiError e){first=e;}
        if((rows==null||total==0)&&c.Transport!="USB")
        {
            try{
                var r=Result(await Rpc(c,"read",new JsonArray("RegisterQtd"),7000));if(!int.TryParse(r["RegisterQtd"]?.ToString(),out var count)||count<0||count>10000)throw new ApiError(502,"RegisterQtd inválido (máximo 10.000).");
                var fallback=new JsonArray();for(int i=0;i<count;i++){var data=Result(await Rpc(c,"getdata",new JsonObject{["Data"]=i},7100+i))["Data"] as JsonObject??throw new ApiError(502,"Registro RPC incompleto.");fallback.Add(data.DeepClone());}total=count;rows=fallback;
            }catch(ApiError){if(rows==null)throw;}
        }
        if(rows==null)throw first??new ApiError(502,"Registros não disponíveis.");
        if(c.Transport=="USB"&&moduleStatus!=null){try{usbReportedSerial=UsbSerial(registerSnapshot!);}catch(UsbIdentityUnavailable){moduleStatus=null;}}
        string? serial=c.Transport=="USB"?usbReportedSerial:await Serial(c);
        var moduleRoute=includeRoute&&serial!=null?await LoadedRoute(c,serial):null;
        if(moduleRoute!=null&&await Serial(c)!=serial)throw new ApiError(412,"A série mudou durante a conferência da rota carregada.");
        return new{records=rows,total,serial,moduleStatus,moduleStatusCollectedAt,moduleRoute,transport=c.Transport,target=c.Target,connectionVersion=c.Version};
    }
    async Task<JsonNode> ReadTag(Connection c)
    {
        JsonNode? last=null;for(int i=0;i<3;i++){
            try{last=await Get(c,"readtag.api",7000);if(!new[]{"Detected","Wrong","NotDetected","Fail","Error"}.Any(v=>Is(last,"Tag",v)))last=await Get(c,"tag.api",3000);}catch(ApiError){last=await Get(c,"tag.api",3000);}
            if(Is(last,"Tag","Detected")||Is(last,"Tag","Wrong")||Is(last,"Tag","Fail"))return last;await pause(300);
        }return last!;
    }
    async Task<object> TagPreview(Connection c){var tag=await ReadTag(c);return new{data=tag,expectedTag=Result(tag).ToJsonString(),transport=c.Transport,target=c.Target,connectionVersion=c.Version};}
    async Task Audit(string actor,string action,Connection c,string outcome,string? hash=null,string? error=null)
    {Directory.CreateDirectory(auditPath);await File.WriteAllTextAsync(Path.Combine(auditPath,"module-"+Guid.NewGuid().ToString("N")+".json"),JsonSerializer.Serialize(new{actor,action,target=c.Target,transport=c.Transport,connectionVersion=c.Version,outcome,hash,error,at=DateTimeOffset.UtcNow}));}
    public async Task<object> Execute(string action,string confirmation,string actor,JsonObject? payload=null,Action<ModuleTransferProgress>? progress=null)
    {
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{
            var c=Current();if(!Confirmations(c).TryGetValue(action,out var phrase))throw new ApiError(400,"Operação de módulo desconhecida.");
            if(confirmation!=phrase)throw new ApiError(400,"Confirme digitando exatamente: "+phrase);
            if(payload?["_connectionVersion"]==null)throw new ApiError(428,"Atualize a conexão antes de confirmar a operação.");
            if(payload["_connectionVersion"]!.ToString()!=c.Version)throw new ApiError(412,"A conexão mudou. Confira o equipamento e confirme novamente.");
            if(action=="clearUsers"&&c.Transport=="USB")throw new ApiError(409,"A limpeza completa de usuários exige o comando RPC por Wi-Fi no protocolo atual.");
            string? hash=action=="transfer"?Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload.ToJsonString()))):null;
            if(action=="transfer")ValidateTransfer(payload);
            try{if(licenseGuard!=null){
                string actual;bool manualAssociation=false;
                try{actual=await Serial(c);}
                catch(UsbIdentityUnavailable) when(c.Transport=="USB"&&((action=="transfer"&&payload["_allowUsbSerialAssociation"]?.GetValue<bool>()==true)||((action is "clearPlant" or "clearRoutes" or "eraseTag")&&payload["_allowUsbCleanupAssociation"]?.GetValue<bool>()==true))){
                    actual=payload["expectedSerial"]?.ToString()??"";
                    if(!long.TryParse(actual,out var number)||number<=0)throw new ApiError(409,"Selecione um módulo cadastrado com número de série válido.");
                    manualAssociation=true;
                }
                licenseGuard(actual);
                if(!manualAssociation&&payload["expectedSerial"]!=null&&payload["expectedSerial"]!.ToString()!=actual)throw new ApiError(412,"O número de série físico difere do módulo selecionado.");
            }}catch(ApiError e) when(action!="transfer"){
                var message="Limpeza não iniciada: falhou a verificação do módulo em "+c.Target+". Nenhum comando de apagamento foi enviado nesta tentativa. "+e.Message;
                await Audit(actor,action,c,"blocked-before-write",hash,message);
                throw new ApiError(e.Status,message);
            }
            await Audit(actor,action,c,"attempt",hash);
            try{
                object result;
                if(action=="transfer")result=await Transfer(c,payload,progress);
                else if(action=="eraseTag"){
                    if(payload["expectedTag"] is not JsonValue expected||!expected.TryGetValue<string>(out var expectedText)||expectedText.Length>65536)throw new ApiError(428,"Leia a tag antes de confirmar o apagamento.");
                    var tag=await ReadTag(c);if(!Is(tag,"Tag","Detected")&&!Is(tag,"Tag","Wrong"))throw new ApiError(409,"Nenhuma tag detectada para apagar.");
                    JsonNode? expectedData;try{expectedData=JsonNode.Parse(expectedText);}catch(JsonException){throw new ApiError(400,"Prévia da tag inválida.");}
                    if(!JsonNode.DeepEquals(expectedData,Result(tag)))throw new ApiError(412,"A tag mudou. Leia e confira novamente antes de apagar.");
                    var erased=await Get(c,"erasetag.api",15000);if(!Is(erased,"EraseTag","Started")&&!Is(erased,"EraseTag","Done"))throw new ApiError(502,"Apagamento da tag não confirmado.");
                    result=new{accepted=true,confirmed=Is(erased,"EraseTag","Done"),data=erased,message="Confira a tag no equipamento. Started indica apenas operação iniciada."};
                }else if(action=="clearUsers")result=await ClearUsers(c);
                else{var response=action=="clearRoutes"?await ClearRoutes(c,90000):await ClearPlant(c);
                    result=new{confirmed=true,verifiedEmpty=true,persistenceVerified=false,data=response,message=action=="clearPlant"?"Planta e rota vazias na leitura de conferência. Reinicie o módulo antes de reenviar a carga para recarregar o estado de armazenamento do firmware. A persistência após reinício não foi verificada automaticamente.":"Rota vazia na leitura de conferência. A persistência após reinício não foi verificada automaticamente."};}
                var outcome=JsonSerializer.SerializeToNode(result)?["confirmed"]?.ToString()=="true"?"confirmed":"accepted-not-complete";
                await Audit(actor,action,c,outcome,hash);return result;
            }catch(Exception e){await Audit(actor,action,c,"failed-or-indeterminate",hash,e.Message);throw;}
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
        int empty=0;var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<30&&clock.ElapsedMilliseconds<60000;i++){await pause(1000);empty=Users(await Get(c,"users.api",Math.Min(15000,Math.Max(1,60000-(int)clock.ElapsedMilliseconds)))).Count==0?empty+1:0;if(empty==2)return new{confirmed=true,verifiedEmpty=true,persistenceVerified=false,data=response,message="Lista de usuários vazia em duas leituras. A persistência após reinício não foi verificada automaticamente."};}
        throw new ApiError(504,"ClearUsers aceito, mas cadastro vazio não foi confirmado em duas leituras. Não houve reenvio.");
    }
    static string Value(JsonNode? n)=>n?.ToString()??"";
    static string UserUuid(JsonNode user)=>Value(user["uuid"]??user["rfid"]);
    static string ItemKind(JsonNode item)=>Value(item["kind"]??item["key"]);
    static JsonArray Items(JsonObject payload)=>(payload["items"]??payload["inserts"]) as JsonArray??throw new ApiError(400,"Cadastros da transferência ausentes.");
    static void ValidateTransfer(JsonObject payload)
    {
        if(payload["users"] is not JsonArray users||payload["routes"] is not JsonArray routes||routes.Count is <1 or >256||users.Count>10000||Items(payload).Count>250000)throw new ApiError(400,"Seleção inválida. A rota permite até 256 pontos; a planta é validada separadamente.");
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
    static ApiError UsbRefusal(string operation,string key,JsonNode? response)
    {
        var result=response is JsonObject o?o["result"] as JsonObject:null;
        var state=result?[key]?.ToString()??"sem confirmação";
        var error=(response as JsonObject)?["error"] as JsonObject;
        var code=result?["Code"]?.ToString()??error?["code"]?.ToString();
        if(key=="Plant"&&code=="-2")return new ApiError(502,"O firmware recusou o cadastro da planta pela USB (Plant: "+state+", código -2). A rota ainda não foi substituída. Reinicie o módulo (desligue e ligue), sem limpar a planta, e confira a conexão antes de um novo envio. Se persistir, será necessário diagnosticar o limite/estado interno do cadastro no firmware. Nenhuma limpeza, reinicialização ou repetição automática foi executada; etapas anteriores podem ter sido gravadas.");
        return new ApiError(502,"O módulo não confirmou "+operation+" pela USB ("+key+": "+state+(code==null?"":", código "+code)+"). Nenhum comando RPC foi enviado. A carga foi interrompida; etapas anteriores podem ter sido gravadas.");
    }
    async Task<JsonNode> ClearRoutes(Connection c,int timeout)
    {
        JsonNode? response=null;
        try{response=await Get(c,"clearroute.api",timeout);}
        catch(ModuleHttpError error) when(error.HttpStatus is 404 or 405){ }
        // Only an explicitly unsupported endpoint allows fallback. A firmware Fail/Error
        // may follow a partial write and must never trigger another destructive command.
        if(response==null||!ResponseDone(response,"ClearRoutes")){
            if(c.Transport=="USB")throw UsbRefusal("a limpeza de rotas","ClearRoutes",response);
            if(response!=null&&!EndpointUnsupported(response,"ClearRoutes"))Done(response,"ClearRoutes");
            response=await Rpc(c,"command",new JsonArray("ClearRoutes"),9000,60000);
        }
        Done(response,"ClearRoutes");
        await VerifyEmpty(c,"getdatas.api?route","Route","ClearRoutes");return response;
    }
    async Task VerifyEmpty(Connection c,string path,string key,string operation)
    {
        var result=Result(await Get(c,path,15000));
        if(result[key] is not JsonArray rows||rows.Count!=0)throw new ApiError(502,operation+" retornou Done, mas a lista "+key+" vazia não foi confirmada. A limpeza não será repetida automaticamente; confira o equipamento.");
    }
    async Task<JsonNode> ClearPlant(Connection c)
    {
        var response=await Get(c,"clearplant.api",90000);Done(response,"ClearPlant");
        await VerifyEmpty(c,"getdatas.api","LubrificationPoint","ClearPlant");
        await VerifyEmpty(c,"getdatas.api?lubrificant","Lubrificant","ClearPlant");
        await VerifyEmpty(c,"getdatas.api?route","Route","ClearPlant");return response;
    }
    async Task Insert(Connection c,JsonNode item)
    {
        var kind=ItemKind(item);var values=(JsonArray)item["values"]!;JsonNode? response=null;
        try{response=await Get(c,InsertPath(kind,values));}
        catch(ModuleHttpError error) when(error.HttpStatus is 404 or 405){ }
        if(response!=null&&ResponseDone(response,kind)){await pause(400);return;}
        if(c.Transport=="USB")throw UsbRefusal("o cadastro "+kind,kind,response);
        if(response!=null&&!EndpointUnsupported(response,kind))Done(response,kind);
        if(item["id"] is not JsonValue value||!value.TryGetValue<int>(out var id)||id<1)throw new ApiError(409,"O cadastro não possui identificador RPC estável. Gere outra prévia antes de transmitir.");
        var normalized=(JsonArray)values.DeepClone();normalized[0]=Text(Value(normalized[0]));
        await pause(400);Done(await Rpc(c,"insert",new JsonObject{[kind]=normalized},id),kind);await pause(400);
    }
    async Task<object> Transfer(Connection c,JsonObject payload,Action<ModuleTransferProgress>? progress)
    {
        var users=(JsonArray)payload["users"]!;var routes=(JsonArray)payload["routes"]!;
        int completed=0,total=users.Count+Items(payload).Count+routes.Count+6;
        void Report(string stage,string message,bool advance=false){if(advance)completed++;progress?.Invoke(new(stage,completed,total,message));}
        Report("connection","Verificando conexão e identificação do módulo…");
        string? serial=c.Transport=="USB"?null:await Serial(c);
        if(serial!=null&&payload["expectedSerial"] is JsonValue expected&&expected.TryGetValue<string>(out var selectedSerial)&&selectedSerial!=serial)throw new ApiError(409,"A série lida não corresponde ao módulo selecionado. Nenhuma carga foi enviada.");
        await Get(c,"getdatas.api",5000);await pause(400);
        Report("users","Conexão confirmada. Conferindo lubrificadores…",true);
        var present=Users(await Get(c,"users.api"));var required=new HashSet<string>(present,StringComparer.OrdinalIgnoreCase);
        foreach(var user in users){var id=UserUuid(user!);if(present.Contains(id)){Report("users","Lubrificador já confirmado no módulo.",true);continue;}
            Done(await Get(c,"user.api?name="+Uri.EscapeDataString(Text(Value(user!["name"])))+"&uuid="+Uri.EscapeDataString(id)+"&password="),"User");await pause(400);
            bool confirmed=false;var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<30&&clock.ElapsedMilliseconds<60000;i++){
                await pause(2000);present=Users(await Get(c,"users.api",Math.Min(15000,Math.Max(1,60000-(int)clock.ElapsedMilliseconds))));if(present.Contains(id)&&required.IsSubsetOf(present)){confirmed=true;break;}}
            if(!confirmed)throw new ApiError(504,"Lubrificador não confirmado na lista do módulo. Próximo usuário e rota não foram enviados.");required.Add(id);Report("users","Lubrificador confirmado no módulo.",true);
        }
        if(!required.IsSubsetOf(Users(await Get(c,"users.api"))))throw new ApiError(502,"Um lubrificador desapareceu na confirmação final. A rota não foi enviada.");
        await Get(c,"getdatas.api",5000);await pause(400);
        Report("items","Lubrificadores conferidos. Enviando cadastros…",true);
        foreach(var item in Items(payload)){Report("items","Enviando "+ItemKind(item!)+"…");await Insert(c,item!);Report("items",ItemKind(item!)+" confirmado no módulo.",true);}
        Report("plant-verification","Conferindo todos os pontos do modo planta…");
        var plantData=await Get(c,"getdatas.api",30000);
        var plantCount=VerifyPlant(payload,plantData);await pause(400);
        Report("plant-verification",plantCount+" ponto(s) da planta confirmados. Preparando rota do planejamento…",true);
        Report("routes","Substituindo rotas do módulo…");
        await ClearRoutes(c,15000);await pause(400);Report("routes","Rotas anteriores limpas. Enviando pontos…",true);
        int sent=0;foreach(var route in routes){Done(await Get(c,"route.api?uuid="+Uri.EscapeDataString(Value(route!["uuid"])),5000),"Route");await pause(400);sent++;Report("routes","Ponto "+sent+" de "+routes.Count+" confirmado.",true);if(sent%100==0){await pause(5000);await Get(c,"getdatas.api",5000);await pause(400);}}
        plantData=await Get(c,"getdatas.api",30000);VerifyPlant(payload,plantData,false);await pause(400);
        Report("verification","Conferindo a rota gravada no equipamento…");
        var confirmedRoute=Result(await Get(c,"getdatas.api?route",10000))["Route"] as JsonArray??throw new ApiError(502,"Envio aceito, mas firmware não retornou a rota para conferência. Confira o módulo antes de repetir.");
        VerifyRoutes(routes,confirmedRoute,Result(plantData)["LubrificationPoint"]!.AsArray());
        Report("metadata","Rota conferida. Finalizando registro do envio…",true);
        return new{confirmed=true,serial,users=users.Count,items=Items(payload).Count,plantPoints=plantCount,routes=sent,routeVerification="api-uuid-or-full-path",screenVerified=false,target=c.Target,connectionVersion=c.Version,message="Planta e rota confirmadas pelas APIs do módulo. Confira Modo Rota → A Realizar no visor: a resposta da API não comprova que a navegação do firmware está correta. Nenhum registro de descarga foi apagado."};
    }
    static int VerifyPlant(JsonObject payload,JsonNode response,bool beforeRoute=true)
    {
        var phase=beforeRoute?"A rota não foi substituída.":"A rota já pode ter sido alterada; confira o equipamento antes de repetir.";
        if(Result(response)["LubrificationPoint"] is not JsonArray rows)throw new ApiError(502,"O firmware não retornou os pontos do modo planta para conferência. "+phase);
        var actual=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var row in rows){if(row is not JsonArray a||a.Count<2||a[0] is not JsonValue name||!name.TryGetValue<string>(out var path)||string.IsNullOrWhiteSpace(path)||a[1] is not JsonValue identity||!identity.TryGetValue<string>(out var uuid)||!Guid.TryParse(uuid,out var guid)||!actual.Add(guid.ToString()))throw new ApiError(502,"Lista de pontos da planta inválida ou com UUID duplicado. "+phase);}
        var expected=Items(payload).Where(i=>ItemKind(i!)=="LubrificationPoint").Select(i=>Value(i!["values"]![1])).ToArray();
        if(expected.Any(uuid=>!actual.Contains(uuid)))throw new ApiError(502,"Há pontos da planta não confirmados no equipamento. "+phase);
        return expected.Length;
    }
    internal static void VerifyRoutes(JsonArray selected,JsonArray returned,JsonArray plantRows)
    {
        if(returned.Count!=selected.Count||returned.Any(n=>n is not JsonValue v||!v.TryGetValue<string>(out _)))throw new ApiError(502,"Quantidade ou formato da rota recebida difere da seleção. Confira o módulo antes de repetir.");
        var paths=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(var row in plantRows){if(row is not JsonArray a||a.Count<2||!Guid.TryParse(Value(a[1]),out var id)||string.IsNullOrWhiteSpace(Value(a[0]))||!paths.TryAdd(id.ToString(),Value(a[0]).Trim()))throw new ApiError(502,"A lista da planta não permite conferir os identificadores da rota.");}
        var pathCounts=paths.Values.GroupBy(p=>p,StringComparer.OrdinalIgnoreCase).ToDictionary(g=>g.Key,g=>g.Count(),StringComparer.OrdinalIgnoreCase);
        var remaining=returned.Select(n=>Value(n).Trim()).ToList();
        foreach(var point in selected){
            if(!Guid.TryParse(Value(point?["uuid"]),out var id)||!paths.TryGetValue(id.ToString(),out var path))throw new ApiError(502,"Um ponto selecionado não está na planta recebida.");
            var index=remaining.FindIndex(s=>Guid.TryParse(s,out var found)&&found==id);
            if(index<0&&pathCounts[path]==1)index=remaining.FindIndex(s=>string.Equals(s,path,StringComparison.OrdinalIgnoreCase));
            if(index<0)throw new ApiError(502,"A rota não confirmou o UUID ou caminho completo único de um ponto. Nomes iguais ou sufixos não comprovam a seleção; confira o equipamento antes de repetir.");
            remaining.RemoveAt(index);
        }
    }
    public static string Text(string value){var text=new StringBuilder();var bytes=0;foreach(var rune in value.Trim().EnumerateRunes()){if(bytes+rune.Utf8SequenceLength>31)break;text.Append(rune.ToString());bytes+=rune.Utf8SequenceLength;}return text.ToString();}
    public static string Uuid(string kind,long id,string? preferred=null)
    {if(Guid.TryParse(preferred,out var guid))return guid.ToString().ToUpperInvariant();var prefix=kind switch{"Plant"=>"10000000","Machine"=>"20000000","Component"=>"30000000","Lubrificant"=>"40000000","Point"=>"50000000","User"=>"60000000",_=>"90000000"};return prefix+"-0000-4000-8000-"+(id&0xFFFFFFFFFFFF).ToString("X12");}
    public static string UserId(long id,string? rfid){var normalized=(rfid??"").Replace("-","").Trim().ToUpperInvariant();return normalized.Length==10&&normalized.All(Uri.IsHexDigit)?normalized:(0x6000000000L+Math.Max(0,id)).ToString("X10");}
}
