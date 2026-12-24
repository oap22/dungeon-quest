using Godot;
using System;
using System.IO;

public partial class Room
{
    /// <param name="depth">0 the puddle, 1 the way in, 2 the likeness, 3 the hearts.</param>
    partial void Rehearse(int depth)
    {
        visit=depth<=0?Visit.AtPuddle(false):Visit.AtDepth(Math.Clamp(depth-1,0,2));
        visit.FillBottles();
        rehearsal=true;
    }

    // QUEST_LOOK="outdir belowfilm" keeps 15 pictures a second instead.
    // QUEST_LOOK="outdir below" plays the last fight and the ending with a simulated player and keeps a picture of each step.
    partial void LookBelow(string directory,bool film)
    {
        Directory.CreateDirectory(directory);
        void Snap(string id){Render();if(frame.SavePng(Path.Combine(directory,id+".png"))!=Error.Ok)throw new Exception(id);}
        void Snap2(string id)=>frame.SavePng(Path.Combine(directory,id+".png"));
        void Tick(int n,bool use=false)
        {
            for(int i=0;i<n;i++){
                clock+=1f/60;
                visit.Step(1f/60,default,use && i==0);
                AgeBelow(1f/60);
            }
        }
        if(film){
            visit=Visit.AtDepth(1,"saber","greatshield");
            var actor=new BelowProof(visit);
            for(int i=0;i<60*60 && visit.Under;i++){
                actor.Act();clock+=1f/60;AgeBelow(1f/60);
                if(i%4==0)Snap((i/4).ToString("D4"));
            }
            return;
        }
        visit=Visit.AtDepth(0,"saber","greatshield");
        for(int i=0;i<Below.Count;i++)visit.Progress.Toll[Below.Guardians[i]]=i;
        // Walk in, then meet every shape once.
        Tick(20);Snap("a-walk-0");
        for(int i=0;i<200;i++){visit.Step(1f/60,new(0,-1),false);clock+=1f/60;AgeBelow(1f/60);}
        Snap("a-walk-1");
        for(int turn=0;turn<3;turn++){
            var toll=visit.Progress.Toll;
            for(int i=0;i<Below.Count;i++)toll[Below.Guardians[i]]=turn==0?i:turn==1?(i<4?20+i:0):i==Below.Door || i==Below.Heat?50:i==Below.Lock?40:0;
            visit.Progress.Depth=0;visit.GoDown();
            var play=new BelowProof(visit);
            int shape=-1;bool late=false;
            for(int i=0;i<60*90 && visit.Deep.Now is Below.Part.Walk or Below.Part.Shapes;i++){
                play.Act();clock+=1f/60;AgeBelow(1f/60);
                if(visit.Deep.Shape!=shape){shape=visit.Deep.Shape;late=false;}
                if(shape>=0 && !late && visit.Deep.Blow is {} b && b.Time>(b.Kind==Blow.Form.Still?b.Warn+.4f:b.Warn*.7f)){late=true;Snap("b-shape-"+Below.Guardians[shape]);}
                if(visit.Deep.Blow is {False:true,Time:>.5f})Snap("b-open-fingers");
            }
        }
        int count=0;
        var proof=new BelowProof(Visit.AtDepth(1,"saber","greatshield"),(game,id)=>{});
        visit=proof.V;
        string last="";
        while(visit.Under && count++<60*400){
            proof.Act();clock+=1f/60;AgeBelow(1f/60);
            var deep=visit.Deep;
            if(deep==null)break;
            string id=deep.Now==Below.Part.Asleep?"e-asleep-"+(int)(deep.Time/1.5f):
                deep.Kneeling && deep.Kneel<2?(deep.Now==Below.Part.You?"c-knees":"d-knees-"+deep.Returned):
                deep.Held>1.2f?"d-hold-"+deep.Returned:
                deep.Blow is {Landed:false} b && b.Time>b.Warn*.7f?(deep.Now==Below.Part.You?"c-":"d-"+deep.Returned+"-")+b.Kind+(b.Grab?"-grab":deep.ByShape?"-shape":""):"";
            if(id!="" && id!=last && !File.Exists(Path.Combine(directory,id+".png"))){last=id;Snap(id);}
        }
        Tick(80);Snap("f-home");
        // Every menu page opens under the puddle, and the picture stays fast.
        visit=Visit.AtDepth(2);Tick(120);
        var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<40;i++)Render();
        GD.Print($"Under the puddle: {timer.Elapsed.TotalMilliseconds/40:F1} ms for each picture");
        saveRoot=Directory.CreateTempSubdirectory("below-").FullName;
        titleActive=false;rehearsal=true;
        Pause(true);
        foreach(var tab in Tabs){SelectPage(tab);Snap("p-"+tab);}
        paused=false;
        // The ending by the puddle, first the wrong ripple and then the right one.
        foreach(bool again in new[]{false,true}){
            var v=Visit.AtPuddle(again);
            visit=v;string p=again?"h-":"g-";
            Tick(30);Snap(p+"poured");
            Tick(1,true);
            if(again){
                for(int i=0;i<4;i++){Tick(60);Snap(p+"credits-"+i);}
                for(int i=0;i<60*22 && visit.Credits;i++)Tick(1);
                for(int i=0;i<16;i++){Tick(50);Snap(p+"last-"+i.ToString("D2"));if(visit.Line!="")Tick(1,true);}
            }else for(int i=0;i<9;i++){Tick(45);Snap(p+"ripple-"+i);}
            if(again){
                // The last frame of the story hands over to the title.
                for(int i=0;i<60*8 && !titleActive;i++)_Process(1f/60);
                if(!titleActive)throw new Exception("The story does not end at the title");
                Snap2("i-title");
            }
            if(!again){Snap(p+"wait");Tick(1,true);for(int i=0;i<4;i++){Tick(30);Snap(p+"down-"+i);}}
        }
    }
}
