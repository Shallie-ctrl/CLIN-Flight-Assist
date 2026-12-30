"""Regression with two optional local cockpit captures. Source images stay on the PC."""
import sys, subprocess
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
dll=Path(__file__).resolve().parents[2]/'tests/bin/Release/net8.0/Rules.Tests.dll'
def replay(*images):
    w,h=images[0].size
    proc=subprocess.run(['dotnet',str(dll),'--native-replay',str(w),str(h),'10'],
        input=b''.join(img.tobytes('raw','BGRA') for img in images),capture_output=True,check=True)
    return [list(map(float,row.split())) for row in proc.stdout.decode().splitlines()]
def hit(img,x,y):
    results=replay(img,img,img)
    return len(results)==1 and results[0][0]==.2 and abs(results[0][1]-x)<6 and abs(results[0][2]-y)<8
def passed(text):
    print("PASS",text,flush=True)
for size in [9,14,20]:
    font=ImageFont.truetype("LiberationSans-Bold.ttf",size)
    for word in ['XL-HANGAR','L-HANGAR','HANGAR','XL-HANGAR VON','HANGARANFRAGE GENEHMIGT','PTS-4R TURRET','LANDING GEAR','CHAT HANGAR CHAT']:
        img=Image.new("RGBA",(780,440),(15,30,42))
        draw=ImageDraw.Draw(img)
        draw.text((400,240),word,font=font,anchor='mt',fill=(141,186,244))
        draw.text((400,240+size+1),'FOO',font=font,anchor='mt',fill=(141,186,244))
        if word.endswith(('HANGAR',' VON')):
            assert hit(img,400,240+size),(size,word)
        else:
            assert not replay(img,img,img),(size,word)
    passed("Blue labels, short name and distractors "+str(size))
for file in sys.argv[1:]:
    img=Image.open(file).convert('RGBA')
    x,y={(1477,847):(981,497),(1497,900):(815,513)}[img.size]
    blank=img.copy()
    blank.paste((12,29,39,255),(x-34,y-2,x+34,y+19))
    assert hit(img,x,y+7)
    passed("XL-HANGAR on "+str(img.size))
    hits=replay(img,img,img,blank,blank,blank)
    assert len(hits)==1 and hits[0][0]==.2,hits
    passed("Lost marker hides guide despite chat and ATC")
    also=img.copy()
    also.paste(img.crop((x-42,y-4,x+42,y+23)),(420,156))
    assert not replay(also,also,also)
    passed("Two simultaneous targets rejected")
    area=img.crop((x-76,y-36,x+76,y+42))
    for scale in [1.25,1.5,2,2.5,3]:
        zoom=area.resize((round(152*scale),round(78*scale)))
        scene=Image.new("RGBA",(780,440),(15,30,42))
        scene.paste(zoom,(240,80))
        hits=replay(scene,scene,scene)
        assert len(hits)==1 and abs(hits[0][1]-(240+76*scale))<6*scale and abs(hits[0][2]-(80+43*scale))<5*scale,(scale,hits)
        passed("Blue XL scale "+str(scale))
