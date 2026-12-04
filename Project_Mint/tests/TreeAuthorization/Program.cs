using System.Security.Claims;
using System.Text.Json.Nodes;

int checks=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;}
ClaimsPrincipal User(IEnumerable<string> rights)=>new(new ClaimsIdentity(rights.Select(r=>new Claim("right",r)),"test"));
var cases=new[]{
    ("create","MACHINERY",new[]{"MachConsult","MachAjout"}),
    ("create","COMPONENTS",new[]{"MachConsult","CompConsult","CompAjout"}),
    ("create","TRANSPONDERS",new[]{"MachConsult","CompConsult","NippleConsult","NippleAjout"}),
    ("edit","MACHINERY",new[]{"MachConsult","MachModif"}),
    ("edit","COMPONENTS",new[]{"MachConsult","CompConsult","CompModif","NippleModif"}),
    ("edit","TRANSPONDERS",new[]{"MachConsult","CompConsult","NippleConsult","NippleModif"}),
    ("copy","COMPONENTS",new[]{"MachConsult","CompConsult","CompAjout","NippleConsult","NippleAjout"}),
    ("copy","TRANSPONDERS",new[]{"MachConsult","CompConsult","NippleConsult","NippleAjout"}),
    ("deactivate","MACHINERY",new[]{"MachConsult","MachSuppr","CompSuppr","NippleSuppr"}),
    ("deactivate","COMPONENTS",new[]{"MachConsult","CompConsult","CompSuppr","NippleConsult","NippleSuppr"}),
    ("deactivate","TRANSPONDERS",new[]{"MachConsult","CompConsult","NippleConsult","NippleSuppr"}),
    ("reactivate","MACHINERY",new[]{"MachConsult","MachModif","CompModif","NippleModif"}),
    ("reactivate","COMPONENTS",new[]{"MachConsult","CompConsult","CompModif","NippleConsult","NippleModif"}),
    ("reactivate","TRANSPONDERS",new[]{"MachConsult","CompConsult","NippleConsult","NippleModif"}),
    ("detach","TRANSPONDERS",new[]{"MachConsult","CompConsult","NippleConsult","NippleModif"}),
    ("group-add","MACHINERY",new[]{"MachConsult","GroupeConsult","GroupeModif","NippleModif"}),
    ("group-remove","MACHINERY",new[]{"MachConsult","GroupeConsult","GroupeModif","NippleModif"})
};
foreach(var (action,entity,rights) in cases){
    var request=new JsonObject{["action"]=action,["entity"]=entity};
    LegacyPermissions.DemandPlant(User(rights),request);checks++;
    foreach(var missing in rights){
        bool denied=false;try{LegacyPermissions.DemandPlant(User(rights.Where(r=>r!=missing)),request);}catch(ApiError e){denied=e.Status==403;}
        Check(denied,action+"/"+entity+" sem "+missing);
    }
}
Check(!LegacyPermissions.CanRead(User([]),"MACHINERY"),"Consulta negada por padrão");
Check(LegacyPermissions.CanRead(User(["MachConsult"]),"MACHINERY"),"Consulta da linha");
Check(!LegacyPermissions.CanRead(User(["MachConsult"]),"COMPONENTS"),"Não herdar consulta indevidamente");
foreach(var (action,rights) in new[]{("erase-tag",new[]{"ModDelTag"}),("clear-routes",new[]{"ConfigSite","ModTranfert"}),("clear-plant",new[]{"ConfigSite","ModTranfert"}),("clear-users",new[]{"ConfigSite","ModTranfert"})}){
    LegacyPermissions.DemandModuleAction(User(rights),action);checks++;
    foreach(var missing in rights){bool denied=false;try{LegacyPermissions.DemandModuleAction(User(rights.Where(r=>r!=missing)),action);}catch(ApiError e){denied=e.Status==403;}Check(denied,"Modulo "+action+" exige "+missing);}
}
foreach(var (action,right) in new[]{("download","ModLoadData"),("tag","ModDelTag")}){
    LegacyPermissions.DemandModuleRead(User([right]),action);checks++;bool denied=false;try{LegacyPermissions.DemandModuleRead(User(["ConfigSite"]),action);}catch(ApiError e){denied=e.Status==403;}Check(denied,"Leitura modulo exige "+right);
}
foreach(var (path,right) in new[]{("/api/module/firmware","ModBootLoader"),("/api/module/reboot","ModBootLoader"),("/api/module/transfer/preview","ModTranfert"),("/api/module/download/commit","ModLoadData"),("/api/module/reports","RappConsult")}){
    var context=new Microsoft.AspNetCore.Http.DefaultHttpContext();context.Request.Path=path;context.Request.Method=path.EndsWith("reports")?"GET":"POST";context.User=User([right]);LegacyPermissions.Demand(context);checks++;
    context.User=User(["ConfigSite"]);bool denied=false;try{LegacyPermissions.Demand(context);}catch(ApiError e){denied=e.Status==403;}Check(denied,"Direito independente "+right+" em "+path);
}
bool reportOnlyReadDenied=false;try{LegacyPermissions.DemandModuleRead(User(["RappConsult"]),"probe");}catch(ApiError e){reportOnlyReadDenied=e.Status==403;}Check(reportOnlyReadDenied,"Perfil de relatório não comunica com módulo");
foreach(var (entity,action,rights) in new[]{
    ("TRANSPONDERS","create-batch",new[]{"MachConsult","CompConsult","NippleConsult","NippleAjout"}),
    ("GROUP_TRANSPONDERS","create",new[]{"MachConsult","GroupeConsult","GroupeAjout","NippleModif"}),
    ("GROUP_TRANSPONDERS","edit",new[]{"MachConsult","GroupeConsult","GroupeModif","NippleModif"}),
    ("GROUP_TRANSPONDERS","deactivate",new[]{"MachConsult","GroupeConsult","GroupeSuppr","NippleModif"})}){
    var body=new System.Text.Json.Nodes.JsonObject{["entity"]=entity,["action"]=action};LegacyPermissions.DemandPlant(User(rights),body);checks++;
    foreach(var missing in rights){bool denied=false;try{LegacyPermissions.DemandPlant(User(rights.Where(r=>r!=missing)),body);}catch(ApiError e){denied=e.Status==403;}Check(denied,"Batch/group demands "+missing);}
}
foreach(var (path,method,collect) in new[]{("/api/tracking/bootstrap","GET",false),("/api/tracking/fleet","GET",false),("/api/tracking/run/test","GET",false),("/api/tracking/collector","GET",true),("/api/tracking/start","POST",true),("/api/tracking/run/test/records","POST",true),("/api/tracking/run/test/bind","POST",true),("/api/tracking/run/test/location","POST",true),("/api/tracking/run/test/location/stop","POST",true),("/api/tracking/read","POST",true)}){
    var rights=new List<string>{"PlanConsult","MachConsult","CompConsult","NippleConsult"};if(collect)rights.Add("ModLoadData");
    var c=new Microsoft.AspNetCore.Http.DefaultHttpContext();c.Request.Path=path;c.Request.Method=method;c.User=User(rights);LegacyPermissions.Demand(c);checks++;
    foreach(var missing in rights){c.User=User(rights.Where(r=>r!=missing));bool denied=false;try{LegacyPermissions.Demand(c);}catch(ApiError e){denied=e.Status==403;}Check(denied,"Tracking requires "+missing+" at "+path);}
}
Console.WriteLine($"PASSOU: {checks} verificações da matriz de autorização da árvore e módulo, sem banco.");
