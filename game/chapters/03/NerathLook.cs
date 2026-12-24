using System.Collections.Generic;
using System.IO;

public partial class Room
{
    /// <summary>A net for pictures: a short breath, then always the grasp.</summary>
    sealed class Grasps(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=new float[allowed.Length];
            foreach(int one in outputs)guess[one]=9;
            return guess;
        }
    }
    // QUEST_LOOK="outdir nerath PART RATE [TIMES]": a careful player waits through a held breath, and the arms close on that place. Draws RATE pictures a second.
    partial void NerathLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        var foe=System.Array.Find(PracticeRoom.Foes,f=>f.Name=="Nerath");
        var plan=DeepTrial.Plan;
        var brain=new Grasps(plan.First(DeepTrial.HeadTurn)+2,plan.First(DeepTrial.HeadHold),plan.First(DeepTrial.HeadGrasp)+1);
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=foe.Usual,Part=int.Parse(words[0])-1},foe,new PracticeFight(brain,false,false){Kind=foe.Net.Name},null);
        clock=7;
        const float dt=1f/60;
        int every=60/int.Parse(words[1]),times=words.Length>2?int.Parse(words[2]):1;
        var trial=(DeepTrial)visit.Challenge;
        float after=0;
        bool films=false,held=false;
        for(int i=0;i<60*120 && times>0;i++){
            visit.Hero.ChangeHealth(9);
            var act=Footwork.Careful(visit,trial);
            visit.Step(dt,act.Move,false,attack:act.Attack,guard:act.Guard,aim:act.Aim);
            clock+=dt;
            // From the moment when the chest fills until the arms have lain open for a while.
            bool now=trial.Now==DeepTrial.Turn.Held;
            if(now && !held){films=true;after=0;}
            held=now;
            if(films && trial.Now==DeepTrial.Turn.Out && (after+=dt)>1.5f){films=false;times--;}
            if(!films || i%every!=0)continue;
            Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));
        }
    }
}
