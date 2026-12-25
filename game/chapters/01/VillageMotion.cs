using Godot;
using System;
using System.Collections.Generic;

// What moves in Willowbrook by itself: leaves, water and rain on the water.
public sealed partial class Canvas
{
    /// <summary>Move leaves sideways by whole pixels. Bark keeps its place.</summary>
    /// <param name="leaf">Pixels that move.</param>
    /// <param name="near">Leaves close to bark. They leave no hole behind.</param>
    public static void Sway(Image source,Canvas to,bool[] leaf,bool[] near,Func<int,int,int> shift)
    {
        var from=Read(source);
        int w=to.Width,h=to.Height;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int i=y*w+x;
            if(from[i]>>24!=0 && !leaf[i]){to.pixels[i]=from[i];continue;}
            int a=x-shift(x,y);
            to.pixels[i]=a>=0 && a<w && leaf[y*w+a]?from[y*w+a]:near[i]?from[i]:0;
        }
    }
    /// <summary>True where a picture has colour. One pass over the memory, without a call for each pixel.</summary>
    /// <param name="only">A last test on red, green and blue, from 0 to 255.</param>
    public static bool[] Covered(Image source,Func<int,int,int,int,bool> only=null)
    {
        var from=Read(source);
        int w=source.GetWidth();
        var solid=new bool[from.Length];
        for(int i=0;i<from.Length;i++){
            uint p=from[i];
            solid[i]=p>>24>25 && (only==null || only(i/w,(int)(p&255),(int)(p>>8&255),(int)(p>>16&255)));
        }
        return solid;
    }
    /// <summary>Mark the blue pixels of a finished picture between two columns of one row.</summary>
    /// <param name="dry">Pixels of these covers are never water.</param>
    public void MarkWater(bool[] open,int y,int from,int to,params bool[][] dry)
    {
        for(int i=y*Width+Math.Max(0,from);i<y*Width+Math.Min(Width,to);i++){
            bool covered=false;
            foreach(var cover in dry)covered|=cover[i];
            if(covered)continue;
            int r=(int)(pixels[i]&255),g=(int)(pixels[i]>>8&255),b=(int)(pixels[i]>>16&255);
            open[i]=b-r>20 && g-b<16;
        }
    }
}

public partial class Room
{
    sealed class Bough {public Canvas Picture;public int Level=-1,Beat=-1;}
    readonly Dictionary<string,(bool[] Leaf,bool[] Near)> foliage=new();
    readonly Dictionary<(string,int),Bough> boughs=new();
    const int SwayBeats=16;
    const float SwaySeconds=3.6f;
    // Find the leaves once. The rule is the one that PrepareLeaves uses.
    (bool[] Leaf,bool[] Near) Foliage(string id)
    {
        if(foliage.TryGetValue(id,out var found))return found;
        var still=art[id+"0"];
        int w=still.GetWidth(),h=still.GetHeight();
        bool round=id=="tree";
        var solid=Canvas.Covered(still);
        var leaf=Canvas.Covered(still,(y,r,g,b)=>round?y<60:g>r && g>b);
        var near=new bool[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            if(!leaf[y*w+x])continue;
            for(int k=-4;k<=4 && !near[y*w+x];k++){
                int a=x+k;
                near[y*w+x]=a>=0 && a<w && !leaf[y*w+a] && solid[y*w+a];
            }
        }
        return foliage[id]=(leaf,near);
    }
    /// <summary>One tree in the wind. The loop is 3.6 seconds long, and each tree starts it at another time.</summary>
    void SwayingTree(string id,int level,int left,int top)
    {
        // Nothing moves in the famine, not even the leaves.
        if(visit.Starving){Stamp(id+level,left,top);return;}
        var still=art[id+level];
        int w=still.GetWidth(),h=still.GetHeight();
        if(left-cx>=View.Right || left+w-cx<View.Left || top-cy>=View.Bottom || top+h-cy<View.Top)return;
        if(!boughs.TryGetValue((id,left),out var bough))boughs[(id,left)]=bough=new(){Picture=new(w,h)};
        int beat=(int)((clock/SwaySeconds+(Hash(left,top)&15)/16f)*SwayBeats)%SwayBeats;
        if(bough.Beat!=beat || bough.Level!=level){
            bough.Beat=beat;bough.Level=level;
            var (leaf,near)=Foliage(id);
            bool willow=id is "west" or "east";
            float turn=beat*MathF.Tau/SwayBeats;
            var reach=new float[h];var strand=new float[w];
            // Strands swing at their tips. A round crown leans at its top.
            for(int y=0;y<h;y++)reach[y]=willow?2.5f*MathF.Pow(Math.Clamp((y-34)/130f,0,1),1.3f):1.35f*Math.Clamp((58-y)/44f,0,1);
            for(int x=0;x<w;x++)strand[x]=willow?MathF.Sin(turn-x/5*.31f)*(.75f+.25f*MathF.Sin(x/5*2.1f)):MathF.Sin(turn-x/9*.2f);
            Canvas.Sway(still,bough.Picture,leaf,near,(x,y)=>(int)MathF.Round(reach[y]*strand[x]));
        }
        frame.BlendRect(bough.Picture,new(0,0,w,h),new(left-cx,top-cy));
    }

    // True where open water shows in the baked picture. Lilies, stones, piers and boards are false.
    bool[] openWater;
    int waterWidth;
    bool Open(int x,int y)=>openWater!=null && x>=0 && y>=0 && x<waterWidth && y*waterWidth+x<openWater.Length && openWater[y*waterWidth+x];
    // The town has its river between two banks and a pond along the lower edge.
    void MapWater(Canvas g)
    {
        if(near==null)Survey();
        waterWidth=g.Width;
        openWater=new bool[g.Width*g.Height];
        for(int y=0;y<g.Height;y++){
            int row=Math.Min(y,639);
            g.MarkWater(openWater,y,(int)MathF.Floor(near[row]+6)+1,(int)MathF.Ceiling(far[row]-6));
            if(y<=535)continue;
            g.MarkWater(openWater,y,0,(int)MathF.Ceiling(near[row]));
            g.MarkWater(openWater,y,(int)MathF.Floor(far[row])+1,g.Width);
        }
    }
    /// <summary>A short streak of sky on the water. It grows, drifts and fades.</summary>
    void Glint(int x,int y,int length,float age,float strength)
    {
        float life=MathF.Min(1,MathF.Min(age,1-age)*4);
        int from=(int)(length*(1-life)/2);
        for(int i=from;i<length-from;i++){
            if(!Open(x+i,y))continue;
            frame.Tint(x+i-cx,y-cy,Canvas.Ink("cfeaf0"),strength);
            // The dark back of the small wave gives the streak its height.
            if(i<length-from-1 && Open(x+i+1,y+1))frame.Tint(x+i+1-cx,y+1-cy,Canvas.Ink("0f2440"),strength*.6f);
        }
    }
    /// <summary>The river under the stone bridge runs towards the viewer.</summary>
    void WillowRiver()
    {
        for(int i=0;i<72;i++){
            float speed=9+i%5*2,seconds=5+i%4,at=clock/seconds+Hash(i,91)%97/97f;
            int turn=(int)at;
            float age=at-turn;
            int x=104+Hash(i,turn*3+92)%250,y=Hash(turn+7,i+93)%360-20+(int)(age*seconds*speed);
            Glint(x+(int)MathF.Round(2*MathF.Sin(clock*1.3f+i)),y,4+i%5,age,.34f);
        }
        RainRings(14,104,0,250,360);
    }
    float RainNow()
    {
        if(visit.Progress.Still && !visit.Progress.Blessed)return 0;
        if(!visit.Progress.Blessed)return 1;
        if(visit.Progress.Farewell<5 || morningClock%265<120)return 0;
        return Math.Clamp(Math.Min(morningClock%265-120,265-morningClock%265)/24,0,1);
    }
    /// <summary>Drops land on open water and leave two flat rings.</summary>
    void RainRings(int count,int left,int top,int width,int height)
    {
        count=(int)((count+visit.Fallen*3)*RainNow());
        for(int i=0;i<count;i++){
            float at=clock*1.15f+Hash(i,left+97)%89/89f;
            int turn=(int)at,x=left+Hash(turn*5+i,98)%width,y=top+Hash(i*7+3,turn+99)%height;
            float age=at-turn;
            if(age>.62f || !Open(x,y))continue;
            int r=age<.14f?0:age<.34f?2:4;
            float ink=age<.14f?.75f:age<.34f?.6f:.36f;
            void Dot(int a,int b,float amount){if(Open(x+a,y+b))frame.Tint(x+a-cx,y+b-cy,Canvas.Ink("d5edf2"),amount);}
            if(r==0){Dot(0,0,ink);Dot(0,-1,ink);Dot(0,-2,ink*.6f);continue;}
            int flat=r/2;
            Dot(-r,0,ink);Dot(r,0,ink);
            for(int a=1-r;a<r;a++){
                if(r==4 && Math.Abs(a)==3){Dot(a,1,ink);Dot(a,-1,ink);continue;}
                Dot(a,flat,ink);Dot(a,-flat,ink*.7f);
            }
        }
    }
}
