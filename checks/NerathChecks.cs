using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Nerath: arms in the fog, the face, and the breath that breaks.</summary>
static class NerathChecks
{
    /// <summary>A save before the door of the deepest room under the cathedral.</summary>
    internal static JsonNode Deep()=>Below("undertow",5,new[]{0,1,6,2,3,4,5},new[]{"Map","Tidehook","Star Chart","Flood Valve"},"trident");
    /// <summary>A save in one room of a dungeon.</summary>
    /// <param name="found">What the rooms before it held.</param>
    /// <param name="gear">What lies in the pack because of that.</param>
    internal static JsonNode Below(string door,int room,int[] visited,string[] found,params string[] gear)
    {
        var save=HallChecks.Hall("grove/0");
        var progress=save["Progress"];
        progress["Area"]=door+"/"+room;
        progress["Visited"]=new JsonArray(visited.Select(i=>(JsonNode)(door+"/"+i)).ToArray());
        progress["Taken"]=new JsonArray(found.Select(id=>(JsonNode)(door+":"+id)).ToArray());
        for(int i=0;i<gear.Length;i++)save["Items"][i]=gear[i];
        return save;
    }
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Deep(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Azhar","Ylvara"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Nerath",Door,new[]{"Press","Sweep","Held Breath","Ink","Beak"},1.1f){Tell=t=>((DeepTrial)t).Now.ToString()};
    /// <summary>The first blow is the held breath: it lands when he begins to count. The grasp follows a whole breath, and not a miss.
    /// Who breaks the breath is hit later than it lands, so Grasp below checks that nobody who was hit gets a grasp.</summary>
    internal static readonly BossSuite Suite=new(Fair,"nerath",t=>t is not DeepTrial deep?null:
        deep.Grip is {} grip?new(grip,true,grip.Down):deep.Watched is {} breath?new(breath,false,deep.Counting):null){
        Go=DeepTrial.Plan.First(DeepTrial.HeadGrasp)+1,Stop=DeepTrial.Plan.First(DeepTrial.HeadGrasp),Parts=new[]{2,3},Still=1.2f,
        // A wound is not enough to count as a full opening here. Only the end of the fight is.
        Life=t=>((DeepTrial)t).Reeling?0:1};
    /// <summary>Always gives these answers, and finds all others equally good.</summary>
    sealed class Wants(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];foreach(int one in outputs)guess[one]=9;return guess;}
    }
    static void Require(bool ok,string message){if(!ok)throw new Exception("Nerath check: "+message);}
    /// <summary>After a breath that nobody disturbed, his arms may close on the place where the traveller stood. One side stays free, and then he lies open.</summary>
    static void Grasp()
    {
        var plan=DeepTrial.Plan;
        int held=plan.First(DeepTrial.HeadTurn)+2,grasp=plan.First(DeepTrial.HeadGrasp),gap=plan.First(DeepTrial.HeadGap),all=0,caught=0;
        var free=new HashSet<int>();
        // The travellers wait in different places, also next to the walls.
        var places=new Vector2[]{new(240,206),new(60,200),new(420,200),new(240,262),new(90,262),new(400,150),new(150,214)};
        foreach(bool late in new[]{false,true})foreach(int part in new[]{2,3})foreach(int side in Enumerable.Range(0,4))foreach(var place in places)foreach(string way in new[]{"out","stay","never","break"}){
            var v=Door("sword",late);
            var t=(DeepTrial)v.Challenge;
            t.Skip(part);t.Mind.Brain=new Wants(held,grasp+(way=="never"?0:1),gap+side);
            DeepTrial.Clutch old=null;Vector2 stood=default;Vector2[] spots=null;
            float first=0,opened=-1;bool broke=false,fell=false;
            for(int i=0;i<60*16 && t.Alive;i++){
                float now=i/60f,before=v.Hero.Hearts;
                // Nobody else is on the way while he looks.
                var pad=way=="break" && t.Counting?new Pad(new(place.X<240?1:-1,0)):t.Now==DeepTrial.Turn.Held?default:way=="stay" && t.Grip!=null?default:way!="stay" && t.Threats().Any()?Footwork.Careful(v,t):
                    new Pad(Vector2.Distance(v.Feet,place)<4?default:Vector2.Normalize(place-v.Feet));
                var turn=t.Now;
                if(t.Counting)stood=v.Feet;
                v.Step(1f/60,pad.Move,false,aim:pad.Aim);
                bool hurt=v.Hero.Hearts<before-.01f;
                v.Hero.ChangeHealth(9);
                if(turn==DeepTrial.Turn.Held && hurt)broke=true;
                if(t.Now==DeepTrial.Turn.Held && turn!=t.Now)broke=false;
                var grip=t.Grip;
                if(grip!=null && grip!=old){
                    all++;first=now;fell=false;spots=(Vector2[])grip.Spots.Clone();
                    Require(way!="never","he reaches although he chose the chest");
                    Require(!broke && turn==DeepTrial.Turn.Held,"he reaches only after a breath that nobody broke");
                    Require(grip.Covers(stood),"the arms close on the place where the traveller stood");
                    Require(grip.Length>=1.2f,$"the grasp has a full warning, not {grip.Length:F2} s");
                    // There is a way out, over free ground, that takes far less time than the warning.
                    float least=Enumerable.Range(0,64).Min(k=>{
                        var d=new Vector2(MathF.Cos(k*MathF.Tau/64),MathF.Sin(k*MathF.Tau/64));
                        for(float far=3;far<120;far+=3){var p=stood+d*far;if(!v.Hero.Fight.Clear(p,stood) || Vector2.Distance(v.Hero.Fight.Constrain(p),p)>.5f)return 999;if(!grip.Covers(p))return far;}
                        return 999;
                    });
                    Require(least/StreetRun.Speed<=grip.Length-.6f,$"a way out within the warning at {stood}, not {least:F0} pixels");
                    free.Add(t.GapSide);
                }
                if(grip is {Down:false})Require(grip.Spots.SequenceEqual(spots),"the marked ground stands still from the first moment");
                if(turn==DeepTrial.Turn.Grasp && old is {Down:true} && !fell){
                    fell=true;
                    Require(now-first>=1.2f,"the arms fall too soon");
                    if(way=="stay"){Require(hurt,"who stands still in the grasp is hit");caught++;}
                    else Require(!hurt,"who walks out is not hit");
                }
                if(t.Now==DeepTrial.Turn.Out && turn==DeepTrial.Turn.Grasp){
                    opened=t.Time;
                    Require(opened>=2.5f && t.Target!=null,"after the grasp he lies open");
                }
                old=grip;
            }
            Require(way is "never" or "break" || opened>0,$"no grasp in part {part} at {place}, side {side}");
        }
        Require(caught>0 && free.Count==4,"every side can be the free one");
        // A save from before he had these answers keeps its lessons.
        var memory=Grudge.Fresh(plan.Cells-12);
        memory.Learn(1,3,1);memory.Grow(plan.Cells);
        Require(memory.Valid(plan.Cells) && memory.Shift(3)>0,"an older memory grows and keeps its lessons");
        Console.WriteLine($"PASS {all} grasps, each after a breath that nobody broke, with a full warning and a free side, and then he lies open");
    }
    internal static void Run()
    {
        // Without blessings, because The Hush hides a traveller who stands still.
        int limit=Visit.CarryLimit;
        Visit.CarryLimit=0;
        try{Grasp();}finally{Visit.CarryLimit=limit;}
        Fair.Run();
    }
}
