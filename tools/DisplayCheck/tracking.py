"""Offline WebView protocol tests. The browser supplies real video frames via a synthetic window track."""
import os,json,subprocess
from pathlib import Path
from playwright.sync_api import sync_playwright

html=(Path(__file__).resolve().parents[2]/"src/Displays/Tracker.html").read_text()
origin="https://hangar.flight-assist.invalid/index.html"
def check(ok,what):
    assert ok,what
    print("PASS",what,flush=True)

with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv("CLIN_TEST_CHROMIUM") or None)
    p=browser.new_page(viewport={"width":1040,"height":780})
    errors=[];blocked=[]
    p.on("pageerror",lambda e: errors.append(str(e)))
    def resource(route):
        if route.request.url==origin:
            route.fulfill(status=200,content_type='text/html; charset=utf-8',body=html)
        else:
            blocked.append(route.request.url);route.abort()
    p.route("**/*",resource)
    p.add_init_script("""(()=>{
     window.sent=[];window.chrome=window.chrome||{};window.chrome.webview={postMessage:s=>sent.push(s)};
     window.display='window';window.subject='SMALL HANGAR';window.both=false;window.shift=0;
     const sample=window.sample=document.createElement('canvas');sample.width=960;sample.height=540;
     const ctx=sample.getContext('2d');let idx=0;
     window.render=()=>{
      ctx.fillStyle='#061426';ctx.fillRect(0,0,960,540);
      ctx.fillStyle='#43ffca';ctx.font='bold 18px Arial, sans-serif';ctx.textAlign='center';
      ctx.fillText(subject,336+shift,180);ctx.fillText('SPEED 34',810,445);
      if(both)ctx.fillText('SMALL HANGAR',700,260);
      ctx.fillRect(idx++%960,0,1,1);
     };
     window.beginDraw=()=>{clearInterval(window.loop);window.loop=setInterval(render,30)};
     Object.defineProperty(navigator,'mediaDevices',{value:{getDisplayMedia:async options=>{
      if(display==='refuse')throw new Error('Cancel');
      window.options=options;beginDraw();
      const stream=sample.captureStream(20);const track=window.sourceTrack=stream.getVideoTracks()[0];
      track.getSettings=()=>({displaySurface:display});
      if(display==='delay')await new Promise(r=>window.resolve=r);
      return stream;
     }}});
    })()""")
    p.goto(origin)
    p.set_default_timeout(4500)
    js=p.evaluate
    def until(expr):
        for i in range(90):
            if js(expr):return
            p.wait_for_timeout(50)
        raise AssertionError((expr,errors,js("[mode,el('notice').textContent,tracker.state,sent.slice(-2)]")))
    p.on("console",lambda m:print(m.text[:160],flush=True))
    check(js("host && !el('share').disabled && el('stop').disabled && !sent.length"),"explicit start only")
    p.click('#overlay')
    check(js("mode==='overlay' && sent.length===1 && sent[0]==='overlay-test' && !stream"),"separate local overlay request without capture")
    p.click('#stop')
    check(js("sent.at(-1)==='overlay-stop' && !mode"),"overlay cancellation")
    js("sent=[]")
    p.click('#demo')
    until("tracker.lock")
    check(js("el('lock').innerText==='Verfolgt' && !sent.length"),"moving test label never becomes a live fix")
    p.click('#stop')
    check(js("!tracker.lock && !sent.length && !timer"),"test shutdown")
    for surface in ('monitor','browser','unknown','refuse'):
        js("v=>window.display=v",surface)
        p.click('#share')
        until("!mode")
        check(js("!sent.length && window.sourceTrack?.readyState==='ended'"),"reject "+surface)
    js("display='delay'")
    p.click('#share');until("typeof window.resolve==='function'")
    p.click('#stop');js("resolve()");until("sourceTrack.readyState==='ended'")
    check(js("!sent.length"),"cancel before selection returns")
    js("display='window'")
    p.click('#share')
    # Inspect the lock that satisfied the wait. Under CPU load a later
    # watchdog notification can already have replaced the last message.
    until("!!(window.firstLock=sent.find(p=>p.kind==='lock'))")
    check(js("!options.audio && options.monitorTypeSurfaces==='exclude' && options.video.displaySurface==='window'"),"window picker preferences")
    check(js("sent[0].kind==='start' && sent[1].kind==='search' && sent[2].kind==='search'"),"three new frames before lock")
    check(js("sent.every(m=>Object.keys(m).sort().join(',')===(m.kind==='lock'?'aspect,box,kind,seq,utc,x,y':'aspect,kind,seq,utc,x,y'))"),"no pixels or source identity in messages")
    check(js("Math.abs(firstLock.x-.35)<.005 && Math.abs(firstLock.y-.358)<.01"),"image coordinates")
    check(js("el('overlay').disabled && firstLock.box.length===4 && firstLock.box[0]<firstLock.y && firstLock.box[3]>=.5"),"live overlay label bounds and match")
    print("Live reader",js("reader?'VideoFrame':'paint'"))
    js("both=true")
    until("el('lock').innerText==='Mehrdeutig'")
    check(js("sent.at(-1).kind==='search' && sent.at(-1).x===null"),"ambiguous targets hide corridor")
    js("both=false;subject='LANDING GEAR'")
    p.wait_for_timeout(650)
    check(js("!tracker.lock && sent.at(-1).kind==='search'"),"other HUD text rejected")
    js("subject='MEDIUM HANGAR';shift=270")
    until("sent.at(-1).kind==='lock' && sent.at(-1).x>.6")
    check(js("tracker.lock"),"reacquisition after loss")
    js("el('offset').value=0;el('offset').oninput()")
    until("sent.at(-1).kind==='lock' && sent.at(-1).y<.33")
    check(js("Math.abs(sent.at(-1).y-.32)<.01"),"anchor recalibration")
    js("clearInterval(loop)")
    until("el('lock').innerText==='Bild fehlt'")
    check(js("sent.at(-1).kind==='search' && !tracker.lock"),"watchdog with stalled producer")
    js("beginDraw()")
    until("tracker.lock")
    js("sourceTrack.dispatchEvent(new Event('ended'))")
    check(js("mode==='' && sent.at(-1).kind==='stop' && sourceTrack.readyState==='ended'"),"external termination")
    # Pipe the browser messages to the production .NET projection and approach logic.
    dll=Path(__file__).resolve().parents[2]/'tests/bin/Release/net8.0/Rules.Tests.dll'
    samples=js("sent")
    response=subprocess.run(["dotnet",str(dll),"--tracking-check"],
        input="".join(json.dumps(m)+"\n" for m in samples),capture_output=True,check=True,text=True)
    views=[json.loads(line) for line in response.stdout.splitlines()]
    check(len(samples)==len(views) and views[0] is None and views[-1] is None,".NET approach lifecycle")
    check(all((view is not None and view["Yaw"] is not None)==(m["kind"]=="lock")
        for view,m in zip(views,samples)),"browser to .NET loss and reacquisition")
    check(any(v and v['Yaw'] and v['Yaw']<0 for v in views) and any(v and v['Yaw'] and v['Yaw']>0 for v in views)
        and all(not v or v['Meters'] is None for v in views),"opposite bearings without artificial range")
    js("window.MediaStreamTrackProcessor=undefined;shift=0;subject='LARGE HANGAR';sent=[]")
    p.click('#share');until("tracker.lock")
    check(js("!reader && sent.at(-1).kind==='lock'"),"video element fallback")
    js("display='monitor'")
    until("!mode")
    check(js("!stream&&sourceTrack.readyState==='ended'"),"stop if source type changes")
    js("display='window'")
    p.click('#share');until("tracker.lock")
    p.click('#stop')
    check(js("!mode&&!stream&&sourceTrack.readyState==='ended'&&!video.srcObject&&sent.at(-1).kind==='stop'"),"stop and release")
    check(js("sent.every((m,i)=>i===0||m.seq>sent[i-1].seq)"),"ordered messages")
    check(js("""()=>{
      const t=new MarkerTracker(),hit={x:.2,y:.4,w:.1,h:.02,match:.91};
      t.feed(0,[hit]);t.feed(0,[hit]);t.feed(0,[hit]);
      if(t.lock||t.count!==1)return false;
      t.feed(.1,[hit]);if(!t.feed(.2,[hit]))return false;
      if(t.feed(.3,[{...hit,x:.8}]))return false;
      return !t.feed(.2,[hit])&&!t.lock&&!t.feed(12,[hit])&&!t.lock;
    }"""),"duplicate time, jump, reverse and seek")
    check(js("""()=>{
      let good=true;
      for(const [w,h] of [[640,360],[960,540],[1280,720],[1600,900],[1600,670]]){
       screen(w,h);
       for(const text of ['SMALL HANGAR','LARGE HANGAR','MEDIUM HANGAR']){
        ctx.fillStyle='black';ctx.fillRect(0,0,w,h);ctx.fillStyle='#62ffd1';
        ctx.font='bold '+Math.round(w*.016)+'px Arial, sans-serif';ctx.textAlign='center';
        ctx.fillText(text,w/2,h/2);
        let hit=candidates(ctx.getImageData(0,0,w,h))[0];
        if(!(hit?.match>=.52&&Math.abs(hit.x-.5)<.004)){console.log(text,w,hit?.match);good=false}
       }
      }
      return good;
    }"""),"three hangar sizes across five frame formats")
    for w,h in [(390,844),(844,390),(980,720),(1366,800)]:
        p.set_viewport_size(dict(width=w,height=h))
        check(js("document.documentElement.scrollWidth<=innerWidth && el('stop').getBoundingClientRect().right<=innerWidth"),f"layout {w}x{h}")
    check(not errors,repr(errors)+" JavaScript exceptions")
    check(not blocked,repr(blocked)+" network requests")
    browser.close()
