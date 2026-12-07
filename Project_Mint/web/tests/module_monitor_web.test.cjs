const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
class Element{
 constructor(tag,text,cls){Object.assign(this,{tag,textContent:text,className:cls,children:[],dataset:{},events:{}});}
 append(...items){this.children.push(...items);}setAttribute(key,value){this[key]=value;}addEventListener(key,fn){this.events[key]=fn;}remove(){this.removed=true;}
}
const body=new Element('body'),timers=new Map(),requests=[];let id=0,response={state:'disconnected',port:'COM6',connectionVersion:'v1'},failure=false,pending;
const state={session:{mode:'sqlserver',permissions:['ModLoadData']}};
const context=vm.createContext({state,window:{},document:{body},node:(...args)=>new Element(...args),
 setTimeout:(fn,ms)=>{timers.set(++id,{fn,ms});return id;},clearTimeout:key=>timers.delete(key),
 api:async path=>{requests.push(path);if(pending)return new Promise(resolve=>pending=resolve);if(failure)throw Error('HTTP failed');return {...response};}
});
vm.runInContext(fs.readFileSync(require('node:path').join(__dirname,'../wwwroot/module-monitor.js'),'utf8'),context);
const monitor=context.window.mintModuleMonitor,flush=async()=>{for(let i=0;i<10;i++)await Promise.resolve();};
async function poll(){const task=[...timers].find(([,t])=>t.ms===2500);assert(task,'one scheduled poll');timers.delete(task[0]);await task[1].fn();await flush();}
const notices=()=>body.children.filter(n=>!n.removed);
(async()=>{
 state.session.permissions=['RappConsult'];monitor.start();await flush();assert.equal(requests.length,0,'Report-only profile never probes');
 state.session.permissions=['ModLoadData'];monitor.start();monitor.start();await flush();assert.equal(requests.length,1,'Start is idempotent');assert.equal(notices().length,0,'Absent device does not alert on login');
 response.state='connected';await poll();assert.equal(notices().length,1);assert.equal(notices()[0].children[0].textContent,'Módulo reconhecido e conectado');
 assert([...timers.values()].some(t=>t.ms===12000),'Large notice remains visible for 12 seconds');const firstNotice=notices()[0];await poll();assert.equal(notices()[0],firstNotice,'Same connection does not repeat alert');
 failure=true;await poll();assert.equal(notices()[0],firstNotice,'HTTP outage does not fake unplug');failure=false;
 response.state='disconnected';await poll();assert(firstNotice.removed);assert.equal(notices()[0].children[0].textContent,'Módulo desconectado');
 response.state='connected';await poll();assert.equal(notices()[0].children[0].textContent,'Módulo reconhecido e conectado');
 pending=true;const inFlight=poll();await flush();monitor.stop();pending({...response});pending=null;await inFlight;
 assert.equal(notices().length,0,'Logout removes notices');assert.equal(timers.size,0,'Late request after logout does not restart polling');
 assert(requests.every(path=>path==='/module/connection-status'),'Monitor never loads, downloads or erases data');
 console.log('PASSOU: detecção USB, alertas únicos, reconexão, direitos, falha HTTP e encerramento do monitor. Transporte simulado.');
})().catch(e=>{console.error(e);process.exitCode=1;});
