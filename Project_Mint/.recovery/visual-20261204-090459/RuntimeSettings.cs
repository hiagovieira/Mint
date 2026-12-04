using System.Data;
using System.Text;
using System.Text.Json.Nodes;

sealed record WebRuntimeSettings(string Language,int IdleSeconds,bool LogEnabled,string LogPath);
sealed partial class SqlReadStore
{
    public async Task<WebRuntimeSettings> RuntimeSettings()
    {
        await using var cn=Connection();await cn.OpenAsync();await using var cmd=ConfigurationCommand(cn,"SELECT TOP(2) LanguageUsed,TimeOutLogOut,LogStatus,LogPath FROM dbo.CONFIG");await using var r=await cmd.ExecuteReaderAsync();if(!await r.ReadAsync())return new("Português",0,false,"");
        var result=new WebRuntimeSettings(Convert.ToString(r[0])??"Português",r.IsDBNull(1)?0:Math.Clamp(Convert.ToInt32(r[1]),0,7200),!r.IsDBNull(2)&&r.GetBoolean(2),Convert.ToString(r[3])??"");if(await r.ReadAsync())throw new ApiError(409,"Configuração geral duplicada.");return result;
    }
}
sealed class RuntimeFileLog(string contentRoot)
{
    public string? LastError{get;private set;}
    public void ReportFailure(Exception error)=>LastError="Não foi possível gravar o log configurado ("+error.GetType().Name+"). Confira a pasta e suas permissões no servidor.";
    readonly SemaphoreSlim gate=new(1,1);
    public async Task Append(WebRuntimeSettings settings,string actor,string operation)
    {
        if(!settings.LogEnabled){LastError=null;return;}
        var path=settings.LogPath;if(string.IsNullOrWhiteSpace(path)||!Path.IsPathFullyQualified(path)||path.StartsWith("\\\\"))throw new IOException("Configure uma pasta local absoluta para o log.");
        var root=Path.GetFullPath(path);var publicRoot=Path.GetFullPath(Path.Combine(contentRoot,"wwwroot"))+Path.DirectorySeparatorChar;
        var directory=Path.GetFullPath(Path.Combine(root,"LogFile"));if((directory+Path.DirectorySeparatorChar).StartsWith(publicRoot,StringComparison.OrdinalIgnoreCase))throw new IOException("A pasta de log não pode ficar em wwwroot.");
        await gate.WaitAsync();try{Directory.CreateDirectory(directory);var safe=new string((actor+"       "+operation).Where(c=>!char.IsControl(c)).ToArray());await File.AppendAllTextAsync(Path.Combine(directory,DateTime.Now.ToString("d-M-yyyy")+".txt"),DateTime.Now.ToString("O")+"       "+safe+Environment.NewLine,Encoding.UTF8);LastError=null;}finally{gate.Release();}
    }
}
