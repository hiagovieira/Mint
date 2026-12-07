using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

sealed record AdminAccount(string Id,string Name,string Email,string PasswordHash,bool Bootstrap=false);
sealed record Customer(string Id,string Name,string Document,string Contact,string Email,string Notes,DateTimeOffset CreatedAt);
sealed record Device(string Id,string CustomerId,string Serial,string Model,string Unit,string Notes,DateTimeOffset CreatedAt);
sealed record License(string Id,string CustomerId,string InstallationId,string[] Serials,DateOnly ExpiresOn,int OfflineDays,int Revision,string Status,DateTimeOffset IssuedAt,string Payload,string Signature);
sealed record Audit(string Id,DateTimeOffset At,string Actor,string Action,string Subject,string Detail);
sealed class RegistryData
{
 public AdminAccount? Admin{get;set;}
 public MailConfiguration? Mail{get;set;}
 public List<PanelUser> Users{get;set;}=[];
 public List<Customer> Customers{get;set;}=[];
 public List<Device> Devices{get;set;}=[];
 public List<License> Licenses{get;set;}=[];
 public List<Audit> History{get;set;}=[];
}
sealed record CustomerInput(string Name,string? Document=null,string? Contact=null,string? Email=null,string? Notes=null);
sealed record DeviceInput(string CustomerId,string Serial,string? Model=null,string? Unit=null,string? Notes=null);
sealed record LicenseInput(string CustomerId,string InstallationId,string[] Serials,string ExpiresOn,int OfflineDays);
sealed record RenewalInput(string ExpiresOn,int OfflineDays,int Revision);
sealed record TransferInput(string CustomerId,string ExpectedCustomerId,string? Unit,bool Confirmed);
sealed class PanelError(int status,string message):Exception(message){public int Status=>status;}

sealed partial class Registry:IDisposable
{
 public static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){WriteIndented=true};
 readonly string file;
 readonly FileStream instanceLock;
 readonly SemaphoreSlim gate=new(1,1);
 readonly RSA signing=RSA.Create();
 RegistryData data;
 public string PublicKey=>signing.ExportSubjectPublicKeyInfoPem();
 public string KeyId{get;}
 public Registry(string folder,IDataProtectionProvider protection)
 {
  Directory.CreateDirectory(folder);instanceLock=new FileStream(Path.Combine(folder,"registry.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  file=Path.Combine(folder,"registry.json");data=File.Exists(file)?JsonSerializer.Deserialize<RegistryData>(File.ReadAllText(file),Json)??throw new InvalidDataException("Registro VIJA inválido."):new();
  var keyFile=Path.Combine(folder,"issuer-key.protected");var protector=protection.CreateProtector("VIJA.LicenseIssuer.RSA.v1");
  if(File.Exists(keyFile))signing.ImportPkcs8PrivateKey(protector.Unprotect(File.ReadAllBytes(keyFile)),out _);
  else{if(data.Licenses.Count>0)throw new InvalidDataException("Chave de emissão ausente. Restaure o backup; não será criada uma chave substituta.");signing.KeySize=3072;var temp=keyFile+".tmp";File.WriteAllBytes(temp,protector.Protect(signing.ExportPkcs8PrivateKey()));File.Move(temp,keyFile,false);}
  KeyId=Convert.ToHexString(SHA256.HashData(signing.ExportSubjectPublicKeyInfo()))[..16];
  InitializeIdentity(folder,protection);
 }
 public async Task<T> Read<T>(Func<RegistryData,T> read){await gate.WaitAsync();try{return read(JsonSerializer.Deserialize<RegistryData>(JsonSerializer.Serialize(data,Json),Json)!);}finally{gate.Release();}}
 async Task<T> Change<T>(string actor,string action,string subject,Func<RegistryData,T> change)
 {
  await gate.WaitAsync();try{
   var next=JsonSerializer.Deserialize<RegistryData>(JsonSerializer.Serialize(data,Json),Json)!;var result=change(next);
   var detail=result switch{License l=>$"Revisão {l.Revision}; validade {l.ExpiresOn:yyyy-MM-dd}; {l.Serials.Length} módulo(s); instalação {l.InstallationId}.",Device m=>$"Série {m.Serial}; cliente {m.CustomerId}; unidade {m.Unit}.",Customer c=>$"Cliente {c.Name}; documento {c.Document}.",ApprovalDecisionResult a=>$"Solicitante {a.Email}; aprovador {a.ApproverEmail}; situação {a.Status}.",_=>"Alteração realizada no Painel VIJA."};
   next.History.Add(new(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,actor,action,subject,detail));
   var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{var bytes=JsonSerializer.SerializeToUtf8Bytes(next,Json);await using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough)){await stream.WriteAsync(bytes);stream.Flush(true);}File.Move(temp,file,true);data=next;}finally{if(File.Exists(temp))File.Delete(temp);}
   return result;
  }finally{gate.Release();}
 }
 public static string Text(string? value,string label,int max=200,bool required=false)
 {
  var text=(value??"").Trim();if((required&&text.Length==0)||text.Length>max||text.Any(char.IsControl))throw new PanelError(400,"Informe "+label+" com até "+max+" caracteres.");return text;
 }
 static string Email(string? value){var text=Text(value,"e-mail",254);if(text!=""&&!System.Net.Mail.MailAddress.TryCreate(text,out _))throw new PanelError(400,"E-mail inválido.");return text;}
 static DateOnly Expiry(string value){if(!DateOnly.TryParseExact(value,"yyyy-MM-dd",out var date)||date<DateOnly.FromDateTime(DateTime.UtcNow)||date>DateOnly.FromDateTime(DateTime.UtcNow).AddYears(10))throw new PanelError(400,"Validade deve ser de hoje até dez anos no futuro.");return date;}
 static int Offline(int days)=>days is >=1 and <=90?days:throw new PanelError(400,"Prazo offline deve ser de 1 a 90 dias.");
 public Task<object> Setup(string name,string email,string password)
 {
  var n=Text(name,"nome",120,true);var e=Email(email);if(e.Length==0)throw new PanelError(400,"Informe o e-mail do administrador.");if(password.Length<12||password.Length>256)throw new PanelError(400,"Use uma senha de 12 a 256 caracteres.");
  return Change<object>(e,"Administrador inicial configurado","VIJA",d=>{if(d.Admin?.Bootstrap!=true)throw new PanelError(409,"O administrador já foi configurado.");var account=new AdminAccount(Guid.NewGuid().ToString("N"),n,e,"");var hash=new PasswordHasher<AdminAccount>().HashPassword(account,password);d.Admin=account with{PasswordHash=hash};return new{created=true};});
 }
 public Task<Customer> AddCustomer(CustomerInput input,string actor)=>Change(actor,"Cliente cadastrado",Text(input.Name,"nome do cliente",160,true),d=>{
  var c=new Customer(Guid.NewGuid().ToString("N"),Text(input.Name,"nome do cliente",160,true),Text(input.Document,"CNPJ/documento",40),Text(input.Contact,"contato",120),Email(input.Email),Text(input.Notes,"observações",1500),DateTimeOffset.UtcNow);
  if(d.Customers.Any(x=>x.Name.Equals(c.Name,StringComparison.OrdinalIgnoreCase)||c.Document!=""&&x.Document==c.Document))throw new PanelError(409,"Cliente ou documento já cadastrado.");d.Customers.Add(c);return c;
 });
 public Task<Device> AddDevice(DeviceInput input,string actor)=>Change(actor,"Módulo cadastrado",Text(input.Serial,"número de série",80,true),d=>{
  if(!d.Customers.Any(c=>c.Id==input.CustomerId))throw new PanelError(400,"Selecione um cliente válido.");var serial=Text(input.Serial,"número de série",80,true).ToUpperInvariant();
  if(d.Devices.Any(m=>m.Serial.Equals(serial,StringComparison.OrdinalIgnoreCase)))throw new PanelError(409,"Número de série já cadastrado em outro módulo.");
  var m=new Device(Guid.NewGuid().ToString("N"),input.CustomerId,serial,Text(input.Model,"modelo",100),Text(input.Unit,"unidade",120),Text(input.Notes,"observações",1500),DateTimeOffset.UtcNow);d.Devices.Add(m);return m;
 });
 public Task<Customer> EditCustomer(string id,CustomerInput input,string actor)=>Change(actor,"Cliente atualizado",id,d=>{
  var old=d.Customers.SingleOrDefault(c=>c.Id==id)??throw new PanelError(404,"Cliente não encontrado.");var name=Text(input.Name,"nome do cliente",160,true);var document=Text(input.Document,"CNPJ/documento",40);
  if(d.Customers.Any(c=>c.Id!=id&&(c.Name.Equals(name,StringComparison.OrdinalIgnoreCase)||document!=""&&c.Document==document)))throw new PanelError(409,"Outro cliente já usa este nome ou documento.");
  var updated=old with{Name=name,Document=document,Contact=Text(input.Contact,"contato",120),Email=Email(input.Email),Notes=Text(input.Notes,"observações",1500)};d.Customers[d.Customers.IndexOf(old)]=updated;return updated;
 });
 public Task<Device> EditDevice(string id,DeviceInput input,string actor)=>Change(actor,"Módulo atualizado",id,d=>{
  var old=d.Devices.SingleOrDefault(m=>m.Id==id)??throw new PanelError(404,"Módulo não encontrado.");
  if(old.Serial!=input.Serial.Trim().ToUpperInvariant()||old.CustomerId!=input.CustomerId)throw new PanelError(409,"Série e cliente não podem ser alterados por edição. Utilize a transferência para mudar o cliente.");
  var updated=old with{Model=Text(input.Model,"modelo",100),Unit=Text(input.Unit,"unidade",120),Notes=Text(input.Notes,"observações",1500)};d.Devices[d.Devices.IndexOf(old)]=updated;return updated;
 });
 public Task<Device> Transfer(string id,TransferInput input,string actor)=>Change(actor,"Módulo transferido",id,d=>{
  var old=d.Devices.SingleOrDefault(m=>m.Id==id)??throw new PanelError(404,"Módulo não encontrado.");if(!input.Confirmed)throw new PanelError(400,"Confirme a transferência do módulo.");
  if(old.CustomerId!=input.ExpectedCustomerId)throw new PanelError(409,"O vínculo do módulo mudou. Atualize a página.");
  if(input.CustomerId==old.CustomerId||!d.Customers.Any(c=>c.Id==input.CustomerId))throw new PanelError(400,"Selecione outro cliente válido.");
  if(d.Licenses.Any(l=>l.Status=="active"&&l.ExpiresOn>=DateOnly.FromDateTime(DateTime.UtcNow)&&l.Serials.Contains(old.Serial)))throw new PanelError(409,"O módulo possui licença vigente. Revogue a autorização anterior ou aguarde o vencimento antes de transferir.");
  var updated=old with{CustomerId=input.CustomerId,Unit=Text(input.Unit,"unidade",120)};d.Devices[d.Devices.IndexOf(old)]=updated;return updated;
 });
 License Issue(string id,string customer,string installation,string[] serials,DateOnly expires,int offline,int revision)
 {
  var issued=DateTimeOffset.UtcNow;
  var payload=Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(new{schema="vija.sli.license.v1",issuer="VIJA",keyId=KeyId,licenseId=id,customerId=customer,installationId=installation,serials,issuedAt=issued,notBefore=issued,expiresAt=new DateTimeOffset(expires.AddDays(1).ToDateTime(TimeOnly.MinValue),TimeSpan.Zero),offlineDays=offline,revision,features=new[]{"sli.module.operations"}},Json));
  var signature=Convert.ToBase64String(signing.SignData(Encoding.UTF8.GetBytes(payload),HashAlgorithmName.SHA256,RSASignaturePadding.Pss));
  return new(id,customer,installation,serials,expires,offline,revision,"active",issued,payload,signature);
 }
 public Task<License> AddLicense(LicenseInput input,string actor)=>Change(actor,"Licença emitida",input.CustomerId,d=>{
  if(!d.Customers.Any(c=>c.Id==input.CustomerId))throw new PanelError(400,"Cliente inválido.");
  var installation=Text(input.InstallationId,"identificador da instalação",128,true);if(installation.Length<8)throw new PanelError(400,"O identificador da instalação precisa de pelo menos 8 caracteres.");
  var serials=(input.Serials??[]).Select(x=>Text(x,"número de série",80,true).ToUpperInvariant()).Distinct().OrderBy(x=>x,StringComparer.Ordinal).ToArray();if(serials.Length==0||serials.Length>1000)throw new PanelError(400,"Selecione de 1 a 1.000 módulos.");
  if(serials.Any(s=>!d.Devices.Any(m=>m.Serial==s&&m.CustomerId==input.CustomerId)))throw new PanelError(400,"Todos os módulos devem pertencer ao cliente selecionado.");
  if(d.Licenses.Any(l=>l.Status=="active"&&l.ExpiresOn>=DateOnly.FromDateTime(DateTime.UtcNow)&&l.Serials.Intersect(serials).Any()))throw new PanelError(409,"Um dos módulos já possui licença vigente. Renove a licença existente.");
  var license=Issue(Guid.NewGuid().ToString("N"),input.CustomerId,installation,serials,Expiry(input.ExpiresOn),Offline(input.OfflineDays),1);d.Licenses.Add(license);return license;
 });
 public Task<License> Renew(string id,RenewalInput input,string actor)=>Change(actor,"Licença renovada",id,d=>{
  var old=d.Licenses.SingleOrDefault(x=>x.Id==id)??throw new PanelError(404,"Licença não encontrada.");if(old.Status!="active")throw new PanelError(409,"Licença revogada não pode ser renovada.");if(old.Revision!=input.Revision)throw new PanelError(409,"A licença mudou. Atualize a página.");
  if(old.Serials.Any(s=>!d.Devices.Any(m=>m.Serial==s&&m.CustomerId==old.CustomerId)))throw new PanelError(409,"Um módulo foi transferido para outro cliente. Esta licença não pode ser renovada.");
  var expires=Expiry(input.ExpiresOn);if(expires<=old.ExpiresOn)throw new PanelError(400,"A renovação deve ampliar a validade.");
  if(d.Licenses.Any(l=>l.Id!=id&&l.Status=="active"&&l.ExpiresOn>=DateOnly.FromDateTime(DateTime.UtcNow)&&l.Serials.Intersect(old.Serials).Any()))throw new PanelError(409,"Há outra licença vigente para um destes módulos.");
  var license=Issue(id,old.CustomerId,old.InstallationId,old.Serials,expires,Offline(input.OfflineDays),old.Revision+1);d.Licenses[d.Licenses.IndexOf(old)]=license;return license;
 });
 public Task<License> Revalidate(string id,int revision,string actor)=>Change(actor,"Licença revalidada",id,d=>{
  var old=d.Licenses.SingleOrDefault(x=>x.Id==id)??throw new PanelError(404,"Licença não encontrada.");
  if(old.Status!="active"||old.Revision!=revision)throw new PanelError(409,"A licença mudou ou foi revogada. Atualize a página.");
  if(old.ExpiresOn<DateOnly.FromDateTime(DateTime.UtcNow))throw new PanelError(409,"Renove a validade comercial antes de revalidar.");
  if(old.Serials.Any(s=>!d.Devices.Any(m=>m.Serial==s&&m.CustomerId==old.CustomerId)))throw new PanelError(409,"Um módulo não pertence mais ao cliente.");
  if(d.Licenses.Any(l=>l.Id!=id&&l.Status=="active"&&l.ExpiresOn>=DateOnly.FromDateTime(DateTime.UtcNow)&&l.Serials.Intersect(old.Serials).Any()))throw new PanelError(409,"Há outra licença vigente para estes módulos.");
  var license=Issue(id,old.CustomerId,old.InstallationId,old.Serials,old.ExpiresOn,old.OfflineDays,old.Revision+1);d.Licenses[d.Licenses.IndexOf(old)]=license;return license;
 });
 public Task<object> Revoke(string id,int revision,string actor)=>Change<object>(actor,"Licença revogada",id,d=>{var old=d.Licenses.SingleOrDefault(x=>x.Id==id)??throw new PanelError(404,"Licença não encontrada.");if(old.Revision!=revision||old.Status!="active")throw new PanelError(409,"A licença mudou. Atualize a página.");d.Licenses[d.Licenses.IndexOf(old)]=old with{Status="revoked",Revision=old.Revision+1};return new{revoked=true};});
 public async Task<object> Envelope(string id)=>await Read(d=>{var l=d.Licenses.SingleOrDefault(x=>x.Id==id)??throw new PanelError(404,"Licença não encontrada.");if(l.Status!="active")throw new PanelError(409,"Licença revogada não pode ser exportada.");return new{algorithm="RSA-PSS-SHA256",keyId=KeyId,payload=l.Payload,signature=l.Signature};});
 public void Dispose(){instanceLock.Dispose();signing.Dispose();gate.Dispose();}
}
