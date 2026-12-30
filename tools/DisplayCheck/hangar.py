"""Generate offline demos first with demo.py, then pass the output directory."""
import os,sys,json
from pathlib import Path
from playwright.sync_api import sync_playwright
root=Path(__file__).resolve().parents[2]
demo=Path(sys.argv[1])/('FlightAssist-'+json.loads((root/'version.json').read_text())['version']+'-Hangar-Demo.html')
def ok(m): print('PASS',m,flush=True)
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
 p=b.new_page(viewport=dict(width=390,height=844))
 err=[]; online=[]
 p.on('pageerror',lambda e:err.append(str(e)))
 p.on('request',lambda r:online.append(r.url) if r.url.startswith('http') else None)
 p.set_default_timeout(4500);p.goto(demo.resolve().as_uri())
 p.wait_for_selector('#hangarMap')
 assert p.locator('#status').inner_text()=='SIMULATION'
 ok('labelled approach')
 p.click('#pause27');a=p.evaluate('data.hangar.Meters');p.wait_for_timeout(360)
 assert a==p.evaluate('data.hangar.Meters')
 ok('pause')
 for width,expected in [(35,.7),(100,2),(20,.65),(35,.7)]:
  if p.evaluate('data.hangar.GuideWidth')!=width:p.click('#width45')
  measured=p.evaluate('''() => {
   const c=$('hangarGraphic').getContext('2d'),old=c.strokeRect,samples=[];
   c.strokeRect=function(...args){samples.push(this.lineWidth);old.apply(this,args)};
   try{paint()}finally{c.strokeRect=old}
   return samples.slice(0,7)
  }''')
  assert len(measured)==7 and all(abs(x-expected)<.01 for x in measured),measured
  assert p.evaluate('data.hangar.Meters')==a
  ok('seven approach gates at '+str(width)+' percent')

 p.click('#form27');p.wait_for_function('!data.hangar.Funnel');ok('frames')
 p.click('#night27');p.wait_for_function('data.hangar.Night');ok('night')
 p.click('#pause27');p.wait_for_function('data.hangar.Meters<'+str(a));ok('resume')
 for w,h in [(320,568),(375,667),(390,844),(844,390),(768,1024),(1024,768),(1280,720),(1920,1080)]:
  p.set_viewport_size(dict(width=w,height=h));p.wait_for_timeout(75)
  for theme in ['classic','tactical','glass','minimal']:
   p.evaluate('t=>{cfg.theme=t;draw();paint()}',theme)
   result=p.evaluate("""() => {let g=$('hangarMap'),a=$('bridge');return [g.scrollWidth-g.clientWidth,a.scrollWidth-a.clientWidth,
    ...Array.from(g.querySelectorAll('b')).map(x=>x.scrollWidth-x.clientWidth)]}""")
   assert max(result)<=2,(w,theme,result)
  ok('four themes '+str(w))
 p.evaluate('cfg.guide=false;paint()');assert p.locator('#hangarMap').is_hidden();ok('device opt out')
 p.evaluate('cfg.guide=true;editing=true;paint()');assert p.locator('#hangarMap').is_hidden();ok('editor priority')
 p.evaluate('editing=false;preview=true;paint()');assert p.locator('#hangarMap').is_hidden();ok('preview priority')
 p.evaluate('preview=false;testPhase="offline";simulation()');assert p.locator('#hangarMap').is_hidden();ok('offline')
 assert not online and not err,(online,err)
 ok('no requests or browser errors')
 b.close()
