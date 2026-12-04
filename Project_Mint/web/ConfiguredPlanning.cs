using System.Text.Json.Nodes;

static class ConfiguredPlanning
{
    public static DateOnly[] Expand(RecurrenceRequest request,JsonObject config)
    {
        _=Recurrence.Expand(request with{UseConfiguration=false,Weekdays=request.Frequency=="weekly"?[1]:request.Weekdays});
        int[] Days(string field)=>ConfigurationSchema.Validate(ConfigurationSchema.Get("tabPage2"),new JsonObject{
            ["Quotidiennement"]=config["Quotidiennement"]?.DeepClone(),["Hebdo"]=config["Hebdo"]?.DeepClone(),["DeuxHebdo"]=config["DeuxHebdo"]?.DeepClone(),["Mensuel_Annuel"]=config["Mensuel_Annuel"]?.DeepClone(),["WeekMensuel_Annuel"]=config["WeekMensuel_Annuel"]?.DeepClone()
        },false)[field]!.ToString().Split(';').Select(int.Parse).ToArray();
        if(request.Frequency=="daily")return Recurrence.Expand(request with{Weekdays=Days("Quotidiennement")});
        if(request.Frequency=="weekly"){
            if(request.WeeklyDays is not(1 or 2))throw new ApiError(400,"Selecione uma ou duas vezes por semana.");
            return Recurrence.Expand(request with{Weekdays=Days(request.WeeklyDays==1?"Hebdo":"DeuxHebdo")});
        }
        if(request.Frequency!="monthly")return Recurrence.Expand(request);
        var weekday=Days("Mensuel_Annuel")[0];var ordinal=int.Parse(config["WeekMensuel_Annuel"]!.ToString());
        var start=Recurrence.Date(request.Start);var until=string.IsNullOrEmpty(request.Until)?(DateOnly?)null:Recurrence.Date(request.Until);var dates=new List<DateOnly>();
        try{
            var month=new DateOnly(start.Year,start.Month,1);
            for(var i=0;i<240&&dates.Count<request.Count;i++){
                var first=((int)month.DayOfWeek+6)%7+1;
                var date=month.AddDays((weekday-first+7)%7+(ordinal==4?0:ordinal*7));
                if(ordinal==4){while(date.AddDays(7).Month==month.Month)date=date.AddDays(7);}
                if(until.HasValue&&date>until)break;if(date>=start)dates.Add(date);
                month=month.AddMonths(request.Every);
            }
        }catch(ArgumentOutOfRangeException){throw new ApiError(400,"Planejamento excede o calendário suportado.");}
        if(dates.Count==0||!until.HasValue&&dates.Count<request.Count)throw new ApiError(400,"Planejamento vazio ou além do horizonte de 20 anos.");return dates.ToArray();
    }
}
