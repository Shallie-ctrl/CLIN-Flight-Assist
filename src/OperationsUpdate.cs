using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Clin.FlightAssist;

public enum ReleaseState { Current,LocalAhead,Waiting,Ready,External }
public sealed record UpdateOffer(Version Version,long Bytes,string Notes,ReleaseState State)
{
    public const string Repo="Shallie-ctrl/CLIN-Flight-Assist";
    public const long MaxBytes=512L*1024*1024;
    public static string Filename(Version v)=>$"CLIN-Flight-Assist-{v}-Setup.exe";
    public static string Download(Version v)=>$"https://github.com/{Repo}/releases/download/v{v}/{Filename(v)}";
    public static bool Official(string value)
    {
        value=value.Trim().TrimEnd('/');
        return value.Equals(Repo,StringComparison.OrdinalIgnoreCase)||
            value.Equals("https://github.com/"+Repo,StringComparison.OrdinalIgnoreCase);
    }
    public static UpdateOffer Parse(JsonElement root,Version local,bool github,string repo)
    {
        var tag=root.GetProperty(github?"tag_name":"version").GetString()??"";
        if(!System.Version.TryParse(tag.TrimStart('v','V'),out var version))throw new InvalidDataException();
        bool official=github&&Official(repo);
        if(official&&(version.Build<0||version.Revision>=0||tag!="v"+version||
           root.GetProperty("draft").GetBoolean()||root.GetProperty("prerelease").GetBoolean()))
            throw new InvalidDataException("Kein stabiles Release");
        long Size(string name)
        {
            if(!root.TryGetProperty("assets",out var a)||a.ValueKind!=JsonValueKind.Array)return 0;
            var files=a.EnumerateArray().Where(x=>x.GetProperty("name").GetString()==name).ToArray();
            if(files.Length!=1||files[0].GetProperty("state").GetString()!="uploaded")return 0;
            return files[0].GetProperty("size").GetInt64();
        }
        long bytes=official?Size(Filename(version)):0;
        bool ready=bytes is >0 and <=MaxBytes&&Size(Filename(version)+".sha256") is >=64 and <=1024;
        var state=local>version?ReleaseState.LocalAhead:local==version?ReleaseState.Current:
            !official?ReleaseState.External:ready?ReleaseState.Ready:ReleaseState.Waiting;
        string notes=github&&root.TryGetProperty("body",out var b)?b.GetString()??"":"";
        return new(version,bytes,FormatNotes(notes),state);
    }
    public static string FormatNotes(string text)
    {
        string s=text[..Math.Min(text.Length,3000)].Replace("\r","").Replace("**","").Replace("__","").Replace("`","");
        s=Regex.Replace(s,@"(?m)^#{1,6} +","");
        s=Regex.Replace(s,@"(?m)^ *[-*+] +","• ");
        s=Regex.Replace(s,@"\[([^\]\n]+)\]\((https://[^)\n]+)\)","$1 ($2)");
        return s.Trim();
    }
    public static string Checksum(string value)
    {
        var hash=value.Trim();
        if(hash.Length!=64||!hash.All(Uri.IsHexDigit))throw new InvalidDataException("SHA-256");
        return hash;
    }
    public static async Task Receive(Stream input,Stream output,long size,string expected,Action<int> progress,CancellationToken token)
    {
        if(size is <=0 or >MaxBytes)throw new InvalidDataException();
        expected=Checksum(expected);
        int last=-1,n;
        byte[] buffer=new byte[81920];
        while((n=await input.ReadAsync(buffer.AsMemory(),token))!=0)
        {
            if(output.Position+n>size)throw new InvalidDataException("Größe");
            await output.WriteAsync(buffer.AsMemory(0,n),token);
            int pct=(int)(output.Position*100/size);
            if(last!=pct)progress(last=pct);
        }
        if(output.Length!=size)throw new InvalidDataException("Unvollständig");
        output.Position=0;
        if(!Convert.ToHexString(await SHA256.HashDataAsync(output,token)).Equals(expected,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("SHA-256");
    }
    public static void Backup(string source,string destination,CancellationToken token=default)
    {
        void Copy(DirectoryInfo dir,string dest)
        {
            token.ThrowIfCancellationRequested();
            if((dir.Attributes&FileAttributes.ReparsePoint)!=0||Directory.Exists(dest))
                throw new IOException("Sicherungspfad prüfen · "+dir.Name);
            Directory.CreateDirectory(dest);
            foreach(var file in dir.EnumerateFiles())
            {
                token.ThrowIfCancellationRequested();
                if((file.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Verknüpfung · "+file.Name);
                file.CopyTo(Path.Combine(dest,file.Name),false);
            }
            foreach(var sub in dir.EnumerateDirectories())Copy(sub,Path.Combine(dest,sub.Name));
        }
        string root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(source))+Path.DirectorySeparatorChar;
        if((Path.GetFullPath(destination)+Path.DirectorySeparatorChar).StartsWith(root,StringComparison.OrdinalIgnoreCase))
            throw new IOException("Sicherungsziel liegt im Quellordner.");
        Copy(new DirectoryInfo(root),destination);
    }
}
