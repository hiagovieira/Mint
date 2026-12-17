'use strict';
const $ = id => document.getElementById(id);
const plantSidebar = $('plant-sidebar');
const state = { catalog: [], data: {}, versions: {}, current: null, editId: null, request: 0,source:'local',readOnly:false,databaseStatus:null,session:null };
const icons = ['▦', '▣', '◈', '◉', '◇', '▤', '▧'];
const legacyEntities = {
  'config-tabGreaseUser': 'LUBRICATOR', 'config-tabPage4': 'LUBRICANTS', 'config-tabPage6': 'MODULE',
  testToolStripMenuItem: 'MACHINERY', ajouterGroupeToolStripMenuItem:'GROUP_TRANSPONDERS',
  ajouterComposantToolStripMenuItem: 'COMPONENTS', ajouterGraisseurToolStripMenuItem: 'TRANSPONDERS',
  supprimerComposantToolStripMenuItem:'MACHINERY',supprimerGraisseurToolStripMenuItem:'COMPONENTS',supprimerGraisseurToolStripMenuItem1:'TRANSPONDERS',supprimerGroupeToolStripMenuItem:'GROUP_TRANSPONDERS',
  'afficherDétailsToolStripMenuItem':'MACHINERY','afficherDétailsToolStripMenuItem1':'MACHINERY','afficherDétailsToolStripMenuItem2':'COMPONENTS',
  'afficherDétailsToolStripMenuItem3':'TRANSPONDERS','afficherDétailsToolStripMenuItem4':'GROUP_TRANSPONDERS','afficherDétailsToolStripMenuItem5':'GROUP_TRANSPONDERS'
};
const legacyCreate = new Set(['testToolStripMenuItem', 'ajouterComposantToolStripMenuItem', 'ajouterGraisseurToolStripMenuItem','ajouterGroupeToolStripMenuItem']);
const originalLabels = { MACHINERY: 'Linhas / seções', COMPONENTS: 'Máquinas / equipamentos', TRANSPONDERS: 'Componentes / pontos de lub.' };
let legacy = { menus: [], contexts: [] };
let legacyIndex = new Map();
let routeRights = new Map();
function entityAllowed(action, entity=state.current?.name) {
  return state.session?.mode!=='sqlserver' || !entity || state.session.entityAccess?.[entity]?.[action]===true;
}
function menuAllowed(item) {
  if(item?.id==='moduleToolStripMenuItem')return window.mintModule?.allowed?.()??(state.session?.mode!=='sqlserver'||['ConfigSite','ModLoadData','ModTranfert','ModSynch','ModDelTag','ModBootLoader'].some(r=>state.session.permissions?.includes(r)));
  return state.session?.mode!=='sqlserver' || (routeRights.get(item?.route)||[]).every(right=>state.session.permissions?.includes(right));
}
function protectMenuLink(link,item) {
  if(menuAllowed(item))return;
  link.setAttribute('aria-disabled','true');link.setAttribute('tabindex','-1');
  link.title='Não autorizado pelo seu perfil';
  link.addEventListener('click',event=>event.preventDefault());
}
function entityLabel(entity) { return originalLabels[entity.name] || entity.label; }
async function api(path, method = 'GET', body, headers = {}) {
  const requestedSource=headers['X-Mint-Source']||state.source;
  const dataRead=method==='GET'&&(path==='/plant-tree'||path==='/plant-tree/lookups'||path==='/configuration'||path==='/summary'||/^\/[A-Z_]+(?:\?|$)/.test(path));
  const response = await fetch('/api' + path, {
    method, credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json', 'X-Mint-Request': '1','X-Mint-Source':state.source, ...headers },
    ...(body === undefined ? {} : { body: JSON.stringify(body) })
  });
  const result = await response.json().catch(() => ({}));
  // Aceita o identificador da API ainda em execução durante a atualização.
  if (path === '/session' && result.mode === 'legado') result.mode = 'sqlserver';
  if (!response.ok) {
    const moduleRegistration=method==='POST'&&(
      path==='/MODULE'||path==='/files/MODULE/csv'||
      path==='/configuration'&&body?.tab==='tabPage6'&&['create','save'].includes(body?.action)
    )||method==='PUT'&&/^\/MODULE\/\d+$/.test(path);
    if(moduleRegistration&&typeof result.error==='string'&&result.error.startsWith('Esse módulo não tem licença válida.'))showModuleLicenseNotice(result.error);
    if(dataRead&&requestedSource==='sqlserver'&&state.source===requestedSource&&response.status===503){state.databaseStatus={...state.databaseStatus,connected:false};window.mintShell?.sync();}
    if (response.status === 401 && !path.includes('/session/login')) showLogin();
    throw new Error(result.error || (response.status === 429 ? 'Muitas tentativas. Aguarde um minuto.' : `Falha na solicitação (${response.status}).`));
  }
  if(dataRead&&state.source===requestedSource){state.lastDataRefresh=new Date().toISOString();if(requestedSource==='sqlserver')state.databaseStatus={...state.databaseStatus,connected:true};window.mintShell?.dataUpdated?.(state.lastDataRefresh);}
  return result;
}
function node(tag, text, className) {
  const element = document.createElement(tag);
  if (text !== undefined) element.textContent = text;
  if (className) element.className = className;
  return element;
}
function showModuleLicenseNotice(message){
  const existing=$('module-license-notice');
  if(existing){existing.querySelector('p').textContent=message;existing.querySelector('button').focus();return;}
  const previous=document.activeElement;
  const dialog=node('dialog',undefined,'module-license-notice');dialog.id='module-license-notice';
  dialog.setAttribute('role','alertdialog');dialog.setAttribute('aria-modal','true');
  dialog.setAttribute('aria-labelledby','module-license-notice-title');dialog.setAttribute('aria-describedby','module-license-notice-message');
  const title=node('h2','Módulo sem licença válida');title.id='module-license-notice-title';
  const detail=node('p',message);detail.id='module-license-notice-message';
  const ok=node('button','OK');ok.type='button';ok.autofocus=true;ok.addEventListener('click',()=>dialog.close());
  dialog.append(title,detail,ok);document.body.append(dialog);
  dialog.addEventListener('close',()=>{dialog.remove();if(previous?.isConnected)previous.focus();},{once:true});
  dialog.showModal();ok.focus();
}
function showLogin() {
  $('module-license-notice')?.close();
  window.mintLicenseSettings?.clear();
  window.mintDatabaseSettings?.clear();
  window.mintTracking?.clear();
  window.mintDashboard?.clear();
  window.mintRuntime?.stop();
  $('session-user').hidden=true;$('session-username').textContent='';$('session-group').textContent='';$('session-avatar').textContent='';
  window.mintPlant?.clear();window.mintConfiguration?.clear();window.mintModule?.clear();
  state.request++;
  state.catalog = []; state.data = {}; state.versions = {}; state.current = null;
  state.referenceCatalog=[];state.referenceData={};
  $('editor').close(); $('fields').replaceChildren(); $('table-body').replaceChildren();
  $('workflows-page').replaceChildren();$('global-results').replaceChildren();
  $('workspace').hidden = true; $('login-screen').hidden = false;
    $('password').value = ''; $('username').value = '';
    (state.session?.mode==='sqlserver'?$('username'):$('password')).focus();
}
async function loadData(entity) {
  const source=state.source;
  const items = []; const versions = {}; let total = 0;
  do {
    const page = await api('/' + entity.name + '?skip=' + items.length + '&take=1000','GET',undefined,{'X-Mint-Source':source});
    if(source!==state.source)throw new Error('Fonte de dados alterada. A resposta anterior foi descartada.');
    if(state.readOnly && page.total>50000)throw new Error('Consulta excede 50.000 registros. A API paginada permanece disponível; filtros de servidor serão adicionados.');
    items.push(...page.items); total = page.total;
    Object.assign(versions, page.versions);
    if (!page.items.length) break;
  } while (items.length < total);
  state.data[entity.name] = items;
  state.versions[entity.name] = versions;
  return items;
}
function sourceNotice() {
  const writable=state.readOnly&&state.databaseStatus?.treeWritesEnabled;
  $('source-notice').textContent=writable?'SQL Server: edição da planta habilitada pelas ações da árvore. Remover desativa o ramo, sem apagar cadastros. As demais telas permanecem em consulta.' : state.readOnly?'SQL Server: dados reais em SOMENTE LEITURA. Criar, editar, importar e gerar rotas no banco estão bloqueados nesta etapa. Não há gravações no SQL Server.'
    :'Dados locais isolados: cadastros, grupos, planejamento, agenda, CSV e backup. Nada é gravado no SQL Server ao usar esta fonte.';
  $('data-source').value=state.source;
  $('new-record').hidden=state.readOnly;$('import-records').hidden=state.readOnly;
  $('new-record').disabled=!entityAllowed('create');$('import-records').disabled=!entityAllowed('import');
  $('export-records').disabled=!entityAllowed('export');
  const db=state.databaseStatus;
  $('database-status').textContent=db?.connected?'Conectado: '+db.database+' · '+db.server:(db?.configured?'SQL configurado, mas indisponível.':'SQL não configurado');
  $('environment-top').textContent=writable?'Banco real · edição da planta':state.readOnly?'Banco real · somente leitura':'Ambiente isolado';
  $('sql-source-option').textContent=writable?'SQL Server · edição da planta':'SQL Server · somente leitura';
  $('global-search-description').textContent=state.readOnly?'Pesquisa nos cadastros do SQL Server.':'Pesquisa nos cadastros locais isolados. Nada é consultado no SQL Server nesta fonte.';
  $('source-footer').textContent=writable?'SQL Server · edição da planta':state.readOnly?'SQL Server · consulta':'Dados locais isolados';
}
function recordLabel(entity, record) {
  const field = entity.fields.find(f => f.name.endsWith('Name')) || entity.fields.find(f => f.type === 'text');
  return String(record?.[field?.name] || record?.[entity.idField] || '');
}
function displayValue(field, value) {
  if (value === null || value === undefined || value === '') return '—';
  if (field.type === 'id-list' && field.reference) {
    const entity = state.catalog.find(e => e.name === field.reference);
    return String(value).split(';').filter(Boolean).map(id => {
      const target=state.data[field.reference]?.find(r=>r[entity.idField]===Number(id));
      return target?recordLabel(entity,target):'#'+id;
    }).join(', ');
  }
  if (field.reference) {
    const entity = state.catalog.find(e => e.name === field.reference);
    const target = state.data[field.reference]?.find(r => r[entity.idField] === value);
    return target ? recordLabel(entity, target) : '#' + value;
  }
  const terms={ACTIVATED:'Ativado',DISABLED:'Desativado',Stopped:'Parado',Started:'Em operação','Jour(s)':'Dia(s)','Semaine(s)':'Semana(s)',Mois:'Mês/Meses','Année(s)':'Ano(s)'};
  if(terms[value]) return terms[value];
  if (field.type === 'date') {
    const parts = String(value).split('-');
    return parts.length === 3 ? parts.reverse().join('/') : String(value);
  }
  return typeof value === 'number' ? value.toLocaleString('pt-BR') : String(value);
}
function renderNavigation() {
  $('navigation').replaceChildren();
  const overview = node('a'); overview.href = '#overview';
  overview.addEventListener('click',()=>window.mintPlant?.overview());
  overview.append(node('span', '▥', 'nav-icon'), node('span', 'Visão geral'));
    $('navigation').append(overview,plantSidebar);
    const toggle=node('button','Expandir cadastros','sidebar-expand');toggle.type='button';
    const shortcuts=node('div',undefined,'sidebar-shortcuts');shortcuts.id='sidebar-shortcuts';shortcuts.hidden=true;
    toggle.setAttribute('aria-expanded','false');toggle.setAttribute('aria-controls','sidebar-shortcuts');
    toggle.addEventListener('click',()=>{
      shortcuts.hidden=!shortcuts.hidden;
      toggle.setAttribute('aria-expanded',String(!shortcuts.hidden));
      toggle.textContent=shortcuts.hidden?'Expandir cadastros':'Recolher cadastros';
    });
  state.catalog.forEach((entity, i) => {
    const link = node('a'); link.href = '#' + entity.name;
    link.append(node('span', icons[i] || '▤', 'nav-icon'), node('span', entityLabel(entity)));
      shortcuts.append(link);
  });
    const structure = node('a', 'Menus da estrutura'); structure.href = '#app/structure'; shortcuts.append(structure);
    $('navigation').append(toggle,shortcuts);
}
function renderDesktopMenu() {
  $('desktop-menu').replaceChildren();
  function entry(item) {
    if (item.separator) return node('hr');
    const link = node('a', item.id === 'configToolStripMenuItem' ? 'Configurações' : item.label); link.href = '#' + item.route;
    protectMenuLink(link,item);
    if (item.id === 'testToolStripMenuItem1') link.hidden=true;
    return link;
  }
  for (const item of legacy.menus) $('desktop-menu').append(entry(item));
  window.mintShell?.sync();
}
$('desktop-menu').addEventListener('click', event => {
  if (event.target.closest('a')) for (const details of $('desktop-menu').querySelectorAll('details')) details.open = false;
});
document.addEventListener('click', event => {
  if (!event.target.closest('#desktop-menu')) for (const details of $('desktop-menu').querySelectorAll('details')) details.open = false;
});
function actionCard(item, description) {
  const card = node('a', undefined, 'legacy-card'); card.href = '#' + item.route;
  protectMenuLink(card,item);
  card.append(node('strong', item.label), node('span', description || (legacyEntities[item.id] || window.mintWorkflows?.canOpen(item.route,item) ? 'Função disponível nesta etapa' : item.children?.length ? 'Abrir opções originais' : 'Opção preservada · migração pendente')));
  return card;
}
function renderLegacy(route) {
  $('legacy-page').hidden = false; $('legacy-actions').replaceChildren();
  if(route==='app/catalogs'){
    $('page-title').textContent='Cadastros';$('legacy-description').hidden=true;
    const entries=window.mintShell?.catalogEntries?.()??state.catalog.filter(e=>entityAllowed('read',e.name)).map(e=>({route:e.name,label:entityLabel(e)}));
    for(const entry of entries)$('legacy-actions').append(actionCard({...entry.item,route:entry.route,label:entry.label},'Abrir cadastro'));
    if(!entries.length)$('legacy-actions').append(node('p','Seu perfil não possui cadastros disponíveis.'));
    return;
  }
  const item = legacyIndex.get(route);
  $('page-title').textContent = item?.label || (route === 'app/structure' ? 'Menus da estrutura' : 'Opção não encontrada');
  const help = item?.id === 'helpToolStripMenuItem';
  $('legacy-description').textContent = help ? 'SLI - Sistema de Lubrificação Inteligente. Organize a planta, planeje rotas, acompanhe execuções e consulte o histórico. O acesso às funções depende das permissões do usuário. Escape fecha os menus.'
    : item?.children?.length || route === 'app/structure' ? ''
    : 'Selecione uma das funções disponíveis no menu do SLI.';
  $('legacy-description').hidden=!$('legacy-description').textContent;
  const children = route === 'app/structure' ? legacy.contexts : item?.children || [];
  for (const child of children) if (!child.separator) $('legacy-actions').append(actionCard(child));
  if (item?.id === 'planificationToolStripMenuItem1') $('legacy-actions').append(actionCard({label:'Cadastros de agendamentos',route:'SCHEDULES'}, 'Cadastro simples disponível; recorrência e execução de rotas pendentes'));
  if (item?.id === 'moduleToolStripMenuItem') $('legacy-actions').prepend(actionCard({label:'Cadastro de módulos',route:'MODULE'}, 'Cadastro disponível; sem comunicação com equipamento'));
  if (item?.id === 'statistiqueToolStripMenuItem') $('legacy-actions').append(actionCard({label:'Visão geral dos cadastros',route:'overview'}, 'Contagens locais; cálculos e gráficos legados ainda pendentes'));
  if(item?.id==='rapportToolStripMenuItem'&&(state.session?.mode!=='sqlserver'||state.session.permissions?.includes('RappConsult')))$('legacy-actions').prepend(actionCard({label:'Relatórios de execução',route:'module-reports'},'Consultar e imprimir descargas já validadas no SQL Server'));
}
async function navigate() {
  if (!$('login-screen').hidden) return;
  window.mintTracking?.clear();
  window.mintDashboard?.clear();
  window.mintShell?.sync();
  const token = ++state.request;
  $('workflows-page').classList.remove('reports-page');
  let name;
  try { name = decodeURIComponent(location.hash.slice(1)); } catch { name = 'app/invalid'; }
  const legacyItem = legacyIndex.get(name);
  $('page-title').hidden=false;
  if(legacyItem && !menuAllowed(legacyItem)) {
    for(const id of ['overview','records','legacy-page','global-search-page','workflows-page','configuration-page','database-settings-page','license-settings-page','module-page'])$(id).hidden=true;
    window.mintModule?.clear();
    $('status').textContent='Seu perfil não tem permissão para esta opção.';
    return;
  }
  $('configuration-page').hidden = true;
  $('database-settings-page').hidden = true;
  $('license-settings-page').hidden=true;
  window.mintLicenseSettings?.clear();
  window.mintDatabaseSettings?.clear();
  $('module-page').hidden = true;
  if(name==='license-settings'){
    state.current=null;
    for(const id of ['overview','records','legacy-page','global-search-page','workflows-page'])$(id).hidden=true;
    $('license-settings-page').hidden=false;
    await window.mintLicenseSettings.open(token);return;
  }
  if(name==='database-settings'){
    state.current=null;
    for(const id of ['overview','records','legacy-page','global-search-page','workflows-page'])$(id).hidden=true;
    $('database-settings-page').hidden=false;
    await window.mintDatabaseSettings.open(token);return;
  }
  if(window.mintTracking?.canOpen(name)){
    state.current=null;
    for(const id of ['overview','records','legacy-page','global-search-page'])$(id).hidden=true;
    $('workflows-page').hidden=false;
    try{await window.mintTracking.open(name,token);}catch(error){if(token===state.request)$('status').textContent=error.message;}
    return;
  }
  if(window.mintReports?.canOpen(name,legacyItem)){
    state.current=null;
    window.mintModule?.clear();
    for(const id of ['overview','records','legacy-page','global-search-page','module-page'])$(id).hidden=true;
    $('workflows-page').hidden=false;
    try{await window.mintReports.open(name,legacyItem,token);}catch(error){if(token===state.request)$('status').textContent=error.message;}
    return;
  }
  if(window.mintModule?.canOpen(name,legacyItem)){
    state.current=null;
    for(const id of ['overview','records','legacy-page','global-search-page','workflows-page'])$(id).hidden=true;
    $('module-page').hidden=false;
    try{await window.mintModule.open(name,legacyItem,token);}catch(error){if(token===state.request)$('status').textContent=error.message;}
    return;
  }
    $('workflows-page').hidden = true;
    if (window.mintConfiguration?.canOpen(name,legacyItem)) {
      state.current=null;
      for(const id of ['overview','records','legacy-page','global-search-page']) $(id).hidden=true;
      $('configuration-page').hidden=false;
      await window.mintConfiguration.open(name,legacyItem,token);return;
    }
  if (window.mintWorkflows?.canOpen(name,legacyItem)) {
    state.current=null;
    for(const id of ['overview','records','legacy-page','global-search-page']) $(id).hidden=true;
    $('workflows-page').hidden=false;
    try { await window.mintWorkflows.open(name,legacyItem,token); } catch(error) { $('status').textContent=error.message; }
    return;
  }
  if (legacyItem?.id === 'testToolStripMenuItem1') { await logout(); return; }
  const searchPage = legacyItem?.id === 'searchToolStripMenuItem';
  const entity = state.catalog.find(e => e.name === name || e.name === legacyEntities[legacyItem?.id]);
  const legacyPage = name.startsWith('app/') && !entity && !searchPage;
  $('page-title').hidden=!entity&&!legacyPage&&!searchPage;
  state.current = entity || null;
  $('search').value = ''; $('status').textContent = '';
  $('overview').hidden = !!entity || legacyPage || searchPage; $('records').hidden = !entity;
  $('legacy-page').hidden = !legacyPage; $('global-search-page').hidden = !searchPage;
  $('page-title').textContent = entity ? entityLabel(entity) : 'Visão geral';
  document.title = `SLI | ${entity ? entityLabel(entity) : 'Visão geral'}`;
  for (const link of $('navigation').querySelectorAll('a')) link.classList.toggle('active', link.hash === '#' + (entity?.name || (name === 'app/structure' ? name : 'overview')));
  if (legacyPage) { renderLegacy(name); document.title = 'SLI | ' + $('page-title').textContent; return; }
  try {
    if (searchPage) {
      $('page-title').textContent = 'Pesquisa'; document.title = 'SLI | Pesquisa';
      $('global-results').replaceChildren(node('p', 'Carregando cadastros…'));
      await Promise.all(state.catalog.map(loadData));
      if (token === state.request) { renderGlobalSearch(); $('global-search').focus(); }
      return;
    }
    if (!entity) {window.mintPlant?.show?.();return;}
    $('record-count').textContent = 'Carregando cadastros…';
    $('table-head').replaceChildren(); $('table-body').replaceChildren(); $('empty-state').hidden = true;
    await loadData(entity);
    const references = [...new Set(entity.fields.map(f => f.reference).filter(Boolean))];
    await Promise.all(references.map(ref => loadData(state.catalog.find(e => e.name === ref))));
    if (token === state.request) {
      renderTable();
      if (legacyCreate.has(legacyItem?.id)) openEditor();
      if (legacyItem?.id?.startsWith('supprimer')) $('status').textContent = 'Escolha o cadastro e use Desativar. A operação é reversível, sem apagar dados ou desativar descendentes automaticamente.';
    }
  } catch (error) { if(token===state.request)$('status').textContent = error.message; }
}
function renderTable() {
  const entity = state.current; if (!entity) return;
  sourceNotice();
  const term = $('search').value.trim().toLocaleLowerCase('pt-BR');
  if(state.recordsView?.entity!==entity.name)state.recordsView={entity:entity.name,page:0,size:50,sort:entity.idField,descending:false,term,selected:null};
  const view=state.recordsView;
  if(view.term!==term){view.term=term;view.page=0;}
  const all = state.data[entity.name] || [];
  const rows = all.filter(record => !term || entity.fields.some(f => displayValue(f, record[f.name]).toLocaleLowerCase('pt-BR').includes(term)));
  const sortField=entity.fields.find(f=>f.name===view.sort);
  const compare=new Intl.Collator('pt-BR',{numeric:true,sensitivity:'base'});
  rows.sort((a,b)=>{const av=a[view.sort],bv=b[view.sort];let result;if(!sortField||['integer','number'].includes(sortField.type)&&!sortField.reference)result=Number(av??0)-Number(bv??0);else if(sortField.type==='date')result=String(av??'').localeCompare(String(bv??''));else result=compare.compare(displayValue(sortField,av),displayValue(sortField,bv));return result*(view.descending?-1:1);});
  view.page=Math.min(view.page,Math.max(0,Math.ceil(rows.length/view.size)-1));
  $('record-count').textContent = `${rows.length} de ${all.length} registro(s) neste ambiente`;
  const fields = entity.fields.slice(0, 5);
  const head = node('tr');
  function column(name,label){const th=node('th');const sorted=view.sort===name;th.setAttribute('aria-sort',sorted?(view.descending?'descending':'ascending'):'none');const button=node('button',label+(sorted?(view.descending?' ↓':' ↑'):''),'table-sort-button');button.type='button';button.title='Ordenar por '+label;button.addEventListener('click',()=>{view.descending=sorted?!view.descending:false;view.sort=name;view.page=0;renderTable();});th.append(button);head.append(th);}
  column(entity.idField,'ID');
  for (const field of fields) column(field.name,field.label);
  head.append(node('th', state.readOnly?'Modo':'Ações')); $('table-head').replaceChildren(head);
  $('table-body').replaceChildren();
  for (const record of rows.slice(view.page*view.size,(view.page+1)*view.size)) {
    const row = node('tr'); row.append(node('td', '#' + record[entity.idField]));
    row.classList.toggle('record-selected',view.selected===record[entity.idField]);row.setAttribute('aria-selected',String(view.selected===record[entity.idField]));row.tabIndex=0;
    const select=()=>{view.selected=record[entity.idField];for(const other of $('table-body').querySelectorAll('tr')){const selected=other===row;other.classList.toggle('record-selected',selected);other.setAttribute('aria-selected',String(selected));}};
    row.addEventListener('click',event=>{if(!event.target.closest('button'))select();});row.addEventListener('keydown',event=>{if(event.key==='Enter'&&event.target===row){event.preventDefault();select();}});
    for (const field of fields) row.append(node('td', displayValue(field, record[field.name])));
    if(state.readOnly){row.append(node('td','Somente leitura'));$('table-body').append(row);continue;}
    const action = node('td'); const edit = node('button', 'Editar');
    edit.disabled=!entityAllowed('edit');
    edit.type = 'button'; edit.setAttribute('aria-label', 'Editar ' + recordLabel(entity, record));
    edit.addEventListener('click', () => openEditor(record)); action.append(edit); row.append(action); $('table-body').append(row);
    const statusField = entity.fields.find(f=>['MachineStatut','ComponentStatus','LubricantStatus','Statut','Status'].includes(f.name));
    if(statusField) {
      const disabled=['DISABLED','CANCELLED'].includes(record[statusField.name]);
      const toggle=node('button',disabled?'Reativar':'Desativar'); toggle.type='button';
      toggle.addEventListener('click',async()=>{
        toggle.disabled=true;
        try { await api('/workflows/status/'+entity.name+'/'+record[entity.idField],'POST',{active:disabled},{'If-Match':state.versions[entity.name][record[entity.idField]]}); await navigate(); }
        catch(error) { $('status').textContent=error.message; toggle.disabled=false; }
      });
      action.append(toggle);
    }
  }
  $('empty-state').hidden = rows.length > 0;
  if(!state.recordPager){state.recordPager=node('div',undefined,'records-pagination');state.recordPager.setAttribute('aria-label','Paginação dos cadastros');$('records').append(state.recordPager);}
  const pager=state.recordPager;pager.replaceChildren();pager.hidden=!rows.length;
  const info=node('span',rows.length?`${view.page*view.size+1}–${Math.min(rows.length,(view.page+1)*view.size)} de ${rows.length}`:'Nenhum registro');info.setAttribute('role','status');
  const previous=node('button','Anterior','quiet'),next=node('button','Próxima','quiet');previous.type=next.type='button';previous.disabled=view.page===0;next.disabled=(view.page+1)*view.size>=rows.length;
  previous.addEventListener('click',()=>{view.page--;renderTable();});next.addEventListener('click',()=>{view.page++;renderTable();});
  const size=node('select');size.setAttribute('aria-label','Registros por página');for(const n of [25,50,100]){const option=node('option',n+' por página');option.value=String(n);size.append(option);}size.value=String(view.size);size.addEventListener('change',()=>{view.size=Number(size.value);view.page=0;renderTable();});pager.append(info,size,previous,next);
}
function openEditor(record = null, sqlTree = false) {
  state.treeEdit=null;
  if(state.readOnly && !(sqlTree&&state.databaseStatus?.treeWritesEnabled)){$('status').textContent='SQL Server em somente leitura. Utilize as ações da árvore para edição da planta, quando habilitadas.';return;}
  const entity = state.current; if (!entity) return;
  if(!entityAllowed(record?'edit':'create')){$('status').textContent='Seu perfil não permite esta operação.';return;}
  state.editId = record?.[entity.idField] ?? null;
  $('editor-title').textContent = (record ? 'Editar · ' : 'Novo cadastro · ') + entityLabel(entity);
  $('fields').replaceChildren(); $('form-error').textContent = '';
  for (const field of entity.fields) {
    const label = node('label', field.label + (field.required ? ' *' : ''));
    let input;
    if (field.reference) {
      input = node('select'); const blank = node('option', 'Selecione…'); blank.value = ''; input.append(blank);
      if(field.type==='id-list') { input.multiple=true; input.size=5; }
      const referenced = state.catalog.find(e => e.name === field.reference)||state.referenceCatalog?.find(e=>e.name===field.reference);
      const references=state.data[field.reference]||state.referenceData?.[field.reference]||[];
      for (const item of references) {
        const option = node('option', recordLabel(referenced, item)); option.value = item[referenced.idField];
        if(field.type==='id-list') option.selected=String(record?.[field.name]||'').split(';').includes(String(option.value));
        input.append(option);
      }
      if (!references.length && field.required) {
        $('form-error').textContent = `Cadastre ${referenced.label.toLocaleLowerCase('pt-BR')} antes de salvar este registro.`;
      }
    } else if(field.options?.length || field.name==='IntervalUnit') {
      input=node('select'); const blank=node('option','Selecione…');blank.value='';input.append(blank);
      for(const value of field.options || ['Jour(s)','Semaine(s)','Mois','Année(s)']) {
        const option=node('option',displayValue(field,value));option.value=value;input.append(option);
      }
    } else if (field.maxLength > 200) {
      input = node('textarea'); input.maxLength = field.maxLength;
    } else {
      input = node('input');
      input.type = field.type === 'date' ? 'date' : ['integer', 'number'].includes(field.type) ? 'number' : 'text';
      if (input.type === 'number') { input.min = '0'; input.step = field.type === 'integer' ? '1' : 'any'; }
      else input.maxLength = field.maxLength;
    }
    input.id = 'field-' + field.name; input.name = field.name; input.required = field.required;
    if(field.type!=='id-list') input.value = record?.[field.name] ?? '';
    label.htmlFor = input.id; label.append(input); $('fields').append(label);
  }
  $('editor').showModal();
}
function configureLogin(session) {
    state.session=session;window.mintPhone?.configure(session);
    $('session-user').hidden=!session.authenticated;
    $('session-username').textContent=session.username||'Operador local';
    $('session-group').textContent=session.group||'';$('session-group').hidden=!session.group;
    $('session-avatar').textContent=Array.from(session.username||'O')[0].toLocaleUpperCase('pt-BR');
    $('session-user').title=(session.username||'Operador local')+(session.group?' · '+session.group:'');
    window.mintShell?.sync();
    const legacy=session.mode==='sqlserver';
    $('username-field').hidden=!legacy;$('username').required=legacy;
    $('password').minLength=legacy?0:12;
    $('password-label').textContent=legacy?'Senha':'Senha de acesso local';
    $('login-description').textContent=legacy?'Entre com seu usuário e senha do SLI.':'Entre com a senha local definida no iniciador.';
    $('login-help').textContent=legacy?'Somente usuários ACTIVATED. Permissões do grupo verificadas no servidor.':'Ambiente local isolado. Não há senha padrão.';
    if(!loginSubmitting)$('login-submit').disabled=session.loginEnabled===false;
  }
  async function enterWorkspace() {
    configureLogin(await api('/session'));
    if(!state.session.authenticated){showLogin();return;}
  state.databaseStatus=await api('/database/status');
  state.source=state.session.phoneBinding?.source||(state.databaseStatus.connected?'sqlserver':'local');state.readOnly=state.source==='sqlserver';sourceNotice();
  const catalog = await api('/catalog'); state.catalog = catalog.entities;
  const menus = await fetch('/navigation.json', { cache: 'no-cache' });
  if (!menus.ok) throw new Error('Não foi possível carregar os menus originais.');
  legacy = await menus.json(); legacyIndex = new Map();routeRights=new Map();
  function index(items,inherited=[]) { for (const item of items) {
    const right=state.session?.menuRights?.[item.id];const rights=right?[...inherited,right]:inherited;
    if (item.route) {legacyIndex.set(item.route, item);routeRights.set(item.route,rights);}
    index(item.children || [],rights);
  } }
  index([...legacy.menus, ...legacy.contexts]);
  const phoneRoute=window.mintPhone?.mobile()&&state.session.phoneBinding;
  if(phoneRoute)document.body.classList.add('tracking-mobile','tracking-mobile-entry');
  renderNavigation(); renderDesktopMenu(); $('login-screen').hidden = true; $('workspace').hidden = false;
  if(!phoneRoute&&window.mintPlant)await window.mintPlant.load(true);
  if(phoneRoute)history.replaceState(null,'','#tracking');
  await navigate();
  await window.mintRuntime?.start();
}
let loginSubmitting=false;
$('login-form').addEventListener('submit', async event => {
  event.preventDefault();if(loginSubmitting)return;
  const button=$('login-submit'),form=$('login-form');loginSubmitting=true;button.disabled=true;button.textContent='Entrando…';form.setAttribute('aria-busy','true');$('login-error').textContent='';$('password').removeAttribute('aria-invalid');
  try { const login=await api('/session/login', 'POST', {...(state.session?.mode==='sqlserver'?{ username:$('username').value,password:$('password').value }:{ password:$('password').value }),...window.mintPhone?.loginFields()});window.mintPhone?.accept(login.phoneBinding); $('password').value = ''; await enterWorkspace(); }
  catch (error) { $('login-error').textContent = error.message;$('password').setAttribute('aria-invalid','true');try{configureLogin(await api('/session'));}catch{}if(!$('login-screen').hidden)$('password').focus({preventScroll:true}); }
  finally { loginSubmitting=false;button.disabled=state.session?.loginEnabled===false;button.textContent='Entrar no SLI';form.setAttribute('aria-busy','false'); }
});
$('record-form').addEventListener('submit', async event => {
  event.preventDefault(); const entity = state.current; const id = state.editId; const body = {};const source=state.source;
  for (const field of entity.fields) {
    if(field.type==='id-list') { body[field.name]=Array.from($('field-'+field.name).selectedOptions).map(option=>option.value).filter(Boolean).join(';')||null;continue; }
    const value = $('field-' + field.name).value.trim();
    body[field.name] = value === '' ? null : ['integer', 'number'].includes(field.type) ? Number(value) : value;
  }
  $('save-record').disabled = true; $('form-error').textContent = '';
  try {
    if(state.treeEdit){
      await window.mintPlant.saveEditor(body,state.treeEdit);
      if(source===state.source){$('editor').close();state.treeEdit=null;}
      return;
    }
    await api('/' + entity.name + (id === null ? '' : '/' + id), id === null ? 'POST' : 'PUT', body,
      id === null ? {} : { 'If-Match': state.versions[entity.name][String(id)] });
    if(source!==state.source)return;
    $('editor').close(); await loadData(entity); renderTable(); $('status').textContent = 'Cadastro salvo neste ambiente local.';
  } catch (error) { $('form-error').textContent = error.message; }
  finally { $('save-record').disabled = false; }
});
async function logout() {
  try { await api('/session/logout', 'POST', {}); showLogin(); location.hash = '#overview'; }
  catch (error) { $('status').textContent = error.message; }
}
function renderGlobalSearch() {
  const term = $('global-search').value.trim().toLocaleLowerCase('pt-BR');
  $('global-results').replaceChildren();
  if (!term) { $('global-results').append(node('p', 'Digite para pesquisar nos cadastros disponíveis.')); return; }
  let count = 0;
  for (const entity of state.catalog) for (const row of state.data[entity.name] || []) {
    if (entity.fields.some(field => displayValue(field, row[field.name]).toLocaleLowerCase('pt-BR').includes(term))) {
      if (count++ < 100) $('global-results').append(actionCard({label:recordLabel(entity,row),route:entity.name}, entityLabel(entity) + ' · #' + row[entity.idField]));
    }
  }
  $('global-results').prepend(node('p', count ? count + ' resultado(s)' + (count > 100 ? ' · mostrando os primeiros 100' : '') : 'Nenhum registro encontrado.'));
}
$('global-search').addEventListener('input', renderGlobalSearch);
$('data-source').addEventListener('change',async()=>{
    window.mintPlant?.clear();window.mintConfiguration?.clear();
  $('editor').close();state.request++;state.data={};state.versions={};state.source=$('data-source').value;state.readOnly=state.source==='sqlserver';sourceNotice();
  try{const catalog=await api('/catalog');state.catalog=catalog.entities;renderNavigation();if(window.mintPlant)await window.mintPlant.load(true);await navigate();}catch(error){$('status').textContent=error.message;}
});
document.addEventListener('keydown', event => {
  if (event.key === 'Escape') for (const details of $('desktop-menu').querySelectorAll('details')) details.open = false;
  if(event.defaultPrevented)return;
  if (!$('login-screen').hidden || event.ctrlKey || event.altKey || event.metaKey || $('editor').open) return;
  const keys = {F1:'testToolStripMenuItem1',F2:'configToolStripMenuItem',F4:'rapportToolStripMenuItem',F5:'statistiqueToolStripMenuItem',F6:'planificationToolStripMenuItem1',F7:'calendarToolStripMenuItem',F8:'moduleToolStripMenuItem',F9:'searchToolStripMenuItem',F10:'helpToolStripMenuItem'};
  const item = legacy.menus.find(menu => menu.id === keys[event.key]);
  if (item) { event.preventDefault(); if (event.key === 'F1') logout(); else location.hash = item.route; }
});
$('new-record').addEventListener('click', () => openEditor());
$('close-editor').addEventListener('click', () => $('editor').close());
$('cancel-editor').addEventListener('click', () => $('editor').close());
$('search').addEventListener('input', renderTable);
window.addEventListener('hashchange', navigate);
(async () => {
  try {
      // Aguarda os outros scripts deferidos (incluindo a árvore da planta).
      if(document.readyState==='loading')await new Promise(resolve=>document.addEventListener('DOMContentLoaded',resolve,{once:true}));
    const session = await api('/session');configureLogin(session);
    if (session.authenticated) await enterWorkspace();
    else {if (!session.loginEnabled) $('login-error').textContent = 'Login desabilitado: execute iniciar-web.ps1 e configure uma senha de pelo menos 12 caracteres.';if(document.activeElement===document.body)$(session.mode==='sqlserver'?'username':'password').focus({preventScroll:true});}
  } catch (error) { $('login-error').textContent = error.message; }
})();
