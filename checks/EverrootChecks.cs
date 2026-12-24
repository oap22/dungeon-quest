using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Everroot must be hard for a careless traveller and fair to a careful one.</summary>
static class EverrootChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Everroot check: "+message);}
    internal static Visit Crown(string weapon,bool late)
    {
        var save=BlessingChecks.Crown();
        save["Items"][20]=weapon;
        if(weapon!="rusty-sword"){save["Items"][21]="shield";save["Progress"]["Traded"]=true;}
        var v=Visit.Resume(save.ToJsonString());
        if(late){v.Progress.Victories=new[]{"Aldren","Varkun"};v.EnterHall();}
        v.Hero.ChangeHealth(9);
        return v;
    }
    /// <summary>The save that Playtest.command starts from: a sword, a shield and one potion at the Everroot's door.</summary>
    internal static void WriteStart(string file)
    {
        var state=JsonNode.Parse(Crown("sword",false).Save());
        // The potion was bought with one of the three coins.
        state["Coins"]=2;state["Potion"]=true;
        state["Items"][Array.FindIndex(state["Items"].AsArray().ToArray(),item=>item==null)]="potion";
        string save=state.ToJsonString();
        Visit.Resume(save);
        System.IO.File.WriteAllText(file,save);
    }
    static (float Seconds,float Lost,int Deepest) Fight(string weapon,bool late,Action<Visit,RiverTrial> player)
    {
        var v=Crown(weapon,late);
        var t=(RiverTrial)v.Challenge;
        float lost=0;int phase=0;
        for(int i=0;i<60*240;i++){
            float before=v.Hero.Hearts;
            player(v,t);
            if(v.Hero.Hearts<before && Environment.GetEnvironmentVariable("QUEST_WHY")!=null)
                Console.WriteLine($"{i/60f:F1}s -{before-v.Hero.Hearts} at {v.Feet} clock {t.Clock:F2}/{t.Warning} wave {t.Wave} open {t.Opening:F1} safe {t.SafeX} grab {t.Grab:F2} root {v.Hero.Fight.Foes[1].Life} {v.Hero.Fight.Foes[1].Enemy} {v.Hero.Fight.Foes[1].Attack:F2} shot {v.Hero.Fight.Shot?.Position}");
            lost+=Math.Max(0,before-v.Hero.Hearts);
            // Keep the traveller alive, so the whole fight is measured.
            v.Hero.ChangeHealth(9);
            phase=Math.Max(phase,t.Phase);
            if(!t.Alive)return (i/60f,lost,phase);
        }
        return (240,lost,phase);
    }
    /// <summary>What the tree learns goes into the save, stops at the cap, and cannot be forged.</summary>
    static void Remembers()
    {
        var v=Crown("sword",false);
        var mind=((RiverTrial)v.Challenge).Mind;
        var trained=(float[])EverrootMind.Base.Weights.Clone();
        for(int i=0;i<Grudge.LessonsPerSection*2;i++)mind.Result(mind.Choose(EverrootMind.Head.Grasp),i%2);
        var grudge=v.Progress.Grudges["Everroot"];
        Require(grudge.Lessons[v.Current.Chapter]==Grudge.LessonsPerSection,"the cap on lessons");
        var shifts=Enumerable.Range(0,EverrootMind.Cells).Select(grudge.Shift).ToArray();
        Require(shifts.Any(s=>s!=0) && shifts.All(s=>Math.Abs(s)<=Grudge.ReachPerSection),"the cap on reach");
        var full=(float[])grudge.Surprise.Clone();
        mind.Result(mind.Choose(EverrootMind.Head.Grasp),0);
        Require(grudge.Surprise.SequenceEqual(full),"a full chapter teaches nothing more");
        Require(EverrootMind.Base.Weights.SequenceEqual(trained),"play never changes the trained net");
        string save=v.Save();
        var again=Visit.Resume(save);
        Require(again.Progress.Grudges["Everroot"].Surprise.SequenceEqual(grudge.Surprise) && again.Progress.Habits.SequenceEqual(v.Progress.Habits),"memory survives a save");
        var old=JsonNode.Parse(save).AsObject();
        old["Progress"].AsObject().Remove("Grudges");old["Progress"].AsObject().Remove("Habits");
        Visit.Resume(old.ToJsonString());
        old=JsonNode.Parse(save).AsObject();
        old["Progress"]["Habits"]=new JsonArray(v.Progress.Habits.Take(8).Select(h=>(JsonNode)h).ToArray());
        Require(Visit.Resume(old.ToJsonString()).Progress.Habits is {Length:Habit.Count} grown && grown.Take(8).SequenceEqual(v.Progress.Habits.Take(8)) && grown.Skip(8).All(h=>h==0),"an older save keeps its habits");
        foreach(string forged in new[]{"Surprise","Counts","Habits","Lessons"}){
            var bad=JsonNode.Parse(save);
            if(forged=="Surprise")bad["Progress"]["Grudges"]["Everroot"]["Surprise"][0]=999;
            if(forged=="Counts")bad["Progress"]["Grudges"]["Everroot"]["Counts"][0]=99;
            if(forged=="Habits")bad["Progress"]["Habits"][0]=9;
            if(forged=="Lessons")bad["Progress"]["Grudges"]["Everroot"]["Lessons"]["2"]=9999;
            bool refused=false;
            try{Visit.Resume(bad.ToJsonString());}catch(System.IO.InvalidDataException){refused=true;}
            Require(refused,"a save with forged "+forged+" is refused");
        }
    }
    /// <summary>The tree also learns from the shot that kills.</summary>
    static void LastShot()
    {
        for(int n=0;n<40;n++){
            var v=Crown("sword",false);
            v.Progress.Deaths=n;v.EnterHall();
            var tree=(RiverTrial)v.Challenge;
            int shots=0;
            tree.Mind.Sink=(move,harm)=>{if(move.Head==EverrootMind.Head.Shot && move.Pick!=EverrootMind.Withhold && harm==1)shots++;};
            for(int i=0;i<60*60 && v.Revival<=0;i++){
                // Stand still. Only the shot may kill.
                var battle=v.Hero.Fight;
                bool flying=battle.Shot!=null;
                v.Hero.ChangeHealth(flying?.5f-v.Hero.Hearts:9);
                int before=shots;
                v.Step(1f/60,Vector2.Zero,false);
                // Roots may kill while a shot still flies.
                if(v.Revival>0 && flying && battle.Shot==null){Require(shots==before+1,"a killing shot is a lesson");return;}
            }
        }
        throw new Exception("Everroot check: no shot ever killed");
    }
    internal static void Run()
    {
        LastShot();
        foreach(bool late in new[]{false,true})foreach(string weapon in new[]{"rusty-sword","sword"}){
            var (seconds,lost,deepest)=Fight(weapon,late,PeerProof.FaceEverroot);
            if(Environment.GetEnvironmentVariable("QUEST_WHY")!=null)Console.WriteLine($"careful, {weapon}, late {late}: {seconds:F0} s, {lost:F1} hearts, part {deepest+1}");
            Require(lost<(weapon=="sword"?4:6),$"a careful traveller with the {weapon} loses {lost} hearts, late {late}");
            Require(deepest==2 && seconds is >25 and <200,$"{weapon} needs {seconds:F0} seconds and sees part {deepest+1}");
        }
        foreach(bool late in new[]{false,true}){
            var (seconds,lost,_)=Fight("sword",late,(v,t)=>{
                // Stand at the trunk and swing, as the old fight allowed.
                var way=new Vector2(240,102)-v.Feet;
                v.Step(1f/60,way.Length()>3?Vector2.Normalize(way):default,false,attack:v.Hero.SwingTime<=0,aim:-Vector2.UnitY);
            });
            Require(lost>=12,"standing still costs only "+lost);
        }
        Remembers();
        Console.WriteLine("PASS the Everroot punishes a careless traveller and spares a careful one");
    }
}
