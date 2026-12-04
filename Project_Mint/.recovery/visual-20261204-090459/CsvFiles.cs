using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

static class CsvFiles
{
    public static byte[] Export(Entity e,List<JsonObject> rows,bool template)
    {
        var fields=(template?Enumerable.Empty<string>():[e.IdField]).Concat(e.Fields.Select(f=>f.Name)).ToArray();
        var lines=new List<string>{string.Join(";",fields.Select(Escape))};
        if(!template) lines.AddRange(rows.Select(row=>string.Join(";",fields.Select(f=>Escape(row[f] is JsonValue v && v.TryGetValue<string>(out var text)?text:row[f]?.ToJsonString()??"")))));
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(string.Join("\r\n",lines)+"\r\n")).ToArray();
    }
    static string Escape(string value)
    {
        if(value.TrimStart().StartsWith('=')||value.TrimStart().StartsWith('+')||value.TrimStart().StartsWith('-')||value.TrimStart().StartsWith('@')) value="'"+value;
        return "\""+value.Replace("\"","\"\"")+"\"";
    }
    public static List<JsonObject> Parse(Entity e,string csv)
    {
        var rows=new List<List<string>>();var row=new List<string>();var cell=new StringBuilder();bool quoted=false,afterQuote=false;
        csv=csv.TrimStart('\uFEFF');
        for(int i=0;i<csv.Length;i++)
        {
            var ch=csv[i];
            if(quoted)
            {
                if(ch=='"') {if(i+1<csv.Length && csv[i+1]=='"'){cell.Append('"');i++;}else{quoted=false;afterQuote=true;}}
                else cell.Append(ch);
            }
            else if(ch=='"' && cell.Length==0 && !afterQuote) quoted=true;
            else if(ch==';'||ch=='\r'||ch=='\n')
            {
                row.Add(cell.ToString());cell.Clear();afterQuote=false;
                if(ch!=';'){if(row.Any(x=>x.Length>0))rows.Add(row);row=[];if(ch=='\r' && i+1<csv.Length && csv[i+1]=='\n')i++;}
            }
            else {if(afterQuote||ch=='"')throw new ApiError(400,"CSV com aspas inválidas.");cell.Append(ch);}
            if(rows.Count>2001 || cell.Length>20000)throw new ApiError(400,"Arquivo CSV excede os limites.");
        }
        if(quoted)throw new ApiError(400,"Aspas não fechadas no CSV.");
        row.Add(cell.ToString());if(row.Any(x=>x.Length>0))rows.Add(row);
        if(rows.Count<2)throw new ApiError(400,"CSV vazio: inclua cabeçalho e registros.");
        var headers=rows[0];var allowed=e.Fields.Select(f=>f.Name).Append(e.IdField).ToHashSet(StringComparer.Ordinal);
        if(headers.Distinct().Count()!=headers.Count || headers.Any(h=>!allowed.Contains(h)))throw new ApiError(400,"Cabeçalho CSV desconhecido ou repetido.");
        var result=new List<JsonObject>();
        foreach(var values in rows.Skip(1))
        {
            if(values.Count!=headers.Count)throw new ApiError(400,"CSV com quantidade de colunas inconsistente.");
            var record=new JsonObject();
            for(int i=0;i<headers.Count;i++)
            {
                var name=headers[i];var value=values[i].Trim();var field=e.Fields.FirstOrDefault(f=>f.Name==name);
                if(value==""){if(name!=e.IdField)record[name]=null;continue;}
                if(name==e.IdField||field?.Type=="integer")
                {if(!int.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out var n))throw new ApiError(400,$"{name}: inteiro inválido.");record[name]=n;}
                else if(field?.Type=="number")
                {if(!decimal.TryParse(value,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out var n))throw new ApiError(400,$"{name}: número inválido; use ponto decimal.");record[name]=n;}
                else record[name]=field?.Type=="id-list" ? string.Join(";",WorkflowRules.ParseIds(value).Order()) : value;
            }
            result.Add(record);
        }
        return result;
    }
}
