"""Private full-frame regression. Usage: python compact_hangar.py <original.webp>.
The file is supplied locally, never copied to the repository or to a display.
Build tests/Rules.Tests.csproj in Release first. Requires Pillow.
"""
import subprocess, sys
from pathlib import Path
from PIL import Image, ImageEnhance

dll = Path(__file__).resolve().parents[2] / "tests/bin/Release/net8.0/Rules.Tests.dll"
def replay(*images):
    width, height = images[0].size
    data = b"".join(frame.tobytes("raw","BGRA") for frame in images)
    result = subprocess.run(["dotnet", str(dll), "--native-replay", str(width), str(height), "10"],
                            input=data, capture_output=True, check=True)
    return [list(map(float,row.split())) for row in result.stdout.splitlines()]

def verify(image, label, center=None):
    rows = replay(*([image]*6))
    x,y = center or (745*image.width/1483,488*image.height/854)
    assert [row[0] for row in rows] == [.2,.3,.4,.5], (label,rows)
    assert all(abs(a-x)<image.width*.006 and abs(b-y)<image.height*.009 for t,a,b,s in rows), rows
    print("PASS",label,rows[0],flush=True)

im = Image.open(sys.argv[1]).convert("RGBA")
assert im.size==(1483,854)
verify(im,"original")
blank = im.copy()
blank.paste((50,64,76,255),(710,480,780,496))
assert not replay(blank,blank,blank)
assert len(replay(im,im,im,blank,blank,blank))==1
print("PASS immediate loss, lights only",flush=True)
two = im.copy()
two.paste(im.crop((700,470,790,510)),(410,180))
assert not replay(two,two,two)
print("PASS reject two markers",flush=True)
wide = Image.new("RGBA",(2048,854))
wide.paste(im,(435,0))
verify(wide,"ultrawide offset",(1180,488))
for w in (1024,1280,1366,1440,1600,1680,1920,2560,3440,3840):
    verify(im.resize((w,round(w*9/16))),str(w))
for mode,value in [(ImageEnhance.Brightness,.6),(ImageEnhance.Contrast,.65),(ImageEnhance.Brightness,1.2)]:
    verify(mode(im).enhance(value),f"{mode.__name__} {value}")
