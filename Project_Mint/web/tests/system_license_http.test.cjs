'use strict';
// Isolated temporary servers; synthetic keys/licenses, no SQL or physical modules.
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),os=require('node:os'),net=require('node:net'),crypto=require('node:crypto'),{spawn,spawnSync}=require('node:child_process');
(async()=>{
 const root=fs.mkdtempSync(path.join(os.tmpdir(),'sli-system-license-')),data=path.join(root,'data'),key=path.join(root,'issuer.pem');
 const dll=path.resolve('web/build-validation/Mint.Web.dll');
 const port=await new Promise(r=>{const s=net.createServer().listen(0,'127.0.0.1',()=>{const p=s.address().port;s.close(()=>r(p));});});
 const base='http://127.0.0.1:'+port,password=crypto.randomBytes(24).toString('hex');
 const env={...process.env,MINT_WEB_URL:base,MINT_WEB_DATA_DIR:data,MINT_WEB_PASSWORD:password,MINT_SQL_CONNECTION_STRING:'',MINT_SQL_USE_LEGACY_CONFIG:'false',MINT_VIJA_PUBLIC_KEY_FILE:key};
 const log=fs.openSync(path.join(root,'server.log'),'a');let server;
 async function start(){server=spawn('dotnet',[dll],{cwd:root,windowsHide:true,stdio:['ignore',log,log],env});for(let i=0;i<100;i++){try{if((await fetch(base+'/api/session')).ok)return;}catch{}await new Promise(r=>setTimeout(r,100));}throw Error('Server did not start');}
 async function stop(){if(!server)return;await new Promise(resolve=>{server.once('exit',resolve);server.kill();});server=null;}
 async function login(){const res=await fetch(base+'/api/session/login',{method:'POST',headers:{origin:base,'X-Mint-Request':'1','content-type':'application/json'},body:JSON.stringify({password})});assert.equal(res.status,200);return {cookie:res.headers.getSetCookie().map(x=>x.split(';')[0]).join(';'),origin:base,'X-Mint-Request':'1','content-type':'application/json'};}
 try{
  await start();let headers=await login();
  for(const route of ['/catalog','/summary','/plant-tree','/files/backup','/runtime'])assert.equal((await fetch(base+'/api'+route,{headers})).status,200,'Normal access without any license: '+route);
  const rejected=await fetch(base+'/api/MODULE',{method:'POST',headers,body:JSON.stringify({ModuleName:'No license',NumSerie:'99999',Statut:'ACTIVATED'})});assert.equal(rejected.status,403);assert.match((await rejected.json()).error,/Esse módulo não tem licença válida/);
  assert.equal((await fetch(base+'/api/licensing',{headers})).status,403,'License administration still requires rights');
  assert.equal((await fetch(base+'/api/licensing/import',{method:'POST',headers,body:'{"license":{}}'})).status,403);
  assert.equal((await fetch(base+'/api/session/activity',{method:'POST',headers,body:'{}'})).status,200);
  assert.equal((await fetch(base+'/api/session/logout',{method:'POST',headers,body:'{}'})).status,200);
  await stop();
  const install=JSON.parse(fs.readFileSync(path.join(data,'RouteTracking/system.json'),'utf8')).id;
  const seed=spawnSync('dotnet',[path.resolve('tests/ModuleLicensing/bin/Debug/net10.0/MintLicensingTests.dll'),'--seed-client',path.join(data,'Licensing'),install,key,'12345'],{windowsHide:true,encoding:'utf8'});
  assert.equal(seed.status,0,seed.stdout+seed.stderr);
  await start();headers=await login();
  assert.equal((await fetch(base+'/api/catalog',{headers})).status,200);
  assert.equal((await fetch(base+'/api/summary',{headers})).status,200);
  const badModule=await fetch(base+'/api/MODULE',{method:'POST',headers,body:JSON.stringify({ModuleName:'Unlicensed',NumSerie:'99999',Statut:'ACTIVATED'})});
  assert.equal(badModule.status,403);assert.match((await badModule.json()).error,/Esse módulo não tem licença válida\./);
  const blankModule=await fetch(base+'/api/MODULE',{method:'POST',headers,body:JSON.stringify({ModuleName:'No serial',NumSerie:'',Statut:'ACTIVATED'})});assert.equal(blankModule.status,403);
  const licensed=await fetch(base+'/api/MODULE',{method:'POST',headers,body:JSON.stringify({ModuleName:'Licensed',NumSerie:'12345',Statut:'ACTIVATED'})});assert.equal(licensed.status,201);
  const row=await licensed.json();
  const tampered=await fetch(base+'/api/MODULE/'+row.IdModule,{method:'PUT',headers,body:JSON.stringify({ModuleName:'Changed',NumSerie:'99999',Statut:'ACTIVATED'})});assert.equal(tampered.status,403);
  const csv=await fetch(base+'/api/files/MODULE/csv',{method:'POST',headers,body:JSON.stringify({csv:'ModuleName;NumSerie;Statut\r\nOther;99999;ACTIVATED\r\n'})});assert.equal(csv.status,403);
  const modules=await (await fetch(base+'/api/MODULE',{headers})).json();assert.equal(modules.items.length,1);assert.equal(modules.items[0].NumSerie,'12345');
  assert.equal((await fetch(base+'/api/licensing',{headers})).status,403,'Valid license never grants administrator rights');
  console.log('PASS: normal system access without license, module registration denied without matching license, signed registration allowed, serial replacement/CSV blocked, unchanged admin rights. '+root);
 }finally{await stop();fs.closeSync(log);}
})().catch(e=>{console.error(e);process.exitCode=1;});
