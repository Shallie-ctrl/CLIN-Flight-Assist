"""Offline demo of the real power panel. No keyboard events or network needed."""
from pathlib import Path
from playwright.sync_api import sync_playwright
import os,sys
def ok(msg):print("PASS",msg,flush=True)
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
    p=browser.new_page(viewport=dict(width=1180,height=740),has_touch=True)
    p.set_default_timeout(12000)
    bad=[]
    p.on('pageerror',lambda e:bad.append(str(e)))
    p.on('request',lambda r:bad.append(r.url) if r.url.startswith('http') else None)
    p.goto(next(Path(sys.argv[1]).glob('*-Energie.html')).resolve().as_uri())
    q=lambda selector:p.locator('#energy45 '+selector)
    tap=lambda id:q('#'+id).tap()
    assert q('article').count()==8 and q('#free').inner_text()=='2'
    assert 'F5' not in p.inner_text('#energy45') and p.locator('#planPips').count()==0
    tap('plus0');tap('plus2')
    assert q('#free').inner_text()=='0' and q('.plus:enabled').count()==0
    tap('powerUndo');tap('powerUndo');assert q('#free').inner_text()=='2'
    ok('eight systems, budget limit, simulation undo, no tablet shortcut labels')
    tap('custom');tap('cb0');tap('save')
    assert q('article').count()==7 and '4 Pips' in q('#meta').inner_text() and q('#free').inner_text()=='2'
    tap('custom');tap('cb0');tap('cb8');tap('cb9');tap('save')
    assert q('article').count()==10
    ok('hidden allocation remains in total')
    for w,h in [(1475,915),(1180,740),(1024,600),(960,510),(800,450),(768,1024),(390,844),(320,568)]:
        p.set_viewport_size(dict(width=w,height=h))
        for mode in ['rows','cols']:
            tap(mode)
            assert q('main').evaluate('(m)=>m.scrollHeight<=m.clientHeight+1&&m.scrollWidth<=m.clientWidth+1'),(w,h,mode)
            assert q('article').evaluate_all('(a)=>a.every(e=>e.scrollWidth<=e.clientWidth+1&&e.scrollHeight<=e.clientHeight+1)'),(w,h,mode)
        ok('two layouts '+str(w))
    p.set_viewport_size(dict(width=1024,height=600))
    tap('back');p.tap('#fdButtonpips');assert q('article').count()==10
    p.keyboard.press('Escape');p.tap('#fdButtonscan')
    assert p.is_disabled('[data-choice="scan+"]')
    p.tap('[data-choice="scanMode+"]')
    p.tap('[data-choice="scan+"]')
    p.tap('[data-choice="flightMode+"]')
    assert p.is_disabled('[data-choice="scan+"]')
    p.tap('#fdClose');p.tap('#fdButtonpips')
    ok('one tap return and independent scanner controls')
    assert not bad,bad
    browser.close()
