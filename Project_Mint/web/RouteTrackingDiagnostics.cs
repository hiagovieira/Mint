using System.Text.Json.Nodes;

sealed partial class RouteTracking
{
    public async Task DemandModuleRead(string source,string id,string actor,JsonObject body,PhoneGrant? phone=null)
    {
        var device=Device(body);
        await gate.WaitAsync();try{
            var run=await Read(source,id);var binding=run["collector"] as JsonObject;
            if(binding==null||Text(binding,"deviceId")!=device)throw new ApiError(409,"Vincule o telefone à rota antes de consultar o módulo.");
            var required=binding["requiresLocation"]?.GetValue<bool>()==true;
            DemandCollector(run,source,actor,device,phone,required);
            if(required&&!FreshLocation(run,device))throw new ApiError(409,"Autorize o GPS atual do telefone antes da leitura do módulo.");
        }finally{gate.Release();}
    }
    // Client transport failures are diagnostics, never proof of a module reading.
    public async Task ReportCollectorFailure(string source,string id,string actor,JsonObject body,PhoneGrant? phone=null)
    {
        var device=Device(body);var message=Text(body,"message").Trim();
        if(message.Length is <1 or >1200||message.Any(c=>char.IsControl(c)&&c!='\n'))throw new ApiError(400,"Diagnóstico de coleta inválido.");
        await gate.WaitAsync();try{
            var run=await Read(source,id);var binding=run["collector"] as JsonObject;
            if(binding==null||Text(binding,"deviceId")!=device)throw new ApiError(409,"Dispositivo não vinculado à rota.");
            DemandCollector(run,source,actor,device,phone,binding["requiresLocation"]?.GetValue<bool>()==true);
            run["collectorDiagnostic"]=new JsonObject{["state"]="read-error",["message"]=message,["reportedAt"]=DateTimeOffset.UtcNow.ToString("O")};
            await Save(source,run);
        }finally{gate.Release();}
    }
}
