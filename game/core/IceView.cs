using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

// Frost on a creature, the ice around it, and the windows that Starfall opens. The rules are in Rules/Ice.cs.
public partial class Room
{
    /// <summary>Frost climbs up the body with each hit. The third one closes the ice over its head.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Rime(Foe foe,Image body,int left,int top)
    {
        if(foe.Frost<=0 && foe.Pierced==false)return;
        int w=body.GetWidth(),h=body.GetHeight(),low=0,high=h,west=w,east=0;
        var solid=new bool[w,h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(body.GetPixel(x,y).A>.6f){
            solid[x,y]=true;low=Math.Max(low,y);high=Math.Min(high,y);west=Math.Min(west,x);east=Math.Max(east,x);
        }
        if(low<=high)return;
        bool At(int x,int y)=>x>=0 && y>=0 && x<w && y<h && solid[x,y];
        Color pale=Canvas.Ink("dff6ff"),blue=Canvas.Ink("7cc6ee"),deep=Canvas.Ink("3c7fb4");
        if(foe.Frost>0){
            float part=foe.Frost/(float)Encounter.FreezeHits;
            int line=foe.Frozen>0?high-1:low-(int)((low-high)*part);
            for(int y=line-4;y<=low;y++)for(int x=west;x<=east;x++){
                if(!At(x,y))continue;
                // The upper edge is a row of needles.
                int edge=line+((x*7+3)%5)-2;
                if(y<edge)continue;
                bool rim=!At(x,y-1) || !At(x-1,y);
                bool speck=(x*31+y*17)%11==0;
                frame.Tint(left+x,top+y,rim || speck || y==edge?pale:(x+y)%7<3?blue:deep,rim || speck?.95f:foe.Frozen>0?.62f:.46f);
            }
        }
        if(foe.Frozen>0){
            // Ice stands up out of the ground around it.
            int foot=top+low;
            float shake=foe.Frozen<.7f?MathF.Sin(clock*60)*1.2f:0;
            foreach(var (at,tall,wide) in new[]{(-.08f,.62f,5),(1.08f,.55f,5),(.16f,.36f,4),(.86f,.4f,4),(.5f,.24f,4)}){
                int x=left+west+(int)((east-west)*at+shake),t=(int)((low-high)*tall)+4;
                for(int j=0;j<t;j++){
                    int half=Math.Max(0,(int)(wide*(1-j/(float)t)+.4f));
                    for(int i=-half;i<=half;i++)
                        frame.Tint(x+i+(int)((at-.5f)*j*.35f),foot+2-j,i==-half?pale:i<0?blue:deep,i==-half?.95f:.72f);
                }
            }
            for(int i=0;i<4;i++){
                float t=(clock*.8f+i*.27f)%1;
                Box(left+west+(int)((east-west)*((i*.37f+.1f)%1)),foot-(int)((low-high)*(1-t)),1,1,"ffffff");
            }
        }
        if(foe.Pierced){
            // A round hole through the plate, and night behind it.
            int x=left+(west+east)/2,y=top+(low*2+high*3)/5;
            for(int v=-5;v<=5;v++)for(int u=-5;u<=5;u++){
                int r=u*u+v*v;
                if(r<=27)frame.Tint(x+u,y+v,Canvas.Ink(r>16?"c4adff":"0f1630"),r>16?.9f:1);
            }
            Box(x-1,y-2,1,1,"ffffff");Box(x+2,y+1,1,1,"fff3c4");Box(x-2,y+2,1,1,"c4adff");
        }
    }

    /// <summary>Holes lie in the floor, under everybody.</summary>
    void DrawWindows()
    {
        if(visit.Hero.Fight is not {} fight)return;
        foreach(var hole in fight.Holes){
            int x=(int)MathF.Round(hole.At.X)-cx,y=(int)MathF.Round(hole.At.Y)-cy;
            if(x<View.Left-30 || x>View.Right+30 || y<View.Top-20 || y>View.Bottom+20)continue;
            float r=hole.Radius*Math.Max(.35f,1-hole.Shut*.65f);
            int seed=(int)hole.At.X*7+(int)hole.At.Y*13;
            float Rim(float a)=>r+1.6f*MathF.Sin(a*3+seed)+1.1f*MathF.Sin(a*7+seed*2);
            Color night=Canvas.Ink("0b1027"),dusk=Canvas.Ink("1d2a55"),lip=Canvas.Ink(fight.Icy?"8fd0ea":"7e68c8"),light=Canvas.Ink(fight.Icy?"f0fcff":"c4adff");
            frame.Glow(x,y,(int)(r*2.1f),(int)(r*1.3f),Canvas.Ink("8f8cff"),.3f*(1-hole.Near/Encounter.HoleSeconds));
            int span=(int)r+6;
            for(int v=-span;v<=span;v++)for(int u=-span;u<=span;u++){
                // The floor is seen from above and in front, so a circle is flat.
                float far=MathF.Sqrt(u*u+v*v*2.25f),edge=Rim(MathF.Atan2(v*1.5f,u));
                if(far>edge+3)continue;
                if(far>edge+1.4f)frame.Tint(x+u,y+v,light,.8f);
                else if(far>edge)frame.Tint(x+u,y+v,lip,1);
                else if(v<0 && far>edge-3)frame.Tint(x+u,y+v,Canvas.Ink(fight.Icy?"3f7ea6":"4b3c86"),1); // the thickness of the ice
                else frame.Tint(x+u,y+v,far>edge*.6f?dusk:night,1);
            }
            // Each second beside it puts one star out.
            int stars=hole.Broken?0:5-(int)Math.Clamp(hole.Near/Encounter.HoleSeconds*5.6f,0,5);
            for(int i=0;i<5;i++){
                float a=seed+i*2.4f,d=r*(.22f+.12f*i);
                int sx=x+(int)(MathF.Cos(a)*d),sy=y+1+(int)(MathF.Sin(a)*d*.62f);
                if(i>=stars)continue;
                bool wink=MathF.Sin(clock*3+i*1.9f)>.2f;
                Box(sx,sy,1,1,"ffffff");
                if(wink){Box(sx-1,sy,3,1,i%2==0?"fff3c4":"d8ccff");Box(sx,sy-1,1,3,i%2==0?"fff3c4":"d8ccff");Box(sx,sy,1,1,"ffffff");}
            }
            // Cracks run out while somebody stands there too long.
            float strain=hole.Broken?1:Math.Clamp((hole.Near-2)/3,0,1);
            if(fight.Icy && strain>0)for(int i=0;i<7;i++){
                float a=i*MathF.Tau/7+seed,from=r+3,to=from+strain*(12+i*5%9);
                float bend=a+.25f*(i%2*2-1);
                int mx=x+(int)(MathF.Cos(a)*(from+to)/2),my=y+(int)(MathF.Sin(a)*(from+to)/3);
                Stroke(x+(int)(MathF.Cos(a)*from),y+(int)(MathF.Sin(a)*from/1.5f),mx,my,1,"3f7ea6");
                Stroke(mx,my,x+(int)(MathF.Cos(bend)*to),y+(int)(MathF.Sin(bend)*to/1.5f),1,"3f7ea6");
            }
            if(hole.Shut>0)
                // Blocks of ice that a troll packs into it.
                for(int i=0;i<1+(int)(hole.Shut*5);i++){
                    float a=i*2.1f+seed;
                    int bx=x+(int)(MathF.Cos(a)*(r+1))-5,by=y+(int)(MathF.Sin(a)*(r+1)/1.5f)-6;
                    Box(bx-1,by-1,12,10,"2f6388");Box(bx,by,10,8,"8fcbe6");Box(bx,by,10,3,"e6f7fd");
                }
            if(hole.Splash>0){
                float t=1-hole.Splash/.7f;
                for(int i=0;i<14;i++){
                    float a=i*MathF.Tau/14,d=r*.5f+t*20;
                    Box(x+(int)(MathF.Cos(a)*d),y+(int)(MathF.Sin(a)*d*.6f)-(int)(MathF.Sin(t*MathF.PI)*(10+i%4*5)),2,2,i%3==0?"ffffff":fight.Icy?"9bdcf4":"c4adff");
                }
            }
        }
    }

    /// <summary>Ice that flies off when a blow breaks it.</summary>
    void IceLight(Encounter fight)
    {
        foreach(var foe in fight.Foes.Where(f=>f.Shards>0)){
            var (x,y)=Staged(foe.Enemy);
            float t=1-foe.Shards/.4f;
            for(int i=0;i<18;i++){
                float a=i*2.4f,d=6+t*(22+i%5*7);
                int u=x+(int)(MathF.Cos(a)*d),v=y-20+(int)(MathF.Sin(a)*d*.7f+t*t*22);
                int size=i%3==0?4:3;
                if(t>.75f)size=1;
                Box(u-1,v-1,size+2,size+2,"2f6388");Box(u,v,size,size,i%2==0?"e6f7fd":"8fcbe6");
            }
        }
    }
}
