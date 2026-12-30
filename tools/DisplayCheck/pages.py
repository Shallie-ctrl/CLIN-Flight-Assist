"""Exercise the Flight Deck navigation and its local catalogs with no game or network."""
from pathlib import Path
import os,sys
from playwright.sync_api import sync_playwright
def check(v,label):
    assert v,label
    print("PASS",label,flush=True)
files=Path(sys.argv[1])
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
    p=browser.new_page(viewport=dict(width=1024,height=600),has_touch=True)
    p.set_default_timeout(22000)
    js=p.evaluate
    err=[]; network=[]
    p.on('pageerror',lambda e:err.append(str(e)))
    p.on('request',lambda r:network.append(r.url) if r.url.startswith('http') else None)
    p.goto(next(files.glob('*-Flight-Deck.html')).resolve().as_uri())
    p.wait_for_function("$('fdKind').textContent==='3D'")
    def tab(k):
        p.tap('#fdNav'+k)
        if os.getenv('PREVIEW43'):p.screenshot(path=os.getenv('PREVIEW43')+k+'.png')
    def item():return p.inner_text("#fd43 .work")
    def pick():p.locator('#fd43 .results button').first.tap()
    check(js("library43.ships.length===254 && new Set(library43.ships.map(s=>s[3])).size===253 && library43.places.length===707 && library43.recipes.length===1721"),'local catalogue sizes')
    check(js("library43.lookup({model:'RSI_Hermes'})[0]==='Hermes' && !library43.lookup({model:'Asgard Other'})"),'identity and no partial match')
    check(js("async()=>{for(const r of library43.ships.filter(r=>library43.available(r[3])))if((await library43.load(r[3])).tri.length!==3*r[9])return false;return true}"),'all embedded demo meshes')
    check(js("$('fdNav').children.length===8 && $('fdNav').scrollWidth<=$('fdNav').clientWidth+1"),'8 navigation keys at 1024')
    tab('jobs');check('Versorgung' in item(),'tracked contract')
    p.fill('#fdTask','An Bord');p.tap('#fdTaskAdd');pick()
    check('✓' in p.inner_text('#fd43 .results'),'manual tasks')
    check(js("""()=>{frame({...data,mission:null,missions:false});return !$('fd43').innerText.includes('Versorgung') && $('fd43').innerText.includes('gesperrt')}"""),'immediate privacy reset')
    tab('map');p.tap('#fdSysNyx');p.fill('#fdPlace','Levski');pick()
    p.tap('#fdAnchor');p.fill('#fdPlace','Pyro Gateway');pick()
    check('Luftlinie ab Levski' in item() and 'km' in item(),'Nyx direct distance')
    p.tap('#fdMapPlus');p.tap('#fdSysPyro')
    check('Luftlinie' not in item(),'no distances across systems')
    tab('finder');p.fill('#fdFind','Hermes');p.tap('#fdOpenHit')
    p.wait_for_function("document.querySelector('.caption').textContent.includes('Dreiecke')")
    check('Hermes' in item(),'finder opens actual Hermes')
    old=js("$('fdGallery').toDataURL()")
    p.get_by_role('button',name='Seite',exact=True).tap()
    check(old!=js("$('fdGallery').toDataURL()"),'3D view change')
    if os.getenv('PREVIEW43'):p.screenshot(path=os.getenv('PREVIEW43')+'Hermes.png')
    tab('industry')
    p.fill('#fdRecipe','Omnisky III Cannon');pick();p.tap('#fdQtyPlus')
    check('0,72 SCU' in item() and '14 Stück' in item(),'material amount and separate units')
    p.fill('#fdVolume','45');p.fill('#fdCost','10');p.fill('#fdSale','14')
    check('180 aUEC' in item(),'manual profit')
    p.tap('#fa43mine');check('Bestätigen' in p.inner_text('#fa43mine') and js('deckReq===null'),'critical industrial action staged only')
    tab('planner');check('Entrophie' in item() and 'Stationen besetzt' in p.inner_text('#fd43'),'crew roles and tasks')
    p.select_option('#station1','Medic')
    check(js("$('station1').value==='Medic'&&data.crewLink.members[0].role==='Pilot'"),'station plan isolated from crew role')
    tab('camera');p.fill('#fdHullSearch','MOTH');pick()
    p.wait_for_function("document.querySelector('.caption').textContent.includes('Dreiecke')")
    check('MOTH' in item() and js("data.model==='Asgard'"),'gallery separate from live model')
    p.tap('#fdMyHull');check('Asgard' in item(),'return to pilot model')
    for w,h in [(1280,720),(920,526),(390,844),(320,568)]:
        p.set_viewport_size(dict(width=w,height=h));p.wait_for_timeout(340)
        check(js("""()=>{for(const k of ['map','finder','industry','camera','jobs','planner']){
          $('fdNav'+k).click(); const work=$('fd43').querySelector('.work');
          if(work.scrollWidth>work.clientWidth+1||$('fd43').scrollWidth>$('fd43').clientWidth+1||work.clientWidth<220)return false
        }return true}"""),'tools width '+str((w,h)))
    p.tap('#fdNavflightdeck')
    check(js("$('fd43').hidden && !$('fd42').querySelector('.fdBody').hidden"),'flight returns')
    check(not err and not network,'offline without JS errors '+str(err))
    browser.close()
