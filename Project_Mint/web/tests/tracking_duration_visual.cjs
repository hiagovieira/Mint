// Authenticated, isolated application QA with a copy of a real route snapshot.
// No SQL, hardware commands, production file updates or GPS sharing.
const fs=require('node:fs'),path=require('node:path'),os=require('node:os'),net=require('node:net'),crypto=require('node:crypto'),{spawn}=require('node:child_process'),assert=require('node:assert/strict');
const {chromium}=require('playwright');
(async()=>{
 const web=path.resolve(__dirname,'..'),directory=fs.mkdtempSync(path.join(os.tmpdir(),'mint-route-visual-'));
 const run=JSON.parse(fs.readFileSync(process.env.MINT_VISUAL_RUN||path.join(web,'App_Data/RouteTracking/sqlserver/b26578c3-4295-46df-a13b-32642257f630.json'),'utf8'));
 const routes=path.join(directory,'RouteTracking');fs.mkdirSync(path.join(routes,'local'),{recursive:true});
 fs.copyFileSync(process.env.MINT_VISUAL_RUN?path.join(path.dirname(path.dirname(process.env.MINT_VISUAL_RUN)),'system.json'):path.join(web,'App_Data/RouteTracking/system.json'),path.join(routes,'system.json'));
 fs.writeFileSync(path.join(routes,'local',run.id+'.json'),JSON.stringify(run));
 const port=await new Promise(resolve=>{const server=net.createServer();server.listen(0,'127.0.0.1',()=>{const port=server.address().port;server.close(()=>resolve(port));});});
 const base='http://127.0.0.1:'+port,password=crypto.randomBytes(32).toString('hex');
 const dll=process.env.MINT_TEST_DLL||path.join(os.tmpdir(),'mint-fidelity-build/Mint.Web.dll');
 const log=fs.openSync(path.join(directory,'server.log'),'a');
 const server=spawn('dotnet',[dll],{cwd:web,windowsHide:true,stdio:['ignore',log,log],env:{...process.env,MINT_WEB_DATA_DIR:directory,MINT_WEB_URL:base,MINT_WEB_PASSWORD:password,MINT_SQL_USE_LEGACY_CONFIG:'false',MINT_SQL_CONNECTION_STRING:'',MINT_SQL_TREE_WRITES:'false'}});
 let browser;
 try {
 for(let i=0;i<80;i++){try{if((await fetch(base+'/api/session')).ok)break;}catch{}await new Promise(r=>setTimeout(r,200));}
 browser=await chromium.launch({channel:'chrome',headless:true});const page=await browser.newPage({viewport:{width:1920,height:1080},deviceScaleFactor:1});
 await page.goto(base+'/#tracking/'+run.id);await page.locator('#password').fill(password);await page.locator('#login-form button[type="submit"]').click();
 await page.locator('.execution-area-name strong').first().waitFor();await page.waitForTimeout(1000);
 if(process.env.MINT_VISUAL_RUN){await page.locator('.execution-area details').evaluateAll(nodes=>nodes.forEach(n=>n.open=true));assert(await page.locator('.execution-point-clock strong').allTextContents().then(v=>v.includes('00:02:00')&&v.includes('00:01:00')));}
 const out=path.join(web,'Documentation/evidence/route-duration',process.env.MINT_VISUAL_RUN?'controlled-registers':'saved-snapshot');
 fs.mkdirSync(out,{recursive:true});await page.screenshot({path:path.join(out,'desktop-1920.png'),fullPage:true});assert(await page.locator('.execution-point-clock').count()>0);assert(await page.locator('.execution-map-clock strong').textContent()==='--:--:--');await page.setViewportSize({width:390,height:844});await page.screenshot({path:path.join(out,'mobile-390.png'),fullPage:true});assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),'Mobile overflow');await page.setViewportSize({width:1920,height:1080});
 const metrics=await page.evaluate(()=>({viewport:[innerWidth,innerHeight],zoom:devicePixelRatio,title:getComputedStyle(document.querySelector('.tracking-header h2')).fontSize,card:getComputedStyle(document.querySelector('.execution-card-title')).fontSize,point:getComputedStyle(document.querySelector('.tracking-live-point strong')).fontSize,map:document.querySelector('.tracking-geo-map').getBoundingClientRect().height,area:document.querySelector('.execution-area-name strong').textContent,overflow:document.documentElement.scrollWidth>innerWidth}));
 assert.equal(metrics.title,'26px');assert.equal(metrics.card,'18px');assert.equal(metrics.point,'14px');assert.equal(metrics.overflow,false);assert.equal(metrics.area,run.points[0].equipment);
 fs.writeFileSync(path.join(out,'after-app-metrics.json'),JSON.stringify(metrics,null,2));console.log('PASS authenticated isolated app:',metrics);
 }finally{await browser?.close();server.kill();fs.closeSync(log);}
})().catch(e=>{console.error(e);process.exitCode=1;});
