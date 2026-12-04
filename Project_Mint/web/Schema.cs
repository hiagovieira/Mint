using System.Text.Json.Nodes;

record Field(string Name, string Label, string Type = "text", bool Required = false,
    string? Reference = null, bool Unique = false, int MaxLength = 200, string[]? Options = null);
record Entity(string Name, string Label, string IdField, Field[] Fields);
class ApiError(int status, string message) : Exception(message) { public int Status { get; } = status; }
static class Schema
{
    public const string Notice = "Migração funcional em andamento, com persistência local isolada. " +
        "Sem conexão SQL, controle de hardware ou paridade completa com o legado.";
    public static readonly Entity[] Entities =
    [
        new("MACHINERY", "Máquinas", "MachineID", [
            new("MachineNumber", "Número", "integer", Required:true, Unique:true), new("MachineName", "Nome", Required:true),
            new("MachineDesc", "Descrição", MaxLength:2000), new("MachineStatut", "Situação"), new("DangerLevel", "Nível de perigo", "integer")]),
        new("COMPONENTS", "Componentes", "ComponentID", [
            new("ComponentName", "Nome", Required:true), new("ComponentDesc", "Descrição", MaxLength:2000),
            new("MachineryID", "Máquina", "integer", true, "MACHINERY"), new("ComponentStatus", "Situação"), new("DangerLevel", "Nível de perigo", "integer")]),
        new("LUBRICANTS", "Lubrificantes", "LubricantID", [
            new("LubricantName", "Nome", Required:true, Unique:true), new("LubricantStatus", "Situação"), new("LubricantDensity", "Densidade", "number")]),
        new("TRANSPONDERS", "Pontos de lubrificação", "TransponderID", [
            new("TransponderName", "Nome", Required:true), new("RFID", "RFID", Unique:true),
            new("ComponentID", "Componente", "integer", true, "COMPONENTS"), new("LubricantsID", "Lubrificante", "integer", true, "LUBRICANTS"),
            new("GreaseQuantity", "Quantidade de graxa", "number"), new("GreaseUnit", "Unidade da quantidade"),
            new("Interval", "Intervalo", "integer"), new("IntervalUnit", "Unidade do intervalo"),
            new("RefPressure", "Pressão de referência", "number"), new("Status", "Situação"),
            new("DrawingNumber", "Número do desenho"), new("NippleRef", "Referência do ponto"),
            new("PointType", "Tipo: 1 individual / 2 bloco", "integer"),
            new("IntervalTolerance", "Tolerância do intervalo (dias)", "integer"), new("FirstFilling", "Enchimento inicial", "number"),
            new("GreaseTolerance", "Tolerância de quantidade", "integer"), new("PressureTolerance", "Tolerância de pressão", "number"),
            new("MachineStatus", "Estado do equipamento", Options:["Stopped","Started"]),
            new("RoadsID", "Grupo / rota", "integer", Reference:"GROUP_TRANSPONDERS"),
            new("CreationDate", "Data de criação", "date"), new("LastLubricationDate", "Última lubrificação", "date"),
            new("AnomalieFuite", "Limite de anomalia de fuga", "integer"), new("AnomalieBouchon", "Limite de anomalia de obstrução", "integer"),
            new("Comment", "Comentário", MaxLength:2000)]),
        new("LUBRICATOR", "Lubrificadores", "IdLubricator", [
            new("LubricatorName", "Nome", Required:true), new("Status", "Situação"), new("RFID", "RFID", Unique:true)]),
        new("MODULE", "Módulos", "IdModule", [
            new("ModuleName", "Nome", Required:true), new("NumSerie", "Número de série", Unique:true), new("Statut", "Situação")]),
        new("SCHEDULES", "Agendamentos", "PlanningID", [
            new("SchedulesName", "Nome", Required:true), new("PlannedDate", "Data planejada", "date", true),
            new("Status", "Situação"), new("Comment", "Comentário", MaxLength:2000),
            new("GroupTransponderID", "Grupos da rota", "id-list", Reference:"GROUP_TRANSPONDERS", MaxLength:2000),
            new("PerformedDate", "Data de execução", "date"), new("TypePlanning", "Tipo de planejamento", "integer")]),
        new("GROUP_TRANSPONDERS", "Grupos de pontos", "NumGroupTransponder", [
            new("Nom", "Nome", Required:true, Unique:true),
            new("ListeNumMachine", "Linhas / seções", "id-list", Reference:"MACHINERY", MaxLength:2000),
            new("NumLubrifiant", "Lubrificante", "integer", true, "LUBRICANTS"),
            new("EtatMachine", "Estado do equipamento", Required:true, Options:["Stopped","Started"]),
            new("NumNipple", "Referência numérica de ponto", "integer"), new("Status", "Situação")])
    ];
    public static Entity Get(string name) => Entities.FirstOrDefault(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        ?? throw new ApiError(404, "Entidade desconhecida.");
}
