using System;
using Godot;

// The hall of the Everroot. While the seal holds him the room grows as he does. Once he is free it is a garden again.
internal sealed partial class RiverPaint
{
    /// <summary>Where the hall looks back: the two windows, then the knots that opened in the walls.</summary>
    internal static readonly (int X,int Y,int R)[] HallEyes={
        (43,T-20,10),(437,T-20,10),
        (5,T-17,4),(102,T-23,4),(375,T-22,4),(466,T-16,4),(66,T-13,3),(414,T-12,3),
        (L-11,74,5),(R+11,92,5),(L-11,216,5),(R+11,200,5)};
    void CrownHall(bool late,bool still)
    {
        if(still){FreedHall();return;}
        int bark=late?0x4a3048:0x4b433e,flesh=late?0x7a4468:0x7a4a50,vein=late?0x33283f:0x26352f;
        // Veins run from the trunk under the flags. They stay close to the floor tone, so amber always wins.
        for(int i=0;i<15;i++){
            double way=.12+i*(Math.PI-.24)/14,x=240+Math.Cos(way)*60,y=84+Math.Sin(way)*16,turn=way;
            for(int j=0;j<330;j++){
                turn+=Math.Sin(j*.045+i*2.1)*.016+Math.Sin(j*.13+i)*.012;
                x+=Math.Cos(turn);y+=Math.Sin(turn)*.72;
                if(x<L+3 || x>R-4 || y>B-3 || y<T+14)break;
                int w=j<70?3:j<170?2:1;
                Rect((int)x,(int)y,w,w,vein);
                if(j%3!=0)Rect((int)x,(int)y-1,w,1,Shade(vein,9));
                if(j%47==30)Disc((int)x+1,(int)y,3,2,vein);
            }
        }
        // The flags have sunk and split where he broke through.
        Ground(240,84,96,20,.45);
        for(int i=0;i<26;i++){
            double a=.1+i*(Math.PI-.2)/25;
            int x=240+(int)(Math.Cos(a)*(92+Next(14))),y=84+(int)(Math.Sin(a)*(20+Next(6)));
            Rect(x,y,6+Next(6),4,0x1b2422);Rect(x,y-1,5+Next(5),3,late?0x4a4458:0x4b5b50);Rect(x,y-1,5,1,late?0x6a6078:0x6b7c68);
        }
        // The log wall swells into bark. Long roots run through it and hang over its foot.
        foreach(int d in new[]{-1,1}){
            Feeler(240+d*70,Crown+8,240+d*250,Crown+15,d*-7,7,bark,flesh);
            Feeler(240+d*90,T-8,240+d*244,T-5,d*6,6,bark,flesh);
            for(int i=0;i<9;i++){
                int x=240+d*(96+i*18+Next(8)),drop=12+Next(26);
                for(int j=0;j<drop;j++)Rect(x+(int)(2*Math.Sin(j*.24+i)),T-6+j,j<drop/2?2:1,1,Shade(bark,j%5==0?16:-26));
            }
        }
        // Great roots climb in over the side walls and lie along the floor.
        foreach(int d in new[]{-1,1}){
            int wall=d<0?View.Left-6:View.Right+6;
            foreach(var (y,reach,bend,thick) in new[]{(40,142,9,11),(112,112,-8,7),(180,108,7,7),(236,138,-9,12),(272,120,-5,8)})
                Feeler(wall,y,wall-d*reach,y+(y>150?9:14),d*bend,thick,bark,flesh);
        }
        for(int i=0;i<HallEyes.Length;i++){
            var (x,y,r)=HallEyes[i];
            if(i<2)DrownedWindow(x,late);
            else{Disc(x,y,r+4,r+3,Ink);Disc(x,y,r+3,r+2,Shade(bark,-16));Disc(x-1,y-1,r+2,r+1,Shade(bark,14));Disc(x,y,r+1,r,Ink);}
        }
        // What he shed: black leaves and small pale bones.
        for(int i=0;i<46;i++){
            int x=i%2==0?L+8+Next(62):R-8-Next(62),y=T+30+Next(B-T-40);
            if(i%5==0){Rect(x-1,y,7,3,Ink);Rect(x,y,5,1,0xa89a86);Rect(x-1,y-1,2,1,0xc8bca0);Rect(x+4,y-1,2,1,0xc8bca0);}
            else{Rect(x,y+1,4,1,0x18201f);Rect(x,y,3,1,late?0x3c2848:0x2c3a30);}
        }
        Wash(240,70,190,60,late?0x8a5cc8:0x5bb07c,.13);
    }
    // A window with no sky behind it. Room draws the eye that presses on the glass.
    void DrownedWindow(int x,bool late)
    {
        Dusk(x-9,T-34,28,32,.3);Rect(x-12,T-37,24,33,Ink);Rect(x-11,T-36,22,31,0x5d5648);Rect(x-11,T-36,22,1,0x9a9072);
        Rect(x-8,T-33,16,26,0x0c0a16);Rect(x-14,T-5,28,3,0x7d7458);Rect(x-14,T-2,28,1,0x3c3a30);
        Wash(x+10,T+30,34,22,late?0x9a62d8:0x62c07c,.16);
    }
    void FreedHall()
    {
        foreach(int x in new[]{43,437})Light(x);
        foreach(int d in new[]{-1,1}){
            for(int i=0;i<7;i++)Root(d<0?L:R,T+6+i*17+(i>3?66:0),-d,52-i*4+Next(12),0x75675a);
            Fern(240+d*236,T+34,19);Fern(240+d*234,B-6,20);Fern(240+d*210,B-3,12);
        }
        // Flowers come up where the veins ran.
        for(int i=0;i<84;i++){
            double a=.25+i/6*.2+Next(9)*.012;int r=100+i%6*9+i/6*37%80+Next(6),x=240+(int)(Math.Cos(a)*r),y=84+(int)(Math.Sin(a)*r*.72);
            if(x<L+6 || x>R-8 || y<T+24 || y>B-6)continue;
            Rect(x-1,y+1,4,1,0x2b3a32);Rect(x,y-1,1,3,0x5f8a4a);Rect(x-1,y-2,3,2,new[]{0xf0d072,0xe59aa8,0xe8e6d8}[i%3]);Rect(x,y-2,1,1,0xfff6d0);
        }
        Wash(240,60,170,64,0xb9e08a,.18);
    }
    /// <summary>A root with a row of pale cups. It bends once and thins to a point.</summary>
    void Feeler(int x0,int y0,int x1,int y1,int bend,int thick,int bark,int cup)
    {
        float dx=x1-x0,dy=y1-y0,far=MathF.Max(1,MathF.Sqrt(dx*dx+dy*dy));
        int steps=(int)(far*1.4f);
        (int X,int Y,int R) At(int i)
        {
            float t=i/(float)steps,hump=MathF.Sin(t*MathF.PI*1.4f)*bend+MathF.Sin(t*11+y0)*thick*.22f;
            return((int)(x0+dx*t-dy/far*hump),(int)(y0+dy*t+dx/far*hump),Math.Max(1,(int)MathF.Round(thick*(1-t*.85f))));
        }
        for(int i=0;i<=steps;i++){var(x,y,r)=At(i);Dusk(x-r+2,y+r/2+1,r*2+3,r+2,.12);}
        for(int i=0;i<=steps;i++){var(x,y,r)=At(i);Disc(x,y,r+1,r+1,Ink);}
        for(int i=0;i<=steps;i++){var(x,y,r)=At(i);Disc(x,y,r,r,Shade(bark,-26));Disc(x-1,y-1,Math.Max(1,r-1),Math.Max(1,r-1),Shade(bark,i/4%3==0?-8:4));}
        for(int i=0;i<=steps;i++){
            var(x,y,r)=At(i);
            if(r>1 && i%8<6)Rect(x-r/2,y-r+1,Math.Max(1,r/2),1,Shade(bark,38));
            if(r>2 && i%8==4){Rect(x-1,y+r/2,3,2,Shade(cup,-44));Rect(x-1,y+r/2,2,1,Shade(cup,34));}
        }
    }
}

public partial class Room
{
    /// <summary>The eyes in the walls follow the player and blink one at a time. They shut when his mouth opens.</summary>
    void HallWatches(RiverTrial t)
    {
        if(!t.Alive || visit.Chamber.Name!="Crown of Roots")return;
        string[] iris=t.Late?new[]{"3a1460","8a48c4","dc9cff"}:new[]{"17402e","46965a","a8e46c"};
        for(int i=0;i<RiverPaint.HallEyes.Length;i++){
            var (x,y,r)=RiverPaint.HallEyes[i];
            float beat=(clock+i*1.37f)%(4.2f+i%3);
            float lids=t.Opening>0?.18f:beat<.09f||beat is >.18f and <.27f?.45f:beat<.18f?0:1;
            // Fewer eyes are awake on an early visit.
            if(!t.Late && i is 3 or 6 or 9 or 10)lids=0;
            bool window=i<2;
            int wide=window?8:r,tall=(int)MathF.Round((window?11:r-.6f)*lids);
            if(tall<=0){Box(x-wide+1,y,wide*2-2,1,window?"2a2434":"1a1420");continue;}
            for(int b=-tall;b<=tall;b++){
                int w=(int)(wide*MathF.Sqrt(Math.Max(0,1-b*b/(float)((tall+1)*(tall+1)))));
                w=Math.Min(w,window?7:wide);
                Box(x-w,y+b,w*2+1,1,b<-tall/2?"8d8078":"c4b8a4");
            }
            float dx=visit.Feet.X-x,dy=visit.Feet.Y-20-y,far=MathF.Max(1,MathF.Sqrt(dx*dx+dy*dy));
            int px=x+(int)MathF.Round(dx/far*(window?3:1)),py=y+(int)MathF.Round(dy/far*Math.Min(tall-1,window?4:1)),q=Math.Min(tall,window?5:r/2+1);
            if(q>1){Oval(px,py,q,q,iris[0]);Oval(px,py,q-1,q-1,iris[1]);}
            Box(px-(window?1:0),py-q+1,window?2:1,q*2-1,"0c0614");
            Box(px-q/2,py-q/2,1,1,iris[2]);
            if(window){
                // The bars stay in front of it.
                Box(x-8,y-13,1,26,"5d5648");Box(x+7,y-13,1,26,"3f3a32");Box(x,y-13,1,26,"3f3a32");
                Box(x-8,y-5,16,1,"3f3a32");Box(x-8,y+4,16,1,"3f3a32");
            }
        }
    }
}
