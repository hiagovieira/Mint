'use strict';
// Runs in a same-origin frame with a CSP permitting exactly one private module IP.
(() => {
  const query=new URL(location.href).searchParams,testOnly=query.get('action')==='test',ip=query.get('ip'),status=document.getElementById('collector-state'),start=document.getElementById('collector-start');let timer=null,busy=false;
  function send(type,payload){parent.postMessage({channel:'sli-tracking',type,...payload},location.origin);}
  let routeCache=null;
  async function loadedRoute(serial,signal){
    if(routeCache?.serial===serial&&Date.now()-Date.parse(routeCache.collectedAt)<5000)return routeCache;
    async function get(path){const response=await fetch('http://'+ip+'/'+path,{method:'GET',mode:'cors',credentials:'omit',redirect:'error',cache:'no-store',signal,targetAddressSpace:'local'});if(!response.ok)throw new Error('Falha ao conferir a rota do módulo.');const data=await response.json();if(data.error||!data.result)throw new Error('Resposta inválida da rota.');return data.result;}
    const first=(await get('getdatas.api?route')).Route;
    if(!Array.isArray(first)||first.length>10000)throw new Error('Rota carregada inválida.');
    const plant=first.length?(await get('getdatas.api')).LubrificationPoint:[];
    if(!Array.isArray(plant))throw new Error('Catálogo inválido para conferir a rota.');
    const uuid=/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i,paths=new Map(),seen=new Set();
    for(const row of plant){if(!Array.isArray(row)||typeof row[0]!=='string'||!uuid.test(row[1]))throw new Error('Ponto sem UUID válido na planta.');const key=row[0].trim().toUpperCase();paths.set(key,[...(paths.get(key)||[]),row[1].toUpperCase()]);}
    const ids=first.map(item=>{if(typeof item!=='string')throw new Error('Rota inválida.');const matches=uuid.test(item.trim())?[item.trim().toUpperCase()]:paths.get(item.trim().toUpperCase());if(matches?.length!==1||seen.has(matches[0]))throw new Error('Ponto da rota sem UUID ou caminho completo único.');seen.add(matches[0]);return matches[0];});
    if(JSON.stringify((await get('getdatas.api?route')).Route)!==JSON.stringify(first))throw new Error('A rota mudou durante a leitura.');
    routeCache={version:1,serial,pointUuids:ids,collectedAt:new Date().toISOString(),source:'module:getdatas.api?route'};return routeCache;
  }
  async function collect(){if(busy||document.hidden)return;busy=true;const controller=new AbortController(),timeout=setTimeout(()=>controller.abort(),30000);
    try{let records=null,moduleStatus=null,moduleStatusCollectedAt=null,bulkError;
      if(!testOnly){
      try{const response=await fetch('http://'+ip+'/getdatas.api?registers',{method:'GET',mode:'cors',credentials:'omit',redirect:'error',cache:'no-store',signal:typeof AbortSignal.any==='function'&&typeof AbortSignal.timeout==='function'?AbortSignal.any([controller.signal,AbortSignal.timeout(7000)]):controller.signal,targetAddressSpace:'local'});if(!response.ok)throw new Error('Módulo retornou HTTP '+response.status);const data=await response.json(),r=data.result;
        if(data.error||!r||!Array.isArray(r.Registers)||!Number.isInteger(Number(r.RegisterQtd))||Number(r.RegisterQtd)!==r.Registers.length||r.Registers.length>10000)throw new Error('Resposta de registros incompleta ou incompatível com o protocolo atual.');records=r.Registers;moduleStatus=r.ModuleStatus??null;moduleStatusCollectedAt=new Date().toISOString();
      }catch(e){bulkError=e;}
      // Current legacy fallback: read RegisterQtd, then getdata by index. No set,
      // route clearing, tag programming or acknowledgement command is sent.
      if(!records||records.length===0){let positive=false,counterReceived=false;
        async function rpc(method,params,id){if(!['read','getdata'].includes(method))throw new Error('Consulta não permitida.');const response=await fetch('http://'+ip+'/rpc.api',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({jsonrpc:'2.0.0',method,params,id}),mode:'cors',credentials:'omit',redirect:'error',signal:controller.signal,targetAddressSpace:'local'});if(!response.ok)throw new Error('Consulta RPC recusada (HTTP '+response.status+').');const value=await response.json();if(value.error||!value.result)throw new Error('Resposta RPC inválida.');return value.result;}
        try{const countResult=await rpc('read',['RegisterQtd'],7000);counterReceived=true;const count=Number(countResult.RegisterQtd);if(!Number.isInteger(count)||count<0||count>10000)throw new Error('Quantidade de registros RPC inválida.');positive=count>0;const fallback=[];
          for(let i=0;i<count;i++){status.textContent='Consultando registro '+(i+1)+' de '+count+'…';const data=(await rpc('getdata',{Data:i},7100+i)).Data;if(!data||typeof data!=='object'||Array.isArray(data))throw new Error('Registro RPC incompleto.');fallback.push(data);}records=fallback;
        }catch(e){if(positive||counterReceived||!records)throw e;}
      }
      if(!records)throw bulkError||new Error('Registros indisponíveis.');
      }
      // Same read-only identity query used by ModuleOperations.Serial in the legacy adapter.
      const identity=await fetch('http://'+ip+'/rpc.api',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({jsonrpc:'2.0.0',method:'get',params:['NS_IOT'],id:2}),mode:'cors',credentials:'omit',redirect:'error',signal:controller.signal,targetAddressSpace:'local'});
      if(!identity.ok)throw new Error('Falha ao consultar a série do módulo (HTTP '+identity.status+').');const serialData=await identity.json(),serial=String(serialData.result?.NS_IOT??'');
      if(typeof serialData.result?.NS_IOT==='number'&&!Number.isSafeInteger(serialData.result.NS_IOT))throw new Error('Série numérica fora da precisão do navegador; o firmware precisa enviá-la como texto.');
      if(serialData.error||!/^\d{1,19}$/.test(serial)||!/[1-9]/.test(serial))throw new Error('O módulo não informou NS_IOT válido.');
      if(testOnly){send('identity',{serial});status.textContent='Módulo '+serial+' conectado.';return;}
      const moduleRoute=await loadedRoute(serial,controller.signal);
      const verified=await fetch('http://'+ip+'/rpc.api',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({jsonrpc:'2.0.0',method:'get',params:['NS_IOT'],id:3}),mode:'cors',credentials:'omit',redirect:'error',signal:controller.signal,targetAddressSpace:'local'});
      if(!verified.ok)throw new Error('Não foi possível reconferir a série após a leitura da rota.');const checked=await verified.json();if(checked.error||String(checked.result?.NS_IOT??'')!==serial)throw new Error('A série mudou durante a leitura da rota.');
      send('records',{records,serial,moduleStatus,moduleStatusCollectedAt,moduleRoute});status.textContent='Módulo '+serial+': '+records.length+' registro(s), '+moduleRoute.pointUuids.length+' ponto(s) no modo rota. Atualização a cada 2 segundos.';
    }catch(e){const message='Não foi possível ler o módulo: '+e.message+'. Confira IP, rede e CORS do firmware. O Safari pode bloquear consultas HTTP de uma página HTTPS; nesse caso a comunicação precisa ser adaptada para HTTPS ou usar uma ponte local. O servidor online não acessa o IP local por você.';status.textContent=message;send('error',{message});}
    finally{clearTimeout(timeout);busy=false;}
  }
  function begin(){if(busy)return;start.disabled=true;collect();if(!testOnly)timer??=setInterval(collect,2000);}
  start.addEventListener('click',begin);
  if(query.get('autostart')==='1')begin();
  addEventListener('pagehide',()=>clearInterval(timer));
})();
