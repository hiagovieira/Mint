using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

sealed partial class SqlReadStore
{
    const string ModuleHistoryColumns="IdHistory,RFID,LubrifiantDate,Type,QtyInjected,PressMeasured,QtyRef,PressRef,IdNipple,DureeGraissage,IdError,CommentError,PlannedDate,StatutMach,IdComp,IdLub,IdReport,NbrConnect,TolGraisse,TolPression,Remarque,NomGraisseur,Frequence,Anomalie,QtyFuite,QtyBouchon,LubricatorName,IdMach,NumSerieModule,Comment";
    async Task<JsonArray> ModuleQuery(SqlConnection cn,SqlTransaction tx,string sql,params (string,object)[] parameters)
    {
        await using var cmd=ConfigurationCommand(cn,sql,tx);foreach(var (key,value) in parameters)cmd.Parameters.AddWithValue(key,value);await using var reader=await cmd.ExecuteReaderAsync();var rows=new JsonArray();
        while(await reader.ReadAsync()){var row=new JsonObject();for(var i=0;i<reader.FieldCount;i++)row[reader.GetName(i)]=reader.IsDBNull(i)?null:JsonSerializer.SerializeToNode(reader.GetValue(i));rows.Add(row);}return rows;
    }
    async Task<string> ModuleReportSignature(SqlConnection cn,SqlTransaction tx,int reportId)
    {
        var header=await ModuleQuery(cn,tx,"SELECT DateReport,IdReportHistory,NbrTotPoint,NomPlanification,Comment FROM dbo.HISTORY_REPORT WITH(HOLDLOCK) WHERE IdReportHistory=@id ORDER BY IdReportHistory",("@id",reportId));
        var rows=await ModuleQuery(cn,tx,"SELECT "+ModuleHistoryColumns+" FROM dbo.HISTORY WITH(HOLDLOCK) WHERE IdReport=@id ORDER BY IdHistory",("@id",reportId));
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{header,rows})));
    }
    public async Task<JsonObject> ModuleChoices()
    {
        await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);var data=await ReadModuleData(cn,tx);
        var planning=new JsonArray();foreach(var p in data["SCHEDULES"].Where(p=>ModuleString(p,"Status").Trim()=="ACTIVATED"))planning.Add(new JsonObject{["id"]=ModuleInt(p,"PlanningID"),["name"]=ModuleString(p,"SchedulesName"),["date"]=p["PlannedDate"]?.DeepClone(),["performedDate"]=p["PerformedDate"]?.DeepClone(),["comment"]=p["Comment"]?.DeepClone(),["groups"]=ModuleString(p,"GroupTransponderID"),["PlanningID"]=ModuleInt(p,"PlanningID"),["SchedulesName"]=ModuleString(p,"SchedulesName")});
        var lubricators=new JsonArray();foreach(var p in data["LUBRICATOR"].Where(p=>string.IsNullOrWhiteSpace(ModuleString(p,"Status"))||ModuleString(p,"Status").Trim()=="ACTIVATED"))lubricators.Add(new JsonObject{["id"]=ModuleInt(p,"IdLubricator"),["name"]=ModuleString(p,"LubricatorName"),["IdLubricator"]=ModuleInt(p,"IdLubricator"),["LubricatorName"]=ModuleString(p,"LubricatorName")});
        var errors=new JsonArray();foreach(var p in data["ERROR_MSG"])errors.Add(new JsonObject{["id"]=ModuleInt(p,"IdError"),["name"]=ModuleString(p,"ErrorMsg"),["IdError"]=ModuleInt(p,"IdError"),["ErrorMsg"]=ModuleString(p,"ErrorMsg")});
        var modules=await ModuleQuery(cn,tx,"SELECT IdModule AS id,ModuleName AS name,NumSerie AS serial FROM dbo.MODULE WITH(HOLDLOCK) WHERE Statut='ACTIVATED' ORDER BY IdModule");tx.Commit();
        return new JsonObject{["planning"]=planning,["lubricators"]=lubricators,["errors"]=errors,["modules"]=modules,["version"]=ConfigurationVersion(data)};
    }
    public async Task<JsonObject> ModuleReports(int skip=0,int take=200)
    {
        if(skip<0||take is <1 or >500)throw new ApiError(400,"Página de relatórios inválida.");await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        var items=await ModuleQuery(cn,tx,"SELECT r.IdReportHistory AS id,r.DateReport AS date,r.NomPlanification AS name,r.Comment AS comment,r.NbrTotPoint AS points,(SELECT COUNT(*) FROM dbo.HISTORY h WHERE h.IdReport=r.IdReportHistory AND h.Type=0) AS normal,(SELECT COUNT(*) FROM dbo.HISTORY h WHERE h.IdReport=r.IdReportHistory AND h.Type=1) AS anomalies,(SELECT COUNT(*) FROM dbo.HISTORY h WHERE h.IdReport=r.IdReportHistory AND h.Type=2) AS unknown,(SELECT COUNT(*) FROM dbo.HISTORY h WHERE h.IdReport=r.IdReportHistory AND h.Type=3) AS forgotten FROM dbo.HISTORY_REPORT r WITH(HOLDLOCK) ORDER BY r.DateReport DESC,r.IdReportHistory DESC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY",("@skip",skip),("@take",take));
        await using var count=ConfigurationCommand(cn,"SELECT COUNT_BIG(*) FROM dbo.HISTORY_REPORT WITH(HOLDLOCK)",tx);var total=Convert.ToInt64(await count.ExecuteScalarAsync());tx.Commit();return new JsonObject{["items"]=items,["total"]=total,["skip"]=skip,["take"]=take};
    }
    public async Task<JsonObject> ModuleReport(int id)
    {
        if(id<0)throw new ApiError(400,"Relatório inválido.");await using var cn=Connection();await cn.OpenAsync();using var tx=cn.BeginTransaction(IsolationLevel.Serializable);
        var headers=await ModuleQuery(cn,tx,"SELECT DateReport AS date,IdReportHistory AS id,NbrTotPoint AS points,NomPlanification AS name,Comment AS comment FROM dbo.HISTORY_REPORT WITH(HOLDLOCK) WHERE IdReportHistory=@id",("@id",id));
        if(headers.Count==0)throw new ApiError(404,"Relatório de execução não encontrado.");if(headers.Count!=1)throw new ApiError(409,"Identificador de relatório ambíguo.");
        var columns=string.Join(',',ModuleHistoryColumns.Split(',').Select(c=>"h."+Q(c)));
        var rows=await ModuleQuery(cn,tx,"SELECT TOP(10001) "+columns+",p.TransponderName AS pointName,c.ComponentName AS componentName,m.MachineName AS machineName,l.LubricantName AS lubricantName,e.ErrorMsg AS errorName FROM dbo.HISTORY h WITH(HOLDLOCK) LEFT JOIN dbo.TRANSPONDERS p WITH(HOLDLOCK) ON p.TransponderID=h.IdNipple LEFT JOIN dbo.COMPONENTS c WITH(HOLDLOCK) ON c.ComponentID=h.IdComp LEFT JOIN dbo.MACHINERY m WITH(HOLDLOCK) ON m.MachineID=h.IdMach LEFT JOIN dbo.LUBRICANTS l WITH(HOLDLOCK) ON l.LubricantID=h.IdLub LEFT JOIN dbo.ERROR_MSG e WITH(HOLDLOCK) ON e.IdError=h.IdError WHERE h.IdReport=@id ORDER BY h.IdHistory",("@id",id));if(rows.Count>10000)throw new ApiError(413,"O relatório excede 10.000 registros; use o relatório do desktop para este volume.");
        var comments=await ModuleQuery(cn,tx,"SELECT Remarque FROM dbo.HISTORY_REPORT_COMMENT WITH(HOLDLOCK) WHERE IdReport=@id",("@id",id));tx.Commit();
        var counts=new JsonObject{["total"]=rows.Count,["normal"]=rows.Count(x=>ModuleInt(x!.AsObject(),"Type")==0),["anomalies"]=rows.Count(x=>ModuleInt(x!.AsObject(),"Type")==1),["unknown"]=rows.Count(x=>ModuleInt(x!.AsObject(),"Type")==2),["forgotten"]=rows.Count(x=>ModuleInt(x!.AsObject(),"Type")==3)};
        return new JsonObject{["header"]=headers[0]!.DeepClone(),["rows"]=rows,["counts"]=counts,["comment"]=string.Join(Environment.NewLine,comments.OfType<JsonObject>().Select(c=>ModuleString(c,"Remarque")))};
    }
}
