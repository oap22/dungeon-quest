using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void Stroke(int x,int y,int u,int v,int size,string color)
    {
        int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        uint ink=Canvas.Bits(color);
        for(int i=0;i<=steps;i++)
            frame.FillRect(x+(u-x)*i/steps-size/2,y+(v-y)*i/steps-size/2,size,size,ink);
    }

    void Oval(int x,int y,int w,int h,string color)
    {
        uint ink=Canvas.Bits(color);
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(float)(h*h)));
            frame.FillRect(x-r,y+i,2*r+1,1,ink);
        }
    }

    void Ring(V center,float radius,string color)
    {
        for(int i=0;i<80;i++){
            float angle=i*MathF.Tau/80;
            Box((int)(center.X+Math.Cos(angle)*radius),(int)(center.Y+Math.Sin(angle)*radius),2,1,color);
        }
    }

}
