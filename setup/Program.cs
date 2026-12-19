using System.IO.Compression;
using System.Security.Cryptography;
var target=Path.GetFullPath("Piper");
var temp=Directory.CreateTempSubdirectory("CLIN");
try
{
    using var client=new HttpClient { Timeout=TimeSpan.FromMinutes(5) };
    Console.WriteLine("Piper Windows x64 wird geladen ...");
    var bytes=await client.GetByteArrayAsync("https://github.com/rhasspy/piper/releases/download/2023.11.14-2/piper_windows_amd64.zip");
    if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals("f3c58906402b24f3a96d92145f58acba6d86c9b5db896d207f78dc80811efcea",StringComparison.OrdinalIgnoreCase))
        throw new IOException("Unerwartete SHA256-Pruefsumme. Installation gestoppt.");
    ZipFile.ExtractToDirectory(new MemoryStream(bytes),temp.FullName);
    var folder=Path.GetDirectoryName(Directory.GetFiles(temp.FullName,"piper.exe",SearchOption.AllDirectories).Single())!;
    if(!Directory.Exists(Path.Combine(folder,"espeak-ng-data")))throw new IOException("eSpeak fehlt");
    foreach(var f in Directory.GetFiles(folder,"*",SearchOption.AllDirectories).OrderBy(f=>Path.GetFileName(f)=="piper.exe"))
    {
        var path=Path.Combine(target,Path.GetRelativePath(folder,f));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.Copy(f,path,true);
    }
    Console.WriteLine("Piper bereit.");
    return 0;
}
catch(Exception ex){Console.WriteLine(ex.Message);return 1;}
finally{try{temp.Delete(true);}catch{}}
