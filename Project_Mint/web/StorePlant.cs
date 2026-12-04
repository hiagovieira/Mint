using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

sealed partial class DemoStore
{
    internal static string PlantVersion(Dictionary<string,List<JsonObject>> snapshot)=>"\""+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(snapshot))))+"\"";
    public async Task<object> PlantSnapshot(Func<string,bool> allowed)
    {
        await gate.WaitAsync();
        try{
            var names=new[]{"MACHINERY","COMPONENTS","TRANSPONDERS"};
            if(names.Any(n=>allowed(n)&&data[n].Count>50000))throw new ApiError(413,"Árvore excede 50.000 registros por nível.");
            return new{company="Planta local",source="local",version=PlantVersion(data),
                tables=names.ToDictionary(n=>n,n=>allowed(n)?data[n].Select(r=>r.DeepClone()).ToArray():[]),
                blocks=names.All(allowed)?data["__plant"].Select(r=>new{child=Id(r,"Child").ToString(),parent=Id(r,"Parent").ToString()}).ToArray():[],
                groups=allowed("GROUP_TRANSPONDERS")?data["GROUP_TRANSPONDERS"].Select(r=>r.DeepClone()).ToArray():[],
                restricted=names.Where(n=>!allowed(n)).ToArray()};
        }finally{gate.Release();}
    }
    static void ValidatePlantLinks(Dictionary<string,List<JsonObject>> state)
    {
        var seen=new HashSet<int>();
        foreach(var link in state["__plant"]){
            if(link.Count!=2 || link["Child"] is not JsonValue childValue || !childValue.TryGetValue<int>(out var childId) || childId<=0
                || link["Parent"] is not JsonValue parentValue || !parentValue.TryGetValue<int>(out var parentId) || parentId is 0 or <-1)
                throw new ApiError(409,"Metadados de bloco inválidos.");
            var id=Id(link,"Child");var parent=Id(link,"Parent");
            var child=state["TRANSPONDERS"].SingleOrDefault(p=>Id(p,"TransponderID")==id);
            if(child is null || !seen.Add(id) || WorkflowRules.Int(child,"PointType")!=2)throw new ApiError(409,"Vínculo de bloco inválido ou repetido.");
            if(parent==-1)continue;
            var root=state["TRANSPONDERS"].SingleOrDefault(p=>Id(p,"TransponderID")==parent);
            if(root is null || id==parent || !state["__plant"].Any(l=>Id(l,"Child")==parent && Id(l,"Parent")==-1)
                || WorkflowRules.Int(child,"ComponentID")!=WorkflowRules.Int(root,"ComponentID")
                || WorkflowRules.Int(child,"LubricantsID")!=WorkflowRules.Int(root,"LubricantsID")
                || WorkflowRules.Text(child,"MachineStatus")!=WorkflowRules.Text(root,"MachineStatus"))
                throw new ApiError(409,"Filho do bloco exige mesmo equipamento, lubrificante e estado do pai.");
        }
        var owners=state["__plant"].Where(l=>Id(l,"Parent")>0).ToDictionary(l=>Id(l,"Child"),l=>Id(l,"Parent"));
        foreach(var group in state["TRANSPONDERS"].Where(p=>!string.IsNullOrWhiteSpace(WorkflowRules.Text(p,"RFID"))).GroupBy(p=>WorkflowRules.Text(p,"RFID")))
            if(group.Select(p=>owners.GetValueOrDefault(Id(p,"TransponderID"),Id(p,"TransponderID"))).Distinct().Count()>1)throw new ApiError(409,"RFID compartilhado fora do mesmo bloco.");
    }
    public async Task<object> PlantAction(JsonObject request,string version)
    {
        if(request.Any(p=>!new[]{"action","entity","id","parentId","parentEntity","values","cascade","items"}.Contains(p.Key)))throw new ApiError(400,"Campo desconhecido na ação da árvore.");
        var action=WorkflowRules.Text(request,"action");var entity=WorkflowRules.Text(request,"entity");
        if(!new[]{"MACHINERY","COMPONENTS","TRANSPONDERS","GROUP_TRANSPONDERS"}.Contains(entity))throw new ApiError(400,"Tipo de nó inválido.");
        var schema=Schema.Get(entity);var id=WorkflowRules.Int(request,"id");
        var parentId=WorkflowRules.Int(request,"parentId");var parentEntity=WorkflowRules.Text(request,"parentEntity");
        await gate.WaitAsync();var original=data;
        try{
            if(string.IsNullOrWhiteSpace(version))throw new ApiError(428,"Atualize a árvore antes de alterar.");
            if(version!=PlantVersion(data))throw new ApiError(412,"A planta foi alterada por outra sessão. Atualize a árvore.");
            var next=data.ToDictionary(p=>p.Key,p=>p.Value.Select(r=>(JsonObject)r.DeepClone()).ToList());data=next;
            JsonObject Find(string type,int key)=>next[type].SingleOrDefault(r=>Id(r,Schema.Get(type).IdField)==key)??throw new ApiError(404,"Nó não encontrado.");
            bool Root(int key)=>next["__plant"].Any(l=>Id(l,"Child")==key && Id(l,"Parent")==-1);
            void Link(int child,int parent)=>next["__plant"].Add(new JsonObject{["Child"]=child,["Parent"]=parent});
            int NextId(string type)=>checked(next[type].Select(r=>Id(r,Schema.Get(type).IdField)).DefaultIfEmpty(0).Max()+1);
            JsonObject? target=null;
            if(action is "create" or "create-batch" or "copy"){
                if(entity=="COMPONENTS"){
                    if(parentEntity!="MACHINERY")throw new ApiError(400,"Equipamento exige uma linha/seção de destino.");target=Find(parentEntity,parentId);
                }else if(entity=="TRANSPONDERS"){
                    if(parentEntity is not ("COMPONENTS" or "TRANSPONDERS"))throw new ApiError(400,"Ponto exige equipamento ou bloco de destino.");
                    target=Find(parentEntity,parentId);if(parentEntity=="TRANSPONDERS"&&!Root(parentId))throw new ApiError(400,"Destino não é um bloco pai.");
                }else if(parentId!=0)throw new ApiError(400,"Linha/seção deve ficar na raiz da planta.");
                if(target is not null && !WorkflowRules.Active(target))throw new ApiError(409,"Destino desativado.");
            }
            var changed=new List<JsonObject>();
            JsonObject Add(string type,JsonObject input,int? blockParent=null){if(changed.Count>=5000)throw new ApiError(413,"Operação excede 5.000 registros.");var e=Schema.Get(type);input.Remove(e.IdField);var key=NextId(type);if(blockParent is not null)Link(key,blockParent.Value);var row=Validate(e,input,key);next[type].Add(row);changed.Add(row);return row;}
            void Place(JsonObject point){
                point["ComponentID"]=parentEntity=="TRANSPONDERS"?WorkflowRules.Int(target!,"ComponentID"):parentId;
                point["RoadsID"]=null;
                if(parentEntity=="TRANSPONDERS"){
                    point["PointType"]=2;point["LubricantsID"]=target!["LubricantsID"]?.DeepClone();
                    point["MachineStatus"]=target["MachineStatus"]?.DeepClone();
                    point["RFID"]=target["RFID"]?.DeepClone();
                    foreach(var field in new[]{"DrawingNumber","NippleRef","FirstFilling"})if(point[field] is null)point[field]=target[field]?.DeepClone();
                }
            }
            if(action=="create-batch"){
                if(entity!="TRANSPONDERS"||parentEntity!="TRANSPONDERS"||!Root(parentId))throw new ApiError(400,"O lote exige um bloco pai.");
                var items=request["items"] as JsonArray??throw new ApiError(400,"Informe os pontos do lote.");
                if(items.Count is <1 or >256)throw new ApiError(400,"Informe de 1 a 256 pontos por lote.");
                foreach(var entry in items){
                    var input=entry is JsonObject obj?(JsonObject)obj.DeepClone():throw new ApiError(400,"Ponto do lote invalido.");
                    Place(input);input["Status"]="ACTIVATED";
                    var row=Add(entity,input,parentId);id=Id(row,schema.IdField);WorkflowRules.Apply(next,entity,row);
                }
            }else if(action is "create" or "edit"){
                var input=request["values"] as JsonObject??throw new ApiError(400,"Informe os campos do cadastro.");input=(JsonObject)input.DeepClone();
                if(action=="create"){
                    if(entity=="COMPONENTS")input["MachineryID"]=parentId;
                    if(entity=="TRANSPONDERS")Place(input);
                    var row=Add(entity,input,entity=="TRANSPONDERS"&&WorkflowRules.Int(input,"PointType")==2?parentEntity=="TRANSPONDERS"?parentId:-1:null);id=Id(row,schema.IdField);
                }else{
                    var old=Find(entity,id);
                    if(entity=="TRANSPONDERS" && next["__plant"].Any(l=>Id(l,"Child")==id) && WorkflowRules.Int(input,"PointType")!=2)
                        throw new ApiError(409,"Desvincule o ponto antes de mudar seu tipo.");
                    var row=Validate(schema,input,id);next[entity][next[entity].IndexOf(old)]=row;changed.Add(row);
                }
                WorkflowRules.Apply(next,entity,Find(entity,id));
            }else if(action=="copy"){
                if(entity is "MACHINERY" or "GROUP_TRANSPONDERS")throw new ApiError(400,"O legado não copia linhas/seções por arraste.");
                var source=(JsonObject)Find(entity,id).DeepClone();var sourceId=id;
                JsonObject ClonePoint(JsonObject old,int component,int type){
                    var copy=(JsonObject)old.DeepClone();copy["ComponentID"]=component;copy["PointType"]=type;copy["RFID"]=null;
                    copy["RoadsID"]=null;copy["CreationDate"]=DateTime.Today.ToString("yyyy-MM-dd");copy["LastLubricationDate"]=null;
                    return copy;
                }
                if(entity=="COMPONENTS"){
                    source["MachineryID"]=parentId;source["ComponentName"]=WorkflowRules.Text(source,"ComponentName")+" (cópia)";
                    var copy=Add(entity,source);id=Id(copy,schema.IdField);var map=new Dictionary<int,int>();
                    foreach(var point in original["TRANSPONDERS"].Where(p=>WorkflowRules.Int(p,"ComponentID")==sourceId)){
                        var p=Add("TRANSPONDERS",ClonePoint(point,id,WorkflowRules.Int(point,"PointType")==2?2:1));map[Id(point,"TransponderID")]=Id(p,"TransponderID");
                    }
                    foreach(var link in original["__plant"].Where(l=>map.ContainsKey(Id(l,"Child"))))Link(map[Id(link,"Child")],Id(link,"Parent")==-1?-1:map[Id(link,"Parent")]);
                }else{
                    var isBlock=Root(sourceId);if(isBlock && parentEntity!="COMPONENTS")throw new ApiError(400,"Bloco só pode ser copiado para equipamento.");
                    var copy=ClonePoint(source,parentEntity=="TRANSPONDERS"?WorkflowRules.Int(target!,"ComponentID"):parentId,isBlock||parentEntity=="TRANSPONDERS"?2:1);
                    if(parentEntity=="TRANSPONDERS" && (WorkflowRules.Int(source,"ComponentID")!=WorkflowRules.Int(target!,"ComponentID")||WorkflowRules.Int(source,"LubricantsID")!=WorkflowRules.Int(target!,"LubricantsID")||WorkflowRules.Text(source,"MachineStatus")!=WorkflowRules.Text(target!,"MachineStatus")))
                        throw new ApiError(409,"Ponto incompatível com equipamento, lubrificante ou estado do bloco.");
                    copy["TransponderName"]=WorkflowRules.Text(copy,"TransponderName")+" (cópia)";var added=Add(entity,copy);id=Id(added,schema.IdField);
                    if(isBlock){Link(id,-1);foreach(var child in original["__plant"].Where(l=>Id(l,"Parent")==sourceId)){
                        var input=ClonePoint(Find(entity,Id(child,"Child")),parentId,2);input["TransponderName"]=WorkflowRules.Text(input,"TransponderName")+" (bloco #"+id+")";
                        var point=Add(entity,input);Link(Id(point,schema.IdField),id);
                    }}else if(parentEntity=="TRANSPONDERS")Link(id,parentId);
                }
                foreach(var row in changed.Where(r=>r.ContainsKey("TransponderID")))WorkflowRules.Apply(next,"TRANSPONDERS",row);
            }else if(action is "deactivate" or "reactivate"){
                var row=Find(entity,id);var affected=new List<(string Type,JsonObject Row)>{(entity,row)};
                if(entity=="MACHINERY")foreach(var c in next["COMPONENTS"].Where(c=>WorkflowRules.Int(c,"MachineryID")==id)){
                    affected.Add(("COMPONENTS",c));affected.AddRange(next["TRANSPONDERS"].Where(p=>WorkflowRules.Int(p,"ComponentID")==Id(c,"ComponentID")).Select(p=>("TRANSPONDERS",p)));
                }
                if(entity=="COMPONENTS")affected.AddRange(next["TRANSPONDERS"].Where(p=>WorkflowRules.Int(p,"ComponentID")==id).Select(p=>("TRANSPONDERS",p)));
                if(entity=="TRANSPONDERS"&&Root(id))affected.AddRange(next["__plant"].Where(l=>Id(l,"Parent")==id).Select(l=>("TRANSPONDERS",Find("TRANSPONDERS",Id(l,"Child")))));
                if(affected.Count>1 && request["cascade"]?.GetValue<bool>()!=true)throw new ApiError(409,"Esta ação afeta descendentes. Confirme a operação em cascata.");
                foreach(var (type,item) in affected){item[type=="MACHINERY"?"MachineStatut":type=="COMPONENTS"?"ComponentStatus":"Status"]=action=="deactivate"?"DISABLED":"ACTIVATED";changed.Add(item);}
                if(entity=="GROUP_TRANSPONDERS")WorkflowRules.Apply(next,entity,row);
            }else if(action is "group-add" or "group-remove"){
                if(entity!="MACHINERY"||parentEntity!="GROUP_TRANSPONDERS")throw new ApiError(400,"Vínculo de grupo exige linha/seção e grupo de destino.");
                Find(entity,id);var group=Find(parentEntity,parentId);var text=WorkflowRules.Text(group,"ListeNumMachine");
                var members=(text==""?[]:WorkflowRules.ParseIds(text)).ToHashSet();
                if(action=="group-add"){
                    if(!WorkflowRules.Active(group)||!WorkflowRules.Active(Find(entity,id)))throw new ApiError(409,"Grupo ou linha desativado.");
                    if(!members.Add(id))throw new ApiError(409,"Linha/seção já pertence ao grupo.");
                }else if(!members.Remove(id))throw new ApiError(409,"Linha/seção não pertence ao grupo.");
                group["ListeNumMachine"]=members.Count==0?null:string.Join(";",members.Order());
                var validated=Validate(Schema.Get("GROUP_TRANSPONDERS"),group,parentId);next["GROUP_TRANSPONDERS"][next["GROUP_TRANSPONDERS"].IndexOf(group)]=validated;
                WorkflowRules.Apply(next,"GROUP_TRANSPONDERS",validated);changed.Add(validated);
            }else if(action=="detach"){
                if(entity!="TRANSPONDERS"||Root(id))throw new ApiError(400,"Só é possível retirar um ponto filho do bloco.");
                var row=Find(entity,id);if(next["__plant"].RemoveAll(l=>Id(l,"Child")==id)==0)throw new ApiError(409,"Ponto não pertence a bloco.");
                if(next["TRANSPONDERS"].Any(p=>Id(p,"TransponderID")!=id&&WorkflowRules.Text(p,"RFID")==WorkflowRules.Text(row,"RFID")))row["RFID"]=null;
                row["PointType"]=1;changed.Add(row);
            }else throw new ApiError(400,"Ação de árvore desconhecida.");
            if(changed.Count>5000)throw new ApiError(413,"Operação excede 5.000 registros; nenhuma alteração aplicada.");
            ValidatePlantLinks(next);
            foreach(var point in next["TRANSPONDERS"])WorkflowRules.Validate("TRANSPONDERS",point,next);
            var affectedCount=0;
            foreach(var e in Schema.Entities){var previous=original[e.Name].ToDictionary(r=>Id(r,e.IdField));
                affectedCount+=next[e.Name].Count(row=>!previous.TryGetValue(Id(row,e.IdField),out var old)||!JsonNode.DeepEquals(row,old));}
            if(affectedCount>5000)throw new ApiError(413,"Operação e vínculos derivados excedem 5.000 registros.");
            await Commit(next);return new{entity,id,changed=affectedCount,version=PlantVersion(data)};
        }catch{data=original;throw;}finally{gate.Release();}
    }
}
