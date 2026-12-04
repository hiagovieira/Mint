// Route/authorization coverage for Cadastros. No browser or hardware operations.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');
const root=path.resolve(__dirname,'../wwwroot');
const manifest=JSON.parse(fs.readFileSync(path.join(root,'legacy-menus.json'),'utf8'));
const names=['MACHINERY','COMPONENTS','LUBRICANTS','TRANSPONDERS','LUBRICATOR','MODULE','SCHEDULES','GROUP_TRANSPONDERS'];
const state={source:'sqlserver',catalog:names.map(name=>({name,label:name})),session:{permissions:['ConfigSite']}};
let readable=new Set(names),checks=0;
const context={window:{},document:{getElementById:()=>null},legacy:manifest,state,
  entityAllowed:(action,name)=>action==='read'&&readable.has(name),
  entityLabel:entity=>entity.label,
  menuAllowed:()=>state.session.permissions.includes('ConfigSite')};
vm.runInNewContext(fs.readFileSync(path.join(root,'shell-ui.js'),'utf8'),context);
const entries=()=>context.window.mintShell.catalogEntries();
const check=(value,label)=>{assert(value,label);checks++;};
let menu=entries();
check(menu.length===12,'Eight original registrations plus four legacy-only registrations');
check(new Set(menu.map(e=>e.route)).size===menu.length,'No duplicate entries');
for(const id of ['tabPage3','Groupes','tabGreaseUser','tabPage4','tabPage5','tabPage6','tabPage7'])check(menu.some(e=>e.route==='legacy/config-'+id),'Complete configuration registration '+id);
for(const name of ['LUBRICATOR','LUBRICANTS','MODULE'])check(!menu.some(e=>e.route===name),'SQL registration uses complete editor rather than read-only generic '+name);
check(menu.some(e=>e.label==='Perfis de acesso'),'User profiles are distinct from lubrication point groups');
const flatten=items=>items.flatMap(item=>[item,...flatten(item.children||[])]);
const known=new Set([...names,...flatten(manifest.menus).map(item=>item.route)]);
check(menu.every(e=>known.has(e.route)),'All links point to existing routes');
readable.delete('COMPONENTS');check(!entries().some(e=>e.route==='COMPONENTS'),'Entity read restriction preserved');
state.session.permissions=[];readable=new Set(['MACHINERY','TRANSPONDERS']);menu=entries();
check(menu.length===2&&!menu.some(e=>e.route.startsWith('legacy/config-')),'No configuration shortcuts without inherited ConfigSite right');
state.source='local';readable=new Set(names);state.session.permissions=['ConfigSite'];menu=entries();
check(menu.length===8&&menu.every(e=>names.includes(e.route)),'Local data does not link to SQL-only configuration APIs');
console.log(`Cadastros: ${checks} PASS (coverage, canonical editors, unique routes, SQL/local and permissions).`);
