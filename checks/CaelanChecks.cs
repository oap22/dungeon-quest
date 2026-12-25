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
    internal static readonly BossFair Fair=new("Caelan",Door,new[]{"Charge","Long Swing","One Candle","Waiting Sword","Turned Blade","Hush","Hard Swing","Hard Cut"},1.1f){Tell=t=>((DinnerTrial)t).Now.ToString()};
    static readonly int again=DinnerTrial.Plan.First(DinnerTrial.HeadAgain);
    /// <summary>His turn with the near cut and with the far cut, each with the same questions. See BossSuite.
    /// An opening may end early only after the traveller has taken all the life that one opening gives, or has broken a plate.</summary>
    internal static readonly BossSuite Suite=new(Fair,"caelan",t=>((DinnerTrial)t).Stroke is {} one?new(one,one.Turned,one.Down):null){Go=again+1,Stop=again,Parts=new[]{1,2},Life=t=>((DinnerTrial)t).Spent || ((DinnerTrial)t).Hushing?0:1},Far=Suite with{Go=again+2};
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
    /// <summary>A strip that is aimed at the feet reaches someone who stands with their back to a wall.</summary>
    static void Walls()
    {
        // From the west the way to the south wall passes close by the corner of a table, so those two places get many fights.
        for(int n=0;n<35;n++){
            var at=new Vector2[]{new(240,278),new(200,278),new(-16,170),new(496,170),new(240,40)}[n<5?n:n%2];
            var v=Door("sword",true);
            v.Progress.Deaths=n/5;v.EnterHall();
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
                if(!falls || !one.Down || SetTables.Between(one.From,at))continue;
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
    /// <summary>Always gives these answers, and finds all others equally good.</summary>
    internal sealed class Bent(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];foreach(int one in outputs)guess[one]=9;return guess;}
    }
    /// <summary>The shortest straight walk out of marked ground, in pixels.</summary>
    static float Need(Visit v,DinnerTrial.Mark one)
    {
        float least=999;
        for(int i=0;i<64;i++)for(float far=0;far<least;far+=2){
            var p=v.Feet+new Vector2(MathF.Cos(i*MathF.Tau/64),MathF.Sin(i*MathF.Tau/64))*far;
            if(Vector2.Distance(v.Hero.Fight.Constrain(p),p)>.5f)break;
            if(!one.Covers(p)){least=far;break;}
        }
        return least;
    }
    /// <summary>The suite asks what is the same for every follow-up. This is his own: which cut it is, how far the way out is, and that he stops in the last part.</summary>
    static void Turns()
    {
        int first=DinnerTrial.Plan.First(DinnerTrial.HeadAgain);
        float worst=0;
        for(int part=1;part<=3;part++)for(int answer=0;answer<3;answer++)foreach(bool careful in new[]{true,false}){
            var v=Door("sword",answer==1);
            var t=(DinnerTrial)v.Challenge;
            t.Skip(part);
            t.Mind.Brain=new Bent(first+answer);
            var random=new Random(part*3+answer);
            Vector2 way=default;
            DinnerTrial.Mark last=null;
            int turns=0;
            string where=$"part {part}, answer {answer}";
            for(int i=0;i<60*80 && t.Alive;i++){
                var pad=Footwork.Careful(v,t);
                if(!careful){if(i%25==0){float a=random.Next(8)*MathF.PI/4;way=random.Next(4)==0?default:new(MathF.Cos(a),MathF.Sin(a));}pad=new(way);}
                v.Step(1f/60,pad.Move,false,aim:pad.Aim);v.Hero.ChangeHealth(9);
                if(t.Stroke is not {Turned:true} now)continue;
                if(now!=last){
                    turns++;last=now;
                    Require(now.Inner>0==(answer==2) || answer==1,"another cut than he chose: "+where);
                }
                // The ground has just stopped moving. From here a slow diagonal walk must be enough.
                if(now.Time>now.Set || now.Time<=now.Set-1f/59)continue;
                float need=Need(v,now);
                worst=Math.Max(worst,need);
                Require(need<=StreetRun.Speed*.85f*.8f*.95f,$"{need} px to walk out of a turn at {v.Feet}: "+where);
            }
            Require(answer==0 || part==3?turns==0:turns>(careful?2:0),$"{turns} turns: "+where);
        }
        Console.WriteLine($"PASS Caelan turns on his heel, and the longest way out is {worst:F0} px");
    }
    internal static void Run()
    {
        Kneels();
        Tables();
        Walls();
        Noise();
        Falls();
        Turns();
        Far.Run();
        Fair.Run();
    }
}
