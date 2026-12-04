using System.Data;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

sealed partial class SqlReadStore
{
    async Task<(Dictionary<string,List<JsonObject>> Data,string Company)> TreeState(SqlConnection connection,SqlTransaction transaction,bool updating)
    {
        var state=new Dictionary<string,List<JsonObject>>();
        var hint=updating?" WITH (UPDLOCK,HOLDLOCK)":" WITH (HOLDLOCK)";
        foreach(var e in Schema.Entities){
            var rows=new List<JsonObject>();
            await using var cmd=Command(connection,"SELECT TOP (50001) "+Columns(e)+" FROM "+Table(e)+hint+" ORDER BY ["+e.IdField+"]",transaction);
            await using var reader=await cmd.ExecuteReaderAsync();while(await reader.ReadAsync())rows.Add(Row(reader,e));
            if(rows.Count>50000)throw new ApiError(413,"Planta excede 50.000 registros por cadastro.");state[e.Name]=rows;
        }
        state["__requests"]=[];state["__plant"]=[];
        await using(var cmd=Command(connection,"SELECT TOP (50001) [IdNipple],[IdParentNipple] FROM [dbo].[BLOCK]"+hint+" ORDER BY [BlockID]",transaction))
        await using(var reader=await cmd.ExecuteReaderAsync()){
            while(await reader.ReadAsync()){
                if(state["__plant"].Count==50000)throw new ApiError(413,"Planta excede 50.000 vínculos de bloco.");
                if(!int.TryParse(Convert.ToString(reader[0]),out var child)||!int.TryParse(Convert.ToString(reader[1]),out var parent))throw new ApiError(409,"Vínculo de bloco legado inválido; nenhuma gravação executada.");
                state["__plant"].Add(new JsonObject{["Child"]=child,["Parent"]=parent});
            }
        }
        await using var companyCmd=Command(connection,"SELECT TOP (1) [Company] FROM [dbo].[CONFIG]",transaction);
        return (state,Convert.ToString(await companyCmd.ExecuteScalarAsync())??"Planta");
    }
    public async Task<object> WritableTreeSnapshot(Func<string,bool> allowed)
    {
        await using var cn=Connection();await cn.OpenAsync();
        await using var tx=(SqlTransaction)await cn.BeginTransactionAsync(IsolationLevel.Serializable);
        var (state,company)=await TreeState(cn,tx,false);var names=new[]{"MACHINERY","COMPONENTS","TRANSPONDERS"};
        await tx.CommitAsync();
        return new{company,source="sqlserver",version=DemoStore.PlantVersion(state),writeEnabled=TreeWritesEnabled,
            tables=names.ToDictionary(n=>n,n=>allowed(n)?state[n].ToArray():[]),groups=allowed("GROUP_TRANSPONDERS")?state["GROUP_TRANSPONDERS"].Select(r=>r.DeepClone()).ToArray():[],
                restricted=names.Where(n=>!allowed(n)).ToArray(),
            blocks=names.All(allowed)?state["__plant"].Select(l=>new{child=WorkflowRules.Int(l,"Child").ToString(),parent=WorkflowRules.Int(l,"Parent").ToString()}).ToArray():[]};
    }
    static object ParameterValue(Field field,JsonObject row)
    {
        var value=row[field.Name];if(value is null)return DBNull.Value;
        return field.Type switch{
            "integer"=>WorkflowRules.Int(row,field.Name),"number"=>WorkflowRules.Number(row,field.Name),
            "date"=>DateTime.ParseExact(WorkflowRules.Text(row,field.Name),"yyyy-MM-dd",CultureInfo.InvariantCulture),
            _=>WorkflowRules.Text(row,field.Name)
        };
    }
    static void AddFields(SqlCommand cmd,Entity e,JsonObject row,Field[] fields)
    {
        for(var i=0;i<fields.Length;i++){
            var f=fields[i];var parameter=cmd.Parameters.Add("@v"+i,f.Type switch{"integer"=>SqlDbType.Int,"number"=>SqlDbType.Decimal,"date"=>SqlDbType.DateTime,_=>SqlDbType.VarChar});
            parameter.Value=ParameterValue(f,row);if(f.Type is "text" or "id-list")parameter.Size=-1;
            if(f.Type=="number"){parameter.Precision=28;parameter.Scale=10;}
        }
    }
    public async Task<object> WritePlant(JsonObject request,string version,string actor,bool preview=false)
    {
        if(!TreeWritesEnabled)throw new ApiError(403,"Gravações SQL da árvore não estão habilitadas.");
        if(string.IsNullOrWhiteSpace(version))throw new ApiError(428,"Atualize a árvore antes de alterar.");
        await using var cn=Connection();await cn.OpenAsync();
        await using(var settings=Command(cn,"SET XACT_ABORT ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON;"))await settings.ExecuteNonQueryAsync();
        await using var tx=(SqlTransaction)await cn.BeginTransactionAsync(IsolationLevel.Serializable);
        async Task Rollback(){try{await tx.RollbackAsync();}catch(SqlException){}catch(InvalidOperationException){}}
        try{
            var (before,_)=await TreeState(cn,tx,true);
            if(DemoStore.PlantVersion(before)!=version)throw new ApiError(412,"O banco foi alterado por outra sessão. Atualize a árvore.");
            using var engine=new DemoStore(before);
            var result=JsonSerializer.SerializeToNode(await engine.PlantAction(request,version))!.AsObject();
            var after=await engine.Snapshot();
            {
                Directory.CreateDirectory(changesDirectory);
                var auxiliary=new JsonObject();
                foreach(var e in new[]{Schema.Get("MACHINERY"),Schema.Get("COMPONENTS"),Schema.Get("TRANSPONDERS")}){
                    var rows=new JsonArray();await using var flags=Command(cn,"SELECT ["+e.IdField+"],[ProgrammedRFID]"+(e.Name=="TRANSPONDERS"?",[CreationDate],[LastLubricationDate]":"")+" FROM "+Table(e)+" ORDER BY ["+e.IdField+"]",tx);
                    await using var reader=await flags.ExecuteReaderAsync();while(await reader.ReadAsync()){
                        var row=new JsonObject{[e.IdField]=Convert.ToInt32(reader[0]),["ProgrammedRFID"]=reader.IsDBNull(1)?null:JsonValue.Create(Convert.ToInt32(reader[1]))};
                        for(int i=2;i<reader.FieldCount;i++)row[reader.GetName(i)]=reader.IsDBNull(i)?null:JsonValue.Create(reader.GetDateTime(i).ToString("O"));rows.Add(row);
                    }auxiliary[e.Name]=rows;
                }
                var dates=new JsonArray();await using(var cmd=Command(cn,"SELECT [IDDateModif],[DateModifString],[DateModifArborescence],[DateModifGraisseurs] FROM [dbo].[DATE_MODIF] WITH (UPDLOCK,HOLDLOCK)",tx))
                await using(var reader=await cmd.ExecuteReaderAsync())while(await reader.ReadAsync()){
                    var row=new JsonObject{["IDDateModif"]=Convert.ToInt32(reader[0])};for(int i=1;i<4;i++)row[reader.GetName(i)]=reader.IsDBNull(i)?null:JsonValue.Create(reader.GetDateTime(i).ToString("O"));dates.Add(row);
                }
                auxiliary["DATE_MODIF"]=dates;
                var counters=new JsonArray();await using(var cmd=Command(cn,"SELECT [RFID] FROM [dbo].[RFID] WITH (UPDLOCK,HOLDLOCK)",tx))
                await using(var reader=await cmd.ExecuteReaderAsync())while(await reader.ReadAsync())counters.Add(reader.IsDBNull(0)?null:JsonValue.Create(Convert.ToInt64(reader[0])));
                auxiliary["RFID_COUNTER"]=counters;
                var record=new{createdAt=DateTimeOffset.UtcNow,user=actor,action=WorkflowRules.Text(request,"action"),entity=WorkflowRules.Text(request,"entity"),id=WorkflowRules.Int(request,"id"),status=preview?"preview-before-transaction":"before-transaction",tables=before,auxiliary};
                await File.WriteAllTextAsync(Path.Combine(changesDirectory,DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff")+"-"+Guid.NewGuid().ToString("N")+".json"),JsonSerializer.Serialize(record));
            }
            var maps=new Dictionary<string,Dictionary<int,int>>();
            var usedRfid=before["TRANSPONDERS"].Concat(before["LUBRICATOR"]).Select(p=>WorkflowRules.Text(p,"RFID")).ToHashSet(StringComparer.Ordinal);
            async Task<string> AllocateRfid(){
                long current;
                await using(var cmd=Command(cn,"SELECT [RFID] FROM [dbo].[RFID] WITH (UPDLOCK,HOLDLOCK)",tx)){
                    await using var reader=await cmd.ExecuteReaderAsync();if(!await reader.ReadAsync()||reader.IsDBNull(0))throw new ApiError(409,"Contador RFID legado indisponível.");current=Convert.ToInt64(reader[0]);if(await reader.ReadAsync())throw new ApiError(409,"O contador RFID legado possui mais de uma linha.");
                }
                var value=current;do{if(value==long.MaxValue)throw new ApiError(409,"Contador RFID esgotado.");value++;}while(usedRfid.Contains(value.ToString(CultureInfo.InvariantCulture)));
                await using(var cmd=Command(cn,"UPDATE [dbo].[RFID] SET [RFID]=@next WHERE [RFID]=@previous",tx)){cmd.Parameters.Add("@next",SqlDbType.BigInt).Value=value;cmd.Parameters.Add("@previous",SqlDbType.BigInt).Value=current;if(await cmd.ExecuteNonQueryAsync()!=1)throw new ApiError(409,"Contador RFID alterado; atualize a árvore.");}
                var text=value.ToString(CultureInfo.InvariantCulture);usedRfid.Add(text);return text;
            }
            foreach(var name in new[]{"MACHINERY","COMPONENTS","GROUP_TRANSPONDERS","TRANSPONDERS"}){
                var e=Schema.Get(name);var originals=before[name].ToDictionary(r=>WorkflowRules.Int(r,e.IdField));maps[name]=new();
                foreach(var projected in after[name]){
                    var virtualId=WorkflowRules.Int(projected,e.IdField);var row=(JsonObject)projected.DeepClone();
                    if(name=="COMPONENTS"&&maps["MACHINERY"].TryGetValue(WorkflowRules.Int(row,"MachineryID"),out var machine))row["MachineryID"]=machine;
                    if(name=="TRANSPONDERS"&&maps["COMPONENTS"].TryGetValue(WorkflowRules.Int(row,"ComponentID"),out var component))row["ComponentID"]=component;
                    if(name=="TRANSPONDERS"&&maps["GROUP_TRANSPONDERS"].TryGetValue(WorkflowRules.Int(row,"RoadsID"),out var group))row["RoadsID"]=group;
                    originals.TryGetValue(virtualId,out var original);
                    if(original is null&&name=="TRANSPONDERS"){
                        var parent=after["__plant"].SingleOrDefault(l=>WorkflowRules.Int(l,"Child")==virtualId);
                        if(WorkflowRules.Text(request,"action") is "create" or "create-batch"&&parent is not null&&WorkflowRules.Int(parent,"Parent")>0){
                            var root=after[name].Single(p=>WorkflowRules.Int(p,e.IdField)==WorkflowRules.Int(parent,"Parent"));
                            if(string.IsNullOrWhiteSpace(WorkflowRules.Text(root,"RFID")))throw new ApiError(409,"Defina o RFID do bloco pai antes de adicionar seus pontos.");
                            row["RFID"]=root["RFID"]?.DeepClone();
                        }else if(string.IsNullOrWhiteSpace(WorkflowRules.Text(row,"RFID")))row["RFID"]=await AllocateRfid();
                    }
                    var fields=e.Fields.Where(f=>original is null||!JsonNode.DeepEquals(original[f.Name],row[f.Name])).ToArray();
                    if(fields.Length==0)continue;
                    string sql;
                    if(original is null){
                        sql="INSERT INTO "+Table(e)+" ("+string.Join(",",fields.Select(f=>"["+f.Name+"]"))+(name=="GROUP_TRANSPONDERS"?"":",[ProgrammedRFID]")+") OUTPUT INSERTED.["+e.IdField+"] VALUES ("+string.Join(",",fields.Select((f,i)=>"@v"+i))+(name=="GROUP_TRANSPONDERS"?"":",255")+")";

                    }else{
                        sql="UPDATE "+Table(e)+" SET "+string.Join(",",fields.Select((f,i)=>"["+f.Name+"]=@v"+i))+(name=="GROUP_TRANSPONDERS"?"":",[ProgrammedRFID]=255")+" WHERE ["+e.IdField+"]=@id";
                    }
                    await using var cmd=Command(cn,sql,tx);AddFields(cmd,e,row,fields);
                    if(original is null)maps[name][virtualId]=Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    else{cmd.Parameters.Add("@id",SqlDbType.Int).Value=virtualId;if(await cmd.ExecuteNonQueryAsync()!=1)throw new ApiError(409,"Registro deixou de existir durante a operação.");}
                }
            }
            int RealPoint(int value)=>maps["TRANSPONDERS"].TryGetValue(value,out var id)?id:value;
            var oldLinks=before["__plant"].Select(l=>(Child:WorkflowRules.Int(l,"Child"),Parent:WorkflowRules.Int(l,"Parent"))).ToHashSet();
            var newLinks=after["__plant"].Select(l=>(Child:RealPoint(WorkflowRules.Int(l,"Child")),Parent:RealPoint(WorkflowRules.Int(l,"Parent")))).ToHashSet();
            // Só associações explicitamente retiradas são removidas; cadastros/pontos nunca são apagados.
            foreach(var link in oldLinks.Except(newLinks)){
                await using var cmd=Command(cn,"DELETE FROM [dbo].[BLOCK] WHERE [IdNipple]=@child AND [IdParentNipple]=@parent",tx);
                cmd.Parameters.Add("@child",SqlDbType.VarChar,255).Value=link.Child.ToString();cmd.Parameters.Add("@parent",SqlDbType.VarChar,255).Value=link.Parent.ToString();await cmd.ExecuteNonQueryAsync();
            }
            foreach(var link in newLinks.Except(oldLinks)){
                await using var cmd=Command(cn,"INSERT INTO [dbo].[BLOCK] ([IdNipple],[IdParentNipple]) VALUES (@child,@parent)",tx);
                cmd.Parameters.Add("@child",SqlDbType.VarChar,255).Value=link.Child.ToString();cmd.Parameters.Add("@parent",SqlDbType.VarChar,255).Value=link.Parent.ToString();await cmd.ExecuteNonQueryAsync();
            }
            var previousPoints=before["TRANSPONDERS"].ToDictionary(p=>WorkflowRules.Int(p,"TransponderID"));
            var modifiedPoints=after["TRANSPONDERS"].Where(row=>!previousPoints.TryGetValue(WorkflowRules.Int(row,"TransponderID"),out var old)||!JsonNode.DeepEquals(old,row));
            var oldComponents=before["COMPONENTS"].ToDictionary(c=>WorkflowRules.Int(c,"ComponentID"));
            var changedComponents=after["COMPONENTS"].Where(c=>!oldComponents.TryGetValue(WorkflowRules.Int(c,"ComponentID"),out var old)||!JsonNode.DeepEquals(c,old)).ToArray();
            var components=modifiedPoints.Select(p=>WorkflowRules.Int(p,"ComponentID")).Concat(changedComponents.Select(c=>WorkflowRules.Int(c,"ComponentID"))).Distinct().ToArray();
            var machines=changedComponents.Where(c=>oldComponents.ContainsKey(WorkflowRules.Int(c,"ComponentID"))).Select(c=>WorkflowRules.Int(oldComponents[WorkflowRules.Int(c,"ComponentID")],"MachineryID")).ToHashSet();
            foreach(var key in components){
                var actual=maps["COMPONENTS"].TryGetValue(key,out var mapped)?mapped:key;
                await using var cmd=Command(cn,"UPDATE [dbo].[COMPONENTS] SET [ProgrammedRFID]=255 OUTPUT INSERTED.[MachineryID] WHERE [ComponentID]=@id",tx);
                cmd.Parameters.Add("@id",SqlDbType.Int).Value=actual;var value=await cmd.ExecuteScalarAsync();if(value is not null && value!=DBNull.Value)machines.Add(Convert.ToInt32(value));
            }
            foreach(var machine in machines){await using var cmd=Command(cn,"UPDATE [dbo].[MACHINERY] SET [ProgrammedRFID]=255 WHERE [MachineID]=@id",tx);cmd.Parameters.Add("@id",SqlDbType.Int).Value=machine;await cmd.ExecuteNonQueryAsync();}
            await using(var cmd=Command(cn,"UPDATE [dbo].[DATE_MODIF] SET [DateModifArborescence]=GETDATE(),[DateModifGraisseurs]=GETDATE()",tx))await cmd.ExecuteNonQueryAsync();
            var resultEntity=WorkflowRules.Text(result,"entity");var resultId=WorkflowRules.Int(result,"id");
            if(maps.TryGetValue(resultEntity,out var map)&&map.TryGetValue(resultId,out var actualId))result["id"]=actualId;
            if(preview){await Rollback();result["preview"]=true;result["committed"]=false;result["version"]=version;}
            else{await tx.CommitAsync();result["committed"]=true;result["source"]="sqlserver";result.Remove("version");}
            return result;
        }catch(SqlException e) when(e.Number is 8152 or 2628 or 8115 or 2601 or 2627){
            await Rollback();throw new ApiError(400,"Valor excede o limite ou viola a unicidade do banco legado. Nenhuma alteração foi confirmada.");
        }catch{await Rollback();throw;}
    }
}
