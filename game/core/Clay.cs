using Godot;
using System;
using System.Collections.Generic;

/// <summary>Models one creature frame from rounded parts and shades them in flat tones.</summary>
/// <remarks>
/// (0,0) is the ground contact point and +x is the way the creature faces. A mirrored
/// frame is modelled again, so the light stays in the upper left. A ramp is five
/// colours from dark to light. A mark shifts the tone of a pixel from its place on the part.
/// </remarks>
sealed class Clay
{
    readonly int width,height,side;
    int left,top;

    readonly Color[] paint;
    readonly float[] depth;
    readonly sbyte[] tone;
    int x0,y0,x1,y1;
    /// <summary>A soft part melts into the older parts and keeps only its outer outline.</summary>
    public bool Soft;
    /// <summary>Enlarges every part of a grand specimen.</summary>
    public float Scale=1;
    static readonly Dictionary<string,Color[]> ramps=new();
    static readonly Vector3 light=new(-.52f,-.66f,.54f);

    public Clay(int width,int height,int foot,int side=1)
    {
        this.width=width;this.height=height;this.side=side;
        left=width/2;top=foot;
        paint=new Color[width*height];depth=new float[width*height];tone=new sbyte[width*height];
        Clear();
    }
    /// <summary>Move the origin. A weapon that is modelled around its grip goes into a hand this way.</summary>
    public void Shift(float x,float y){left+=(int)MathF.Round(x*Scale*side);top+=(int)MathF.Round(y*Scale);}
    void Clear()
    {
        Array.Fill(depth,-1);
        (x0,y0,x1,y1)=(width,height,-1,-1);
    }
    // The sixth colour is the outline.
    static Color[] Ramp(string text)
    {
        if(ramps.TryGetValue(text,out var ramp))return ramp;
        var words=text.Split(' ');
        ramp=new Color[6];
        for(int i=0;i<5;i++)ramp[i]=new Color(words[i]);
        ramp[5]=ramp[0].Lerp(new Color("0c0a18"),.62f);
        return ramps[text]=ramp;
    }
    static int Tone(float x,float y,float z)
    {
        float l=x*light.X+y*light.Y+z*light.Z;
        return l>.9f?4:l>.66f?3:l>.24f?2:l>-.14f?1:0;
    }
    void Mark(int x,int y,float z,int value)
    {
        int i=y*width+x;
        if(z<=depth[i])return;
        depth[i]=z;
        tone[i]=(sbyte)Math.Clamp(value,0,4);
        x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
    }
    // Lay the finished part over the older ones with its own outline.
    void Set(string ramp)
    {
        var ink=Ramp(ramp);
        bool In(int x,int y)=>(uint)x<(uint)width && (uint)y<(uint)height && depth[y*width+x]>=0;
        for(int y=Math.Max(0,y0-1);y<=Math.Min(height-1,y1+1);y++)
            for(int x=Math.Max(0,x0-1);x<=Math.Min(width-1,x1+1);x++){
                int i=y*width+x;
                if(depth[i]>=0){paint[i]=ink[tone[i]];continue;}
                bool under=In(x-1,y)||In(x,y-1),over=In(x+1,y)||In(x,y+1);
                if(!under && !over || Soft && paint[i].A>0 && !under)continue;
                if(Soft && paint[i].A>0){paint[i]=ink[1];continue;}
                // Only the shaded side cuts a full dark line into a neighbour.
                paint[i]=paint[i].A==0 || under?ink[5]:ink[0];
            }
        Clear();
    }

    /// <summary>An ellipsoid. A cut below 1 flattens its lower side.</summary>
    public void Ball(float x,float y,float rx,float ry,string ramp,float turn=0,Func<float,float,int> mark=null,float cut=9)
    {
        x*=Scale;y*=Scale;rx*=Scale;ry*=Scale;
        float cx=left+x*side,cy=top+y,cos=MathF.Cos(turn*side),sin=MathF.Sin(turn*side);
        int reach=(int)MathF.Ceiling(Math.Max(rx,ry))+1;
        for(int j=Math.Max(0,(int)cy-reach);j<=Math.Min(height-1,(int)cy+reach);j++)
            for(int i=Math.Max(0,(int)cx-reach);i<=Math.Min(width-1,(int)cx+reach);i++){
                float dx=i-cx,dy=j-cy,a=(dx*cos+dy*sin)/rx,b=(dy*cos-dx*sin)/ry,d=a*a+b*b;
                if(d>1 || b>cut)continue;
                float z=MathF.Sqrt(1-d);
                Mark(i,j,z,Tone(a*cos-b*sin,a*sin+b*cos,z)+(mark?.Invoke(a*side,b)??0));
            }
        Set(ramp);
    }
    /// <summary>A round limb through (x, y, radius) triples.</summary>
    public void Tube(string ramp,Func<float,float,int> mark,params float[] p)
    {
        int joints=p.Length/3-1;
        if(Scale!=1)p=Array.ConvertAll(p,v=>v*Scale);
        for(int k=0;k<joints;k++){
            int n=k*3;
            float ax=left+p[n]*side,ay=top+p[n+1],bx=left+p[n+3]*side,by=top+p[n+4];
            int steps=1+(int)(1.5f*Math.Max(Math.Abs(bx-ax),Math.Abs(by-ay)));
            float length=MathF.Max(.01f,MathF.Sqrt((bx-ax)*(bx-ax)+(by-ay)*(by-ay)));
            float px=-(by-ay)/length,py=(bx-ax)/length;
            for(int s=0;s<=steps;s++){
                float t=s/(float)steps,cx=ax+(bx-ax)*t,cy=ay+(by-ay)*t,r=p[n+2]+(p[n+5]-p[n+2])*t;
                for(int j=Math.Max(0,(int)(cy-r));j<=Math.Min(height-1,(int)(cy+r+1));j++)
                    for(int i=Math.Max(0,(int)(cx-r));i<=Math.Min(width-1,(int)(cx+r+1));i++){
                        float dx=(i-cx)/r,dy=(j-cy)/r,d=dx*dx+dy*dy;
                        if(d>1)continue;
                        float z=MathF.Sqrt(1-d);
                        Mark(i,j,z*r,Tone(dx,dy,z)+(mark?.Invoke((k+t)/joints,(dx*px+dy*py)*side)??0));
                    }
            }
        }
        Set(ramp);
    }
    public void Tube(string ramp,params float[] p)=>Tube(ramp,null,p);
    /// <summary>A flat panel with a lit upper left rim. Points are x, y pairs.</summary>
    public void Plate(string ramp,int level,Func<float,float,int> mark,params float[] p)
    {
        int n=p.Length/2;
        if(Scale!=1)p=Array.ConvertAll(p,v=>v*Scale);
        float low=1e9f,high=-1e9f,near=1e9f,far=-1e9f;
        for(int i=0;i<n;i++){
            float x=left+p[i*2]*side,y=top+p[i*2+1];
            near=Math.Min(near,x);far=Math.Max(far,x);low=Math.Min(low,y);high=Math.Max(high,y);
        }
        bool In(int x,int y)
        {
            bool inside=false;
            for(int i=0,j=n-1;i<n;j=i++){
                float ax=left+p[i*2]*side,ay=top+p[i*2+1],bx=left+p[j*2]*side,by=top+p[j*2+1];
                if(ay>y!=by>y && x<(bx-ax)*(y-ay)/(by-ay)+ax)inside=!inside;
            }
            return inside;
        }
        for(int y=Math.Max(0,(int)low);y<=Math.Min(height-1,(int)high+1);y++)
            for(int x=Math.Max(0,(int)near);x<=Math.Min(width-1,(int)far+1);x++){
                if(!In(x,y))continue;
                int rim=!In(x,y-1)||!In(x-1,y)?1:!In(x,y+1)||!In(x+1,y)?-1:0;
                Mark(x,y,1,level+rim+(mark?.Invoke((x-left)*side,y-top)??0));
            }
        Set(ramp);
    }
    public void Plate(string ramp,int level,params float[] p)=>Plate(ramp,level,null,p);
    /// <summary>A tapered blade, horn or spike from a base point along an angle.</summary>
    public void Spike(string ramp,float x,float y,float angle,float length,float thick,int level=3)
    {
        float c=MathF.Cos(angle),s=MathF.Sin(angle),w=thick/2;
        Plate(ramp,level,x-s*w,y+c*w,x+c*length*.7f-s*w*.8f,y+s*length*.7f+c*w*.8f,
            x+c*length,y+s*length,x+c*length*.7f+s*w*.8f,y+s*length*.7f-c*w*.8f,x+s*w,y-c*w);
    }
    /// <summary>A pointed leaf with a lit spine.</summary>
    public void Leaf(float x,float y,float angle,float length,string ramp)
    {
        float c=MathF.Cos(angle),s=MathF.Sin(angle);
        Ball(x+c*length*.5f,y+s*length*.5f,length*.55f,Math.Max(1.6f,length*.27f),ramp,angle);
        Line(x+c,y+s,x+c*length*.8f,y+s*length*.8f,ramp.Split(' ')[4]);
    }
    /// <summary>A one pixel line without an outline.</summary>
    public void Line(float x,float y,float u,float v,string hex)
    {
        int steps=Math.Max(1,(int)MathF.Ceiling(Scale*Math.Max(Math.Abs(u-x),Math.Abs(v-y))));
        for(int i=0;i<=steps;i++)Dot(x+(u-x)*i/steps,y+(v-y)*i/steps,1,1,hex);
    }
    public void Dot(float x,float y,int w,int h,string hex)
    {
        x*=Scale;y*=Scale;
        if(w>1)w=(int)MathF.Round(w*Scale);
        if(h>1)h=(int)MathF.Round(h*Scale);
        int a=(int)MathF.Round(left+x*side)-(side<0?w-1:0),b=(int)MathF.Round(top+y);
        var ink=new Color(hex);
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)
            if((uint)(a+i)<(uint)width && (uint)(b+j)<(uint)height)paint[(b+j)*width+a+i]=ink;
    }
    /// <summary>A slanted glowing eye in a dark socket.</summary>
    public void Eye(float x,float y,string hex,int size=3)
    {
        Dot(x-1,y-2,size+2,4,"150d1c");
        Dot(x,y-1,size,2,hex);Dot(x+size-1,y-1,1,1,"fffbe0");
    }
    /// <summary>Light the outer edge of everything drawn so far. Colours run from the lit side to the shaded side, then inward.</summary>
    /// <param name="keep">Leaves the edge alone where it returns false, so a neck can run on into a body.</param>
    public void Rime(string lit,string shade,string inner,Func<float,float,bool> keep=null)
    {
        var solid=Array.ConvertAll(paint,c=>c.A>0);
        bool In(int x,int y)=>(uint)x<(uint)width && (uint)y<(uint)height && solid[y*width+x];
        Color high=new(lit),low=new(shade),soft=new(inner);
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            if(!solid[y*width+x] || keep!=null && !keep((x-left)*side/Scale,(y-top)/Scale))continue;
            bool above=!In(x-1,y)||!In(x,y-1),below=!In(x+1,y)||!In(x,y+1);
            if(above||below)paint[y*width+x]=above?high:low;
            else if(!In(x-1,y-1)||!In(x-2,y)||!In(x,y-2)||!In(x+1,y+1)||!In(x+2,y)||!In(x,y+2))paint[y*width+x]=soft;
        }
    }
    public Image Bake()
    {
        var image=new Canvas(width,height);
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            var c=paint[y*width+x];
            if(c.A>0)image.SetPixel(x,y,c);
        }
        return image.Image;
    }
    public int Crown
    {
        get {
            int first=Array.FindIndex(paint,c=>c.A>0);
            return first<0?0:top-first/width;
        }
    }
}
