using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.DataProtection;

var installationConfig=InstallationConfiguration.Load();
var builder = WebApplication.CreateBuilder(new WebApplicationOptions{Args=args,ContentRootPath=installationConfig?.RuntimeRoot,WebRootPath=installationConfig==null?null:Path.Combine(AppContext.BaseDirectory,"wwwroot")});
builder.Services.AddWindowsService(o=>o.ServiceName="VijaSLI");
if(installationConfig!=null&&OperatingSystem.IsWindows()){
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(installationConfig.RuntimeRoot,"App_Data","WebProtectionKeys"))).ProtectKeysWithDpapi();
}
builder.WebHost.UseUrls(Environment.GetEnvironmentVariable("MINT_WEB_URL") ?? "http://127.0.0.1:5080");
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 2 * 1024 * 1024);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.Cookie.Name = "Mint.Web.Session.v2";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.ExpireTimeSpan = TimeSpan.FromHours(4);
    o.SlidingExpiration = false;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", c => RateLimitPartition.GetFixedWindowLimiter(
        c.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
    o.AddPolicy("phone-link",c=>RateLimitPartition.GetFixedWindowLimiter(c.User.Identity?.Name??c.Connection.RemoteIpAddress?.ToString()??"local",_=>new FixedWindowRateLimiterOptions{PermitLimit=20,Window=TimeSpan.FromMinutes(1),QueueLimit=0,AutoReplenishment=true}));
});
var store = new DemoStore(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data"));
var sqlStore=new SqlReadStore(builder.Environment.ContentRootPath);
bool SqlSource(HttpContext c)=>c.Request.Headers["X-Mint-Source"].ToString()=="sqlserver";
IReadStore Reader(HttpContext c)=>SqlSource(c)?sqlStore:store;
var password = Environment.GetEnvironmentVariable("MINT_WEB_PASSWORD");
var sessionWarning=new SessionWarningSettings(builder.Environment.ContentRootPath);
var legacyAuth = new UserSessions(sqlStore,sessionWarning);
var authEnabled = sqlStore.Configured || password is { Length: >= 12 };
var passwordHash = SHA256.HashData(Encoding.UTF8.GetBytes(password ?? ""));
var app = builder.Build();
var fileLog=new RuntimeFileLog(builder.Environment.ContentRootPath);
var locales=new WebLocales(builder.Environment.ContentRootPath);
var moduleGateway=new ModuleGateway(Path.Combine(builder.Environment.ContentRootPath,"App_Data","HardwareAudit"));
var serialGateway=new ModuleSerialGateway();

var routeTracking=new RouteTracking(Path.Combine(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")??Path.Combine(builder.Environment.ContentRootPath,"App_Data"),"RouteTracking"));
var moduleLicensing=new ModuleLicensing(Path.Combine(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")??Path.Combine(builder.Environment.ContentRootPath,"App_Data"),"Licensing"),routeTracking.SystemId,Environment.GetEnvironmentVariable("MINT_VIJA_PUBLIC_KEY_FILE")??Path.Combine(builder.Environment.ContentRootPath,"App_Data","vija-public-key.pem"));
var moduleOperations=new ModuleOperations(builder.Environment.ContentRootPath,moduleGateway,serialGateway,licenseGuard:moduleLicensing.Demand);
var mapReferences=new MapReferences(Path.Combine(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")??Path.Combine(builder.Environment.ContentRootPath,"App_Data"),"MapReferences"));
var phonePairings=new PhonePairings(Path.Combine(Environment.GetEnvironmentVariable("MINT_WEB_DATA_DIR")??Path.Combine(builder.Environment.ContentRootPath,"App_Data"),"PhonePairings"),routeTracking.SystemId);
void DemandModuleWifi(string ip){var current=JsonSerializer.SerializeToNode(moduleOperations.Settings())!;if(current["transport"]?.ToString()!="Wi-Fi")throw new ApiError(409,"Firmware e reinício exigem Wi-Fi, como no legado atual.");if(current["ip"]?.ToString()!=ip)throw new ApiError(412,"O IP mudou. Atualize a conexão antes de confirmar a manutenção.");}
app.Lifetime.ApplicationStopped.Register(store.Dispose);
app.Lifetime.ApplicationStopped.Register(moduleLicensing.Dispose);

var allowedHosts=new HashSet<string>(new[]{"localhost","127.0.0.1","::1","[::1]"},StringComparer.OrdinalIgnoreCase);
foreach(var host in (Environment.GetEnvironmentVariable("MINT_WEB_ALLOWED_HOSTS")??"").Split(';',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries)){
    if(host.Contains('*')||Uri.CheckHostName(host.Trim('[',']'))==UriHostNameType.Unknown)throw new InvalidOperationException("MINT_WEB_ALLOWED_HOSTS: informe hosts explicitos, sem esquema, porta ou curinga.");
    allowedHosts.Add(host);
}
app.Use(async (c, next) =>
{
    var host = c.Request.Host.Host;
    if(!allowedHosts.Contains(host)){c.Response.StatusCode=400;return;}
    c.Response.Headers["X-Content-Type-Options"] = "nosniff";
    c.Response.Headers["Referrer-Policy"] = "no-referrer";
    c.Response.Headers["Content-Security-Policy"] = "default-src 'self'; script-src 'self'; style-src 'self'; " +
        "img-src 'self' data: blob: https://tile.openstreetmap.org https://services.arcgisonline.com; " +
        "connect-src 'self' https://tile.openstreetmap.org https://services.arcgisonline.com https://tiles.openfreemap.org https://tiles.mapterhorn.com; " +
        "worker-src 'self'; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";
    c.Response.Headers["Permissions-Policy"]="geolocation=(self)";
    if (c.Request.Path.StartsWithSegments("/api"))
    {
        c.Response.Headers.CacheControl = "no-store";
        var source=c.Request.Headers["X-Mint-Source"].ToString();
        if(source!="" && source!="local" && source!="sqlserver")
        {c.Response.StatusCode=400;await c.Response.WriteAsJsonAsync(new{error="Fonte de dados inválida. Utilize local ou sqlserver."});return;}
        if (HttpMethods.IsPost(c.Request.Method) || HttpMethods.IsPut(c.Request.Method))
        {
            var expected = $"{c.Request.Scheme}://{c.Request.Host}";
            if (c.Request.Headers.Origin.ToString() != expected || c.Request.Headers["X-Mint-Request"].ToString() != "1")
            {
                c.Response.StatusCode = 403;
                await c.Response.WriteAsJsonAsync(new { error = "Origem ou proteção de requisição inválida." });
                return;
            }
        }
    }
    try { await next(); }
    catch (Microsoft.Data.SqlClient.SqlException e)
    {
        app.Logger.LogWarning("Operação SQL indisponível. Código {Number}.",e.Number);
        c.Response.StatusCode=503;
        await c.Response.WriteAsJsonAsync(new{error=e.Number==18456?"SQL Server recusou a autenticação. Confira a configuração no servidor web.":"Operação SQL indisponível. Recarregue a planta e confira o estado antes de repetir.",sqlCode=e.Number});
    }
    catch (ApiError e)
    {
        if (c.Response.HasStarted) throw;
        c.Response.StatusCode = e.Status;
        await c.Response.WriteAsJsonAsync(new { error = e.Message });
    }
    catch (JsonException)
    {
        c.Response.StatusCode = 400;
        await c.Response.WriteAsJsonAsync(new { error = "JSON inválido." });
    }
    catch (IOException e)
    {
        app.Logger.LogError(e, "Falha na persistência de demonstração.");
        c.Response.StatusCode = 503;
        await c.Response.WriteAsJsonAsync(new { error = "Persistência indisponível; alteração não confirmada." });
    }
    catch (UnauthorizedAccessException e)
    {
        app.Logger.LogError(e, "Sem permissão para persistir dados de demonstração.");
        c.Response.StatusCode = 503;
        await c.Response.WriteAsJsonAsync(new { error = "Persistência sem permissão de escrita; alteração não confirmada." });
    }
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseRateLimiter();
// Revalida status, senha, grupo e direitos no banco em cada chamada protegida.
app.Use(async (c,next)=>
{
    if (sqlStore.Configured && c.Request.Path.StartsWithSegments("/api") && c.User.Identity?.IsAuthenticated == true)
    {
        if (!await legacyAuth.Refresh(c))
        {
            await c.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            c.User = new ClaimsPrincipal(new ClaimsIdentity());
        }
    }
    await next();
    if(sqlStore.Configured&&c.User.Identity?.IsAuthenticated==true&&c.Request.Method=="POST"&&c.Response.StatusCode<300&&c.Request.Query["preview"]!="true"&&!c.Request.Path.StartsWithSegments("/api/session"))
    {try{await fileLog.Append(await sqlStore.RuntimeSettings(),c.User.Identity.Name??"",c.Request.Path.Value??"");}catch(Exception e){fileLog.ReportFailure(e);app.Logger.LogWarning("Operação concluída, mas não foi possível gravar o log configurado: {Type}",e.GetType().Name);}}
});
app.UseAuthorization();
app.MapGet("/api/session", async (HttpContext c) => {var phone=await phonePairings.Status(c.Request.Cookies[PhonePairings.CookieName]);return Results.Ok(new
{
    authenticated = c.User.Identity?.IsAuthenticated == true,
    loginEnabled = authEnabled, mode = sqlStore.Configured ? "sqlserver" : "demonstracao",
    username = c.User.Identity?.Name, group = c.User.FindFirst("group")?.Value,
    permissions = c.User.FindAll("right").Select(x=>x.Value).ToArray(), notice = Schema.Notice
    ,menuRights = AccessPolicy.MenuRights,
    entityAccess = sqlStore.Configured?Schema.Entities.ToDictionary(e=>e.Name,e=>AccessPolicy.Access(c.User,e.Name)):null,
    phoneLinked=phone!=null,phoneDeviceId=phone?["deviceId"]?.ToString(),phoneBinding=c.User.Identity?.IsAuthenticated==true?phone:null
});});
app.MapPost("/api/session/login", async Task<IResult> (HttpContext c) =>
{
    if (!authEnabled) return Results.Json(new { error = "Configure MINT_WEB_PASSWORD com pelo menos 12 caracteres e reinicie." }, statusCode: 503);
    var body = await ReadObject(c);
    var expected = sqlStore.Configured ? new[]{"username","password"} : new[]{"password"};
    var phoneFields=new[]{"phone","deviceId","deviceName","pairingCode"};
    if (body.Any(p=>!expected.Contains(p.Key)&&!phoneFields.Contains(p.Key)) || expected.Any(key=>body[key] is not JsonValue v || !v.TryGetValue<string>(out _)))
        throw new ApiError(400, sqlStore.Configured ? "Informe usuário e senha como texto." : "Informe somente password como texto.");
    var mobile=System.Text.RegularExpressions.Regex.IsMatch(c.Request.Headers.UserAgent.ToString(),"iPhone|iPad|iPod|Android|Mobile",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    if(body["phone"]!=null){if(body["phone"] is not JsonValue flag||!flag.TryGetValue<bool>(out var b))throw new ApiError(400,"Identificação de celular inválida.");mobile|=b;}
    foreach(var field in new[]{"deviceId","deviceName","pairingCode"})if(body[field]!=null&&(body[field] is not JsonValue value||!value.TryGetValue<string>(out _)))throw new ApiError(400,"Campo inválido: "+field);
    var supplied=body["password"]!.GetValue<string>();
    if(supplied.Length>4096)throw new ApiError(400,"Credenciais inválidas.");
    ClaimsPrincipal principal;
    if(sqlStore.Configured)
    {
        var username=body["username"]!.GetValue<string>();
        if(username.Length>200)throw new ApiError(400,"Credenciais inválidas.");
        var user=await legacyAuth.Login(username,supplied);
        if(user is null)return Results.Json(new{error="Usuário ou senha inválidos, ou usuário bloqueado."},statusCode:401);
        principal=user;
    }
    else
    {
        var suppliedHash = SHA256.HashData(Encoding.UTF8.GetBytes(supplied));
        if (!CryptographicOperations.FixedTimeEquals(passwordHash, suppliedHash))
            return Results.Json(new { error = "Credenciais inválidas." }, statusCode: 401);
        principal=new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "operador-local") }, CookieAuthenticationDefaults.AuthenticationScheme));
    }
    string? phoneCookie=null;JsonObject? binding=null;
    try{
        if(mobile){
            if(sqlStore.Configured)AccessPolicy.DemandPhoneCollector(principal);
            binding=await phonePairings.Status(c.Request.Cookies[PhonePairings.CookieName]);
            var code=body["pairingCode"]?.ToString().Trim()??"";
            if(binding==null){
                if(code=="")throw new ApiError(409,"Este celular ainda não está vinculado. Informe o número vinculador gerado no computador.");
                var enrollment=await phonePairings.Enroll(code,body["deviceId"]?.ToString()??"",body["deviceName"]?.ToString().Trim() is {Length:>0} name?name:"Telefone de campo",principal.Identity?.Name??"local");
                phoneCookie=enrollment.Cookie;binding=enrollment.Binding;
            }else{if(code!="")throw new ApiError(409,"Este telefone já está vinculado. Desvincule no computador antes de trocar de módulo.");phoneCookie=c.Request.Cookies[PhonePairings.CookieName];}
        }
        legacyAuth.Logout(c.User);
        await c.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal,new AuthenticationProperties{IsPersistent=false});
        if(phoneCookie!=null)PhonePairings.SetCookie(c,phoneCookie);
        return Results.Ok(new{authenticated=true,phoneBinding=binding});
    }catch{legacyAuth.Logout(principal);throw;}
}).RequireRateLimiting("login");
var api = app.MapGroup("/api").RequireAuthorization();
api.AddEndpointFilter(async(context,next)=>
{
    var reportAvailability=HttpMethods.IsGet(context.HttpContext.Request.Method)&&context.HttpContext.Request.Path=="/api/module/reports/dashboard";
    if(!reportAvailability&&(context.HttpContext.Request.Path.Value??"").StartsWith("/api/module/",StringComparison.Ordinal)&&(!SqlSource(context.HttpContext)||!sqlStore.Configured))return Results.Json(new{error="As operações do módulo exigem a fonte SQL Server do SLI."},statusCode:403);
    if((context.HttpContext.Request.Path.Value??"").StartsWith("/api/module/",StringComparison.Ordinal)&&!HttpMethods.IsGet(context.HttpContext.Request.Method)&&!sqlStore.TreeWritesEnabled)return Results.Json(new{error="As operações do módulo estão desabilitadas no servidor."},statusCode:403);
    if(context.HttpContext.Request.Path.StartsWithSegments("/api/configuration")&&!HttpMethods.IsGet(context.HttpContext.Request.Method)&&(!SqlSource(context.HttpContext)||!sqlStore.TreeWritesEnabled))return Results.Json(new{error="Esta operação exige a fonte SQL e edição habilitada no servidor."},statusCode:403);
    if(SqlSource(context.HttpContext) && !HttpMethods.IsGet(context.HttpContext.Request.Method)
        && !context.HttpContext.Request.Path.StartsWithSegments("/api/session")
        && !context.HttpContext.Request.Path.StartsWithSegments("/api/tracking")
        && !context.HttpContext.Request.Path.StartsWithSegments("/api/database/connection")
        && !context.HttpContext.Request.Path.StartsWithSegments("/api/licensing")
        && !(sqlStore.TreeWritesEnabled && (context.HttpContext.Request.Path=="/api/plant-tree/action" || context.HttpContext.Request.Path.StartsWithSegments("/api/configuration") || context.HttpContext.Request.Path.StartsWithSegments("/api/module") || context.HttpContext.Request.Path=="/api/workflows/recurrence")))
        return Results.Json(new{error="Esta operação SQL está em somente leitura. Utilize as ações da árvore para alterar a planta."},statusCode:403);
    if(SqlSource(context.HttpContext) && context.HttpContext.Request.Path=="/api/files/backup")
        return Results.Json(new{error="Backup SQL não implementado. Este download é exclusivo do armazenamento local."},statusCode:409);
    if(sqlStore.Configured) AccessPolicy.Demand(context.HttpContext);
    return await next(context);
});
ModuleApi.Map(api,sqlStore,moduleOperations,ReadObject,moduleGateway,DemandModuleWifi,moduleLicensing.Demand);
int TrackingId(JsonObject body,string key)=>body[key] is JsonValue v&&v.TryGetValue<int>(out var id)&&id>0?id:throw new ApiError(400,"Identificador invalido: "+key);
string TrackingSource(HttpContext c)=>SqlSource(c)?"sqlserver":"local";
api.MapGet("/tracking/pmes",async Task<IResult>(HttpContext c)=>Results.Ok(new{items=await mapReferences.List(TrackingSource(c))}));
api.MapGet("/tracking/pme-plant",async Task<IResult>(HttpContext c)=>Results.Ok(PmePlant.Catalog(await Reader(c).Snapshot())));
api.MapPost("/tracking/pmes",async Task<IResult>(HttpContext c)=>{
    var body=await ReadObject(c);
    var binding=await phonePairings.Status(c.Request.Cookies[PhonePairings.CookieName]);
    if(binding==null||binding["source"]?.ToString()!=TrackingSource(c)||binding["deviceId"]?.ToString()!=body["deviceId"]?.ToString())throw new ApiError(403,"Cadastre o PME pelo celular vinculado a este sistema.");
    var resolved=PmePlant.Resolve(await Reader(c).Snapshot(),body);
    return Results.Ok(await mapReferences.Create(TrackingSource(c),c.User.Identity?.Name??"local",resolved));
}).RequireRateLimiting("phone-link");
async Task<PhoneGrant?> PhoneProof(HttpContext c,string id,JsonObject body){var run=await routeTracking.Get(TrackingSource(c),id);return await phonePairings.Authorize(c.Request.Cookies[PhonePairings.CookieName],TrackingSource(c),run,body["deviceId"]?.ToString()??"");}
api.MapGet("/tracking/bootstrap",async Task<IResult>(HttpContext c)=>{
    var data=await Reader(c).Snapshot();return Results.Ok(new{system=new{id=routeTracking.SystemId},areas=data["MACHINERY"].Where(RouteTracking.IsActive).Select(a=>new{id=WorkflowRules.Int(a,"MachineID"),name=a["MachineName"]?.ToString()}),planning=data["SCHEDULES"].Where(RouteTracking.IsActive).Select(p=>new{id=WorkflowRules.Int(p,"PlanningID"),name=p["SchedulesName"]?.ToString(),date=p["PlannedDate"]?.ToString()}),modules=data["MODULE"].Where(RouteTracking.IsActiveModule).Select(m=>new{id=WorkflowRules.Int(m,"IdModule"),name=m["ModuleName"]?.ToString(),serial=m["NumSerie"]?.ToString()}),runs=await routeTracking.List(TrackingSource(c))});
});
api.MapGet("/tracking/fleet",async Task<IResult>(HttpContext c)=>{int? areaId=null;if(c.Request.Query.ContainsKey("areaId")){if(!int.TryParse(c.Request.Query["areaId"],out var id)||id<=0)throw new ApiError(400,"Área inválida.");areaId=id;}return Results.Ok(new{system=new{id=routeTracking.SystemId},runs=await routeTracking.List(TrackingSource(c),areaId)});});
api.MapPost("/tracking/start",async Task<IResult>(HttpContext c)=>{var body=await ReadObject(c);return Results.Ok(await routeTracking.Start(await Reader(c).Snapshot(),TrackingId(body,"planningId"),TrackingId(body,"moduleId"),TrackingSource(c),c.User.Identity?.Name??"local",SqlSource(c)?(await sqlStore.PlantMetadata(false)).Company:"Planta local",body["areaId"]==null?null:TrackingId(body,"areaId"),authorize:moduleLicensing.Demand));});
api.MapGet("/tracking/run/{id}",async Task<IResult>(string id,HttpContext c)=>{var run=await routeTracking.Get(TrackingSource(c),id);run["phoneRegistration"]=await phonePairings.ModuleStatus(TrackingSource(c),run);run["connectionSettings"]=await phonePairings.Connection(TrackingSource(c),run);return Results.Ok(run);});
api.MapPost("/tracking/run/{id}/pme-plan",async Task<IResult>(string id,HttpContext c)=>Results.Ok(await routeTracking.AssignPMEs(TrackingSource(c),id,c.User.Identity?.Name??"local",await ReadObject(c),await mapReferences.List(TrackingSource(c)))));
api.MapPost("/tracking/run/{id}/connection",async Task<IResult>(string id,HttpContext c)=>Results.Ok(await phonePairings.SaveConnection(TrackingSource(c),await routeTracking.Get(TrackingSource(c),id),c.User.Identity?.Name??"local",await ReadObject(c))));
api.MapPost("/tracking/run/{id}/phone-code",async Task<IResult>(string id,HttpContext c)=>Results.Ok(await phonePairings.Issue(TrackingSource(c),await routeTracking.Get(TrackingSource(c),id),c.User.Identity?.Name??"local"))).RequireRateLimiting("phone-link");
api.MapPost("/tracking/run/{id}/phone-revoke",async Task<IResult>(string id,HttpContext c)=>{var run=await routeTracking.Get(TrackingSource(c),id);await phonePairings.Revoke(TrackingSource(c),run,c.User.Identity?.Name??"local");await routeTracking.DetachPhone(TrackingSource(c),WorkflowRules.Int(run,"moduleId"));return Results.Ok(new{revoked=true});});
api.MapPost("/tracking/run/{id}/bind",async Task<IResult>(string id,HttpContext c)=>{var body=await ReadObject(c);return Results.Ok(await routeTracking.Bind(TrackingSource(c),id,c.User.Identity?.Name??"local",body,await PhoneProof(c,id,body),SqlSource(c)?await sqlStore.LubricatorDisplayName(c.User.Identity?.Name??""):c.User.Identity?.Name));});
api.MapPost("/tracking/run/{id}/pause",async Task<IResult>(string id,HttpContext c)=>{var body=await ReadObject(c);return Results.Ok(await routeTracking.Pause(TrackingSource(c),id,c.User.Identity?.Name??"local",body,await PhoneProof(c,id,body)));});
api.MapPost("/tracking/run/{id}/collector-failure",async Task<IResult>(string id,HttpContext c)=>{var body=await ReadObject(c);await routeTracking.ReportCollectorFailure(TrackingSource(c),id,c.User.Identity?.Name??"local",body,await PhoneProof(c,id,body));return Results.Ok(new{reported=true});});
api.MapPost("/tracking/run/{id}/module-read",async Task<IResult>(string id,HttpContext c)=>{
    var body=await ReadObject(c);if(body.Any(p=>p.Key is not ("deviceId" or "probe")))throw new ApiError(400,"A consulta aceita somente o dispositivo e o modo de teste; o IP vem do cadastro da rota.");
    var probe=false;if(body["probe"]!=null&&(body["probe"] is not JsonValue flag||!flag.TryGetValue<bool>(out probe)))throw new ApiError(400,"Informe probe como verdadeiro ou falso.");
    var source=TrackingSource(c);await routeTracking.DemandModuleRead(source,id,c.User.Identity?.Name??"local",body,await PhoneProof(c,id,body));
    var run=await routeTracking.Get(source,id);var settings=await phonePairings.Connection(source,run);
    if(settings?["mode"]?.ToString()!="server")throw new ApiError(409,"Configure a coleta pelo servidor na vinculação deste módulo.");
    return Results.Ok(await moduleOperations.ReadRouteWifi(settings["moduleIp"]?.ToString()??"",run["serial"]!.ToString(),probe));
});
api.MapPost("/tracking/run/{id}/module-route",async Task<IResult>(string id,HttpContext c)=>{
    if(!SqlSource(c)||!sqlStore.Configured)throw new ApiError(409,"A leitura da rota do equipamento exige a fonte SQL do SLI.");
    AccessPolicy.DemandModuleRead(c.User,"download");var body=await ReadObject(c);
    if(body.Any(p=>p.Key!="deviceId"))throw new ApiError(400,"O endereço e a série vêm do cadastro do módulo, não da solicitação.");
    var source=TrackingSource(c);var run=await routeTracking.Get(source,id);var phone=await PhoneProof(c,id,body);
    if(!string.IsNullOrEmpty(c.Request.Cookies[PhonePairings.CookieName])&&phone==null)throw new ApiError(403,"O telefone não está vinculado a este módulo e área.");
    if(run["actor"]?.ToString()!=c.User.Identity?.Name&&phone==null)throw new ApiError(403,"Somente o responsável ou o telefone vinculado pode atualizar a rota do módulo.");
    var settings=await phonePairings.Connection(source,run);
    if(settings?["mode"]?.ToString()!="server")throw new ApiError(409,"Esta vinculação não está configurada para consulta pelo servidor.");
    var scope=await moduleOperations.ReadLoadedRouteWifi(settings["moduleIp"]?.ToString()??"",run["serial"]!.ToString());
    return Results.Ok(await routeTracking.SynchronizeModuleRoute(source,id,scope));
});
api.MapPost("/tracking/run/{id}/location",async Task<IResult>(string id,HttpContext c)=>{var body=await ReadObject(c);return Results.Ok(await routeTracking.Location(TrackingSource(c),id,c.User.Identity?.Name??"local",body,false,await PhoneProof(c,id,body)));});
api.MapPost("/tracking/run/{id}/location/stop",async Task<IResult>(string id,HttpContext c)=>{var body=await ReadObject(c);return Results.Ok(await routeTracking.Location(TrackingSource(c),id,c.User.Identity?.Name??"local",body,true,await PhoneProof(c,id,body)));});
api.MapPost("/tracking/run/{id}/records",async Task<IResult>(string id,HttpContext c)=>{
    var size=c.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();if(size is{IsReadOnly:false})size.MaxRequestBodySize=16777216;
    var body=await ReadObject(c);return Results.Ok(await routeTracking.Ingest(TrackingSource(c),id,c.User.Identity?.Name??"local",body,await PhoneProof(c,id,body),SqlSource(c)?await sqlStore.TrackingLubricators():null));
});
api.MapPost("/tracking/read",async Task<IResult>(HttpContext c)=>{if(!SqlSource(c)||!sqlStore.Configured)throw new ApiError(409,"O coletor do servidor exige a fonte SQL do SLI.");AccessPolicy.DemandModuleRead(c.User,"download");return Results.Ok(await moduleOperations.Read("tracking"));});
api.MapGet("/tracking/collector",IResult(HttpContext c)=>{
    var ip=ModuleGateway.ValidateIp(c.Request.Query["ip"].ToString());
    c.Response.Headers["Content-Security-Policy"]="default-src 'none'; script-src 'self'; style-src 'self'; connect-src http://"+ip+"; frame-ancestors 'self'; base-uri 'none'; form-action 'none'";
    return Results.Content("<!doctype html><html lang=\"pt-BR\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><link rel=\"stylesheet\" href=\"/tracking.css?v=2\"><body class=\"tracking-collector\"><button id=\"collector-start\" type=\"button\">Autorizar e conectar ao Wi-Fi do módulo</button><p id=\"collector-state\" role=\"status\">O navegador fará somente consultas ao IP configurado. Nenhum registro será apagado.</p><script src=\"/tracking-collector.js?v=20261209-module-route-only-3\" defer></script></body></html>","text/html; charset=utf-8");
});
api.MapGet("/database/status",async()=>
{
    try{return Results.Ok(await sqlStore.Status());}
    catch(Microsoft.Data.SqlClient.SqlException e)
    {app.Logger.LogWarning("Teste SQL recusado/indisponível. Código {Number}.",e.Number);return Results.Ok(new{configured=sqlStore.Configured,connected=false,readOnly=true,error="SQL Server indisponível. Confira a configuração no servidor web.",sqlCode=e.Number});}
});
void DemandDatabaseSettings(HttpContext c)=>AccessPolicy.DemandDatabaseConnection(c.User);
api.MapGet("/licensing",(HttpContext c)=>{AccessPolicy.DemandDatabaseConnection(c.User);return Results.Ok(moduleLicensing.Status());});
api.MapPost("/licensing/import",async Task<IResult>(HttpContext c)=>{AccessPolicy.DemandDatabaseConnection(c.User);var b=await ReadObject(c);return Results.Ok(moduleLicensing.Import(b["license"]?.ToJsonString()??""));});
api.MapGet("/database/connection",(HttpContext c)=>{DemandDatabaseSettings(c);return Results.Ok(sqlStore.DatabaseSettings());});
api.MapPost("/database/connection/test",async Task<IResult>(HttpContext c)=>{DemandDatabaseSettings(c);return Results.Ok(await sqlStore.TestDatabaseSettings(await ReadObject(c)));});
api.MapPost("/database/connection",async Task<IResult>(HttpContext c)=>{DemandDatabaseSettings(c);return Results.Ok(await sqlStore.SaveDatabaseSettings(await ReadObject(c)));});
api.MapPost("/session/logout", async Task<IResult> (HttpContext c) =>
{
    legacyAuth.Logout(c.User);
    await c.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { authenticated = false });
});
api.MapGet("/catalog", (HttpContext c) => Results.Ok(new { mode = SqlSource(c)?"sqlserver":"demonstracao",readOnly=SqlSource(c),notice = SqlSource(c)?"Dados reais do SQL Server, em modo somente leitura.":Schema.Notice, entities = Schema.Entities.Where(e=>!sqlStore.Configured || AccessPolicy.CanRead(c.User,e.Name)) }));
api.MapPost("/session/activity",()=>Results.Ok(new{active=true}));
api.MapGet("/runtime",async Task<IResult> (HttpContext c)=>{
    if(!sqlStore.Configured)return Results.Ok(new{idleSeconds=0,warningSeconds=sessionWarning.Seconds,locale=locales.Dictionary("Português"),logEnabled=false});
    var settings=await sqlStore.RuntimeSettings();return Results.Ok(new{idleSeconds=settings.IdleSeconds,warningSeconds=sessionWarning.Seconds,locale=locales.Dictionary(settings.Language),logEnabled=settings.LogEnabled,logError=settings.LogEnabled?fileLog.LastError:null});
});
api.MapGet("/configuration/session-warning",()=>Results.Ok(new{warningSeconds=sessionWarning.Seconds}));
api.MapPost("/configuration/session-warning",async Task<IResult> (HttpContext c)=>{
    var body=await ReadObject(c);
    if(body["confirmed"]?.ToString()!="true")throw new ApiError(400,"Confirme a altera\u00e7\u00e3o do aviso de sess\u00e3o.");
    if(!int.TryParse(body["warningSeconds"]?.ToString(),out var seconds))throw new ApiError(400,"Informe o tempo em segundos.");
    await sessionWarning.Save(seconds);return Results.Ok(new{warningSeconds=sessionWarning.Seconds});
});
api.MapGet("/configuration/translations",()=>Results.Ok(locales.Catalog()));
api.MapPost("/configuration/translations",async Task<IResult> (HttpContext c)=>{var body=await ReadObject(c);if(body["confirmed"]?.ToString()!="true"||body["entries"] is not JsonArray entries)throw new ApiError(400,"Confirme a importação das traduções.");await locales.Save(entries,c.Request.Headers.IfMatch);return Results.Ok(new{ok=true});});
api.MapGet("/configuration/hardware",()=>{var settings=JsonSerializer.SerializeToNode(moduleOperations.Settings())!.AsObject();settings["maxFirmwareBytes"]=16777216;return Results.Ok(settings);});
api.MapGet("/configuration/hardware/serial/ports",()=>Results.Ok(new{ports=serialGateway.Ports(),baudRate=115200}));
api.MapPost("/configuration/hardware/serial/probe",async Task<IResult> (HttpContext c)=>{var body=await ReadObject(c);if(!int.TryParse(body["baudRate"]?.ToString(),out var baud))throw new ApiError(400,"Informe a velocidade USB.");return Results.Ok(await moduleOperations.Identify("USB","",body["port"]?.ToString()??"",baud));});
api.MapPost("/configuration/hardware/ip",async Task<IResult> (HttpContext c)=>{var body=await ReadObject(c);var settings=JsonSerializer.SerializeToNode(moduleOperations.Settings())!.AsObject();settings["ip"]=body["ip"]?.DeepClone();return Results.Ok(await moduleOperations.SaveConnection(settings));});
api.MapPost("/configuration/hardware/probe",async Task<IResult> (HttpContext c)=>{await ReadObject(c);return Results.Ok(await moduleOperations.Read("probe"));});
api.MapPost("/configuration/hardware/reboot",async Task<IResult> (HttpContext c)=>{var body=await ReadObject(c);var ip=body["ip"]?.ToString()??"";return Results.Ok(await moduleGateway.Reboot(ip,body["confirmation"]?.ToString()??"",c.User.Identity?.Name??"",()=>DemandModuleWifi(ip),moduleOperations.DemandMaintenanceLicense));});
api.MapPost("/configuration/hardware/firmware",async Task<IResult> (HttpContext c)=>{
    var size=c.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();if(size is{IsReadOnly:false})size.MaxRequestBodySize=16777216;
    if(c.Request.ContentType!="application/octet-stream")throw new ApiError(415,"Envie firmware em application/octet-stream.");
    using var buffer=new MemoryStream();var chunk=new byte[8192];int read;while((read=await c.Request.Body.ReadAsync(chunk,c.RequestAborted))>0){if(buffer.Length+read>16777216)throw new ApiError(413,"Firmware excede 16 MB.");buffer.Write(chunk,0,read);}
    var ip=c.Request.Headers["X-Module-IP"].ToString();return Results.Ok(await moduleGateway.Upload(ip,c.Request.Headers["X-Firmware-Filename"].ToString(),buffer.ToArray(),c.Request.Headers["X-Operation-Confirmation"].ToString(),c.User.Identity?.Name??"",()=>DemandModuleWifi(ip),moduleOperations.DemandMaintenanceLicense));
});
api.MapGet("/configuration",async Task<IResult> (HttpContext c)=>
{
    if(!SqlSource(c))throw new ApiError(409,"As configurações do SLI precisam da conexão com o banco SQL Server.");
    return Results.Ok(await sqlStore.ConfigurationSnapshot());
});
api.MapGet("/configuration/image/{id:int}",async Task<IResult> (int id,HttpContext c)=>
{
    if(!sqlStore.Configured)throw new ApiError(409,"Imagem disponível apenas no banco do SLI.");
    var image=await sqlStore.ConfigurationImage(id);return Results.File(image.Bytes,image.Mime);
});
api.MapPost("/configuration/action",async Task<IResult> (HttpContext c)=>
{
    if(!SqlSource(c)||!sqlStore.Configured)throw new ApiError(409,"Selecione o banco SQL Server para configurar o SLI.");
    var body=await c.Request.ReadFromJsonAsync<JsonObject>()??throw new ApiError(400,"Informe a operação.");
    return Results.Ok(await sqlStore.ConfigurationAction(body,c.Request.Headers.IfMatch,c.User,c.Request.Query["preview"]=="true",moduleLicensing.DemandRegistration));
});
api.MapGet("/plant-tree",async Task<IResult> (HttpContext c)=>
{
    if(!SqlSource(c))return Results.Ok(await store.PlantSnapshot(name=>!sqlStore.Configured||AccessPolicy.CanRead(c.User,name)));
    if(sqlStore.TreeWritesEnabled)return Results.Ok(await sqlStore.WritableTreeSnapshot(name=>AccessPolicy.CanRead(c.User,name)));
    var names=new[]{"MACHINERY","COMPONENTS","TRANSPONDERS"};
    var tables=new Dictionary<string,JsonArray>();var restricted=new List<string>();
    foreach(var name in names)
    {
        var rows=new JsonArray();tables[name]=rows;
        if(sqlStore.Configured && !AccessPolicy.CanRead(c.User,name)){restricted.Add(name);continue;}
        for(var skip=0;;)
        {
            var page=JsonSerializer.SerializeToNode(await Reader(c).List(name,skip,1000))!.AsObject();
            var total=page["total"]!.GetValue<int>();
            if(total>50000)throw new ApiError(413,"Árvore excede 50.000 registros por nível. Utilize as consultas paginadas.");
            var items=page["items"]!.AsArray();foreach(var item in items)rows.Add(item!.DeepClone());
            skip+=items.Count;if(skip>=total || items.Count==0)break;
        }
    }
    var company="Planta local";var blocks=new JsonArray();
    if(SqlSource(c))
    {
        var metadata=await sqlStore.PlantMetadata(restricted.Count==0);
        company=metadata.Company;blocks=metadata.Blocks;
    }
    var groups=(!sqlStore.Configured||AccessPolicy.CanRead(c.User,"GROUP_TRANSPONDERS"))?(await Reader(c).Snapshot())["GROUP_TRANSPONDERS"].Select(r=>r.DeepClone()).ToArray():[];
    return Results.Ok(new{company,source=SqlSource(c)?"sqlserver":"local",tables,blocks,restricted,groups});
});
api.MapGet("/plant-tree/lookups",async Task<IResult> (HttpContext c)=>
{
    var snapshot=await Reader(c).Snapshot();
    bool Right(string r)=>!sqlStore.Configured||c.User.HasClaim("right",r);
    var names=new[]{"MACHINERY","COMPONENTS","LUBRICANTS","GROUP_TRANSPONDERS"}.Where(n=>n switch{
        "MACHINERY"=>Right("MachConsult"),"COMPONENTS"=>Right("CompConsult"),"LUBRICANTS"=>Right("NippleConsult"),_=>Right("GroupeConsult")||Right("NippleConsult")}).ToArray();
    var schemas=names.Select(n=>{var e=Schema.Get(n);return e with{Fields=[e.Fields.First(f=>f.Name.EndsWith("Name")||f.Name=="Nom")]};}).ToArray();
    var items=schemas.ToDictionary(e=>e.Name,e=>snapshot[e.Name].Select(row=>new JsonObject{[e.IdField]=row[e.IdField]?.DeepClone(),[e.Fields[0].Name]=row[e.Fields[0].Name]?.DeepClone()}).ToArray());
    return Results.Ok(new{entities=schemas,items});
});
api.MapPost("/plant-tree/action",async Task<IResult> (HttpContext c)=>
{
    var body=await ReadObject(c);
    foreach(var key in new[]{"action","entity","parentEntity"})
        if(body[key] is not null && (body[key] is not JsonValue v || !v.TryGetValue<string>(out _)))throw new ApiError(400,"Tipo de campo inválido: "+key);
    foreach(var key in new[]{"id","parentId"})
        if(body[key] is not null && (body[key] is not JsonValue v || !v.TryGetValue<int>(out var n)||n<0))throw new ApiError(400,"Identificador inválido: "+key);
    if(body["cascade"] is not null && (body["cascade"] is not JsonValue cascade||!cascade.TryGetValue<bool>(out _)))throw new ApiError(400,"Confirmação inválida.");
    if(sqlStore.Configured)AccessPolicy.DemandPlant(c.User,body);
    if(SqlSource(c))return Results.Ok(await sqlStore.WritePlant(body,c.Request.Headers.IfMatch.ToString(),c.User.Identity?.Name??"",c.Request.Query["preview"]=="true"));
    return Results.Ok(await store.PlantAction(body,c.Request.Headers.IfMatch.ToString()));
});
api.MapGet("/summary", async Task<IResult> (HttpContext c) =>
{
    var counts=JsonSerializer.SerializeToNode(await Reader(c).Counts())!.AsObject();
    if(sqlStore.Configured)foreach(var key in counts.Select(x=>x.Key).ToArray())
        if(!AccessPolicy.CanRead(c.User,key))counts.Remove(key);
    return Results.Ok(new { mode = SqlSource(c)?"sqlserver":"demonstracao",notice = SqlSource(c)?"SQL Server: somente leitura.":Schema.Notice, counts });
});
api.MapGet("/workflows/calendar", async (string month,HttpContext c) => Results.Ok(WebReports.Calendar(await Reader(c).Snapshot(),month)));
api.MapGet("/workflows/route/{id:int}", async (int id,HttpContext c) => Results.Ok(WebReports.Route(await Reader(c).Snapshot(),id)));
api.MapGet("/workflows/statistics", async Task<IResult> (HttpContext c) =>
{
    var snapshot=await Reader(c).Snapshot();
    return Results.Ok(new {source=SqlSource(c)?"sqlserver":"cadastros-locais",notice="Indicadores de cadastro e planejamento. Consumo, calibrações e anomalias medidos ainda sem histórico integrado.",
        entities=Schema.Entities.Select(e=>new{entity=e.Name,label=e.Label,total=snapshot[e.Name].Count,active=snapshot[e.Name].Count(WorkflowRules.Active)}),
        pointsWithoutGroup=snapshot["TRANSPONDERS"].Count(p=>WorkflowRules.Int(p,"RoadsID")==0),
        plannedByMonth=snapshot["SCHEDULES"].Where(r=>WorkflowRules.Text(r,"PlannedDate").Length>=7).GroupBy(r=>WorkflowRules.Text(r,"PlannedDate")[..7]).OrderBy(g=>g.Key).Select(g=>new{month=g.Key,count=g.Count()})});
});
api.MapPost("/workflows/recurrence", async (HttpContext c) =>
{
    var body=await ReadObject(c);
    var allowed=new[]{"name","start","frequency","every","count","groups","weekdays","until","comment","useConfiguration","weeklyDays"};
    if(body.Any(p=>!allowed.Contains(p.Key)))throw new ApiError(400,"Campo desconhecido na recorrência.");
    var request=body.Deserialize<RecurrenceRequest>(new JsonSerializerOptions{PropertyNameCaseInsensitive=true}) ?? throw new ApiError(400,"Recorrência inválida.");
    if(SqlSource(c))return Results.Ok(await sqlStore.GenerateSql(request,c.Request.Headers["Idempotency-Key"].ToString(),c.User.Identity?.Name??"",c.Request.Query["preview"]=="true"));
    if(request.UseConfiguration)throw new ApiError(409,"Padrões do F2 exigem a fonte SQL Server.");
    return Results.Ok(await store.Generate(request,c.Request.Headers["Idempotency-Key"].ToString(),c.Request.Query["preview"]=="true"));
});
api.MapPost("/workflows/status/{entity}/{id:int}",async(string entity,int id,HttpContext c)=>
{
    var body=await ReadObject(c);
    if(body.Count!=1 || body["active"] is not JsonValue value || !value.TryGetValue<bool>(out var active))throw new ApiError(400,"Informe active como booleano.");
    return Results.Ok(await store.SetStatus(entity,id,active,c.Request.Headers.IfMatch.ToString()));
});
api.MapGet("/files/backup",async()=>Results.File(JsonSerializer.SerializeToUtf8Bytes(new{format="mint-web",version=1,createdAt=DateTimeOffset.UtcNow,tables=await store.Snapshot()}),
    "application/json","mint-web-backup.json"));
api.MapGet("/files/{entity}/csv",async(string entity,HttpContext c)=>
{
    var e=Schema.Get(entity);var snapshot=await Reader(c).Snapshot();
    return Results.File(CsvFiles.Export(e,snapshot[e.Name],c.Request.Query["template"]=="true"),"text/csv; charset=utf-8",e.Name+".csv");
});
api.MapPost("/files/{entity}/csv",async(string entity,HttpContext c)=>
{
    var body=await ReadObject(c);
    if(body.Count!=1 || body["csv"] is not JsonValue value || !value.TryGetValue<string>(out var csv))throw new ApiError(400,"Informe o conteúdo csv como texto.");
    var rows=CsvFiles.Parse(Schema.Get(entity),csv);
    if(entity=="MODULE")foreach(var row in rows)moduleLicensing.DemandRegistration(row);
    return Results.Ok(await store.Import(entity,rows));
});
api.MapGet("/{entity}", async (string entity, HttpContext c) =>
{
    var request=c.Request;
    var skip = ParsePage(request.Query["skip"].ToString(), 0, 0, int.MaxValue);
    var take = ParsePage(request.Query["take"].ToString(), 500, 1, 1000);
    return Results.Ok(await Reader(c).List(entity, skip, take));
});
api.MapPost("/{entity}", async (string entity, HttpContext c) =>{
    var body=await ReadObject(c);if(entity=="MODULE")moduleLicensing.DemandRegistration(body);
    return Results.Json(await store.Save(entity,null,body),statusCode:201);
});
api.MapPut("/{entity}/{id:int}", async (string entity, int id, HttpContext c) =>{
    var body=await ReadObject(c);if(entity=="MODULE")moduleLicensing.DemandRegistration(body);
    return Results.Ok(await store.Save(entity,id,body,c.Request.Headers.IfMatch.ToString()));
});
if (!authEnabled) app.Logger.LogWarning("Login desabilitado: defina MINT_WEB_PASSWORD com pelo menos 12 caracteres.");
app.Run();

static int ParsePage(string text, int fallback, int min, int max)
{
    if (text == "") return fallback;
    if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n < min || n > max)
        throw new ApiError(400, "Paginação inválida.");
    return n;
}
static async Task<JsonObject> ReadObject(HttpContext c)
{
    if (!c.Request.HasJsonContentType()) throw new ApiError(415, "Utilize application/json.");
    using var document = await JsonDocument.ParseAsync(c.Request.Body, new JsonDocumentOptions { MaxDepth = 16 }, c.RequestAborted);
    if (document.RootElement.ValueKind != JsonValueKind.Object) throw new ApiError(400, "O corpo deve ser um objeto JSON.");
    var names = new HashSet<string>(StringComparer.Ordinal);
    foreach (var property in document.RootElement.EnumerateObject())
        if (!names.Add(property.Name)) throw new ApiError(400, "Campo repetido no JSON.");
    return JsonNode.Parse(document.RootElement.GetRawText())!.AsObject();
}
