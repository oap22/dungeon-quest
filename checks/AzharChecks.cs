using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Azhar: names that walk, one swing through two doors, and the wall that goes blank.</summary>
static class AzharChecks
{
    /// <summary>A save before the door of the last room of the tomb.</summary>
    internal static JsonNode Tomb()=>NerathChecks.Below("tomb",5,new[]{0,1,2,3,4,5},new[]{"Map","Sunmirror","Open Cistern","Glyph of Seven"},"sunmirror","crescent");
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Tomb(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Nerath","Ylvara"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Azhar",Door,new[]{"Name","Long Swing","Two Doors","Door Step","All Doors"},1.1f){Tell=t=>((TombTrial)t).Now.ToString()};
    /// <summary>The follow-up and the strength of this boss. See BossSuite.</summary>
    internal static readonly BossSuite Suite=new(Fair,"azhar",t=>((TombTrial)t).Cut is {} cut?new(cut,cut.Second,cut.Down):null){
        Go=TombTrial.Plan.First(TombTrial.HeadAgain)+1,Stop=TombTrial.Plan.First(TombTrial.HeadAgain),Parts=new[]{2,3},Walk=1};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Azhar check: "+message);}
    /// <summary>Stands still until he reads a name aloud.</summary>
    static (Visit,TombTrial) Named()
    {
        var v=Door("sword",false);
        var t=(TombTrial)v.Challenge;
        for(int i=0;i<60*20 && !t.Court.Any(d=>d.Coming);i++){v.Step(1f/60,default,false);v.Hero.ChangeHealth(9);}
        Require(t.Court.Any(d=>d.Coming),"he reads a name");
        return (v,t);
    }
    static void Stones()
    {
        // A blade breaks a glowing stone, and nobody comes out.
        var (v,t)=Named();
        var one=t.Court.First(d=>d.Coming);
        int stone=one.Stone;
        v.Hero.EnterEncounter(v.Hero.Fight,one.Name.Enemy+new Vector2(0,16),6);
        for(int i=0;i<30 && t.Wall[stone]==0;i++)v.Step(1f/60,default,false,attack:i==0,aim:-Vector2.UnitY);
        Require(t.Wall[stone]==2 && one.Free,"a blade breaks a glowing stone");
        for(int i=0;i<90;i++)v.Step(1f/60,default,false);
        Require(!one.Walks,"the dead one stays away");
        // The light of the Sunmirror does it from any fire.
        (v,t)=Named();
        one=t.Court.First(d=>d.Coming);
        Require(t.Prompt=="","the mirror needs light");
        v.Hero.EnterEncounter(v.Hero.Fight,new(TombTrial.Fires[0],70),6);
        Require(t.Prompt=="Sunmirror" && t.Use() && one.Free,"the Sunmirror breaks a glowing stone");
    }
    /// <summary>Always gives one answer to one question, and finds all others equally good.</summary>
    sealed class Bent(int output):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];guess[output]=9;return guess;}
    }
    /// <summary>After a miss the blade may come once more, from the side where the traveller went, with a full warning. Then his arm sticks.</summary>
    static void Again()
    {
        int first=TombTrial.Plan.First(TombTrial.HeadAgain),seconds=0,turned=0;
        foreach(bool late in new[]{false,true})foreach(int part in new[]{2,3})for(int answer=0;answer<2;answer++){
            var v=Door("sword",late);
            var t=(TombTrial)v.Challenge;
            t.Skip(part);t.Mind.Brain=new Bent(first+answer);
            TombTrial.Mark last=null;
            int here=0;
            for(int i=0;i<60*90 && t.Alive;i++){
                float before=v.Hero.Hearts;
                var old=last;var stood=v.Feet;
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,guard:pad.Guard,aim:pad.Aim);
                bool hurt=v.Hero.Hearts<before-.01f;
                v.Hero.ChangeHealth(9);
                var now=t.Cut;
                if(now!=null && now!=old && now.Second){
                    here++;
                    Require(old is {Second:false,Down:true} && old.Time<=-TombTrial.PullSeconds,$"the second blow waits until the first has ended: {old?.Second} {old?.Time} {old?.Length}");
                    Require(now.In==old.In && now.Out!=old.Out && now.Out!=now.In,"the arm stays, and the blade comes out of another door");
                    Require(now.Length>=1.1f && now.Set>=.75f,$"the second blow has a full warning, not {now.Length:F2} s");
                    if(now.Out!=TombTrial.Near(stood).First(d=>d!=old.In && d!=old.Out))turned++;
                }
                if(old is {Second:false,Down:false} && now==old && now.Down && hurt)Require(now.Again==null,"nobody who was hit gets a second blow");
                if(old is {Second:true} && now==null)Require(!t.Threats().Any(x=>x.Key is TombTrial.Mark {Second:true}),"there is no third blow");
                if(now is {Second:true,Down:true})Require(t.Now==TombTrial.Turn.Stuck || !t.Alive || t.Now==TombTrial.Turn.Change,"after the second blow his arm is stuck, not "+t.Now);
                last=now;
            }
            Require(answer==1?here>1:here==0,$"part {part}: {here} second blows for the answer {answer}");
            seconds+=here;
        }
        Require(turned>0,"the second blow follows the traveller's side, also when another door is nearer");
        // The side is the one where the traveller stands, for a cut straight down from the second door.
        var mark=new TombTrial.Mark{From=TombDoors.Feet[1],To=TombDoors.Feet[1]+new Vector2(0,200),In=0,Out=1};
        Require(TombTrial.Beyond(mark,new(150,200)) is 2 or 3 or 5 && TombTrial.Beyond(mark,new(90,200))==4,"the door is on the side of the dodge");
        // A save from before he had this answer keeps its lessons.
        var old2=Grudge.Fresh(TombTrial.Plan.Cells-4);
        old2.Learn(1,3,1);old2.Grow(TombTrial.Plan.Cells);
        Require(old2.Valid(TombTrial.Plan.Cells) && old2.Shift(3)>0,"an older memory grows and keeps its lessons");
        Console.WriteLine($"PASS {seconds} second blows, each after a miss, with a full warning, and then he is open");
    }
    internal static void Run()
    {
        Stones();
        Again();
        Fair.Run();
    }
}
