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
                    if(set==0){set=time;Require(set>=.8f && WarmSteps.Leaves(t.Steps,v.Feet,HeartTrial.Floor),$"part {job.Part}: no short way out at {v.Feet} with {set:F2} s left");}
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
        // Somebody who walks in the smallest circles, in corners and round anvils, can still get out.
        var random=new Random(5);
        for(int n=0;n<400;n++){
            var steps=new WarmSteps();
            var feet=HeartTrial.Floor(new(random.Next(60,420),random.Next(100,250)));
            float a=random.Next(7),turn=(float)random.NextDouble()*.5f-.25f;
            for(int i=0;i<120;i++){a+=turn;feet=HeartTrial.Floor(feet+new Vector2(MathF.Cos(a),MathF.Sin(a))*1.75f);steps.Add(feet);}
            for(int bend=-1;bend<=1;bend++){
                var line=steps.Line(feet,bend,HeartTrial.Floor);
                Require(WarmSteps.Covers(line,feet),"the steps reach the feet");
                Require(WarmSteps.Leaves(line,feet,HeartTrial.Floor),$"no way out of a circle at {feet}");
            }
        }
        Console.WriteLine($"PASS he followed the warm steps {all} times, each after a miss, with a full warning and a way out; {hits} stars were struck there");
    }
    internal static void Run(){Steps();Fair.Run();}
}
