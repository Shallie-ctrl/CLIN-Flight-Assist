using Clin.FlightAssist;
using System.Runtime.InteropServices;

internal static class PipPadTests
{
    internal static void Run(Action<bool,string> check)
    {
        var pad=new PipPad();
        int calls=0;
        bool Send(PipPad.Button b){calls++;return true;}
        PipPad.Reply Tap(string slot,string t,long at,string? session="A")=>pad.Handle("ipad",new(slot,t),session,at,Send);
        string Token(long at)=>Tap("","",at).Ticket;
        check(Token(100)==""&&calls==0,"pips paired device cannot send by default");
        pad.Permit("ipad",true);
        pad.Permit("phone",true);
        string ticket=Token(100);
        check(ticket!=""&&calls==0,"pips polling sends nothing");
        check(!pad.Handle("phone",new("weapons+",ticket),"A",150,Send).Sent&&calls==0,"pips device bound");
        foreach(string value in new[]{"Alt+F4","weapons++","weapons+\n","power-","reset","coolers+","radar+","shields+;engines-"})
            check(!Tap(value,ticket,200).Sent&&calls==0,"invalid pip slot "+value.Trim());
        check(Tap("weapons+",ticket,300).Sent&&calls==1,"one tap single press");
        check(!Tap("weapons+",ticket,500).Sent&&calls==1,"pips replay blocked");
        check(!Tap("engines-",Token(500),3000).Sent&&calls==1,"stale pip discarded");
        check(!Tap("shields+",Token(3050),3060,"B").Sent,"ship change");
        check(!Tap("shields+",Token(3100),3200,null).Sent,"offline or menu");
        ticket=Token(3400);pad.Permit("ipad",false);pad.Permit("ipad",true);
        check(!Tap("weapons+",ticket,3500).Sent&&calls==1,"revoking invalidates ticket");
        check(Tap("shields+",Token(3600),3610).Sent&&!Tap("shields+",Token(3630),3640).Sent&&calls==2,"no burst or queued repeats");
        var fail=pad.Handle("ipad",new("shields-",Token(3800)),"A",3810,b=>false);
        check(!fail.Sent&&fail.Ticket=="","no false confirmation");
        pad.Reset();check(!pad.Permitted("phone")&&!pad.Permitted("ipad"),"all off");
        check(Marshal.SizeOf<PipKeyboard.Input64>()==40&&Marshal.OffsetOf<PipKeyboard.Input64>("Scan")==10&&
            Marshal.OffsetOf<PipKeyboard.Input64>("Flags")==12,"Win64 keyboard input layout");
        int at=5000;
        pad.Permit("ipad",true);
        foreach(var (stem,code) in new[]{("weapons",63),("engines",64),("shields",65)})
        foreach(var sign in new[]{"-","+"}){
            var slot=stem+sign;
            var expected=sign=="-"?new[]{56,code,-code,-56}:new[]{code,-code};
            int batches=0;
            var result=pad.Handle("ipad",new(slot,Token(at)),"A",at++,b=>PipKeyboard.Submit(b,()=>true,k=>false,arr=>{
                batches++;
                check(arr.All(x=>x.Type==1&&x.Flags is 8 or 10)&&
                      arr.Select(x=>x.Flags==8?(int)x.Scan:-x.Scan).SequenceEqual(expected),"key chord "+slot);
                return (uint)arr.Length;
            }));
            check(result.Sent&&batches==1&&result.Message.Contains("F"+(code-58)),"exactly one batch "+slot);
            at+=250;
        }
        string old=Token(6000),updated=Token(7500);
        check(old!=updated&&Tap("engines-",old,7600).Sent,"touch crosses status refresh");
        check(!Tap("engines-",updated,7950).Sent,"refresh cannot duplicate a touch");
        old=Token(8000);updated=Token(9400);
        check(!Tap("engines+",old,10250).Sent&&Tap("engines+",updated,10260).Sent,"old token still expires");
        foreach(int vk in new[]{16,17,18,91,92,116,117,118})
            check(!PipKeyboard.Submit(PipPad.Button.ShieldsUp,()=>true,k=>k==vk,_=>throw new Exception()),"held key "+vk);
        check(!PipKeyboard.Submit(PipPad.Button.ShieldsUp,()=>false,k=>false,_=>throw new Exception()),"foreground changed");
        for(uint n=0;n<4;n++){
            int sends=0;
            bool ok=PipKeyboard.Submit(PipPad.Button.EnginesDown,()=>true,k=>false,events=>{
                if(++sends==1)return n;
                check(events.All(x=>x.Flags==10)&&events.Length==Math.Min(n,4-n),"partial input release only "+n);
                return (uint)events.Length;
            });
            check(!ok&&sends==(n==0?1:2),"partial input no retry "+n);
        }
        check(!DisplayFeed.Html.Contains("🔒")&&DisplayFeed.Html.Contains("Pips im Spiel"),"Pip display help available");
    }
}
