using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

sealed partial class SqlReadStore
{
    readonly SemaphoreSlim planningGate=new(1,1);
    public async Task<object> GenerateSql(RecurrenceRequest request,string key,string actor,bool preview)
    {
        if(!TreeWritesEnabled)throw new ApiError(403,"Escrita SQL desabilitada.");
        if(key.Length is <8 or >100||key.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='-'&&c!='_'))throw new ApiError(400,"Chave de operação inválida.");
        if(request.Name?.Length>200||request.Comment?.Length>255)throw new ApiError(400,"Nome até 200 e comentário até 255 caracteres.");
        if(request.UseConfiguration&&request.Frequency!="days"&&request.Every!=1)throw new ApiError(400,"Os padrões legados do F2 usam intervalo 1. Para outro intervalo, desmarque os padrões e use passos de dias, meses ou anos.");
        if(!request.UseConfiguration&&request.Frequency is "daily" or "weekly")throw new ApiError(400,"No SQL, diária/semanal usam os padrões compartilhados do F2. Para intervalo livre, selecione A cada N dias.");
        _=Recurrence.Expand(request with{Weekdays=request.UseConfiguration&&request.Frequency=="weekly"?[1]:request.Weekdays});
        await planningGate.WaitAsync();
        try{
            await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
            await ConfigurationExecute(cn,tx,"SET XACT_ABORT ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON;");
            var data=new Dictionary<string,List<JsonObject>>();
            foreach(var entity in Schema.Entities){
                await using var cmd=ConfigurationCommand(cn,"SELECT TOP(50001) "+Columns(entity)+" FROM dbo."+Q(entity.Name)+" WITH(UPDLOCK,HOLDLOCK) ORDER BY "+Q(entity.IdField),tx);
                await using var r=await cmd.ExecuteReaderAsync();var rows=new List<JsonObject>();while(await r.ReadAsync())rows.Add(Row(r,entity));if(rows.Count>50000)throw new ApiError(413,"Planejamento excede limite de 50.000 registros por cadastro.");data[entity.Name]=rows;
            }
            var config=await ReadConfiguration(cn,tx);
            var normalized=request with{Name=request.Name!.Trim(),Groups=request.Groups.Order().ToArray()};
            var hash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(normalized)));
            Directory.CreateDirectory(changesDirectory);var ledgerPath=Path.Combine(changesDirectory,"recurrence-"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(configurationSchema+"\0"+actor+"\0"+key)))+".json");
            if(File.Exists(ledgerPath)){
                var old=JsonNode.Parse(await File.ReadAllTextAsync(ledgerPath))!.AsObject();if(old["hash"]?.ToString()!=hash)throw new ApiError(409,"Chave já utilizada com outro planejamento.");
                var ids=old["ids"]!.AsArray().Select(n=>n!.GetValue<int>()).ToArray();
                if(ids.All(id=>data["SCHEDULES"].Any(r=>WorkflowRules.Int(r,"PlanningID")==id))){tx.Rollback();return new{replayed=true,created=0,ids,dates=old["dates"]?.DeepClone()};}
            }
            var dates=request.UseConfiguration?ConfiguredPlanning.Expand(normalized,config["CONFIG_PLANNING"].SingleOrDefault()??throw new ApiError(409,"Configure os padrões do planejamento no F2.")):Recurrence.Expand(normalized);
            WorkflowRules.CompatibleGroups(normalized.Groups,data);
            var groupText=string.Join(';',normalized.Groups);if(groupText.Length>255)throw new ApiError(400,"Lista de grupos excede o limite do banco.");
            await ValidateConfigurationSqlText(cn,tx,new ConfigurationTab("planning","Planning","SCHEDULES","PlanningID","SchedulesName",[new("SchedulesName","Nome"),new("Comment","Comentário")]),new JsonObject{["SchedulesName"]=normalized.Name,["Comment"]=normalized.Comment??""});
            foreach(var date in dates)if(data["SCHEDULES"].Any(r=>WorkflowRules.Text(r,"SchedulesName").Equals(normalized.Name,StringComparison.OrdinalIgnoreCase)&&WorkflowRules.Text(r,"PlannedDate")==date.ToString("yyyy-MM-dd")&&WorkflowRules.Text(r,"GroupTransponderID").TrimEnd(';')==groupText))throw new ApiError(409,"Já existe ocorrência com esse nome, data e grupos.");
            if(preview){tx.Rollback();return new{preview=true,count=dates.Length,dates=dates.Select(d=>d.ToString("yyyy-MM-dd")).ToArray()};}
            var custom=!normalized.UseConfiguration||normalized.Frequency=="days";
            var type=custom?"Autre":normalized.Frequency switch{"daily"=>"Quotidienne","weekly"=>"Hebdo","monthly"=>"Mensuelle","yearly"=>"Annuelle",_=>"Autre"};
            await using var period=ConfigurationCommand(cn,"INSERT dbo.PERIODICITY(TypePeriodicity,StartPeriodicity,Unlimited,FinishAfter,FinishAt,HebdoWeekNumber,OtherType) OUTPUT INSERTED.IdPeriodicity VALUES(@type,@start,'false',@count,@end,@step,@other)",tx);
            period.Parameters.AddWithValue("@type",type);period.Parameters.AddWithValue("@start",dates[0].ToDateTime(TimeOnly.MinValue));period.Parameters.AddWithValue("@count",dates.Length.ToString());period.Parameters.AddWithValue("@end",string.IsNullOrEmpty(normalized.Until)?DBNull.Value:Recurrence.Date(normalized.Until).ToDateTime(TimeOnly.MinValue));period.Parameters.AddWithValue("@step",normalized.Frequency=="weekly"?normalized.WeeklyDays:normalized.Every);period.Parameters.AddWithValue("@other",custom?normalized.Frequency switch{"monthly"=>"Mois","yearly"=>"Année(s)",_=>"Jour(s)"}:"");var periodId=Convert.ToInt32(await period.ExecuteScalarAsync());
            var series=checked(data["SCHEDULES"].Select(r=>WorkflowRules.Int(r,"TypePlanning")).DefaultIfEmpty(0).Max()+1);var created=new List<int>();
            foreach(var date in dates){await using var cmd=ConfigurationCommand(cn,"INSERT dbo.SCHEDULES(PlannedDate,PerformedDate,SchedulesName,GroupTransponderID,Status,IdPeriodicity,TypePlanning,Comment) OUTPUT INSERTED.PlanningID VALUES(@date,NULL,@name,@groups,'ACTIVATED',@period,@series,@comment)",tx);cmd.Parameters.AddWithValue("@date",date.ToDateTime(TimeOnly.MinValue));cmd.Parameters.AddWithValue("@name",normalized.Name);cmd.Parameters.AddWithValue("@groups",groupText);cmd.Parameters.AddWithValue("@period",periodId);cmd.Parameters.AddWithValue("@series",series);cmd.Parameters.AddWithValue("@comment",normalized.Comment??"");created.Add(Convert.ToInt32(await cmd.ExecuteScalarAsync()));}
            var ledger=new{hash,ids=created,dates=dates.Select(d=>d.ToString("yyyy-MM-dd")).ToArray(),actor,periodId,series};await File.WriteAllTextAsync(ledgerPath,JsonSerializer.Serialize(ledger));
            tx.Commit();return new{created=created.Count,replayed=false,ids=created,ledger.dates,periodId,series};
        }finally{planningGate.Release();}
    }
}
