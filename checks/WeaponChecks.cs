using System;
using System.Numerics;

static class WeaponChecks
{
    static void Check(bool ok,string label){if(!ok)throw new Exception("Weapon check: "+label);}
    static (StreetRun Hero,Inventory Gear,Foe Target) Setup(string weapon,float distance=40)
    {
        var hero=StreetRun.Dungeon();var gear=new Inventory();Array.Fill(gear.Slots,"");
        gear.Slots[Inventory.WeaponSlot]=weapon;
        var target=new Foe{Enemy=hero.Feet+new Vector2(distance,0),Life=12};
        hero.EnterEncounter(new Encounter{Foes=new[]{target},Boundary=Visit.FloorPoint},new Vector2(120,140),0);
        target.Enemy=hero.Feet+new Vector2(distance,0);
        return(hero,gear,target);
    }
    static void Tick(StreetRun h,Inventory g,int count,bool specialHeld)
    {h.SpecialHeld=specialHeld;for(int i=0;i<count;i++)h.Step(Vector2.Zero,false,1f/60,g);}

    internal static void Run()
    {
        Check(WeaponCombat.All.Count==16,"profile roster");
        foreach(var profile in WeaponCombat.All)
        {
            Check(Inventory.TwoHanded(profile.Id)==(profile.Hands==2),"hand assignment "+profile.Id);
            Check(WeaponCombat.Damage(profile.Id,3)>WeaponCombat.Damage(profile.Id,0),"upgrade damage "+profile.Id);
        }
        foreach(string id in new[]{"trident","crescent","winter","starfall"})
        {
            var(h,g,target)=Setup(id,id is "crescent" or "winter"?50:60);
            Check(h.Special(g),"charge starts "+id);
            int hold=(int)Math.Ceiling(WeaponCombat.For(id).ChargeSeconds*60);
            Tick(h,g,hold,true);Check(h.SpecialProgress>.98f&&target.Life==12,"charge fills without firing "+id);
            Tick(h,g,1,false);Check(target.Life<12,"release hits "+id);
        }
        foreach(string id in new[]{"saber","rapier","thornlash","maul","fang","sting","dawnbringer"})
        {
            float dist=id=="thornlash"?55:id=="fang"?30:id=="saber"?25:30;
            var(h,g,target)=Setup(id,dist);
            if(id=="maul"){h.RegisterWeaponHit(id);h.RegisterWeaponHit(id);}
            if(id=="dawnbringer"){h.RegisterWeaponHit(id);h.RegisterWeaponHit(id);}
            Check(h.Special(g),"tap starts "+id);
            Tick(h,g,1,false);
            if(id=="rapier")
            {
                float hearts=h.Hearts;
                float before=target.Life;
                h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,1);
                Check(h.Hearts==hearts&&target.Life<before,"riposte counter");
            }
            else if(id=="sting")Check(target.Poison==1,"poison stacks");
            else Check(target.Life<12,"signature damage "+id);
        }
        // The Briar Blade: nothing on the first swing, a thorn on the second, and it flies past the blade's reach.
        var (bh,bg,bt)=Setup("briar",110);
        for(int swing=1;swing<=4;swing++){
            float before=bt.Life;
            bh.Swing(bg);
            Check(bh.Fight.Thorns.Count==(swing%2==0?1:0),"thorn on swing "+swing);
            Tick(bh,bg,45,false);
            Check(bt.Life<before==(swing%2==0),"thorn wound on swing "+swing);
            bt.Enemy=bh.Feet+new Vector2(110,0);
        }
        var (fh,fg,ft)=Setup("briar",190);
        fh.Fight.Pattern=(_,_,_)=>{}; // This foe stands still.
        fh.Swing(fg);Tick(fh,fg,40,false);fh.Swing(fg);Tick(fh,fg,90,false);
        Check(ft.Life==12 && fh.Fight.Thorns.Count==0,"a thorn has a limit");
        var (gh,gg,gt)=Setup("briar",80);
        gh.Fight.SignatureAllowed=_=>false;gh.Fight.Pattern=(_,_,_)=>{};
        gh.Swing(gg);Tick(gh,gg,40,false);gh.Swing(gg);Tick(gh,gg,40,false);
        Check(gt.Life==12,"a guarded foe stops the thorn");
        var boss=Setup("sting",20);boss.Target.Life=12;
        boss.Hero.Swing(boss.Gear);
        for(int i=0;i<5;i++)boss.Hero.Step(Vector2.Zero,false,1f/60,boss.Gear);
        Check(boss.Target.Poison>0,"normal sting builds poison");
        var gated=Setup("dawnbringer",25);gated.Hero.Fight.SignatureAllowed=_=>false;
        gated.Hero.RegisterWeaponHit("dawnbringer");Check(gated.Hero.Special(gated.Gear),"gated action starts");Tick(gated.Hero,gated.Gear,1,false);
        Check(gated.Target.Life==12,"guardian callback blocks signature damage");
        Console.WriteLine("PASS weapon profiles, charges, signature effects, poison, riposte and upgrades");
    }
}
