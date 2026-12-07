sealed record UsbMonitorConfig(string Transport,string Port,string Version);
sealed record UsbMonitorStatus(string State,string Port,string ConnectionVersion,string Message,DateTimeOffset ObservedAt);

// Presence checks do not open the COM port. Handshake is read-only and only runs
// on arrival/configuration change, or a throttled retry after a failed handshake.
sealed class UsbModuleMonitor(Func<UsbMonitorConfig> configuration,Func<string[]> ports,Func<string,Task> probe,Func<DateTimeOffset>? clock=null)
{
    readonly SemaphoreSlim gate=new(1,1);
    UsbMonitorStatus status=new("waiting","","","Aguardando conexão USB.",DateTimeOffset.MinValue);
    DateTimeOffset retryAt;
    public async Task<UsbMonitorStatus> Poll()
    {
        if(!await gate.WaitAsync(0))return status;
        try
        {
            var now=clock?.Invoke()??DateTimeOffset.UtcNow;var c=configuration();
            if(c.Version!=status.ConnectionVersion){status=new("waiting",c.Port,c.Version,"Aguardando conexão USB.",now);retryAt=DateTimeOffset.MinValue;}
            if(c.Transport!="USB")return status=new("disabled",c.Port,c.Version,"Detecção USB disponível quando o transporte salvo é USB.",now);
            if(!ports().Contains(c.Port,StringComparer.OrdinalIgnoreCase))
            {retryAt=DateTimeOffset.MinValue;return status=new("disconnected",c.Port,c.Version,"Módulo desconectado.",now);}
            if(status.State=="connected")return status=status with{ObservedAt=now};
            if(now<retryAt)return status;
            retryAt=now.AddSeconds(15);
            try
            {
                await probe(c.Version);
                return status=new("connected",c.Port,c.Version,"Módulo reconhecido e conectado.",now);
            }
            catch(ApiError e) when(e.Status==409)
            {retryAt=now.AddSeconds(3);return status=new("waiting",c.Port,c.Version,"Porta USB disponível. Aguardando liberação para reconhecer o módulo.",now);}
            catch(ApiError e) when(e.Status==403)
            {return status=new("unlicensed",c.Port,c.Version,e.Message,now);}
            catch(ApiError)
            {return status=new("unrecognized",c.Port,c.Version,"USB detectada, mas o módulo ainda não respondeu ao protocolo do legado.",now);}
        }
        finally{gate.Release();}
    }
}
