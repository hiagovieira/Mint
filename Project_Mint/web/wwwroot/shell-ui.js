'use strict';
/* Presentation-only shell. Routes, permissions and session operations stay in app.js. */
(() => {
  const ns='http://www.w3.org/2000/svg', byId=id=>document.getElementById(id);
  const paths={
    overview:['M3 3h7v7H3z','M14 3h7v7h-7z','M3 14h7v7H3z','M14 14h7v7h-7z'],
    factory:['M3 21V10l6 3V7l6 4V3h5v18Z','M7 17h1m4 0h1m4 0h1'],
    folder:['M3 7V5h7l2 2h9v13H3Z'],
    machine:['M4 20V7h16v13Z','M7 3h10v4M8 11h3v4H8zM15 11h2m-2 4h2M7 20v2m10-2v2'],
    droplet:['M12 3C9 8 5 12 5 16a7 7 0 0 0 14 0c0-4-4-8-7-13Z','M8 16a4 4 0 0 0 4 4'],
    box:['m3 7 9-4 9 4-9 4Z','M3 7v10l9 4 9-4V7M12 11v10'],
    chart:['M4 3v17h17M8 16v-5m5 5V6m5 10V9'],
    calendar:['M4 5h16v16H4zM8 3v4m8-4v4M4 10h16M8 14h2m4 0h2m-8 3h2'],
    search:['M10.5 18a7.5 7.5 0 1 0 0-15 7.5 7.5 0 0 0 0 15Z','m16 16 5 5'],
    settings:['m9 3-1 3-3 1-2 4 2 3 1 4 4 1 3 2 4-2 2-4-1-4 1-4-4-2-3-2Z','M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8Z'],
    help:['M12 22a10 10 0 1 0 0-20 10 10 0 0 0 0 20Z','M9 8a3 3 0 1 1 5 2c-2 1-2 2-2 3m0 4h.01'],
    database:['M3 6c0-4 18-4 18 0s-18 4-18 0Z','M3 6v6c0 4 18 4 18 0V6M3 12v6c0 4 18 4 18 0v-6'],
    menu:['M4 6h16M4 12h16M4 18h16'],
    chevron:['m14 5-7 7 7 7'],
    logout:['M10 4H4v16h6M9 12h12m-4-4 4 4-4 4'],
    report:['M6 3h9l4 4v14H6ZM14 3v5h5M9 12h7m-7 4h7'],
    chip:['M6 6h12v12H6zM9 9h6v6H9z','M9 2v4m6-4v4M9 18v4m6-4v4M2 9h4m-4 6h4m12-6h4m-4 6h4'],
    upload:['M12 16V3m-5 5 5-5 5 5','M4 15v6h16v-6'],
    download:['M12 3v13m-5-5 5 5 5-5','M4 17v4h16v-4'],
    check:['M20 7 9 18l-5-5'],
    tag:['M3 3h8l10 10-8 8L3 11Z','M7 7h.01'],
    trash:['M3 6h18M9 6V3h6v3M6 6l1 15h10l1-15M10 10v7m4-7v7'],
    power:['M12 2v10','M6 5a9 9 0 1 0 12 0'],
    refresh:['M20 7V3l-4 1M4 17v4l4-1','M20 7a8 8 0 0 0-14-2M4 17a8 8 0 0 0 14 2'],
    save:['M4 3h13l4 4v14H4Z','M8 3v6h8V3M8 21v-8h9v8'],
    plug:['m7 3 2 4m6-4-2 4M6 7h12v3a6 6 0 0 1-12 0ZM12 16v6'],
    barcode:['M3 3v18m3-18v18m4-18v18m3-18v18m4-18v18m4-18v18']
  };
  function icon(name){const svg=document.createElementNS(ns,'svg');svg.setAttribute('viewBox','0 0 24 24');svg.setAttribute('aria-hidden','true');svg.setAttribute('focusable','false');svg.setAttribute('class','shell-icon');for(const d of paths[name]||paths.box){const p=document.createElementNS(ns,'path');p.setAttribute('d',d);svg.append(p);}return svg;}
  const definitions={configToolStripMenuItem:'settings',rapportToolStripMenuItem:'report',statistiqueToolStripMenuItem:'chart',planificationToolStripMenuItem1:'calendar',calendarToolStripMenuItem:'calendar',moduleToolStripMenuItem:'box',searchToolStripMenuItem:'search',helpToolStripMenuItem:'help',testToolStripMenuItem1:'logout'};
  function menuIcon(item){return definitions[item.id]||(/banque|database|banco/i.test(item.label+' '+item.id)?'database':'folder');}
  function permitted(item){return typeof menuAllowed!=='function'||menuAllowed(item);}
  function overviewClick(e){e.preventDefault();window.mintPlant?.overview?.();if(location.hash!=='#overview')location.hash='#overview';}
  function overviewLink(compact=false){const a=document.createElement('a');a.href='#overview';a.title='Visão geral';a.setAttribute('aria-label','Visão geral');a.append(icon('overview'));if(!compact)a.append(document.createTextNode('Visão geral'));a.addEventListener('click',overviewClick);return a;}
  function menuLabel(item){return item.id==='configToolStripMenuItem'?'Configurações':item.label.replace(/^F\d+\s*-\s*/,'');}
  function linkFor(item,compact=false){const a=document.createElement('a');a.href='#'+item.route;a.dataset.menuId=item.id;a.title=menuLabel(item);a.setAttribute('aria-label',menuLabel(item));a.append(icon(menuIcon(item)));if(!compact)a.append(document.createTextNode(menuLabel(item)));if(typeof protectMenuLink==='function')protectMenuLink(a,item);return a;}
  function catalogEntries(){
    const catalog=typeof state==='undefined'?[]:state.catalog||[];
    const config=typeof legacy==='undefined'?null:legacy.menus?.find(item=>item.id==='configToolStripMenuItem');
    const configItems=new Map((config?.children||[]).map(item=>[item.id,item]));
    const aliases={LUBRICATOR:'config-tabGreaseUser',LUBRICANTS:'config-tabPage4',MODULE:'config-tabPage6'};
    const labels={'config-Groupes':'Perfis de acesso','config-tabPage5':'Tipos de componente / ponto','config-tabPage7':'Anomalias do relatório'};
    const sql=typeof state!=='undefined'&&state.source==='sqlserver';
    const configEntry=item=>({route:item.route,label:labels[item.id]||item.label,item});
    const entries=catalog.filter(e=>typeof entityAllowed!=='function'||entityAllowed('read',e.name)).map(entity=>{
      const item=configItems.get(aliases[entity.name]);
      return sql&&item&&permitted(item)?configEntry(item):{route:entity.name,label:typeof entityLabel==='function'?entityLabel(entity):entity.label||entity.name};
    });
    // These registrations live in the legacy configuration form, not /catalog.
    // Reuse their implemented, authorized routes instead of inventing new CRUD.
    if(sql)for(const id of ['config-tabPage3','config-Groupes','config-tabGreaseUser','config-tabPage4','config-tabPage5','config-tabPage6','config-tabPage7']){
      const item=configItems.get(id);if(item&&permitted(item)&&!entries.some(entry=>entry.route===item.route))entries.push(configEntry(item));
    }
    return entries;
  }
  let renderedMenu=null,renderedEntries='';
  function menus(){
    if(typeof legacy==='undefined'||!Array.isArray(legacy.menus))return;
    const source=legacy.menus, nav=byId('desktop-menu');
    if(!nav||!source.length||!nav.children.length)return;
    // app.js re-renders the menu after session/profile changes. Never reuse stale permissions.
    const entries=catalogEntries(),signature=JSON.stringify([entries.map(entry=>[entry.route,entry.label]),Boolean(window.mintTracking?.allowed())]);
    if(renderedMenu===nav.firstElementChild&&renderedEntries===signature)return;
    renderedMenu=nav.firstElementChild;renderedEntries=signature;
    const rail=byId('rail-links'),utilities=byId('header-utilities');rail.replaceChildren();utilities.replaceChildren();
    rail.append(overviewLink(true));
    const extras=byId('shell-navigation');
    if(extras){extras.replaceChildren(overviewLink());if(window.mintTracking?.allowed()){const tracking=document.createElement('a');tracking.href='#tracking';tracking.append(icon('calendar'),document.createTextNode('Rota em campo'));extras.append(tracking);}}

    Array.from(nav.children).forEach((child,i)=>{
      const item=source[i];if(!item)return;
      const label=child.tagName==='DETAILS'?child.querySelector('summary'):child;
      if(label&&!label.querySelector('svg')){label.textContent=menuLabel(item);label.prepend(icon(menuIcon(item)));label.title=menuLabel(item);}
      if(item.id!=='testToolStripMenuItem1'&&permitted(item))rail.append(linkFor(item,true));
      if(item.id==='configToolStripMenuItem'&&permitted(item)&&window.mintDatabaseSettings?.allowed()){
        const settings=document.createElement('a');settings.href='#database-settings';settings.title='Banco de dados';settings.setAttribute('aria-label','Configurar conexão do banco de dados');settings.append(icon('settings'));utilities.append(settings);
      }
      if(item.id==='helpToolStripMenuItem'&&permitted(item))utilities.append(linkFor(item,true));
    });
  }
  function active(){
    const hash=location.hash||'#overview', source=typeof legacy==='undefined'?[]:legacy.menus||[];
    const contains=item=>item&&('#'+item.route===hash||(item.children||[]).some(contains));
    for(const a of byId('quick-rail')?.querySelectorAll('a')||[]){const item=source.find(m=>m.id===a.dataset.menuId),match=a.getAttribute('href')===hash||Boolean(contains(item));a.classList.toggle('active',match);if(match)a.setAttribute('aria-current','page');else a.removeAttribute('aria-current');}
    Array.from(byId('desktop-menu')?.children||[]).forEach((child,i)=>child.classList.toggle('active',Boolean(contains(source[i]))));
    for(const child of byId('shell-navigation')?.children||[]){const matches=child.tagName==='DETAILS'?Array.from(child.querySelectorAll('a')).some(a=>a.getAttribute('href')===hash):child.getAttribute('href')===hash;child.classList.toggle('active',matches);}
  }
  function footer(){
    if(typeof state==='undefined')return;
    const db=state.databaseStatus, target=byId('shell-database-status');
    if(target){target.dataset.connected=db?String(Boolean(db.connected)):'';target.textContent=db?.connected?'SQL Server conectado'+(db.database?' · '+db.database:''):db?.configured?'SQL Server indisponível':'Dados locais';}
    const raw=state.lastDataRefresh||db?.updatedAt||db?.lastUpdatedAt||state.updatedAt, stamp=byId('shell-last-update');
    if(stamp){const d=raw?new Date(raw):null;stamp.textContent=d&&!Number.isNaN(d.getTime())?'Atualizado em '+d.toLocaleString('pt-BR'):'';}
  }
  function sync(){menus();active();footer();}
  function dataUpdated(date){const d=new Date(date);if(Number.isNaN(d.getTime()))return;if(typeof state!=='undefined')state.lastDataRefresh=d.toISOString();footer();}
  window.mintShell={sync,icon,dataUpdated,catalogEntries};
  const workspace=byId('workspace'),aside=byId('plant-explorer'),toggle=byId('toggle-explorer');
  if(!workspace)return;
  workspace.querySelector('.institutional-header .brand-lockup')?.addEventListener('click',overviewClick);
  workspace.querySelector('.rail-home')?.addEventListener('click',overviewClick);
  let mobile=matchMedia('(max-width:620px)').matches;
  if(mobile)workspace.classList.add('explorer-collapsed');
  function updateToggle(){const collapsed=workspace.classList.contains('explorer-collapsed');toggle?.setAttribute('aria-expanded',String(!collapsed));toggle?.setAttribute('aria-label',collapsed?'Expandir explorador':'Recolher explorador');if(toggle){toggle.title=collapsed?'Expandir explorador':'Recolher explorador';toggle.replaceChildren(icon(collapsed?'menu':'chevron'));}}
  toggle?.addEventListener('click',()=>{workspace.classList.toggle('explorer-collapsed');updateToggle();});updateToggle();
  byId('shell-logout')?.addEventListener('click',async()=>{const profile=document.querySelector('.profile-menu');if(profile)profile.open=false;if(typeof logout==='function')await logout();});
  document.addEventListener('click',e=>{const profile=document.querySelector('.profile-menu');if(profile&&!profile.contains(e.target))profile.open=false;const extras=byId('shell-navigation');if(extras&&(!extras.contains(e.target)||e.target.closest('a')))for(const d of extras.querySelectorAll('details'))d.open=false;});
  document.addEventListener('keydown',e=>{if(e.key==='Escape'){const profile=document.querySelector('.profile-menu');if(profile)profile.open=false;for(const d of byId('shell-navigation')?.querySelectorAll('details')||[])d.open=false;}});
  function menuKeys(e){
    if(!['ArrowDown','ArrowUp','Home','End'].includes(e.key))return;
    const host=e.target.closest('details');if(!host)return;
    const choices=Array.from(host.querySelectorAll('a,summary')).filter(el=>el.getAttribute('aria-disabled')!=='true'&&el.getClientRects().length);
    if(!choices.length)return;
    if(e.target.tagName==='SUMMARY'&&e.key==='ArrowDown'){host.open=true;const first=host.querySelector('a:not([aria-disabled=true])');if(first){e.preventDefault();first.focus();}return;}
    const index=choices.indexOf(e.target);e.preventDefault();choices[e.key==='Home'?0:e.key==='End'?choices.length-1:(index+(e.key==='ArrowUp'?-1:1)+choices.length)%choices.length].focus();
  }
  byId('desktop-menu')?.addEventListener('keydown',menuKeys);byId('shell-navigation')?.addEventListener('keydown',menuKeys);
  if(aside&&typeof ResizeObserver==='function'){
    const separator=document.createElement('div');separator.className='explorer-resize';separator.tabIndex=0;separator.setAttribute('role','separator');separator.setAttribute('aria-orientation','vertical');separator.setAttribute('aria-label','Largura do explorador. Use as setas esquerda e direita.');separator.setAttribute('aria-controls','plant-explorer');separator.setAttribute('aria-valuemin','220');separator.setAttribute('aria-valuemax','520');workspace.append(separator);
    function width(w){const bounded=Math.max(220,Math.min(520,w));aside.style.width=bounded+'px';workspace.style.setProperty('--explorer-width',bounded+'px');separator.setAttribute('aria-valuenow',String(Math.round(bounded)));}
    separator.addEventListener('keydown',e=>{if(!['ArrowLeft','ArrowRight','Home','End'].includes(e.key))return;e.preventDefault();const current=aside.getBoundingClientRect().width;width(e.key==='Home'?220:e.key==='End'?520:current+(e.key==='ArrowLeft'?-16:16));});
    new ResizeObserver(entries=>{const w=entries[0]?.borderBoxSize?.[0]?.inlineSize||aside.getBoundingClientRect().width;if(w>0&&!workspace.classList.contains('explorer-collapsed')){if(aside.style.width)workspace.style.setProperty('--explorer-width',w+'px');separator.setAttribute('aria-valuenow',String(Math.round(w)));}}).observe(aside);
  }
  const topbar=document.querySelector('.workspace-topbar');
  if(topbar&&typeof ResizeObserver==='function'){
    let lastHeight=0;
    new ResizeObserver(()=>{const h=Math.ceil(topbar.getBoundingClientRect().height);if(h>0&&Math.abs(h-lastHeight)>1){lastHeight=h;workspace.style.setProperty('--menu-height',h+'px');}}).observe(topbar);
  }
  if(typeof MutationObserver==='function'){
    const nav=byId('desktop-menu');if(nav)new MutationObserver(sync).observe(nav,{childList:true});
    const source=byId('source-footer');if(source)new MutationObserver(footer).observe(source,{childList:true,characterData:true,subtree:true});
  }
  window.addEventListener('hashchange',()=>{active();if(matchMedia('(max-width:620px)').matches){workspace.classList.add('explorer-collapsed');updateToggle();}});
  window.addEventListener('resize',()=>{const now=matchMedia('(max-width:620px)').matches;if(now!==mobile){mobile=now;workspace.classList.toggle('explorer-collapsed',now);updateToggle();}});
  sync();
})();
