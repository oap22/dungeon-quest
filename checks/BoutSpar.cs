using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>A practice opponent for the bosses of the hidden dungeons: the careful BoutPlayer with habits, delays and mistakes.</summary>
sealed class BoutSpar
{
    const float Frame=1f/60,Seconds=60;
    readonly Random random;
    readonly BoutPlayer player;
    readonly float reflex,habit,leap,slip,freeze;
    readonly bool idle;
    readonly int side;
    readonly HashSet<Danger> met=new();
    float leapt,clock,blind;
    Vector2 way;
    BoutSpar(int seed)
    {
        random=new(seed);
        float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        player=new(R(.14f,.5f),random.NextDouble()<.7);
        habit=R(.5f,1);side=random.Next(2)*2-1;leap=R(.1f,.35f);slip=R(0,.15f);
        // Half of them make a short dash to their usual side before they look.
        reflex=random.Next(2)==0?0:R(.4f,1);
        // Some stand still through a warning, and some never move. Without them a net learns to aim beside everybody.
        idle=random.Next(8)==0;freeze=random.Next(4)==0?R(.3f,1):0;
    }
    (Vector2 Move,Vector2 Aim,bool Attack) Play(Visit v)
    {
        if(idle)return default;
        clock+=Frame;
        var bout=(Bout)v.Challenge;
        foreach(var blow in bout.Blows)if(!blow.Landed && blow.Holds(v.Feet,20) && met.Add(blow)){
            if(random.NextDouble()<freeze)blind=clock+Math.Max(.6f,blow.Left+.1f);
            else if(random.NextDouble()<slip)blind=clock+.6f;
            else if(random.NextDouble()<reflex){way=new(random.NextDouble()<habit?side:-side,0);leapt=clock+leap;}
        }
        if(clock<leapt)return (way,way,false);
        if(clock<blind)return default;
        return player.Play(v,Frame);
    }
    /// <summary>Three fights of a minute against the same boss, which keeps its habits and lessons as in a save.
    /// Every choice becomes a lesson. Only the last two fights count for the strength, when the boss knows the player.</summary>
    internal static (List<FoeSchool.Lesson> Lessons,float Seconds,int Blows) Meet(string name,int seed,Brain brain,float curiosity)
    {
        string area=BoutChecks.Rooms.First(r=>r.Name==name).Area;
        brain??=new Dense(new Mind(Cunning.Inputs,Cunning.Hidden,Cunning.Choices[name]));
        var spar=new BoutSpar(seed);
        // The Perfect Knight copies the weapon that comes through the door.
        string weapon=name=="Perfect Knight"?WeaponCombat.All[spar.random.Next(WeaponCombat.All.Count)].Id:"sword";
        var lessons=new List<FoeSchool.Lesson>();
        float seconds=0;int blows=0;
        Visit before=null;
        for(int n=0;n<3;n++){
            var v=Visit.Trialled(area,weapon);
            if(before!=null)(v.Progress.Rivals,v.Progress.Habits,v.Progress.VeyronKnows)=(before.Progress.Rivals,before.Progress.Habits,before.Progress.VeyronKnows);
            v.Progress.Deaths=seed%100_000*3+n;
            v.Practice=new(brain,curiosity>0 && spar.random.NextDouble()<curiosity,true);
            v.EnterHall();
            before=v;
            var bout=(Bout)v.Challenge;
            if(bout is CommanderEirik man){man.Begin();man.Body.Life=man.FullLife/2;}
            // Training teaches the net. The lessons of one player are for the game, and for the exam.
            if(curiosity>0){bout.Mind.Lessons.Lessons[v.Current.Chapter]=Grudge.LessonsPerSection;}
            bout.Mind.Sink=(pick,seen,harm)=>lessons.Add(new(seen,pick,harm));
            for(int i=0;i<Seconds*60 && !bout.Beaten;i++){
                v.Hero.ChangeHealth(9);
                float hearts=v.Hero.Hearts;
                var (move,aim,attack)=spar.Play(v);
                v.Step(Frame,move,spar.player.Use,attack:attack,aim:aim);
                if(v.Hero.Hearts<hearts-.01f && n>0)blows++;
                if(n>0)seconds+=Frame;
            }
        }
        return (lessons,Math.Max(1,seconds),blows);
    }
}
