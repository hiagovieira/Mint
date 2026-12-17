using System.Collections.Concurrent;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

sealed partial class SqlReadStore
{
    sealed record ModulePreview(JsonArray Records,string Serial,string Version,string Actor,DateTimeOffset Expires);
    readonly ConcurrentDictionary<string,ModulePreview> modulePreviews=new();
    readonly SemaphoreSlim moduleSqlGate=new(1,1);
    static string ModuleString(JsonObject row,string key)=>row[key]?.ToString()??"";
    static decimal ModuleNumber(JsonObject row,params string[] keys)
    {
        foreach(var key in keys)if(row[key]!=null){if(decimal.TryParse(row[key]!.ToString(),NumberStyles.Float,CultureInfo.InvariantCulture,out var n)&&n>=0&&n<=1000000000)return n;throw new ApiError(400,"Valor numérico inválido no registro: "+key);}
        return 0;
    }
    static int ModuleInt(JsonObject row,string key)=>int.TryParse(ModuleString(row,key),out var n)?n:0;
    internal static string ModuleUuid(string kind,int id,string preferred="")=>Guid.TryParse(preferred,out var guid)?guid.ToString().ToUpperInvariant():
        (kind switch{"Plant"=>"10000000","Machine"=>"20000000","Component"=>"30000000","Lubrificant"=>"40000000","Point"=>"50000000","User"=>"60000000",_=>"90000000"})+"-0000-4000-8000-"+((long)id&0xFFFFFFFFFFFF).ToString("X12");
    internal static string ModuleNormalize(string s)=>s.Replace("-","").Trim().ToUpperInvariant();
    internal static string ModuleUserId(JsonObject row)
    {
        var rfid=ModuleNormalize(ModuleString(row,"RFID"));
        return rfid.Length==10&&rfid.All(Uri.IsHexDigit)?rfid:(0x6000000000L+Math.Max(0,ModuleInt(row,"IdLubricator"))).ToString("X10");
    }
    static string ModuleText(string s)=>s.Trim().Length>31?s.Trim()[..31]:s.Trim();
    async Task<Dictionary<string,List<JsonObject>>> ReadModuleData(SqlConnection cn,SqlTransaction tx)
    {
        var data=new Dictionary<string,List<JsonObject>>();
        foreach(var name in new[]{"MACHINERY","COMPONENTS","LUBRICANTS","TRANSPONDERS","LUBRICATOR","SCHEDULES","GROUP_TRANSPONDERS"})
        {
            var entity=Schema.Get(name);await using var cmd=ConfigurationCommand(cn,"SELECT TOP(50001) "+Columns(entity)+" FROM dbo."+Q(name)+" WITH(HOLDLOCK) ORDER BY "+Q(entity.IdField),tx);
            await using var r=await cmd.ExecuteReaderAsync();var rows=new List<JsonObject>();while(await r.ReadAsync())rows.Add(Row(r,entity));
            if(rows.Count>50000)throw new ApiError(413,"Cadastro excede 50.000 registros para operação do módulo.");data[name]=rows;
        }
        await using(var cmd=ConfigurationCommand(cn,"SELECT TOP(50001) IdError,ErrorMsg FROM dbo.ERROR_MSG WITH(HOLDLOCK) ORDER BY IdError",tx))
        {await using var r=await cmd.ExecuteReaderAsync();var errors=new List<JsonObject>();while(await r.ReadAsync())errors.Add(new JsonObject{["IdError"]=r.GetInt32(0),["ErrorMsg"]=r.IsDBNull(1)?"":r.GetString(1)});if(errors.Count>50000)throw new ApiError(413,"Mais de 50.000 motivos de anomalia.");data["ERROR_MSG"]=errors;}
        return data;
    }
    internal static JsonObject BuildModuleTransferPlan(Dictionary<string,List<JsonObject>> data,int[] pointIds)
    {
        if(pointIds.Length is <1 or >256||pointIds.Any(x=>x<=0)||pointIds.Distinct().Count()!=pointIds.Length)throw new ApiError(400,"Selecione de 1 a 256 pontos distintos para a rota.");
        var items=new JsonArray();var routes=new JsonArray();var users=new JsonArray();var sent=new HashSet<string>();
        void Add(string kind,string uuid,int rpcId,params object[] values){if(rpcId<=0)throw new ApiError(409,"Identificador fora do limite do protocolo RPC.");if(sent.Add(kind+uuid))items.Add(new JsonObject{["kind"]=kind,["id"]=rpcId,["values"]=JsonSerializer.SerializeToNode(values)});}
        var lookups=new Dictionary<(string,string),Dictionary<int,JsonObject>>();
        JsonObject Find(string table,string key,int id){if(!lookups.TryGetValue((table,key),out var index)){index=data[table].ToDictionary(r=>ModuleInt(r,key));lookups[(table,key)]=index;}return index.GetValueOrDefault(id)??throw new ApiError(409,"Referência ausente: "+table+"/"+id);}
        bool Active(JsonObject row,string key)=>string.IsNullOrWhiteSpace(ModuleString(row,key))||ModuleString(row,key).Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase);
        int nextPlantId=10;
        foreach(var row in data["LUBRICATOR"].Where(r=>string.IsNullOrWhiteSpace(ModuleString(r,"Status"))||ModuleString(r,"Status").Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase)))
            users.Add(new JsonObject{["uuid"]=ModuleUserId(row),["name"]=ModuleText(ModuleString(row,"LubricatorName"))});
        if(users.Select(x=>x!["uuid"]!.ToString()).Distinct().Count()!=users.Count)throw new ApiError(409,"Lubrificadores ativos possuem RFID duplicado.");
        if(users.Count==0)throw new ApiError(409,"Cadastre ou ative pelo menos um lubrificador antes de carregar o módulo.");
        // Plant mode is the complete active catalogue, independent of planning.
        // Route mode is only the ordered selection from the chosen planning.
        foreach(var id in pointIds){var selected=Find("TRANSPONDERS","TransponderID",id);if(!ModuleString(selected,"Status").Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase))throw new ApiError(409,"A rota contém ponto inativo: "+id);}
        foreach(var p in data["TRANSPONDERS"].Where(p=>ModuleString(p,"Status").Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase)).OrderBy(p=>ModuleInt(p,"TransponderID")))
        {
            var id=ModuleInt(p,"TransponderID");
            var c=Find("COMPONENTS","ComponentID",ModuleInt(p,"ComponentID"));var m=Find("MACHINERY","MachineID",ModuleInt(c,"MachineryID"));var l=Find("LUBRICANTS","LubricantID",ModuleInt(p,"LubricantsID"));
            // Parent UUIDs belong to their own entity. A parent's UUID is a reference,
            // not a preferred identity: reusing it collapses distinct machines/components.
            var plant=ModuleUuid("Plant",ModuleInt(m,"MachineID"));var machine=ModuleUuid("Machine",ModuleInt(c,"ComponentID"));var component=ModuleUuid("Component",id);var point=ModuleUuid("Point",id,ModuleString(p,"RFID"));var lubricant=ModuleUuid("Lubrificant",ModuleInt(l,"LubricantID"));
            var name=ModuleText(ModuleString(p,"TransponderName"));
            if(id>int.MaxValue-3000||ModuleInt(c,"ComponentID")>int.MaxValue-1000||ModuleInt(l,"LubricantID")>int.MaxValue-20)throw new ApiError(409,"Identificador excede o limite do protocolo RPC.");
            if(!sent.Contains("Plant"+plant))Add("Plant",plant,nextPlantId++,ModuleText(ModuleString(m,"MachineName")),plant);
            Add("Lubrificant",lubricant,20+ModuleInt(l,"LubricantID"),ModuleText(ModuleString(l,"LubricantName")),lubricant,ModuleNumber(l,"LubricantDensity"),0);
            Add("Machine",machine,1000+ModuleInt(c,"ComponentID"),ModuleText(ModuleString(c,"ComponentName")),machine,plant);
            Add("Component",component,2000+id,name,component,machine);
            Add("LubrificationPoint",point,3000+id,name,point,lubricant,component,ModuleNumber(p,"GreaseQuantity"),ModuleNumber(p,"RefPressure"));
        }
        // Include active empty branches and unused lubricants as well; no planning filter.
        foreach(var m in data["MACHINERY"].Where(m=>Active(m,"MachineStatut")).OrderBy(m=>ModuleInt(m,"MachineID"))){var uuid=ModuleUuid("Plant",ModuleInt(m,"MachineID"));if(!sent.Contains("Plant"+uuid))Add("Plant",uuid,nextPlantId++,ModuleText(ModuleString(m,"MachineName")),uuid);}
        foreach(var l in data["LUBRICANTS"].Where(l=>Active(l,"LubricantStatus")).OrderBy(l=>ModuleInt(l,"LubricantID"))){var id=ModuleInt(l,"LubricantID");if(id>int.MaxValue-20)throw new ApiError(409,"Identificador de lubrificante excede o protocolo RPC.");var uuid=ModuleUuid("Lubrificant",id);Add("Lubrificant",uuid,20+id,ModuleText(ModuleString(l,"LubricantName")),uuid,ModuleNumber(l,"LubricantDensity"),0);}
        foreach(var c in data["COMPONENTS"].Where(c=>Active(c,"ComponentStatus")).OrderBy(c=>ModuleInt(c,"ComponentID"))){var id=ModuleInt(c,"ComponentID");if(id>int.MaxValue-1000)throw new ApiError(409,"Identificador de equipamento excede o protocolo RPC.");var parent=ModuleUuid("Plant",ModuleInt(c,"MachineryID"));if(!sent.Contains("Plant"+parent))continue;var uuid=ModuleUuid("Machine",id);Add("Machine",uuid,1000+id,ModuleText(ModuleString(c,"ComponentName")),uuid,parent);}
        var plantPoints=data["TRANSPONDERS"].Where(p=>ModuleString(p,"Status").Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase)).ToArray();
        if(plantPoints.Select(p=>ModuleUuid("Point",ModuleInt(p,"TransponderID"),ModuleString(p,"RFID"))).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=plantPoints.Length)throw new ApiError(409,"RFID/UUID duplicado nos pontos ativos da planta.");
        foreach(var id in pointIds){var p=Find("TRANSPONDERS","TransponderID",id);routes.Add(new JsonObject{["uuid"]=ModuleUuid("Point",id,ModuleString(p,"RFID")),["name"]=ModuleText(ModuleString(p,"TransponderName")),["pointId"]=id});}
        return new JsonObject{["version"]=ConfigurationVersion(data),["users"]=users,["items"]=items,["routes"]=routes,["plantPointCount"]=plantPoints.Length,["pointIds"]=JsonSerializer.SerializeToNode(pointIds)};
    }
    static JsonObject ModuleTransferContext(Dictionary<string,List<JsonObject>> data,int[] pointIds,int? planningId,int? lubricatorId)
    {
        if(planningId==null&&lubricatorId==null)return new JsonObject();
        if(planningId is not >0||lubricatorId is not >0)throw new ApiError(400,"Selecione planejamento e lubrificador para vincular a carga.");
        var planning=data["SCHEDULES"].SingleOrDefault(p=>ModuleInt(p,"PlanningID")==planningId&&ModuleString(p,"Status").Trim()=="ACTIVATED")??throw new ApiError(409,"Planejamento ativo não encontrado.");
        var lubricator=data["LUBRICATOR"].SingleOrDefault(p=>ModuleInt(p,"IdLubricator")==lubricatorId&&(string.IsNullOrWhiteSpace(ModuleString(p,"Status"))||ModuleString(p,"Status").Trim()=="ACTIVATED"))??throw new ApiError(409,"Lubrificador ativo não encontrado.");
        var groupIds=ModuleString(planning,"GroupTransponderID").Split(';',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries).Select(x=>int.TryParse(x,out var id)&&id>0?id:throw new ApiError(409,"O planejamento contém identificador de grupo inválido.")).ToHashSet();
        foreach(var id in groupIds)if(!data["GROUP_TRANSPONDERS"].Any(g=>ModuleInt(g,"NumGroupTransponder")==id&&ModuleString(g,"Status").Trim()=="ACTIVATED"))throw new ApiError(409,"O planejamento contém grupo ausente ou inativo.");
        if(pointIds.Any(id=>!data["TRANSPONDERS"].Any(p=>ModuleInt(p,"TransponderID")==id&&groupIds.Contains(ModuleInt(p,"RoadsID")))))throw new ApiError(409,"A seleção contém ponto fora dos grupos deste planejamento.");
        return new JsonObject{["planningId"]=planningId,["lubricatorId"]=lubricatorId,["planningName"]=ModuleString(planning,"SchedulesName"),["lubricatorName"]=ModuleString(lubricator,"LubricatorName"),["performedDate"]=planning["PerformedDate"]?.DeepClone()};
    }
    public async Task<JsonObject> ModuleTransferPlan(int[] pointIds,int? planningId=null,int? lubricatorId=null)
    {
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);var data=await ReadModuleData(cn,tx);var plan=BuildModuleTransferPlan(data,pointIds);plan["context"]=ModuleTransferContext(data,pointIds,planningId,lubricatorId);tx.Commit();return plan;
    }
    internal static JsonArray ResolveModuleRecords(Dictionary<string,List<JsonObject>> data,JsonArray records)
    {
        if(records.Count is <1 or >10000)throw new ApiError(400,"Descarga deve conter de 1 a 10.000 registros.");
        var rows=new JsonArray();int index=0;
        foreach(var node in records)
        {
            var source=node as JsonObject??throw new ApiError(400,"Registro inválido.");var tag=ModuleString(source,"Tag");if(string.IsNullOrWhiteSpace(tag)||tag.Length>255)throw new ApiError(400,"Tag inválida.");if(source["Quantidade"]==null)throw new ApiError(400,"Quantidade não informada no registro.");var normal=ModuleNormalize(tag);
            var matches=data["TRANSPONDERS"].Where(p=>normal.Length>0&&(ModuleNormalize(ModuleString(p,"RFID"))==normal||ModuleNormalize(ModuleUuid("Point",ModuleInt(p,"TransponderID"),ModuleString(p,"RFID")))==normal)).ToArray();
            if(matches.Length>1)throw new ApiError(409,"Tag ambígua no cadastro: "+tag);var point=matches.SingleOrDefault();
            var user=ModuleString(source,"Usuario");if(user.Length>255)throw new ApiError(400,"Identificação de lubrificador excede 255 caracteres.");var u=ModuleNormalize(user);
            var candidates=data["LUBRICATOR"].Where(p=>{var r=ModuleNormalize(ModuleString(p,"RFID"));return u.Length>0&&((r.Length>0&&(u==r||u.EndsWith(r,StringComparison.Ordinal)))||ModuleNormalize(ModuleUuid("User",ModuleInt(p,"IdLubricator"),ModuleString(p,"RFID")))==u||ModuleUserId(p)==u);}).ToArray();
            if(candidates.Length==1)user=ModuleString(candidates[0],"LubricatorName");if(string.IsNullOrWhiteSpace(user))user="INCONNU";
            var simulated=ModuleTestRecords.IsTest(source);if(simulated)user="TESTE — sem lubrificação real";
            var qty=ModuleNumber(source,"Quantidade");var pressure=ModuleNumber(source,"Pressao Maxima");if(pressure<=0)pressure=ModuleNumber(source,"Pressao Media");
            var duration=decimal.ToInt32(decimal.Round(ModuleNumber(source,"Tempo","Duração","Duracao","Duration","Time","Duree","DureeGraissage","Tempo Lubrificacao","Tempo Lubrificação"),0,MidpointRounding.ToEven));
            var nominal=point==null?0:ModuleNumber(point,"GreaseQuantity");var tolerance=point==null?0:ModuleNumber(point,"GreaseTolerance");var effective=tolerance>0&&tolerance<nominal?tolerance:0;var anomaly=qty<nominal-effective||qty>nominal+effective;
            rows.Add(new JsonObject{["index"]=index++,["tag"]=tag,["pointId"]=point==null?null:ModuleInt(point,"TransponderID"),["name"]=point==null?"Não cadastrado":ModuleString(point,"TransponderName"),["user"]=user,["quantity"]=qty,["pressure"]=pressure,["duration"]=duration,["type"]=point==null?2:anomaly?1:0,["remark"]=point==null?"Associe a tag a um ponto antes de validar.":anomaly?(qty<nominal?"PEU GRAISSE ":"TROP GRAISSE "):""});
        }
        for(var i=0;i<rows.Count;i++)if(ModuleTestRecords.IsTest(records[i]!.AsObject()))
        {
            var row=rows[i]!.AsObject();row["simulated"]=true;row["testMarkerVerified"]=ModuleTestRecords.HasFlag(records[i]!.AsObject());
            row["remark"]="TESTE — sem lubrificação real. "+row["remark"]?.ToString();
        }
        return rows;
    }
    public async Task<JsonObject> ModuleDownloadPreview(JsonArray records,string serial,string actor="")
    {
        if(!long.TryParse(serial,out var number)||number<=0)throw new ApiError(400,"Série real do módulo necessária para validar a descarga.");
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);var data=await ReadModuleData(cn,tx);
        await ValidateDownloadModule(cn,tx,serial);tx.Commit();
        var rows=ResolveModuleRecords(data,records);var token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));var expires=DateTimeOffset.UtcNow.AddMinutes(20);var version=ConfigurationVersion(data);
        foreach(var pair in modulePreviews.Where(x=>x.Value.Expires<DateTimeOffset.UtcNow))modulePreviews.TryRemove(pair.Key,out _);
        if(modulePreviews.Count>=100)throw new ApiError(429,"Muitas descargas aguardando validação. Aguarde expirar ou conclua as existentes.");
        modulePreviews[token]=new((JsonArray)records.DeepClone(),serial,version,actor,expires);
        var synthetic=ModuleTestRecords.ContainsTest(records);
        return new JsonObject{["token"]=token,["version"]=version,["rows"]=rows,["unresolved"]=rows.Count(r=>r!["pointId"]==null),["expires"]=expires.ToString("O"),["containsTestRecords"]=synthetic,["testReportHtml"]=synthetic?ModuleTestRecords.ReportHtml(rows,serial):null};
    }
    async Task ValidateDownloadModule(SqlConnection cn,SqlTransaction tx,string serial)
    {
        await using var module=ConfigurationCommand(cn,"SELECT Statut FROM dbo.MODULE WITH(HOLDLOCK) WHERE NumSerie=@serial AND RTRIM(Statut)='ACTIVATED'",tx);module.Parameters.AddWithValue("@serial",serial);await using var reader=await module.ExecuteReaderAsync();
        if(!await reader.ReadAsync()||reader.IsDBNull(0)||!reader.GetString(0).Trim().Equals("ACTIVATED",StringComparison.OrdinalIgnoreCase)||await reader.ReadAsync())throw new ApiError(409,"Cadastre no F2 um único módulo ativo com esta série antes de descarregar.");
    }
    static JsonArray ApplyModuleAdjustments(JsonArray rows,List<JsonObject> errors,JsonArray? adjustments)
    {
        foreach(var row in rows.OfType<JsonObject>()){row["idError"]=-1;row["action"]="";row["comment"]="";}
        if(adjustments==null)return rows;if(adjustments.Count>rows.Count)throw new ApiError(400,"Mais ajustes que registros.");var seen=new HashSet<int>();
        foreach(var item in adjustments)
        {
            var change=item as JsonObject??throw new ApiError(400,"Ajuste inválido.");if(change.Any(x=>!new[]{"index","idError","action","comment"}.Contains(x.Key)))throw new ApiError(400,"O ajuste só pode conter índice, motivo, ação e comentário.");
            if(change["index"] is not JsonValue index||!index.TryGetValue<int>(out var i)||i<0||i>=rows.Count||!seen.Add(i))throw new ApiError(400,"Índice de ajuste inválido ou repetido.");var row=rows[i]!.AsObject();
            foreach(var field in new[]{"action","comment"})if(change.ContainsKey(field))
            {if(change[field] is not JsonValue value||!value.TryGetValue<string>(out var text)||text.Length>255)throw new ApiError(400,"Ação e comentário devem ser textos com até 255 caracteres.");row[field]=text;}
            if(change["idError"]!=null){if(change["idError"] is not JsonValue error||!error.TryGetValue<int>(out var id)||id< -1)throw new ApiError(400,"Motivo de anomalia inválido.");row["idError"]=id;}
            var chosen=ModuleInt(row,"idError");if(ModuleInt(row,"type")!=1&&(chosen!=-1||ModuleString(row,"action")!=""))throw new ApiError(400,"Motivo e ação corretiva só se aplicam às anomalias.");
            if(chosen!=-1&&!errors.Any(e=>ModuleInt(e,"IdError")==chosen))throw new ApiError(400,"Motivo de anomalia não cadastrado.");
        }
        return rows;
    }
    public async Task<object> ModuleTransferCompleted(string serial,int[]? pointIds=null,int? planningId=null,int? lubricatorId=null,string? expectedVersion=null)
    {
        if(!TreeWritesEnabled)throw new ApiError(403,"Escrita SQL desabilitada.");if(!long.TryParse(serial,out var n)||n<=0)throw new ApiError(400,"Série inválida.");
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        await ConfigurationExecute(cn,tx,"SET XACT_ABORT ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON;");
        if(planningId!=null||lubricatorId!=null)
        {
            if(pointIds==null)throw new ApiError(400,"Pontos da carga não informados.");await ValidateDownloadModule(cn,tx,serial);var data=await ReadModuleData(cn,tx);_=BuildModuleTransferPlan(data,pointIds);var context=ModuleTransferContext(data,pointIds,planningId,lubricatorId);
            if(string.IsNullOrEmpty(expectedVersion))throw new ApiError(428,"Versão da carga não informada.");if(ConfigurationVersion(data)!=expectedVersion)throw new ApiError(412,"Os cadastros mudaram durante a carga; confira o módulo antes de atualizar o vínculo.");
            await ConfigurationExecute(cn,tx,"DELETE FROM dbo.HISTORY_SEND_DATA WHERE NumSerieModule=@serial",("@serial",n));
            foreach(var point in pointIds)await InsertModuleRow(cn,tx,"HISTORY_SEND_DATA",new JsonObject{["NumSerieModule"]=n,["IdTagSend"]=point,["IdPlanning"]=planningId,["NomGraisseur"]=context["lubricatorName"]!.DeepClone(),["NomPlanification"]=context["planningName"]!.DeepClone()});
        }
        await using var cmd=ConfigurationCommand(cn,"UPDATE dbo.MODULE SET DateLastTransfert=@date WHERE NumSerie=@serial AND RTRIM(Statut)='ACTIVATED'",tx);cmd.Parameters.AddWithValue("@date",DateTime.Now);cmd.Parameters.AddWithValue("@serial",serial);var updated=await cmd.ExecuteNonQueryAsync();if(updated>1)throw new ApiError(409,"Mais de um módulo ativo possui esta série.");tx.Commit();return new{updated,serial};
    }
    public async Task<object> ModuleDownloadCommit(string token,string actor,string comment,JsonArray? adjustments=null,Action<string>? licenseGuard=null)
    {
        if(!TreeWritesEnabled)throw new ApiError(403,"Escrita SQL desabilitada.");
        if(!modulePreviews.TryGetValue(token,out var preview)||preview.Expires<DateTimeOffset.UtcNow)throw new ApiError(410,"Prévia expirada. Leia os registros novamente.");
        if(preview.Actor!=""&&preview.Actor!=actor)throw new ApiError(403,"A prévia pertence a outro usuário.");if(comment.Length>255)throw new ApiError(400,"Comentário limitado a 255 caracteres.");
        ModuleTestRecords.DemandProduction(preview.Records);
        await moduleSqlGate.WaitAsync();try
        {
            licenseGuard?.Invoke(preview.Serial);
            await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
            await ConfigurationExecute(cn,tx,"SET XACT_ABORT ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON;");
            await using(var checkText=ConfigurationCommand(cn,"SELECT CONVERT(nvarchar(255),CONVERT(varchar(255),@value))",tx)){
                checkText.Parameters.Add("@value",SqlDbType.NVarChar,255).Value=comment;
                if(Convert.ToString(await checkText.ExecuteScalarAsync())!=comment)throw new ApiError(400,"O comentário contém caracteres incompatíveis com o banco legado.");
            }
            var data=await ReadModuleData(cn,tx);var rows=ApplyModuleAdjustments(ResolveModuleRecords(data,preview.Records),data["ERROR_MSG"],adjustments);
            foreach(var row in rows.OfType<JsonObject>())foreach(var field in new[]{"action","comment"})if(ModuleString(row,field)!="")
            {await using var check=ConfigurationCommand(cn,"SELECT CONVERT(nvarchar(255),CONVERT(varchar(255),@value))",tx);check.Parameters.Add("@value",SqlDbType.NVarChar,255).Value=ModuleString(row,field);if(Convert.ToString(await check.ExecuteScalarAsync())!=ModuleString(row,field))throw new ApiError(400,"Ação/comentário contém caracteres incompatíveis com o banco legado.");}
            if(rows.Any(r=>r!["pointId"]==null))throw new ApiError(409,"Existem tags sem ponto cadastrado. Associe-as e repita a leitura.");
            var annotationHash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{comment,rows=rows.Select(r=>new{index=ModuleInt(r!.AsObject(),"index"),idError=ModuleInt(r.AsObject(),"idError"),action=ModuleString(r.AsObject(),"action"),comment=ModuleString(r.AsObject(),"comment")})})));
            var databaseIdentity=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(cn.DataSource.ToUpperInvariant()+"\0"+cn.Database.ToUpperInvariant())));
            var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(databaseIdentity+"\0"+configurationSchema+"\0"+preview.Serial+"\0"+preview.Records.ToJsonString())));Directory.CreateDirectory(changesDirectory);var ledger=Path.Combine(changesDirectory,"module-download-"+hash+".json");
            if(File.Exists(ledger))
            {
                var prior=JsonNode.Parse(await File.ReadAllTextAsync(ledger))!.AsObject();var id=prior["reportId"]!.GetValue<int>();await using var exists=ConfigurationCommand(cn,"SELECT COUNT(*) FROM dbo.HISTORY_REPORT WITH(UPDLOCK,HOLDLOCK) WHERE IdReportHistory=@id",tx);exists.Parameters.AddWithValue("@id",id);if(Convert.ToInt32(await exists.ExecuteScalarAsync())>0){if(prior["annotationHash"]?.ToString()!=annotationHash)throw new ApiError(409,"Este lote já foi gravado com outras anotações. Abra o relatório existente; não será criado outro.");if(prior["signature"]?.ToString()!=await ModuleReportSignature(cn,tx,id))throw new ApiError(409,"O relatório associado ao lote mudou. Confira o histórico antes de importar novamente.");tx.Rollback();return new{reportId=id,inserted=0,replayed=true};}
            }
            await ValidateDownloadModule(cn,tx,preview.Serial);
            if(ConfigurationVersion(data)!=preview.Version)throw new ApiError(412,"Cadastros alterados desde a descarga. Releia e revise os registros.");
            await using var next=ConfigurationCommand(cn,"SELECT ISNULL(MAX(CAST(v AS bigint)),0)+1 FROM (SELECT MAX(IdReport) v FROM dbo.HISTORY WITH(UPDLOCK,HOLDLOCK) UNION ALL SELECT MAX(IdReportHistory) v FROM dbo.HISTORY_REPORT WITH(UPDLOCK,HOLDLOCK)) ids",tx);var nextReport=Convert.ToInt64(await next.ExecuteScalarAsync());if(nextReport>int.MaxValue)throw new ApiError(409,"O contador de relatórios atingiu o limite inteiro do banco legado.");var report=(int)nextReport;var now=DateTime.Now;
            foreach(var node in rows)
            {
                var r=node!.AsObject();var p=data["TRANSPONDERS"].Single(p=>ModuleInt(p,"TransponderID")==ModuleInt(r,"pointId"));var c=data["COMPONENTS"].Single(c=>ModuleInt(c,"ComponentID")==ModuleInt(p,"ComponentID"));var type=ModuleInt(r,"type");var frequency=ModuleInt(p,"Interval");frequency=frequency<=0?0:ModuleString(p,"IntervalUnit") switch{"Semaine(s)"=>7/frequency,"Jour(s)"=>frequency,"Mois"=>30/frequency,"Année(s)"=>365/frequency,_=>0};
                var values=new JsonObject{["RFID"]=ModuleString(p,"RFID"),["LubrifiantDate"]=JsonValue.Create(now),["Type"]=type,["QtyInjected"]=r["quantity"]!.DeepClone(),["PressMeasured"]=r["pressure"]!.DeepClone(),["QtyRef"]=ModuleNumber(p,"GreaseQuantity"),["PressRef"]=ModuleNumber(p,"RefPressure"),["IdNipple"]=ModuleInt(p,"TransponderID"),["DureeGraissage"]=ModuleInt(r,"duration"),["IdError"]=-1,["CommentError"]=type==0?"None":"",["PlannedDate"]=JsonValue.Create(now),["StatutMach"]=ModuleString(p,"MachineStatus"),["IdComp"]=ModuleInt(p,"ComponentID"),["IdLub"]=ModuleInt(p,"LubricantsID"),["IdReport"]=report,["NbrConnect"]=1,["TolGraisse"]=ModuleNumber(p,"GreaseTolerance"),["TolPression"]=ModuleNumber(p,"PressureTolerance"),["Remarque"]=ModuleString(r,"remark"),["NomGraisseur"]=actor,["Frequence"]=frequency,["Anomalie"]="",["QtyFuite"]=0,["QtyBouchon"]=0,["LubricatorName"]=ModuleString(r,"user"),["IdMach"]=ModuleInt(c,"MachineryID"),["NumSerieModule"]=preview.Serial,["Comment"]=""};
                values["IdError"]=ModuleInt(r,"idError");values["CommentError"]=type==0?"None":ModuleString(r,"action");values["Comment"]=ModuleString(r,"comment");
                await InsertModuleRow(cn,tx,"HISTORY",values);
                if(ModuleNumber(r,"quantity")>0)await ConfigurationExecute(cn,tx,"UPDATE dbo.TRANSPONDERS SET LastLubricationDate=@date WHERE TransponderID=@id",("@date",now.Date),("@id",ModuleInt(p,"TransponderID")));
            }
            var reportName="Modulo novo "+preview.Serial;await using(var previous=ConfigurationCommand(cn,"SELECT TOP(1) NomPlanification FROM dbo.HISTORY_SEND_DATA WITH(UPDLOCK,HOLDLOCK) WHERE NumSerieModule=@serial",tx)){previous.Parameters.AddWithValue("@serial",long.Parse(preview.Serial));var name=await previous.ExecuteScalarAsync();if(name!=null&&name!=DBNull.Value)reportName=Convert.ToString(name)!.TrimStart();}
            await InsertModuleRow(cn,tx,"HISTORY_REPORT",new JsonObject{["DateReport"]=JsonValue.Create(now),["IdReportHistory"]=report,["NbrTotPoint"]=rows.Count,["NomPlanification"]=reportName,["Comment"]=comment});
            await InsertModuleRow(cn,tx,"HISTORY_REPORT_COMMENT",new JsonObject{["IdReport"]=report,["Remarque"]=comment});
            await ConfigurationExecute(cn,tx,"DELETE FROM dbo.HISTORY_SEND_DATA WHERE NumSerieModule=@serial",("@serial",long.Parse(preview.Serial)));
            // O diário é gravado antes do commit; existência do relatório é verificada em toda repetição.
            var signature=await ModuleReportSignature(cn,tx,report);var temporary=ledger+"."+Guid.NewGuid().ToString("N")+".tmp";await File.WriteAllTextAsync(temporary,JsonSerializer.Serialize(new{reportId=report,hash,annotationHash,signature,actor,count=rows.Count}));File.Move(temporary,ledger,true);tx.Commit();return new{reportId=report,inserted=rows.Count,replayed=false};
        }
        finally{moduleSqlGate.Release();}
    }
    async Task InsertModuleRow(SqlConnection cn,SqlTransaction tx,string table,JsonObject values)
    {
        var columns=values.Select(x=>x.Key).ToArray();await using var cmd=ConfigurationCommand(cn,"INSERT dbo."+Q(table)+" ("+string.Join(',',columns.Select(Q))+") VALUES ("+string.Join(',',columns.Select((_,i)=>"@v"+i))+")",tx);
        for(var i=0;i<columns.Length;i++)cmd.Parameters.AddWithValue("@v"+i,SqlValue(values[columns[i]]));await cmd.ExecuteNonQueryAsync();
    }
}
