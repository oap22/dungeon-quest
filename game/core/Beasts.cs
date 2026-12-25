using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using V=System.Numerics.Vector2;

/// <summary>One moment of a creature. Idle frames run 0 to 7, windup 8 to 10, strike 11 and 12, and 13 is on the way back from a strike.</summary>
/// <param name="Stands">All feet stay on the ground. It only breathes.</param>
readonly record struct Pose(int Frame,int Rank=0,bool Stands=false)
{
    public static Pose At(float clock,float wind,float hit,int rank=0)=>new(
        hit>0?hit>.5f?11:12:wind>0?8+Math.Min(2,(int)(wind*3)):(int)(clock*8)&7,rank);
    public float Wind=>Frame is >=8 and <=10?(Frame-7)/3f:0;
    public float Hit=>Frame==11?1:Frame==12?.6f:Frame==13?.3f:0;
    float Phase=>Frame<8?Frame*MathF.Tau/8:0;
    public float Step=>Stands?0:Sway;
    public float Lift=>Stands?0:MathF.Cos(Phase);
    /// <summary>For a tail or a branch, which also moves while the feet stand still.</summary>
    public float Sway=>MathF.Sin(Phase);
    /// <summary>The same, one frame late, for whatever hangs and follows.</summary>
    public float Trail=>Frame<8?MathF.Sin(Phase-MathF.Tau/8):0;
    /// <summary>Like Step but at an even speed, so that a foot on the ground does not slide.</summary>
    public float Reach=>Stands || Frame>7?0:Frame<3?Frame/2f:Frame<7?2-Frame/2f:-.5f;
    /// <summary>How high a foot is, from 0 to 1. Direction 1 is the foot that moves forward with Reach, and -1 the other one.</summary>
    public float Foot(int way)=>Stands || Frame>7?0:Math.Max(0,way*MathF.Cos(Phase));
    public float Breath=>Frame<8?MathF.Sin(Phase)*.8f:0;
}

/// <summary>Every sculpted species and the size of its cell.</summary>
static partial class Bestiary
{
    public record Kind(int Width,int Height,int Foot,int Girth,Action<Clay,Pose> Build,int Crown=0);
    public static readonly Dictionary<string,Kind> All=new();
    static Bestiary(){Grove();River();Third();Road();Household();Keep();Elders();Secrets();Carvings();Bones();Wardens();Glass();Castellans();}
    // Each chapter adds its own species. A build without the chapter skips them.
    static partial void River();
    static partial void Third();
    static partial void Road();
    static partial void Household();
    static partial void Keep();
    static partial void Elders();
    static partial void Carvings();
    static partial void Bones();
    /// <param name="crown">Height of the head, for a creature that hangs from something.</param>
    static void Add(string name,int width,int height,int girth,Action<Clay,Pose> build,int crown=0)=>
        All[name]=new(width,height,height-10,girth,build,crown);

    internal const string Bark="3d2029 64332b 8f4e2f bd763d eab061",Leafy="1d3a35 2c5a3d 4a8042 7fa847 c4da6e",
        Fur="341c2a 572f38 7f4640 ad6c4d dca06c",Steel="232b43 384a63 5a748b 8da9b6 d6e6e2",
        Brass="4c2a2c 7c4831 b2743c e0a451 ffe08f",Bone="5a4a53 8d7a71 bfab8e e5d5a9 fff5d3",
        Ice="20416a 356a9c 5aa1c8 98d5e6 ecfeff",Linen="54403e 866a54 b8976c dfc38f f9e8bd",
        Teal="152f3d 1f4d55 2f7370 53a18e 98d3ab",Stone="2b2637 453d4f 675c68 918584 c2b4a4",
        Ember="5b1a2c 98292c d14c28 f28333 ffc862",Night="1b1830 2b2744 403a5c 5f5878 8b84a0",
        Rust="3f2030 6d3335 9d4c3a cb7647 f0ab6b",Blood="47142a 7c2132 b4383b de684b f9a870",
        Skin="3e3348 5d5566 7f8586 a5b5a3 d4dcc0",Wood="37202b 5c3831 85573f b07f55 d8ad79";
}

public partial class Room
{
    readonly Dictionary<(string,Pose,int),(Image Body,int Crown)> beasts=new();
    readonly Dictionary<Image,Image> hurts=new();
    readonly ConditionalWeakTable<Foe,object> healthy=new();
    // Creatures nearer than the traveller wait until the traveller is drawn.
    readonly List<Action> nearer=new();
    void DrawNearer()
    {
        for(int i=0;i<nearer.Count;i++)nearer[i]();
        nearer.Clear();
    }
    // A beaten creature breaks into rising flecks where it last stood.
    record struct Stand(string Name,Pose Pose,int Side,V Feet,int Lift,string Place,float Seen,float Fell);
    readonly Dictionary<Foe,Stand> lastSeen=new();
    string Place=>visit.Map+visit.Progress.Area+(visit.Map==Visit.Place.Mill?visit.Mill.Room:"");
    void DrawFallen()
    {
        foreach(var (foe,last) in new List<KeyValuePair<Foe,Stand>>(lastSeen)){
            if(last.Seen==clock)continue;
            float fell=last.Fell<0?clock:last.Fell,age=(clock-fell)/.45f;
            if(foe.Life>0 || last.Place!=Place || age is <0 or >=1){lastSeen.Remove(foe);continue;}
            lastSeen[foe]=last with {Fell=fell};
            var kind=Bestiary.All[last.Name];
            var body=new Canvas(Flash(Model(last.Name,last.Pose,last.Side).Body));
            int x=(int)last.Feet.X-cx,y=(int)last.Feet.Y-cy;
            for(int j=0;j<kind.Height;j++)for(int i=0;i<kind.Width;i++){
                var ink=body.GetPixel(i,j);
                uint grain=(uint)(i/2*73856093^j/2*19349663);
                grain=(grain^grain>>13)*2654435761>>28;
                if(ink.A==0 || grain<age*17)continue;
                int rise=(int)(age*age*(10+grain));
                frame.Tint(x-kind.Width/2+i,y-kind.Foot-last.Lift+j-rise,ink,1-age*.5f);
            }
            Dust(x,y,age,0);
        }
    }
    void Sorted(float y,Action draw)
    {
        if(y>visit.Feet.Y)nearer.Add(draw);else draw();
    }
    (Image Body,int Crown) Model(string name,Pose pose,int side)
    {
        if(beasts.TryGetValue((name,pose,side),out var frame))return frame;
        var kind=Bestiary.All[name];
        var clay=new Clay(kind.Width,kind.Height,kind.Foot,side);
        kind.Build(clay,pose);
        return beasts[(name,pose,side)]=(clay.Bake(),kind.Crown>0?kind.Crown:clay.Crown);
    }
    Image Flash(Image body)=>hurts.TryGetValue(body,out var white)?white:hurts[body]=Struck(body);
    /// <summary>Stand a sculpted frame on the ground.</summary>
    /// <param name="lift">Height above the ground. The shadow stays below and shrinks.</param>
    /// <param name="sunk">How much of it is still below the ground.</param>
    void Pedestal(string name,Pose pose,int side,int x,int y,int lift=0,bool hurt=false,int sunk=0)
    {
        var kind=Bestiary.All[name];
        var model=Model(name,pose,side);
        var cell=new Rect2I(0,0,kind.Width,kind.Height);
        var at=new Vector2I(x-kind.Width/2,y-kind.Foot-lift);
        int girth=Math.Max(4,kind.Girth*(70-lift)/70);
        if(sunk>0){
            frame.BlendRect(hurt?Flash(model.Body):model.Body,new(0,0,kind.Width,kind.Foot-sunk),at+new Vector2I(0,sunk));
            return;
        }
        if(lift>0)frame.Contact(x+lift/5,y,girth,girth/3,.44f-lift*.004f);
        else{
            frame.Cast(model.Body,cell,at,kind.Foot,.34f,.5f);
            frame.Contact(x,y,girth,Math.Max(3,girth/4),.5f);
        }
        frame.BlendRect(hurt?Flash(model.Body):model.Body,cell,at);
    }
    /// <summary>A chapter can bring a pose to life: a step that fits the ground, or a climb out of it.</summary>
    partial void Alive(string name,Foe foe,ref Pose pose,int side,ref int sunk);
    /// <summary>What a chapter draws behind and in front of a body, such as things that go around it.</summary>
    partial void Around(string name,Foe foe,Pose pose,int side,int x,int y,int lift,bool front);
    /// <summary>Draw a foe with its flash, knock, dust and life.</summary>
    void Beast(string name,Foe foe,Pose pose,int side,int lift=0,bool bar=true)
    {
        // Whoever is frozen keeps the pose of that moment.
        int sunk=0;
        if(foe.Frozen>0 && lastSeen.TryGetValue(foe,out var still) && still.Name==name){pose=still.Pose;side=still.Side;lift=still.Lift;}
        else Alive(name,foe,ref pose,side,ref sunk);
        lastSeen[foe]=new(name,pose,side,foe.Enemy,lift,Place,clock,-1);
        // Hold contact on the blade, then catch up with the simulation.
        float knock=Math.Clamp((foe.Flash-.04f)/.12f,0,1);
        var recoil=foe.Recoil;
        if(foe.Flash>0 && recoil.LengthSquared()<4)recoil=V.Normalize(foe.Enemy-visit.Feet+new V(.01f,0))*3;
        var feet=foe.Enemy-(foe.Flash>0?recoil*knock*knock:V.Zero);
        int x=(int)MathF.Round(feet.X)-cx,y=(int)MathF.Round(feet.Y)-cy;
        Around(name,foe,pose,side,x,y,lift,false);
        Pedestal(name,pose,side,x,y,lift,foe.Flash>.09f,sunk);
        if(sunk==0)Rime(foe,Model(name,pose,side).Body,x-Bestiary.All[name].Width/2,y-Bestiary.All[name].Foot-lift);
        Around(name,foe,pose,side,x,y,lift,true);
        int crown=Model(name,pose,side).Crown+lift-sunk;
        if(pose.Hit>0 && lift==0 && !pose.Stands)Dust(x-side*8,y,(clock*2.6f)%1,side);
        if(foe.Flash>0){
            if(lift==0)Dust(x,y,1-foe.Flash/.16f,0);
            Burst(x,y-Math.Min(24,crown/2),foe.Flash/.16f,foe.HeavyHit);
        }
        float full=(float)healthy.GetValue(foe,f=>f.Life);
        if(foe.Life>full){healthy.AddOrUpdate(foe,foe.Life);full=foe.Life;}
        if(bar && foe.Life<full)LifeBar(x,y-crown-8,foe.Life/full,foe.Flash>0);
    }
    void LifeBar(int x,int y,float part,bool flash)
    {
        Box(x-12,y,24,5,"130d1c");Box(x-11,y+1,22,3,"3b2233");
        int fill=(int)Math.Ceiling(22*Math.Clamp(part,0,1));
        Box(x-11,y+1,fill,3,flash?"fff3c8":"b93445");
        if(!flash)Box(x-11,y+1,fill,1,"f58468");
    }
    // Small puffs roll away from a foot. Direction 0 spreads both ways.
    void Dust(int x,int y,float age,int side)
    {
        if(age is <0 or >=1)return;
        for(int i=0;i<(side==0?6:4);i++){
            int way=side==0?i%2*2-1:-side;
            int a=x+way*(int)(4+i*(side==0?1.6f:4)+i*i%3+(6+i*2)*age),b=y-(int)((3+i%3*3)*age)+i%3-1;
            int r=Math.Max(1,3-i/3-(int)(age*2.2f));
            for(int v=-r;v<=0;v++)for(int u=-r;u<=r;u++)
                if(u*u+v*v<=r*r)frame.Tint(a+u,b+v,Canvas.Ink(v<=-r+1 && u<=0?"e2d5ba":"a9987f"),.75f*(1-age*.6f));
        }
    }
    // A sharp star on contact, then sparks that fly out and thin.
    void Burst(int x,int y,float left,bool heavy)
    {
        float age=1-left;
        if(age<.4f){
            int r=heavy?11:8;
            for(int i=-r;i<=r;i++){
                int w=(r-Math.Abs(i))/4;
                Box(x+i,y-w,1,2*w+1,"fffbe2");Box(x-w,y+i,2*w+1,1,"fffbe2");
            }
        }
        for(int i=0;i<(heavy?11:8);i++){
            float a=i*2.4f+.4f,far=(heavy?25:18)*(.45f+.6f*age)-(i%3)*3,tail=1+left*(heavy?9:7);
            float c=MathF.Cos(a),s=MathF.Sin(a)*.85f;
            Stroke(x+(int)(c*(far-tail)),y+(int)(s*(far-tail)),x+(int)(c*far),y+(int)(s*far),1,age<.55f?"ffdb7c":"f2803c");
            Box(x+(int)(c*far),y+(int)(s*far),2,2,age<.55f?"fffbe2":"ffc460");
        }
    }
}
