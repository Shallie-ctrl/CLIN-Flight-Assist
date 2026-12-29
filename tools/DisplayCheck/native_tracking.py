"""Exercise the actual .NET detector using browser-rendered synthetic HUD labels at desktop sizes."""
import base64,os,subprocess
from pathlib import Path
from playwright.sync_api import sync_playwright
dll=Path(__file__).resolve().parents[2]/'tests/bin/Release/net8.0/Rules.Tests.dll'
with sync_playwright() as pw:
    browser=pw.chromium.launch(executable_path=os.getenv("CLIN_TEST_CHROMIUM") or None)
    page=browser.new_page()
    for w,h in [(960,540),(1280,720),(1920,1080),(2560,1440),(3440,1440),(3840,2160)]:
        probe=subprocess.Popen(['dotnet',str(dll),'--native-replay',str(w),str(h),'10'],stdin=subprocess.PIPE,
            stdout=subprocess.PIPE,stderr=subprocess.PIPE,text=False)
        for text in ['SMALL HANGAR','MEDIUM HANGAR','LARGE HANGAR','LANDING GEAR']:
            patch=page.evaluate("""([width,height,text])=>{
              const c=document.createElement('canvas');c.width=800;c.height=100;
              const g=c.getContext('2d');g.fillStyle='black';g.fillRect(0,0,c.width,c.height);
              g.fillStyle='#62ffd1';g.font='bold '+Math.round(height*.028)+'px Arial, sans-serif';
              g.textAlign='center';g.fillText(text,400,60);
              const b=g.getImageData(0,0,c.width,c.height).data;
              let s='';for(let i=0;i<b.length;i+=4)s+=String.fromCharCode(b[i+2],b[i+1],b[i],b[i+3]);
              return btoa(s);
            }""",[w,h,text])
            pixels=base64.b64decode(patch)
            data=bytearray(w*h*4)
            for y in range(100):
                start=((h//2-50+y)*w+w//2-400)*4
                data[start:start+3200]=pixels[y*3200:(y+1)*3200]
            for i in range(3):probe.stdin.write(data)
            data=bytearray(len(data))
            for i in range(3):probe.stdin.write(data)
        probe.stdin.close()
        hits=probe.stdout.read().decode().splitlines()
        assert probe.wait(timeout=20)==0,probe.stderr.read()
        print(w,h,hits,flush=True)
        assert [round(float(s.split()[0]),1) for s in hits]==[.2,.8,1.4]
        assert all(abs(float(s.split()[1])-w/2)<4 and abs(float(s.split()[2])-h/2)<18 for s in hits)
        print("PASS",w,h,flush=True)
    browser.close()
