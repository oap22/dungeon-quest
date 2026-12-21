using System;
using System.Numerics;
using System.Collections.Generic;

public sealed partial class Visit
{
    internal readonly Queue<Vector2> Prints=new();
    internal static readonly Vector2[] ThinSpots={new(388,151),new(505,241),new(640,274)};
    internal static readonly int[] Shelters={129,291,407};
    internal float Fracture {get;private set;}
    internal int WeakIce {get;private set;}=-1;
    internal bool Gripping=>Progress.Taken.Contains("glacier:Frostwalker Greaves");
    internal float Gale=>Progress.Area!="frostpass" || Progress.Taken.Contains("glacier:Relic of Winter")
        ?0:MathF.Max(0,MathF.Sin(Time*1.9f));
    internal bool HasPrints=>surface==Progress.Area && Prints.Count!=0;
    string surface;
    Vector2 velocity,lastPrint;
    partial void RoadSurface(float dt,ref Vector2 delta)
    {
        if(surface!=Progress.Area){
            surface=Progress.Area;
            velocity=Vector2.Zero;
            WeakIce=-1;Fracture=0;
            Prints.Clear();lastPrint=Feet;
        }
        if(dt<=0)return;
        if(surface=="quarter" && !Progress.Taken.Contains("undertow:Relic of the Tides") &&
           Feet.Y is >96 and <165 or >350 and <419){
            delta*=.71f;
            delta.X+=dt*(Feet.Y>260?22:-22);
        }
        if(surface=="watch" && !Gripping){
            velocity=Vector2.Lerp(velocity,delta/dt,1-MathF.Exp(-dt*6));
            if(velocity.LengthSquared()<.25f)velocity=Vector2.Zero;
            delta=velocity*dt;
            int ice=Array.FindIndex(ThinSpots,p=>Vector2.DistanceSquared(p,Feet)<18*18);
            if(WeakIce!=ice){WeakIce=ice;Fracture=0;}
            if(ice<0)return;
            Fracture+=dt;
            if(Fracture>=.65f){
                // Reach the solid lip on the nearest side, even after saving on a crack.
                var center=ThinSpots[ice];
                var lip=ice==0?new Vector2(425,Feet.Y):new Vector2(Feet.X,center.Y>260?235:284);
                delta=lip-Feet;
                velocity=Vector2.Zero;
                Fracture=0;WeakIce=-1;
            }
            return;
        }
        if(surface is not ("whitewood" or "frostpass" or "glacier" or "frostroad"))return;
        if(!Gripping){
            if(surface=="whitewood")delta*=.78f;
            if(!Array.Exists(Shelters,y=>Math.Abs(Feet.Y-y)<21))delta.X+=Gale*dt*53;
        }
        if(Vector2.DistanceSquared(Feet,lastPrint)>100){
            if(Prints.Count>=18){Prints.Dequeue();Prints.Dequeue();}
            Prints.Enqueue(Feet);
            lastPrint=Feet;
        }
    }
}
