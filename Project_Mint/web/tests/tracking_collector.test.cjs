const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');
async function scenario(kind,query=''){const messages=[],requests=[],callbacks={},start={addEventListener(k,f){this[k]=f;}},status={},timers=new Map();let tick=0;
 const ctx={URL,AbortController,AbortSignal,location:{href:'http://127.0.0.1:5080/api/tracking/collector?ip=192.168.25.33'+query,origin:'http://127.0.0.1:5080'},document:{hidden:false,getElementById:id=>id==='collector-start'?start:status},parent:{postMessage(data,origin){messages.push({data,origin});}},addEventListener(k,f){callbacks[k]=f;},setTimeout:f=>{const id=++tick;timers.set(id,f);return id;},clearTimeout:id=>timers.delete(id),setInterval:f=>{const id=++tick;timers.set(id,f);return id;},clearInterval:id=>timers.delete(id),fetch:async(url,options)=>{requests.push({url,options});if(kind==='cors')throw Error('Failed to fetch');let result;
  if(options.method==='GET'){
    if(url.endsWith('getdatas.api?route'))result={Route:kind==='emptyRoute'?[]:['Factory/Line/Area/P1']};
    else if(url.endsWith('getdatas.api'))result={LubrificationPoint:[['Factory/Line/Area/P1','50000000-0000-4000-8000-000000000001'],...(kind==='routeAmbiguous'?[['Factory/Line/Area/P1','50000000-0000-4000-8000-000000000002']]:[])]};
    else result=['bulk','telemetry'].includes(kind)?{RegisterQtd:1,Registers:[{Tag:'101',Quantidade:10}]}:{RegisterQtd:0,Registers:[]};
  }
  else{const rpc=JSON.parse(options.body);assert(['get','read','getdata'].includes(rpc.method));if(rpc.method==='get')result={NS_IOT:kind==='badSerial'?'invalid':'777'};if(rpc.method==='read')result={RegisterQtd:kind==='badCount'?'invalid':2};if(rpc.method==='getdata'){if(kind==='partial'&&rpc.params.Data===1)throw Error('Read failure');result={Data:{Tag:String(101+rpc.params.Data),Quantidade:10}};}}
  if(kind==='telemetry'&&options.method==='GET')result.ModuleStatus={version:1,serial:'777',bootId:'boot0001',sequence:1,uptimeMs:1000,userId:'6000000001',userName:'Carlos',lubricating:true,mode:'route'};
  return {ok:true,status:200,json:async()=>({result})};}};
 vm.runInNewContext(fs.readFileSync(path.join(__dirname,'../wwwroot/tracking-collector.js'),'utf8'),ctx);if(!query.includes('autostart=1')){assert.equal(requests.length,0,'No reads before explicit connect');start.click();}for(let i=0;i<15;i++)await new Promise(setImmediate);
 assert(requests.every(r=>r.options.credentials==='omit'&&r.options.redirect==='error'&&r.options.mode==='cors'),'No credentials, redirect or CORS bypass');assert(messages.every(m=>m.origin===ctx.location.origin));callbacks.pagehide();assert.equal(timers.size,0);
 return {messages:messages.map(m=>m.data),requests};
}
(async()=>{let r=await scenario('bulk');assert.equal(r.messages[0].type,'records');assert.equal(r.messages[0].records.length,1);assert.equal(r.messages[0].serial,'777');assert.equal(r.requests.length,6);
 assert.equal(r.messages[0].moduleRoute.pointUuids[0],'50000000-0000-4000-8000-000000000001','Route membership uses full-path to UUID resolution, not all plant points');
 assert.equal(r.messages[0].moduleStatus,null,'Legacy bulk registers never manufacture live status');
 r=await scenario('telemetry');assert.equal(r.messages[0].moduleStatus.userName,'Carlos');assert.equal(r.messages[0].moduleStatus.lubricating,true);assert(Number.isFinite(Date.parse(r.messages[0].moduleStatusCollectedAt)),'Collector timestamps actual status collection');assert.equal(r.requests.length,6,'Registers, identity and stable route catalogue read only');
 r=await scenario('bulk','&action=test&autostart=1');assert.equal(r.requests.length,1,'Test reads identity only, never registers');assert.equal(r.messages[0].type,'identity');assert.equal(r.messages[0].serial,'777');assert(!r.messages.some(m=>m.type==='records'));
 r=await scenario('bulk','&autostart=1');assert.equal(r.messages[0].type,'records','Start route begins local polling without second button');
 r=await scenario('fallback');assert.equal(r.messages[0].records.length,2);assert.equal(r.requests.filter(x=>x.options.body&&JSON.parse(x.options.body).method==='getdata').length,2);
 r=await scenario('emptyRoute');assert.equal(r.messages[0].moduleRoute.pointUuids.length,0,'Empty route does not fall back to plant');
 for(const kind of ['cors','partial','badSerial','badCount','routeAmbiguous']){r=await scenario(kind);assert(r.messages.some(m=>m.type==='error'),kind);assert(!r.messages.some(m=>m.type==='records'),'Never emit partial, malformed or unidentified records: '+kind);}
 console.log('PASS: browser collector: explicit start, bulk/RPC fallback, identity, incomplete data, CORS failure and read-only protocol. Mocked hardware.');
})().catch(e=>{console.error(e);process.exitCode=1;});
