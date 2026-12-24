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
            string[] ink=i switch{0=>new[]{"5a2c1c","c98a5a","f0c99a"},1=>new[]{"1c3a4c","5aa8c4","c4ecf4"},_=>new[]{"4a1a24","d06a6a","ffc0b0"}};
            frame.Contact(x,y+12,5,2,.4f);
            if(slime.Striking)frame.Glow(x,y,15,12,Canvas.Ink("ffcf62"),.5f);
            Oval(x,y,6,6,"17111d");Oval(x,y,5,5,ink[0]);Oval(x-1,y-1,4,4,ink[1]);Oval(x-2,y-2,1,1,ink[2]);
            if(slime.Warning && slime.Ready>.2f && (int)(clock*14)%2==0)Oval(x,y,5,5,"ffe08a");
        }
        for(int i=0;i<slime.Planets;i++)if(slime.Planet(i).Y<slime.Body.Enemy.Y)Planet(i);
        // Thin marks show how far the planets will swing, and which way.
        if(slime.Warning){
            float r=slime.Small?40:52;
            for(int i=0;i<60;i++){
                if(((i*slime.Spin-(int)(clock*26))%10+10)%10>5)continue;
                float a=i*MathF.Tau/60;
                Ink(slime.Body.Enemy+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*.8f),slime.Ready>=slime.Follows?hordeSet:hordeWarm,.75f);
            }
        }
        Beast(slime.Small?"Small Slime":"Slime",slime.Body,HordePose(slime),slime.Aim.X>=0?1:-1);
        for(int i=0;i<slime.Planets;i++)if(slime.Planet(i).Y>=slime.Body.Enemy.Y)Planet(i);
    }
}
