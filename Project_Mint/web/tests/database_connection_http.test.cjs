// Isolated server, random password, no production database or configuration.
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),os=require('node:os'),crypto=require('node:crypto'),net=require('node:net'),{spawn}=require('node:child_process');
(async()=>{
 const root=fs.mkdtempSync(path.join(os.tmpdir(),'mint-db-http-')),dll=path.resolve(__dirname,'../build-validation/Mint.Web.dll');
 const port=await new Promise(r=>{const s=net.createServer().listen(0,'127.0.0.1',()=>{const p=s.address().port;s.close(()=>r(p));});});
 const base='http://127.0.0.1:'+port,password=crypto.randomBytes(24).toString('hex');
 const log=fs.openSync(path.join(root,'server.log'),'a');const server=spawn('dotnet',[dll],{cwd:root,windowsHide:true,stdio:['ignore',log,log],env:{...process.env,MINT_WEB_URL:base,MINT_WEB_DATA_DIR:path.join(root,'data'),MINT_WEB_PASSWORD:password,MINT_SQL_CONNECTION_STRING:'',MINT_SQL_USE_LEGACY_CONFIG:'false'}});
 try{
  let ready=false;for(let i=0;i<100;i++){try{if((await fetch(base+'/api/session')).ok){ready=true;break;}}catch{}await new Promise(r=>setTimeout(r,100));}assert(ready,'Server starts');
  assert.equal((await fetch(base+'/api/database/connection')).status,401);
  assert.equal((await fetch(base+'/api/licensing')).status,401);
  const login=await fetch(base+'/api/session/login',{method:'POST',headers:{origin:base,'X-Mint-Request':'1','content-type':'application/json'},body:JSON.stringify({password})});assert.equal(login.status,200);const cookie=login.headers.getSetCookie().map(c=>c.split(';')[0]).join(';');
  const headers={cookie,origin:base,'X-Mint-Request':'1','content-type':'application/json'};
  assert.equal((await fetch(base+'/api/licensing',{headers})).status,403,'Local operator cannot read license administration');
  assert.equal((await fetch(base+'/api/licensing/import',{method:'POST',headers,body:'{"license":{}}'})).status,403,'Local operator cannot import license');
  for(const [suffix,method]of [['','GET'],['','POST'],['/test','POST']]){
   const result=await fetch(base+'/api/database/connection'+suffix,{method,headers,...(method==='POST'?{body:JSON.stringify({server:'',database:'',integratedSecurity:true,user:'',password:''})}:{})});assert.equal(result.status,403,'Local operator without administrator rights is denied');
  }
  const denied=await fetch(base+'/api/database/connection',{method:'POST',headers:{cookie,'content-type':'application/json'},body:'{}'});assert.equal(denied.status,403,'Origin/CSRF required');
  assert(!fs.existsSync(path.join(root,'data/database-connection.protected')),'Invalid form cannot replace connection');
  console.log('PASS: anonymous denial, administrator-only GET/test/save, local-operator denial, CSRF, isolated persistence. No SQL contacted. Evidence: '+root);
 }finally{server.kill();fs.closeSync(log);}
})().catch(e=>{console.error(e);process.exitCode=1;});
