'use strict';
// Behavioral DOM simulator; not a screenshot or responsive visual approval.
const assert=require('node:assert/strict');
const fs=require('node:fs');
const vm=require('node:vm');
class Element {
  constructor(tag){this.tag=tag;this.children=[];this.attributes={};this.events={};this.value='';this.hidden=false;}
  append(...children){for(const child of children){child.parent=this;this.children.push(child);}}
  replaceChildren(...children){this.children=[];this.append(...children);}
  setAttribute(key,value){this.attributes[key]=value;}
  addEventListener(key,listener){(this.events[key]||=[]).push(listener);}
  dispatch(key){for(const fn of this.events[key]||[])fn({preventDefault(){}});}
  remove(){if(this.parent)this.parent.children=this.parent.children.filter(c=>c!==this);}
  showModal(){this.open=true;}
  close(){this.open=false;this.dispatch('close');}
}
const body=new Element('body');
const document={createElement:tag=>new Element(tag),createElementNS:(_,tag)=>new Element(tag),body};
const flatten=el=>[el,...el.children.flatMap(flatten)];
const text=el=>[el.textContent||'',...el.children.map(text)].join(' ');
const tables={MACHINERY:[{MachineID:1,MachineName:'Área <1>'}],COMPONENTS:[{ComponentID:2,ComponentName:'Motor',MachineryID:1}],TRANSPONDERS:[{TransponderID:3,ComponentID:2,RoadsID:4}],SCHEDULES:[{PlanningID:5,SchedulesName:'<Planejamento>',PlannedDate:'2026-12-01',GroupTransponderID:'4',Status:'ACTIVATED'}]};
const context={window:{},document,AbortController,Intl,Date,Number,Set,Map,Promise,state:{source:'sqlserver',session:{mode:'sqlserver',entityAccess:Object.fromEntries(Object.keys(tables).map(name=>[name,{read:true}]))}}};
let calls=[];
context.fetch=async(url,options)=>{calls.push(url);const name=url.split('/')[2].split('?')[0];return {ok:true,json:async()=>({items:tables[name],total:tables[name].length})};};
vm.runInNewContext(fs.readFileSync(require.resolve('../wwwroot/dashboard.js'),'utf8'),context);
const dashboard=context.window.mintDashboard;
(async()=>{
  const host=new Element('article');
  await dashboard.open(host,{label:'Planta real'});
  assert.equal(calls.length,4);
  assert(text(host).includes('Visão geral da planta'));
  assert(text(host).includes('Planta real'));
  const nodes=flatten(host);
  assert.equal(nodes.filter(n=>n.className?.startsWith('dash-metric dash-metric-')).length,4);
  assert.equal(nodes.find(n=>n.className==='dash-metric dash-metric-equipment').href,'#COMPONENTS');
  const custom=nodes.find(n=>n.tag==='select'&&n.children.some(c=>c.textContent==='Personalizado'));
  custom.value='custom';custom.dispatch('change');
  const dates=nodes.filter(n=>n.type==='date');
  dates[0].value='2026-12-01';dates[0].dispatch('change');dates[1].value='2026-12-31';dates[1].dispatch('change');
  assert(text(host).includes('<Planejamento>'));
  assert(text(host).includes('Consultar valores do gráfico'));
  const priority=flatten(host).find(n=>n.className==='dash-priority dash-priority-overdue');
  priority.dispatch('click');
  assert.equal(body.children.length,1);
  assert(text(body).includes('Grupos vinculados'));
  dashboard.clear();assert.equal(body.children.length,0);
  // A response from the previous page cannot overwrite a selected record.
  let resolvers=[];
  context.fetch=()=>new Promise(resolve=>resolvers.push(resolve));
  const stale=dashboard.open(host,{label:'Obsoleta'});
  dashboard.clear();host.replaceChildren(new Element('record-detail'));
  for(const resolve of resolvers)resolve({ok:true,json:async()=>({items:[],total:0})});
  await stale;assert.equal(host.children[0].tag,'record-detail');
  // A denied schedule read must not hide equipment/point metrics or call that API.
  context.state.session.entityAccess.SCHEDULES.read=false;calls=[];
  context.fetch=async url=>{calls.push(url);const name=url.split('/')[2].split('?')[0];return {ok:true,json:async()=>({items:tables[name],total:tables[name].length})};};
  await dashboard.open(host,{label:'Planta'});
  assert.equal(calls.length,3);
  assert(!calls.some(url=>url.includes('SCHEDULES')));
  assert(text(host).includes('Seu perfil não permite consultar este cadastro.'));
  assert(flatten(host).find(n=>n.className==='dash-metric dash-metric-equipment').href==='#COMPONENTS');
  // All status changes occur after complete entity reads, not per HTTP page.
  let syncs=0;context.window.mintShell={sync(){syncs++;}};
  context.state.databaseStatus={configured:true,connected:false};
  await dashboard.open(host,{label:'Planta'});
  assert.equal(context.state.databaseStatus.connected,true);
  assert.equal(syncs,1);
  context.state.session.entityAccess.SCHEDULES.read=true;
  // One 503 must win, independent of the other three successful requests.
  context.fetch=async url=>{
    const name=url.split('/')[2].split('?')[0];
    if(name==='COMPONENTS')return {ok:false,status:503};
    return {ok:true,json:async()=>({items:tables[name],total:tables[name].length})};
  };
  await dashboard.open(host,{label:'Planta'});
  assert.equal(context.state.databaseStatus.connected,false);
  assert.equal(syncs,2);
  // Authorization/session failures preserve known connection state.
  context.state.databaseStatus.connected=true;
  context.fetch=async()=>({ok:false,status:403});
  await dashboard.open(host,{label:'Planta'});
  assert.equal(context.state.databaseStatus.connected,true);
  context.fetch=async()=>({ok:false,status:401});
  await dashboard.open(host,{label:'Planta'});
  assert.equal(context.state.databaseStatus.connected,true);
  // Local-source results never mutate SQL connectivity.
  context.state.source='local';context.fetch=async()=>({ok:false,status:503});
  await dashboard.open(host,{label:'Planta'});
  assert.equal(context.state.databaseStatus.connected,true);
  context.state.source='sqlserver';context.state.databaseStatus.connected=false;
  context.fetch=async()=>({ok:true,json:async()=>({items:[],total:10})});
  await dashboard.open(host,{label:'Planta'});
  assert.equal(context.state.databaseStatus.connected,false);
  console.log('Dashboard DOM: 23 verificações PASS (renderização, filtros, detalhes, geração, autorização e conectividade real).');
})().catch(error=>{console.error(error);process.exitCode=1;});
