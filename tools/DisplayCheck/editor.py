# Optional integration test. Run after building the tests project in Release mode.
import os, tempfile
from pathlib import Path
os.chdir(Path(__file__).resolve().parents[2])
from playwright.sync_api import sync_playwright
from pathlib import Path
import json
with sync_playwright() as pw:
 b=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
 tmp=tempfile.TemporaryDirectory()
 profile=str(Path(tmp.name)/'editor-profile.json')
 err=[]
 def page(width=1280,height=800):
  p=b.new_page(viewport=dict(width=width,height=height),accept_downloads=True)
  p.set_default_timeout(3700);p.on('pageerror',lambda e:err.append(str(e)))
  return p
 def ok(note):print('PASS',note,flush=True)
 f=Path('src/Displays/Panel.html')
 p=page();p.goto(f.resolve().as_uri())
 p.click('#settings');p.check('#focus');p.click('#done');p.evaluate('revealUntil=0;theme()')
 assert not p.locator('header').is_visible();p.locator('.cell').first.click()
 assert p.locator('header').is_visible();ok('instrument-only mode and tap to reveal')
 p.click('#settings');p.uncheck('#focus');p.click('#done')
 p.click('#edit');p.select_option('#size','1');p.select_option('#style','b');p.select_option('#add','hull')
 assert p.evaluate("board().at(-1).id==='hull'")
 p.click('#remove');p.click('#undo');assert p.evaluate('board().length')==10;ok('edit add delete resize undo')
 src=p.locator('.cell').first;dst=p.locator('.cell').nth(1)
 src.drag_to(dst)
 assert p.evaluate('board()[0].id')=='radar';ok('drag and swap')
 p.click('#edit');p.click('#settings');p.click('#newpage');p.fill('#title','Anflug');p.locator('#title').blur()
 p.check('#locked');p.click('#done');assert p.locator('#edit').is_disabled();ok('copy page and lock')
 p.reload();assert p.evaluate("label(cfg.page)")=='Anflug';ok('page title restored')
 p.click('#settings');p.uncheck('#locked');p.select_option('#night','on');p.click('#done');assert 'night' in p.locator('body').get_attribute('class');ok('night')
 p.click('#settings')
 with p.expect_download() as e:p.click('#export')
 e.value.save_as(profile)
 assert json.load(open(profile))['theme']=='classic';ok('profile export')
 assert p.evaluate("""()=>{
  const before=localStorage.getItem(storageKey);
  const old=cfg;cfg={...cfg,ships:{'ship:Huge':{flight:'x'.repeat(120001)}}};store();cfg=old;
  return localStorage.getItem(storageKey)===before&&$('note').textContent.includes('zu groß')
 }""");ok('oversized profile leaves valid browser data intact')
 p.select_option('#theme','glass')
 p.on('dialog',lambda d:d.accept());p.set_input_files('#file',profile);p.wait_for_function("cfg.theme==='classic'");ok('import valid')
 p.set_input_files('#file',dict(name='bad.json',mimeType='application/json',buffer=b'{"version":1,"boards":{"flight":[{"id":"__proto__"}]}}'));p.wait_for_timeout(300)
 assert p.evaluate('cfg.theme')=='classic';ok('import invalid preserves profile')
 for patch in [{'version':1},{'theme':'typo'},{'ships':{'ship:Asgard':{'flight':'p42'}}},{'zoom':101}]:
  profile_before=p.evaluate('JSON.stringify(cfg)')
  incoming=patch if 'version' in patch else {**json.loads(profile_before),**patch}
  p.set_input_files('#file',dict(name='broken.json',mimeType='application/json',buffer=json.dumps(incoming).encode()))
  p.wait_for_function("document.querySelector('#file').value===''")
  assert p.evaluate('JSON.stringify(cfg)')==profile_before
 ok('incomplete profiles and broken references preserve all settings')
 p.click('#done');p.evaluate("testPhase='offline';simulation();offlineAt=Date.now()-20000;paint()")
 assert p.locator('#sleep').is_visible();p.click('#sleep');assert not p.locator('#sleep').is_visible();ok('standby wake')
 p.close()
 p=page()
 p.evaluate("""() => {window.out=[];window.chrome=window.chrome||{};window.chrome.webview={postMessage:m=>out.push(m),addEventListener:(k,fn)=>window.dispatchHost=v=>fn({data:v})}}""")
 p.set_content(f.read_text());assert p.evaluate("out[0].kind")=='ready'
 p.evaluate("""() => {dispatchHost({kind:'init',value:null});dispatchHost({kind:'data',value:{state:'live',phase:'flight',model:'Asgard',speed:126}})}""")
 assert p.locator('#model').inner_text()=='Asgard'
 p.keyboard.press('F11');p.keyboard.press('Escape');p.click('#auto');assert p.evaluate("out.filter(x=>x.kind!=='overview').map(x=>x.kind).join(',')")=='ready,full,window,save'
 ok('desktop message simulation incl. F11 and Esc')
 p.close()
 p=page(320,568);p.goto(f.resolve().as_uri())
 p.click('#settings');p.click('#help summary')
 assert p.locator('#help p').first.is_visible() and p.locator('#help').inner_text().count('Schiff')>0
 assert p.evaluate("$('prefs').scrollWidth<=$('prefs').clientWidth+1")
 p.click('#help summary');p.click('#done');ok('help opens at 320px')
 assert p.evaluate("""() => {
  for(const k of Object.keys(pages))cfg.custom[k]='Ziel '+k;
  for(let n=0;n<12;n++){const k='p'+(400+n);cfg.custom[k]='Kopie '+n;cfg.boards[k]=defaults('landing')}
  cfg.boards.flight=Object.keys(instruments).map(id=>({id,type:'d',size:0}));
  const copy=clean(JSON.parse(JSON.stringify(cfg)));
  return Object.keys(pages).length===12&&Object.keys(copy.custom).length===24&&copy.custom.flightdeck==='Ziel flightdeck'&&copies(copy.custom)===12&&copy.boards.flight.length===47;
 }""");ok('twelve renamed templates, twelve copies and all 47 instruments')
 p.evaluate("localStorage.setItem(storageKey,'{broken')")
 p.reload();p.click('#auto');assert p.evaluate("localStorage.getItem(storageKey)")=="{broken";ok('corrupt local profile retained')
 p.evaluate("localStorage.removeItem(storageKey)");p.reload()
 p.evaluate("testPhase='crew';simulation()");assert p.evaluate("!modelKey()&&metric('speed')==null")
 p.evaluate("testPhase='flight';simulation()");assert p.evaluate("metric('arrival')==null");ok('simulation suppresses incompatible values')
 p.close()
 p=page(390,844)
 p.add_init_script("""Object.defineProperty(navigator,'wakeLock',{value:{request:async type=>{
  if(window.deny)throw Error('denied');window.acquires=(window.acquires||0)+1;
  const lock=new EventTarget();lock.release=async()=>{window.released=true;lock.dispatchEvent(new Event('release'))};return lock}}})""")
 p.goto(f.resolve().as_uri())
 p.click('#settings');p.check('#wake');p.wait_for_function('wake!==null')
 assert p.evaluate("!Object.hasOwn(cfg,'wake')");p.uncheck('#wake')
 assert p.evaluate("window.released&&wake===null");p.evaluate('window.deny=true');p.check('#wake')
 p.wait_for_function("$('wakeState').textContent.includes('abgelehnt')");p.uncheck('#wake');ok('wake lock request, release and refusal with simulated API')
 p.check('#dim')
 assert p.evaluate("brightness(new Date(2026,1,1,2))===.5&&brightness(new Date(2026,1,1,14))===1")
 p.select_option('#night','on');assert p.evaluate("parseFloat(document.body.style.getPropertyValue('--light'))<=.65");ok('smooth clock dimming and night cap')
 p.check('#landingAssist');p.check('#diagnostics');p.select_option('#scenario','landing');p.click('#done')
 p.wait_for_selector('#approach');assert '↓' in p.inner_text('#rateRead') and 'Pakete/s' in p.inner_text('#diag');ok('landing graphic, descent sign and link metrics')
 assert p.evaluate("""() => {
  for(const patch of [{radar:0},{radar:null},{vertical:null},{landed:true},{phase:'quantum'}]){
   simulation();frame({...data,...patch});if(!$('approach').hidden)return false
  }
  simulation();return !$('approach').hidden
 }""");ok('invalid or unsuitable landing inputs suppressed')
 p.click('#settings');p.check('#critical');p.select_option('#scenario','combat');p.click('#done')
 p.wait_for_selector('#flash');assert 'Raketenwarnung' in p.inner_text('#flash')
 p.click('#flash');p.wait_for_timeout(450);assert p.locator('#flash').is_hidden() and p.locator('#alert').is_visible()
 p.click('#settings');p.wait_for_timeout(420);p.click('#done');p.wait_for_timeout(350)
 assert p.locator('#flash').is_hidden() and p.locator('#alert').is_visible()
 ok('dismissed alarm stays dismissed across settings')
 assert p.evaluate("""() => {frame({state:'offline'},false);const ok=linkStatus().includes('Unterbrochen')&&!packets.length;simulation();return ok&&linkStatus().includes('Stabil')}""")
 ok('immediate connection loss and recovery')
 assert p.evaluate("""() => {frame({...data,warnings:[]});simulation();if($('flash').hidden)return false;alertUntil=Date.now()-1;paint();return $('flash').hidden}""")
 ok('dismiss, expiry and rearm large warnings without clearing normal banner')
 p.click('#settings');p.uncheck('#critical');p.select_option('#scenario','flight')
 for k in p.evaluate('Object.keys(library)'):
  p.select_option('#templateList',k);p.click('#useTemplate')
  assert p.evaluate("clean(cfg).page===cfg.page&&board().length>0")
 assert p.evaluate('copies(cfg.custom)===8');ok('eight separately editable library copies with valid references')
 p.click('#done');p.wait_for_timeout(950);assert p.locator('.trend').count()==4
 assert p.evaluate("rows.every(r=>r.trace.getAttribute('d').includes('L'))")
 p.click('#edit');p.select_option('#style','d');p.select_option('#style','t');p.click('#edit')
 assert p.evaluate("""() => {
  const x={...data};history30.unshift({t:performance.now()-32000,values:{speed:42}});lastTick=-1000;frame(x);
  if(history30.some(item=>performance.now()-item.t>30100))return false;
  frame({...x,model:'Fortune'});if(history30.length!==1)return false;
  frame({state:'offline'});return !history30.length&&rows.every(r=>!r.trace.getAttribute('d'))
 }""");ok('time curves prune, reset across ship change and drop stale samples')
 assert p.evaluate("""() => {
  const legacy=fresh();for(const k of ['diagnostics','approach','flash','dim'])delete legacy[k];
  const v=clean(legacy);return !v.diagnostics&&!v.approach&&!v.flash&&!v.dim;
 }""");ok('0.5.20 profiles migrate with new switches off')
 p.close()
 p=page();p.goto(f.resolve().as_uri())
 p.set_viewport_size(dict(width=390,height=844))
 p.click('#settings');p.check('#splitLayout');p.check('#expandAlert');p.click('#done')
 p.click('#edit');p.select_option('#size','0');p.click('#edit')
 assert p.evaluate("portrait()&&board()[0].size===0")
 p.set_viewport_size(dict(width=844,height=390));p.wait_for_function('!portrait()&&rows[0].size===2')
 p.set_viewport_size(dict(width=390,height=844));p.wait_for_function('portrait()&&rows[0].size===0')
 assert p.evaluate("clean(cfg).portrait.flight[0].size===0")
 ok('separate layouts survive rotation and round trip')
 assert p.evaluate("""() => {
  const prior=JSON.stringify(cfg);frame({...data,shield:18});let r=rows.find(x=>x.id==='shield');
  if(!r.grow||r.spanX!==2)return false;frame({...data,shield:82});
  return !r.grow&&JSON.stringify(cfg)===prior
 }""");ok('dynamic size restores without mutating profile')
 p.evaluate("testPhase='crew';simulation();go('flight')")
 p.locator('.cell.missing').first.click();assert 'Pilotensitz' in p.inner_text('#note');ok('missing instrument explains pilot requirement')
 p.close();p=page();p.goto(f.resolve().as_uri())
 for w,h in [(1920,1080),(1280,720),(1024,768),(768,1024),(390,844),(375,667),(844,390),(320,568)]:
  p.set_viewport_size(dict(width=w,height=h));p.wait_for_timeout(100)
  problems=p.evaluate("""() => {
   let issues=[]
   for(const t of ['classic','glass','tactical','minimal']){
    cfg.theme=t;cfg.zoom=120;
    for(const k of Object.keys(pages)){
     testPhase=k;cfg.page=k;simulation();draw();
     for(const r of rows){
      const label=r.box.querySelector('h3')
      if(r.controls){
       if([label,r.box,...r.box.querySelectorAll('button:not([hidden]),.readout')].some(el=>el.scrollWidth>el.clientWidth+2||el.scrollHeight>el.clientHeight+2))issues.push([k,r.id]);
       continue;
      }
      if(label.scrollWidth>label.clientWidth+2||r.num.scrollWidth>r.num.clientWidth+2||r.num.parentElement.scrollWidth>r.num.parentElement.clientWidth+2)
       issues.push([k,r.id])
     }
    }
   }return [...new Set(issues.map(x=>x.join('/')))]
  }""")
  print(w,'clipping',problems,flush=True);assert not problems,problems
 p.close()
 assert not err,err
 b.close()
