// Teste de rotas/renderização em DOM simulado; não substitui QA visual no navegador.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
const root = path.resolve(__dirname, '../wwwroot');
// O DOM simulado não pode esconder referências a elementos ausentes no HTML real.
const html = fs.readFileSync(path.join(root, 'index.html'), 'utf8');
const htmlIds = new Set([...html.matchAll(/\bid="([^"]+)"/g)].map(match => match[1]));
const appSource = fs.readFileSync(path.join(root, 'app.js'), 'utf8');
for (const match of appSource.matchAll(/\$\('([^']+)'\)/g)) {
  if (match[1].startsWith('field-')||match[1]==='module-license-notice') continue; // IDs gerados em tempo de execução.
  assert(htmlIds.has(match[1]), `Elemento estático ausente no HTML real: ${match[1]}`);
}
const manifest = JSON.parse(fs.readFileSync(path.join(root, 'navigation.json'), 'utf8'));
function flatten(items) { return items.flatMap(item => [item, ...flatten(item.children || [])]); }
const entries = flatten([...manifest.menus, ...manifest.contexts]).filter(x => !x.separator);
assert.equal(manifest.menus.length, 10);
assert.equal(manifest.contexts.length, 8);
assert.equal(new Set(entries.map(x => x.route)).size, entries.length);
assert(entries.every(x => !x.label.includes('\ufffd')));
const elements = new Map();
class Element {
  constructor(tag) { this.tag = tag; this.children = []; this.hidden = false; this.value = ''; this.open = false; this.textContent = ''; this.events = {};const classes=()=>new Set((this.className||'').split(/\s+/).filter(Boolean));this.classList={contains:name=>classes().has(name),add:(...names)=>{const c=classes();names.forEach(n=>c.add(n));this.className=[...c].join(' ');},remove:(...names)=>{const c=classes();names.forEach(n=>c.delete(n));this.className=[...c].join(' ');},toggle:(name,force)=>{const c=classes(),enabled=force??!c.has(name);if(enabled)c.add(name);else c.delete(name);this.className=[...c].join(' ');return enabled;}}; }
  append(...children) { for(const child of children)child.parentElement=this;this.children.push(...children); }
  prepend(...children) { this.children.unshift(...children); }
  replaceChildren(...children) { this.children = [];this.append(...children); }
  addEventListener(name, callback) { (this.events[name] ||= []).push(callback); }
  setAttribute(name, value) { this[name] = value; }
  removeAttribute(name) { delete this[name]; }
  focus() { document.activeElement=this; }
  remove() {if(this.parentElement)this.parentElement.children=this.parentElement.children.filter(c=>c!==this);}
  click() {if(!this.disabled)for(const callback of this.events.click||[])callback({target:this,preventDefault(){}});}
  closest(selector) {if(selector[0]==='.'&&this.classList.contains(selector.slice(1))||this.tag===selector)return this;return this.parentElement?.closest(selector)||null;}
  close() { this.open = false; }
  showModal() { this.open = true; }
  reportValidity() { return true; }
  get options() { return this.children.filter(x=>x.tag==='option'); }
  get selectedOptions() { return this.options.filter(x=>x.selected); }
  get hash() { return this.href?.includes('#') ? this.href.slice(this.href.indexOf('#')) : ''; }
  querySelectorAll(tag) { return flattenDom(this.children).filter(x => tag==='button:not(:disabled)'?x.tag==='button'&&!x.disabled:x.tag === tag); }
  querySelector(selector) {return this.querySelectorAll(selector)[0]||null;}
}
function flattenDom(items) { return items.flatMap(item => [item, ...flattenDom(item.children || [])]); }
const documentEvents = {};
const document = {
  getElementById(id) { if (!elements.has(id)) elements.set(id, new Element('div')); return elements.get(id); },
  createElement(tag) { return new Element(tag); },
  addEventListener(name, callback) { (documentEvents[name] ||= []).push(callback); }
};
const names = ['MACHINERY', 'COMPONENTS', 'LUBRICANTS', 'TRANSPONDERS', 'LUBRICATOR', 'MODULE', 'SCHEDULES','GROUP_TRANSPONDERS'];
const plantFixture={company:'Planta teste',tables:{MACHINERY:[{MachineID:1,MachineName:'Linha A'}],COMPONENTS:[{ComponentID:2,ComponentName:'Motor',MachineryID:1}],TRANSPONDERS:[
  {TransponderID:3,TransponderName:'Mancal',ComponentID:2,PointType:1,RoadsID:7,LubricantsID:2,GreaseQuantity:250,GreaseUnit:'gr',Interval:20,IntervalUnit:'Semaine(s)',RefPressure:35,Status:'ACTIVATED'},
  {TransponderID:4,TransponderName:'Distribuidor',ComponentID:2,PointType:2},
  {TransponderID:5,TransponderName:'Saída bloco',ComponentID:2,PointType:2}]},blocks:[{parent:'-1',child:'4'},{parent:'4',child:'5'}],restricted:[],groups:[{NumGroupTransponder:7,Nom:'Grupo teste',ListeNumMachine:'1'},{NumGroupTransponder:8,Nom:'Grupo vazio',ListeNumMachine:null}]};
const ids = ['MachineID','ComponentID','LubricantID','TransponderID','IdLubricator','IdModule','PlanningID','NumGroupTransponder'];
const catalog = names.map((name,i) => ({name,label:name,idField:ids[i],fields:[{name:'Name',label:'Nome',type:'text',maxLength:200,required:true}]}));
catalog.find(e=>e.name==='TRANSPONDERS').fields=[
  {name:'TransponderName',label:'Nome',type:'text'},
  {name:'ComponentID',label:'Equipamento',type:'integer',reference:'COMPONENTS'},
  {name:'LubricantsID',label:'Lubrificante',type:'integer',reference:'LUBRICANTS'},
  {name:'PointType',label:'Tipo',type:'integer'}
];
const lookupFixture={entities:[],items:{LUBRICANTS:[{LubricantID:2,LubricantName:'Graxa EP 2'}]}};
const mockWindow={addEventListener(){},print(){}};
const seenRequests=[];
const context = vm.createContext({document, window:mockWindow, location:{hash:'#overview'}, console, Intl, Date,crypto:require('node:crypto'),setTimeout,clearTimeout,
  fetch:async (url,options) => {seenRequests.push({url,headers:options?.headers});return {ok:true,status:200,json:async () => url === '/navigation.json' ? manifest : url === '/api/session' ? {authenticated:true,loginEnabled:true} : url === '/api/catalog' ? {entities:catalog} : url === '/api/summary' ? {counts:{}} : url==='/api/plant-tree/lookups'?lookupFixture:url==='/api/plant-tree'?plantFixture:url==='/api/workflows/statistics' ? {entities:[],pointsWithoutGroup:0,plannedByMonth:[]} : {items:[],total:0,versions:{}}};}});
vm.runInContext(fs.readFileSync(path.join(root,'app.js'),'utf8'),context);
vm.runInContext(fs.readFileSync(path.join(root,'workflows.js'),'utf8'),context);
vm.runInContext(fs.readFileSync(path.join(root,'plant-tree.js'),'utf8'),context);
async function run() {
  // Aguarda a inicialização assíncrona com respostas determinísticas acima.
  for (let i=0;i<10;i++) await new Promise(resolve => setImmediate(resolve));
  assert.equal(elements.get('desktop-menu').children.length, 10);
  assert(elements.get('desktop-menu').children.every(el=>el.tag==='a'),'All primary menus open their pages directly');
  assert.equal(elements.get('desktop-menu').querySelectorAll('details').length,0,'No primary dropdowns remain');
  for(let i=0;i<manifest.menus.length;i++)assert.equal(elements.get('desktop-menu').children[i].href,'#'+manifest.menus[i].route,'Canonical menu destinations preserved');

  const moduleMenu=manifest.menus.find(item=>item.id==='moduleToolStripMenuItem');
  const moduleEntry=elements.get('desktop-menu').children[manifest.menus.indexOf(moduleMenu)];
  assert.equal(moduleEntry.tag,'a','Module menu is a direct link, not a dropdown');
  assert.equal(moduleEntry.href,'#'+moduleMenu.route,'F8 keeps its canonical operational route');
  assert(!flattenDom(elements.get('desktop-menu').children).some(el=>moduleMenu.children.some(child=>el.href==='#'+child.route)),'Redundant module submenu options are not rendered');

  assert.equal(elements.get('navigation').children.length, 4);
  const shortcutToggle=elements.get('navigation').children[2];
  const shortcuts=elements.get('navigation').children[3];
  assert.equal(shortcuts.hidden,true,'Atalhos recolhidos por padrão');
  assert.equal(shortcuts.children.length,9,'Oito cadastros e menus da estrutura preservados');
  shortcutToggle.events.click[0]();assert.equal(shortcuts.hidden,false);assert.equal(shortcutToggle['aria-expanded'],'true');
  shortcutToggle.events.click[0]();assert.equal(shortcuts.hidden,true);assert.equal(shortcutToggle['aria-expanded'],'false');
  assert.equal(elements.get('navigation').children[1],elements.get('plant-sidebar'),'Árvore logo abaixo de Visão geral no menu lateral');
  const plant=context.window.mintPlant.build(plantFixture);
  assert.equal(plant.children[0].label,'Linha A');
  const equipment=plant.children[0].children[0];assert.equal(equipment.label,'Motor');
  assert.equal(equipment.children.length,2,'Filho do bloco não deve se repetir na raiz do equipamento');
  assert.equal(equipment.children.find(n=>n.block).children[0].label,'Saída bloco');
  assert.equal(elements.get('plant-status').textContent.includes('dados locais'),true);
  const pointButton=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='button'&&n.textContent==='Mancal');
  pointButton.events.click[0]();assert(flattenDom(elements.get('plant-detail').children).some(n=>n.tag==='h3'&&n.textContent==='Mancal'));
  assert.equal(pointButton['aria-pressed'],'true','A árvore destaca o ponto selecionado');
  const detailContent=flattenDom(elements.get('plant-detail').children);
  for(const text of ['250 g','20 semanas','35 bar','Ativo','Graxa EP 2','Motor'])assert(detailContent.some(n=>n.textContent===text),'Detalhe formatado: '+text);
  assert(flattenDom(elements.get('plant-detail').children).some(n=>n.textContent==='Copiar para…'));
  const rootButton=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='button'&&n.textContent==='Planta teste');
  rootButton.events.contextmenu[0]({preventDefault(){}});
  const contextMenu=flattenDom(elements.get('plant-tree').children).find(n=>n.classList.contains('plant-context-menu'));
  assert(contextMenu&&contextMenu.children.some(n=>n.textContent==='Adicionar linha / seção'),'Menu contextual reutiliza ações reais');
  contextMenu.events.keydown[0]({key:'Escape',preventDefault(){}});
  assert(!flattenDom(elements.get('plant-tree').children).includes(contextMenu));
  const addLine=flattenDom(elements.get('plant-detail').children).find(n=>n.textContent==='Adicionar linha / seção');
  await addLine.events.click[0]();
  assert.equal(elements.get('editor').open,true,'Adicionar pela raiz reutiliza editor');
  assert.equal(vm.runInContext('state.treeEdit.action',context),'create');
  assert.equal(vm.runInContext('state.treeEdit.entity',context),'MACHINERY');
  elements.get('editor').close();vm.runInContext('state.treeEdit=null',context);
  const equipmentButton=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='button'&&n.textContent==='Motor');
  const lineButton=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='button'&&n.textContent==='Linha A');
  const transfer={setData(){}};
  equipmentButton.events.dragstart[0]({dataTransfer:transfer});
  lineButton.events.drop[0]({preventDefault(){}});
  assert(flattenDom(elements.get('plant-detail').children).some(n=>n.tag==='button'&&n.textContent==='Copiar'),'Arraste abre confirmação de cópia, não movimento');
  equipmentButton.events.dragend[0]();
  elements.get('plant-search').value='Saída';elements.get('plant-search').events.input[0]();await new Promise(resolve=>setTimeout(resolve,150));
  let treeElements=flattenDom(elements.get('plant-tree').children);
  assert(treeElements.some(n=>n.textContent==='Linha A'),'Pesquisa mantém os ancestrais');
  assert(treeElements.some(n=>n.textContent==='Saída bloco'));
  assert(!treeElements.some(n=>n.textContent==='Mancal'));
  elements.get('plant-search').value='';elements.get('plant-search').events.input[0]();await new Promise(resolve=>setTimeout(resolve,150));
  elements.get('plant-collapse').events.click[0]();
  assert(elements.get('plant-tree').querySelectorAll('details').every(n=>!n.open));
  elements.get('plant-search').value='Motor';elements.get('plant-search').events.input[0]();await new Promise(resolve=>setTimeout(resolve,150));
  elements.get('plant-search').value='';elements.get('plant-search').events.input[0]();await new Promise(resolve=>setTimeout(resolve,150));
  assert(elements.get('plant-tree').querySelectorAll('details').every(n=>!n.open),'Busca preserva estado de expansão');
  elements.get('plant-expand').events.click[0]();
  assert(elements.get('plant-tree').querySelectorAll('details').every(n=>n.open));
  let picker=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='select'&&n['aria-label']==='Visualiza\u00e7\u00e3o da \u00e1rvore');
  assert(picker,'Tree view switch exists');picker.value='groups';picker.events.change[0]();
  let groupNodes=flattenDom(elements.get('plant-tree').children);assert(groupNodes.some(n=>n.textContent==='Grupo teste'));assert(groupNodes.some(n=>n.textContent==='Mancal'));assert(!groupNodes.some(n=>n.textContent==='Distribuidor'),'Group only shows points assigned to it');
  groupNodes.find(n=>n.tag==='button'&&n.textContent==='Grupo vazio').click();assert(flattenDom(elements.get('plant-detail').children).some(n=>n.textContent.includes('0 linha(s), 0 equipamento(s), 0 ponto(s)')),'Empty group displays zero totals');
  picker=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='select');picker.value='plant';picker.events.change[0]();
  const blockButton=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='button'&&n.textContent==='Distribuidor');blockButton.click();flattenDom(elements.get('plant-detail').children).find(n=>n.textContent==='Adicionar v\u00e1rios pontos').click();
  assert(flattenDom(elements.get('plant-detail').children).some(n=>n.className==='plant-batch-form'),'Block has multi-row editor');
  const countBatchRows=()=>flattenDom(elements.get('plant-detail').children).filter(n=>n.tag==='input'&&n['aria-label']==='Nome').length;
  assert.equal(countBatchRows(),1);flattenDom(elements.get('plant-detail').children).find(n=>n.textContent==='Adicionar linha').click();assert.equal(countBatchRows(),2,'Batch supports multiple children');
  flattenDom(elements.get('plant-detail').children).find(n=>n.tag==='button'&&n.textContent==='Retirar').click();assert.equal(countBatchRows(),1,'Batch row can be removed');
  let tested = 0;
  for (const item of entries) {
    if (item.id === 'testToolStripMenuItem1') continue;
    context.location.hash = '#' + item.route;
    await vm.runInContext('navigate()', context);
    assert(elements.get('page-title').textContent, item.route);
    assert.equal(elements.get('workspace').hidden, false);
    if(mockWindow.mintWorkflows.canOpen(item.route,item)) {
      assert.equal(elements.get('workflows-page').hidden,false,item.route);
      assert.equal(elements.get('status').textContent,'',item.route+': falha ao renderizar função');
    } else if (!vm.runInContext('Object.hasOwn(legacyEntities,'+JSON.stringify(item.id)+')',context) && item.id!=='searchToolStripMenuItem') {
      assert.equal(elements.get('legacy-page').hidden, false, item.route);
      assert.equal(elements.get('page-title').textContent, item.label, item.route);
    }
    document.getElementById('editor').close(); tested++;
  }
  vm.runInContext("state.source='sqlserver';state.readOnly=true;sourceNotice()",context);
  context.location.hash='#MACHINERY';await vm.runInContext('navigate()',context);
  vm.runInContext('openEditor()',context);
  assert.equal(elements.get('editor').open,false,'Editor SQL deve permanecer fechado');
  assert.equal(elements.get('new-record').hidden,true);
  assert.equal(elements.get('import-records').hidden,true);
  assert(seenRequests.some(r=>r.url.startsWith('/api/MACHINERY')&&r.headers['X-Mint-Source']==='sqlserver'));
  vm.runInContext('state.databaseStatus={treeWritesEnabled:true};sourceNotice()',context);
  const editablePoint=flattenDom(elements.get('plant-tree').children).find(n=>n.tag==='button'&&n.textContent==='Mancal');
  editablePoint.events.click[0]();
  const sqlEdit=flattenDom(elements.get('plant-detail').children).find(n=>n.tag==='button'&&n.textContent==='Editar');
  assert.equal(sqlEdit.disabled,false,'SQL ativado libera edição pela árvore');
  await sqlEdit.events.click[0]();assert.equal(elements.get('editor').open,true);
  assert.equal(vm.runInContext('state.treeEdit.source',context),'sqlserver');
  elements.get('editor').close();vm.runInContext('state.treeEdit=null;state.databaseStatus={};',context);
  const previousFetch=context.fetch;let resolveRead;
  context.fetch=()=>new Promise(resolve=>{resolveRead=resolve;});
  const pending=vm.runInContext('loadData(state.catalog[0])',context);
  vm.runInContext("state.source='local';state.data={}",context);
  resolveRead({ok:true,status:200,json:async()=>({items:[],total:0,versions:{}})});
  await assert.rejects(pending,/Fonte de dados alterada/);
  assert.equal(vm.runInContext('Object.hasOwn(state.data,"MACHINERY")',context),false,'Resposta SQL antiga não deve entrar nos dados locais');
  context.fetch=previousFetch;vm.runInContext('state.readOnly=false;sourceNotice()',context);
  const help = manifest.menus.find(x => x.id === 'helpToolStripMenuItem');
  for (const callback of documentEvents.keydown) callback({key:'F10',preventDefault(){},ctrlKey:false,altKey:false,metaKey:false});
  assert.equal(context.location.hash, help.route);
  elements.get('editor').open = true;
  context.location.hash = '#unchanged';
  for (const callback of documentEvents.keydown) callback({key:'F1',preventDefault(){}});
  assert.equal(context.location.hash,'#unchanged','Atalho não deve sair durante edição');
  // Exercita o envio do formulário, não apenas o bootstrap já autenticado.
  vm.runInContext("showLogin();configureLogin({mode:'sqlserver',loginEnabled:true,authenticated:false})",context);
  elements.get('username').value='usuario-teste';elements.get('password').value='senha-teste';
  let loginBody;
  context.fetch=async(url,options)=>{
    if(url==='/api/session/login') {
      loginBody=JSON.parse(options.body);
      return {ok:true,status:200,json:async()=>({authenticated:true})};
    }
    if(url==='/api/session')return {ok:true,status:200,json:async()=>({authenticated:true,mode:'sqlserver',username:'usuario-teste',group:'Grupo teste'})};
    return previousFetch(url,options);
  };
  context.location.hash='#overview';
  const submitter=elements.get('login-submit');
  await elements.get('login-form').events.submit[0]({preventDefault(){},submitter});
  assert.deepEqual(loginBody,{username:'usuario-teste',password:'senha-teste'});
  assert.equal(elements.get('login-error').textContent,'','Login não deve falhar ao abrir a área de trabalho');
  assert.equal(elements.get('login-screen').hidden,true);
  assert.equal(elements.get('workspace').hidden,false);
  assert.equal(elements.get('session-user').hidden,false);
  assert.equal(elements.get('session-username').textContent,'usuario-teste');
  assert.equal(elements.get('session-group').textContent,'Grupo teste');
  assert.equal(elements.get('password').value,'');
  assert.equal(submitter.disabled,false);
  // Sorting/paging are presentation-only and retain the actual record IDs.
  vm.runInContext("state.current=state.catalog.find(e=>e.name==='MACHINERY');state.data.MACHINERY=Array.from({length:65},(_,i)=>({MachineID:i+1,Name:'Linha '+(i+1)}));state.readOnly=true;state.recordsView=null;renderTable();",context);
  assert.equal(elements.get('table-body').children.length,50);
  let pager=elements.get('records').children.find(n=>n.classList.contains('records-pagination'));
  pager.children.find(n=>n.textContent==='Próxima').click();
  assert.equal(elements.get('table-body').children.length,15);
  assert.equal(elements.get('table-body').children[0].children[0].textContent,'#51');
  const idSort=elements.get('table-head').children[0].children[0].children[0];idSort.click();
  assert.equal(elements.get('table-body').children[0].children[0].textContent,'#65');
  // Perfil de consulta: mesmos menus, sem ações administrativas ou de edição.
  const profileSession={authenticated:true,mode:'sqlserver',username:'consulta',group:'Consulta',permissions:['MachConsult'],
    menuRights:{configToolStripMenuItem:'ConfigSite',testToolStripMenuItem:'MachAjout'},
    entityAccess:{MACHINERY:{read:true,create:false,edit:false,status:false,import:false,export:false}}};
  context.fetch=async(url,options)=>url==='/api/session'
    ?{ok:true,status:200,json:async()=>profileSession}:previousFetch(url,options);
  await vm.runInContext('enterWorkspace()',context);
  const config=manifest.menus.find(item=>item.id==='configToolStripMenuItem');
  assert.equal(vm.runInContext('menuAllowed(legacyIndex.get('+JSON.stringify(config.route)+'))',context),false);
  const disabledConfig=flattenDom(elements.get('desktop-menu').children).find(item=>item.textContent==='Configurações');
  assert.equal(disabledConfig['aria-disabled'],'true','Menu preservado e desabilitado por perfil');
  context.location.hash='#'+config.route;await vm.runInContext('navigate()',context);
  assert.match(elements.get('status').textContent,/perfil/,'URL direta também deve informar a restrição');
  context.location.hash='#MACHINERY';await vm.runInContext('navigate()',context);
  assert.equal(elements.get('new-record').disabled,true);
  assert.equal(elements.get('export-records').disabled,true);
  vm.runInContext('openEditor()',context);assert.equal(elements.get('editor').open,false);
  // Logout invalida carregamentos em andamento e limpa dados da planta.
  let resolvePlant;
  context.fetch=url=>url==='/api/plant-tree/lookups'?Promise.resolve({ok:true,status:200,json:async()=>({entities:[],items:{}})}):new Promise(resolve=>{resolvePlant=resolve;});
  const pendingPlant=context.window.mintPlant.load();
  vm.runInContext('showLogin()',context);
  assert.equal(elements.get('session-user').hidden,true);
  assert.equal(elements.get('session-username').textContent,'');
  resolvePlant({ok:true,status:200,json:async()=>plantFixture});await pendingPlant;
  assert.equal(elements.get('plant-tree').children.length,0);
  assert.equal(elements.get('plant-detail').children.length,0);
  console.log(`PASSOU: ${entries.length} entradas únicas; ${tested} rotas renderizadas; atalhos e navegação. DOM simulado, não QA visual.`);
}
run().catch(error => { console.error(error); process.exitCode=1; });
