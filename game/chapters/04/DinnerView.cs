using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Sir Caelan from what its rules hand over.
public partial class Room
{
    float dinnerClock=-9,dinnerDark;
    readonly float[] dinnerFlames=new float[6];
    // Cells of two pixels, enough for the whole room: a long run goes from one wall to the other.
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
        if(one is {Down:false})MarkGround(one);
        if(here && (!t.Unseen || visit.Hero.Shows(t.At)))Sorted((int)t.At.Y,()=>DrawCaelan(t.At,t.Side,pose,t.Hurt));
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
            if(one is {Down:false})MarkGround(one,true);
            if(one is {Down:true})Swept(one);
            if(t.Smoke is {} smoke)CandleSmoke(smoke.Candle,smoke.Lean,smoke.Age/3);
            if(t.Noise is {} noise)NoiseRings(SetTables.Plates[noise.Plate],noise.Age);
            if(!here)return;
            if(t.Now!=DinnerTrial.Turn.Hide){
                // In the last part the sword shines before each swing.
                float shine=t.Part==3 && one is {Down:false}?Math.Clamp(one.Progress*1.4f,0,1):t.Unseen?.5f:0;
                if(t.Unseen || t.Part==3)WaitingEdge(t.At,t.Side,pose);
                SwordEdge(t.At,t.Side,pose,shine);
            }
            if(t.Open)Ring(t.Flesh-new V(0,28),34+1.5f*MathF.Sin(clock*6),t.Hurt?"ffffff":"ffd25e");
        });
        if(t.Alive && !t.Kneeling && t.Now!=DinnerTrial.Turn.Kindle)BossBar(t.LifeLeft,t.Open?"f6ce60":t.Hard?"e0b669":"ca425a",t.Hurt);
    }
    Pose DinnerPose(DinnerTrial t)
    {
        int walk=(int)(clock*(t.Hushing?13:8))%8,idle=(int)(clock*2)%2;
        if(!t.Alive || t.Kneeling)return new(0,Bestiary.Kneels);
        if(t.Now==DinnerTrial.Turn.Kindle)return t.Kindled<=0?new(t.Moving?walk:idle,Bestiary.Unguarded):t.Kindled>1.35f?new(0,Bestiary.Kneels):new(1,Bestiary.Kindles);
        if(t.Stroke is {} one)return new(one.Down?11:one.Progress<.35f?8:one.Progress<.7f?9:10,t.Hushing && !one.Down && one.Progress<.5f?Bestiary.Hurries:Bestiary.Unguarded);
        return t.Now switch{
            DinnerTrial.Turn.Reach=>t.Lights?new(1,Bestiary.Kindles):new((int)(clock*3)%3,Bestiary.Snuffs),
            DinnerTrial.Turn.Listen or DinnerTrial.Turn.Looks=>new(idle,Bestiary.Listens),
            DinnerTrial.Turn.Tired=>new(12,Bestiary.Unguarded),
            _=>new(t.Moving?walk:idle,t.Hushing?Bestiary.Hurries:t.Part==1?Bestiary.Guarded:Bestiary.Unguarded)};
    }
    /// <summary>The exact ground of one blow. After the dark it is drawn again, but not over the people.</summary>
    void MarkGround(DinnerTrial.Mark one,bool over=false)
    {
        // A strip starts 10 pixels behind him and ends 12 pixels after its length. See Covers.
        var like=one.Long>0?Omen.Line(one.From-one.Way*10,one.Way,one.Long+22,one.Wide):Omen.Arc(one.From,one.Way,one.Wide,MathF.Acos(Math.Clamp(one.Cosine,-1,1)));
        var on=Ground(("dinner",like),like,p=>one.Covers(p) && !SetTables.Blocks(p),roof:SetTables.WallFoot);
        if(!over){Foretell(on,Matter.Wax,one.Progress);return;}
        // The wax gives a little light of its own, but the people stay in sight.
        int left=(int)visit.Feet.X-8-cx,top=(int)visit.Feet.Y-31-cy;
        for(int j=0;j<33;j++)for(int i=0;i<17;i++)behindWax[j*17+i]=frame.GetPixel(left+i,top+j);
        omenThin=.12f+.26f*dinnerDark;
        Foretell(on,Matter.Wax,one.Progress);
        omenThin=1;
        for(int j=0;j<33;j++)for(int i=0;i<17;i++)frame.SetPixel(left+i,top+j,behindWax[j*17+i]);
    }
    readonly Color[] behindWax=new Color[17*33];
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
