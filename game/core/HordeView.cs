using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    static readonly Color hordeDark=Canvas.Ink("120d16");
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

    /// <summary>What the mark of a kind is made of.</summary>
    static Matter HordeMatter(string kind)=>kind switch{
        "Hollow Star"=>Matter.Night,"Star Eye"=>Matter.Stars,
        "Mad Sailor" or "Tidebound" or "Eel" or "Siren"=>Matter.Sea,
        "Mummy" or "Great Scarab"=>Matter.Glyphs,"Sand Wraith" or "Scarab"=>Matter.Sand,"Tall One"=>Matter.Shadow,
        "Frost Guard"=>Matter.Frost,"Burrower" or "Troll" or "Wisp"=>Matter.Ice,
        "Watchman" or "King's Guard"=>Matter.Steel,"Hound"=>Matter.Gouge,"Butler"=>Matter.Wax,
        "Binder"=>Matter.Thread,"Unwritten" or "Horror"=>Matter.Paper,
        _=>Matter.Stone};
    /// <summary>In a hall the walls cut a mark off. On a road nothing does.</summary>
    OmenGround Walled(Omen mark)
    {
        const int spare=4;
        var (left,top,right,bottom)=mark.Box;
        (int Left,int Top,int Right,int Bottom) hall=(Arena.Left-spare,Arena.Top-spare,Arena.Right+spare,Arena.Bottom+spare);
        if(visit.Challenge==null || left>=hall.Left && top>=hall.Top && right<=hall.Right && bottom<=hall.Bottom)return Study(mark);
        return Study(("walled",mark),()=>new(("walled",mark),mark,
            (Math.Max(left,hall.Left),Math.Max(top,hall.Top),Math.Min(right,hall.Right),Math.Min(bottom,hall.Bottom)),p=>mark.Depth(p)>0));
    }
    /// <summary>The exact ground of a blow. The rim closes when the aim is fixed.</summary>
    void HordeGround(Fiend one)
    {
        if(!one.Warning && !one.Striking || one.Cover.Shape==Cover.None)return;
        var (from,ground)=one.Marked;
        var mark=ground.Shape switch{
            Cover.Line=>Omen.Line(from-one.Aim*8,one.Aim,ground.Far+8,ground.Wide),
            Cover.Arc=>Omen.Arc(from,one.Aim,ground.Far,ground.Wide,ground.Near),
            Cover.Spot=>Omen.Spot(one.Target,ground.Far),
            _ when ground.Near>0=>Omen.Arc(from,V.UnitX,ground.Far,MathF.PI,ground.Near),
            _=>Omen.Spot(from,ground.Far)};
        if(one.Kind=="Frost Guard" && one.Striking){FrostBurst(mark,one.Swept);OmenRim(mark,1);return;}
        Foretell(Walled(mark),HordeMatter(one.Kind),one.Striking?1:one.Ready,one.Follows);
    }
    void HordeTrace(Trace trace)
    {
        if(trace.Age<trace.Warn){
            Foretell(Walled(Omen.Line(trace.At-trace.Way*(trace.Length/2),trace.Way,trace.Length,trace.Wide)),Matter.Sand,trace.Age/trace.Warn);
            return;
        }
        float rise=Math.Clamp((trace.Seconds+.4f-trace.Age)/.4f,0,1);
        string low="5a3428",mid="a5693c",top="e0a567";
        for(float i=-trace.Length/2;i<=trace.Length/2;i++){
            var p=trace.At+trace.Way*i;
            int high=(int)((15+4*MathF.Sin(i*.7f))*rise);
            for(int k=0;k<high;k++)Ink(p-new V(0,k),Canvas.Ink(k>high-3?top:((int)i+k/4*3)%7==0?low:mid),1);
        }
    }
}
