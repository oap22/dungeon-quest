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
        float gap=t.Through?1:lane?t.DiveProgress:0;
        float Lit(V p)
        {
            float power=Speck((int)p.X,(int)p.Y+61)<.5f+.5f*back?1:.35f;
            if(t.Part==3)power*=.55f+.45f*t.Heat;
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
            shaded.Clear();
            if(line.Count>2)StarBody(line,.16f+.2f*t.Returned/3f,0,lights,110,shade:true);
            HeadShade(line[0],way.X<0?-1:1,MathF.Atan2(way.Y,MathF.Abs(way.X)),Bestiary.Shut);
            StarHead(line[0],way.X<0?-1:1,MathF.Atan2(way.Y,MathF.Abs(way.X)),Bestiary.Shut);
        }
        foreach(var fall in t.Falls)TailBody(fall);
    }
    /// <summary>The spot that his tail falls on.</summary>
    void TailMark(HeartTrial.Fall fall)
    {
        // His shadow grows on the ground as the tip comes down, and shrinks when it goes up again.
        float high=TailHeight(fall);
        if(high<150){int wide=5+(int)((150-high)/150*4)*4;frame.Contact((int)fall.At.X+3,(int)fall.At.Y+2,wide,wide/3+1,.44f);}
        if(!fall.Down)TailFrost(fall.At,fall.Progress);
        else{
            float age=-fall.Time/HeartTrial.FallenSeconds;
            for(int i=0;i<26;i++){float a=i*2.4f,far=(8+34*age)*(.6f+.4f*Speck(i,4));Box((int)(fall.At.X+MathF.Cos(a)*far),(int)(fall.At.Y+MathF.Sin(a)*far*.62f-10*MathF.Sin(age*MathF.PI)),age<.5f?2:1,1,i%3==0?"ffffff":"a8d8f0");}
        }
    }
    static float TailHeight(HeartTrial.Fall fall)
    {
        float age=-fall.Time/HeartTrial.FallenSeconds;
        return fall.Time>.16f?999:fall.Time>0?fall.Time/.16f*190:age>.6f?(age-.6f)/.4f*230:0;
    }
    void TailBody(HeartTrial.Fall fall)
    {
        if(fall.Time>.16f)return;
        float high=TailHeight(fall);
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
        // The neck keeps clear of the star that runs to the closing side.
        float leaves=.26f;
        foreach(var one in t.Lights)if(!one.Gone)leaves=MathF.Min(leaves,one.Turn-.02f);
        StarRing(head,-1,tilt,mode,1,0,closed,lights,MathF.Max(.2f,leaves));
    }
    // What his jaw did last, when that changed, and when he began to rest.
    HeartTrial jawOf;
    int jawWas,jawBefore;
    float jawTurned,restSince;
    const float JawSeconds=.1f;
    /// <summary>His jaw needs a moment to open or shut. The rules only know what he does.</summary>
    /// <returns>Seconds since the last breath of cold ended, or a large number.</returns>
    float JawMoves(HeartTrial t,ref int mode)
    {
        if(jawOf!=t || clock<jawTurned)(jawOf,jawWas,jawBefore,jawTurned,restSince)=(t,mode,mode,clock-1,clock);
        if(mode!=jawWas)(jawBefore,jawWas,jawTurned)=(jawWas,mode,clock);
        if(t.Now!=HeartTrial.Turn.Rest)restSince=clock;
        float age=clock-jawTurned;
        if(age<JawSeconds)mode=Bestiary.HalfShut;
        return jawWas==Bestiary.Shut && jawBefore==Bestiary.Freezing?age:9;
    }
    /// <summary>Frost breaks from his teeth when the breath ends.</summary>
    void FrostCrumbs(V mouth,int side,float age)
    {
        if(age>.55f)return;
        for(int i=0;i<6;i++){
            float t=age-i%3*.03f,fall=260*t*t+18*t,floor=26+i*7%11;
            if(t<0 || fall>floor+6)continue;
            int x=(int)(mouth.X+side*(i*8-31+(6+i*5%7)*t)),y=(int)(mouth.Y+2+i*3+MathF.Min(fall,floor)),s=i%2==0?4:3;
            Box(x+1,y+1,s-1,s-1,"234e80");Box(x,y,s-1,s-1,"a4d8f0");Box(x,y,s-2,s-2,"ffffff");
        }
    }
    void Breath(HeartTrial t)
    {
        Array.Clear(closed);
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
        float crumbs=JawMoves(t,ref mode);
        // He breathes while he rests, and is still again before a warning begins, so that his mouth is where the marks say.
        if(t.Now==HeartTrial.Turn.Rest)neck.Y+=2*MathF.Sin(clock*4)*Math.Clamp(MathF.Min(clock-restSince,t.Time)*5,0,1);
        StarRing(neck,t.Corner,HeartTrial.Tilt,mode,1,.55f+.12f*t.Returned/3f,closed,lights,.26f);
        if(t.Sparks)DrinkSparks(mouth,t.Pulling?1:.45f);
        if(cold>1)ColdBreath(mouth,t.Aim,cold);
        FrostCrumbs(mouth,t.Corner<0?-1:1,crumbs);
        foreach(var one in t.Lights)if(one.Warm)StarCore(new(one.At,Swallowed.Warm,one.Body.Flash*4));
    }
    /// <summary>He has let go of the heart, and lies at the edge of the floor.</summary>
    void Beaten(bool falling)
    {
        Array.Clear(closed);
        var lights=new List<StarLight>();
        for(int i=0;i<6;i++)lights.Add(new(HeartRing.At(.3f+i*.12f,closed),Swallowed.Gone));
        StarRing(new V(392,158),-1,.17f,Bestiary.Slack,.5f,.12f,closed,lights,.29f);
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
