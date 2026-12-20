using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Clin.FlightAssist;

internal static class UpdateSession
{
    internal static Version Release(Version value)=>new(value.Major,value.Minor,value.Build);

    internal static void Record(string folder,string message)
    {
        try
        {
            File.AppendAllText(Path.Combine(folder,"Update.log"),
                $"{DateTimeOffset.Now:O} [{Environment.ProcessId}] {message}{Environment.NewLine}");
        }
        catch(IOException) { }
        catch(UnauthorizedAccessException) { }
    }

    // Only reuse a private copy checked against the freshly fetched release hash.
    internal static async Task<bool> Restore(string root,string path,long size,string hash,CancellationToken token)
    {
        hash=UpdateOffer.Checksum(hash);
        if(size<=0||size>UpdateOffer.MaxBytes)throw new InvalidDataException();
        foreach(var dir in Directory.EnumerateDirectories(root))
        {
            token.ThrowIfCancellationRequested();
            if(!Guid.TryParseExact(Path.GetFileName(dir),"N",out _))continue;
            var old=Path.Combine(dir,Path.GetFileName(path));
            if(old==path||!File.Exists(old))continue;
            try
            {
                if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0||
                   (File.GetAttributes(old)&FileAttributes.ReparsePoint)!=0)continue;
                await using var input=new FileStream(old,FileMode.Open,FileAccess.Read,FileShare.Read,81920,true);
                if(input.Length!=size)continue;
                await using(var output=new FileStream(path+".part",FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,81920,true))
                    await UpdateOffer.Receive(input,output,size,hash,_=>{},token);
                token.ThrowIfCancellationRequested();
                File.Move(path+".part",path);
                return true;
            }
            catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                Record(Path.GetDirectoryName(path)!,"Cache ignored: "+e.GetType().Name);
                File.Delete(path+".part");
            }
        }
        return false;
    }

    internal static void WaitReady(Process worker,WaitHandle ready,CancellationToken token,int timeout=60000)
    {
        var clock=Stopwatch.StartNew();
        var signals=new[]{ready,token.WaitHandle};
        while(true)
        {
            int result=WaitHandle.WaitAny(signals,100);
            token.ThrowIfCancellationRequested();
            if(worker.HasExited)
                throw new IOException($"Update-Helfer beendet (Exit {worker.ExitCode}, 0x{worker.ExitCode:X8}).");
            if(result==0)return;
            if(clock.ElapsedMilliseconds>=timeout)
                throw new TimeoutException("Update-Helfer antwortet nicht innerhalb von "+timeout/1000+" s.");
        }
    }
}
