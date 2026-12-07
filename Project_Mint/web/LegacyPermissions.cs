using System.Security.Claims;
using Microsoft.AspNetCore.Http;

static class LegacyPermissions
{
    public static void DemandPhoneCollector(ClaimsPrincipal user){foreach(var right in new[]{"PlanConsult","MachConsult","CompConsult","NippleConsult","ModLoadData"})Need(user,right);}
    // Espelha FenPrincipal.DetectUserRights; não confundir perfis GROUPES com rotas GROUP_TRANSPONDERS.
    public static readonly Dictionary<string,string> MenuRights=new()
    {
        ["testToolStripMenuItem"]="MachAjout",["supprimerComposantToolStripMenuItem"]="MachSuppr",
        ["ajouterComposantToolStripMenuItem"]="CompAjout",["supprimerGraisseurToolStripMenuItem"]="CompSuppr",
        ["ajouterGraisseurToolStripMenuItem"]="NippleAjout",["ajouterNippleAuBlocToolStripMenuItem"]="NippleAjout",
        ["supprimerGraisseurToolStripMenuItem1"]="NippleSuppr",["supprimerBlocToolStripMenuItem"]="NippleSuppr",
        ["ajouterMachineAuGroupeToolStripMenuItem"]="GroupeModif",["supprimerToolStripMenuItem"]="GroupeModif",
        ["supprimerGroupeToolStripMenuItem"]="GroupeSuppr",["ajouterGroupeToolStripMenuItem"]="GroupeAjout",
        ["configToolStripMenuItem"]="ConfigSite",["rapportToolStripMenuItem"]="RappConsult",
        ["importationDonnéesToolStripMenuItem"]="Import",["importationSimplifiéeToolStripMenuItem"]="Import",
        ["exportationDeDonnéesToolStripMenuItem"]="Export",["backupBaseDeDonnéesToolStripMenuItem"]="Backup",
        ["restaurationBaseDeDonnéesToolStripMenuItem"]="Restore",["planificationToolStripMenuItem1"]="PlanConsult",
        ["calendarToolStripMenuItem"]="PlanConsult"
    };
    public static object Access(ClaimsPrincipal user,string entity)=>new
    {
        read=CanRead(user,entity),create=CanWrite(user,entity,"Ajout"),edit=CanWrite(user,entity,"Modif"),
        status=CanWrite(user,entity,"Suppr"),export=CanRead(user,entity)&&Has(user,"Export"),
        import=CanWrite(user,entity,"Ajout")&&CanWrite(user,entity,"Modif")&&Has(user,"Import")
    };
    static bool CanWrite(ClaimsPrincipal user,string entity,string suffix)=>CanRead(user,entity)&&Has(user,Prefix(entity) is {} p?p+suffix:"ConfigSite");
    static string? Prefix(string entity)=>entity switch
    {"MACHINERY"=>"Mach","COMPONENTS"=>"Comp","TRANSPONDERS"=>"Nipple","GROUP_TRANSPONDERS"=>"Groupe","SCHEDULES"=>"Plan",_=>null};
    static bool Has(ClaimsPrincipal user,string right)=>user.HasClaim("right",right);
    public static bool CanRead(ClaimsPrincipal user,string entity)=>Has(user,Prefix(entity) is {} p?p+"Consult":"ConfigSite");
    public static void DemandDatabaseConnection(ClaimsPrincipal user){Need(user,"ConfigSite");Need(user,"AdminPassword");}
    static void Need(ClaimsPrincipal user,string right)
    {if(!Has(user,right))throw new ApiError(403,"Seu grupo não tem permissão para esta operação ("+right+").");}
    static void ModuleAccess(ClaimsPrincipal user)
    {if(!new[]{"ConfigSite","ModLoadData","ModTranfert","ModSynch","ModDelTag","ModBootLoader","RappConsult"}.Any(r=>Has(user,r)))throw new ApiError(403,"Seu perfil não permite operar o módulo.");}
    static void ModuleHardware(ClaimsPrincipal user)
    {if(!new[]{"ConfigSite","ModLoadData","ModTranfert","ModSynch","ModDelTag","ModBootLoader"}.Any(r=>Has(user,r)))throw new ApiError(403,"Seu perfil permite relatórios, mas não comunicação com equipamento.");}
    public static void DemandModuleRead(ClaimsPrincipal user,string action)
    {
        ModuleHardware(user);if(action=="download")Need(user,"ModLoadData");if(action=="tag")Need(user,"ModDelTag");if(action=="routes")Need(user,"ModTranfert");
    }
    public static void DemandModuleAction(ClaimsPrincipal user,string action)
    {
        ModuleAccess(user);if(action=="erase-tag")Need(user,"ModDelTag");
        else if(action is "clear-routes" or "clear-plant" or "clear-users"){Need(user,"ConfigSite");Need(user,"ModTranfert");}
        else throw new ApiError(400,"Ação de módulo inválida.");
    }
    static void ReadAll(ClaimsPrincipal user)
    {foreach(var e in Schema.Entities)if(!CanRead(user,e.Name))throw new ApiError(403,"Seu grupo não pode consultar todos os dados necessários a esta visão consolidada.");}
    public static void DemandPlant(ClaimsPrincipal user,System.Text.Json.Nodes.JsonObject request)
    {
        var entity=WorkflowRules.Text(request,"entity");var action=WorkflowRules.Text(request,"action");
        Need(user,"MachConsult");
        if(action is "group-add" or "group-remove"){
            if(entity!="MACHINERY")throw new ApiError(400,"Tipo de nó inválido para grupo.");
            Need(user,"GroupeConsult");Need(user,"GroupeModif");Need(user,"NippleModif");return;
        }
        if(!new[]{"MACHINERY","COMPONENTS","TRANSPONDERS","GROUP_TRANSPONDERS"}.Contains(entity))throw new ApiError(400,"Tipo de nó inválido.");
        Need(user,Prefix(entity)+"Consult");
        var suffix=action switch{"create" or "create-batch" or "copy"=>"Ajout","deactivate"=>"Suppr","edit" or "reactivate" or "detach"=>"Modif",_=>throw new ApiError(400,"Ação desconhecida.")};
        Need(user,Prefix(entity)+suffix);
        if(entity=="GROUP_TRANSPONDERS")Need(user,"NippleModif");
        if(entity=="MACHINERY" && action is "deactivate" or "reactivate"){Need(user,"Comp"+suffix);Need(user,"Nipple"+suffix);}
        if(entity=="COMPONENTS" && action is "copy" or "deactivate" or "reactivate"){Need(user,"NippleConsult");Need(user,"Nipple"+suffix);}
        if(entity=="COMPONENTS" && action=="edit")Need(user,"NippleModif");
        if(entity=="TRANSPONDERS")Need(user,"CompConsult");
        if(WorkflowRules.Text(request,"parentEntity")=="TRANSPONDERS")Need(user,"NippleConsult");
    }
    public static void Demand(HttpContext c)
    {
        var path=c.Request.Path.Value??"";var user=c.User;var get=HttpMethods.IsGet(c.Request.Method);
        if(path.StartsWith("/api/tracking/")){
            foreach(var right in new[]{"PlanConsult","MachConsult","CompConsult","NippleConsult"})Need(user,right);
            if(!get||path.EndsWith("/collector"))Need(user,"ModLoadData");
            return;
        }
        if(path is "/api/session/logout" or "/api/session/activity" or "/api/runtime" or "/api/catalog" or "/api/database/status")return;
        if(path.StartsWith("/api/database/connection")||path=="/api/licensing"||path=="/api/licensing/import"){Need(user,"ConfigSite");Need(user,"AdminPassword");return;}
        if(path.StartsWith("/api/module/")){
            ModuleAccess(user);
            if(path is "/api/module/connection-status" or "/api/module/identity")ModuleHardware(user);
            if(path.StartsWith("/api/module/transfer"))Need(user,"ModTranfert");
            if(path=="/api/module/points")Need(user,"ModTranfert");
            if(path.StartsWith("/api/module/download"))Need(user,"ModLoadData");
            if(path.StartsWith("/api/module/reports"))Need(user,"RappConsult");
            if(path is "/api/module/firmware" or "/api/module/reboot")Need(user,"ModBootLoader");
            if(path=="/api/module/settings"&&!get)ModuleHardware(user);
            return;
        }
        if(path.StartsWith("/api/configuration/hardware")){Need(user,"ConfigSite");if(path.EndsWith("/firmware")||path.EndsWith("/reboot"))Need(user,"ModBootLoader");return;}
        if(path.StartsWith("/api/configuration")){Need(user,"ConfigSite");return;}
        if(path=="/api/plant-tree")
        {if(!CanRead(user,"MACHINERY"))throw new ApiError(403,"Seu perfil não permite consultar a planta.");return;}
        if(path=="/api/plant-tree/action")return; // Payload validado e autorizado pelo handler.
        if(path=="/api/plant-tree/lookups"){Need(user,"MachConsult");return;}
        if(path=="/api/files/backup"){Need(user,"Backup");ReadAll(user);return;}
        if(path.StartsWith("/api/workflows/recurrence")){Need(user,"PlanAjout");Need(user,"GroupeConsult");return;}
        if(path.Contains("/groups/")){Need(user,"GroupeModif");Need(user,"NippleModif");return;}
        if(path.StartsWith("/api/workflows/") && !path.StartsWith("/api/workflows/status/"))
        {Need(user,path.Contains("calendar")?"PlanConsult":"RappConsult");ReadAll(user);return;}
        if(path=="/api/summary")return; // La réponse est filtrée par droit de consultation.
        var entity=Convert.ToString(c.Request.RouteValues["entity"])??"";
        if(!Schema.Entities.Any(e=>e.Name==entity))throw new ApiError(403,"Operação sem permissão legada mapeada.");
        if(!CanRead(user,entity))throw new ApiError(403,"Seu grupo não tem permissão para consultar este cadastro.");
        if(path.StartsWith("/api/files/"))Need(user,get?"Export":"Import");
        if(!get)
        {
            var suffix=path.Contains("/status/")?"Suppr":HttpMethods.IsPut(c.Request.Method)?"Modif":"Ajout";
            Need(user,Prefix(entity) is {} p?p+suffix:"ConfigSite");
            if(path.StartsWith("/api/files/"))Need(user,Prefix(entity) is {} q?q+"Modif":"ConfigSite");
        }
    }
}
