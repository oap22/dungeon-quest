using System;
using System.Collections.Generic;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Varkun from what its rules hand over.
public partial class Room
{
    void HeartScene(HeartTrial t)
    {
        HeartFight(t);
        // Someone who stands behind an anvil is behind it, and so behind everything that lies on it.
        foreach(var p in HeartRing.Anvils){
            if(visit.Feet.Y>=p.Y+6 || visit.Feet.Y<p.Y-44 || Math.Abs(visit.Feet.X-p.X)>44)continue;
            foreach(var (wide,top,bottom) in new[]{(18,-38,-20),(15,-20,18)}){
                int x=(int)p.X-wide,y=(int)p.Y+top;
                var kept=new Godot.Color[wide*2*(bottom-top)];
                for(int i=0;i<kept.Length;i++)kept[i]=frame.GetPixel(x+i%(wide*2),y+i/(wide*2));
                nearer.Add(()=>{for(int i=0;i<kept.Length;i++)frame.SetPixel(x+i%(wide*2),y+i/(wide*2),kept[i]);});
            }
        }
    }
    void HeartFight(HeartTrial t)
    {
        // A star that was struck shines in the sky again. Before that, the sky has places without light.
        float back=t.Returned/(float)HeartTrial.AllLights;
        bool lane=t.Now==HeartTrial.Turn.Dive;
        var steps=t.Now==HeartTrial.Turn.Follow?t.Steps:null;
        float drunk=steps==null?0:t.Along>0?1:t.FollowProgress;
        float gap=t.Through?1:lane?t.DiveProgress:0;
        float Lit(V p)
        {
            float power=Speck((int)p.X,(int)p.Y+61)<.5f+.5f*back?1:.35f;
            if(t.Part==3)power*=.55f+.45f*t.Heat;
            if(steps!=null && WarmSteps.Nearest(steps,p) is var near && near.Off<HeartRing.Body+7 && near.Along<StepsSeen(steps,drunk))return 0;
            return lane?power*DiveDark(p,t.From,t.To,gap):power;
        }
        if(t.Dark>0)frame.Wash(Canvas.Ink("03030a"),.62f*t.Dark);
        StarSky(Lit,t.Dark);
        float beat=MathF.Pow(MathF.Max(0,MathF.Sin(t.Beat*MathF.PI)),6),glow=(1-t.Dark)*(t.Part==3?.55f+.45f*t.Heat:1);
        HeartLight(beat,glow);StarHeart(beat,glow);StarForges(t.Heat*(1-.7f*t.Dark));
        foreach(var one in t.Freed)FreedStar(one.From,one.Age);
        if(!t.Alive || t.Now==HeartTrial.Turn.Look){Beaten(t.Alive);return;}
        // While it is dark, only the stars inside him show where he goes.
        if(t.Dark>.5f){
            foreach(var one in t.Lights)if(!one.Gone){
                float a=clock*2.2f+one.Turn*9;
                StarCore(new(new V(240+150*MathF.Cos(a),110+54*MathF.Sin(a)),Swallowed.Cold));
            }
            return;
        }
        if(steps!=null && t.Along<=0 && t.Time>0)StepsWarning(steps,drunk);
        if(t.Part==1)Gap(t,gap);
        else if(t.Part==2)Ring(t);
        else Breath(t);
        BossBar(t.Life/HeartTrial.AllLights,t.Target!=null?"f6ce60":"c34257",visit.Hero.Fight.Foes.Any(f=>f.Flash>0));
    }
    void Gap(HeartTrial t,float gap)
    {
        foreach(var fall in t.Falls)TailMark(fall);
        if(t.Now==HeartTrial.Turn.Dive && !t.Through)DiveWarning(t.From,t.To,gap);
        if(t.Through && t.Head>0){
            var way=V.Normalize(t.To-t.From);var side=new V(-way.Y,way.X);
            var line=new List<V>();
            for(int i=0;i<214;i++){
                float along=t.Head-i*3;
                if(along<-80)break;
                line.Add(t.From+way*along+side*(6*MathF.Sin(i*.075f+t.Head*.01f)*MathF.Min(1,i/25f)));
            }
            // The two stars that cannot be reached lie on either side of the warm one.
            var lights=new List<StarLight>();
            int k=0;
            foreach(var one in t.Lights)if(!one.Gone){
                if(one.Warm)lights.Add(new(one.At,Swallowed.Warm,one.Body.Flash*4));
                else{int far=62+50*k++;if(far<line.Count)lights.Add(new(line[far],Swallowed.Cold));}
            }
            // The body bends a little, so the warm star is drawn where the line is.
            for(int i=0;i<lights.Count;i++)if(lights[i].State==Swallowed.Warm)lights[i]=lights[i] with {At=line.MinBy(p=>V.DistanceSquared(p,lights[i].At))};
            if(line.Count>2)StarBody(line,.16f+.2f*t.Returned/3f,0,lights,110);
            StarHead(line[0],way.X<0?-1:1,MathF.Atan2(way.Y,MathF.Abs(way.X)),Bestiary.Shut);
        }
        foreach(var fall in t.Falls)TailBody(fall);
        if(t.Along>0){
            // He comes down out of the sky, where the oldest step is.
            var line=Followed(t,out var head,out int side,out float tilt);
            var top=line[^1];
            for(int i=1;i<130;i++)line.Add(new(top.X+i*.9f*(top.X<240?-1:1)+9*MathF.Sin(i*.06f),top.Y-i*3));
            StarBody(line,.3f+.2f*t.Returned/3f,0,Held(t,line),110);
            StarHead(head,side,tilt,t.Time>0?Bestiary.Biting:Bestiary.Shut);
            BareStar(t);
        }
    }
    static float StepsSeen(List<V> steps,float progress)=>WarmSteps.Length(steps)*MathF.Min(1,progress*1.8f);
    /// <summary>The ground of the steps that he follows: the floor loses its light from the oldest step on, and the warm prints burn until he takes them.</summary>
    void StepsWarning(List<V> steps,float progress)
    {
        float seen=StepsSeen(steps,progress);
        const float half=WarmSteps.Half;
        int x0=(int)MathF.Max(Arena.Left,steps.Min(p=>p.X)-half-1),x1=(int)MathF.Min(Arena.Right,steps.Max(p=>p.X)+half+1);
        int y0=(int)MathF.Max(Arena.Top,steps.Min(p=>p.Y)-half-1),y1=(int)MathF.Min(Arena.Bottom,steps.Max(p=>p.Y)+half+1);
        var edge=Canvas.Ink(Warning(progress));var dark=Canvas.Ink("03030a");
        for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
            var (_,along,off)=WarmSteps.Nearest(steps,new(x,y));
            if(off>=half || HeartRing.Edge(new(x,y))<0)continue;
            // The whole edge shows at once, so nobody has to guess how far he will come.
            if(off>half-(Late(progress)?2:1)){if(Late(progress) || (int)(along/7)%3!=2)frame.SetPixel(x,y,edge);continue;}
            if(along>seen)continue;
            float deep=.34f+.34f*progress;
            if(((x&1)*2+(y&1)*3&3)*.25f<deep*1.5f)frame.Tint(x,y,dark,deep);
        }
        float length=WarmSteps.Length(steps)-WarmSteps.Tip;
        int n=0;
        for(float along=4;along<=length;along+=11,n++){
            var at=WarmSteps.At(steps,along);
            var way=WarmSteps.At(steps,along+4)-WarmSteps.At(steps,along-4);
            if(way.LengthSquared()<.01f)continue;
            way=V.Normalize(way);
            at+=new V(-way.Y,way.X)*(n%2==0?4:-4);
            float left=Math.Clamp((along+22-seen)/22+(1-progress)*.25f,.12f,1);
            frame.Glow((int)at.X,(int)at.Y,9,7,Canvas.Ink("ff8a3c"),.75f*left);
            for(int i=-3;i<=3;i++)for(int j=-1;j<=1;j++){
                if(Math.Abs(i)==3 && j!=0)continue;
                var p=at+way*i+new V(-way.Y,way.X)*j;
                frame.Tint((int)MathF.Round(p.X),(int)MathF.Round(p.Y),Canvas.Ink(j==0?"ffe08a":"f0803a"),left);
            }
        }
    }
    /// <summary>His neck along the steps, from the head back to the oldest step.</summary>
    static List<V> Followed(HeartTrial t,out V head,out int side,out float tilt)
    {
        float length=WarmSteps.Length(t.Steps),mouth=MathF.Max(6,length*t.Along),neck=MathF.Max(4,mouth-HeartTrial.NeckBack);
        var end=WarmSteps.At(t.Steps,mouth);
        // He keeps his skull turned the way it struck, also when he draws back.
        var way=t.Steps[^1]-WarmSteps.At(t.Steps,MathF.Max(4,length-HeartTrial.NeckBack));
        side=way.X<0?-1:1;
        // His skull can lean this far and no farther. His jaws lie at the end of the steps in any case.
        tilt=Math.Clamp(MathF.Atan2(way.Y,MathF.Abs(way.X)),-1,1);
        head=end-(StarMouth(default,side,tilt));
        var line=new List<V>{head};
        var back=new V(-side*MathF.Cos(tilt),-MathF.Sin(tilt));
        var from=WarmSteps.At(t.Steps,neck*.8f);
        float pull=V.Distance(head,from)*.4f;
        var on=WarmSteps.At(t.Steps,neck*.8f+4)-WarmSteps.At(t.Steps,MathF.Max(0,neck*.8f-4));
        on=on.LengthSquared()>.01f?V.Normalize(on):-back;
        for(int i=1;i<12;i++){float u=i/12f,s=1-u;line.Add(head*s*s*s+(head+back*pull)*3*s*s*u+(from+on*pull)*3*s*u*u+from*u*u*u);}
        for(float along=neck*.8f;along>0;along-=3)line.Add(WarmSteps.At(t.Steps,along));
        line.Add(t.Steps[0]);
        return line;
    }
    /// <summary>A horn or a frill may lie over the star that can be struck. It shines through.</summary>
    void BareStar(HeartTrial t){foreach(var one in t.Lights)if(one.Warm)StarCore(new(one.At,Swallowed.Warm,one.Body.Flash*4));}
    /// <summary>The stars in his neck. The warm one is drawn where it can be struck.</summary>
    static List<StarLight> Held(HeartTrial t,List<V> line)
    {
        var lights=new List<StarLight>();
        int k=0;
        foreach(var one in t.Lights){
            if(one.Gone)continue;
            if(one.Warm)lights.Add(new(one.At,Swallowed.Warm,one.Body.Flash*4));
            else if(line.Count>70+30*k)lights.Add(new(line[^(12+30*k++)],Swallowed.Cold));
        }
        return lights;
    }
    /// <summary>He stretches from the ring down to the oldest step, and along the steps to his head.</summary>
    void Reaching(HeartTrial t,float ice)
    {
        var line=Followed(t,out var head,out int side,out float tilt);
        int corner=t.Part==2?-1:t.Corner;
        const float start=.2f,split=.62f;
        float from=corner<0?start:1-start,mid=corner<0?split:1-split,end=corner<0?1.1f:-.1f;
        var foot=HeartRing.At(from,closed);
        var on=V.Normalize(HeartRing.At(from-.004f*-corner,closed)-foot);
        V a=line[^1],lift=a-new V(0,70),c=foot+on*50;
        for(int i=1;i<=50;i++){float u=i/50f,s=1-u;line.Add(a*s*s*s+lift*3*s*s*u+c*3*s*u*u+foot*u*u*u);}
        var ring=HeartRing.Line(from,mid,closed);
        line.AddRange(ring);
        float length=0;
        for(int i=1;i<line.Count;i++)length+=V.Distance(line[i],line[i-1]);
        var tail=HeartRing.Line(mid,end,closed);
        StarBody(tail,1,ice,Array.Empty<StarLight>(),240,length,true);
        StarBody(line,1,ice,Held(t,line),0,0,true);
        StarHead(head,side,tilt,t.Part==3?Bestiary.Drinking:t.Time>0?Bestiary.Biting:Bestiary.Shut);
        BareStar(t);
    }
    /// <summary>The spot that his tail falls on.</summary>
    void TailMark(HeartTrial.Fall fall)
    {
        if(!fall.Down)TailFrost(fall.At,fall.Progress);
        else{
            float age=-fall.Time/HeartTrial.FallenSeconds;
            for(int i=0;i<26;i++){float a=i*2.4f,far=(8+34*age)*(.6f+.4f*Speck(i,4));Box((int)(fall.At.X+MathF.Cos(a)*far),(int)(fall.At.Y+MathF.Sin(a)*far*.62f-10*MathF.Sin(age*MathF.PI)),age<.5f?2:1,1,i%3==0?"ffffff":"a8d8f0");}
        }
    }
    void TailBody(HeartTrial.Fall fall)
    {
        if(fall.Time>.16f)return;
        float age=-fall.Time/HeartTrial.FallenSeconds,high=fall.Time>0?fall.Time/.16f*190:age>.6f?(age-.6f)/.4f*230:0;
        var tip=fall.At-new V(0,high);
        var line=new List<V>();
        for(int i=0;i<110;i++){float s=i*3;line.Add(new(tip.X+s*.34f+10*MathF.Sin(s*.02f),tip.Y-s));}
        line.Reverse();
        Sorted(fall.At.Y,()=>StarBody(line,.6f,0,Array.Empty<StarLight>(),150));
    }
    static readonly V RingRest=new(424,18);
    readonly float[] closed=new float[4];
    void Ring(HeartTrial t)
    {
        Array.Clear(closed);
        closed[t.Side]=t.Shut;
        if(t.Along>0){Reaching(t,0);return;}
        if(t.SqueezeProgress>0)SqueezeWarning(t.Side,t.SqueezeProgress);
        var jaws=t.Jaws;
        if(jaws is {Down:false})StarMark(jaws.At,jaws.Wide,jaws.Deep,jaws.Progress);
        var lights=new List<StarLight>();
        foreach(var one in t.Lights)lights.Add(new(HeartRing.At(one.Turn,closed),one.Gone?Swallowed.Gone:one.Warm?Swallowed.Warm:Swallowed.Cold,one.Body.Flash*4));
        var head=RingRest+new V(0,2*MathF.Sin(clock*1.3f));
        float tilt=.17f;int mode=Bestiary.Shut;
        if(jaws!=null){
            // His eye finds the traveller first. Then the head comes down along the neck.
            float strike=jaws.Down?1-Math.Clamp((-jaws.Time/HeartTrial.FallenSeconds-.45f)/.55f,0,1):Math.Clamp(1-jaws.Time/.16f,0,1);
            var bite=jaws.At-new V(-(66*MathF.Cos(.51f)-14*MathF.Sin(.51f)),66*MathF.Sin(.51f)+14*MathF.Cos(.51f)+8);
            var drawn=V.Lerp(head,head+new V(14,-6),jaws.Down?0:Math.Clamp(jaws.Progress*1.4f,0,1));
            head=V.Lerp(drawn,bite,strike*strike);
            tilt=.17f+.34f*strike;
            mode=strike>.3f?Bestiary.Biting:Bestiary.Watching;
        }
        StarRing(head,-1,tilt,mode,1,0,closed,lights);
    }
    void Breath(HeartTrial t)
    {
        Array.Clear(closed);
        if(t.Along>0){Reaching(t,.55f+.12f*t.Returned/3f);return;}
        var neck=HeartTrial.Neck(t.Corner);var mouth=t.Mouth;
        float cold=t.ColdProgress;
        if(cold is >0 and <1)ColdBreath(mouth,t.Aim,cold);
        if(t.Sparks)StarMark(mouth,HeartTrial.GulpWide,HeartTrial.GulpDeep,t.GulpProgress);
        var lights=new List<StarLight>();
        int k=0;
        foreach(var one in t.Lights){
            if(one.Warm)continue;
            float turn=.3f+.13f*k++;
            lights.Add(new(HeartRing.At(t.Corner<0?turn:1-turn,closed),one.Gone?Swallowed.Gone:Swallowed.Cold));
        }
        int mode=cold>0?Bestiary.Freezing:t.Sparks || t.Gaping?Bestiary.Drinking:Bestiary.Shut;
        StarRing(neck,t.Corner,HeartTrial.Tilt,mode,1,.55f+.12f*t.Returned/3f,closed,lights);
        if(t.Sparks)DrinkSparks(mouth,t.Pulling?1:.45f);
        if(cold>1)ColdBreath(mouth,t.Aim,cold);
        foreach(var one in t.Lights)if(one.Warm)StarCore(new(one.At,Swallowed.Warm,one.Body.Flash*4));
    }
    /// <summary>He has let go of the heart, and lies at the edge of the floor.</summary>
    void Beaten(bool falling)
    {
        Array.Clear(closed);
        var lights=new List<StarLight>();
        for(int i=0;i<6;i++)lights.Add(new(HeartRing.At(.3f+i*.12f,closed),Swallowed.Gone));
        StarRing(new V(392,158),-1,.17f,Bestiary.Slack,.5f,.12f,closed,lights);
    }
    /// <summary>The exact edge of an oval of ground that is about to hurt.</summary>
    void StarMark(V at,float wide,float deep,float progress)
    {
        string edge=Warning(progress);
        int size=Late(progress)?2:1;
        for(int i=0;i<120;i++){
            if(i%5==4 && !Late(progress))continue;
            float a=i*MathF.Tau/120;
            int x=(int)(at.X+MathF.Cos(a)*wide),y=(int)(at.Y+MathF.Sin(a)*deep);
            Box(x,y+1,size,1,"0c0a18");Box(x,y,size,1,edge);
        }
        for(int i=0;i<60;i++){
            // Loose frost on the floor is drawn toward the middle.
            float a=i*2.4f,far=1-(progress*1.3f+Speck(i,9))%1;
            Box((int)(at.X+MathF.Cos(a)*wide*far),(int)(at.Y+MathF.Sin(a)*deep*far),i%4==0?2:1,1,i%3==0?"ffffff":"9ed4f0");
        }
    }
    /// <summary>A star on its way back to the sky.</summary>
    void FreedStar(V from,float age)
    {
        float t=Math.Clamp(age/1.3f,0,1),ease=t*t*(3-2*t);
        var to=new V(from.X*.7f+72,14);
        V At(float e)=>V.Lerp(from,to,e)+new V(18*MathF.Sin(e*MathF.PI),0);
        for(int i=0;i<16;i++){var p=At(MathF.Max(0,ease-i*.018f));frame.Tint((int)p.X,(int)p.Y,Canvas.Ink("ffe6a0"),1-i/16f);frame.Tint((int)p.X+1,(int)p.Y,Canvas.Ink("ffe6a0"),.7f*(1-i/16f));}
        var at=At(ease);
        int ray=(int)(4+8*(1-t));
        for(int i=-ray;i<=ray;i++){string c=Math.Abs(i)>ray/2?"ffd27a":"ffffff";Box((int)at.X+i,(int)at.Y,1,1,c);Box((int)at.X,(int)at.Y+i,1,1,c);}
        frame.Glow((int)at.X,(int)at.Y,30,24,Canvas.Ink("ffe6a0"),.7f*(1-t)+.2f);
    }
}
