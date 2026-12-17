'use strict';
window.mintTracking=(()=>{
  let generation=0,stop=()=>{};
  const rights=['PlanConsult','MachConsult','CompConsult','NippleConsult'];
  const allowed=()=>state.session?.mode!=='sqlserver'||rights.every(r=>state.session.permissions?.includes(r));
  const canCollect=()=>state.session?.mode!=='sqlserver'||state.session.permissions?.includes('ModLoadData');
  function clear(){generation++;stop();stop=()=>{};document.body?.classList?.remove('tracking-active');document.body?.classList?.remove('tracking-mobile');document.body?.classList?.remove('tracking-mobile-entry');}
  function summary(run){const events=run.events||[],equipment=new Map();for(const p of run.points||[]){let e=equipment.get(p.equipmentId);if(!e){e={id:p.equipmentId,name:p.equipment,area:p.area,points:[]};equipment.set(p.equipmentId,e);}const history=events.filter(event=>event.pointId===p.pointId);const latest=history.at(-1);e.points.push({...p,status:latest?.status||'pending',event:latest});}
    return [...equipment.values()].map(e=>({...e,status:e.points.every(p=>p.status==='done')?'done':e.points.some(p=>p.status==='issue')?'issue':e.points.some(p=>p.event)?'partial':'pending'}));
  }
  // MACHINERY is the line/section (and phone-binding scope), not the execution area.
  // The direct COMPONENTS parent of TRANSPONDERS is the operational area.
  function routeAreas(run){
    const areas=new Map(),states=new Map(summary(run).flatMap(e=>e.points).map(p=>[p.pointId,p]));
    for(const planned of run.points||[]){
      const point=states.get(planned.pointId);
      const id=point.equipmentId!=null?'component:'+point.equipmentId:'unassigned:'+point.pointId;
      if(!areas.has(id))areas.set(id,{id,name:point.equipment||'Equipamento não informado',points:[]});
      areas.get(id).points.push(point);
    }
    return [...areas.values()].map(a=>({...a,done:a.points.filter(p=>p.status==='done').length,status:a.points.every(p=>p.status==='done')?'done':a.points.some(p=>p.status==='issue')?'issue':'pending'}));
  }
  function icon(kind){
    const paths={route:'M4 18l5-6 6 3 5-10M4 21a3 3 0 1 0 0-6 3 3 0 0 0 0 6M9 12a2 2 0 1 0 0-4 2 2 0 0 0 0 4M20 7a3 3 0 1 0 0-6 3 3 0 0 0 0 6',layers:'M3 7l9-5 9 5-9 5-9-5M3 12l9 5 9-5M3 17l9 5 9-5',list:'M9 5h12M9 12h12M9 19h12M3 5h1M3 12h1M3 19h1',settings:'M9 3h6l1 3 3 1 2 5-2 5-3 1-1 3H9l-1-3-3-1-2-5 2-5 3-1 1-3M16 12a4 4 0 1 0-8 0 4 4 0 0 0 8 0',play:'M9 7l8 5-8 5V7M22 12a10 10 0 1 0-20 0 10 10 0 0 0 20 0',check:'M7 12l3 3 7-7M22 12a10 10 0 1 0-20 0 10 10 0 0 0 20 0',clock:'M12 6v6l4 2M22 12a10 10 0 1 0-20 0 10 10 0 0 0 20 0',pin:'M12 22s8-7 8-13a8 8 0 0 0-16 0c0 6 8 13 8 13M15 9a3 3 0 1 0-6 0 3 3 0 0 0 6 0',clipboard:'M9 3H5v19h14V3h-4M9 2h6v4H9zM8 11h8M8 16h8',note:'M8 10h1M12 10h1M16 10h1M4 18l-2 4 6-3h10a4 4 0 0 0 4-4V7a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v8a4 4 0 0 0 2 3',info:'M12 11v6M12 7h.01M22 12a10 10 0 1 0-20 0 10 10 0 0 0 20 0',pulse:'M2 12h4l3-9 5 18 3-9h5',calendar:'M3 5h18v17H3zM7 2v6M17 2v6M3 10h18M7 14h2M13 14h2M7 18h2'};
    const wrap=node('span',undefined,'execution-icon');wrap.setAttribute('aria-hidden','true');
    if(typeof document!=='undefined'&&document.createElementNS){const svg=document.createElementNS('http://www.w3.org/2000/svg','svg');for(const [k,v]of Object.entries({viewBox:'0 0 24 24',fill:'none',stroke:'currentColor','stroke-width':'1.7','stroke-linecap':'round','stroke-linejoin':'round'}))svg.setAttribute(k,v);const p=document.createElementNS('http://www.w3.org/2000/svg','path');p.setAttribute('d',paths[kind]||paths.layers);svg.append(p);wrap.append(svg);}return wrap;
  }
  function renderHeader(header){header.replaceChildren();const text=node('div');text.append(node('h2','Execução de Rota'),node('p','Acompanhe em tempo real a execução da rota de lubrificação por áreas e pontos.'));header.append(icon('route'),text);}
  const monotonic=()=>typeof performance!=='undefined'?performance.now():Date.now();
  function formatDuration(seconds){if(typeof seconds!=='number'||!Number.isFinite(seconds)||seconds<0)return '--:--:--';const s=Math.floor(seconds);return [Math.floor(s/3600),Math.floor(s/60)%60,s%60].map(v=>String(v).padStart(2,'0')).join(':');}
  function updateClocks(host){
    const now=host.clockAnchor?host.clockAnchor.server+monotonic()-host.clockAnchor.local:Date.now();
    if(host.routeSignature&&host.livePointFresh!==liveOperator(host.routeStatusRun)){host.routeSignature=null;drawLiveRoute(host,host.routeStatusRun);return;}
    for(const {value,timing} of host.clockBindings||[]){let seconds=timing?.seconds;
      if(timing?.startedAt&&!timing.completedAt&&timing.classification==='real'){const start=Date.parse(timing.startedAt);seconds=Number.isFinite(start)&&now>=start?(now-start)/1000:null;}
      value.textContent=formatDuration(seconds);
    }
    if(host.operatorBadge){host.operatorBadge.textContent=operatorFeedback(host.operatorRun,now);host.operatorBadge.className='execution-map-operator'+(liveOperator(host.operatorRun,now)&&host.operatorRun.moduleStatus.state==='lubricating'?' is-active':'');}
    for(const badge of host.routeStatusBadges||[]){badge.textContent=routeFeedback(host.routeStatusRun,now);badge.className='execution-badge '+(liveOperator(host.routeStatusRun,now)&&host.routeStatusRun.moduleStatus.state==='lubricating'?'active':'neutral');}
    if(host.communicationNote)host.communicationNote.textContent=communicationFeedback(host.routeStatusRun,now);
    if(host.freshness){const last=Date.parse(host.lastValidCollection||'');host.freshness.textContent=!Number.isFinite(last)?'Sem leitura válida do módulo':now-last>15000?'Dados operacionais desatualizados; isso não pausa nem conclui a rota.':'Dados operacionais atualizados';}
  }
  function clock(host,label,timing,cls=''){
    const wrap=node('div',undefined,'execution-duration '+cls),value=node('strong');wrap.append(icon('clock'),node('span',label),value);
    wrap.title=timing?.reason||timing?.source||'Tempo indisponível';wrap.setAttribute('aria-label',label);
    if(timing?.classification==='estimated')wrap.append(node('small','Estimado'));
    host.clockBindings.push({value,timing});return wrap;
  }
  const timeLabel=value=>value&&Number.isFinite(Date.parse(value))?new Date(value).toLocaleString('pt-BR'):'Não disponível';
  function liveOperator(run,now=Date.now()){const sample=Date.parse(run?.moduleStatus?.collectedAt||'');return run?.moduleStatus?.fresh===true&&Number.isFinite(sample)&&now-sample<=15000&&sample-now<=5000;}
  function livePoint(run,now=Date.now()){
    const status=run?.moduleStatus;
    if(!liveOperator(run,now)||status.applicationActive!==true||status.pointMatch!=='matched')return null;
    return (run.points||[]).find(p=>p.pointId===status.activePoint?.pointId)||null;
  }
  function routeFeedback(run,now=Date.now()){
    if(!run)return 'Nenhuma rota selecionada';
    if(run.moduleRoute?.state==='unverified')return 'Aguardando leitura da rota do módulo';
    if(run.moduleRoute?.state==='confirmed'&&run.moduleRoute.total===0)return 'Modo rota vazio no módulo';
    if(run.moduleRoute?.unmatchedCount>0&&!run.points?.length)return 'Rota do módulo não corresponde ao planejamento';
    const points=routeAreas(run).flatMap(a=>a.points);
    if(!points.length)return 'Rota sem pontos';
    if(points.every(p=>p.status==='done'))return 'Rota concluída';
    if(!run.baseline&&!run.events?.length)return 'Aguardando primeira coleta';
    if(run.collectionActive===false)return 'Coleta pausada';
    if(liveOperator(run,now))return run.moduleStatus.state==='lubricating'?'Lubrificação em andamento':'Módulo conectado · sem aplicação';
    const sample=Date.parse(run.lastCollectedAt||'');
    if(run.collectionActive===true&&Number.isFinite(sample)&&now-sample<=15000&&sample-now<=5000)return 'Coleta ativa · lubrificação não confirmada';
    return 'Sem comunicação atual com o módulo';
  }
  function communicationFeedback(run,now=Date.now()){
    if(!run)return 'Selecione uma rota para conferir a conexão.';
    const c=run.collector,seen=Date.parse(c?.lastSeenAt||''),connected=c?.online===true&&Number.isFinite(seen)&&now-seen<=60000;
    const user=c?.operatorName?' · Usuário do telefone/coletor: '+c.operatorName:'';
    const sample=Date.parse(run.lastCollectedAt||''),moduleFresh=Number.isFinite(sample)&&now-sample<=15000&&sample-now<=5000;
    return (connected?'Telefone/coletor conectado':'Sem contato recente do telefone/coletor')+user+' · '+(moduleFresh?'Leitura do módulo recebida recentemente':'Sem leitura atual do módulo; GPS não confirma comunicação com o equipamento.')+(run.collectorDiagnostic?.message?' · Última falha de leitura: '+run.collectorDiagnostic.message:'');
  }
  function operatorFeedback(run,now=Date.now()){
    const status=run?.moduleStatus;
    if(liveOperator(run,now))return (status.userName||status.userId||(status.userIdentified===false?'Nenhum usuário identificado':'Usuário não informado'))+' · '+(status.state==='lubricating'?'Lubrificando agora':'Sem aplicação em andamento')+' · Atualizado: '+timeLabel(status.collectedAt);
    if(status?.supported)return 'Sem feedback atual do módulo'+(status.lastKnownUserName?' · Último identificado: '+status.lastKnownUserName:'')+' · Última atualização: '+timeLabel(status.collectedAt);
    return 'Usuário atual não informado pelo firmware'+(run?.lastRecordLubricator?' · Último registro: '+run.lastRecordLubricator:'');
  }
  function drawLiveRoute(host,run){
    const server=Date.parse(run?.timing?.serverNow||'');if(Number.isFinite(server))host.clockAnchor={server,local:monotonic()};
    host.lastValidCollection=run?.lastCollectedAt;
    host.routeStatusRun=run;
    host.livePointFresh=liveOperator(run);
    updateClocks(host);
    // No DOM replacement for identical polling snapshots: accordion and scroll survive.
    if(host.collectionTime)host.collectionTime.textContent=run?.lastCollectedAt?'Última coleta: '+new Date(run.lastCollectedAt).toLocaleString('pt-BR'):'Aguardando primeira coleta';
    const signature=JSON.stringify(run&&{id:run.id,name:run.name,serial:run.serial,lubricator:run.lubricator,performingLubrication:run.performingLubrication,moduleStatus:run.moduleStatus,moduleRoute:run.moduleRoute,lastRecordLubricator:run.lastRecordLubricator,collectorOperator:run.collector?.operatorName,areaId:run.areaId,areaName:run.areaName,baseline:run.baseline,points:run.points,events:run.events,timing:run.timing&&{...run.timing,serverNow:undefined}});
    if(host.routeSignature===signature)return;
    host.routeSignature=signature;
    const expanded=host.routeRun===run?.id?(host.routeExpanded??new Map()):new Map();host.routeExpanded=expanded;host.routeRun=run?.id;
    const oldTimeline=host.querySelector?.('.execution-timeline'),scrollTop=oldTimeline?.scrollTop||0;
    host.replaceChildren();
    host.clockBindings=[];const timing=run?.timing||{},routeTime=timing.route;
    const areas=run?routeAreas(run):[],points=areas.flatMap(a=>a.points),done=points.filter(p=>p.status==='done').length;
    const actual=livePoint(run),active=actual?points.find(p=>p.pointId===actual.pointId):null;
    const current=active?areas.find(a=>a.points.includes(active)):areas.find(a=>a.status!=='done'),point=active||current?.points.find(p=>p.status!=='done'),percent=points.length?Math.round(done/points.length*100):0;
    const applying=!!active&&run.moduleStatus.state==='lubricating',pointLabel=active?'Ponto atual':'Próximo ponto';
    const pointStatus=active?(applying?'Em lubrificação':'Ponto identificado · aguardando fluxo'):point?.status==='issue'?'Com ocorrência':point?'Aguardando coleta':routeFeedback(run);
    const status=routeFeedback(run);
    host.routeStatusBadges=[];
    const card=(title,cls,kind)=>{const el=node('section',undefined,cls+' execution-card'),heading=node('h3',undefined,'execution-card-title');heading.append(icon(kind),node('span',title));el.append(heading);host.append(el);return el;};
    const badge=(text,kind)=>node('span',text,'execution-badge '+kind);
    const routeBadge=()=>{const value=badge(status,'neutral');host.routeStatusBadges.push(value);return value;};
    const summaryCard=card('Resumo da rota','execution-summary','route');
    const dl=node('dl');
    for(const [label,value,kind] of [['Status da rota',status,'play'],['Total de áreas',areas.length,'layers'],['Áreas concluídas',areas.filter(a=>a.status==='done').length,'check'],['Total de pontos',points.length,'pin'],['Pontos concluídos',done,'check'],['Pontos pendentes',points.length-done,'clock'],['Módulo',run?.serial||'—','layers']]){const dt=node('dt');dt.append(icon(kind),node('span',label));const dd=node('dd');dd.append(label==='Status da rota'?routeBadge():node('strong',value));dl.append(dt,dd);}
    summaryCard.append(dl);
    if(run?.moduleRoute){const scope=run.moduleRoute;summaryCard.append(node('p',scope.state!=='confirmed'?'Aguardando leitura do modo rota do módulo. Os pontos do planejamento não serão exibidos por suposição.':'Modo rota do módulo: '+scope.total+' ponto(s) · Conferido: '+timeLabel(scope.collectedAt)+(scope.unmatchedCount?' · '+scope.unmatchedCount+' ponto(s) não pertencem ao planejamento deste acompanhamento.':''),'execution-timing-note'));}
    const collectorUser=node('dl');collectorUser.append(node('dt','Usuário do telefone/coletor'),node('dd',run?.collector?.operatorName||'Não informado'));summaryCard.append(collectorUser);
    host.communicationNote=node('p',undefined,'execution-timing-note');summaryCard.append(host.communicationNote);
    summaryCard.append(clock(host,'Duração total',routeTime,'is-total'));
    summaryCard.append(clock(host,'Duração média por ponto',{seconds:timing.averagePointSeconds,reason:'Média de '+(timing.completedWithDuration||0)+' pontos concluídos com duração válida.'},'execution-average-clock'));
    const audit=node('details',undefined,'execution-time-audit');audit.open=host.auditExpanded||false;audit.addEventListener('toggle',()=>host.auditExpanded=audit.open);audit.append(node('summary','Horários e origem dos tempos'));
    const timeSummary=node('dl');for(const [label,value]of [['Início da rota',timeLabel(routeTime?.startedAt)],['Conclusão da rota',timeLabel(routeTime?.completedAt)],['Tempo acumulado dos pontos',formatDuration(timing.accumulatedPointSeconds)],['Amostra da média',(timing.completedWithDuration||0)+' pontos com duração válida'],['Restante estimado',timing.remainingSeconds==null?'Não disponível':formatDuration(timing.remainingSeconds)]])timeSummary.append(node('dt',label),node('dd',value));audit.append(timeSummary);
    audit.append(node('p',routeTime?.reason||'Sem eventos de tempo disponíveis.','execution-timing-note'));summaryCard.append(audit);
    host.freshness=node('p',undefined,'execution-timing-note');summaryCard.append(host.freshness);
    const progress=node('div',undefined,'execution-map-progress');progress.append(routeBadge());const identity=node('strong',undefined,'execution-map-identity');const identityText=node('span',undefined,'execution-map-identity-text');identityText.append(node('span',run?'Lubrificação · '+run.name+' · Módulo '+run.serial:'Selecione um acompanhamento'));host.operatorRun=run;host.operatorBadge=null;if(run){host.operatorBadge=node('small',undefined,'execution-map-operator');identityText.append(host.operatorBadge);}identity.append(icon('layers'),identityText);progress.append(identity);
    const meter=node('div',undefined,'execution-map-meter');meter.append(node('span',done+'/'+points.length+' pontos concluídos'),node('strong',percent+'%'));const bar=node('progress');bar.max=Math.max(points.length,1);bar.value=done;bar.setAttribute('aria-label','Progresso geral da rota');meter.append(bar);progress.append(meter);host.append(progress);
    progress.append(clock(host,'Duração total',routeTime,'execution-map-clock'));
    const timeline=card('Áreas da rota','execution-areas','list');timeline.append(node('span',areas.length+' '+(areas.length===1?'área':'áreas'),'execution-area-count'));
    const path=node('ol',undefined,'execution-timeline');path.setAttribute('aria-label','Áreas e pontos da rota');
    for(const [i,area] of areas.entries()){
      const isCurrent=area===current,item=node('li',undefined,'execution-area is-'+area.status+(isCurrent?' is-current':'')),details=node('details',undefined,'execution-area-expansion'),title=node('summary');
      const areaTitle=node('div',undefined,'execution-area-name');areaTitle.append(node('strong',area.name),node('small',area.status==='done'?'Área concluída':isCurrent?'Área em acompanhamento':'Próxima área na sequência'));
      title.append(node('span',String(i+1),'execution-number'),icon('layers'),areaTitle,clock(host,'Duração da área',timing.areas?.[area.id],'execution-area-clock'),badge(isCurrent?'Área atual':area.status==='done'?'Concluída':area.status==='issue'?'Com ocorrência':'Aguardando execução',isCurrent?'active':area.status));
      details.open=expanded.has(area.id)?expanded.get(area.id):isCurrent;
      if(isCurrent&&host.currentArea!==area.id)details.open=true;
      details.addEventListener('toggle',()=>expanded.set(area.id,details.open));details.append(title);
      const areaProgress=node('progress');areaProgress.max=area.points.length||1;areaProgress.value=area.done;areaProgress.setAttribute('aria-label','Progresso da área '+area.name);details.append(areaProgress);
      const list=node('ul',undefined,'execution-points');
      for(const p of area.points){const next=p===point,isActive=p===active,row=node('li',undefined,'tracking-live-point is-'+p.status+(next?' is-current':'')+(isActive?' is-identified':'')+(isActive&&applying?' is-lubricating':''));row.append(node('span',p.status==='done'&&!isActive?'✓':p.status==='issue'?'!':'●','tracking-live-dot'),node('strong',p.name),node('span',isActive?pointStatus:p.status==='done'?'Concluído':p.status==='issue'?'Com ocorrência':next?'Aguardando coleta':'Pendente','tracking-live-point-status'));if(isActive)row.append(badge(applying?'● Lubrificando agora':'Ponto identificado',applying?'active':'current'));else if(next)row.append(badge('▶ Próximo ponto','current'));else if(p.status==='done')row.append(badge('Ponto concluído','done'));list.append(row);}
      details.append(node('small',area.done+'/'+area.points.length+' pontos concluídos','execution-area-progress'),list);item.append(details);path.append(item);
      for(const [j,row] of [...list.children].entries()){const p=area.points[j],pt=timing.points?.[p.pointId];row.append(clock(host,'Duração do ponto',pt,'execution-point-clock'));row.title=(pt?.source||pt?.reason||'Sem duração disponível')+' · Conclusão: '+timeLabel(pt?.completedAt);}
    }
    host.currentArea=current?.id;timeline.append(path);path.scrollTop=scrollTop;
    if(!areas.length)timeline.append(node('p',run?.moduleRoute?.state==='unverified'?'Aguardando leitura da rota carregada no equipamento.':run?.moduleRoute?.state==='confirmed'&&run.moduleRoute.total===0?'Nenhum ponto carregado no modo rota do módulo.':run?.moduleRoute?.unmatchedCount>0?'Nenhum ponto da rota do módulo pertence a este acompanhamento.':run?'Nenhum ponto cadastrado nesta rota.':'Nenhuma rota em andamento.','tracking-note'));
    const detail=card('Detalhes da área e ponto atual','execution-details','settings');
    for(const [label,value,kind] of [['Área atual',current?.name||(!current&&points.length?'Todas as áreas concluídas':'—'),'area'],[pointLabel,point?.name||(!current&&points.length?'Rota concluída':'Aguardando pontos'),'point']]){const strip=node('div',undefined,'execution-current '+kind),text=node('div');text.append(node('small',label),node('strong',value));strip.append(icon(kind==='area'?'layers':'pin'),text);if(kind==='area'&&current){const p=node('progress');p.max=current.points.length||1;p.value=current.done;p.setAttribute('aria-label','Progresso da área atual');strip.append(p);}detail.append(strip);}
    const pointNote=node('p',undefined,'execution-timing-note');pointNote.setAttribute('role','status');
    pointNote.textContent=active?'Ponto confirmado pelo UUID informado pelo módulo. Parar o fluxo não conclui o ponto; aguardamos o registro.':run?.moduleStatus?.pointMatch==='outside-route'?'O ponto em uso no módulo não pertence a esta rota. Nenhum ponto foi atribuído por aproximação.':run?.moduleStatus?.pointMatch==='ambiguous'?'UUID duplicado nesta rota: não é possível identificar o ponto com segurança.':!run?.moduleStatus?.pointIdentitySupported?'O firmware atual não informa o ponto em uso. Próximo ponto é somente a sequência planejada, não execução confirmada.':'Aguardando identificação atual do ponto pelo módulo.';detail.append(pointNote);
    const body=node('div',undefined,'execution-detail-body'),data=node('dl');
    for(const [label,value,kind] of [['Área',current?.name||'—','layers'],[pointLabel,point?.name||'—','pin'],['Status',pointStatus,'pulse'],['Posição na sequência',point?(current.points.indexOf(point)+1)+'º ponto de '+current.points.length:'—','calendar'],['Módulo',run?.serial||'—','route']]){const dt=node('dt');dt.append(icon(kind),node('span',label));data.append(dt,node('dd',value));}
    const notes=node('aside'),instructions=node('h4'),observations=node('h4');instructions.append(icon('clipboard'),node('span','Orientações da rota'));observations.append(icon('note'),node('span','Observações'));notes.append(instructions,node('p',point?.instructions||'A conclusão depende dos registros validados do módulo. O GPS não conclui pontos.'),observations,node('p',point?.observations||'Nenhuma observação disponível.','execution-observations'));
    body.append(data,notes);detail.append(body);
    const currentAreaTime=timing.areas?.[current?.id],currentPointTime=timing.points?.[point?.pointId];
    const pointAudit=node('details',undefined,'execution-time-audit execution-point-audit');pointAudit.open=host.pointAuditExpanded||false;pointAudit.addEventListener('toggle',()=>host.pointAuditExpanded=pointAudit.open);pointAudit.append(node('summary','Horários e planejamento do ponto'));const pointData=node('dl');
    for(const [label,value]of [['Início da área',timeLabel(currentAreaTime?.startedAt)],['Início do ponto',timeLabel(currentPointTime?.startedAt)],['Conclusão do ponto',timeLabel(currentPointTime?.completedAt)],['Tempo previsto','Não disponível'],['Origem da duração',currentPointTime?.source||'Não disponível']])pointData.append(node('dt',label),node('dd',value));pointAudit.append(pointData);
    const times=node('div',undefined,'execution-detail-times');times.append(clock(host,'Duração do ponto',currentPointTime),clock(host,'Duração acumulada da área',currentAreaTime),clock(host,'Duração total da rota',routeTime,'is-total'));body.append(times);detail.append(pointAudit);
    const foot=node('div',undefined,'execution-footer');foot.append(icon('info'),node('span','O ponto atual vem do módulo; o próximo segue o planejamento. A conclusão exige registro recebido e validado.'));
    host.collectionTime=node('small',run?.lastCollectedAt?'Última coleta: '+new Date(run.lastCollectedAt).toLocaleString('pt-BR'):'Aguardando primeira coleta');foot.append(host.collectionTime);host.append(foot);
    updateClocks(host);
  }
  function validIp(value){const p=String(value).trim().split('.');if(p.length!==4||p.some(n=>!/^(0|[1-9]\d{0,2})$/.test(n)||Number(n)>255))return false;const [a,b,,d]=p.map(Number);return d>0&&d<255&&(a===10||a===192&&b===168||a===172&&b>=16&&b<=31);}
  function fleetBindings(rows){const modules=new Map(),priority=r=>r.locationSharing?.live?3:r.collector?.online?2:r.collector?1:0;for(const r of rows){const key=r.systemId+'|'+r.serial,previous=modules.get(key);if(!previous||priority(r)>priority(previous))modules.set(key,r);}return [...modules.values()];}
  async function open(route,token){clear();const gen=generation,source=state.source,alive=()=>gen===generation&&token===state.request&&source===state.source;if(!allowed())throw new Error('Seu perfil não permite acompanhar a rota.');
    document.body?.classList?.add('tracking-active');const page=$('workflows-page');page.replaceChildren();$('page-title').textContent='Rota em campo';$('page-title').hidden=true;document.title='SLI | Rota em campo';
    const header=node('header',undefined,'tracking-header');renderHeader(header);page.append(header);
    const execution=node('div',undefined,'tracking-execution');page.append(execution);const workspace=node('details',undefined,'tracking-operation');workspace.append(node('summary','Controles de acompanhamento e coleta'));workspace.hidden=true;const liveRoute=node('section',undefined,'tracking-live-route');liveRoute.setAttribute('aria-label','Acompanhamento da rota');liveRoute.hidden=true;drawLiveRoute(liveRoute,null);let lock=()=>{workspace.hidden=liveRoute.hidden=true;},unlock=()=>{workspace.hidden=liveRoute.hidden=false;};
    const geo=window.mintTrackingGeo.create({host:execution,alive,onBlocked:()=>{if(geo.required)document.body?.classList?.add('tracking-mobile-entry');lock();},onAccess:()=>{document.body?.classList?.remove('tracking-mobile-entry');unlock();},send:(path,body)=>api(path,'POST',body,{'X-Mint-Source':source})});
    execution.append(liveRoute);if(geo.required)document.body?.classList?.add('tracking-mobile','tracking-mobile-entry');stop=()=>geo.destroy();page.append(workspace);if(!await geo.enter()||!alive())return;workspace.hidden=liveRoute.hidden=false;
    const areaView=node('select'),areaViewLabel=node('label','Visualizar no desktop');areaViewLabel.className='tracking-area-filter';areaViewLabel.append(areaView);areaViewLabel.hidden=geo.required;areaView.setAttribute('aria-label','Filtrar acompanhamento por área');const allAreas=node('option','Todas as áreas');allAreas.value='all';areaView.append(allAreas);areaView.value='all';const fleetPanel=node('section',undefined,'tracking-fleet');workspace.append(areaViewLabel,fleetPanel);
    const controls=node('section',undefined,'tracking-controls'),runs=node('select'),view=node('button','Abrir acompanhamento','quiet');
    runs.setAttribute('aria-label','Acompanhamentos salvos');const routeLabel=node('label',geo.required?'Rota atribu\u00edda':'Acompanhamentos salvos');routeLabel.append(runs);controls.append(routeLabel,view);view.disabled=true;workspace.append(controls);
    const settingsLink=node('a','Configura\u00e7\u00f5es de vincula\u00e7\u00e3o','tracking-settings-link');settingsLink.href='#app/config-linking';settingsLink.hidden=geo.required;workspace.append(settingsLink);
    const feedback=node('p',undefined,'tracking-feedback');feedback.setAttribute('role','status');const collector=node('section',undefined,'tracking-connection'),content=node('section',undefined,'tracking-content');page.append(feedback);workspace.append(collector,content);
    const deviceName=node('input');deviceName.type='text';deviceName.maxLength=80;deviceName.setAttribute('aria-label','Nome deste dispositivo');
    function newDeviceId(){if(typeof crypto.randomUUID==='function')return crypto.randomUUID();const bytes=crypto.getRandomValues(new Uint8Array(16));bytes[6]=(bytes[6]&15)|64;bytes[8]=(bytes[8]&63)|128;const h=Array.from(bytes,b=>b.toString(16).padStart(2,'0')).join('');return h.slice(0,8)+'-'+h.slice(8,12)+'-'+h.slice(12,16)+'-'+h.slice(16,20)+'-'+h.slice(20);}
    let deviceId;try{deviceId=localStorage.getItem('sli-tracking-device');if(!/^[\da-f]{8}(-[\da-f]{4}){3}-[\da-f]{12}$/i.test(deviceId||'')){deviceId=newDeviceId();localStorage.setItem('sli-tracking-device',deviceId);}deviceName.value=localStorage.getItem('sli-tracking-device-name')||(matchMedia('(pointer:coarse)').matches?'Telefone de campo':'Computador de teste');}catch{deviceId=newDeviceId();deviceName.value='Coletor temporário';}
    const mode=node('select');for(const [value,title] of [['browser','Neste telefone / navegador (Wi-Fi)'],['server','Servidor local de teste (conexão salva no F8)']]){const o=node('option',title);o.value=value;mode.append(o);}mode.value=matchMedia('(pointer:coarse)').matches?'browser':'server';
    const ip=node('input');ip.type='text';ip.placeholder='Ex.: 192.168.25.33';ip.setAttribute('aria-label','IP Wi-Fi do módulo');const testConnection=node('button','Testar conexão','quiet');testConnection.type='button';testConnection.hidden=!geo.required;const connect=node('button',geo.required?'Retomar coleta':'Conectar e iniciar coleta'),pause=node('button','Pausar coleta','quiet'),connectionState=node('p','Selecione uma rota. A vinculação é configurada em Configurações.','tracking-note'),frameHost=node('div'),queueState=node('p','Fila local: aguardando.','tracking-note');
    const moduleInfo=node('div',undefined,'tracking-module-info');moduleInfo.hidden=true;
    if(geo.required)mode.value='browser';ip.inputMode='decimal';collector.append(node('h3','Conexão com o módulo'),moduleInfo,testConnection,connect,pause,connectionState,frameHost,queueState,node('p','Mantenha esta tela aberta. O navegador pode suspender a coleta com a tela bloqueada. A primeira leitura é a referência inicial: registros antigos não concluem checkpoints.','tracking-note'));connect.disabled=pause.disabled=true;
    function showModuleInfo(loaded){
      moduleInfo.replaceChildren();moduleInfo.hidden=!geo.required||!loaded;if(moduleInfo.hidden)return;
      moduleInfo.append(node('h4','Módulo cadastrado no desktop'),node('p','Dados recebidos do servidor para conferir o vínculo.','tracking-note'));
      const details=node('dl');for(const [label,value] of [['Módulo',loaded.moduleName||'Não informado'],['Número de série',loaded.serial],['Empresa / planta',loaded.company||'Não informada'],['Área',loaded.areaName||'Não informada'],['Planejamento / rota',loaded.name],['IP Wi-Fi cadastrado',loaded.connectionSettings?.moduleIp||'Não configurado no desktop']])details.append(node('dt',label),node('dd',value));moduleInfo.append(details);
      if(!loaded.connectionSettings?.moduleIp)moduleInfo.append(node('p','Salve o IP em Configurações > Vinculação no computador e reabra a rota.','tracking-warning'));
    }
    let run=null,timer=null,poll=null,frame=null,collecting=false,starting=false,startBusy=false,testing=false,busy=false,flushing=false,baselineStaged=false,selection=0,collectorEpoch=0,systemId=null,fleetRows=[],fleetBusy=false,pollBusy=false,collectorError='';
    if(geo.required)workspace.open=true;
    function collectorFailure(message){
      collectorError=message;connectionState.textContent=feedback.textContent=message;workspace.open=true;
      if(run){const id=run.id;api('/tracking/run/'+id+'/collector-failure','POST',{deviceId,message:message.slice(0,1200)}).catch(()=>{});}
    }
    const operator=state.session?.login||state.session?.username||state.session?.userName||'local';
    const key=()=>operator+'|'+source+'|'+run.id;
    const pairedRun=()=>{const p=state.session?.phoneBinding;return p&&run&&p.systemId===run.systemId&&p.source===source&&p.moduleId===run.moduleId&&p.areaId===run.areaId;};
    const ownsRun=()=>canCollect()&&(geo.required?pairedRun():run?.actor===operator);
    let scopeBusy=false;
    async function syncScope(){
      if(scopeBusy||!run?.moduleRoute||!ownsRun()||mode.value!=='server'||Date.now()-Date.parse(run.moduleRoute.collectedAt||'')<5000)return;
      scopeBusy=true;const id=run.id;try{const data=await api('/tracking/run/'+id+'/module-route','POST',{deviceId});if(alive()&&run?.id===id){data.connectionSettings??=run.connectionSettings;run=data;draw();}}catch(e){if(alive()&&run?.id===id)feedback.textContent='Não foi possível conferir o modo rota do módulo: '+e.message;}finally{scopeBusy=false;}
    }
    function stopCollection(){collectorEpoch++;collecting=false;starting=false;testing=false;testConnection.disabled=!run||!ownsRun();clearInterval(timer);timer=null;frame?.remove();frame=null;frameHost.replaceChildren();pause.disabled=true;connect.disabled=!run||!ownsRun();}
    lock=()=>{workspace.hidden=liveRoute.hidden=true;stopCollection();connect.disabled=true;};
    unlock=()=>{const resuming=workspace.hidden;workspace.hidden=liveRoute.hidden=false;if(!collecting)connect.disabled=!run||!ownsRun();if(resuming&&geo.required&&run&&ownsRun())sharePhoneLocation();};
    const visualClock=setInterval(()=>{if(alive())updateClocks(liveRoute);},1000);
    stop=()=>{stopCollection();geo.destroy();clearInterval(poll);clearInterval(visualClock);window.removeEventListener('message',receive);document.removeEventListener('visibilitychange',visibility);};
    function draw(){if(!alive()||!run)return;content.replaceChildren();drawLiveRoute(liveRoute,run);geo.render(run);testConnection.disabled=!ownsRun()||collecting||testing||!geo.ready();

    }
    function drawFleet(rows){fleetRows=rows;rows=fleetBindings(rows).filter(r=>areaView.value==='all'||String(r.areaId)===areaView.value);fleetPanel.replaceChildren();if(geo.required){fleetPanel.hidden=true;return;}fleetPanel.hidden=false;fleetPanel.append(node('h3','Módulos e telefones vinculados'),node('p','Cada cartão identifica o sistema, o módulo e o telefone. Selecione para acompanhar os equipamentos e pontos desta rota.','tracking-note'));
      const grid=node('div',undefined,'tracking-fleet-grid');for(const r of rows.filter(r=>r.collector||r.id===run?.id)){const card=node('article',undefined,'tracking-fleet-card'+(r.id===run?.id?' is-selected':''));card.append(node('small',(r.company||'SLI')+' · Área: '+(r.areaName||'não informada')),node('h4','Módulo '+r.serial+(r.moduleName?' · '+r.moduleName:'')),node('p','Telefone/coletor: '+(r.collector?.name||'Aguardando vínculo')),node('p',r.locationSharing?.live?'Localização sendo compartilhada':r.location?'Última posição conhecida':'Sem localização recebida'),node('p',operatorFeedback(r),'execution-fleet-operator'),node('strong',(r.done||0)+'/'+(r.total||0)+' pontos concluídos'),node('p',r.nextPoint?'Próximo na sequência: '+r.nextEquipment+' · '+r.nextPoint:'Rota concluída'));
        const button=node('button',r.id===run?.id?'Acompanhando esta rota':'Ver rota e pontos','quiet');button.type='button';button.disabled=r.id===run?.id;button.addEventListener('click',async()=>{try{await load(r.id);drawFleet(fleetRows);}catch(e){if(alive())feedback.textContent=e.message;}});card.append(button);grid.append(card);
      }if(!grid.children.length)fleetPanel.append(node('p','Nenhum coletor vinculado neste sistema. Configure a rota e gere o número em Configurações > Vinculação.','tracking-note'));fleetPanel.append(grid);geo.renderFleet?.(rows,run?.id,async id=>{try{await load(id);drawFleet(fleetRows);}catch(e){if(alive())feedback.textContent=e.message;}});
    }
    async function refreshFleet(){if(geo.required||fleetBusy||!alive())return;fleetBusy=true;try{const data=await api('/tracking/fleet');if(alive()&&data.system?.id===systemId)drawFleet(data.runs);if(geo.references){const pmes=await api('/tracking/pmes');if(alive())geo.references(pmes.items||[]);}}catch(e){if(alive())feedback.textContent='Não foi possível atualizar os vínculos/referências: '+e.message;}finally{fleetBusy=false;}}
    async function flush(){if(flushing||!run||!alive()||!geo.ready())return;flushing=true;const id=run.id,k=key();try{const packet=await window.mintTrackingQueue.get(k);if(!packet)return;const result=await api('/tracking/run/'+id+'/records','POST',packet.body);if(!alive()||run?.id!==id)return;await window.mintTrackingQueue.acknowledge(k,packet.version);run=result;collectorError='';draw();queueState.textContent='Registros sincronizados com o servidor.';}catch(e){if(alive()){queueState.textContent='Registros permanecem na fila local: '+e.message;if(/memória.*mudou|série lida|localização|vínculo.*revogado|dispositivo.*rota/.test(e.message))stopCollection();}}finally{flushing=false;}}
    async function stage(records,serial,moduleStatus=null,moduleStatusCollectedAt=null,moduleRoute=null){if(!alive()||!run||!geo.ready())return;const id=run.id;try{
      if(new TextEncoder().encode(JSON.stringify({records,serial,moduleStatus,moduleStatusCollectedAt,moduleRoute})).length>16770000)throw new Error('Leitura maior que 16 MB; coleta pausada sem descartar os registros do módulo.');
      await window.mintTrackingQueue.put(key(),{records,deviceId,moduleStatus,moduleStatusCollectedAt,moduleRoute,...(serial?{serial}:{})});if(!alive()||run?.id!==id)return;baselineStaged=true;queueState.textContent='Leitura guardada neste dispositivo; aguardando servidor.';await flush();
    }catch(e){if(alive()){stopCollection();queueState.textContent='Coleta pausada: '+e.message;}}}
    const readModule=(probe=false)=>geo.required?api('/tracking/run/'+run.id+'/module-read','POST',{deviceId,probe}):api('/tracking/read','POST',{});
    async function serverCollect(){if(busy||!collecting||document.hidden||!alive()||!geo.ready())return;busy=true;const id=run?.id,epoch=collectorEpoch;try{const data=await readModule();if(alive()&&collecting&&run?.id===id&&collectorEpoch===epoch){connectionState.textContent='Leitura Wi-Fi via servidor SLI: '+data.target;await stage(data.records,data.serial,data.moduleStatus,data.moduleStatusCollectedAt,data.moduleRoute);}}catch(e){if(alive()&&run?.id===id&&collectorEpoch===epoch)collectorFailure('Falha de coleta: '+e.message);}finally{busy=false;}}
    function createFrame(action){frame=node('iframe');frame.title=action==='test'?'Teste de conexão com o módulo':'Coletor Wi-Fi local';frame.src='/api/tracking/collector?ip='+encodeURIComponent(ip.value.trim())+(geo.required?'&autostart=1':'')+(action==='test'?'&action=test':'');frameHost.append(frame);}
    testConnection.addEventListener('click',async()=>{if(!run||!ownsRun()||!geo.ready())return;if(!validIp(ip.value)){connectionState.textContent='Configure o IP do módulo no computador em Configurações > Vinculação e reabra esta rota.';return;}stopCollection();testing=true;testConnection.disabled=true;connect.disabled=true;
      if(mode.value==='server'){const id=run.id,epoch=collectorEpoch;connectionState.textContent='Testando Wi-Fi do módulo pela ponte do servidor SLI…';try{const data=await readModule(true);if(alive()&&run?.id===id&&collectorEpoch===epoch){stopCollection();collectorError='';connectionState.textContent='Módulo '+data.serial+' conectado por Wi-Fi via servidor SLI. Toque em Retomar coleta.';}}catch(e){if(alive()&&run?.id===id&&collectorEpoch===epoch){stopCollection();collectorFailure('Teste de conexão: '+e.message);}}return;}
      connectionState.textContent='Testando acesso ao módulo pela rede deste telefone…';createFrame('test');});
    function receive(event){if(!alive()||(!collecting&&!starting&&!testing)||!geo.ready()||!frame||event.source!==frame.contentWindow||event.origin!==location.origin||event.data?.channel!=='sli-tracking')return;
      const data=event.data;
      if(data.type==='identity'||data.type==='records'){
        if(String(data.serial)!==String(run.serial)){stopCollection();connectionState.textContent='Módulo diferente do vinculado: esperado '+run.serial+', recebido '+data.serial+'. Confira o IP.';return;}
        try{localStorage.setItem('sli-module-ip-'+run.moduleId,ip.value.trim());}catch{}
        if(testing){stopCollection();connectionState.textContent='Módulo '+data.serial+' conectado. Teste concluído; toque em Iniciar rota para começar.';return;}
        if(data.type==='records'&&Array.isArray(data.records)&&starting){finishStart(data);return;}
        if(data.type==='records'&&Array.isArray(data.records)&&collecting){connectionState.textContent='Módulo '+data.serial+' respondeu · Consulta a cada 2 segundos enquanto esta tela estiver ativa. A execução é confirmada pela telemetria e pelos registros.';stage(data.records,data.serial,data.moduleStatus,data.moduleStatusCollectedAt,data.moduleRoute);}
      }else if(data.type==='error'){if(testing||starting)stopCollection();collectorFailure(data.message);}
    }
    function visibility(){if(document.hidden)connectionState.textContent='Tela em segundo plano: a coleta pode estar suspensa. Ao retornar, os registros serão consultados novamente.';else if(collecting&&mode.value==='server')serverCollect();}
    window.addEventListener('message',receive);document.addEventListener('visibilitychange',visibility);
    async function bindDevice(){
      if(!run||!ownsRun()||!geo.ready())throw new Error('Selecione sua rota e autorize a localizacao antes de vincular.');
      const selected=run.id,request=selection;
      const bound=await api('/tracking/run/'+selected+'/bind','POST',{deviceId,systemId,...(run.areaId?{areaId:run.areaId}:{}),deviceName:deviceName.value.trim(),requiresLocation:geo.required,...(geo.sample()||{})});
      if(!alive()||run?.id!==selected||request!==selection)return false;run=bound;geo.link(run.id,deviceId);try{localStorage.setItem('sli-tracking-device-name',deviceName.value.trim());}catch{}draw();return true;
    }
    // GPS consent is independent from starting module hardware collection.
    async function sharePhoneLocation(){
      if(!geo.required||!run||!ownsRun()||!geo.ready())return;
      const id=run.id,request=selection;
      try{if(await bindDevice())feedback.textContent='GPS do telefone compartilhado com o computador. A coleta depende da confirmação do módulo online.';}
      catch(e){if(alive()&&run?.id===id&&request===selection)feedback.textContent='GPS autorizado, mas não enviado ao computador: '+e.message;}
    }
    async function finishStart(data){
      if(!starting||startBusy||!run)return;
      const id=run.id,epoch=collectorEpoch;startBusy=true;
      try{
        if(!Array.isArray(data.records))throw new Error('O módulo não confirmou uma leitura válida.');
        if(data.serial!=null&&String(data.serial)!==String(run.serial))throw new Error('O módulo online não corresponde à série vinculada à rota.');
        if(!await bindDevice()||!alive()||run?.id!==id||collectorEpoch!==epoch)return;
        // A primeira leitura é confirmada no servidor antes de anunciar a rota iniciada.
        // Não enfileirar um início offline que poderia começar tempos depois, sem módulo.
        const result=await api('/tracking/run/'+id+'/records','POST',{records:data.records,moduleStatus:data.moduleStatus??null,moduleStatusCollectedAt:data.moduleStatusCollectedAt??null,moduleRoute:data.moduleRoute??null,deviceId,beginCollection:true,...(data.serial?{serial:data.serial}:{})});
        if(!alive()||run?.id!==id||collectorEpoch!==epoch)return;
        run=result;collectorError='';baselineStaged=true;starting=false;collecting=true;draw();
        pause.disabled=false;connect.disabled=testConnection.disabled=true;
        connectionState.textContent='Módulo online · Coleta iniciada e sincronizada · Consulta a cada 5 segundos.';
        queueState.textContent='Leitura inicial sincronizada. Cronômetros operacionais iniciados.';
        if(mode.value==='server')timer=setInterval(serverCollect,2000);
      }catch(e){if(alive()&&run?.id===id&&collectorEpoch===epoch){stopCollection();collectorFailure('Coleta não iniciada: '+e.message);}}
      finally{startBusy=false;}
    }
    async function beginCollection(){if(!run||!ownsRun()||starting||collecting||startBusy)return;if(!geo.ready()){connectionState.textContent='Compartilhe a localização atual do telefone para continuar.';return;}if(mode.value==='browser'&&window.isSecureContext===false){connectionState.textContent='A coleta pelo telefone exige o SLI em HTTPS e um navegador compatível com acesso à rede local.';return;}
      if(mode.value==='browser'&&!validIp(ip.value)){connectionState.textContent='Configure o IP em Configurações > Vinculação e reabra a rota.';return;}
      stopCollection();starting=true;connect.disabled=testConnection.disabled=true;pause.disabled=false;
      connectionState.textContent='Verificando módulo online e lendo a situação inicial da rota…';
      const id=run.id,epoch=collectorEpoch;
      if(mode.value==='browser'){createFrame('collect');return;}
      try{const data=await readModule();if(alive()&&starting&&run?.id===id&&collectorEpoch===epoch)await finishStart(data);}
      catch(e){if(alive()&&run?.id===id&&collectorEpoch===epoch){stopCollection();collectorFailure('Coleta não iniciada: módulo offline ou sem resposta válida. '+e.message);}}
    }
    connect.addEventListener('click',beginCollection);
    pause.addEventListener('click',()=>{const selected=run?.id;if(selected)api('/tracking/run/'+selected+'/pause','POST',{deviceId}).then(data=>{if(alive()&&run?.id===selected){run=data;draw();}}).catch(e=>{if(alive())queueState.textContent='Não foi possível confirmar a pausa no servidor: '+e.message;});stopCollection();if(geo.required)geo.unlink();connectionState.textContent='Coleta pausada. Registros já recebidos permanecem guardados.';});mode.addEventListener('change',stopCollection);ip.addEventListener('change',stopCollection);
    async function load(id){const request=++selection;geo.unlink();stopCollection();collectorError='';run=null;drawLiveRoute(liveRoute,null);showModuleInfo(null);testConnection.disabled=connect.disabled=true;const loaded=await api('/tracking/run/'+encodeURIComponent(id));if(!alive()||request!==selection)return;run=loaded;ip.value=run.connectionSettings?.moduleIp||'';showModuleInfo(loaded);mode.value=run.connectionSettings?.mode||(geo.required?'browser':'server');if(geo.required)connectionState.textContent='Módulo '+run.serial+' · '+run.areaName+'. Teste a conexão e toque em Iniciar rota.';runs.value=run.id;baselineStaged=false;draw();if(fleetRows.length)drawFleet(fleetRows);connect.disabled=!ownsRun();await syncScope();if(geo.required)await sharePhoneLocation();await flush();}
    areaView.addEventListener('change',async()=>{if(geo.required)return;const areaId=areaView.value;const visible=fleetRows.filter(r=>areaId==='all'||String(r.areaId)===areaId);runs.replaceChildren();for(const r of visible){const o=node('option',(r.areaName||'Area')+' · '+r.name+' · '+r.serial);o.value=r.id;runs.append(o);}view.disabled=!visible.length;
      try{if(run&&visible.some(r=>r.id===run.id)){drawFleet(fleetRows);return;}if(visible.length){await load(visible[0].id);}else{selection++;stopCollection();geo.unlink();run=null;drawLiveRoute(liveRoute,null);content.replaceChildren();feedback.textContent='Nenhum módulo acompanhado nesta área.';connect.disabled=true;}if(alive())drawFleet(fleetRows);}catch(e){if(alive())feedback.textContent=e.message;}
    });
    view.addEventListener('click',async()=>{if(runs.value)try{await load(runs.value);}catch(e){if(alive())feedback.textContent=e.message;}});
    try{const data=await api('/tracking/bootstrap');if(!alive())return;if(geo.required){const p=state.session?.phoneBinding;if(!p)throw new Error('Entre novamente no celular com o n\u00famero vinculador gerado no computador.');data.runs=data.runs.filter(r=>r.moduleId===p.moduleId&&r.areaId===p.areaId&&r.systemId===p.systemId);}systemId=data.system?.id||null;const parts=route.split('/');if(parts[2]==='system'&&parts[3]!==systemId)throw new Error('Este link pertence a outro sistema SLI. Solicite o link no computador correto.');for(const a of data.areas||[]){const v=node('option',a.name);v.value=String(a.id);areaView.append(v);}for(const r of data.runs){const o=node('option',r.name+' · '+r.serial);o.value=r.id;runs.append(o);}const id=route.split('/')[1];if(id&&(!geo.required||data.runs.some(r=>r.id===id)))await load(id);else if(data.runs.length)await load(data.runs[0].id);
      view.disabled=!data.runs.length;if(geo.required&&!data.runs.length)feedback.textContent='Nenhuma rota atribuída a este módulo e área. Crie o acompanhamento no computador.';drawFleet(data.runs);
      if(geo.required&&run)await beginCollection();
      if(!geo.required)await refreshFleet();
      poll=setInterval(async()=>{if(!alive()||document.hidden||pollBusy)return;pollBusy=true;try{if(run){await flush();if(!alive())return;try{const id=run.id,data=await api('/tracking/run/'+id);if(alive()&&run?.id===id){run=data;feedback.textContent=collectorError;draw();await syncScope();}}catch(e){if(alive())feedback.textContent='Dados desatualizados. ?ltimo estado preservado: '+e.message;}}await refreshFleet();}finally{pollBusy=false;}},2000);
    }catch(e){if(alive())feedback.textContent=e.message;}
  }
  return {allowed,summary,routeAreas,livePoint,drawLiveRoute,updateClocks,formatDuration,renderHeader,validIp,fleetBindings,routeFeedback,open,clear,canOpen:route=>route==='tracking'||route.startsWith('tracking/')};
})();

window.mintShell?.sync?.();
