using Clin.FlightAssist;
using System.Diagnostics;
using System.Security.Cryptography;

static class Update11Tests
{
    internal static void Run(Action<bool,string> check)
    {
        check(UpdateSession.Release(new Version(0,5,10,0))==new Version(0,5,10),"assembly release normalization");
        check(UpdateSession.Release(new Version(0,5,9,0))<new Version(0,5,10),"numeric update across 9 to 10");
        using var current=Process.GetCurrentProcess();
        using var signal=new ManualResetEvent(true);
        UpdateSession.WaitReady(current,signal,default,500);
        check(true,"live helper ready");
        signal.Reset();
        try { UpdateSession.WaitReady(current,signal,default,100);check(false,"missing timeout"); }
        catch(TimeoutException){check(true,"helper timeout");}
        try { UpdateSession.WaitReady(current,signal,new CancellationToken(true));check(false,"missing cancellation"); }
        catch(OperationCanceledException){check(true,"handoff cancelled");}
        var info=OperatingSystem.IsWindows()
            ?new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /c exit 7")
            :new ProcessStartInfo("/bin/sh","-c \"exit 7\"");
        info.UseShellExecute=false;
        using var dead=Process.Start(info)!;
        dead.WaitForExit();
        signal.Set();
        try {UpdateSession.WaitReady(dead,signal,default);check(false,"dead helper accepted");}
        catch(IOException e){check(e.Message.Contains("0x00000007"),"premature exit with code even if signaled");}
        var root=Directory.CreateTempSubdirectory("CLIN11-").FullName;
        try
        {
            string NewPath()=>Path.Combine(Directory.CreateDirectory(Path.Combine(root,Guid.NewGuid().ToString("N"))).FullName,"setup.exe");
            var old=NewPath();
            var path=NewPath();
            var data="verified test bytes"u8.ToArray();
            var hash=Convert.ToHexString(SHA256.HashData(data));
            bool Restore(long size,string expected)=>UpdateSession.Restore(root,path,size,expected,default).GetAwaiter().GetResult();
            check(!Restore(data.Length,hash),"absent cache");
            File.WriteAllBytes(old,data);
            check(!Restore(data.Length+1,hash),"cached size mismatch");
            check(!Restore(data.Length,new string('0',64))&&!File.Exists(path)&&!File.Exists(path+".part"),"cached hash mismatch leaves no setup");
            check(Restore(data.Length,hash.ToLowerInvariant())&&File.ReadAllBytes(path).SequenceEqual(data),"verified retry");
            File.Delete(path);
            check(File.Exists(old),"prior attempt preserved");
            UpdateSession.Record(root,"ready");
            check(File.ReadAllText(Path.Combine(root,"Update.log")).Contains("ready"),"update diagnostic");
        }
        finally {Directory.Delete(root,true);}
    }
}
