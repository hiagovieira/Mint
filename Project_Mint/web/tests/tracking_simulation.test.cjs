const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
class Element{
  constructor(tag){this.tag=tag;this.children=[];this.events={};this.className='';this.classList={toggle:(name,on)=>{const s=new Set(this.className.split(' ').filter(Boolean));on?s.add(name):s.delete(name);this.className=[...s].join(' ');}};}
  append(...items){for(const x of items){x.parentElement=this;this.children.push(x);}}
  replaceChildren(...items){this.children=[];this.append(...items);}
  setAttribute(k,v){this[k]=v;}
  addEventListener(k,f){this.events[k]=f;}
}
const ids=['simulation-route','simulation-point','simulation-dose','simulation-quantity','simulation-status','simulation-start','simulation-pause','simulation-finish','simulation-reset','simulation-speed'];
const elements=new Map(ids.map(id=>[id,new Element('div')]));new Element('section').append(elements.get('simulation-status'));
const events={},timers=new Map();let timer=0;
const document={hidden:false,getElementById:id=>elements.get(id),createElement:tag=>new Element(tag),addEventListener:(k,f)=>events[k]=f};
const ctx={window:{addEventListener:(k,f)=>events[k]=f},document,structuredClone,setInterval:f=>{timers.set(++timer,f);return timer;},clearInterval:id=>timers.delete(id)};
const source=fs.readFileSync('web/wwwroot/simulacao-rota.js','utf8');
assert(!/\b(fetch|XMLHttpRequest|WebSocket|localStorage|indexedDB)\b/.test(source),'No hardware/server requests or persistence in demo');
vm.createContext(ctx);vm.runInContext(source,ctx);vm.runInContext(fs.readFileSync('web/wwwroot/tracking.js','utf8'),ctx);events.DOMContentLoaded();
const sim=ctx.window.mintRouteSimulation,flat=n=>[n,...n.children.flatMap(flat)];
assert.equal(sim.snapshot().run.serial,'SIMULADO');assert.equal(sim.snapshot().run.events.length,0);
sim.start();sim.step(2);let s=sim.snapshot();assert.equal(s.quantity,20);assert.equal(s.run.moduleStatus.activePoint.pointId,5);assert.equal(s.run.moduleStatus.state,'lubricating');
assert(flat(elements.get('simulation-route')).some(n=>n.className.includes(' is-lubricating')),'Actual route renderer highlights simulated injection');
sim.pauseFlow();sim.step(20);s=sim.snapshot();assert.equal(s.quantity,20);assert.equal(s.run.events.length,0);assert.equal(s.run.moduleStatus.applicationActive,true);assert.equal(s.run.moduleStatus.flowDetected,false);
sim.start();sim.finish();s=sim.snapshot();assert.equal(s.run.events[0].pointId,5);assert.equal(s.run.events[0].status,'done');assert.equal(s.index,1);assert.equal(s.phase,'ready');
assert(elements.get('simulation-status').textContent.includes('MACACO MEC/JACK DS SA'),'Next point follows requested order');
sim.start();sim.step(6);assert.equal(sim.snapshot().run.events.length,2,'Dose threshold completes the next simulated point');
for(let i=0;i<2;i++){sim.start();sim.finish();}
s=sim.snapshot();assert.equal(s.phase,'complete');assert.equal(s.run.events.length,4);assert(s.run.events.every(e=>e.simulated===true));assert(elements.get('simulation-start').disabled);
sim.reset();assert.equal(sim.snapshot().run.events.length,0);assert.equal(sim.snapshot().quantity,0);assert.equal(sim.snapshot().phase,'ready');
assert.equal(timers.size,1);events.pagehide();assert.equal(timers.size,0);
console.log('PASS isolated grease simulation: real renderer, dose, flow/pause, completion, correct next point, 4-point route, reset and no device/server/storage writes.');
