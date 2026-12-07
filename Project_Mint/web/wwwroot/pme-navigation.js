'use strict';
window.mintPMENavigation=(()=>{
  const normal=s=>String(s||'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/\s+/g,' ').trim().toLowerCase();
  const valid=p=>p&&Number.isFinite(p.latitude)&&Math.abs(p.latitude)<=90&&Number.isFinite(p.longitude)&&Math.abs(p.longitude)<=180;
  function distance(a,b){if(!valid(a)||!valid(b))return null;const r=Math.PI/180,lat=(b.latitude-a.latitude)*r,lon=(b.longitude-a.longitude)*r,v=Math.sin(lat/2)**2+Math.cos(a.latitude*r)*Math.cos(b.latitude*r)*Math.sin(lon/2)**2;return 6371008.8*2*Math.atan2(Math.sqrt(Math.max(0,v)),Math.sqrt(Math.max(0,1-v)));}
  function groups(run){const result=[];for(const p of run?.points||[]){let g=result.find(g=>g.id===p.equipmentId);if(!g){g={id:p.equipmentId,name:p.equipment,area:p.area,points:[]};result.push(g);}g.points.push(p);}return result;}
  function build(run,references){
    const refs=references.filter(valid),pointMode=refs.some(p=>Number.isInteger(p.pointId))||(run?.pmePlan||[]).some(l=>l.pointId!=null),equipment=pointMode?(run?.points||[]).map(p=>({id:p.pointId,pointId:p.pointId,equipmentId:p.equipmentId,name:p.equipment+' / '+p.name,area:p.area,points:[p]})):groups(run),events=new Map();for(const e of run?.events||[])if(e.pointId!=null)events.set(e.pointId,e);
    const explicit=new Map((run?.pmePlan||[]).filter(l=>pointMode?l.pointId!=null:l.pointId==null).map(l=>[pointMode?l.pointId:l.equipmentId,l.pmeId]));
    const route=equipment.map(g=>{
      const matches=refs.filter(p=>pointMode?p.pointId===g.pointId&&p.equipmentId===g.equipmentId:normal(p.area)===normal(g.area)&&normal(p.equipment)===normal(g.name));
      const pme=explicit.has(g.id)?refs.find(p=>p.id===explicit.get(g.id)):matches.length===1?matches[0]:null;
      return {...g,pme:pme||null,done:g.points.every(p=>events.get(p.pointId)?.status==='done'),matchedExplicitly:explicit.has(g.id)};
    });
    const next=route.find(g=>!g.done)||null,planned=route.length>0;
    const display=planned?route.filter(g=>g.pme).map(g=>({...g.pme,state:g.done?'done':g===next?'next':'pending',order:route.indexOf(g)+1})):refs.slice().sort((a,b)=>String(a.createdAt||'').localeCompare(String(b.createdAt||''))||String(a.id).localeCompare(String(b.id))).map((p,i)=>({...p,state:'reference',order:i+1}));
    // Missing equipment GPS breaks the line: never draw a shortcut across an unmapped stop.
    const segments=[];let segment=[];for(const g of planned?route:display.map(p=>({pme:p}))){if(g.pme){segment.push(g.pme);}else{if(segment.length>1)segments.push(segment);segment=[];}}if(segment.length>1)segments.push(segment);
    const fresh=run?.locationSharing?.live===true&&valid(run.location)&&Number.isFinite(Date.parse(run.location.capturedAt))&&Date.now()-Date.parse(run.location.capturedAt)<90000&&Date.parse(run.location.capturedAt)<=Date.now()+10000;
    const target=next?.pme||null,meters=fresh&&target?distance(run.location,target):null;
    return {route,display,segments,next,target,meters,approach:fresh&&target?[run.location,target]:[],missing:route.filter(g=>!g.pme).length,total:route.length,done:route.filter(g=>g.done).length,planned,completed:planned&&!next,locationFresh:fresh};
  }
  function attach({host,alive,send,onChange=()=>{},focus=()=>{}}){
    const hud=node('section',undefined,'pme-navigation'),summary=node('strong'),details=node('span'),legend=node('small','Azul tracejado: ligação PME · Verde: percurso GPS · Linha reta de referência, não caminho transitável.'),actions=node('div',undefined,'pme-navigation-actions'),fit=node('button','Ver ligação PME','quiet'),edit=node('button','Vincular PMEs à rota','quiet');
    fit.type=edit.type='button';actions.append(fit,edit);hud.append(summary,details,legend,actions);host.append(hud);hud.hidden=true;let currentRun=null,currentRefs=[],dialog=null;
    fit.addEventListener('click',()=>focus());
    function showEditor(){
      if(!currentRun)return;const selectedId=currentRun.id;
      dialog?.remove();dialog=node('dialog',undefined,'pme-plan-dialog');const form=node('form'),heading=node('h2','Vincular PMEs à sequência da rota'),note=node('p','Selecione a referência de cada equipamento. A sequência segue os equipamentos da rota; os PMEs mudam de cor somente com registros válidos do módulo.'),fields=[],error=node('p'),confirm=node('input'),save=node('button','Salvar vínculos'),cancel=node('button','Cancelar','quiet');confirm.type='checkbox';confirm.required=true;cancel.type='button';save.type='submit';form.append(heading,note);
      const model=build(currentRun,currentRefs);for(const [i,g] of model.route.entries()){const label=node('label',(i+1)+'. '+g.area+' / '+g.name),select=node('select'),blank=node('option','Sem referência PME');blank.value='';select.append(blank);for(const p of currentRefs){const option=node('option',p.area+' / '+p.equipment+(p.point?' / '+p.point:''));option.value=p.id;select.append(option);}select.value=model.route.find(r=>r.id===g.id)?.pme?.id||'';fields.push({equipmentId:g.equipmentId||g.id,pointId:g.pointId,select});label.append(select);form.append(label);}
      const consent=node('label','Confirmei as referências e a sequência.');consent.append(confirm);error.setAttribute('role','alert');form.append(consent,error,cancel,save);dialog.append(form);document.body.append(dialog);dialog.showModal();cancel.addEventListener('click',()=>{dialog.close();dialog.remove();dialog=null;});
      form.addEventListener('submit',async e=>{e.preventDefault();if(save.disabled||!confirm.checked)return;if(currentRun?.id!==selectedId||!alive()){error.textContent='A rota mudou. Feche e reabra esta configuração.';return;}const links=fields.filter(f=>f.select.value).map(f=>({equipmentId:f.equipmentId,...(f.pointId?{pointId:f.pointId}:{}),pmeId:f.select.value}));if(new Set(links.map(l=>l.pmeId)).size!==links.length){error.textContent='Selecione um PME diferente para cada equipamento.';return;}save.disabled=cancel.disabled=true;try{const result=await send('/tracking/run/'+selectedId+'/pme-plan',{links,confirmed:true});if(alive()&&currentRun?.id===selectedId){currentRun=result;onChange(result);}dialog?.close();dialog?.remove();dialog=null;}catch(e){if(dialog){error.textContent=e.message;save.disabled=cancel.disabled=false;}}});
    }
    edit.addEventListener('click',showEditor);
    return {render(run,refs){currentRun=run;currentRefs=refs;const m=build(run,refs);hud.hidden=true;fit.disabled=!m.display.length;edit.hidden=!run||run.actor!==(state.session?.login||state.session?.username||state.session?.userName||'local');summary.textContent=m.completed?'Rota PME concluída':m.next?'Próximo: '+m.next.name:refs.length+' PME(s) · sequência de cadastro';details.textContent=m.next?(m.target?(m.meters==null?'Distância indisponível: GPS sem atualização.':(m.meters<1000?Math.round(m.meters)+' m':(m.meters/1000).toFixed(2)+' km')+' em linha reta · precisão GPS ±'+Math.round(run.location.accuracy||0)+' m'):'Este equipamento ainda não tem PME vinculado.')+(m.missing?' · '+m.missing+' equipamento(s) sem referência.':''):'Selecione uma rota para relacionar PMEs aos equipamentos e acompanhar a execução.';return m;},destroy(){dialog?.close();dialog?.remove();hud.remove();}};
  }
  return {build,distance,groups,attach};
})();
