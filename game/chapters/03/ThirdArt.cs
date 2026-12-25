using Godot;
using System;
using System.Collections.Generic;

public partial class Room
{
    readonly Dictionary<string,ThirdForm> thirdForms=new();
    // Every pose is painted once and then only stamped.
    ThirdForm Form(string pose,int half,int tall,Action<ThirdForm> paint)
    {
        if(!thirdForms.TryGetValue(pose,out var form)){
            thirdForms[pose]=form=new(half,tall);
            paint(form);
        }
        return form;
    }
    partial void ThirdBoutHall(Bout bout,Brush brush)
    {
        if(bout is AbyssalLancer)AnchorCourt(brush);
        else if(bout is CommanderEirik)LastPost(brush);
        else if(bout is GoldenExecutioner)WallOfNames(brush);
    }
    partial void ThirdBout(Bout bout)
    {
        if(bout is AbyssalLancer diver)DrawLancer(diver);
        else if(bout is CommanderEirik commander)DrawEirik(commander);
        else if(bout is GoldenExecutioner giant){if(giant.Guards.Length>0)DrawExecutioner(giant);else CourtLamps();}
    }
    // The Cistern when he is gone and its guards were never called. Only the two lamps move.
    void CourtLamps()
    {
        foreach(int x in new[]{120,360}){
            frame.Glow(x,-14,70,50,Canvas.Ink("ffb04c"),.3f+.03f*MathF.Sin(clock*11+x));
            Sorted(Arena.Top+14,()=>{
                for(int k=-3;k<=3;k++){
                    int h=13+(int)(MathF.Sin(clock*8+k*1.9f+x)*4)-k*k;
                    if(h<2)continue;
                    Box(x+k*2-1,-13-h,2,h,"e0702c");
                    if(Math.Abs(k)<3)Box(x+k*2-1,-13-h*2/3,2,h*2/3,"ffb84c");
                    if(Math.Abs(k)<2)Box(x+k*2-1,-13-h/3,2,h/3,"fffbe0");
                }
            });
        }
    }
    partial void ThirdDetails()
    {
        if(visit.Challenge is DeepTrial deep){DeepScene(deep);return;}
        if(visit.Challenge is TombTrial tomb){TombScene(tomb);return;}
        if(visit.Challenge is LakeTrial lake){LakeScene(lake);return;}
        // The minibosses keep the walls and the doors of their temple. BoutView draws the rest.
        if(visit.Challenge is Bout && visit.Temple.Door is "undertow" or "tomb" or "glacier"){SanctuaryStone(visit.Temple.Door=="undertow",visit.Temple.Door=="tomb");return;}
        if(visit.Challenge is not ThirdTrial trial)return;
        string door=visit.Temple.Door;
        bool coast=door=="undertow",desert=door=="tomb";
        SanctuaryStone(coast,desert);
        DrawWindows();
        FarAnswers();
        var foes=visit.Hero.Fight.Foes;
        if(coast)CathedralDetails(trial);
        if(trial.Puzzle)MechanismDetails(trial);
        if(visit.Hero.Fight.Cleared)return;
        if(trial.Horde!=null){
            DrawPack(trial.Horde);
            return;
        }
        if(trial.Sentinel){DrawBronze(trial,foes[0]);return;}
        var f=foes[0];
        if(f.Attack is >.65f and <1.3f)Ring(f.Enemy,48,"ffa673");
        ThirdCreature(f,trial.Tier);
    }
}
