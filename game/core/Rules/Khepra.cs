using System;
using System.Linq;
using System.Numerics;

/// <summary>Khepra, Devourer of Kings. It is older than the city above it. It writes, and what it writes comes true.</summary>
internal sealed class Khepra(Visit visit):Bout(visit,"khepra")
{
    internal enum Do { Wake,Wait,Claw,Sting,Write,Word,Held,Broken,Bare }
    /// <summary>Two claws and three tails. Each one breaks on its own.</summary>
    internal sealed class Limb(Vector2 rest,bool tail){internal readonly Vector2 Rest=rest;internal readonly bool Tail=tail;internal float Left=Tough,Gone;internal Vector2 Fell;internal bool Alive=>Left>0;}
    internal sealed class Sign{internal Vector2 At;internal Limb By;internal int Shape;internal float Ink;internal bool Spoiled;}
    internal const float Tough=6,SignSize=30,ClawSize=36,StingWidth=11;
    internal override float FullLife=>38;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    internal static readonly Vector2 Head=new(240,106);
    internal readonly Limb[] Limbs={new(new(146,112),false),new(new(334,112),false),new(new(126,40),true),new(new(262,20),true),new(new(354,40),true)};
    internal readonly System.Collections.Generic.List<Sign> Signs=new();
    /// <summary>The limb that strikes, writes or is stuck now, and where its end is.</summary>
    internal Limb Busy {get;private set;}
    internal Vector2 Goal {get;private set;}
    /// <summary>One eye closes for every sixth of its life.</summary>
    internal int Eyes=>Beaten?0:(int)MathF.Ceiling(Me.Life/FullLife*6);
    internal override (Vector2 At,Vector2 Half)? Bulk=>(new(240,58),new(82,42));
    internal override float Shore=>80;
    internal override bool Open=>State is Do.Held or Do.Bare || Dizzy>0;
    bool Angry=>Me.Life<=FullLife/2;
    int last=-1,again,word,unwritten=1;
    float wounded;
    Vector2 before;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive(){Me.Enemy=Head;wounded=FullLife;Enter(Do.Wake,1.8f);}
    /// <summary>The practice player walks onto the sign that is wet.</summary>
    internal override Vector2? Errand(Vector2 from)=>State==Do.Write && Signs.Count>0?Signs[^1].At:null;
    protected override void Wounded()
    {
        float harm=wounded-Me.Life;wounded=Me.Life;
        if(State!=Do.Held || Busy==null || Me.Life<=0)return;
        Busy.Left-=harm;
        if(Busy.Left>0)return;
        // It breaks off, and the rest of the beast does not seem to notice.
        Busy.Left=0;Busy.Fell=Goal;Signs.Clear();Enter(Do.Broken,1);
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        foreach(var one in Limbs)if(!one.Alive)one.Gone+=dt;
        bool over=T>=Lasts;
        // What can be hurt best is where its body counts as being.
        Me.Enemy=State==Do.Held?World.Ground(Goal):Head;
        switch(State){
            case Do.Wake:if(over)Enter(Do.Wait,.3f);break;
            case Do.Wait:
                if(!Limbs.Any(l=>l.Alive)){Enter(Do.Bare,99);break;}
                if(Moment(over && Quiet && Sees,dt))Decide(hero);
                break;
            case Do.Claw:
                if(Blows.Any(b=>b.Kind=="claw" && !b.Landed))break;
                Note(hero);Wit.Ended(Landed?1:0);
                // Left and right take turns. The second one stays in the sand.
                var other=Limbs[Busy==Limbs[0]?1:0];
                if(again-->0 && other.Alive && Sees){Busy=other;Landed=false;before=hero.Feet;Grab(0,.8f);break;}
                Enter(Do.Held,Angry?1.5f:1.8f);
                break;
            case Do.Sting:
                if(Blows.Any(b=>b.Kind=="sting" && !b.Landed))break;
                Note(hero);Wit.Ended(Landed?1:0);Enter(Do.Held,Angry?1.3f:1.6f);
                break;
            case Do.Write:Scribe(hero,dt);break;
            case Do.Word:
                if(Blows.Any(b=>b.Kind=="word" && !b.Landed))break;
                Note(hero);Wit.Ended(Landed?1:0);Signs.Clear();Busy=null;Enter(Do.Wait,.8f);
                break;
            case Do.Held:if(over){Signs.Clear();Busy=null;Enter(Do.Wait,Angry?.35f:.6f);}break;
            case Do.Broken:if(over){Busy=null;Enter(Do.Wait,.4f);}break;
        }
        Me.Attack=State is Do.Claw or Do.Sting or Do.Word?1:0;
    }
    /// <summary>Each living tail draws one sign. A traveller who stands on a wet sign spoils it.</summary>
    void Scribe(StreetRun hero,float dt)
    {
        var sign=Signs[^1];
        sign.Ink=Math.Min(1,sign.Ink+dt/(Angry?1.35f:1.6f));
        Goal=sign.At;Busy=sign.By;
        if(sign.Ink>.12f && Vector2.Distance(hero.Feet,sign.At)<SignSize){
            sign.Spoiled=true;Wit.Ended(0);
            Enter(Do.Held,Angry?2.1f:2.5f);
            return;
        }
        if(sign.Ink<1)return;
        var next=Limbs.Where(l=>l.Tail && l.Alive).Skip(Signs.Count).FirstOrDefault();
        if(next!=null){Put(next);return;}
        // The word is whole.
        before=hero.Feet;Landed=false;
        float warn=1.35f,mid=(Shore+Arena.Bottom)/2,half=(Arena.Bottom-Shore)/2+12;
        if(word==0)Strip(240,86);
        else if(word==1){Strip(12,86);Strip(150,56);}
        else{Strip(468,86);Strip(330,56);}
        Enter(Do.Word,warn);
        void Strip(float x,float wide)=>Mark(new(){Shape=Danger.Form.Lane,At=new(x,mid-half),To=new(x,mid+half),Size=wide,Warn=warn,Damage=1.5f,Kind="word"});
    }
    void Put(Limb tail)
    {
        int n=Signs.Count;
        // The signs keep away from the traveller, but never so far that nobody can reach them.
        Vector2 best=default;float score=float.MinValue;
        foreach(var spot in new Vector2[]{new(70,156),new(410,156),new(110,232),new(370,232),new(240,196),new(240,250)}){
            if(Signs.Any(s=>Vector2.Distance(s.At,spot)<50))continue;
            float far=Vector2.Distance(spot,Target),value=-Math.Abs(far-125)+Wit.Roll()*40;
            if(value>score){score=value;best=spot;}
        }
        Signs.Add(new(){At=best,By=tail,Shape=(Moves*3+n)%6});
        Goal=best;Busy=tail;
    }
    static readonly string[] Kinds={"claw","sting","word"};
    void Decide(StreetRun hero)
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],still=Wit.Habits[Habit.Stands];
        bool claws=Limbs[0].Alive||Limbs[1].Alive,tails=Limbs.Any(l=>l.Tail && l.Alive);
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++)
            wish[kind*3+k]=(kind==0?!claws:!tails)?-9:(kind==0?-.12f*far:kind==1?.12f*far:.1f*still)+(k==0?0:(k==1?-side:side)*.32f-.12f)-(kind==last?.35f:0)+(kind==2?unwritten*.3f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        last=pick/3;unwritten=last==2?0:unwritten+1;int lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;Landed=false;before=hero.Feet;
        if(last==0){
            Busy=Limbs[Target.X<240?0:1];if(!Busy.Alive)Busy=Limbs[Busy==Limbs[0]?1:0];
            again=1;Grab(lead,.98f);
        }else if(last==1){
            var living=Limbs.Where(l=>l.Tail && l.Alive).ToArray();
            Busy=living[(int)(Wit.Roll()*living.Length)%living.Length];
            // The sting goes over its own back and far past the traveller.
            var from=new Vector2(Busy.Rest.X,Shore+4);
            Goal=Through(from,Ahead(lead,32),Math.Min(260,Vector2.Distance(from,Target)+46));
            Mark(new(){Shape=Danger.Form.Lane,At=from,To=Goal,Size=StingWidth,Warn=Angry?.88f:1,Kind="sting"});
            Enter(Do.Sting,Angry?.88f:1);
        }else{word=pick%3;Signs.Clear();Put(Limbs.First(l=>l.Tail && l.Alive));Enter(Do.Write,2);}
    }
    void Grab(int lead,float warn)
    {
        Goal=Ahead(lead,30);
        Mark(new(){At=Goal,Size=ClawSize,Warn=warn,Kind="claw"});
        Enter(Do.Claw,warn);
    }
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,Head)/90-1);
    }
    protected override void Fell(){T=0;Busy=null;Signs.Clear();Me.Enemy=Head;}
    protected override void Aftermath(float dt)=>T+=dt;
}
