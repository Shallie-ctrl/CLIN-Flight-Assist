"""Opt-in replay of the original 1568x650 cockpit frame. No images in source or logs."""
from pathlib import Path
import json, subprocess, sys
from PIL import Image
root=Path(__file__).resolve().parents[2]
host=root/'tests/bin/Release/net8.0/Rules.Tests.dll'
def read(image):
    return json.loads(subprocess.run(['dotnet',str(host),'--pip-replay',*map(str,image.size)],
        input=image.tobytes('raw','BGRA'),stdout=subprocess.PIPE,check=True).stdout)
original=Image.open(sys.argv[1]).convert('RGBA')
assert original.size==(1568,650)
expected=dict(Weapons=2,Engines=3,Shields=8)
for dims in [(1568,650),(3136,1300),(1254,520),(2352,975),(1920,796)]:
    result=read(original.resize(dims))
    assert result['actual']==expected and result['after']==expected,(dims,result)
    print("PASS MFD source and calibration",dims,result)
for x,y in [(-8,-5),(7,5)]:
    moved=Image.new('RGBA',original.size)
    moved.paste(original,(x,y))
    assert read(moved)['actual']==expected
    print("PASS MFD shifted",x,y)
hidden=original.copy()
hidden.paste((0,0,0,255),(150,465,470,646))
assert read(hidden)['actual'] is None
print("PASS MFD hidden")
assert read(original.resize((1600,900)))['actual'] is None
print("PASS MFD aspect mismatch")
