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
        else if(bout is GoldenExecutioner giant)DrawExecutioner(giant);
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
        // The Winter Knight strikes all around.
        if(f.Attack is >.65f and <1.3f)Foretell(Walled(Omen.Spot(f.Enemy,48)),Matter.Ice,(1.3f-f.Attack)/(1.3f-.72f));
        ThirdCreature(f,trial.Tier);
    }
}
