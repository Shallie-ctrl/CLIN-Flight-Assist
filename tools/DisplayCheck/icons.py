"""Check both icon resources in a published Windows folder (regular or trial)."""
import base64
import struct
import sys
from pathlib import Path

src=Path(__file__).resolve().parents[2]/'src'
folder=Path(sys.argv[1])
stem='FlightAssist' if (folder/'FlightAssist.exe').exists() else 'CLIN.FlightAssist'
exe=(folder/(stem+'.exe')).read_bytes()
dll=(folder/(stem+'.dll')).read_bytes()
panel=(src/'Displays/Panel.html').read_bytes()
assert (folder/'WinRT.Runtime.dll').exists() and (folder/'Microsoft.Windows.SDK.NET.dll').exists()
assert (src/'Displays/Tracker.html').read_bytes() in dll
assert panel in dll and (stem+'.dll').encode() in exe
assert ('-Desktop0531T1'.encode('utf-16le') in dll)==(stem=='FlightAssist')
for filename in ('FlightAssist.ico','FlightAssist-Tray.ico'):
    icon=(src/filename).read_bytes()
    assert struct.unpack_from('<HHH',icon)==(0,1,8)
    assert icon in dll,filename
    sizes=set()
    for i in range(8):
        w,h,_,_,_,bits,size,offset=struct.unpack_from('<BBBBHHII',icon,6+i*16)
        raw=icon[offset:offset+size]
        assert len(raw)==size and w==h and bits==32
        sizes.add(w or 256)
        if filename=='FlightAssist.ico':
            assert raw in exe,(filename,w)
        elif w==0:
            assert base64.b64encode(raw) in panel
    assert sizes=={16,20,24,32,48,64,128,256}
    print('PASS',stem,filename,sorted(sizes))
