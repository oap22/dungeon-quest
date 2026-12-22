using System;
using System.Linq;
using Godot;

// What gives each room of the Elder Sanctum its shape: pillars, shelves, planters, hedges and the great door.
public partial class Room
{
    /// <summary>Height of the drawing above the lower edge of the footprint.</summary>
    static int Tall(Visit.Fitting f)=>f.Kind switch{"pillar"=>70,"shelf"=>42,"planter"=>30,"table"=>26,"pool"=>0,"root"=>22,"hedge" or "bramble"=>(int)(f.Body.Deep*2)+16,_=>24};
    /// <summary>Whoever walks behind something tall is covered by it, hero and foe alike.</summary>
    void Coverings(System.Collections.Generic.List<(float Y,Action Draw)> standing)
    {
        foreach(var f in visit.Fittings){
            int foot=(int)(f.Body.At.Y+f.Body.Deep),wide=f.Kind=="pillar"?11:(int)f.Body.Wide,high=Tall(f),x=(int)f.Body.At.X;
            // A hedge runs away from the eye, so only its far end can cover anyone.
            bool hedge=f.Kind is "hedge" or "bramble";
            float edge=hedge?f.Body.At.Y-f.Body.Deep+3:foot-2;
            if(high==0)continue;
            int top=Math.Max(View.Top,foot-high);
            bool Behind(System.Numerics.Vector2 p)=>p.Y<edge && Math.Abs(p.X-x)<wide+30 && p.Y>foot-high-8;
            if(!Behind(visit.Feet) && !Array.Exists(visit.Hero.Fight.Foes,foe=>foe.Life>0 && !foe.Below && Behind(foe.Enemy)))continue;
            standing.Add((edge,()=>frame.BlitRect(hallShell,new(x-wide-View.Left,top-View.Top,wide*2,foot-top),new Vector2I(x-wide,top)-new Vector2I(View.Left,View.Top)+Canvas.Window.Position)));
        }
    }
    partial void RiverLantern(ref float wait)
    {
        if(visit.Challenge is RiverTrial {Serpent:false} t && (t.Lantern && t.Alive || visit.BrambleNear!=null || visit.Brambles && visit.AtObject))
            wait=t.Alive?t.Recharge:0;
    }
    /// <summary>The first turns of the fight with the Everroot say what to do. After that the player knows.</summary>
    void BossHint(RiverTrial t)
    {
        if(!t.Roots || t.Cycle>3)return;
        string words=t.Opening>0?"His mouth is open. Strike now!":
            visit.Hero.Fight.Shot is {Reflected:false}?"Raise your shield to send it back.":
            t.Clock<t.Warning?"Stand where nothing grows.":"";
        if(words=="")return;
        int w=Width(words)+16,x=240-w/2,y=View.Bottom-28;
        Plaque(x,y,w,17,t.Opening>0?"ffd25e":"b98a52");
        Label(words,x+8,y+5,t.Opening>0?"gold":"type");
    }
    void SanctumDetails(RiverTrial t)
    {
        if(visit.Temple.Door!="grove")return;
        if(visit.Chamber.Name=="Atrium"){
            // Each bowl beside the great door burns once its brazier does.
            if(visit.Has("West brazier"))Flames(178,8,8,17);
            if(visit.Has("East brazier"))Flames(302,8,8,17);
        }
        if(visit.BrambleNear is {} near){
            int x=(int)near.Body.At.X,y=(int)Math.Clamp(visit.Feet.Y,near.Body.At.Y-near.Body.Deep+8,near.Body.At.Y+near.Body.Deep-4);
            frame.Glow(x,y-8,30,30,Canvas.Ink("ffb04c"),.25f+.12f*MathF.Sin(clock*6));
        }
        foreach(var (what,age) in t.Fires){
            int x=(int)what.Body.At.X,y0=Math.Max(Arena.Top+10,(int)(what.Body.At.Y-what.Body.Deep)),y1=(int)Math.Min(Arena.Bottom,what.Body.At.Y+what.Body.Deep);
            float left=1-age/1.4f;
            for(int y=y0;y<=y1;y+=11)Flames(x+(y/11%2*2-1)*3,y,(int)(3+6*left),(int)(5+17*left));
        }
    }
}

internal sealed partial class RiverPaint
{
    void Fit(Visit.Fitting f)
    {
        int x=(int)f.Body.At.X,wide=(int)f.Body.Wide,deep=(int)f.Body.Deep,y=(int)f.Body.At.Y+deep;
        switch(f.Kind){
            case "pillar":Column(x,y);break;
            case "shelf":Bookcase(x,y,wide,deep);break;
            case "planter":Bed(x,y,wide,deep);break;
            case "table":Altar(x,y,wide,deep);break;
            case "bowl":FireBowl(x,y);break;
            case "pool":Pool(x,y,wide,deep);break;
            case "root":GreatRoot(x-wide+4,y-deep,x+wide-4,y-deep-2,x<240?-6:6,11);break;
            case "hedge":Hedge(x,(int)f.Body.At.Y-deep,y,wide,false);break;
            case "bramble":Hedge(x,(int)f.Body.At.Y-deep,y,wide,true);break;
        }
    }
    void Column(int x,int y)
    {
        const int c=0x748272;
        Slant(x-13,y-2,27,12,34);Ground(x+2,y-1,18,7,.5);
        Rect(x-15,y-9,30,10,Ink);Rect(x-14,y-8,28,8,Shade(c,-24));Rect(x-14,y-8,28,3,Shade(c,20));Rect(x-14,y-8,9,8,Shade(c,8));
        for(int j=0;j<52;j++){
            int b=y-10-j;
            Rect(x-11,b,22,1,Ink);
            Rect(x-10,b,20,1,Shade(c,-10));Rect(x-10,b,6,1,Shade(c,24));Rect(x+4,b,6,1,Shade(c,-44));
            // Three flutes run up the shaft.
            foreach(int a in new[]{-6,-1,4})Rect(x+a,b,1,1,Shade(c,-52));
        }
        foreach(int b in new[]{y-26,y-44})Rect(x-10,b,20,1,Shade(c,-60));
        Rect(x-15,y-70,30,10,Ink);Rect(x-14,y-69,28,8,Shade(c,4));Rect(x-14,y-69,28,2,Shade(c,46));Rect(x-14,y-69,8,8,Shade(c,28));Rect(x-14,y-62,28,1,Shade(c,-40));
        // Ivy climbs the lit side.
        for(int i=0;i<13;i++){int a=x-10+(int)(4+4*Math.Sin(i*.9+x)),b=y-12-i*4;Disc(a,b,3,2,0x24402f);Rect(a-2,b-1,4,2,Shade(0x4f7f4a,Next(26)-10));Rect(a-1,b-1,1,1,0x9cc46c);}
        for(int i=0;i<4;i++)Rect(x-12+Next(22),y-3-Next(4),4,2,0x4f6a44);
    }
    void Bookcase(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,16);
        int top=y-42;
        Rect(x-w-1,top-1,w*2+2,43,Ink);
        // The top of the case, then three rows of books.
        Rect(x-w,top,w*2,8,0x8a6046);Rect(x-w,top,w*2,1,0xc89a70);Rect(x-w,top+7,w*2,1,0x4a3028);
        Rect(x-w,top+8,w*2,33,0x2c1c22);
        for(int j=0;j<3;j++){
            int foot=top+18+j*11;
            for(int a=x-w+3;a<x+w-6;){
                int s=3+Next(3),h=6+Next(3);
                if(Next(8)==0){a+=5;continue;}
                int c=new[]{0x8a4640,0x4b6c5c,0xa07c46,0x54507a,0x6b4a3a,0x3f6a6a}[Next(6)];
                Rect(a,foot-h,s,h,c);Rect(a,foot-h,1,h,Shade(c,30));Rect(a+1,foot-h+2,s-2,1,0xd8b878);
                a+=s;
            }
            Rect(x-w,foot,w*2,2,0x7d563f);Rect(x-w,foot,w*2,1,0xb98a62);
        }
        for(int a=x-w;a<x+w;a+=w-2){Rect(a,top+8,3,33,0x7d563f);Rect(a,top+8,1,33,0xb98a62);}
        Rect(x+w-3,top+8,3,33,0x5a3d30);
        for(int i=0;i<3;i++){int a=x-w+8+Next(w*2-26);Rect(a-1,top-4,13,5,Ink);Rect(a,top-3,11,3,Next(2)==0?0x7d4540:0x4d6a5a);Rect(a,top-3,11,1,0xe3d5ac);}
        Ivy(x+w-9,top+2,18+Next(12));
    }
    void Bed(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,14);
        Rect(x-w-1,y-16,w*2+2,17,Ink);Rect(x-w,y-15,w*2,15,0x5f6254);Rect(x-w,y-15,w*2,3,0x99a07e);Rect(x-w,y-3,w*2,3,0x3c4240);
        for(int i=6;i<w*2;i+=13)Rect(x-w+i,y-11,1,8,0x41463f);
        for(int i=0;i<w*2/3;i++){
            int a=x-w+3+Next(w*2-6),b=y-15-Next(12);
            Disc(a,b,5,4,0x1c2f2d);Disc(a,b-1,4,3,Shade(0x46714c,Next(28)-10));Rect(a-2,b-3,3,1,0x8fbf62);
        }
        for(int i=0;i<w/5;i++){
            int a=x-w+5+Next(w*2-10),b=y-19-Next(9),c=new[]{0xf0b46c,0xd078a0,0xe8e6d8}[Next(3)];
            Disc(a,b,3,2,Shade(c,-70));Disc(a,b,2,1,c);Rect(a,b,1,1,0xfff0b0);
        }
    }
    // A sunk basin of rain water with a worn kerb.
    void Pool(int x,int y,int w,int d)
    {
        int h=d*2;
        Rect(x-w-3,y-h-3,w*2+6,h+6,Ink);Rect(x-w-2,y-h-2,w*2+4,h+4,0x7f8a70);Rect(x-w-2,y-h-2,w*2+4,1,0xb7c2a0);Rect(x-w-2,y+1,w*2+4,1,0x4c5a4c);
        Rect(x-w,y-h,w*2,h,0x1f4652);Rect(x-w,y-h,w*2,5,0x14303a);
        for(int i=0;i<w/2;i++)Rect(x-w+3+Next(w*2-16),y-h+6+Next(h-8),6+Next(9),1,i%3==0?0x63bcbc:0x3f8f9c);
        for(int i=0;i<4;i++){int a=x-w+8+Next(w*2-16),b=y-h+9+Next(h-13);Disc(a,b,5,2,0x24503a);Disc(a,b-1,4,1,0x6fa85a);}
        for(int i=0;i<5;i++)Rect(x-w-2+Next(w*2),y-h-2+Next(2)*(h+2),7,2,0x5f8a4a);
        Wash(x,y-h/2,w+14,h,0x5fd8d0,.12);
    }
    void Altar(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,12);
        Rect(x-w-1,y-17,w*2+2,18,Ink);Rect(x-w,y-16,w*2,7,0x9aa088);Rect(x-w,y-16,w*2,1,0xc8ccac);Rect(x-w,y-9,w*2,9,0x5c665a);Rect(x-w,y-9,w*2,1,0x3a423c);
        foreach(int a in new[]{x-w+6,x+w-12})Rect(a,y-8,6,8,0x3f4841);
        // Old offerings: bowls, candles and dry flowers.
        foreach(int a in new[]{x-w+10,x+4}){Rect(a-1,y-19,11,5,Ink);Rect(a,y-18,9,3,0xa8824a);Rect(a+1,y-19,7,1,0xd9b070);}
        foreach(int a in new[]{x-4,x+w-8}){Rect(a,y-23,3,8,0xd9ccaa);Rect(a+1,y-26,1,3,0xffdc90);Wash(a+1,y-22,16,14,0xffc26a,.25);}
        for(int i=0;i<4;i++)Rect(x-w+24+i*3,y-18+i%2,2,2,i%2==0?0x9a4a5a:0x7a6a48);
    }
    void FireBowl(int x,int y)
    {
        Slant(x-9,y,18,8,12);
        Rect(x-8,y-17,16,17,Ink);Rect(x-7,y-16,14,15,0x6f7c6c);Rect(x-7,y-16,5,15,0x98a688);Rect(x+4,y-16,3,15,0x465049);
        Rect(x-10,y-3,20,4,Ink);Rect(x-9,y-2,18,2,0x8d9a80);
        for(int j=0;j<9;j++){int w=14-j;Rect(x-w-1,y-26+j,2*w+2,1,Ink);Rect(x-w,y-26+j,2*w,1,0x8f7566);Rect(x-w,y-26+j,4,1,0xc2a383);Rect(x+w-5,y-26+j,5,1,0x57464a);}
        Disc(x,y-26,14,4,Ink);Disc(x,y-27,13,3,0xc2a383);Disc(x,y-26,10,2,0x2a2228);
    }
    // A wall of thorn wood. The kind that burns is red with flowers and pale dry canes.
    void Hedge(int x,int y0,int y1,int w,bool burns)
    {
        int top=Math.Max(T-6,y0-8),foot=Math.Min(B+4,y1);
        Slant(x-w,foot,w*2,foot-top,12);
        Rect(x-w-1,top,w*2+2,foot-top,Ink);
        Rect(x-w,top,w*2,foot-top,burns?0x4a2a34:0x22352e);
        int leaf=burns?0x7a5a3c:0x355a40;
        for(int i=0;i<(foot-top)*(burns?1:2)/3;i++){
            int a=x-w+3+Next(w*2-6),b=top+3+Next(foot-top-6);
            Disc(a,b,5,4,Shade(leaf,-46));Disc(a,b-1,4,3,Shade(leaf,Next(26)-12));Rect(a-2,b-3,3,1,Shade(leaf,40));
        }
        // Canes cross from side to side.
        for(int b=top+2;b<foot-12;b+=burns?9:15){
            int c=burns?0xb07a52:0x5a4250,d=Next(2)*2-1;
            Line(x-d*w,b,x+d*w,b+11,Ink,4);Line(x-d*w,b,x+d*w,b+11,c,2);
            for(int k=-1;k<=1;k++){int a=x+d*k*6,v=b+5+k*3;Rect(a,v-4,2,4,Ink);Rect(a,v-4,1,3,0xead8b0);}
        }
        for(int b=top+8;burns && b<foot-4;b+=13){
            int a=x-w+4+Next(w*2-8);
            Disc(a,b,4,4,0x4a1230);Disc(a,b,3,3,0xc0344e);Rect(a-1,b-2,2,2,0xff9aa0);
        }
        // Ragged leaves break the straight sides.
        for(int b=top+2;b<foot;b+=5)foreach(int d in new[]{-1,1}){
            int a=x+d*(w+Next(3));
            Disc(a,b,3,3,Shade(leaf,-52));Disc(a,b-1,2,2,Shade(leaf,d<0?18:-16));
        }
    }
    // The great door of the Atrium. Roots hold it shut until both bowls burn.
    void GreatDoor(bool open)
    {
        const int c=0x7f8a70;
        foreach(int d in new[]{-1,1}){
            int x=240+d*42;
            Rect(x-9,Crown-3,18,T-Crown+9,Ink);Rect(x-8,Crown-2,16,T-Crown+7,c);Rect(x-8,Crown-2,5,T-Crown+7,Shade(c,34));Rect(x+4,Crown-2,4,T-Crown+7,Shade(c,-40));
            for(int j=0;j<3;j++){int b=Crown+6+j*12;Rect(x-3,b,6,6,Shade(c,-52));Rect(x-2,b+1,4,4,open?0xffd27a:0x7fe0b4);}
            Rect(x-11,T-3,22,7,Ink);Rect(x-10,T-2,20,5,Shade(c,16));
        }
        Rect(186,Crown-9,108,11,Ink);Rect(187,Crown-8,106,9,Shade(c,8));Rect(187,Crown-8,106,2,Shade(c,50));
        // Two flames carved over the door say what it waits for.
        foreach(int x in new[]{226,254}){Disc(x,Crown-3,3,3,Shade(c,-50));Rect(x-1,Crown-7,2,6,open?0xffd27a:0x4c5a4c);}
        if(open){Wash(240,T+12,70,34,0xffd48a,.3);return;}
        GreatRoot(201,T+3,268,Crown+10,5,4);GreatRoot(279,T+3,212,Crown+8,-5,4);GreatRoot(202,Crown+4,270,T-7,-5,3);GreatRoot(280,Crown+22,210,T-3,3,3);
        Disc(240,T-19,7,7,Ink);Disc(240,T-19,6,6,0x2f6a58);Disc(239,T-20,4,4,0x7fe0b4);Rect(237,T-23,2,2,0xeafff0);
        Wash(240,T-14,40,26,0x7fe0b4,.16);
    }
    void Sanctum(Visit visit)
    {
        if(visit.Chamber.Name=="Atrium")GreatDoor(visit.Has("West brazier") && visit.Has("East brazier"));
        switch(visit.Chamber.Name){
            case "Drowned Cloister":foreach(int x in new[]{43,437})Niche(x,0x5fd8d0);foreach(int x in new[]{125,355})Light(x);Fern(478,T+22,17);Fern(476,B-5,16);break;
            case "Root Gallery":GreatRoot(20,T-20,150,T-6,8,8);GreatRoot(470,T-24,330,T-4,-8,7);foreach(var (x,y,r) in new[]{(472,B-6,18),(8,B-5,16)})Bramble(x,y,r,false);Mushrooms(180,T+12);Mushrooms(300,T+10);break;
            case "Hunter's Rest":
                foreach(int x in new[]{125,355})Rack(x,0x9ab08a);
                Crate(20,T+20,30,14,0x71563f);Barrel(440,T+18,0x6b5038);Barrel(456,T+22,0x7d5638);
                // A bedroll, a cold fire and an old banner.
                Rect(300,206,70,20,Ink);Rect(301,207,68,18,0x6a4a5a);Rect(301,207,16,18,0xd8c8a8);Rect(301,207,68,2,0x9a7288);
                Disc(200,216,13,6,Ink);Disc(200,215,11,4,0x5a5560);for(int i=0;i<5;i++)Rect(192+i*4,212+i%2*2,6,3,0x3a2a28);
                Wash(110,90,50,40,0xffc26a,.3);break;
            case "Fallen Shelves":foreach(int x in new[]{43,437})Shelf(x);for(int i=0;i<16;i++){int a=60+Next(360),b=T+30+Next(B-T-50);Rect(a-1,b-1,9,6,Ink);Rect(a,b,7,4,new[]{0x7d4540,0x4d6a5a,0x9a7a48}[Next(3)]);Rect(a,b,7,1,0xe3d5ac);}break;
            case "Seed Vault":foreach(int x in Bays)Shelf(x);foreach(int x in new[]{12,468})Planter(x,T+24);Wash(240,110,90,60,0xffd48a,.3);break;
            case "Heart Stair":foreach(int d in new[]{-1,1})for(int i=0;i<8;i++)Root(d<0?L:R,T+10+i*30,-d,40+Next(30),0x6b4c38);foreach(int x in Bays)Niche(x,0xffb347);break;
        }
        foreach(var f in System.Linq.Enumerable.OrderBy(visit.Fittings,f=>f.Body.At.Y))Fit(f);
    }
}
