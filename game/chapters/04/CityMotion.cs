using System;
using System.Collections.Generic;
using Godot;

// The districts are painted once. Whatever moves in them leaves its place here while it is painted,
// and the room stirs those places again in every frame.
internal enum Stir { Fall,Pool,Puddle,Fountain,Fire,Lamp,Candle,Cloth,Wash,Leaves }
internal readonly record struct Stirring(Stir Kind,int X,int Y,int W,int H);

internal partial class Stonework
{
    readonly List<Stirring> stirring=new();
    void Stirs(Stir kind,int x,int y,int w=0,int h=0)=>stirring.Add(new(kind,x,y,w,h));
    /// <summary>The places that move in the district that was painted last.</summary>
    static Stirring[] living=Array.Empty<Stirring>();
    internal static ReadOnlySpan<Stirring> Living=>living;
}

public partial class Room
{
    /// <summary>Water, fire, cloth and leaves of the city. Call it before anyone who stands in the street is drawn.</summary>
    void CityMotion()
    {
        if(landscape==null || visit.Chamber!=null)return;
        bool rain=!visit.Progress.Blessed && !visit.Progress.Still && !Stonework.Roofed(visit.Progress.Area);
        bool snuffed=visit.CandlesOut && visit.Current.Chapter==4;
        foreach(var one in Stonework.Living){
            if(snuffed && one.Kind is (Stir.Fire or Stir.Lamp or Stir.Candle))continue;
            int x=one.X-cx,y=one.Y-cy;
            if(x>View.Right+100 || y>View.Bottom+80 || x+one.W<View.Left-100 || y+one.H<View.Top-60)continue;
            switch(one.Kind){
                case Stir.Fall: Falling(one);break;
                case Stir.Pool: Glints(x,y,one,rain);break;
                case Stir.Puddle: if(rain)Rings(x,y,one.W,one.H,one.X,2);break;
                case Stir.Fountain: Playing(x,y,one,rain);break;
                case Stir.Fire: Blaze(x,y);break;
                case Stir.Lamp: Lantern(x,y,one.X);break;
                case Stir.Candle: Candlelight(x,y,one.X+one.Y);break;
                case Stir.Cloth: case Stir.Wash: Sway(one);break;
                case Stir.Leaves: Rustle(one);break;
            }
        }
    }
    // A fixed number from 0 to 1 for each small thing.
    static float Chance(int a,int b)
    {
        uint h=(uint)(a*374761393+b*668265263);
        h=(h^h>>13)*1274126177;
        return (h^h>>16)%1000/1000f;
    }
    /// <summary>Copy a piece of the painted district to another place on the screen.</summary>
    void Shift(int x,int y,int w,int h,int right,int down)=>frame.BlitRect(landscape,new(x,y,w,h),new(x-cx+right,y-cy+down));

    void Falling(Stirring one)
    {
        // Each thread slides down at its own speed and comes in again under the lip.
        int top=one.Y+5,high=one.H-8;
        for(int i=0;i<one.W;i+=6){
            int w=Math.Min(6,one.W-i),off=(int)(clock*(42+18*Chance(one.X+i,3))+99*Chance(i,7))%high;
            if(off==0)continue;
            Shift(one.X+i,top,w,high-off,0,off);Shift(one.X+i,top+high-off,w,off,0,off-high);
        }
        // Foam boils where it lands.
        int beat=(int)(clock*6),x=one.X-cx,foot=one.Y+one.H-cy;
        for(int k=0;k<one.W/11;k++){
            int at=(beat+k*5)/3,u=x+2+(int)(Chance(at,k*13+one.X)*(one.W-9)),v=foot-1+(int)(Chance(k,at)*5),size=(beat+k*5)%3;
            Box(u-1,v,5+size,2,"8fbfc0");Box(u,v-1,3+size,2,"dff2ea");if(size==1)Box(u+1,v-3,1,1,"f4fffa");if(size==2)Box(u+4,v-2,1,1,"c4e4dd");
        }
    }
    void Glints(int x,int y,Stirring one,bool rain)
    {
        var pale=Canvas.Ink("a8d9d6");
        int count=Math.Clamp(one.W*one.H/1100,5,14);
        for(int k=0;k<count;k++){
            float t=clock*.34f+Chance(k,one.X);
            int turn=(int)t;
            t-=turn;
            int n=4+(int)(Chance(k,turn+5)*7),u=x+3+(int)(Chance(turn,k*7+one.X)*(one.W-n-8))+(int)(t*4),v=y+7+(int)(Chance(turn*3,k+one.Y)*(one.H-10));
            float ink=t is <.22f or >.78f?.22f:.5f;
            for(int i=0;i<n;i++)frame.Tint(u+i,v,pale,ink);
            if(ink>.4f && n>6)for(int i=2;i<n-2;i++)frame.Tint(u+i+1,v+2,pale,.2f);
        }
        if(rain)Rings(x+6,y+8,one.W-12,one.H-12,one.X,Math.Clamp(one.W*one.H/2600,2,9));
    }
    /// <summary>A drop opens three rings, one after the other, and is gone.</summary>
    void Rings(int x,int y,int w,int h,int seed,int count)
    {
        for(int k=0;k<count;k++){
            float t=clock*1.5f+Chance(seed,k*3);
            int turn=(int)t,step=(int)((t-turn)*6);
            if(step>2)continue;
            Ripple(x+(int)(Chance(turn,k+seed)*w),y+(int)(Chance(k*5+seed,turn)*h),step,"b4ccd6");
        }
    }
    void Ripple(int x,int y,int step,string hue)
    {
        var ink=Canvas.Ink(hue);
        if(step==0){frame.Tint(x,y,ink,.8f);frame.Tint(x,y-2,ink,.6f);return;}
        int rx=step*3,ry=step;
        float amount=step==1?.6f:.32f;
        for(int i=1-rx;i<rx;i++){frame.Tint(x+i,y-ry,ink,Math.Abs(i)<rx-step?amount*.7f:0);frame.Tint(x+i,y+ry,ink,Math.Abs(i)<rx-step?amount:0);}
        for(int j=1-ry;j<ry;j++)foreach(int s in new[]{-1,1}){frame.Tint(x+s*rx,y+j,ink,amount);}
        if(step==2)foreach(int s in new[]{-1,1}){frame.Tint(x+s*(rx-1),y-1,ink,amount);frame.Tint(x+s*(rx-1),y+1,ink,amount);}
    }
    void Playing(int x,int y,Stirring one,bool rain)
    {
        int rx=one.W,ry=one.H;
        // Drops run along the two arcs that are already painted.
        foreach(int d in new[]{-1,1}){
            for(int k=0;k<5;k++){
                float t=(clock*24+k*5.2f+(d>0?2:0))%26;
                int i=(int)t,u=x+d*(18+i*(rx-30)/26),v=y-22+i*i/20-i/3;
                Box(u,v,1,4,"ffffff");Box(u,v-3,1,2,"5fa6b0");
                if(k%2==0)Box(u+d,v+1,1,2,"c4eeea");
            }
            int land=x+d*(18+25*(rx-30)/26),step=(int)(clock*5+(d>0?1:0))%4;
            if(step<3)Ripple(land,y+9,step,"d4f2ee");
            Box(land-1+(int)(clock*9)%3,y+4-(int)(clock*9)%2,1,2,"e9fbf6");
        }
        var pale=Canvas.Ink("a8d9d6");
        for(int k=0;k<rx/8;k++){
            float t=clock*.4f+Chance(k,one.X);
            int turn=(int)t;
            t-=turn;
            float a=Chance(turn,k+one.X)*MathF.Tau,far=MathF.Sqrt(Chance(k,turn));
            int u=x+(int)((rx-17)*far*MathF.Cos(a))+(int)(t*3),v=y+4+(int)((ry-12)*far*MathF.Sin(a));
            // The figure in the middle hides the water behind it.
            if(Math.Abs(u-x)<21 && v<y+7)continue;
            for(int i=-3;i<3;i++)frame.Tint(u+i,v,pale,t is <.25f or >.75f?.25f:.6f);
        }
        if(rain)Rings(x-rx/2,y+(ry>30?10:4),rx,ry/3,one.X,2);
    }
    static readonly int[][] blaze={new[]{3,9,15,21,14,16,7,2},new[]{5,7,17,16,20,11,9,3},new[]{2,11,13,18,22,13,5,4},new[]{4,14,12,22,15,18,10,2}};
    void Blaze(int x,int y)
    {
        int beat=(int)(clock*8);
        var tall=blaze[beat%4];
        for(int i=0;i<8;i++){
            int h=tall[i],u=x-8+i*2,lean=h>14?(beat/2%2==0?1:-1):0;
            Box(u,y-h,2,h,"d8542a");Box(u+lean,y-h-2,1,3,"d8542a");
            if(h>5)Box(u,y-h*3/4,2,h*3/4,"f6a23f");
            if(h>9)Box(u,y-h/2,2,h/2,"ffdf82");
            if(h>17)Box(u,y-h/4,2,h/4,"fffbe0");
        }
        for(int k=0;k<3;k++){
            float t=clock*.8f+k*.37f;
            int turn=(int)t;
            t-=turn;
            int u=x-5+(int)(Chance(turn,k)*11)+(int)MathF.Round(3*MathF.Sin(t*7+k*2)),v=y-16-(int)(t*30);
            Box(u,v,1,t<.5f?2:1,t<.4f?"ffdf82":t<.75f?"f6a23f":"a84a30");
        }
        if(beat%4 is 1 or 3)frame.Glow(x,y-6,beat%4==1?46:36,beat%4==1?30:24,Canvas.Ink("ff9440"),.13f);
    }
    // The two steps of a small flame: how far it leans, and how bright it is.
    (int Lean,bool Bright) Waver(int seed)
    {
        float a=clock*(2.3f+Chance(seed,1))+seed*1.7f,wave=MathF.Sin(a)+.6f*MathF.Sin(a*2.7f);
        return (wave>.9f?1:wave<-.9f?-1:0,MathF.Sin(a*1.9f+1)>.15f);
    }
    void Lantern(int x,int foot,int seed)
    {
        var (lean,bright)=Waver(seed);
        Box(x-1,foot-13,3,13,"e8862f");
        Box(x-1,foot-5,3,4,"fff0ab");Box(x+(lean>0?0:-1),foot-8,lean==0?3:2,3,"ffe08a");Box(x+lean,foot-(bright?11:10),1,bright?4:3,"ffd070");
        if(bright)frame.Glow(x,foot-6,22,20,Canvas.Ink("ffa040"),.16f);
    }
    void Candlelight(int x,int foot,int seed)
    {
        var (lean,bright)=Waver(seed);
        Box(x-1,foot-4,3,3,"f39a3c");Box(x,foot-3,1,2,"fffbe0");
        Box(x+(lean<0?-1:0),foot-6,lean==0?1:2,2,"ffc95c");Box(x+lean,foot-(bright?8:7),1,2,"ffe9a0");
        if(bright)frame.Glow(x,foot-3,15,12,Canvas.Ink("ffa850"),.16f);
    }
    /// <summary>Hanging cloth. The top is fixed, and a slow wave runs down to the hem.</summary>
    void Sway(Stirring one)
    {
        bool wash=one.Kind==Stir.Wash;
        float beat=clock*(wash?3.1f:3.9f)+one.X*.21f,gust=.75f+.45f*MathF.Sin(clock*.7f+one.X*.01f);
        for(int j=one.H/4;j<one.H;j++){
            float down=j/(float)one.H;
            int side=(int)MathF.Round(MathF.Sin(beat-down*(wash?1.2f:4.4f))*down*1.5f*gust);
            if(side>0)Shift(one.X-1,one.Y+j,one.W+1,1,1,0);
            else if(side<0)Shift(one.X,one.Y+j,one.W+1,1,-1,0);
        }
    }
    static readonly (int X,int Y,int W,int H)[] clusters={(-17,-52,11,6),(-6,-64,12,6),(5,-52,12,7),(-9,-42,10,5)};
    void Rustle(Stirring one)
    {
        for(int k=0;k<clusters.Length;k++){
            float a=clock*(1.1f+.3f*Chance(one.X,k))+k*1.9f+one.X;
            if(MathF.Sin(a)+.5f*MathF.Sin(a*2.3f)<.55f)continue;
            var (x,y,w,h)=clusters[k];
            // Rounded, so that no corner of the piece shows
            for(int j=0;j<h;j++){int cut=j==0 || j==h-1?3:j==1 || j==h-2?1:0;Shift(one.X+x+cut,one.Y+y+j,w-2*cut,1,1,k%2==0?0:1);}
        }
    }
}
