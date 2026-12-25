using System;
using System.Collections.Generic;
using Godot;

/// <summary>The pale spots in the ice that will not carry anybody for long. Each one is painted once.</summary>
static class ThinIce
{
    static readonly Dictionary<(int,bool),Canvas> known=new();
    internal static Canvas Disc(int spot,bool weak)
    {
        if(known.TryGetValue((spot,weak),out var c))return c;
        c=new Canvas(49,49,24,24);
        void Dot(int x,int y,string hue)=>c.FillRect(new(x,y,1,1),Canvas.Ink(hue));
        float Rim(double a)=>19+.8f*MathF.Sin((float)a*5+spot*2)+.7f*MathF.Sin((float)a*11+spot*5);
        for(int y=-22;y<=22;y++)for(int x=-22;x<=22;x++){
            float r=MathF.Sqrt(x*x+y*y*1.1f),edge=Rim(Math.Atan2(y,x)),side=(x+y)/(r+1);
            if(r>edge+(side>.35f?2.2f:1)) continue;
            // Wet and dark where the ice sinks to the lower right, a lit lip to the upper left.
            string hue=r>edge?side>.1f?"24465f":"436888":r>edge-1.3f?side<-.1f?"e2f7fa":"b7e3ec":null;
            if(hue==null){
                float depth=r/edge+.13f*MathF.Sin(x*.31f+spot*3)*MathF.Sin(y*.27f+spot);
                hue=weak?depth<.45f?"66aabd":depth<.8f?"5196ae":"447f99":depth<.45f?"a9cfda":depth<.8f?"92bccb":"7dabbe";
            }
            Dot(x,y,hue);
        }
        var random=new Random(spot*53+11);
        double turn=spot*.9+.3;
        void Cut(int x,int y,int u,int v,bool lit)
        {
            int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
            if(lit)for(int k=0;k<=steps;k++)Dot(x+(u-x)*k/steps+1,y+(v-y)*k/steps+1,"eefcff");
            for(int k=0;k<=steps;k++)Dot(x+(u-x)*k/steps,y+(v-y)*k/steps,"385675");
        }
        for(int j=0;j<6;j++){
            double a=turn+j*Math.Tau/6+random.NextDouble()*.5-.25,far=j%3==1?12:16.5,bend=random.NextDouble()*.7-.35;
            int u=(int)Math.Round(8*Math.Cos(a+bend)),v=(int)Math.Round(8*Math.Sin(a+bend)),p=(int)Math.Round(far*Math.Cos(a)),q=(int)Math.Round(far*Math.Sin(a));
            Cut(0,0,u,v,false);Cut(u,v,p,q,true);
            // Some cracks fork.
            if(j%2==0){double b=a+(bend>0?-.5:.5);Cut(u,v,(int)Math.Round(14*Math.Cos(b)),(int)Math.Round(14*Math.Sin(b)),false);}
        }
        return known[(spot,weak)]=c;
    }
}
