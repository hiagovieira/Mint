// DOM simulado: valida fluxo e conteúdo, não aparência no navegador.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm'),cp=require('node:child_process'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const tabs=JSON.parse(cp.execFileSync('dotnet',[path.join(root,'tests/ConfigurationRules/bin/Debug/net10.0/ConfigurationRules.dll'),'--catalog'],{encoding:'utf8'}));
function flatten(items){return items.flatMap(i=>[i,...flatten(i.children||[])]);}
class Element{
 constructor(tag){this.tag=tag;this.children=[];this.events={};this.value='';this.checked=false;this.files=[];const classes=()=>new Set((this.className||'').split(/\s+/).filter(Boolean));this.classList={add:(...names)=>{const c=classes();names.forEach(n=>c.add(n));this.className=[...c].join(' ');},remove:(...names)=>{const c=classes();names.forEach(n=>c.delete(n));this.className=[...c].join(' ');},contains:name=>classes().has(name)};}
 append(...x){this.children.push(...x);}prepend(...x){this.children.unshift(...x);}replaceChildren(...x){this.children=x;}addEventListener(n,f){(this.events[n]||=[]).push(f);}setAttribute(n,v){this[n]=v;}reportValidity(){return true;}showModal(){}close(){}remove(){this.removed=true;}
 querySelectorAll(selector){return flatten(this.children).filter(x=>selector==='input:checked'?x.tag==='input'&&x.checked:selector==='input[type="checkbox"]'?x.tag==='input'&&x.type==='checkbox':x.tag===selector);}
}
const tables={USER_RIGHT:[{GroupesID:1}],LANGUAGES:[{LanguageName:'Português'}]};
for(const tab of tabs){const row={[tab.key]:1};for(const f of tab.fields)row[f.name]=f.type==='boolean'?true:f.options?f.options.split('|')[0].split('=')[0]:f.type==='integer'?1:f.type==='decimal'?0.9:f.type==='numeric-string'?'655':f.type==='two-days'?'2;4':f.type==='days'?'1;2;3;4;5':f.type==='day'?'1':f.reference==='LANGUAGES'?'Português':f.reference?1:'Exemplo';tables[tab.table]=[row];if(tab.table==='GROUPES')Object.assign(tables.USER_RIGHT[0],row,{GroupesID:1});}
tables.CONFIG_PLANNING=[];tables.USERS[0].Login='operador';delete tables.USERS[0].Password;
const elements=new Map(),requests=[];let resolvePending,resolveMutation,delayMutation=false;
const state={request:1,data:{},referenceData:{},session:{mode:'legado',permissions:['ConfigSite','AdminPassword']}};
const snapshot={tabs,tables,version:'"v1"',writable:true};
const doc={body:new Element('body'),querySelectorAll:()=>[]};
const context=vm.createContext({console,state,document:doc,window:{mintPlant:{load:async()=>{}},confirm:()=>true},Option:function(text,value){const e=new Element('option');e.textContent=text;e.value=value;return e;},
 $:id=>{if(!elements.has(id))elements.set(id,new Element('section'));return elements.get(id);},node:(tag,text,cls)=>{const e=new Element(tag);e.textContent=text;e.className=cls;return e;},
 api:async(p,method,body,headers)=>{requests.push({p,method,body,headers});if(p.startsWith('/database/connection'))return method?{message:'Connection tested'}:{server:'TEST\\SQL',database:'SLI',integratedSecurity:true,user:'',hasPassword:false};if(p==='/configuration/session-warning')return {warningSeconds:30};if(delayMutation&&method)return new Promise(resolve=>resolveMutation=resolve);if(resolvePending)return new Promise(resolve=>resolvePending=resolve);return method?{ok:true}:structuredClone(snapshot);}
});
vm.runInContext(fs.readFileSync(path.join(root,'web/wwwroot/configuration.js'),'utf8'),context);
const config=context.window.mintConfiguration;
const nodes=()=>flatten(elements.get('configuration-page').children);
async function run(){
 // A selected list row must match the editor, including after search and creation.
 tables.USERS.push({...tables.USERS[0],UserID:2,Login:'segundo'});
 await config.open('legacy/config-tabPage3');
 let listRows=nodes().filter(n=>n.classList.contains('config-list-item'));
 assert.equal(listRows.filter(n=>n.classList.contains('active')).length,1);
 assert.equal(listRows[0]['aria-current'],'true');
 listRows[1].events.click[0]();
 assert.equal(nodes().find(n=>n.name==='Login').value,'segundo');
 const listSearch=nodes().find(n=>n.type==='search');listSearch.value='segundo';listSearch.events.input[0]();
 listRows=nodes().filter(n=>n.classList.contains('config-list-item'));
 assert.equal(listRows.length,1);assert(listRows[0].classList.contains('active'));
 nodes().find(n=>n.classList.contains('config-add')).events.click[0]();
 assert.equal(nodes().filter(n=>n.classList.contains('config-list-item')&&n.classList.contains('active')).length,0);
 tables.USERS.pop();
 for(const tab of tabs){const route='legacy/config-'+tab.id;assert(config.canOpen(route));await config.open(route);assert.equal(elements.get('page-title').textContent,'F2 · Configuração');assert.equal(nodes().filter(n=>n.tag==='nav').length,1);assert.equal(nodes().filter(n=>n.tag==='form').length,tab.table==='CONFIG'?2:1);assert(!nodes().some(n=>n.className?.includes('config-error')&&n.textContent));}
 for(const sub of ['GroupeInfo','Configuration','Administration','Planification','Rapports','module']){assert(config.canOpen('legacy/rights-'+sub));await config.open('legacy/rights-'+sub);assert(nodes().some(n=>n.tag==='input'&&n.name==='ModBootLoader'));}
 await config.open('legacy/config-tabPage1');assert.equal(nodes().filter(n=>n.name==='TimeOutLogOut').length,1,'One persisted field controls appearance time');assert(nodes().some(n=>n.textContent==='Tempo de inatividade at\u00e9 aparecer o aviso (segundos)'));const idle=nodes().find(n=>n.name==='TimeOutLogOut');idle.value='600';idle.events.input[0]();assert(nodes().some(n=>n.textContent?.includes('ap\u00f3s 600 segundos')));let form=nodes().find(n=>n.tag==='form');let consent=nodes().find(n=>n.tag==='input'&&n.type==='checkbox'&&!n.name);consent.checked=true;await form.events.submit[0]({preventDefault(){}});
 const warningInput=nodes().find(n=>n.name==='warningSeconds');assert.equal(warningInput.value,30);
 const sessionGrid=nodes().find(n=>n.classList.contains('config-session-grid'));
 assert(flatten(sessionGrid.children).some(n=>n.name==='TimeOutLogOut')&&flatten(sessionGrid.children).some(n=>n.name==='warningSeconds'),'Both timers share one session container');
 assert.equal(nodes().filter(n=>n.tag==='legend'&&n.textContent==='Sess\u00e3o inativa').length,1,'Only one session heading');
 const warningForm=nodes().filter(n=>n.tag==='form')[1];assert.equal(warningForm.hidden,true);assert.equal(warningInput.form,warningForm.id,'Countdown keeps separate valid form ownership');
 assert.equal(flatten(nodes().find(n=>n.tag==='form').children).filter(n=>n.tag==='form').length,0,'No nested forms');

 warningInput.value='45';await nodes().filter(n=>n.tag==='form')[1].events.submit[0]({preventDefault(){}});
 assert.equal(requests.find(r=>r.p==='/configuration/session-warning'&&r.method==='POST').body.warningSeconds,45);
 const post=requests.find(r=>r.method==='POST');assert(post);assert.equal(post.headers['If-Match'],'"v1"');assert.equal(post.body.confirmed,true);assert.equal(post.body.values.TransfertAllData,true);assert.equal(typeof post.body.values.TimeOutLogOut,'number');assert.equal(post.body.values.TimeOutLogOut,600,'Appearance time saves to the existing legacy CONFIG field');
 await config.open('legacy/config-tabPage3');assert.equal(nodes().find(n=>n.name==='Password').value,'');assert(nodes().some(n=>n.type==='password'&&!n.name));
 state.session.permissions=['ConfigSite'];await config.open('legacy/config-tabPage3');assert(nodes().filter(n=>n.tag==='button'&&n.type==='submit').every(n=>n.disabled));
 state.session.permissions.push('AdminPassword');await config.open('legacy/config-tabPage5');const add=nodes().find(n=>n.textContent==='+ Adicionar');add.events.click[0]();assert(nodes().find(n=>n.type==='file').required);assert(nodes().find(n=>n.name==='ImgPath').readOnly);
 await config.open('legacy/config-tabPage1');form=nodes().find(n=>n.tag==='form');nodes().find(n=>n.type==='checkbox'&&!n.name).checked=true;delayMutation=true;const beforeCount=requests.filter(r=>r.method).length;const saving=form.events.submit[0]({preventDefault(){}});await form.events.submit[0]({preventDefault(){}});assert.equal(requests.filter(r=>r.method).length,beforeCount+1,'Envio duplicado bloqueado');await config.open('legacy/config-tabPage6');delayMutation=false;resolveMutation({ok:true});await saving;assert(nodes().some(n=>n.name==='ModuleName'),'Salvar não substitui aba escolhida enquanto aguardava');
 // Permanent module removal is distinct from deactivation and requires explicit consent.
 await config.open('legacy/config-tabPage6');
 let remove=nodes().find(n=>n.textContent==='Excluir m\u00f3dulo');assert(remove);
 let mutations=requests.filter(r=>r.method).length;
 await remove.events.click[0]();assert.equal(requests.filter(r=>r.method).length,mutations,'Unchecked consent blocks deletion');
 nodes().find(n=>n.type==='checkbox'&&!n.name).checked=true;
 await remove.events.click[0]();assert.equal(requests.filter(r=>r.method).length,mutations,'Active modules must be deactivated first');
 tables.MODULE[0].Statut='DISABLED';await config.open('legacy/config-tabPage6');
 remove=nodes().find(n=>n.textContent==='Excluir m\u00f3dulo');nodes().find(n=>n.type==='checkbox'&&!n.name).checked=true;
 let prompt='';context.window.confirm=text=>{prompt=text;return false;};await remove.events.click[0]();assert.equal(requests.filter(r=>r.method).length,mutations,'Cancel preserves module');assert(prompt.includes(tables.MODULE[0].ModuleName));
 context.window.confirm=()=>true;delayMutation=true;
 const removing=remove.events.click[0]();await remove.events.click[0]();
 assert.equal(requests.filter(r=>r.method).length,mutations+1,'Double click sends only once');
 const deletion=requests.filter(r=>r.method).at(-1);assert.equal(deletion.body.action,'remove');assert.equal(deletion.body.id,1);assert.equal(deletion.headers['If-Match'],'"v1"');assert.equal(deletion.body.confirmed,true);
 delayMutation=false;resolveMutation({ok:true});await removing;
 nodes().find(n=>n.textContent==='+ Adicionar').events.click[0]();assert(!nodes().some(n=>n.textContent==='Excluir m\u00f3dulo'),'New drafts cannot be deleted');
 snapshot.writable=false;await config.open('legacy/config-tabPage6');assert(!nodes().some(n=>n.textContent==='Excluir m\u00f3dulo'),'Read-only mode has no delete action');snapshot.writable=true;
 resolvePending=true;const pending=config.open('legacy/config-tabPage1');config.clear();resolvePending(structuredClone(snapshot));resolvePending=null;await pending;assert.equal(elements.get('configuration-page').children.length,0);
 assert(config.canOpen('legacy/config-linking'));let linkingMounted=false;context.window.mintLinking={clear(){},async open(host,current){linkingMounted=current();}};await config.open('legacy/config-linking');assert(linkingMounted);assert(nodes().some(n=>n.href==='#legacy/config-linking'&&n['aria-current']==='page'));
 assert(!config.canOpen('legacy/config-database'),'Database connection is not an F2 tab');
 assert(!config.canOpen('legacy/config-invalid'));console.log('PASSOU: 9 abas, 6 subabas de perfis, envio tipado, confirmação, permissões, imagens e resposta obsoleta. DOM simulado.');
}
run().catch(e=>{console.error(e);process.exitCode=1;});
