using System;
using System.Collections.Generic;
using System.IO;

public partial class Room
{
    /// <summary>A net for pictures: it always wants the same answers.</summary>
    sealed class KingInsists(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=new float[allowed.Length];
            foreach(int one in outputs)guess[one]=9;
            return guess;
        }
    }
    // QUEST_LOOK="outdir auren PART STROKES RATE": a careful player leaves the hand of light, and Auren takes it back. Draws RATE pictures a second,
    // from the light that misses until he shuts his robe again.
    partial void AurenLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name=="Auren");
        var plan=MemoryTrial.Plan;
        var brain=new KingInsists(plan.First(MemoryTrial.HeadTurn)+1,plan.First(MemoryTrial.HeadLead),plan.First(MemoryTrial.HeadAgain)+int.Parse(words[1]));
        const float dt=1f/60;
        int every=60/int.Parse(words[2]),carry=Visit.CarryLimit;
        // The Hush would hide the player.
        Visit.CarryLimit=0;
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=foe.Usual,Part=int.Parse(words[0])-1},foe,new PracticeFight(brain,false,false){Kind=foe.Net.Name},null);
        clock=7;
        var trial=(MemoryTrial)visit.Challenge;
        var kept=new Queue<string>();
        bool swung=false;
        float after=0;
        for(int i=0;i<60*240 && after<3.4f;i++){
            visit.Hero.ChangeHealth(9);
            var act=Footwork.Careful(visit,trial);
            // The player waits in the room until the light has swung. Then they strike.
            visit.Step(dt,act.Move,visit.Line!="",attack:act.Attack && swung,guard:act.Guard,aim:act.Aim);
            clock+=dt;
            // A light that went down the room shows both sides of the line.
            swung|=trial.Marks.Exists(m=>m.Kind==MemoryTrial.What.Back && m.Way.Y>.4f);
            bool strikes=trial.Now==MemoryTrial.Turn.Strike && (swung || !trial.Marks.Exists(m=>m.Kind==MemoryTrial.What.Back));
            if(swung && !strikes)after+=dt;
            if(!swung && !strikes){while(kept.TryDequeue(out var old))File.Delete(old);continue;}
            if(i%every!=0)continue;
            var file=Path.Combine(folder,$"film-{i:00000}.png");
            Render();frame.SavePng(file);kept.Enqueue(file);
        }
        Visit.CarryLimit=carry;
    }
}
