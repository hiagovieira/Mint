using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Security.Cryptography;

sealed class ModuleHttpError(int httpStatus):ApiError(502,"O módulo recusou a operação (HTTP "+httpStatus+"). Não houve confirmação de sucesso.")
{public int HttpStatus{get;}=httpStatus;}

sealed class ModuleGateway
{
    internal static readonly SemaphoreSlim OperationGate=new(1,1);
    readonly HttpClient client;readonly string path;readonly string auditDirectory;readonly SemaphoreSlim gate=OperationGate;
    public ModuleGateway(string auditDirectory,HttpMessageHandler? handler=null,string? settingsPath=null)
    {
        this.auditDirectory=auditDirectory;path=settingsPath??Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Project_Mint","new-module-ip.txt");
        client=new HttpClient(handler??new SocketsHttpHandler{AllowAutoRedirect=false,UseProxy=false,ConnectTimeout=TimeSpan.FromSeconds(3)}){Timeout=Timeout.InfiniteTimeSpan};
    }
    public static string ValidateIp(string ip)
    {
        if(!IPAddress.TryParse(ip,out var address)||address.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork)throw new ApiError(400,"Informe um IPv4 da rede local.");
        var b=address.GetAddressBytes();if(!(b[0]==10||b[0]==192&&b[1]==168||b[0]==172&&b[1]>=16&&b[1]<=31)||b[3] is 0 or 255)throw new ApiError(400,"O módulo deve usar um endereço IPv4 privado da rede local.");return address.ToString();
    }
    public string Ip {get{try{return ValidateIp(File.ReadAllText(path).Trim());}catch{return "192.168.25.33";}}}
    public async Task SaveIp(string ip){ip=ValidateIp(ip);Directory.CreateDirectory(Path.GetDirectoryName(path)!);var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";await File.WriteAllTextAsync(temp,ip);File.Move(temp,path,true);}
    internal async Task<byte[]> Send(string ip,string relative,HttpMethod method,byte[]? bytes=null,string? contentType=null,string? filename=null,int seconds=5,bool readOnly=false)
    {
        ip=ValidateIp(ip);using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(seconds));using var request=new HttpRequestMessage(method,"http://"+ip+"/"+relative){Version=HttpVersion.Version10,VersionPolicy=HttpVersionPolicy.RequestVersionExact};request.Headers.ConnectionClose=true;
        if(bytes!=null){request.Content=new ByteArrayContent(bytes);request.Content.Headers.ContentType=new(contentType!);}if(filename!=null)request.Headers.Add("X-Filename",filename);
        try{
            using var response=await client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,timeout.Token);
            if(response.StatusCode!=HttpStatusCode.OK)throw new ModuleHttpError((int)response.StatusCode);
            await using var stream=await response.Content.ReadAsStreamAsync(timeout.Token);using var buffer=new MemoryStream();var chunk=new byte[8192];int read;while((read=await stream.ReadAsync(chunk,timeout.Token))>0){if(buffer.Length+read>16*1024*1024)throw new ApiError(502,"Resposta do módulo maior que 16 MB.");buffer.Write(chunk,0,read);}return buffer.ToArray();
        }catch(OperationCanceledException){throw new ApiError(504,readOnly?"A consulta de leitura ao módulo em "+ip+" expirou. Confira se o equipamento está ligado, o IP e a conexão do servidor à mesma rede. Não houve repetição automática.":"Tempo limite do módulo. Em operações de escrita o resultado é indeterminado; confira o equipamento antes de repetir.");}
        catch(HttpRequestException){throw new ApiError(502,"Não foi possível comunicar com o módulo em "+ip+". Confira IP e rede; não há confirmação de execução.");}
        catch(IOException){throw new ApiError(502,readOnly?"A resposta de leitura do módulo em "+ip+" foi interrompida. Confira a conexão e tente a consulta novamente.":"A conexão com o módulo foi interrompida. O resultado da escrita é indeterminado; confira o equipamento antes de repetir.");}
    }
    public async Task<object> Probe(string? supplied=null)
    {
        if(!await gate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{return await ProbeCore(supplied);}finally{gate.Release();}
    }
    async Task<object> ProbeCore(string? supplied)
    {
        var ip=ValidateIp(supplied??Ip);var bytes=await Send(ip,"getdatas.api",HttpMethod.Get,readOnly:true);JsonNode? data;try{data=JsonNode.Parse(bytes);}catch(System.Text.Json.JsonException){throw new ApiError(502,"getdatas.api não retornou JSON válido.");}
        if(data is not JsonObject root||root["error"]!=null||root["result"] is not JsonObject result)throw new ApiError(502,"getdatas.api não retornou dados de módulo válidos.");
        var names=new HashSet<string>(new[]{"NS_IOT","serial","serialnumber","numserie","serial_number"},StringComparer.OrdinalIgnoreCase);
        var serials=result.Where(p=>names.Contains(p.Key)&&p.Value is JsonValue).Select(p=>p.Value!.ToString().Trim()).Distinct().ToArray();
        if(serials.Length>1||serials.Length==1&&(serials[0].Length>255||!long.TryParse(serials[0],out var number)||number<=0))throw new ApiError(502,"Número de série inválido retornado pelo módulo.");
        var serial=serials.SingleOrDefault();return new{connected=true,ip,serial,serialVerified=serial!=null,data};
    }
    public async Task<string> FirmwareName(string ip)
    {
        var body=Encoding.UTF8.GetBytes("{\"jsonrpc\":\"2.0.0\",\"method\":\"get\",\"params\":[\"PName\"],\"id\":0}");
        JsonNode? json;try{json=JsonNode.Parse(await Send(ip,"rpc.api",HttpMethod.Post,body,"application/json",readOnly:true));}catch(System.Text.Json.JsonException){throw new ApiError(502,"Resposta RPC inválida.");}
        var name=json is JsonObject obj&&obj["result"] is JsonObject result?result["PName"]?.ToString():null;if(string.IsNullOrWhiteSpace(name)||name.Length>120||name.Any(char.IsControl))throw new ApiError(502,"O módulo não informou PName; reinício não autorizado.");return name;
    }
    async Task Audit(string actor,string action,string ip,string? name,string? hash,string outcome)
    {Directory.CreateDirectory(auditDirectory);await File.WriteAllTextAsync(Path.Combine(auditDirectory,"hardware-"+Guid.NewGuid().ToString("N")+".json"),System.Text.Json.JsonSerializer.Serialize(new{actor,action,ip,name,hash,outcome,at=DateTimeOffset.UtcNow}));}
    public async Task<object> Upload(string ip,string name,byte[] bytes,string confirmation,string actor,Action? maintenanceGuard=null,Func<Task>? licenseGuard=null)
    {
        ip=ValidateIp(ip);if(confirmation!="ENVIAR FIRMWARE PARA "+ip)throw new ApiError(400,"Confirme o envio digitando a frase e o IP do módulo.");
        if(name.Length>120||!System.Text.RegularExpressions.Regex.IsMatch(name,@"\A[A-Za-z0-9_.-]+\.ota\z",System.Text.RegularExpressions.RegexOptions.IgnoreCase)||bytes.Length is <1 or >16777216)throw new ApiError(400,"Selecione firmware .ota de até 16 MB, com nome sem espaços.");
        if(!await gate.WaitAsync(0))throw new ApiError(409,"Outra operação de manutenção está em andamento.");var hash=Convert.ToHexString(SHA256.HashData(bytes));
        try{maintenanceGuard?.Invoke();if(licenseGuard!=null)await licenseGuard();await Audit(actor,"firmware",ip,name,hash,"attempt");await Send(ip,"ota.api",HttpMethod.Post,bytes,"application/octet-stream",name,180);await Audit(actor,"firmware",ip,name,hash,"http-accepted");return new{accepted=true,ip,name,sha256=hash,rebooted=false,message="Firmware aceito via HTTP; instalação e inicialização ainda devem ser verificadas no equipamento."};}finally{gate.Release();}
    }
    public async Task<object> Reboot(string ip,string confirmation,string actor,Action? maintenanceGuard=null,Func<Task>? licenseGuard=null)
    {
        ip=ValidateIp(ip);if(confirmation!="REINICIAR MODULO "+ip)throw new ApiError(400,"Confirme o reinício digitando a frase e o IP.");if(!await gate.WaitAsync(0))throw new ApiError(409,"Outra operação de manutenção está em andamento.");
        try{maintenanceGuard?.Invoke();if(licenseGuard!=null)await licenseGuard();var name=await FirmwareName(ip);await Audit(actor,"reboot",ip,name,null,"attempt");await Send(ip,"command?reboot="+Uri.EscapeDataString(name),HttpMethod.Get);return new{accepted=true,ip,message="Comando aceito. Aguarde o módulo reiniciar e teste a conexão novamente."};}finally{gate.Release();}
    }
}
