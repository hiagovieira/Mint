'use strict';
(() => {
  const imports={importationMachinesToolStripMenuItem:'MACHINERY',composantsToolStripMenuItem3:'COMPONENTS',importationNipplesToolStripMenuItem:'TRANSPONDERS',importationLubrifiantsToolStripMenuItem:'LUBRICANTS'};
  const templates={'créationFichierTypeToolStripMenuItem1':'MACHINERY','créationFichierTypeToolStripMenuItem2':'COMPONENTS','créationFichierTypeToolStripMenuItem3':'TRANSPONDERS','créationFichierTypeToolStripMenuItem4':'LUBRICANTS'};
  const exports={machinesToolStripMenuItem3:'MACHINERY',composantsToolStripMenuItem4:'COMPONENTS',nipplesToolStripMenuItem:'TRANSPONDERS',lubrifiantsToolStripMenuItem3:'LUBRICANTS'};
  let pageToken=0;
  function destination(route,item) {
    if(route.startsWith('workflow/')) return route.split('/').slice(1);
    const id=item?.id;
    if(imports[id])return ['import',imports[id]];
    if(templates[id])return ['template',templates[id]];
    if(exports[id])return ['export',exports[id]];
    if(id==='backupBaseDeDonnéesToolStripMenuItem')return ['backup'];
    if(id==='planificationToolStripMenuItem1')return ['planning'];
    if(id==='calendarToolStripMenuItem')return ['calendar'];
    if(id==='statistiqueToolStripMenuItem')return ['statistics'];
    if(id==='ReportIndex-LRapportData')return ['route'];
    return null;
  }
  function section(title,description) {
    const page=$('workflows-page');page.replaceChildren();$('page-title').textContent=title;document.title='SLI | '+title;
    page.append(node('h2',title,'workflow-print-title'),node('p',description,'print-note'));
    return page;
  }
  function errorNode() { const error=node('p',undefined,'workflow-message workflow-error');error.setAttribute('role','alert');return error; }
  function control(form,labelText,input) { const label=node('label',labelText);label.append(input);form.append(label);return input; }
  function input(type,value='') { const el=node('input');el.type=type;el.value=value;return el; }
  function choose(options) { const select=node('select');for(const [value,text] of options){const option=node('option',text);option.value=value;select.append(option);}return select; }
  function table(headings,rows) {
    const wrap=node('div',undefined,'panel table-wrap');const table=node('table');const head=node('thead');const tr=node('tr');
    for(const text of headings)tr.append(node('th',text));head.append(tr);const body=node('tbody');
    for(const values of rows){const row=node('tr');for(const value of values){const cell=node('td');if(value?.tagName)cell.append(value);else cell.textContent=String(value??'—');row.append(cell);}body.append(row);}
    table.append(head,body);wrap.append(table);return wrap;
  }
  async function download(path,name) {
    const response=await fetch('/api'+path,{credentials:'same-origin',headers:{'X-Mint-Source':state.source}});
    if(!response.ok) {const result=await response.json().catch(()=>({}));throw new Error(result.error||'Download indisponível. Entre novamente se a sessão expirou.');}
    const url=URL.createObjectURL(await response.blob());const link=node('a');link.href=url;link.download=name;document.body.append(link);link.click();link.remove();
    setTimeout(()=>URL.revokeObjectURL(url),30000);
  }
  async function files(kind,name) {
    const entity=state.catalog.find(e=>e.name===name);
    if(kind!=='backup'&&!entity)throw new Error('Entidade de arquivo desconhecida.');
    const title=kind==='backup'?'Backup dos dados web':({import:'Importar CSV',export:'Exportar CSV',template:'Modelo de importação'}[kind]+' · '+entityLabel(entity));
    const page=section(title,kind==='backup'?'Snapshot consistente do armazenamento web, sem senhas, cookies ou chaves. Não é backup do SQL Server. Restauração ainda não disponível.'
      :'Formato desta migração: CSV UTF-8, separado por ponto e vírgula, cabeçalho com nomes técnicos do catálogo. Planilhas Excel legadas ainda não são importadas diretamente.');
    const panel=node('div',undefined,'panel workflow-form');const error=errorNode();
    if(kind==='import') {
      panel.append(node('p','A importação cria novos registros ou ignora duplicatas idênticas. Não sobrescreve dados existentes. Qualquer erro cancela o lote inteiro. Referências precisam estar cadastradas. IDs de exportações só são aceitos se já existirem com o mesmo conteúdo.'));
      const file=input('file');file.accept='.csv,text/csv';file.className='workflow-file-input';file.setAttribute('aria-label','Arquivo CSV a importar');panel.append(file);
      const tools=node('div',undefined,'workflow-tools');const model=node('button','Baixar modelo','quiet');const send=node('button','Importar arquivo');
      model.addEventListener('click',()=>download('/files/'+name+'/csv?template=true',name+'-modelo.csv').catch(e=>error.textContent=e.message));
      send.addEventListener('click',async()=>{
        send.disabled=true;error.textContent='';
        try {const selected=file.files?.[0];if(!selected)throw new Error('Selecione um arquivo CSV.');if(selected.size>1000000)throw new Error('Limite de arquivo: 1 MB.');
          const result=await api('/files/'+name+'/csv','POST',{csv:await selected.text()});error.textContent=`Importação concluída: ${result.created} criado(s), ${result.skipped} ignorado(s).`;}
        catch(e){error.textContent=e.message;}finally{send.disabled=false;}
      });tools.append(model,send);panel.append(tools);
    } else {
      const button=node('button',kind==='backup'?'Baixar backup JSON':kind==='template'?'Baixar modelo CSV':'Baixar dados CSV');
      button.addEventListener('click',async()=>{button.disabled=true;try{await download(kind==='backup'?'/files/backup':'/files/'+name+'/csv'+(kind==='template'?'?template=true':''),kind==='backup'?'mint-web-backup.json':name+'.csv');error.textContent='Download preparado.';}catch(e){error.textContent=e.message;}finally{button.disabled=false;}});panel.append(button);
    }
    panel.append(error);page.append(panel);
  }
  async function planning() {
    const token=pageToken;
    const page=section('Planejamento de rotas','Gera ocorrências persistidas com grupos compatíveis. Nada é enviado ao equipamento. Séries são finitas: até 366 ocorrências; dias/semana têm horizonte de 20 anos.');
    const groupEntity=state.catalog.find(e=>e.name==='GROUP_TRANSPONDERS');await loadData(groupEntity);if(token!==state.request)return;
    const form=node('form',undefined,'panel workflow-form');const grid=node('div',undefined,'form-grid');
    const name=control(grid,'Nome do planejamento',input('text'));name.required=true;name.maxLength=200;
    const start=control(grid,'Data inicial',input('date',new Date().toLocaleDateString('sv-SE',{timeZone:'America/Sao_Paulo'})));start.required=true;
    const frequency=control(grid,'Periodicidade',choose([['daily','Diária (dias selecionados)'],['weekly','Semanal'],['monthly','Mensal (passo calendário)'],['yearly','Anual'],['days','A cada N dias']]));
    const every=control(grid,'Repetir a cada N unidades',input('number','1'));every.min='1';every.max='365';every.required=true;
    const count=control(grid,'Máximo de ocorrências',input('number','12'));count.min='1';count.max='366';count.required=true;
    const until=control(grid,'Término inclusive (opcional)',input('date'));
    const groups=choose(state.data.GROUP_TRANSPONDERS.filter(g=>g.Status!=='DISABLED').map(g=>[String(g.NumGroupTransponder),g.Nom]));groups.multiple=true;groups.size=6;groups.required=true;control(grid,'Grupos da rota (mesmo lubrificante e estado)',groups);
    const comment=control(grid,'Comentário',node('textarea'));comment.maxLength=state.readOnly?255:2000;
    const days=node('div',undefined,'weekday-select');const boxes=[];
    ['Seg','Ter','Qua','Qui','Sex','Sáb','Dom'].forEach((label,i)=>{const checkbox=input('checkbox');checkbox.checked=i<5;checkbox.value=String(i+1);const wrapper=node('label',label);wrapper.prepend(checkbox);days.append(wrapper);boxes.push(checkbox);});
    const info=node('small','Diária/semanal: selecione os dias. Mensal/anual: datas avançam sequencialmente, como no modo “Outro” do legado (31/01 → 28/02 → 28/03). Não é o modo mensal por “primeira/última semana”. Término pode reduzir o total.');
    const configured=input('checkbox');configured.checked=state.readOnly;const cfgLabel=node('label','Usar os padrões do F2 (dias e semana mensal)');cfgLabel.prepend(configured);const weeklyDays=choose([['1','Uma vez por semana'],['2','Duas vezes por semana']]);grid.append(cfgLabel);control(grid,'Frequência semanal do F2',weeklyDays);
    configured.addEventListener('change',()=>{days.hidden=configured.checked;});days.hidden=configured.checked;
    if(state.readOnly)info.textContent='Com os padrões do F2: diária/semanal usam os dias configurados; mensal usa a primeira/segunda/terceira/quarta/última ocorrência do dia escolhido. Intervalo 1. Para passos de calendário sem os padrões, use Mensal, Anual ou A cada N dias.';
    const tools=node('div',undefined,'workflow-tools');const preview=node('button','Pré-visualizar','quiet');preview.type='button';const save=node('button','Gerar planejamento');save.type='submit';
    const reset=node('button','Nova série','quiet');reset.type='button';reset.addEventListener('click',planning);tools.append(preview,save,reset);
    const output=node('div',undefined,'preview-dates');output.id='workflow-preview';const error=errorNode();const key=crypto.randomUUID();let generated=false;
    const body=()=>({useConfiguration:!!state.readOnly&&configured.checked,weeklyDays:Number(weeklyDays.value),name:name.value,start:start.value,frequency:frequency.value,every:Number(every.value),count:Number(count.value),groups:Array.from(groups.selectedOptions).map(o=>Number(o.value)),weekdays:boxes.filter(b=>b.checked).map(b=>Number(b.value)),until:until.value||null,comment:comment.value||null});
    async function send(isPreview) {
      error.textContent='';preview.disabled=save.disabled=true;
      try{if(!isPreview&&!window.confirm('Gerar e gravar as ocorrencias no banco selecionado?'))return;const result=await api('/workflows/recurrence'+(isPreview?'?preview=true':''),'POST',body(),{'Idempotency-Key':key});output.textContent=(isPreview?'Prévia: ':result.replayed?'Operação já aplicada; nenhuma duplicata. ':'Criadas: ')+(result.dates||[]).join(', ');
        if(!isPreview){generated=true;save.disabled=true;save.textContent='Planejamento gerado';const agenda=actionCard({label:'Abrir agenda',route:'workflow/calendar'},'Consultar as datas persistidas');output.append(agenda);}}
      catch(e){error.textContent=e.message;}finally{preview.disabled=false;if(!generated)save.disabled=false;}
    }
    preview.addEventListener('click',()=>{if(form.reportValidity())send(true);});form.addEventListener('submit',e=>{e.preventDefault();send(false);});
    form.append(grid,days,info,tools,output,error);page.append(form);
    if(!groups.options.length)error.textContent='Cadastre grupos de pontos antes de gerar uma rota.';
  }
  async function calendar() {
    const token=pageToken;
    const page=section('Agenda','Agenda mensal dos planejamentos persistidos. Itens desativados permanecem visíveis, sem apagamento.');
    const controls=node('div',undefined,'calendar-controls');const month=input('month',new Date().toLocaleDateString('sv-SE',{timeZone:'America/Sao_Paulo'}).slice(0,7));control(controls,'Mês',month);
    const go=node('button','Consultar');const add=node('a','Novo planejamento','legacy-card');add.href='#workflow/planning';controls.append(go,add);page.append(controls);
    const content=node('div');const error=errorNode();page.append(content,error);
    let version=0;
    async function refresh(){const request=++version;try{const result=await api('/workflows/calendar?month='+encodeURIComponent(month.value));if(request!==version||token!==state.request)return;content.replaceChildren();
      const grid=node('div',undefined,'calendar-grid');for(const day of ['Seg','Ter','Qua','Qui','Sex','Sáb','Dom'])grid.append(node('div',day,'calendar-heading'));
      const [year,m]=month.value.split('-').map(Number);const first=new Date(0);first.setFullYear(year,m-1,1);const last=new Date(0);last.setFullYear(year,m,0);const leading=(first.getDay()+6)%7;const days=last.getDate();
      for(let i=0;i<leading;i++)grid.append(node('div',undefined,'calendar-day empty-day'));
      const list=node('div',undefined,'calendar-events-list');
      for(let d=1;d<=days;d++){const cell=node('div',undefined,'calendar-day');cell.append(node('strong',d));const date=month.value+'-'+String(d).padStart(2,'0');
        for(const record of result.items.filter(r=>r.PlannedDate===date)){const link=node('a',record.SchedulesName,'calendar-event'+(record.Status==='DISABLED'?' disabled':''));link.href='#workflow/route/'+record.PlanningID;cell.append(link);const mobile=node('a',date+' · '+record.SchedulesName,'legacy-card');mobile.href=link.href;list.append(mobile);}grid.append(cell);}
      content.append(grid,list);if(!result.items.length)content.append(node('p','Nenhum planejamento neste mês.'));}
      catch(e){error.textContent=e.message;}}
    go.addEventListener('click',refresh);month.addEventListener('change',refresh);await refresh();
  }
  async function statistics() {
    const token=pageToken;
    const page=section('Estatísticas',state.readOnly?'Indicadores dos cadastros do SQL Server. Histórico operacional ainda não integrado.':'Indicadores reais do armazenamento local. Histórico operacional ainda não integrado.');
    const result=await api('/workflows/statistics');if(token!==state.request)return;
    page.append(table(['Cadastro','Total','Ativos'],result.entities.map(e=>[originalLabels[e.entity]||e.label,e.total,e.active])));
    page.append(node('p','Pontos sem grupo: '+result.pointsWithoutGroup));
    page.append(table(['Mês planejado','Ocorrências'],result.plannedByMonth.map(m=>[m.month,m.count])));
  }
  async function routeReport(id) {
    const token=pageToken;
    const page=section('Relatório de rota planejada','Este relatório usa referências do planejamento. Não indica consumo real ou execução; dados de campo ainda não integrados.');
    const schedules=state.catalog.find(e=>e.name==='SCHEDULES');await loadData(schedules);if(token!==state.request)return;
    const controls=node('div',undefined,'calendar-controls');const select=choose([['','Selecione um planejamento'],...state.data.SCHEDULES.map(s=>[String(s.PlanningID),s.PlannedDate+' · '+s.SchedulesName])]);
    select.value=id||'';control(controls,'Planejamento',select);const show=node('button','Abrir relatório');controls.append(show);page.append(controls);
    const content=node('div');content.id='workflow-report';const error=errorNode();page.append(content,error);let version=0;
    async function refresh(){if(!select.value)return;const request=++version;try{const result=await api('/workflows/route/'+Number(select.value));if(request!==version||token!==state.request)return;
      content.replaceChildren(node('h2',result.schedule.SchedulesName),node('p','Data planejada: '+result.schedule.PlannedDate+' · '+(result.schedule.Status||'Ativado')),
        table(['Linha / seção','Máquina / equipamento','Ponto','RFID','Lubrificante','Quantidade ref.','Unidade','Pressão ref.'],result.points.map(p=>[p.machine,p.component,p.name,p.rfid,p.lubricant,p.quantity,p.unit,p.pressure])),
        table(['Lubrificante','Unidade','Quantidade planejada','Pontos'],result.totals.map(t=>[t.lubricant,t.unit,t.quantity,t.points])));
      if(!result.points.length)content.append(node('p','Nenhum ponto ativo associado aos grupos desta rota.'));const print=node('button','Imprimir relatório');print.addEventListener('click',()=>window.print());content.append(print);}
      catch(e){error.textContent=e.message;}}
    show.addEventListener('click',refresh);if(id)await refresh();
  }
  window.mintWorkflows={canOpen:(route,item)=>!!destination(route,item),download,
    async open(route,item,token){pageToken=token;const [kind,name]=destination(route,item);$('status').textContent='';
      if(state.readOnly && (['import','backup'].includes(kind)||kind==='planning'&&!state.databaseStatus?.treeWritesEnabled)) {section('SQL Server · somente leitura','Esta operação de gravação/backup ainda não está integrada ao banco. Use a fonte Dados locais para os fluxos isolados. Nenhuma gravação no SQL foi executada.');return;}
      if(['import','export','template','backup'].includes(kind))return files(kind,name);
      if(kind==='planning')return planning();if(kind==='calendar')return calendar();if(kind==='statistics')return statistics();if(kind==='route')return routeReport(name);
      throw new Error('Função não encontrada.');}};
  $('export-records').addEventListener('click',()=>{if(state.current)download('/files/'+state.current.name+'/csv',state.current.name+'.csv').catch(e=>$('status').textContent=e.message);});
  $('import-records').addEventListener('click',()=>{if(state.current)location.hash='workflow/import/'+state.current.name;});
})();
