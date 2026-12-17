'use strict';
// No browser, hardware, database or live license state is accessed.
const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
const source=fs.readFileSync('web/wwwroot/app.js','utf8');
const start=source.indexOf('async function api('),end=source.indexOf('\nfunction node(',start);
let notices=0;
const context=vm.createContext({state:{source:'sqlserver'},window:{},
 fetch:async()=>({ok:false,status:403,json:async()=>({error:'Esse módulo não tem licença válida. Série: 123.'})}),
 showModuleLicenseNotice:()=>notices++,showLogin:()=>{throw Error('Unexpected login');}});
vm.runInContext(source.slice(start,end),context);
async function denied(path,method='GET',body){await assert.rejects(context.api(path,method,body));}
(async()=>{
 for(const path of ['/module/identity?transport=USB','/module/identity?transport=Wi-Fi','/module/connection-status','/module/settings'])await denied(path);
 await denied('/module/read','POST',{action:'serial'});
 await denied('/module/transfer','POST',{});
 await denied('/configuration','POST',{tab:'tabPage6',action:'remove'});
 await denied('/configuration','POST',{tab:'tabPage3',action:'create'});
 assert.equal(notices,0,'Read/background/non-registration failures never open a license modal');
 for(const action of ['create','save'])await denied('/configuration','POST',{tab:'tabPage6',action});
 await denied('/MODULE','POST',{});
 await denied('/MODULE/12','PUT',{});
 await denied('/files/MODULE/csv','POST',{});
 assert.equal(notices,5,'Module registration failures still open the license modal');
 console.log('PASS: license popup only on explicit module registration, never on automatic reads.');
})().catch(e=>{console.error(e);process.exitCode=1;});
