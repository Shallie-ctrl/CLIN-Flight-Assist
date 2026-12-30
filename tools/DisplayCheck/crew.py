"""Own crew status across display sizes, missing telemetry and overriding visual modes."""
from pathlib import Path
import os
from playwright.sync_api import sync_playwright
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
    page=browser.new_page(viewport=dict(width=1180,height=800),has_touch=True)
    errors=[]
    page.on('pageerror',lambda error: errors.append(str(error)))
    page.goto((Path(__file__).resolve().parents[2]/'src/Displays/Panel.html').as_uri())
    page.evaluate("testPhase='crew';simulation();go('crew')")
    for mode in ('ship','final','tiles','smart'):
        page.evaluate("mode=>{cfg.visual=mode;draw();paint()}",mode)
        assert page.is_visible('#crewInfo') and page.is_visible('#stage')
        assert page.inner_text('#crewPulse')=='78' and page.inner_text('#crewTemp')=='36,8'
        assert 'Party' in page.inner_text('#crewInfo')
        print('PASS crew own vitals in mode',mode,flush=True)
    for width,height in [(1180,800),(1024,600),(800,1180),(390,844),(320,620),(844,390)]:
        page.set_viewport_size(dict(width=width,height=height))
        page.wait_for_timeout(220)
        assert page.evaluate("['app','crewInfo','stage'].every(id=>$(id).scrollWidth<=$(id).clientWidth+1)")
        assert page.locator('#stage .cell').count()>=5
        assert page.evaluate("rows.find(r=>r.id==='health').num.textContent==='99'")
        print('PASS crew visible at',width,height,flush=True)
    assert page.evaluate("""() => {
        frame({state:'live',phase:'crew',warnings:[]});
        return $('crewWait').textContent.includes('keine Vitalwerte')&&$('crewPulse').textContent==='—'&&$('crewTemp').textContent==='—';
    }""")
    print('PASS clear absent telemetry')
    assert page.evaluate("""() => {
        frame({state:'offline'},false);go('crew');
        return $('crewWait').textContent.includes('Live-Telemetrie')&&$("sleep").hidden;
    }""")
    print('PASS offline guidance')
    page.evaluate("go('flight')")
    assert not page.is_visible('#crewInfo') and not errors,errors
    print('PASS exit crew without browser errors')
    browser.close()
