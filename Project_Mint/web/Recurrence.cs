using System.Globalization;

sealed record RecurrenceRequest(string Name, string Start, string Frequency, int Every, int Count,
    int[] Groups, int[]? Weekdays = null, string? Until = null, string? Comment = null,bool UseConfiguration=false,int WeeklyDays=1);
static class Recurrence
{
    public static DateOnly Date(string text) => DateOnly.TryParseExact(text,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date)
        ? date : throw new ApiError(400,"Data inválida; utilize AAAA-MM-DD.");
    public static DateOnly[] Expand(RecurrenceRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Name) || r.Name.Trim().Length>200 || r.Comment?.Length>2000)
            throw new ApiError(400,"Nome ou comentário inválido.");
        if((r.Name+(r.Comment??"")).Any(c=>char.IsControl(c) && c!='\n' && c!='\r' && c!='\t'))
            throw new ApiError(400,"Nome ou comentário contém caracteres de controle inválidos.");
        if (r.Count is <1 or >366 || r.Every is <1 or >365 || r.Groups is null || r.Groups.Length is <1 or >500 || r.Groups.Any(n=>n<=0) || r.Groups.Distinct().Count()!=r.Groups.Length)
            throw new ApiError(400,"Informe 1–366 ocorrências, intervalo 1–365 e grupos sem repetições.");
        if (r.Frequency is not ("daily" or "weekly" or "monthly" or "yearly" or "days")) throw new ApiError(400,"Periodicidade inválida.");
        var start=Date(r.Start); var until=r.Until is null or "" ? (DateOnly?)null : Date(r.Until);
        if (until<start) throw new ApiError(400,"Término anterior ao início.");
        var weekdays=r.Weekdays ?? [];
        if (weekdays.Any(n=>n is <1 or >7) || weekdays.Distinct().Count()!=weekdays.Length || r.Frequency=="weekly" && weekdays.Length==0)
            throw new ApiError(400,"Selecione dias da semana válidos (1 segunda a 7 domingo).");
        var dates=new List<DateOnly>(); var current=start;
        try
        {
            // Meses/anos usam AddMonths/AddYears sequenciais, como CreatePlanningAutre/Annuel.
            if (r.Frequency is "monthly" or "yearly" or "days")
            {
                while(dates.Count<r.Count && (!until.HasValue || current<=until.Value))
                {
                    dates.Add(current); if(dates.Count==r.Count) break;
                    current=r.Frequency=="monthly" ? current.AddMonths(r.Every) : r.Frequency=="yearly" ? current.AddYears(r.Every) : current.AddDays(r.Every);
                }
            }
            else
            {
                var firstMonday=start.DayNumber-(((int)start.DayOfWeek+6)%7);
                for(var offset=0;offset<366*20 && dates.Count<r.Count;offset++)
                {
                    current=start.AddDays(offset); if(until.HasValue && current>until.Value) break;
                    var day=((int)current.DayOfWeek+6)%7+1;
                    var eligible=r.Frequency=="daily" ? offset%r.Every==0 && (weekdays.Length==0 || weekdays.Contains(day))
                        : ((current.DayNumber-firstMonday)/7)%r.Every==0 && weekdays.Contains(day);
                    if(eligible) dates.Add(current);
                }
                if(!until.HasValue && dates.Count<r.Count) throw new ApiError(400,"Recorrência excede horizonte máximo de 20 anos.");
            }
        }
        catch(ArgumentOutOfRangeException) { throw new ApiError(400,"Recorrência excede o calendário suportado."); }
        if(dates.Count==0) throw new ApiError(400,"Nenhuma ocorrência no período selecionado.");
        return dates.ToArray();
    }
}
