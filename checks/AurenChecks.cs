using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Auren: he pays with pictures, the castle turns, and his younger selves never strike together.</summary>
static class AurenChecks
{
    /// <summary>A save before the door of the Dream Chamber.</summary>
    internal static JsonNode Dream()=>NerathChecks.Below("keep",15,Enumerable.Range(0,16).ToArray(),new[]{"Map","West key","East key","Rest","Dance","Seal","Iron circuit","Glass circuit","Star circuit","Reflection","Crossing","Seven lights","Rest at the seal"});
    static readonly string[] seven={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Dream(),weapon,seven);
    internal static readonly BossFair Fair=new("Auren",Door,new[]{"Great Blow","Hand of Light","Falling Chairs","The Turn","Red Step","Bright Fall"},1.2f){Tell=t=>((MemoryTrial)t).Now.ToString()};
    /// <summary>The light that he takes back, there and back again. Both strokes are one follow-up, and it lands with the second one. Back() looks at each stroke by itself.
    /// In part 3 he only does it after the youngest one has asked, and nobody who only watches gets that far.</summary>
    internal static readonly BossSuite Suite=new(Fair,"auren",Running){
        Go=MemoryTrial.Plan.First(MemoryTrial.HeadAgain)+2,Stop=MemoryTrial.Plan.First(MemoryTrial.HeadAgain),Parts=new[]{1,2},
        // This opening ends early only for somebody who has given him all the wounds that it lets through. Whoever does not strike has the full time, and Back() checks that.
        Life=fight=>((MemoryTrial)fight).Spent?0:1};
    static Combo? Running(IBossFight fight)
    {
        var marks=((MemoryTrial)fight).Marks;
        // For a moment after the miss the light only burns in the floor. Nothing is marked yet.
        if(marks.Exists(m=>m.Kind==MemoryTrial.What.Back && m.Shown)){var swing=marks.FindLast(m=>m.Kind==MemoryTrial.What.Back);return new(swing,true,swing.Down);}
        return marks.FindLast(m=>m.Kind==MemoryTrial.What.Beam && m.Shown) is {} beam?new(beam,false,beam.Down):null;
    }
    static void Require(bool ok,string message){if(!ok)throw new Exception("Auren check: "+message);}
    /// <summary>Plays whole fights and looks at everything that must hold from the first moment to the last.</summary>
    static void Whole()
    {
        foreach(string weapon in new[]{"sword","sting","hammer"}){
            var v=Door(weapon,false);
            var t=(MemoryTrial)v.Challenge;
            t.Skip(1);
            var burned=new float[8];
            var landed=new Dictionary<MemoryTrial.Mark,float>();
            var blows=new HashSet<MemoryTrial.Mark>();
            int turned=0,floor=0;
            float now=0;
            for(;now<300 && t.Alive;now+=1f/60){
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,v.Line!="",attack:pad.Attack,guard:pad.Guard,aim:pad.Aim);v.Hero.ChangeHealth(9);
                for(int i=0;i<8;i++){Require(t.Burn[i]>=burned[i] || !t.Alive,$"picture {i} came back");burned[i]=t.Burn[i];}
                foreach(var one in t.Marks){
                    if(one.Kind==MemoryTrial.What.Blow)blows.Add(one);
                    if(!one.Down || one.By<0 || !landed.TryAdd(one,now))continue;
                    Require(landed.All(l=>l.Key==one || now-l.Value>MemoryTrial.Apart-.05f),"two younger kings strike together");
                }
                if(t.Now is MemoryTrial.Turn.Turning or MemoryTrial.Turn.Meadow)Require(t.Marks.TrueForAll(m=>m.Down),"a blow lands while the room turns");
                if(t.Floor!=floor){floor=t.Floor;turned++;}
                Require(v.Hero.Fight.Foes.Length==3,"the youngest one is nobody's enemy");
            }
            Require(!t.Alive,"the fight with "+weapon+" ends");
            Require(blows.Count<=3,$"he paid for {blows.Count} great blows with three pictures");
            Require(turned>=2 && t.Floor==0,"the castle turns, and it turns back");
            Require(t.ChildStep>=1,"he fell before the youngest one had asked");
        }
    }
    /// <summary>He falls to a swing. A flame or a poison that is left on him does not end him.</summary>
    static void Falls()
    {
        var v=Door("sword",true);
        var t=(MemoryTrial)v.Challenge;
        t.Skip(3);
        bool Until(float seconds,Func<bool> done)
        {
            for(int i=0;i<60*seconds && !done();i++){var pad=Footwork.Careful(v,t);v.Step(1f/60,pad.Move,v.Line!="",attack:pad.Attack,aim:pad.Aim);v.Hero.ChangeHealth(9);}
            return done();
        }
        Require(Until(120,()=>t.ChildStep>=1 && t.Open),"he opens after the youngest one has asked");
        var foe=v.Hero.Fight.Foes[0];
        foe.Life=.5f;foe.Poison=9;
        for(int i=0;i<60*2;i++)v.Step(1f/60,default,false);
        Require(foe.Life>0 && t.Alive,"poison does not end him");
        Require(Until(60,()=>!t.Alive) && v.Line!="" && v.Hero.Fight.Cleared,"a swing ends it, and he speaks");
        // The younger kings can go in any way. Poison ends them too, and the fight goes on.
        v=Door("sword",true);t=(MemoryTrial)v.Challenge;t.Skip(3);
        Require(Until(20,()=>t.Ages.All(a=>!a.Body.Below)),"the younger kings step out");
        foreach(var a in t.Ages)a.Body.Life=0;
        Require(Until(30,()=>t.ChildStep>=1),"the fight goes on when both younger kings are gone at once");
    }
    /// <summary>The false meadow ends when somebody shows the drawing, and also when nobody does.</summary>
    static void Meadow()
    {
        foreach(bool shows in new[]{true,false}){
            var v=Door("sword",true);
            var t=(MemoryTrial)v.Challenge;
            t.Skip(1);
            for(int i=0;i<60*150 && t.Now!=MemoryTrial.Turn.Meadow;i++){var pad=Footwork.Careful(v,t);v.Step(1f/60,pad.Move,v.Line!="",attack:pad.Attack,aim:pad.Aim);v.Hero.ChangeHealth(9);}
            Require(t.Now==MemoryTrial.Turn.Meadow && t.Peaceful,"the meadow comes after the first part");
            for(int i=0;i<60*20 && t.Now==MemoryTrial.Turn.Meadow;i++){
                bool there=shows && v.Line=="" && t.Prompt=="Show drawing";
                v.Step(1f/60,shows && !there?v.Steer(v.Feet,MemoryTrial.Drawing):default,there || v.Line!="");
            }
            Require(t.Now==MemoryTrial.Turn.Tip && t.Part==2,"the meadow ends, drawing shown: "+shows);
            Require(!shows || v.Line=="What drawing?","Pip does not know his drawing");
        }
    }
    /// <summary>Always gives one answer to one question, and finds all others equally good.</summary>
    sealed class Bent(int output):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];guess[output]=9;return guess;}
    }
    /// <summary>After a miss he may take the last light back, once or there and back. Each stroke has a full warning, a short walk leaves it, and then he is open.</summary>
    static void Back()
    {
        int first=MemoryTrial.Plan.First(MemoryTrial.HeadAgain),swings=0,opened=0,west=0,east=0,hits=0;
        foreach(bool late in new[]{false,true})foreach(int part in new[]{1,2})for(int answer=0;answer<3;answer++){
            var v=Door("sword",late);
            var t=(MemoryTrial)v.Challenge;
            t.Skip(part);t.Mind.Brain=new Bent(first+answer);
            var seen=new Dictionary<MemoryTrial.Mark,(float Shown,float Still,float Swing,bool Done)>();
            int here=0;
            for(int i=0;i<60*150 && t.Alive;i++){
                float before=v.Hero.Hearts;
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,v.Line!="",guard:pad.Guard,aim:pad.Aim);
                bool hurt=v.Hero.Hearts<before-.01f;
                v.Hero.ChangeHealth(9);
                var backs=t.Marks.FindAll(m=>m.Kind==MemoryTrial.What.Back);
                Require(backs.Count<=answer,$"{backs.Count} strokes for the answer {answer}");
                foreach(var now in backs){
                    if(!seen.TryGetValue(now,out var old)){
                        old=(0,0,now.Swing,false);
                        if(now.Before==null){
                            here++;
                            var beam=t.Marks.FindLast(m=>m.Kind==MemoryTrial.What.Beam);
                            Require(beam!=null && beam.Down && !hurt && beam.At==now.At && beam.Way==now.Way,"it starts where a light has just missed");
                            Require(t.Marks.TrueForAll(m=>m.Kind==MemoryTrial.What.Back || m.Down),"nothing else falls while the light swings");
                        }else Require(now.Time-now.Before.Time>=.95f,"the two strokes come a second apart");
                    }
                    if(now.Down){
                        if(old.Done)continue;
                        old.Done=true;if(hurt)hits++;
                        Require(old.Shown>=1.4f && old.Still>=.8f,$"a stroke has a full warning, not {old.Shown:F2} s, {old.Still:F2} s of it still");
                        if(now.Before==null){if(now.Swing>0)west++;else east++;}
                        else Require(now.Swing*now.Before.Swing<0 && old.Still>=1.3f,"the way back goes over the other side, and that ground never moves");
                        if(backs.TrueForAll(m=>m.Down)){Require(t.Now==MemoryTrial.Turn.Forget && t.Open && t.Length>=2.5f,"then he is open, not "+t.Now);opened++;}
                    }else if(now.Shown)old=(old.Shown+1f/60,now.Swing==old.Swing?old.Still+1f/60:0,now.Swing,false);
                    seen[now]=old;
                }
            }
            Require(answer>0?here>1:here==0,$"part {part}: {here} lights taken back for the answer {answer}");
            swings+=here;
        }
        Require(opened>=swings-8 && west>0 && east>0,$"{swings} lights, {opened} openings, {west} clockwise and {east} the other way");
        Require(hits*8<=swings,$"a careful traveller is hit by {hits} of {swings} lights that swing");
        // The ground: the side of the old line where nobody went is safe from the first stroke, and the first side from the second.
        var one=new MemoryTrial.Mark{Kind=MemoryTrial.What.Back,At=new(240,60),Way=Vector2.UnitY,Swing=.6f};
        var two=new MemoryTrial.Mark{Kind=MemoryTrial.What.Back,At=new(240,60),Way=Vector2.UnitY,Swing=-1.2f};
        Require(one.Covers(new(220,160)) && !one.Covers(new(260,160)) && !one.Covers(new(120,120)),"the way out is over the old line, or far ahead of the light");
        Require(two.Covers(new(260,160)) && !two.Covers(new(220,160)),"the second stroke spares the ground of the first");
        Console.WriteLine($"PASS Auren took {swings} lights back, each after a miss, with full warnings; {hits} hit a careful traveller, and {opened} times he was open after it");
    }
    /// <summary>With the switch on, the turn of the room comes after one attack or after two, so nobody can count to it. Without it he nearly always waits for two.</summary>
    static void Soon()
    {
        float before=MemoryTrial.EarlyTurn;
        try{
            foreach(float chance in new[]{0,.33f}){
                MemoryTrial.EarlyTurn=chance;
                int soon=0,late=0;
                for(int round=0;round<12;round++){
                    var v=Door("sword",round%2==1);
                    // Each fight gets other dice.
                    v.Progress.Deaths=round;
                    var t=(MemoryTrial)v.Challenge;
                    // This brain never picks the turn by itself.
                    t.Skip(2);t.Mind.Brain=new Bent(1);
                    for(int i=0;i<60*200 && t.Alive;i++){
                        var pad=Footwork.Careful(v,t);
                        v.Step(1f/60,pad.Move,v.Line!="",guard:pad.Guard,aim:pad.Aim);v.Hero.ChangeHealth(9);
                    }
                    soon+=t.TurnedSoon;late+=t.TurnedLate;
                }
                Require(soon+late>=80,$"he turned the room only {soon+late} times");
                float share=soon/(float)(soon+late);
                Require(chance==0?share<.2f:share is >.15f and <.55f,$"chance {chance}: {soon} of {soon+late} turns came after one attack");
                Console.WriteLine($"PASS Auren turns the room early in {soon} of {soon+late} turns, with the chance at {chance*100:F0} %");
            }
            // The early turn has to be as fair as the late one.
            Whole();
            Fair.Run();
        }finally{MemoryTrial.EarlyTurn=before;}
    }
    internal static void Run()
    {
        Back();
        Whole();
        Falls();
        Meadow();
        Fair.Run();
        Soon();
    }
}
