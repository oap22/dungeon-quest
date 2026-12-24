using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    // QUEST_LOOK="outdir aldrenfilm PART FROM TO RATE": a careful player fights Aldren. Draws RATE pictures a second.
    // QUEST_LOOK="outdir aldren": one picture of each moment that matters.
    void AldrenLook(string folder,string save,string[] words)
    {
        mill=null;titleActive=false;paused=false;
        void Meet(int part)
        {
            var foe=Array.Find(PracticeRoom.Foes,f=>f.Id=="Mill:5");
            visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=0,Part=part-1},foe,new PracticeFight(null,false,false),null);
            clock=7;
        }
        void Play(float dt)
        {
            visit.Hero.ChangeHealth(9);
            var (move,swing,aim)=MillProof.Answer(visit.Shrine,visit.Hero);
            visit.Step(dt,move,false,attack:swing,aim:aim);
            clock+=dt;
        }
        void Save(string name){Render();frame.SavePng(Path.Combine(folder,name+".png"));}
        const float dt=1f/60;
        if(words.Length>0){
            Meet(int.Parse(words[0]));
            float from=float.Parse(words[1]),to=float.Parse(words[2]);
            int every=60/int.Parse(words[3]);
            for(int i=0;i<to*60;i++){
                Play(dt);
                if(visit.Shrine.Phase==Sanctuary.Move.Farewell)visit.Shrine.NextLine();
                if(i>=from*60 && i%every==0)Save($"film-{i:00000}");
            }
            return;
        }
        Shot("1-wait",1,s=>s.Phase==Sanctuary.Move.Rest);
        Shot("1-line",1,s=>s.Line is {Progress:>.8f});
        Shot("1-strike",1,s=>s.Phase==Sanctuary.Move.Reach && s.Line is {Progress:1});
        Shot("1-stuck",1,s=>s.Phase==Sanctuary.Move.Stuck,.3f);
        Shot("1-sweep",1,s=>s.Dust is {Progress:>.7f});
        Shot("1-caught",1,s=>s.Phase==Sanctuary.Move.Caught,.2f);
        Shot("1-break",1,s=>s.Phase==Sanctuary.Move.Break,.6f);
        Shot("2-crack",2,s=>s.Phase==Sanctuary.Move.Crack,1.4f);
        Shot("2-false",2,s=>s.Line is {Open:true,Progress:>.7f});
        Shot("2-pull",2,s=>s.Shadow is {Progress:>.7f});
        Shot("2-buried",2,s=>s.Phase==Sanctuary.Move.Buried,.2f);
        Shot("3-hold",3,s=>s.Phase==Sanctuary.Move.Hold,.3f);
        Shot("3-release",3,s=>s.Phase==Sanctuary.Move.Release,1.1f);
        Shot("4-quiet",3,s=>s.Phase==Sanctuary.Move.Quiet,.3f);
        void Shot(string name,int part,Func<Sanctuary,bool> when,float later=0)
        {
            Meet(part);
            for(int i=0;i<60*150 && !when(visit.Shrine);i++){
                if(visit.Shrine.Phase==Sanctuary.Move.Farewell)visit.Shrine.NextLine();
                Play(dt);
            }
            for(float t=0;t<later;t+=dt)Play(dt);
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {visit.Shrine.Phase} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            Save(name);
        }
    }
}
