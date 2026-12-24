using Godot;
using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    // QUEST_LOOK="outdir blades" shows where the last four weapons touch the story: tables, masks, rats and people.
    partial void BladesLook(string folder,string save)
    {
        void Shot(string name,Visit from,float before,Action<Visit> act,float after)
        {
            visit=from;mill=null;titleActive=paused=false;clock=7;
            Run(before);act?.Invoke(from);Run(after);
            Render();
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        void Run(float seconds){for(float t=0;t<seconds;t+=1f/60){visit.Hero.ChangeHealth(9);StepPlayer(1f/60,V.Zero,V.Zero);clock+=1f/60;}}
        Visit Still(string area,string weapon,V at)
        {
            var v=Visit.Trialled(area,weapon);
            v.Progress.Traded=true;v.PoseAt(at);
            return v;
        }
        Visit Story(string place,V at,string weapon)
        {
            var v=Visit.Peek(save,place,at,false);
            v.Gear.Slots[Inventory.WeaponSlot]=weapon;
            v.Progress.Needle=v.Progress.Traded=true;v.PoseAt(at);
            return v;
        }
        void Light(Visit v)=>v.Hero.OpenDawn();
        void Over(Visit v){foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;v.Progress.Clears.Add(v.Progress.Area);}
        foreach(var (hall,at) in new (string,V)[]{("market",new(245,270)),("homes",new(330,230)),("keep/5",new(240,190))}){
            Shot("dawn-"+hall.Replace('/','-')+"-before",Still(hall,"dawnbringer",at),.1f,null,0);
            Shot("dawn-"+hall.Replace('/','-'),Still(hall,"dawnbringer",at),.1f,Light,.25f);
        }
        Shot("needle-wall",Still("keep/5","sword",new(130,90)),.1f,Over,.4f);
        foreach(string hall in new[]{"keep/1","keep/2"})
            Shot("needle-mask-"+hall[^1],Still(hall,"needle",new(240,190)),.1f,v=>{
                var guard=(MaskedGuard)((RoyalTrial)v.Challenge).Horde.Pack.Find(f=>f is MaskedGuard);
                guard.Body.Enemy=v.Feet-new V(0,46);
                v.Hero.ChapterPose(v.Feet,6,false,0,0,v.Gear,false,default,true);
            },1.2f);
        Shot("rats-bow",Still("burrow/1","rapier",new(240,190)),2.5f,null,0);
        Shot("old-woman",Story("Inn",new(372,306),"rapier"),.1f,v=>v.Step(1f/60,V.Zero,true),0);
        Shot("empty-hook",Story("Store",new(300,205),"sword"),.1f,null,0);
        GD.Print("PASS moments of the last four weapons drawn");
    }
}
