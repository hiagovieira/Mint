'use strict';
window.mintPlant=(()=>{
  let generation=0,model=null,loadedSource=null,version=null,selected=null,dragged=null;
  let referenceRows={};
  const number=new Intl.NumberFormat('pt-BR',{maximumFractionDigits:8});
  function reference(entity,id){
    const specs={MACHINERY:['MachineID','MachineName'],COMPONENTS:['ComponentID','ComponentName'],LUBRICANTS:['LubricantID','LubricantName'],GROUP_TRANSPONDERS:['NumGroupTransponder','Nom']};
    const spec=specs[entity],row=spec&&(referenceRows[entity]||[]).find(r=>String(r[spec[0]])===String(id));
    return row?.[spec[1]]||'#'+id;
  }
  function valueLabel(field,value){
    if(value===null||value===undefined||value==='')return 'Não informado';
    if(field.reference)return reference(field.reference,value);
    if(field.name==='PointType')return Number(value)===2?'Ponto / bloco de lubrificação':'Ponto individual';
    const labels={ACTIVATED:'Ativo',DISABLED:'Desativado',CANCELLED:'Cancelado',Stopped:'Parado',Started:'Em operação','Jour(s)':'dias','Semaine(s)':'semanas',Mois:'meses','Année(s)':'anos',gr:'g'};
    if(labels[value])return labels[value];
    if(field.type==='date'&&/^\d{4}-\d{2}-\d{2}/.test(value)){const [y,m,d]=value.slice(0,10).split('-');return d+'/'+m+'/'+y;}
    return typeof value==='number'?number.format(value):String(value);
  }
  const levels={MACHINERY:['MachineID','MachineName','Linha / seção'],COMPONENTS:['ComponentID','ComponentName','Equipamento'],TRANSPONDERS:['TransponderID','TransponderName','Ponto de lubrificação']};
  const writable=()=>!state.readOnly||state.databaseStatus?.treeWritesEnabled===true;
  const sort=items=>items.sort((a,b)=>a.label.localeCompare(b.label,'pt-BR',{numeric:true}));
  function build(data){
    let orphan=0;
    const create=(entity,row)=>({entity,row,id:String(row[levels[entity][0]]),label:String(row[levels[entity][1]]||'#'+row[levels[entity][0]]),children:[]});
    const machines=new Map((data.tables.MACHINERY||[]).map(row=>{const n=create('MACHINERY',row);return[n.id,n];}));
    const components=new Map();
    for(const row of data.tables.COMPONENTS||[]){const n=create('COMPONENTS',row);components.set(n.id,n);const parent=machines.get(String(row.MachineryID));if(parent)parent.children.push(n);else orphan++;}
    const points=new Map((data.tables.TRANSPONDERS||[]).map(row=>{const n=create('TRANSPONDERS',row);return[n.id,n];}));
    const children=new Map(),parents=new Set();
    for(const link of data.blocks||[]){
      if(String(link.parent)==='-1'){parents.add(String(link.child));continue;}
      const list=children.get(String(link.parent))||new Set();list.add(String(link.child));children.set(String(link.parent),list);
    }
    // Como AddSubComponentNodesToTreeView: tipo 1 é ponto; tipo 2 pai com vínculos é bloco.
    for(const point of points.values()){
      const parent=components.get(String(point.row.ComponentID));
      if(!parent){orphan++;continue;}
      if(Number(point.row.PointType)===2 && parents.has(point.id)){
        point.block=true;parent.children.push(point);
        for(const id of children.get(point.id)||[]){
          const child=points.get(id);
          if(child && id!==point.id && child.row.ComponentID===point.row.ComponentID)point.children.push({...child,children:[]});
          else orphan++;
        }
      }else if(Number(point.row.PointType)!==2)parent.children.push(point);
    }
    function order(items){sort(items);for(const n of items)order(n.children);return items;}
    return {label:data.company||'Planta',children:order([...machines.values()]),orphan,restricted:data.restricted||[]};
  }
  function selectNode(item){
    selected=item;
    if(location.hash!=='#overview')location.hash='#overview';
    const target=$('plant-detail');const heading=node('div',undefined,'plant-detail-heading');
    const identity=node('div');identity.append(node('span',item.block?'BLOCO DE LUBRIFICAÇÃO':item.entity?levels[item.entity][2].toLocaleUpperCase('pt-BR'):'ESTRUTURA DA PLANTA','plant-kicker'),node('h3',item.label));
    if(item.id)identity.append(node('span','Identificação #'+item.id,'plant-record-id'));
    heading.append(identity);
    if(item.row)heading.append(node('span',active(item.row)?'Ativo':'Desativado',active(item.row)?'plant-state is-active':'plant-state is-inactive'));
    target.replaceChildren(heading);
    if(item.row?.ComponentID){
      const component=(referenceRows.COMPONENTS||[]).find(r=>String(r.ComponentID)===String(item.row.ComponentID));
      target.append(node('p',[model?.label,component?.MachineryID?reference('MACHINERY',component.MachineryID):'',reference('COMPONENTS',item.row.ComponentID)].filter(Boolean).join(' / '),'plant-breadcrumb'));
    }else if(item.row?.MachineryID)target.append(node('p',[model?.label,reference('MACHINERY',item.row.MachineryID)].filter(Boolean).join(' / '),'plant-breadcrumb'));
    const actions=node('div',undefined,'plant-actions');target.append(actions);
    function action(label,callback,entity,permission='edit'){
      const button=node('button',label,'quiet');button.type='button';
      if(label==='Editar')button.className='plant-action-primary';
      if(label.startsWith('Remover')){button.textContent='Desativar ramo';button.className='plant-action-danger';}
      button.disabled=!writable()||!entityAllowed(permission,entity);
      button.addEventListener('click',()=>Promise.resolve(callback()).catch(error=>{$('status').textContent=error.message;}));actions.append(button);
    }
    if(item.children.length){
      for(const [label,open] of [['Expandir ramo',true],['Recolher ramo',false]]){
        const button=node('button',label,'quiet');button.type='button';button.addEventListener('click',()=>{
          if(item.details){item.details.open=open;for(const child of item.details.querySelectorAll('details'))child.open=open;}
        });actions.append(button);
      }
    }
    if(!item.entity)action('Adicionar linha / seção',()=>edit(null,'MACHINERY',item),'MACHINERY','create');
    if(item.entity==='MACHINERY'){
      action('Adicionar equipamento',()=>edit(null,'COMPONENTS',item),'COMPONENTS','create');
      action('Associar / retirar de grupo',()=>groupForm(item),'GROUP_TRANSPONDERS');
    }
    if(item.entity==='COMPONENTS'){
      action('Adicionar ponto',()=>edit(null,'TRANSPONDERS',item,{PointType:1}),'TRANSPONDERS','create');
      action('Adicionar bloco',()=>edit(null,'TRANSPONDERS',item,{PointType:2}),'TRANSPONDERS','create');
    }
    if(item.block)action('Adicionar ponto ao bloco',()=>edit(null,'TRANSPONDERS',item,{PointType:2,LubricantsID:item.row.LubricantsID,MachineStatus:item.row.MachineStatus,ComponentID:item.row.ComponentID}),'TRANSPONDERS','create');
    if(item.entity){
      action('Editar',()=>edit(item,item.entity),item.entity);
      const disabled=String(item.row.MachineStatut||item.row.ComponentStatus||item.row.Status||'').toUpperCase()==='DISABLED';
      action(disabled?'Reativar ramo':'Remover / desativar ramo',()=>confirmStatus(item,disabled),item.entity,disabled?'edit':'status');
      if(item.entity!=='MACHINERY')action('Copiar para…',()=>copyForm(item),item.entity,'create');
      if(item.entity==='TRANSPONDERS' && !item.block && Number(item.row.PointType)===2)action('Retirar do bloco',()=>perform({action:'detach',entity:item.entity,id:Number(item.id)}),item.entity);
    }
    if(state.readOnly&&!writable())target.append(node('p','Consulta ao SQL real: alterações desta árvore estão bloqueadas.','notice'));
    if(item.children.length){
      const ids={MACHINERY:new Set(),COMPONENTS:new Set(),TRANSPONDERS:new Set()};
      const count=n=>{if(n.entity)ids[n.entity].add(n.id);for(const child of n.children)count(child);};count(item);
      target.append(node('p','Totais visíveis: '+ids.MACHINERY.size+' linha(s), '+ids.COMPONENTS.size+' equipamento(s), '+ids.TRANSPONDERS.size+' ponto(s)/bloco(s).'));
    }
    if(!item.entity){target.append(node('p','Selecione um nó para consultar ou alterar sua estrutura.'));return;}
    const entity=state.catalog.find(e=>e.name===item.entity);
    const fields=entity?.fields||[];const row=item.row;const used=new Set([levels[item.entity][1],'Status','MachineStatut','ComponentStatus']);
    if(item.entity==='TRANSPONDERS'){
      const metrics=node('div',undefined,'plant-summary-cards');
      for(const [label,field,unit,caption] of [
        ['Quantidade de graxa','GreaseQuantity',row.GreaseUnit?valueLabel({name:'GreaseUnit'},row.GreaseUnit):'','Por lubrificação'],
        ['Intervalo','Interval',row.IntervalUnit?valueLabel({name:'IntervalUnit'},row.IntervalUnit):'','Frequência programada'],
        ['Pressão de referência','RefPressure','bar','Parâmetro de referência']]){
        const card=node('div',undefined,'plant-summary-card');card.append(node('span',label),node('strong',row[field]===null||row[field]===undefined?'Não informado':number.format(row[field])+(unit?' '+unit:'')),node('small',caption));metrics.append(card);used.add(field);
      }used.add('GreaseUnit');used.add('IntervalUnit');target.append(metrics);
    }
    const groups=[
      ['Identificação e vínculos',['RFID','MachineryID','ComponentID','LubricantsID','RoadsID','PointType','DrawingNumber','NippleRef','MachineNumber']],
      ['Parâmetros de operação',['MachineStatus','FirstFilling','DangerLevel']],
      ['Tolerâncias e alertas',['IntervalTolerance','GreaseTolerance','PressureTolerance','AnomalieFuite','AnomalieBouchon']],
      ['Histórico e observações',['CreationDate','LastLubricationDate','MachineDesc','ComponentDesc','Comment']]
    ];
    const grid=node('div',undefined,'plant-info-grid');
    function section(title,selectedFields){
      const present=selectedFields.filter(f=>!used.has(f.name)&&row[f.name]!==null&&row[f.name]!==undefined&&row[f.name]!=='');if(!present.length)return;
      const card=node('section',undefined,'plant-info-card');card.append(node('h4',title));const list=node('dl');
      for(const field of present){used.add(field.name);const label=field.name==='PointType'?'Tipo de ponto':field.label;
        list.append(node('dt',label),node('dd',valueLabel(field,row[field.name])));
      }card.append(list);grid.append(card);
    }
    for(const [title,names] of groups)section(title,fields.filter(f=>names.includes(f.name)));
    section('Outras informações',fields);target.append(grid);
    const link=node('a','Ver lista de cadastros deste nível →','plant-list-link');link.href='#'+item.entity;target.append(link);
  }
  async function perform(request){
    const source=state.source,stamp=version;
    if(!writable())throw new Error('SQL Server está em somente leitura.');
    const result=await api('/plant-tree/action','POST',request,{'If-Match':stamp});
    if(source!==state.source)return result;
    state.data={};state.versions={};await load();
    $('status').textContent='Operação concluída '+(source==='sqlserver'?'no SQL Server':'em dados locais')+'. '+result.changed+' registro(s) afetado(s).';
    return result;
  }
  async function edit(item,entityName,parent=null,preset={}){
    const entity=state.catalog.find(e=>e.name===entityName);if(!entity)throw new Error('Cadastro indisponível para este perfil.');
    const source=state.source,stamp=version;
    if(entity.fields.some(f=>f.reference&&!state.catalog.some(e=>e.name===f.reference))){
      const lookup=await api('/plant-tree/lookups');state.referenceCatalog=lookup.entities;state.referenceData=lookup.items;
    }
    for(const reference of new Set(entity.fields.map(f=>f.reference).filter(Boolean))){
      const referenced=state.catalog.find(e=>e.name===reference);
      if(referenced)await loadData(referenced);
      else if(!state.referenceCatalog?.some(e=>e.name===reference))throw new Error('Seu perfil não permite consultar uma dependência: '+reference);
    }
    if(source!==state.source)throw new Error('A fonte foi alterada. Reabra a operação.');
    state.current=entity;openEditor(item?.row||null,true);
    if(!$('editor').open)return;
    const defaults={...preset};
    if(parent?.entity==='MACHINERY')defaults.MachineryID=Number(parent.id);
    if(parent?.entity==='COMPONENTS')defaults.ComponentID=Number(parent.id);
    if(!item){
      defaults[entityName==='MACHINERY'?'MachineStatut':entityName==='COMPONENTS'?'ComponentStatus':'Status']='ACTIVATED';
      for(const [field,value] of Object.entries(defaults)){const input=$('field-'+field);if(input)input.value=value??'';}
    }
    state.treeEdit={action:item?'edit':'create',entity:entityName,id:item?Number(item.id):0,parentEntity:parent?.entity||'',parentId:Number(parent?.id||0),version:stamp,source};
  }
  async function saveEditor(values,context){
    if(context.source!==state.source)throw new Error('Fonte alterada. Reabra a operação.');
    const {version:stamp,source,...request}=context;
    const result=await api('/plant-tree/action','POST',{...request,values},{'If-Match':stamp});
    if(source===state.source){state.data={};state.versions={};await load();$('status').textContent='Cadastro salvo '+(source==='sqlserver'?'no SQL Server.':'nos dados locais.');}
    return result;
  }
  function confirmStatus(item,reactivate){
    selectNode(item);
    const panel=node('form',undefined,'plant-confirm');const count=item.children.reduce((sum,c)=>sum+1+c.children.length,0);
    panel.append(node('p',(reactivate?'Reativar':'Desativar')+' “'+item.label+'” e seus descendentes? Nenhum registro será apagado.'));
    const label=node('label');const confirmation=node('input');confirmation.type='checkbox';confirmation.required=true;
    label.append(confirmation,node('span',' Confirmo a operação em cascata ('+count+' descendente(s) visível(is)).'));panel.append(label);
    const button=node('button','Confirmar');button.type='submit';panel.append(button);
    const cancel=node('button','Cancelar','quiet');cancel.type='button';cancel.addEventListener('click',()=>selectNode(item));panel.append(cancel);
    panel.addEventListener('submit',async event=>{event.preventDefault();if(!confirmation.checked)return;button.disabled=true;
      try{await perform({action:reactivate?'reactivate':'deactivate',entity:item.entity,id:Number(item.id),cascade:true});}
      catch(error){$('status').textContent=error.message;button.disabled=false;}
    });$('plant-detail').append(panel);
  }
  function copyForm(item,destination=null){
    selectNode(item);
    const all=[];function walk(items){for(const n of items){all.push(n);walk(n.children);}}walk(model.children);
    const destinations=all.filter(n=>item.entity==='COMPONENTS'?n.entity==='MACHINERY':item.block?n.entity==='COMPONENTS':n.entity==='COMPONENTS'||n.block);
    const form=node('form',undefined,'plant-confirm');const label=node('label','Destino da cópia');const select=node('select');select.required=true;
    const blank=node('option','Selecione…');blank.value='';select.append(blank);
    for(const [i,n] of destinations.entries()){const option=node('option',n.label+' · #'+n.id+' · '+(n.block?'Bloco':levels[n.entity][2]));option.value=String(i);select.append(option);if(destination?.entity===n.entity&&destination?.id===n.id)select.value=String(i);}label.append(select);form.append(label);
    form.append(node('p','O original será preservado. Equipamentos/blocos copiam seus descendentes; RFID não é duplicado nem programado.'));
    const submit=node('button','Copiar');submit.type='submit';form.append(submit);
    form.addEventListener('submit',async event=>{event.preventDefault();if(select.value==='')return;const dest=destinations[Number(select.value)];if(!dest)return;submit.disabled=true;
      try{await perform({action:'copy',entity:item.entity,id:Number(item.id),parentEntity:dest.entity,parentId:Number(dest.id)});}
      catch(error){$('status').textContent=error.message;submit.disabled=false;}
    });$('plant-detail').append(form);
  }
  async function groupForm(item){
    const entity=state.catalog.find(e=>e.name==='GROUP_TRANSPONDERS');if(!entity)throw new Error('Seu perfil não permite consultar grupos.');
    const source=state.source;await loadData(entity);if(source!==state.source)return;selectNode(item);
    const form=node('form',undefined,'plant-confirm'),select=node('select');select.required=true;
    for(const group of state.data.GROUP_TRANSPONDERS||[]){const option=node('option',group.Nom+' · #'+group.NumGroupTransponder);option.value=String(group.NumGroupTransponder);select.append(option);}
    form.append(node('p','Associar ou retirar esta linha/seção de uma rota. Os pontos são reconciliados por lubrificante e estado.'),select);
    for(const [label,operation] of [['Associar','group-add'],['Retirar do grupo','group-remove']]){
      const button=node('button',label,'quiet');button.type='button';button.addEventListener('click',async()=>{if(!select.value)return;button.disabled=true;
        try{await perform({action:operation,entity:'MACHINERY',id:Number(item.id),parentEntity:'GROUP_TRANSPONDERS',parentId:Number(select.value)});}
        catch(error){$('status').textContent=error.message;button.disabled=false;}
      });form.append(button);
    }$('plant-detail').append(form);
  }
  function render(){
    const target=$('plant-tree');target.replaceChildren();if(!model)return;
    const term=$('plant-search').value.trim().toLocaleLowerCase('pt-BR');
    const matches=item=>item.label.toLocaleLowerCase('pt-BR').includes(term)||item.id?.includes(term)||item.children.some(matches);
    function branch(item,root=false,showAll=false){
      if(!root && !showAll && term && !matches(item))return null;
      const container=node('li');const selfMatches=!term||item.label.toLocaleLowerCase('pt-BR').includes(term)||item.id?.includes(term);
      const label=node('button',item.label,'plant-node');label.type='button';
      label.addEventListener('click',()=>selectNode(item));
      label.addEventListener('contextmenu',event=>{event.preventDefault();selectNode(item);});
      if(!root)label.title=(item.block?'Bloco':levels[item.entity][2])+' · #'+item.id;
      if(item.row&&!active(item.row))label.className+=' plant-disabled';
      label.draggable=writable()&&['COMPONENTS','TRANSPONDERS'].includes(item.entity);
      label.addEventListener('dragstart',event=>{dragged=item;event.dataTransfer.effectAllowed='copy';event.dataTransfer.setData('text/plain',item.entity+':'+item.id);});
      label.addEventListener('dragend',()=>{dragged=null;});
      function compatibleDrop(){return dragged&&dragged!==item&&writable()&&(dragged.entity==='COMPONENTS'?item.entity==='MACHINERY':dragged.block?item.entity==='COMPONENTS':item.entity==='COMPONENTS'||item.block);}
      label.addEventListener('dragover',event=>{if(compatibleDrop()){event.preventDefault();event.dataTransfer.dropEffect='copy';}});
      label.addEventListener('drop',event=>{if(!compatibleDrop())return;event.preventDefault();const source=dragged;dragged=null;selectNode(source);copyForm(source,item);});
      if(item.children.length){
        const details=node('details');details.open=true;item.details=details;
        const summary=node('summary');summary.append(label,node('small',String(item.children.length),'plant-count'));
        const list=node('ul');for(const child of item.children){const entry=branch(child,false,showAll||(!root&&selfMatches));if(entry)list.append(entry);}
        details.append(summary,list);container.append(details);
      }else container.append(label);
      return container;
    }
    const list=node('ul',undefined,'plant-root');list.append(branch(model,true));target.append(list);
    if(!model.children.length)target.append(node('p','Nenhuma linha / seção cadastrada ou disponível para este perfil.'));
    $('plant-status').textContent=(loadedSource==='sqlserver'?(writable()?'Planta do SQL Server · edição habilitada.':'Planta do SQL Server · somente leitura.'):'Planta dos dados locais isolados.')+
      (model.restricted.length?' Alguns níveis estão restritos pelo seu perfil.':'')+
      (model.orphan?' Há '+model.orphan+' vínculo(s) inconsistente(s), não exibido(s) fora da hierarquia.':'');
  }
  async function load(){
    const token=++generation,source=state.source;
    $('plant-tree').replaceChildren(node('p','Carregando a planta…'));$('plant-status').textContent='';
    $('plant-detail').replaceChildren();model=null;
    try{
      const [data,lookup]=await Promise.all([api('/plant-tree','GET',undefined,{'X-Mint-Source':source}),api('/plant-tree/lookups','GET',undefined,{'X-Mint-Source':source}).catch(()=>null)]);
      if(token!==generation||source!==state.source||!$('login-screen').hidden)return;
      referenceRows={...(lookup?.items||{}),...data.tables};
      loadedSource=source;version=data.version||null;model=build(data);render();
      if(selected){const previous=selected;const find=items=>{for(const n of items){if(n.entity===previous.entity&&n.id===previous.id)return n;const result=find(n.children);if(result)return result;}};const found=previous.entity?find(model.children):model;if(found)selectNode(found);}
        else welcome();
    }catch(error){if(token===generation&&source===state.source){$('plant-tree').replaceChildren();$('plant-status').textContent=error.message;}}
  }
  function welcome(){
    const card=node('div',undefined,'plant-welcome');const icon=node('span','↳','plant-welcome-icon');icon.setAttribute('aria-hidden','true');
    card.append(icon,node('span','PLANTA INDUSTRIAL','plant-kicker'),node('h3','Selecione um item da planta'),node('p','Escolha uma linha, equipamento ou ponto na árvore ao lado para visualizar seus dados e ações.'));
    const button=node('button','Explorar planta','quiet');button.type='button';button.addEventListener('click',()=>{if(model)selectNode(model);});card.append(button);
    $('plant-detail').replaceChildren(card);
  }
  function active(row){return !['DISABLED','CANCELLED'].includes(String(row.MachineStatut||row.ComponentStatus||row.Status||'').toUpperCase());}
  function clear(){generation++;model=null;loadedSource=null;version=null;selected=null;dragged=null;referenceRows={};state.treeEdit=null;state.referenceCatalog=[];state.referenceData={};$('plant-tree').replaceChildren();$('plant-detail').replaceChildren();$('plant-status').textContent='';$('plant-search').value='';}
  $('plant-search').addEventListener('input',render);
  $('plant-refresh').addEventListener('click',load);
  for(const [id,open] of [['plant-expand',true],['plant-collapse',false]])$(id).addEventListener('click',()=>{for(const details of $('plant-tree').querySelectorAll('details'))details.open=open;});
  return {load,clear,build,saveEditor};
})();
