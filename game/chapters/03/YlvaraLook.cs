using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    // QUEST_LOOK="outdir ylvara PART ANSWER RATE": a careful player dodges her hand, and it slides on. ANSWER is 1 for straight and 2 for a curl. Draws RATE pictures a second.
    partial void YlvaraLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name=="Ylvara");
        var plan=LakeTrial.Plan;
        int part=int.Parse(words[0]);
        var brain=new Insists(plan.First(LakeTrial.HeadTurn)+(part==3?3:0),plan.First(LakeTrial.HeadAfter)+int.Parse(words[1]));
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=foe.Usual,Part=part-1},foe,new PracticeFight(brain,false,false){Kind=foe.Net.Name},null);
        clock=7;
        const float dt=1f/60;
        int every=60/int.Parse(words[2]);
        // Keep the pictures from just before the blow that missed until her opening ends.
        var kept=new System.Collections.Generic.Queue<int>();
        var trial=(LakeTrial)visit.Challenge;
        bool slid=false;
        float after=0;
        for(int i=0;i<60*120 && after<2.4f;i++){
            visit.Hero.ChangeHealth(9);
            var act=Footwork.Careful(visit,trial);
            visit.Step(dt,act.Move,false,attack:act.Attack,guard:act.Guard,aim:act.Aim);
            clock+=dt;
            slid|=trial.Slide!=null;
            if(trial.Slide is {Down:true} || slid && trial.Slide==null)after+=dt;
            if(i%every!=0)continue;
            Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));kept.Enqueue(i);
            // Four seconds before the slide are enough.
            while(!slid && kept.Count>4*60/every)File.Delete(Path.Combine(folder,$"film-{kept.Dequeue():00000}.png"));
        }
    }
}
