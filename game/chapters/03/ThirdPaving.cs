using Godot;
using System;
using System.Collections.Generic;

// The paved roads. Slabs lie in patches that settled together, and feet have worn a lane along the middle.
internal sealed partial class ThirdLandscape
{
    internal static uint Mixed(int a,int b,int seed)
    {
        uint h=unchecked((uint)(a*374761393+b*668265263+seed*1442695041));
        h=unchecked((h^h>>13)*1274126177);
        return h^h>>16;
    }
    /// <summary>Smooth noise from 0 to 1 that does not touch the shared random row.</summary>
    internal static float Drift(int x,int y,int cell,int seed)
    {
        static int Floor(int v,int n)=>v>=0?v/n:(v-n+1)/n;
        int a=Floor(x,cell),b=Floor(y,cell);
        float u=(x-a*cell)/(float)cell,v=(y-b*cell)/(float)cell;
        u=u*u*(3-2*u);v=v*v*(3-2*v);
        float At(int i,int j)=>(Mixed(a+i,b+j,seed)&1023)/1023f;
        float top=At(0,0)+(At(1,0)-At(0,0))*u,low=At(0,1)+(At(1,1)-At(0,1))*u;
        return top+(low-top)*v;
    }
    // Neighbours that belong to one patch have the same number.
    internal static uint Patch(int x,int y)
    {
        const int wide=74,high=44;
        int a=(x+wide*4)/wide,b=(y+high*4)/high,far=int.MaxValue;
        uint best=0;
        for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
            uint h=Mixed(a+i,b+j,91);
            int u=(a+i-4)*wide+(int)(h%wide)-x,v=(b+j-4)*high+(int)(h/97%high)-y,d=u*u+v*v*3;
            if(d<far){far=d;best=h;}
        }
        return best;
    }
    float Lane(int x,int y)
    {
        float across=(x<410?land.West:land.East)!=""?Math.Abs(y-261):99;
        float along=(y<260?land.North:land.South)!=""?Math.Abs(x-410):99;
        return Math.Min(across,along)+(Drift(x,y,46,7)-.5f)*16;
    }
    void Lay(List<Rect2I> stones,int row,string[] hues)
    {
        var worn=new Random(area.Length*131+area[0]);
        var solid=new HashSet<(int,int)>();
        foreach(var s in stones)for(int k=2;k<s.Size.X;k+=4)solid.Add(((s.Position.X+k)>>2,s.Position.Y));
        int covered=-1,below=-99;
        // A stone whose lower or right side meets open ground turns away from the light as a whole.
        bool Bare(int x,int y)=>x<W && y<H && (!solid.Contains((x>>2,(int)Math.Floor((y+4)/(double)row)*row-4)) || !sea && Crept(x,y));
        // 0 is an inner stone, 1 an outer one, 2 a crumb that the ground has nearly taken.
        int Outer(int x,int y,int w,int h)
        {
            int open=0,all=0;
            if(!sea)for(int b=1;b<h;b+=4)for(int a=1;a<w;a+=4){all++;if(Crept(x+a,y+b))open++;}
            if(open*5>all*2)return 2;
            int lower=0,right=0,n=0;
            for(int a=2;a<w-1;a+=4,n++)if(Bare(x+a,y+h+3))lower++;
            for(int b=3;b<h;b+=5)if(Bare(x+w+5,y+b))right++;
            return open*8>all || lower*3>n || right>1?1:0;
        }
        foreach(var s in stones){
            int x=s.Position.X,y=s.Position.Y,w=s.Size.X,mx=x+w/2,my=y+row/2;
            float shift=rng.NextSingle();
            int glint=rng.Next(3)==0?rng.Next(3,w-2):0;
            uint patch=Patch(mx,my);
            float lane=Lane(mx,my);
            bool walked=Edge(mx,my)<-20,trodden=lane<27;
            int tone=2+(int)(patch%5%3)-(patch%5==4?1:0)+(shift>.86f?-1:0)+(trodden?1:0)-(walked?0:1);
            tone=Math.Clamp(tone,1,4);
            Slab(x,y,w,row,tone,walked,trodden,glint);
            for(int n=rng.Next(3);n>0;n--){
                int u=x+rng.Next(3,w-5),v=y+rng.Next(4,row-3),length=rng.Next(2,6);
                B(u,v,length,1,hues[n==1?Math.Max(0,tone-1):Math.Min(5,tone+1)]);
            }
            if(rng.Next(37)==0)rng.Next(6,w-6);
        }
        // A few large stones reach over two rows, and a few small ones fill a gap.
        foreach(var s in stones){
            int x=s.Position.X,y=s.Position.Y,w=s.Size.X;
            int roll=worn.Next(100);
            if(y==below && x<covered)continue;
            bool whole=true;
            for(int k=2;k<w && whole;k+=4)whole=solid.Contains(((x+k)>>2,y+row));
            int mx=x+w/2,my=y+row;
            bool walked=Edge(mx,my)<-20,trodden=Lane(mx,my)<27;
            int tone=Math.Clamp(2+(int)(Patch(mx,my)%3)+(trodden?1:0)-(walked?0:1),1,4);
            if(roll<7 && whole && w<row*2){
                Slab(x,y,w,row*2,tone,walked,trodden,w/3);
                B(x+w/3,y+row+2,w/4,1,hues[tone-1]);
                below=y+row;covered=x+w;
            }else if(roll<15 && w>row*3/2){
                // Two thin stones, or three small ones, where the big one broke.
                int cut=x+w*worn.Next(35,66)/100,half=row/2;
                Slab(x,y,cut-x,row,tone,walked,trodden,0);
                Slab(cut,y,x+w-cut,half,Math.Min(4,tone+1),walked,trodden,0);
                Slab(cut,y+half,x+w-cut,row-half,Math.Max(1,tone-1),walked,trodden,0);
            }else if(roll<20 && Edge(mx,y+row/2)<-8){
                // One slab has sunk. Its upper and left neighbours shade it.
                int t=Math.Max(1,tone-1);
                B(x,y,w,row,hues[0]);B(x+1,y+1,w-1,row-1,hues[t]);
                Dim(x+1,y+1,w-1,2,.42f);Dim(x+1,y+3,2,row-3,.42f);
                B(x+4,y+row-1,w-4,1,hues[Math.Min(5,t+2)]);B(x+w-1,y+4,1,row-4,hues[Math.Min(5,t+1)]);
            }
        }
        Cracks(hues,worn);

        void Slab(int x,int y,int w,int h,int tone,bool walked,bool trodden,int glint)
        {
            int turned=walked?0:Outer(x,y,w,h);
            if(turned==2){B(x,y,w,h,hues[0]);B(x+1,y+1,w-1,h-1,hues[1]);return;}
            if(turned==1){tone=Math.Max(1,tone-1);trodden=false;glint=0;}
            string body=hues[tone],under=hues[tone-1],lit=hues[Math.Min(5,tone+1)];
            bool side=Patch(x-5,y+h/2)!=Patch(x+w/2,y+h/2),top=Patch(x+w/2,y-h/2)!=Patch(x+w/2,y+h/2);
            B(x,y,w,h,body);
            // Joints are dark where two patches meet and along the edge, and nearly closed where people walk.
            string left=!walked || side?hues[0]:under,above=!walked || top?hues[0]:under;
            if(trodden){left=side?hues[Math.Max(0,tone-2)]:under;above=top?hues[Math.Max(0,tone-2)]:under;}
            B(x,y,1,h,left);B(x,y,w,1,above);
            if(trodden){
                // Feet have rounded this one off.
                int gap=(int)(Mixed(x,y,5)%Math.Max(1,(uint)w-6));
                B(x+gap,y,5,1,body);B(x+2,y+1,w/3,1,lit);
            }else{
                B(x+1,y+1,w-2,1,lit);B(x+1,y+2,1,h-4,lit);
                B(x+2,y+h-1,w-2,1,under);B(x+w-1,y+2,1,h-2,under);
                B(x+1,y+1,1,1,body);B(x+w-1,y+1,1,1,under);
            }
            if(turned==1){B(x+1,y+h-3,w-1,2,under);B(x+1,y+h-1,w-1,1,hues[0]);}
            if(glint>0)B(x+2,y+1,Math.Min(glint,w-3),1,hues[5]);
        }
    }
    // Six different breaks, each used one time.
    void Cracks(string[] hues,Random worn)
    {
        (int,int)[][] shapes={
            new[]{(0,0),(5,4),(4,9),(11,14),(13,20)},
            new[]{(0,3),(8,0),(15,4),(22,2),(27,7)},
            new[]{(0,0),(-4,6),(1,11),(-5,18)},
            new[]{(0,0),(7,6),(7,11),(16,13),(20,19),(29,20)},
            new[]{(0,8),(6,5),(9,9),(17,3),(25,0)},
            new[]{(0,0),(3,8),(-3,13),(2,22),(-1,28)}};
        // A short side branch keeps each one from looking like a drawn line.
        (int At,int U,int V)[] twigs={(2,-6,3),(1,3,-6),(1,6,3),(2,-3,7),(3,5,6),(1,8,2)};
        for(int n=0;n<shapes.Length;n++)for(int tries=0;tries<60;tries++){
            int x=110+n%3*220+worn.Next(-40,190),y=90+n/3*170+worn.Next(-50,150);
            if(Edge(x,y)>-7 || Edge(x+26,y+20)>-7 || Plot(x,y))continue;
            var shape=shapes[n];
            for(int k=0;k+1<shape.Length;k++){
                var (a,b)=shape[k];var (u,v)=shape[k+1];
                L(x+a+1,y+b+1,x+u+1,y+v+1,hues[5]);
                L(x+a,y+b,x+u,y+v,hues[0]);
            }
            var (at,du,dv)=twigs[n];
            L(x+shape[at].Item1,y+shape[at].Item2,x+shape[at].Item1+du,y+shape[at].Item2+dv,hues[0]);
            B(x+shape[at].Item1,y+shape[at].Item2,2,2,hues[0]);
            break;
        }
    }
    // Sand, snow and grass creep over the paving here.
    bool Crept(int x,int y)
    {
        if((uint)x>=W || (uint)y>=H || Apron(x,y))return false;
        int i=y*W+x;
        return edge[i]*.052f+mid[i]*.72f+broad[i]*.35f+fine[i]*.16f>=1;
    }
}
