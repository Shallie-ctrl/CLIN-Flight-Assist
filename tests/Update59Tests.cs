using Clin.FlightAssist;
using System.Text.Json;
using System.Security.Cryptography;

static class Update59Tests
{
    internal static void Run(Action<bool,string> check)
    {
        void Reject<T>(Action action,string name) where T:Exception
        {
            try{action();}catch(T){check(true,name);return;}
            check(false,name);
        }
        const string repo=UpdateOffer.Repo;
        var local=new Version(0,5,8);
        var name=UpdateOffer.Filename(new Version(0,5,9));
        var setup=new{name,size=512,state="uploaded"};
        var sha=new{name=name+".sha256",size=66,state="uploaded"};
        UpdateOffer Parse(string tag="v0.5.9",string source=repo,bool draft=false,bool pre=false,object[]? files=null)
        {
            var json=JsonSerializer.SerializeToElement(new{tag_name=tag,draft,prerelease=pre,assets=files??new object[]{setup,sha},body="**Full Changelog**: https://github.com/"});
            return UpdateOffer.Parse(json,local,true,source);
        }
        check(Parse().State==ReleaseState.Ready&&Parse().Bytes==512,"matching release asset pair");
        check(Parse("v0.5.8").State==ReleaseState.Current,"same version");
        check(Parse("v0.5.7").State==ReleaseState.LocalAhead,"local newer than latest");
        check(Parse("v0.5.10").State==ReleaseState.Waiting,"numeric versions and no stale assets");
        check(Parse(files:new object[]{sha}).State==ReleaseState.Waiting,"missing setup");
        check(Parse(files:new object[]{setup}).State==ReleaseState.Waiting,"missing checksum");
        check(Parse(files:new object[]{setup,sha,setup}).State==ReleaseState.Waiting,"reject duplicate setup");
        check(Parse(files:new object[]{setup with{state="starter"},sha}).State==ReleaseState.Waiting,"upload incomplete");
        check(Parse(files:new object[]{setup with{size=0},sha}).State==ReleaseState.Waiting,"empty setup");
        check(Parse(files:new object[]{setup with{size=int.MaxValue},sha}).State==ReleaseState.Waiting,"oversize setup");
        check(Parse(files:new object[]{setup,sha with{size=2}}).State==ReleaseState.Waiting,"short checksum asset");
        check(Parse(source:"someone/CLIN-Flight-Assist").State==ReleaseState.External,"external GitHub cannot install");
        check(UpdateOffer.Parse(JsonSerializer.SerializeToElement(new{version="0.5.9"}),local,false,repo).State==ReleaseState.External,"custom manifest cannot install");
        Reject<InvalidDataException>(()=>Parse(draft:true),"reject draft");
        Reject<InvalidDataException>(()=>Parse(pre:true),"reject prerelease");
        Reject<InvalidDataException>(()=>Parse("v0.5.9-rc1"),"reject nonstable tag");
        Reject<InvalidDataException>(()=>Parse("0.5.9"),"canonical tag required");
        check(UpdateOffer.Official("https://github.com/"+repo+"/")&&!UpdateOffer.Official(repo+".git")&&!UpdateOffer.Official("http://github.com/"+repo),"source allowlist");
        check(UpdateOffer.Download(new Version(0,5,9))=="https://github.com/Shallie-ctrl/CLIN-Flight-Assist/releases/download/v0.5.9/CLIN-Flight-Assist-0.5.9-Setup.exe","fixed official download URL");
        check(Parse().Notes.StartsWith("Full Changelog:"),"clean release note markup");
        check(UpdateOffer.FormatNotes("## Neu\r\n- [A](https://a)")=="Neu\n• A (https://a)","heading, bullet and link");
        var data=new byte[200000];new Random(59).NextBytes(data);
        var hash=Convert.ToHexString(SHA256.HashData(data));
        var steps=new List<int>();
        byte[] Receive(string expected,int size=200000,bool cancel=false)
        {
            using var input=new MemoryStream(data);
            using var output=new MemoryStream();
            UpdateOffer.Receive(input,output,size,expected,steps.Add,new CancellationToken(cancel)).GetAwaiter().GetResult();
            return output.ToArray();
        }
        check(Receive(hash.ToLowerInvariant()+"\r\n").SequenceEqual(data),"download and verify exact bytes");
        check(steps.Count>=2&&steps.Last()==100&&steps.SequenceEqual(steps.Order()),"progress reaches 100 monotonically");
        Reject<InvalidDataException>(()=>Receive(new string('f',64)),"SHA mismatch");
        Reject<InvalidDataException>(()=>Receive(hash+" filename"),"reject unexpected checksum content");
        Reject<InvalidDataException>(()=>Receive(hash,199999),"longer than announced");
        Reject<InvalidDataException>(()=>Receive(hash,200001),"truncated download");
        Reject<OperationCanceledException>(()=>Receive(hash,cancel:true),"download cancellation");
        var root=Directory.CreateTempSubdirectory("CLIN59-").FullName;
        try
        {
            var from=Path.Combine(root,"Profil");var to=Path.Combine(root,"Kopie");
            Directory.CreateDirectory(Path.Combine(from,"Models"));
            File.WriteAllBytes(Path.Combine(from,"Models","voice.onnx"),data);
            File.WriteAllText(Path.Combine(from,"finance.json"),"test");
            File.WriteAllText(Path.Combine(from,"tray.flag"),"on");
            UpdateOffer.Backup(from,to);
            check(File.ReadAllBytes(Path.Combine(to,"Models","voice.onnx")).SequenceEqual(data),"nested model backup");
            check(File.ReadAllText(Path.Combine(to,"finance.json"))=="test"&&File.Exists(Path.Combine(to,"tray.flag")),"backup covers ledger and non JSON");
            Reject<IOException>(()=>UpdateOffer.Backup(from,to),"never replace earlier backup");
            Reject<IOException>(()=>UpdateOffer.Backup(from,Path.Combine(from,"nested")),"no recursive backup");
            Reject<OperationCanceledException>(()=>UpdateOffer.Backup(from,Path.Combine(root,"stop"),new CancellationToken(true)),"backup cancellation");
            check(File.Exists(Path.Combine(from,"finance.json")),"original remains available");
        }
        finally{Directory.Delete(root,true);}
    }
}
