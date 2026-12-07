using System.Data;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;

interface IReadStore
{
    Task<object> Counts();
    Task<object> List(string entity,int skip,int take);
    Task<Dictionary<string,List<JsonObject>>> Snapshot();
}

// Consultas e gravações da árvore usam listas compiladas; nunca SQL vindo do cliente.
sealed partial class SqlReadStore : IReadStore
{
    readonly string? connectionString;
    readonly string changesDirectory;
    // O esquema alternativo é exclusivo de testes internos; não existe parâmetro HTTP/variável de ambiente para isso.
    readonly string configurationSchema;
    public bool TreeWritesEnabled=>Configured && Environment.GetEnvironmentVariable("MINT_SQL_TREE_WRITES")=="true";
    public bool Configured => connectionString is not null;
    public string ConfigurationSource {get;}
    public SqlReadStore(string contentRoot,string configurationSchema="dbo")
    {
        if(!System.Text.RegularExpressions.Regex.IsMatch(configurationSchema,@"\A[A-Za-z][A-Za-z0-9_]{0,100}\z"))throw new ArgumentException("Esquema de configuração inválido.",nameof(configurationSchema));
        this.configurationSchema=configurationSchema;
        changesDirectory=Environment.GetEnvironmentVariable("MINT_SQL_CHANGE_DIR")??Path.Combine(contentRoot,"App_Data","SqlChanges");
        var supplied=Environment.GetEnvironmentVariable("MINT_SQL_CONNECTION_STRING");
        databaseSettingsFile=SettingsFile(contentRoot);
        var saved=string.IsNullOrWhiteSpace(supplied)?ReadDatabaseSettings(databaseSettingsFile):null;
        if(saved!=null)supplied=saved;
        var legacy=Environment.GetEnvironmentVariable("MINT_SQL_USE_LEGACY_CONFIG")=="true";
        ConfigurationSource=saved!=null?"web-settings":!string.IsNullOrWhiteSpace(supplied)?"environment":legacy?"legacy-config":"none";
        if(string.IsNullOrWhiteSpace(supplied) && legacy)
        {
            var file=Environment.GetEnvironmentVariable("MINT_SQL_LEGACY_CONFIG") ?? Path.GetFullPath(Path.Combine(contentRoot,"..","app.config"));
            var document=XDocument.Load(file);
            supplied=document.Descendants("connectionStrings").Elements("add").FirstOrDefault(x=>(string?)x.Attribute("name")=="Project_Mint.Properties.Settings.MINTConnectionString")?.Attribute("connectionString")?.Value;
            if(string.IsNullOrWhiteSpace(supplied))throw new InvalidOperationException("Configuração SQL legada não encontrada.");
        }
        if(string.IsNullOrWhiteSpace(supplied))return;
        var b=new SqlConnectionStringBuilder(supplied){ConnectTimeout=5,ApplicationName="SLI Web",ApplicationIntent=ApplicationIntent.ReadWrite,PersistSecurityInfo=false};
        // Compatibilidade com o desktop LOCAL: IPC explícito, sem tráfego TCP ou alteração no SQL Server.
        // Configurações fornecidas por variável de ambiente mantêm a política TLS do driver/usuário.
        if(ConfigurationSource=="legacy-config" && OperatingSystem.IsWindows()
            && (b.DataSource.Equals(Environment.MachineName,StringComparison.OrdinalIgnoreCase)
                || b.DataSource.StartsWith(Environment.MachineName+"\\",StringComparison.OrdinalIgnoreCase)))
        {
            b.DataSource="lpc:"+b.DataSource;
            if(!b.ContainsKey("Encrypt"))b.Encrypt=SqlConnectionEncryptOption.Optional;
        }
        connectionString=b.ConnectionString;
    }
    SqlConnection Connection()=>Configured?new SqlConnection(connectionString):throw new ApiError(503,"Conexão SQL não configurada. Use o iniciador com -Banco.");
    static SqlCommand Command(SqlConnection connection,string sql,SqlTransaction? transaction=null)=>new(sql,connection,transaction){CommandTimeout=15};
    static string Columns(Entity e)=>string.Join(",",e.Fields.Select(f=>f.Name).Prepend(e.IdField).Select(n=>"["+n+"]"));
    static string Table(Entity e)=>"[dbo].["+e.Name+"]";
    static JsonObject Row(SqlDataReader reader,Entity e)
    {
        var row=new JsonObject();
        for(int i=0;i<reader.FieldCount;i++)
        {
            var name=reader.GetName(i);
            if(reader.IsDBNull(i)){row[name]=null;continue;}
            var value=reader.GetValue(i);
            row[name]=value switch
            {
                int n=>JsonValue.Create(n),long n=>JsonValue.Create(n),decimal n=>JsonValue.Create(n),double n=>JsonValue.Create(n),
                DateTime d=>JsonValue.Create(d.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)),
                _=>JsonValue.Create(Convert.ToString(value,CultureInfo.InvariantCulture))
            };
        }
        return row;
    }
    public async Task<object> Status()
    {
        if(!Configured)return new{configured=false,connected=false,readOnly=true,configurationSource=ConfigurationSource};
        await using var connection=Connection();await connection.OpenAsync();
        await using var cmd=Command(connection,"SELECT DB_NAME(),CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(50)),@@SERVERNAME");
        await using var reader=await cmd.ExecuteReaderAsync();await reader.ReadAsync();
        return new{configured=true,connected=true,readOnly=!TreeWritesEnabled,treeWritesEnabled=TreeWritesEnabled,genericReadOnly=true,database=reader.GetString(0),version=reader.GetString(1),server=reader.GetString(2),configurationSource=ConfigurationSource,
            transport=connection.DataSource.StartsWith("lpc:",StringComparison.OrdinalIgnoreCase)?"shared-memory-local":"configured-provider"};
    }
    public async Task<object> Counts()
    {
        await using var connection=Connection();await connection.OpenAsync();var result=new Dictionary<string,long>();
        foreach(var entity in Schema.Entities)
        {await using var cmd=Command(connection,"SELECT COUNT_BIG(*) FROM "+Table(entity));result[entity.Name]=Convert.ToInt64(await cmd.ExecuteScalarAsync());}
        return result;
    }
    public async Task<object> List(string entity,int skip,int take)
    {
        var e=Schema.Get(entity);await using var connection=Connection();await connection.OpenAsync();
        await using var count=Command(connection,"SELECT COUNT_BIG(*) FROM "+Table(e));var total=Convert.ToInt64(await count.ExecuteScalarAsync());
        await using var cmd=Command(connection,"SELECT "+Columns(e)+" FROM "+Table(e)+" ORDER BY ["+e.IdField+"] OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY");
        cmd.Parameters.Add("@skip",SqlDbType.Int).Value=skip;cmd.Parameters.Add("@take",SqlDbType.Int).Value=take;
        var items=new List<JsonObject>();await using var reader=await cmd.ExecuteReaderAsync();while(await reader.ReadAsync())items.Add(Row(reader,e));
        return new{total,items,versions=new Dictionary<string,string>(),readOnly=true,source="sqlserver"};
    }
    public async Task<Dictionary<string,List<JsonObject>>> Snapshot()
    {
        await using var connection=Connection();await connection.OpenAsync();
        await using var transaction=(SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        var result=new Dictionary<string,List<JsonObject>>();
        foreach(var e in Schema.Entities)
        {
            await using var cmd=Command(connection,"SELECT TOP (50001) "+Columns(e)+" FROM "+Table(e)+" ORDER BY ["+e.IdField+"]",transaction);
            var rows=new List<JsonObject>();await using(var reader=await cmd.ExecuteReaderAsync()){while(await reader.ReadAsync())rows.Add(Row(reader,e));}
            if(rows.Count>50000)throw new ApiError(413,"Consulta agregada excede 50.000 registros por cadastro. Use a listagem paginada.");
            result[e.Name]=rows;
        }
        await transaction.CommitAsync();return result;
    }
}
