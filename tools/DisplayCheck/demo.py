"""Create the two offline, explicitly simulated previews from the shipped panel."""
from pathlib import Path
import base64, json, sys
src=Path(__file__).resolve().parents[2]
dest=Path(sys.argv[1])
prefix="FlightAssist-"+json.loads((src/'version.json').read_text())['version']+'-'
panel=(src/'src/Displays/Panel.html').read_text()
panel=panel.replace("/*Commander44*/[]",(src/'src/CrewLink/Atlas44.json').read_text().strip())
assets=src/'src/Displays/Fleet'
for k in ['Ships','Places','Recipes']:
    panel=panel.replace('/*'+k+'43*/[]',(assets/(k+'.json')).read_text().strip())
panel=panel[:panel.index(' let source,retry;')]+"""}\n"""
panel=panel.replace("native=!!window.chrome?.webview && location.protocol==='about:',demo=location.protocol==='file:'","native=false,demo=true")
panel=panel.replace("storageKey='clin.display.19'","storageKey='flightassist.simulator.21'")
assert 'fetch(' not in panel and 'EventSource' not in panel
(dest/(prefix+'Demo.html')).write_text(panel+"""remote();
setInterval(()=>{follow();theme()},500);
</script></body></html>""")

# Open the real panel in a dedicated local simulation, isolated from normal display profiles.
hangar=panel.replace("testPhase='flight'","testPhase='hangar'").replace("flightassist.simulator.21","flightassist.hangar.27")
hangar=hangar.replace('<button class="wide" id="hgSwitch">Zurück zur Seite</button>',"""<div class="wide" style="display:flex;gap:6px;flex-wrap:wrap">
<button id="form27">Rahmen</button><button id="night27">Nacht</button><button id="pause27">Pause</button>
<button id="width45">Linien 35 %</button><button hidden id="hgSwitch">Zurück</button></div>""").replace("Funnel:true,Plan:true,Alpha:.88","Funnel:funnel27,Night:night27,Plan:true,GuideWidth:width45,Alpha:.88")
hangar=hangar.replace("performance.now()%28000","time27%28000")
hangar=hangar.replace("if(demo){simulation();setInterval(simulation,250);return}", """if(demo){
 cfg.guide=true;cfg.auto=false;guideDismissed=false;
 simulation();setInterval(()=>{let now=performance.now();if(!paused27)time27+=now-at27;at27=now;simulation()},100);return}""")
(dest/(prefix+'Hangar-Demo.html')).write_text(hangar+"""
let width45=35,time27=0,at27=performance.now(),paused27=false,funnel27=true,night27=false;
$('form27').onclick=()=>{funnel27=!funnel27;$('form27').textContent=funnel27?'Rahmen':'Trichter'};
$('width45').onclick=()=>{width45=width45===35?100:width45===100?20:35;$('width45').textContent='Linien '+width45+' %';simulation()};
$('night27').onclick=()=>{night27=!night27;$('night27').textContent=night27?'Tag':'Nacht'};
$('pause27').onclick=()=>{paused27=!paused27;$('pause27').textContent=paused27?'Weiter':'Pause'};
remote();
</script></body></html>""")

# One panel runs with the regular designer toolbar and the other in preview mode.
# Simulated display settings stay in memory, separately from any paired device.
panel=panel.replace("demo&&live?'SIMULATION'", "live?'SIMULATION'").replace("testPhase='flight'","testPhase='landing'")
assert "localStorage.setItem(storageKey,raw)" in panel
panel=panel.replace("localStorage.setItem(storageKey,raw)","parent.saveSim(value)")
encoded=base64.b64encode(panel.encode()).decode()
wrapper="""<!doctype html><html lang="de"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Flight Assist · Designer-Demo</title>
<style>
*{box-sizing:border-box}body{background:#071019;color:#ecf6fa;font:15px system-ui;margin:0;padding:16px 2vw}
header,nav,main{display:flex;align-items:center;gap:12px;flex-wrap:wrap}
header{justify-content:space-between}h1{font-size:21px;font-weight:600;margin:0}
small{font-size:12px;letter-spacing:1.6px;color:#75d8d5}
select,button{padding:9px 12px;border:1px solid #335361;background:#10212c;border-radius:8px;font:inherit;color:inherit}
button{color:#0a1823;background:#8fe5da;font-weight:600;cursor:pointer}
p{color:#b4cad8;line-height:1.5;margin:12px 0}
main{align-items:flex-start;gap:20px;flex-wrap:nowrap}
section{min-width:0;flex:1}
h2{font-size:12px;letter-spacing:2px;color:#96b9ca}
iframe{width:100%;height:clamp(570px,74vh,910px);background:#091521;border:1px solid #315364;border-radius:14px;display:block}
#target{flex:none;width:min(390px,34vw)}
#target.tablet{width:min(770px,47vw)}
#target iframe{border:3px solid #506576;border-radius:20px}
@media(max-width:1000px){main{flex-direction:column}section,#target.tablet,#target{width:100%}#target{max-width:390px}nav{gap:6px}iframe{height:660px}}
</style></head>
<body><header><div><small>FLIGHT ASSIST &nbsp; / &nbsp; SIMULATION</small><h1>Display-Designer</h1></div>
<nav><select id="device" aria-label="Gerät"><option value="phone">Handy</option><option value="tablet">Tablet</option></select>
<select id="phase" aria-label="Situation"><option value="landing">Landung</option><option value="flight">Flug</option><option value="combat">Kampf</option><option value="quantum">Quantum</option></select>
<button id="restart">Neu bearbeiten</button></nav></header>
<p id="info">Wähle am PC „Bearbeiten“ oder ☰ und beobachte die zweite Ansicht. Die Simulation speichert nur bis zum Schließen dieser Seite.</p>
<main><section><h2>01 &nbsp; PC · EDITOR</h2><iframe title="PC-Designer" id="pc"></iframe></section>
<section id="target"><h2>02 &nbsp; GERÄT · VORSCHAU</h2><iframe title="Simuliertes Gerät" id="phone"></iframe></section></main>
<script>
const $=id=>document.getElementById(id);
const source=new TextDecoder().decode(Uint8Array.from(atob('DATA21'),x=>x.charCodeAt(0)));
let stored=null,editing=false,ready=0;
function saveSim(v){stored=structuredClone(v)}
function bridge(kind,v){
 if(!editing)return;
 if(kind==='save'||kind==='commit')$('phone').contentWindow.applyPreview(kind,structuredClone(v));
 if(kind==='commit'||kind==='exit')finish(kind==='commit');
}
function finish(saved){
 editing=false;$('phone').contentWindow.clearPreview();$('pc').contentWindow.disableDesk();
 $('info').textContent=saved?'In der Simulation übernommen. Mit „Neu bearbeiten“ dieses Profil weiter anpassen.':'Entwurf verworfen. Mit „Neu bearbeiten“ erneut beginnen.';
}
function mount(){
 editing=false;ready=0;
 for(const id of ['phone','pc']){
 const pc=id==='pc';
 const html=source.replace('native=false,demo=true','native='+pc+',demo=false')+
 'window.setPhase=p=>{testPhase=p;simulation()};'+
 (pc?"send=(k,v)=>parent.bridge(k,v);window.start=v=>{openDesigner({name:'Demo',width:parent.deviceWidth(),height:parent.deviceHeight(),profile:v});simulation()};window.disableDesk=()=>{$('app').inert=true;$('desk').inert=true};":
 "window.clearPreview=()=>restoreDraft();window.applyPreview=(kind,profile)=>receiveDraft({action:kind==='save'?'preview':'commit',id:'local',client:'demo',profile},'demo');window.start=v=>{setup(v);designReply=async(id,a)=>{if(a==='cancel')parent.finish(false);return true};receiveDraft({action:'request',id:'local'},'demo');simulation()};window.initial=()=>({...fresh(),theme:'glass',page:'landing',auto:false,approach:true});")+
 "setInterval(simulation,250);setInterval(theme,500);parent.loaded();<\\/script></body></html>";
 $(id).srcdoc=html;
 }
}
function deviceWidth(){return $('phone').clientWidth}
function deviceHeight(){return $('phone').clientHeight}
function change(){for(const id of ['pc','phone'])$(id).contentWindow.setPhase($('phase').value)}
function loaded(){
 if(++ready!==2)return;
 stored??=$('phone').contentWindow.initial();
 $('phone').contentWindow.start(structuredClone(stored));$('pc').contentWindow.start(structuredClone(stored));
 editing=true;change();
 $('info').textContent='Ändere am PC das Design über ☰ oder verschiebe eine Kachel über „Bearbeiten“. Diese Demo bleibt lokal und verwendet Beispieldaten.';
}
$('device').onchange=()=>{$('target').className=$('device').value};
$('phase').onchange=change;
$('restart').onclick=mount;
mount();
</script></body></html>"""
(dest/(prefix+'Designer.html')).write_text(wrapper.replace('DATA21',encoded))

# Standalone opt-in simulation using the production Crew Link dashboard.
def crew_member(i,name,role,group,health,o2,pulse,temp,ready,ship=None,sos=False):
    pilot=dict(model=ship,shield=87 if i==1 else 62,hull=94,hydrogen=68,quantum=92,speed=180,phase='Flug') if ship else None
    return dict(id=str(i),name=name,role=role,group=str(group),sos=sos,online=True,ready=ready,
                data=dict(medic=dict(health=health,oxygen=o2,food=81,drink=69,pulse=pulse,temp=temp,gravity=1,pressure=1,intoxication=0),pilot=pilot))
members=[crew_member(1,'Entrophie','Pilot',1,99,98,78,36.8,True,'Asgard'),
         crew_member(2,'Piepey','Copilot',1,96,98,84,37.1,True),
         crew_member(3,'Raven','Pilot',3,92,99,79,36.9,True,'Galaxy'),
         crew_member(4,'Shadow','Engineer',3,18,24,142,38.2,False,sos=True)]
team=dict(room='Crew Link',members=members,round=1,tasks=[dict(title=t,by=b) for t,b in [
    ('Besatzung an Bord','Piepey'),('Stationen besetzt','Raven'),('Systeme geprüft',''),('Startfreigabe erhalten','')]])
cl=panel.replace('flightassist.simulator.21','flightassist.crewlink.41').replace("testPhase='flight'","testPhase='crew'").replace(
        "const sample={state:'live',phase:testPhase","const sample={crewLink:"+json.dumps(team)+",state:'live',phase:testPhase")
(dest/(prefix+'Crew-Link.html')).write_text(cl+"""remote();
testPhase='crew';cfg.page='crew';cfg.auto=false;simulation();draw();
setInterval(()=>{follow();theme()},500);
</script></body></html>""")

# Standalone offline cockpit with the same simulated crew, without the active SOS banner.
fd=(dest/(prefix+'Demo.html')).read_text().replace('flightassist.simulator.21','flightassist.fd.43')
for m in team['members']:m['sos']=False
fd=fd.replace("const sample={state:'live',phase:testPhase","const sample={crewLink:"+json.dumps(team)+",state:'live',phase:testPhase")
fd=fd.replace('remote();\nsetInterval','remote();\ncfg.auto=false;go("flightdeck");\nsetInterval')
# Self-contained quick tour. The Windows application delivers the entire library on demand.
import struct
bundle={}
for i in [13,29,68,73,142,156,194,214,215,221]:
    with (assets/f'Hulls{i//32}.pack').open('rb') as f:
        f.seek(4*(i%32))
        a,b=struct.unpack('<II',f.read(8));f.seek(a)
        bundle[str(i)]=base64.b64encode(f.read(b-a)).decode()
fd=fd.replace('/*Bundle43*/{}',json.dumps(bundle,separators=(',',':')))
(dest/(prefix+'Flight-Deck.html')).write_text(fd)

# Energy opens directly on the Galaxy, with the same offline Flight Deck on return.
energy=fd.replace('flightassist.fd.43','flightassist.power.45').replace("testModel='Asgard'","testModel='Galaxy'")
energy=energy.replace('cfg.auto=false;go("flightdeck");','cfg.auto=false;go("pips");')
(dest/(prefix+'Energie.html')).write_text(energy)

# Dedicated Ship Commander exercise. It contains no production network client.
ex=(dest/(prefix+'Demo.html')).read_text().replace('flightassist.simulator.21','flightassist.training.44')
ex=ex.replace("const sample={state:'live',phase:testPhase","const sample={crewLink:exercise,commandEnabled:true,state:'live',phase:testPhase")
ex=ex.replace('data.commandEnabled&&pub()&&!desk&&!preview&&!demo','data.commandEnabled&&pub()&&!desk&&!preview&&demo')
ex=ex.replace('An Crew Link übergeben · Serverstand abwarten','Übung · nur dieser Browser').replace('SIMULATION · LOKAL','ÜBUNG · OHNE SERVER')
ex=ex.replace('remote();\nsetInterval',(Path(__file__).parent/'commander-demo.js').read_text()+'\nsetInterval')
assert 'fetch(' not in ex and 'EventSource' not in ex
(dest/(prefix+'Ship-Commander.html')).write_text(ex)
