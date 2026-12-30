using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;
public record JournalRow(DateTimeOffset Zeit,string Bereich,string Eintrag,string Mission,string Quelle,decimal? Wert=null);
public class LogReader
{
    string path="",partial="";
    long offset;
    DateTime birth;
    byte[] anchor=Array.Empty<byte>();
    public string State="Aus";
    public static bool Granted(string line)=>line.Contains("[Notice] <SHUDEvent_OnNotification> Added notification \"Hangaranfrage genehmigt: \" [",StringComparison.Ordinal)
        &&line.Contains("] to queue.");
    public static string[] Paths()
    {
        var roots=new List<string>{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Roberts Space Industries","StarCitizen")};
        if(OperatingSystem.IsWindows())
            foreach(var d in DriveInfo.GetDrives().Where(d=>d.DriveType==DriveType.Fixed))
                foreach(string sub in new[]{"Roberts Space Industries","Program Files/Roberts Space Industries","Games/Roberts Space Industries","Games",""})
                    roots.Add(Path.Combine(d.Name,sub,"StarCitizen"));
        return new[]{"LIVE","PTU","EPTU"}.SelectMany(v=>roots.Select(root=>Path.GetFullPath(Path.Combine(root,v,"Game.log")))).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }
    public static string Resolve(string selected,IEnumerable<string> paths)
    {
        if(selected!="")return selected;
        return paths.Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()??"";
    }
    public List<DateTimeOffset> Read(string file,Action<ShipChannelNotice>? channel=null)
    {
        var result=new List<DateTimeOffset>();
        try
        {
            if(file=="")file=path!=""&&File.Exists(path)?path:Resolve("",Paths());
            if(file==""){State="Nicht gefunden · automatische Suche";return result;}
            if(!Local(file,".log"))throw new IOException("Lokale Logdatei auswählen");
            if(!File.Exists(file)){State="Wartet auf Spielstart · "+file;return result;}
            using var stream=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
            var created=File.GetCreationTimeUtc(file);
            if(file!=path){offset=stream.Length;partial="";path=file;}
            else
            {
                bool reset=OperatingSystem.IsWindows()&&created!=birth||stream.Length<offset;
                if(!reset&&anchor.Length>0)
                {
                    stream.Position=offset-anchor.Length;
                    var check=new byte[anchor.Length];stream.ReadExactly(check);
                    reset=!check.SequenceEqual(anchor);
                }
                if(reset){offset=0;partial="";}
            }
            birth=created;
            stream.Position=offset;
            using var reader=new BinaryReader(stream,Encoding.UTF8,true);
            var data=reader.ReadBytes((int)Math.Min(262144,Math.Max(0,stream.Length-offset)));
            offset+=data.Length;
            stream.Position=Math.Max(0,offset-64);
            anchor=reader.ReadBytes((int)Math.Min(64,offset));
            var lines=(partial+Encoding.Latin1.GetString(data)).Split('\n');
            partial=lines[^1].Length<32768?lines[^1]:"";
            foreach(var line in lines.SkipLast(1))
            {
                if(channel!=null&&ShipChannelNotice.TryParse(line,out var notice))channel(notice);
                if(Granted(line)&&line.StartsWith('<')&&line.IndexOf('>') is >1 and <50&&DateTimeOffset.TryParse(line[1..line.IndexOf('>')],CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal,out var stamp))result.Add(stamp);
            }
            State="Aktiv · "+file;
        }
        catch(Exception e){State="Log · "+e.Message;}
        return result;
    }
    public static bool Local(string path,string extension)=>Path.IsPathFullyQualified(path)&&!path.StartsWith(@"\\")&&!path.StartsWith("//")&&Path.GetExtension(path).Equals(extension,StringComparison.OrdinalIgnoreCase);
}
public class Travel
{
    private double? previousEta,previousKm,firstKm;
    private double start;
    private bool moving,seen,full;
    private readonly HashSet<string> spoken=new();
    public string View="";
    public double? Eta=>moving?previousEta:null;
    public double? Km=>moving?previousKm:null;
    public double? Progress=>moving&&full&&firstKm>0&&previousKm.HasValue?Math.Clamp(1-previousKm.Value/firstKm.Value,0,1):null;
    public double? Elapsed(double now)=>moving&&full?Math.Max(0,now-start):null;
    public static string Duration(double value)=>TimeSpan.FromSeconds(Math.Round(value)).ToString(@"hh\:mm\:ss");
    static string Seconds(double value)=>((int)Math.Ceiling(value)).ToString(System.Globalization.CultureInfo.InvariantCulture);
    public static string Words(double value)
    {
        int seconds=(int)Math.Round(value);
        return (seconds>=60?seconds/60+(seconds/60==1?" Minute ":" Minuten "):"")+(seconds%60)+(seconds%60==1?" Sekunde":" Sekunden");
    }
    public void Feed(int state,double? eta,double? metres,double now,OpsConfig c,Action<string,string> say)
    {
        if(eta is not (>=0 and <86400))eta=null;
        double? km=metres is >=0 and <1e17?metres/1000:null;
        if(state==0){moving=seen=false;View="";return;}
        if(state!=4)
        {
            if(moving)
            {
                View=(full?"Flugzeit ":"Beobachtet ")+Duration(now-start)+" · "+(previousEta<=2?"Planzeit erreicht":"Ende unbestätigt");
                if(!c.FlugzeitAnzeigen)View="";
                if(c.QuantumZeitansagen&&c.FlugzeitAnsagen&&full)say("Flugzeit",Seconds(now-start));
            }
            moving=false;seen=true;return;
        }
        if(!moving){start=now;full=seen;moving=true;spoken.Clear();previousEta=previousKm=firstKm=null;}
        firstKm??=km;
        void Cross(double? before,double? current,string levels,string key)
        {
            if(before==null||current==null)return;
            var hits=OpsConfig.Levels(levels).Where(t=>before>t&&current<=t&&spoken.Add(key+t)).ToArray();
            if(hits.Length>0)say(key,key=="Restzeit"?Seconds(current.Value):$"{current:N0} Kilometer");
        }
        if(c.QuantumZeitansagen)
        {
            if(eta is >0&&(!full||now-start<=6)&&(full?c.DauerAnsagen:c.RestzeitAnsagen)&&spoken.Add("start"))
                say(full?"Reisedauer":"Restzeit",Seconds(eta.Value));
            if(c.RestzeitAnsagen)Cross(previousEta,eta,c.Sekunden,"Restzeit");
        }
        if(c.EntfernungAnsagen)Cross(previousKm,km,c.Kilometer,"Distanz");
        View="Quantum"+(c.RestzeitAnzeigen&&eta is double t?"   ·   Rest "+Duration(t):"")+
            (c.ETAAnzeigen&&eta is double seconds?$"   ·   ETA {DateTime.Now.AddSeconds(seconds):HH:mm:ss}":"")+
            (c.KilometerAnzeigen&&km!=null?$"   ·   {km:N0} km":"")+(c.FortschrittAnzeigen&&firstKm>0&&km!=null?$"   ·   {Math.Clamp(1-km.Value/firstKm.Value,0,1):P0}":"")+
            (c.FlugzeitAnzeigen?"   ·   "+(full?"Flugzeit ":"Beobachtet ")+Duration(now-start):"");
        previousEta=eta;previousKm=km;
    }
}
public class MonitorData
{
    public Travel Trip=new();
    public BalanceTracker Money=new();
    public string Mission="",Door="",Title="",Destination="";
    public Action<Announcement> SpeakBooking=_=>{};
    public Action<string,string> Say=(_,_)=>{};
    public Action<JournalRow> Add=_=>{};
    private int open,locked;
    private double? warned,remaining;
    private string? lastMission;
    public void Feed(TelemetryStreamResponse f,Snapshot snap,double now,OpsConfig c,bool includeMoney=true)
    {
        var a=f.Actor?.State;var v=f.Vehicle?.State;var q=v?.QuantumTravel;
        var d=a?.TrackedContract?.Details;
        Destination=c.Quantum&&c.ZielAnzeigen&&snap.Flight.Data?.Pilot==true?q?.Destination?.DisplayName??"":"";
        if(c.Quantum&&snap.Flight.Data?.Pilot==true)
            Trip.Feed((int?)q?.State??0,q?.HasEtaSeconds==true?q.EtaSeconds:null,q?.HasRemainingDistanceM==true?q.RemainingDistanceM:null,now,c,Say);
        Door="";
        if(c.Türen&&snap.Flight.Data?.Pilot==true&&snap.Hull.Türen!=Capability.Nein)
        {
            string door=snap.Doors switch{1=>"offen",2=>"geschlossen",_=>"—"};
            string bolt=snap.Lock switch{1=>"entriegelt",2=>"verriegelt",_=>"—"};
            Door="Türen gesamt · "+door+" / "+bolt;
            if(c.Türwechsel&&open!=0&&snap.Doors!=0&&open!=snap.Doors)Say("Türen",door);
            if(c.Schlosswechsel&&locked!=0&&snap.Lock!=0&&locked!=snap.Lock)Say("Schloss",bolt);
            open=snap.Doors;locked=snap.Lock;
            if(open==1&&c.Türwarnung&&snap.Hull.Türwarnung&&!snap.Flight.Landed&&(snap.Flight.Speed>snap.Hull.Türtempo||snap.Flight.Data.Quantum==3))
            {
                if(warned==null||c.WiederholenSek>0&&now-warned>=c.WiederholenSek){Say("Türwarnung","");warned=now;}
            }
            else warned=null;
        }
        if(c.Missionen)
        {
            Title=d?.Title??"";
            string text=d==null?"":$"{Title} · {d.GiverName} · {d.CurrentObjective?.Text} ({d.ObjectivesCompleted}/{d.ObjectivesTotal})";
            if(lastMission!=text)
            {
                if(text!="")
                {
                    Add(new(DateTimeOffset.Now,"Mission",text,Title,"SDK"));
                    if(lastMission!=null&&c.Missionswechsel)Say("Mission",Title);
                }
                lastMission=text;remaining=null;
            }
            Mission=text;
            if(d?.HasEndsAtUnixMs==true)
            {
                double left=(d.EndsAtUnixMs-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())/1000d;
                if(left is >0 and <31536000)
                {
                    Mission+=" · "+TimeSpan.FromSeconds((int)left);
                    if(c.FristAnsagen&&OpsConfig.Levels(c.FristenSek).Any(t=>remaining>t&&left<=t))Say("Frist",Travel.Words(left));
                    remaining=left;
                }
            }
        }
        if(includeMoney&&c.Finanzen&&a!=null)
        {
            var change=Money.Feed(a.PlayerName,a.UecBalance,now,DateTimeOffset.Now,"",Title);
            if(change!=null)
            {
                Add(new(change.When,"Finanzen","Grund unbekannt",Title,"SDK",change.Delta));
                if(BalanceSpeech.BookingCall(change,c) is {} call)SpeakBooking(call);
            }
        }
    }
}
