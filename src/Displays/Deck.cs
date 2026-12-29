using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Clin.FlightAssist;

// PC owns the mappings. A browser can request only one slot on its own device.
public sealed class Deck
{
    public sealed record Request(string Slot="",string Ticket="",bool Confirm=false);
    public sealed record View(string Ticket,string[] Slots,string Message,bool Ask=false);
    public static readonly Dictionary<string,string> Known=new(){
        ["gear+"]="v_deploy_landing_system",["gear-"]="v_retract_landing_system",
        ["vtol+"]="v_vtol_on",["vtol-"]="v_vtol_off",
        ["doors+"]="v_open_all_doors",["doors-"]="v_close_all_doors",
        ["shields+"]="v_power_set_shields_on",["shields-"]="v_power_set_shields_off",
        ["weapons+"]="v_power_set_weapons_on",["weapons-"]="v_power_set_weapons_off",
        ["engines+"]="v_power_set_thrusters_on",["engines-"]="v_power_set_thrusters_off",
        ["power+"]="v_power_set_on",["power-"]="v_power_set_off",
        ["lights+"]="v_lights_on",["lights-"]="v_lights_off",["atc+"]="v_atc_request"
    };
    public static readonly string[] Pools={"Weapons","Shields","Engines","Coolers","Radar"};
    public static bool Increment(string name,bool up)=>name.Length<=100&&
        Regex.IsMatch(name,@"^v_[a-z0-9_]+$")&&
        name.Split('_').Any(x=>x is "power" or "capacitor" or "allocation")&&
        name.Split('_').Any(x=>up?x is "inc" or "increase" or "up" or "add":x is "dec" or "decrease" or "down" or "remove")&&
        !name.Split('_').Any(x=>x is "toggle" or "max" or "min" or "reset" or "all" or "off" or "on" or "self" or "eject");
    public static bool Critical(string slot)=>slot is "doors+" or "gear-" or "weapons-" or "shields-" or "engines-" or "power-";
    readonly Dictionary<string,(string Token,long Start,string Ask)> tickets=new();
    readonly Dictionary<string,string> slots=new();
    long last=-1000;
    string context="";
    public void Clear(){tickets.Clear();context="";slots.Clear();}
    public void Revoke(string id)=>tickets.Remove(id);
    public void Configure(string session,string[] actions,Dictionary<string,string> bindings)
    {
        if(context==session)return;
        Clear();context=session;
        foreach(var pair in Known)if(actions.Contains(pair.Value))slots.Add(pair.Key,pair.Value);
        foreach(var pool in Pools)foreach(var sign in new[]{"+","-"}){
            string slot="pip"+pool+sign;
            if(bindings.TryGetValue(slot,out var name)&&actions.Contains(name)&&Increment(name,sign=="+"))slots.Add(slot,name);
        }
    }
    public View Accept(string device,Request req,long now,out string? action)
    {
        action=null;
        tickets.TryGetValue(device,out var ticket);
        View Issue(string msg,string ask=""){
            ticket=(Guid.NewGuid().ToString("N"),now,ask);
            tickets[device]=ticket;
            return new(ticket.Token,slots.Keys.ToArray(),msg,ask!="");
        }
        if(req.Slot==""){
            if(ticket.Token==null||now-ticket.Start>2000)return Issue("");
            return new(ticket.Token,slots.Keys.ToArray(),"");
        }
        if(ticket.Token==null||ticket.Token!=req.Ticket||now-ticket.Start>4000||
            req.Slot==null||!slots.TryGetValue(req.Slot,out var mapped))return Issue("Veraltet oder gesperrt");
        if(now-last<300)return Issue("Bitte kurz warten");
        if(Critical(req.Slot)){
            if(!req.Confirm)return Issue("Aktion bestätigen",req.Slot);
            if(ticket.Ask!=req.Slot||now-ticket.Start<350)return Issue("Bestätigung ungültig");
        }
        last=now;action=mapped;
        return Issue("");
    }
}
