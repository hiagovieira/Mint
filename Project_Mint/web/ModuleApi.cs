using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

static class ModuleApi
{
    sealed class TransferTicket(string actor,int[] points,string sqlVersion,string connectionVersion,string confirmation,int planningId,int lubricatorId,string? serial)
    {
        public string Actor=actor,SqlVersion=sqlVersion,ConnectionVersion=connectionVersion,Confirmation=confirmation;
        public int[] Points=points;
        public int PlanningId=planningId,LubricatorId=lubricatorId;
        public string? Serial=serial;
        public DateTimeOffset Expires=DateTimeOffset.UtcNow.AddMinutes(15);
        public int State;
        public object? Result;
        public ModuleTransferProgress Progress=new("preparation",0,0,"Preparando envio…","ready");
    }
    static JsonObject Object(object value)=>value as JsonObject??JsonSerializer.SerializeToNode(value)!.AsObject();
    static string Text(JsonObject o,string name)=>o[name] is JsonValue v&&v.TryGetValue<string>(out var s)?s:throw new ApiError(400,"Informe "+name+" como texto.");
    static int[] PointIds(JsonObject body)
    {
        if(body["pointIds"] is not JsonArray values||values.Count is <1 or >256)throw new ApiError(400,"Selecione de 1 a 256 pontos.");
        var ids=values.Select(v=>v is JsonValue j&&j.TryGetValue<int>(out var n)&&n>0?n:throw new ApiError(400,"Identificador de ponto inválido.")).ToArray();
        if(ids.Distinct().Count()!=ids.Length)throw new ApiError(400,"Pontos repetidos na seleção.");return ids;
    }
    static string Actor(HttpContext c)=>c.User.Identity?.Name??throw new ApiError(401,"Sessão encerrada.");
    static int PositiveId(JsonObject o,string key)=>o[key] is JsonValue v&&v.TryGetValue<int>(out var id)&&id>0?id:throw new ApiError(400,"Selecione "+key+" válido.");
    public static void Map(RouteGroupBuilder api,SqlReadStore sql,ModuleOperations operations,Func<HttpContext,Task<JsonObject>> read,ModuleGateway gateway,Action<string> wifiGuard,Action<string>? licenseGuard=null)
    {
        var tickets=new ConcurrentDictionary<string,TransferTicket>();
        var usbMonitor=new UsbModuleMonitor(operations.MonitorConfiguration,operations.UsbPorts,operations.ProbeUsb);
        api.MapGet("/module/connection-status",async()=>Results.Ok(await usbMonitor.Poll()));
        api.MapGet("/module/identity",async Task<IResult>(HttpContext c)=>{
            var q=c.Request.Query;var baudText=q["baudRate"].ToString();var baud=115200;
            if(baudText!=""&&!int.TryParse(baudText,out baud))throw new ApiError(400,"Velocidade USB inválida.");
            return Results.Ok(await operations.Identify(q["transport"].ToString(),q["ip"].ToString(),q["port"].ToString(),baud));
        });
        void MaintenanceGuard(string ip,string version){wifiGuard(ip);if(string.IsNullOrEmpty(version))throw new ApiError(428,"Atualize a conexão antes da manutenção.");if(Object(operations.Settings())["connectionVersion"]?.ToString()!=version)throw new ApiError(412,"A conexão mudou; revise o módulo antes da manutenção.");}
        api.MapGet("/module/settings",()=>Results.Ok(operations.Settings()));
        api.MapPost("/module/settings",async Task<IResult>(HttpContext c)=>Results.Ok(await operations.SaveConnection(await read(c))));
        api.MapGet("/module/ports",()=>Results.Ok(new{ports=new ModuleSerialGateway().Ports()}));
        api.MapGet("/module/transfer/planning/{id:int}",async Task<IResult>(int id)=>{
            if(id<=0)throw new ApiError(400,"Selecione um planejamento.");
            return Results.Ok(await sql.ModuleTransferSelection(id));
        });
        api.MapGet("/module/points",async Task<IResult>(HttpContext c)=>{
            int Page(string key,int fallback,int max){var value=c.Request.Query[key].ToString();if(value=="")return fallback;if(!int.TryParse(value,out var n)||n<0||n>max||key=="take"&&n==0)throw new ApiError(400,"Página de pontos inválida.");return n;}
            return Results.Ok(await sql.List("TRANSPONDERS",Page("skip",0,int.MaxValue),Page("take",500,1000)));
        });
        api.MapGet("/module/choices",async Task<IResult>(HttpContext c)=>{
            if(!c.User.HasClaim("right","ModLoadData")&&!c.User.HasClaim("right","ModTranfert"))return Results.Ok(new{planning=Array.Empty<object>(),lubricators=Array.Empty<object>(),errors=Array.Empty<object>(),modules=Array.Empty<object>()});
            return Results.Ok(await sql.ModuleChoices());
        });
        api.MapGet("/module/reports",async Task<IResult>(HttpContext c)=>{
            static int Page(HttpContext c,string key,int fallback,int min,int max){var s=c.Request.Query[key].ToString();if(s=="")return fallback;if(!int.TryParse(s,out var n)||n<min||n>max)throw new ApiError(400,"Página de relatórios inválida.");return n;}
            return Results.Ok(await sql.ModuleReports(Page(c,"skip",0,0,int.MaxValue),Page(c,"take",200,1,500)));
        });
        api.MapGet("/module/reports/dashboard",async Task<IResult>(HttpContext c)=>{
            if(!DateOnly.TryParseExact(c.Request.Query["start"].ToString(),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var start)||!DateOnly.TryParseExact(c.Request.Query["end"].ToString(),"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var end)||end<start||end.DayNumber-start.DayNumber>365||end==DateOnly.MaxValue)throw new ApiError(400,"Informe início e fim válidos, em um período de até 366 dias.");
            if(c.Request.Headers["X-Mint-Source"]!="sqlserver"||!sql.Configured)return Results.Ok(new{available=false,source="local",notice="O histórico de execução, anomalias e consumo está no SQL Server. Selecione essa fonte para consultar as descargas validadas.",headers=Array.Empty<object>(),rows=Array.Empty<object>()});
            return Results.Ok(await sql.ReportsDashboard(start,end));
        });
        api.MapGet("/module/reports/{id:int}",async Task<IResult>(int id)=>{if(id<=0)throw new ApiError(400,"Relatório inválido.");return Results.Ok(await sql.ModuleReport(id));});
        api.MapPost("/module/reboot",async Task<IResult>(HttpContext c)=>{var b=await read(c);var ip=Text(b,"ip");return Results.Ok(await gateway.Reboot(ip,Text(b,"confirmation"),Actor(c),()=>MaintenanceGuard(ip,Text(b,"connectionVersion")),operations.DemandMaintenanceLicense));});
        api.MapPost("/module/firmware",async Task<IResult>(HttpContext c)=>{
            var size=c.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();if(size is{IsReadOnly:false})size.MaxRequestBodySize=16777216;
            if(c.Request.ContentType!="application/octet-stream")throw new ApiError(415,"Envie firmware em application/octet-stream.");
            using var buffer=new MemoryStream();var chunk=new byte[8192];int bytes;while((bytes=await c.Request.Body.ReadAsync(chunk,c.RequestAborted))>0){if(buffer.Length+bytes>16777216)throw new ApiError(413,"Firmware excede 16 MB.");buffer.Write(chunk,0,bytes);}
            var ip=c.Request.Headers["X-Module-IP"].ToString();return Results.Ok(await gateway.Upload(ip,c.Request.Headers["X-Firmware-Filename"].ToString(),buffer.ToArray(),c.Request.Headers["X-Operation-Confirmation"].ToString(),Actor(c),()=>MaintenanceGuard(ip,c.Request.Headers["X-Module-Connection-Version"].ToString()),operations.DemandMaintenanceLicense));
        });
        api.MapPost("/module/read",async Task<IResult>(HttpContext c)=>{
            var body=await read(c);var action=Text(body,"action");
            var mapped=action switch{"probe"=>"probe","serial"=>"serial","tag"=>"readTag","download"=>"registers","routes"=>"route",_=>throw new ApiError(400,"Consulta de módulo inválida.")};
            AccessPolicy.DemandModuleRead(c.User,action);
            return Results.Ok(await operations.Read(mapped));
        });
        api.MapPost("/module/transfer/preview",async Task<IResult>(HttpContext c)=>{
            foreach(var old in tickets.Where(x=>x.Value.Expires<DateTimeOffset.UtcNow&&Volatile.Read(ref x.Value.State)!=1))tickets.TryRemove(old.Key,out _);
            if(tickets.Count>=200)throw new ApiError(429,"Há muitas prévias abertas; aguarde as anteriores expirarem.");
            var body=await read(c);var registered=Object(await sql.ModuleChoices());
            if(registered["moduleCount"]?.GetValue<int>()==0)throw new ApiError(409,"Não existe módulo cadastrado.");
            if(registered["modules"] is not JsonArray available||available.Count==0)throw new ApiError(409,"Não existe módulo ativo. Ative um módulo cadastrado antes de enviar.");
            var ids=PointIds(body);var planningId=PositiveId(body,"planningId");var lubricatorId=PositiveId(body,"lubricatorId");var plan=await sql.ModuleTransferPlan(ids,planningId,lubricatorId);var settings=Object(operations.Settings());
            string? serial=body.ContainsKey("serial")?Text(body,"serial"):null;
            if(settings["transport"]?.ToString()=="USB"){
                if(string.IsNullOrWhiteSpace(serial)){
                    var active=available;
                    if(active.Count!=1)throw new ApiError(409,"Selecione o módulo: há mais de um cadastro ativo.");
                    serial=active[0]?["serial"]?.ToString();
                    if(string.IsNullOrWhiteSpace(serial))throw new ApiError(409,"O módulo cadastrado não possui série.");
                }
            }
            if(!string.IsNullOrWhiteSpace(serial)){
                licenseGuard?.Invoke(serial);
                var choices=Object(await sql.ModuleChoices());if(choices["modules"] is not JsonArray modules||modules.Count(m=>m?["serial"]?.ToString()==serial)!=1)throw new ApiError(409,"Selecione um único módulo ativo com esta série.");
            }
            var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));var phrase=settings["confirmations"]?["transfer"]?.ToString()??throw new ApiError(503,"Conexão do módulo indisponível.");
            tickets[token]=new(Actor(c),ids,Text(plan,"version"),Text(settings,"connectionVersion"),phrase,planningId,lubricatorId,serial);
            var usbAssociation=settings["transport"]?.ToString()=="USB";
            return Results.Ok(new{version=token,confirmation=phrase,target=settings["target"]?.ToString(),serial,manualUsbAssociation=usbAssociation,message=usbAssociation?"Carga USB associada ao cadastro de série "+serial+". Confira que o equipamento conectado corresponde ao cadastro selecionado; a série pode não ser informada pelo firmware USB.":null,context=plan["context"]?.DeepClone(),summary=new{points=ids.Length,routePoints=ids.Length,plantPoints=plan["plantPointCount"]?.GetValue<int>()??0,users=(plan["users"] as JsonArray)?.Count??0,items=(plan["items"] as JsonArray)?.Count??0},points=plan["routes"]?.DeepClone()});
        });
        api.MapGet("/module/transfer/progress/{token}",IResult(string token,HttpContext c)=>{
            if(!tickets.TryGetValue(token,out var ticket)||ticket.Actor!=Actor(c)||ticket.Expires<DateTimeOffset.UtcNow&&Volatile.Read(ref ticket.State)!=1)
                throw new ApiError(404,"Envio não encontrado ou expirado.");
            return Results.Ok(Volatile.Read(ref ticket.Progress));
        });
        api.MapPost("/module/transfer",async Task<IResult>(HttpContext c)=>{
            var body=await read(c);var token=Text(body,"version");
            if(!tickets.TryGetValue(token,out var ticket)||ticket.Expires<DateTimeOffset.UtcNow||ticket.Actor!=Actor(c))throw new ApiError(412,"Prévia ausente/expirada. Revise a carga novamente.");
            if(Text(body,"confirmation")!=ticket.Confirmation)throw new ApiError(400,"Digite a confirmação exata mostrada na prévia.");
            if(body.ContainsKey("pointIds")&&!PointIds(body).SequenceEqual(ticket.Points))throw new ApiError(412,"A seleção mudou. Gere outra prévia.");
            if(Volatile.Read(ref ticket.State)==2)return Results.Ok(ticket.Result);
            if(Interlocked.CompareExchange(ref ticket.State,1,0)!=0)throw new ApiError(409,"Carga já iniciada ou de resultado indeterminado. Não será repetida automaticamente; confira o módulo e gere uma nova prévia.");
            Volatile.Write(ref ticket.Progress,new("preparation",0,0,"Validando dados e licença…"));
            try{
            var plan=await sql.ModuleTransferPlan(ticket.Points,ticket.PlanningId,ticket.LubricatorId);
            if(Text(plan,"version")!=ticket.SqlVersion)throw new ApiError(412,"Os cadastros mudaram. Gere outra prévia antes de transmitir.");
            plan["_connectionVersion"]=ticket.ConnectionVersion;
            if(!string.IsNullOrWhiteSpace(ticket.Serial)){
                var currentChoices=Object(await sql.ModuleChoices());
                if(currentChoices["modules"] is not JsonArray registeredModules||registeredModules.Count(m=>m?["serial"]?.ToString()==ticket.Serial)!=1)throw new ApiError(412,"O cadastro do módulo mudou. Atualize as opções e confira a prévia novamente.");
                plan["expectedSerial"]=ticket.Serial;
                plan["_allowUsbSerialAssociation"]=true;
            }
            var result=Object(await operations.Execute("transfer",ticket.Confirmation,Actor(c),plan,p=>Volatile.Write(ref ticket.Progress,p)));
            if(result["confirmed"]?.ToString()!="true")throw new ApiError(502,"O módulo não confirmou a transferência completa.");
            // Device transmission and SQL are separate operations. Never retry physical writes because SQL metadata failed.
            string? metadataWarning=null;var serial=result["serial"]?.ToString()??ticket.Serial;
            if(string.IsNullOrWhiteSpace(serial))metadataWarning="Carga confirmada, mas não foi possível identificar o módulo para registrar o histórico de envio.";
            else{try{var updated=Object(await sql.ModuleTransferCompleted(serial,ticket.Points,ticket.PlanningId,ticket.LubricatorId,ticket.SqlVersion));if(updated["updated"]?.ToString()!="1")metadataWarning="Carga confirmada, mas não existe cadastro único correspondente à série para registrar o histórico.";}catch(Exception e) when(e is ApiError or Microsoft.Data.SqlClient.SqlException or IOException){metadataWarning="Carga confirmada no módulo, mas houve falha ao registrar o contexto de envio no banco. Não repita o envio por causa deste aviso.";}}
            result["associatedSerial"]=serial;result["serialSource"]=result["serial"]==null?"manual-association":"device";
            result["metadataWarning"]=metadataWarning;ticket.Result=result;
            var last=Volatile.Read(ref ticket.Progress);
            Volatile.Write(ref ticket.Progress,new("completed",last.Total,last.Total,"Envio confirmado pelas APIs do módulo.","completed"));
            Volatile.Write(ref ticket.State,2);return Results.Ok(result);
            }catch(Exception e){
                var last=Volatile.Read(ref ticket.Progress);
                Volatile.Write(ref ticket.Progress,last with{Status="failed",Message=e.Message});
                throw;
            }
        });
        api.MapPost("/module/download/preview",async Task<IResult>(HttpContext c)=>{
            var body=await read(c);var data=Object(await operations.Read("registers"));
            if(data["records"] is not JsonArray records)throw new ApiError(502,"O módulo não retornou registros de descarga válidos.");
            var serial=data["serial"]?.ToString();
            if(string.IsNullOrWhiteSpace(serial)){
                // A leitura apenas prepara a conferência; não grava nem apaga registros.
                serial=body.ContainsKey("serial")?Text(body,"serial").Trim():"";
                var choices=await sql.ModuleChoices();
                var modules=(choices["modules"] as JsonArray)?.OfType<JsonObject>().ToArray()??[];
                if(string.IsNullOrWhiteSpace(serial)&&modules.Length==1)serial=modules[0]["serial"]?.ToString()?.Trim();
                if(string.IsNullOrWhiteSpace(serial)||modules.Count(m=>m["serial"]?.ToString()?.Trim()==serial)!=1)
                    throw new ApiError(409,"Selecione um cadastro ativo e único para o módulo USB conectado.");
            }
            if(records.Count==0)return Results.Ok(new JsonObject{
                ["rows"]=new JsonArray(),["records"]=records.DeepClone(),["total"]=0,["unresolved"]=0,["serial"]=serial,
                ["transport"]=data["transport"]?.DeepClone(),["target"]=data["target"]?.DeepClone(),
                ["message"]="Leitura concluída. O módulo retornou 0 registros de execução. Não há registros para gravar."
            });
            licenseGuard?.Invoke(serial);
            var preview=await sql.ModuleDownloadPreview(records,serial,Actor(c));preview["serial"]=serial;preview["confirmation"]="GRAVAR DESCARGA NO BANCO";
            preview["records"]=records.DeepClone();preview["total"]=records.Count;
            preview["transport"]=data["transport"]?.DeepClone();preview["target"]=data["target"]?.DeepClone();
            return Results.Ok(preview);
        });
        api.MapPost("/module/download/commit",async Task<IResult>(HttpContext c)=>{
            var body=await read(c);if(Text(body,"confirmation")!="GRAVAR DESCARGA NO BANCO")throw new ApiError(400,"Confirme a gravação da descarga no banco.");
            var comment=body.ContainsKey("comment")?Text(body,"comment"):"";if(comment.Length>255)throw new ApiError(400,"Comentário de até 255 caracteres.");
            if(body.ContainsKey("adjustments")&&body["adjustments"] is not JsonArray)throw new ApiError(400,"A revisão deve ser uma lista por registro.");
            return Results.Ok(await sql.ModuleDownloadCommit(Text(body,"token"),Actor(c),comment,body["adjustments"] as JsonArray,licenseGuard));
        });
        api.MapPost("/module/action",async Task<IResult>(HttpContext c)=>{
            var body=await read(c);var action=Text(body,"action");AccessPolicy.DemandModuleAction(c.User,action);
            var mapped=action switch{"clear-routes"=>"clearRoutes","clear-plant"=>"clearPlant","clear-users"=>"clearUsers","erase-tag"=>"eraseTag",_=>throw new ApiError(400,"Ação de módulo inválida.")};
            body.Remove("_allowUsbCleanupAssociation");body.Remove("expectedSerial");
            if(Object(operations.Settings())["transport"]?.ToString()=="USB"&&mapped!="clearUsers"){
                var choices=Object(await sql.ModuleChoices());
                if(choices["moduleCount"]?.GetValue<int>()==0)throw new ApiError(409,"Não existe módulo cadastrado.");
                var available=choices["modules"] as JsonArray??new JsonArray();
                if(available.Count==0)throw new ApiError(409,"Não existe módulo ativo cadastrado.");
                var serial=body.ContainsKey("serial")?Text(body,"serial"):available.Count==1?available[0]?["serial"]?.ToString():null;
                if(string.IsNullOrWhiteSpace(serial)||available.Count(m=>m?["serial"]?.ToString()==serial)!=1)throw new ApiError(409,"Selecione um único cadastro ativo do módulo conectado para a limpeza USB.");
                body["expectedSerial"]=serial;body["_allowUsbCleanupAssociation"]=true;
            }
            if(!body.ContainsKey("_connectionVersion"))body["_connectionVersion"]=body["connectionVersion"]?.DeepClone();
            return Results.Ok(await operations.Execute(mapped,Text(body,"confirmation"),Actor(c),body));
        });
    }
}
