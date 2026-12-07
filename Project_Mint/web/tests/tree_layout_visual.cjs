// Real browser layout fixture, synthetic plant; no server, credentials or SQL.
const assert=require('node:assert/strict'),path=require('node:path'),fs=require('node:fs'),os=require('node:os'),{chromium}=require('playwright');
(async()=>{
 const out=fs.mkdtempSync(path.join(os.tmpdir(),'mint-tree-layout-')),browser=await chromium.launch({channel:'chrome',headless:true});
 try{
  const page=await browser.newPage({viewport:{width:1280,height:800}});
  const label=(name,leaf=false)=>'<button class="plant-node"'+(leaf?' data-entity="TRANSPONDERS"':'')+'><span class="plant-node-icon">'+(leaf?'♧':'▱')+'</span><span class="plant-node-label">'+name+'</span><span class="plant-node-state" data-state="active"></span></button>';
  const branch=(name,inner)=>'<li><details open><summary>'+label(name)+'<small class="plant-count">24</small></summary><ul>'+inner+'</ul></details></li>';
  const leaves=Array.from({length:24},(_,i)=>'<li>'+label((i+1)+'. ACOPLAMENT/ACO PO MOTOR EXTREMAMENTE LONGO '+('ABC'.repeat(12)),true)+'</li>').join('');
  const tree=branch('VIJA Automacao',branch('PLTCM/ENTRADA',branch('DESEMPENAD/ROL PUXA 2',leaves)));
  await page.setContent('<div id="workspace"><aside id="plant-explorer"><div class="nav-label">ESTRUTURA INDUSTRIAL</div><nav id="navigation"><section id="plant-sidebar"><p id="plant-status">Planta do SQL Server · edição habilitada.</p><div id="plant-tree"><select><option>Estrutura da planta</option></select><ul class="plant-root">'+tree+'</ul></div></section><button class="sidebar-expand">Expandir cadastros</button><div class="sidebar-shortcuts" hidden></div></nav></aside></div>');
  for(const file of ['styles.css','plant-tree.css','workspace.css'])await page.addStyleTag({path:path.resolve(__dirname,'../wwwroot',file)});
  for(const width of [292,245,220]){
   await page.locator('#plant-explorer').evaluate((el,w)=>el.style.width=w+'px',width);
   const geometry=await page.evaluate(()=>{const nav=document.querySelector('#navigation'),tree=document.querySelector('#plant-sidebar'),toggle=document.querySelector('.sidebar-expand');return {scroll:nav.scrollHeight,height:nav.clientHeight,overflow:nav.scrollWidth>nav.clientWidth+1,overlap:toggle.getBoundingClientRect().top<tree.getBoundingClientRect().bottom-1,clipped:[...document.querySelectorAll('.plant-node-label')].some(el=>el.scrollWidth>el.clientWidth+1)};});
   assert(!geometry.overflow,'No horizontal overflow at '+width);assert(!geometry.clipped,'Names wrap at '+width);assert(!geometry.overlap,'Shortcuts do not overlay tree at '+width);assert(geometry.scroll>geometry.height,'Tree scrolls vertically');
   await page.locator('#navigation').evaluate(el=>el.scrollTop=el.scrollHeight);assert(await page.locator('.sidebar-expand').isVisible());
   const reachable=await page.locator('.sidebar-expand').evaluate(el=>{const n=document.querySelector('#navigation').getBoundingClientRect(),r=el.getBoundingClientRect();return r.top>=n.top&&r.bottom<=n.bottom+1;});assert(reachable,'Shortcuts reachable after last point');
   await page.locator('#navigation').evaluate(el=>el.scrollTop=0);await page.screenshot({path:path.join(out,'tree-'+width+'.png')});
  }
  console.log('PASS: real Chrome layout at 292/245/220px, wrapped long names, no horizontal clipping or shortcut overlap, last item reachable. Evidence: '+out);
 }finally{await browser.close();}
})().catch(e=>{console.error(e);process.exitCode=1;});
