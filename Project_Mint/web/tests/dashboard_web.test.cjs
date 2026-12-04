'use strict';
const assert=require('node:assert/strict');
const {aggregate,period,dateOnly,shift,loadEntity}=require('../wwwroot/dashboard.js');
let checks=0;
const equal=(a,b)=>{assert.deepEqual(a,b);checks++;};
equal(dateOnly('2026-02-30'),null);
equal(dateOnly('2024-02-29T00:00:00'),'2024-02-29');
equal(dateOnly('03/04/2026'),null);
equal(shift('2024-02-28',1),'2024-02-29');
equal(period('day','2026-12-04'),{start:'2026-12-04',end:'2026-12-04'});
equal(period('week','2026-12-06'),{start:'2026-11-30',end:'2026-12-06'});
equal(period('month','2024-02-14'),{start:'2024-02-01',end:'2024-02-29'});
const tables={
  MACHINERY:{items:[{MachineID:1,MachineName:'Área 1'},{MachineID:2,MachineName:'Área 2'}]},
  COMPONENTS:{items:[{ComponentID:10,MachineryID:1},{ComponentID:11,MachineryID:1},{ComponentID:20,MachineryID:2}]},
  TRANSPONDERS:{items:[{TransponderID:1,ComponentID:10,RoadsID:3},{TransponderID:2,ComponentID:11,RoadsID:3},{TransponderID:3,ComponentID:20,RoadsID:4}]},
  SCHEDULES:{items:[
    {PlanningID:1,SchedulesName:'Vencida',PlannedDate:'2026-12-01',GroupTransponderID:'3;4',Status:'ACTIVATED'},
    {PlanningID:2,SchedulesName:'Hoje',PlannedDate:'2026-12-04',GroupTransponderID:'3',Status:'ACTIVATED'},
    {PlanningID:3,SchedulesName:'Programada',PlannedDate:'2026-12-07',GroupTransponderID:'4',Status:'ACTIVATED'},
    {PlanningID:4,SchedulesName:'Executada',PlannedDate:'2026-12-02',PerformedDate:'2026-12-03',GroupTransponderID:'3',Status:'ACTIVATED'},
    {PlanningID:5,SchedulesName:'Cancelada',PlannedDate:'2026-12-01',GroupTransponderID:'3',Status:'CANCELLED'},
    {PlanningID:6,SchedulesName:'Desativada',PlannedDate:'2026-12-01',GroupTransponderID:'3',Status:'DISABLED'},
    {PlanningID:7,SchedulesName:'Sem grupo',PlannedDate:'2026-12-05',Status:'ACTIVATED'},
    {PlanningID:8,SchedulesName:'Fora do período',PlannedDate:'2026-11-01',GroupTransponderID:'3',Status:'ACTIVATED'},
    {PlanningID:9,SchedulesName:'Data inválida',PlannedDate:'2026-02-30',GroupTransponderID:'3',Status:'ACTIVATED'},
    {PlanningID:10,SchedulesName:'Execução inválida',PlannedDate:'2026-12-01',PerformedDate:'não é uma data',GroupTransponderID:'3',Status:'ACTIVATED'},
    {PlanningID:11,SchedulesName:'Executada mês seguinte',PlannedDate:'2026-11-30',PerformedDate:'2026-12-02',GroupTransponderID:'4',Status:'ACTIVATED'}
  ]}
};
const filter={start:'2026-12-01',end:'2026-12-31',area:'',equipment:''};
const view=aggregate(tables,filter,'2026-12-04');
equal(view.metrics.equipment.value,3);
equal(view.metrics.points.value,3);
equal(view.metrics.pending.value,4);
equal(view.metrics.overdue.value,1);
equal(view.invalidDates,2);
equal(view.priorities.map(r=>r.id),[1,2,7,3,11,4]);
equal(view.chart.items.reduce((s,r)=>s+r.planned,0),6);
equal(view.chart.items.reduce((s,r)=>s+r.executed,0),2);
equal(view.chart.items.find(r=>r.date==='2026-12-03').executed,1);
equal(view.chart.items.find(r=>r.date==='2026-12-02').executed,1);
equal(view.chart.bucket,'day');
const area=aggregate(tables,{...filter,area:'1'},'2026-12-04');
equal(area.metrics.equipment.value,2);
equal(area.metrics.points.value,2);
equal(area.metrics.pending.value,2); // Route with two points in one group counted once.
equal(area.priorities.map(r=>r.id),[1,2,4]);
const equipment=aggregate(tables,{...filter,equipment:'20'},'2026-12-04');
equal(equipment.metrics.equipment.value,1);
equal(equipment.metrics.points.value,1);
equal(equipment.metrics.pending.value,2);
equal(equipment.priorities.map(r=>r.id),[1,3,11]);
const noScopePermission=aggregate({...tables,TRANSPONDERS:{error:'Sem permissão'}},{...filter,area:'1'},'2026-12-04');
equal(noScopePermission.metrics.points.available,false);
equal(noScopePermission.metrics.pending.available,false);
equal(noScopePermission.metrics.equipment.value,2);
const noPlanningPermission=aggregate({...tables,SCHEDULES:{error:'Sem permissão'}},filter,'2026-12-04');
equal(noPlanningPermission.metrics.pending.available,false);
equal(noPlanningPermission.metrics.equipment.value,3);
equal(noPlanningPermission.chart.reason,'Sem permissão');
equal(noPlanningPermission.priorities,[]);
const invalidRange=aggregate(tables,{...filter,start:'2026-12-31',end:'2026-12-01'});
equal(invalidRange.chart.available,false);
equal(invalidRange.metrics.equipment.available,true);
equal(aggregate(tables,{...filter,start:'2026-01-01',end:'2026-12-31'}).chart.bucket,'month');
equal(aggregate(tables,{...filter,start:'2026-11-01',end:'2026-12-31'}).chart.bucket,'week');
equal(aggregate(tables,{...filter,start:'2025-01-01',end:'2026-12-31'}).chart.available,false);
equal(aggregate({...tables,SCHEDULES:{items:[]}},filter).chart.items.every(r=>r.planned===0&&r.executed===0),true);
// Pagination must fail closed instead of presenting partial data as totals.
(async()=>{
  const signal=new AbortController().signal;
  let requests=[];
  global.fetch=async(url,options)=>{requests.push({url,options});return {ok:true,json:async()=>({total:1,items:[{PlanningID:1}]})};};
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).items.length,1);
  equal(requests[0].url,'/api/SCHEDULES?skip=0&take=1000');
  equal(requests[0].options.headers['X-Mint-Source'],'sqlserver');
  global.fetch=async()=>({ok:true,json:async()=>({total:50001,items:[]})});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).items,undefined);
  global.fetch=async()=>({ok:true,json:async()=>({total:10,items:[]})});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).items,undefined);
  global.fetch=async()=>({ok:true,json:async()=>({total:2,items:[{PlanningID:1},{PlanningID:1}]})});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).items,undefined);
  global.fetch=async()=>({ok:false,status:403});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).error.includes('perfil'),true);
  global.fetch=async()=>({ok:false,status:401});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).error.includes('Sessão'),true);
  global.fetch=async()=>({ok:false,status:503});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).sqlUnavailable,true);
  equal((await loadEntity('SCHEDULES',signal,'local')).sqlUnavailable,false);
  global.fetch=async()=>({ok:false,status:403});
  equal((await loadEntity('SCHEDULES',signal,'sqlserver')).sqlUnavailable,undefined);
  global.fetch=async()=>{throw Object.assign(new Error('aborted'),{name:'AbortError'});};
  await assert.rejects(()=>loadEntity('SCHEDULES',signal,'sqlserver'),{name:'AbortError'});checks++;
  const fs=require('node:fs');const source=fs.readFileSync(require.resolve('../wwwroot/dashboard.js'),'utf8');
  equal(source.includes('innerHTML'),false);
  equal(source.includes('/api/module'),false);
  equal(/method:\s*['"](?:POST|PUT|DELETE)/.test(source),false);
  console.log(`Dashboard: ${checks} verificações PASS (agregação real, escopos, permissões, datas, paginação e ausência de hardware).`);
})().catch(error=>{console.error(error);process.exitCode=1;});
