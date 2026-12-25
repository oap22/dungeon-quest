using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

// Frost on a creature, the ice around it, and the windows that Starfall opens. The rules are in Rules/Ice.cs.
public partial class Room
{
    /// <summary>Frost climbs up the body with each hit. The third one closes the ice over its head.</summary>
    void Rime(Foe foe,Image body,int left,int top)
    {
        if(foe.Frost<=0 && foe.Pierced==false)return;
        var coat=Coat(body,foe.Frozen>0?0:Math.Clamp(foe.Frost,1,Encounter.FreezeHits));
        if(coat.Low<=coat.High)return;
        var (west,east,high,low)=(coat.West,coat.East,coat.High,coat.Low);
        if(foe.Frost>0)frame.BlendRect(coat.Ice,new(0,0,body.GetWidth(),body.GetHeight()),new(left,top));
        if(foe.Frozen>0){
            // Ice stands up out of the ground around it.
            int foot=top+low;
            float shake=foe.Frozen<.7f?MathF.Sin(clock*60)*1.2f:0;
            foreach(var (at,tall,wide) in new[]{(-.08f,.62f,5),(1.08f,.55f,5),(.16f,.36f,4),(.86f,.4f,4),(.5f,.24f,4)})
                Spike(left+west+(int)((east-west)*at+shake),foot+2,(int)((low-high)*tall)+4,wide,(at-.5f)*.35f);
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

    // One block of ice: a lit left face, a dark right face, a broken foot and its own shadow on the floor.
    void Spike(int x,int foot,int tall,int wide,float slant)
    {
        for(int i=-wide+1;i<wide+7;i++)for(int j=0;j<3;j++)
            if(i<wide+6-j*2 && i>-wide+j)frame.Tint(x+i+j,foot+j-1,Canvas.Ink("0d1430"),.42f);
        for(int j=-2;j<tall;j++){
            // The edges step in and out, so the block looks split and not turned on a lathe.
            float half=j<0?wide:wide*(1-j/(float)tall)+((j/5&1)==0?.7f:0);
            int l=(int)MathF.Round(half),r=(int)MathF.Round(half*.8f),mid=x+(int)(slant*Math.Max(j,0)),ridge=j<tall/2?-1:0;
            for(int i=-l;i<=r;i++){
                if(j<0 && (i*5+x)%7*7%5<-j+1)continue;
                string ink=i==-l?"f4fdff":i==r && r>0?"24598c":i<ridge?j%9==4 && i>-l+1?"7cc6ee":"b9e6f8":i==ridge?"dff6ff":"3c7fb4";
                frame.Tint(mid+i,foot-j,Canvas.Ink(ink),j<0?.8f:.94f);
            }
        }
    }

    // The ice on one pose is painted once and then only laid over the body.
    record class Frosting(Canvas Ice,int West,int East,int High,int Low);
    readonly System.Runtime.CompilerServices.ConditionalWeakTable<Image,Frosting[]> frostings=new();
    /// <param name="hits">How many hits of frost lie on it. 0 is the closed ice.</param>
    Frosting Coat(Image body,int hits)
    {
        var stages=frostings.GetValue(body,_=>new Frosting[Encounter.FreezeHits+1]);
        if(stages[hits]!=null)return stages[hits];
        int w=body.GetWidth(),h=body.GetHeight(),low=0,high=h,west=w,east=0;
        var under=new Canvas(body);
        var ice=new Canvas(w,h);
        var light=new System.Collections.Generic.List<float>();
        bool At(int x,int y)=>x>=0 && y>=0 && x<w && y<h && under.GetPixel(x,y).A>.6f;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(At(x,y)){
            low=Math.Max(low,y);high=Math.Min(high,y);west=Math.Min(west,x);east=Math.Max(east,x);
            float l=under.GetPixel(x,y).Luminance;
            if(l>.12f)light.Add(l);
        }
        if(light.Count==0)return stages[hits]=new(ice,west,east,high,low);
        light.Sort();
        // Three flat tones follow the light and shade of the body, so its form stays under the ice.
        float shade=light[light.Count*34/100],lit=light[light.Count*76/100];
        int line=hits==0?high-9:low-(int)((low-high)*(hits/(float)Encounter.FreezeHits));
        // The frost climbs in tongues of uneven height.
        int Edge(int x)=>line+(int)MathF.Round(2.2f*MathF.Sin(x*.55f)+2.4f*MathF.Sin(x*1.31f+1));
        for(int y=high;y<=low;y++)for(int x=west;x<=east;x++){
            if(!At(x,y) || y<Edge(x))continue;
            float l=under.GetPixel(x,y).Luminance;
            bool upper=!At(x-1,y) || !At(x,y-1),lower=!At(x+1,y) || !At(x,y+1);
            string ink=upper && !lower?"f4fdff":lower?"1d4a7c":l<.12f?"24598c":l<shade?"3c7fb4":l<lit?"7cc6ee":"c4ecfa";
            ice.SetPixel(x,y,new Color(Canvas.Ink(ink),hits==0?.93f:.86f));
        }
        // A few long facets catch the light, each with a dark line under it.
        if(hits is 0 or >1)foreach(var (at,up,length,fall) in new[]{(.22f,.42f,11,-.5f),(.46f,.3f,12,-.7f),(.66f,.5f,9,.6f),(.82f,.25f,8,-.6f),(.36f,.62f,7,.5f)})
            for(int i=0;i<length;i++){
                int x=west+(int)((east-west)*at)+i,y=high+(int)((low-high)*up+i*fall);
                bool inside=At(x-1,y) && At(x+1,y) && At(x,y-1) && At(x,y+2) && ice.GetPixel(x,y).A>0;
                if(!inside)continue;
                ice.SetPixel(x,y,new Color(Canvas.Ink("ffffff"),.95f));
                if(i>0)ice.SetPixel(x,y+1,new Color(Canvas.Ink("2f6fa6"),.93f));
            }
        return stages[hits]=new(ice,west,east,high,low);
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

    static readonly string[][] Splinters={
        new[]{"  w  "," wl  "," wlm ","wllmd"," mdd "},new[]{"ww   ","wllm "," lmmd","  md ","   d "},
        new[]{" w  ","wlm ","wlmd"," dd "},new[]{"wwm ","wlmd"," md ","  d "},
        new[]{" w ","wld"," d "},new[]{"wl ","lmd"},new[]{"w"}
    };
    /// <summary>Ice that flies off when a blow breaks it.</summary>
    void IceLight(Encounter fight)
    {
        foreach(var foe in fight.Foes.Where(f=>f.Shards>0)){
            var (x,y)=Staged(foe.Enemy);
            float t=1-foe.Shards/.4f;
            for(int i=0;i<18;i++){
                float a=i*2.4f,d=6+t*(22+i%5*7);
                int u=x+(int)(MathF.Cos(a)*d),v=y-20+(int)(MathF.Sin(a)*d*.7f+t*t*22);
                // Splinters in three sizes tumble between two shapes. The last moment leaves only their points.
                var shape=t>.78f?Splinters[6]:Splinters[i%3*2+((int)(t*9+i*.5f)&1)];
                for(int j=0;j<shape.Length;j++)for(int k=0;k<shape[j].Length;k++)
                    if(shape[j][k]!=' ')Box(u+k-2,v+j-2,1,1,shape[j][k] switch{'w'=>"f4fdff",'l'=>"b9e6f8",'m'=>"7cc6ee",_=>"2f6fa6"});
            }
        }
    }
}
