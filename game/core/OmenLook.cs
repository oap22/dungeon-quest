using Godot;
using System;
using System.IO;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    // QUEST_LOOK="outdir omens FOE PART FROM TO RATE [calm]": films any fight of the practice room, to review its attack warnings.
    // Write _ for a space in the name. PART starts at 1. Against a boss a careful player fights. Against others the traveller walks up, stands still and looks away. With "calm" nobody strikes, so a boss lives long enough to show every attack.
    // At the end it prints how long the frames took to draw. times.txt has each frame, in milliseconds.
    // QUEST_LOOK="outdir omens materials" draws every material on a line, an arc and a spot, early, halfway and just before the blow.
    void OmenLook(string folder,string[] words)
    {
        if(words[0]=="materials"){OmenMaterials(folder);return;}
        mill=null;titleActive=false;paused=false;
        string name=words[0].Replace('_',' ');
        var foe=Array.Find(PracticeRoom.Foes,f=>f.Name==name || f.Id==name);
        if(foe==null){GD.Print("No such foe. Known: "+string.Join(", ",Array.ConvertAll(PracticeRoom.Foes,f=>f.Name+" ("+f.Id+")")));return;}
        visit=Visit.PracticeAt(new PracticeSetup{Weapon="sword",Shield="",Beaten=1,Part=int.Parse(words[1])-1},foe,new PracticeFight(null,false,false),null);
        clock=7;
        float from=float.Parse(words[2]),to=float.Parse(words[3]);
        int every=60/int.Parse(words[4]);
        bool calm=words.Length>5;
        Pad Near()
        {
            Foe close=null;
            foreach(var one in visit.Hero.Fight?.Foes ?? visit.Folk?.Foes ?? Array.Empty<Foe>())
                if(one.Life>0 && (close==null || V.Distance(one.Enemy,visit.Feet)<V.Distance(close.Enemy,visit.Feet)))close=one;
            if(close==null)return default;
            var gap=close.Enemy-visit.Feet;
            return gap.Length()>58?new(){Move=V.Normalize(gap)}:new(){Aim=-V.Normalize(gap)};
        }
        var took=new System.Collections.Generic.List<double>();
        for(int i=0;i<to*60;i++){
            visit.Hero.ChangeHealth(9);
            var act=visit.Challenge is IBossFight boss?Footwork.Careful(visit,boss):visit.Shrine is IBossFight shrine?Footwork.Careful(visit,shrine):Near();
            visit.Step(1f/60,act.Move,false,attack:act.Attack && !calm,guard:act.Guard,aim:act.Aim);
            clock+=1f/60;
            if(i<from*60 || i%every!=0)continue;
            long began=System.Diagnostics.Stopwatch.GetTimestamp();
            Render();
            took.Add(System.Diagnostics.Stopwatch.GetElapsedTime(began).TotalMilliseconds);
            frame.SavePng(Path.Combine(folder,$"{i:00000}.png"));
        }
        File.WriteAllLines(Path.Combine(folder,"times.txt"),took.Select(t=>$"{t:0.000}"));
        took.Sort();
        if(took.Count>0)GD.Print($"{foe.Name}: middle frame {took[took.Count/2]:0.0} ms, average {took.Average():0.0} ms, slowest 1 in 20 {took[took.Count*19/20]:0.0} ms");
    }
    void OmenMaterials(string folder)
    {
        clock=7;cx=cy=0;
        foreach(var matter in Enum.GetValues<Matter>()){
            for(int y=View.Top;y<=View.Bottom;y++)for(int x=View.Left;x<=View.Right;x++)frame.SetPixel(x,y,Canvas.Ink(Grain(x/24,y/14)<.5f?"6c645e":"5e5752"));
            for(int k=0;k<3;k++){
                float ready=new[]{.3f,.65f,.95f}[k];int x=View.Left+8+k*212;
                Foretell(Omen.Line(new(x,View.Top+50),V.UnitX,196,24),matter,ready);
                Foretell(Omen.Arc(new(x+4,View.Top+190),V.UnitX,96,1.1f),matter,ready);
                Foretell(Omen.Spot(new(x+150,View.Top+190),44),matter,ready);
                Foretell(Omen.Spot(new(x+70,View.Top+320),34,.7f),matter,ready);
            }
            frame.SavePng(Path.Combine(folder,matter+".png"));
        }
    }
}
