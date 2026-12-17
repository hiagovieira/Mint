// DOM simulado: nenhum equipamento ou porta serial é acessado.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');
const flatten=items=>items.flatMap(x=>[x,...flatten(x.children||[])]);
class Element{
 constructor(tag){this.tag=tag;this.children=[];this.events={};this.dataset={};this.isConnected=true;this.hidden=false;this.value='';}
 click(){downloads.push(this);}
 showModal(){this.open=true;}close(){this.open=false;}remove(){this.removed=true;}focus(){this.focused=true;}scrollIntoView(){this.scrolled=true;}
 append(...children){this.children.push(...children);}prepend(...children){this.children.unshift(...children);}replaceChildren(...children){this.children=children;}setAttribute(n,v){this[n]=v;}addEventListener(n,f){(this.events[n]||=[]).push(f);}
 querySelectorAll(selector){return flatten(this.children).filter(n=>selector.split(',').includes(n.tag));}
}
const downloads=[],downloadBlobs=[];
const elements=new Map(),requests=[],state={request:1,source:'sqlserver',session:{mode:'sqlserver',permissions:['ModTranfert','ModLoadData','ModDelTag','ConfigSite']}};
const settings={transport:'Wi-Fi',ip:'192.168.25.33',port:'COM4',ports:['COM4'],baudRate:115200,connectionVersion:'conn1',confirmations:{transfer:'ENVIAR CARGA',eraseTag:'APAGAR TAG',clearRoutes:'LIMPAR ROTAS',clearPlant:'LIMPAR PLANTA',clearUsers:'LIMPAR USUARIOS'}};
let multiPoints=false,acceptTransfer=true,moduleCountOverride,lastConfirm='',transferPending=null,transferFailure=false;
let cleanupFailure=false,testDownload=false;
let prompt=null,pending=null,probeFailure=false,promptCalls=0,emptyDownload=false,modules=[{id:1,name:'Module fixture',serial:'777'}];
const context=vm.createContext({console,state,setTimeout,clearTimeout,Blob,URL:{createObjectURL:blob=>{downloadBlobs.push(blob);return 'blob:test-report';},revokeObjectURL(){}},document:{title:'',body:{append(){},classList:{add(){},remove(){}}}},window:{prompt:()=>{promptCalls++;return prompt;},confirm:text=>{lastConfirm=text;return acceptTransfer;},print:()=>{}},
 $:id=>{if(!elements.has(id))elements.set(id,new Element('section'));return elements.get(id);},
 node:(tag,text,cls)=>{const e=new Element(tag);e.textContent=text;e.className=cls;return e;},
 api:async(p,method,body)=>{requests.push({p,method,body});if(p==='/module/action'&&cleanupFailure)throw new Error('USB identity unavailable fixture');if(p.startsWith('/module/transfer/progress/'))return {percent:50,status:'running',message:'Cadastros confirmados.'};if(p==='/module/transfer'&&transferPending)return new Promise(resolve=>transferPending=resolve);if(p==='/module/transfer'&&transferFailure)throw new Error('Tempo limite simulado');if(pending&&p==='/module/transfer/preview')return new Promise(resolve=>pending=resolve);if(p==='/module/settings')return structuredClone(settings);if(p==='/module/choices')return {planning:[{id:9,name:'Planning fixture',date:new Date().toLocaleDateString('en-CA'),comment:'Planning comment fixture'}],lubricators:[{id:7,name:'Operator fixture'}],errors:[{id:3,name:'Reason fixture'}],modules,moduleCount:moduleCountOverride??modules.length};if(p.startsWith('/module/reports?'))return {items:[{id:5,name:'Execution fixture',date:'2026-12-04'}],total:1};if(p==='/module/reports/5')return {header:{id:5,name:'Execution fixture'},rows:[{pointName:'Point fixture',QtyInjected:5}],counts:{total:1}};if(p==='/module/transfer/planning/9'&&multiPoints)return {items:[1,2,3].map(id=>({TransponderID:id,TransponderName:'Multi '+id,Status:'ACTIVATED',GreaseUnit:'gr'}))};if(p==='/module/transfer/planning/9')return {items:[{TransponderID:1,TransponderName:'Ponto A',Status:'ACTIVATED',lineName:'Line fixture',machineName:'Machine fixture',groupName:'Group fixture',GreaseQuantity:250,GreaseUnit:'gr',lastDuration:120},{TransponderID:2,TransponderName:'Ponto B',Status:'DISABLED'}],total:2};if(p==='/module/transfer/preview')return {version:'v1',token:'t1',confirmation:'ENVIAR CARGA',manualUsbAssociation:settings.transport==='USB',serial:body.serial,summary:{points:1,plantPoints:10,routePoints:1}};if(p==='/module/download/preview'&&emptyDownload)return {serial:'777',transport:settings.transport,total:0,records:[],rows:[],unresolved:0,message:'Module returned zero execution records'};if(p==='/module/download/preview'&&testDownload)return {token:'dt',version:'vt',serial:'777',containsTestRecords:true,testReportHtml:'<!doctype html><h1>TESTE</h1>',unresolved:0,rows:[{index:0,name:'TESTE point',tag:'rfid',type:0,quantity:10,pressure:2,simulated:true}]};if(p==='/module/download/preview')return {token:'d1',version:'dv1',unresolved:0,rows:[{index:0,name:'Point fixture',tag:'rfid',type:1,quantity:5,pressure:2}]};if(p==='/module/read'&&body.action==='probe'){if(probeFailure)throw new Error('Falha simulada de conexão');return {connected:true,data:{result:{}}};}if(p==='/module/read')return {expectedTag:'"123"',serial:'777'};return {confirmed:true,message:'Resposta confirmada pelo módulo.'};}
});
vm.runInContext(fs.readFileSync(path.join(__dirname,'../wwwroot/module-calendar.js'),'utf8'),context);
vm.runInContext(fs.readFileSync(path.join(__dirname,'../wwwroot/module.js'),'utf8'),context);
vm.runInContext(fs.readFileSync(path.join(__dirname,'../wwwroot/hardware.js'),'utf8'),context);
const moduleUi=context.window.mintModule,nodes=()=>flatten(elements.get('module-page').children),find=text=>nodes().find(e=>e.textContent===text),click=async text=>{const el=find(text);assert(el,text);await el.events.click[0]();};
async function run(){
 assert(moduleUi.canOpen('app/moduleToolStripMenuItem',{id:'moduleToolStripMenuItem'}));await moduleUi.open('module',null,1);
 assert.deepEqual(requests.map(r=>r.p),['/module/settings','/module/choices'],'Abrir F8 não acessa hardware.');assert.equal(nodes().filter(n=>n.tag==='legend'&&n.textContent==='Conexão com o módulo').length,1);
 assert(!nodes().some(n=>['modulePort','moduleBaud'].includes(n.name)),'USB port and baud remain internal, not user fields');
 const cards=nodes().filter(n=>n.className==='module-card');assert.equal(cards.length,5);assert.deepEqual(cards.map(c=>c.dataset.operation),['transfer','download','cleanup','inspect','firmware']);
 assert.equal(nodes().filter(n=>n.className==='module-card-body').length,5,'All operations have compact bodies');assert.equal(nodes().filter(n=>n.className==='module-card-actions').length,4,'Existing actions are grouped without duplication');const transferDialog=nodes().find(n=>n.className==='module-card module-transfer-dialog');assert(transferDialog);const transferContext=nodes().find(n=>n.className==='module-transfer-context');assert.equal(transferContext.tag,'div','Transfer context must not inherit global fixed aside styles');assert(!flatten(transferDialog.children).some(n=>n.tag==='aside'),'No fixed sidebar element inside modal');const transferTools=flatten(transferDialog.children).find(n=>n.className==='module-card-actions');assert.deepEqual(transferTools.children.map(n=>n.dataset.action),['refresh-choices','points','preview','transfer'],'Load buttons retain required two-row sequence');assert.equal(new Set(nodes().filter(n=>n.dataset.action).map(n=>n.dataset.action)).size,nodes().filter(n=>n.dataset.action).length,'Action buttons remain unique');assert(find('Gravar registros validados').disabled,'Download commit disabled until a valid preview');
 assert(!nodes().some(n=>n.name==='executionReport'),'Execution reports belong only in the Reports area');
 const badge=()=>nodes().find(n=>n.className==='module-connection-status');assert.equal(badge().dataset.state,'waiting','Conexão salva não é teste físico');
 await click('Testar conexão');assert.equal(badge().dataset.state,'connected');
 probeFailure=true;await click('Testar conexão');assert.equal(badge().dataset.state,'error');probeFailure=false;
 const ip=nodes().find(n=>n.name==='moduleIp');ip.value='192.168.25.44';ip.events.change[0]();assert.equal(badge().dataset.state,'modified');
 const readsBefore=requests.filter(r=>r.p==='/module/read').length;await click('Testar conexão');assert.equal(requests.filter(r=>r.p==='/module/read').length,readsBefore,'Conexão alterada exige salvar');await click('Salvar conexão');assert.equal(badge().dataset.state,'waiting');
 await click('Enviar carga ao módulo');assert(!requests.some(r=>r.p==='/module/transfer'),'Carga exige pontos selecionados.');nodes().find(n=>n.name==='planningId').value='9';await click('Abrir carregamento');assert(transferDialog.open);await click('Consultar pontos');assert.equal(nodes().filter(n=>n.type==='checkbox').length,1,'Pontos inativos excluídos.');nodes().find(n=>n.name==='planningId').value='9';nodes().find(n=>n.name==='lubricatorId').value='7';const check=nodes().find(n=>n.type==='checkbox');check.checked=true;check.events.change[0]();await click('Conferir prévia da carga');
 acceptTransfer=false;prompt='ERRADO';await click('Enviar carga ao módulo');assert(!requests.some(r=>r.p==='/module/transfer'),'Frase incorreta não envia.');acceptTransfer=true;const transferPromptCount=promptCalls;prompt='ENVIAR CARGA';await click('Enviar carga ao módulo');assert.equal(promptCalls,transferPromptCount,'Transfer confirmation does not require typing');const transfer=requests.find(r=>r.p==='/module/transfer');assert(lastConfirm.includes('cadastro completo de 10')&&lastConfirm.includes('somente os 1'),'Confirmation distinguishes complete plant from planning route');assert.equal(transfer.body.version,'v1');assert.equal(transfer.body.token,'t1');assert.deepEqual(Array.from(transfer.body.pointIds),[1]);const previewsBeforeSend=requests.filter(r=>r.p==='/module/transfer/preview').length;
 transferPending=true;const directSend=click('Enviar carga ao módulo');
 for(let i=0;i<30&&typeof transferPending!=='function';i++)await Promise.resolve();
 assert.equal(typeof transferPending,'function','Direct send reaches transmission without manual preview');
 await new Promise(resolve=>setImmediate(resolve));assert.equal(nodes().find(n=>n.tag==='progress').value,50,'Progress reflects server confirmations while POST is pending');
 assert.equal(nodes().find(n=>n.className==='module-transfer-progress').dataset.status,'running');
 const sendsBeforeDoubleClick=requests.filter(r=>r.p==='/module/transfer').length;
 await click('Enviar carga ao módulo');assert.equal(requests.filter(r=>r.p==='/module/transfer').length,sendsBeforeDoubleClick,'Double click cannot start duplicate transmission');
 transferPending({confirmed:true});transferPending=null;await directSend;assert.equal(requests.filter(r=>r.p==='/module/transfer').length,2,'Envio direto não exige conferir prévia.');assert.equal(requests.filter(r=>r.p==='/module/transfer/preview').length,previewsBeforeSend+1,'Envio prepara plano automaticamente.');assert.equal(nodes().find(n=>n.tag==='progress').value,100,'Progresso completo após confirmação.');
 transferFailure=true;await click('Enviar carga ao módulo');transferFailure=false;
 assert.equal(nodes().find(n=>n.className==='module-transfer-progress').dataset.status,'failed','Timeout marks interrupted progress');
 assert(nodes().find(n=>n.tag==='progress').value<100,'Failed transmission never claims completion');
 assert.equal(requests.filter(r=>r.p==='/module/transfer').length,3,'Timeout never retries physical writes');
 await click('Apagar tag');assert(!requests.some(r=>r.p==='/module/action'));await click('Ler tag');
 const cleanupPromptCount=promptCalls;
 acceptTransfer=false;await click('Apagar tag');assert(!requests.some(r=>r.p==='/module/action'),'Cancel preserves the tag without erasing');
 acceptTransfer=true;await click('Apagar tag');const erase=requests.find(r=>r.p==='/module/action');assert.equal(erase.body.expectedTag,'"123"');assert.equal(erase.body.connectionVersion,'conn1');assert.equal(erase.body.confirmation,'APAGAR TAG');
 for(const [label,action,phrase] of [['Limpar rotas','clear-routes','LIMPAR ROTAS'],['Limpar planta','clear-plant','LIMPAR PLANTA'],['Limpar usu\u00e1rios','clear-users','LIMPAR USUARIOS']]){
  const beforeCleanup=requests.filter(r=>r.p==='/module/action').length;
  acceptTransfer=false;await click(label);assert.equal(requests.filter(r=>r.p==='/module/action').length,beforeCleanup,'Cancel does not clean');
  acceptTransfer=true;await click(label);const cleaned=requests.filter(r=>r.p==='/module/action').at(-1);
  assert.equal(cleaned.body.action,action);assert.equal(cleaned.body.confirmation,phrase);assert.equal(cleaned.body.connectionVersion,'conn1');assert(lastConfirm.includes(settings.ip),'Confirmation identifies the target');
 }
 assert.equal(promptCalls,cleanupPromptCount,'Cleanup requires only OK/Cancel, never typing');
 cleanupFailure=true;await click('Limpar rotas');cleanupFailure=false;const cleanupFeedback=nodes().find(n=>n.className==='module-cleanup-result');assert(cleanupFeedback.children.some(n=>n.textContent==='USB identity unavailable fixture'),'Cleanup error is visible in its own card');assert(cleanupFeedback.scrolled,'Cleanup failure is brought into view');
 await click('Ler e conferir registros');assert(nodes().find(n=>n.className==='module-result').scrolled,'Collected results brought into view');assert(find('Gravar registros validados').disabled,'Anomalies must be reviewed first');nodes().find(n=>n.name==='error-0').value='3';nodes().find(n=>n.name==='error-0').events.change[0]();assert(!find('Gravar registros validados').disabled,'Validated preview enables commit');nodes().find(n=>n.name==='action-0').value='Correct fixture';nodes().find(n=>n.name==='comment-0').value='Individual fixture';prompt='GRAVAR DESCARGA NO BANCO';await click('Gravar registros validados');assert.equal(requests.find(r=>r.p==='/module/download/commit').body.token,'d1');assert.equal(requests.find(r=>r.p==='/module/download/commit').body.adjustments[0].idError,3);assert.equal(requests.find(r=>r.p==='/module/download/commit').body.adjustments[0].comment,'Individual fixture');
 await click('Consultar pontos');const nextCheck=nodes().find(n=>n.type==='checkbox');nextCheck.checked=true;nextCheck.events.change[0]();pending=true;const before=requests.length,saving=click('Conferir prévia da carga');await click('Conferir prévia da carga');assert.equal(requests.length,before+1,'Operação simultânea bloqueada.');const oldResult=nodes().find(n=>n.className==='module-result');state.request++;pending({version:'old',summary:'STALE'});pending=null;await saving;assert(!flatten(oldResult.children).some(n=>n.textContent?.includes('STALE')),'Resposta obsoleta não atualiza tela.');
 state.request=3;state.session.permissions=['ModLoadData'];await moduleUi.open('module',null,3);assert(find('Enviar carga ao módulo').disabled);assert(!find('Ler e conferir registros').disabled);assert(find('Limpar rotas').disabled);assert(find('Apagar tag').disabled);
 state.request=4;state.session.permissions=['RappConsult'];await moduleUi.open('module-reports',null,4);assert(!find('Abrir relat\u00f3rio').disabled);assert(find('Testar conex\u00e3o').disabled);nodes().find(n=>n.name==='executionReport').value='5';await click('Abrir relat\u00f3rio');assert(nodes().some(n=>n.textContent==='Relat\u00f3rio de execu\u00e7\u00e3o #5'));await click('Imprimir relat\u00f3rio');assert(find('Testar conex\u00e3o').disabled,'Relatorio nao habilita hardware');
 state.request=5;state.session.permissions=['ModBootLoader'];await moduleUi.open('module',null,5);assert(!find('Reiniciar m\u00f3dulo').disabled,'Bootloader independente de ConfigSite');
 const rebootPromptCount=promptCalls,rebootCount=requests.filter(r=>r.p==='/module/reboot').length;
 acceptTransfer=false;await click('Reiniciar m\u00f3dulo');assert.equal(requests.filter(r=>r.p==='/module/reboot').length,rebootCount,'Cancel never sends reboot');
 acceptTransfer=true;await click('Reiniciar m\u00f3dulo');assert.equal(promptCalls,rebootPromptCount,'Reboot confirmation never requires typing');
 const rebootRequest=requests.filter(r=>r.p==='/module/reboot').at(-1);assert.equal(rebootRequest.body.confirmation,'REINICIAR MODULO '+settings.ip);assert.equal(rebootRequest.body.connectionVersion,settings.connectionVersion);assert(lastConfirm.includes(settings.ip),'Confirmation names target module');assert.equal(requests.filter(r=>r.p==='/module/reboot').length,rebootCount+1,'One confirmation sends exactly one reboot');
 const send=find('Enviar firmware OTA'),file=nodes().find(n=>n.name==='firmwareFile');assert(send.disabled,'OTA requires a file');
 assert(!nodes().some(n=>n.name==='firmwareConfirmation'),'No typed firmware confirmation field');
 file.files=[{size:100,name:'fixture.ota'}];file.events.change[0]();assert.equal(send.disabled,false,'A valid file enables OTA without typing');
 const firmwareRequests=[];context.fetch=async(url,options)=>{firmwareRequests.push({url,options});return {ok:true,json:async()=>({message:'Fixture accepted, installation not verified'})};};
 const promptsBeforeFirmware=promptCalls;acceptTransfer=false;await click('Enviar firmware OTA');assert.equal(firmwareRequests.length,0,'Cancel never uploads firmware');
 acceptTransfer=true;await click('Enviar firmware OTA');assert.equal(firmwareRequests.length,1);assert.equal(promptCalls,promptsBeforeFirmware,'Firmware never asks for typed confirmation');
 assert(lastConfirm.includes('fixture.ota')&&lastConfirm.includes(settings.ip),'Confirmation identifies firmware and destination');
 assert.equal(firmwareRequests[0].options.headers['X-Operation-Confirmation'],'ENVIAR FIRMWARE PARA '+settings.ip);assert.equal(firmwareRequests[0].options.headers['X-Module-Connection-Version'],'conn1');assert.equal(firmwareRequests[0].options.body,file.files[0]);
 file.files=[{size:0,name:'fixture.ota'}];file.events.change[0]();assert(send.disabled,'Empty OTA is blocked');
 file.files=[{size:16777217,name:'fixture.ota'}];file.events.change[0]();assert(send.disabled,'16 MB limit');
 state.request=6;settings.transport='USB';const beforeUsb=requests.length;await moduleUi.open('module',null,6);assert(find('Enviar firmware OTA').disabled&&find('Reiniciar módulo').disabled,'OTA e reinício indisponíveis na USB');assert.deepEqual(requests.slice(beforeUsb).map(r=>r.p),['/module/settings'],'Abrir USB também não executa comunicação física');
 state.request=7;state.session.permissions=['ModLoadData'];await moduleUi.open('module',null,7);
 const selectedModule=()=>nodes().find(n=>n.name==='downloadModule');
 assert.equal(selectedModule().value,'1','Single active module automatically selected');
 assert(!nodes().some(n=>n.placeholder==='Somente se a USB n\u00e3o disponibilizar a s\u00e9rie'),'No manual serial input');
 prompt=null;const promptsBeforeDownload=promptCalls;await click('Ler e conferir registros');assert.equal(promptCalls,promptsBeforeDownload,'USB read does not request typed confirmation');
 assert.equal(requests.filter(r=>r.p==='/module/download/preview').at(-1).body.serial,'777');
 modules=[{id:1,name:'Module fixture',serial:'777'},{id:2,name:'Other module',serial:'888'}];
 state.request=8;await moduleUi.open('module',null,8);assert.equal(selectedModule().value,'','Multiple modules require selection');
 const beforeAmbiguous=requests.filter(r=>r.p==='/module/download/preview').length;await click('Ler e conferir registros');
 assert.equal(requests.filter(r=>r.p==='/module/download/preview').length,beforeAmbiguous,'Ambiguous registration does not read hardware');
 selectedModule().value='2';selectedModule().events.change[0]();prompt=null;await click('Ler e conferir registros');assert.equal(promptCalls,promptsBeforeDownload,'Selected USB read does not request typed confirmation');
 assert.equal(requests.filter(r=>r.p==='/module/download/preview').at(-1).body.serial,'888','Selection survives refresh');
 modules=[{id:1,name:'Duplicate A',serial:'777'},{id:2,name:'Duplicate B',serial:'777'}];
 state.request=9;await moduleUi.open('module',null,9);assert.equal(selectedModule().value,'','Duplicate serial registrations remain ambiguous');
 settings.transport='Wi-Fi';state.request=10;await moduleUi.open('module',null,10);prompt=null;await click('Ler e conferir registros');
 assert.equal(requests.filter(r=>r.p==='/module/download/preview').at(-1).body.serial,undefined,'Wi-Fi obtains serial from device');
 testDownload=true;await click('Ler e conferir registros');
 assert(find('Gravar registros validados').disabled,'TESTE cannot enable production commit');
 assert(!find('Baixar relat\u00f3rio TESTE').hidden&&!find('Baixar relat\u00f3rio TESTE').disabled,'TESTE download available only after synthetic preview');
 const beforeTestDownload=requests.length,commitsBeforeTest=requests.filter(r=>r.p==='/module/download/commit').length;
 await click('Gravar registros validados');assert.equal(requests.filter(r=>r.p==='/module/download/commit').length,commitsBeforeTest,'Even invoked handler blocks TESTE production commit');
 await click('Baixar relat\u00f3rio TESTE');assert.equal(requests.length,beforeTestDownload,'TESTE export never calls device or SQL');
 assert.equal(downloads.at(-1).download,'SLI-relatorio-TESTE-777.html');assert((await downloadBlobs.at(-1).text()).includes('TESTE'));
 testDownload=false;
 emptyDownload=true;await click('Ler e conferir registros');const emptyDialog=nodes().find(n=>n.tag==='dialog'&&n.className?.includes('module-empty-dialog'));assert(emptyDialog?.open,'Empty read opens centered dialog');assert.equal(nodes().find(n=>n.className==='module-result').children.length,0,'No empty results table or raw JSON');await click('Entendi');assert(emptyDialog.removed,'Message can be dismissed');
 const commitsBeforeEmpty=requests.filter(r=>r.p==='/module/download/commit').length;
 prompt='GRAVAR DESCARGA NO BANCO';await click('Gravar registros validados');assert.equal(requests.filter(r=>r.p==='/module/download/commit').length,commitsBeforeEmpty,'Empty read cannot create report');
 state.request=11;state.session.permissions=['ModTranfert'];emptyDownload=false;await moduleUi.open('module',null,11);
 const markedDate=nodes().find(n=>n.className==='module-calendar-day'&&n.dataset.plannings==='1');assert(markedDate,'SQL planning dates marked in integrated transfer calendar');
 const beforeOpen=requests.length;await click('Abrir carregamento');assert.equal(requests.length,beforeOpen,'Opening transfer only displays the existing choices');
 const dateField=nodes().find(n=>n.name==='planningDate'),planField=nodes().find(n=>n.name==='planningId');planField.value='9';await planField.events.change[0]();
 assert.equal(requests.at(-1).p,'/module/transfer/planning/9','Selecting a planning automatically loads its SQL point grid');assert(nodes().some(n=>n.textContent==='Line fixture'));
 await click('Selecionar todos do planejamento');assert(nodes().find(n=>n.className==='module-transfer-totals').textContent.includes('0,25 kg'));assert(nodes().find(n=>n.className==='module-transfer-totals').textContent.includes('00:02:00'));
 await click('Desmarcar todos');assert(nodes().find(n=>n.className==='module-transfer-totals').textContent.includes('Pontos selecionados: 0'));
 multiPoints=true;await click('Consultar pontos');
 let boxes=nodes().filter(n=>n.type==='checkbox');boxes[0].checked=true;boxes[0].events.change[0]();boxes[2].checked=true;boxes[2].events.click[0]({shiftKey:true});boxes[2].events.change[0]();assert(boxes.every(n=>n.checked),'Shift selects the complete interval');
 boxes[2].checked=false;boxes[2].events.change[0]();boxes[0].checked=false;boxes[0].events.click[0]({shiftKey:true});boxes[0].events.change[0]();assert(boxes.every(n=>!n.checked),'Shift can deselect an interval');
 const filter=nodes().find(n=>n.type==='search');filter.value='Multi 2';filter.events.input[0]();await click('Selecionar resultados da pesquisa');filter.value='';filter.events.input[0]();boxes=nodes().filter(n=>n.type==='checkbox');assert.deepEqual(boxes.map(n=>n.checked),[false,true,false],'Bulk selection respects the search filter');
 dateField.value='2000-01-01';dateField.events.change[0]();assert.equal(planField.value,'');assert.equal(nodes().filter(n=>n.type==='checkbox').length,0,'Date change clears old planning points and selections');
 settings.transport='USB';modules=[{id:1,name:'USB fixture',serial:'777'}];state.request=20;
 await moduleUi.open('module',null,20);await click('Abrir carregamento');nodes().find(n=>n.name==='planningId').value='9';nodes().find(n=>n.name==='lubricatorId').value='7';await click('Consultar pontos');
 const usbPoint=nodes().find(n=>n.type==='checkbox');usbPoint.checked=true;usbPoint.events.change[0]();await click('Conferir pr\u00e9via da carga');await click('Enviar carga ao m\u00f3dulo');
 assert(lastConfirm.includes('777')&&lastConfirm.includes('USB: confirme'),'USB confirmation explicitly identifies manual association');
 await click('Limpar rotas');assert.equal(requests.filter(r=>r.p==='/module/action').at(-1).body.serial,'777','USB cleanup sends selected registration');assert(lastConfirm.includes('777'),'USB cleanup confirmation names associated serial');
 const beforeUsers=requests.filter(r=>r.p==='/module/action').length;await click('Limpar usu\u00e1rios');assert.equal(requests.filter(r=>r.p==='/module/action').length,beforeUsers,'Unsupported USB user cleanup never sends a command');
 modules=[];state.request=12;await moduleUi.open('module',null,12);await click('Abrir carregamento');
 assert(nodes().some(n=>n.textContent==='N\u00e3o existe m\u00f3dulo cadastrado.'),'Missing registration is clearly shown');
 const previewsBeforeEmpty=requests.filter(r=>r.p==='/module/transfer/preview').length;
 await click('Conferir pr\u00e9via da carga');assert.equal(requests.filter(r=>r.p==='/module/transfer/preview').length,previewsBeforeEmpty,'No preview request without module registration');
 moduleCountOverride=2;state.request=13;await moduleUi.open('module',null,13);
 assert(nodes().some(n=>n.textContent==='N\u00e3o existe m\u00f3dulo ativo. Ative um m\u00f3dulo cadastrado antes de enviar.'),'Inactive registrations are not described as nonexistent');
 console.log('PASSOU: F8 sem acesso automático, conexão compartilhada, seleção, prévias, confirmações, direitos, tag protegida, descarga, bloqueio duplicado e resposta obsoleta. DOM simulado.');
}
run().catch(e=>{console.error(e);process.exitCode=1;});
