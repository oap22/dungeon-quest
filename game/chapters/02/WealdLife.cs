using System;
using System.Linq;
using V=System.Numerics.Vector2;

// Creatures and birds on the roads of the Weald.
public partial class Room
{
    readonly float[] flown=new float[8];
    string flockArea="";
    static readonly System.Collections.Generic.Dictionary<string,V[]> perches=new(){
        ["mossroad"]=new V[]{new(560,238),new(576,246),new(300,300),new(626,290)},
        ["elderhollow"]=new V[]{new(560,286),new(578,292),new(300,286),new(250,240)},
        ["deepwood"]=new V[]{new(230,240),new(560,286),new(380,410),new(300,250)},
        ["grove"]=new V[]{new(330,240),new(480,300),new(390,420)}};
    void Bird(V at,int i)
    {
        float up=flown[i];
        int x=(int)at.X-cx,y=(int)at.Y-cy;
        if(up<=0){
            // Peck, look up, peck again.
            float beat=(clock*.7f+i*.37f)%1;
            int nod=beat is >.55f and <.7f or >.8f and <.92f?2:0,side=i%2==0?1:-1;
            frame.Contact(x,y,4,2,.45f);
            Box(x-3,y-5,7,4,"241c28");Box(x-2,y-4,5,2,"7d6a62");Box(x-2,y-5,5,1,"a8917f");Box(x-side*4,y-4,2,2,"4a3c42");
            Box(x+side*3-1,y-7+nod,3,3,"241c28");Box(x+side*3,y-6+nod,1,1,"c9b49a");Box(x+side*5,y-6+nod,1,1,"e8a94c");
            Box(x-1,y-1,1,1,"c98f5c");Box(x+1,y-1,1,1,"c98f5c");
            return;
        }
        if(up>1.6f)return;
        int a=x+(int)(up*70*(i%2==0?1:-1)),b=y-6-(int)(up*up*70+up*36),flap=(int)(up*18)%2==0?-3:2;
        Box(a-1,b,3,2,"4a3c42");Stroke(a,b,a-5,b+flap,1,"7d6a62");Stroke(a,b,a+5,b+flap,1,"7d6a62");
    }
    void Duck(int x,int y,int side,bool dives)
    {
        Box(x-9,y+1,18,1,"8fb4c4");Box(x-6,y+3,12,1,"6f98ac");
        if(dives){Box(x-2,y-4,5,5,"241c28");Box(x-1,y-4,3,4,"d8cbb0");Box(x,y-6,1,2,"e8a94c");return;}
        Box(x-6,y-4,12,5,"241c28");Box(x-5,y-3,10,3,"8a6f58");Box(x-5,y-3,8,1,"b59a7c");Box(x-side*6,y-5,2,3,"6a5344");
        Box(x+side*5-2,y-9,5,6,"241c28");Box(x+side*5-1,y-8,3,4,"3f7a5c");Box(x+side*5-1,y-8,2,1,"74b58a");Box(x+side*8-(side<0?1:0),y-7,2,1,"e8a94c");
        Box(x+side*5-1,y-5,3,1,"efe6d0");
    }
    void Hen(int x,int y,int side,bool pecks)
    {
        frame.Contact(x,y,6,2,.45f);
        Box(x-5,y-8,10,7,"2a1c22");Box(x-4,y-7,8,5,"d9c6a4");Box(x-4,y-7,6,1,"fff0cc");Box(x-side*6,y-10,3,5,"2a1c22");Box(x-side*6+(side<0?0:1),y-9,2,4,"b59a78");
        int b=pecks?y-5:y-12;
        Box(x+side*5-2,b,4,5,"2a1c22");Box(x+side*5-1,b+1,2,3,"f4e4c2");Box(x+side*5-1,b-1,2,2,"d9483a");Box(x+side*7,b+2,1,1,"e8a94c");
        Box(x-2,y-1,1,2,"d98a3c");Box(x+1,y-1,1,2,"d98a3c");
    }
    partial void WealdLife(string area)
    {
        if(visit.Current.Chapter!=2)return;
        float gone=Math.Clamp(clock-lastLife,0,.05f);
        lastLife=clock;
        bool dawn=visit.Progress.Blessed,free=dawn || visit.Progress.Taken.Contains("grove:Relic of Growth");
        WealdWind(area);
        if(area=="crossroads")BridgeWater();
        if(area=="elderhollow")ChimneySmoke(154,24);
        if(area=="ironhaven")foreach(var (x,y) in new[]{(572,31),(622,52),(671,73)})ChimneySmoke(x,y);
        if(flockArea!=area){flockArea=area;Array.Clear(flown);}
        if(area=="mossroad")for(int i=0;i<(free?5:2);i++){
            float t=clock*.22f+i*1.7f;
            Duck((int)(410+28*MathF.Sin(t))-cx,(int)(486+11*MathF.Cos(t*1.3f+i))-cy,MathF.Cos(t)>=0?1:-1,(clock*.31f+i*.4f)%1>.86f);
        }
        if(area=="elderhollow")for(int i=0;i<4;i++){
            // A hen walks a little, then stops to peck.
            float t=clock*.35f+i*1.9f,walk=t-MathF.Sin(t*2)*.5f;
            int x=(int)(566+i*27+13*MathF.Sin(walk)),y=(int)(247+i%2*22+5*MathF.Cos(walk*1.4f));
            int side=MathF.Cos(walk)>=0?1:-1;bool peck=MathF.Cos(t*2)>.35f && (clock*2+i)%1<.5f;
            Sorted(y,()=>Hen(x-cx,y-cy,side,peck));
        }
        // The birds left when the roots came. They stay in the village, and come home later.
        if((free || area=="elderhollow") && perches.TryGetValue(area,out var flock))for(int i=0;i<flock.Length;i++){
            if(flown[i]>0)flown[i]+=gone;
            else if(V.Distance(flock[i],visit.Feet)<54)flown[i]=.01f;
            int k=i;Sorted(flock[i].Y,()=>Bird(flock[k],k));
        }
        if(area is "mossroad" or "deepwood")for(int i=0;i<9;i++){
            // Fireflies drift over the verges.
            float t=clock*.4f+i*2.3f,glow=.5f+.5f*MathF.Sin(clock*2.2f+i*1.9f);
            int x=(int)(90+i*83+24*MathF.Sin(t)-cx),y=(int)((i%2==0?196:322)+15*MathF.Sin(t*1.7f)-cy);
            if(glow<.25f || x<View.Left || x>View.Right)continue;
            Box(x,y,1,1,"f6ffb0");frame.Glow(x,y,7,6,Canvas.Ink("c8f06a"),.4f*glow);
        }
        PeaksLife(area);
        StoneAnswers(gone);
        HearKnocks();
        LaidThings();
        if(visit.Band is WealdBand band)DrawWilds(band.Wilds);
    }
    // The time of the last picture, so the birds fly at the same speed on every machine.
    float lastLife;

    void DrawWilds(Wilds wilds)
    {
        foreach(var cloud in wilds.Clouds)DustCloud(cloud);
        foreach(var one in wilds.Pack)SpringLine(one);
        foreach(var one in wilds.Pack.OrderBy(w=>w.Body.Enemy.Y))if(one.Body.Life>0)Sorted(one.Body.Enemy.Y,()=>WildCreature(one));
    }
    void DustCloud(Dust cloud)
    {
        int x=(int)cloud.At.X-cx,y=(int)cloud.At.Y-cy;
        float grow=Math.Min(1,cloud.Age*4),left=Math.Clamp((cloud.Seconds-cloud.Age)*2,0,1),wide=cloud.Radius*grow;
        for(int i=0;i<34;i++){
            float a=i*2.4f+clock*.5f,r=MathF.Sqrt((i%17+1)/17f)*wide;
            int u=x+(int)(r*MathF.Cos(a)),v=y+(int)(r*.66f*MathF.Sin(a))-(i%5)*2-3,s=2+i%4;
            for(int b=-s;b<=s;b++)for(int c=-s;c<=s;c++)if(b*b+c*c<=s*s)frame.Tint(u+c,v+b,Canvas.Ink(i%3==0?"d8a0e0":"8f5aa8"),.16f*left);
        }
        // The rim is the exact ground that hurts.
        if(left>.4f)for(int i=0;i<48;i++){
            float a=i*MathF.Tau/48+clock*.3f;
            if(i%3!=0)Box(x+(int)(wide*MathF.Cos(a)),y+(int)(wide/1.5f*MathF.Sin(a)),2,1,"f0b8f4");
        }
    }
    void WildCreature(Wild one)
    {
        var foe=one.Body;
        int x=(int)foe.Enemy.X-cx,y=(int)foe.Enemy.Y-cy;
        if(one.Buried){Burrowed(one,x,y);return;}
        if(one.Kind=="Rootling"){
            // It stands up, looks at the traveller and copies them half a second late.
            var copy=one.Copy;
            float swing=copy==null?0:copy.Striking?1:foe.Attack>Mimic.After*.45f && !copy.Warning?.4f:0;
            int facing=copy is {Lean:not 0}?copy.Lean:one.Aim.X>=0?1:-1;
            Beast(one.Kind,foe,Pose.At(clock,copy?.Raised ?? 0,swing,Math.Clamp(visit.Fallen-2,0,2)),facing);
            if(one.Daze>0)Stunned(x,y-Model(one.Kind,new(0),facing).Crown-4);
            return;
        }
        float ready=one.Warning?(one.Lead-foe.Attack)/(one.Lead-Wilds.Strike)+.01f:0;
        bool ranged=one.Kind is "Archer" or "Spitter";
        float hit=one.Striking?ranged?(foe.Attack-Wilds.Spent)*2:1:0;
        int side=one.Aim.X>=0?1:-1;
        string body=one.Kind;
        if(body=="Archer"){
            float slope=MathF.Atan2(one.Aim.Y,Math.Abs(one.Aim.X));
            body+=slope switch{<-1.18f=>" Up",<-.39f=>" High",<.39f=>"",<1.18f=>" Low",_=>" Down"};
            if(Math.Abs(slope)>1.18f)side=1;
        }
        // A sleeper lies quite still. A watcher sits and does not blink.
        float beat=one.Asleep || one.Watcher && foe.Attack<=0?0:clock+foe.Enemy.X*.01f;
        Beast(body,foe,Pose.At(beat,ready,hit,Math.Clamp(visit.Fallen-2,0,2)),side);
        int crown=y-Model(body,new(0),side).Crown;
        if(one.Daze>0){Stunned(x,crown-4);return;}
        // The words are almost right.
        if(one.Kind=="Spitter" && foe.Attack<=0 && V.Distance(foe.Enemy,visit.Feet)>70 && (clock+x*.013f)%4.5f<1.6f){
            string call=((int)((clock+x*.013f)/4.5f)%3) switch{0=>"Help my.",1=>"Is any there?",_=>"Over hear."};
            Label(call,x-Width(call)/2,crown-10,"type");
        }
        if(ready<=0)return;
        for(int d=-1;d<=1;d+=2){Stroke(x+d*12,crown-15,x+d*5,crown-12,4,"1b1322");Stroke(x+d*12,crown-15,x+d*5,crown-12,2,"ffb754");}
        Diamond(x,crown-14,"1b1322");Diamond(x,crown-13,"ffb754");
    }
    // Claw marks run ahead of a wolf that is about to spring. They stop moving when its aim is set.
    void SpringLine(Wild one)
    {
        if(one.Kind!="Briarwolf" || one.Body.Life<=0 || !one.Warning)return;
        bool set=one.Body.Attack<=Wilds.Locked;
        var across=new V(-one.Aim.Y,one.Aim.X);
        float shown=108*Math.Min(1,(Wilds.Windup-one.Body.Attack)*3);
        for(float i=18;i<shown;i++)foreach(int d in new[]{-1,0,1}){
            if(((int)i+d*4)%14>8)continue;
            var p=one.Body.Enemy+one.Aim*i+across*(d*6);
            frame.Tint((int)p.X-cx,(int)p.Y-cy,Canvas.Ink(set?"ffe08a":"f08a35"),set?.85f:.5f);
        }
    }
    // A mound of turned earth. It splits in a ring before the rootling breaks out.
    void Burrowed(Wild one,int x,int y)
    {
        float wind=one.Warning?(one.Lead-one.Body.Attack)/(one.Lead-Wilds.Strike):0;
        int shake=wind>0?(int)(clock*30)%2*2-1:0,lift=(int)(wind*4);
        frame.Contact(x+1,y+1,15,6,.5f);
        Oval(x+shake,y-2-lift/2,15,7+lift/2,"21171c");Oval(x+shake,y-3-lift/2,14,6+lift/2,"5a4236");Oval(x-3+shake,y-5-lift,8,3,"7d5c46");
        for(int i=0;i<6;i++){
            float t=(clock*1.6f+i/6f)%1;
            int a=x-13+i*5+shake,b=y-4-(int)(t*(5+wind*14));
            Box(a,b,2,2,t<.5f?"8a6850":"5a4236");
        }
        // Two leaves give it away.
        int sway=(int)(2*MathF.Sin(clock*7+x));
        Stroke(x,y-7-lift,x-5+sway,y-14-lift,1,"2c5a3d");Oval(x-6+sway,y-15-lift,3,2,"7fa847");
        Stroke(x+1,y-7-lift,x+6+sway,y-13-lift,1,"2c5a3d");Oval(x+7+sway,y-14-lift,3,2,"4a8042");
        if(wind<=0)return;
        float r=Wilds.BurstReach;
        for(int i=0;i<44;i++){
            float a=i*MathF.Tau/44;
            Box(x+(int)(r*MathF.Cos(a)),y+(int)(r*.8f*MathF.Sin(a)),2,1,wind>.7f?"fff2a4":"ffb950");
        }
        for(int i=0;i<7;i++){float a=i*.9f+.3f;Stroke(x+(int)(8*MathF.Cos(a)),y+(int)(5*MathF.Sin(a)),x+(int)(r*wind*MathF.Cos(a)),y+(int)(r*.75f*wind*MathF.Sin(a)),1,"2a1a1e");}
    }
}
