using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// The sea after the last breath: flat like a plate. It does not move, but it shows what stands in it.
internal sealed partial class ThirdLandscape
{
    readonly List<(int X,int Y,int Foot)> rings=new();
    readonly bool[] afoot=new bool[W*H];
    // A thing meets the water here. A dry shore keeps a broken line of silt.
    void Lap(int x,int y,int u,int v,float least=0)
    {
        if(!dry){if((uint)x<W && (uint)y<H)afoot[y*W+x]=true;return;}
        float n=Math.Max(least,.62f*Drift(x,y,17,31)+.38f*Drift(x,y,6,57));
        if(n>.56f)B(x+u,y+v,1,1,n>.66f?"8d8674":"66625c");
    }
    // The room between posts. The sea is dark in there, and its edge runs along the front.
    void Stands(int x,int y,int w,int h)
    {
        for(int b=Math.Max(0,y);b<Math.Min(H,y+h);b++)for(int a=Math.Max(0,x);a<Math.Min(W,x+w);a++)solid[b*W+a]=true;
    }
    // Where nothing solid was painted over the water. A shadow may lie on it.
    bool[] Wet(Canvas before)
    {
        var wet=new bool[W*H];
        byte[] old=before.Image.GetData(),now=canvas.Image.GetData();
        var night=Canvas.Ink(Night);
        Parallel.For(0,H,y=>{for(int i=y*W,p=i*4;i<(y+1)*W;i++,p+=4){
            if(worldPath[i] || level[i]>0 || solid[i])continue;
            if(old[p]==now[p] && old[p+1]==now[p+1] && old[p+2]==now[p+2]){wet[i]=true;continue;}
            float r=old[p]/255f,g=old[p+1]/255f,b=old[p+2]/255f,t=(g-now[p+1]/255f)/Math.Max(.02f,g-night.G);
            wet[i]=t is >0 and <1.35f && Math.Abs(now[p]/255f-r-(night.R-r)*t)<.05f && Math.Abs(now[p+2]/255f-b-(night.B-b)*t)<.07f;
        }});
        return wet;
    }
    void Mirror(Canvas before)
    {
        var wet=Wet(before);
        Glints.RemoveAll(p=>!wet[p.Y*W+p.X] || p.X+7>=W || !wet[p.Y*W+p.X+7]);
        // A roof edge or a yard hangs in the air. Only a foot in the water has a picture right below it.
        bool Meets(int x,int y)
        {
            for(int b=Math.Max(0,y-5);b<Math.Min(H,y+4);b++)if(afoot[b*W+x])return true;
            foreach(var (a,b,foot) in rings)if(Math.Abs(a-x)<=foot+5 && Math.Abs(b-y)<=foot/3+5)return true;
            return false;
        }
        const int deepest=12;
        var deep=Canvas.Ink("0d2a40");
        var line=new byte[W*H];
        for(int x=0;x<W;x++)for(int y=4;y<H;y++){
            int i=y*W+x;
            if(!wet[i] || wet[i-W])continue;
            if(!solid[i-W] && !worldPath[i-W] && !Meets(x,y))continue;
            // Count what stands above the water here. A splinter gives no picture.
            int tall=0;
            while(tall<deepest && y-1-tall>=0 && !wet[i-(tall+1)*W])tall++;
            if(tall<2)continue;
            for(int j=0;j<tall && y+j<H && wet[i+j*W];j++){
                // The picture breaks into strips toward its end.
                if(j>3 && Drift(x+j*3,(y+j)*5,7,37)<(j<8?.38f:.56f))continue;
                var c=canvas.GetPixel(x,y-1-j);
                float keep=j<4?.46f:j<8?.34f:.24f;
                canvas.SetPixel(x,y+j,new(deep.R+(c.R-deep.R)*keep,deep.G+(c.G-deep.G)*keep,deep.B+(c.B-deep.B)*keep));
            }
            B(x,y,1,1,"0b2032");
            line[i]=1;
        }
        // The side of a road or an island gets the same thin line. Posts and wreckage stand over the water there.
        bool Bank(int i)=>worldPath[i] || cliff[i] || level[i]>0;
        for(int y=1,i=W;y<H-1;y++)for(int x=0;x<W;x++,i++)
            if(wet[i] && line[i]==0 && (x>1 && Bank(i-1) && Bank(i-2) || x<W-2 && Bank(i+1) && Bank(i+2)))line[i]=2;
        // Pale runs of light lie along the edge. Corners and short pieces stay dark.
        var light=new bool[W*H];
        for(int y=4,i=4*W;y<H-4;y++)for(int x=0;x<W;x++,i++){
            if(line[i]==0 || x<4 || x>W-5 || !wet[i+W])continue;
            bool corner=false;
            for(int b=-3;b<=3 && !corner;b++)for(int a=-3;a<=3 && !corner;a++)corner=line[i+b*W+a]==3-line[i] && (worldPath[i-W] || solid[i-W] || worldPath[i-1] || worldPath[i+1]);
            if(corner || .62f*Drift(x,y,19,31)+.38f*Drift(x,y,6,57)<.47f)continue;
            light[line[i]==1?i+W:i]=true;
        }
        var seen=new bool[W*H];
        var run=new List<int>();
        for(int n=W;n<light.Length-W-1;n++){
            if(!light[n] || seen[n])continue;
            run.Clear();run.Add(n);seen[n]=true;
            for(int k=0;k<run.Count;k++)for(int b=-1;b<=1;b++)for(int a=-1;a<=1;a++){
                int m=run[k]+b*W+a;
                if((uint)m<light.Length && light[m] && !seen[m]){seen[m]=true;run.Add(m);}
            }
            if(run.Count>=6)foreach(int m in run)B(m%W,m/W,1,1,Drift(m%W,m/W,9,59)>.58f?"5fa9a4":"3b8389");
        }
        // One thin ring stands round each rock and each boat.
        foreach(var (x,y,foot) in rings){
            int rx=foot+5,ry=Math.Clamp(foot/4+2,4,8);
            for(int i=-rx;i<=rx;i++){
                int a=x+i,b=y+2+(int)MathF.Round(ry*MathF.Sqrt(1-i*i/(float)(rx*rx)));
                if((uint)a<W && (uint)b<H && wet[b*W+a] && Drift(a,b,7,19+x)>.42f)B(a,b,1,1,Drift(a,b,9,59)>.66f?"4d9699":"2f7079");
            }
        }
    }
}
