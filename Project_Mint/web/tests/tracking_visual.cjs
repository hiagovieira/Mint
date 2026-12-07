// Read-only visual harness. Uses a real persisted snapshot; never calls module/SQL writes.
// Usage: NODE_PATH=<playwright installation> node web/tests/tracking_visual.cjs before|after
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const {chromium}=require('playwright');
(async()=>{
 const root=path.resolve(__dirname,'../wwwroot'),out=path.resolve(__dirname,'../Documentation/evidence/route-fidelity');
 const file=process.env.MINT_VISUAL_RUN||path.resolve(__dirname,'../App_Data/RouteTracking/sqlserver/b26578c3-4295-46df-a13b-32642257f630.json');
 const saved=JSON.parse(fs.readFileSync(file,'utf8'));
 // Only fields consumed by the view: no device IDs, tags, credentials or module commands.
 const run={id:saved.id,name:saved.name,serial:saved.serial,points:saved.points.map(p=>({pointId:p.pointId,name:p.name,equipmentId:p.equipmentId,equipment:p.equipment,areaId:p.areaId,area:p.area})),events:saved.events.map(e=>({pointId:e.pointId,status:e.status})),baseline:saved.baseline,lastCollectedAt:saved.lastCollectedAt};
 const browser=await chromium.launch({channel:'chrome',headless:true});
 try {
 const page=await browser.newPage({viewport:{width:1920,height:1080},deviceScaleFactor:1});
 await page.route('http://127.0.0.1:5080/visual-route-test',route=>route.fulfill({contentType:'text/html',body:`<!doctype html><html lang="pt-BR"><head><meta charset="utf-8"><link rel="stylesheet" href="/styles.css"><link rel="stylesheet" href="/plant-tree.css"><link rel="stylesheet" href="/workspace.css"><link rel="stylesheet" href="/tracking.css"><link rel="stylesheet" href="/vendor/leaflet-1.9.4/leaflet.css"></head><body class="tracking-active"><div id="workspace"><section id="workflows-page" style="padding:24px;background:#f3f8fe;min-height:100vh"><header class="tracking-header"><h2>♧ Execução de Rota</h2><p>Acompanhe em tempo real a execução da rota de lubrificação por áreas e pontos.</p></header><div class="tracking-execution" id="execution"></div></section></div></body></html>`}));
 await page.goto('http://127.0.0.1:5080/visual-route-test');
 await page.evaluate(()=>{window.state={session:{}};window.node=(tag,text,cls)=>{const el=document.createElement(tag);if(text!==undefined)el.textContent=text;if(cls)el.className=cls;return el;};});
 for(const file of ['vendor/leaflet-1.9.4/leaflet.js','tracking-geo.js','tracking.js'])await page.addScriptTag({path:path.join(root,file)});
 await page.evaluate(async run=>{
  const host=document.getElementById('execution');
  const geo=window.mintTrackingGeo.create({host,alive:()=>true,send:()=>{throw new Error('Visual harness is read-only');}});await geo.enter();
  const live=node('section',undefined,'tracking-live-route');host.append(live);window.mintTracking.drawLiveRoute(live,run);
  if(window.mintTracking.renderHeader)window.mintTracking.renderHeader(document.querySelector('.tracking-header'));
 },run);
 await page.waitForTimeout(1500);
 const label=process.argv[2]||'after';fs.mkdirSync(out,{recursive:true});
 await page.screenshot({path:path.join(out,label+'-1920.png'),fullPage:true});
 const metrics=await page.evaluate(()=>({viewport:innerWidth,zoom:devicePixelRatio,headerY:document.querySelector('.tracking-header').getBoundingClientRect().y,titleY:document.querySelector('.tracking-header h2').getBoundingClientRect().y,overflow:document.documentElement.scrollWidth>innerWidth,title:getComputedStyle(document.querySelector('.tracking-header h2')).fontSize,map:document.querySelector('.tracking-geo-map').getBoundingClientRect().height,point:getComputedStyle(document.querySelector('.tracking-live-point strong')).fontSize,areas:[...document.querySelectorAll('.execution-area summary strong')].map(n=>n.textContent),text:document.querySelector('.execution-details').textContent}));
 if(label==='after'){assert.equal(metrics.overflow,false);assert.equal(metrics.title,'26px');assert.equal(metrics.point,'14px');assert(metrics.map>=460&&metrics.map<=720);assert(metrics.areas.includes(run.points[0].equipment));assert(!metrics.text.includes('Em execução'));}
 fs.writeFileSync(path.join(out,label+'-metrics.json'),JSON.stringify(metrics,null,2));
 if(label==='after'){await page.setViewportSize({width:390,height:844});await page.screenshot({path:path.join(out,'after-mobile.png'),fullPage:true});assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),'Mobile horizontal overflow');}
 console.log('Visual snapshot:',label,metrics);
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});
