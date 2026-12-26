using Godot;
using System;
using System.Collections.Generic;

// One instance per traveller. All contact points stay in world pixels.
sealed class WetBoots
{
    readonly record struct Mark(Vector2I Point, Vector2 Direction, int Tick, float Strength, bool Splash, bool White=false, bool Damp=false)
    {
        public int Life => Splash ? 22 : White ? (Damp ? 48 : 36) : 84;
    }
    readonly List<Mark> marks=new();
    internal int Splashes => marks.FindAll(m=>m.Splash).Count;
    internal int Prints => marks.Count-Splashes;
    internal int WhitePrints => marks.FindAll(m=>m.White).Count;
    internal bool Sticky => marks.Exists(m=>m.Damp);
    readonly int[] coated={-1000,-1000};
    readonly int[] flourSteps=new int[2];
    readonly bool[] sticky=new bool[2];
    readonly int[] lastWet={-1000,-1000};
    readonly int[] prints=new int[2];
    readonly Func<int,int,bool> wet;
    readonly Func<int,int,bool> flour;
    public WetBoots(Func<int,int,bool> contains,Func<int,int,bool> powder=null)
    {
        wet=contains;
        flour=powder;
    }

    // Projected contacts for poses 0 and 12 in traveller/jog/contacts.json.
    static Vector2I Heel(string direction,int foot) => direction switch
    {
        "n"=>new(foot==0?-2:2,-2), "s"=>new(foot==0?2:-2,2),
        "e"=>new(6,foot==0?-2:0), "w"=>new(-6,foot==0?0:-2),
        "ne"=>foot==0?new(3,-3):new(6,-2), "nw"=>foot==0?new(-6,-2):new(-3,-3),
        "se"=>foot==0?new(6,0):new(3,2), "sw"=>foot==0?new(-3,2):new(-6,0),
        _=>throw new ArgumentException(direction)
    };

    public void Reset()
    {
        marks.Clear();
        Array.Fill(lastWet,-1000);
        Array.Clear(prints);
        Array.Fill(coated,-1000);
    }

    public void Step(Vector2I feet,string facing,double previous,double travel,int tick)
    {
        int strike=(int)Math.Floor((travel+.75)/18);
        if(previous>0 && strike==(int)Math.Floor((previous+.75)/18)) return;
        int foot=strike%2;
        var point=feet+Heel(facing,foot);
        var forward=new Vector2(facing.Contains('e')?1:facing.Contains('w')?-1:0,
            facing.Contains('s')?1:facing.Contains('n')?-1:0).Normalized();
        if (wet(point.X,point.Y))
        {
            marks.Add(new(point,forward,tick,1,true));
            coated[foot]=-1000;
            lastWet[foot]=tick;
            prints[foot]=0;
        }
        else if (flour?.Invoke(point.X,point.Y)==true)
        {
            sticky[foot]=tick-lastWet[foot]<96 && prints[foot]<4;
            coated[foot]=tick;
            flourSteps[foot]=0;
        }
        else if (tick-coated[foot]<(sticky[foot]?120:72))
        {
            bool damp=sticky[foot];
            float strength=(damp?1f:.68f)-flourSteps[foot]*(damp?.19f:.34f)
                -(tick-coated[foot])*.002f;
            if (strength<=0) return;
            marks.Add(new(point,forward,tick,strength,false,true,damp));
            flourSteps[foot]++;
            prints[foot]++;
        }
        else
        {
            float strength=1-(tick-lastWet[foot])/96f-prints[foot]*.22f;
            if (strength<=0) return;
            marks.Add(new(point,forward,tick,strength,false));
            prints[foot]++;
        }
    }

    static readonly uint cyan=Canvas.Bits(Colors.LightCyan);
    static readonly Vector2[] ring=Ring();
    static Vector2[] Ring()
    {
        var all=new Vector2[128];
        for(int k=0;k<128;k++){float a=MathF.Tau*k/128;all[k]=new(MathF.Cos(a),MathF.Sin(a));}
        return all;
    }
    public void Draw(Canvas img, int tick, Vector2I camera,bool foreground)
    {
        if(marks.Count==0)return;
        marks.RemoveAll(m=>tick-m.Tick>=m.Life);
        void Tint(Vector2I p,uint color,float alpha)=>img.Tint(p.X-camera.X,p.Y-camera.Y,color,Canvas.Weight(alpha));
        foreach (var m in marks)
        {
            int age=tick-m.Tick;
            if (age<0) continue;
            if (!m.Splash)
            {
                if (foreground) continue;
                float fade=m.Strength*(1-Mathf.SmoothStep(m.White?6:12,m.Life,age));
                // Segmented sole, narrow heel and a reflected edge.
                for(int x=-5;x<=5;x++)
                for(int y=-4;y<=4;y++)
                {
                    float along=x*m.Direction.X+y*1.4f*m.Direction.Y;
                    float across=Math.Abs(y*1.4f*m.Direction.X-x*m.Direction.Y);
                    if (along < -4 || along>4 || (along<0 && along>=-1.5f) ||
                        across>(along>3 || along<-1?1.45f:2.15f)) continue;
                    var p=m.Point+new Vector2I(x,y);
                    if (wet(p.X,p.Y)) continue;
                    if (m.White)
                    {
                        int grain=Math.Abs(x*17+y*11+m.Point.X)%7;
                        if (grain==0 || (!m.Damp && grain==3)) continue;
                        float dust=fade*(grain==1?.14f:.27f);
                        Tint(p,Canvas.Bits("e4d9c5"),dust);
                        if (grain==2 && across>1)
                            Tint(p+Vector2I.Down,Canvas.Bits("ede0ce"),dust*.32f);
                        continue;
                    }
                    bool shine=along>=1 && along<=3 && across>=1.3f && (y<0 || (y==0 && x<0));
                    Tint(p,shine?Canvas.Bits("99c4cd"):Canvas.Bits("101626"),fade*(shine?.64f:.94f));
                }
                continue;
            }
            if (foreground)
            {
                if (age>=10) continue;
                for(int i=0;i<9;i++)
                {
                    int life=6+i%5;
                    if(age>=life) continue;
                    float t=age/(float)life;
                    float side=i%2==0?1:-1;
                    int x=(int)Math.Round(side*(2+t*(7+i%4*3))+m.Direction.X*t*5);
                    int y=(int)Math.Round(t*(i%3-1)*6-4*t*(1-t)*(5+i%4*2));
                    var p=m.Point+new Vector2I(x,y);
                    Tint(p,cyan,1-t*.7f);
                    if (i%3!=0) Tint(p+Vector2I.Down,Canvas.Bits("83c0db"),.8f*(1-t));
                }
                continue;
            }
            for(int delay=0;delay<=4;delay+=4)
            {
                int wave=age-delay;
                if (wave<0) continue;
                float radius=3+wave*(1.63f-.027f*wave);
                float opacity=(1-wave/22f)*(delay==0?.94f:.54f);
                Vector2I last=new(-999,-999);
                for(int k=0;k<128;k++)
                {
                    var p=m.Point+new Vector2I(Mathf.RoundToInt(radius*ring[k].X),
                        Mathf.RoundToInt(radius*.45f*ring[k].Y));
                    if (last!=p && wet(p.X,p.Y)) Tint(p,cyan,opacity);
                    last=p;
                }
            }
        }
    }
}
