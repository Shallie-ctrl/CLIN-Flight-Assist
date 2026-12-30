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
        ["lights+"]="v_lights_on",["lights-"]="v_lights_off",["atc+"]="v_atc_request",
        ["ready+"]="v_flightready",["coupled+"]="v_ifcs_vector_decoupling_toggle",
        ["limit+"]="v_ifcs_speed_limiter_on",["limit-"]="v_ifcs_speed_limiter_off",
        ["safe+"]="v_ifcs_gsafe_on",["safe-"]="v_ifcs_gsafe_off",
        ["night+"]="v_light_amplification_on",["night-"]="v_light_amplification_off",
        ["transform+"]="v_transform_deploy",["transform-"]="v_transform_retract",
        ["lock+"]="v_lock_all_doors",["lock-"]="v_unlock_all_doors",
        ["portLock+"]="v_lock_all_ports",["portLock-"]="v_unlock_all_ports",
        ["doorToggle+"]="v_toggle_all_doorlocks",
        ["scanMode+"]="v_set_scan_mode",["flightMode+"]="v_set_flight_mode",
        ["ports+"]="v_toggle_all_portlocks",["dock+"]="v_toggle_docking_request",
        ["cargo+"]="v_atc_loading_area_request",["ping+"]="v_invoke_ping",["scan+"]="v_scanning_trigger_scan",
        ["scm+"]="v_master_mode_set_scm",["nav+"]="v_master_mode_set_nav",
        ["map+"]="v_starmap",
        ["facecam+"]="foip_viewownplayer",
        ["recenter+"]="headtrack_recenter_device",
        ["tracking+"]="headtrack_enabled",
        ["turret1+"]="v_enter_remote_turret_1",
        ["turret2+"]="v_enter_remote_turret_2",
        ["turret3+"]="v_enter_remote_turret_3",
        ["mine+"]="v_set_mining_mode",
        ["salvage+"]="v_set_salvage_mode",
        ["laser+"]="v_toggle_mining_laser_type",
        ["fracture+"]="v_salvage_focus_fracture",
        ["disintegrate+"]="v_salvage_focus_disintegrate"
    };
    public static readonly string[] Pools={"Weapons","Shields","Engines","Coolers","Radar","Quantum","LifeSupport","Gravity","Mining","Salvage"};
    public static bool Increment(string name,bool up)=>name.Length<=100&&
        Regex.IsMatch(name,@"^v_[a-z0-9_]+$")&&
        name.Split('_').Any(x=>x is "power" or "capacitor" or "allocation")&&
        name.Split('_').Any(x=>up?x is "inc" or "increase" or "up" or "add":x is "dec" or "decrease" or "down" or "remove")&&
        !name.Split('_').Any(x=>x is "toggle" or "max" or "min" or "reset" or "all" or "off" or "on" or "self" or "eject");
    public static bool Critical(string slot)=>slot is "doors+" or "gear-" or "weapons-" or "shields-" or "engines-" or "power-"
        or "ready+" or "lock-" or "portLock+" or "portLock-" or "doorToggle+" or "ports+" or "dock+" or "safe-" or "limit-" or "coupled+"
        or "transform+" or "transform-" or "scm+" or "nav+"
        or "map+" or "facecam+" or "recenter+" or "tracking+" or "turret1+" or "turret2+" or "turret3+" or "mine+" or "salvage+" or "laser+" or "fracture+" or "disintegrate+";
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
