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
    }
}
