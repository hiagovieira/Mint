using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("OK "+label);}
async Task Denied(Func<Task> fn,int status,string label){try{await fn();throw new Exception("Aceito: "+label);}catch(ApiError e){Check(e.Status==status,label);}}
var usbText="boot\r\n{\"result\":{\"routes\":[{\"name\":\"A } [ \\\"B\"}]}}\r\n";int usbIndex=0;
Check(ModuleSerialGateway.ReadJson(_=>usbIndex<usbText.Length?usbText[usbIndex++]:-1,5000).StartsWith("{\"result\""),"USB atual le JSON aninhado e ignora texto de boot");
await Denied(()=>Task.FromResult(ModuleSerialGateway.ReadJson(_=>-1,5000)),504,"USB incompleto nao vira sucesso");
int invalidIndex=0;var invalidUsb="{bad}";await Denied(()=>Task.FromResult(ModuleSerialGateway.ReadJson(_=>invalidUsb[invalidIndex++],5000)),502,"USB recusa JSON invalido");
await Denied(()=>{ModuleSerialGateway.Validate("COM1\r\nclearplant.api",115200);return Task.CompletedTask;},400,"USB recusa injecao na porta");
await Denied(()=>{ModuleSerialGateway.Validate("COM1",0);return Task.CompletedTask;},400,"USB valida baud do legado");
int oversizedIndex=0;await Denied(()=>Task.FromResult(ModuleSerialGateway.ReadJson(_=>"{\"text\":\"abcd\"}"[oversizedIndex++],5000,5)),502,"USB limita resposta");
var scratch=Path.Combine(Path.GetTempPath(),"SLI-runtime-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(scratch);var fake=new FakeDevice();var module=new ModuleGateway(Path.Combine(scratch,"audit"),fake,Path.Combine(scratch,"ip.txt"));
await module.SaveIp("192.168.25.34");Check(module.Ip=="192.168.25.34","Persistir IP sem tocar configuração real");
await Denied(()=>module.SaveIp("8.8.8.8"),400,"Recusar IP público");await Denied(()=>module.SaveIp("127.0.0.1"),400,"Recusar loopback");
var probe=JsonSerializer.SerializeToNode(await module.Probe())!;Check(probe["serial"]!.ToString()=="12345678","Extrair série real de getdatas.api");Check(fake.Requests[0].Version==HttpVersion.Version10,"Usar HTTP/1.0 como legado");
var firmware=new byte[]{1,2,3,4};await Denied(()=>module.Upload(module.Ip,"firmware.ota",firmware,"","tester"),400,"OTA exige frase explícita");Check(fake.Requests.Count==1,"Confirmação inválida não envia HTTP");
await module.Upload(module.Ip,"firmware.bin.ota",firmware,"ENVIAR FIRMWARE PARA "+module.Ip,"tester");Check(fake.Firmware!.SequenceEqual(firmware)&&fake.Filename=="firmware.bin.ota","OTA envia bytes e X-Filename exatos");
await Denied(()=>module.Reboot(module.Ip,"","tester"),400,"Reboot exige confirmação própria");await module.Reboot(module.Ip,"REINICIAR MODULO "+module.Ip,"tester");Check(fake.Requests.Last().Path=="/command?reboot=083838_FW","Reboot usa PName retornado pelo RPC");
fake.Error=true;await Denied(()=>module.Probe(),502,"Erro HTTP não vira sucesso");
var log=new RuntimeFileLog(scratch);await log.Append(new("Português",300,true,scratch),"tester","configuração");var files=Directory.GetFiles(Path.Combine(scratch,"LogFile"));Check(files.Length==1&&(await File.ReadAllTextAsync(files[0])).Contains("tester"),"Log diário real no padrão LogFile");
try{await log.Append(new("Português",300,true,Path.Combine(scratch,"wwwroot")),"tester","x");throw new Exception("Log público aceito");}catch(IOException){checks++;}
var locales=new WebLocales(Path.Combine(Directory.GetCurrentDirectory(),"web"));var dictionary=JsonSerializer.SerializeToNode(locales.Dictionary("English"))!;Check(dictionary["messages"]!["Salvar alterações"]!.ToString()=="Save changes","Idioma inglês aplicado ao catálogo web");Check(JsonSerializer.SerializeToNode(locales.Dictionary("Français"))!["messages"]!["Salvar alterações"]!.ToString()=="Enregistrer les modifications","Idioma francês aplicado");
Check(locales.Entries().Any(e=>e.File=="Configurations"),"Depuração lê recursos reais do legado");
var tempWeb=Path.Combine(scratch,"web");Directory.CreateDirectory(tempWeb);var editorLocales=new WebLocales(tempWeb);var entry=editorLocales.Entries().Single(e=>e.File=="Web"&&e.Key=="Salvar alterações");var version=editorLocales.Version();await editorLocales.Save(new JsonArray(JsonSerializer.SerializeToNode(entry with{En="Save reviewed data"})),version);Check(JsonSerializer.SerializeToNode(editorLocales.Dictionary("English"))!["messages"]!["Salvar alterações"]!.ToString()=="Save reviewed data","Importar traduções aplicadas na web sem alterar RESX");await Denied(()=>editorLocales.Save(new JsonArray(),version),412,"Catálogo obsoleto rejeitado");
var cfg=new JsonObject{["Quotidiennement"]="1;2;3;4;5",["Hebdo"]="1",["DeuxHebdo"]="2;4",["Mensuel_Annuel"]="1",["WeekMensuel_Annuel"]="4"};var request=new RecurrenceRequest("teste","2027-02-01","monthly",1,3,[1],UseConfiguration:true);var dates=ConfiguredPlanning.Expand(request,cfg);Check(dates[0]==new DateOnly(2027,2,22)&&dates[1]==new DateOnly(2027,3,29),"Mensal usa último dia da semana, inclusive fevereiro");
Check(ConfiguredPlanning.Expand(request with{Frequency="weekly",WeeklyDays=2},cfg).All(d=>d.DayOfWeek is DayOfWeek.Tuesday or DayOfWeek.Thursday),"Dois dias semanais do F2");
Console.WriteLine($"PASSOU: {checks} verificações de HTTP simulado, OTA, confirmação, log, idioma e planejamento. Nenhum equipamento real acessado. Evidências: {scratch}");
sealed class FakeDevice:HttpMessageHandler
{
 public List<(string Path,Version Version)> Requests=new();public byte[]? Firmware;public string? Filename;public bool Error;
 protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r,CancellationToken c){Requests.Add((r.RequestUri!.PathAndQuery,r.Version));if(Error)return new(HttpStatusCode.ServiceUnavailable);var path=r.RequestUri.AbsolutePath;var text=path=="/getdatas.api"?"{\"SerialNumber\":\"12345678\"}":path=="/rpc.api"?"{\"result\":{\"PName\":\"083838_FW\"}}":"{}";if(path=="/ota.api"){Firmware=await r.Content!.ReadAsByteArrayAsync(c);Filename=r.Headers.GetValues("X-Filename").Single();}return new(HttpStatusCode.OK){Content=new StringContent(text,Encoding.UTF8,"application/json")};}
}
