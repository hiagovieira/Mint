const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
class Element{constructor(tag,text,cls){this.tag=tag;this.textContent=text;this.className=cls;this.children=[];}append(...c){this.children.push(...c);}replaceChildren(...c){this.children=c;}setAttribute(k,v){this[k]=v;}addEventListener(){}}
let tick=0;const ctx={window:{},state:{session:{}},performance:{now:()=>tick},node:(...a)=>new Element(...a)};
vm.runInNewContext(fs.readFileSync('web/wwwroot/tracking.js','utf8'),ctx);
const {formatDuration,drawLiveRoute,updateClocks}=ctx.window.mintTracking;
assert.equal(formatDuration(90061),'25:01:01');for(const bad of [null,undefined,-1,NaN,'12'])assert.equal(formatDuration(bad),'--:--:--');
const host=new Element('section'),start='2026-12-04T10:00:00Z';
const real={classification:'real',startedAt:start,completedAt:null,seconds:0,source:'test-only verified anchor'};
const run={id:'test',name:'Test',serial:'777',points:[{pointId:1,equipmentId:1,equipment:'Area',name:'Point'}],events:[],timing:{serverNow:start,route:real,areas:{'component:1':real},points:{1:real}},lastCollectedAt:start};
drawLiveRoute(host,run);const original=host.children[0];tick=93500;updateClocks(host);
assert(host.clockBindings.filter(b=>b.timing===real).every(b=>b.value.textContent==='00:01:33'),'Absolute elapsed calculation survives delayed/throttled timer');
assert(host.freshness.textContent.includes('desatualizados'));
run.timing.serverNow='2026-12-04T10:01:34Z';drawLiveRoute(host,run);assert.equal(host.children[0],original,'Server clock sync never rebuilds DOM');
real.completedAt='2026-12-04T10:01:35Z';real.seconds=95;drawLiveRoute(host,run);tick+=60000;updateClocks(host);assert(host.clockBindings.filter(b=>b.timing===real).every(b=>b.value.textContent==='00:01:35'),'Final durations freeze');
delete run.timing;run.baseline=start;drawLiveRoute(host,run);assert(host.clockBindings.every(b=>b.value.textContent==='--:--:--'),'Baseline is never a start anchor');
console.log('PASS duration formatting, >24h, missing events, monotonic clock, throttling, server resync, stale communication and final durations.');
