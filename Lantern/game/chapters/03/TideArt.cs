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
            if(half>0){
                Box(240-half,y,3,1,"93825d");Box(237+half,y,3,1,"93825d");
                for(int x=84+y/16%2*16;x<397;x+=32)if(Math.Abs(x-240)<half-5){
                    Box(x,y,1,1,"3c5966");
                    if(y%16==2)Box(x+2,y,4,1,"688183");
                }
            }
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
            Oval(a,b,31,23,"354456");Oval(a,b-1,29,21,"536475");
            for(int i=0;i<12;i++){
                double angle=i*Math.PI/6;
                Box(a+(int)(33*Math.Cos(angle)),b+(int)(25*Math.Sin(angle)),3,2,"efbf75");
            }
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
                Oval(a,b,10-k/5,8-k/6,"15384c");
                Oval(a,b-2,9-k/5,7-k/6,"256672");
                Oval(a-1,b-3,7-k/5,5-k/6,"409d99");
                if(k%4==0)Oval(a+2,b,2,2,"b6e3b5");
            }
            if(j==t.OpenArm && t.Sea==Tide.Exposed){
                Oval((int)tip.X,(int)tip.Y,8,6,"f6ae55");Ring(tip,14,"fff6ac");
            }
        }
        int cx=(int)h.X,cy=(int)h.Y-13;
        Oval(cx,cy,46,25,"133f4e");Oval(cx,cy-3,42,23,"26808b");
        for(int j=0;j<5;j++){
            int r=35-j*5;
            Stroke(cx-r,cy-11-j*3,cx,cy-1-j*4,3,"164456");
            Stroke(cx,cy-1-j*4,cx+r,cy-11-j*3,3,"164456");
            Stroke(cx-r,cy-12-j*3,cx,cy-2-j*4,1,"73beab");
            Stroke(cx,cy-2-j*4,cx+r,cy-12-j*3,1,"73beab");
        }
        Oval(cx,cy+11,11,7,"12243b");
        for(int i=-2;i<=2;i++)Box(cx+i*4-1,cy+6,2,4+Math.Abs(i),"d5ead4");
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<4;i++){
                int a=cx+side*(32+i*3),b=cy+12-i*5;
                Stroke(a,b,a+side*10,b-9,4,"133749");Stroke(a,b,a+side*10,b-9,2,"4cacaa");
            }
            Oval(cx+side*19,cy,13,9,"12243b");
            Oval(cx+side*19,cy,10,6,"fbe696");Oval(cx+side*19,cy,4,6,"21213b");
            Box(cx+side*19-3,cy-4,3,2,"ffffcf");
            Stroke(cx+side*7,cy-5,cx+side*31,cy-12,2,"dfa853");
            for(int i=0;i<=t.Tier;i++)Stroke(cx+side*(7+i*9),cy-14,cx+side*(14+i*9),cy-22,3,"652b61");
        }
        if(t.Sea==Tide.Hook)Ring(h,32,"ffe383");
        if(t.Sea==Tide.Grapple || flood && t.OnPost && t.Prompt==""){
            var end=flood?ThirdTrial.Posts[t.Post]:h;
            Stroke((int)visit.Feet.X,(int)visit.Feet.Y-12,(int)end.X,(int)end.Y-12,1,"ffda86");
        }
    }
}
