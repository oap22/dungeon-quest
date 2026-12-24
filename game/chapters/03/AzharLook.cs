using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    /// <summary>A net for pictures: it always wants the same answers.</summary>
    sealed class Insists(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=new float[allowed.Length];
            foreach(int one in outputs)guess[one]=9;
            return guess;
        }
    }
    // QUEST_LOOK="outdir azhar PART RATE": a careful player dodges a cut through two doors, and the blade comes again. Draws RATE pictures a second.
    partial void AzharLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name=="Azhar");
        var plan=TombTrial.Plan;
        var brain=new Insists(plan.First(TombTrial.HeadTurn)+2,plan.First(TombTrial.HeadAgain)+1);
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=foe.Usual,Part=int.Parse(words[0])-1},foe,new PracticeFight(brain,false,false){Kind=foe.Net.Name},null);
        clock=7;
        const float dt=1f/60;
        int every=60/int.Parse(words[1]);
        // Play once to find the moment, then keep the pictures from just before the first blow until he is open again.
        var kept=new System.Collections.Generic.Queue<int>();
        var trial=(TombTrial)visit.Challenge;
        TombTrial.Mark cut=null;
        bool second=false;
        float after=0;
        for(int i=0;i<60*120 && after<1.6f;i++){
            visit.Hero.ChangeHealth(9);
            var act=Footwork.Careful(visit,trial);
            visit.Step(dt,act.Move,false,guard:act.Guard,aim:act.Aim);
            clock+=dt;
            if(trial.Cut!=null && trial.Cut!=cut){
                cut=trial.Cut;second=cut.Second;
                // Pictures of a first blow that hit are of no use.
                if(!second)while(kept.TryDequeue(out int old))File.Delete(Path.Combine(folder,$"film-{old:00000}.png"));
            }
            if(second && cut.Down)after+=dt;
            if(cut==null || i%every!=0)continue;
            Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));kept.Enqueue(i);
        }
    }
}
