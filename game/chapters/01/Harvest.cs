using Godot;
using System;

// What the mill means to Willowbrook: a full harvest once the wheat has grain in it.
public partial class Room
{
    // Sow the bare patches from the healthy end of the field.
    void Regrow(Canvas g)
    {
        var source=new Canvas(art["meadow"]);
        for(int y=0;y<128;y++)for(int x=434+Hash(y,3)%4;x<702;x++){
            if(y>107 && x is >488 and <626)continue; // The apothecary roof.
            g.SetPixel(x,y,source.GetPixel(702+Fold(702-x,96),y));
        }
    }
    static readonly (int X,int Y,int U,int V)[] bunting={(268,186,498,186),(286,418,500,376),(576,376,656,362)};
    static Vector2I Line((int X,int Y,int U,int V) b,float t)=>new((int)(b.X+(b.U-b.X)*t),(int)(b.Y+(b.V-b.Y)*t+22*4*t*(1-t)*.6f));
    void Harvest(Canvas g)
    {
        // The channel runs high and bright.
        for(int y=60;y<170;y++)for(int x=0;x<912;x++){
            var c=g.GetPixel(x,y);
            if(!Watery(c) || !(y<82 || y>145 || x is >260 and <285))continue;
            // At its mouth the bright water breaks up in two steps.
            float mouth=x>840?RiverDepth(x,y)+8*(Noise(x,y,5)-.5f)+Math.Abs(y-156)*.6f:-99;
            if(mouth>12 || x>840 && y<82)continue;
            g.SetPixel(x,y,c.Lerp(Canvas.Ink("5fc0cc"),mouth<-2?.3f:mouth<5?.2f:.1f));
        }
        void Sheaf(int x,int y)
        {
            g.Contact(x+3,y,9,3,.45f);
            for(int i=-7;i<=7;i++){
                int lean=i*(i<0?-1:1)/3;
                Dab(g,x+i,y-20+lean,1,9,i%3==0?"ffe28a":"e6b64c");Dab(g,x+i*2/3,y-12,1,12,i%2==0?"c08a3a":"a06f30");
            }
            Dab(g,x-4,y-11,9,2,"7a4a2c");
        }
        void Sack(int x,int y){
            g.Contact(x+2,y,8,3,.45f);Disc(g,x,y-6,7,6,"2b1b20");Disc(g,x,y-6,6,5,"b99a68");Disc(g,x-2,y-7,3,3,"e2cb9a");Dab(g,x-1,y-13,3,3,"b99a68");
        }
        foreach(var (x,y) in new[]{(300,196),(314,200),(306,206),(640,192),(654,196),(646,203),(757,300),(770,306),(436,198)})Sheaf(x,y);
        foreach(var (x,y) in new[]{(238,284),(250,286),(244,277),(600,443),(612,445),(606,436),(94,296),(306,508),(317,510)})Sack(x,y);
    }
    static readonly string[] flags={"d8604a","f3d79a","5fa3a8","e6b64c"};
    void Festival()
    {
        if(!visit.AldrenFallen)return;
        bool party=visit.Fallen<3 && !visit.Gathering;
        // Ropes of flags join the houses and stalls while the village celebrates.
        if(party)foreach(var rope in bunting){
            for(int i=0;i<=240;i++){
                var q=Line(rope,i/240f);
                if(BehindStag(q.X,q.Y))continue;
                Box(q.X-cx,q.Y-cy,1,1,"3a2a30");
            }
            int count=(int)(Math.Sqrt((rope.U-rope.X)*(rope.U-rope.X)+(rope.V-rope.Y)*(rope.V-rope.Y))/13);
            for(int i=1;i<count;i++){
                var p=Line(rope,i/(float)count)-new Vector2I(cx,cy);
                if(p.X<View.Left-9 || p.X>View.Right+9 || p.Y<View.Top-12 || p.Y>View.Bottom)continue;
                if(Math.Abs(p.X+cx-Visit.Carving.X)<21 && Math.Abs(p.Y+cy-Visit.Carving.Y+40)<48)continue;
                if(i%4==0){
                    Box(p.X-2,p.Y+1,5,6,"3a2a30");Box(p.X-1,p.Y+2,3,4,"ffd27a");
                    frame.Glow(p.X,p.Y+5,20,15,new("ffb45a"),.5f);continue;
                }
                int wind=(int)MathF.Round(1.4f*MathF.Sin(clock*3+i));
                for(int k=0;k<8;k++)Box(p.X-(8-k)/2+wind*k/7,p.Y+1+k,Math.Max(1,8-k),1,k==0?"fff3c8":flags[i%flags.Length]);
            }
        }
        // The channel carries leaves and light down from the mill.
        for(int i=0;i<44;i++){
            int x=(int)(284+(i*71+clock*46)%552),y=150+i*7%14;
            if(x is >368 and <406)continue;
            for(int k=0;k<5+i%4;k++)frame.Tint(x+k-cx,y-cy,Colors.White,.34f);
        }
        // Level foam drifts downstream from the mouth and fades.
        for(int i=0;i<3;i++){
            float t=(clock*.22f+i/3f)%1;
            int x=(int)near[156]+4+i*3+(int)(t*9),y=153+i*4+(int)(t*13),wide=9-(int)(t*4);
            for(int k=0;k<wide;k++){
                frame.Tint(x+k-cx,y-cy,Canvas.Ink("d5edf2"),.62f*(1-t*t));
                if(k>1)frame.Tint(x+k+1-cx,y+1-cy,Canvas.Ink("7fb4c2"),.5f*(1-t*t));
            }
        }
        if(visit.Fallen>3 && !visit.Progress.Blessed)return;
        // A small flock has come back to the fields.
        for(int i=0;i<9;i++){
            float t=(clock*.045f+i*.03f)%1;
            int x=(int)(t*1200)-90+i%3*17-cx,y=60+i*13%60+(int)(18*MathF.Sin(t*9+i*.4f))-cy,flap=(int)(clock*9+i)%4;
            Box(x,y,2,1,"2a2433");
            for(int k=1;k<4;k++){int rise=flap==0?-k:flap==2?k/2:-k/2;Box(x-k,y+rise,1,1,"2a2433");Box(x+1+k,y+rise,1,1,"2a2433");}
            frame.Tint(x+12,y+46,Colors.Black,.22f);frame.Tint(x+13,y+46,Colors.Black,.22f);
        }
    }
}
