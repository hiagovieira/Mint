'use strict';
// Isolated browser-only driver of the actual SLI route renderer.
// No API calls, device commands, local storage or production record writes.
function node(tag,text,cls){const el=document.createElement(tag);if(text!==undefined)el.textContent=text;if(cls)el.className=cls;return el;}
window.mintRouteSimulation=(()=>{
  const names=['MACACO MEC/JACK DS EN','MACACO MEC/JACK DS SA','MACACO MEC/JACK WS EN','MACACO MEC/JACK WS SA'];
  const ids=[5,7,6,8],target=60;
  let run,index=0,quantity=0,phase='ready',speed=10,startedAt=null,pointStarted=null,elapsed=0,pointElapsed=0,lastTick=0,lastDraw=0,timer=null,host;
  const $=id=>document.getElementById(id),iso=()=>new Date().toISOString();
  function timing(seconds,complete=false){return {classification:'simulation',seconds,startedAt:startedAt,completedAt:complete?iso():null,source:'simulation: cronômetro didático; sem valor operacional'};}
  function current(){return run.points[index]||null;}
  function telemetry(){const p=current(),active=(phase==='injecting'||phase==='paused')&&!!p,now=iso();run.lastCollectedAt=now;run.collector.lastSeenAt=now;
    run.moduleStatus={supported:true,fresh:true,pointIdentitySupported:true,pointMatch:active?'matched':'none',applicationActive:active,flowDetected:phase==='injecting',state:phase==='injecting'?'lubricating':'idle',userIdentified:true,userName:'Lucas (simulado)',activePoint:active?{pointId:p.pointId}:null,collectedAt:now,source:'simulation-only'};
    run.lubricator='Lucas (simulado)';run.performingLubrication=phase==='injecting';
    const points={};for(const item of run.points){const e=run.events.find(e=>e.pointId===item.pointId);points[item.pointId]=e?timing(e.simulatedSeconds,true):item===p?timing(pointElapsed):{classification:'unavailable',seconds:null,reason:'Ponto ainda não iniciado na simulação.'};}
    run.timing={serverNow:now,route:timing(elapsed,phase==='complete'),areas:{'component:7':timing(elapsed,phase==='complete')},points,averagePointSeconds:run.events.length?run.events.reduce((s,e)=>s+e.simulatedSeconds,0)/run.events.length:null,completedWithDuration:run.events.length};
  }
  function draw(){if(!host)return;telemetry();window.mintTracking.drawLiveRoute(host,run);const p=current();$('simulation-point').textContent=p?.name||'Todos os pontos simulados foram concluídos';$('simulation-dose').value=quantity;$('simulation-quantity').textContent=quantity.toFixed(1).replace('.',',')+' / '+target+' g';
    $('simulation-start').disabled=phase==='injecting'||phase==='complete';$('simulation-start').textContent=phase==='paused'?'Retomar injeção simulada':'Injetar graxa (simulado)';$('simulation-pause').disabled=phase!=='injecting';$('simulation-finish').disabled=phase!=='injecting'&&phase!=='paused';
    const consoleElement=$('simulation-status').parentElement;consoleElement.classList.toggle('is-injecting',phase==='injecting');
    $('simulation-status').textContent=phase==='injecting'?'SIMULAÇÃO: Lucas está injetando graxa em '+p.name+'.':phase==='paused'?'SIMULAÇÃO: fluxo pausado. O ponto continua identificado e não foi concluído.':phase==='complete'?'SIMULAÇÃO concluída: 4 pontos finalizados. Nenhum registro real foi criado.':run.events.length?'SIMULAÇÃO: '+run.events.at(-1).name+' concluído. Próximo: '+p.name+'.':'SIMULAÇÃO pronta. Clique em “Injetar graxa” para ver o ponto em execução.';
    lastDraw=Date.now();
  }
  function start(){if(!current()||phase==='injecting')return;startedAt??=iso();pointStarted??=iso();run.baseline??=iso();phase='injecting';lastTick=Date.now();draw();}
  function pauseFlow(){if(phase!=='injecting')return;phase='paused';draw();}
  function finish(){if(phase!=='injecting'&&phase!=='paused')return;const p=current();quantity=target;run.events.push({pointId:p.pointId,name:p.name,status:'done',receivedAt:iso(),quantity:target,operator:'Lucas (simulado)',simulated:true,simulatedSeconds:pointElapsed});index++;phase=index>=run.points.length?'complete':'ready';pointStarted=null;pointElapsed=0;quantity=phase==='complete'?target:0;draw();}
  function step(seconds){if(!Number.isFinite(seconds)||seconds<0)return;if(phase==='injecting'){elapsed+=seconds;pointElapsed+=seconds;quantity=Math.min(target,quantity+speed*seconds);if(quantity>=target){finish();return;}}draw();}
  function reset(){index=0;quantity=0;phase='ready';startedAt=null;pointStarted=null;elapsed=0;pointElapsed=0;lastTick=Date.now();
    run={id:'simulation-only',name:'Demonstração de injeção de graxa',serial:'SIMULADO',collectionActive:true,collector:{name:'Coletor simulado',operatorName:'Demonstração',online:true,lastSeenAt:iso()},points:names.map((name,i)=>({pointId:ids[i],name,equipmentId:7,equipment:'DESEMPENAD/ROL PUXA 2',areaId:1,area:'PLTCM/ENTRADA',quantity:target,unit:'g',uuid:'50000000-0000-4000-8000-'+String(ids[i]).padStart(12,'0')})),events:[]};draw();}
  function init(){host=$('simulation-route');$('simulation-start').addEventListener('click',start);$('simulation-pause').addEventListener('click',pauseFlow);$('simulation-finish').addEventListener('click',finish);$('simulation-reset').addEventListener('click',reset);$('simulation-speed').addEventListener('change',e=>{speed=Number(e.target.value)||10;});reset();
    timer=setInterval(()=>{const now=Date.now(),delta=Math.max(0,Math.min((now-lastTick)/1000,1));lastTick=now;if(document.hidden)return;if(phase==='injecting')step(delta);else if(now-lastDraw>=1000)draw();},250);
    window.addEventListener('pagehide',()=>{clearInterval(timer);timer=null;});
  }
  document.addEventListener('DOMContentLoaded',init);
  return {start,pauseFlow,finish,reset,step,snapshot:()=>structuredClone({run,index,quantity,phase})};
})();
