'use strict';
window.mintPME=(()=>{
  function attach(host,{alive}){
    const launch=node('button','Cadastrar PME');launch.type='button';launch.className='pme-launch';host.append(launch);
    const panel=node('section',undefined,'pme-panel');panel.hidden=true;
    const form=node('form'),title=node('h2','Cadastrar PME'),note=node('p','Ponto–Mapa–Equipamento: selecione a área, o equipamento e o ponto já cadastrados na Planta. Ao capturar, a posição atual será salva como referência visível no mapa do computador. Isso não inicia coleta nem conclui pontos da rota.'),area=node('select'),equipment=node('select'),point=node('select');
    area.name='pmeArea';equipment.name='pmeEquipment';point.name='pmePoint';area.required=equipment.required=point.required=true;
    const label=(text,input)=>{const e=node('label',text);e.append(input);return e;};
    const capture=node('button','Capturar localização');capture.type='button';const save=node('button','Confirmar PME');save.type='submit';save.disabled=true;const cancel=node('button','Voltar','quiet');cancel.type='button';
    const status=node('p',undefined,'pme-status');status.setAttribute('role','status');status.setAttribute('aria-live','polite');
    const actions=node('div',undefined,'pme-actions');actions.append(capture,save,cancel);form.append(title,note,label('Área da Planta',area),label('Equipamento',equipment),label('Ponto de lubrificação',point),status,actions);panel.append(form);host.append(panel);
    const registered=node('section',undefined,'pme-registered'),heading=node('h3','PMEs cadastrados'),search=node('input'),refresh=node('button','Atualizar cadastros','quiet'),list=node('div'),listStatus=node('p');
    search.type='search';search.placeholder='Pesquisar área ou equipamento';search.setAttribute('aria-label','Pesquisar PMEs cadastrados');refresh.type='button';listStatus.setAttribute('role','status');registered.append(heading,search,refresh,listStatus,list);panel.prepend(registered);
    let position=null,pending=false,revision=0,id=null,rows=[],loading=false,plant=[],plantReady=false,autoSave=false;
    const normal=value=>String(value||'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/\s+/g,' ').trim().toLocaleLowerCase('pt-BR');
    const duplicate=()=>point.value&&rows.some(r=>String(r.pointId)===point.value);
    function draw(){list.replaceChildren();const query=normal(search.value),visible=rows.filter(r=>normal(r.area+' '+r.equipment+' '+(r.point||'')).includes(query));listStatus.textContent=rows.length+' PME(s) cadastrado(s) · '+visible.length+' encontrado(s).';for(const r of visible){const item=node('article',undefined,'pme-existing');item.append(node('strong',r.area),node('span',r.equipment+(r.point?' / '+r.point:' · cadastro antigo sem ponto vinculado')),node('small','Precisão GPS: ±'+Math.round(r.accuracy)+' m'));list.append(item);}if(!visible.length)list.append(node('p',rows.length?'Nenhum cadastro corresponde à pesquisa.':'Nenhum PME cadastrado nesta fonte de dados.'));}
    function options(select,items,placeholder,selected=''){
      select.replaceChildren();const empty=node('option',placeholder);empty.value='';select.append(empty);for(const [id,name] of items){const option=node('option',name+' · ID '+id);option.value=String(id);select.append(option);}select.value=items.some(([id])=>String(id)===selected)?selected:'';select.disabled=!items.length||!plantReady;
    }
    function cascade(level=0){
      if(level===0){const seen=new Map();for(const p of plant)seen.set(p.areaId,p.area);options(area,[...seen],'Selecione a área',area.value);}
      if(level<=1){const seen=new Map();for(const p of plant.filter(p=>String(p.areaId)===area.value))seen.set(p.equipmentId,p.equipment);options(equipment,[...seen],'Selecione o equipamento',equipment.value);}
      options(point,plant.filter(p=>String(p.areaId)===area.value&&String(p.equipmentId)===equipment.value).map(p=>[p.pointId,p.point+(rows.some(r=>r.pointId===p.pointId)?' · já possui PME':'')]),'Selecione o ponto',point.value);
      save.disabled=pending||duplicate()||!point.value||!plantReady;
    }
    async function load(){if(loading)return;loading=true;refresh.disabled=true;listStatus.textContent='Carregando cadastros e Planta…';try{const [result,structure]=await Promise.all([api('/tracking/pmes'),api('/tracking/pme-plant')]);if(available()){rows=result.items||[];plant=structure.items||[];plantReady=true;draw();cascade();if(!plant.length)status.textContent='Nenhum ponto ativo disponível na Planta. Cadastre a estrutura no computador.';}}catch(e){if(available()){plantReady=false;area.disabled=equipment.disabled=point.disabled=save.disabled=true;listStatus.textContent='Não foi possível consultar os cadastros e a Planta: '+e.message;}}finally{loading=false;refresh.disabled=false;}}
    search.addEventListener('input',draw);refresh.addEventListener('click',load);
    function changed(){revision++;position=null;id=null;autoSave=false;save.disabled=!point.value||duplicate()||!plantReady;capture.disabled=false;pending=false;status.textContent=duplicate()?'Este ponto já possui PME. Consulte a lista acima.':'Seleção alterada. Capture a posição deste ponto para confirmar.';}
    area.addEventListener('change',()=>{equipment.value=point.value='';cascade(1);changed();});
    equipment.addEventListener('change',()=>{point.value='';cascade(2);changed();});
    point.addEventListener('change',changed);
    function available(){return alive()&&panel.isConnected;}
    function reset(){revision++;position=null;id=null;autoSave=false;save.disabled=true;capture.disabled=false;pending=false;}
    launch.addEventListener('click',()=>{reset();panel.hidden=false;status.textContent='';host.setAttribute('data-pme','true');load();area.focus();});
    cancel.addEventListener('click',()=>{reset();panel.hidden=true;host.removeAttribute('data-pme');launch.focus();});
    capture.addEventListener('click',()=>{
      if(pending||!available())return;if(!plantReady||!point.value){status.textContent='Selecione área, equipamento e ponto da Planta.';return;}if(duplicate()){status.textContent='Este ponto já possui PME. Consulte a lista acima.';return;}
      if(!window.isSecureContext||!navigator.geolocation){status.textContent='Abra o SLI por HTTPS e habilite a localização do telefone.';return;}
      position=null;save.disabled=true;capture.disabled=true;pending=true;const ticket=++revision;status.textContent='Obtendo a posição atual. Autorize o GPS do navegador.';
      navigator.geolocation.getCurrentPosition(p=>{
        if(!available()||ticket!==revision)return;pending=false;capture.disabled=false;
        const value={latitude:p.coords.latitude,longitude:p.coords.longitude,accuracy:p.coords.accuracy,capturedAt:new Date(p.timestamp).toISOString()};
        if(!Number.isFinite(value.latitude)||Math.abs(value.latitude)>90||!Number.isFinite(value.longitude)||Math.abs(value.longitude)>180||!Number.isFinite(value.accuracy)||value.accuracy>100||value.accuracy<0||Math.abs(Date.now()-p.timestamp)>90000){autoSave=false;cascade();status.textContent='GPS sem precisão suficiente ou desatualizado. Vá até o equipamento e capture novamente (até 100 m de margem).';return;}
        position=value;id=crypto.randomUUID();save.disabled=duplicate();status.textContent=duplicate()?'Já cadastrado: este ponto da Planta já possui um PME.':'Posição capturada · margem aproximada de ±'+Math.round(value.accuracy)+' m. Confira o ponto selecionado e toque em Confirmar PME.';if(autoSave){autoSave=false;form.requestSubmit();}
      },e=>{if(!available()||ticket!==revision)return;pending=false;autoSave=false;capture.disabled=false;cascade();status.textContent=e.code===1?'Localização negada. Autorize o GPS e tente novamente.':'Não foi possível obter a posição atual. Tente novamente.';},{enableHighAccuracy:true,maximumAge:0,timeout:20000});
    });
    form.addEventListener('submit',async event=>{
      event.preventDefault();if(pending||!available())return;if(!position){autoSave=true;capture.click();return;}
      if(Date.now()-Date.parse(position.capturedAt)>90000){status.textContent='Posição expirada. Capture novamente antes de salvar.';save.disabled=true;return;}
      if(!plantReady||!area.value||!equipment.value||!point.value){status.textContent='Selecione área, equipamento e ponto da Planta.';return;}
      if(duplicate()){status.textContent='Já cadastrado: este ponto da Planta já possui um PME.';save.disabled=true;return;}
      pending=true;save.disabled=capture.disabled=cancel.disabled=area.disabled=equipment.disabled=point.disabled=true;status.textContent='Salvando PME…';
      const ticket=revision;
      try{const deviceId=localStorage.getItem('sli-tracking-device');await api('/tracking/pmes','POST',{id,deviceId,pointId:Number(point.value),locationConsent:true,location:position});if(available()&&ticket===revision){status.textContent='PME cadastrado. Referência disponível no mapa do computador.';position=null;point.value='';await load();}}
      catch(e){if(available()&&ticket===revision){status.textContent='PME não confirmado: '+e.message+' Tente novamente; nenhum ponto será duplicado.';save.disabled=false;}}
      finally{pending=false;if(available()){capture.disabled=cancel.disabled=false;cascade();}}
    });
  }
  return {attach};
})();
