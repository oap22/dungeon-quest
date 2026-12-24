using System;
using System.IO;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    // QUEST_LOOK="outdir hollow": one picture of each moment that matters in the real fight.
    // QUEST_LOOK="outdir hollow PART FROM TO RATE": a careful player fights. Draws RATE pictures a second.
    partial void HollowLook(string folder,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name=="Old Hollow");
        void Meet(int part)
        {
            visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=1,Part=part-1},foe,new PracticeFight(null,false,false),null);
            clock=7;
        }
        const float dt=1f/60;
        void Play()
        {
            visit.Hero.ChangeHealth(9);
            var act=Footwork.Careful(visit,(IBossFight)visit.Challenge);
            visit.Step(dt,act.Move,false,attack:act.Attack,guard:act.Guard,aim:act.Aim);
            clock+=dt;
        }
        void Save(string name){Render();frame.SavePng(Path.Combine(folder,name+".png"));}
        if(words.Length>0){
            Meet(int.Parse(words[0]));
            float from=float.Parse(words[1]),to=float.Parse(words[2]);
            int every=60/int.Parse(words[3]);
            for(int i=0;i<to*60;i++){Play();if(i>=from*60 && i%every==0)Save($"film-{i:00000}");}
            return;
        }
        Shot("1-rest",1,t=>t.Now==HollowTrial.Turn.Rest);
        Shot("1-dust",1,t=>t.Loops.Any(l=>l.State==Stitch.Dust && l.Progress>.6f));
        Shot("1-stuck",1,t=>t.Stuck!=null);
        Shot("1-sweep",1,t=>t.Band is {Progress:>.6f} && !t.Sweeping);
        Shot("1-swept",1,t=>t.Sweeping,.25f);
        Shot("2-carve",2,t=>t.Now==HollowTrial.Turn.Carve && t.Shown>.4f);
        Shot("2-copy",2,t=>t.Copy?.Threat is {Progress:>.6f});
        Shot("2-open",2,t=>t.TrunkOpen,.2f);
        Shot("3-chips",3,t=>t.Chips.Any(c=>c.Progress>.6f));
        Shot("3-look",3,t=>t.Now==HollowTrial.Turn.Look,.8f);
        Shot("4-quiet",3,t=>!t.Alive,.5f);
        void Shot(string name,int part,Func<HollowTrial,bool> when,float later=0)
        {
            Meet(part);
            for(int i=0;i<60*200 && !when((HollowTrial)visit.Challenge);i++)Play();
            for(float t=0;t<later;t+=dt)Play();
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {((HollowTrial)visit.Challenge).Now} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            Save(name);
        }
    }
}
