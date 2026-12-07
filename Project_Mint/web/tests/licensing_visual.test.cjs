// Isolated UI fixtures; all network intercepted. Never contacts modules, SQL or VIJA.
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),os=require('node:os');
(async()=>{
 const {chromium}=require('playwright'),dir=fs.mkdtempSync(path.join(os.tmpdir(),'mint-license-ui-')),browser=await chromium.launch({channel:'chrome',headless:true});
 try{
  const page=await browser.newPage({viewport:{width:1280,height:1000}}),errors=[],calls=[];page.on('pageerror',e=>errors.push(e.message));
  await page.route('**/*',route=>route.abort());
  await page.setContent('<html lang="pt-BR"><head><meta charset="UTF-8"></head><body><main style="padding:16px"><h1 id="page-title"></h1><section id="license-settings-page" class="database-settings-page"></section></main></body></html>');
  for(const f of ['styles.css','configuration.css','database.css'])await page.addStyleTag({content:fs.readFileSync('web/wwwroot/'+f,'utf8')});
  await page.evaluate(()=>{
   window.state={request:1};window.$=id=>document.getElementById(id);window.node=(tag,text,cls)=>{const e=document.createElement(tag);if(text!==undefined)e.textContent=text;if(cls)e.className=cls;return e;};window.admin=true;window.mintDatabaseSettings={allowed:()=>window.admin};window.calls=[];
   window.api=async(p,m,b)=>{window.calls.push({p,m,b});if(m)return {imported:true};return {installationId:'3830f257-f0d4-439d-9e2c-37c35003c207',issuerFingerprint:'AB'.repeat(32),customerId:'cliente-teste',error:null,licenses:[{licenseId:'test-license',customerId:'cliente-teste',serials:['2606282','2606283','<script>unsafe</script>'],revision:2,expiresAt:'2027-01-01T00:00:00Z',offlineUntil:'2026-12-15T00:00:00Z',active:true}]};};
  });
  await page.addScriptTag({content:fs.readFileSync('web/wwwroot/license-settings.js','utf8')});await page.evaluate(()=>window.mintLicenseSettings.open());
  await page.getByRole('heading',{name:'Licenças dos módulos VIJA'}).waitFor();assert.equal(await page.locator('input[readonly]').inputValue(),'3830f257-f0d4-439d-9e2c-37c35003c207');assert.equal(await page.locator('#license-settings-page script').count(),0);
  await page.locator('input[type=file]').setInputFiles({name:'license.json',mimeType:'application/json',buffer:Buffer.from('{"payload":"fixture"}')});await page.getByRole('button',{name:'Importar licença',exact:true}).click();await page.waitForFunction(()=>window.calls.some(c=>c.m==='POST'));assert.equal(await page.evaluate(()=>window.calls.find(c=>c.m==='POST').p),'/licensing/import');
  await page.screenshot({path:path.join(dir,'licenses-desktop.png'),fullPage:true});await page.setViewportSize({width:390,height:844});await page.screenshot({path:path.join(dir,'licenses-mobile.png'),fullPage:true});assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+1),'No mobile overflow');
  await page.evaluate(async()=>{window.admin=false;await window.mintLicenseSettings.open();});assert.equal(await page.locator('input[type=file]').count(),0);assert.equal(errors.length,0,errors.join('\n'));
  console.log('PASS: Chrome license page, signed-file import wiring, safe text rendering, admin-only UI, responsive desktop/mobile. '+dir);
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});
