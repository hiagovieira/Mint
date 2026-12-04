'use strict';
(() => {
  let sequence=0;
  const iso=date=>String(date.getFullYear()).padStart(4,'0')+'-'+String(date.getMonth()+1).padStart(2,'0')+'-'+String(date.getDate()).padStart(2,'0');
  function parse(value){
    if(!/^\d{4}-\d{2}-\d{2}$/.test(value))return null;
    const [year,month,day]=value.split('-').map(Number),date=new Date(2000,0,1,12);
    date.setFullYear(year,month-1,day);return year>0&&iso(date)===value?date:null;
  }
  function shiftMonth(date,step){const next=new Date(date),day=next.getDate();next.setDate(1);next.setMonth(next.getMonth()+step);const last=new Date(next);last.setMonth(last.getMonth()+1);last.setDate(0);next.setDate(Math.min(day,last.getDate()));return next;}
  window.mintPlanningCalendar={create(host,{dateInput,getPlannings,onSelect,canInteract=()=>true}){
    const box=node('div',undefined,'module-planning-calendar');box.setAttribute('role','group');box.setAttribute('aria-label','Calendário de planejamentos');host.append(box);
    let selected=dateInput.value,month=parse(selected)||new Date(),focusDate=selected,dayButtons=new Map();month.setDate(1);
    const titleId='planning-calendar-month-'+(++sequence);
    function render(){
      if(selected!==dateInput.value){selected=dateInput.value;const date=parse(selected);if(date){month=date;month.setDate(1);focusDate=selected;}}
      box.replaceChildren();const plans=new Map();
      for(const [index,plan] of (getPlannings()||[]).entries()){
        if(['DISABLED','CANCELLED'].includes(String(plan.status??plan.Status??'').toUpperCase()))continue;
        const key=String(plan.date??plan.PlannedDate??'').slice(0,10);if(!parse(key))continue;
        if(!plans.has(key))plans.set(key,new Map());plans.get(key).set(String(plan.id??plan.PlanningID??index),plan);
      }
      const heading=node('div',undefined,'module-calendar-heading'),title=node('strong',month.toLocaleDateString('pt-BR',{month:'long',year:'numeric'}));title.id=titleId;title.setAttribute('aria-live','polite');
      function control(text,label,run){const button=node('button',text,'module-calendar-navigation');button.type='button';button.setAttribute('aria-label',label);button.title=label;button.addEventListener('click',()=>{if(canInteract())run();});return button;}
      const previous=control('‹','Mês anterior',()=>navigate(-1)),next=control('›','Próximo mês',()=>navigate(1));heading.append(previous,title,next);box.append(heading);
      const weekdays=node('div',undefined,'module-calendar-weekdays');weekdays.setAttribute('aria-hidden','true');for(const name of ['D','S','T','Q','Q','S','S'])weekdays.append(node('span',name));box.append(weekdays);
      const days=node('div',undefined,'module-calendar-days');days.setAttribute('role','group');days.setAttribute('aria-labelledby',titleId);const buttons=new Map(),today=iso(new Date()),first=new Date(month);dayButtons=buttons;first.setDate(1-first.getDay());
      const focusInMonth=parse(focusDate),tabStop=focusInMonth&&focusInMonth.getMonth()===month.getMonth()&&focusInMonth.getFullYear()===month.getFullYear()?focusDate:iso(month);
      for(let index=0;index<42;index++){
        const date=new Date(first);date.setDate(date.getDate()+index);const key=iso(date);
        if(date.getFullYear()<1||date.getFullYear()>9999){days.append(node('span'));continue;}
        const scheduled=[...(plans.get(key)?.values()??[])],button=node('button',String(date.getDate()),'module-calendar-day');button.type='button';button.dataset.date=key;button.dataset.plannings=String(scheduled.length);button.dataset.outside=String(date.getMonth()!==month.getMonth());button.setAttribute('aria-pressed',String(key===dateInput.value));button.tabIndex=key===tabStop?0:-1;
        const label=date.toLocaleDateString('pt-BR',{day:'numeric',month:'long',year:'numeric'})+' · '+scheduled.length+' planejamento(s)';button.setAttribute('aria-label',label);button.title=label+(scheduled.length?'\n'+scheduled.map(p=>p.name??p.SchedulesName??'Planejamento').join('\n'):'');
        if(key===today)button.setAttribute('aria-current','date');
        if(scheduled.length){const dot=node('span',undefined,'module-calendar-mark');dot.setAttribute('aria-hidden','true');button.append(dot);}
        button.addEventListener('click',()=>{if(!canInteract())return;focusDate=key;if(dateInput.value!==key){dateInput.value=key;onSelect();}render();dayButtons.get(key)?.focus?.();});
        button.addEventListener('keydown',event=>{
          if(!canInteract())return;let target=new Date(date);const step={ArrowLeft:-1,ArrowRight:1,ArrowUp:-7,ArrowDown:7};
          if(event.key in step)target.setDate(target.getDate()+step[event.key]);else if(event.key==='Home')target.setDate(target.getDate()-target.getDay());else if(event.key==='End')target.setDate(target.getDate()+6-target.getDay());else if(event.key==='PageUp'||event.key==='PageDown')target=shiftMonth(target,event.key==='PageUp'?-1:1);else return;
          event.preventDefault();if(target.getFullYear()<1||target.getFullYear()>9999)return;focusDate=iso(target);month=new Date(target);month.setDate(1);render();dayButtons.get(focusDate)?.focus?.();
        });
        buttons.set(key,button);days.append(button);
      }
      box.append(days);
      const footer=node('div',undefined,'module-calendar-footer'),legend=node('small','● Dias com planejamento');footer.append(legend,control('Hoje','Ir para hoje',()=>{const date=new Date();month=new Date(date);month.setDate(1);focusDate=iso(date);if(dateInput.value!==focusDate){dateInput.value=focusDate;onSelect();}render();}));box.append(footer);
      function navigate(step){const next=shiftMonth(month,step);if(next.getFullYear()<1||next.getFullYear()>9999)return;month=next;focusDate=iso(month);render();}
    }
    render();return {render};
  }};
})();
