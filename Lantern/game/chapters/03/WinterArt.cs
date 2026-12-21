using System;
using Frost=ThirdTrial.Frost;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawWinter(ThirdTrial t,Foe foe)
    {
        float progress=Math.Clamp(t.Clock/t.Duration,0,1);
        bool blizzard=t.Move==Frost.Whiteout;
        bool air=t.Move is Frost.Dive or Frost.Hail or Frost.Run;
        for(int a=65;a<415;a+=7)for(int b=56;b<232;b+=7){
            if(!t.Frozen(new(a,b)))continue;
            Box(a,b,blizzard?2:progress>.8f?5:3,blizzard?1:2,blizzard?"6798b4":progress>.8f?"fff1af":"f28e70");
        }
        for(int i=0;i<4;i++){
            var p=ThirdTrial.Fires[i];
            int a=(int)p.X,b=(int)p.Y;
            if(t.Lit[i]){
                Ring(p,43,"ffc463");
                for(int k=-2;k<=2;k++){
                    int h=13+(int)(Math.Sin(clock*8+k)*5)-Math.Abs(k)*2;
                    Box(a+k*3-1,b-17-h,4,h,"f8813d");
                    Box(a+k*3,b-16-h/2,3,h/2,"ffed8a");
                }
            }
            Oval(a,b,16,6,"1b2031");Box(a-6,b-15,12,14,"7b635e");Box(a-4,b-15,3,13,"af8c64");
            Box(a-10,b-19,20,5,"614640");Box(a-10,b-19,20,2,"e1bd78");
        }
        for(int i=0;i<2;i++){
            var p=ThirdTrial.Pillars[i];
            int a=(int)p.X,b=(int)p.Y;
            int h=t.Broken[i]?5:30;
            Oval(a,b,19,6,"293a54");Box(a-13,b-h,26,h,"466d91");Box(a-10,b-h,8,h,"85c8d6");
            Box(a-15,b-h,30,4,"d3efff");
            Box(a+6,b-h+4,4,h-4,"345278");
            Box(a-9,b-h+2,9,1,"ffffff");
            if(!t.Broken[i])Stroke(a-4,b-23,a+7,b-8,1,"a0dcff");
        }
        int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
        Oval(x,y,45,11,"1b253b");
        y-=air?38:t.Move is Frost.Fall or Frost.Exhausted?3:17;
        string scale=foe.Flash>0?"ffffff":"5984a1";
        string rot=t.Tier switch{0=>"856193",1=>"8a447a",_=>"702152"};
        for(int side=-1;side<=1;side+=2){
            int lift=air?(int)(19*Math.Sin(clock*7)):t.Move==Frost.Exhausted?-20:7;
            for(int i=0;i<65;i++){
                int u=x+side*(18+i),v=y-9-(i*lift/65);
                int h=(65-i)/3+3+(int)(Math.Sin(i*.05)*11);
                v-=(int)(Math.Sin(i*.052)*12);
                Box(u,v-h,1,h+4+(i%16)/3,i%16<3?"c1eafa":i<21+t.Tier*12?rot:"476585");
                Box(u,v-h,1,2,"e0f8fa");
                Box(u,v-h+3,1,2,"6389aa");
                Box(u,v+4+i%16/3,1,2,"1b2e4a");
                if(i%16<2)Box(u,v+4,1,10,"bfe3f2");
            }
            for(int i=0;i<3;i++){
                int a=x+side*(15+i*4);
                Stroke(a,y-4,a+side*12,y+6-i*5,5,"263353");
                Stroke(a,y-5,a+side*12,y+5-i*5,2,"8dbfd4");
                Oval(a,y+11-i,4,5,"243351");Box(a-2,y+10-i,3,6,"b6e4ed");
            }
            Stroke(x+side*12,y-18,x+side*28,y-39,4,"abcce0");
            Stroke(x+side*25,y-35,x+side*32,y-42,2,"f2ffff");
            for(int j=0;j<=t.Tier;j++)Oval(x+side*(29+j*11),y-15-j,4,4,"ef6193");
        }
        Oval(x,y-7,24,22,"304562");Oval(x,y-8,20,19,scale);
        for(int j=0;j<4;j++)for(int s=-1;s<=1;s+=2){
            int a=x+s*(7+j*2);
            Stroke(x,y-16-j*5,a,y-22-j*5,4,"253552");
            Stroke(x,y-17-j*5,a,y-23-j*5,2,"aadbe6");
        }
        Oval(x,y+3,17,12,"263250");
        Oval(x,y+2,15,11,"a5cede");Box(x-10,y+4,20,3,"322641");
        Box(x-8,y+4,3,5,"ecffff");Box(x+6,y+4,3,5,"ecffff");
        for(int side=-1;side<=1;side+=2){
            int a=x+side*10;
            Stroke(a-side*7,y-12,a+side*10,y-20,4,"1e2d48");
            Stroke(a-side*7,y-14,a+side*10,y-22,2,"d0eef9");
            Box(a-4,y-13,9,6,"1e2d48");Box(a-2,y-12,5,3,t.Window>0?"93fdf4":"ff759a");
        }
        for(int s=-1;s<=1;s+=2){
            Box(x+s*6-1,y-2,3,3,"395377");Box(x+s*6-1,y-3,3,1,"efffff");
        }
        if(t.Move==Frost.Bite){
            int gape=(int)(progress*10);
            Oval(x,y+7,10,2+gape/2,"271e34");
            for(int j=-2;j<=2;j++)Box(x+j*4-1,y+4-gape/2,2,3+Math.Abs(j),"d6ffff");
        }
        if(blizzard || t.Move==Frost.Fall){
            for(int j=0;j<75;j++){
                int a=65+(int)((j*47+clock*98)%345),b=55+(int)((j*19+clock*41)%175);
                if(!t.Warm(new(a,b)))Box(a,b,5,1,"ebffff");
            }
            Box(169,Foot(236),142,5,"182139");Box(170,Foot(237),(int)(140*(1-progress)),3,"9cf0ff");
        }
    }
}
