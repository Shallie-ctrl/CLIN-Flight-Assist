"""Recompute the Flight Assist graph from local measurements. See COMMANDER.md.
Usage: python tools/BuildCommander.py source-directory (contains index, <slug>.json, <slug>_nav.json).
No external code, SVG, hull, texture, game files or downloaded HTML is shipped.
"""
import base64,csv,json,pathlib,re,sys,collections,math
P=pathlib.Path
src=P(sys.argv[1])
root=P(__file__).resolve().parents[1]
def normal(s):return re.sub('[^0-9a-z]','',s.lower())
def read(name):return json.loads((src/(name+'.json')).read_bytes())
slugs=sorted(set(re.findall('"slug":"([a-z0-9_]+)"',(src/'index').read_text())))
assert len(slugs)>=88
ships=json.loads((root/'src/Displays/Fleet/Ships.json').read_text())
names={normal(s[0]):s for s in ships if not s[8]}
de={'Main Deck':'Hauptdeck','Upper Main Deck':'Oberes Hauptdeck','Lower Main Deck':'Unteres Hauptdeck','Lower Turrets':'Untere Geschütze','Upper Turrets':'Obere Geschütze','Turrets':'Geschütze','Upper Hangar':'Oberer Hangar','Lower Hangar':'Unterer Hangar','Bridge':'Brücke','Cargo':'Fracht','Engineering':'Technik'}
words='''Cargo grid|Frachtgitter
Fuse box|Sicherungskasten
Remote Turret|Ferngeschütz
Turret Station|Geschützstand
Power plant|Kraftwerk
Gravity generator|Schwerkraftgenerator
Life support|Lebenserhaltung
Shield generator|Schildgenerator
Quantum drive|Quantumantrieb
Jump drive|Sprungantrieb
Exit: elevator door|Ausgang · Aufzug
Exit: left door|Ausgang · linke Tür
Exit: right door|Ausgang · rechte Tür
Exit: rear door|Ausgang · hintere Tür
Fuel tank|Treibstofftank
Engineering screen|Technikkonsole
Recreation|Aufenthaltsraum
Readyroom|Bereitschaftsraum
Battery|Batterie
Storage|Lager
Lounge|Salon
Mess hall|Messe
Docking ring|Dockingring
Server room|Serverraum
Captain quarters|Kapitänsquartier
Cargo hold|Frachtraum
Scanning station|Scanner
Tractor beam station|Traktorstrahl
Weapon rack|Waffenhalter
Medical Supplies|Sanitätsmaterial
Medical bed|Medbett
Med bed|Medbett
Escape pod|Rettungskapsel
Ready Room|Bereitschaftsraum
Cargo bay|Frachtraum
Mess Hall|Messe
Corridor|Korridor
Armoury|Waffenkammer
Bathroom|Bad
Docking collar|Dockingring
Elevator|Aufzug
Ladder|Leiter
Entrance|Einstieg
Exit|Ausgang
Airlock|Luftschleuse
Turret|Geschütz
Bridge|Brücke
Engineering|Technik
Engineer|Technik
Habitation|Quartier
Co-pilot|Copilot
cooler|Kühler
hangar door|Hangartor
Cargo|Fracht
Door|Tür
Fore|vorn
Left|links
Right|rechts
Rear|hinten
Front|vorne
lift|Aufzug
ladder|Leiter
stairs|Treppe'''.splitlines()
lex=dict(w.split('|') for w in words)
lex={k.lower():v for k,v in lex.items()}
rx=re.compile(r'\b(?:'+'|'.join(map(re.escape,lex))+r')\b',re.I)
def tr(s):return rx.sub(lambda m:lex[m[0].lower()],s).replace(': ',' · ')
def runs(a):
 # Positive cell spans within a deck. Encode the gap and length as unsigned varints.
 b=bytearray()
 prev=0
 for match in re.finditer(b'\x01+',a):
  for v in [match.start()-prev,match.end()-match.start()]:
   while v>=128:b.append((v&127)+128);v>>=7
   b.append(v)
  prev=match.end()
 return base64.b64encode(b).decode()
def cells(s,n):
 out=bytearray()
 for i,chunk in enumerate(s.split(',')):
  out.extend(bytes([i%2])*int(chunk,36))
 assert len(out)==n
 return out
plans=[]
for key in slugs:
 meta=read(key); nav=read(key+'_nav')
 assert nav['r']==.4
 w,h=nav['w'],nav['h'];size=w*h;layers=[cells(s,size) for s in nav['decks']]
 decks=[de.get(d['name'],d['name']) for d in meta['decks']]
 points=[];links=[];counts=collections.Counter()
 for _,label,d,i,k in nav['places']:
  if not layers[d][i]:raise AssertionError((key,d,i))
  points.append([tr(label),d*size+i,k])
 for kind,d,i,e,j in nav['links']:
  if not layers[d][i] or not layers[e][j]:continue
  links.append([d*size+i,e*size+j,kind])
 for a,b,k in links:
  for i,j in [(a,b),(b,a)]:
   if not any(x[1]==i and x[2]==k for x in points):
    points.append([tr(k)+' → D'+str(j//size+1),i,k])
 # Include cockpit/room landmarks when there is a measured nearby walk cell.
 for d,deck in enumerate(meta['decks']):
  markers=[dict(m,label=tr(m['k'])) for m in deck['markers'] if m['k'] in ('ladder','stairs','lift') and
           not any(a//size==d and k==m['k'] for a,b,k in links) and not any(b//size==d and k==m['k'] for a,b,k in links)]
  for item in deck['posts']+deck['labels']+markers:
   label=tr(item.get('label',item.get('text','')))
   if label in ('','Main','Corriodor','Korridor'):continue
   x,y=int(item['x']/.4),int(item['y']/.4)
   near=sorted(((u-x)**2+(v-y)**2,v*w+u) for u in range(max(0,x-6),min(w,x+7)) for v in range(max(0,y-6),min(h,y+7)) if layers[d][v*w+u])
   reachable=near and near[0][0]<=36
   if not reachable and not(0<=x<w and 0<=y<h):continue
   pos=(near[0][1] if reachable else y*w+x)+d*size
   if any(p[0].lower().startswith(label.lower()) and p[1]//size==d for p in points):continue
   points.append([label,pos,'near' if reachable else 'pin'])
 for p in points:
  counts[p[0],p[1]//size]+=1
  if counts[p[0],p[1]//size]>1:p[0]+=' ('+str(counts[p[0],p[1]//size])+')'
 label=meta['name']
 alias=re.sub('^(rsi_|misc_|origin_)|_starlifter$','',key)
 alias={'600i':'600i_explorer'}.get(alias,alias)
 match=names.get(normal(alias))
 if not match:print('Manual:',label)
 plans.append(dict(id=key,name=match[0] if match else label,code=match[2] if match else '',decks=decks,w=w,h=h,points=points,links=links,grid=list(map(runs,layers))))
plans.sort(key=lambda p:p['name'].lower())
with (root/'DECKPLAENE.csv').open('w',encoding='utf-8-sig',newline='') as f:
 wr=csv.writer(f,delimiter=';',lineterminator='\n');wr.writerow(['Modell','Kennung','Decks','Ziele inkl. Übergänge','Deckverbindungen','ID'])
 for a in plans:wr.writerow([a['name'],a['code'],len(a['grid']),len(a['points']),len(a['links']),a['id']])
print(len(plans),len({p['name'] for p in plans}),sum(len(p['grid']) for p in plans),sum(len(p['points']) for p in plans),sum(len(p['links']) for p in plans))
(root/'src/CrewLink/Atlas44.json').write_text(json.dumps(plans,ensure_ascii=False,separators=(',',':'))+'\n')
