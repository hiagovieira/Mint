using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;

// Dedicated synthetic identity is never a real lubricator. Check it even when
// an older reader drops Flags, so test records cannot become production data.
static class ModuleTestRecords
{
    internal const string User="60000000-0000-4000-8000-FFFFFFFFFFFE";
    internal static bool IsTest(JsonObject record)=>Guid.TryParse(record["Usuario"]?.ToString(),out var user)&&user==Guid.Parse(User);
    internal static bool HasFlag(JsonObject record)=>uint.TryParse(record["Flags"]?.ToString(),NumberStyles.Integer,CultureInfo.InvariantCulture,out var flags)&&(flags&0x80000000)!=0;
    internal static bool ContainsTest(JsonArray records)=>records.OfType<JsonObject>().Any(IsTest);
    internal static void DemandProduction(JsonArray records)
    {
        if(ContainsTest(records))throw new ApiError(409,"O lote contém registros TESTE, sem lubrificação real. Baixe o relatório TESTE na prévia; este lote não pode concluir a rota nem ser gravado no histórico de produção.");
    }
    internal static string ReportHtml(JsonArray rows,string serial)
    {
        if(!rows.OfType<JsonObject>().Any(r=>r["simulated"]?.ToString()=="true"))throw new ApiError(400,"A prévia não contém registros TESTE.");
        string E(object? value)=>WebUtility.HtmlEncode(Convert.ToString(value,CultureInfo.InvariantCulture)??"");
        var html=new StringBuilder("<!doctype html><html lang=\"pt-BR\"><meta charset=\"utf-8\"><meta http-equiv=\"Content-Security-Policy\" content=\"default-src 'none'; style-src 'unsafe-inline'\"><title>Relatório TESTE — SLI</title><style>body{font:14px Arial;margin:30px;color:#123}h1{color:#b22}table{border-collapse:collapse;width:100%}td,th{padding:9px;border:1px solid #abc;text-align:left}th{background:#edf4fa}.test{font-weight:bold;color:#b22}@media print{body{margin:10mm}}</style><h1>Relatório TESTE — sem lubrificação real</h1><p>Módulo ");
        html.Append(E(serial)).Append(". Prévia de descarga para validação do relatório. Não gravado no histórico, não conclui pontos da rota. Quantidade em g, pressão em bar e duração em segundos.</p><table><thead><tr><th>Origem</th><th>Ponto</th><th>Resultado</th><th>Quantidade (g)</th><th>Pressão (bar)</th><th>Duração (s)</th><th>Lubrificador</th><th>Observação</th></tr></thead><tbody>");
        foreach(var row in rows.OfType<JsonObject>())
        {
            var simulated=row["simulated"]?.ToString()=="true";
            var status=row["type"]?.ToString() switch{"0"=>"Concluída","1"=>"Com ocorrência",_=>"Ponto não cadastrado"};
            html.Append("<tr><td class=\"test\">").Append(simulated?"TESTE":"REAL — lote misto").Append("</td>");
            foreach(var value in new[]{row["name"]?.ToString(),status,row["quantity"]?.ToString(),row["pressure"]?.ToString(),row["duration"]?.ToString(),row["user"]?.ToString(),row["remark"]?.ToString()})html.Append("<td>").Append(E(value)).Append("</td>");
            html.Append("</tr>");
        }
        return html.Append("</tbody></table><p>Dados fictícios gerados para teste. Não comprovam injeção de graxa ou execução de manutenção.</p></html>").ToString();
    }
}
