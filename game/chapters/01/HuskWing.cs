using System;

static partial class Bestiary
{
    // A moth of empty wheat husks. It carries one lit window of a house. Rank 1 means that the light has just flown away.
    static void HuskWing(Clay c,Pose p)
    {
        const string husk="4f351f 86612f bd9145 e2c070 fae8b0",late="432c1c 6d4c27 97702f c0983f e6c873";
        float flap=p.Wind>0?.35f+.5f*p.Wind:p.Lift,y=-34-p.Step*1.4f;
        int Vein(float u,float v)=>(int)MathF.Floor(MathF.Atan2(v-y,Math.Abs(u)+3)*6+90)%2==0?-1:0;
        void Side(int d)
        {
            float up=16+13*flap,wide=36-4*flap;
            c.Plate(late,d>0?1:2,Vein,d*3,y+3,d*13,y+4-2*flap,d*(wide*.72f),y+12-7*flap,d*(wide*.8f),y+16-8*flap,d*(wide*.55f),y+18-6*flap,d*12,y+14-3*flap,d*3,y+7);
            c.Plate(husk,d>0?2:3,Vein,d*2,y-3,d*(wide*.4f),y-up*.72f,d*(wide*.82f),y-up,d*wide,y-up*.94f,d*(wide*.97f),y-up*.55f,d*(wide*.7f),y+1-up*.12f,d*(wide*.4f),y+4,d*3,y+3);
            // A tear, and a few split ends.
            c.Plate(Hollow,1,d*wide*.62f,y-up*.7f,d*wide*.7f,y-up*.45f,d*wide*.58f,y-up*.4f);
            c.Spike(Straw,d*wide*.97f,y-up*.93f,d>0?-.7f:-2.44f,7,2.2f);
            c.Spike(Straw,d*wide*.93f,y-up*.55f,d>0?-.1f:3.24f,5,2);
        }
        Side(1);Side(-1);
        c.Tube(husk,Bands,0,y+8,3,0,y-4,4);
        c.Ball(0,y-7,4.4f,4,Sack);
        c.Dot(-2,y-8,2,2,"1c0f16");c.Dot(2,y-8,2,2,"1c0f16");
        for(int d=-1;d<=1;d+=2){c.Line(d*2,y-10,d*4,y-15,"6d4c27");c.Line(d*4,y-15,d*7,y-17,"6d4c27");}
        // The window. It brightens, and then the light leaves it.
        float w=5+p.Wind,top=y+12;
        string lit=p.Rank>0?"3a3048":p.Wind>.6f?"fffbe0":p.Wind>0?"ffe28a":"f0b04c";
        for(int d=-1;d<=1;d+=2)c.Tube(late,d*2,y+7,1,d*4,top-1,1);
        c.Plate("1a1420 2a2030 3c2c3c 54404a 705a5c",2,-w-1.5f,top,w+1.5f,top,w+1.5f,top+2*w+2,-w-1.5f,top+2*w+2);
        c.Dot(-w,top+1.5f,(int)(2*w)+1,(int)(2*w)-1,lit);
        c.Dot(0,top+1.5f,1,(int)(2*w)-1,"2a2030");c.Dot(-w,top+w+1,(int)(2*w)+1,1,"2a2030");
        c.Plate("16264a 24406e 3a629a 5f8cc0 94bde0",2,-w-4,top+1,0,top-6,w+4,top+1);
    }
}

public partial class Room
{
    /// <summary>The Gloamwing and its small kin on the footbridge.</summary>
    void WindowMoth(Foe foe,Encounter fight,bool small)
    {
        float wind=fight.Shot==null && foe.Attack<Encounter.PauseSeconds?Math.Clamp(1.01f-foe.Attack/Encounter.PauseSeconds,0,1):0;
        int lift=(small?2:6)+(int)(2*MathF.Sin(clock*8)),x=(int)foe.Enemy.X-cx,y=(int)foe.Enemy.Y-cy;
        if(fight.Shot==null)frame.Glow(x,y-lift-(small?9:14),(int)(20+16*wind),(int)(14+11*wind),Canvas.Ink("ffc862"),.3f+.4f*wind);
        Beast(small?"Riverwing":"Gloamwing",foe,Pose.At(clock*1.6f,wind,0,fight.Shot!=null?1:0),1,lift);
    }
}
