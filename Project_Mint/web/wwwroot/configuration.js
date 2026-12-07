'use strict';
(() => {
  const ids=['tabPage1','tabPage2','tabPage3','Groupes','tabGreaseUser','tabPage4','tabPage5','tabPage6','tabPage7','linking'];
  const days=['Segunda-feira','Terça-feira','Quarta-feira','Quinta-feira','Sexta-feira','Sábado','Domingo'];
  let snapshot=null, generation=0, editorSequence=0;
  const make=(tag,text,cls)=>node(tag,text,cls);
  function button(text,click,cls='quiet') { const b=make('button',text,cls);b.type='button';b.addEventListener('click',click);return b; }
  function message(text,error=false) {const p=make('p',text,error?'config-message config-error':'config-message');p.setAttribute('role',error?'alert':'status');return p;}
  function allowed(tab) {return snapshot.writable&&(!['USERS','GROUPES'].includes(tab.table)||state.session?.mode!=='legado'||state.session.permissions?.includes('AdminPassword'));}
  function valuesFor(tab,row) {
    const values={...row};
    if(tab.table==='GROUPES')Object.assign(values,snapshot.tables.USER_RIGHT.find(r=>String(r.GroupesID)===String(row.GroupeID))||{});
    return values;
  }
  function defaults(tab) {
    const row={};for(const f of tab.fields)row[f.name]=f.type==='boolean'?false:f.options?f.options.split('|')[0].split('=')[0]:'';
    if(tab.table==='LUBRICANTS')row.LubricantDensity=0.9;
    if(tab.table==='MODULE')Object.assign(row,{IncremGrease:655,P0ref:0,PMAXref:4095,PMAX:70000});
    if(tab.table==='CONFIG_PLANNING')Object.assign(row,{Quotidiennement:'1;2;3;4;5',Hebdo:'1',DeuxHebdo:'2;4',Mensuel_Annuel:'1',WeekMensuel_Annuel:'0'});
    return row;
  }
  function field(f,value) {
    const wrap=make(['days','day','two-days'].includes(f.type)?'div':'label',undefined,'config-field');wrap.append(make('span',f.label));let input;
    if(['days','day','two-days'].includes(f.type)) {
      input=make('div',undefined,'config-days');const selected=String(value??'').split(';');
      days.forEach((name,i)=>{const label=make('label'),check=make('input');check.type=f.type==='day'?'radio':'checkbox';check.name=f.name;check.value=String(i+1);check.checked=selected.includes(check.value);label.append(check,make('span',name));input.append(label);});
      return {wrap:wrapAppend(wrap,input),read:()=>[...input.querySelectorAll('input:checked')].map(i=>i.value).join(';'),disable:()=>{for(const c of input.querySelectorAll('input'))c.disabled=true;}};
    }
    if(f.options||f.reference) {
      input=make('select');input.append(new Option('Selecione…',''));
      if(f.options)for(const entry of f.options.split('|')){const [v,label]=entry.split('=');input.append(new Option(label,v));}
      else {const key=f.reference==='LANGUAGES'?'LanguageName':f.reference==='GROUPES'?'GroupeID':'LubricantID';const display=f.reference==='LANGUAGES'?'LanguageName':f.reference==='GROUPES'?'GroupeName':'LubricantName';for(const r of snapshot.tables[f.reference]||[])input.append(new Option(r[display],r[key]));}
    } else {input=make('input');input.type=f.type==='boolean'?'checkbox':f.type==='password'?'password':['integer','numeric-string','decimal'].includes(f.type)?'number':'text';}
    input.name=f.name;input.autocomplete=f.type==='password'?'new-password':'off';
    if(f.type==='boolean'){input.checked=value===true;wrap.classList.add('config-check');}else input.value=f.type==='password'?'':value??'';
    input.required=f.required;input.maxLength=f.maxLength??255;
    if(f.min!==null&&f.min!==undefined)input.min=f.min;if(f.max!==null&&f.max!==undefined)input.max=f.max;
    if(f.type==='decimal'){input.min='0.01';input.max='9999';input.step='0.01';}
    if(f.type==='readonly')input.readOnly=true;
    return {wrap:wrapAppend(wrap,input),input,read:()=>f.type==='boolean'?input.checked:f.type==='integer'?Number(input.value):f.type==='decimal'?Number(input.value):input.value,disable:()=>input.disabled=true};
  }
  function wrapAppend(wrap,input){wrap.append(input);return wrap;}
  async function perform(tab,action,row,values,confirmed,image,version=snapshot.version) {
    const result=await api('/configuration/action','POST',{tab:tab.id,action,id:row?.[tab.key],values,confirmed,...(image?{image}:{})},{'If-Match':version});
    state.data={};state.referenceData={};await window.mintPlant?.load();return result;
  }
  function imageData(file) {return new Promise((resolve,reject)=>{const reader=new FileReader();reader.onload=()=>resolve(String(reader.result).split(',')[1]);reader.onerror=()=>reject(new Error('Falha ao ler a imagem.'));reader.readAsDataURL(file);});}
  function operationDialog(tab,row,kind) {
    const owner=generation,token=state.request,version=snapshot.version;let busy=false;
    const dialog=make('dialog',undefined,'config-dialog'),form=make('form'),error=message('',true),fields={};
    form.append(make('h2',kind==='replace'?'Substituir lubrificante':'Converter quantidades da planta'));
    form.append(make('p',kind==='replace'?'Cria um novo lubrificante, atualiza os pontos e módulos vinculados e desativa o anterior.':'Converte as quantidades de todos os pontos entre gr e cm³ usando a densidade de cada lubrificante. Valores são arredondados para duas casas.'));
    const definitions=kind==='replace'?tab.fields:[snapshot.tabs[0].fields.find(f=>f.name==='GreaseUnity')];
    for(const f of definitions){const c=field(f,kind==='replace'?defaults(tab)[f.name]:row[f.name]);fields[f.name]=c;form.append(c.wrap);}
    const confirm=make('input');confirm.type='checkbox';confirm.required=true;const label=make('label',undefined,'config-confirm');label.append(confirm,make('span','Confirmo a alteração em todos os registros afetados.'));form.append(label,error);
    const actions=make('div',undefined,'config-actions'),submit=make('button','Confirmar operação');submit.type='submit';actions.append(button('Cancelar',()=>{dialog.close();dialog.remove();}),submit);form.append(actions);dialog.append(form);document.body.append(dialog);dialog.showModal();
    form.addEventListener('submit',async event=>{event.preventDefault();if(busy)return;if(owner!==generation||token!==state.request||version!==snapshot?.version){error.textContent='Esta janela ficou desatualizada. Feche e revise a configuração.';return;}busy=true;submit.disabled=true;try{await perform(tab,kind,row,Object.fromEntries(Object.entries(fields).map(([n,c])=>[n,c.read()])),confirm.checked);dialog.close();dialog.remove();if(owner===generation&&token===state.request)await open('legacy/config-'+tab.id);}catch(e){error.textContent=e.message;submit.disabled=false;}finally{busy=false;}});
    dialog.addEventListener('cancel',()=>dialog.remove());
  }
  function sessionWarningEditor(host,mount,editable,current){
    const form=make('form'),group=make('div',undefined,'config-session-countdown');
    form.id='session-warning-form-'+generation+'-'+editorSequence;form.hidden=true;
    const control=field({name:'warningSeconds',label:'Contagem regressiva após o aviso (segundos)',type:'integer',required:true,min:5,max:300},10);
    control.input.disabled=true;control.input.setAttribute('form',form.id);
    const feedback=message('Carregando tempo do aviso...'),save=make('button','Salvar tempo do aviso');save.type='submit';save.setAttribute('form',form.id);save.disabled=true;
    group.append(control.wrap,message('De 5 a 300 segundos para permanecer conectado depois que o aviso aparece.'),feedback,save);mount.classList.add('config-session-grid');mount.append(group);host.append(form);

    let busy=false,loaded=false;
    api('/configuration/session-warning').then(data=>{if(!current())return;control.input.value=data.warningSeconds??10;loaded=true;control.input.disabled=save.disabled=!editable;feedback.textContent='';}).catch(e=>{if(current())feedback.textContent=e.message;});
    form.addEventListener('submit',async event=>{
      event.preventDefault();if(!editable||!loaded||busy||!current())return;
      const value=control.read();if(!Number.isInteger(value)||value<5||value>300){feedback.textContent='Informe de 5 a 300 segundos.';return;}
      busy=true;save.disabled=true;
      try{await api('/configuration/session-warning','POST',{warningSeconds:value,confirmed:true});await window.mintRuntime?.refresh();if(current())feedback.textContent='Tempo do aviso salvo.';}
      catch(e){if(current())feedback.textContent=e.message;}
      finally{busy=false;if(current())save.disabled=!editable;}
    });
  }
  function editor(tab,row,create,host) {
    const owner=generation,token=state.request,sequence=++editorSequence,version=snapshot.version;let busy=false;
    const current=()=>owner===generation&&token===state.request&&sequence===editorSequence;
    host.replaceChildren();const form=make('form',undefined,'config-editor'),fields={},values=valuesFor(tab,row),error=message('',true),sections=new Map();
    const editable=allowed(tab)&&!(tab.table==='USERS'&&!create&&String(row.Login).toLowerCase()==='admin');
    if(tab.table==='CONFIG')values.TransfertAllData=true;
    const summary=make('div',undefined,'config-editor-heading');summary.append(make('strong',create?'Novo registro':tab.singleton?'Preferências do sistema':row[tab.display]||'Registro sem nome'));if(!create&&!tab.singleton)summary.append(make('small','Identificação '+row[tab.key]));form.append(summary);
    for(const sourceField of tab.fields) {
      const f=tab.table==='CONFIG'&&sourceField.name==='TimeOutLogOut'?{...sourceField,label:'Tempo de inatividade até aparecer o aviso (segundos)',section:'Sessão inativa'}:sourceField;
      if(!sections.has(f.section)) {const group=make('fieldset',undefined,'config-fieldset');group.append(make('legend',f.section));const grid=make('div',undefined,'config-grid');group.append(grid);form.append(group);sections.set(f.section,grid);
        if(tab.table==='GROUPES'&&f.section!=='Dados'){const tools=make('div',undefined,'config-bulk');for(const [text,checked] of [['Permitir todos',true],['Negar todos',false]])tools.append(button(text,()=>{for(const i of grid.querySelectorAll('input[type="checkbox"]'))if(!i.disabled)i.checked=checked;}));group.prepend(tools);}
      }
      const c=field(f,values[f.name]);fields[f.name]=c;if(!editable||f.name==='TransfertAllData')c.disable();sections.get(f.section).append(c.wrap);
      if(tab.table==='CONFIG'&&f.name==='TimeOutLogOut'){
        const help=make('small','De 0 a 7200 segundos. Ex.: 600 = 10 minutos. 0 desativa o aviso e o encerramento por inatividade. Use Salvar alterações para aplicar.','config-field-help'),preview=make('small',undefined,'config-field-help');help.id='session-idle-help';c.input.setAttribute('aria-describedby',help.id);
        const describe=()=>{const seconds=Number(c.input.value);preview.textContent=!Number.isInteger(seconds)||seconds<0||seconds>7200?'Informe de 0 a 7200 segundos.':seconds===0?'Aviso de inatividade desativado.':'A mensagem “Sessão inativa” aparecerá após '+seconds+' segundos sem interação.';};
        c.input.addEventListener('input',describe);describe();c.wrap.append(help,preview);
      }

    }
    let upload;
    if(tab.table==='NIPPLES') {
      fields.ImgPath.input.readOnly=true;fields.ImgPath.input.required=false;
      if(!create&&row.ImgPath){const img=make('img',undefined,'config-type-image');img.src='/api/configuration/image/'+row.NumNipple;img.alt='Imagem do tipo de ponto';img.addEventListener('error',()=>{img.hidden=true;});form.prepend(img);}
      const label=make('label','Enviar imagem (PNG, JPEG, GIF ou BMP, até 1 MB)','config-field');upload=make('input');upload.type='file';upload.accept='image/png,image/jpeg,image/gif,image/bmp';upload.required=create;upload.disabled=!editable;label.append(upload);form.append(label);
    }
    if(tab.table==='USERS')form.append(message('A senha existente nunca é exibida. Deixe em branco para mantê-la. O usuário ADMIN permanece protegido, como no legado.'));
    let moduleConnection;
    if(tab.table==='MODULE'&&editable)moduleConnection=window.mintHardware?.attach(form,fields.NumSerie.input,{alive:current,isBusy:()=>busy});
    if(tab.table==='CONFIG')form.append(message('O idioma é aplicado à interface web. O log é gravado na pasta configurada, em LogFile, no servidor web. A unidade padrão não converte os pontos; use “Converter quantidades”.'));
    let repeat;
    if(tab.table==='USERS'&&editable){const label=make('label','Repita a nova senha','config-field');repeat=make('input');repeat.type='password';repeat.autocomplete='new-password';label.append(repeat);form.append(label);}
    const confirm=make('input');confirm.type='checkbox';confirm.required=true;confirm.disabled=!editable;const consent=make('label',undefined,'config-confirm');consent.append(confirm,make('span','Revisei os dados e confirmo esta alteração.'));form.append(consent,error);
    const actions=make('div',undefined,'config-actions'),save=make('button',create?'Adicionar':'Salvar alterações');save.type='submit';save.disabled=!editable;
    actions.append(button('Recarregar / cancelar',()=>open('legacy/config-'+tab.id)),save);form.append(actions);
    if(!create&&editable&&!tab.singleton&&tab.table!=='GROUPES')actions.append(button(tab.status?'Desativar':'Remover',async()=>{
      if(busy||!current())return;
      if(!confirm.checked){error.textContent='Marque a confirmação antes de continuar.';return;}
      if(!window.confirm(tab.status?'Desativar este registro? O histórico será preservado.':'Remover definitivamente este registro do banco?'))return;
      busy=true;save.disabled=true;try{await perform(tab,'delete',row,{},true);if(current())await open('legacy/config-'+tab.id);}catch(e){error.textContent=e.message;save.disabled=false;}finally{busy=false;}
    },'config-danger'));
    if(!create&&editable&&tab.table==='MODULE'){
      const remove=button('Excluir módulo',async()=>{
        if(busy||!current())return;
        if(moduleConnection?.busy){error.textContent='Aguarde a comunicação com o módulo antes de excluir.';return;}
        if(!confirm.checked){error.textContent='Marque a confirmação antes de continuar.';return;}
        if(String(row.Statut).trim()!=='DISABLED'){error.textContent='Desative e salve o módulo antes de excluir definitivamente o cadastro.';return;}
        if(!window.confirm('Excluir definitivamente o módulo “'+(row.ModuleName||row[tab.key])+'” (série '+(row.NumSerie||'não informada')+') do banco? Esta ação não pode ser desfeita. O equipamento físico não será apagado.'))return;
        busy=true;save.disabled=true;remove.disabled=true;error.textContent='';
        try{await perform(tab,'remove',row,{},true,undefined,version);if(current()){await open('legacy/config-'+tab.id);$('status').textContent='Módulo excluído.';}}
        catch(e){if(current()){error.textContent=e.message;error.scrollIntoView?.({block:'nearest',behavior:'smooth'});save.disabled=false;remove.disabled=false;}}finally{busy=false;}
      },'config-danger');
      actions.append(remove);
      form.append(message('Excluir módulo remove apenas o cadastro, sem apagar o equipamento ou a rota. Desative-o primeiro. Duplicados podem ser removidos; o último cadastro de uma série com histórico ou rota enviada é preservado.'));
    }
    if(!create&&editable&&tab.table==='LUBRICANTS')actions.append(button('Substituir por novo…',()=>operationDialog(tab,row,'replace')));
    if(editable&&tab.table==='CONFIG')actions.append(button('Converter quantidades…',()=>operationDialog(tab,row,'convert')));
    if(!editable)form.append(message(snapshot.writable?'Este cadastro é protegido ou seu perfil não permite editá-lo.':'Edição desabilitada no servidor.'));
    host.append(form);
    if(tab.table==='CONFIG'&&sections.has('Sessão inativa'))sessionWarningEditor(host,sections.get('Sessão inativa'),editable,current);
    form.addEventListener('submit',async event=>{
      event.preventDefault();if(!editable||busy||!current())return;if(moduleConnection?.busy){error.textContent='Aguarde a identificação do número de série antes de salvar o cadastro.';return;}busy=true;save.disabled=true;error.textContent='';
      try {
        const values=Object.fromEntries(tab.fields.filter(f=>f.type!=='readonly').map(f=>[f.name,fields[f.name].read()]));
        if(repeat&&values.Password!==repeat.value)throw new Error('As senhas não conferem.');
        let image;if(upload?.files[0]){if(upload.files[0].size>1024*1024)throw new Error('A imagem deve ter até 1 MB.');image=await imageData(upload.files[0]);}
        if(!current())return;
        await perform(tab,create?'create':'save',row,values,confirm.checked,image,version);
        if(tab.table==='CONFIG')await window.mintRuntime?.refresh();
        if(repeat)repeat.value='';if(fields.Password)fields.Password.input.value='';
        if(current()){await open('legacy/config-'+tab.id);$('status').textContent='Configuração salva.';}
      }catch(e){error.textContent=e.message;save.disabled=false;}finally{busy=false;}
    });
  }
  async function open(route,item,token=state.request) {
    window.mintLinking?.clear();const gen=++generation,page=$('configuration-page');page.replaceChildren(message('Carregando configurações…'));$('page-title').textContent='F2 · Configuração';document.title='SLI | Configuração';
    for(const d of document.querySelectorAll?.('.config-dialog')||[])d.remove();
    try {
      if(route==='legacy/config-database'){await databaseEditor(page,()=>gen===generation&&token===state.request);return;}
      const data=await api('/configuration');if(gen!==generation||token!==state.request)return;snapshot=data;
      const id=route.startsWith('legacy/rights-')?'Groupes':route.startsWith('legacy/config-')?route.slice('legacy/config-'.length):'tabPage1';const linking=id==='linking';const tab=linking?{id:'linking'}:data.tabs.find(t=>t.id===id)||data.tabs[0];
      page.replaceChildren();const nav=make('nav',undefined,'config-tabs');nav.setAttribute('aria-label','Abas de configuração');for(const t of [...data.tabs,{id:'linking',label:'Vincula\u00e7\u00e3o'}]){const a=make('a',t.label,t.id===tab.id?'active':'');a.href='#legacy/config-'+t.id;if(t.id===tab.id)a.setAttribute('aria-current','page');nav.append(a);}page.append(nav);
      if(linking){await window.mintLinking.open(page,()=>gen===generation&&token===state.request);return;}
      const layout=make('div',undefined,tab.singleton?'config-layout config-single':'config-layout'),detail=make('div',undefined,'config-detail');
      let selectedRow=data.tables[tab.table][0];
      if(!tab.singleton) {
        const list=make('div',undefined,'config-list'),search=make('input'),items=make('div');search.type='search';search.placeholder='Pesquisar '+tab.label.toLowerCase();search.setAttribute('aria-label','Pesquisar registros');list.append(search);
        if(tab.create){const add=button('+ Adicionar',()=>{selectedRow=null;renderList();editor(tab,defaults(tab),true,detail);},'config-add');add.disabled=!allowed(tab);list.append(add);}
        function renderList(){items.replaceChildren();const rows=data.tables[tab.table].filter(r=>String(r[tab.display]||r[tab.key]).toLocaleLowerCase().includes(search.value.toLocaleLowerCase()));for(const row of rows){const b=button(row[tab.display]||'Registro '+row[tab.key],()=>{selectedRow=row;renderList();editor(tab,row,false,detail);},'config-list-item');if(row===selectedRow){b.classList.add('active');b.setAttribute('aria-current','true');}if(tab.status&&row[tab.status]!=='ACTIVATED')b.append(make('small','Desativado'));items.append(b);}if(!rows.length)items.append(message('Nenhum registro encontrado.'));}
        search.addEventListener('input',renderList);list.append(items);renderList();layout.append(list);
      }
      layout.append(detail);page.append(layout);const rows=data.tables[tab.table];if(rows.length)editor(tab,rows[0],false,detail);else if(tab.singleton)editor(tab,defaults(tab),false,detail);else detail.append(message('Nenhum registro cadastrado.'));
    }catch(e){if(gen===generation&&token===state.request)page.replaceChildren(message(e.message,true),button('Tentar novamente',()=>open(route,item)));}
  }
  window.mintConfiguration={canOpen:(route,item)=>item?.id==='configToolStripMenuItem'||route.startsWith('legacy/rights-')&&['GroupeInfo','Configuration','Administration','Planification','Rapports','module'].includes(route.slice('legacy/rights-'.length))||route.startsWith('legacy/config-')&&ids.includes(route.slice('legacy/config-'.length)),open,clear:()=>{window.mintLinking?.clear();generation++;snapshot=null;$('configuration-page').replaceChildren();for(const d of document.querySelectorAll?.('.config-dialog')||[])d.remove();}};
})();
