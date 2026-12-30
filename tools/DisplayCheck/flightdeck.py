"""Exercise the shipped dashboard locally. All data and changes stay in the demo."""
from pathlib import Path
import os,sys
from playwright.sync_api import sync_playwright
def check(value,why):
    assert value,why
    print('PASS',why,flush=True)
files=Path(sys.argv[1])
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
    page=browser.new_page(viewport=dict(width=1024,height=600),has_touch=True)
    page.set_default_timeout(20000)
    js=page.evaluate
    err=[]; network=[]
    page.on('pageerror',lambda e:err.append(str(e)))
    page.on('request',lambda r:network.append(r.url) if r.url.startswith('http') else None)
    page.goto(next(files.glob('*-Flight-Deck.html')).resolve().as_uri())
    page.wait_for_selector('#fd42')
    page.wait_for_function("document.getElementById('fdLive').textContent==='SIMULATION'")
    check(js("cfg.page==='flightdeck'&&!cfg.auto&&$('fd42').querySelectorAll('.fdSwitch').length===24"),'integrated instrument page')
    check(js("!deckAllowed()&&deckReq===null&&$('fdForce').textContent.endsWith('g')&&$('fdMaker').textContent==='Anvil Aerospace'"),'offline safety and g meter')
    check(js("new Set(['Asgard','Fortune','M80','Galaxy'].map(k=>hull42(k).style)).size===4"),'four different schematic classes')
    check(js("readObj42('v 0 0 0\\nv 1 0 0\\nv 1 0 1\\nf -1 -2 -3').panels.length===1"),'local negative OBJ indices')
    check(js("""()=>{try{readObj42('v 0 0 0\\nv 1 0 0\\nv 0 1 1\\nf 1 2 4');return false}catch{return true}}"""),'malformed model rejected')
    page.wait_for_function("$('fdKind').textContent==='3D'")
    check(js("library43.lookup(data)[0]==='Asgard'"),'actual matched hull')
    before=js("$('fdCraft').toDataURL()")
    page.tap('#fdButtoncube')
    page.wait_for_timeout(650)
    check(js("$('fdCraft').toDataURL()")!=before,'animated 3D projection')
    page.tap('#fdNorth')
    check(page.inner_text('#fdButtoncube')=='3D drehen','restore orientation')
    page.tap('#fdModel')
    page.set_input_files('#fdContent input',dict(name='Demo.obj',mimeType='text/plain',buffer=b'v -1 -1 0\nv 1 -1 0\nv 0 1 0\nv 0 0 2\nf 1 2 3\nf 1 3 4\nf 2 3 4\nf 1 2 4'))
    page.wait_for_function("$('fdKind').textContent==='OBJ'")
    check(not network,'local model no upload')
    page.tap('#fdButtongear')
    check(js("data.gear==='OUT'"),'simulated gear extension')
    page.tap('#fdButtongear')
    check(js("data.gear==='OUT'&&$('fdButtongear').textContent.includes('Bestätigen')"),'critical step not sent on first touch')
    page.wait_for_timeout(500);page.tap('#fdButtongear')
    check(js("data.gear==='IN'&&!deckReq"),'confirmed simulated gear')
    page.tap('#fdEvent');check('Fahrwerk' in page.inner_text('#fdContent'),'change log')
    page.tap('#fdClose')
    page.tap('#fdButtonpips');check(js("cfg.page==='pips'"),'energy navigation')
    for i,k in enumerate(['crew','medic','fleet']):
        page.evaluate("go('flightdeck')")
        page.tap('#fdNavplanner');page.tap('#fdNav'+k)
        check(js("cfg.page==='crew'&&!$('clBoard').hidden&&clMode==="+str(i)),'crew shortcuts '+k)
    js("go('flightdeck')")
    for w,h in [(1920,1080),(1280,720),(1024,600),(920,526),(844,390),(768,1024),(390,844),(320,568)]:
        page.set_viewport_size(dict(width=w,height=h))
        page.wait_for_timeout(320)
        check(js("""()=>{for(const t of ['classic','tactical','glass','minimal']){
         cfg.theme=t;theme();paint();
         const body=$('fd42').querySelector('.fdBody');
         if(body.scrollWidth>body.clientWidth+1||$('fd42').scrollWidth>$('fd42').clientWidth+1)return false;
         if(innerWidth>=920&&innerHeight>=520&&innerWidth>innerHeight*1.1&&body.scrollHeight>body.clientHeight+1)return false;
         if(Array.from($('fdSystems').children).some(b=>b.clientWidth<64||b.clientHeight<30||b.scrollWidth>b.clientWidth+1||b.scrollHeight>b.clientHeight+2))return false;
        }return true}"""),'four styles fit '+str((w,h)))
    check(js("""()=>{for(const n of [1,2,4,0]){
      frame({...data,faces:[87,81,44,21].slice(0,n)});
      if($('fd42').querySelectorAll('.fdOrbit b:not(:empty)').length!==n)return false;
    }return true}"""),'one two four unknown shields')
    check(js("""()=>{frame({...data,safeAvailable:false,limitAvailable:false,transform:'↓'});return $('fdButtonsafe').disabled&&$('fdButtonlimit').disabled&&$('fdButtontransform').disabled}"""),'unavailable IFCS and transit controls')
    check(js("""()=>{frame({...data,model:'Galaxy',location:null,crime:null,balance:null,shield:86});return $('fdKind').textContent==='Schema'&&$('fdWhere').textContent==='—'&&!$('fdLaw').textContent.includes('0')&&!$('fdMoney').textContent.includes('812')}"""),'model and privacy reset')
    check(js("""()=>{frame({...data,shield:60});return $('fdLatest').textContent.includes('60 %')}"""),'shield loss alert')
    check(js("""()=>{frame({state:'offline'},false);return $('fdSpeed').textContent==='—'&&$('fdFront').textContent===''&&$('fdButtonready').disabled&&$('fdButtonpower').disabled&&$('fdWhere').textContent==='—'&&$('fdLatest').textContent==='Warte auf Flugdaten'}"""),'stale flight data cleared')
    check(not err and not network,'no browser errors or external requests '+str(err))
    browser.close()
