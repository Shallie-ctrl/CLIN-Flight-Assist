from pathlib import Path
import os,sys,json
from playwright.sync_api import sync_playwright
version=json.loads(Path('version.json').read_text())['version']
demo=Path(sys.argv[1])/f'FlightAssist-{version}-Crew-Link.html'
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
    p=browser.new_page(viewport=dict(width=1024,height=600),has_touch=True)
    errors=[]
    p.on('pageerror',lambda e: errors.append(str(e)))
    p.on('request',lambda r: errors.append(r.url) if not r.url.startswith(('file:','data:')) else None)
    p.goto(demo.resolve().as_uri())
    p.wait_for_timeout(410)
    assert p.locator('#clBoard').is_visible(),errors
    if len(sys.argv)>2:p.screenshot(path=sys.argv[2])
    for w,h in [(1024,600),(1180,800),(800,1180),(390,844),(320,620),(844,390)]:
        p.set_viewport_size(dict(width=w,height=h));p.wait_for_timeout(180)
        for i,k in enumerate(('SOS','Druck','Asgard','Startfreigabe','Vital')):
            p.locator('#crewNav button').nth(i).click(timeout=3000)
            if i==4:
                assert p.is_visible('#crewInfo') and p.is_visible('#stage')
            else:
                assert k in p.inner_text('#clBoard') and not p.is_visible('#stage')
                assert p.evaluate("['app','clCards','clBoard'].every(id=>$(id).scrollWidth<=$(id).clientWidth+1)"),(w,h,i)
            print('PASS crew link',w,h,i)
    p.locator('#crewNav button').nth(0).click()
    assert p.evaluate("""()=>{frame({state:'offline'},false);return $('clBoard').hidden&&!$('clCards').innerText.includes('Piepey')&&$('stage').clientWidth>0}""")
    print('PASS no participants after withdrawal')
    assert not errors,errors
    print('PASS no external requests or script errors')
    browser.close()
