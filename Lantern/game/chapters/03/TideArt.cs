using System;
using Tide=ThirdTrial.Tide;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawTides(ThirdTrial t,Foe head)
    {
        bool flood=t.Sea is Tide.Rising or Tide.Flood;
        for(int y=56;y<234;y++){
            int half=(int)(123*Math.Sqrt(Math.Max(0,1-Math.Pow((y-145)/89.0,2))));
            Box(64,y,352,1,(y%8<2)?"205060":"16374b");
            if(half>0)Box(240-half,y,2*half,1,y%16==0?"365864":"496875");
            if(flood && (y>234-178*t.Clock/t.Duration || t.Sea==Tide.Flood))
                Box(64,y,352,1,y%8==0?"469ca4":"236480");
            if(y%4==0)for(int j=0;j<5;j++){
                int a=(int)((y*51+j*71+clock*23)%331)+68;
                if(flood || Math.Abs(a-240)>half)Box(a,y,9,1,"6dbec2");
            }
        }
        foreach(var p in ThirdTrial.Posts){
            int a=(int)p.X,b=(int)p.Y;
            Oval(a,b+4,39,30,"162731");Oval(a,b,39,30,"af9667");Oval(a,b,36,27,"475765");
            if(flood)Ring(p,39,"ffe19b");
            Box(a-5,b-12,10,12,"704335");Ring(new(a,b-16),7,"ffcf77");
        }
        for(int x=66;x<416;x+=6)for(int y=57;y<233;y+=6)
            if(t.Sea!=Tide.Flood && t.UnderArm(new(x,y)))Box(x,y,3,2,t.Clock>t.Duration-.3f?"fff2a1":"ff8664");
        var h=head.Enemy;
        for(int j=0;j<t.Arms;j++){
            var tip=t.Tip(j);
            if(j==t.OpenArm && t.Sea is Tide.Grip or Tide.Slam)tip=V.Lerp(tip,t.Target,Math.Clamp(t.Clock/t.Duration,0,1));
            for(int k=0;k<=30;k++){
                float u=k/30f;
                var p=V.Lerp(h,tip,u);
                int a=(int)(p.X+Math.Sin(u*Math.PI)*Math.Sin(clock*2+j)*16),b=(int)p.Y;
                Oval(a,b,10-k/5,8-k/6,"122a43");Oval(a,b-1,8-k/5,6-k/6,"328c90");
                if(k%4==0)Oval(a+2,b,2,2,"b6e3b5");
            }
            if(j==t.OpenArm && t.Sea==Tide.Exposed){
                Oval((int)tip.X,(int)tip.Y,8,6,"f6ae55");Ring(tip,14,"fff6ac");
            }
        }
        int cx=(int)h.X,cy=(int)h.Y-13;
        Oval(cx,cy,46,25,"133f4e");Oval(cx,cy-3,42,23,"26808b");
        for(int side=-1;side<=1;side+=2){
            Oval(cx+side*19,cy,10,6,"fbe696");Oval(cx+side*19,cy,4,6,"21213b");
            for(int i=0;i<=t.Tier;i++)Stroke(cx+side*(7+i*9),cy-14,cx+side*(14+i*9),cy-22,3,"652b61");
        }
        if(t.Sea==Tide.Hook)Ring(h,32,"ffe383");
        if(t.Sea==Tide.Grapple || flood && t.OnPost && t.Prompt==""){
            var end=flood?ThirdTrial.Posts[t.Post]:h;
            Stroke((int)visit.Feet.X,(int)visit.Feet.Y-12,(int)end.X,(int)end.Y-12,1,"ffda86");
        }
    }
}
