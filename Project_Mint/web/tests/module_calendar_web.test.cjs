const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict'),path=require('node:path');
class Element{
 constructor(tag,text,cls){Object.assign(this,{tag,textContent:text,className:cls,children:[],dataset:{},events:{},value:''});}
 append(...nodes){this.children.push(...nodes);}replaceChildren(...nodes){this.children=nodes;}setAttribute(key,value){this[key]=value;}addEventListener(key,fn){this.events[key]=fn;}focus(){this.focused=true;}
}
const flatten=nodes=>nodes.flatMap(n=>[n,...flatten(n.children)]);
const context=vm.createContext({window:{},node:(...args)=>new Element(...args)});
vm.runInContext(fs.readFileSync(path.join(__dirname,'../wwwroot/module-calendar.js'),'utf8'),context);
const host=new Element('div'),dateInput=new Element('input');dateInput.value='2024-02-15';let selected=0,interactive=true;
let plans=[{id:1,name:'Route A',date:'2024-02-29'},{id:2,name:'Route B',date:'2024-02-29'},{id:2,name:'Route B',date:'2024-02-29'},{id:3,name:'Other day',date:'2024-02-20'},{id:4,date:'2024-02-16',status:'DISABLED'},{id:5,date:'2024-02-30'}];
const calendar=context.window.mintPlanningCalendar.create(host,{dateInput,getPlannings:()=>plans,onSelect:()=>selected++,canInteract:()=>interactive});
const nodes=()=>flatten(host.children),day=key=>nodes().find(n=>n.dataset.date===key),click=element=>element.events.click();
assert.equal(nodes().filter(n=>n.className==='module-calendar-day').length,42);
assert.equal(day('2024-02-29').dataset.plannings,'2','Leap day supports multiple distinct plannings');
assert(day('2024-02-29').title.includes('Route A'));assert(day('2024-02-29').title.includes('Route B'));
assert.equal(day('2024-02-16').dataset.plannings,'0','Disabled planning not marked');
assert.equal(day('2024-02-15')['aria-pressed'],'true');
click(day('2024-02-29'));assert.equal(dateInput.value,'2024-02-29');assert.equal(selected,1);assert(day('2024-02-29').focused,'Focus returns to the newly rendered day');
assert.equal(nodes().filter(n=>n.className==='module-calendar-day'&&n.tabIndex===0).length,1,'One calendar tab stop');
click(nodes().find(n=>n['aria-label']==='Próximo mês'));assert(nodes().some(n=>n.tag==='strong'&&n.textContent.includes('março')));assert.equal(dateInput.value,'2024-02-29','Month browsing does not change selection');
click(nodes().find(n=>n['aria-label']==='Mês anterior'));assert.equal(day('2024-02-29').dataset.plannings,'2');
let prevented=false;day('2024-02-28').events.keydown({key:'ArrowRight',preventDefault(){prevented=true;}});assert(prevented);assert(day('2024-02-29').focused);
dateInput.value='2024-01-15';calendar.render();click(nodes().find(n=>n['aria-label']==='Mês anterior'));assert(nodes().some(n=>n.tag==='strong'&&n.textContent.includes('2023')),'Month navigation crosses year boundary');
interactive=false;click(day('2023-12-15'));assert.equal(dateInput.value,'2024-01-15','Busy operation prevents date changes');interactive=true;
dateInput.value='2024-02-15';plans=[];calendar.render();assert.equal(day('2024-02-29').dataset.plannings,'0','Refresh removes obsolete planning highlights');
console.log('PASSOU: calendário marcado, múltiplos planejamentos, bissexto, teclado, foco, navegação anual, atualização e bloqueio durante operação. DOM simulado.');
