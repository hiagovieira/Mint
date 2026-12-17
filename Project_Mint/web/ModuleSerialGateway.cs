using System.IO.Ports;
using System.Text;
using System.Text.Json.Nodes;
using System.Diagnostics;

// Current legacy protocol: NewModuleConnection.GetCore/ReadJson.
// This is USB serial, NOT the retired WinUSB binary protocol.
sealed class ModuleSerialGateway
{
    public string[] Ports()=>SerialPort.GetPortNames().OrderBy(p=>p,StringComparer.OrdinalIgnoreCase).ToArray();
    public static void Validate(string port,int baud)
    {
        if(!System.Text.RegularExpressions.Regex.IsMatch(port,@"\ACOM[1-9][0-9]{0,3}\z",System.Text.RegularExpressions.RegexOptions.IgnoreCase))throw new ApiError(400,"Selecione uma porta COM válida do servidor.");
        if(baud<1200||baud>3000000)throw new ApiError(400,"Velocidade USB entre 1200 e 3000000 baud.");
    }
    internal static string ReadJson(Func<int,int> next,int timeoutMs,int limit=16*1024*1024)
    {
        var clock=Stopwatch.StartNew();var json=new StringBuilder();int depth=0;bool inString=false,escaped=false;
        while(clock.ElapsedMilliseconds<timeoutMs){
            int value;try{value=next(Math.Max(1,timeoutMs-(int)clock.ElapsedMilliseconds));}catch(TimeoutException){break;}
            if(value<0)break;char c=(char)value;if(json.Length==0&&c!='{')continue;json.Append(c);
            if(json.Length>limit)throw new ApiError(502,"Resposta USB excedeu o limite permitido.");
            if(inString){if(escaped)escaped=false;else if(c=='\\')escaped=true;else if(c=='\"')inString=false;}
            else if(c=='\"')inString=true;else if(c=='{'||c=='[')depth++;else if(c=='}'||c==']')depth--;
            if(depth==0){var text=json.ToString();try{if(JsonNode.Parse(text) is not JsonObject)throw new System.Text.Json.JsonException();}catch(System.Text.Json.JsonException){throw new ApiError(502,"Resposta USB não contém JSON válido.");}return text;}
        }
        throw new ApiError(504,"O módulo não enviou JSON completo pela USB dentro do prazo.");
    }
    internal async Task<JsonNode> Request(string portName,int baud,string command,int timeoutMs)
    {
        Validate(portName,baud);
        if(!Ports().Contains(portName,StringComparer.OrdinalIgnoreCase))throw new ApiError(409,"A porta USB selecionada não está disponível no servidor.");
        var wire=EncodeCommand(command);
        return await Task.Run<JsonNode>(()=>{
            try{
                using var port=new SerialPort(portName,baud,Parity.None,8,StopBits.One){Encoding=new UTF8Encoding(false),Handshake=Handshake.None,ReadTimeout=timeoutMs,WriteTimeout=timeoutMs,DtrEnable=false,RtsEnable=false};
                port.Open();port.DiscardInBuffer();
                // Exact command used by the current F8 connection test. No RPC/OTA over USB.
                port.Write(wire);
                var text=ReadJson(remaining=>{port.ReadTimeout=remaining;return port.ReadChar();},timeoutMs);
                return JsonNode.Parse(text)!;
            }catch(UnauthorizedAccessException){throw new ApiError(409,"Porta USB ocupada ou sem permissão. Feche a conexão no desktop antes de testar na web.");}
            catch(TimeoutException){throw new ApiError(504,"Tempo limite da comunicação USB.");}
            catch(IOException){throw new ApiError(502,"Falha na porta USB. Confira cabo, driver e velocidade.");}
        });
    }
    internal static string EncodeCommand(string command)
    {if(string.IsNullOrWhiteSpace(command)||command.Length>8192||command.Contains('\r')||command.Contains('\n'))throw new ApiError(400,"Comando USB inválido.");return command+"\r\n";}
    public async Task<object> Probe(string portName,int baud)
    {
        if(!await ModuleGateway.OperationGate.WaitAsync(0))throw new ApiError(409,"Outra operação do módulo está em andamento.");
        try{
            var data=await Request(portName,baud,"getdatas.api?route",5000);
            if(data is not JsonObject root||root["error"]!=null||root["result"] is not JsonObject result||result["Route"] is not JsonArray)throw new ApiError(502,"O dispositivo USB não retornou a lista de rotas esperada do módulo.");
            return new{connected=true,transport="USB",port=portName,baudRate=baud,data};
        }
        finally{ModuleGateway.OperationGate.Release();}
    }
}
