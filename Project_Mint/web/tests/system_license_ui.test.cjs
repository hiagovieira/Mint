'use strict';
// Full application startup with intercepted assets/API. No server or hardware contacted.
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),os=require('node:os');
(async()=>{
 const {chromium}=require('playwright'),browser=await chromium.launch({channel:'chrome',headless:true});
 const root=path.resolve('web/wwwroot'),shots=fs.mkdtempSync(path.join(os.tmpdir(),'sli-license-lock-ui-'));
 try{for(const admin of [false,true]){
  const page=await browser.newPage({viewport:{width:1280,height:900}}),errors=[],calls=[];
  page.on('pageerror',e=>errors.push(e.message));
  await page.route('**/*',async route=>{
   const url=new URL(route.request().url());
   if(url.pathname.startsWith('/api/')){
    calls.push(url.pathname);
    if(url.pathname==='/api/session')return route.fulfill({json:{authenticated:true,loginEnabled:true,mode:'demonstracao',username:'test',permissions:admin?['ConfigSite','AdminPassword']:[],menuRights:{},entityAccess:{}}});
    if(url.pathname==='/api/licensing')return route.fulfill({json:{installationId:'3830f257-f0d4-439d-9e2c-37c35003c207',licenses:[],error:null}});
    if(url.pathname==='/api/catalog')return route.fulfill({json:{entities:[{name:'MODULE',label:'Módulos',idField:'IdModule',fields:[{name:'ModuleName',label:'Nome',type:'text',required:true,maxLength:200},{name:'NumSerie',label:'Série',type:'text',maxLength:200}]}]}});
    if(url.pathname==='/api/MODULE'&&route.request().method()==='POST')return route.fulfill({status:403,json:{error:'Esse módulo não tem licença válida.'}});
    return route.fulfill({json:{configured:false,connected:false,entities:[],tables:{},items:[],total:0,versions:{},idleSeconds:0,state:'disabled'}});
   }
   const file=path.resolve(root,'.'+(url.pathname==='/'?'/index.html':url.pathname));
   if(!file.startsWith(root+path.sep)||!fs.existsSync(file))return route.abort();
   const types={'.js':'application/javascript','.css':'text/css','.html':'text/html','.json':'application/json','.svg':'image/svg+xml','.png':'image/png'};
   return route.fulfill({body:fs.readFileSync(file),contentType:types[path.extname(file)]||'application/octet-stream'});
  });
  await page.goto('http://sli.test/');
  await page.locator('#workspace').waitFor({state:'visible'});
  await page.waitForFunction(()=>document.querySelector('#navigation a'));
  assert.equal(await page.locator('#login-screen').isVisible(),false);
  assert.equal(await page.locator('body.license-blocked').count(),0);
  assert.equal(await page.locator('#plant-explorer').isVisible(),true);
  assert.equal(await page.getByRole('link',{name:'Sair',exact:true}).count(),0,'Standalone logout button is not shown');
  assert(!calls.includes('/api/licensing'),'Opening the system never requires license administration');
  await page.evaluate(()=>{location.hash='#MODULE';});
  await page.locator('#records').waitFor({state:'visible'});
  await page.getByRole('button',{name:'Novo cadastro',exact:true}).click();
  await page.locator('#field-ModuleName').fill('Unlicensed module');
  await page.locator('#field-NumSerie').fill('99999');
  await page.locator('#save-record').click();
  const notice=page.getByRole('alertdialog',{name:'Módulo sem licença válida'});
  await notice.waitFor();
  await notice.getByText('Esse módulo não tem licença válida.',{exact:true}).waitFor();
  const rect=await notice.boundingBox(),viewport=page.viewportSize();
  assert(Math.abs(rect.x+rect.width/2-viewport.width/2)<2&&Math.abs(rect.y+rect.height/2-viewport.height/2)<2,'License message is centered');
  assert.equal(await page.locator('#editor').isVisible(),true,'Rejected insertion stays in editor');
  assert.equal(errors.length,0,errors.join('\n'));
  await page.screenshot({path:path.join(shots,admin?'admin-desktop.png':'operator-desktop.png'),fullPage:true});
  await page.setViewportSize({width:390,height:844});
  assert(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth+1),'No mobile overflow');
  await page.screenshot({path:path.join(shots,admin?'admin-mobile.png':'operator-mobile.png'),fullPage:true});
  await notice.getByRole('button',{name:'OK',exact:true}).click();
  await page.locator('#module-license-notice').waitFor({state:'detached'});
  assert.equal(await page.locator('#module-license-notice').count(),0);
  assert.equal(await page.locator('#editor').isVisible(),true,'OK returns to unchanged editor');
  await page.close();
 }console.log('PASS: application opens normally without license; navigation works; unlicensed insertion shows exact error, administrator/operator and desktop/mobile. '+shots);
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});
