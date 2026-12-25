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

    static void Leaks(Canvas img, int frame)
    {
        foreach (var p in leaks)
        {
            int fall=(int)Math.Round(Math.Sqrt((p.Y-18)*1.45));
            void Tint(int x,int y,Color c,float amount)
            {
                img.SetPixel(x,y,img.GetPixel(x,y).Lerp(c,amount));
            }
            // A wet margin follows the grain. Leave the boards visible below the film.
            for (int y=-p.Depth-3;y<=p.Depth+3;y++)
            for (int x=-p.Width-6;x<=p.Width+6;x++)
            {
                float edge=PoolEdge(p,x,y);
                if (edge<-.23f) continue;
                int a=p.X+x, b=p.Y+y;
                var wood=img.GetPixel(a,b);
                if (edge<0) { img.SetPixel(a,b,wood.Darkened(.27f)); continue; }
                float glint=MathF.Sin(y*3.1f+x*.17f)+MathF.Sin(y*1.6f-x*.09f);
                bool reflection=Math.Abs(x+y*.4f+glint*3)<p.Width*.3f;
                Tint(a,b,new Color("23435b"),.51f);
                Tint(a,b,new Color("9ccfe0"),(reflection?.29f:.10f)+glint*.044f);
                if (edge<.16f && y>0 && glint>-.45f) Tint(a,b,new Color("b3dceb"),.53f);
            }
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
                        Tint(p.X,y-j,Colors.LightCyan,.93f-.72f*j/length);
                    if (t<.3f) Tint(p.X+1,y,new Color("92c7dc"),.67f);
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
                        float angle=MathF.Tau*k/112;
                        int x=(int)Math.Round(radius*MathF.Cos(angle));
                        int y=(int)Math.Round(radius*.42f*MathF.Sin(angle));
                        if (x==lastX && y==lastY) continue;
                        lastX=x;
                        lastY=y;
                        if (PoolEdge(p,x,y)<0) continue;
                        Tint(p.X+x,p.Y+y,Colors.LightCyan,opacity*(y>=0?1:.62f));
                    }
                }
                if (age==0) img.FillRect(p.X,p.Y,1,1,0xffffffff);
                if (age<7)
                {
                    for (int side=-1;side<=1;side+=2)
                    {
                        int y=p.Y-(int)Math.Round(age*(7-age)*(side<0?.42:.63));
                        Tint(p.X+side*(1+age),y,Colors.LightCyan,1-age*.115f);
                    }
                }
            }
        }
    }
}
