using System;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir aldren" draws Aldren's three parts and every hand, without the fight.
public partial class Room
{
    Action posed;
    void AldrenLook(string folder,string save)
    {
        var body=new V(240,104);
        AldrenHand Hold(int arm,float strain=0)=>new(arm,default,0,Grip.Hold,strain);
        AldrenHand Broken(int arm)=>new(arm,default,0,Grip.Broken);
        void Scene(string name,V hero,float door,float knock,Action under,params AldrenHand[] hands)
        {
            visit=Visit.Peek(save,"Mill:5",hero,false);
            visit.Progress.Spring=true;mill=null;titleActive=false;paused=false;clock=7;
            posed=()=>{under?.Invoke();Aldren(body,hands,door,knock);};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<20;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/20:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        V low=new(300,176),lane=new(300,120);
        Scene("part1-closed",new(236,196),0,.6f,()=>AldrenScratch(lane,new(318,222),11,false,.7f),Hold(0),Hold(1),Hold(2),Hold(3),Hold(4),new(5,low,0,Grip.Closed,.8f));
        Scene("part1-stuck",new(262,196),0,0,null,Hold(0),Hold(1),Hold(2),Hold(3),Hold(4),new(5,new(306,186),0,Grip.Stuck));
        Scene("part1-flat",new(206,196),0,0,()=>AldrenSwath(300,150,-1,.6f),Hold(0),Hold(1),Hold(2),Hold(3),Hold(4),new(5,new(312,172),2,Grip.Flat,.6f,0,-1));
        Scene("part2-open",new(236,196),1,.8f,()=>AldrenScratch(lane,new(318,222),11,true,.7f),Hold(0),Hold(1),new(2,new(176,170),0,Grip.Closed,.4f),new(3,low,0,Grip.Open,.8f),Broken(4),Broken(5));
        Scene("part2-pull",new(270,206),1,0,()=>{AldrenRubble(new(139,192));AldrenShadow(new(300,186),34,.6f);},Hold(0),Hold(1),new(2,new(150,176),40,Grip.Flat),new(3,new(341,192),26,Grip.Pull,.8f),Broken(4),Broken(5));
        Scene("part3",new(240,150),1,0,null,Hold(0,1),Hold(1,1),Broken(2),Broken(3),Broken(4),Broken(5));
        posed=null;
    }
}
