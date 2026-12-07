using System.Security.Cryptography;
using System.Text.Json;

// Provisioned only by an elevated installer. Never accepted from an HTTP request.
sealed record InstallationConfiguration(string RuntimeRoot,string ConnectionString,string Url,bool TreeWrites,string? TrustedKeyFile)
{
    public static InstallationConfiguration? Load(){
        var file=Environment.GetEnvironmentVariable("MINT_INSTALL_CONFIG");
        if(string.IsNullOrWhiteSpace(file))return null;
        if(!OperatingSystem.IsWindows())throw new InvalidOperationException("Instalação protegida requer Windows.");
        var bytes=ProtectedData.Unprotect(File.ReadAllBytes(file),null,DataProtectionScope.LocalMachine);
        var config=JsonSerializer.Deserialize<InstallationConfiguration>(bytes)??throw new InvalidDataException("Configuração de instalação inválida.");
        if(!Path.IsPathFullyQualified(config.RuntimeRoot)||config.RuntimeRoot.StartsWith("\\\\")||!Uri.TryCreate(config.Url,UriKind.Absolute,out var url)||!url.IsLoopback||url.Scheme!="http")throw new InvalidDataException("Configuração de instalação inválida.");
        Environment.SetEnvironmentVariable("MINT_SQL_CONNECTION_STRING",config.ConnectionString);
        Environment.SetEnvironmentVariable("MINT_SQL_USE_LEGACY_CONFIG","false");
        Environment.SetEnvironmentVariable("MINT_SQL_TREE_WRITES",config.TreeWrites?"true":"false");
        Environment.SetEnvironmentVariable("MINT_WEB_DATA_DIR",Path.Combine(config.RuntimeRoot,"App_Data"));
        Environment.SetEnvironmentVariable("MINT_WEB_URL",config.Url);
        Environment.SetEnvironmentVariable("MINT_VIJA_PUBLIC_KEY_FILE",config.TrustedKeyFile??Path.Combine(config.RuntimeRoot,"App_Data","vija-public-key.pem"));
        return config;
    }
}
