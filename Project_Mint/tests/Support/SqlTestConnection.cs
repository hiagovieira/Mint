using System.Security.Cryptography;
using System.Text;

static class SqlTestConnection
{
    public static string Read(string root){
        var supplied=Environment.GetEnvironmentVariable("MINT_SQL_CONNECTION_STRING");
        if(!string.IsNullOrWhiteSpace(supplied))return supplied;
        var file=Path.Combine(root,"web","App_Data","database-connection.protected");
        if(!OperatingSystem.IsWindows()||!File.Exists(file))throw new InvalidOperationException("Configure a conexão protegida do SLI ou MINT_SQL_CONNECTION_STRING para os testes SQL opcionais.");
        return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(file),null,DataProtectionScope.CurrentUser));
    }
}
