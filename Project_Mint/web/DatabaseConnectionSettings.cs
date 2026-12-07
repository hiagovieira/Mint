using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

sealed partial class SqlReadStore
{
    readonly SemaphoreSlim databaseSettingsGate=new(1,1);
    string databaseSettingsFile="";
    static string SettingsFile(string root)=>Path.Combine(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")??Path.Combine(root,"App_Data"),"database-connection.protected");
    static string? ReadDatabaseSettings(string file)
    {
        if(!File.Exists(file))return null;
        if(!OperatingSystem.IsWindows())throw new InvalidOperationException("A conexão salva usa proteção do usuário Windows.");
        return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(file),null,DataProtectionScope.CurrentUser));
    }
    public object DatabaseSettings()
    {
        var saved=ReadDatabaseSettings(databaseSettingsFile);
        var b=new SqlConnectionStringBuilder(saved??connectionString??"");
        return new{server=b.DataSource,database=b.InitialCatalog,integratedSecurity=b.IntegratedSecurity,user=b.UserID,hasPassword=!string.IsNullOrEmpty(b.Password),saved=saved!=null,restartRequired=saved!=null&&saved!=connectionString,environmentOverride=!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MINT_SQL_CONNECTION_STRING"))};
    }
    internal string BuildDatabaseConnection(JsonObject body)
    {
        if(body.Any(p=>!new[]{"server","database","user","password","integratedSecurity"}.Contains(p.Key)))throw new ApiError(400,"Campo de conexão desconhecido.");
        string Text(string name,int max){var value="";if(body[name]!=null&&(body[name] is not JsonValue v||!v.TryGetValue<string>(out value!)))throw new ApiError(400,"Campo inválido: "+name);if(value.Length>max||value.Any(char.IsControl))throw new ApiError(400,"Campo inválido: "+name);return value.Trim();}
        var server=Text("server",255);var database=Text("database",128);var user=Text("user",128);
        if(server.Length==0||database.Length==0)throw new ApiError(400,"Informe o servidor/instância e o nome do banco.");
        if(body["integratedSecurity"] is not JsonValue v||!v.TryGetValue<bool>(out var integrated))throw new ApiError(400,"Selecione a autenticação.");
        var previous=new SqlConnectionStringBuilder(ReadDatabaseSettings(databaseSettingsFile)??connectionString??"");
        var password="";if(body["password"]!=null&&(body["password"] is not JsonValue pv||!pv.TryGetValue<string>(out password!)))throw new ApiError(400,"Senha inválida.");if(password.Length>512)throw new ApiError(400,"Senha muito longa.");
        var sameTarget=previous.DataSource==server&&previous.InitialCatalog==database&&previous.UserID==user&&previous.IntegratedSecurity==integrated;
        if(!integrated&&string.IsNullOrEmpty(password)&&sameTarget)password=previous.Password;
        if(!integrated&&(user.Length==0||password.Length==0))throw new ApiError(400,"Informe usuário e senha do SQL Server. Ao trocar o destino, informe a senha novamente.");
        var b=new SqlConnectionStringBuilder{DataSource=server,InitialCatalog=database,IntegratedSecurity=integrated,ConnectTimeout=5,ApplicationName="SLI Web",ApplicationIntent=ApplicationIntent.ReadWrite,PersistSecurityInfo=false,Encrypt=SqlConnectionEncryptOption.Mandatory};
        // Preserve the existing transport policy only for the exact same target.
        if(sameTarget){b.Encrypt=previous.Encrypt;b.TrustServerCertificate=previous.TrustServerCertificate;}
        if(!integrated){b.UserID=user;b.Password=password;}
        return b.ConnectionString;
    }
    public async Task<object> TestDatabaseSettings(JsonObject body)
    {
        await using var cn=new SqlConnection(BuildDatabaseConnection(body));await cn.OpenAsync();
        await using var cmd=new SqlCommand("SELECT DB_NAME(),OBJECT_ID('dbo.USERS','U'),OBJECT_ID('dbo.USER_RIGHT','U')",cn){CommandTimeout=5};
        await using var reader=await cmd.ExecuteReaderAsync();await reader.ReadAsync();var name=reader.GetString(0);
        if(reader.IsDBNull(1)||reader.IsDBNull(2))throw new ApiError(400,"O banco não contém as tabelas de usuários e permissões do SLI.");
        return new{connected=true,database=name,message="Conexão realizada. Nenhum dado foi alterado."};
    }
    public async Task<object> SaveDatabaseSettings(JsonObject body)
    {
        if(!OperatingSystem.IsWindows())throw new ApiError(409,"Salvar a conexão requer o servidor Windows.");
        if(!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MINT_SQL_CONNECTION_STRING")))throw new ApiError(409,"A conexão está fixada por variável de ambiente. Remova MINT_SQL_CONNECTION_STRING no servidor para configurar pela tela.");
        await databaseSettingsGate.WaitAsync();try{
            var connection=BuildDatabaseConnection(body);await TestDatabaseSettings(body);
            Directory.CreateDirectory(Path.GetDirectoryName(databaseSettingsFile)!);
            var temp=databaseSettingsFile+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{await File.WriteAllBytesAsync(temp,ProtectedData.Protect(Encoding.UTF8.GetBytes(connection),null,DataProtectionScope.CurrentUser));File.Move(temp,databaseSettingsFile,true);}finally{if(File.Exists(temp))File.Delete(temp);}
            return new{saved=true,restartRequired=true,message="Conexão salva. Reinicie o servidor web para aplicar. O próximo acesso usará os usuários do banco escolhido."};
        }finally{databaseSettingsGate.Release();}
    }
}
