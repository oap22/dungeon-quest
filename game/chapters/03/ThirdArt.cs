using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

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
    partial void ThirdDetails()
    {
        if(visit.Challenge is not ThirdTrial trial)return;
        string door=visit.Temple.Door;
        bool coast=door=="undertow",desert=door=="tomb";
        SanctuaryStone(coast,desert);
        string glow=coast?"38c9bc":desert?"ffc45e":"9de9ff";
        var foes=visit.Hero.Fight.Foes;
        if(coast)CathedralDetails(trial);
        if(trial.Puzzle)MechanismDetails(trial);
        if(visit.Hero.Fight.Cleared){
            if(trial.Boss)RestoredGuardian(trial);
            return;
        }
        if(trial.Horde!=null){
            var standing=new List<(float Y,Action Draw)>();
            DrawHorde(trial.Horde,(y,draw)=>standing.Add((y,draw)));
            foreach(var (y,draw) in standing.OrderBy(thing=>thing.Y))Sorted(y,draw);
            return;
        }
        if(trial.Sentinel){DrawBronze(trial,foes[0]);return;}
        if(trial.Duel){DrawDuel(trial,foes[0]);return;}
        if(trial.Executioner){DrawCourt(trial,foes);return;}
        if(!trial.Boss){
            var f=foes[0];
            if(f.Attack is >.65f and <1.3f)Ring(f.Enemy,48,"ffa673");
            ThirdCreature(f,trial.Tier);
            return;
        }
        if(trial.Ylvara)DrawWinter(trial,foes[0]);
        else if(coast)DrawTides(trial,foes[0]);
        else DrawCourt(trial,foes);
        if(trial.Window>0)Ring(foes[0].Enemy,34,"fff5ac");
        for(int i=0;i<trial.Tier+1;i++)Diamond(128-i*10,Foot(253),"bd7ed8");
        BossBar(foes[0].Life/(8+trial.Tier),glow,foes[0].Flash>0);
    }
}
