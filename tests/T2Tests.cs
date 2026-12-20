using Clin.FlightAssist;
static class T2Tests
{
    public static void Run(Action<bool,string> check)
    {
        check(DesktopPolicy.Editable(true,true)&&DesktopPolicy.Editable(false,false)&&!DesktopPolicy.Editable(false,true),"edit override and lock");
        const int flags=0x80080;
        int locked=DesktopPolicy.WindowFlags(flags,true);
        check((locked&0x20)!=0&&DesktopPolicy.WindowFlags(locked,false)==flags,"unlock restores layered window flags");
        var layouts=new Dictionary<string,List<int>>();
        var list=DesktopPolicy.Switch(layouts,"Custom",new[]{13,7},"Landing",new[]{1,2});
        check(list.SequenceEqual(new[]{1,2}),"change layout without telemetry");
        list.Add(3);
        var restored=DesktopPolicy.Switch(layouts,"Landing",list,"Custom",Array.Empty<int>());
        check(restored.SequenceEqual(new[]{13,7})&&layouts["Landing"].Count==3,"preserve custom and edited layout");
        restored.Clear();
        check(layouts["Custom"].Count==2,"no shared layout lists");
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".log");
        try
        {
            check(new[]{"LIVE","PTU","EPTU"}.All(x=>LogReader.Paths().Any(p=>Path.GetFileName(Path.GetDirectoryName(p))==x)),"log channels");
            var reader=new LogReader();
            check(reader.Read(path).Count==0&&reader.State.Contains("Wartet"),"wait for saved path");
            File.WriteAllText(path,"old\n");
            check(LogReader.Resolve("",new[]{path})==path&&LogReader.Resolve(path+"2",new[]{path})==path+"2","automatic discovery and pinned branch");
            check(reader.Read(path).Count==0&&reader.State.Contains(path),"watch after game start");
            var config=OpsConfig.Parse(OpsConfig.Write(new OpsConfig{LogLesen=true,GameLog=path}));
            check(config.GameLog==path&&config.LogLesen,"saved log settings");
        }finally{File.Delete(path);}
        byte[] raw=Enumerable.Range(0,22050).SelectMany(i=>BitConverter.GetBytes((short)(8000*Math.Sin(i*.061)+6500*Math.Sin(i*.37)))).ToArray();
        var outputs=new List<byte[]>();
        for(int profile=0;profile<=4;profile++)
        {
            var v=new VoiceStudio{Profile=profile};
            var pcm=raw.ToArray();v.Process(pcm,22050);
            var replay=raw.ToArray();VoiceStudio.Parse(v.Json()).Process(replay,22050);
            check(pcm.SequenceEqual(replay)&&outputs.All(x=>!x.SequenceEqual(pcm)),"distinct PCM and saved replay "+profile);
            outputs.Add(pcm);
            v.Strength=0;pcm=raw.ToArray();v.Process(pcm,22050);
            check(pcm.SequenceEqual(raw),"zero mix bypass "+profile);
        }
    }
}
