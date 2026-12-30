"""End-to-end resume and revocation tests with the actual Kestrel display host."""
import base64, io, json, os, subprocess, time
from pathlib import Path
from PIL import Image
from playwright.sync_api import sync_playwright
import zxingcpp

os.chdir(Path(__file__).resolve().parents[2])
host=subprocess.Popen(['dotnet','tests/bin/Release/net8.0/Rules.Tests.dll','--display-check'],
                      stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True)

def cmd(action):
    print(action,file=host.stdin,flush=True)
    reply=host.stdout.readline().strip()
    if action=='qr':
        return zxingcpp.read_barcode(Image.open(io.BytesIO(base64.b64decode(reply)))).text
    assert reply=='OK',reply

def passed(label):
    print('PASS',label,flush=True)

def cookie_days(page):
    return round((page.context.cookies()[0]['expires']-time.time())/86400)

def wait_cookie(page,days):
    for _ in range(60):
        if cookie_days(page)==days:return
        page.wait_for_timeout(100)
    raise AssertionError(cookie_days(page))

def wait(page,expression,timeout=10000):
    for _ in range(timeout//100):
        if page.evaluate(expression):return
        page.wait_for_timeout(100)
    raise AssertionError(expression)

def live(page):
    wait(page,"data.state==='live'",timeout=14000)

errors=[]
actions=[]
events=[]
try:
    origin=host.stdout.readline().strip()
    assert origin.startswith('https://127.0.0.1:')
    with sync_playwright() as pw:
        browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
        def new_page(width,height,state=None):
            # Disposable test certificate on loopback only.
            ctx=browser.new_context(ignore_https_errors=True,viewport=dict(width=width,height=height),
                                    is_mobile=True,has_touch=True,storage_state=state)
            page=ctx.new_page()
            page.set_default_timeout(10000)
            page.on('pageerror',lambda err:errors.append(str(err)))
            def sent(req):
                if req.url.endswith(('/pips','/deck')) and req.post_data:
                    if json.loads(req.post_data).get('Slot'):actions.append(req.url)
                if '/events?' in req.url:events.append(req.url)
            page.on('request',sent)
            return page

        def pair(width,height):
            page=new_page(width,height)
            page.goto(cmd('qr'))
            page.fill('#device','T80')
            page.click('#join')
            live(page)
            assert cookie_days(page)==180
            return page

        tab=pair(1180,800)
        phone=pair(390,830)
        old_cookie=tab.context.cookies()[0]['value']
        assert tab.context.request.post(origin+'/display-session',headers={'Origin':'https://example.invalid'}).status==403
        assert tab.context.request.post(origin+'/display-session',headers={'Origin':origin},data='bad').status==403
        passed('cross-origin and submitted settings rejected')
        cmd('memory:on')
        wait_cookie(tab,365)
        assert cookie_days(phone)==180
        cookie=tab.context.cookies()[0]
        assert cookie['secure'] and cookie['httpOnly'] and cookie['sameSite']=='Strict'
        assert cookie['value']==old_cookie and old_cookie not in tab.evaluate('JSON.stringify(localStorage)')
        passed('only trusted tablet renews with protected cookie')
        tab.evaluate("showPad(true)")
        wait(tab,"cfg.page==='pips'&&pipGame")
        state=tab.context.storage_state()
        tab.context.close()
        tab=new_page(800,1180,state)
        tab.goto(origin)
        live(tab)
        assert tab.evaluate("cfg.page==='pips'&&pipGame")
        passed('new browser session and rotated tablet restore Energy / Game without QR')
        tab.evaluate("deckAsk='test';deckState={Ticket:'expired'}")
        cmd('disable')
        phone.locator('#paused').wait_for()
        wait(tab,"data.state==='offline'&&!deckAsk&&!deckState.Ticket")
        cmd('enable')
        live(tab)
        assert tab.evaluate("cfg.page==='pips'&&pipGame")
        assert phone.is_visible('#paused')
        passed('trusted tablet rejoins after a LAN stop and standard phone stays paused')
        phone.context.close()
        tab.evaluate("go('crew')")
        cmd('gunner')
        wait(tab,"document.getElementById('model').textContent==='Du · Schütze'")
        cmd('memory:reboot')
        cmd('flight')
        wait(tab,"cfg.page==='crew'&&data.phase==='flight'&&data.state==='live'",timeout=14000)
        assert tab.context.cookies()[0]['value']==old_cookie
        passed('persisted pairing, crew page and fresh role after host recreation')
        cmd('memory:norestore')
        wait(tab,"document.getElementById('memoryInfo').textContent.includes('Start im Cockpit')")
        tab.reload()
        live(tab)
        assert tab.evaluate("cfg.page==='flight'&&!pipGame&&!cfg.auto")
        passed('view opt-out starts cockpit and retains manual mode')
        cmd('memory:manual')
        wait(tab,"document.getElementById('memoryInfo').textContent.includes('Manuell')")
        cmd('restart')
        tab.locator('#paused').wait_for()
        count=len(events)
        tab.evaluate("window.dispatchEvent(new Event('online'))")
        tab.wait_for_timeout(3000)
        assert len(events)==count
        tab.click('#resumeDisplay')
        live(tab)
        passed('manual reconnect stays paused until tapped')
        cmd('memory:off')
        wait_cookie(tab,180)
        cmd('memory:on')
        wait_cookie(tab,365)
        passed('return to standard cookie and trust again')
        cmd('revoke')
        tab.locator('#lost').wait_for()
        count=len(events)
        tab.evaluate("window.dispatchEvent(new Event('online'))")
        tab.wait_for_timeout(2600)
        assert len(events)==count
        assert tab.context.request.post(origin+'/display-session',headers={'Origin':origin}).status==403
        cmd('memory:reboot')
        tab.reload()
        tab.locator('#lost').wait_for()
        passed('revocation survives restart, no automatic re-pair')
        assert not actions,actions
        assert not errors,errors
        passed('no repeated input and no browser errors')
        browser.close()
finally:
    if host.poll() is None:
        print('stop',file=host.stdin,flush=True)
        host.wait(timeout=12)
