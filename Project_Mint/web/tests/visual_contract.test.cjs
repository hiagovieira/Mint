// Static integration contracts, not screenshot or computed-layout QA.
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../wwwroot'),read=name=>fs.readFileSync(path.join(root,name),'utf8');
const html=read('index.html'),css=read('workspace.css'),shell=read('shell-ui.js');let checks=0;
function check(value,label){assert(value,label);checks++;}
const ids=[...html.matchAll(/\bid="([^"]+)"/g)].map(m=>m[1]);
check(new Set(ids).size===ids.length,'Unique HTML IDs');
for(const id of ['workspace','quick-rail','plant-explorer','desktop-menu','shell-navigation','session-user','navigation','plant-tree','plant-detail','shell-database-status','shell-last-update','editor'])check(ids.includes(id),'Required region '+id);
const scripts=[...html.matchAll(/<script\b([^>]+)>/g)];
for(const [,attrs]of scripts){check(/\bdefer\b/.test(attrs),'Deferred scripts preserve startup');check(/src="\/[^"?]+\.js\?v=/.test(attrs),'Versioned scripts prevent mixed UI generations');}
for(const [,url]of html.matchAll(/(?:src|href)="(\/[^"#]+)"/g)){const filename=url.split('?')[0].slice(1);check(fs.existsSync(path.join(root,filename)),'Local asset '+filename);}
check(!/\son\w+\s*=/.test(html),'No CSP-blocked inline event handlers');
check(!/<script[^>]*>\s*[^<\s]/.test(html),'No inline scripts');
check(html.includes('viewBox="310 340 405 205"'),'Official legacy logo viewport');
const crypto=require('node:crypto'),branding=JSON.parse(fs.readFileSync(path.join(root,'../../tests/fixtures/branding.json'),'utf8'));
check(crypto.createHash('sha256').update(fs.readFileSync(path.join(root,'assets/sli-logo.png'))).digest('hex')===branding.sliLogoSha256,'Approved product logo preserved independently');
for(const color of ['#0D2C48','#164B75','#087BC1','#00B894','#00B8AD','#F4F7FA','#10243A'])check(css.includes(color),'Central palette '+color);
check(css.includes('@media print'),'Print isolation');
check(!/(?:min-)?height:\s*var\(--menu-height\)/.test(css),'Menu measurement has no height feedback loop');
check(shell.includes('ResizeObserver'),'Natural menu/explorer measurement');
check(shell.includes('dataUpdated'),'Real consultation timestamp contract');
check(shell.includes("entityAllowed('read',e.name)"),'Catalog shortcuts respect entity access');
check(!shell.includes('innerHTML'),'No dynamic HTML injection');
check(css.includes('#workspace #desktop-menu>details:nth-last-child(-n+3)>.menu-options'),'Right-edge anchoring is scoped to legacy menus');
check(!css.includes('#workspace .desktop-menu>details:nth-last-child(-n+3)>.menu-options'),'Cadastros is not accidentally right-anchored behind the rail');
check(css.includes('#workspace .desktop-menu>details>.menu-options{left:0;right:auto;'),'Dropdowns default to their trigger left edge');
for(const name of ['styles.css','plant-tree.css']){
  const stylesheet=read(name);
  check(!/(?:^|[{},])\s*aside\b/.test(stylesheet),'Legacy sidebar rules never target nested route notes: '+name);
  check(stylesheet.includes('#plant-explorer{'),'Legacy sidebar styles target the explorer explicitly: '+name);
}
console.log(`Visual contracts: ${checks} PASS (assets, IDs, CSP, cache, logo, tokens and integration). Not visual QA.`);
