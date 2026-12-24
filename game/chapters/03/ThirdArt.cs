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
        // The minibosses keep the walls and the doors of their temple. BoutView draws the rest.
        if(visit.Challenge is Bout && visit.Temple.Door is "undertow" or "tomb" or "glacier"){SanctuaryStone(visit.Temple.Door=="undertow",visit.Temple.Door=="tomb");return;}
        if(visit.Challenge is not ThirdTrial trial)return;
        string door=visit.Temple.Door;
        bool coast=door=="undertow",desert=door=="tomb";
        SanctuaryStone(coast,desert);
        FarAnswers();
        string glow=coast?"38c9bc":desert?"ffc45e":"9de9ff";
        var foes=visit.Hero.Fight.Foes;
        if(coast)CathedralDetails(trial);
        if(trial.Puzzle)MechanismDetails(trial);
        if(visit.Hero.Fight.Cleared){
            if(trial.Boss)RestoredGuardian();
            return;
        }
        if(trial.Horde!=null){
            DrawPack(trial.Horde);
            return;
        }
        if(trial.Sentinel){DrawBronze(trial,foes[0]);return;}
        if(!trial.Boss){
            var f=foes[0];
            if(f.Attack is >.65f and <1.3f)Ring(f.Enemy,48,"ffa673");
            ThirdCreature(f,trial.Tier);
            return;
        }
        DrawWinter(trial,foes[0]);
        if(trial.Window>0)Ring(foes[0].Enemy,34,"fff5ac");
        for(int i=0;i<trial.Tier+1;i++)Diamond(128-i*10,Foot(253),"bd7ed8");
        BossBar(foes[0].Life/(8+trial.Tier),glow,foes[0].Flash>0);
    }
}
