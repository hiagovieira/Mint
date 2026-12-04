'use strict';
(() => {
  let interval=null,last=Date.now(),lastPing=0,lastRefresh=0,seconds=0,warningSeconds=10,warning=null,expires=0,messages={},language='pt-BR',originals=new WeakMap(),active=false,refreshing=false;
  const t=text=>messages[text]||text;
  function translate(root=document.body){
    if(!root||!window.MutationObserver)return;
    const walker=document.createTreeWalker(root,NodeFilter.SHOW_TEXT);let n;
    while((n=walker.nextNode())){
      const p=n.parentElement;if(!p||p.closest('script,style,textarea,input,tbody,#plant-tree,#plant-detail,#session-user,.config-list-item,.config-editor-heading strong'))continue;
      const current=n.nodeValue,old=originals.get(n);const source=old&&current===old.translated?old.source:current;const trim=source.trim();if(!trim)continue;
      const target=messages[trim]||trim;const translated=source.replace(trim,target);originals.set(n,{source,translated});if(current!==translated)n.nodeValue=translated;
    }
  }
  function removeWarning(){if(warning){warning.close();warning.remove();warning=null;}}
  async function refresh(){if(refreshing||!active)return;refreshing=true;lastRefresh=Date.now();try{const info=await api('/runtime');if(!active)return;seconds=info.idleSeconds||0;warningSeconds=Number.isInteger(info.warningSeconds)&&info.warningSeconds>=5&&info.warningSeconds<=300?info.warningSeconds:10;messages=info.locale?.messages||{};language=info.locale?.language||'pt-BR';document.documentElement.lang=language;translate();if(info.logError)$('status').textContent=info.logError;}catch(e){if(active)$('status').textContent=e.message;}finally{refreshing=false;}}
  async function stay(){await api('/session/activity','POST',{});last=Date.now();lastPing=last;removeWarning();}
  async function tick(){
    if(!active)return;const now=Date.now();
    if(warning){const remain=Math.max(0,Math.ceil((expires-now)/1000));warning.querySelector('output').textContent=String(remain);if(now>=expires){removeWarning();await logout();}return;}
    if(seconds>0&&now-last>=seconds*1000){
      expires=now+warningSeconds*1000;warning=node('dialog',undefined,'config-dialog');warning.append(node('h2',t('Sessão inativa')),node('p',t('A sessão será encerrada em 10 segundos.').replace('10',String(warningSeconds))),node('output',String(warningSeconds)));const keep=node('button',t('Permanecer conectado'));keep.type='button';keep.addEventListener('click',()=>stay().catch(e=>{$('status').textContent=e.message;}));warning.append(keep);warning.addEventListener('cancel',e=>e.preventDefault());document.body.append(warning);warning.showModal();return;
    }
    if(now-last<Math.max(1000,seconds*1000)&&last>lastPing&&now-lastPing>Math.max(1000,Math.min(15000,seconds*250))){lastPing=now;try{await api('/session/activity','POST',{});}catch{}}
  }
  for(const event of ['pointerdown','keydown','input'])document.addEventListener(event,()=>{if(active&&!warning)last=Date.now();},{passive:true});
  if(window.MutationObserver)new MutationObserver(records=>{for(const record of records)if(record.type==='childList')for(const n of record.addedNodes){if(n.nodeType===1)translate(n);else if(n.parentElement)translate(n.parentElement);}}).observe(document.body,{subtree:true,childList:true});
  window.mintRuntime={t,translate,refresh,start:async()=>{if(active)return;active=true;last=Date.now();window.mintModuleMonitor?.start();await refresh();if(!active)return;interval=setInterval(()=>{tick().catch(()=>{});if(Date.now()-lastRefresh>30000)refresh();},1000);},stop:()=>{window.mintModuleMonitor?.stop();active=false;if(interval)clearInterval(interval);interval=null;removeWarning();}};
})();
