using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    /// <summary>A net for pictures of Caelan: it always wants the same answers.</summary>
    sealed class CaelanWants(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=new float[allowed.Length];
            foreach(int one in outputs)guess[one]=9;
            return guess;
        }
    }
    // QUEST_LOOK="outdir caelan PART TURN CUT RATE [SKIP]": a careful player dodges, he turns on his heel, and they dodge again. TURN is 0 for a run and 1 for a swing.
    // CUT is 1 for the near cut and 2 for the far cut. Draws RATE pictures a second of one whole attack. SKIP leaves out the first attacks.
    partial void CaelanLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name=="Caelan");
        var plan=DinnerTrial.Plan;
        var brain=new CaelanWants(plan.First(DinnerTrial.HeadTurn)+int.Parse(words[1]),plan.First(DinnerTrial.HeadLead),plan.First(DinnerTrial.HeadHold),plan.First(DinnerTrial.HeadAgain)+int.Parse(words[2]));
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=foe.Usual,Part=int.Parse(words[0])-1},foe,new PracticeFight(brain,false,false){Kind=foe.Net.Name},null);
        clock=7;
        const float dt=1f/60;
        int every=60/int.Parse(words[3]),skip=words.Length>4?int.Parse(words[4]):0;
        var kept=new System.Collections.Generic.Queue<int>();
        var trial=(DinnerTrial)visit.Challenge;
        DinnerTrial.Mark last=null;
        bool turned=false,spoiled=false;
        float open=0;
        for(int i=0;i<60*120 && open<1.8f;i++){
            float hearts=visit.Hero.Hearts;
            // They walk to him only when he can be hit.
            var act=Footwork.Careful(visit,trial);
            visit.Step(dt,act.Move,false,attack:act.Attack && turned,guard:act.Guard,aim:act.Aim);
            clock+=dt;
            if(visit.Hero.Hearts<hearts-.01f)spoiled=true;
            visit.Hero.ChangeHealth(9);
            var now=trial.Stroke;
            if(now!=null && now!=last){last=now;turned|=now.Turned;}
            if(trial.Open && turned)open+=dt;
            bool rests=trial.Now==DinnerTrial.Turn.Rest;
            if(rests && last!=null || spoiled){
                // An attack without a turn, or one that hit, is of no use here.
                if(!turned || spoiled || skip>0){
                    if(turned && !spoiled)skip--;
                    while(kept.TryDequeue(out int old))File.Delete(Path.Combine(folder,$"film-{old:00000}.png"));
                    (turned,open)=(false,0);
                }
                if(rests){last=null;spoiled=false;}
            }
            if(last==null && trial.Now!=DinnerTrial.Turn.Near || i%every!=0 || spoiled)continue;
            Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));kept.Enqueue(i);
        }
    }
}
