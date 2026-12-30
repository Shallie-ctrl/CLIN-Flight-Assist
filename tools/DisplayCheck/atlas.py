"""Offline cross-check for the complete plan set and routing, including narrow phones."""
import os,sys,json
from pathlib import Path
from playwright.sync_api import sync_playwright
demos=Path(sys.argv[1])
atlas=json.loads((Path(__file__).resolve().parents[2]/'src/CrewLink/Atlas44.json').read_text())
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv('CLIN_TEST_CHROMIUM'))
    p=browser.new_page(viewport=dict(width=1024,height=600),has_touch=True)
    p.set_default_timeout(30000)
    bad=[]
    p.on('pageerror',lambda e:bad.append(str(e)))
    p.on('request',lambda r:bad.append(r.url) if r.url.startswith('http') else None)
    p.goto(next(demos.glob('*Ship-Commander.html')).resolve().as_uri())
    p.wait_for_selector('#sc44')
    js=p.evaluate
    assert js("data.model==='Galaxy' && $('scShip').value==='rsi_galaxy' && data.crewLink.plan.orders.length===3")
    result=js("""atlas=>{
     let decks=0,points=0,links=0,routed=0,layouts=0;
     for(const a of atlas){
      const g=scGraph(a);
      if(g.N!==a.w*a.h||a.grid.length!==a.decks.length)throw Error(a.id);
      for(const [a0,b,k] of a.links){
       if(!g.floor[a0]||!g.floor[b]||g.deck(a0)===g.deck(b))throw Error(a.id+' jump '+k);
       links++
      }
      for(const [label,u,type] of a.points){
       if(!(label&&u>=0&&u<g.floor.length&&(g.floor[u]||type==='pin')))throw Error(a.id+' '+label);
       points++
      }
      let count=0;
      for(let d=0;d<a.grid.length;d++){
       const start=g.floor.indexOf(1,d*g.N);
       if(start<0||g.deck(start)!==d)throw Error(a.id+' empty');
       decks++
      }
      const places=a.points.filter(x=>x[2]!=='pin');
      for(const [label,u] of places.slice(1,7)){
       const v=places[0][1],r=g.route(v,u);
       if(!r)continue;
       if(r.trail[0]!==v||r.trail.at(-1)!==u)throw Error('endpoint');
       if(v!==u&&g.route(v,u,[u]))throw Error('fire');
       for(let i=1;i<r.trail.length;i++){
        const s=r.trail[i-1],t=r.trail[i],p=g.xy(s),q=g.xy(t);
        if(!g.floor[t]||!(g.deck(s)===g.deck(t)&&Math.abs(p[0]-q[0])+Math.abs(p[1]-q[1])===1||a.links.some(([x,y])=>x===s&&y===t||x===t&&y===s)))throw Error('invalid step')
       }
       count++
      }
      if(count)layouts++;routed+=count
     }
     return {ships:atlas.length,decks,points,links,routed,layouts}
    }""",atlas)
    print("PASS atlas",result,flush=True)
    assert [result[k] for k in ['ships','decks','points','links']]==[88,190,3878,513]
    js("""()=>{for(const option of $('scShip').options){
        $('scShip').value=option.value;$('scShip').dispatchEvent(new Event('change'));
        if(!$('scDecks').childElementCount||!$('scPlaces').childElementCount)throw Error('empty list '+option.value);
        for(let i=0;i<$('scDecks').childElementCount;i++)$('scDecks').children[i].click()
    }}""")
    print("PASS select every ship and deck",flush=True)
    p.select_option('#scShip','rsi_galaxy')
    p.tap('#scStart');p.fill('#scSearch','Hangar');p.locator('#scPlaces button').first.tap()
    assert 'Aufzug' in p.inner_text('#scSteps')
    p.tap('#scDim');p.tap('#scPlus');p.tap('#scRotate')
    p.tap('#scFit')
    for w,h in [(1280,800),(1024,600),(844,390),(390,844),(320,568)]:
        p.set_viewport_size(dict(width=w,height=h));p.wait_for_timeout(225)
        js("""()=>{for(const tab of $('scTabs').children){
          tab.click();let rect=$('scMap').getBoundingClientRect();
          if(rect.width<180||rect.height<80||$('sc44').scrollWidth>$('sc44').clientWidth+1||$('scBottom').getBoundingClientRect().bottom>innerHeight+1)throw Error('clipped '+tab.textContent+' '+rect.width+' '+rect.height)
        }}""")
        print('PASS no page overflow',w,h,flush=True)
    p.set_viewport_size(dict(width=1024,height=600))
    p.tap('#scTabs button:nth-child(2)');p.select_option('#scPerson','4');p.select_option('#scRole','Medic');p.fill('#scJob','Verletzten abholen')
    p.tap('#scAssign');p.tap('#scYes')
    p.wait_for_function("data.crewLink.plan.orders.length===4")
    print('PASS local interactive crew exercise',flush=True)
    assert not bad,bad
    browser.close()
