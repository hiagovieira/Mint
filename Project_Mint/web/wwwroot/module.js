'use strict';
(() => {
  let generation=0;
  const can=right=>state.session?.mode!=='sqlserver'||(Array.isArray(right)?right:[right]).every(r=>state.session.permissions?.includes(r));
  const hardwareAllowed=()=>['ConfigSite','ModLoadData','ModTranfert','ModSynch','ModDelTag','ModBootLoader'].some(can);
  const allowed=()=>hardwareAllowed()||can('RappConsult');
  const loadRights=['ModTranfert'],downloadRights=['ModLoadData'];
  const actionStyles={
    'Abrir carregamento':['upload','open-transfer','primary'],'Selecionar todos do planejamento':['check','select-all'],'Desmarcar todos':['check','select-none'],
    'Salvar conexão':['save','save-connection','success'],'Atualizar portas USB':['refresh','refresh-ports'],'Testar conexão':['plug','probe','primary'],'Ler número de série':['barcode','serial'],
    'Atualizar opções da carga':['refresh','refresh-choices'],'Consultar pontos':['search','points'],'Conferir prévia da carga':['check','preview'],'Enviar carga ao módulo':['upload','transfer','primary'],
    'Ler e conferir registros':['download','download-preview','primary'],'Gravar registros validados':['check','download-commit','success'],'Consultar rotas do módulo':['folder','routes'],'Ler tag':['tag','read-tag'],
    'Apagar tag':['trash','erase-tag','danger'],'Limpar rotas':['trash','clear-routes','danger'],'Limpar planta':['trash','clear-plant','danger'],'Limpar usuários':['trash','clear-users','danger'],
    'Enviar firmware OTA':['upload','firmware','primary'],'Reiniciar módulo':['power','reboot','warning'],'Consultar relatórios':['search','reports','primary'],'Página anterior':['chevron','previous-report'],'Próxima página':['chevron','next-report'],'Abrir relatório':['folder','open-report'],'Imprimir relatório':['report','print-report']
  };
  function icon(name,cls){const image=window.mintShell?.icon?.(name)||node('span');image.setAttribute('class','shell-icon '+cls);image.setAttribute('aria-hidden','true');return image;}
  function decorateActionButton(b,text){const spec=actionStyles[text];if(!spec)return b;b.className+=' module-action'+(spec[2]?' module-action-'+spec[2]:'');b.dataset.action=spec[1];b.prepend(icon(spec[0],'module-action-icon'));b.title=text;return b;}
  const button=(text,run)=>{const b=node('button',text,'quiet');b.type='button';b.addEventListener('click',run);return decorateActionButton(b,text);};
  const field=(text,input)=>{const label=node('label',undefined,'config-field');label.append(node('span',text,'module-field-label'),input);return label;};
  function output(host,data){host.replaceChildren();if(data?.summary?.plantPoints!==undefined)host.append(node('p','Modo planta: '+data.summary.plantPoints+' ponto(s) do cadastro completo. Modo rota: '+data.summary.routePoints+' ponto(s) selecionado(s) do planejamento.','module-hint'));if(data?.message)host.append(node('p',data.message));if(data?.serial)host.append(node('p','Número de série: '+data.serial));if(data?.unresolved>0)host.append(node('p',data.unresolved+' registro(s) sem correspondência. A gravação está bloqueada.','config-error'));if(Array.isArray(data?.rows)){host.append(node('h3','Prévia da descarga · '+data.rows.length+' registro(s)'));const wrap=node('div',undefined,'table-wrap'),table=node('table'),head=node('thead'),headers=node('tr'),body=node('tbody');for(const title of ['Ponto','Tag','Lubrificador','Quantidade','Pressão','Duração','Observação'])headers.append(node('th',title));head.append(headers);for(const row of data.rows){const tr=node('tr');for(const value of [row.name,row.tag,row.user,row.quantity,row.pressure,row.duration,row.remark])tr.append(node('td',String(value??'—')));body.append(tr);}table.append(head,body);wrap.append(table);host.append(wrap);}const details=node('details'),pre=node('pre');details.append(node('summary','Detalhes da resposta'));pre.textContent=JSON.stringify(data,null,2);details.append(pre);host.append(details);}
  function confirmation(phrase){if(!phrase)throw new Error('O servidor não forneceu a confirmação da operação. Atualize a conexão.');const entered=window.prompt('Esta operação altera o equipamento ou grava dados. Para continuar, digite exatamente:\n'+phrase);if(entered===null)return null;if(entered!==phrase)throw new Error('Confirmação não corresponde à frase solicitada.');return entered;}
  function connection(host,serialInput,options={}){
    const box=node('fieldset',undefined,'config-fieldset module-connection');box.append(node('legend','Conexão com o módulo'));
    const heading=node('div',undefined,'module-connection-heading'),badge=node('span','Aguardando teste','module-connection-status');badge.dataset.state='waiting';badge.setAttribute('role','status');heading.append(icon('plug','module-connection-icon'),node('strong','Conexão com o módulo'),badge);box.append(heading);
    const transport=node('select');for(const value of ['Wi-Fi','USB']){const option=node('option',value);option.value=value;transport.append(option);}
    const ip=node('input');ip.type='text';ip.placeholder='192.168.25.33';const ports=node('select'),baud=node('input');baud.type='number';baud.min='1200';baud.max='3000000';baud.value='115200';
    transport.name='moduleTransport';ip.name='moduleIp';ports.name='modulePort';baud.name='moduleBaud';
    const ipLabel=field('IP do módulo',ip);
    const grid=node('div',undefined,'module-connection-grid');grid.append(field('Transporte',transport),ipLabel);
    const portLabel=field('Porta USB do servidor',ports),baudLabel=field('Velocidade USB',baud);
    if(serialInput)grid.append(portLabel,baudLabel);
    const tools=node('div',undefined,'config-actions module-connection-tools'),status=node('div',undefined,'module-connection-feedback');status.setAttribute('role','status');status.setAttribute('aria-live','polite');
    const fields=node('div',undefined,'module-connection-fields'),hint=node('p','USB usa a porta COM do servidor e o protocolo atual do legado. O reconhecimento automático faz apenas uma leitura de verificação ao detectar a conexão; não carrega, apaga nem grava dados.','module-hint module-connection-hint');fields.append(grid,hint);box.append(fields,tools,status);host.append(box);
    const serialStatus=serialInput?node('p','Série não verificada nesta conexão. Você pode informá-la manualmente e salvar o cadastro.','module-hint module-serial-status'):null;
    if(serialStatus){serialStatus.setAttribute('role','status');serialStatus.setAttribute('aria-live','polite');box.append(serialStatus);}
    function markSerial(verified=false){if(serialStatus){serialStatus.dataset.verified=String(verified);serialStatus.textContent=verified?'Série verificada por leitura do módulo nesta conexão.':'Série não verificada nesta conexão. Você pode informá-la manualmente e salvar o cadastro.';}}
    serialInput?.addEventListener('input',()=>markSerial());
    serialInput?.addEventListener('change',()=>markSerial());
    markSerial();
    let settings=null,busy=false,dirty=false,serialBusy=false,identityTimer=null,identityPending=false,revision=0,lastUsbState=null;const listeners=new Set();
    const notify=()=>{for(const listener of listeners)listener();};
    function setStatus(kind,text){badge.dataset.state=kind;badge.textContent=text;badge.title=kind==='connected'?'Resposta confirmada no último teste manual. Não há monitoramento contínuo.':text;}
    const alive=()=>box.isConnected&&(!options.alive||options.alive());
    function display(){ipLabel.hidden=transport.value==='USB'&&!serialInput;portLabel.hidden=baudLabel.hidden=transport.value!=='USB';if(wifiIdentity)wifiIdentity.hidden=transport.value!=='USB';hint.textContent=transport.value==='USB'?'USB usa a porta COM do servidor e o protocolo atual do legado. O reconhecimento automático faz apenas uma leitura de verificação ao detectar a conexão; não carrega, apaga nem grava dados.':'Wi-Fi usa o IP do módulo na rede local. O computador que executa o SLI precisa alcançar esse IP. Testar conexão faz somente uma consulta de leitura; não envia carga nem limpa dados.';}
    function assign(r){settings=r;transport.value=r.transport;ip.value=r.ip;baud.value=r.baudRate;fillPorts(r.ports||[],r.port);dirty=false;display();setStatus('waiting','Aguardando teste');notify();options.onChange?.(r);}
    function fillPorts(names,selected=ports.value){if(serialInput&&!names.includes(selected))selected=names.length===1?names[0]:'';ports.replaceChildren();if(serialInput&&!selected){const option=node('option',names.length?'Selecione a porta USB':'Nenhuma porta USB disponível');option.value='';ports.append(option);}for(const name of [...new Set([...names,selected].filter(Boolean))]){const option=node('option',name);option.value=name;ports.append(option);}if(selected)ports.value=selected;}
    const draft=()=>({transport:transport.value,ip:ip.value.trim(),port:ports.value,baudRate:Number(baud.value)});
    const draftKey=()=>JSON.stringify(draft());
    function scheduleIdentity(){if(!serialInput)return;identityPending=true;clearTimeout(identityTimer);identityTimer=setTimeout(()=>{if(alive())identify();},650);}
    async function identify(viaWifi=false){
      if(!serialInput||!hardwareAllowed()||!alive()||busy||options.isBusy?.())return;
      if(serialBusy){identityPending=true;return;}clearTimeout(identityTimer);identityPending=false;
      const target=draft(),key=draftKey(),version=revision,before=serialInput.value;
      if(viaWifi)target.transport='Wi-Fi';
      if(target.transport==='Wi-Fi'&&!/^(?:\d{1,3}\.){3}\d{1,3}$/.test(target.ip))return;
      if(target.transport==='USB'&&(!/^COM[1-9]\d{0,3}$/i.test(target.port)||!Number.isInteger(target.baudRate)))return;
      serialBusy=true;notify();status.textContent='Buscando número de série em '+(target.transport==='USB'?target.port:target.ip)+'…';
      try{
        const query=new URLSearchParams(Object.entries(target).map(([k,v])=>[k,String(v)]));const result=await api('/module/identity?'+query);
        if(!alive()||version!==revision||key!==draftKey()||options.isBusy?.())return;
        if(serialInput.value!==before){markSerial();if(result.connected===true&&!viaWifi)setStatus('connected','Conectado · resposta confirmada');status.textContent='Série editada manualmente durante a consulta. O valor foi preservado e não está verificado; revise e salve o cadastro.';return;}
        if(result.connected===true&&!viaWifi)setStatus('connected','Conectado · resposta confirmada');
        if(result.connected===true&&result.serialVerified===false){markSerial();status.textContent=result.message||'Conexão confirmada, mas o firmware não informou a série. Informe-a manualmente e salve o cadastro.';return;}
        const value=String(result.serial??'').trim();if(!/^\d+$/.test(value)||!/[1-9]/.test(value))throw Error('O módulo não retornou um número de série válido.');
        serialInput.value=value;serialInput.dispatchEvent?.(new Event('input',{bubbles:true}));serialInput.dispatchEvent?.(new Event('change',{bubbles:true}));
        markSerial(true);
        if(viaWifi){setStatus('waiting','Série lida por Wi-Fi');serialStatus.textContent='Série verificada por Wi-Fi em '+target.ip+'. Esta leitura não comprova a identidade do dispositivo USB; confira que é o mesmo equipamento.';}
        else setStatus('connected','Conectado · resposta confirmada');
        status.textContent='Número de série '+value+' lido de '+result.target+(viaWifi?' por Wi-Fi':'')+'. Revise e salve o cadastro para gravar; a conexão não foi alterada.';
      }catch(e){if(alive()&&version===revision&&key===draftKey()){markSerial();status.textContent='Não foi possível consultar a série: '+e.message+' Você pode informá-la manualmente e salvar o cadastro.';setStatus('waiting','Conexão não confirmada nesta consulta');}}
      finally{serialBusy=false;if(alive()){notify();if(identityPending)scheduleIdentity();}}
    }
    function changed(){revision++;dirty=true;display();markSerial();setStatus('modified','Alterações não salvas');notify();scheduleIdentity();}
    for(const control of [transport,ip,ports,baud])control.addEventListener('change',changed);
    if(serialInput)for(const control of [ip,baud])control.addEventListener('input',changed);
    async function run(action,test=false){if(!hardwareAllowed()||!alive()||busy||serialBusy||options.isBusy?.())return;busy=true;box.setAttribute('aria-busy','true');notify();if(test)setStatus('checking','Testando conexão…');for(const b of box.querySelectorAll('button,input,select'))b.disabled=true;try{await action();}catch(e){if(alive()){status.textContent=e.message;if(test)setStatus(dirty?'modified':'error',dirty?'Salve a conexão antes do teste':'Falha de conexão');}}finally{busy=false;box.setAttribute('aria-busy','false');if(alive()){for(const b of box.querySelectorAll('button,input,select'))b.disabled=!hardwareAllowed();notify();}}}
    async function saved(){if(!alive())throw new Error('Esta tela não está mais ativa.');if(!settings)throw new Error('Aguarde o carregamento da conexão.');if(dirty)throw new Error('Salve a conexão antes de iniciar a operação.');return settings;}
    tools.append(button('Salvar conexão',()=>run(async()=>{const r=await api('/module/settings','POST',{transport:transport.value,ip:ip.value,port:ports.value,baudRate:Number(baud.value)});if(alive()){assign(r);status.textContent='Conexão salva. Execute o teste manual para verificar o equipamento.';if(serialInput)scheduleIdentity();}})),button('Atualizar portas USB',()=>run(async()=>{const r=await api('/module/ports');if(alive()){fillPorts(r.ports);status.textContent=r.ports.length?'Portas atualizadas.':'Nenhuma porta COM disponível no servidor.';if(serialInput)scheduleIdentity();}})),button('Testar conexão',()=>run(async()=>{await saved();const r=await api('/module/read','POST',{action:'probe'});if(alive()){if(r.connected===false){setStatus('disconnected','Desconectado');output(status,r);return;}if(r.connected!==true||r.data?.error)throw new Error('O teste não confirmou uma conexão válida.');setStatus('connected','Conectado · último teste');output(status,r);if(serialInput)scheduleIdentity();}},true)),button('Ler número de série',()=>serialInput?identify():run(async()=>{await saved();const r=await api('/module/read','POST',{action:'serial'});if(alive())output(status,r);})));
    const wifiIdentity=serialInput?button('Ler série por Wi-Fi',()=>identify(true)):null;
    if(wifiIdentity){wifiIdentity.hidden=true;wifiIdentity.title='Consulta somente leitura no IP informado, sem trocar a conexão USB salva. Confira que o IP pertence ao mesmo equipamento.';tools.append(wifiIdentity);}
    let unsubscribe;
    const monitorStatus=info=>{
      if(!alive()){unsubscribe?.();return;}
      if(!settings||dirty||busy||options.isBusy?.()||settings.transport!=='USB'||info.connectionVersion!==settings.connectionVersion)return;
      const labels={connected:'Módulo conectado',disconnected:'Módulo desconectado',unrecognized:'USB detectada · aguardando resposta',waiting:'Reconhecendo módulo...'};
      if(labels[info.state]){setStatus(info.state,labels[info.state]);badge.title=info.message+' Monitoramento automático da presença USB.';}
      if(info.state==='connected'&&lastUsbState!=='connected'&&serialInput)scheduleIdentity();lastUsbState=info.state;
    };
    unsubscribe=window.mintModuleMonitor?.subscribe(monitorStatus);
    const ready=api('/module/settings').then(r=>{if(alive()){assign(r);if(serialInput&&!serialInput.value)scheduleIdentity();}return r;}).catch(e=>{if(alive()){status.textContent=e.message;setStatus('error','Configuração indisponível');notify();}return null;});
    for(const control of box.querySelectorAll('button,input,select'))control.disabled=!hardwareAllowed();
    return {ready,saved,get settings(){return settings;},get dirty(){return dirty;},get busy(){return busy||serialBusy||identityPending;},box,refreshState:notify,onStateChange:listener=>{listeners.add(listener);return()=>listeners.delete(listener);}};
  }
  async function open(route,item,token){
    const current=++generation,page=$('module-page');page.replaceChildren();$('page-title').textContent='Módulo';document.title='SLI | Módulo';
    $('page-title').hidden=true;
    if(!allowed()){page.append(node('p','Seu perfil não permite operar o módulo.','config-error'));return;}
    const alive=()=>current===generation&&token===state.request&&page.isConnected&&!page.hidden;
    const top=node('header',undefined,'module-page-hero'),copy=node('div',undefined,'module-page-copy'),topTools=node('div',undefined,'module-page-tools');copy.append(node('h1','Módulo'),node('p','Operação, carga de dados, validação, firmware e relatórios do módulo.'));top.append(icon('chip','module-page-icon'),copy,topTools);
    if(can('ConfigSite')){const register=node('a','Cadastro de módulos','quiet');register.href='#app/config-tabPage6';topTools.append(register);}page.append(top);
    let busy=false,preview=null,downloadPreview=null,expectedTag=null,choices={planning:[],lubricators:[],errors:[]},adjustmentFields=[],downloadCommit=null,testReportDownload=null,transferDialog=null,transferResult=null;
    const conn=connection(page,null,{alive,isBusy:()=>busy,onChange:()=>{preview=null;downloadPreview=null;expectedTag=null;syncDownloadCommit();}}),actions=node('div',undefined,'module-grid');page.append(actions);
    const result=node('div',undefined,'module-result');result.setAttribute('role','status');page.append(result);
    async function run(action,requireConnection=true){if(!alive()||busy||conn.busy)return;busy=true;actions.setAttribute('aria-busy','true');for(const control of actions.querySelectorAll('button,input,select,textarea'))control.disabled=true;for(const control of conn.box.querySelectorAll('button,input,select'))control.disabled=true;try{if(requireConnection)await conn.saved();if(!alive())return;await action();}catch(e){if(alive()){const feedback=transferDialog?.open?transferResult:result;let error=Array.from(feedback.children).find(child=>child.dataset?.moduleError==='true');if(error)error.textContent=e.message;else{error=node('p',e.message,'config-error');error.dataset.moduleError='true';error.setAttribute('role','alert');feedback.prepend(error);}}}finally{busy=false;actions.setAttribute('aria-busy','false');if(alive()){for(const b of actions.querySelectorAll('button,input,select,textarea'))b.disabled=b.dataset.denied==='true';for(const control of conn.box.querySelectorAll('button,input,select'))control.disabled=!hardwareAllowed();conn.refreshState();}}}
    function syncDownloadCommit(){
      if(!downloadCommit)return;
      downloadCommit.disabled=!can(downloadRights)||busy||conn.busy||conn.dirty||!downloadPreview?.token||!downloadPreview.rows?.length||downloadPreview.containsTestRecords===true||Number(downloadPreview.unresolved)>0||adjustmentFields.some(f=>f.anomaly&&Number(f.error.value)<0);
      if(testReportDownload){testReportDownload.hidden=downloadPreview?.containsTestRecords!==true;testReportDownload.disabled=!can(downloadRights)||busy||!downloadPreview?.testReportHtml;}
    }
    conn.onStateChange(syncDownloadCommit);
    const cardTypes=[['transfer','upload'],['download','download'],['inspect','search'],['cleanup','tag'],['firmware','chip'],['reports','report']];let cardIndex=0;
    function card(title,description){const [operation,symbol]=cardTypes[cardIndex++],c=node('article',undefined,'module-card'),heading=node('header',undefined,'module-operation-heading');c.dataset.operation=operation;heading.append(icon(symbol,'module-operation-icon'),node('h2',title));c.append(heading,node('p',description,'module-operation-description'));actions.append(c);return c;}
    function action(host,label,right,fn,requireConnection=true){const b=button(label,()=>{if(can(right))return run(fn,requireConnection);});b.disabled=!can(right);b.dataset.denied=String(!can(right));if(!can(right))b.title='Não autorizado pelo seu perfil';host.append(b);return b;}
    const transfer=card('Carregar dados e rotas','Modo planta: cadastro completo de pontos ativos. Modo rota: somente a seleção do planejamento, sem apagar registros de execução.');
    const planning=node('select'),lubricator=node('select'),moduleSerial=node('select'),planningDate=node('input');
    const now=new Date();planningDate.type='date';planningDate.name='planningDate';planningDate.value=now.getFullYear()+'-'+String(now.getMonth()+1).padStart(2,'0')+'-'+String(now.getDate()).padStart(2,'0');
    planning.name='planningId';lubricator.name='lubricatorId';moduleSerial.name='moduleSerial';
    const dateField=field('Data do planejamento',planningDate),planningField=field('Planejamentos do dia',planning),lubricatorField=field('Lubrificador responsável',lubricator),moduleField=field('Módulo cadastrado · USB',moduleSerial),planComment=node('p',undefined,'module-plan-comment'),associationHint=node('p','USB: cadastro associado automaticamente quando existe um único módulo ativo. A série física não é informada pela USB.','module-hint');
    const calendarHost=node('div',undefined,'module-planning-calendar-host');let calendar=null;
    transfer.append(dateField,calendarHost,planningField,planComment,lubricatorField,moduleField,associationHint);
    function fill(select,items,key,text,placeholder){const before=select.value;select.replaceChildren();const empty=node('option',placeholder);empty.value='';select.append(empty);for(const row of items){const option=node('option',text(row));option.value=String(row.id??row[key]);select.append(option);}if(items.some(row=>String(row.id??row[key])===before))select.value=before;else select.value='';}
    function selectedPlanning(){return choices.planning.find(p=>String(p.id??p.PlanningID)===planning.value);}
    function fillPlanning(){
      const before=planning.value,plans=choices.planning.filter(p=>String(p.date??p.PlannedDate??'').slice(0,10)===planningDate.value);
      fill(planning,plans,'PlanningID',p=>'#'+(p.id??p.PlanningID)+' · '+(p.name??p.SchedulesName),plans.length?'Selecione o planejamento':'Nenhum planejamento nesta data');
      if(before!==planning.value){points=[];chosen.clear();preview=null;renderPoints();}
      const comment=selectedPlanning()?.comment??selectedPlanning()?.Comment??'';planComment.textContent=comment;planComment.hidden=!comment;calendar?.render();
    }
    async function refreshChoices(){
      const r=await api('/module/choices');if(!alive())return;
      choices={planning:r.planning??r.plannings??[],lubricators:r.lubricators??[],errors:r.errors??[],modules:r.modules??[],moduleCount:r.moduleCount??r.modules?.length??0};
      associationHint.textContent=choices.moduleCount===0?'Não existe módulo cadastrado.':!choices.modules.length?'Não existe módulo ativo. Ative um módulo cadastrado antes de enviar.':'USB: selecione o cadastro correspondente ao módulo conectado. No Wi-Fi, a série é lida do equipamento.';
      updateDownloadModule();updateCleanupModule();fillPlanning();fill(lubricator,choices.lubricators,'IdLubricator',p=>p.name??p.LubricatorName,'Selecione o lubrificador');
      const before=moduleSerial.value;moduleSerial.replaceChildren();const empty=node('option',choices.moduleCount===0?'Não existe módulo cadastrado.':'Série automática no Wi-Fi / selecione na USB');empty.value='';moduleSerial.append(empty);
      for(const m of choices.modules){const option=node('option',(m.name??m.ModuleName)+' · '+(m.serial??m.NumSerie));option.value=String(m.serial??m.NumSerie??'');moduleSerial.append(option);}
      moduleSerial.value=choices.modules.some(m=>String(m.serial??m.NumSerie)===before)?before:choices.modules.length===1?String(choices.modules[0].serial??choices.modules[0].NumSerie??''):'';preview=null;
    }
    function choosePlanningDate(){preview=null;planning.value='';points=[];chosen.clear();fillPlanning();renderPoints();}
    planningDate.addEventListener('change',choosePlanningDate);
    planning.addEventListener('change',()=>{preview=null;points=[];chosen.clear();const comment=selectedPlanning()?.comment??selectedPlanning()?.Comment??'';planComment.textContent=comment;planComment.hidden=!comment;renderPoints();return run(loadTransferPoints,false);});
    lubricator.addEventListener('change',()=>{preview=null;});moduleSerial.addEventListener('change',()=>{preview=null;});
    action(transfer,'Atualizar opções da carga','ModTranfert',refreshChoices,false);
    const search=node('input');search.type='search';search.placeholder='Pesquisar ponto, equipamento, grupo ou RFID';search.setAttribute('aria-label','Pesquisar ponto por nome ou identificação');
    const list=node('div',undefined,'module-point-list module-transfer-table'),count=node('p','Selecione um planejamento para carregar seus pontos.','module-point-count'),totals=node('p',undefined,'module-transfer-totals'),selectionTools=node('div',undefined,'module-transfer-selection');let points=[],chosen=new Set();
    action(selectionTools,'Selecionar todos do planejamento',loadRights,()=>{if(points.length>256)throw new Error('Este planejamento ultrapassa 256 pontos. Selecione manualmente os pontos da carga.');chosen=new Set(points.map(p=>p.TransponderID));preview=null;renderPoints();},false);
    action(selectionTools,'Selecionar resultados da pesquisa',loadRights,()=>{const next=new Set([...chosen,...visiblePoints().map(p=>p.TransponderID)]);if(next.size>256)throw new Error('A seleção ultrapassa o limite de 256 pontos por carga. Refine a pesquisa.');chosen=next;preview=null;renderPoints();},false);
    action(selectionTools,'Desmarcar todos',loadRights,()=>{chosen.clear();preview=null;renderPoints();},false);
    selectionTools.append(node('p','Marque vários pontos individualmente ou use Shift + clique para selecionar um intervalo.','module-hint'));
    transfer.append(search,selectionTools,count,totals,list);
    function updateTotals(){
      const selected=points.filter(p=>chosen.has(p.TransponderID)),quantities=new Map();let mass=0,validMass=true,seconds=0,history=0;
      for(const p of selected){const amount=Number(p.GreaseQuantity??0),unit=String(p.GreaseUnit??'');quantities.set(unit,(quantities.get(unit)??0)+amount);if(unit==='gr')mass+=amount/1000;else if(['cm³','cm3'].includes(unit)&&Number(p.density)>0)mass+=amount*Number(p.density)/1000;else validMass=false;if(p.lastDuration!==null&&p.lastDuration!==undefined){seconds+=Number(p.lastDuration);history++;}}
      const number=value=>value.toLocaleString('pt-BR',{maximumFractionDigits:3}),duration=history?String(Math.floor(seconds/3600)).padStart(2,'0')+':'+String(Math.floor(seconds/60)%60).padStart(2,'0')+':'+String(Math.floor(seconds)%60).padStart(2,'0'):'Sem histórico';
      totals.textContent='Pontos selecionados: '+selected.length+' / 256 · Quantidade: '+([...quantities].map(([unit,amount])=>number(amount)+' '+unit).join(' + ')||'0')+' · Massa: '+(validMass?number(mass)+' kg':'unidade/densidade indisponível')+' · Tempo aproximado: '+duration+(history?' (histórico de '+history+'/'+selected.length+' pontos)':'');
    }
    let selectionAnchor=null;
    function visiblePoints(){const term=search.value.trim().toLocaleLowerCase('pt-BR');return points.filter(p=>[p.TransponderID,p.TransponderName,p.RFID,p.lineName,p.machineName,p.groupName].join(' ').toLocaleLowerCase('pt-BR').includes(term));}
    function renderPoints(){
      list.replaceChildren();const visible=visiblePoints(),checks=[];
      count.textContent=points.length?visible.length+' de '+points.length+' ponto(s) do planejamento.':'Selecione um planejamento ou consulte novamente os pontos.';updateTotals();
      if(!points.length){list.append(node('p',planning.value?'Nenhum ponto ativo nos grupos deste planejamento.':'Escolha a data e o planejamento para exibir a grade.','module-hint'));return;}
      const table=node('table'),head=node('thead'),headers=node('tr'),body=node('tbody');
      for(const title of ['Selecionar','Linha / seção','Equipamento','Ponto','Identificação','Grupo','RFID','Tipo','Lubrificante','Quantidade','Intervalo','Tolerância (dias)','Pressão (bar)','Última lubrificação','Comentário'])headers.append(node('th',title));head.append(headers);
      for(const p of visible){const row=node('tr'),cell=node('td'),check=node('input');check.type='checkbox';check.checked=chosen.has(p.TransponderID);check.setAttribute('aria-label','Selecionar '+p.TransponderName);check.disabled=!can(loadRights);check.dataset.denied=String(!can(loadRights));
        let shift=false;check.addEventListener('click',event=>{shift=Boolean(event.shiftKey);});
        checks.push([check,p]);
        check.addEventListener('change',()=>{if(!can(loadRights)||busy||conn.busy){check.checked=chosen.has(p.TransponderID);return;}const start=visible.indexOf(selectionAnchor),end=visible.indexOf(p),range=shift&&start>=0?visible.slice(Math.min(start,end),Math.max(start,end)+1):[p],next=new Set(chosen);shift=false;for(const point of range)check.checked?next.add(point.TransponderID):next.delete(point.TransponderID);if(next.size>256){check.checked=chosen.has(p.TransponderID);count.textContent='Limite de 256 pontos por carga. Desmarque pontos ou selecione um intervalo menor.';return;}chosen=next;selectionAnchor=p;preview=null;for(const [input,point] of checks)input.checked=chosen.has(point.TransponderID);updateTotals();});cell.append(check);row.append(cell);
        for(const value of [p.lineName,p.machineName,p.TransponderName,p.TransponderID,p.groupName,p.RFID,Number(p.PointType)===2?'Bloco':'Individual',p.lubricantName,String(p.GreaseQuantity??0)+' '+(p.GreaseUnit??''),String(p.Interval??'')+' '+(p.IntervalUnit??''),p.IntervalTolerance,p.RefPressure,String(p.LastLubricationDate??'').slice(0,10),p.Comment])row.append(node('td',String(value??'—')));body.append(row);
      }
      table.append(head,body);list.append(table);
    }
    search.addEventListener('input',renderPoints);
    calendar=window.mintPlanningCalendar?.create(calendarHost,{dateInput:planningDate,getPlannings:()=>choices.planning,onSelect:choosePlanningDate,canInteract:()=>alive()&&!busy&&!conn.busy});
    async function loadTransferPoints(){
      if(state.source!=='sqlserver')throw new Error('A carga do módulo exige a fonte SQL Server.');if(!Number(planning.value))throw new Error('Selecione a data e o planejamento.');
      const expected=planning.value;const r=await api('/module/transfer/planning/'+encodeURIComponent(expected));if(!alive()||planning.value!==expected)return;
      points=[...new Map((r.items??[]).filter(p=>String(p.Status).trim().toUpperCase()==='ACTIVATED').map(p=>[p.TransponderID,p])).values()];chosen.clear();preview=null;renderPoints();
    }
    action(transfer,'Consultar pontos',loadRights,loadTransferPoints,false);
    const transferProgress=node('div',undefined,'module-transfer-progress'),progressLabel=node('p'),progressBar=node('progress');
    transferProgress.hidden=true;progressBar.max=100;progressBar.value=0;progressBar.setAttribute('aria-label','Progresso do envio da carga');progressLabel.setAttribute('role','status');progressLabel.setAttribute('aria-live','polite');transferProgress.append(progressLabel,progressBar);
    function showProgress(p){
      if(!alive())return;
      transferProgress.hidden=false;transferProgress.dataset.status=p.status||'running';
      const percent=Math.max(0,Math.min(p.status==='completed'?100:99,Number(p.percent)||0));
      progressBar.value=Math.max(Number(progressBar.value)||0,percent);
      progressLabel.textContent=progressBar.value+'% · '+p.message;
    }
    async function prepareTransfer(){if(choices.moduleCount===0)throw new Error('Não existe módulo cadastrado.');if(!choices.modules?.length)throw new Error('Não existe módulo ativo. Ative um módulo cadastrado antes de enviar.');if(!chosen.size)throw new Error('Selecione pelo menos um ponto.');if(!Number(planning.value)||!Number(lubricator.value))throw new Error('Selecione o planejamento e o lubrificador antes de conferir a carga.');const body={pointIds:[...chosen],planningId:Number(planning.value),lubricatorId:Number(lubricator.value)};if(moduleSerial.value)body.serial=moduleSerial.value;const r=await api('/module/transfer/preview','POST',body);if(alive())preview=r;return r;}
    action(transfer,'Conferir prévia da carga',loadRights,async()=>{const r=await prepareTransfer();if(alive())output(transferDialog?.open?transferResult:result,r);});
    action(transfer,'Enviar carga ao módulo',loadRights,async()=>{
      // A conferência manual é opcional; o servidor sempre valida o plano.
      const pending=await prepareTransfer();if(!alive())return;
      const phrase=pending.confirmation||conn.settings.confirmations?.transfer;
      if(!phrase)throw new Error('Atualize a conexão antes de enviar.');
      if(!window.confirm('Enviar '+chosen.size+' ponto(s) da rota para '+(pending.target||conn.settings.target||phrase)+'?\nModo planta: cadastro completo de '+(pending.summary?.plantPoints??'todos os')+' ponto(s) ativos, independente do planejamento.\nModo rota: somente os '+chosen.size+' ponto(s) selecionado(s) do planejamento.\nAs rotas atuais do módulo serão substituídas. Os registros de execução serão preservados.'+(pending.manualUsbAssociation?'\n\nUSB: confirme que o equipamento conectado corresponde ao cadastro de série '+pending.serial+'. A série não foi confirmada fisicamente nesta prévia.':'')))return;
      preview=null;progressBar.value=0;showProgress({percent:0,message:'Iniciando envio…'});
      let stopped=false,timer;
      async function poll(){
        try{const p=await api('/module/transfer/progress/'+encodeURIComponent(pending.version));if(!stopped&&alive())showProgress(p.status==='completed'?{...p,percent:99,status:'running',message:'Módulo confirmado. Recebendo resultado final…'}:p);}catch{/* Consultar progresso nunca repete nem interrompe a escrita. */}
        if(!stopped&&alive())timer=setTimeout(poll,700);
      }
      void poll();
      try{
        const r=await api('/module/transfer','POST',{pointIds:[...chosen],version:pending.version,token:pending.token,confirmation:phrase});
        if(r.confirmed!==true)throw new Error('O módulo não confirmou a carga completa. Confira o equipamento antes de repetir.');
        stopped=true;clearTimeout(timer);
        if(alive()){showProgress({percent:100,status:'completed',message:'Envio confirmado pelas APIs do módulo.'});output(transferDialog?.open?transferResult:result,r);}
      }catch(e){stopped=true;clearTimeout(timer);if(alive())showProgress({percent:Number(progressBar.value),status:'failed',message:'Envio interrompido. '+e.message});throw e;}
    });
    const download=card('Descarregar e validar registros','Leia e confira os registros antes de gravar no SQL Server. A leitura não apaga dados do equipamento.');
    const downloadModule=node('select');downloadModule.name='downloadModule';
    const downloadModuleField=field('Módulo para descarga USB',downloadModule),downloadAssociation=node('p',undefined,'module-hint');
    download.append(downloadModuleField,downloadAssociation);
    function updateDownloadModule(){
      const modules=choices.modules??[],before=downloadModule.value;
      downloadModule.replaceChildren();const empty=node('option','Selecione o módulo conectado');empty.value='';downloadModule.append(empty);
      for(const m of modules){const option=node('option',(m.name??m.ModuleName)+' · '+(m.serial??m.NumSerie));option.value=String(m.id??m.IdModule);downloadModule.append(option);}
      const previous=modules.find(m=>String(m.id??m.IdModule)===before);
      downloadModule.value=modules.length===1?String(modules[0].id??modules[0].IdModule):previous?before:'';
      const usb=conn.settings?.transport==='USB',selected=modules.find(m=>String(m.id??m.IdModule)===downloadModule.value);
      downloadModuleField.hidden=!usb||modules.length<=1;
      downloadAssociation.textContent=!usb?'Série identificada automaticamente pelo equipamento.':selected?'Cadastro associado: '+(selected.name??selected.ModuleName)+' · '+(selected.serial??selected.NumSerie):modules.length?'Selecione o cadastro do módulo conectado.':'Nenhum módulo ativo cadastrado.';
    }
    downloadModule.addEventListener('change',()=>{downloadPreview=null;updateDownloadModule();syncDownloadCommit();});
    conn.onStateChange(updateDownloadModule);
    const comment=node('input');comment.type='text';comment.maxLength=255;download.append(field('Comentário da descarga',comment));
    function editDownload(data){
      if(!data.rows.length){
        result.replaceChildren();
        const dialog=node('dialog',undefined,'config-dialog module-empty-dialog'),title=node('h2','Nenhum registro no módulo'),message=node('p','A leitura foi concluída. O módulo não possui registros de execução para descarregar.'),close=button('Entendi',()=>{dialog.close();dialog.remove();});
        title.id='module-empty-title';message.id='module-empty-message';dialog.setAttribute('aria-labelledby',title.id);dialog.setAttribute('aria-describedby',message.id);
        dialog.append(icon('check','module-empty-icon'),title,message,node('p','Módulo '+(data.serial??'não informado')+' · 0 registros recebidos.','module-hint'),close);
        dialog.addEventListener('close',()=>dialog.remove());page.append(dialog);dialog.showModal();close.focus?.();return;
      }
      result.replaceChildren(node('h2','Conferência da descarga · '+data.rows.length+' registro(s)'));adjustmentFields=[];
      result.append(node('p','Módulo: '+(data.serial??'Não informado')+' · '+(data.transport??conn.settings.transport)+' · '+(data.target??conn.settings.target??'')+' · '+data.rows.length+' registro(s) recebido(s).'));
      if(data.containsTestRecords===true)result.append(node('p','TESTE — dados fictícios, sem lubrificação real. Baixe o relatório TESTE; a gravação no histórico e a conclusão da rota estão bloqueadas.','config-error'));
      if(data.message)result.append(node('p',data.message,'module-hint'));
      if(Array.isArray(data.records)){const details=node('details'),raw=node('pre');details.append(node('summary','Dados recebidos do módulo'));raw.textContent=JSON.stringify(data.records,null,2);details.append(raw);result.append(details);}

      if(data.unresolved>0)result.append(node('p',data.unresolved+' tag(s) sem correspondência. Corrija o cadastro e refaça a leitura antes de gravar.','config-error'));
      const wrap=node('div',undefined,'table-wrap'),table=node('table'),head=node('thead'),tr=node('tr'),body=node('tbody');for(const label of ['Ponto / tag','Quantidade / pressão','Anomalia','Ação corretiva','Comentário do registro'])tr.append(node('th',label));head.append(tr);
      for(const row of data.rows){const line=node('tr'),identity=node('td',row.name+' · '+row.tag),amount=node('td',row.quantity+' / '+row.pressure),errorCell=node('td'),error=node('select'),actionText=node('input'),rowComment=node('input');error.setAttribute('aria-label','Anomalia do registro '+row.index);actionText.setAttribute('aria-label','Ação corretiva do registro '+row.index);rowComment.setAttribute('aria-label','Comentário do registro '+row.index);error.addEventListener('change',syncDownloadCommit);error.name='error-'+row.index;actionText.name='action-'+row.index;rowComment.name='comment-'+row.index;actionText.maxLength=rowComment.maxLength=255;actionText.value=row.action??'';rowComment.value=row.comment??'';const empty=node('option','Selecione a anomalia');empty.value='-1';error.append(empty);for(const e of choices.errors){const option=node('option',e.name??e.ErrorMsg);option.value=String(e.id??e.IdError);error.append(option);}error.value=String(row.idError??-1);if(Number(row.type)!==1){error.disabled=actionText.disabled=true;error.dataset.denied=actionText.dataset.denied='true';errorCell.append(node('span',Number(row.type)===0?'Sem anomalia':'Sem ponto correspondente'));}else errorCell.append(error);const actionCell=node('td'),commentCell=node('td');actionCell.append(actionText);commentCell.append(rowComment);line.append(identity,amount,errorCell,actionCell,commentCell);body.append(line);adjustmentFields.push({index:row.index,error,action:actionText,comment:rowComment,anomaly:Number(row.type)===1});}
      table.append(head,body);wrap.append(table);result.append(wrap,node('p','Ajustes são aplicados somente a esta descarga. O cadastro de mensagens não é alterado.','module-hint'));
      result.setAttribute('tabindex','-1');result.scrollIntoView?.({behavior:'smooth',block:'start'});result.focus?.({preventScroll:true});
    }
    action(download,'Ler e conferir registros',downloadRights,async()=>{downloadPreview=null;adjustmentFields=[];await refreshChoices();if(!alive())return;const body={};if(conn.settings.transport==='USB'){
      const selected=(choices.modules??[]).find(m=>String(m.id??m.IdModule)===downloadModule.value);
      if(!selected)throw new Error('Selecione o cadastro do módulo conectado antes de ler a descarga.');
      const registeredSerial=String(selected.serial??selected.NumSerie??'').trim();
      if(!registeredSerial)throw new Error('O cadastro do módulo não possui série.');
      body.serial=registeredSerial;
    }const r=await api('/module/download/preview','POST',body);if(alive()){downloadPreview=r.token&&r.rows?.length?r:null;editDownload(r);}});
    downloadCommit=action(download,'Gravar registros validados',downloadRights,async()=>{if(!downloadPreview)throw new Error('Leia e confira os registros primeiro.');if(downloadPreview.containsTestRecords===true)throw new Error('Lote TESTE: use o download de teste, sem gravar no banco.');if(Number(downloadPreview.unresolved)>0||downloadPreview.unresolved?.length)throw new Error('Há registros sem correspondência. Resolva os cadastros antes de gravar.');const adjustments=adjustmentFields.map(f=>({index:f.index,idError:f.anomaly?Number(f.error.value):-1,action:f.anomaly?f.action.value:'',comment:f.comment.value}));if(adjustments.some(a=>adjustmentFields.find(f=>f.index===a.index).anomaly&&a.idError<0))throw new Error('Selecione a anomalia de cada registro com desvio antes de gravar.');const typed=confirmation(downloadPreview.confirmation||'GRAVAR DESCARGA NO BANCO');if(typed===null)return;const pending=downloadPreview;downloadPreview=null;const r=await api('/module/download/commit','POST',{version:pending.version,confirmation:typed,token:pending.token,comment:comment.value,adjustments});if(alive())output(result,r);});
    testReportDownload=action(download,'Baixar relatório TESTE',downloadRights,async()=>{
      if(downloadPreview?.containsTestRecords!==true||!downloadPreview.testReportHtml)throw new Error('Leia uma descarga com registros TESTE primeiro.');
      const url=URL.createObjectURL(new Blob([downloadPreview.testReportHtml],{type:'text/html;charset=utf-8'})),link=node('a');
      link.href=url;link.download='SLI-relatorio-TESTE-'+String(downloadPreview.serial??'modulo').replace(/[^0-9A-Za-z_-]/g,'')+'.html';
      document.body.append(link);link.click();link.remove();setTimeout(()=>URL.revokeObjectURL(url),1000);
    },false);
    const inspect=card('Consultar módulo','Consulte rotas ou leia uma tag pela conexão salva. Ações exclusivas Wi-Fi permanecem restritas a esse transporte.');
    action(inspect,'Consultar rotas do módulo','ModTranfert',async()=>{const r=await api('/module/read','POST',{action:'routes'});if(alive())output(result,r);});
    action(inspect,'Ler tag','ModDelTag',async()=>{expectedTag=null;const r=await api('/module/read','POST',{action:'tag'});if(alive()){expectedTag=r.expectedTag??r.tag??null;output(result,r);}});
    const clear=card('Tags e limpeza','Ações que apagam dados do módulo, com confirmação individual. Não há limpeza automática após a descarga.');
    const cleanupModule=node('select');cleanupModule.name='cleanupModule';
    const cleanupModuleField=field('Cadastro do módulo conectado por USB',cleanupModule),cleanupHint=node('p',undefined,'module-hint');clear.append(cleanupModuleField,cleanupHint);
    function updateCleanupModule(){
      const before=cleanupModule.value,modules=choices.modules??[];
      cleanupModule.replaceChildren();const empty=node('option','Selecione o módulo conectado');empty.value='';cleanupModule.append(empty);
      for(const m of modules){const option=node('option',(m.name??m.ModuleName)+' · '+(m.serial??m.NumSerie));option.value=String(m.serial??m.NumSerie??'');cleanupModule.append(option);}
      cleanupModule.value=modules.length===1?String(modules[0].serial??modules[0].NumSerie??''):modules.some(m=>String(m.serial??m.NumSerie)===before)?before:'';
      const usb=conn.settings?.transport==='USB';cleanupModuleField.hidden=!usb;
      cleanupHint.textContent=usb?'A série não é verificada fisicamente quando o firmware não a informa. Confira o cadastro selecionado. Limpar usuários exige Wi-Fi.':'A série será conferida no equipamento antes da limpeza.';
    }
    conn.onStateChange(updateCleanupModule);
    const cleanupEffects={
      'erase-tag':'A tag lida será apagada do módulo.',
      'clear-routes':'As rotas serão apagadas do módulo.',
      'clear-plant':'A planta e as rotas serão apagadas do módulo.',
      'clear-users':'Os usuários cadastrados no módulo serão apagados.'
    };
    const cleanupResult=node('div',undefined,'module-cleanup-result');cleanupResult.setAttribute('role','status');clear.append(cleanupResult);
    for(const [label,name,key,right] of [['Apagar tag','erase-tag','eraseTag','ModDelTag'],['Limpar rotas','clear-routes','clearRoutes','ModTranfert'],['Limpar planta','clear-plant','clearPlant','ModTranfert'],['Limpar usuários','clear-users','clearUsers','ModTranfert']]){
      const control=action(clear,label,right,async()=>{
        if(name==='erase-tag'&&!expectedTag)throw new Error('Leia a tag antes de apagar.');
        if(name==='clear-users'&&conn.settings.transport==='USB'){
          cleanupResult.replaceChildren(node('p','Limpar usuários exige conexão Wi-Fi: o firmware atual não oferece esse comando pela USB.','config-error'));return;
        }
        if(conn.settings.transport==='USB'&&!cleanupModule.value){cleanupResult.replaceChildren(node('p','Selecione o cadastro do módulo conectado antes de limpar.','config-error'));return;}
        const phrase=conn.settings.confirmations?.[key];
        if(!phrase)throw new Error('O servidor não forneceu a confirmação da operação. Atualize a conexão.');
        const target=conn.settings.transport==='USB'?'USB '+conn.settings.port:conn.settings.ip;
        if(!window.confirm(label+' em '+target+'?\n'+(conn.settings.transport==='USB'?'Cadastro associado: '+cleanupModule.value+' (série não verificada pela USB).\n':'')+cleanupEffects[name]+'\nDeseja continuar?'))return;
        const body={action:name,confirmation:phrase,connectionVersion:conn.settings.connectionVersion};
        if(conn.settings.transport==='USB')body.serial=cleanupModule.value;
        if(name==='erase-tag'){body.expectedTag=expectedTag;expectedTag=null;}
        cleanupResult.replaceChildren(node('p',label+': aguardando resposta do módulo…'));
        try{
          const r=await api('/module/action','POST',body);
          if(alive())output(cleanupResult,r);
        }catch(e){
          if(alive()){cleanupResult.replaceChildren(node('p',e.message,'config-error'));cleanupResult.scrollIntoView?.({behavior:'smooth',block:'nearest'});}
          throw e;
        }
      });
      if(name!=='erase-tag'&&!can('ConfigSite')){control.disabled=true;control.dataset.denied='true';}
    }
    const firmware=card('Firmware e reinício','As operações OTA utilizam Wi-Fi e confirmações explícitas, como no legado atual.');window.mintHardware?.attachMaintenance(firmware,conn,{alive,isBusy:()=>busy,setBusy:value=>{busy=value;actions.setAttribute('aria-busy',String(value));}});
    const reports=card('Relatórios de execução','Consulte os registros já validados no SQL Server. Este relatório de execução não substitui a impressão da rota planejada.');
    const reportSelect=node('select');reportSelect.name='executionReport';reports.append(field('Relatório salvo',reportSelect));let reportPage=0,reportTotal=0;const reportCount=node('p');reports.append(reportCount);
    const reportHost=node('section',undefined,'module-report');reportHost.hidden=true;page.append(reportHost);
    async function listReports(){const r=await api('/module/reports?skip='+reportPage*50+'&take=50');if(!alive())return;fill(reportSelect,r.items??[],'id',p=>'#'+p.id+' · '+String(p.date??'').slice(0,10)+' · '+(p.name??'Relatório'),'Selecione um relatório');reportTotal=r.total??r.items?.length??0;reportCount.textContent='Página '+(reportPage+1)+' · '+reportTotal+' relatório(s).';}
    action(reports,'Consultar relatórios','RappConsult',async()=>{reportPage=0;await listReports();},false);
    action(reports,'Página anterior','RappConsult',async()=>{if(reportPage>0){reportPage--;await listReports();}},false);
    action(reports,'Próxima página','RappConsult',async()=>{if((reportPage+1)*50<reportTotal){reportPage++;await listReports();}},false);
    function renderReport(data){const h=data.header??{};reportHost.replaceChildren(node('p','SLI · Sistema de Lubrificação Inteligente','eyebrow'),node('h2','Relatório de execução #'+h.id),node('p',(h.name??'')+' · '+String(h.date??'')),node('p',data.comment??h.comment??''));const counts=data.counts??{};reportHost.append(node('p','Total: '+(counts.total??h.points??data.rows?.length??0)+' · Normais: '+(counts.normal??0)+' · Anomalias: '+(counts.anomalies??0)+' · Não realizados: '+(counts.forgotten??0)));const wrap=node('div',undefined,'table-wrap'),table=node('table'),head=node('thead'),tr=node('tr'),body=node('tbody');for(const title of ['Linha / máquina / ponto','Lubrificador','Quantidade','Pressão','Duração','Anomalia / ação','Comentário'])tr.append(node('th',title));head.append(tr);for(const row of data.rows??[]){const line=node('tr');for(const value of [[row.machineName,row.componentName,row.pointName].filter(Boolean).join(' / '),row.LubricatorName,row.QtyInjected,row.PressMeasured,row.DureeGraissage,[row.errorName,row.CommentError,row.Remarque].filter(Boolean).join(' · '),row.Comment])line.append(node('td',String(value??'—')));body.append(line);}table.append(head,body);wrap.append(table);reportHost.append(wrap);reportHost.hidden=false;}
    action(reports,'Abrir relatório','RappConsult',async()=>{const id=Number(reportSelect.value);if(!Number.isInteger(id)||id<=0)throw new Error('Selecione um relatório salvo.');const data=await api('/module/reports/'+id);if(alive())renderReport(data);},false);
    action(reports,'Imprimir relatório','RappConsult',async()=>{if(reportHost.hidden)throw new Error('Abra um relatório antes de imprimir.');document.body.classList.add('module-report-print');try{window.print();}finally{document.body.classList.remove('module-report-print');}},false);
    // Presentation only: move the existing controls with their event handlers intact.
    const orderedCards=[transfer,download,clear,inspect,reports,firmware];
    for(const c of orderedCards){
      const [heading,...content]=Array.from(c.children),body=node('div',undefined,'module-card-body'),tools=node('div',undefined,'module-card-actions');
      const buttons=content.filter(el=>(el.tagName??el.tag)?.toLowerCase()==='button');
      body.append(...content.filter(el=>!buttons.includes(el)));
      if(buttons.length){tools.append(...buttons);body.append(tools);}
      if(c===transfer){
        transferDialog=node('dialog',undefined,'module-card module-transfer-dialog');transferDialog.setAttribute('aria-label','Carregar dados e rotas');
        const dialogHeading=node('header',undefined,'module-operation-heading'),workspace=node('div',undefined,'module-transfer-workspace'),context=node('div',undefined,'module-transfer-context'),pointsPanel=node('section',undefined,'module-transfer-points');
        const close=button('Voltar às operações',()=>{if(!busy)transferDialog.close();});dialogHeading.append(node('h2','Carregar dados e rotas'),close);
        transferResult=node('div',undefined,'module-transfer-feedback');transferResult.setAttribute('role','status');
        context.setAttribute('role','region');context.setAttribute('aria-label','Configuração da carga');context.append(dateField,calendarHost,planningField,planComment,lubricatorField,moduleField,associationHint);pointsPanel.append(search,selectionTools,count,totals,list,tools,transferProgress,transferResult);workspace.append(context,pointsPanel);transferDialog.append(dialogHeading,workspace);
        transferDialog.addEventListener('cancel',event=>{if(busy)event.preventDefault();});
        const open=button('Abrir carregamento',()=>{if(can(loadRights)){transferDialog.showModal();planningDate.focus?.();}});open.disabled=!can(loadRights);open.dataset.denied=String(!can(loadRights));
        body.replaceChildren(node('p','Selecione a data e o planejamento, confira a grade de pontos e prepare a carga, conforme o fluxo do legado.','module-operation-description'),open);
      }
      c.replaceChildren(heading,body);
    }
    actions.replaceChildren(...orderedCards.filter(card=>route==='module-reports'||card!==reports));actions.append(transferDialog);
    syncDownloadCommit();
    await conn.ready;
    if(can('ModTranfert')||can('ModLoadData')||can('ModDelTag')||can('ConfigSite')){try{await refreshChoices();}catch(e){if(alive())result.append(node('p',e.message,'config-error'));}}
    if(route==='module-reports'){conn.box.hidden=true;actions.dataset.reportsOnly='true';for(const child of orderedCards)child.hidden=child!==reports;try{if(can('RappConsult'))await listReports();}catch(e){if(alive())result.append(node('p',e.message,'config-error'));}}
  }
  window.mintModule={allowed,canOpen:(route,item)=>item?.id==='moduleToolStripMenuItem'||route==='module'||route==='module-reports',open,attachConnection:connection,decorateActionButton,icon,clear:()=>{generation++;$('module-page').replaceChildren();}};
})();
