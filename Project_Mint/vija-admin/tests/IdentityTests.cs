using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

var folder=Path.Combine(Path.GetTempPath(),"vija-identity-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
var protection=DataProtectionProvider.Create(new DirectoryInfo(Path.Combine(folder,"Keys")));Environment.SetEnvironmentVariable("VIJA_BOOTSTRAP_PASSWORD",Convert.ToHexString(RandomNumberGenerator.GetBytes(24)));
var checks=0;var expiredToken="";void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
async Task Denied(Func<Task> work,int status,string label){try{await work();throw new Exception(label+" accepted");}catch(PanelError e){Check(e.Status==status,label);}}
using(var registry=new Registry(folder,protection)){
 var bootstrap=await registry.LoginAccount("admin");Check(bootstrap?.Bootstrap==true,"Default login is setup-only");Check(new PasswordHasher<AdminAccount>().VerifyHashedPassword(bootstrap!,bootstrap!.PasswordHash,Environment.GetEnvironmentVariable("VIJA_BOOTSTRAP_PASSWORD")!)!=PasswordVerificationResult.Failed,"Temporary password works");
 await registry.Setup("Responsável VIJA","owner@example.invalid","Owner-secret-123456");Check(await registry.LoginAccount("admin")==null,"Default login stops working after setup");
 var owner=await registry.LoginAccount("owner@example.invalid");Check(owner!=null&&await registry.IsOwner(owner.Id),"Configured owner recognized");
 var metadata=JsonSerializer.Serialize(await registry.MailSettings(),Registry.Json);Check(metadata.Contains("hiago.vieira@vija.com.br"),"Requested default approver prefilled");
 var sender=new FakeSender();var request=new RegisterInput("Usuário de teste","user@example.invalid","User-secret-123456");
 await Denied(()=>registry.RequestUser(request,sender,"http://127.0.0.1:5081"),409,"Mail config mandatory before registration");
 await registry.SaveMailSettings(new("approver@example.invalid","sender@example.invalid","app-secret-123456"),"Owner");
 metadata=JsonSerializer.Serialize(await registry.MailSettings(),Registry.Json);Check(!metadata.Contains("app-secret"),"Secret never returned to UI");Check(!File.ReadAllText(Path.Combine(folder,"registry.json")).Contains("app-secret"),"SMTP password protected on disk");
 await registry.RequestUser(request,sender,"http://127.0.0.1:5081");Check(sender.Messages.Count==1&&sender.Messages[0].Recipient=="approver@example.invalid","Only configured approver receives request");
 var token=sender.Token();Check(token.Length==64,"High entropy approval token generated");Check(!File.ReadAllText(Path.Combine(folder,"registry.json")).Contains(token),"Raw token not persisted");Check(await registry.LoginAccount(request.Email)==null,"Pending user cannot log in");
 await registry.ReviewApproval(token);Check(await registry.LoginAccount(request.Email)==null,"Email link review does not approve user");
 await Denied(()=>registry.DecideApproval(new(token,"approve",false)),400,"Decision needs confirmation");
 await registry.DecideApproval(new(token,"approve",true));var account=await registry.LoginAccount(request.Email);Check(account!=null&&await registry.IdentityValid(account.Id),"Approved user becomes active");Check(!await registry.IsOwner(account!.Id),"Approved user cannot configure approver");
 Check(new PasswordHasher<AdminAccount>().VerifyHashedPassword(account,account.PasswordHash,request.Password)!=PasswordVerificationResult.Failed,"Approved password retained");
 await Denied(()=>registry.DecideApproval(new(token,"approve",true)),404,"Consumed token cannot replay");await Denied(()=>registry.RequestUser(request,sender,"http://127.0.0.1:5081"),409,"Duplicate registration denied");
 var second=request with{Email="rejected@example.invalid"};await registry.RequestUser(second,sender,"http://127.0.0.1:5081");await registry.DecideApproval(new(sender.Token(),"reject",true));Check(await registry.LoginAccount(second.Email)==null,"Rejected user stays blocked");
 sender.Fail=true;var failed=request with{Email="delivery-failed@example.invalid"};await Denied(()=>registry.RequestUser(failed,sender,"http://127.0.0.1:5081"),503,"SMTP failure reported");Check(await registry.LoginAccount(failed.Email)==null,"Delivery failure never grants access");
 var pending=await registry.Read(d=>d.Users.Single(u=>u.Email==failed.Email));Check(pending.Delivery=="failed"&&pending.Status=="pending","Failed delivery recorded as pending");
 sender.Fail=false;await registry.ResendApproval(pending.Id,"Owner",sender,"http://127.0.0.1:5081");var beforeChange=sender.Token();await registry.SaveMailSettings(new("new-approver@example.invalid","sender@example.invalid",""),"Owner");await Denied(()=>registry.ReviewApproval(beforeChange),409,"Changing approver invalidates outstanding link");
 await registry.ResendApproval(pending.Id,"Owner",sender,"http://127.0.0.1:5081");var resend=sender.Token();Check(sender.Messages[^1].Recipient=="new-approver@example.invalid","Resend uses new approver");await Denied(()=>registry.ReviewApproval(beforeChange),404,"Resend invalidates old token");
 await registry.DecideApproval(new(resend,"approve",true));Check(await registry.LoginAccount(failed.Email)!=null,"Approval after resend works");
 var list=JsonSerializer.Serialize(await registry.ListUsers(),Registry.Json);Check(!list.Contains("passwordHash")&&!list.Contains("approvalHash"),"User list hides hashes");await registry.SendMailTest(sender);Check(sender.Messages[^1].Subject.Contains("Teste"),"Explicit SMTP test supported");
 await registry.RequestUser(request with{Email="expired@example.invalid"},sender,"http://127.0.0.1:5081");expiredToken=sender.Token();
}
var jsonFile=Path.Combine(folder,"registry.json");var fixture=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(jsonFile))!;foreach(var user in fixture["users"]!.AsArray())if(user!["email"]!.GetValue<string>()=="expired@example.invalid")user["approvalExpiresAt"]=DateTimeOffset.UtcNow.AddMinutes(-1).ToString("O");File.WriteAllText(jsonFile,fixture.ToJsonString());
using(var reopened=new Registry(folder,protection)){Check(await reopened.LoginAccount("user@example.invalid")!=null,"Approved access persists after restart");await Denied(()=>reopened.ReviewApproval(expiredToken),409,"Expired approval link denied");Check(await reopened.LoginAccount("admin")==null,"Restart does not recreate default login");var history=await reopened.Read(d=>d.History);Check(history.Any(h=>h.Action=="Usuário aprovado")&&history.Any(h=>h.Action=="Usuário rejeitado"),"Approval decisions audited");}
Console.WriteLine($"PASS {checks} identity/approval checks. Fake mail sender only: no external e-mail sent. Isolated files: {folder}");
sealed class FakeSender:IApprovalMailSender
{
 public List<(string Recipient,string Subject,string Text)> Messages{get;}=[];
 public bool Fail{get;set;}
 public Task Send(MailConfiguration settings,string password,string subject,string text){if(Fail)throw new IOException("Fake SMTP failure");Messages.Add((settings.ApproverEmail,subject,text));return Task.CompletedTask;}
 public string Token()=>Regex.Match(Messages[^1].Text,"approval=([A-F0-9]{64})").Groups[1].Value;
}
