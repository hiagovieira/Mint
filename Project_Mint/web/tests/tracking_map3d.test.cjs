// Synthetic locations only; no GPS, database or module access.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
class Element{constructor(tag,text,cls){this.tag=tag;this.textContent=text;this.className=cls;this.children=[];}append(...v){this.children.push(...v);}setAttribute(k,v){this[k]=v;}addEventListener(k,v){this[k]=v;}}
const maps=[],markers=[];
class MapMock{
 constructor(options){this.options=options;this.events={};this.sources={};this.layers=[];this.camera={center:{lat:1,lng:2},zoom:17};this.scrollZoom={disable(){}};maps.push(this);}
 addControl(){} on(k,fn){this.events[k]=fn;} getCenter(){return this.camera.center;}getZoom(){return this.camera.zoom;}
 addSource(k,v){this.sources[k]={...v,setData(data){this.data=data;}};}getSource(k){return this.sources[k];}addLayer(l){this.layers.push(l);}resize(){}remove(){this.removed=true;}jumpTo(c){this.jump=c;}easeTo(c){this.ease=c;}fitBounds(b){this.bounds=b;}
}
class Marker{constructor(o){this.el=o.element;markers.push(this);}setLngLat(p){this.point=p;return this;}addTo(){return this;}remove(){this.removed=true;}}
const lib={Map:MapMock,Marker,NavigationControl:class{},LngLatBounds:class{constructor(){this.points=[];}extend(p){this.points.push(p);}}};
const context={window:{},node:(...args)=>new Element(...args),setTimeout,clearTimeout};
vm.runInNewContext(fs.readFileSync('web/wwwroot/tracking-map3d.js','utf8'),context);
function setup(load=async()=>lib){let permitted=true,following=true,returned;const host=new Element('section'),baseHost=new Element('div'),button=new Element('button');const viewer=context.window.mintTrackingMap3D.create({host,baseHost,button,canShow:()=>permitted,onStopFollowing:()=>following=false,onReturn:c=>returned=c,load});return {viewer,host,baseHost,button,block:()=>permitted=false,get following(){return following;},get returned(){return returned;}};}
(async()=>{
 const e=setup(),p={latitude:-19.47,longitude:-42.53,accuracy:12};
 e.viewer.update(p,true,[p,{...p,latitude:-19.471}]);let selected;
 e.viewer.fleet([{id:'a',location:p,serial:'123'},{id:'b',location:{...p,longitude:-42.54},serial:'456',locationSharing:{live:true}}],'a',id=>selected=id);
 assert.equal(maps.length,0,'3D must be lazy');await e.viewer.toggle({center:[-42.53,-19.47],zoom:17});let m=maps.at(-1);m.events.load();
 assert(e.baseHost.hidden);assert.equal(e.button.textContent,'2D');assert.equal(e.button['aria-pressed'],'true');
 assert.equal(m.options.style.terrain.source,'elevation');assert(m.options.style.sources.satellite.tiles[0].includes('World_Imagery'));assert.equal(m.options.style.layers[0].source,'satellite');assert(m.options.style.sources.roads.tiles[0].includes('World_Transportation'));assert(m.options.style.sources.places.tiles[0].includes('World_Boundaries_and_Places'));assert(m.options.style.layers.some(l=>l.id==='roads'));assert(m.options.style.layers.some(l=>l.id==='places'));assert.equal(m.options.style.layers[1].type,'fill-extrusion');
 assert.equal(m.sources.phone.data.features.length,1);assert.equal(m.sources.trail.data.features[0].geometry.coordinates.length,2);assert.equal(m.sources.accuracy.data.features[0].geometry.coordinates[0].length,65);
 assert.equal(markers.length,2);markers[1].el.click();assert.equal(selected,'b');
 m.events.dragstart();assert(!e.following);e.viewer.update(p,false,[],false);assert.equal(m.sources.phone.data.features[0].properties.color,'#8191a0');assert.equal(m.sources.trail.data.features.length,0);assert.equal(m.jump,undefined);
 e.viewer.center(p);assert.equal(m.ease.zoom,17);e.viewer.fitAll([[-19,-42],[-20,-43]]);assert.equal(m.bounds.points.length,2);
 e.viewer.clear();assert.equal(m.sources.phone.data.features.length,0);assert.equal(m.sources.accuracy.data.features.length,0);assert(markers.every(x=>x.removed));
 await e.viewer.toggle();assert(m.removed);assert(!e.baseHost.hidden);assert.equal(e.button.textContent,'3D');assert.equal(e.returned.zoom,17);
 await e.viewer.toggle();m=maps.at(-1);m.events.load();e.block();e.viewer.suspend();assert(e.baseHost.hidden);assert(m.removed);assert(!e.viewer.isActive());e.viewer.destroy();
 const broken=setup(async()=>{throw Error('no WebGL');});await broken.viewer.toggle();assert(!broken.baseHost.hidden);assert.equal(broken.button.textContent,'3D');assert(broken.host.children[1].textContent.includes('indisponível'));broken.viewer.destroy();
 const refs=setup();refs.viewer.references([{area:'Área PME',equipment:'Bomba 01',...p}]);await refs.viewer.toggle();maps.at(-1).events.load();assert(markers.some(x=>!x.removed&&x.el.title?.includes('Bomba 01')),'PME reference appears in 3D');refs.viewer.clear();assert(markers.some(x=>!x.removed&&x.el.title?.includes('Bomba 01')),'Phone clear preserves PME references');refs.viewer.destroy();
 const navigation=setup();navigation.viewer.navigation({segments:[[p,{...p,latitude:-19.48}]],approach:[{...p,latitude:-19.46},p]});await navigation.viewer.toggle();const nm=maps.at(-1);nm.events.load();assert.equal(nm.sources['pme-route'].data.features[0].geometry.coordinates.length,2);assert.equal(nm.sources['pme-approach'].data.features.length,1);navigation.viewer.navigation({segments:[],approach:[]});assert.equal(nm.sources['pme-route'].data.features.length,0);navigation.viewer.destroy();
 let resolve;const pending=setup(()=>new Promise(r=>resolve=r));const count=maps.length,promise=pending.viewer.toggle();pending.viewer.destroy();resolve(lib);await promise;assert.equal(maps.length,count,'Late import cannot restart after navigation');
 console.log('PASS: lazy 3D, terrain/buildings, phone/trail/accuracy, fleet selection, camera, cleanup, consent loss, unsupported browser and late import.');
})().catch(e=>{console.error(e);process.exitCode=1;});
