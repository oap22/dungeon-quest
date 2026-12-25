using Godot;
using System;

partial class Mill
{
    // Positions are in the fixed room camera. Times mark contact with the floor.
    sealed record Leak(int X, int Y, int Width, int Depth, int[] Impacts);
    static readonly Leak[] leaks =
    {
        new(181, 147, 26, 12, new[] { 14, 49, 66, 119, 161 }),
        new(302, 119, 17, 8, new[] { 32, 102, 173 }),
        new(369, 213, 21, 10, new[] { 4, 56, 90, 139, 158 })
    };

    static float PoolEdge(Leak p, int x, int y)
    {
        float u=(float)x/p.Width, v=(float)y/p.Depth;
        float radius=u*u+v*v;
        return 1-radius+.13f*MathF.Sin(x*.42f+y*.33f)+.12f*MathF.Cos(y*1.3f-x*.22f)
            +.07f*MathF.Sin(x*1.19f)+.19f*MathF.Sin(x*.27f);
    }

    // The edge of a pool never moves, so ask the sines once for each place near it.
    sealed class Pool
    {
        readonly Leak p;
        readonly int across,down;
        readonly bool[] wet;
        public Pool(Leak p)
        {
            this.p=p;across=p.Width+6;down=p.Depth+3;
            wet=new bool[(2*across+1)*(2*down+1)];
            for(int y=-down;y<=down;y++)for(int x=-across;x<=across;x++)
                wet[(y+down)*(2*across+1)+x+across]=PoolEdge(p,x,y)>=0;
        }
        public bool Has(int x,int y)=>Math.Abs(x)<=across && Math.Abs(y)<=down?wet[(y+down)*(2*across+1)+x+across]:PoolEdge(p,x,y)>=0;
    }
    static readonly Pool[] pools=Array.ConvertAll(leaks,p=>new Pool(p));
    static readonly (float Cos,float Sin)[] ring=Ring();
    static (float,float)[] Ring()
    {
        var all=new (float,float)[112];
        for(int k=0;k<112;k++){float angle=MathF.Tau*k/112;all[k]=(MathF.Cos(angle),MathF.Sin(angle));}
        return all;
    }
    static readonly System.Runtime.Intrinsics.Vector128<float> deepInk=Canvas.Quad(new Color("23435b")),skyInk=Canvas.Quad(new Color("9ccfe0")),
        rimInk=Canvas.Quad(new Color("b3dceb")),trailInk=Canvas.Quad(new Color("92c7dc")),paleInk=Canvas.Quad(Colors.LightCyan);

    // The entry with its three pools of water. The pools lie still, so one picture holds them.
    Canvas wetEntry;
    Canvas WetEntry(Image room)
    {
        if(wetEntry!=null)return wetEntry;
        var img=new Canvas();
        img.BlitRect(room,new(Vector2I.Zero,room.GetSize()),Canvas.Window.Position);
        foreach (var p in leaks)
            // A wet margin follows the grain. Leave the boards visible below the film.
            for (int y=-p.Depth-3;y<=p.Depth+3;y++)
            for (int x=-p.Width-6;x<=p.Width+6;x++)
            {
                float edge=PoolEdge(p,x,y);
                if (edge<-.23f) continue;
                int a=p.X+x, b=p.Y+y;
                if (edge<0) { img.Darken(a,b,.27f); continue; }
                float glint=MathF.Sin(y*3.1f+x*.17f)+MathF.Sin(y*1.6f-x*.09f);
                bool reflection=Math.Abs(x+y*.4f+glint*3)<p.Width*.3f;
                img.Fade(a,b,deepInk,.51f);
                img.Fade(a,b,skyInk,(reflection?.29f:.10f)+glint*.044f);
                if (edge<.16f && y>0 && glint>-.45f) img.Fade(a,b,rimInk,.53f);
            }
        return wetEntry=img;
    }

    static void Leaks(Canvas img, int frame)
    {
        for (int l=0;l<leaks.Length;l++)
        {
            var p=leaks[l];var pool=pools[l];
            int fall=(int)Math.Round(Math.Sqrt((p.Y-18)*1.45));
            foreach (int impact in p.Impacts)
            {
                int age=(frame-impact+192)%192;
                int until=192-age;
                if (until<=fall+6)
                {
                    float t=Math.Max(0,fall-until)/(float)fall;
                    int y=18+(int)Math.Round((p.Y-18)*t*t);
                    int length=until>fall ? 1+(fall+6-until)/3 : 2+(int)(t*5);
                    for (int j=0;j<length;j++)
                        img.Fade(p.X,y-j,paleInk,.93f-.72f*j/length);
                    if (t<.3f) img.Fade(p.X+1,y,trailInk,.67f);
                }
                if (age>=26) continue;
                // Two wave fronts share the exact drop origin. Clip to the pool.
                for (int delay=0;delay<=5;delay+=5)
                {
                    int wave=age-delay;
                    if (wave<0) continue;
                    float radius=1+wave*(1.12f-.014f*wave);
                    float opacity=(1-wave/26f)*(delay==0?.95f:.47f);
                    int lastX=int.MinValue,lastY=int.MinValue;
                    for(int k=0;k<112;k++)
                    {
                        var (cos,sin)=ring[k];
                        int x=(int)Math.Round(radius*cos);
                        int y=(int)Math.Round(radius*.42f*sin);
                        if (x==lastX && y==lastY) continue;
                        lastX=x;
                        lastY=y;
                        if (!pool.Has(x,y)) continue;
                        img.Fade(p.X+x,p.Y+y,paleInk,opacity*(y>=0?1:.62f));
                    }
                }
                if (age==0) img.FillRect(p.X,p.Y,1,1,0xffffffff);
                if (age<7)
                {
                    for (int side=-1;side<=1;side+=2)
                    {
                        int y=p.Y-(int)Math.Round(age*(7-age)*(side<0?.42:.63));
                        img.Fade(p.X+side*(1+age),y,paleInk,1-age*.115f);
                    }
                }
            }
        }
    }
}
