using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

// Operational telemetry is separate from the validated HISTORY/download workflow.
// Route, names and RFID aliases are frozen at the start of an observation session.
sealed partial class RouteTracking(string directory)
{
    readonly SemaphoreSlim gate=new(1,1);
    readonly string systemId=LoadSystemId(directory);
    public string SystemId=>systemId;
    static string LoadSystemId(string directory){
        Directory.CreateDirectory(directory);var file=Path.Combine(directory,"system.json");
        if(!File.Exists(file)){var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";try{File.WriteAllText(temp,new JsonObject{["id"]=Guid.NewGuid().ToString("D")}.ToJsonString());try{File.Move(temp,file,false);}catch(IOException)when(File.Exists(file)){} }finally{if(File.Exists(temp))File.Delete(temp);}}
        var id=JsonNode.Parse(File.ReadAllText(file))?["id"]?.ToString();if(!Guid.TryParseExact(id,"D",out _))throw new InvalidDataException("Identidade do SLI inválida. Restaure RouteTracking/system.json; não gere outra identidade para os vínculos existentes.");return id!;
    }
    string FileName(string source,string id){if(source is not ("local" or "sqlserver")||!Guid.TryParse(id,out var guid))throw new ApiError(400,"Acompanhamento inválido.");return Path.Combine(directory,source,guid.ToString("D")+".json");}
    static int Int(JsonObject o,string key)=>WorkflowRules.Int(o,key);
    static string Text(JsonObject o,string key)=>WorkflowRules.Text(o,key);
    internal static bool IsActive(JsonObject row){var name=new[]{"MachineStatut","ComponentStatus","Statut","Status"}.FirstOrDefault(row.ContainsKey)??"Status";return !new[]{"DISABLED","CANCELLED"}.Contains(Text(row,name).Trim(),StringComparer.OrdinalIgnoreCase);}
    internal static bool IsActiveModule(JsonObject row)=>Text(row,"Statut").Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase);
    static string Normal(string text)=>text.Replace("-","").Trim().ToUpperInvariant();
    static readonly IComparer<string> Natural=Comparer<string>.Create((a,b)=>{
        var left=System.Text.RegularExpressions.Regex.Matches(a,@"\d+|\D+");var right=System.Text.RegularExpressions.Regex.Matches(b,@"\d+|\D+");
        for(var i=0;i<Math.Min(left.Count,right.Count);i++){var x=left[i].Value;var y=right[i].Value;int n;
            if(char.IsDigit(x[0])&&char.IsDigit(y[0])){x=x.TrimStart('0');y=y.TrimStart('0');n=x.Length.CompareTo(y.Length);if(n==0)n=string.CompareOrdinal(x,y);}
            else n=System.Globalization.CultureInfo.GetCultureInfo("pt-BR").CompareInfo.Compare(x,y,System.Globalization.CompareOptions.IgnoreCase);
            if(n!=0)return n;
        }return left.Count.CompareTo(right.Count);
    });
    async Task<JsonObject> Read(string source,string id){var file=FileName(source,id);if(!File.Exists(file))throw new ApiError(404,"Acompanhamento não encontrado.");var run=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();if(source=="sqlserver")run["enforceModuleRoute"]=true;if(run["systemId"]!=null&&Text(run,"systemId")!=systemId)throw new ApiError(409,"A rota pertence a outro sistema SLI. Confira a identidade do servidor.");return run;}
    async Task Save(string source,JsonObject run){var file=FileName(source,Text(run,"id"));Directory.CreateDirectory(Path.GetDirectoryName(file)!);var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";try{await File.WriteAllTextAsync(temp,run.ToJsonString());File.Move(temp,file,true);}finally{if(File.Exists(temp))File.Delete(temp);}}
    public async Task<JsonArray> List(string source,int? areaId=null){await gate.WaitAsync();try{var path=Path.Combine(directory,source);var rows=new JsonArray();if(Directory.Exists(path))foreach(var file in Directory.EnumerateFiles(path,"*.json").OrderByDescending(File.GetLastWriteTimeUtc)){
        var r=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();if(source=="sqlserver")r["enforceModuleRoute"]=true;var v=View(r);var events=v["events"]!.AsArray().OfType<JsonObject>().Where(e=>e["pointId"]!=null).ToDictionary(e=>Int(e,"pointId"));var points=v["points"]!.AsArray().OfType<JsonObject>().ToArray();var next=points.FirstOrDefault(p=>!events.TryGetValue(Int(p,"pointId"),out var e)||Text(e,"status")!="done");
        if(areaId.HasValue&&Int(v,"areaId")!=areaId)continue;
        rows.Add(new JsonObject{["id"]=Text(r,"id"),["name"]=Text(r,"name"),["serial"]=Text(r,"serial"),["areaId"]=Int(v,"areaId"),["areaName"]=Text(v,"areaName"),["moduleId"]=Int(r,"moduleId"),["moduleName"]=Text(r,"moduleName"),["systemId"]=systemId,["company"]=Text(r,"company"),["actor"]=Text(r,"actor"),["createdAt"]=Text(r,"createdAt"),["collector"]=v["collector"]?.DeepClone(),["lubricator"]=v["lubricator"]?.DeepClone(),["performingLubrication"]=v["performingLubrication"]?.DeepClone(),["moduleStatus"]=v["moduleStatus"]?.DeepClone(),["lastRecordLubricator"]=v["lastRecordLubricator"]?.DeepClone(),["location"]=v["location"]?.DeepClone(),["locationSharing"]=v["locationSharing"]?.DeepClone(),["done"]=points.Count(p=>events.TryGetValue(Int(p,"pointId"),out var e)&&Text(e,"status")=="done"),["total"]=points.Length,["nextEquipment"]=next?["equipment"]?.DeepClone(),["nextPoint"]=next?["name"]?.DeepClone()});if(rows.Count>=50)break;
    }return rows;}finally{gate.Release();}}
    public async Task<JsonObject> Start(Dictionary<string,List<JsonObject>> data,int planningId,int moduleId,string source,string actor,string company="Planta",int? areaId=null,Action<string>? authorize=null)
    {
        var plan=data["SCHEDULES"].SingleOrDefault(p=>Int(p,"PlanningID")==planningId&&IsActive(p))??throw new ApiError(409,"Selecione um planejamento ativo.");
        var module=data["MODULE"].SingleOrDefault(m=>Int(m,"IdModule")==moduleId&&IsActiveModule(m))??throw new ApiError(409,"Selecione um módulo ativo cadastrado.");
        var serial=module["NumSerie"]?.ToString().Trim()??"";
        if(!long.TryParse(serial,out var serialNumber)||serialNumber<=0||data["MODULE"].Count(m=>IsActiveModule(m)&&m["NumSerie"]?.ToString().Trim()==serial)!=1)throw new ApiError(409,"A série precisa identificar um único módulo ativo.");
        var groups=Text(plan,"GroupTransponderID");var ids=groups==""?[]:WorkflowRules.ParseIds(groups);
        var activeGroups=data["GROUP_TRANSPONDERS"].Where(g=>ids.Contains(Int(g,"NumGroupTransponder"))&&IsActive(g)).Select(g=>Int(g,"NumGroupTransponder")).ToHashSet();
        var points=new List<(JsonObject Point,JsonObject Equipment,JsonObject Area)>();
        foreach(var p in data["TRANSPONDERS"].Where(p=>IsActive(p)&&activeGroups.Contains(Int(p,"RoadsID")))){
            var c=data["COMPONENTS"].SingleOrDefault(c=>Int(c,"ComponentID")==Int(p,"ComponentID"));var m=c==null?null:data["MACHINERY"].SingleOrDefault(m=>Int(m,"MachineID")==Int(c,"MachineryID"));if(c!=null&&m!=null&&IsActive(c)&&IsActive(m))points.Add((p,c,m));
        }
        var areas=points.Select(p=>Int(p.Area,"MachineID")).Distinct().ToArray();
        if(!areaId.HasValue){if(areas.Length>1)throw new ApiError(409,"Este planejamento atende várias áreas. Selecione a área deste módulo para iniciar o acompanhamento.");if(areas.Length==1)areaId=areas[0];}
        var selectedArea=data["MACHINERY"].SingleOrDefault(a=>Int(a,"MachineID")==areaId&&IsActive(a));
        if(selectedArea==null)throw new ApiError(409,"Selecione uma área ativa da estrutura da planta.");
        points=points.Where(p=>Int(p.Area,"MachineID")==areaId).ToList();
        if(points.Count is <1 or >256)throw new ApiError(409,"O planejamento precisa conter de 1 a 256 pontos ativos. Este acompanhamento não envia carga ao módulo.");
        authorize?.Invoke(serial);
        var frozen=new JsonArray();foreach(var x in points.OrderBy(p=>Text(p.Area,"MachineName"),Natural).ThenBy(p=>Int(p.Area,"MachineID")).ThenBy(p=>Text(p.Equipment,"ComponentName"),Natural).ThenBy(p=>Int(p.Equipment,"ComponentID")).ThenBy(p=>Text(p.Point,"TransponderName"),Natural).ThenBy(p=>Int(p.Point,"TransponderID"))){
            var p=x.Point;frozen.Add(new JsonObject{["pointId"]=Int(p,"TransponderID"),["name"]=Text(p,"TransponderName"),["equipmentId"]=Int(x.Equipment,"ComponentID"),["equipment"]=Text(x.Equipment,"ComponentName"),["area"]=Text(x.Area,"MachineName"),["areaId"]=Int(x.Area,"MachineID"),["rfid"]=Text(p,"RFID"),["uuid"]=SqlReadStore.ModuleUuid("Point",Int(p,"TransponderID"),Text(p,"RFID")),["quantity"]=WorkflowRules.Number(p,"GreaseQuantity"),["unit"]=Text(p,"GreaseUnit"),["tolerance"]=WorkflowRules.Number(p,"GreaseTolerance")});
        }
        var run=new JsonObject{["id"]=Guid.NewGuid().ToString("D"),["company"]=company,["planningId"]=planningId,["name"]=Text(plan,"SchedulesName"),["plannedDate"]=Text(plan,"PlannedDate"),["moduleId"]=moduleId,["serial"]=serial,["actor"]=actor,["createdAt"]=DateTimeOffset.UtcNow.ToString("O"),["points"]=frozen,["baseline"]=null,["events"]=new JsonArray(),["seen"]=new JsonArray()};
        run["enforceModuleRoute"]=source=="sqlserver";run["systemId"]=systemId;run["moduleName"]=Text(module,"ModuleName");run["areaId"]=areaId;run["areaName"]=Text(selectedArea,"MachineName");
        await gate.WaitAsync();try{var path=Path.Combine(directory,source);if(Directory.Exists(path)&&Directory.EnumerateFiles(path,"*.json").Take(1000).Count()>=1000)throw new ApiError(409,"Limite de acompanhamentos atingido; solicite arquivamento ao administrador.");await Save(source,run);return View(run);}finally{gate.Release();}
    }
    static JsonNode? Canonical(JsonNode? n)=>n switch{JsonObject o=>new JsonObject(o.OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>KeyValuePair.Create(p.Key,Canonical(p.Value)))),JsonArray a=>new JsonArray(a.Select(Canonical).ToArray()),_=>n?.DeepClone()};
    static List<(string Id,JsonObject Record)> Fingerprints(JsonArray records){
        if(records.Count>10000)throw new ApiError(413,"Máximo de 10.000 registros por leitura.");var counts=new Dictionary<string,int>();var result=new List<(string,JsonObject)>();
        foreach(var n in records){if(n is not JsonObject row||row.ToJsonString().Length>8192||row["Tag"] is not JsonValue tag||!tag.TryGetValue<string>(out var text)||string.IsNullOrWhiteSpace(text)||text.Length>255)throw new ApiError(400,"Registro de execução inválido: Tag obrigatória.");
            Number(row,"Quantidade",true);var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical(row)!.ToJsonString())));var occurrence=counts.GetValueOrDefault(hash)+1;counts[hash]=occurrence;result.Add((hash+":"+occurrence,row));
        }return result;
    }
    static decimal Number(JsonObject row,string key,bool required=false){if(row[key] is null){if(required)throw new ApiError(400,"Quantidade não informada.");return 0;}if(!decimal.TryParse(row[key]!.ToString(),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var n)||n<0||n>1000000000)throw new ApiError(400,"Valor inválido: "+key);return n;}
    static string Device(JsonObject body){var id=Text(body,"deviceId");if(!Guid.TryParseExact(id,"D",out _))throw new ApiError(400,"Identificador do dispositivo inválido.");return id;}
    static bool Online(JsonObject? binding)=>binding!=null&&DateTimeOffset.TryParse(Text(binding,"lastSeenAt"),out var seen)&&seen>DateTimeOffset.UtcNow.AddSeconds(-60);
    async Task CheckOtherCollector(string source,JsonObject run,string device){
        var path=Path.Combine(directory,source);if(!Directory.Exists(path))return;
        foreach(var file in Directory.EnumerateFiles(path,"*.json")){
            if(Path.GetFileNameWithoutExtension(file)==Text(run,"id"))continue;
            var other=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();
            if(Text(other,"serial")==Text(run,"serial")&&Online(other["collector"] as JsonObject))
                throw new ApiError(409,"Este módulo já está em coleta em outro acompanhamento. Pause a coleta anterior e aguarde até 60 segundos.");
            if(other["collector"] is JsonObject collector&&Text(collector,"deviceId")==device&&Online(collector))
                throw new ApiError(409,"Este telefone já está vinculado a outro módulo em coleta. Interrompa o compartilhamento/coleta anterior e aguarde até 60 segundos para trocar.");
        }
    }
    void DemandCollector(JsonObject run,string source,string actor,string device,PhoneGrant? phone,bool required){
        var paired=phone?.Matches(systemId,source,View(run),device)==true;
        if(required&&!paired)throw new ApiError(403,"Telefone sem vínculo válido ou vínculo revogado. Entre novamente com o número vinculador gerado no computador.");
        if(Text(run,"actor")!=actor&&!paired)throw new ApiError(403,"Este operador não possui vínculo para coletar neste módulo.");
    }
    public async Task<JsonObject> Bind(string source,string id,string actor,JsonObject body,PhoneGrant? phone=null,string? operatorName=null){
        var device=Device(body);var name=Text(body,"deviceName").Trim();if(name.Length is <1 or >80)throw new ApiError(400,"Informe o nome do telefone ou computador (até 80 caracteres).");
        if(body["systemId"]!=null&&Text(body,"systemId")!=systemId)throw new ApiError(409,"Este vínculo pertence a outro sistema SLI. Abra o link gerado no computador correto.");
        await gate.WaitAsync();try{
            var run=await Read(source,id);
            if(body["areaId"]!=null&&body["areaId"]!.ToString()!=View(run)["areaId"]!.ToString())throw new ApiError(409,"O vínculo informado pertence a outra área. Abra a rota correta deste módulo.");
            var binding=run["collector"] as JsonObject;
            if(Online(binding)&&Text(binding!,"deviceId")!=device)throw new ApiError(409,"Outro dispositivo está coletando nesta rota. Pause nele e aguarde até 60 segundos para trocar.");
            await CheckOtherCollector(source,run,device);
            var requiresLocation=false;if(body["requiresLocation"]!=null&&(body["requiresLocation"] is not JsonValue flag||!flag.TryGetValue<bool>(out requiresLocation)))throw new ApiError(400,"Informe requiresLocation como verdadeiro ou falso.");
            requiresLocation|=phone!=null;DemandCollector(run,source,actor,device,phone,requiresLocation);
            var location=requiresLocation?ValidateLocation(body):null;
            run["collector"]=new JsonObject{["deviceId"]=device,["name"]=name,["actor"]=actor,["requiresLocation"]=requiresLocation,["lastSeenAt"]=DateTimeOffset.UtcNow.ToString("O")};
            run["collector"]!["operatorName"]=string.IsNullOrWhiteSpace(operatorName)?actor:operatorName;
            if(location!=null)ApplyLocation(run,device,location);
            else if(run["locationSharing"] is JsonObject sharing){sharing["active"]=false;sharing["stoppedAt"]=DateTimeOffset.UtcNow.ToString("O");}
            await Save(source,run);return View(run);
        }finally{gate.Release();}
    }
    public async Task<JsonObject> Ingest(string source,string id,string actor,JsonObject body,PhoneGrant? phone=null,List<JsonObject>? lubricators=null){
        var beginCollection=false;
        if(body["beginCollection"]!=null&&(body["beginCollection"] is not JsonValue begin||!begin.TryGetValue<bool>(out beginCollection)))throw new ApiError(400,"Informe beginCollection como verdadeiro ou falso.");
        if(body["records"] is not JsonArray records)throw new ApiError(400,"Informe os registros recebidos do módulo.");ModuleTestRecords.DemandProduction(records);var incoming=Fingerprints(records);
        await gate.WaitAsync();try{var run=await Read(source,id);
            var device=Device(body);var binding=run["collector"] as JsonObject;
            if(binding==null||Text(binding,"deviceId")!=device)throw new ApiError(409,"Vincule este dispositivo à rota antes de enviar registros.");
            DemandCollector(run,source,actor,device,phone,binding["requiresLocation"]?.GetValue<bool>()==true);
            await CheckOtherCollector(source,run,device);
            if(binding["requiresLocation"]?.GetValue<bool>()==true&&!FreshLocation(run,device))throw new ApiError(409,"Compartilhamento da localização interrompido ou desatualizado. Autorize o GPS novamente para coletar.");
            if(body["serial"] is not null&&body["serial"]!.ToString()!=Text(run,"serial"))throw new ApiError(409,"A série lida não corresponde ao módulo associado.");
            ApplyModuleRoute(run,body);
            run["serialVerified"]=body["serial"] is not null;
            run["collectorDiagnostic"]=null;
            var events=run["events"]!.AsArray();var seen=run["seen"]!.AsArray();var known=seen.Select(n=>n!.ToString()).ToHashSet();
            if(run["baseline"] is null){run["baseline"]=DateTimeOffset.UtcNow.ToString("O");foreach(var item in incoming)seen.Add(item.Id);run["baselineCount"]=incoming.Count;run["lastReadCount"]=incoming.Count;}
            else{
                // With no firmware event ID, shrinking/replacing the register buffer is ambiguous.
                var incomingIds=incoming.Select(i=>i.Id).ToHashSet();var baseline=Int(run,"baselineCount");if(incoming.Count<Int(run,"lastReadCount")||seen.Any(n=>!incomingIds.Contains(n!.ToString())))throw new ApiError(409,"A memória de registros mudou ou foi limpa. Coleta interrompida: inicie outro acompanhamento para não atribuir dados incorretamente.");
                foreach(var item in incoming.Where(i=>!known.Contains(i.Id))){if(events.Count>=10000)throw new ApiError(413,"Limite de eventos deste acompanhamento atingido.");var tag=Normal(item.Record["Tag"]!.ToString());var candidates=run["points"]!.AsArray().OfType<JsonObject>().Where(p=>Normal(Text(p,"rfid"))==tag||Normal(Text(p,"uuid"))==tag).ToArray();var point=candidates.Length==1?candidates[0]:null;var qty=Number(item.Record,"Quantidade",true);var nominal=point==null?0:Number(point,"quantity");var tolerance=point==null?0:Number(point,"tolerance");tolerance=tolerance>0&&tolerance<nominal?tolerance:0;var status=point==null?"unmatched":qty>0&&Math.Abs(qty-nominal)<=tolerance?"done":"issue";
                    events.Add(new JsonObject{["id"]=item.Id,["pointId"]=point?["pointId"]?.DeepClone(),["status"]=status,["receivedAt"]=DateTimeOffset.UtcNow.ToString("O"),["tag"]=item.Record["Tag"]!.DeepClone(),["quantity"]=qty,["pressure"]=Number(item.Record,"Pressao Maxima"),["operator"]=item.Record["Usuario"]?.ToString()??"",["raw"]=item.Record.DeepClone()});seen.Add(item.Id);known.Add(item.Id);
                }run["lastReadCount"]=incoming.Count;
            }
            ApplyModuleStatus(run,body,lubricators);
            run["lastCollectedAt"]=DateTimeOffset.UtcNow.ToString("O");
            var moduleUser=events.OfType<JsonObject>().LastOrDefault()?["operator"]?.ToString();
            if(string.IsNullOrWhiteSpace(moduleUser)){var users=incoming.Select(i=>i.Record["Usuario"]?.ToString().Trim()??"").Where(u=>u!="").Distinct().ToArray();moduleUser=users.Length==1?users[0]:null;}
            run["moduleLubricator"]=null;
            if(!string.IsNullOrWhiteSpace(moduleUser)){
                var normal=SqlReadStore.ModuleNormalize(moduleUser);
                var matches=(lubricators??[]).Where(l=>{var rfid=SqlReadStore.ModuleNormalize(Text(l,"RFID"));return rfid!=""&&(normal==rfid||normal.EndsWith(rfid,StringComparison.Ordinal))||SqlReadStore.ModuleNormalize(SqlReadStore.ModuleUuid("User",Int(l,"IdLubricator"),Text(l,"RFID")))==normal||Text(l,"LubricatorName").Equals(moduleUser,StringComparison.OrdinalIgnoreCase);}).ToArray();
                run["moduleLubricator"]=matches.Length==1?Text(matches[0],"LubricatorName"):moduleUser;
                run["moduleLubricatorSource"]="module:Usuario";
            }
            // O vínculo/GPS não inicia a coleta: somente uma leitura válida sincronizada.
            if(beginCollection)run["collectionStartedAt"]??=run["lastCollectedAt"]!.DeepClone();
            run["collectionActive"]=true;
            binding["lastSeenAt"]=run["lastCollectedAt"]!.DeepClone();await Save(source,run);return View(run);
        }finally{gate.Release();}
    }
    public async Task DetachPhone(string source,int moduleId){
        await gate.WaitAsync();try{
            var folder=Path.Combine(directory,source);if(!Directory.Exists(folder))return;
            foreach(var file in Directory.EnumerateFiles(folder,"*.json")){
                var row=JsonNode.Parse(await File.ReadAllTextAsync(file))!.AsObject();
                if(Int(row,"moduleId")!=moduleId)continue;
                if(row["locationSharing"] is JsonObject sharing){sharing["active"]=false;sharing["stoppedAt"]=DateTimeOffset.UtcNow.ToString("O");}
                if(row["collector"] is JsonObject collector)collector["lastSeenAt"]=DateTimeOffset.MinValue.ToString("O");
                await Save(source,row);
            }
        }finally{gate.Release();}
    }
    public async Task<JsonObject> Get(string source,string id){await gate.WaitAsync();try{return View(await Read(source,id));}finally{gate.Release();}}
    public async Task<JsonObject> Pause(string source,string id,string actor,JsonObject body,PhoneGrant? phone=null){await gate.WaitAsync();try{var run=await Read(source,id);var device=Device(body);var collector=run["collector"] as JsonObject;if(collector==null||Text(collector,"deviceId")!=device)throw new ApiError(409,"Dispositivo não vinculado a esta coleta.");DemandCollector(run,source,actor,device,phone,collector["requiresLocation"]?.GetValue<bool>()==true);run["collectionActive"]=false;await Save(source,run);return View(run);}finally{gate.Release();}}
    JsonObject View(JsonObject run){
        var plannedCount=run["points"]!.AsArray().Count;run=ScopeRun(run);
        if(run["systemId"]!=null&&Text(run,"systemId")!=systemId)throw new ApiError(409,"A rota pertence a outro sistema SLI; confira a identidade e a origem dos dados.");
        var view=new JsonObject(run.Where(p=>p.Key is not ("seen" or "events" or "locations" or "liveModuleStatus")).Select(p=>KeyValuePair.Create(p.Key,p.Value?.DeepClone())));var all=run["events"]!.AsArray().OfType<JsonObject>().ToArray();
        view["systemId"]=systemId;
        if(run["enforceModuleRoute"]?.GetValue<bool>()==true){var scope=run["confirmedModuleRoute"] as JsonObject;var count=(scope?["pointUuids"] as JsonArray)?.Count??0;view["moduleRoute"]=new JsonObject{["state"]=scope==null?"unverified":"confirmed",["total"]=count,["matchedCount"]=run["points"]!.AsArray().Count,["unmatchedCount"]=count-run["points"]!.AsArray().Count,["collectedAt"]=scope?["collectedAt"]?.DeepClone(),["source"]="module:getdatas.api?route"};view["plannedPointCount"]=plannedCount;view.Remove("confirmedModuleRoute");}
        if(view["areaId"]==null){var areas=run["points"]!.AsArray().OfType<JsonObject>().GroupBy(p=>Int(p,"areaId")).ToArray();view["areaId"]=areas.Length==1?areas[0].Key:0;view["areaName"]=areas.Length==1?Text(areas[0].First(),"area"):"Várias áreas (acompanhamento anterior)";}
        if(view["collector"] is JsonObject binding){binding.Remove("deviceId");binding["online"]=Online(run["collector"] as JsonObject);}
        if(view["locationSharing"] is JsonObject sharing){sharing.Remove("deviceId");sharing["live"]=FreshLocation(run,Text(run["collector"]?.AsObject()??new JsonObject(),"deviceId"));}
        view["locationTrail"]=new JsonArray((run["locations"] as JsonArray??new JsonArray()).TakeLast(300).Select(p=>p?.DeepClone()).ToArray());
        view["eventCount"]=all.Length;view["unmatchedCount"]=all.Count(e=>e["pointId"] is null);
        var live=ModuleStatusView(run);view["moduleStatus"]=live;
        view["lastRecordLubricator"]=run["moduleLubricator"]?.DeepClone();
        view["lubricator"]=live["userName"]?.DeepClone();
        view["performingLubrication"]=live["fresh"]!.GetValue<bool>()?JsonValue.Create(live["state"]!.ToString()=="lubricating"):null;
        var latest=all.Where(e=>e["pointId"] is not null).GroupBy(e=>Int(e,"pointId")).Select(g=>g.Last()).ToHashSet();
        var unmatched=all.Where(e=>e["pointId"] is null).TakeLast(20).ToHashSet();var compact=new JsonArray();foreach(var e in all.Where(e=>latest.Contains(e)||unmatched.Contains(e))){var item=(JsonObject)e.DeepClone();item.Remove("raw");compact.Add(item);}view["timing"]=RouteTiming.Build(run,compact);view["events"]=compact;return view;
    }
}
