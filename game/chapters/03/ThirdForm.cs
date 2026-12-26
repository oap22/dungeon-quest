using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

/// <summary>Paints rounded, lit bodies in five flat tones around a foot point at (0,0).</summary>
internal class ThirdForm
{
    protected readonly Canvas sheet;
    readonly int half,tall;
    internal ThirdForm(int half,int tall)
    {
        this.half=half;this.tall=tall;
        sheet=new Canvas(2*half+1,tall+30,half,tall);
    }
    protected ThirdForm(Canvas sheet)=>this.sheet=sheet;

    // Halls are painted on other threads too.
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string,Color[]> palettes=new();
    // Outline, shadow, middle, light, glint.
    static Color[] Tones(string hues)
    {
        if(!palettes.TryGetValue(hues,out var tones))palettes[hues]=tones=Array.ConvertAll(hues.Split(' '),h=>new Color(h));
        return tones;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static int Lit(float u,float v)
    {
        // The light stands to the upper left and a little in front.
        float shine=-.5f*u-.62f*v+.6f*MathF.Sqrt(Math.Max(0,1-u*u-v*v));
        return shine>.9f?4:shine>.55f?3:shine>.06f?2:1;
    }
    internal void Clear()=>sheet.Fill(Colors.Transparent);
    internal void Box(int x,int y,int w,int h,string color)=>sheet.FillRect(x,y,w,h,Canvas.Bits(color));
    internal void Oval(int x,int y,int w,int h,string color)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            Box(x-r,y+i,2*r+1,1,color);
        }
    }
    internal void Line(int x,int y,int u,int v,int size,string color)
    {
        int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=steps;i++)Box(x+(u-x)*i/steps-size/2,y+(v-y)*i/steps-size/2,size,size,color);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal void Orb(int x,int y,int rx,int ry,string hues)
    {
        var tones=Tones(hues);
        float a=rx+.5f,b=ry+.5f;
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            float u=i/a,v=j/b;
            if(u*u+v*v>1)continue;
            float s=(Math.Abs(i)+1)/a,t=(Math.Abs(j)+1)/b;
            bool rim=s*s+v*v>1 || u*u+t*t>1;
            sheet.SetPixel(x+i,y+j,tones[rim?0:Lit(u,v)]);
        }
    }
    /// <summary>A round limb that can taper from one joint to the next.</summary>
    internal void Limb(int x,int y,int u,int v,float from,float to,string hues,bool rim=true)
    {
        var tones=Tones(hues);
        float dx=u-x,dy=v-y,length=Math.Max(1,dx*dx+dy*dy),wide=Math.Max(from,to);
        int left=(int)(Math.Min(x,u)-wide-1),right=(int)(Math.Max(x,u)+wide+1);
        int top=(int)(Math.Min(y,v)-wide-1),bottom=(int)(Math.Max(y,v)+wide+1);
        for(int j=top;j<=bottom;j++)for(int i=left;i<=right;i++){
            float t=Math.Clamp(((i-x)*dx+(j-y)*dy)/length,0,1);
            float r=from+(to-from)*t,a=(i-x-dx*t)/r,b=(j-y-dy*t)/r,d=a*a+b*b;
            if(d>1)continue;
            float inner=(r-1.05f)/r;
            sheet.SetPixel(i,j,tones[rim && d>inner*inner?0:Lit(a,b)]);
        }
    }
    /// <summary>Hanging cloth between two widths, with folds that fall to the hem.</summary>
    internal void Robe(int x,int top,int bottom,int narrow,int wide,string hues,float sway=0,int folds=3)
    {
        var tones=Tones(hues);
        for(int y=top;y<=bottom;y++){
            float t=(y-top)/(float)Math.Max(1,bottom-top);
            int w=(int)(narrow+(wide-narrow)*MathF.Pow(t,.8f)),c=x+(int)(sway*t*t);
            for(int i=-w;i<=w;i++){
                float u=i/(w+1f),fold=MathF.Sin((u*folds+.2f)*MathF.PI)*(.25f+.5f*t);
                float shine=.42f-.62f*u+fold*.55f-t*.16f;
                int hem=y>bottom-1-(int)(1.5f+1.5f*MathF.Sin(u*folds*MathF.PI))?0:-1;
                sheet.SetPixel(c+i,y,tones[Math.Abs(i)==w || hem==0?0:shine>.86f?4:shine>.45f?3:shine>.02f?2:1]);
            }
        }
    }
    /// <summary>A flat plate with a lit upper left edge and a dark foot.</summary>
    internal void Plate(int x,int y,int w,int h,string hues)
    {
        var t=hues.Split(' ');
        Box(x,y,w,h,t[0]);Box(x+1,y+1,w-2,h-2,t[2]);
        Box(x+1,y+1,w-2,1,t[4]);Box(x+1,y+1,1,h-2,t[3]);
        if(h>4)Box(x+2,y+h-2,w-3,1,t[1]);
        if(w>4)Box(x+w-2,y+2,1,h-3,t[1]);
    }
    /// <summary>One wing panel from the wrist to two finger tips, with a hollow lower edge.</summary>
    internal void Sail(int ax,int ay,int bx,int by,int cx,int cy,string hues)
    {
        var tones=Tones(hues);
        float area=(bx-ax)*(cy-ay)-(cx-ax)*(by-ay);
        if(area==0)return;
        for(int y=Math.Min(ay,Math.Min(by,cy));y<=Math.Max(ay,Math.Max(by,cy));y++)
            for(int x=Math.Min(ax,Math.Min(bx,cx));x<=Math.Max(ax,Math.Max(bx,cx));x++){
                float q=((x-ax)*(cy-ay)-(cx-ax)*(y-ay))/area,r=((bx-ax)*(y-ay)-(x-ax)*(by-ay))/area,p=1-q-r;
                if(p<0 || q<0 || r<0)continue;
                float t=r/Math.Max(.001f,q+r),hollow=p-1.1f*t*(1-t);
                if(hollow<0)continue;
                sheet.SetPixel(x,y,tones[hollow<.05f?0:p>.8f || t<.16f?1:t<.5f?2:t<.86f?3:4]);
            }
    }
    internal void Gem(int x,int y,string color)
    {
        for(int k=-3;k<=3;k++){int w=3-Math.Abs(k);Box(x-w,y+k,2*w+1,1,color);}
        Box(x-1,y-1,1,1,"ffffff");
    }
    internal void Stamp(ThirdForm part,int x,int y)=>
        sheet.BlendRect(part.sheet,new(-part.half,-part.tall,part.sheet.Width,part.sheet.Height),new(x-part.half,y-part.tall));

    /// <summary>Lay the body on the floor with its own shadow.</summary>
    /// <param name="lift">Height above the floor. A flying body throws a separate, softer shadow.</param>
    internal void Show(Canvas frame,int x,int y,int foot,int lift=0)
    {
        frame.Contact(x+lift/2,y+lift/5,foot,Math.Max(3,foot/3),lift>12?.32f:.5f);
        var at=new Vector2I(x-half,y-tall);
        if(lift<=12)frame.Cast(sheet,at.X,at.Y,tall+1,.42f,.4f);
        frame.BlendRect(sheet,new(-half,-tall,sheet.Width,sheet.Height),new(at.X,at.Y-lift));
    }
}
