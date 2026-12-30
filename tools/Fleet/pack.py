"""Rebuild display data from a local HUB assets folder (Alpha 167).
Only needed to refresh content. Requires Python 3.12, numpy and DracoPy 2.2.
Usage from project root: python tools/Fleet/pack.py <path-to-assets>
"""
import json,gzip,struct,sys,zipfile,zlib,hashlib
from pathlib import Path
import numpy as np
import DracoPy
src=Path(sys.argv[1])
root=Path(__file__).resolve().parents[2]/'src/Displays/Fleet'
root.mkdir(exist_ok=True)
h=zipfile.ZipFile(src/'scenes/hulls.zip')
g=zipfile.ZipFile(src/'scenes/light.zip')
index=json.loads(h.read('manifest.json'))
ships=[]; unique={}; packets={}; hashes={}
def plane(data):
    a=np.asarray(data,dtype='<u2').ravel()
    return a.view(np.uint8).reshape(-1,2).T.tobytes()
for code,v in sorted(index.items()):
    key=v['mesh']
    if key not in unique:
        mesh=DracoPy.decode(h.read(key+'.drc'))
        p=mesh.points.astype('float64')
        f=mesh.faces
        light=g.read(key)
        assert np.isfinite(p).all() and len(p)==len(light) and len(p)<65536
        assert f.shape==(v['triangles'],3) and np.max(f)<len(p) and np.min(f)>=0
        # Preserve every display triangle. Normalize uniformly and delta-encode
        # the three coordinates and the index stream for transport.
        mid=(p.max(axis=0)+p.min(axis=0))/2
        q=np.rint((p-mid)*(32760/np.linalg.norm(p-mid,axis=1).max())).astype('<i2')
        vv=np.diff(q.T,axis=1,prepend=0)
        ff=np.diff(f.ravel().astype(np.int32),prepend=0)
        raw=struct.pack('<4sII',b'FAD1',len(p),len(f))+plane(vv)+plane(ff)+light
        blob=gzip.compress(raw,compresslevel=5,mtime=0)
        num=len(unique);unique[key]=num
        packets.setdefault(num//32,[]).append(blob)
        hashes[str(num)]=[key,hashlib.sha256(blob).hexdigest()]
    ships.append([v['name'],v['maker'],code,unique[key],v['role'],v['cargo'],v['crew'],v['dimensions'],v['ground'],v['triangles']])
assert len(unique)==253 and len(ships)==254
for i,parts in packets.items():
    pointer=4*(1+len(parts))
    with (root/f'Hulls{i}.pack').open('wb') as out:
        for record in parts:
            out.write(struct.pack('<I',pointer));pointer+=len(record)
        out.write(struct.pack('<I',pointer))
        for record in parts:out.write(record)
print('catalogue',len(ships),'models',len(unique),'bytes',sum(sum(map(len,n)) for n in packets.values()),flush=True)
def write(name,obj):
    (root/(name+'.json')).write_text(json.dumps(obj,ensure_ascii=False,separators=(',',':')).replace('<','\\u003c')+'\n',encoding='utf-8')
write('Checksums',hashes)
write('Ships',ships)
atlas=json.loads((src/'live_atlas.json').read_text())
write('Places',[[s,n,k,qt,*[round(x,3) for x in xyz]] for _,s,n,k,qt,*xyz in atlas['points']])
items=json.loads(zlib.decompress((src/'starter.z').read_bytes()))
plans=[]
for r in items.values():
    if r['source']!='blueprints':continue
    a=r['properties']
    ingredients=[[b['name'],b.get('quantity_scu'),b.get('quantity')] for b in a['ingredients']]
    plans.append([r['name'],a.get('craft_time_seconds'),ingredients])
write('Recipes',sorted(plans,key=lambda q:q[0]))
print('atlas',len(atlas['points']),'blueprints',len(plans))
