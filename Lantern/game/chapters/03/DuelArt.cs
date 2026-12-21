using System;
using Stance=ThirdTrial.Stance;

public partial class Room
{
    void DrawDuel(ThirdTrial t,Foe f)
    {
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        if(t.Lancer){
            for(int i=0;i<2;i++){
                int a=111+i*234;
                Box(a,56,24,176,"143752");
                for(int b=62;b<225;b+=10)Box(a+2+(int)(Math.Sin(clock*2+b)*2),b,15,2,"306e80");
                foreach(int b in new[]{96,206}){
                    Oval(a+12,b,16,6,"172732");Box(a+1,b-39,22,39,"365666");
                    Box(a+4,b-39,6,38,"568083");Box(a-3,b-44,30,7,"af885b");
                }
            }
        }
        for(int a=65;a<414;a+=6)for(int b=58;b<230;b+=6)
            if(t.DuelDanger(new(a,b)))Box(a,b,4,3,t.Clock<t.Duration-.24f?"f28c62":"ffe1ad");
        void Trident(int a,int b){
            Stroke(a,b,a,b-53,3,"936d43");
            Box(a-8,b-42,17,3,"f0bc68");
            for(int j=-1;j<=1;j++)Box(a+j*7-1,b-55+Math.Abs(j)*4,3,15,"f7d482");
        }
        if(t.Lancer){
            if(t.Pose==Stance.Embedded)Trident((int)t.Spear.X,(int)t.Spear.Y);
            if(t.Pose==Stance.Dive){Ring(t.Target,42,"f1ce74");return;}
            Oval(x,y,21,6,"1e2335");
            Oval(x,y-17,22,19,f.Flash>0?"fff8ef":"36818a");
            for(int j=-1;j<=1;j+=2){
                Oval(x+j*19,y-13,7,9,"b77c38");Oval(x+j*12,y-26,5,5,"ffef83");
                Box(x+j*12-2,y-27,3,4,"332039");
            }
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<4;j++){
                    int a=x+side*(12+j*2),b=y-9+j*2;
                    Stroke(a,b,a+side*8,b-5,3,"233349");
                    Stroke(a,b,a+side*8,b-5,1,"78bda7");
                }
                Stroke(x+side*6,y-30,x+side*16,y-34,2,"abe4bf");
                Oval(x+side*19,y-13,4,6,"643839");
                Box(x+side*19-2,y-17,3,6,"dc9c45");
            }
            Box(x-12,y-18,25,8,"321e31");
            for(int j=-10;j<13;j+=5)Box(x+j,y-18,2,5,"f1f5df");
            Stroke(x,y-35,x+4,y-46,2,"93ceaa");Stroke(x+4,y-46,x+15,y-43,2,"93ceaa");
            Oval(x+16,y-41,5,5,"f7f6aa");
            if(t.Pose is not (Stance.Embedded or Stance.Frenzy))Trident(x-23,y);
        }else{
            Sentinel(x,y,"658cad",f.Flash>0,true,t.Pose==Stance.Parry);
            for(int j=0;j<4;j++){
                Stroke(x-7,y-35+j*3,x-20+j*2,y-47+j*4,4,"314366");
                Stroke(x-7,y-36+j*3,x-20+j*2,y-48+j*4,2,"c7e5eb");
            }
            Oval(x-12,y-12,11,13,"263450");Oval(x-12,y-12,9,11,"92aebb");
            Oval(x-12,y-12,8,10,"355276");Diamond(x-12,y-12,"f4df97");
            Stroke(x+12,y-12,x+24,y-50,5,"e6f7ff");Stroke(x+7,y-21,x+22,y-16,3,"d5ac6e");
            if(t.Pose==Stance.Ice){
                for(int i=-3;i<=3;i++){
                    int h=44-Math.Abs(i)*7;
                    Box(x+i*7,y-h,6,h,"649bbd");Box(x+i*7,y-h,3,h-3,"bdeaff");
                }
            }
        }
        if(t.Open)Ring(f.Enemy,29,"fff6a8");
    }
}
