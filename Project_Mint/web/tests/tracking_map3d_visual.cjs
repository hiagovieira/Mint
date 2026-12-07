// Real browser + isolated ASP.NET server/CSP. All positions are synthetic.
// Requires dotnet build web/Mint.Web.csproj -o "$env:TEMP/mint-map3d-build".
const fs=require('node:fs'),path=require('node:path'),os=require('node:os'),net=require('node:net'),assert=require('node:assert/strict'),{spawn}=require('node:child_process');
const {chromium}=require('playwright');
(async()=>{
 const root=path.resolve(__dirname,'../wwwroot'),temp=fs.mkdtempSync(path.join(os.tmpdir(),'mint-map3d-qa-'));
 fs.symlinkSync(root,path.join(temp,'wwwroot'),'junction');
 const port=await new Promise(resolve=>{const s=net.createServer();s.listen(0,'127.0.0.1',()=>{const p=s.address().port;s.close(()=>resolve(p));});});
 const base='http://127.0.0.1:'+port,log=fs.openSync(path.join(temp,'server.log'),'a');
 const server=spawn('dotnet',[process.env.MINT_TEST_DLL||path.join(os.tmpdir(),'mint-map3d-build/Mint.Web.dll')],{cwd:temp,windowsHide:true,stdio:['ignore',log,log],env:{...process.env,MINT_WEB_URL:base,MINT_WEB_DATA_DIR:path.join(temp,'data'),MINT_SQL_USE_LEGACY_CONFIG:'false',MINT_SQL_CONNECTION_STRING:'',MINT_SQL_TREE_WRITES:'false'}});
 let browser;
 try{
  let response;for(let i=0;i<80;i++){try{response=await fetch(base+'/');if(response.ok)break;}catch{}await new Promise(r=>setTimeout(r,200));}assert(response?.ok,'Isolated server startup');
  const csp=response.headers.get('content-security-policy');assert(csp.includes("worker-src 'self'"));
  browser=await chromium.launch({channel:'chrome',headless:true,args:['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader']});
  const page=await browser.newPage({viewport:{width:1440,height:1000}}),errors=[],blocked=[];
  page.on('pageerror',e=>errors.push(e.message));page.on('console',m=>{if(m.type()==='error'&&/Content Security Policy|MIME type|WebGL/i.test(m.text()))blocked.push(m.text());});
  await page.route(base+'/map3d-test',r=>r.fulfill({contentType:'text/html',headers:{'content-security-policy':csp},body:'<!doctype html><html><head><meta charset="utf-8"><link rel="stylesheet" href="/tracking.css"><link rel="stylesheet" href="/vendor/leaflet-1.9.4/leaflet.css"><link rel="stylesheet" href="/vendor/maplibre-gl-6.21.0/maplibre-gl.css"></head><body><div class="tracking-execution" id="host"></div></body></html>'}));
  await page.goto(base+'/map3d-test');
  await page.evaluate(()=>{window.node=(tag,text,cls)=>{const el=document.createElement(tag);if(text!==undefined)el.textContent=text;if(cls)el.className=cls;return el;};});
  for(const file of ['vendor/leaflet-1.9.4/leaflet.js','tracking-map3d.js','tracking-geo.js'])await page.addScriptTag({url:base+'/'+file});
  await page.evaluate(async()=>{window.geo=window.mintTrackingGeo.create({host:document.getElementById('host'),alive:()=>true,send:()=>{throw Error('QA never uploads GPS');}});await geo.enter();const p={latitude:-19.47,longitude:-42.53,accuracy:20,capturedAt:new Date().toISOString()};geo.render({location:p,locationSharing:{live:true},locationTrail:[{...p,latitude:-19.471,longitude:-42.531},p]});geo.renderFleet([{id:'a',serial:'QA A',location:p,locationSharing:{live:true}},{id:'b',serial:'QA B',location:{...p,longitude:-42.531},locationSharing:{live:true}}],'a',()=>{});});
  await page.waitForFunction(()=>[...document.querySelectorAll('img.leaflet-tile')].filter(i=>i.src.includes('/Reference/')).some(i=>i.complete&&i.naturalWidth>0));await page.screenshot({path:path.join(temp,'desktop-2d-hybrid.png'),fullPage:true});
  await page.getByRole('button',{name:'3D',exact:true}).click();
  await page.waitForFunction(()=>document.querySelector('.tracking-map3d canvas')&&!document.querySelector('.tracking-map3d-message').textContent,{},{timeout:30000});
  assert(await page.locator('.tracking-map3d').isVisible());assert(!(await page.locator('.tracking-geo-map').first().isVisible()));assert.equal(await page.locator('.tracking-map3d-phone').count(),1);
  // Polling updates must not unhide the underlying Leaflet map.
  await page.evaluate(()=>geo.render({location:{latitude:-19.4701,longitude:-42.53,accuracy:10,capturedAt:new Date().toISOString()},locationSharing:{live:true},locationTrail:[]}));assert(!(await page.locator('.tracking-geo-map').first().isVisible()));
  await page.screenshot({path:path.join(temp,'desktop-3d.png'),fullPage:true});
  await page.setViewportSize({width:390,height:844});await page.waitForTimeout(400);assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),'No mobile horizontal overflow');await page.screenshot({path:path.join(temp,'mobile-3d.png'),fullPage:true});
  await page.getByRole('button',{name:'2D',exact:true}).click();assert(await page.locator('.tracking-geo-map').first().isVisible());assert(!(await page.locator('.tracking-map3d').isVisible()));
  // A real import failure must leave the original 2D map usable.
  await page.route('**/vendor/maplibre-gl-6.21.0/*.mjs',r=>r.abort());
  await page.reload();await page.evaluate(()=>{window.node=(tag,text,cls)=>{const e=document.createElement(tag);if(text!==undefined)e.textContent=text;if(cls)e.className=cls;return e;};});
  for(const file of ['vendor/leaflet-1.9.4/leaflet.js','tracking-map3d.js','tracking-geo.js'])await page.addScriptTag({url:base+'/'+file});
  await page.evaluate(async()=>{window.geo=window.mintTrackingGeo.create({host:document.getElementById('host'),alive:()=>true,send:()=>{}});await geo.enter();});await page.getByRole('button',{name:'3D',exact:true}).click();await page.waitForFunction(()=>document.querySelector('.tracking-map3d-message').textContent.includes('indisponível'));assert(await page.locator('.tracking-geo-map').first().isVisible());
  assert.deepEqual(errors,[]);assert.deepEqual(blocked,[]);await page.evaluate(()=>geo.destroy());
  console.log('PASS: real 3D under application CSP, local module/worker, live tiles, synthetic fleet/trail, polling, mobile layout, 2D return and import failure. Evidence:',temp);
 }finally{await browser?.close();server.kill();fs.closeSync(log);}
})().catch(e=>{console.error(e);process.exitCode=1;});
