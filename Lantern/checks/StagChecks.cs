using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// The stag must keep moving and must not hang on a pillar, wherever the hero stands.
internal static class StagChecks
{
    internal static void Run()
    {
        var spots=new List<Vector2>{new(240,200),new(60,150),new(420,150)};
        // Hiding just behind a pillar was the easy way to win.
        foreach(var pillar in Sanctuary.Pillars)foreach(int side in new[]{-1,1})spots.Add(pillar+new Vector2(side*24,6));
        int repeats=0,crashes=0;
        float stunned=0,total=0,shortest=float.MaxValue;
        foreach(float life in new[]{8f,4f})foreach(var spot in spots){
            var room=new Encounter{Foes=Array.Empty<Foe>()};
            var hero=new StreetRun();
            var shrine=new Sanctuary(room,false);
            shrine.Stag.Life=life;
            hero.EnterEncounter(room,spot,0);
            var gear=new Inventory{Slots=new string[Inventory.SlotCount]};
            float walked=0;
            var last=shrine.Stag.Enemy;
            var crashAt=new Vector2(-999);
            float strayed=999;
            var before=shrine.Phase;
            for(int i=0;i<60*45;i++){
                hero.ChangeHealth(3);
                room.Pattern(hero,gear,1f/60);
                room.Shot=null;
                var at=shrine.Stag.Enemy;
                walked+=Vector2.Distance(at,last);
                last=at;
                if(Encounter.Inside(at)!=at)throw new Exception("Stag left the floor at "+at);
                strayed=Math.Max(strayed,Vector2.Distance(at,crashAt));
                if(shrine.Phase==Sanctuary.Move.Stunned){
                    stunned+=1f/60;
                    if(before!=Sanctuary.Move.Stunned){
                        crashes++;
                        if(strayed<40)repeats++;
                        crashAt=at;strayed=0;
                    }
                }
                before=shrine.Phase;
                total+=1f/60;
            }
            shortest=Math.Min(shortest,walked/45);
        }
        Console.WriteLine($"stag: {crashes} crashes, {repeats} on the spot, stunned {stunned/total:P0}, slowest {shortest:F0} px/s");
        if(repeats>0)throw new Exception("The stag crashes again without moving away");
        if(stunned/total>.2f)throw new Exception("The stag is stunned too long");
        if(shortest<30)throw new Exception("The stag stands still too long");
        Console.WriteLine("PASS the stag keeps moving and leaves each pillar");
        Body();
    }

    // The sword counts against the body as it is drawn, and only while the stag is open.
    static void Body()
    {
        (float Life,bool Glanced) Swing(Vector2 from,int facing,bool open)
        {
            var room=new Encounter{Foes=Array.Empty<Foe>()};
            var hero=new StreetRun();
            var shrine=new Sanctuary(room,false);
            var gear=new Inventory{Slots=new string[Inventory.SlotCount]};
            gear.Slots[Inventory.WeaponSlot]="rusty-sword";
            hero.EnterEncounter(room,new(240,215),6);
            for(int i=0;i<6000 && shrine.Phase!=(open?Sanctuary.Move.Recover:Sanctuary.Move.Scrape);i++){
                hero.ChangeHealth(3);room.Pattern(hero,gear,1f/60);room.Shot=null;
            }
            if(shrine.Vulnerable!=open)throw new Exception("no "+(open?"opening":"guard"));
            // Clear floor on every side, away from pillars and walls.
            shrine.Stag.Enemy=new(240,150);
            room.PushTime=0;
            hero.EnterEncounter(room,shrine.Stag.Enemy+from,facing);
            float before=shrine.Stag.Life;
            bool glanced=false;
            hero.Swing(gear);
            for(int i=0;i<30;i++){hero.Step(Vector2.Zero,false,1f/60,gear);glanced|=shrine.Glance>0;}
            return (before-shrine.Stag.Life,glanced);
        }
        // East of the neck, west of the tail, in front and behind.
        foreach(var (from,facing) in new[]{(new Vector2(62,0),4),(new Vector2(-62,0),0),(new Vector2(0,36),6),(new Vector2(0,-46),2)}){
            if(Swing(from,facing,true) is not {Life:.5f,Glanced:false})throw new Exception("A clear hit missed from "+from);
            if(Swing(from,facing,false) is not {Life:0,Glanced:true})throw new Exception("No sign of a blocked hit from "+from);
        }
        foreach(var (from,facing) in new[]{(new Vector2(84,0),4),(new Vector2(0,60),6),(new Vector2(62,0),0)})
            if(Swing(from,facing,true).Life!=0)throw new Exception("A swing at the air counted from "+from);
        // Walking west into a standing stag stops at its neck. Before, only its middle was solid.
        var arena=new Encounter{Foes=Array.Empty<Foe>()};
        var walker=new StreetRun();
        var stag=new Sanctuary(arena,false);
        var bare=new Inventory{Slots=new string[Inventory.SlotCount]};
        walker.EnterEncounter(arena,stag.Stag.Enemy+new Vector2(75,0),4);
        for(int i=0;i<90;i++)walker.Step(-Vector2.UnitX,false,1f/60,bare);
        if(stag.Phase!=Sanctuary.Move.Bound || Vector2.Distance(walker.Feet,stag.Flank(walker.Feet)) is <3 or >9)
            throw new Exception("The body is not solid: "+walker.Feet+" "+stag.Stag.Enemy);
        Console.WriteLine("PASS the sword hits the stag's body from four sides, glances off its guard and the body is solid");
    }
}
