using System.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

sealed partial class SqlReadStore
{
    public async Task<List<JsonObject>> TrackingLubricators(){await using var cn=Connection();await cn.OpenAsync();await using var cmd=ConfigurationCommand(cn,"SELECT IdLubricator,LubricatorName,RFID FROM dbo.LUBRICATOR");await using var reader=await cmd.ExecuteReaderAsync();var rows=new List<JsonObject>();while(await reader.ReadAsync())rows.Add(new JsonObject{["IdLubricator"]=reader.GetInt32(0),["LubricatorName"]=reader.IsDBNull(1)?"":reader.GetString(1),["RFID"]=reader.IsDBNull(2)?"":reader.GetString(2)});return rows;}
    public async Task<string> LubricatorDisplayName(string login){await using var cn=Connection();await cn.OpenAsync();await using var cmd=ConfigurationCommand(cn,"SELECT TOP(1) UserName FROM dbo.USERS WHERE Login=@login");cmd.Parameters.AddWithValue("@login",login);var name=Convert.ToString(await cmd.ExecuteScalarAsync())?.Trim();return string.IsNullOrEmpty(name)?login:name;}
    static string Q(string n)=>"["+n+"]";
    SqlCommand ConfigurationCommand(SqlConnection cn,string sql,SqlTransaction? tx=null)=>Command(cn,sql.Replace("dbo.",Q(configurationSchema)+".",StringComparison.Ordinal),tx);
    static string ConfigurationColumns(ConfigurationTab t)=>string.Join(',',t.Fields.Where(f=>f.Type!="password" && (t.Table!="GROUPES"||f.Name=="GroupeName")).Select(f=>f.Name).Concat(t.Key==""?[]:new[]{t.Key}).Distinct().Select(Q));
    static string ConfigurationVersion(Dictionary<string,List<JsonObject>> data)=>'"'+Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(data)))+'"';
    static Dictionary<string,List<JsonObject>> PublicConfiguration(Dictionary<string,List<JsonObject>> data)=>data.ToDictionary(p=>p.Key,p=>p.Value.Select(r=>{var copy=(JsonObject)r.DeepClone();copy.Remove("__credential");return copy;}).ToList());
    async Task<Dictionary<string,List<JsonObject>>> ReadConfiguration(SqlConnection cn,SqlTransaction tx)
    {
        var data=new Dictionary<string,List<JsonObject>>();
        foreach(var t in ConfigurationSchema.Tabs)
        {
            var columns=ConfigurationColumns(t)+(t.Table=="USERS"?",[Password]":"");
            await using var cmd=ConfigurationCommand(cn,"SELECT "+columns+" FROM dbo."+Q(t.Table)+" WITH(HOLDLOCK)"+(t.Key!=""?" ORDER BY "+Q(t.Key):""),tx);
            await using var r=await cmd.ExecuteReaderAsync();var rows=new List<JsonObject>();
            while(await r.ReadAsync())
            {
                var row=new JsonObject();for(int i=0;i<r.FieldCount;i++)
                {var name=r.GetName(i);var v=r.IsDBNull(i)?null:r.GetValue(i);if(name=="Password"){row["__credential"]=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Convert.ToString(v)??"")));continue;}row[name]=JsonSerializer.SerializeToNode(v);}
                rows.Add(row);
            }
            data[t.Table]=rows;
        }
        foreach(var (name,columns,key) in new[]{("USER_RIGHT","*","UserRightID"),("LANGUAGES","LanguageID,LanguageName","LanguageID"),("TRANSPONDERS","TransponderID,GreaseQuantity,GreaseUnit,LubricantsID,ProgrammedRFID","TransponderID")})
        {
            await using var cmd=ConfigurationCommand(cn,$"SELECT {columns} FROM dbo.{Q(name)} WITH(HOLDLOCK) ORDER BY {Q(key)}",tx);
            await using var r=await cmd.ExecuteReaderAsync();var rows=new List<JsonObject>();
            while(await r.ReadAsync()){var row=new JsonObject();for(int i=0;i<r.FieldCount;i++)row[r.GetName(i)]=r.IsDBNull(i)?null:JsonSerializer.SerializeToNode(r.GetValue(i));rows.Add(row);}data[name]=rows;
        }
        return data;
    }
    public async Task<object> ConfigurationSnapshot()
    {
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        var data=await ReadConfiguration(cn,tx);tx.Commit();
        return new{tabs=ConfigurationSchema.Tabs,tables=PublicConfiguration(data),version=ConfigurationVersion(data),writable=TreeWritesEnabled,hardwareAvailable=false};
    }
    static object SqlValue(JsonNode? value)=>value==null?DBNull.Value:value is JsonValue j&&j.TryGetValue<bool>(out var b)?b:value is JsonValue date&&date.TryGetValue<DateTime>(out var timestamp)?timestamp:value is JsonValue n&&n.TryGetValue<int>(out var i)?i:value is JsonValue d&&d.TryGetValue<decimal>(out var number)?number:value.ToString();
    async Task<int> ConfigurationExecute(SqlConnection cn,SqlTransaction tx,string sql,params (string,object)[] parameters)
    {await using var cmd=ConfigurationCommand(cn,sql,tx);foreach(var (name,v) in parameters)cmd.Parameters.AddWithValue(name,v);return await cmd.ExecuteNonQueryAsync();}
    async Task<int> ConfigurationInsert(SqlConnection cn,SqlTransaction tx,ConfigurationTab tab,JsonObject fields)
    {
        if(tab.Table=="CONFIG_PLANNING")
        {
            var columns=fields.Select(p=>p.Key).ToArray();await using var planning=ConfigurationCommand(cn,"SET IDENTITY_INSERT dbo.CONFIG_PLANNING ON; BEGIN TRY INSERT dbo.CONFIG_PLANNING (IdConfigPlanning,"+string.Join(',',columns.Select(Q))+") OUTPUT INSERTED.IdConfigPlanning VALUES (1,"+string.Join(',',columns.Select((_,i)=>"@v"+i))+"); SET IDENTITY_INSERT dbo.CONFIG_PLANNING OFF; END TRY BEGIN CATCH SET IDENTITY_INSERT dbo.CONFIG_PLANNING OFF; THROW; END CATCH",tx);
            for(int i=0;i<columns.Length;i++)planning.Parameters.AddWithValue("@v"+i,SqlValue(fields[columns[i]]));return Convert.ToInt32(await planning.ExecuteScalarAsync());
        }
        var names=fields.Select(p=>p.Key).ToArray();await using var cmd=ConfigurationCommand(cn,$"INSERT dbo.{Q(tab.Table)} ({string.Join(',',names.Select(Q))}) "+(tab.Key!=""?$"OUTPUT INSERTED.{Q(tab.Key)} ":"")+$"VALUES ({string.Join(',',names.Select((_,i)=>"@v"+i))})",tx);
        for(int i=0;i<names.Length;i++)cmd.Parameters.AddWithValue("@v"+i,SqlValue(fields[names[i]]));if(tab.Key==""){await cmd.ExecuteNonQueryAsync();return 0;}return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
    async Task ConfigurationUpdate(SqlConnection cn,SqlTransaction tx,string table,string key,object id,JsonObject values)
    {
        if(values.Count==0)return;
        var names=values.Select(p=>p.Key).ToArray();var parameters=names.Select((n,i)=>("@v"+i,SqlValue(values[n]))).Append(("@id",id)).ToArray();
        var count=await ConfigurationExecute(cn,tx,$"UPDATE dbo.{Q(table)} SET {string.Join(',',names.Select((n,i)=>Q(n)+"=@v"+i))}"+(key!=""?$" WHERE {Q(key)}=@id":""),parameters);
        if(count!=1)throw new ApiError(409,"Configuração ausente ou ambígua. Nenhuma alteração confirmada.");
    }
    static bool Active(JsonObject row,string status)=>row[status]?.ToString().Trim()=="ACTIVATED";
    static void ConfigurationReference(Dictionary<string,List<JsonObject>> data,string table,string key,JsonNode? value)
    {if(!data[table].Any(r=>r[key]?.ToString()==value?.ToString()))throw new ApiError(400,"Referência não encontrada: "+table);}
    async Task ValidateConfigurationSqlText(SqlConnection cn,SqlTransaction tx,ConfigurationTab tab,JsonObject values)
    {
        foreach(var f in tab.Fields.Where(f=>f.Type is "text" or "password" && values.ContainsKey(f.Name)))
        {
            var text=values[f.Name]?.ToString()??"";await using var cmd=ConfigurationCommand(cn,"SELECT CONVERT(nvarchar(255),CONVERT(varchar(255),@value))",tx);cmd.Parameters.Add("@value",SqlDbType.NVarChar,255).Value=text;
            if(Convert.ToString(await cmd.ExecuteScalarAsync())!=text)throw new ApiError(400,"O banco legado não suporta alguns caracteres deste campo: "+f.Label);
        }
    }
    public async Task<object> ConfigurationAction(JsonObject request,string? expected,ClaimsPrincipal user,bool preview=false,Action<JsonObject>? moduleLicenseGuard=null)
    {
        if(!TreeWritesEnabled)throw new ApiError(403,"Edição das configurações desabilitada no servidor.");
        if(string.IsNullOrEmpty(expected))throw new ApiError(428,"Recarregue a configuração antes de salvar.");
        if(request["confirmed"] is not JsonValue confirmation||!confirmation.TryGetValue<bool>(out var confirmed)||!confirmed)throw new ApiError(400,"Confirme a operação antes de salvar.");
        var tab=ConfigurationSchema.Get(request["tab"]?.ToString()??"");var action=request["action"]?.ToString()??"save";
        if(!new[]{"save","create","delete","remove","replace","convert"}.Contains(action))throw new ApiError(400,"Operação inválida.");
        if(action=="remove"&&tab.Table!="MODULE")throw new ApiError(400,"A exclusão definitiva está disponível somente para módulos.");
        if(action=="create"&&!tab.Create)throw new ApiError(400,"Esta aba não permite adicionar registros.");
        if(tab.Table is "USERS" or "GROUPES" && !user.HasClaim("right","AdminPassword"))throw new ApiError(403,"Seu perfil não permite administrar usuários e permissões.");
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        await ConfigurationExecute(cn,tx,"SET XACT_ABORT ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON;");
        var data=await ReadConfiguration(cn,tx);
        if(ConfigurationVersion(data)!=expected)throw new ApiError(412,"As configurações foram alteradas por outra sessão. Recarregue e revise antes de salvar.");
        var id=request["id"]?.ToString()??"";
        if(tab.Singleton&&data[tab.Table].Count>1)throw new ApiError(409,"A aba precisa ter no máximo um registro de configuração no banco.");
        var existing=tab.Singleton?data[tab.Table].SingleOrDefault():data[tab.Table].SingleOrDefault(r=>r[tab.Key]?.ToString()==id);
        if(action!="create"&&existing==null&&!(tab.Singleton&&action=="save"))throw new ApiError(404,"Configuração não encontrada.");
        var fields=(JsonObject)(request["values"] as JsonObject??new JsonObject()).DeepClone();
        byte[]? stagedImage=null;string? stagedImagePath=null;
        if(tab.Table=="NIPPLES"&&action is "save" or "create")
        {
            if(request["image"] is {} image)
            {
                byte[] bytes;try{bytes=Convert.FromBase64String(image.ToString());}catch(FormatException){throw new ApiError(400,"Imagem inválida.");}
                var ext=ImageExtension(bytes);if(bytes.Length>1024*1024||ext==null)throw new ApiError(400,"Envie PNG, JPEG, GIF ou BMP de até 1 MB.");
                var directory=Path.Combine(Path.GetDirectoryName(changesDirectory)!,"ConfigurationImages");Directory.CreateDirectory(directory);
                var path=Path.GetFullPath(Path.Combine(directory,Guid.NewGuid().ToString("N")+ext));if(path.Length>255)throw new ApiError(400,"Pasta de imagens excede o limite do legado.");
                stagedImage=bytes;stagedImagePath=path;fields["ImgPath"]=path;
            }
            else if(existing==null||fields["ImgPath"]?.ToString()!=existing["ImgPath"]?.ToString())throw new ApiError(400,"Selecione um arquivo de imagem para o tipo.");
        }
        var values=action is "save" or "create"?ConfigurationSchema.Validate(tab,fields,action=="create"):new JsonObject();
        if(tab.Table=="MODULE"&&action is "save" or "create")moduleLicenseGuard?.Invoke(values);
        var auditData=PublicConfiguration(data);
        if(action is "save" or "create")
        {
            await ValidateConfigurationSqlText(cn,tx,tab,values);
            if(tab.Table=="CONFIG"&&values["TransfertAllData"]?.ToString()!="true")throw new ApiError(400,"Transferir todos os dados deve permanecer habilitado, como no legado.");
            if(tab.Table=="CONFIG"&&values["LanguageUsed"] is {} language&&!data["LANGUAGES"].Any(l=>l["LanguageName"]?.ToString()==language.ToString()))await ConfigurationExecute(cn,tx,"INSERT dbo.LANGUAGES(LanguageName,ID) VALUES(@name,@culture)",("@name",language.ToString()),("@culture",language.ToString() switch{"English"=>1033,"Français"=>1036,_=>1046}));
            foreach(var f in tab.Fields.Where(f=>f.Reference!=null&&values.ContainsKey(f.Name)))
            {
                var key=f.Reference switch{"GROUPES"=>"GroupeID","LUBRICANTS"=>"LubricantID",_=>"LanguageName"};ConfigurationReference(data,f.Reference!,key,values[f.Name]);
            }
            if(tab.Table=="USERS")
            {
                if(existing?["Login"]?.ToString().Equals("admin",StringComparison.OrdinalIgnoreCase)==true)throw new ApiError(409,"O usuário ADMIN é protegido, como no legado.");
                if(existing!=null&&existing["Login"]?.ToString()==user.Identity?.Name&&(values["Login"]?.ToString()!=existing["Login"]?.ToString()||values["Status"]?.ToString()!="ACTIVATED"||values["GroupesID"]?.ToString()!=existing["GroupesID"]?.ToString()))throw new ApiError(409,"Não altere seu próprio login, perfil ou situação durante a sessão.");
            }
            if(tab.Table=="GROUPES")
            {
                var rights=data["USER_RIGHT"].Where(r=>r["GroupesID"]?.ToString()==id).ToList();
                if(rights.Count!=1)throw new ApiError(409,"O perfil precisa ter exatamente um registro de permissões.");
                var changes=new JsonObject();foreach(var p in values.Where(p=>p.Key!="GroupeName"))changes[p.Key]=p.Value?.DeepClone();
                await ConfigurationUpdate(cn,tx,"USER_RIGHT","GroupesID",id,changes);
                values=new JsonObject{["GroupeName"]=values["GroupeName"]?.DeepClone()};
            }
            if(!tab.Singleton&&tab.Display!="ImgPath"&&values[tab.Display] is {} name&&data[tab.Table].Any(r=>r[tab.Key]?.ToString()!=id&&string.Equals(r[tab.Display]?.ToString().Trim(),name.ToString().Trim(),StringComparison.OrdinalIgnoreCase)))throw new ApiError(409,"Já existe um registro com esse nome.");
            if(tab.Table=="MODULE")
            {
                var serial=values["NumSerie"]?.ToString();if(!string.IsNullOrEmpty(serial)&&data["MODULE"].Any(r=>r["IdModule"]?.ToString()!=id&&r["NumSerie"]?.ToString()==serial))throw new ApiError(409,"Número de série já cadastrado.");
                if(long.Parse(values["PMAXref"]!.ToString())<=long.Parse(values["P0ref"]!.ToString()))throw new ApiError(400,"ADC de referência deve ser maior que o ADC de pressão zero.");
                if(action=="create"){values["RefNipple"]=1;values["DateLastTransfert"]=JsonSerializer.SerializeToNode(DateTime.Now);}
            }
            if(action=="create"||tab.Singleton&&existing==null)
            {
                id=(await ConfigurationInsert(cn,tx,tab,values)).ToString();
                if(tab.Table=="LUBRICATOR")await ConfigurationUpdate(cn,tx,tab.Table,tab.Key,id,new JsonObject{["RFID"]=(0x6000000000L+int.Parse(id)).ToString("X10")});
            }
            else
            {
                if(tab.Table=="LUBRICATOR")
                {var rfid=existing!["RFID"]?.ToString().Replace(" ","").Replace("-","").ToUpperInvariant()??"";values["RFID"]=rfid.Length==10&&rfid.All(Uri.IsHexDigit)?rfid:(0x6000000000L+int.Parse(id)).ToString("X10");}
                await ConfigurationUpdate(cn,tx,tab.Table,tab.Key,id,values);
            }
        }
        else if(action=="remove")
        {
            if(existing!["Statut"]?.ToString().Trim()!="DISABLED")throw new ApiError(409,"Desative o módulo antes de excluir definitivamente o cadastro.");
            var serial=existing["NumSerie"]?.ToString().Trim()??"";
            // Cadastros legados duplicados podem compartilhar a série fixa do desktop.
            // Os vínculos por série continuam resolvíveis enquanto outro cadastro permanecer.
            var duplicate=data["MODULE"].Any(m=>m["IdModule"]?.ToString()!=id&&m["NumSerie"]?.ToString().Trim()==serial);
            // O legado relaciona a série, não IdModule, aos históricos e rotas enviadas.
            await using var check=ConfigurationCommand(cn,"SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.HISTORY WITH(UPDLOCK,HOLDLOCK) WHERE LTRIM(RTRIM(NumSerieModule))=@serial OR TRY_CONVERT(bigint,NumSerieModule)=@number) OR EXISTS(SELECT 1 FROM dbo.HISTORY_SEND_DATA WITH(UPDLOCK,HOLDLOCK) WHERE CONVERT(nvarchar(255),NumSerieModule)=@serial OR NumSerieModule=@number) THEN 1 ELSE 0 END",tx);
            check.Parameters.AddWithValue("@serial",serial);
            check.Parameters.Add("@number",SqlDbType.BigInt).Value=long.TryParse(serial,out var number)?number:DBNull.Value;
            if(Convert.ToInt32(await check.ExecuteScalarAsync())!=0&&!duplicate)throw new ApiError(409,"Este é o último cadastro desta série e possui histórico ou rota enviada. Mantenha-o desativado para preservar os vínculos. Cadastros duplicados podem ser excluídos sem apagar a rota.");
            try
            {
                var removed=await ConfigurationExecute(cn,tx,"DELETE dbo.MODULE WHERE IdModule=@id",("@id",id));
                if(removed!=1)throw new ApiError(409,"O cadastro mudou. Recarregue a lista antes de excluir.");
            }
            catch(SqlException e) when(e.Number==547){throw new ApiError(409,"O módulo possui vínculos no banco. Mantenha-o desativado.");}
        }
        else if(action=="delete")
        {
            if(tab.Status!=null)
            {
                if(tab.Table=="USERS"&&(existing!["Login"]?.ToString().Equals("admin",StringComparison.OrdinalIgnoreCase)==true||existing!["Login"]?.ToString()==user.Identity?.Name))throw new ApiError(409,"Não é permitido desativar ADMIN ou o usuário conectado.");
                await ConfigurationUpdate(cn,tx,tab.Table,tab.Key,id,new JsonObject{[tab.Status]="DISABLED"});
            }
            else if(tab.Table is "NIPPLES" or "ERROR_MSG")
            {
                // Tipos usados por módulos ou pontos não podem ser removidos.
                if(tab.Table=="NIPPLES")
                {await using var check=ConfigurationCommand(cn,"SELECT (SELECT COUNT(*) FROM dbo.MODULE WITH(HOLDLOCK) WHERE RefNipple=@id)+(SELECT COUNT(*) FROM dbo.TRANSPONDERS WITH(HOLDLOCK) WHERE NippleRef=@id OR NippleRef=@path)",tx);check.Parameters.AddWithValue("@id",id);check.Parameters.AddWithValue("@path",existing!["ImgPath"]?.ToString()??"");if(Convert.ToInt32(await check.ExecuteScalarAsync())>0)throw new ApiError(409,"Tipo utilizado por módulo ou ponto; remova a associação antes de excluir.");}
                if(tab.Table=="ERROR_MSG")
                {await using var check=ConfigurationCommand(cn,"SELECT COUNT(*) FROM dbo.HISTORY WITH(HOLDLOCK) WHERE IdError=@id",tx);check.Parameters.AddWithValue("@id",id);if(Convert.ToInt32(await check.ExecuteScalarAsync())>0)throw new ApiError(409,"Anomalia utilizada no histórico; preserve o registro para manter os relatórios.");}
                await ConfigurationExecute(cn,tx,$"DELETE dbo.{Q(tab.Table)} WHERE {Q(tab.Key)}=@id",("@id",id));
            }
            else throw new ApiError(400,"Não é permitido remover esta configuração.");
        }
        else if(action=="replace"&&tab.Table=="LUBRICANTS")
        {
            var replacement=ConfigurationSchema.Validate(tab,fields,true);
            await ValidateConfigurationSqlText(cn,tx,tab,replacement);
            if(data["LUBRICANTS"].Any(r=>string.Equals(r["LubricantName"]?.ToString(),replacement["LubricantName"]?.ToString(),StringComparison.OrdinalIgnoreCase)))throw new ApiError(409,"Nome de lubrificante já cadastrado.");
            var newId=await ConfigurationInsert(cn,tx,tab,replacement);
            await ConfigurationExecute(cn,tx,"UPDATE dbo.TRANSPONDERS SET LubricantsID=@new,ProgrammedRFID=255 WHERE LubricantsID=@old; UPDATE dbo.MODULE SET IdLubrifiant=@new WHERE IdLubrifiant=@old; UPDATE dbo.LUBRICANTS SET LubricantStatus='DISABLED' WHERE LubricantID=@old",("@new",newId),("@old",id));
        }
        else if(action=="convert"&&tab.Table=="CONFIG")
        {
            var unit=fields["GreaseUnity"]?.ToString();if(unit!="gr"&&unit!="cm³")throw new ApiError(400,"Unidade inválida.");
            foreach(var point in data["TRANSPONDERS"].Where(p=>p["GreaseUnit"]?.ToString() is "gr" or "cm³" && p["GreaseUnit"]!.ToString()!=unit))
            {
                var lubricant=data["LUBRICANTS"].SingleOrDefault(l=>l["LubricantID"]?.ToString()==point["LubricantsID"]?.ToString());
                if(!decimal.TryParse(lubricant?["LubricantDensity"]?.ToString(),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var density)||!decimal.TryParse(point["GreaseQuantity"]?.ToString(),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var quantity))throw new ApiError(409,"Existem pontos sem densidade ou quantidade válida. Corrija antes da conversão.");
                var converted=ConfigurationSchema.ConvertQuantity(quantity,density,unit);
                await ConfigurationExecute(cn,tx,"UPDATE dbo.TRANSPONDERS SET GreaseQuantity=@quantity,GreaseUnit=@unit,ProgrammedRFID=255 WHERE TransponderID=@id",("@quantity",converted),("@unit",unit),("@id",point["TransponderID"]!.ToString()));
            }
            await ConfigurationExecute(cn,tx,"UPDATE dbo.CONFIG SET GreaseUnity=@unit",("@unit",unit));
        }
        else throw new ApiError(400,"Operação não disponível para esta aba.");
        if(tab.Table is "USERS" or "GROUPES")ConfigurationSchema.DemandActiveAdministrator(await ReadConfiguration(cn,tx));
        var markers=await ConfigurationExecute(cn,tx,"UPDATE dbo.DATE_MODIF WITH(UPDLOCK,HOLDLOCK) SET DateModifString=GETDATE()"+(tab.Table=="LUBRICATOR"?",DateModifGraisseurs=GETDATE()":"")+((action is "convert" or "replace")?",DateModifArborescence=GETDATE()":""));
        if(markers==0)await ConfigurationExecute(cn,tx,"INSERT dbo.DATE_MODIF(IDDateModif,DateModifString,DateModifArborescence,DateModifGraisseurs) VALUES(1,GETDATE(),GETDATE(),GETDATE())");
        else if(markers!=1)throw new ApiError(409,"Os marcadores de sincronização estão duplicados. Nenhuma alteração confirmada.");
        Directory.CreateDirectory(changesDirectory);
        var audit=new{operation="configuration",tab=tab.Id,action,id,user=user.Identity?.Name,at=DateTimeOffset.UtcNow,preview,before=auditData};
        await File.WriteAllTextAsync(Path.Combine(changesDirectory,"config-"+Guid.NewGuid().ToString("N")+".json"),JsonSerializer.Serialize(audit));
        if(!preview&&stagedImage!=null)await File.WriteAllBytesAsync(stagedImagePath!,stagedImage);
        if(preview)tx.Rollback();else tx.Commit();return new{ok=true,id,preview};
    }
    static string? ImageExtension(byte[] b)=>b.Length<12?null:b[0]==0x89&&b[1]==0x50&&b[2]==0x4e&&b[3]==0x47?".png":b[0]==0xff&&b[1]==0xd8&&b[2]==0xff?".jpg":Encoding.ASCII.GetString(b,0,6) is "GIF87a" or "GIF89a"?".gif":b[0]==0x42&&b[1]==0x4d?".bmp":null;
    public async Task<(byte[] Bytes,string Mime)> ConfigurationImage(int id)
    {
        await using var cn=Connection();await cn.OpenAsync();await using var cmd=ConfigurationCommand(cn,"SELECT ImgPath FROM dbo.NIPPLES WHERE NumNipple=@id");cmd.Parameters.AddWithValue("@id",id);
        var path=Convert.ToString(await cmd.ExecuteScalarAsync());if(string.IsNullOrEmpty(path)||!File.Exists(path))throw new ApiError(404,"Imagem não disponível no servidor.");
        if(new FileInfo(path).Length>1024*1024)throw new ApiError(400,"Imagem maior que 1 MB.");var bytes=await File.ReadAllBytesAsync(path);var ext=ImageExtension(bytes);if(ext==null)throw new ApiError(400,"Formato de imagem não suportado.");
        return(bytes,ext switch{".png"=>"image/png",".jpg"=>"image/jpeg",".gif"=>"image/gif",_=>"image/bmp"});
    }
}
