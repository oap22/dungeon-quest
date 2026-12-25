using System;
using System.Linq;
using System.Numerics;

/// <summary>Who serves in the Castle of the Veil.</summary>
internal static class MaskFolk
{
    internal static Fiend[] Hall(string hall)=>hall switch{
        "Gallery of Eyes"=>new Fiend[]{new MaskedGuard(170,110,3),new MaskedGuard(310,110,3)},
        "Armory"=>new Fiend[]{new MaskSewer(240,95,4),new MaskedGuard(170,130,2.5f)},
        "Fountain Garden"=>new Fiend[]{new HalfForgotten(200,110,2.5f,0),new HalfForgotten(300,120,2,2)},
        "Treasury"=>new Fiend[]{new BehindPaper(240,4)},
        "Ballroom"=>new Fiend[]{new HalfForgotten(170,110,3,0),new HalfForgotten(310,110,2.5f,1),new HalfForgotten(240,90,2,2)},
        "Primordial Bridge"=>new Fiend[]{new BehindPaper(150,4),new BehindPaper(330,4)},
        _=>null
    };
}

/// <summary>The king's face over a face that is blank. Take the mask off, and it sits down.</summary>
internal sealed class MaskedGuard(float x,float y,float life):Fiend("King's Guard",x,y,life)
{
    /// <summary>Its last blow came right after the one before.</summary>
    internal bool Second;
    internal override Timing Blow=>new(.85f,.16f,.85f);
    internal override Ground Cover=>new(global::Cover.Arc,50,.95f);
    internal override float Pause=>Second?.75f:.2f;
    internal override bool Wants(float far)=>far<44 && Turning<=0;
    internal override void Wander(float far,float dt){if(far>32 && Turning<=0)Approach(60,dt);}
    internal override void Over()=>Second=!Second;
    /// <summary>It heard the needle come out of the wall, and it turns round.</summary>
    internal float Turning;
    internal const float TurnSeconds=2.2f,TouchSeconds=1.3f;
    /// <summary>Seconds since it sat down.</summary>
    internal float Sits {get;private set;}
    /// <summary>The mask on the floor is in pieces. Nobody can sew it on again.</summary>
    internal bool Broken {get;private set;}
    internal Vector2 Mask=>Body.Enemy+new Vector2(14,5);
    bool ready;
    // The blank face has nothing to fight for.
    internal override void Bared(){Body.Life=0;Body.Sat=true;}
    internal override void Tick(float dt)=>Turning=Math.Max(0,Turning-dt);
    internal override void Lie(StreetRun hero,Inventory gear,float dt)
    {
        if(!Fell){Sits=0;ready=Broken=false;return;}
        Sits+=dt;
        // The swing that beat it does not break the mask as well.
        ready|=hero.SwingTime<=0;
        if(Broken || !ready || !hero.Hits(Mask-hero.Feet,gear))return;
        Broken=hero.Touched=true;
    }
}

/// <summary>It sews a new mask on each guard that sits. It has one for you too.</summary>
internal sealed class MaskSewer(float x,float y,float life):Fiend("Binder",x,y,life)
{
    internal const float Sews=2.4f,Wears=4;
    /// <summary>The guard that gets a new mask, and how much of the work is done.</summary>
    internal Fiend Patient;
    internal float Sewn;
    /// <summary>Seconds that you still wear a mask.</summary>
    internal float Mask;
    internal override Timing Blow=>new(1.1f,.2f,1.1f);
    internal override Ground Cover=>new(global::Cover.Line,132,8);
    internal override float Pause=>1.1f;
    internal override bool Wants(float far)=>Patient==null && far<122;
    internal override void Tick(float dt)
    {
        Mask=Math.Max(0,Mask-dt);
        if(Body.Attack>0 || Awake<0)return;
        Patient??=Horde.Pack.Where(f=>f is MaskedGuard {Broken:false} && f.Fell && !f.Body.Walked).MinBy(f=>Vector2.Distance(f.Body.Enemy,Body.Enemy));
        // A blow stops the needle, and it has to begin again.
        if(Body.Flash>0)Sewn=0;
        if(Patient is MaskedGuard {Broken:true}){Patient=null;Sewn=0;}
        if(Patient==null || Vector2.Distance(Patient.Body.Enemy,Body.Enemy)>30)return;
        Sewn+=dt/Sews;
        if(Sewn<1)return;
        Patient.Body.Life=1.5f;Patient.Fell=false;Patient.Body.Attack=0;Patient.Body.Dreamless=Patient.Body.Sat=false;Patient.Rest=.9f;
        Patient=null;Sewn=0;
        Rest=1.5f;
    }
    internal override void Wander(float far,float dt)
    {
        if(Patient!=null){
            if(Vector2.Distance(Patient.Body.Enemy,Body.Enemy)>26)Walk(Horde.Steer(Body.Enemy,Patient.Body.Enemy),62,dt);
        }else if(far<64)Walk(-Aim,46,dt);
        else if(far>116)Approach(46,dt);
    }
    internal override void Landed(bool guarded){if(!guarded)Mask=Wears;}
}

/// <summary>Almost nobody remembers them. They are there only while they strike. The smallest one never fights.</summary>
internal sealed class HalfForgotten(float x,float y,float life,int size):Fiend("Unwritten",x,y,life)
{
    internal readonly int Size=size;
    internal bool Small=>Size==2;
    internal override int[] Choices=>Small?Array.Empty<int>():base.Choices;
    internal override string Art=>Kind+(Size==0?"":" "+(Size+1));
    internal override Timing Blow=>new(.9f,.3f,.75f);
    internal override Ground Cover=>new(global::Cover.Arc,Size==0?48:42,1);
    internal override bool Bare=>Striking || Open;
    internal override bool Harmless=>Small;
    internal override bool Wants(float far)=>!Small && far<40;
    internal override void Wander(float far,float dt)
    {
        // The smallest one only wants to be near somebody.
        if(Small){if(far>74)Approach(56,dt);else if(far<48)Walk(-Aim,60,dt);}
        else if(far>28)Approach(56,dt);
    }
    // It leaves when the others are gone.
    internal override void Tick(float dt){if(Small && !Horde.Pack.Exists(f=>f is HalfForgotten {Small:false} && f.Body.Life>0))Body.Life=0;}
}

/// <summary>It is what is behind the wallpaper. The wall swells, then an arm comes out.</summary>
internal sealed class BehindPaper(float x,float life):Fiend("Horror",x,Wall,life)
{
    internal const float Wall=Arena.Top+4;
    /// <summary>The place on the wall where it pushes.</summary>
    internal Vector2 Home=new(x,Wall);
    bool near;
    internal override float Harm=>1;
    internal override float Sight=>400;
    internal override bool Through=>true;
    internal override bool Moves=>false;
    // Close to the wall there is less time.
    internal override Timing Blow=>new(near?1:1.35f,.24f,1.5f);
    internal override Ground Cover=>new(global::Cover.Line,Vector2.Distance(Home,Target)+16,13);
    internal override bool Hidden=>Body.Attack<=0 || Warning;
    internal override float Pause=>near?.6f:1.1f;
    internal override bool Wants(float far)
    {
        if(Math.Abs(Hero.Feet.X-Home.X)>74)return false;
        near=far<92-16*Math.Max(0,-Knows(Habit.Walls));
        return true;
    }
    internal override void Wander(float far,float dt)
    {
        float to=Math.Clamp(Hero.Feet.X,30,450);
        foreach(var other in Horde.Pack)if(other!=this && other.Body.Life>0 && other is BehindPaper b && Math.Abs(b.Home.X-to)<70)to=b.Home.X+(Home.X<b.Home.X?-70:70);
        Home.X+=Math.Clamp(to-Home.X,-70*dt,70*dt);
        Body.Enemy=Home;
    }
    internal override void Lunge(float dt)=>Body.Enemy=Home+Aim*(Cover.Far-10)*Swept;
    internal override void Over()=>Body.Enemy=Home;
    internal override bool Covers(Vector2 spot,float spare=0)
    {
        var gap=spot-Home;
        float along=Vector2.Dot(gap,Aim),off=Math.Abs(gap.X*Aim.Y-gap.Y*Aim.X);
        return along>-8-spare && along<Cover.Far*(Striking && spare==0?Swept:1)+spare && off<Cover.Wide+spare;
    }
    internal override (Vector2,Ground) Marked=>(Home,Cover);
}
