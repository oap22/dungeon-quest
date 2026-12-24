using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Ylvara from what its rules hand over.
public partial class Room
{
    readonly WinterShape lakeShape=new();
    readonly bool[] lakeBusy=new bool[4];
    float lakeClock=-9;
    static readonly V[] restingHands={new(-118,92),new(118,92),new(-72,140),new(76,144)};
    void LakeScene(LakeTrial t)
    {
        LiftStones();
        if(!t.Alive){
            LakeLights();
            Stones(t);
            if(visit.Has(visit.Chamber.Object) && !visit.Locked)Sorted(104,()=>IceCrown(new(240,104)));
            return;
        }
        var her=PoseHer(t);
        float there=t.Now==LakeTrial.Turn.Look?Math.Clamp(t.Time/1.1f,0,1):1;
        WinterBelow(her,there);
        DrawWindows();
        foreach(var hole in t.Holes)BrokenIce(hole.At,LakeTrial.HoleWide,hole.Mend);
        if(t.Gale is >0)WhiteWind(t.Source,p=>!t.Blown(p),t.GaleProgress);
        foreach(var one in t.Lines){
            if(!one.Down)LineBorder(one);
            IceSpikes(one.Path,one.Down?Math.Min(1.99f,one.Progress):Math.Min(.99f,one.Progress));
        }
        foreach(var one in t.Trail)FrostStep(one);
        foreach(var one in t.Blows){
            if(!one.Shown)continue;
            float age=one.Length-one.Time;
            if(!one.Down){
                ReachMark(one.At,one.Progress);
                // The hand below strikes the ice, and the whole lake answers.
                if(age<.22f)frame.Glow((int)one.At.X,(int)one.At.Y,54,38,Canvas.Ink("ffffff"),.9f*(1-age/.22f));
            }else{
                if(t.Part!=2 || t.Slide!=null)BrokenIce(one.At,17);
                if(one.Time>-.35f){var blow=one;nearer.Add(()=>PressBurst(blow.At,-blow.Time));}
            }
        }
        if(t.Slide is {Shown:true} slide){
            if(!slide.Down){
                SlideMark(t,slide);
                float age=slide.Length-slide.Time;
                Scratches(slide,Math.Min(1,age/SlideBelow),.55f);
            }else{
                Scratches(slide,Math.Min(1,-slide.Time/SlideAbove),1);
                if(slide.Time>-SlideAbove-.12f){var at=slide.Along(-slide.Time/SlideAbove);nearer.Add(()=>PressBurst(at,.05f));}
            }
        }
        Stones(t);
        WinterAbove(her,t.Snow*(1-.97f*t.Still));
        if(t.Still>.02f)StillSnow(t.Still);
        if(t.Gale is <=0){float blows=t.GaleProgress;nearer.Add(()=>WhiteWind(t.Source,p=>!t.Blown(p),blows));}
        float storm=t.Part switch{1=>.75f,2=>.45f,_=>0}*(1-t.Still)*Math.Min(1,t.Snow*1.3f);
        if(storm>.02f)nearer.Add(()=>Snowstorm(storm));
        if(t.Open && (t.Part<3 || t.Felt)){
            var at=t.Flesh-new V(0,t.Part==1?4:16);
            nearer.Add(()=>Ring(at,25+1.5f*MathF.Sin(clock*6),t.Hurt?"ffffff":"ffd25e"));
        }
        if(t.Hurt && t.Part==3 && t.Felt){var at=t.Flesh;nearer.Add(()=>frame.Glow((int)at.X,(int)at.Y-16,40,40,Canvas.Ink("ffffff"),.8f));}
        if(t.Now==LakeTrial.Turn.Look)return;
        BossBar(t.LifeLeft,t.Open && (t.Part<3 || t.Felt)?"f6ce60":"9de9ff",visit.Hero.Fight.Foes[0].Flash>0);
    }
    /// <summary>How long the hand below and the real hand need for the whole way of a slide.</summary>
    const float SlideBelow=.4f,SlideAbove=.16f;
    /// <summary>Puts her hands where the blows are. A hand that has nothing to do goes back slowly.</summary>
    WinterShape PoseHer(LakeTrial t)
    {
        var her=lakeShape;
        float dt=clock-lakeClock;
        bool fresh=dt is <0 or >.5f;
        lakeClock=clock;
        her.Stand=t.Stand;her.Bend=t.Bend;her.Flinch=t.Hurt?1:0;
        for(int i=0;i<4;i++){
            var rest=t.Stand+restingHands[i]+new V(5*MathF.Sin(clock*.8f+i*2),3*MathF.Sin(clock*.6f+i));
            var to=new V(Math.Clamp(rest.X,Arena.Left+14,Arena.Right-14),Math.Clamp(rest.Y,LakeIce.Shore+30,Arena.Bottom-14));
            float lift=i<2?.5f:.4f,speed=260;
            her.Real[i]=null;
            var one=t.Blows.FindLast(b=>b.Hand==i);
            if(t.Slide is {} slide && slide.From.Hand==i){
                // The hand below goes first. The real one lies where it struck, and then it comes after it.
                her.Hands[i]=slide.Along(slide.Shown?(slide.Length-slide.Time)/SlideBelow:0);
                her.Real[i]=slide.Along(slide.Down?-slide.Time/SlideAbove:0);
                her.Lift[i]=0;
                continue;
            }
            if(one!=null){
                to=one.At;speed=900;
                // The real hand hangs high, and it falls in the last moment.
                lift=one.Down?0:one.Shown?Math.Clamp(one.Time/.14f,0,1):Math.Min(1,.5f+(1-one.Seek/LakeTrial.SeekSeconds)*.5f);
            }else if(t.Now==LakeTrial.Turn.Mend && t.Holes.Count>0){to=t.Holes[i%t.Holes.Count].At+new V(i<2?-14:14,0);lift=0;speed=420;}
            var way=to-her.Hands[i];float step=speed*Math.Max(0,dt);
            her.Hands[i]=fresh || way.Length()<=step?to:her.Hands[i]+V.Normalize(way)*step;
            her.Lift[i]=lift;
        }
        return her;
    }
    /// <summary>The exact ground of one line of spikes.</summary>
    void LineBorder(LakeTrial.Line one)
    {
        int run=0;
        for(int i=1;i<one.Path.Length;i++){
            var a=one.Path[i-1];var line=one.Path[i]-a;float far=line.Length();var way=line/far;var side=new V(-way.Y,way.X)*LakeTrial.LineWide;
            for(float d=0;d<far;d++,run++){
                if(run%14>9 && !Late(one.Progress))continue;
                for(float w=run%2;w<LakeTrial.LineWide*2-1;w+=2){var g=a+way*d+side*(w/LakeTrial.LineWide-1);if(g.Y>LakeIce.Shore)frame.Tint((int)g.X,(int)g.Y,Canvas.Ink("3a1420"),.4f);}
                foreach(int k in new[]{-1,1}){
                    var p=a+way*d+side*k;
                    if(p.Y>LakeIce.Shore && p.Y<=Arena.Bottom && p.X>=Arena.Left && p.X<=Arena.Right)Box((int)p.X,(int)p.Y,2,2,Warning(one.Progress));
                }
            }
        }
    }
    /// <summary>Frost that grows in a footstep, and the ice that comes out of it.</summary>
    void FrostStep(LakeTrial.Step one)
    {
        const float r=LakeTrial.StepWide;
        int x=(int)one.At.X,y=(int)one.At.Y;
        if(one.Down){
            float age=-one.Time/.5f,rise=MathF.Min(1,age*6)*(age>.6f?(1-age)/.4f:1);
            for(int i=0;i<5;i++){float tall=(15+Speck(x+i,y)*15)*rise;if(tall>2)Shard(one.At+new V((i-2)*5,i%2*3),new((i-2)*tall*.22f,-tall),i==2?7:5);}
            return;
        }
        float k=1-one.Time/one.Length;
        for(int i=0;i<8;i++){
            float a=i*MathF.PI/4+x,far=r*MathF.Min(1,k*1.5f);
            for(float d=2;d<far;d++){
                Box((int)(x+MathF.Cos(a)*d),(int)(y+MathF.Sin(a)*d*.7f),1,1,d<far*.6f?"ffffff":"a8dcf6");
                if((int)d%5==4)foreach(int s in new[]{-1,1})Box((int)(x+MathF.Cos(a+s*.22f)*(d+2)),(int)(y+MathF.Sin(a+s*.22f)*(d+2)*.7f),1,1,"d8f2fe");
            }
        }
        for(int i=0;i<64;i++){float a=i*MathF.Tau/64;if(i%8<6 || Late(k))Box((int)MathF.Round(x+r*MathF.Cos(a)),(int)MathF.Round(y+r*.7f*MathF.Sin(a)),2,2,Warning(k));}
    }

    // ---- The four stones
    const int StoneWide=17,StoneTall=60;
    readonly Color[] stonePixels=new Color[4*(StoneWide*2+1)*StoneTall];
    /// <summary>Takes the stones from the picture of the hall, so that she lies under them and people can walk behind them.</summary>
    void LiftStones()
    {
        int at=0;
        foreach(var p in LakeIce.Stones)for(int j=0;j<StoneTall;j++)for(int k=-StoneWide;k<=StoneWide;k++)
            stonePixels[at++]=StoneAt((int)p.X,k,j)?frame.GetPixel((int)p.X+k,(int)p.Y-StoneTall+4+j):default;
    }
    /// <summary>True inside the outline that RiverPaint gives to a stone.</summary>
    static bool StoneAt(int x,int k,int j)
    {
        int up=j-5;
        if(up is >=0 and <52){
            int w=up<9?4+up/2:9+(up>38?(up-38)/5:0),lean=(int)(MathF.Sin(up*.13f+x)*1.5f);
            if(k>=-w-1+lean && k<=w+1+lean)return true;
        }
        if(up is <4 && MathF.Abs(k)<=7)return up>=-1-3-(int)(3*MathF.Sqrt(Math.Max(0,1-k*k/50f)))+3;
        // The snow at its foot.
        return j>=StoneTall-8 && k*k/290f+(up-49)*(up-49)/40f<1;
    }
    void Stones(LakeTrial t)
    {
        for(int i=0;i<4;i++){
            int n=i,x=(int)LakeIce.Stones[i].X,y=(int)LakeIce.Stones[i].Y;
            bool lit=t.Alive && t.Lit[i];
            if(lit)frame.Glow(x,y,70,50,Canvas.Ink("ff9a48"),.55f);
            Sorted(y,()=>{
                int at=n*(StoneWide*2+1)*StoneTall;
                for(int j=0;j<StoneTall;j++)for(int k=-StoneWide;k<=StoneWide;k++)if(stonePixels[at++] is {A:>0} ink)frame.SetPixel(x+k,y-StoneTall+4+j,ink);
            });
            // An old fire bowl of the knights hangs on each stone.
            Sorted(y+1,()=>StoneFire(x,y-14,lit));
        }
    }
    void StoneFire(int x,int y,bool lit)
    {
        Box(x-8,y-1,17,2,"101a28");Box(x-7,y-1,15,1,lit?"ffd98a":"8a98a8");Box(x-6,y+1,13,3,"2c2a34");Box(x-4,y+4,9,2,"1c1a24");Box(x-6,y+1,5,1,lit?"b86a3a":"5a6476");
        if(!lit){Box(x-5,y-2,11,1,"dcecf6");Box(x-3,y-3,6,1,"f4fcff");return;}
        for(int layer=0;layer<3;layer++)for(int k=-2;k<=2;k++){
            int h=22+(int)(Math.Sin(clock*8+k*1.7)*4)-Math.Abs(k)*5-layer*7,lean=(int)(Math.Sin(clock*5+k)*2);
            for(int j=0;j<h;j++){int w=Math.Max(0,(3-layer)*(h-j)/h);Box(x+k*(4-layer)-w+lean*j/h,y-1-j,2*w+1,1,layer==0?"d8502f":layer==1?"f8943d":"ffed8a");}
        }
    }
    /// <summary>What lies on the ice when she has gone: a crown of snow.</summary>
    void IceCrown(V at)
    {
        frame.Contact((int)at.X,(int)at.Y+1,13,4,.3f);
        for(int i=-3;i<=3;i++){
            int tall=i%2==0?14:8;
            Stroke((int)at.X+i*3,(int)at.Y,(int)at.X+i*5,(int)at.Y-tall,2,"8fb0c8");Stroke((int)at.X+i*3,(int)at.Y,(int)at.X+i*5,(int)at.Y-tall,1,"fafeff");
        }
        for(int k=-11;k<=11;k++)Box((int)at.X+k,(int)at.Y-(k*k>90?0:1),1,2,k%3==0?"ffffff":"c4dcea");
    }
}
