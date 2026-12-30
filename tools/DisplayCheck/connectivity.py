"""Independent connected-component count on the final 0.5.44 map set.
Run from the root with python tools/DisplayCheck/connectivity.py [output.csv].
"""
import base64,csv,json,pathlib,sys,collections
def unpack(s,n):
    b=iter(base64.b64decode(s,validate=True))
    def number(x):
        if x<128:return x
        return x%128+128*number(next(b))
    pos=0
    for v in b:
        pos+=number(v)
        end=pos+number(next(b))
        assert pos<end<=n
        yield from range(pos,end)
        pos=end
def evaluate(p):
    w=p['w'];n=w*p['h']
    cells={i+d*n for d,grid in enumerate(p['grid']) for i in unpack(grid,n)}
    jumps=collections.defaultdict(list)
    for u,v,kind in p['links']:
        assert u in cells and v in cells and u//n!=v//n
        jumps[u].append(v);jumps[v].append(u)
    groups={}
    for _,start,k in p['points']:
        if start in groups:continue
        if start not in cells:
            assert k=='pin'
            continue
        todo=[start];groups[start]=start
        for u in todo:
            x,y=u%w,u%n
            neighbors=[u+1 if x<w-1 else -1,u-1 if x else -1,u+w if y<n-w else -1,u-w if y>=w else -1]
            for v in neighbors+jumps.get(u,[]):
                if v in cells and v not in groups:
                    groups[v]=start;todo.append(v)
    pairs=successful=0
    for i,(_,a,_) in enumerate(p['points']):
        for _,b,_ in p['points'][i+1:]:
            if a==b:continue
            pairs+=1
            if a in groups and groups.get(b)==groups[a]:successful+=1
    assert successful>0,p['id']
    return [p['name'],p['code'],len(p['decks']),len(p['points']),len(p['links']),successful,pairs,p['id']]
atlas=json.loads(pathlib.Path('src/CrewLink/Atlas44.json').read_text(encoding='utf-8'))
rows=list(map(evaluate,atlas))
print('Ships with routes',len(rows),'reachable pairs',sum(x[5] for x in rows),'total pairs',sum(x[6] for x in rows))
if len(sys.argv)>1:
    with open(sys.argv[1],'w',encoding='utf-8-sig',newline='') as f:
        out=csv.writer(f,delimiter=';',lineterminator='\n')
        out.writerow(['Modell','Kennung','Decks','Ziele inkl. Übergänge','Deckverbindungen','Verbundene Zielpaare','Zielpaare gesamt','ID'])
        out.writerows(rows)
