"""German two-line HUD regression. Optional argument points to the original 1568x650 screenshot."""
from pathlib import Path
import subprocess,sys
from PIL import Image,ImageDraw,ImageFont
dll=Path(__file__).resolve().parents[2]/'tests/bin/Release/net8.0/Rules.Tests.dll'
def replay(images):
    w,h=images[0].size
    proc=subprocess.run(['dotnet',str(dll),'--native-replay',str(w),str(h),'10'],
        input=b''.join(img.tobytes('raw','BGRA') for img in images),capture_output=True,check=True)
    return [list(map(float,row.split())) for row in proc.stdout.decode().splitlines()]
for size in [8,10,12,16,20,24]:
    font=ImageFont.truetype('LiberationSans-Regular.ttf',size)
    for name in ['L-HANGAR VON','S-HANGAR VON','XL-HANGAR VON','PTS-4R TURRET','LANDING GEAR','HANGAR','HANGARANFRAGE GENEHMIGT','HANGARANFRAGE','CHAT HANGAR CHAT']:
        frame=Image.new("RGBA",(1000,600),(20,38,44))
        d=ImageDraw.Draw(frame)
        for j,word in enumerate([name,"TESTPILOT"]):
            d.text((450,200+round(1.15*size)*j),word,font=font,anchor='mt',fill=(180,216,236))
        hits=replay([frame]*3)
        if name.endswith(' VON') or name=='HANGAR':
            assert len(hits)==1 and hits[0][0]==.2 and abs(hits[0][1]-450)<10,(size,name,hits)
        else: assert not hits,(size,name,hits)
    print('PASS German text and distractors',size,flush=True)
if len(sys.argv)>1:
    im=Image.open(sys.argv[1]).convert('RGBA')
    assert im.size==(1568,650)
    patch=im.crop((710,278,840,351))
    blank=im.copy()
    blank.paste((15,38,46,255),(748,306,801,320))
    hits=replay([im]*4+[blank]*5)
    assert [v[0] for v in hits]==[.2,.3] and abs(hits[0][1]-775)<3
    print('PASS original and immediate loss')
    for f in [1,1.25,1.5,2,2.2,2.5,3,4]:
        part=patch.resize((round(130*f),round(73*f)),Image.Resampling.LANCZOS)
        frame=Image.new("RGBA",(1100,1200),(20,38,44))
        frame.paste(part,(140,80))
        hits=replay([frame]*3)
        assert len(hits)==1 and abs(hits[0][1]-140-65*f)<5,(f,hits)
        print('PASS scaled marker',f)
    frames=[]
    for i in range(10):
        frame=blank.copy()
        frame.paste(patch,(160+i*40,75+i*20))
        frames.append(frame)
    hits=replay(frames)
    assert len(hits)==8 and all(abs(hit[1]-225-40*i)<12 for i,hit in enumerate(hits,2)),hits
    print('PASS movement')
    both=im.copy()
    both.paste(patch,(150,80))
    assert not replay([both]*4)
    print('PASS conflicting markers')
