const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
class Element{
 constructor(tag,text,cls){this.tag=tag;this.textContent=text;this.className=cls;this.children=[];this.events={};this.value='';}
 append(...v){this.children.push(...v);}replaceChildren(...v){this.children=v;}setAttribute(k,v){this[k]=v;}addEventListener(k,f){this.events[k]=f;}reportValidity(){return true;}
}
const elements=new Map(),requests=[],state={request:1,session:{mode:'sqlserver',permissions:['ConfigSite','AdminPassword']}};
const get=id=>{if(!elements.has(id))elements.set(id,new Element('section'));return elements.get(id);};
const walk=n=>[n,...n.children.flatMap(walk)];let defer=null;
const context={window:{},document:{title:''},state,$:get,node:(...v)=>new Element(...v),api:async(p,method,body)=>{requests.push({p,method,body});if(defer)return new Promise(r=>defer=r);return method?{message:'OK'}:{server:'TEST\\SQL',database:'SLI',integratedSecurity:true,user:'',hasPassword:true};}};
vm.runInNewContext(fs.readFileSync('web/wwwroot/database-settings.js','utf8'),context);
(async()=>{
 const page=context.window.mintDatabaseSettings,nodes=()=>walk(get('database-settings-page'));
 await page.open();assert.equal(get('page-title').textContent,'Banco de dados');assert.equal(requests[0].p,'/database/connection');assert(!requests.some(r=>r.p==='/configuration'),'Standalone page does not depend on F2 snapshot');
 assert.equal(nodes().find(n=>n.name==='server').value,'TEST\\SQL');assert.equal(nodes().find(n=>n.name==='password').value,'');assert(nodes().find(n=>n.name==='user').disabled);
 const auth=nodes().find(n=>n.type==='checkbox');auth.checked=false;auth.events.change();assert(!nodes().find(n=>n.name==='password').disabled);
 nodes().find(n=>n.name==='user').value='tester';nodes().find(n=>n.name==='password').value='secret';await nodes().find(n=>n.textContent==='Testar conexão').events.click();assert.equal(requests.at(-1).p,'/database/connection/test');assert.equal(requests.at(-1).body.integratedSecurity,false);
 nodes().find(n=>n.tag==='form').events.submit({preventDefault(){}});await new Promise(setImmediate);assert.equal(requests.at(-1).p,'/database/connection');assert.equal(nodes().find(n=>n.name==='password').value,'','Successful save clears secret');
 state.session.permissions=['ConfigSite'];const count=requests.length;await page.open();assert.equal(requests.length,count,'Non-administrator cannot open form');assert(!nodes().some(n=>n.tag==='form'));
 state.session={mode:'demonstracao',permissions:[]};assert(!page.allowed(),'Local mode does not bypass administrator requirement');state.session={mode:'sqlserver',permissions:['ConfigSite','AdminPassword']};defer=true;const pending=page.open();page.clear();defer({server:'late'});defer=null;await pending;assert.equal(get('database-settings-page').children.length,0,'Late result cannot resurrect page after navigation');
 const config=fs.readFileSync('web/wwwroot/configuration.js','utf8'),shell=fs.readFileSync('web/wwwroot/shell-ui.js','utf8');assert(!config.includes("{id:'database'"));assert(shell.includes("settings.href='#database-settings'"));
 console.log('PASS: standalone database page, header gear route, no F2 dependency/tab, authentication, test/save, secret clearing and navigation race. Simulated DOM.');
})().catch(e=>{console.error(e);process.exitCode=1;});
