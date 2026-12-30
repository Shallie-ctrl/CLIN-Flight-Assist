using System;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Linq;
using System.Runtime.InteropServices;
using Clin.FlightAssist.Link;

string Opt(string name,string fallback)
{
    int i=Array.IndexOf(args,"--"+name);
    return i<0?fallback:i+1<args.Length?args[i+1]:throw new InvalidDataException(name);
}
try
{
    if(args.Contains("--help"))
    {
        Console.WriteLine("Flight Assist 0.5.44 · CrewServer [--name Crew] [--port 38441] [--max 12] [--dir PFAD] [--address HOST] [--bind IP] [--nat-pmp] [--service]");
        return 0;
    }
    string dir=Path.GetFullPath(Opt("dir",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FlightAssist","CrewServer")));
    if(OperatingSystem.IsWindows())Directory.CreateDirectory(dir);
    else
    {
        Directory.CreateDirectory(dir,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        if((File.GetUnixFileMode(dir)&(UnixFileMode)63)!=0)throw new IOException("Privates Datenverzeichnis mit chmod 700 wählen");
    }
    using var mutex=new FileStream(Path.Combine(dir,"crew.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
    int port=int.Parse(Opt("port","38441"));
    if(port is <1024 or >65535)throw new InvalidDataException("TCP-Port 1024–65535");
    string addr=Opt("address",""),bind=Opt("bind","");
    using var host=new CrewHost(dir,Opt("name","Crew"),int.Parse(Opt("max","12")),port,bind==""?null:IPAddress.Parse(bind));
    using var lease=args.Contains("--nat-pmp")?new CrewLease(port):null;
    string control=Path.Combine(dir,"Leitung.txt");
    void Code(bool admin,string address)
    {
        if(string.IsNullOrEmpty(address))throw new IOException("Erreichbare IP oder DNS-Namen ergänzen");
        var code=host.Invite(address,admin,lease!=null&&address==lease.Address&&lease.External>0?lease.External:port).Encode();
        if(!admin){Console.WriteLine(code);return;}
        if(File.Exists(control))File.Delete(control);
        var options=new FileStreamOptions{Mode=FileMode.CreateNew,Access=FileAccess.Write};
        if(!OperatingSystem.IsWindows())options.UnixCreateMode=UnixFileMode.UserRead|UnixFileMode.UserWrite;
        using var file=new StreamWriter(new FileStream(control,options));
        file.Write(code);Console.WriteLine("Persönliche Leitungseinladung · 10 Minuten · "+control);
    }
    Console.WriteLine("Flight Assist · Crew Link 0.5.44 · TCP "+port+" · TLS · "+host.Pin[..16]);
    if(!args.Contains("--service"))Console.WriteLine(CrewNetwork.Diagnose());
    File.Delete(control);
    using var reload=OperatingSystem.IsLinux()&&args.Contains("--service")?PosixSignalRegistration.Create(PosixSignal.SIGHUP,ctx=>{
        ctx.Cancel=true;
        try{lock(host){host.Room.CancelTickets();Code(true,addr);}}
        catch{Console.Error.WriteLine("Leitungseinladung nicht erstellt · Adresse und Zugriffsrechte prüfen");}
    }):null;
    if(addr!=""&&!host.Room.ListAccess().Any(x=>x.Contains(" · Leitung · ")))Code(true,addr);
    var done=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;done.TrySetResult(true);};
    Console.WriteLine("admin HOST | invite HOST | list | revoke ID | cancel | net | stop");
    if(!args.Contains("--service"))_=Task.Run(()=>{
        while(!done.Task.IsCompleted&&Console.ReadLine() is string line)
        {
            string[] input=line.Trim().Split(' ',2,StringSplitOptions.RemoveEmptyEntries);
            string value=input.Length==2?input[1]:addr;
            try
            {
                switch(input.FirstOrDefault())
                {
                    case "admin":case "invite":Code(input[0]=="admin",value);break;
                    case "list":Console.WriteLine(string.Join("\n",host.Room.ListAccess()));break;
                    case "revoke":host.Room.Revoke(value);break;
                    case "net":Console.WriteLine(CrewNetwork.Diagnose()+"\n"+lease?.Info);break;
                    case "cancel":host.Room.CancelTickets();File.Delete(control);break;
                    case "stop":done.TrySetResult(true);break;
                }
            }catch(Exception e){Console.WriteLine(e.Message);}
        }
    });
    await done.Task;
    File.Delete(control);
    if(lease!=null){lease.Dispose();await lease.Finished;}
    return 0;
}
catch(Exception e){Console.Error.WriteLine("CrewServer · "+e.Message);return 1;}
