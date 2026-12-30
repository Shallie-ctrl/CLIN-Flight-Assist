"""Loopback HTTPS fixture. Native output is replaced with an in-memory recorder."""
import base64, io, json, os, subprocess
from pathlib import Path
from PIL import Image
import zxingcpp
from playwright.sync_api import sync_playwright
os.chdir(Path(__file__).resolve().parents[2])
proc=subprocess.Popen(['dotnet','tests/bin/Release/net8.0/Rules.Tests.dll','--display-check'],
                      stdin=subprocess.PIPE,stdout=subprocess.PIPE,text=True)
def cmd(line):
    print(line,file=proc.stdin,flush=True)
    data=proc.stdout.readline().strip()
    if line=='qr':
        return zxingcpp.read_barcode(Image.open(io.BytesIO(base64.b64decode(data)))).text
    if line=='pip:history':return json.loads(data)
    assert data=='OK',data
def wait(p,js):
    for i in range(100):
        if p.evaluate(js):return
        p.wait_for_timeout(65)
    raise AssertionError((js,p.evaluate("[$('pipHint').textContent,pipGame,data.state,pipState]")))
def ok(x):print("PASS",x,flush=True)
try:
    host=proc.stdout.readline().strip()
    assert host.startswith('https://127.0.0.1:')
    with sync_playwright() as pw:
        browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
        errors=[]
        def tablet(width,height):
            p=browser.new_page(viewport=dict(width=width,height=height),ignore_https_errors=True,has_touch=True)
            p.set_default_timeout(6500)
            p.on('pageerror',lambda e: errors.append(str(e)))
            p.goto(cmd('qr'));p.tap('#join')
            wait(p,"data.state==='live'")
            return p
        a=tablet(1024,768); b=tablet(375,667)
        a.evaluate("go('deck')");a.tap('#deckPips')
        b.evaluate("go('pips')")
        for p in (a,b):
            wait(p,"$('pipHint').textContent.includes('Am PC')")
            assert p.locator('#energy45 .adjust:enabled').count()==0
        ok('two paired browsers start without game permission')
        def readings(p, values):
            wait(p,"JSON.stringify(pipMeters.map(m=>m.meter.firstChild.textContent.trim()))==="+json.dumps(json.dumps(values,ensure_ascii=False,separators=(',',':'))))
        cmd('meter')
        for p in (a,b):
            readings(p,['2','8','3'])
            assert p.locator('#energy45 .adjust:enabled').count()==0
        ok('MFD reads with writes disabled on both devices')
        cmd('change')
        readings(a,['1','8','4'])
        ok('external change without taps')
        cmd('blocked')
        readings(a,['1','8','—'])
        ok('individual ambiguous reading clears')
        cmd('missing')
        readings(a,['—','—','—'])
        assert not cmd('pip:history')
        ok('loss does not cause keystrokes or keep stale numbers')
        cmd('meter')
        cmd('pip:allow')
        wait(a,"pipButtons.every(b=>!b.disabled)")
        assert b.locator('#energy45 .adjust:enabled').count()==0
        assert not cmd('pip:history')
        ok('device-specific permission without output on page load')
        expected=[]
        for key,code in [('weapons','F5'),('shields','F7'),('engines','F6')]:
            for sign in ['+','-']:
                target='[data-pip="'+key+sign+'"]'
                a.locator(target).evaluate('b=>b.click()')
                assert cmd('pip:history')==expected
                a.tap(target)
                wait(a,'!pipBusy && pipState?.Sent===true')
                expected.append(('Alt links + ' if sign=='-' else '')+code)
                assert cmd('pip:history')==expected
                a.wait_for_timeout(175)
                readings(a,['2','8','3'])
                ok('manual '+key+sign)
        a.wait_for_timeout(1000)
        assert cmd('pip:history')==expected
        ok('idle does not repeat')
        assert not a.locator('#energy45').inner_text().count('F5')
        a.tap('#energy45 #custom');a.tap('#energy45 #cb0');a.tap('#energy45 #cb8');a.tap('#energy45 #mark')
        a.fill('#energy45 #capacity','28')
        a.fill('#energy45 [data-val="1"]','7')
        a.tap('#energy45 #save')
        assert a.inner_text('#energy45 #free')=='21'
        assert a.locator('#energy45 [data-pip="weapons+"]').count()==0
        assert a.locator('#energy45 [data-pip="mining+"]').is_disabled()
        assert '8' in a.inner_text('#energy45 article:first-child .reading')
        a.tap('#energy45 #rows')
        cmd('other');wait(a,"data.model==='Carrack'&&pipMeters.length===3")
        cmd('meter');wait(a,"data.model==='Asgard'&&pipMeters.length===2")
        assert a.inner_text('#energy45 #free')=='21'
        assert a.locator('#energy45 #meters.rows').count()==1
        a.tap('#energy45 #custom');a.tap('#energy45 #defaults');a.tap('#energy45 #mark');a.tap('#energy45 #save')
        a.tap('#energy45 #cols')
        wait(a,"pipButtons.length===6")
        assert cmd('pip:history')==expected
        ok('per-ship choices, independent local targets, SDK and pad isolation')
        a.tap('#energy45 #custom');a.tap('#energy45 #classic')
        a.locator('.switches').first.locator('button').nth(1).tap()
        assert a.locator('.switches').first.locator('.lit').count()==1
        assert cmd('pip:history')==expected
        ok('local plan remains independent')
        a.tap('#gamePips')
        wait(a,"pipButtons.every(b=>!b.disabled)")
        for w,h in [(1180,800),(844,390),(390,844),(320,568)]:
            a.set_viewport_size(dict(width=w,height=h))
            a.wait_for_timeout(175)
            assert a.evaluate("""pipButtons.every(b=>b.clientWidth>=44&&b.clientHeight>=40&&
                b.scrollHeight<=b.clientHeight+1&&b.scrollWidth<=b.clientWidth+1)&&
                $('energy45').shadowRoot.querySelector('main').scrollHeight<=$('energy45').clientHeight+1"""),(w,h)
            ok('tap geometry '+str(w))
        cmd('pip:off')
        wait(a,"pipButtons.every(b=>b.disabled)")
        assert cmd('pip:history')==expected
        ok('revoked rights take effect on connected device')
        cmd('pip:allow')
        wait(a,"pipButtons.every(b=>!b.disabled)")
        readings(a,['2','8','3'])
        cmd('pause')
        readings(a,['—','—','—'])
        wait(a,"data.state!=='live' && pipButtons.every(b=>b.disabled)")
        assert cmd('pip:history')==expected
        ok('disconnected controls disabled')
        assert not errors,errors
        browser.close()
finally:
    print('stop',file=proc.stdin,flush=True);proc.wait(timeout=12)
