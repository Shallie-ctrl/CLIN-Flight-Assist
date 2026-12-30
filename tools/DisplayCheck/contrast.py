"""Run after a Release build. Pass one or more local cockpit captures. No files are written."""
from pathlib import Path
import subprocess
import sys
from PIL import Image, ImageEnhance

dll=Path(__file__).resolve().parents[2]/'tests/bin/Release/net8.0/Rules.Tests.dll'
def replay(*images):
    proc=subprocess.run(['dotnet',str(dll),'--native-replay',*map(str,images[0].size),'10'],
        input=b''.join(img.tobytes('raw','BGRA') for img in images),capture_output=True,check=True)
    return [list(map(float,row.split())) for row in proc.stdout.decode().splitlines()]

if len(sys.argv)<2:
    raise SystemExit('Pass the local cockpit screenshots as arguments.')
for path in sys.argv[1:]:
    source=Image.open(path).convert('RGBA')
    x,y={(1477,847):(981,504),(1497,900):(815,520),(1568,650):(775,313)}[source.size]
    for level in (.50,.60,.75,1):
        scene=ImageEnhance.Brightness(source).enhance(level)
        cover=scene.copy()
        bounds=(x-38,y-10,x+38,y+15)
        cover.paste((12,29,39,255),bounds)
        twin=scene.copy()
        twin.paste(scene.crop(bounds),(329,142))
        # One image cannot confirm a target even if two passes match.
        mixed=source.copy()
        mixed.paste(scene.crop(bounds),(329,142))
        hits=replay(scene,scene,scene,cover,cover,cover,twin,twin,twin,cover,cover,cover,scene,scene,scene,mixed,mixed,mixed)
        assert [row[0] for row in hits]==[.2,1.4],(source.size,level,hits)
        assert all(abs(row[1]-x)<6 and abs(row[2]-y)<4 for row in hits),(source.size,level,hits)
        print('PASS acquisition, loss, ambiguity, reacquisition',source.size,level,flush=True)
