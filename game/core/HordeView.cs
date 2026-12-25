using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    static readonly Color hordeWarm=Canvas.Ink("f08a35"),hordeSet=Canvas.Ink("ffe08a"),hordeDark=Canvas.Ink("120d16");
    void Ink(V p,Color ink,float strength)=>frame.Tint((int)MathF.Round(p.X)-cx,(int)MathF.Round(p.Y)-cy,ink,strength);

    /// <summary>The ground marks first, then the creatures in the order of their feet.</summary>
    void DrawHorde(Horde horde,Action<float,Action> place)
    {
        foreach(var trace in horde.Traces)HordeTrace(trace);
        foreach(var one in horde.Pack)if(one.Body.Life>0){
            HordeGround(one);
            PeakGround(one,horde);ThirdGround(one,horde);FourthGround(one,horde);FifthGround(one,horde);
        }
        foreach(var one in horde.Pack){
            if(one.Body.Life>0)place(one.Body.Enemy.Y,()=>HordeCreature(one,horde));
            else place(one.Body.Enemy.Y-1,()=>FifthRest(one));
            // What one of them does to your eyes lies over everything.
            place(9999,()=>FifthVeil(one));
        }
    }
    /// <summary>The same in a hall that has no other things to sort.</summary>
    void DrawPack(Horde horde)
    {
        var standing=new List<(float Y,Action Draw)>();
        DrawHorde(horde,(y,draw)=>standing.Add((y,draw)));
        foreach(var (y,draw) in standing.OrderBy(thing=>thing.Y))Sorted(y,draw);
    }
    // Each chapter draws what only its own creatures have.
    partial void PeakGround(Fiend one,Horde horde);
    partial void ThirdGround(Fiend one,Horde horde);
    partial void FourthGround(Fiend one,Horde horde);
    partial void FifthGround(Fiend one,Horde horde);
    partial void FifthRest(Fiend one);
    partial void FifthVeil(Fiend one);
    /// <summary>A chapter can draw one of its creatures by itself.</summary>
    partial void ThirdBody(Fiend one,Horde horde,ref bool drawn);
    partial void FourthBody(Fiend one,Horde horde,ref bool drawn);
    partial void FifthBody(Fiend one,Horde horde,ref bool drawn);
    partial void PeakBody(Fiend one,Horde horde,ref bool drawn);

    /// <summary>The pose of a creature from the clock of its blow.</summary>
    Pose HordePose(Fiend one)
    {
        float hit=one.Striking?1:one.Open && one.Body.Attack>one.Blow.After*.6f?.5f:0;
        return one.Still && one.Body.Attack<=0?new(0,one.Rank):Pose.At(clock+one.Body.Enemy.X*.01f,one.Ready,hit,one.Rank);
    }
    void HordeCreature(Fiend one,Horde horde)
    {
        bool drawn=false;
        PeakBody(one,horde,ref drawn);ThirdBody(one,horde,ref drawn);FourthBody(one,horde,ref drawn);FifthBody(one,horde,ref drawn);
        if(!drawn)Beast(one.Art,one.Body,HordePose(one),one.Aim.X>=0?1:-1,one.Lift);
        if(one.Body.Shown>0)ShownBody(one);
    }

    /// <summary>The exact ground of a blow. It fills while the warning runs, and turns bright when the aim is fixed.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void HordeGround(Fiend one)
    {
        if(!one.Warning && !one.Striking || one.Cover.Shape==Cover.None)return;
        if(one.Kind=="Frost Guard"){
            var ice=Omen.Arc(one.Body.Enemy,one.Aim,one.Cover.Far,one.Cover.Wide,one.Cover.Near);
            if(one.Striking){FrostBurst(ice,one.Swept);OmenRim(ice,1);}else Foretell(ice,Matter.Frost,one.Ready,one.Follows);
            return;
        }
        bool set=one.Ready>=one.Follows || one.Striking;
        var ink=set?hordeSet:hordeWarm;
        float fill=one.Striking?1:one.Ready,far=one.Cover.Far;
        var at=one.Body.Enemy;
        if(one.Cover.Shape==Cover.Line){
            var side=new V(-one.Aim.Y,one.Aim.X);
            for(float i=12;i<far;i++){
                var p=at+one.Aim*i;
                foreach(int d in new[]{-1,1})if((int)i%8<5)Ink(p+side*d*one.Cover.Wide,ink,set?.85f:.5f);
                if(i<far*fill)for(float k=-one.Cover.Wide+2;k<one.Cover.Wide-1;k++)if(((int)i+(int)k&1)==0)Ink(p+side*k,one.Striking?hordeSet:hordeWarm,.38f);
            }
            return;
        }
        var middle=one.Cover.Shape==Cover.Spot?one.Target:at;
        float head=MathF.Atan2(one.Aim.Y,one.Aim.X),half=one.Cover.Shape==Cover.Arc?one.Cover.Wide:4,near=one.Cover.Near;
        int reach=(int)far+1;
        uint rim=Canvas.Bits(ink),body=Canvas.Bits(one.Striking?hordeSet:hordeWarm);
        int strong=Canvas.Weight(set?.9f:.6f),soft=Canvas.Weight(one.Striking?.5f:.36f);
        bool part=half<MathF.PI;
        for(int j=-reach;j<=reach;j++)for(int i=-reach;i<=reach;i++){
            float r=MathF.Sqrt(i*i+j*j);
            if(r>far || r<near)continue;
            bool edge=r>far-1.4f || near>0 && r<near+1.4f;
            if(!edge && (r-near>=(far-near)*fill || (i+j&1)!=0))continue;
            // The angle costs the most, so it comes last.
            if(part && Math.Abs(MathF.IEEERemainder(MathF.Atan2(j,i)-head,MathF.Tau))>half)continue;
            frame.Tint((int)MathF.Round(middle.X+i)-cx,(int)MathF.Round(middle.Y+j)-cy,edge?rim:body,edge?strong:soft);
        }
    }
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void HordeTrace(Trace trace)
    {
        var side=new V(-trace.Way.Y,trace.Way.X);
        float rise=trace.Age<trace.Warn?trace.Age/trace.Warn:Math.Clamp((trace.Seconds+.4f-trace.Age)/.4f,0,1);
        string low="5a3428",mid="a5693c",top="e0a567";
        for(float i=-trace.Length/2;i<=trace.Length/2;i++){
            var p=trace.At+trace.Way*i;
            if(trace.Age<trace.Warn){
                if((int)(i+trace.Length)%6<4)foreach(int d in new[]{-1,1})Ink(p+side*d*trace.Wide,hordeSet,.8f);
                continue;
            }
            int high=(int)((15+4*MathF.Sin(i*.7f))*rise);
            for(int k=0;k<high;k++)frame.Tint((int)MathF.Round(p.X)-cx,(int)MathF.Round(p.Y-k)-cy,Canvas.Bits(k>high-3?top:((int)i+k/4*3)%7==0?low:mid),256);
        }
    }
}
