using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Clin.FlightAssist;

// The trial never modifies an existing installation. Copy only referenced PCM
// tones and the nine supported cockpit recordings, never arbitrary clip paths.
internal static class TrialAudio
{
    internal static void Copy(string? tones,string? voices,string destination,IEnumerable<BoostStep> steps,Action<string> report)
    {
        void Transfer(string source,string relative,long min,long max,bool pcm=false)
        {
            try
            {
                string target=Path.Combine(destination,relative);
                if(File.Exists(target))return;
                var file=new FileInfo(source);
                if(!file.Exists||file.Length<min||file.Length>max||pcm&&file.Length%2!=0||file.LinkTarget!=null)
                {report("Datei fehlt oder ungültig · "+file.Name);return;}
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(source,target,false);
            }
            catch(Exception e){report(e.Message);}
        }
        if(tones!=null)
        foreach(var step in steps.Where(s=>s.Tone==3))
        {
            if(!Guid.TryParseExact(step.ClipId,"N",out var id))continue;
            string relative=Path.Combine("BoostTones",id.ToString("N")+".pcm");
            Transfer(Path.Combine(tones,relative),relative,440,88200,true);
        }
        if(voices==null)return;
        try
        {
            string sub=Path.Combine("VoicePacks","Aegis");
            var existing=FlightVoices.Discover(Path.Combine(destination,sub));
            foreach(var (key,file) in FlightVoices.Discover(Path.Combine(voices,sub)))
                if(!existing.ContainsKey(key))
                    Transfer(file,Path.Combine(sub,Path.GetFileName(file)),1,12*1024*1024);
        }
        catch(Exception e){report(e.Message);}
    }
}
