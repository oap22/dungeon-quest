using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Sir Caelan: tables that nobody walks over, plates that he cannot hear break, and candles that he puts out.</summary>
static class CaelanChecks
{
    /// <summary>A save before the door of the Chamber of the Oath.</summary>
    internal static JsonNode Oath()=>NerathChecks.Below("gardens",9,new[]{0,1,2,3,4,5,6,7,8,9},new[]{"Map","Force","Wisdom","Resolve","Wardens' arms","Vigil","Rest"},"saber","greatshield");
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Oath(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Caelan",Door,new[]{"Charge","Long Swing","One Candle","Waiting Sword","Hush","Hard Swing","Hard Cut"},1.1f){Tell=t=>((DinnerTrial)t).Now.ToString()};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Caelan check: "+message);}
    /// <summary>Plays with these hands until the test is over or the time is up.</summary>
    static bool Until(Visit v,DinnerTrial t,float seconds,Func<bool> done,Func<Pad,Pad> hands=null)
    {
        for(int i=0;i<60*seconds;i++){
            if(done())return true;
            var pad=Footwork.Careful(v,t);
            if(hands!=null)pad=hands(pad);
            v.Step(1f/60,pad.Move,false,attack:pad.Attack,aim:pad.Aim);v.Hero.ChangeHealth(9);
        }
        return done();
    }
    /// <summary>He kneels until the traveller speaks to him, and he does not fight before that.</summary>
    static void Kneels()
    {
        var v=Door("sword",true);
        var t=(DinnerTrial)v.Challenge;
        for(int i=0;i<60*20;i++)v.Step(1f/60,default,false);
        Require(t.Kneeling && t.Peaceful && v.Hero.Hearts==v.Hero.MaxHearts && t.Prompt=="Caelan","he waits on one knee");
        Require(t.Use() && !t.Kneeling && v.Line!="","he speaks before he fights");
    }
    /// <summary>A table is a wall for both of them, in every part.</summary>
    static void Tables()
    {
        for(int part=1;part<=3;part++){
            var v=Door("sword",true);
            var t=(DinnerTrial)v.Challenge;
            t.Skip(part);
            var random=new Random(part);var way=Vector2.UnitX;
            for(int i=0;i<60*60 && t.Alive;i++){
                if(i%40==0){float a=random.Next(8)*MathF.PI/4;way=new(MathF.Cos(a),MathF.Sin(a));}
                v.Step(1f/60,way,false,attack:random.Next(30)==0,aim:way);v.Hero.ChangeHealth(9);
                Require(!SetTables.Blocks(v.Feet) && v.Feet.Y>SetTables.WallFoot,"the traveller stands on a table at "+v.Feet);
                Require(!SetTables.Blocks(t.At) && t.At.Y>SetTables.WallFoot,$"he stands on a table at {t.At} during {t.Now}");
                Require(t.Lit.Any(l=>l),"one candle always burns");
            }
        }
    }
    /// <summary>A table stops a strip on this line, even with only its corner. SetTables.Between takes steps of 4 pixels and can miss a corner.</summary>
    static bool Table(Vector2 from,Vector2 to)
    {
        for(float d=0,far=Vector2.Distance(from,to);d<far;d+=.25f)if(SetTables.Blocks(Vector2.Lerp(from,to,d/far)))return true;
        return SetTables.Blocks(to);
    }
    /// <summary>A strip that is aimed at the feet reaches someone who stands with their back to a wall.</summary>
    static void Walls()
    {
        foreach(var at in new Vector2[]{new(240,278),new(200,278),new(-16,170),new(496,170),new(240,40)}){
            var v=Door("sword",true);
            var t=(DinnerTrial)v.Challenge;
            t.Skip(2);
            int aimed=0;
            for(int i=0;i<60*60;i++){
                if(v.Line!=""){v.Step(1f/60,default,true);continue;}
                // A push would move them from the wall.
                v.Hero.EnterEncounter(v.Hero.Fight,at,6);
                var one=t.Stroke;
                bool falls=one is {Down:false,Long:>0} && (one.Lead==null || one.Lead.Pick==0);
                v.Step(1f/60,default,false);v.Hero.ChangeHealth(9);
                if(!falls || !one.Down || Table(one.From,at))continue;
                aimed++;
                Require(one.Covers(at),$"a strip from {one.From} stops short of {at}");
            }
            Require(aimed>0,"no strip was aimed at "+at);
        }
    }
    /// <summary>A blade that goes through a plate brings him, once for each plate.</summary>
    static void Noise()
    {
        foreach(bool banned in new[]{false,true}){
            var v=Door("sword",true);
            var t=(DinnerTrial)v.Challenge;
            t.Skip(1);
            var plate=SetTables.Plates[4];
            v.Hero.EnterEncounter(v.Hero.Fight,plate+new Vector2(-4,32),6);
            if(banned)(v.Hero.Fight.Foes[0].Cut,v.Hero.Fight.Foes[0].CutTime)=("Hush",30);
            for(int i=0;i<40;i++)v.Step(1f/60,-Vector2.UnitY*.001f,false,attack:i==0,aim:-Vector2.UnitY);
            Require(t.Broken[4] && t.Noise!=null,"the blade breaks the plate");
            Require(t.Hushing==!banned,"the noise brings him, unless his Hush was cut");
            if(banned)continue;
            Require(Until(v,t,6,()=>t.Stroke!=null) && t.Hushing,"he comes to end the noise");
            Require(Until(v,t,3,()=>t.Now==DinnerTrial.Turn.Listen) && t.Open,"he listens after it, and can be hit");
            Require(t.Broken.Count(b=>b)==1,"one swing broke more than was in its way");
        }
    }
    /// <summary>Only a swing ends his oath. Then he lights one candle, and the room keeps it until he has spoken.</summary>
    static void Falls()
    {
        var v=Door("sword",true);
        var t=(DinnerTrial)v.Challenge;
        t.Skip(3);
        Require(Until(v,t,20,()=>t.Open),"he looks at the tables");
        var foe=v.Hero.Fight.Foes[0];
        foe.Life=.5f;foe.Poison=9;
        for(int i=0;i<60*3;i++)v.Step(1f/60,default,false);
        Require(foe.Life>0 && t.Now!=DinnerTrial.Turn.Kindle,"poison does not end his oath");
        int lights=0;
        Require(Until(v,t,60,()=>{if(t.Now==DinnerTrial.Turn.Kindle && t.Kindled>1)lights=t.Lit.Count(l=>l);return !t.Alive;}),"a swing ends it");
        Require(t.Gift>=0 && t.Lit[t.Gift] && lights==2,"he lights a candle for the traveller");
        Require(v.Line!="" && v.Hero.Fight.Cleared,"his last words");
    }
    internal static void Run()
    {
        Kneels();
        Tables();
        Walls();
        Noise();
        Falls();
        Fair.Run();
    }
}
