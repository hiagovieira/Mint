using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.DataProtection;

// Only a server-provisioned public key is trusted. A license never installs its own issuer.
sealed class ModuleLicensing:IDisposable
{
    internal sealed record Envelope(string Algorithm,string KeyId,string Payload,string Signature);
    internal sealed record Grant(string Schema,string Issuer,string KeyId,string LicenseId,string CustomerId,string InstallationId,string[] Serials,DateTimeOffset IssuedAt,DateTimeOffset NotBefore,DateTimeOffset ExpiresAt,int OfflineDays,int Revision,string[] Features);
    sealed class Saved { public string? CustomerId{get;set;} public DateTimeOffset LastUtc{get;set;} public Dictionary<string,Envelope> Licenses{get;set;}=[]; }
    static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web);
    readonly object gate=new(); readonly string file,keyFile,installation; readonly IDataProtector protector; readonly Func<DateTimeOffset> clock; readonly FileStream instanceLock;
    Saved saved=new(); string? fault;
    public ModuleLicensing(string directory,string installation,string keyFile,Func<DateTimeOffset>? clock=null)
    {
        Directory.CreateDirectory(directory);this.installation=installation;this.keyFile=keyFile;this.clock=clock??(()=>DateTimeOffset.UtcNow);
        instanceLock=new FileStream(Path.Combine(directory,"licensing.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        file=Path.Combine(directory,"licenses.protected");
        protector=DataProtectionProvider.Create(new DirectoryInfo(Path.Combine(directory,"ProtectionKeys")),b=>{b.SetApplicationName("VIJA.SLI.Licensing");if(OperatingSystem.IsWindows())b.ProtectKeysWithDpapi();}).CreateProtector("signed-license-state.v1");
        if(File.Exists(file))try{saved=JsonSerializer.Deserialize<Saved>(protector.Unprotect(File.ReadAllBytes(file)),Json)??throw new JsonException();}catch{fault="Estado das licenças inválido. Restaure o backup da instalação.";}
    }
    void Save(Saved value){var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";try{var bytes=protector.Protect(JsonSerializer.SerializeToUtf8Bytes(value,Json));using(var s=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){s.Write(bytes);s.Flush(true);}File.Move(temp,file,true);saved=value;}finally{if(File.Exists(temp))File.Delete(temp);}}
    RSA Key(){if(!File.Exists(keyFile))throw new ApiError(503,"Chave pública VIJA não configurada no servidor SLI.");try{var rsa=RSA.Create();rsa.ImportFromPem(File.ReadAllText(keyFile));if(rsa.KeySize<3072){rsa.Dispose();throw new CryptographicException();}return rsa;}catch(CryptographicException){throw new ApiError(503,"Chave pública VIJA inválida.");}}
    static string Fingerprint(RSA key)=>Convert.ToHexString(SHA256.HashData(key.ExportSubjectPublicKeyInfo()));
    Grant Verify(Envelope e)
    {
        try{
            using var rsa=Key();var keyId=Fingerprint(rsa)[..16];
            if(e.Algorithm!="RSA-PSS-SHA256"||e.KeyId!=keyId||e.Payload.Length>200000||!rsa.VerifyData(Encoding.UTF8.GetBytes(e.Payload),Convert.FromBase64String(e.Signature),HashAlgorithmName.SHA256,RSASignaturePadding.Pss))throw new CryptographicException();
            var g=JsonSerializer.Deserialize<Grant>(Convert.FromBase64String(e.Payload),Json)??throw new JsonException();
            if(g.Schema!="vija.sli.license.v1"||g.Issuer!="VIJA"||g.KeyId!=keyId||g.InstallationId!=installation||string.IsNullOrWhiteSpace(g.LicenseId)||string.IsNullOrWhiteSpace(g.CustomerId)||g.Revision<1||g.OfflineDays is <1 or >90||g.Serials is not {Length:>0 and <=1000}||g.Serials.Any(string.IsNullOrWhiteSpace)||g.Serials.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=g.Serials.Length||g.Features?.Contains("sli.module.operations")!=true||g.NotBefore<g.IssuedAt||g.ExpiresAt<=g.NotBefore)throw new CryptographicException();
            return g;
        }catch(Exception ex)when(ex is CryptographicException or JsonException or FormatException or ArgumentException or NullReferenceException){throw new ApiError(400,"Licença inválida, assinatura não confiável ou arquivo destinado a outra instalação.");}
    }
    DateTimeOffset Now(){if(fault!=null)throw new ApiError(503,fault);var now=clock();if(now<saved.LastUtc&&saved.LastUtc-now>TimeSpan.FromMinutes(5))throw new ApiError(403,"Relógio do servidor retrocedeu. Corrija a data para validar as licenças.");if(now>saved.LastUtc){saved.LastUtc=now;Save(saved);}return saved.LastUtc;}
    static DateTimeOffset Until(Grant g)=>g.ExpiresAt-g.IssuedAt<=TimeSpan.FromDays(g.OfflineDays)?g.ExpiresAt:g.IssuedAt.AddDays(g.OfflineDays);
    static bool Active(Grant g,DateTimeOffset now)=>now>=g.NotBefore&&now<Until(g);
    internal sealed record SystemAccess(bool Active,string? Error,DateTimeOffset? ValidUntil);
    public SystemAccess Access(){lock(gate){
        try{
            var now=Now();
            var grants=saved.Licenses.Values.Select(Verify).Where(g=>Active(g,now)).ToArray();
            return grants.Length>0
                ?new(true,null,grants.Max(Until))
                :new(false,"Sistema bloqueado: licença VIJA ausente, vencida ou fora da janela offline. Solicite a regularização ao administrador.",null);
        }catch(Exception e)when(e is ApiError or IOException or UnauthorizedAccessException or CryptographicException){
            return new(false,"Sistema bloqueado: não foi possível validar a licença VIJA. Solicite a regularização ao administrador.",null);
        }
    }}
    public static bool RecoveryRequest(string path,string method)=>
        (HttpMethods.IsGet(method)&&path is "/api/session" or "/api/licensing")||
        (HttpMethods.IsPost(method)&&path is "/api/session/login" or "/api/session/logout" or "/api/session/activity" or "/api/licensing/import");
    public object Status(){lock(gate){
        try{var now=Now();using var key=Key();var rows=saved.Licenses.Values.Select(e=>{var g=Verify(e);return new{g.LicenseId,g.CustomerId,g.Serials,g.Revision,g.ExpiresAt,offlineUntil=Until(g),active=Active(g,now)};}).ToArray();saved.LastUtc=now;Save(saved);return new{installationId=installation,issuerFingerprint=Fingerprint(key),customerId=saved.CustomerId,licenses=rows,error=(string?)null};}
        catch(ApiError e){return new{installationId=installation,issuerFingerprint=(string?)null,customerId=saved.CustomerId,licenses=Array.Empty<object>(),error=e.Message};}
    }}
    public object Import(string json){lock(gate){
        if(json.Length>300000)throw new ApiError(413,"Arquivo de licença muito grande.");
        Envelope e;try{e=JsonSerializer.Deserialize<Envelope>(json,Json)??throw new JsonException();}catch(JsonException){throw new ApiError(400,"Arquivo de licença JSON inválido.");}
        var now=Now();var g=Verify(e);if(!Active(g,now))throw new ApiError(403,"Licença fora da validade ou da janela offline. Revalide no Painel VIJA.");
        if(saved.CustomerId!=null&&saved.CustomerId!=g.CustomerId)throw new ApiError(409,"A instalação já pertence a outro cliente.");
        if(saved.Licenses.TryGetValue(g.LicenseId,out var old)){var previous=Verify(old);if(g.Revision<previous.Revision||(g.Revision==previous.Revision&&e!=old))throw new ApiError(409,"Revisão anterior ou conflitante da licença.");}
        var next=new Saved{CustomerId=g.CustomerId,LastUtc=now,Licenses=new(saved.Licenses)};next.Licenses[g.LicenseId]=e;Save(next);
        return new{imported=true,g.LicenseId,g.Serials,g.Revision,offlineUntil=Until(g)};
    }}
    public void Demand(string serial){lock(gate){var now=Now();var grants=saved.Licenses.Values.Select(Verify).ToArray();if(!grants.Any(g=>Active(g,now)&&g.Serials.Contains(serial.Trim(),StringComparer.OrdinalIgnoreCase)))throw new ApiError(403,"Esse módulo não tem licença válida. Série: "+(string.IsNullOrWhiteSpace(serial)?"não informada":serial.Trim())+". Solicite a licença ou revalidação ao administrador.");saved.LastUtc=now;Save(saved);}}
    public void DemandRegistration(JsonObject values)=>Demand(values["NumSerie"]?.ToString()??"");
    public void Dispose()=>instanceLock.Dispose();
}
