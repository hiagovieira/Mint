'use strict';
window.mintTrackingGeo=(()=>{
  const isPhone=()=>navigator.userAgentData?.mobile===true||/Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent||'')||/Mac/i.test(navigator.platform||'')&&navigator.maxTouchPoints>1;
  function validPosition(p){return p&&Number.isFinite(p.latitude)&&Math.abs(p.latitude)<=90&&Number.isFinite(p.longitude)&&Math.abs(p.longitude)<=180&&Number.isFinite(p.accuracy)&&p.accuracy>=0&&p.accuracy<=100000&&Number.isFinite(Date.parse(p.capturedAt))&&Date.now()-Date.parse(p.capturedAt)<90000&&Date.parse(p.capturedAt)<=Date.now()+10000;}
  function create({host,routePanel,alive,onBlocked=()=>{},onAccess=()=>{},send}){
    const required=isPhone(),section=node('section',undefined,'tracking-geo'),gate=node('div',undefined,'tracking-geo-gate'),status=node('p',required?'Autorize a localização para abrir a rota neste telefone.':'Aguardando localização compartilhada pelo telefone.','tracking-geo-status');status.setAttribute('role','status');
    const authorize=node('button','Compartilhar localização e abrir rota'),end=node('button','Interromper compartilhamento','quiet'),center=node('button','Centralizar no telefone','quiet'),mapHost=node('div',undefined,'tracking-geo-map'),coordinates=node('p',undefined,'tracking-note');mapHost.setAttribute('aria-label','Mapa da localização compartilhada do telefone');mapHost.hidden=true;end.hidden=true;center.disabled=true;
    const showAll=node('button','Ver todos os telefones','quiet');showAll.type='button';showAll.disabled=true;showAll.hidden=required;
    authorize.type=end.type=center.type='button';
    const gateStatus=node('p',undefined,'tracking-geo-result');gateStatus.setAttribute('role','alert');gateStatus.hidden=true;
    const diagnostics=node('details',undefined,'tracking-geo-diagnostics'),diagnosticText=node('p');diagnostics.append(node('summary','Diagnóstico da localização'),diagnosticText);
    section.append(node('h3','Localização do telefone'),status,gate,mapHost);
    if(routePanel)section.append(routePanel);
    section.append(coordinates);
    gate.append(node('p','Ao aceitar, sua posição, precisão e horário serão enviados ao servidor desta rota e vistos pelos usuários autorizados no computador. O percurso ficará no histórico deste acompanhamento. Você pode interromper a qualquer momento.'),authorize,gateStatus,diagnostics);
    if(!required)gate.hidden=true;
    const toolbar=node('div',undefined,'tracking-geo-toolbar');toolbar.append(center,showAll,end);section.append(toolbar,node('p','Marcador: telefone · Círculo: margem de precisão · Linha verde: percurso recebido. GPS não comprova a posição de cada equipamento nem conclui pontos de lubrificação. Em ambientes internos, a precisão pode diminuir.','tracking-note'),node('p','Mapa: OpenStreetMap. O provedor recebe solicitações da região exibida. Sem internet, o mapa de fundo pode não carregar. Mantenha a tela aberta; ao sair dela, o compartilhamento será pausado.','tracking-note'));host.append(section);
    let destroyed=false,admitted=!required,watch=null,interval=null,permission=null,position=null,link=null,sending=false,lastSent=0,requesting=false,accessResolve=null,map=null,marker=null,radius=null,trail=null,fleetLayer=null,follow=true,remote=null,watchEpoch=0,firstDeadline=0,deferredPosition=null,starting=false,lastError='',permissionState='não consultada';
    const current=()=>!destroyed&&alive();
    let fleetPoints=[];
    function policyAllows(){try{const p=document.permissionsPolicy||document.featurePolicy;return p?.allowsFeature?p.allowsFeature('geolocation'):null;}catch{return null;}}
    function diagnose(){const origin=typeof location==='object'?location.origin:'endereço não informado',policy=policyAllows();let embedded=false;try{embedded=window.top!==undefined&&window.top!==window.self;}catch{embedded=true;}diagnosticText.textContent='SLI GPS v7 · '+origin+' · Contexto seguro: '+(window.isSecureContext===true?'sim':window.isSecureContext===false?'não':'não informado')+' · API de localização: '+(navigator.geolocation?'disponível':'indisponível')+' · Permissão consultada: '+permissionState+' · Política da página: '+(policy===true?'permitida':policy===false?'bloqueada':'não informada')+' · Página incorporada: '+(embedded?'sim':'não')+' · Navegador: '+(/CriOS/.test(navigator.userAgent||'')?'Chrome no iOS':/FxiOS/.test(navigator.userAgent||'')?'Firefox no iOS':/iPhone|iPad|iPod/.test(navigator.userAgent||'')?'iOS':/Android/.test(navigator.userAgent||'')?'Android':'outro')+(lastError?' · Erro da API: '+lastError:'');}
    diagnose();
    function ensureMap(){
      if(!current()||!admitted)return false;
      mapHost.hidden=false;
      if(!window.L){status.textContent='Mapa indisponível. A posição continua disponível nas coordenadas quando recebida.';return false;}
      if(!map){
        // Overview only: this center is not a phone or equipment position.
        map=window.L.map(mapHost,{scrollWheelZoom:false}).setView([-14.235,-51.9253],4);map.attributionControl.setPrefix(false);
        window.L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png',{maxZoom:19,referrerPolicy:'origin',attribution:'&copy; <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noopener noreferrer">OpenStreetMap</a> contributors'}).on('tileerror',()=>{if(current())status.textContent='O fundo do mapa não carregou. Verifique a internet. Coordenadas e sincronização continuam disponíveis.';}).addTo(map);
        map.on('dragstart',()=>follow=false);
      }
      map.invalidateSize();return true;
    }
    function clearLocation(){
      if(map){if(marker)map.removeLayer(marker);if(radius)map.removeLayer(radius);if(trail)map.removeLayer(trail);}
      marker=radius=trail=null;remote=null;fleetLayer?.clearLayers();coordinates.textContent='';center.disabled=true;
    }
    function paint(p,live,history=[],local=false){
      if(!current()||!admitted||!p)return;remote=p;center.disabled=false;
      coordinates.textContent=p.latitude.toFixed(6)+', '+p.longitude.toFixed(6)+' · Precisão aproximada: ±'+Math.round(p.accuracy)+' m · '+(local?'GPS deste telefone: ':'Última posição: ')+new Date(p.capturedAt).toLocaleString('pt-BR');
      if(!ensureMap())return;
      const latlng=[p.latitude,p.longitude];
      if(!marker){
        radius=window.L.circle(latlng,{radius:p.accuracy,color:'#087bc1',weight:1,fillOpacity:0.08}).addTo(map);
        marker=window.L.circleMarker(latlng,{radius:9,color:'#fff',weight:3,fillOpacity:1,fillColor:'#087bc1'}).addTo(map);
        trail=window.L.polyline([],{color:'#00a876',weight:4,opacity:0.8}).addTo(map);
        if(follow)map.setView(latlng,17);
      }
      marker.setLatLng(latlng).setStyle({fillColor:live?'#087bc1':'#8191a0'});radius.setLatLng(latlng).setRadius(p.accuracy);
      trail.setLatLngs(history.filter(p=>Number.isFinite(p.latitude)&&Number.isFinite(p.longitude)).map(p=>[p.latitude,p.longitude]));
      if(follow)map.panTo(latlng,{animate:false});map.invalidateSize();
    }
    function stopRemote(){const old=link;link=null;if(old)send('/tracking/run/'+old.id+'/location/stop',{deviceId:old.deviceId}).catch(()=>{});}
    function endWatch(){watchEpoch++;if(watch!==null)navigator.geolocation?.clearWatch(watch);watch=null;clearInterval(interval);interval=null;requesting=false;starting=false;position=null;deferredPosition=null;firstDeadline=0;if(permission)permission.onchange=null;permission=null;}
    function block(message){if(!current())return;diagnose();endWatch();stopRemote();admitted=!required;gate.hidden=false;authorize.disabled=false;authorize.textContent='Compartilhar localização e abrir rota';authorize.setAttribute('aria-busy','false');end.hidden=true;status.textContent=gateStatus.textContent=message;gateStatus.hidden=false;diagnostics.open=true;if(required){mapHost.hidden=true;coordinates.textContent='';center.disabled=true;onBlocked();}}
    async function transmit(){
      if(!current()||document.hidden||!admitted||!link||!position||sending||Date.now()-lastSent<5000)return;
      if(!validPosition(position)){block('GPS desatualizado. Compartilhe uma nova localização para continuar.');return;}
      const selected=link;sending=true;lastSent=Date.now();try{
        const data=await send('/tracking/run/'+selected.id+'/location',{deviceId:selected.deviceId,locationConsent:true,location:position});
        if(current()&&link===selected){status.textContent='Localização compartilhada com o servidor · '+new Date().toLocaleTimeString('pt-BR');paint(data.location,data.locationSharing?.live,data.locationTrail,true);}
      }catch(e){if(current()&&link===selected){if(/vínculo.*revogado|sem vínculo/.test(e.message))block('Vínculo do telefone revogado. Entre novamente com o número gerado no computador.');else status.textContent='Localização ainda não sincronizada: '+e.message;}}finally{sending=false;}
    }
    function received(p,epoch){
      if(!current()||epoch!==watchEpoch)return;
      // Native permission dialogs can temporarily hide the document. Do not
      // cancel that initial authorization, and never unlock/upload while hidden.
      if(document.hidden&&!admitted){deferredPosition=p;return;}
      if(!p?.coords||!Number.isFinite(p.timestamp)){block('O navegador retornou uma posição inválida. Ative a localização e tente novamente.');return;}
      const sample={latitude:p.coords.latitude,longitude:p.coords.longitude,accuracy:p.coords.accuracy,capturedAt:new Date(p.timestamp).toISOString()};
      if(!validPosition(sample)){block('O telefone não forneceu uma posição atual válida. Ative o GPS e tente novamente.');return;}
      if(position&&Date.parse(sample.capturedAt)<Date.parse(position.capturedAt))return;
      position=sample;firstDeadline=0;deferredPosition=null;starting=false;admitted=true;
      if(watch===null){try{watch=navigator.geolocation.watchPosition(p=>received(p,epoch),e=>failed(e,epoch),{enableHighAccuracy:true,maximumAge:10000,timeout:20000});}catch{block('A posição inicial foi recebida, mas este navegador não iniciou o acompanhamento contínuo. Abra o link diretamente no Safari.');return;}}
      gate.hidden=true;end.hidden=false;authorize.disabled=false;authorize.textContent='Compartilhar localização e abrir rota';authorize.setAttribute('aria-busy','false');gateStatus.hidden=true;status.textContent=link?'GPS ativo. Sincronizando com a rota.':'Localização autorizada. Conecte o módulo para compartilhar nesta rota.';onAccess();accessResolve?.(true);accessResolve=null;
      try{paint(sample,true,[],true);}catch{map?.remove();map=null;marker=radius=trail=null;status.textContent='Localização autorizada; o mapa não carregou. A rota foi liberada e as coordenadas continuam disponíveis.';}
      transmit();
    }
    function failed(error,epoch){if(!current()||epoch!==watchEpoch)return;lastError=String(error.code||'desconhecido')+' '+String(error.message||'sem descrição').slice(0,300);block(error.code===1?/iPhone|iPad|iPod/.test(navigator.userAgent||'')?'O iPhone recusou a localização. Confira Ajustes → Privacidade e Segurança → Serviços de Localização → Sites do Safari e a permissão deste site no Safari. Abra o link diretamente no Safari, não dentro de outro aplicativo.':'Localização recusada ou revogada. A rota está bloqueada neste telefone. Permita a localização nas configurações do navegador e tente novamente.':error.code===3?'O GPS não respondeu a tempo. Ative a localização e tente novamente.':'Localização indisponível. Ative o GPS do telefone e tente novamente.');}
    function requestFresh(epoch){if(requesting||!current()||document.hidden)return;requesting=true;navigator.geolocation.getCurrentPosition(p=>{requesting=false;received(p,epoch);},e=>{requesting=false;failed(e,epoch);},{enableHighAccuracy:true,maximumAge:0,timeout:20000});}
    async function begin(){
      if(!current()){gateStatus.hidden=false;gateStatus.textContent='Esta tela ficou desatualizada. Atualize a página e abra Rota em campo novamente.';return;}
      lastError='';permissionState='não consultada';
      gateStatus.hidden=false;gateStatus.textContent='Botão acionado. Verificando acesso à localização…';diagnose();
      if(window.isSecureContext===false){block('GPS bloqueado pelo endereço sem HTTPS. Abra o SLI em um endereço HTTPS válido. Acessar por HTTP/IP da rede no telefone não libera a localização.');return;}
      if(typeof navigator.geolocation?.getCurrentPosition!=='function'||typeof navigator.geolocation?.watchPosition!=='function'){block('Este navegador não disponibiliza localização. Use um navegador compatível e habilite o GPS.');return;}
      if(policyAllows()===false){block('A página ou janela incorporada está bloqueando a localização. Abra o endereço do SLI diretamente no Chrome ou Safari.');return;}
      endWatch();const epoch=watchEpoch;starting=true;authorize.disabled=true;authorize.textContent='Solicitando localização…';authorize.setAttribute('aria-busy','true');status.textContent=gateStatus.textContent='Aguardando sua autorização e a primeira posição do GPS. Toque em Permitir no navegador. Se não houver resposta em 45 segundos, o diagnóstico será exibido.';firstDeadline=Date.now()+45000;
      try{navigator.geolocation.getCurrentPosition(p=>received(p,epoch),e=>failed(e,epoch),{enableHighAccuracy:false,maximumAge:0,timeout:30000});
        interval=setInterval(()=>{if(!current()||document.hidden)return;if(firstDeadline&&Date.now()>firstDeadline){block('O navegador não respondeu à solicitação de localização. Verifique a permissão de Localização deste site e do navegador no telefone. Se estiver em um aplicativo, abra o link diretamente no Chrome ou Safari.');return;}if(position&&Date.now()-Date.parse(position.capturedAt)>60000){block('GPS sem atualização há mais de um minuto. Autorize novamente para continuar.');return;}if(position&&Date.now()-Date.parse(position.capturedAt)>20000)requestFresh(epoch);transmit();},5000);
      }catch(e){failed({code:2},epoch);}
      // Permissions.query is optional. An unsupported descriptor must never
      // cancel the geolocation request that the user has just authorized.
      if(navigator.permissions?.query&&current()&&epoch===watchEpoch){try{const p=await navigator.permissions.query({name:'geolocation'});if(!current()||epoch!==watchEpoch)return;permission=p;permissionState=p.state;diagnose();p.onchange=()=>{permissionState=p.state;diagnose();if(p.state==='denied'&&admitted)block('Compartilhamento de localização interrompido nas permissões do navegador.');};}catch{if(current()&&epoch===watchEpoch){permissionState='consulta indisponível; aguardando resposta do GPS';diagnose();}}}
    }
    authorize.addEventListener('click',begin);end.addEventListener('click',()=>block('Compartilhamento interrompido por você. Autorize novamente para abrir a rota.'));
    center.addEventListener('click',()=>{if(map&&remote){follow=true;map.setView([remote.latitude,remote.longitude],17);}});
    showAll.addEventListener('click',()=>{if(map&&fleetPoints.length){follow=false;map.fitBounds(fleetPoints,{padding:[30,30],maxZoom:17});}});
    function visibility(){if(!current()||watch===null&&!starting)return;if(document.hidden){if(!admitted&&!position&&!link)return;block('Tela em segundo plano: localização e coleta pausadas. Ao retornar, compartilhe a localização novamente.');}else if(deferredPosition){const p=deferredPosition;deferredPosition=null;received(p,watchEpoch);}else if(admitted)requestFresh(watchEpoch);}
    document.addEventListener('visibilitychange',visibility);
    return {
      required,
      enter:()=>{if(!required){ensureMap();return Promise.resolve(true);}return new Promise(resolve=>accessResolve=resolve);},
      sample:()=>admitted&&position&&validPosition(position)?{locationConsent:true,location:{...position}}:null,
      ready:()=>!required||admitted&&position&&validPosition(position),
      link(id,deviceId){if(link?.id===id&&link?.deviceId===deviceId){transmit();return;}stopRemote();if(required&&admitted&&position){link={id,deviceId};lastSent=0;transmit();}},
      unlink:stopRemote,
      render(run){if(!current()||required&&!admitted)return;if(run?.location){const live=run.locationSharing?.live===true;status.textContent=live?'Telefone compartilhando localização · '+(run.location.deviceName||'Coletor'):run.locationSharing?.active?'Última posição conhecida — sem atualização recente.':'Compartilhamento interrompido — exibindo a última posição conhecida.';paint(run.location,live,run.locationTrail||[]);}else if(!position){clearLocation();ensureMap();status.textContent='Mapa disponível. Aguardando localização compartilhada pelo telefone para mostrar o marcador e o percurso.';}},
      renderFleet(rows,selected,onSelect){
        if(required||!current())return;
        const located=rows.filter(r=>r.location&&Number.isFinite(r.location.latitude)&&Number.isFinite(r.location.longitude));
        fleetPoints=located.map(r=>[r.location.latitude,r.location.longitude]);showAll.disabled=!fleetPoints.length;
        if(!located.length){clearLocation();if(ensureMap())map.setView([-14.235,-51.9253],4);follow=true;status.textContent='Nenhum telefone com localização recebida nesta área. O mapa será atualizado quando o telefone compartilhar o GPS.';return;}
        const selectedRow=located.find(r=>r.id===selected),focus=selectedRow||located[0];
        if(!window.L){paint(focus.location,focus.locationSharing?.live===true,[]);return;}
        if(!map||!marker||!selectedRow){paint(focus.location,focus.locationSharing?.live===true,[]);status.textContent=selectedRow?'Telefone do módulo '+focus.serial:'Mapa geral dos telefones · selecione um módulo para ver seus pontos.';}
        if(!window.L.layerGroup)return;
        if(!fleetLayer)fleetLayer=window.L.layerGroup().addTo(map);fleetLayer.clearLayers();
        for(const r of located){
          const label=node('span',(r.areaName?'Área '+r.areaName+' · ':'')+'Módulo '+r.serial+' · '+(r.collector?.name||'Telefone')+' · '+(r.locationSharing?.live?'Compartilhando':'Última posição conhecida'));
          if(r.id===focus.id){marker.bindTooltip?.(label);continue;}
          window.L.circleMarker([r.location.latitude,r.location.longitude],{radius:8,color:'#fff',weight:2,fillOpacity:1,fillColor:r.locationSharing?.live?'#00a876':'#8191a0'}).bindTooltip(label).on('click',()=>onSelect(r.id)).addTo(fleetLayer);
        }
      },
      destroy(){if(destroyed)return;endWatch();stopRemote();destroyed=true;permission&&(permission.onchange=null);document.removeEventListener('visibilitychange',visibility);map?.remove();map=null;accessResolve?.(false);accessResolve=null;}
    };
  }
  return {create,isPhone,validPosition};
})();
