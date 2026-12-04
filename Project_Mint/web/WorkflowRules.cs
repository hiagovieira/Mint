using System.Globalization;
using System.Text.Json.Nodes;

static class WorkflowRules
{
    public static int[] ParseIds(string text)
    {
        var parts = text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0 || parts.Length > 500) throw new ApiError(400, "Selecione entre 1 e 500 referências.");
        var ids = parts.Select(p => int.TryParse(p, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0
            ? n : throw new ApiError(400, "Lista de referências inválida.")).ToArray();
        if (ids.Distinct().Count() != ids.Length) throw new ApiError(400, "Referência repetida na lista.");
        return ids;
    }
    public static int Int(JsonObject row, string field) => row[field]?.GetValue<int>() ?? 0;
    public static string Text(JsonObject row, string field) => row[field]?.GetValue<string>() ?? "";
    public static decimal Number(JsonObject row, string field)
    {
        if(row[field] is not JsonValue value)return 0;
        if(value.TryGetValue<decimal>(out var number))return number;
        if(value.TryGetValue<int>(out var integer))return integer;
        return decimal.Parse(value.ToJsonString(),CultureInfo.InvariantCulture);
    }
    public static bool Active(JsonObject row) => !new[] { "DISABLED", "CANCELLED" }.Contains(
        Text(row, new[]{"MachineStatut","ComponentStatus","LubricantStatus","Statut","Status"}.FirstOrDefault(row.ContainsKey) ?? "Status"), StringComparer.OrdinalIgnoreCase);

    public static void Validate(string entity, JsonObject row, Dictionary<string, List<JsonObject>> data)
    {
        if (entity == "TRANSPONDERS")
        {
            if (row["PointType"] is not null && Int(row,"PointType") is not (1 or 2)) throw new ApiError(400,"Tipo de ponto deve ser 1 ou 2.");
            if (row["PressureTolerance"] is not null && (row["RefPressure"] is null || Number(row,"PressureTolerance") > Number(row,"RefPressure")))
                throw new ApiError(400,"Tolerância de pressão não pode exceder a pressão de referência.");
            if (row["GreaseTolerance"] is not null && (row["GreaseQuantity"] is null || Number(row,"GreaseTolerance") > Number(row,"GreaseQuantity")))
                throw new ApiError(400,"Tolerância de quantidade não pode exceder a quantidade de graxa.");
            if (row["Interval"] is not null || row["IntervalTolerance"] is not null || Text(row,"IntervalUnit")!="")
            {
                if (Int(row,"Interval") <= 0) throw new ApiError(400,"Intervalo de lubrificação deve ser maior que zero.");
                var unit = Text(row,"IntervalUnit");
                var multiplier = unit switch { "Jour(s)"=>1, "Semaine(s)"=>7, "Mois"=>31, "Année(s)"=>365, _=>0 };
                if (multiplier == 0) throw new ApiError(400,"Selecione a unidade do intervalo.");
                if ((long)Int(row,"IntervalTolerance") > (long)Int(row,"Interval") * multiplier)
                    throw new ApiError(400,"Tolerância de intervalo excede o intervalo convertido em dias.");
            }
            if (Int(row,"RoadsID") > 0)
            {
                var group = data["GROUP_TRANSPONDERS"].Single(g=>Int(g,"NumGroupTransponder")==Int(row,"RoadsID"));
                if (!Matches(row, group, data)) throw new ApiError(400,"Ponto incompatível com máquinas, lubrificante ou estado do grupo.");
            }
        }
        if (entity == "SCHEDULES" && row["GroupTransponderID"] is not null)
            CompatibleGroups(ParseIds(Text(row,"GroupTransponderID")), data, false);
        if (entity == "GROUP_TRANSPONDERS" && row["ListeNumMachine"] is not null)
            ParseIds(Text(row,"ListeNumMachine"));
    }
    public static void CompatibleGroups(int[] ids, Dictionary<string,List<JsonObject>> data, bool requireActive=true)
    {
        if (ids.Length == 0) throw new ApiError(400,"Selecione pelo menos um grupo.");
        var groups = ids.Select(id=>data["GROUP_TRANSPONDERS"].SingleOrDefault(g=>Int(g,"NumGroupTransponder")==id)
            ?? throw new ApiError(400,"Grupo inexistente.")).ToArray();
        if (requireActive && groups.Any(g=>!Active(g))) throw new ApiError(400,"Grupo desativado não pode integrar novo planejamento.");
        if (groups.Select(g=>Int(g,"NumLubrifiant")).Distinct().Count()>1 || groups.Select(g=>Text(g,"EtatMachine")).Distinct().Count()>1)
            throw new ApiError(400,"Grupos da mesma rota devem usar o mesmo lubrificante e estado do equipamento.");
    }
    public static bool Matches(JsonObject point, JsonObject group, Dictionary<string,List<JsonObject>> data)
    {
        var component = data["COMPONENTS"].FirstOrDefault(c=>Int(c,"ComponentID")==Int(point,"ComponentID"));
        return component is not null && Text(group,"ListeNumMachine")!="" && ParseIds(Text(group,"ListeNumMachine")).Contains(Int(component,"MachineryID"))
            && Int(point,"LubricantsID")==Int(group,"NumLubrifiant") && Text(point,"MachineStatus")==Text(group,"EtatMachine");
    }
    public static void Apply(Dictionary<string,List<JsonObject>> next, string entity, JsonObject row)
    {
        // Copiar antes de alterar: o snapshot corrente só muda após Commit bem-sucedido.
        if (entity is "GROUP_TRANSPONDERS" or "COMPONENTS" or "TRANSPONDERS")
        {
            // Primeiro libera vínculos incompatíveis; depois atribui em prioridade estável por ID.
            for(var i=0;i<next["TRANSPONDERS"].Count;i++)
            {
                var point=next["TRANSPONDERS"][i];var assigned=Int(point,"RoadsID");
                var group=next["GROUP_TRANSPONDERS"].FirstOrDefault(g=>Int(g,"NumGroupTransponder")==assigned);
                if(assigned>0 && (group is null || !Active(group) || !Matches(point,group,next)))
                {var copy=(JsonObject)point.DeepClone();copy["RoadsID"]=null;next["TRANSPONDERS"][i]=copy;}
            }
            foreach (var group in next["GROUP_TRANSPONDERS"].OrderBy(g=>Int(g,"NumGroupTransponder")))
            {
                var gid = Int(group,"NumGroupTransponder");
                for(var i=0;i<next["TRANSPONDERS"].Count;i++)
                {
                    var point=next["TRANSPONDERS"][i]; var assigned=Int(point,"RoadsID");
                    var matches=Matches(point,group,next);
                    if (assigned==0 && matches && Active(group) && Active(point))
                    {
                        var copy=(JsonObject)point.DeepClone(); copy["RoadsID"]=matches ? gid : null;
                        next["TRANSPONDERS"][i]=copy;
                    }
                }
            }
        }
        if(entity=="GROUP_TRANSPONDERS") foreach(var schedule in next["SCHEDULES"])
            if(Text(schedule,"GroupTransponderID")!="") CompatibleGroups(ParseIds(Text(schedule,"GroupTransponderID")),next,false);
    }
}
