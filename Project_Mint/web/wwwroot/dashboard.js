'use strict';
/* Read-only dashboard. Every request uses the existing per-entity authorization.
   An activity is a persisted SCHEDULES occurrence, not a transferred route or a
   measured lubrication. PerformedDate is the only execution evidence used here. */
(() => {
  const DAY=86400000, ENTITIES=['MACHINERY','COMPONENTS','TRANSPONDERS','SCHEDULES'];
  let generation=0,controller=null,detailsDialog=null;
  const dateOnly=value=>{
    const text=String(value||'').slice(0,10);
    if(!/^\d{4}-\d{2}-\d{2}$/.test(text))return null;
    const date=new Date(text+'T12:00:00Z');
    return Number.isNaN(+date)||date.toISOString().slice(0,10)!==text?null:text;
  };
  const today=()=>new Intl.DateTimeFormat('sv-SE',{timeZone:'America/Sao_Paulo'}).format(new Date());
  const shift=(date,days)=>new Date(Date.parse(date+'T12:00:00Z')+days*DAY).toISOString().slice(0,10);
  const formatDate=value=>{const date=dateOnly(value);return date?date.split('-').reverse().join('/'):'Não informada';};
  const active=row=>!['DISABLED','CANCELLED'].includes(String(row.MachineStatut??row.ComponentStatus??row.Status??'').toUpperCase());
  const ids=value=>new Set(String(value||'').split(';').map(v=>v.trim()).filter(v=>/^\d+$/.test(v)&&Number(v)>0));
  const unavailable=reason=>({available:false,value:null,reason});
  const available=value=>({available:true,value,reason:null});
  function period(mode,now=today()){
    if(mode==='day')return {start:now,end:now};
    if(mode==='week'){
      const dow=new Date(now+'T12:00:00Z').getUTCDay();const start=shift(now,-((dow+6)%7));
      return {start,end:shift(start,6)};
    }
    const start=now.slice(0,7)+'-01';
    const next=new Date(start+'T12:00:00Z');next.setUTCMonth(next.getUTCMonth()+1);
    return {start,end:shift(next.toISOString().slice(0,10),-1)};
  }
  function aggregate(tables,filter,now=today()){
    const error=name=>tables[name]?.error||(!Array.isArray(tables[name]?.items)?'Cadastro não disponível.':null);
    const rows=name=>tables[name]?.items||[];
    const scope=Boolean(filter.area||filter.equipment);
    const scopeError=scope&&(['COMPONENTS','TRANSPONDERS'].map(error).find(Boolean)||null);
    const validRange=dateOnly(filter.start)&&dateOnly(filter.end)&&filter.start<=filter.end&&
      (Date.parse(filter.end)-Date.parse(filter.start))/DAY<366;
    const filteredComponents=rows('COMPONENTS').filter(r=>(!filter.area||String(r.MachineryID)===String(filter.area))&&(!filter.equipment||String(r.ComponentID)===String(filter.equipment)));
    const componentIds=new Set(filteredComponents.map(r=>String(r.ComponentID)));
    const filteredPoints=rows('TRANSPONDERS').filter(r=>!scope||componentIds.has(String(r.ComponentID)));
    const groupIds=new Set(filteredPoints.map(r=>String(r.RoadsID)).filter(v=>/^\d+$/.test(v)&&Number(v)>0));
    const equipmentError=error('COMPONENTS');
    const pointError=error('TRANSPONDERS')||(scope&&error('COMPONENTS'));
    const scheduleError=error('SCHEDULES')||scopeError||(!validRange?'Escolha um período válido de até 366 dias.':null);
    const schedules=rows('SCHEDULES').filter(active).filter(row=>!scope||[...ids(row.GroupTransponderID)].some(id=>groupIds.has(id)));
    const inRange=value=>value&&value>=filter.start&&value<=filter.end;
    const pending=schedules.filter(r=>inRange(dateOnly(r.PlannedDate))&&!r.PerformedDate);
    const overdue=pending.filter(r=>dateOnly(r.PlannedDate)<now);
    const invalidDates=schedules.filter(r=>!dateOnly(r.PlannedDate)||r.PerformedDate&&!dateOnly(r.PerformedDate)).length;
    let bucket='day';const count=validRange?Math.round((Date.parse(filter.end)-Date.parse(filter.start))/DAY)+1:0;
    if(count>120)bucket='month';else if(count>31)bucket='week';
    const key=date=>bucket==='month'?date.slice(0,7)+'-01':bucket==='week'?shift(date,-((new Date(date+'T12:00:00Z').getUTCDay()+6)%7)):date;
    const bins=new Map();
    if(validRange){for(let day=filter.start;day<=filter.end;day=shift(day,1)){
      const id=key(day);if(!bins.has(id))bins.set(id,{date:id,planned:0,executed:0});
    }}
    if(!scheduleError)for(const row of schedules){
      const planned=dateOnly(row.PlannedDate),executed=dateOnly(row.PerformedDate);
      if(inRange(planned))bins.get(key(planned)).planned++;
      if(inRange(executed))bins.get(key(executed)).executed++;
    }
    const priorities=scheduleError?[]:schedules.map(row=>{
      const planned=dateOnly(row.PlannedDate),executed=dateOnly(row.PerformedDate);
      if(!planned||!inRange(planned)&&!inRange(executed))return null;
      if(row.PerformedDate&&!executed)return null; // Invalid evidence is not a missing execution.
      const status=executed?'completed':planned<now?'overdue':planned===now?'pending':'scheduled';
      return {id:row.PlanningID,name:String(row.SchedulesName||'Planejamento #'+row.PlanningID),date:executed||planned,status,row};
    }).filter(Boolean).sort((a,b)=>({overdue:0,pending:1,scheduled:2,completed:3}[a.status]-{overdue:0,pending:1,scheduled:2,completed:3}[b.status])||a.date.localeCompare(b.date)||Number(a.id)-Number(b.id));
    return {
      metrics:{equipment:equipmentError?unavailable(equipmentError):available(filteredComponents.length),
        points:pointError?unavailable(pointError):available(filteredPoints.length),
        pending:scheduleError?unavailable(scheduleError):available(pending.length),
        overdue:scheduleError?unavailable(scheduleError):available(overdue.length)},
      chart:{available:!scheduleError,reason:scheduleError||null,bucket,items:[...bins.values()]},priorities,
      invalidDates,scheduleError,scope,unlinkedSchedules:schedules.filter(r=>ids(r.GroupTransponderID).size===0).length,
      notice:'Atividade = ocorrência ativa de planejamento. Executada = data de execução registrada; não comprova medição física. Pendências e atrasos consideram o período selecionado. Equipamentos = componentes do legado; pontos incluem registros de blocos.'
    };
  }
  // Native DOM construction: no HTML injection, external libraries or hardware calls.
  function element(tag,text,className){const el=document.createElement(tag);if(text!==undefined)el.textContent=text;if(className)el.className=className;return el;}
  function svgElement(tag,attributes={}){const el=document.createElementNS('http://www.w3.org/2000/svg',tag);for(const [key,value]of Object.entries(attributes))el.setAttribute(key,String(value));return el;}
  function icon(kind){
    const paths={equipment:'M4 7h16v10H4z M1 9h3m-3 3h3m-3 3h3m16-6h3m-3 3h3m-3 3h3M7 4v3m5-3v3m5-3v3M7 17v3m5-3v3m5-3v3M8 10h8v4H8z',
      points:'M12 2C9 7 4 12 4 16a8 8 0 0 0 16 0c0-4-5-9-8-14z',
      pending:'M4 5h16v16H4z M8 2v6m8-6v6M4 10h16m-12 5 3 3 5-5',
      overdue:'M12 2 1 21h22L12 2zm0 6v6m0 3v1',
      chart:'M4 5h16v16H4zM8 2v6m8-6v6M7 12h2m2 0h2m2 0h2M7 16h2m2 0h2m2 0h2'};
    const svg=svgElement('svg',{viewBox:'0 0 24 24',fill:'none',stroke:'currentColor','stroke-width':1.6,'stroke-linecap':'round','stroke-linejoin':'round','aria-hidden':'true',focusable:'false'});
    svg.append(svgElement('path',{d:paths[kind]||paths.chart}));return svg;
  }
  function industrialIllustration(){
    const svg=svgElement('svg',{viewBox:'0 0 440 120',class:'dash-industrial-art','aria-hidden':'true',focusable:'false'});
    const base=svgElement('g',{fill:'none',stroke:'#467c9b','stroke-width':1.8,opacity:0.56});
    base.append(svgElement('path',{d:'M0 110H440M26 109V57h92v52M26 57l23-17 23 17 22-17 24 17M42 72h14v16H42zm31 0h14v16H73zm29 0h10v16h-10zM145 108V41h78v67M145 41c0-20 78-20 78 0m-78 0c0 17 78 17 78 0M155 37V22h8v12m36 0V10h8v25M253 109V62h81v47M253 62l26-20 29 20 26-20v20M348 109V25h16v84m15 0V15h16v94M340 83h82m-82 12h82M258 79h70m-70 19h70M12 105H430'}));
    base.append(svgElement('path',{d:'M137 74h95m-95 15h95M133 70v39m103-39v39M244 71h94m-94 15h94',stroke:'#00b8ad'}));svg.append(base);return svg;
  }
  async function loadEntity(name,signal,source){
    if(typeof state!=='undefined'&&state.session?.mode==='sqlserver'&&state.session.entityAccess?.[name]?.read!==true)
      return {error:'Seu perfil não permite consultar este cadastro.'};
    const items=[];let total=null;
    try{
      do{
        const response=await fetch('/api/'+name+'?skip='+items.length+'&take=1000',{signal,credentials:'same-origin',headers:{'X-Mint-Source':source}});
        if(!response.ok){
          if(response.status===401)return {error:'Sessão expirada. Entre novamente para consultar.'};
          if(response.status===403)return {error:'Seu perfil não permite consultar este cadastro.'};
          return {error:'Consulta indisponível (HTTP '+response.status+'). Tente atualizar.',sqlUnavailable:source==='sqlserver'&&response.status===503};
        }
        const page=await response.json();
        if(!Array.isArray(page.items)||!Number.isSafeInteger(page.total)||page.total<0)return {error:'Resposta do cadastro não reconhecida.'};
        if(total!==null&&page.total!==total)return {error:'Cadastro alterado durante a leitura. Atualize a visão.'};
        total=page.total;
        if(total>50000)return {error:'Volume acima de 50.000 registros. Consulte a listagem paginada.'};
        if(!page.items.length&&items.length<total)return {error:'Leitura incompleta. Atualize a visão.'};
        items.push(...page.items);
      }while(items.length<total);
      if(items.length!==total)return {error:'Leitura inconsistente. Atualize a visão.'};
      const idField={MACHINERY:'MachineID',COMPONENTS:'ComponentID',TRANSPONDERS:'TransponderID',SCHEDULES:'PlanningID'}[name];
      if(items.some(row=>!row||!Number.isSafeInteger(row[idField])||row[idField]<=0))return {error:'Identificação de cadastro não reconhecida.'};
      if(new Set(items.map(row=>row[idField])).size!==items.length)return {error:'Cadastro alterado durante a paginação. Atualize a visão.'};
      return {items};
    }catch(error){if(error.name==='AbortError')throw error;return {error:'Não foi possível consultar este cadastro. Verifique a conexão.'};}
  }
  function chart(model){
    const wrap=element('div',undefined,'dash-chart');
    if(!model.available){wrap.append(element('p',model.reason,'dash-empty'));return wrap;}
    if(!model.items.some(r=>r.planned||r.executed)){
      wrap.append(element('p','Nenhuma atividade programada ou execução registrada neste período.','dash-empty'));
    }else{
      const width=640,height=232,pad={left:37,right:12,top:17,bottom:42},max=Math.max(1,...model.items.flatMap(r=>[r.planned,r.executed]));
      const top=Math.ceil(max/4)*4,plotWidth=width-pad.left-pad.right,plotHeight=height-pad.top-pad.bottom;
      const svg=svgElement('svg',{viewBox:`0 0 ${width} ${height}`,role:'img','aria-label':'Comparação de atividades programadas e executadas. Tabela com valores disponível abaixo.'});
      for(let i=0;i<=4;i++){
        const y=pad.top+plotHeight-i*plotHeight/4;
        svg.append(svgElement('line',{x1:pad.left,y1:y,x2:width-pad.right,y2:y,class:'dash-chart-grid'}));
        const label=svgElement('text',{x:pad.left-8,y:y+4,'text-anchor':'end',class:'dash-chart-axis'});label.textContent=String(top*i/4);svg.append(label);
      }
      const groupWidth=plotWidth/model.items.length,barWidth=Math.max(2,Math.min(19,groupWidth*0.32));
      model.items.forEach((row,index)=>{
        const x=pad.left+index*groupWidth+groupWidth/2;
        for(const [key,offset]of [['planned',-barWidth-1],['executed',1]]){
          const value=row[key],h=value/top*plotHeight;
          const rect=svgElement('rect',{x:x+offset,y:pad.top+plotHeight-h,width:barWidth,height:h,rx:1,class:'dash-bar-'+key,tabindex:0,role:'img','aria-label':formatDate(row.date)+': '+value+' '+(key==='planned'?'programadas':'executadas')});
          const title=svgElement('title');title.textContent=formatDate(row.date)+': '+value+' '+(key==='planned'?'programadas':'executadas');rect.append(title);svg.append(rect);
        }
        if(index%Math.max(1,Math.ceil(model.items.length/9))===0){const label=svgElement('text',{x,y:height-20,'text-anchor':'middle',class:'dash-chart-axis'});label.textContent=model.bucket==='month'?row.date.slice(5,7)+'/'+row.date.slice(0,4):row.date.slice(8,10)+'/'+row.date.slice(5,7);svg.append(label);}
      });wrap.append(svg);
    }
    const legend=element('div',undefined,'dash-legend');legend.append(element('span','Programadas','dash-legend-planned'),element('span','Executadas','dash-legend-executed'));wrap.append(legend);
    const disclosure=element('details',undefined,'dash-data-table');disclosure.append(element('summary','Consultar valores do gráfico'));
    const table=element('table'),caption=element('caption','Ocorrências de planejamento por '+({day:'dia',week:'semana (início na segunda-feira)',month:'mês'}[model.bucket]));
    const head=element('thead'),hr=element('tr');for(const label of ['Período','Programadas','Executadas']){const th=element('th',label);th.scope='col';hr.append(th);}head.append(hr);
    const body=element('tbody');for(const row of model.items){const tr=element('tr');tr.append(element('td',formatDate(row.date)),element('td',String(row.planned)),element('td',String(row.executed)));body.append(tr);}table.append(caption,head,body);disclosure.append(table);wrap.append(disclosure);return wrap;
  }
  function showDetails(item){
    detailsDialog?.remove();const dialog=element('dialog',undefined,'dash-detail-dialog');detailsDialog=dialog;
    const heading=element('div',undefined,'dash-dialog-heading');heading.append(element('h2',item.name));
    const close=element('button','Fechar','quiet');close.type='button';close.addEventListener('click',()=>dialog.close());heading.append(close);dialog.append(heading);
    const list=element('dl');for(const [name,value]of [['Identificação',String(item.id)],['Data planejada',formatDate(item.row.PlannedDate)],['Data de execução',formatDate(item.row.PerformedDate)],['Grupos vinculados',String(item.row.GroupTransponderID||'Não informado')],['Observação',String(item.row.Comment||'Não informada')]])list.append(element('dt',name),element('dd',value));dialog.append(list);
    const link=element('a','Consultar agendamentos →','dash-record-link');link.href='#SCHEDULES';link.addEventListener('click',()=>dialog.close());dialog.append(link);
    dialog.addEventListener('close',()=>{dialog.remove();if(detailsDialog===dialog)detailsDialog=null;});document.body.append(dialog);dialog.showModal();
  }
  function labeledControl(labelText,control){const label=element('label',undefined,'dash-field');label.append(element('span',labelText),control);return label;}
  function select(options,value){const el=element('select');for(const [id,text]of options){const option=element('option',text);option.value=String(id);el.append(option);}el.value=value;return el;}
  function clear(){generation++;controller?.abort();controller=null;if(detailsDialog){const dialog=detailsDialog;detailsDialog=null;dialog.close();dialog.remove();}}
  async function open(host,context={}){
    clear();const token=generation;controller=new AbortController();const signal=controller.signal;
    if(!host)return;
    const source=typeof state!=='undefined'?state.source||'local':'local';
    const frame=element('div',undefined,'dash-root');host.replaceChildren(frame);
    const hero=element('header',undefined,'dash-hero');hero.title='Imagem industrial ilustrativa; não representa uma instalação específica.';const copy=element('div',undefined,'dash-hero-copy');
    const breadcrumb=element('nav',undefined,'dash-breadcrumb');breadcrumb.setAttribute('aria-label','Localização');const home=element('a','Planta industrial');home.href='#overview';breadcrumb.append(home,element('span','›'),element('span',context.label||context.company||'Visão geral'));copy.append(breadcrumb,element('h2','Visão geral da planta'),element('p','Monitoramento, planejamento e controle da lubrificação'));hero.append(copy,industrialIllustration());frame.append(hero);
    const loading=element('p','Consultando dados operacionais…','dash-loading');loading.setAttribute('role','status');frame.append(loading);
    const results=await Promise.all(ENTITIES.map(async name=>[name,await loadEntity(name,signal,source)])).catch(error=>error.name==='AbortError'?null:Promise.reject(error));
    if(!results||generation!==token||host.isConnected===false||typeof state!=='undefined'&&(state.source||'local')!==source)return;
    loading.remove();const loadedAt=new Date(),tables=Object.fromEntries(results),filter={mode:'month',...period('month'),area:'',equipment:''};
    const completeRead=Object.values(tables).some(table=>Array.isArray(table.items));
    // Set connection status once per cycle: any SQL 503 wins over concurrent
    // successful reads. Authorization failures are not connection failures.
    if(source==='sqlserver'&&typeof state!=='undefined'&&state.source===source){
      if(Object.values(tables).some(table=>table.sqlUnavailable))state.databaseStatus={...state.databaseStatus,connected:false};
      else if(completeRead)state.databaseStatus={...state.databaseStatus,connected:true};
      window.mintShell?.sync?.();
    }
    if(completeRead)window.mintShell?.dataUpdated?.(loadedAt);
    const controls=element('form',undefined,'dash-filters');controls.setAttribute('aria-label','Filtros dos indicadores');controls.addEventListener('submit',e=>e.preventDefault());
    const mode=select([['day','Hoje'],['week','Esta semana'],['month','Este mês'],['custom','Personalizado']],filter.mode);
    const start=element('input'),end=element('input');start.type=end.type='date';start.value=filter.start;end.value=filter.end;
    const startLabel=labeledControl('De',start),endLabel=labeledControl('Até',end);startLabel.hidden=endLabel.hidden=true;
    const plant=select([['plant',context.label||context.company||'Planta atual']],'plant');
    const area=select([['','Todas as áreas'],...(tables.MACHINERY.items||[]).map(r=>[r.MachineID,String(r.MachineName||'#'+r.MachineID)])],'');
    const equipment=select([['','Todos os equipamentos']],'');
    area.disabled=Boolean(tables.MACHINERY.error||tables.COMPONENTS.error||tables.TRANSPONDERS.error);
    equipment.disabled=Boolean(tables.COMPONENTS.error||tables.TRANSPONDERS.error);
    if(area.disabled)area.title='Vínculos completos da estrutura indisponíveis para este perfil.';
    if(equipment.disabled)equipment.title='Vínculos completos da estrutura indisponíveis para este perfil.';
    function populateEquipment(){equipment.replaceChildren();for(const [id,text]of [['','Todos os equipamentos'],...(tables.COMPONENTS.items||[]).filter(r=>!filter.area||String(r.MachineryID)===filter.area).map(r=>[r.ComponentID,String(r.ComponentName||'#'+r.ComponentID)])]){const option=element('option',text);option.value=String(id);equipment.append(option);}equipment.value=filter.equipment;}
    populateEquipment();controls.append(labeledControl('Período',mode),startLabel,endLabel,labeledControl('Planta',plant),labeledControl('Área / linha',area),labeledControl('Equipamento',equipment));
    const refresh=element('button','Atualizar','dash-refresh');refresh.type='button';refresh.addEventListener('click',()=>open(host,context));controls.append(refresh);frame.append(controls);
    const content=element('div',undefined,'dash-content');content.setAttribute('aria-live','polite');frame.append(content);
    function render(){
      const view=aggregate(tables,filter),metrics=element('div',undefined,'dash-metrics');content.replaceChildren(metrics);
      for(const [key,label,caption,route]of [['equipment','Equipamentos','Cadastrados','COMPONENTS'],['points','Pontos de lubrificação','Pontos / blocos cadastrados','TRANSPONDERS'],['pending','Atividades pendentes','Sem execução no período','SCHEDULES'],['overdue','Atividades atrasadas','Data planejada vencida','SCHEDULES']]){
        const metric=view.metrics[key],card=element(metric.available?'a':'div',undefined,'dash-metric dash-metric-'+key);if(metric.available)card.href='#'+route;else card.setAttribute('aria-disabled','true');
        card.append(icon(key));const body=element('div');body.append(element('span',label,'dash-metric-label'),element('strong',metric.available?new Intl.NumberFormat('pt-BR').format(metric.value):'—'),element('small',metric.available?caption:'Indisponível'));card.append(body);if(!metric.available){card.title=metric.reason;card.append(element('p',metric.reason,'dash-metric-reason'));}metrics.append(card);
      }
      const grid=element('div',undefined,'dash-panels'),planning=element('section',undefined,'dash-panel dash-planning'),attention=element('section',undefined,'dash-panel dash-attention');
      const phead=element('header',undefined,'dash-panel-heading'),ptext=element('div');ptext.append(element('h3','Planejamento de lubrificação'),element('p','Ocorrências programadas × execuções registradas'));phead.append(icon('chart'),ptext);planning.append(phead,chart(view.chart));
      const ahead=element('header',undefined,'dash-panel-heading'),atext=element('div');atext.append(element('h3','Atenção operacional'),element('p','Prioridades do período selecionado'));ahead.append(icon('overdue'),atext);attention.append(ahead);
      if(view.scheduleError)attention.append(element('p',view.scheduleError,'dash-empty'));
      else if(!view.priorities.length)attention.append(element('p','Nenhuma ocorrência no período selecionado.','dash-empty'));
      else{
        const list=element('ul',undefined,'dash-priorities'),labels={overdue:'Vencida',pending:'Pendente',scheduled:'Programada',completed:'Executada'};
        for(const item of view.priorities.slice(0,7)){
          const li=element('li'),button=element('button',undefined,'dash-priority dash-priority-'+item.status);button.type='button';button.title='Consultar '+item.name+' · #'+item.id;button.append(icon(item.status==='overdue'?'overdue':item.status==='completed'?'points':'pending'));const text=element('span',undefined,'dash-priority-copy');text.append(element('strong',item.name),element('small',formatDate(item.date)+' · #'+item.id));button.append(text,element('span',labels[item.status],'dash-status'),element('span','›','dash-priority-arrow'));button.addEventListener('click',()=>showDetails(item));li.append(button);list.append(li);
        }attention.append(list);if(view.priorities.length>7){const all=element('a','Consultar todas as '+view.priorities.length+' ocorrências →','dash-record-link');all.href='#SCHEDULES';attention.append(all);}
      }
      grid.append(planning,attention);content.append(grid);
      const semantics=element('details',undefined,'dash-semantics');semantics.append(element('summary','Origem e critérios dos indicadores'));const note=element('p',view.notice);semantics.append(note,element('p','Fonte: '+(source==='sqlserver'?'SQL Server do legado.':'Cadastros locais isolados. Não são dados da operação SQL.')+' Consultado em '+loadedAt.toLocaleString('pt-BR')+'.'));
      semantics.append(element('p','O filtro de área/equipamento inclui cada planejamento uma única vez quando ao menos um grupo da rota possui ponto vinculado ao escopo. Não distribui uma ocorrência em atividades por ponto. Planejamentos sem vínculo identificável não entram em escopos específicos. A base atual representa uma única planta. As consultas de cadastro são independentes, não um snapshot transacional.'));
      if(view.invalidDates)semantics.append(element('p',view.invalidDates+' ocorrência(s) têm datas ausentes ou inválidas; datas inválidas não são contadas no gráfico.'));
      content.append(semantics);
    }
    mode.addEventListener('change',()=>{filter.mode=mode.value;startLabel.hidden=endLabel.hidden=mode.value!=='custom';if(mode.value!=='custom'){Object.assign(filter,period(mode.value));start.value=filter.start;end.value=filter.end;}render();});
    start.addEventListener('change',()=>{filter.start=start.value;render();});end.addEventListener('change',()=>{filter.end=end.value;render();});
    area.addEventListener('change',()=>{filter.area=area.value;filter.equipment='';populateEquipment();render();});equipment.addEventListener('change',()=>{filter.equipment=equipment.value;render();});render();
  }
  const api={open,clear};
  if(typeof window!=='undefined')window.mintDashboard=api;
  if(typeof module!=='undefined'&&module.exports)module.exports={aggregate,period,dateOnly,formatDate,shift,loadEntity,...api};
})();
