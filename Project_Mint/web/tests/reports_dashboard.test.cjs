const assert=require('node:assert/strict'),fs=require('node:fs'),vm=require('node:vm');
const ctx={window:{},Intl,TextEncoder,Blob,setTimeout};
for(const f of ['reports.js','reports-export.js'])vm.runInNewContext(fs.readFileSync('web/wwwroot/'+f,'utf8'),ctx);
const summarize=ctx.window.mintReports.summarize;
const rows=[{id:1,reportId:1,type:0,areaId:1,area:'Linha A',equipmentId:1,equipment:'Motor',quantity:0,unit:'gr',lubricant:'Graxa',date:'2026-12-01'},
 {id:2,reportId:1,type:1,areaId:1,area:'Linha A',equipmentId:1,equipment:'Motor',quantity:100,unit:'gr',lubricant:'Graxa',error:'Obstrução',date:'2026-12-01'},
 {id:3,reportId:1,type:1,areaId:2,area:'Linha B',equipmentId:2,equipment:'Bomba',quantity:2,unit:'cm³',lubricant:'Óleo',error:'Vazamento',date:'2026-12-02'},
 {id:4,reportId:1,type:3,quantity:900,unit:'gr'},
 {id:5,reportId:1,type:2,quantity:800,unit:'gr'},
 {id:6,reportId:1,type:0,quantity:null,unit:'gr'},
 {id:7,reportId:1,type:0,quantity:20,unit:null},
 {id:8,reportId:1,type:null,quantity:600,unit:'gr'}];
const data={headers:[{id:1,points:10}],rows},s=summarize(data);
assert.equal(s.done.length,5);assert.equal(s.normal,3);assert.equal(s.forgotten,1);assert.equal(s.unknown,1);assert.equal(s.unclassified,1);assert.equal(s.anomalies.length,2);assert.equal(s.planned,10);assert.equal(s.missingQuantity,2);assert.equal(s.units.find(u=>u.label==='gr').value,100);assert.equal(s.units.find(u=>u.label==='cm³').value,2);assert.equal(s.consumption.length,2,'Different units cannot be summed');
const filtered=summarize(data,{area:'1|Linha A'});assert.equal(filtered.rows.length,2);assert.equal(filtered.planned,null,'Filtering cannot invent planned denominator');assert.equal(filtered.done.length,2);
assert.equal(summarize({headers:[{points:null}],rows}).planned,null,'Missing planned count is not zero');assert.equal(summarize({headers:[],rows:[]}).done.length,0);
(async()=>{const blob=ctx.window.mintReportsExport.workbook([['Equipamento','Quantidade'],['=HYPERLINK("bad")',0],['A&B <motor>',1.25]]);fs.writeFileSync(process.env.TEMP+'/mint-reports-test.xlsx',Buffer.from(await blob.arrayBuffer()));console.log('PASS: real classifications, null/zero handling, separate units, anomaly totals, filters, missing denominator; Excel fixture saved.');})().catch(e=>{console.error(e);process.exitCode=1;});
