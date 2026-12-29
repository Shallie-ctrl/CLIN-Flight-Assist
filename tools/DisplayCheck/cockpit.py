"""Run with Playwright and the optional CLIN_TEST_CHROMIUM browser."""
import os
from pathlib import Path
from playwright.sync_api import sync_playwright
def ok(x):print("PASS",x,flush=True)
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
 p=b.new_page(viewport=dict(width=390,height=844))
 err=[]
 p.on('pageerror',lambda e:err.append(str(e)))
 p.set_default_timeout(30000)
 p.goto((Path(__file__).resolve().parents[2]/'src/Displays/Panel.html').as_uri())
 p.click('#settings')
 for i,k in enumerate(['radar','speed','gear','clock']):p.select_option('#pin'+str(i),k)
 p.select_option('#visualMode','smart')
 p.click('#done')
 p.evaluate("go('systems')")
 p.wait_for_selector('#shieldMap')
 assert p.locator('#pinned div').count()==4
 assert p.locator('#sectors path').count()==4
 ok('persistent pins and smart ship page')
 p.reload();p.wait_for_selector('#shieldMap')
 assert p.evaluate("cfg.visual==='smart'&&cfg.pins.join()==='radar,speed,gear,clock'")
 ok('profile survives reload')
 for n in [0,1,2,4]:
  assert p.evaluate("""n=>{
  frame({...data,faces:[12,43,89,72].slice(0,n)});
  return $('sectors').children.length===n&&(n!==1||$('sb').textContent==='')&&(n!==4||$('sl').textContent==='89 %')
  }""",n)
  ok('shield geometry '+str(n))
 assert p.evaluate("""()=>{
  frame({state:'offline'},false);return !$('sectors').children.length&&$('skin').textContent==='—'&&$('pinValue0').textContent==='—'
 }""")
 ok('offline clears stale values')
 p.evaluate("testPhase='landing';simulation();go('landing')")
 p.wait_for_selector('#finalMap');p.click('#targetRate')
 assert p.evaluate("cfg.target===3&&$('safeBand').getAttribute('height')==='33'&&$('gearNum').textContent==='Unten'")
 ok('interactive landing target and gear')
 assert p.evaluate("""()=>{
  frame({...data,phase:'quantum'});return $('radNum').textContent==='—'&&$('rateWing').style.visibility==='hidden'
 }""")
 ok('jump suppresses descent')
 assert p.evaluate("""()=>{
  frame({...data,phase:'landing',landed:true,vertical:0});
  return $('rateHint').textContent==='GELANDET'&&$('rateWing').style.visibility==='hidden'&&$('vertNum').textContent==='—'
 }""")
 ok('landed sample never presented as descent guidance')
 assert p.evaluate("""()=>{
  frame({...data,phase:'landing',landed:false,vertical:NaN,radar:-2});
  return $('rateHint').textContent==='KEIN MESSWERT'&&$('radNum').textContent==='—'
 }""")
 ok('bad altitude or vertical data is neutral')
 assert p.evaluate("""()=>{
  cfg.locked=true;paint();const locked=$('targetRate').disabled;
  cfg.locked=false;simulation();draw();return locked&&!$('targetRate').disabled&&visibleMode()==='final'
 }""")
 ok('locked approach target cannot be edited')
 p.click('#edit');p.wait_for_selector('#stage');p.click('#edit');p.wait_for_selector('#finalMap')
 ok('editing reveals tiles')
 assert p.evaluate("""()=>{
 for(const bad of [{pins:['x']},{pins:['speed','speed']},{target:0},{visual:'x'}]){
  try{clean({...cfg,...bad});return false}catch{}
 }
 return true
 }""")
 ok('invalid pins, target and page mode rejected')
 for w,h in [(320,640),(390,844),(844,390),(1024,768),(1280,720)]:
  p.set_viewport_size(dict(width=w,height=h))
  for mode in ['final','ship']:
   p.evaluate("m=>{cfg.visual=m;simulation();draw()}",mode)
   p.wait_for_timeout(150)
   assert p.evaluate("document.documentElement.scrollWidth<=innerWidth&&$('bridge').scrollWidth<=$('bridge').clientWidth+1"),(w,h,mode)
  ok('both views fit width '+str(w))
 assert not err,err
 b.close()
