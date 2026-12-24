using System;
using System.Collections.Generic;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir hollow" draws Old Hollow's three parts without the fight.
public partial class Room
{
    partial void HollowLook(string folder,string save)
    {
        V body=new(240,84),rest=branchRest;
        HollowLoop[] Seam(float progress,params (int Index,Stitch State)[] special)
        {
            var loops=new List<HollowLoop>();
            for(int i=0;i<9;i++){
                var state=Stitch.Sewn;
                foreach(var one in special)if(one.Index==i)state=one.State;
                loops.Add(new(HollowSeam.At((i+.5f)/9),state,progress));
            }
            return loops.ToArray();
        }
        void Scene(string name,V hero,Action draw)
        {
            visit=Visit.Peek(save,"grove/8",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;staged=draw;
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<20;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/20:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        var other=new StreetRun();
        V At(int i)=>HollowSeam.At((i+.5f)/9);
        Scene("1-dust",new(300,196),()=>OldHollow(body,new Pose(3),0,.05f,Seam(.6f,(6,Stitch.Dust)),At(5),34,rest,0));
        Scene("1-swept",new(300,196),()=>OldHollow(body,new Pose(11),0,.05f,Seam(.6f),At(1),18,new(206,178),1));
        Scene("1-stuck",new(330,176),()=>OldHollow(body,new Pose(5),0,.1f,Seam(.3f,(6,Stitch.Stuck),(2,Stitch.Cut)),At(6),-6,rest,0));
        Scene("1-sweep",new(200,186),()=>{AldrenSwath(60,240,1,.7f);OldHollow(body,new Pose(10),0,.1f,Seam(.3f,(2,Stitch.Cut)),At(7),20,new(96,176),-1);});
        Scene("2-carves",new(250,204),()=>OldHollow(body,new Pose(2),1,.3f,Seam(.3f,(2,Stitch.Cut),(6,Stitch.Cut),(4,Stitch.Cut)),At(8),30,rest,0,inside:()=>HollowCopy(other,visit.Gear,new(236,80),2)));
        Scene("2-copy",new(286,196),()=>{HollowChips(new(170,196),26,.6f);OldHollow(body,new Pose(2),1,.35f,Seam(.3f,(2,Stitch.Cut),(6,Stitch.Cut),(4,Stitch.Cut)),At(8),30,rest,0);HollowCopy(visit.Hero,visit.Gear,new(226,186),1);});
        Scene("3-none",new(286,196),()=>{OldHollow(body,new Pose(9),1,.55f,Seam(.45f,(1,Stitch.Cut),(2,Stitch.Cut),(6,Stitch.Cut),(4,Stitch.Cut),(5,Stitch.Cut),(8,Stitch.Rise)),At(8),10,rest,0);HollowCopy(visit.Hero,visit.Gear,new(200,190),0);});
        Scene("4-beaten",new(250,204),()=>OldHollow(body,new Pose(0),1,1,Seam(0,(1,Stitch.Cut),(2,Stitch.Cut),(6,Stitch.Cut),(4,Stitch.Cut),(5,Stitch.Cut),(3,Stitch.Cut),(0,Stitch.Cut),(7,Stitch.Cut),(8,Stitch.Cut)),At(8),0,rest,0,beaten:true));
        staged=null;
    }
}
