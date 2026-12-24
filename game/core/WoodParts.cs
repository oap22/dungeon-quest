using System;

// Carved limbs, pegs and splinters. The Weald copies living things with them.
static partial class Bestiary
{
    const string Carved="4a2a26 7d4b34 b0764a d29f63 f0c98f",Limb="33201f 583626 85543a a97249 cf9a66",Hollow="0f0a14 1a0f1a 281622 39202a 4a2c30";
    // The grain runs along a limb and wavers a little.
    static int Rings(float u,float v)=>(int)MathF.Floor(v*2.6f+MathF.Sin(u*6)*.5f+20)%2==0?-1:0;
    // Thin year lines on a smooth, turned piece.
    static int Turned(float u,float v)=>(v*2.2f+u*u*.7f+20)%1<.24f?-1:0;
    static int DarkRings(float u,float v)=>Rings(u,v)-1;
    static void Peg(Clay c,float x,float y,float r=2.4f,bool far=false)
    {
        c.Ball(x,y,r,r,far?Limb:Carved);
        c.Dot(x,y,1,1,"241419");
    }
    static void Splinter(Clay c,float x,float y,float angle,float length=6)=>c.Spike(Carved,x,y,angle,length,2.6f);
    /// <summary>A limb of separate wooden pieces, pegged where they meet. Points are x, y pairs.</summary>
    static void Pegged(Clay c,float thick,bool far,params float[] p)
    {
        for(int i=0;i+3<p.Length;i+=2)c.Tube(Limb,far?DarkRings:Rings,p[i],p[i+1],thick,p[i+2],p[i+3],thick*.86f);
        for(int i=2;i+3<p.Length;i+=2)Peg(c,p[i],p[i+1],thick*.92f,far);
    }
}
