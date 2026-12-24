using System;
using System.Collections.Generic;
using System.IO;

public partial class Room
{
    /// <summary>A net for pictures: it always wants the same answers.</summary>
    sealed class Follows(int first):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=new float[allowed.Length];
            foreach(int one in new[]{first,first+3,HeartTrial.Plan.First(HeartTrial.HeadAgain)+1})guess[one]=9;
            return guess;
        }
    }
    // QUEST_LOOK="outdir varkun PART RATE [SEED]": a careful player gets away from him, and he follows the warm steps. Draws RATE pictures a second.
    partial void VarkunLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        int part=int.Parse(words[0]),every=60/int.Parse(words[1]);
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name=="Varkun");
        var brain=new Follows(HeartTrial.Plan.First(HeartTrial.HeadTurn)+(part==1?0:part*2-1));
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=foe.Usual,Part=part-1},foe,new PracticeFight(brain,false,false){Kind=foe.Net.Name},null);
        visit.Progress.Deaths=words.Length>2?int.Parse(words[2]):0;
        clock=7;
        const float dt=1f/60;
        var kept=new Queue<int>();
        var trial=(HeartTrial)visit.Challenge;
        var before=HeartTrial.Turn.Wake;
        bool hurt=false;
        float longest=0;
        for(int i=0;i<60*120;i++){
            float hearts=visit.Hero.Hearts;
            var act=Footwork.Careful(visit,trial);
            visit.Step(dt,act.Move,false,attack:act.Attack,guard:act.Guard,aim:act.Aim);
            hurt|=visit.Hero.Hearts<hearts-.01f;
            visit.Hero.ChangeHealth(9);
            clock+=dt;
            if(trial.Now==HeartTrial.Turn.Follow)longest=WarmSteps.Length(trial.Steps);
            var now=trial.Now;
            if(now!=before && now is HeartTrial.Turn.Dive or HeartTrial.Turn.Bite or HeartTrial.Turn.Freeze){
                // Only the attack that leads to it is of use.
                while(kept.TryDequeue(out int old))File.Delete(Path.Combine(folder,$"film-{old:00000}.png"));
                hurt=false;
            }
            if(before==HeartTrial.Turn.Follow && now!=before && !hurt && longest>150)return;
            before=now;
            if(i%every!=0)continue;
            Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));kept.Enqueue(i);
        }
    }
}
