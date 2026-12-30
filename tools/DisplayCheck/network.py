# Optional integration test. Run after building the tests project in Release mode.
import os, tempfile
from pathlib import Path
os.chdir(Path(__file__).resolve().parents[2])
from playwright.sync_api import sync_playwright
from PIL import Image
import io,zxingcpp,subprocess,base64,time,json,sys
s=subprocess.Popen(['dotnet','tests/bin/Release/net8.0/Rules.Tests.dll','--display-check'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True)
def cmd(x):
 print(x,file=s.stdin,flush=True)
 a=s.stdout.readline().strip()
 if x in ['design:state','status']:return json.loads(a)
 if x=='qr':
  img=Image.open(io.BytesIO(base64.b64decode(a)))
  return zxingcpp.read_barcode(img).text
 assert a=='OK',a
def ok(x):print("PASS",x,flush=True)
def wait(p,js):
 for i in range(65):
  if p.evaluate(js):return
  p.wait_for_timeout(100)
 print(p.evaluate("[cfg.page,data.state,data.phase,document.getElementById('note').textContent,deckAsk]"))
 raise AssertionError(js)
def pick(p,key,v):
 p.locator('#'+key).select_option(v)
def expect(p,key,value):
 wait(p,"() => document.querySelector('#%s').textContent.includes('%s')"%(key,value))
errors=[]
try:
 origin=s.stdout.readline().strip();print(origin,flush=True);assert origin.startswith('https://127.0.0.1:')
 with sync_playwright() as pw:
  b=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
  # Isolated local server uses a disposable, untrusted loopback certificate.
  def client(w,h):
   ctx=b.new_context(ignore_https_errors=True,viewport=dict(width=w,height=h))
   p=ctx.new_page();p.set_default_timeout(3700);p.on('pageerror',lambda e:errors.append(str(e)))
   p.on('console',lambda msg:print(msg.text[:240],flush=True) if msg.type=='error' and '403' not in msg.text else None)
   return p
  a=client(390,830);c=client(1180,800)
  a.goto(origin);a.locator('#lost').wait_for();ok('unpaired page no data')
  link=cmd('qr');assert link.startswith(origin+'/#join=');ok('real QR decoded')
  a.goto('about:blank');a.goto(link)
  a.locator('#device').fill('Telefon');a.click('#join');expect(a,'model','Asgard');ok('paired smartphone and streaming')
  assert a.url==origin+'/' and len(a.context.cookies())==1
  cookie=a.context.cookies()[0];assert cookie['secure'] and cookie['httpOnly'] and cookie['sameSite']=='Strict';ok('secure cookie, QR removed')
  c.goto(link);c.click('#join');expect(c,'pairmsg','fehlgeschlagen');ok('QR replay blocked')
  c.goto('about:blank');c.goto(cmd('qr'));c.click('#join');expect(c,'model','Asgard');ok('second device')
  a.wait_for_timeout(2400)
  overview=cmd('status');assert [x['width'] for x in overview]==[390,1180] and overview[0]['tiles'][0]['id']=='speed'
  ok('two independent live device overviews')
  for page in [a,c]:page.evaluate("go('deck')")
  on=a.locator('.switches').nth(7).locator('button').nth(1)
  wait(a,'deckState.Slots?.length===2')
  assert on.is_enabled() and c.locator('.switches button:enabled').count()==0
  ok('deck permission isolated by device')
  on.click();expect(a,'note','TEST v_power_set_on');ok('explicit SDK slot via HTTPS fixture')
  a.wait_for_timeout(500)
  off=a.locator('.switches').nth(7).locator('button').first
  off.click();expect(a,'note','bestätigen')
  a.wait_for_timeout(550);off.click();expect(a,'note','TEST v_power_set_off')
  ok('critical power off requires second touch')
  for page in [a,c]:page.evaluate("go('flightdeck')")
  wait(a,"!$('fdButtonoff').disabled")
  assert c.locator('#fdButtonoff').is_disabled() and a.locator('#fdButtonping').is_disabled()
  ok('flight deck live permissions and SDK subset')
  a.wait_for_timeout(480);a.click('#fdButtonoff')
  wait(a,"deckAsk==='power-'&&$('fdButtonoff').classList.contains('confirming')")
  a.wait_for_timeout(480);a.click('#fdButtonoff')
  wait(a,"!deckAsk&&deckState.Message==='TEST v_power_set_off'")
  ok('flight deck power confirmation over TLS')
  assert a.inner_text('#fdWhere')=='—' and c.inner_text('#fdWhere')=='—'
  cmd('nav:on');expect(a,'fdWhere','Riker Memorial');expect(a,'fdLaw','3')
  assert c.inner_text('#fdWhere')=='—' and '876' not in a.inner_text('#fdMoney')
  ok('flight deck opt in changes only one display')
  cmd('nav:off');expect(a,'fdWhere','—')
  assert '3' not in a.inner_text('#fdLaw')
  ok('flight deck live withdrawal')
  wait(a,"$('fdKind').textContent==='3D'")
  assert a.evaluate("library43.lookup(data)[0]==='Asgard'")
  ok('flight deck mesh from authenticated server')
  assert a.evaluate("fetch('/fleet-model?index=253').then(r=>r.status)") == 400
  assert b.new_context(ignore_https_errors=True).request.get(a.url.split('#')[0].rstrip('/')+'/fleet-model?index=29').status == 403
  ok('flight deck invalid and unpaired model rejected')
  cmd('job:on');wait(a,"data.mission?.title==='Testauftrag'")
  assert c.evaluate("!data.mission")
  cmd('job:off');wait(a,"!data.mission")
  ok('flight deck separate mission permission')
  a.wait_for_timeout(2400)
  assert all(x['visual']=='flightdeck' and x['page']=='flightdeck' for x in cmd('status'))
  ok('flight deck manager feedback')
  cmd('switches')
  wait(a,"data.limit===false&&data.limitAvailable===false")
  assert a.is_disabled('#fdButtonlimit')
  cmd('sdk45')
  wait(a,"!$('fdButtonlimit').disabled")
  assert c.is_disabled('#fdButtonlimit') and a.is_disabled('#fdButtonsafe')
  a.click('#fdButtonlimit')
  wait(a,"deckState.Message==='TEST v_ifcs_speed_limiter_on'")
  assert a.evaluate("data.limit===false")
  ok('explicit speed limiter ON despite inactive flag, no fabricated state, no permission bypass')
  for group,slot,expected in [('ports','portLock+','v_lock_all_ports'),('ports','portLock-','v_unlock_all_ports'),('lock','lock-','v_unlock_all_doors'),('lock','lock+','v_lock_all_doors')]:
   a.wait_for_timeout(480);a.click('#fdButton'+group)
   choice=a.locator('[data-choice="'+slot+'"]')
   choice.click()
   if slot!='lock+':
    wait(a,"deckAsk==='"+slot+"'")
    a.wait_for_timeout(470);choice.click()
   wait(a,"deckState.Message==='TEST "+expected+"'")
   a.click('#fdClose')
   ok('independent '+expected)
  a.wait_for_timeout(480);a.click('#fdButtonscan')
  assert a.is_disabled('[data-choice="scan+"]')
  a.click('[data-choice="scanMode+"]')
  wait(a,"deckState.Message==='TEST v_set_scan_mode'")
  assert a.is_disabled('[data-choice="scan+"]')
  cmd('scanner');wait(a,"data.scanning===true")
  a.wait_for_timeout(490);a.click('[data-choice="scan+"]')
  wait(a,"deckState.Message==='TEST v_scanning_trigger_scan'")
  a.click('#fdClose');cmd('flight')
  ok('scan requires a separate tap after mode feedback')
  a.click('#fdButtonpips');a.click('#energy45 #back');wait(a,"cfg.page==='flightdeck'")
  a.click('#fdButtonpips');a.click('#energy45 #custom');a.click('#energy45 #classic')
  pip=a.locator('.switches').first
  pip.locator('button').nth(1).click()
  assert pip.locator('.lit').count()==1 and pip.locator('button:visible').count()==2
  a.evaluate("go('flight');go('pips')")
  assert pip.locator('.lit').count()==1
  ok('plan survives page changes and unsupported live pips stay hidden')
  for page in [a,c]:page.evaluate("cfg.auto=true;go('flight',false);guideDismissed=false")
  cmd('hangar');wait(a,"visibleMode()==='hangar'");wait(c,"visibleMode()==='hangar'")
  expect(a,'hgRange','500 m');expect(c,'hangarCue','12° links')
  ok('Hangar guide reaches both paired devices')
  a.wait_for_timeout(2050)
  assert all(x['visual']=='hangar' for x in cmd('status'))
  ok('Hangar guide reported to display manager')
  cmd('descent')
  for page in [a,c]:
   expect(page,'hangarTitle','LANDEANFLUG');expect(page,'hgRange','—');expect(page,'hangarHint','Aufsetztendenz · normal')
   assert page.evaluate('data.hangar.Yaw===null && data.hangar.Pitch===null && data.hangar.Right===null')
  ok('passive landing on both devices without a target')
  cmd('optical')
  for page in [a,c]:
   expect(page,'hangarTitle','OPTISCH');expect(page,'hgRange','—');expect(page,'hangarCue','12° rechts · 5° auf')
   assert page.evaluate('data.hangar.Right===null && data.hangar.Meters===null && !("image" in data.hangar)')
  ok('optical guide with pitch and no range or image on both devices')
  cmd('lost');expect(a,'hangarCue','Suche Hangarschrift');expect(c,'hangarCue','Suche Hangarschrift')
  assert all(page.evaluate('data.hangar.Yaw===null&&data.hangar.Pitch===null') for page in [a,c])
  ok('loss removes both image directions')
  cmd('optical');expect(a,'hangarCue','12° rechts');expect(c,'hangarCue','12° rechts')
  ok('optical reacquisition')
  a.click('#hgSwitch');wait(a,"visibleMode()==='tiles'");assert c.evaluate("visibleMode()==='hangar'")
  ok('independent dismissal')
  cmd('flight');wait(a,"!data.hangar");wait(c,"visibleMode()==='tiles'")
  assert c.evaluate("cfg.page==='flight'");ok('return to cockpit after approach')
  cmd('groups');wait(a,"cfg.page==='systems'");wait(c,"cfg.page==='landing'");ok('coordinated cockpit profile')
  a.wait_for_timeout(2350);c.once('dialog',lambda dialog:dialog.accept());cmd('copy');wait(c,"cfg.page.startsWith('p')");assert c.evaluate("board().map(x=>x.id)")==a.evaluate("board().map(x=>x.id)")
  ok('confirmed layout copy creates independent page')
  cmd('release');c.evaluate('cfg=fresh();store();draw()');wait(a,"cfg.page==='flight'");wait(c,"cfg.page==='flight'");ok('release returns local automatic control')
  a.evaluate("go('combat')");cmd('groups');wait(a,"cfg.page==='systems'")
  assert a.evaluate("JSON.parse(localStorage.getItem(storageKey)).page==='combat'")
  cmd('release');wait(a,"cfg.page==='combat'");ok('temporary group preserves manual selection')
  a.click('#auto');wait(a,"cfg.page==='flight'")
  for key in ['classic' ,'tactical','minimal','glass']:
   a.click('#settings');pick(a,'theme',key);a.click('#done')
   assert a.evaluate("cfg.theme")==key and c.evaluate("cfg.theme")=='classic';ok('theme '+key)
  a.reload();expect(a,'model','Asgard');assert a.evaluate('cfg.theme')=='glass';ok('reload retains profile')
  # Suppress the first stream's subsequent heartbeats without a close/error.
  t=a.context.new_page()
  t.add_init_script("""const Original=window.EventSource;window.links=[];
    window.EventSource=class extends Original{
      constructor(u){super(u);links.push(this);if(links.length===1){
        let first=true;this.addEventListener('message',e=>{if(!first)e.stopImmediatePropagation();first=false});
      }}
    }""")
  t.goto(origin);expect(t,'status','LIVE');expect(t,'status','OFFLINE')
  wait(t,"links.length===2&&data.state==='live'")
  t.evaluate("links[0].onerror();links[0].dispatchEvent(new Event('revoked'))")
  assert t.evaluate("links.length===2&&!$('app').hidden&&data.state==='live'&&links[1].readyState===1")
  t.close();ok('silent stream recovery and old stream isolation')
  # Real device browser + Kestrel. Drive the same webview messages as the PC
  # window using the test-only stdin bridge. No admin route on the network.
  def draft(state):
   for i in range(60):
    d=cmd('design:state')
    if d and d['action']==state:return d
    a.wait_for_timeout(80)
   raise AssertionError((state,d))
  a.click('#settings');a.check('#diagnostics');a.click('#done')
  wait(a,'rtt!==null');expect(a,'diag','Ping');ok('paired LAN round trip')
  a.click('#settings');a.uncheck('#diagnostics');a.check('#locked');a.click('#done')
  cmd('design:begin');draft('cancel');cmd('design:end');assert a.evaluate('preview===null');ok('locked device refuses designer')
  a.click('#settings');a.uncheck('#locked');a.click('#done')
  a.wait_for_function("!document.querySelector('#prefs').open && data.state==='live'");a.wait_for_timeout(250);a.locator('#stage .cell').first.wait_for()
  cell=a.locator('.cell').first.bounding_box()
  a.mouse.move(cell['x']+8,cell['y']+8);a.mouse.down();assert a.evaluate('drag!==null')
  a.mouse.move(2,2);a.mouse.up();assert a.evaluate('drag===null')
  ok('mouse released outside grid no longer blocks designer')
  original=a.evaluate('localStorage.getItem(storageKey)')
  cmd('design:begin');d=draft('preview')
  assert d['profile']['theme']=='glass' and a.locator('#remoteDraft').is_visible()
  assert c.evaluate('preview===null')
  assert c.evaluate("""async id=>(await fetch('/design',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({id,action:'cancel'})})).status""",d['id'])==403
  ok('only chosen paired browser joins PC designer')
  pc=client(1200,820)
  pc.evaluate("""() => {window.out=[];window.chrome=window.chrome||{};window.chrome.webview={postMessage:m=>out.push(m),addEventListener:(k,fn)=>window.dispatchHost=v=>fn({data:v})}}""")
  pc.set_content(Path('src/Displays/Panel.html').read_text())
  pc.evaluate("""profile=>{dispatchHost({kind:'waiting',value:'Telefon'});dispatchHost({kind:'designer',value:{profile,name:'Telefon',width:390,height:830}});dispatchHost({kind:'data',value:{state:'live',phase:'flight',model:'Asgard',speed:126}})}""",d['profile'])
  expect(pc,'deskInfo','Telefon')
  pc.click('#settings');pick(pc,'theme','tactical');pick(pc,'templateList','trend');pc.click('#useTemplate');pc.click('#done')
  def forward(kind):
   msg=pc.evaluate('out.at(-1)')
   assert msg['kind']==kind,msg
   cmd('design:'+kind+':'+json.dumps(msg['value'],separators=(',',':')))
  forward('save')
  wait(a,"cfg.theme==='tactical'&&document.querySelectorAll('.trend').length===4")
  assert a.evaluate('localStorage.getItem(storageKey)')==original and c.evaluate('cfg.theme')=='classic'
  ok('live preview updates device only and leaves saved profile intact')
  pc.click('#edit');pc.select_option('#size','1');pc.click('#edit');forward('save')
  wait(a,'board()[0].size===1');ok('PC tile resize appears on phone')
  pc.click('#settings');pick(pc,'pin0','speed');pick(pc,'visualMode','ship');pc.click('#done');forward('save')
  wait(a,"!$('bridge').hidden&&!$('shieldMap').hidden&&cfg.pins[0]==='speed'")
  assert c.evaluate("$('bridge').hidden") and a.evaluate('localStorage.getItem(storageKey)')==original
  ok('PC previews pinned field and ship on chosen paired device')
  pc.click('#settings');pick(pc,'visualMode','final');pc.click('#done');pc.click('#targetRate');forward('save')
  wait(a,"!$('finalMap').hidden&&cfg.target===3")
  ok('PC updates approach target live')
  for _ in range(40):
   if any(x and x.get('visual')=='final' and x['width']==390 for x in cmd('status')):break
   a.wait_for_timeout(120)
  else:raise AssertionError('missing final approach in manager')
  ok('manager sees the actual approach display')
  pc.click('#discardDraft');assert pc.evaluate("out.at(-1).kind==='exit'");cmd('design:end')
  wait(a,"preview===null&&cfg.theme==='glass'");assert a.evaluate('localStorage.getItem(storageKey)')==original
  assert a.evaluate("cfg.visual==='tiles'&&!cfg.pins.length&&cfg.target===2")
  ok('discard restores original profile')
  cmd('design:begin');draft('preview');a.click('#cancelDraft');draft('cancel');cmd('design:end')
  assert a.evaluate('localStorage.getItem(storageKey)')==original;ok('device can cancel')
  cmd('design:begin');draft('preview')
  pc.click('#applyDraft');forward('commit');draft('saved');cmd('design:end')
  wait(a,"cfg.theme==='tactical'&&preview===null");a.reload();wait(a,"cfg.theme==='tactical'&&board()[0].size===1&&data.state==='live'")
  ok('explicit PC commit acknowledged, persisted across reload')
  pc.close()
  saved=a.evaluate('localStorage.getItem(storageKey)')
  a.evaluate("window.writeProfile=Storage.prototype.setItem;Storage.prototype.setItem=()=>{throw new DOMException('Full','QuotaExceededError')};void 0")
  cmd('design:begin');d=draft('preview')
  cmd('design:commit:'+json.dumps({**d['profile'],'theme':'minimal'}));draft('cancel');cmd('design:end')
  wait(a,"preview===null&&cfg.theme==='tactical'")
  assert a.evaluate('localStorage.getItem(storageKey)')==saved
  a.evaluate("Storage.prototype.setItem=window.writeProfile;void 0")
  ok('failed device save restores original profile and sends no success')
  cmd('design:begin');d=draft('preview')
  cmd('design:save:'+json.dumps({**d['profile'],'theme':'minimal'}));wait(a,"cfg.theme==='minimal'")
  cmd('restart');wait(a,"preview===null&&cfg.theme==='tactical'");wait(a,"data.state==='live'")
  ok('lost connection discards uncommitted changes')
  a.evaluate("cfg=fresh();cfg.theme='glass';store();draw()")
  wait(c,"data.state==='live'")
  a.click('#auto');cmd('landing');wait(c,"cfg.page==='landing'");assert a.evaluate('cfg.page')=='flight';ok('independent auto mode')
  cmd('quantum');wait(c,"cfg.page==='quantum'");expect(c,'stage','00:02:17');ok('ETA')
  for phase in ['mining','salvage','combat','eva','flight']:
   cmd(phase);wait(c,"cfg.page==='"+phase+"'");ok(phase)
  c.click('#settings');pick(c,'scope','systems');c.click('#done');wait(c,"cfg.page==='systems'");ok('ship-specific override')
  cmd('other');expect(c,'model','Carrack');wait(c,"cfg.page==='flight'");ok('second ship')
  cmd('money');wait(a,'data.balance===87654321');assert c.evaluate('data.balance')==None;ok('balance isolated')
  cmd('pause');expect(c,'status','OFFLINE');assert c.evaluate('data.speed===undefined');ok('freshness timeout')
  cmd('landing');expect(c,'status','LIVE');ok('live again')
  cmd('restart');expect(c,'status','LIVE');wait(c,"cfg.page==='landing'");cmd('combat');wait(c,"cfg.page==='combat'");ok('automatic reconnection after host restart')
  previous=a.context.cookies()[0]['value']
  a.goto('about:blank');a.goto(cmd('qr'));a.click('#join');expect(a,'model','Asgard')
  assert a.context.cookies()[0]['value']!=previous and a.evaluate('data.balance')==None
  ok('repeat QR pairing replaces cookie without inheriting balance')
  cmd('revoke');a.locator('#lost').wait_for();cmd('landing');wait(c,"cfg.page==='landing'");ok('revoke one device while other still live')
  cmd('disable');c.locator('#paused').wait_for()
  traffic=[];c.on('request',lambda r:traffic.append(r.url))
  c.evaluate("window.dispatchEvent(new Event('online'))");c.wait_for_timeout(5300)
  assert not traffic,traffic
  ok('deliberate shutdown stops retries, status and ping')
  cmd('enable');c.click('#resumeDisplay');expect(c,'status','LIVE');ok('explicit resume retains pairing')
  assert not errors,errors
  b.close()
finally:
 if s.poll() is None:
  print('stop',file=s.stdin,flush=True)
  s.wait(timeout=10)
