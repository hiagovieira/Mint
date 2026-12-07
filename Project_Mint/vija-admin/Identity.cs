using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using MailKit.Net.Smtp;
using MailKit;
using MailKit.Security;
using MimeKit;

sealed record PanelUser(string Id,string Name,string Email,string PasswordHash,string Status,string Delivery,string ApprovalHash,string ApproverEmail,DateTimeOffset RequestedAt,DateTimeOffset ApprovalExpiresAt,DateTimeOffset? DecidedAt=null);
sealed record MailConfiguration(string ApproverEmail,string SenderEmail,string ProtectedPassword);
sealed record MailSettingsInput(string ApproverEmail,string SenderEmail,string AppPassword);
sealed record RegisterInput(string Name,string Email,string Password);
sealed record ApprovalInput(string Token,string Decision,bool Confirmed);
sealed record TokenInput(string Token);
sealed record ApprovalDecisionResult(string Status,string Message,string Email,string ApproverEmail);
interface IApprovalMailSender{Task Send(MailConfiguration settings,string password,string subject,string text);}
sealed class GmailApprovalSender:IApprovalMailSender
{
 public async Task Send(MailConfiguration settings,string password,string subject,string text)
 {
  var message=new MimeMessage();message.From.Add(new MailboxAddress("VIJA · Aprovação de acesso",settings.SenderEmail));message.To.Add(MailboxAddress.Parse(settings.ApproverEmail));message.Subject=subject;message.Body=new TextPart("plain"){Text=text};
  using var smtp=new SmtpClient(){Timeout=15000};using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(30));
  await smtp.ConnectAsync("smtp.gmail.com",587,SecureSocketOptions.StartTls,timeout.Token);await smtp.AuthenticateAsync(settings.SenderEmail,password,timeout.Token);await smtp.SendAsync(message,timeout.Token);await smtp.DisconnectAsync(true,timeout.Token);
 }
}
sealed partial class Registry
{
 public const string DefaultApprover="hiago.vieira@vija.com.br";
 IDataProtector identityProtection=null!;
 void InitializeIdentity(string folder,IDataProtectionProvider provider)
 {
  identityProtection=provider.CreateProtector("VIJA.Identity.Secrets.v1");
  var bootstrapFile=Path.Combine(folder,"bootstrap-access.protected");
  if(data.Admin==null){
   var password=Environment.GetEnvironmentVariable("VIJA_BOOTSTRAP_PASSWORD");if(string.IsNullOrEmpty(password))password=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));if(password.Length<16||password.Length>256)throw new InvalidOperationException("A senha temporária inicial deve ter de 16 a 256 caracteres.");
   var account=new AdminAccount(Guid.NewGuid().ToString("N"),"Administrador inicial","admin","",true);data.Admin=account with{PasswordHash=new PasswordHasher<AdminAccount>().HashPassword(account,password)};
   File.WriteAllBytes(bootstrapFile,identityProtection.Protect(Encoding.UTF8.GetBytes(password)));
   var temp=file+".bootstrap.tmp";File.WriteAllText(temp,JsonSerializer.Serialize(data,Json));File.Move(temp,file,true);
  }
  if(data.Admin.Bootstrap){
   Console.WriteLine("VIJA · LOGIN INICIAL: admin (somente configuração inicial)");
   if(!Console.IsOutputRedirected&&File.Exists(bootstrapFile))Console.WriteLine("SENHA TEMPORÁRIA: "+Encoding.UTF8.GetString(identityProtection.Unprotect(File.ReadAllBytes(bootstrapFile))));
   else Console.WriteLine("Para visualizar a senha temporária, abra o iniciador em um terminal local. Ela não é gravada em logs de saída redirecionada.");
  }
 }
 public Task<bool> IdentityValid(string id)=>Read(d=>d.Admin?.Id==id||d.Users.Any(u=>u.Id==id&&u.Status=="approved"));
 public Task<bool> IsOwner(string id)=>Read(d=>d.Admin?.Id==id&&d.Admin.Bootstrap==false);
 public Task<AdminAccount?> LoginAccount(string email)=>Read(d=>{
  var value=email.Trim();if(d.Admin!=null&&d.Admin.Email.Equals(value,StringComparison.OrdinalIgnoreCase))return d.Admin;
  var user=d.Users.SingleOrDefault(u=>u.Email.Equals(value,StringComparison.OrdinalIgnoreCase)&&u.Status=="approved");return user==null?null:new AdminAccount(user.Id,user.Name,user.Email,user.PasswordHash);
 });
 static string ValidEmail(string value){var email=Email(value).ToLowerInvariant();if(email.Length==0||!System.Net.Mail.MailAddress.TryCreate(email,out var parsed)||!parsed.Address.Equals(email,StringComparison.OrdinalIgnoreCase))throw new PanelError(400,"Informe somente o endereço de e-mail, sem nome de exibição.");return email;}
 static void PasswordLength(string value){if(value.Length<12||value.Length>256)throw new PanelError(400,"Use uma senha de 12 a 256 caracteres.");}
 static string TokenHash(string token)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
 public Task<object> MailSettings()=>Read<object>(d=>new{approverEmail=d.Mail?.ApproverEmail??DefaultApprover,senderEmail=d.Mail?.SenderEmail??DefaultApprover,hasPassword=d.Mail!=null,configured=d.Mail!=null});
 public Task<object> SaveMailSettings(MailSettingsInput input,string actor)
 {
  var approver=ValidEmail(input.ApproverEmail);var sender=ValidEmail(input.SenderEmail);var password=input.AppPassword.Replace(" ","");if(password.Length>256)throw new PanelError(400,"Senha de app muito longa.");
  return Change<object>(actor,"E-mail de aprovação configurado",approver,d=>{
   string secret;if(password.Length==0){if(d.Mail==null||d.Mail.SenderEmail!=sender)throw new PanelError(400,"Informe a senha de app da conta Google de envio.");secret=d.Mail.ProtectedPassword;}else{if(password.Length<12)throw new PanelError(400,"Informe a senha de app do Google, não a senha de acesso ao painel.");secret=Convert.ToBase64String(identityProtection.Protect(Encoding.UTF8.GetBytes(password)));}
   d.Mail=new(approver,sender,secret);return new{saved=true,message="Configuração salva. Use Enviar e-mail de teste para verificar a entrega."};
  });
 }
 string MailPassword(MailConfiguration settings)=>Encoding.UTF8.GetString(identityProtection.Unprotect(Convert.FromBase64String(settings.ProtectedPassword)));
 public async Task<object> SendMailTest(IApprovalMailSender sender)
 {
  var settings=await Read(d=>d.Mail)??throw new PanelError(409,"Configure a conta de envio primeiro.");
  try{await sender.Send(settings,MailPassword(settings),"VIJA · Teste do e-mail aprovador","Este é um teste solicitado no Painel VIJA. Novos usuários ficarão pendentes até uma decisão pelo e-mail aprovador. Nenhum usuário foi aprovado por este teste.");}
  catch(Exception e)when(e is not PanelError){throw new PanelError(503,"O Gmail não confirmou o envio. Confira a conta, a senha de app, a política do Workspace e a conexão. Nenhum usuário foi aprovado.");}
  return new{sent=true,message="E-mail de teste aceito pelo servidor de envio. Confira a caixa de entrada e o spam do aprovador."};
 }
 public async Task<object> RequestUser(RegisterInput input,IApprovalMailSender sender,string panelUrl)
 {
  var name=Text(input.Name,"nome",120,true);var email=ValidEmail(input.Email);PasswordLength(input.Password);var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
  var account=new AdminAccount(Guid.NewGuid().ToString("N"),name,email,"");var hash=new PasswordHasher<AdminAccount>().HashPassword(account,input.Password);
  var user=await Change(email,"Acesso solicitado",email,d=>{
   if(d.Admin==null||d.Admin.Bootstrap||d.Mail==null)throw new PanelError(409,"A VIJA precisa concluir a configuração do e-mail aprovador antes de receber solicitações.");
   if(d.Admin.Email.Equals(email,StringComparison.OrdinalIgnoreCase)||d.Users.Any(u=>u.Email==email))throw new PanelError(409,"Já existe um cadastro ou solicitação para este e-mail. Se estiver pendente, solicite reenvio à VIJA.");
   var user=new PanelUser(account.Id,name,email,hash,"pending","queued",TokenHash(token),d.Mail.ApproverEmail,DateTimeOffset.UtcNow,DateTimeOffset.UtcNow.AddHours(24));d.Users.Add(user);return user;
  });
  await DeliverApproval(user.Id,token,sender,panelUrl);return new{pending=true,message="Cadastro solicitado. O acesso permanece bloqueado até a aprovação por e-mail."};
 }
 public async Task<object> ResendApproval(string id,string actor,IApprovalMailSender sender,string panelUrl)
 {
  var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));await Change<object>(actor,"Aprovação reenviada",id,d=>{
   var user=d.Users.SingleOrDefault(u=>u.Id==id)??throw new PanelError(404,"Solicitação não encontrada.");if(user.Status!="pending")throw new PanelError(409,"A solicitação já recebeu uma decisão.");if(d.Mail==null)throw new PanelError(409,"Configure o e-mail de envio.");
   d.Users[d.Users.IndexOf(user)]=user with{ApprovalHash=TokenHash(token),ApproverEmail=d.Mail.ApproverEmail,ApprovalExpiresAt=DateTimeOffset.UtcNow.AddHours(24),Delivery="queued"};return new{queued=true};
  });await DeliverApproval(id,token,sender,panelUrl);return new{sent=true,message="Novo e-mail enviado. O link anterior foi invalidado."};
 }
 async Task DeliverApproval(string id,string token,IApprovalMailSender sender,string panelUrl)
 {
  var tuple=await Read(d=>(User:d.Users.Single(u=>u.Id==id),Mail:d.Mail??throw new PanelError(409,"Configure o e-mail de envio.")));
  if(tuple.User.ApproverEmail!=tuple.Mail.ApproverEmail)throw new PanelError(409,"O aprovador mudou. Reenvie a solicitação.");
  try{
   await sender.Send(tuple.Mail,MailPassword(tuple.Mail),"VIJA · Aprovação de acesso: "+tuple.User.Name,"Uma pessoa solicitou acesso administrativo ao Painel VIJA.\n\nNome: "+tuple.User.Name+"\nE-mail: "+tuple.User.Email+"\n\nRevise e escolha Aprovar ou Rejeitar:\n"+panelUrl.TrimEnd('/')+"/#approval="+token+"\n\nLink de uso único, válido por 24 horas. Abrir o link não aprova automaticamente. Esta versão local exige abrir o link no computador onde o painel está rodando. Não encaminhe este e-mail.");
   await SetDelivery(id,TokenHash(token),"sent");
  }catch(Exception e)when(e is not PanelError){await SetDelivery(id,TokenHash(token),"failed");throw new PanelError(503,"Cadastro pendente salvo, mas o Gmail não confirmou o envio. Peça ao responsável VIJA para reenviar. O acesso continua bloqueado.");}
 }
 Task<object> SetDelivery(string id,string hash,string delivery)=>Change<object>("Sistema VIJA",delivery=="sent"?"Solicitação enviada ao aprovador":"Falha no envio ao aprovador",id,d=>{var user=d.Users.Single(u=>u.Id==id);if(user.ApprovalHash==hash)d.Users[d.Users.IndexOf(user)]=user with{Delivery=delivery};return new{updated=true};});
 static PanelUser Pending(RegistryData d,string token)
 {
  if(token.Length!=64||!token.All(Uri.IsHexDigit))throw new PanelError(400,"Link de aprovação inválido.");var hash=TokenHash(token);
  var user=d.Users.SingleOrDefault(u=>u.ApprovalHash==hash)??throw new PanelError(404,"Link de aprovação não encontrado ou já utilizado.");
  if(user.Status!="pending"||user.ApprovalExpiresAt<=DateTimeOffset.UtcNow||d.Mail?.ApproverEmail!=user.ApproverEmail)throw new PanelError(409,"Link expirado ou invalidado. Solicite o reenvio à VIJA.");return user;
 }
 public Task<object> ReviewApproval(string token)=>Read<object>(d=>{var u=Pending(d,token);return new{u.Name,u.Email,u.RequestedAt,expiresAt=u.ApprovalExpiresAt,approverEmail=u.ApproverEmail};});
 public Task<object> DecideApproval(ApprovalInput input)
 {
  if(!input.Confirmed||input.Decision is not ("approve" or "reject"))throw new PanelError(400,"Confirme a decisão de aprovação ou rejeição.");
  return Change<object>("Aprovação pelo e-mail cadastrado",input.Decision=="approve"?"Usuário aprovado":"Usuário rejeitado","Acesso VIJA",d=>{
   var user=Pending(d,input.Token);var status=input.Decision=="approve"?"approved":"rejected";d.Users[d.Users.IndexOf(user)]=user with{Status=status,ApprovalHash="",DecidedAt=DateTimeOffset.UtcNow};
   return new ApprovalDecisionResult(status,status=="approved"?"Usuário aprovado. Ele já pode entrar com o e-mail e a senha cadastrados.":"Solicitação rejeitada. O acesso permanece bloqueado.",user.Email,user.ApproverEmail);
  });
 }
 public Task<object> ListUsers()=>Read<object>(d=>new{users=d.Users.OrderByDescending(u=>u.RequestedAt).Select(u=>new{u.Id,u.Name,u.Email,u.Status,u.Delivery,u.ApproverEmail,u.RequestedAt,u.ApprovalExpiresAt,u.DecidedAt}),approverEmail=d.Mail?.ApproverEmail??DefaultApprover});
}
