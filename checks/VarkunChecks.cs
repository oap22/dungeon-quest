using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Varkun around the heart.</summary>
static class VarkunChecks
{
    internal static JsonNode Caldera()
    {
        var save=HallChecks.Hall("mines/5");
        var progress=save["Progress"];
        progress["Area"]="mines/6";
        progress["Visited"].AsArray().Add("mines/6");
        progress["Taken"].AsArray().Add("mines:Chain");
        return save;
    }
    internal static Visit Door(string weapon,bool late)=>late?BossFair.Open(Caldera(),weapon,"Aldren","Sylvaran"):BossFair.Open(Caldera(),weapon);
    internal static readonly BossFair Fair=new("Varkun",Door,new[]{"Dive","Tail","Squeeze","Bite","Breath","Cold",HeartTrial.Following}){Tell=t=>((HeartTrial)t).Now.ToString()};
    /// <summary>The follow-up and the strength of this boss. See BossSuite. A star that is struck leaves him, and then he lets go at once.</summary>
    internal static readonly BossSuite Suite=new(Fair,"varkun",Read){Go=HeartTrial.Plan.First(HeartTrial.HeadAgain)+1,Stop=HeartTrial.Plan.First(HeartTrial.HeadAgain),Still=.8f,Life=t=>((HeartTrial)t).Life};
    static Combo? Read(IBossFight fight)
    {
        var t=(HeartTrial)fight;
        return t.Now switch{
            HeartTrial.Turn.Follow=>new(t.Trail,true,t.Time<=0),
            HeartTrial.Turn.Dive or HeartTrial.Turn.Squeeze or HeartTrial.Turn.Breathe=>new(t.Attack,false,t.Time<=0),
            _=>null};
    }
    static void Require(bool ok,string message){if(!ok)throw new Exception("Varkun check: "+message);}
    /// <summary>Always wants one answer to each of these questions, and finds all others equally good.</summary>
    sealed class Bent(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];foreach(int one in outputs)guess[one]=9;return guess;}
    }
    /// <summary>After a miss he may follow the warm steps: once, with a full warning, with a way out, and then he lies open.</summary>
    static void Steps()
    {
        int again=HeartTrial.Plan.First(HeartTrial.HeadAgain),lead=HeartTrial.Plan.First(HeartTrial.HeadLead);
        var jobs=new List<(bool Late,int Part,int Answer,int Bend,bool Blind)>();
        foreach(bool late in new[]{false,true})for(int part=1;part<=3;part++){jobs.Add((late,part,0,0,false));for(int bend=0;bend<3;bend++){jobs.Add((late,part,1,bend,false));jobs.Add((late,part,1,bend,true));}}
        var told=jobs.AsParallel().Select(job=>{
            var v=Door("sword",job.Late);
            var t=(HeartTrial)v.Challenge;
            t.Skip(job.Part);t.Mind.Brain=new Bent(again+job.Answer,lead+job.Bend);
            int follows=0,open=0,struck=0;
            float began=0,set=0;
            bool hurt=false,opened=false;
            for(int i=0;i<60*150 && t.Alive;i++){
                float before=v.Hero.Hearts,time=t.Time,life=t.Life;
                var was=t.Now;var line=t.Steps;
                // Half of them walk without looking, so many attacks hit and he must not follow those.
                var pad=job.Blind?new Pad(new(MathF.Cos(i/90*2.4f),MathF.Sin(i/90*2.4f))):Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,attack:pad.Attack && t.Now==HeartTrial.Turn.Follow,guard:pad.Guard,aim:pad.Aim);
                bool hit=v.Hero.Hearts<before-.01f;
                v.Hero.ChangeHealth(9);
                bool harmed=hurt||hit;
                hurt=t.Now==was && harmed;
                // The opening comes after the steps and not twice.
                if(t.Now!=HeartTrial.Turn.Follow)opened=(t.Now==was && opened)||t.Target!=null;
                if(t.Now!=HeartTrial.Turn.Follow){Require(was!=HeartTrial.Turn.Follow || t.Now is HeartTrial.Turn.Rest or HeartTrial.Turn.Dark or HeartTrial.Turn.Look,"after the steps he rests, and does not "+t.Now);continue;}
                if(was!=HeartTrial.Turn.Follow){
                    follows++;began=i;set=0;
                    Require(!opened,"a star was open already in "+was+", so the steps would give him a second opening");opened=false;
                    Require(was is HeartTrial.Turn.Dive or HeartTrial.Turn.Squeeze or HeartTrial.Turn.Breathe && !harmed,"he follows only after an attack of his own that missed, not after "+was);
                    continue;
                }
                if(t.Time>0){
                    Require(t.Target==null,"no star is open before he has struck");
                    if(!ReferenceEquals(line,t.Steps)){Require(set==0,"marked ground moves after it was set");continue;}
                    if(set==0){set=time;Require(set>=.8f && WarmSteps.Leaves(t.Steps,v.Feet,HeartTrial.Floor,64),$"part {job.Part}: no short way out at {v.Feet} with {set:F2} s left");}
                }else if(time>0){
                    Require((i-began)/60>=t.Warning-.04f,$"the steps burn for {(i-began)/60:F2} s, not {t.Warning:F2}");
                    Require(t.Target!=null,"a star is open after he has struck");
                    open++;
                }
                if(t.Life<life)struck++;
            }
            Require(job.Blind || (job.Answer==1?follows>0:follows==0),$"part {job.Part}: he follows {follows} times for the answer {job.Answer}");
            return (follows,open,struck,job.Blind);
        }).ToArray();
        int all=told.Sum(x=>x.follows),hits=told.Sum(x=>x.struck);
        Require(told.Sum(x=>x.open)>=all*.9,"he lies open after each one");
        Require(hits>told.Where(x=>!x.Blind).Sum(x=>x.follows)*.7,$"a careful traveller reaches the star only {hits} times");
        Trails();
        Console.WriteLine($"PASS he followed the warm steps {all} times, each after a miss, with a full warning and a way out; {hits} stars were struck there");
    }
    /// <summary>Whoever walks in circles, along walls, into corners and round anvils can still get out, also after one more step.</summary>
    static void Trails()
    {
        int lines=Enumerable.Range(0,400).AsParallel().Sum(seed=>{
            var random=new Random(seed);
            var steps=new WarmSteps();
            var feet=HeartTrial.Floor(new(random.Next(40,440),random.Next(90,280)));
            float a=random.Next(7),turn=0;
            int left=0,count=0;
            for(int i=0;i<900;i++){
                if(left--<=0){left=random.Next(5,60);turn=random.Next(3)==0?0:(float)random.NextDouble()*.5f-.25f;if(random.Next(2)==0)a=(float)random.NextDouble()*7;}
                a+=turn;
                var step=new Vector2(MathF.Cos(a),MathF.Sin(a))*1.75f;
                // Half of them lean on the lower wall. Now and then a blow throws them, and every third walk is thrown often.
                var to=feet+step*(random.Next(seed%3==0?40:500)==0?15:1)+new Vector2(0,seed%2);
                feet=HeartTrial.Floor(to);steps.Add(feet);
                if(!steps.Enough || i%3!=0)continue;
                var next=HeartTrial.Floor(feet+step);
                for(int bend=-1;bend<=1;bend++){
                    var line=steps.Line(feet,bend,HeartTrial.Floor);
                    count++;
                    Require(WarmSteps.Covers(line,feet),"the steps reach the feet");
                    Require(WarmSteps.Length(line)>=WarmSteps.Tip,"the steps are long enough for his jaws");
                    foreach(var from in new[]{feet,next})Require(WarmSteps.Leaves(line,from,HeartTrial.Floor,64),$"walk {seed}: no short way out at {from}, bend {bend}");
                }
            }
            return count;
        });
        // Three corners where the end of the line shut the traveller in, however few steps he kept.
        foreach(var corner in new Vector2[][]{
            new[]{new Vector2(148,92),new(152,98),new(159,100),new(187,94)},
            new[]{new Vector2(473,277),new(489,253),new(496,263),new(496,275)},
            new[]{new Vector2(31,276),new(10,260),new(3,272),new(-3,278)}}){
            var steps=new WarmSteps();
            foreach(var p in corner)steps.Add(p);
            for(int bend=-1;bend<=1;bend++)Require(WarmSteps.Leaves(steps.Line(corner[^1],bend,HeartTrial.Floor),corner[^1],HeartTrial.Floor,64),$"no short way out of the corner at {corner[^1]}, bend {bend}");
        }
        Console.WriteLine($"PASS {lines} trails, along walls, in corners and round anvils, all leave a short way out");
    }
    internal static void Run(){Steps();Fair.Run();}
}
