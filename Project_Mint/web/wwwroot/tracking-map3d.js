'use strict';
// The 2D viewer remains independent. WebGL and external 3D data are loaded only on request.
window.mintTrackingMap3D=(()=>{
  const valid=p=>p&&Number.isFinite(p.latitude)&&Math.abs(p.latitude)<=90&&Number.isFinite(p.longitude)&&Math.abs(p.longitude)<=180;
  const collection=features=>({type:'FeatureCollection',features});
  const feature=(geometry,properties={})=>({type:'Feature',geometry,properties});
  function accuracyRing(p){
    const radius=Math.min(100000,Math.max(0,Number(p.accuracy)||0)),lat=p.latitude*Math.PI/180,lon=p.longitude*Math.PI/180,d=radius/6371008.8,ring=[];
    for(let i=0;i<=64;i++){const a=i/64*2*Math.PI,b=Math.asin(Math.sin(lat)*Math.cos(d)+Math.cos(lat)*Math.sin(d)*Math.cos(a));ring.push([(lon+Math.atan2(Math.sin(a)*Math.sin(d)*Math.cos(lat),Math.cos(d)-Math.sin(lat)*Math.sin(b)))*180/Math.PI,b*180/Math.PI]);}
    return feature({type:'Polygon',coordinates:[ring]});
  }
  function style(){return {
    version:8,
    sources:{
      satellite:{type:'raster',tiles:['https://services.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}'],tileSize:256,maxzoom:19,attribution:'Tiles &copy; <a href="https://www.arcgis.com/home/item.html?id=10df2279f9684e4a9f6a7f08febac2a9">Esri</a>, Vantor, Earthstar Geographics, GIS User Community'},
      roads:{type:'raster',tiles:['https://services.arcgisonline.com/ArcGIS/rest/services/Reference/World_Transportation/MapServer/tile/{z}/{y}/{x}'],tileSize:256,maxzoom:19,attribution:'Referências: Esri, HERE, Garmin, &copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'},
      places:{type:'raster',tiles:['https://services.arcgisonline.com/ArcGIS/rest/services/Reference/World_Boundaries_and_Places/MapServer/tile/{z}/{y}/{x}'],tileSize:256,maxzoom:19},
      buildings:{type:'vector',url:'https://tiles.openfreemap.org/planet',attribution:'<a href="https://openfreemap.org">OpenFreeMap</a> / &copy; OpenMapTiles'},
      elevation:{type:'raster-dem',url:'https://tiles.mapterhorn.com/tilejson.json',tileSize:512,encoding:'terrarium'}
    },
    layers:[
      {id:'satellite',type:'raster',source:'satellite'},
      {id:'buildings',type:'fill-extrusion',source:'buildings','source-layer':'building',minzoom:14,paint:{'fill-extrusion-color':'#b4c5d4','fill-extrusion-height':['coalesce',['get','render_height'],3],'fill-extrusion-base':['coalesce',['get','render_min_height'],0],'fill-extrusion-opacity':0.8}},
      {id:'roads',type:'raster',source:'roads',paint:{'raster-fade-duration':0}},
      {id:'places',type:'raster',source:'places',paint:{'raster-fade-duration':0}}
    ],
    terrain:{source:'elevation',exaggeration:1}
  };}
  function create({host,baseHost,button,canShow,onStopFollowing=()=>{},onReturn=()=>{},load=()=>import('/vendor/maplibre-gl-6.21.0/maplibre-gl.mjs')}){
    const container=node('div',undefined,'tracking-geo-map tracking-map3d'),message=node('p',undefined,'tracking-map3d-message');
    container.hidden=message.hidden=true;container.setAttribute('aria-label','Mapa 3D da localização dos telefones. Arraste com o botão direito para girar e inclinar.');message.setAttribute('role','status');host.append(container,message);
    let map=null,lib=null,active=false,destroyed=false,epoch=0,timeout=null,ready=false,position=null,live=false,history=[],following=true,rows=[],references=[],selected=null,select=()=>{},fleetMarkers=[];
    let navigationModel=null;
    const tell=text=>{message.textContent=text;message.hidden=!text;};
    function removeMarkers(){for(const m of fleetMarkers)m.remove();fleetMarkers=[];}
    function redraw(){
      if(!ready||!map||!active)return;
      const points=position?[feature({type:'Point',coordinates:[position.longitude,position.latitude]},{color:live?'#087bc1':'#8191a0'})]:[];
      const path=history.filter(valid).map(p=>[p.longitude,p.latitude]);
      map.getSource('phone').setData(collection(points));
      map.getSource('accuracy').setData(collection(position?[accuracyRing(position)]:[]));
      map.getSource('trail').setData(collection(path.length>1?[feature({type:'LineString',coordinates:path})]:[]));
      const segments=navigationModel?.segments||[],approach=navigationModel?.approach||[];
      map.getSource('pme-route').setData(collection(segments.filter(s=>s.length>1).map(s=>feature({type:'LineString',coordinates:s.map(p=>[p.longitude,p.latitude])}))));
      map.getSource('pme-approach').setData(collection(approach.length===2?[feature({type:'LineString',coordinates:approach.map(p=>[p.longitude,p.latitude])})]:[]));
      removeMarkers();
      for(const p of references){if(!valid(p))continue;const el=node('button',p.nearby?(p.order?p.order+'. ':'')+'PME · '+p.area+' · '+p.equipment+(p.point?' · '+p.point:'')+(p.state==='done'?' · Concluído':p.state==='next'?' · Próximo':''):(p.simulated?p.id.split('-').at(-1):String(p.order||'•')),'tracking-map3d-pme pme-'+(p.state||'reference'));el.type='button';el.title='PME · '+p.area+' · '+p.equipment+' · precisão ±'+Math.round(p.accuracy)+' m';el.setAttribute('aria-label',el.title);fleetMarkers.push(new lib.Marker({element:el,anchor:'bottom',offset:[0,-24]}).setLngLat([p.longitude,p.latitude]).addTo(map));}
      for(const r of rows){
        if(!valid(r.location))continue;
        const label=(r.lubricator||'Nome não informado')+' — '+(r.performingLubrication===true?'Lubrificando':'Não está lubrificando');
        const el=node('button','','tracking-map3d-phone-point'+(r.locationSharing?.live?' is-live':''));el.type='button';
        el.title=label;el.setAttribute('aria-label',label);el.addEventListener('click',()=>select(r.id));
        fleetMarkers.push(new lib.Marker({element:el,anchor:'center'}).setLngLat([r.location.longitude,r.location.latitude]).addTo(map));
      }
    }
    function deactivate(text=''){
      epoch++;clearTimeout(timeout);timeout=null;
      const camera=map?{center:map.getCenter(),zoom:map.getZoom()}:null;
      active=false;container.hidden=true;baseHost.hidden=!canShow();button.disabled=false;button.textContent='3D';button.setAttribute('aria-pressed','false');button.title='Ativar mapa 3D com relevo e prédios. Botão direito: girar e inclinar.';
      // Release WebGL, workers and network requests when returning to 2D or losing GPS access.
      removeMarkers();if(map)map.remove();map=null;ready=false;
      if(camera&&canShow())onReturn(camera);tell(text);
    }
    async function toggle(camera){
      if(destroyed||!canShow())return;
      if(active){deactivate();return;}
      const ticket=++epoch;button.disabled=true;tell('Carregando mapa 3D…');
      timeout=setTimeout(()=>{if(!destroyed&&ticket===epoch)deactivate('O carregamento do 3D demorou demais. Mapa 2D restaurado; tente novamente.');},20000);
      try{
        lib=await load();if(destroyed||ticket!==epoch||!canShow())return;
        clearTimeout(timeout);timeout=null;
        active=true;baseHost.hidden=true;container.hidden=false;
        map=new lib.Map({container,style:style(),center:camera?.center||[-51.9253,-14.235],zoom:camera?.zoom??4,pitch:60,bearing:camera?.bearing||0,maxPitch:75,attributionControl:{compact:true},canvasContextAttributes:{failIfMajorPerformanceCaveat:true}});
        button.disabled=false;button.textContent='2D';button.setAttribute('aria-pressed','true');button.title='Voltar ao mapa 2D';
        map.addControl(new lib.NavigationControl({visualizePitch:true}),'top-left');map.scrollZoom.disable();
        map.on('dragstart',()=>{following=false;onStopFollowing();});
        map.on('webglcontextlost',()=>{if(!destroyed&&ticket===epoch)deactivate('O navegador perdeu o acesso ao 3D. Mapa 2D restaurado.');});
        map.on('error',()=>{if(!destroyed&&ticket===epoch)tell('Alguns dados 3D não carregaram. Verifique a internet ou volte ao 2D.');});
        timeout=setTimeout(()=>{if(!destroyed&&ticket===epoch&&!ready)deactivate('O mapa 3D não respondeu. Mapa 2D restaurado; tente novamente.');},20000);
        map.on('load',()=>{
          if(destroyed||ticket!==epoch)return;
          clearTimeout(timeout);timeout=null;
          try{
            for(const id of ['accuracy','trail','phone','pme-route','pme-approach'])map.addSource(id,{type:'geojson',data:collection([])});
            map.addLayer({id:'accuracy',type:'fill',source:'accuracy',paint:{'fill-color':'#087bc1','fill-opacity':0.12}});
            map.addLayer({id:'pme-route',type:'line',source:'pme-route',paint:{'line-color':'#2563eb','line-width':5,'line-opacity':0.85,'line-dasharray':[3,2]}});
            map.addLayer({id:'pme-approach',type:'line',source:'pme-approach',paint:{'line-color':'#d97706','line-width':3,'line-dasharray':[1,3]}});
            map.addLayer({id:'trail',type:'line',source:'trail',paint:{'line-color':'#00a876','line-width':4,'line-opacity':0.9}});
            map.addLayer({id:'phone',type:'circle',source:'phone',paint:{'circle-radius':9,'circle-color':['get','color'],'circle-stroke-color':'#fff','circle-stroke-width':3}});
            ready=true;tell('');redraw();map.resize();
          }catch{deactivate('Não foi possível desenhar o mapa 3D. Mapa 2D restaurado.');}
        });
      }catch{if(!destroyed&&ticket===epoch)deactivate('3D indisponível neste navegador. O mapa continua em 2D.');}
    }
    return {
      isActive:()=>active,
      toggle,
      update(p,isLive,path=[],follow=true){const first=!position;position=valid(p)?p:null;live=isLive;history=path;following=follow;redraw();if(active&&map&&following&&position)map.jumpTo({center:[p.longitude,p.latitude],...(first?{zoom:17}:{})});},
      fleet(items,id,onSelect){rows=items;selected=id;select=onSelect;redraw();},
      references(items){references=items;redraw();},
      navigation(model){navigationModel=model;redraw();},
      clear(){position=null;history=[];rows=[];redraw();},
      center(p){following=true;if(active&&map&&valid(p))map.easeTo({center:[p.longitude,p.latitude],zoom:17});},
      fitAll(points){following=false;if(active&&map&&points.length){const bounds=new lib.LngLatBounds();for(const [lat,lon]of points)bounds.extend([lon,lat]);map.fitBounds(bounds,{padding:60,maxZoom:17});}},
      suspend(){deactivate();message.hidden=true;},
      destroy(){destroyed=true;deactivate();message.hidden=true;}
    };
  }
  return {create};
})();
