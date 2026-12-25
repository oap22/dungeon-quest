using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void PeakGround(Fiend one,Horde horde)
    {
        if(one is not PeakFiend)return;
        // Everything here shares one heart. A soft ring runs out from each creature on the beat.
        float pulse=PeakFiend.Pulse(horde.Clock);
        if(pulse<.35f)for(int i=0;i<40;i++){
            float a=i*MathF.Tau/40,r=12+60*pulse;
            Ink(one.Body.Enemy+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*.6f),Canvas.Ink("d85c7c"),.45f*(1-pulse/.35f));
        }
        if(one is HollowStar star){
            if(star.Tug>0)for(int i=0;i<18;i++){
                // Dust shows the way that the pull goes.
                float a=i*MathF.Tau/18,r=HollowStar.Pulls*(.25f+.75f*star.Tug)-i%3*9;
                var at=star.Body.Enemy+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*.8f);
                var way=V.Normalize(star.Body.Enemy-at);
                for(int k=0;k<7;k++)Ink(at+way*k,Canvas.Ink("ffdc80"),.55f*star.Tug);
            }
            if(star.Striking){
                var p=star.Body.Enemy+star.Aim*star.Thrown-new V(cx,cy+12);
                Oval((int)p.X,(int)p.Y,8,7,"1b1322");Oval((int)p.X-1,(int)p.Y-1,6,5,"8a6a72");Oval((int)p.X-2,(int)p.Y-2,3,2,"c2a4a4");
            }
        }
        if(one is StarEyed eye && eye.Striking){
            var side=new V(-eye.Aim.Y,eye.Aim.X);
            for(float i=14;i<eye.Cover.Far;i+=.7f)for(float k=-eye.Cover.Wide*.8f;k<=eye.Cover.Wide*.8f;k++)
                Ink(eye.Body.Enemy+eye.Aim*i+side*k,Canvas.Ink(Math.Abs(k)<3?"fffbe0":"ffcf62"),Math.Abs(k)<3?.8f:.45f);
        }
    }
    partial void PeakBody(Fiend one,Horde horde,ref bool drawn)
    {
        if(one is not Galaxy slime)return;
        drawn=true;
        void Planet(int i)
        {
            var p=slime.Planet(i);
            int x=(int)p.X-cx,y=(int)p.Y-cy-11;
            frame.Contact(x,y+12,5,2,.4f);
            if(slime.Striking)frame.Glow(x,y,15,12,Canvas.Ink("ffcf62"),.5f);
            frame.BlendRect(Globe(i,(int)(clock*4+i)&3),new(0,0,20,14),new(x-10,y-7));
            if(slime.Warning && slime.Ready>.2f && (int)(clock*14)%2==0)Oval(x,y,5,5,"ffe08a");
        }
        for(int i=0;i<slime.Planets;i++)if(slime.Planet(i).Y<slime.Body.Enemy.Y)Planet(i);
        // Thin marks show how far the planets will swing, and which way.
        if(slime.Warning){
            float r=slime.Reach-3;
            for(int i=0;i<60;i++){
                if(((i*slime.Spin-(int)(clock*26))%10+10)%10>5)continue;
                float a=i*MathF.Tau/60;
                Ink(slime.Body.Enemy+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*.8f),slime.Ready>=slime.Follows?hordeSet:hordeWarm,.75f);
            }
        }
        Beast(slime.Small?"Small Slime":"Slime",slime.Body,HordePose(slime),slime.Aim.X>=0?1:-1);
        for(int i=0;i<slime.Planets;i++)if(slime.Planet(i).Y>=slime.Body.Enemy.Y)Planet(i);
    }
    static readonly Image[] globes=new Image[12];
    /// <summary>One of the slime's planets at one of four turns: brown with bands, blue with a cap and land, red with craters and a ring.</summary>
    static Image Globe(int i,int turn)
    {
        if(globes[i*4+turn] is {} made)return made;
        var art=new Canvas(20,14);
        string[] ink=i switch{0=>new[]{"4a2418","8a5236","c98a5a","f0c99a"},1=>new[]{"163048","2f6f94","5aa8c4","c4ecf4"},_=>new[]{"431722","8f3c48","d06a6a","ffc0b0"}};
        void Ring(int half)
        {
            if(i!=2)return;
            for(int u=-9;u<=9;u++){
                int v=(int)MathF.Round(half*2.4f*MathF.Sqrt(1-u*u/81f)-u*.22f);
                art.SetPixel(10+u,7+v,new Color(u<-3?"ffc0b0":u<5?"d06a6a":"8f3c48"));
            }
        }
        Ring(-1);
        for(int v=-6;v<=6;v++)for(int u=-6;u<=6;u++){
            int d=u*u+v*v;
            if(d>37)continue;
            if(d>26){art.SetPixel(10+u,7+v,new Color("17111d"));continue;}
            // Light from the upper left, in three steps.
            int l=-u-v,tone=l>4?3:l>-3?2:l>-6?1:0;
            // The picture runs across the ball, slower near the edge.
            float across=MathF.Asin(Math.Clamp(u/5.4f,-1,1))*3.4f-turn*2.7f;
            float Far(float at)=>MathF.IEEERemainder(across-at,10.8f);
            if(i==0 && (v+(int)MathF.Round(.6f*MathF.Sin(across*.58f)) is -2 or 2))tone--;
            if(i==1){
                if(v<=-4)tone=3;
                else if(Far(0)*Far(0)+(v-1)*(v-1)*1.4f<5)art.SetPixel(10+u,7+v,new Color(tone>1?"7fa86a":"3a6450"));
                if(v>-4 && Far(0)*Far(0)+(v-1)*(v-1)*1.4f<5)continue;
            }
            if(i==2 && (Far(0)*Far(0)+(v+1)*(v+1)<2.4f || Far(5)*Far(5)+(v-2)*(v-2)<1.6f))tone--;
            art.SetPixel(10+u,7+v,new Color(ink[Math.Clamp(tone,0,3)]));
        }
        Ring(1);
        return globes[i*4+turn]=art.Image;
    }
}
