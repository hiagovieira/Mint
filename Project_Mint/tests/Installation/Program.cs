using System.Security.Cryptography;
using System.Text.Json;
if(!OperatingSystem.IsWindows()){Console.WriteLine("Windows/DPAPI required");return;}
var keys=new[]{"MINT_INSTALL_CONFIG","MINT_SQL_CONNECTION_STRING","MINT_SQL_USE_LEGACY_CONFIG","MINT_SQL_TREE_WRITES","MINT_WEB_DATA_DIR","MINT_WEB_URL","MINT_VIJA_PUBLIC_KEY_FILE"};
var original=keys.ToDictionary(k=>k,Environment.GetEnvironmentVariable);
var root=Path.Combine(Path.GetTempPath(),"sli-install-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
int checks=0;void Check(bool yes,string label){if(!yes)throw new Exception(label);checks++;Console.WriteLine("OK "+label);}
try{
    Environment.SetEnvironmentVariable("MINT_INSTALL_CONFIG",null);Check(InstallationConfiguration.Load()==null,"Normal development startup stays unchanged");
    var file=Path.Combine(root,"service.protected");Environment.SetEnvironmentVariable("MINT_INSTALL_CONFIG",file);
    var config=new InstallationConfiguration(Path.Combine(root,"runtime"),"Server=lpc:test\\SLI;Database=SLI;Integrated Security=true;Encrypt=false","http://127.0.0.1:5080",true,null);
    void Save(InstallationConfiguration value)=>File.WriteAllBytes(file,ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(value),null,DataProtectionScope.LocalMachine));
    Save(config);Check(InstallationConfiguration.Load()==config,"Installer/service protected configuration round trip");
    Check(Environment.GetEnvironmentVariable("MINT_SQL_CONNECTION_STRING")==config.ConnectionString,"Connection passed in process memory only");
    Check(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")==Path.Combine(config.RuntimeRoot,"App_Data"),"State kept separate from program binaries");
    Check(!System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(file)).Contains(config.ConnectionString),"No plaintext connection on disk");
    Save(config with{Url="http://0.0.0.0:5080"});try{InstallationConfiguration.Load();throw new Exception("Public binding accepted");}catch(InvalidDataException){Check(true,"Installer never silently exposes application to network");}
    Save(config with{RuntimeRoot="relative"});try{InstallationConfiguration.Load();throw new Exception("Relative root accepted");}catch(InvalidDataException){Check(true,"Relative state directory denied");}
    File.WriteAllBytes(file,[1,2,3]);try{InstallationConfiguration.Load();throw new Exception("Tampering accepted");}catch(CryptographicException){Check(true,"Corrupted deployment configuration denied");}
    Console.WriteLine($"PASS {checks} installation configuration checks; no SQL, service or hardware changes. {root}");
}finally{foreach(var k in keys)Environment.SetEnvironmentVariable(k,original[k]);}
