'use strict';
(() => {
  const rights=['ConfigSite','ModLoadData','ModTranfert','ModSynch','ModDelTag','ModBootLoader'];
  let active=false,generation=0,timer=null,notice=null,noticeTimer=null,current=null;
  const listeners=new Set();
  const allowed=()=>typeof state!=='undefined'&&state.session&&(state.session.mode!=='sqlserver'||rights.some(r=>state.session.permissions?.includes(r)));
  function clearNotice(){if(noticeTimer)clearTimeout(noticeTimer);noticeTimer=null;notice?.remove();notice=null;}
  function notify(text,connected){
    clearNotice();notice=node('div',undefined,'module-device-notice');notice.dataset.state=connected?'connected':'disconnected';notice.setAttribute('role','status');notice.setAttribute('aria-live','polite');
    const close=node('button','Fechar');close.type='button';close.addEventListener('click',clearNotice);
    notice.append(node('strong',text),node('span',current?.port?'USB do servidor · '+current.port:''),close);document.body.append(notice);
    noticeTimer=setTimeout(clearNotice,12000);
  }
  async function poll(owner){
    if(!active||owner!==generation)return;
    try{
      const next=await api('/module/connection-status');if(!active||owner!==generation)return;
      const previous=current;current=next;
      for(const listener of listeners)listener(next);
      if(next.state==='connected'&&(previous?.state!=='connected'||previous.connectionVersion!==next.connectionVersion))notify('Módulo reconhecido e conectado',true);
      else if(next.state==='disconnected'&&previous?.state==='connected')notify('Módulo desconectado',false);
      else if(next.state==='unlicensed'&&previous?.state!=='unlicensed')notify(next.message||'Esse módulo não tem licença válida.',false);
    }catch{/* A failed HTTP request is not evidence of a physical disconnection. */}
    finally{if(active&&owner===generation)timer=setTimeout(()=>poll(owner),2500);}
  }
  window.mintModuleMonitor={
    start(){if(active||!allowed())return;active=true;current=null;const owner=++generation;poll(owner);},
    stop(){active=false;generation++;if(timer)clearTimeout(timer);timer=null;current=null;clearNotice();},
    subscribe(listener){listeners.add(listener);if(current)listener(current);return()=>listeners.delete(listener);},
    get status(){return current;}
  };
})();
