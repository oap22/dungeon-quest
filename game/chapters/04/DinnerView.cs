using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Sir Caelan from what its rules hand over.
public partial class Room
{
    float dinnerClock=-9,dinnerDark;
    int dinnerSide=-1;
    // How far he has walked towards the other side, and where he was.
    float dinnerWay;
    V dinnerAt;
    readonly float[] dinnerFlames=new float[6];
    // Cells of two pixels, enough for the whole room: a long run goes from one wall to the other.
    const int MarkWide=(Arena.Right-Arena.Left)/2+2,MarkHigh=(Arena.Bottom-Arena.Top)/2+2;
    readonly bool[] markCells=new bool[MarkWide*MarkHigh];
    /// <summary>The light finds everybody at his four tables. After his last words they stand around the traveller.</summary>
    void DinnerGuests()
    {
        if(visit.Hero.Dawn<=0)return;
        if(visit.CandlesOut){Closer(5);return;}
        for(int i=0;i<SetTables.Plates.Length;i++){
            var at=SetTables.Plates[i];
            // The plate at the end of the last table has nobody.
            if(i<SetTables.Plates.Length-1 && visit.Hero.Shows(at))LitGuest((int)at.X,(int)at.Y-12,28+i*5%8,DawnLeft,true,i);
        }
    }
    void DinnerScene(DinnerTrial t)
    {
        float dt=clock-dinnerClock;
        bool fresh=dt is <0 or >.5f;
        dinnerClock=clock;
        // When he falls, the candle that he lit for the traveller goes out first.
        int left=Sconce();
        CathedralThings();
        for(int i=0;i<6;i++){
            bool lit=t.Lit[i] && (t.Alive || (i==t.Gift?left>=4:left>=2)) || visit.Progress.Blessed;
            float to=lit?1:0;
            dinnerFlames[i]=fresh?to:Mathf.MoveToward(dinnerFlames[i],to,Math.Max(0,dt)*(lit?1.6f:5));
            DinnerCandle(i,dinnerFlames[i],t.Hushing?.8f:0);
        }
        for(int i=0;i<t.Broken.Length;i++)if(t.Broken[i])BrokenPlate(i,t.Noise is {} n && n.Plate==i?n.Age:9);
        if(t.Alive || left>0 || visit.Progress.Blessed)DinnerSteam();
        if(!visit.Progress.Armor && visit.Hero.Fight.Cleared)ItemIcons.Draw(frame,"armor",155,130);
        if(visit.Progress.Blessed)return;
        // His last words are said on one knee. After them there is only the dark.
        bool here=t.Alive || t.Gift>=0 && left>=4;
        var pose=DinnerPose(t);
        var one=t.Stroke;
        int side=DinnerSide(t);
        if(one is {Down:false})MarkGround(one,.16f);
        if(here && (!t.Unseen || visit.Hero.Shows(t.At)))Sorted((int)t.At.Y,()=>DrawCaelan(t.At,side,pose,t.Hurt));
        float lights=dinnerFlames.Sum();
        float dark=!t.Alive?left>0?.9f:.62f:t.Kneeling?.4f:t.Part switch{1=>.45f,2=>.9f-.05f*lights,_=>.93f};
        dinnerDark=fresh?dark:Mathf.MoveToward(dinnerDark,dark,Math.Max(0,dt)*.5f);
        nearer.Add(()=>{
            if(dinnerDark>.01f){
                var pools=new List<(V,float,float)>{(visit.Feet-new V(0,12),58,.72f)};
                for(int i=0;i<6;i++)if(dinnerFlames[i]>.05f)pools.Add((SetTables.Candles[i]+new V(0,8),SetTables.Light,dinnerFlames[i]));
                CandleDark(dinnerDark,pools.ToArray());
            }
            DinnerGuests();
            if(one is {Down:false})MarkGround(one,.2f,true);
            if(one is {Down:true})Swept(one);
            if(t.Smoke is {} smoke)CandleSmoke(smoke.Candle,smoke.Lean,smoke.Age/3);
            if(t.Noise is {} noise)NoiseRings(SetTables.Plates[noise.Plate],noise.Age);
            if(!here)return;
            if(t.Now!=DinnerTrial.Turn.Hide){
                // In the last part the sword shines before each swing.
                float shine=t.Part==3 && one is {Down:false}?Math.Clamp(one.Progress*1.4f,0,1):t.Unseen?.5f:0;
                if(t.Unseen || t.Part==3)WaitingEdge(t.At,side,pose);
                SwordEdge(t.At,side,pose,shine);
            }
            if(t.Open)Ring(t.Flesh-new V(0,28),34+1.5f*MathF.Sin(clock*6),t.Hurt?"ffffff":"ffd25e");
        });
        if(t.Alive && !t.Kneeling && t.Now!=DinnerTrial.Turn.Kindle)BossBar(t.LifeLeft,t.Open?"f6ce60":t.Hard?"e0b669":"ca425a",t.Hurt);
    }
    /// <summary>He turns with his blow. The marked ground follows the traveller, and so does he.</summary>
    int DinnerSide(DinnerTrial t)
    {
        if(t.Stroke is {} one){if(MathF.Abs(one.Way.X)>.2f)dinnerSide=one.Way.X<0?-1:1;}
        // He turns to a candle, and to nobody when he kneels.
        else if(!t.Alive || t.Kneeling || t.Now is DinnerTrial.Turn.Reach or DinnerTrial.Turn.Kindle)dinnerSide=t.Side;
        else if(t.Side==dinnerSide)dinnerWay=0;
        else{
            // He stays as he landed until he walks that way, or until the traveller is well across from him.
            if(MathF.Abs(t.At.X-dinnerAt.X)<8)dinnerWay=Math.Max(0,dinnerWay+(t.At.X-dinnerAt.X)*t.Side);
            bool across=(visit.Feet.X-t.At.X)*t.Side>24 && t.Now is not (DinnerTrial.Turn.Tired or DinnerTrial.Turn.Listen or DinnerTrial.Turn.Looks);
            // The cape hangs straight at two moments of a step. He turns in one of them.
            if((dinnerWay>8 || across) && ((int)(clock*(t.Hushing?13:8))&3)==0){dinnerSide=t.Side;dinnerWay=0;}
        }
        dinnerAt=t.At;
        return dinnerSide;
    }
    Pose DinnerPose(DinnerTrial t)
    {
        int walk=(int)(clock*(t.Hushing?13:8))%8,idle=Bestiary.RestFrame(clock);
        if(!t.Alive || t.Kneeling)return new(0,Bestiary.Kneels);
        if(t.Now==DinnerTrial.Turn.Kindle)return t.Kindled<=0?new(t.Moving?walk:idle,Bestiary.Unguarded):t.Kindled>1.35f?new(0,Bestiary.Kneels):new(1,Bestiary.Kindles);
        if(t.Stroke is {Down:true} blow)return new(blow.Time>-.13f?11:12,Bestiary.CaelanCut(blow.Way));
        if(t.Stroke is {} one)return new(one.Progress<.35f?8:one.Progress<.7f?9:10,t.Hushing && one.Progress<.5f?Bestiary.Hurries:Bestiary.Unguarded);
        return t.Now switch{
            DinnerTrial.Turn.Reach=>t.Lights?new(1,Bestiary.Kindles):new((int)(clock*3)%3,Bestiary.Snuffs),
            DinnerTrial.Turn.Listen or DinnerTrial.Turn.Looks=>new(idle,Bestiary.Listens),
            DinnerTrial.Turn.Tired=>new(Bestiary.RestFrame(clock*1.35f),Bestiary.Spent),
            _=>new(t.Moving?walk:idle,t.Hushing?Bestiary.Hurries:t.Part==1?Bestiary.Guarded:Bestiary.Unguarded)};
    }
    /// <summary>The exact ground of one blow. After the dark it is drawn again, but not over the people.</summary>
    void MarkGround(DinnerTrial.Mark one,float fill,bool over=false)
    {
        const int n=MarkWide;
        float far=one.Long>0?one.Long+14:one.Wide+2;
        var middle=one.Long>0?one.From+one.Way*one.Long/2:one.From;
        float half=one.Long>0?far/2+one.Wide:far;
        int x0=(int)Math.Max(Arena.Left,middle.X-half)&~1,y0=(int)Math.Max(SetTables.WallFoot,middle.Y-half)&~1;
        int wide=Math.Min(MarkWide,((int)Math.Min(Arena.Right,middle.X+half)-x0)/2+1),high=Math.Min(MarkHigh,((int)Math.Min(Arena.Bottom,middle.Y+half)-y0)/2+1);
        if(wide<=0 || high<=0)return;
        for(int j=0;j<high;j++)for(int i=0;i<wide;i++){var p=new V(x0+i*2,y0+j*2);markCells[j*n+i]=one.Covers(p) && !SetTables.Blocks(p);}
        var hero=visit.Feet;
        bool Body(int x,int y)=>over && Math.Abs(x-hero.X)<9 && y>hero.Y-32 && y<hero.Y+2;
        string edge=Warning(one.Progress);
        var warm=Canvas.Ink(edge);
        // The light runs out from him as the blow comes near.
        float run=one.Progress*(one.Long>0?far:one.Wide);
        for(int j=0;j<high;j++)for(int i=0;i<wide;i++){
            if(!markCells[j*n+i])continue;
            int x=x0+i*2,y=y0+j*2;
            if(Body(x,y))continue;
            bool rim=i==0 || j==0 || i==wide-1 || j==high-1 || !markCells[j*n+i-1] || !markCells[j*n+i+1] || !markCells[j*n-n+i] || !markCells[j*n+n+i];
            if(rim)Box(x,y,2,2,edge);
            else{
                float a=V.Distance(new(x,y),one.From)<run?fill*1.5f:fill*.6f;
                for(int k=0;k<4;k++)frame.Tint(x+k%2,y+k/2,warm,a);
            }
        }
    }
    /// <summary>The way that the sword went.</summary>
    void Swept(DinnerTrial.Mark one)
    {
        float age=Math.Clamp(-one.Time/.32f,0,1),power=1-age;
        var ink=Canvas.Ink("f4f8ff");
        if(one.Long>0){
            var side=new V(-one.Way.Y,one.Way.X);
            for(float d=one.Long*age*.8f;d<one.Long;d++)for(int k=-3;k<=3;k++){
                float w=one.Wide*.8f*k/3*(d/one.Long);
                var p=one.From+one.Way*d+side*w-new V(0,14);
                frame.Tint((int)p.X,(int)p.Y,ink,power*(k==0?.9f:.4f));
            }
            return;
        }
        float middle=MathF.Atan2(one.Way.Y,one.Way.X),half=MathF.Acos(one.Cosine);
        for(float a=-half;a<=half*(age*4>1?1:age*8-1);a+=.012f)for(int k=0;k<14;k++){
            float r=one.Wide-k*1.1f;
            frame.Tint((int)(one.From.X+MathF.Cos(middle+a)*r),(int)(one.From.Y-6+MathF.Sin(middle+a)*r),ink,power*.5f*(1-k/14f));
        }
    }
}
