using System.Net;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;

var builder=WebApplication.CreateBuilder(args);
var url=Environment.GetEnvironmentVariable("VIJA_ADMIN_URL")??"http://127.0.0.1:5081";
if(!Uri.TryCreate(url,UriKind.Absolute,out var uri)||!uri.IsLoopback||uri.Scheme!="http")throw new InvalidOperationException("Esta versão local aceita somente HTTP em loopback. Exposição externa requer implantação HTTPS própria.");
builder.WebHost.UseUrls(url);builder.WebHost.ConfigureKestrel(o=>o.Limits.MaxRequestBodySize=128*1024);
builder.Services.ConfigureHttpJsonOptions(o=>{o.SerializerOptions.RespectRequiredConstructorParameters=true;o.SerializerOptions.RespectNullableAnnotations=true;});
var folder=Path.GetFullPath(Environment.GetEnvironmentVariable("VIJA_ADMIN_DATA_DIR")??Path.Combine(builder.Environment.ContentRootPath,"App_Data"));
var publicRoot=Path.GetFullPath(builder.Environment.WebRootPath??Path.Combine(builder.Environment.ContentRootPath,"wwwroot"));
if((folder+Path.DirectorySeparatorChar).StartsWith(publicRoot+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Dados privados não podem ficar em wwwroot.");
var protection=builder.Services.AddDataProtection().SetApplicationName("VIJA.Administration.v1").PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(folder,"Keys")));
if(OperatingSystem.IsWindows())protection.ProtectKeysWithDpapi();
builder.Services.AddSingleton<AdminSessions>();
builder.Services.AddSingleton<IApprovalMailSender,GmailApprovalSender>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o=>{o.Cookie.Name="VIJA.Admin.Session";o.Cookie.HttpOnly=true;o.Cookie.SameSite=SameSiteMode.Strict;o.ExpireTimeSpan=TimeSpan.FromHours(4);o.SlidingExpiration=false;o.Events.OnRedirectToLogin=c=>{c.Response.StatusCode=401;return Task.CompletedTask;};o.Events.OnValidatePrincipal=async c=>{var r=c.HttpContext.RequestServices.GetRequiredService<Registry>();var id=c.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);if(id==null||!await r.IdentityValid(id)||!c.HttpContext.RequestServices.GetRequiredService<AdminSessions>().Valid(c.Principal?.FindFirstValue("vija-session")))c.RejectPrincipal();};});
builder.Services.AddAuthorization(o=>o.AddPolicy("VijaAdmin",p=>p.RequireAuthenticatedUser().RequireRole("VijaAdmin")));
builder.Services.AddRateLimiter(o=>{o.RejectionStatusCode=429;o.AddFixedWindowLimiter("login",x=>{x.PermitLimit=10;x.Window=TimeSpan.FromMinutes(1);x.QueueLimit=0;});});
builder.Services.AddSingleton<Registry>(s=>new(folder,s.GetRequiredService<IDataProtectionProvider>()));
var app=builder.Build();_ = app.Services.GetRequiredService<Registry>();
app.Use(async(c,next)=>{
 if(!IPAddress.IsLoopback(c.Connection.RemoteIpAddress??IPAddress.None)||!new[]{"localhost","127.0.0.1","[::1]","::1"}.Contains(c.Request.Host.Host,StringComparer.OrdinalIgnoreCase)||c.Request.Headers.ContainsKey("X-Forwarded-For")){c.Response.StatusCode=403;return;}
 c.Response.Headers["Content-Security-Policy"]="default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; connect-src 'self'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
 c.Response.Headers["X-Content-Type-Options"]="nosniff";c.Response.Headers["Referrer-Policy"]="no-referrer";
 if(c.Request.Path.StartsWithSegments("/api")){c.Response.Headers.CacheControl="no-store";if(!HttpMethods.IsGet(c.Request.Method)&&(c.Request.Headers.Origin!=$"{c.Request.Scheme}://{c.Request.Host}"||c.Request.Headers["X-Vija-Request"]!="1")){c.Response.StatusCode=403;return;}}
 try{await next();}catch(PanelError e){c.Response.StatusCode=e.Status;await c.Response.WriteAsJsonAsync(new{error=e.Message});}catch(System.Text.Json.JsonException){c.Response.StatusCode=400;await c.Response.WriteAsJsonAsync(new{error="Dados inválidos."});}catch(BadHttpRequestException){c.Response.StatusCode=400;await c.Response.WriteAsJsonAsync(new{error="Revise os campos enviados."});}catch(Exception e){app.Logger.LogError(e,"Falha no painel VIJA.");c.Response.StatusCode=500;await c.Response.WriteAsJsonAsync(new{error="Operação não confirmada. Atualize a página antes de repetir."});}
});
app.UseDefaultFiles();app.UseStaticFiles();app.UseAuthentication();app.UseRateLimiter();app.UseAuthorization();
app.MapGet("/api/session",async(HttpContext c,Registry r)=>new{setupRequired=await r.Read(d=>d.Admin?.Bootstrap==true),bootstrapOnly=c.User.IsInRole("Bootstrap"),owner=await r.IsOwner(c.User.FindFirstValue(ClaimTypes.NameIdentifier)??""),registrationAvailable=await r.Read(d=>d.Mail!=null&&d.Admin?.Bootstrap==false),defaultLogin="admin",defaultApprover=Registry.DefaultApprover,authenticated=c.User.Identity?.IsAuthenticated==true,name=c.User.Identity?.Name});
app.MapPost("/api/setup",async(SetupInput input,Registry r,HttpContext c)=>{if(!c.User.IsInRole("Bootstrap"))throw new PanelError(403,"Entre com o login inicial para configurar o administrador.");return Results.Ok(await r.Setup(input.Name,input.Email,input.Password));}).RequireAuthorization().RequireRateLimiting("login");
app.MapPost("/api/login",async(LoginInput input,HttpContext c,Registry r,AdminSessions sessions)=>{
 var account=await r.LoginAccount(input.Email);
 if(input.Password.Length>256||account==null||new PasswordHasher<AdminAccount>().VerifyHashedPassword(account,account.PasswordHash,input.Password)==PasswordVerificationResult.Failed)throw new PanelError(401,"Login ou senha inválidos, ou acesso ainda não aprovado.");
 var principal=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,account.Id),new Claim(ClaimTypes.Name,account.Name),new Claim(ClaimTypes.Role,account.Bootstrap?"Bootstrap":"VijaAdmin"),new Claim("vija-session",sessions.Add())},CookieAuthenticationDefaults.AuthenticationScheme));await c.SignInAsync(principal);return Results.Ok(new{authenticated=true,bootstrapOnly=account.Bootstrap});
}).RequireRateLimiting("login");
app.MapPost("/api/register",async(RegisterInput input,Registry r,IApprovalMailSender sender)=>Results.Ok(await r.RequestUser(input,sender,url))).RequireRateLimiting("login");
app.MapPost("/api/approval/review",async(TokenInput input,Registry r)=>Results.Ok(await r.ReviewApproval(input.Token))).RequireRateLimiting("login");
app.MapPost("/api/approval/decide",async(ApprovalInput input,Registry r)=>Results.Ok(await r.DecideApproval(input))).RequireRateLimiting("login");
app.MapPost("/api/logout",async(HttpContext c,AdminSessions sessions)=>{sessions.Remove(c.User.FindFirstValue("vija-session"));await c.SignOutAsync();return Results.Ok(new{authenticated=false});}).RequireAuthorization();
var api=app.MapGroup("/api").RequireAuthorization("VijaAdmin");
async Task Owner(HttpContext c,Registry r){if(!await r.IsOwner(c.User.FindFirstValue(ClaimTypes.NameIdentifier)??""))throw new PanelError(403,"Somente o administrador responsável pode configurar aprovações e usuários.");}
api.MapGet("/email-settings",async(HttpContext c,Registry r)=>{await Owner(c,r);return Results.Ok(await r.MailSettings());});
api.MapPost("/email-settings",async(MailSettingsInput input,HttpContext c,Registry r)=>{await Owner(c,r);return Results.Ok(await r.SaveMailSettings(input,c.User.Identity!.Name!));});
api.MapPost("/email-settings/test",async(HttpContext c,Registry r,IApprovalMailSender sender)=>{await Owner(c,r);return Results.Ok(await r.SendMailTest(sender));}).RequireRateLimiting("login");
api.MapGet("/users",async(HttpContext c,Registry r)=>{await Owner(c,r);return Results.Ok(await r.ListUsers());});
api.MapPost("/users/{id}/resend",async(string id,HttpContext c,Registry r,IApprovalMailSender sender)=>{await Owner(c,r);return Results.Ok(await r.ResendApproval(id,c.User.Identity!.Name!,sender,url));}).RequireRateLimiting("login");
api.MapGet("/registry",async(Registry r)=>await r.Read(d=>new{customers=d.Customers,devices=d.Devices,licenses=d.Licenses.Select(l=>new{l.Id,l.CustomerId,l.InstallationId,l.Serials,l.ExpiresOn,l.OfflineDays,l.Revision,l.Status,l.IssuedAt}),history=d.History.OrderByDescending(a=>a.At),keyId=r.KeyId}));
api.MapPost("/customers",async(CustomerInput input,Registry r,HttpContext c)=>Results.Ok(await r.AddCustomer(input,c.User.Identity!.Name!)));
api.MapPost("/customers/{id}",async(string id,CustomerInput input,Registry r,HttpContext c)=>Results.Ok(await r.EditCustomer(id,input,c.User.Identity!.Name!)));
api.MapPost("/devices",async(DeviceInput input,Registry r,HttpContext c)=>Results.Ok(await r.AddDevice(input,c.User.Identity!.Name!)));
api.MapPost("/devices/{id}",async(string id,DeviceInput input,Registry r,HttpContext c)=>Results.Ok(await r.EditDevice(id,input,c.User.Identity!.Name!)));
api.MapPost("/devices/{id}/transfer",async(string id,TransferInput input,Registry r,HttpContext c)=>Results.Ok(await r.Transfer(id,input,c.User.Identity!.Name!)));
api.MapPost("/licenses",async(LicenseInput input,Registry r,HttpContext c)=>Results.Ok(await r.AddLicense(input,c.User.Identity!.Name!)));
api.MapPost("/licenses/{id}/revalidate",async(string id,RevalidationInput input,Registry r,HttpContext c)=>Results.Ok(await r.Revalidate(id,input.Revision,c.User.Identity!.Name!)));
api.MapPost("/licenses/{id}/renew",async(string id,RenewalInput input,Registry r,HttpContext c)=>Results.Ok(await r.Renew(id,input,c.User.Identity!.Name!)));
api.MapPost("/licenses/{id}/revoke",async(string id,RevokeInput input,Registry r,HttpContext c)=>{if(!input.Confirmed)throw new PanelError(400,"Confirme a revogação.");return Results.Ok(await r.Revoke(id,input.Revision,c.User.Identity!.Name!));});
api.MapGet("/licenses/{id}/file",async(string id,Registry r)=>Results.File(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(await r.Envelope(id),Registry.Json),"application/json","vija-license-"+id+".json"));
api.MapGet("/issuer/public-key",(Registry r)=>Results.File(System.Text.Encoding.UTF8.GetBytes(r.PublicKey),"application/x-pem-file","vija-public-key.pem"));
app.MapGet("/health",()=>Results.Ok(new{status="ok",application="VIJA Admin"}));
app.Run();
sealed record SetupInput(string Name,string Email,string Password);
sealed record LoginInput(string Email,string Password);
sealed record RevokeInput(int Revision,bool Confirmed);
sealed class AdminSessions
{
 readonly System.Collections.Concurrent.ConcurrentDictionary<string,DateTimeOffset> sessions=new();
 public string Add(){foreach(var item in sessions.Where(x=>x.Value<=DateTimeOffset.UtcNow))sessions.TryRemove(item.Key,out _);var token=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));sessions[token]=DateTimeOffset.UtcNow.AddHours(4);return token;}
 public bool Valid(string? token)=>token!=null&&sessions.TryGetValue(token,out var expiry)&&expiry>DateTimeOffset.UtcNow;
 public void Remove(string? token){if(token!=null)sessions.TryRemove(token,out _);}
}

sealed record RevalidationInput(int Revision);
