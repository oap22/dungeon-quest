using Godot;
using System;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir glass" draws the Perfect Knight without the fight.
public partial class Room
{
    partial void GlassLook(string folder,string save)
    {
        V stand=new(240,96);
        void Scene(string name,V hero,float cracked,Action draw)
        {
            visit=Visit.Peek(save,"keep/11",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            staged=()=>{GreatMirror(stand,cracked);draw();};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(System.IO.Path.Combine(folder,name+".png"));
        }
        int R(int state,int gone,bool shield=true)=>Bestiary.GlassRank(state,gone,shield);
        V at=new(222,164);
        Scene("0-back",new(240,214),0,()=>InTheMirror("sword",stand,.15f,false));
        Scene("0-turns",new(240,214),0,()=>InTheMirror("sword",stand,1,true));
        Scene("1-stands",new(302,200),1,()=>DrawGlassKnight("sword",at,1,new(2,R(0,0))));
        Scene("1-sings",new(290,186),1,()=>{GlassSings(at,.8f);DrawGlassKnight("sword",at,1,new(10,R(0,0)));GlassGlint(at,-1,.9f);});
        Scene("1-strikes",new(284,186),1,()=>DrawGlassKnight("sword",at,1,new(11,R(0,0))));
        Scene("2-blocks",new(284,186),1,()=>DrawGlassKnight("sword",at,1,new(0,R(Bestiary.Blocks,0))));
        Scene("2-breaks",new(284,186),1,()=>{DrawGlassKnight("sword",at,1,new(0,R(Bestiary.Cracks,1)));GlassBreaks(at+new V(18,-36),26,.45f);Ring(at+new V(0,-36),42,"ffd25e");});
        Scene("3-cape",new(302,200),1,()=>DrawGlassKnight("sword",at,1,new(3,R(0,2))));
        Scene("3-chest",new(302,200),1,()=>DrawGlassKnight("sword",at,1,new(9,R(0,3))));
        Scene("4-weapon",new(302,200),1,()=>{DrawGlassKnight("sword",at,1,new(1,R(Bestiary.Shatters,4)));});
        string[] arms={"axe","hammer","trident","crescent","winter","saber","rapier","thornlash","fang","sting","starfall","maul"};
        Scene("5-arms",new(240,268),1,()=>{for(int i=0;i<6;i++)DrawGlassKnight(arms[i],new(24+i*84,186),1,new(2,R(0,0,WeaponCombat.For(arms[i]).Hands==1)));});
        Scene("5-arms2",new(240,268),1,()=>{for(int i=0;i<6;i++)DrawGlassKnight(arms[i+6],new(24+i*84,186),1,new(i%2==0?10:11,R(0,0,WeaponCombat.For(arms[i+6]).Hands==1)));});
        staged=null;
    }
}
