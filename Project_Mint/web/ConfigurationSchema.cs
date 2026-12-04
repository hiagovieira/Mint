using System.Text.Json.Nodes;

record ConfigurationField(string Name,string Label,string Type="text",bool Required=false,int? Min=null,int? Max=null,string? Options=null,string? Reference=null,string Section="Dados",int MaxLength=255);
record ConfigurationTab(string Id,string Label,string Table,string Key,string Display,ConfigurationField[] Fields,bool Singleton=false,bool Create=true,string? Status=null);

static class ConfigurationSchema
{
    static ConfigurationField F(string n,string l,string t="text",bool r=false,int? min=null,int? max=null,string? options=null,string? reference=null,string section="Dados",int maxLength=255)=>new(n,l,t,r,min,max,options,reference,section,maxLength);
    static readonly string[] RightNames="MachConsult MachAjout MachSuppr MachModif CompConsult CompAjout CompSuppr CompModif GroupeConsult GroupeAjout GroupeSuppr GroupeModif NippleConsult NippleAjout NippleSuppr NippleModif ConfigSite Import Export Backup Restore AdminPassword PlanConsult PlanAjout PlanSuppr PlanModif RappConsult ModLoadData ModTranfert ModCalib ModSynch ModDelTag ModBootLoader".Split(' ');
    static string RightLabel(string n)
    {
        foreach(var (prefix,label) in new[]{("Mach","Linhas / seções"),("Comp","Máquinas / equipamentos"),("Groupe","Grupos de pontos"),("Nipple","Pontos de lubrificação"),("Plan","Planejamento")})
            if(n.StartsWith(prefix))return label+" · "+(n[prefix.Length..] switch{"Consult"=>"Consultar","Ajout"=>"Adicionar","Suppr"=>"Remover / desativar",_=>"Editar"});
        return n switch{"ConfigSite"=>"Configurar sistema","Import"=>"Importar","Export"=>"Exportar","Backup"=>"Backup","Restore"=>"Restaurar","AdminPassword"=>"Administrar senhas","RappConsult"=>"Consultar relatórios","ModLoadData"=>"Carregar dados","ModTranfert"=>"Transferir dados","ModCalib"=>"Calibrar","ModSynch"=>"Sincronizar","ModDelTag"=>"Excluir tag","ModBootLoader"=>"Bootloader",_=>n};
    }
    static string RightSection(string n)=>n.StartsWith("Mod")?"Módulo":n.StartsWith("Plan")?"Planejamento":n=="RappConsult"?"Relatórios":new[]{"ConfigSite","Import","Export","Backup","Restore","AdminPassword"}.Contains(n)?"Administração":"Configuração da planta";
    public static readonly ConfigurationTab[] Tabs=[
        new("tabPage1","Geral","CONFIG","","Company",[
            F("Company","Nome da planta",r:true),F("LanguageUsed","Idioma",r:true,options:"Português=Português|English=English|Français=Français"),
            F("TimeOutLogOut","Tempo de inatividade até aparecer o aviso (segundos)","integer",true,0,7200,section:"Sessão inativa"),F("TimeOutModule","Tempo limite do módulo","integer",true,0,255),
            F("LogStatus","Registrar log","boolean"),F("LogPath","Pasta de log no servidor"),
            F("NivMsgSecurite","Exibir mensagens de segurança em","integer",true,0,2,"0=Linhas / seções|1=Máquinas / equipamentos|2=Nenhum nível"),
            F("TransfertAllData","Transferir todos os dados","boolean"),F("GreaseUnity","Unidade padrão","text",true,options:"gr=Gramas (gr)|cm³=Centímetros cúbicos (cm³)"),
            F("MsgDefault","Mensagem padrão",section:"Mensagens de segurança"),F("MsgLvl1","Mensagem de nível 1",section:"Mensagens de segurança"),F("MsgLvl2","Mensagem de nível 2",section:"Mensagens de segurança"),F("MsgLvl3","Mensagem de nível 3",section:"Mensagens de segurança"),F("MsgLvl4","Mensagem de nível 4",section:"Mensagens de segurança"),F("MsgLvl5","Mensagem de nível 5",section:"Mensagens de segurança")],true,false),
        new("tabPage2","Planejado","CONFIG_PLANNING","IdConfigPlanning","IdConfigPlanning",[
            F("Quotidiennement","Diariamente","days",true),F("Hebdo","Semanalmente","day",true),F("DeuxHebdo","Duas vezes por semana","two-days",true),F("Mensuel_Annuel","Dia mensal / anual","day",true),F("WeekMensuel_Annuel","Semana mensal / anual","text",true,options:"0=Primeira|1=Segunda|2=Terceira|3=Quarta|4=Última")],true,false),
        new("tabPage3","Usuários","USERS","UserID","Login",[F("Login","Login",r:true,maxLength:200),F("UserName","Nome completo"),F("GroupesID","Perfil","integer",true,reference:"GROUPES"),F("Status","Situação",r:true,options:"ACTIVATED=Ativo|DISABLED=Desativado"),F("Password","Nova senha (em branco: manter)","password")],Status:"Status"),
        new("Groupes","Grupos","GROUPES","GroupeID","GroupeName",[F("GroupeName","Nome do perfil",r:true),..RightNames.Select(n=>F(n,RightLabel(n),"boolean",section:RightSection(n)))],Create:false),
        new("tabGreaseUser","Lubrificadores","LUBRICATOR","IdLubricator","LubricatorName",[F("LubricatorName","Nome",r:true),F("RFID","RFID (gerado automaticamente)","readonly"),F("Status","Situação",r:true,options:"ACTIVATED=Ativo|DISABLED=Desativado")],Status:"Status"),
        new("tabPage4","Lubrificantes","LUBRICANTS","LubricantID","LubricantName",[F("LubricantName","Nome",r:true),F("LubricantDensity","Densidade (g/cm³)","decimal",true),F("LubricantStatus","Situação",r:true,options:"ACTIVATED=Ativo|DISABLED=Desativado")],Status:"LubricantStatus"),
        new("tabPage5","Tipos de componente / ponto","NIPPLES","NumNipple","ImgPath",[F("ImgPath","Imagem do tipo",r:true)]),
        new("tabPage6","Módulos","MODULE","IdModule","ModuleName",[F("ModuleName","Nome",r:true),F("IdLubrifiant","Lubrificante","integer",true,reference:"LUBRICANTS"),F("NumSerie","Número de série"),F("IncremGrease","Incremento de volume (valor bruto)","numeric-string",true,0,int.MaxValue),F("P0ref","ADC de pressão zero","numeric-string",true,0,int.MaxValue),F("PMAXref","ADC de pressão de referência","numeric-string",true,0,int.MaxValue),F("PMAX","Pressão de referência (valor bruto)","numeric-string",true,0,int.MaxValue),F("Statut","Situação",r:true,options:"ACTIVATED=Ativo|DISABLED=Desativado")],Status:"Statut"),
        new("tabPage7","Anomalias do relatório","ERROR_MSG","IdError","ErrorMsg",[F("ErrorMsg","Descrição da anomalia",r:true)])
    ];
    public static ConfigurationTab Get(string id)=>Tabs.FirstOrDefault(t=>t.Id==id)??throw new ApiError(404,"Aba de configuração não encontrada.");
    public static void DemandActiveAdministrator(Dictionary<string,List<JsonObject>> data)
    {
        foreach(var user in data["USERS"].Where(u=>u["Status"]?.ToString().Trim()=="ACTIVATED"))
        {
            var login=user["Login"]?.ToString();var group=user["GroupesID"]?.ToString();
            if(string.IsNullOrWhiteSpace(login)||login.Length>200||user["__credential"]?.ToString()==Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Array.Empty<byte>()))||data["USERS"].Count(u=>string.Equals(u["Login"]?.ToString().Trim(),login.Trim(),StringComparison.OrdinalIgnoreCase))!=1)continue;
            var rights=data["USER_RIGHT"].Where(r=>r["GroupesID"]?.ToString()==group).ToList();
            if(data["GROUPES"].Any(g=>g["GroupeID"]?.ToString()==group)&&rights.Count==1&&rights[0]["ConfigSite"]?.ToString()=="true"&&rights[0]["AdminPassword"]?.ToString()=="true")return;
        }
        throw new ApiError(409,"Preserve ao menos um usuário ativo com perfil administrativo válido, configuração e administração de senhas.");
    }
    public static decimal ConvertQuantity(decimal quantity,decimal density,string target)
    {
        if(quantity<0||density<=0||target is not ("gr" or "cm³"))throw new ApiError(400,"Quantidade, densidade ou unidade inválida para conversão.");
        try{var result=decimal.Round(target=="gr"?quantity*density:quantity/density,2,MidpointRounding.ToEven);if(result>9999999999999999.99m)throw new ApiError(400,"Quantidade convertida excede o limite decimal(18,2) do banco.");return result;}catch(OverflowException){throw new ApiError(400,"Quantidade fora do intervalo de conversão.");}
    }
    public static JsonObject Validate(ConfigurationTab tab,JsonObject values,bool create)
    {
        var result=new JsonObject();
        foreach(var pair in values)if(!tab.Fields.Any(f=>f.Name==pair.Key && f.Type!="readonly"))throw new ApiError(400,"Campo não permitido: "+pair.Key);
        foreach(var f in tab.Fields.Where(f=>f.Type!="readonly"))
        {
            if(!values.ContainsKey(f.Name)){if(f.Required)throw new ApiError(400,"Preencha: "+f.Label);continue;}
            var value=values[f.Name];var s=value?.ToString()??"";
            if(value is JsonObject or JsonArray)throw new ApiError(400,"Valor inválido: "+f.Label);
            if(f.Required && string.IsNullOrWhiteSpace(s))throw new ApiError(400,"Preencha: "+f.Label);
            if(f.Type=="boolean") {if(value is not JsonValue j || !j.TryGetValue<bool>(out var b))throw new ApiError(400,"Valor booleano inválido: "+f.Label);result[f.Name]=b;continue;}
            if(f.Type is "integer" or "numeric-string")
            {if(!long.TryParse(s,out var n)|| n<(f.Min??0)||n>(f.Max??int.MaxValue))throw new ApiError(400,"Valor inteiro fora do intervalo: "+f.Label);result[f.Name]=f.Type=="integer"?JsonValue.Create((int)n):JsonValue.Create(n.ToString());continue;}
            if(f.Type=="decimal") {if(!decimal.TryParse(s,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var d)||d<0.01m||d>9999||decimal.Round(d,2)!=d)throw new ApiError(400,"Densidade deve estar entre 0,01 e 9999, com no máximo duas casas decimais (limite do banco).");result[f.Name]=d;continue;}
            if(f.Type is "days" or "day" or "two-days")
            {var parts=s.Split(';');if(parts.Length==0 || parts.Distinct().Count()!=parts.Length ||parts.Any(p=>p.Length!=1||p[0]<'1'||p[0]>'7')||(f.Type=="day"&&parts.Length!=1)||(f.Type=="two-days"&&parts.Length!=2))throw new ApiError(400,"Selecione os dias válidos: "+f.Label);result[f.Name]=string.Join(';',parts.Order());continue;}
            if(value!=null&&(value is not JsonValue text||!text.TryGetValue<string>(out _)))throw new ApiError(400,"Informe um texto: "+f.Label);
            if(s.Length>f.MaxLength || s.Any(c=>char.IsControl(c)&&c!='\n'&&c!='\r'))throw new ApiError(400,"Texto inválido ou acima de "+f.MaxLength+" caracteres: "+f.Label);
            if(f.Options!=null&&!f.Options.Split('|').Any(p=>p.Split('=')[0]==s))throw new ApiError(400,"Opção inválida: "+f.Label);
            if(f.Type=="password"&&s.Length==0){if(create)throw new ApiError(400,"Informe uma senha para o novo usuário.");continue;}
            result[f.Name]=f.Type=="password"?s:s.Trim();
        }
        if(create&&tab.Table=="USERS"&&!result.ContainsKey("Password"))throw new ApiError(400,"Informe uma senha para o novo usuário.");
        return result;
    }
}
