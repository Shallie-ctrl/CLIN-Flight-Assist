"""Integration with the paired HTTPS stream, room logic, real UI and synthetic telemetry."""
import os,subprocess,base64,io,json,zxingcpp
from pathlib import Path
from playwright.sync_api import sync_playwright
from PIL import Image
os.chdir(Path(__file__).resolve().parents[2])
s=subprocess.Popen(['dotnet','tests/bin/Release/net8.0/Rules.Tests.dll','--display-check'],stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True)
errors=[]
def until(page,condition):
    for i in range(120):
        if page.evaluate(condition):return
        page.wait_for_timeout(100)
    raise AssertionError((condition,page.evaluate("[$('scFlash').textContent,$('scState').textContent]"),errors))
def cmd(v):
    print(v,file=s.stdin,flush=True)
    got=s.stdout.readline().strip()
    if v=='qr':return zxingcpp.read_barcode(Image.open(io.BytesIO(base64.b64decode(got)))).text
    assert got=='OK',got
def ok(v):print('PASS',v,flush=True)
try:
    url=s.stdout.readline().strip();assert url.startswith('https://127.0.0.1:')
    with sync_playwright() as pw:
        browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
        def connect(name):
            page=browser.new_page(viewport=dict(width=1024,height=600),has_touch=True,ignore_https_errors=True)
            page.on('pageerror',lambda e: errors.append(str(e)))
            page.set_default_timeout(16000)
            page.goto(cmd('qr'));page.fill('#device',name);page.click('#join')
            until(page,"data.state==='live'")
            return page
        p=connect('Captain');peer=connect('Observer')
        tap=p.tap;js=p.evaluate;wait=lambda q:until(p,q)
        cmd('plan:enable')
        wait("data.commandEnabled===true")
        until(peer,"data.crewLink?.plan&&!data.commandEnabled")
        js("go('flightdeck')")
        tap('#fdNavplanner');tap('#fdCommander');wait("$('sc44').open")
        assert p.locator('#scShip option').count()==88
        ok('planner entry and all 88 hulls')
        def change(selector,condition):
            tap(selector);tap('#scYes');wait(condition)
        p.select_option('#scShip','rsi_galaxy')
        change('#scShare',"data.crewLink.plan.ship==='rsi_galaxy'")
        until(peer,"data.crewLink.plan.ship==='rsi_galaxy'")
        assert peer.evaluate("""async()=>{const p=data.crewLink.plan;return (await fetch('/commander',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({session:p.session,revision:p.revision,ship:p.ship,op:'combat'})})).status}""")==403
        ok('share and deny changes from read-only paired device')
        tap('#scStart');p.fill('#scSearch','Hangar');p.locator('#scPlaces button').first.tap()
        wait("$('scSteps').textContent.includes('Aufzug')")
        tap('#scToTeam');p.select_option('#scRole','Engineer');p.fill('#scJob','Leitung prüfen')
        change('#scAssign',"data.crewLink.plan.orders.length===1")
        until(peer,"data.crewLink.plan.orders[0]?.job==='Leitung prüfen'")
        tap('#scMy button:nth-of-type(2)');wait("data.crewLink.plan.orders[0].status==='Besetzt'")
        ok('Galaxy route with lift, assignment, acknowledgement and peer update')
        tap('#scTabs button:nth-child(4)');p.select_option('#scMod','Raffinerie')
        change('#scPin',"data.crewLink.plan.module==='Raffinerie'")
        change('#scProfiles .sc-wrap:nth-of-type(2) button:first-child',"data.crewLink.plan.profiles.length===1")
        change('#scProfiles .sc-wrap:nth-of-type(2) button:nth-child(2)',"data.crewLink.plan.mode==='combat'")
        ok('module and combat profile')
        tap('#scTabs button:nth-child(3)')
        change('#scMarkButtons button:nth-child(2)',"data.crewLink.plan.marks.length===1")
        wait("$('scSteps').textContent.includes('Kein bestätigter')")
        change('#scClear',"data.crewLink.plan.marks.length===0")
        change('#scEvac',"data.crewLink.plan.mode==='evac'")
        until(peer,"data.crewLink.plan.mode==='evac'")
        ok('fire blocks target, clear, evacuation to observer')
        cmd('plan:disable');wait("!data.commandEnabled&&$('scCaptain').hidden")
        cmd('plan:off');wait("!data.crewLink")
        assert js("!$('scMembers').textContent&&!$('scOrders').offsetWidth&&!$('scMarks').textContent.includes('Captain')")
        ok('revocation and disconnect')
        tap('#scAuto');tap('#scClose');cmd('other');wait("$('sc44').open")
        assert js("$('scShip').value==='carrack'")
        tap('#scClose');p.wait_for_timeout(700);assert not js("$('sc44').open")
        ok('automatic open once and respect manual close')
        assert not errors,errors
        browser.close()
finally:
    print('stop',file=s.stdin,flush=True);s.wait(timeout=10)
