'use strict';
window.mintTrackingQueue=(()=>{
  let promise;
  function db(){return promise??=new Promise((resolve,reject)=>{if(!window.indexedDB){reject(new Error('Este navegador não disponibiliza armazenamento local IndexedDB.'));return;}const r=indexedDB.open('sli-route-tracking-v1',1);r.onupgradeneeded=()=>r.result.createObjectStore('packets',{keyPath:'key'});r.onsuccess=()=>resolve(r.result);r.onerror=()=>reject(r.error);});}
  async function transaction(mode,fn){const database=await db();return new Promise((resolve,reject)=>{const t=database.transaction('packets',mode,mode==='readwrite'?{durability:'strict'}:undefined),store=t.objectStore('packets');let result,failure;fn(store,value=>result=value,message=>{failure=new Error(message);t.abort();});t.oncomplete=()=>resolve(result);t.onabort=()=>reject(failure||t.error||new Error('Não foi possível guardar os registros no telefone.'));t.onerror=()=>reject(t.error);});}
  return {
    put:(scope,body)=>transaction('readwrite',(s,done,fail)=>{const r=s.getAll();r.onsuccess=()=>{
      const packets=r.result.filter(p=>p.scope===scope).sort((a,b)=>a.order-b.order),last=packets.at(-1),json=JSON.stringify(body);
      if(last&&JSON.stringify(last.body)===json){done(last);return;}
      // Keep the first unacknowledged snapshot (possibly the baseline). A later
      // snapshot can replace only an append-only tail containing every old row.
      const appendOnly=last&&last.body.deviceId===body.deviceId&&last.body.serial===body.serial&&Array.isArray(last.body.records)&&Array.isArray(body.records)&&last.body.records.length<=body.records.length&&last.body.records.every((row,i)=>JSON.stringify(row)===JSON.stringify(body.records[i]));
      if(packets.length>1&&appendOnly){s.delete(last.key);packets.pop();}
      const bytes=new TextEncoder().encode(json).length+packets.reduce((n,p)=>n+new TextEncoder().encode(JSON.stringify(p.body)).length,0);
      if(packets.length>=100||bytes>33554432){fail('Fila local cheia (100 leituras ou 32 MB). Conecte ao servidor para sincronizar; nenhum registro anterior foi descartado.');return;}
      const version=crypto.randomUUID(),packet={key:scope+'|'+version,scope,version,order:Math.max(Date.now(),(last?.order||0)+1),body};s.put(packet);done(packet);
    };}),
    get:scope=>transaction('readonly',(s,done)=>{const r=s.getAll();r.onsuccess=()=>done(r.result.filter(p=>p.scope===scope).sort((a,b)=>a.order-b.order)[0]);}),
    acknowledge:(scope,version)=>transaction('readwrite',s=>{const r=s.getAll();r.onsuccess=()=>{for(const p of r.result)if(p.scope===scope&&p.version===version)s.delete(p.key);};})
  };
})();
