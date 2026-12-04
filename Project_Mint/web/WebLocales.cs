using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

sealed record LocaleEntry(string File,string Key,string Pt,string En,string Fr);
sealed class WebLocales(string contentRoot)
{
    readonly string file=Path.Combine(contentRoot,"App_Data","web-locales.json");readonly SemaphoreSlim gate=new(1,1);
    public List<LocaleEntry> Entries(bool includeOverrides=true)
    {
        var result=new List<LocaleEntry>();var root=Path.GetFullPath(Path.Combine(contentRoot,".."));
        Dictionary<string,string> Read(string path)=>File.Exists(path)?XDocument.Load(path).Root!.Elements("data").Where(e=>e.Attribute("type")==null&&e.Attribute("mimetype")==null&&((string?)e.Element("value"))?.Length<=4000).ToDictionary(e=>(string)e.Attribute("name")!,e=>(string?)e.Element("value")??""):new();
        foreach(var path in Directory.GetFiles(root,"*.pt.resx").Order()){
            var name=Path.GetFileName(path)[..^8];var pt=Read(path);var en=Read(Path.Combine(root,name+".en.resx"));var fr=Read(Path.Combine(root,name+".fr.resx"));
            foreach(var p in pt)if(!string.IsNullOrWhiteSpace(p.Value))result.Add(new(name,p.Key,p.Value,en.GetValueOrDefault(p.Key,p.Value),fr.GetValueOrDefault(p.Key,p.Value)));
        }
        foreach(var line in Common.Split('\n',StringSplitOptions.RemoveEmptyEntries)){
            var p=line.Trim().Split('|');if(p.Length==3)result.Add(new("Web",p[0],p[0],p[1],p[2]));
        }
        if(includeOverrides&&File.Exists(file)){
            var overrides=JsonSerializer.Deserialize<List<LocaleEntry>>(File.ReadAllText(file))??[];var map=overrides.ToDictionary(e=>e.File+"/"+e.Key);
            result=result.Select(e=>map.GetValueOrDefault(e.File+"/"+e.Key,e)).ToList();
        }
        return result;
    }
    public string Version()=> '"'+Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(Entries())))+'"';
    public object Catalog()=>new{version=Version(),entries=Entries()};
    public object Dictionary(string language)
    {
        var lang=language.ToLowerInvariant();var code=lang.StartsWith("fr")?"fr-FR":lang.StartsWith("en")?"en-US":"pt-BR";
        var originals=Entries(false).ToDictionary(e=>e.File+"/"+e.Key,e=>e.Pt);var map=new Dictionary<string,string>();foreach(var e in Entries()){var source=originals[e.File+"/"+e.Key];if(!map.ContainsKey(source)||e.File=="Web")map[source]=code=="fr-FR"?e.Fr:code=="en-US"?e.En:e.Pt;}
        return new{language=code,messages=map};
    }
    public async Task Save(JsonArray array,string? expected)
    {
        if(expected==null)throw new ApiError(428,"Atualize o catálogo de traduções.");if(array.Count>30000)throw new ApiError(413,"Catálogo de traduções muito grande.");await gate.WaitAsync();try{
            if(expected!=Version())throw new ApiError(412,"Traduções alteradas em outra sessão.");var known=Entries().Select(e=>e.File+"/"+e.Key).ToHashSet();var rows=new List<LocaleEntry>();var seen=new HashSet<string>();
            foreach(var node in array){var entry=node?.Deserialize<LocaleEntry>(new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new ApiError(400,"Tradução inválida.");var key=entry.File+"/"+entry.Key;if(!known.Contains(key)||!seen.Add(key)||new[]{entry.Pt,entry.En,entry.Fr}.Any(t=>t==null||t.Length>4000||t.Any(c=>char.IsControl(c)&&c!='\n'&&c!='\r'&&c!='\t')))throw new ApiError(400,"Chave, texto ou tradução repetida inválida.");rows.Add(entry);}
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);if(File.Exists(file)){var history=Path.Combine(contentRoot,"App_Data","LocaleHistory");Directory.CreateDirectory(history);File.Copy(file,Path.Combine(history,Guid.NewGuid().ToString("N")+".json"));}var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(rows));File.Move(temp,file,true);
        }finally{gate.Release();}
    }
    const string Common="""
    F2 · Configuração|F2 · Configuration|F2 · Configuration
    Geral|General|Général
    Planejado|Planning defaults|Planification
    Usuários|Users|Utilisateurs
    Grupos|Groups|Groupes
    Lubrificadores|Lubricators|Graisseurs
    Lubrificantes|Lubricants|Lubrifiants
    Tipos de componente / ponto|Component / point types|Types de composant / point
    Módulos|Modules|Modules
    Anomalias do relatório|Report anomalies|Anomalies du rapport
    Dados|Details|Données
    Preferências do sistema|System preferences|Préférences du système
    Nome da planta|Plant name|Nom du site
    Idioma|Language|Langue
    Desconexão automática (segundos)|Automatic logout (seconds)|Déconnexion automatique (secondes)
    Tempo limite do módulo|Module timeout|Délai du module
    Registrar log|Enable activity log|Activer le journal
    Pasta de log do desktop|Log folder on server|Dossier du journal sur serveur
    Pasta de log no servidor|Log folder on server|Dossier du journal sur serveur
    Visão geral|Overview|Vue d'ensemble
    Sair|Sign out|Déconnexion
    Pesquisar|Search|Rechercher
    Nova senha (em branco: manter)|New password (blank: keep current)|Nouveau mot de passe (vide : conserver)
    Repita a nova senha|Repeat new password|Répéter le nouveau mot de passe
    A sessão será encerrada em 10 segundos.|Your session will end in 10 seconds.|Votre session se terminera dans 10 secondes.
    Exibir mensagens de segurança em|Display safety messages at|Afficher les messages de sécurité au niveau
    Transferir todos os dados|Transfer all data|Transférer toutes les données
    Unidade padrão|Default unit|Unité par défaut
    Mensagens de segurança|Safety messages|Messages de sécurité
    Mensagem padrão|Default message|Message par défaut
    Mensagem de nível 1|Level 1 message|Message niveau 1
    Mensagem de nível 2|Level 2 message|Message niveau 2
    Mensagem de nível 3|Level 3 message|Message niveau 3
    Mensagem de nível 4|Level 4 message|Message niveau 4
    Mensagem de nível 5|Level 5 message|Message niveau 5
    Nome completo|Full name|Nom complet
    Perfil|Profile|Profil
    Situação|Status|État
    Nome do perfil|Profile name|Nom du profil
    Configuração da planta|Plant configuration|Configuration du site
    Administração|Administration|Administration
    Planejamento|Planning|Planification
    Relatórios|Reports|Rapports
    Nome|Name|Nom
    Densidade (g/cm³)|Density (g/cm³)|Densité (g/cm³)
    Imagem do tipo|Type image|Image du type
    Número de série|Serial number|Numéro de série
    Incremento de volume (valor bruto)|Volume increment (raw)|Incrément de volume (brut)
    ADC de pressão zero|Zero-pressure ADC|ADC pression zéro
    ADC de pressão de referência|Reference-pressure ADC|ADC pression de référence
    Pressão de referência (valor bruto)|Reference pressure (raw)|Pression de référence (brute)
    Descrição da anomalia|Anomaly description|Description de l'anomalie
    Novo registro|New record|Nouvel enregistrement
    Salvar alterações|Save changes|Enregistrer les modifications
    Adicionar|Add|Ajouter
    + Adicionar|+ Add|+ Ajouter
    Recarregar / cancelar|Reload / cancel|Recharger / annuler
    Desativar|Disable|Désactiver
    Desativado|Disabled|Désactivé
    Remover|Remove|Supprimer
    Cancelar|Cancel|Annuler
    Permitir todos|Allow all|Tout autoriser
    Negar todos|Deny all|Tout refuser
    Converter quantidades…|Convert quantities…|Convertir les quantités…
    Substituir por novo…|Replace with new…|Remplacer par un nouveau…
    Revisei os dados e confirmo esta alteração.|I reviewed the data and confirm this change.|J'ai vérifié les données et je confirme cette modification.
    Nenhum registro cadastrado.|No records yet.|Aucun enregistrement.
    Nenhum registro encontrado.|No records found.|Aucun enregistrement trouvé.
    Diariamente|Daily|Quotidien
    Semanalmente|Weekly|Hebdomadaire
    Duas vezes por semana|Twice a week|Deux fois par semaine
    Dia mensal / anual|Monthly / yearly weekday|Jour mensuel / annuel
    Semana mensal / anual|Monthly / yearly week|Semaine mensuelle / annuelle
    Segunda-feira|Monday|Lundi
    Terça-feira|Tuesday|Mardi
    Quarta-feira|Wednesday|Mercredi
    Quinta-feira|Thursday|Jeudi
    Sexta-feira|Friday|Vendredi
    Sábado|Saturday|Samedi
    Domingo|Sunday|Dimanche
    Ativo|Active|Actif
    Primeira|First|Première
    Segunda|Second|Deuxième
    Terceira|Third|Troisième
    Quarta|Fourth|Quatrième
    Última|Last|Dernière
    Detectar IP / testar conexão|Test module connection|Tester la connexion au module
    Ler número de série|Read serial number|Lire le numéro de série
    Enviar firmware OTA|Upload OTA firmware|Envoyer le micrologiciel OTA
    Reiniciar módulo|Reboot module|Redémarrer le module
    Depuração / traduções|Debug / translations|Débogage / traductions
    Exportar JSON|Export JSON|Exporter JSON
    Permanecer conectado|Stay signed in|Rester connecté
    Sessão inativa|Inactive session|Session inactive
    """;
}
