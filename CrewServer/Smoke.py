"""Run against our own packaged binary only, with temporary data and loopback sockets."""
import base64, hashlib, json, os, secrets, signal, socket, ssl, struct, subprocess, sys, tempfile, time
from pathlib import Path
binary=Path(sys.argv[1]).resolve()
def alive_file(path,proc,prev=''):
    for _ in range(600):
        assert proc.poll() is None,proc.returncode
        if path.exists():
            s=path.read_text().strip()
            if s and s!=prev:return s
        time.sleep(.05)
    raise RuntimeError('No local invitation')
def unpack(s):
    assert s.startswith('FA41-')
    return json.loads(base64.urlsafe_b64decode(s[5:]+'==='))
def talk(f,o):
    data=json.dumps(o).encode()
    f.write(struct.pack('!I',len(data))+data);f.flush()
    n=struct.unpack('!I',f.read(4))[0]
    return json.loads(f.read(n))
def dial(addr,code,key,name):
    x=ssl.SSLContext(ssl.PROTOCOL_TLS_CLIENT)
    # This application uses a private, out-of-band server certificate pin.
    x.check_hostname=False
    x.verify_mode=ssl.CERT_NONE
    sock=socket.create_connection((addr,code['Port']),timeout=10)
    with x.wrap_socket(sock,server_hostname='localhost') as s:
        if hashlib.sha256(s.getpeercert(binary_form=True)).hexdigest().upper()!=code['Pin']:raise RuntimeError('Host identity')
        with s.makefile('rwb') as f:
            assert talk(f,dict(Name=name,Device=key,Ticket=code['Ticket'],Version=1))['State']=='ok'
            b=talk(f,dict(Data={},Action=dict(Op='round')))['Board']
            assert b['Admin'] and b['Room']=='Smoke' and b['Round']>0
            def change(plan,op,**kwargs):
                edit=dict(Session=plan['Session'],Revision=plan['Revision'],Op=op,Ship='rsi_galaxy',**kwargs)
                answer=talk(f,dict(Data={},Action=dict(Op='plan',Edit=edit)))['Board']['Plan']
                assert answer['Revision']==plan['Revision']+1
                return answer
            plan=change(b['Plan'],'select')
            if addr=='127.0.0.1':
                plan=change(plan,'assign',Member=b['Self'],Point=38,Role='Pilot',Value='Ready')
                plan=change(plan,'save',Value='Flug')
                assert plan['Profiles']==['Flug']
                print('PASS native 0.5.44 saves private crew profile')
            else:
                assert not plan['Orders']
                plan=change(plan,'restore',Value='Flug')
                assert plan['Orders'][0]['Member']==b['Self'] and plan['Orders'][0]['Point']==38
                print('PASS restart keeps profile and clears active mission')
with tempfile.TemporaryDirectory() as tmp:
    folder=Path(tmp)/'private'
    env=dict(os.environ,DOTNET_BUNDLE_EXTRACT_BASE_DIR=str(Path(tmp)/'runtime'))
    env.pop('DOTNET_ROOT',None)
    with socket.socket() as test:
        test.bind(('127.0.0.1',0))
        port=test.getsockname()[1]
    def run(host='127.0.0.1'):
        return subprocess.Popen([binary,'--service','--name','Smoke','--dir',str(folder),'--address',host,'--port',str(port),'--bind',host],
            stdout=subprocess.DEVNULL,env=env)
    proc=run()
    admin=folder/'Leitung.txt'
    key=secrets.token_hex(32).upper()
    try:
        text=alive_file(admin,proc)
        code=unpack(text)
        assert not admin.stat().st_mode&0o077
        dial('127.0.0.1',code,key,'Test')
        print('PASS native IPv4 admin over pinned TLS')
        proc.send_signal(signal.SIGHUP)
        next_code=unpack(alive_file(admin,proc,text))
        assert next_code['Ticket']!=code['Ticket']
        print('PASS service reload fresh admin invitation')
    finally:
        proc.terminate();proc.wait(timeout=10)
    if socket.has_ipv6:
        with socket.socket(socket.AF_INET6) as test:test.bind(('::1',port))
        proc=run('::1')
        try:
            for i in range(500):
                if proc.poll() is not None:raise RuntimeError(proc.returncode)
                try:
                    dial('::1',dict(code,Ticket=''),key,'Test')
                    break
                except ConnectionRefusedError:time.sleep(.05)
            else:raise RuntimeError('IPv6')
            print('PASS native IPv6 after process restart with persisted trust')
        finally:
            proc.terminate();proc.wait(timeout=10)
