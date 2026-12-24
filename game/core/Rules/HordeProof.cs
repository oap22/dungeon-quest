using System;
using System.Linq;
using System.Numerics;

/// <summary>A careful traveller for the story proofs. It leaves marked ground, waits for what hides, and hits what is open.</summary>
internal static class HordeProof
{
    /// <summary>The next step, and whether to swing.</summary>
    internal static (Vector2 Way,bool Swing) Next(Visit v,Horde horde)
    {
        var feet=v.Feet;
        bool hall=v.Chamber!=null;
        bool Free(Vector2 p)=>hall?v.Ground(p)==p:v.Current.Open(p);
        var one=horde.Pack.Where(f=>f.Body.Life>0).OrderBy(f=>f.Bare?0:1).ThenBy(f=>Vector2.DistanceSquared(f.Body.Enemy,feet)).FirstOrDefault();
        if(one==null)return default;
        var gap=one.Body.Enemy-feet;
        if(horde.Threatens(feet)){
            for(int far=10;far<=80;far+=10)for(int i=0;i<16;i++){
                float a=MathF.Atan2(-gap.Y,-gap.X)+(i%2==0?1:-1)*((i+1)/2)*MathF.PI/8;
                var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
                if(!horde.Threatens(feet+way*far) && Free(feet+way*far) && Free(feet+way*8) && v.Hero.Fight.Clear(feet+way*4,feet))return (way,false);
            }
        }
        var step=gap.Length()>.01f?Vector2.Normalize(gap):Vector2.Zero;
        // Standing still draws out what hides.
        if(!one.Bare)return (gap.Length()>120?step:default,false);
        bool ready=v.Hero.SwingTime==0;
        if(gap.Length()>22)return (hall?v.Steer(feet,one.Body.Enemy):step,gap.Length()<34 && ready);
        return ready?(step,true):default;
    }
}
