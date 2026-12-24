using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    /// <summary>Bark that runs along a limb in ridges, with a few cracks across it.</summary>
    static int Ridges(float u,float v)
    {
        float k=(v*3.1f+MathF.Sin(u*13+v)*.45f+MathF.Sin(u*37+v*2)*.22f+40)%1;
        if((u*23+MathF.Sin(v*4)*.4f+40)%3<.18f)return -1;
        return k<.18f?-2:k<.36f?-1:k>.86f?1:0;
    }
    /// <summary>Moss on the upper side of a limb.</summary>
    static void Moss(Clay c,float[] line,int seed,bool far)
    {
        for(int k=0;k+5<line.Length;k+=3)for(int i=0;i<9;i++){
            float t=i/9f,x=line[k]+(line[k+3]-line[k])*t,y=line[k+1]+(line[k+4]-line[k+1])*t,r=line[k+2]+(line[k+5]-line[k+2])*t;
            int h=(int)(MathF.Abs(MathF.Sin(k*7.3f+i*3.1f+seed*1.9f))*100);
            if(r<1.6f||h>46)continue;
            c.Dot(x,y-r+.6f,2+h%2,1,far?"4a5434":h<12?"a4ac62":"6f7c3e");
            if(h<20)c.Dot(x+1,y-r+1.6f,1,1,far?"343c28":"55602f");
        }
    }
    /// <summary>A small person of wood on a thread. It has carved many of them, and none of them is right.</summary>
    static void Puppet(Clay c,float x,float y,float drop,float sway,int kind,bool far)
    {
        float u=x+sway;string dark=far?"22151f":"331d27",mid=far?"432724":"7a4a30",lit=far?"6d4431":"c8935a";
        string coat=far?"3a3038":kind%3==0?"6a4650":kind%3==1?"4a5a6a":"6a6440";
        c.Line(x,y,u,y+drop,far?"5a4636":"b8965a");
        float v=y+drop;
        // One has no face, one hangs by an arm, and one was never finished.
        c.Dot(u-2,v-1,5,5,dark);c.Dot(u-1,v,3,3,lit);c.Dot(u+1,v+1,1,2,mid);
        if(kind%4!=1){c.Dot(u-1,v+1,1,1,dark);c.Dot(u+1,v+1,1,1,dark);}
        c.Dot(u-3,v+4,7,7,dark);c.Dot(u-2,v+5,5,5,coat);c.Dot(u+1,v+5,2,5,far?"2a2028":"3a2a34");c.Dot(u-2,v+5,1,4,lit);
        c.Line(u-3,v+5,u-4-kind%2,v+9-kind%3*3,mid);if(kind%4!=3)c.Line(u+3,v+5,u+4,v+9,mid);
        c.Line(u-1,v+10,u-1-kind%2,v+14,mid);if(kind%4!=2)c.Line(u+1,v+10,u+2,v+14,mid);
    }
    /// <summary>A face that the bark is slowly growing over.</summary>
    static void BarkFace(Clay c,float x,float y,int kind)
    {
        c.Soft=true;c.Ball(x,y,5.4f,7,Trunk,kind*.12f-.1f,(u,v)=>MathF.Abs(u*u+v*v-.62f)<.13f?-1:0);c.Soft=false;
        c.Dot(x-3,y-2,2,3,"1c0f16");c.Dot(x+1,y-2,2,3,"1c0f16");c.Dot(x-3,y-3,3,1,"63392d");c.Dot(x+1,y-3,3,1,"63392d");
        c.Dot(x-1,y+3,2,kind%2==0?3:1,"1c0f16");c.Line(x-1,y-1,x-1,y+1,"ebca8a");
    }
}

public partial class Room
{
    static readonly string[] mossInk={"343c28","55602f","6f7c3e","a4ac62"};
    static float BarkSpot(int i,int seed){uint h=(uint)(i*73856093^seed*19349663);h=(h^h>>13)*2654435761;return (h>>16)/65536f;}
    /// <summary>A long limb of old wood: ridges along it, swollen joints, knots, and moss where the rain falls.</summary>
    /// <param name="kind">3 is bark and 2 was struck just now.</param>
    void HollowLimb(int kind,int seed,params Vector3[] p)
    {
        // A struck limb has the same pale colours as the struck trunk.
        var ink=kind==2?Array.ConvertAll("a8966e c8b48a dcc89a ecdcb0 f8eece".Split(' '),Canvas.Ink):Bones(kind);
        var night=Canvas.Ink(kind==2?"8c7a5c":"140c14");
        var moss=Array.ConvertAll(mossInk,Canvas.Ink);
        Vector3 At(int i)=>p[Math.Clamp(i,0,p.Length-1)];
        var spots=new List<(V At,V Side,float R,float Run)>();
        var marks=new float[p.Length];
        float run=0;
        for(int k=0;k<p.Length-1;k++){
            Vector3 a=At(k-1),b=At(k),c=At(k+1),d=At(k+2);
            Vector3 Curve(float t)=>.5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t);
            var gap=c-b;
            int steps=Math.Max(2,(int)(1.8f*MathF.Sqrt(gap.X*gap.X+gap.Y*gap.Y)));
            var last=b;
            for(int i=1;i<=steps;i++){
                var here=Curve(i/(float)steps);
                float dx=here.X-last.X,dy=here.Y-last.Y,length=MathF.Max(.001f,MathF.Sqrt(dx*dx+dy*dy));
                run+=length;last=here;
                spots.Add((new(here.X,here.Y),new(-dy/length,dx/length),here.Z,run));
            }
            marks[k+1]=run;
        }
        for(int i=0;i<spots.Count;i++){
            var o=spots[i];
            float near=99;
            for(int k=1;k<p.Length-1;k++)near=Math.Min(near,Math.Abs(o.Run-marks[k]));
            // Gnarled wood: thick at each joint, and never quite even.
            float r=Math.Max(.5f,o.R*(1+.24f*MathF.Exp(-near*near/26)+.10f*MathF.Sin(o.Run*.23f+seed)*MathF.Sin(o.Run*.09f)));
            spots[i]=o with{R=r};
        }
        for(int pass=0;pass<2;pass++)foreach(var o in spots){
            float wide=o.R+(pass==0?1:0);
            for(float v=-wide;v<=wide;v+=.55f){
                int x=(int)MathF.Round(o.At.X+o.Side.X*v),y=(int)MathF.Round(o.At.Y+o.Side.Y*v);
                if(pass==0){frame.SetPixel(x,y,night);continue;}
                float q=v/o.R,l=(o.Side.X*boneLight.X+o.Side.Y*boneLight.Y)*q+MathF.Sqrt(Math.Max(0,1-q*q))*.54f,up=o.Side.Y*q;
                int tone=l>.80f?4:l>.52f?3:l>.16f?2:l>-.2f?1:0;
                if(o.R>1.5f){
                    // Each ridge wavers, splits around the knots and closes again.
                    float cell=o.Run/34+seed*.37f,knot=(cell-MathF.Floor(cell)-.5f)*34,kq=.35f*MathF.Sin(MathF.Floor(cell)*2.3f+seed),far=MathF.Sqrt(knot*knot*.35f+(q-kq)*(q-kq)*o.R*o.R);
                    bool knotted=BarkSpot((int)MathF.Floor(cell),seed)<.7f&&o.R>3.4f;
                    if(knotted&&far<1.3f){frame.SetPixel(x,y,ink[0]);continue;}
                    if(knotted&&far<2.3f)tone++;
                    else if(knotted&&far<3.1f)tone--;
                    else{
                        float k=(q*(1.3f+o.R*.28f)+MathF.Sin(o.Run*.12f+seed)*.5f+MathF.Sin(o.Run*.31f+q)*.22f+30)%1;
                        tone+=k<.2f?-2:k<.4f?-1:k>.88f?1:0;
                        if(BarkSpot((int)(o.Run/3),seed+(int)(q*3+5))<.06f)tone--;
                    }
                    float wet=MathF.Sin(o.Run*.17f+seed*2)+.6f*MathF.Sin(o.Run*.43f);
                    if(kind!=2&&up<-.52f&&wet>.15f-(up+.52f)){frame.SetPixel(x,y,moss[Math.Clamp(tone,0,3)]);continue;}
                }
                frame.SetPixel(x,y,ink[Math.Clamp(tone,0,4)]);
            }
        }
        if(kind==2||run<80)return;
        // A few thin twigs. Some still hold a leaf.
        for(int i=0;i<spots.Count;i++){
            var o=spots[i];
            int n=(int)(o.Run/27);
            if(o.R<2.6f||i==0||(int)(spots[i-1].Run/27)==n||BarkSpot(n,seed+40)<.35f)continue;
            float d=o.Side.Y<0?1:-1,lean=(BarkSpot(n,seed+50)-.5f)*8,size=6+8*BarkSpot(n,seed+60);
            V a=o.At+o.Side*d*o.R*.8f,b=a+new V(lean*.5f,-size*.5f),e=b+new V(lean,-size*.6f);
            Bone(kind,false,new(a.X,a.Y,1.2f),new(b.X,b.Y,.9f),new(e.X,e.Y,.4f));
            if(BarkSpot(n,seed+70)<.6f){int f=(int)MathF.Round(MathF.Sin(clock*2+n));Box((int)e.X+f-1,(int)e.Y-1,4,3,"1a140c");Box((int)e.X+f,(int)e.Y-1,2,2,"a8743c");Box((int)e.X+f,(int)e.Y-1,1,1,"d8a458");}
        }
    }
}
