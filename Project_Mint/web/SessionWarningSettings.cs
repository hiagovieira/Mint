using System.Text.Json;

sealed class SessionWarningSettings
{
    readonly string path;
    readonly SemaphoreSlim gate=new(1,1);
    int seconds=10;
    public int Seconds=>Volatile.Read(ref seconds);
    public SessionWarningSettings(string contentRoot)
    {
        path=Path.Combine(contentRoot,"App_Data","session-warning.json");
        if(File.Exists(path))
        {
            using var data=JsonDocument.Parse(File.ReadAllText(path));
            var saved=data.RootElement.GetProperty("warningSeconds").GetInt32();
            if(saved is <5 or >300)throw new InvalidDataException("Tempo de aviso de sessão inválido.");
            seconds=saved;
        }
    }
    public async Task Save(int value)
    {
        if(value is <5 or >300)throw new ApiError(400,"O aviso deve durar de 5 a 300 segundos.");
        await gate.WaitAsync();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(new{warningSeconds=value}));
            File.Move(temp,path,true);
            Volatile.Write(ref seconds,value);
        }
        finally{gate.Release();}
    }
}
