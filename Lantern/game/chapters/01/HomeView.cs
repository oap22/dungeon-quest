using Godot;
using System;

public partial class Room
{
    void HarvestCart(int x,int y)
    {
        if(x<View.Left-40 || x>View.Right+40 || y<View.Top-10 || y>View.Bottom+50)return;
        frame.Contact(x+5,y,32,6,.5f);
        Box(x-24,y-25,48,21,"3d2522");
        for(int i=0;i<5;i++){
            int a=x-20+i*10,b=y-28-(i*7)%9;
            for(int j=-4;j<=4;j++){
                Stroke(a,y-14,a+j,b+j*j/3,2,j%2==0?"d79029":"f9c554");
                Box(a+j,b+j*j/3,1,4,"ffde70");
            }
            Box(a-3,b+11,7,3,"92602d");
        }
        for(int i=0;i<3;i++){
            Box(x-23,y-20+5*i,46,4,"93542e");
            Box(x-23,y-20+5*i,46,1,"c88342");
        }
        for(int d=-1;d<=1;d+=2){
            int a=x+d*16;
            Oval(a,y-6,7,8,"30222a");
            Oval(a,y-6,5,6,"6f4229");
            Box(a-1,y-11,3,11,"c18547");Box(a-5,y-7,11,3,"ad6634");
            Box(a-1,y-7,3,3,"493036");
        }
    }

    void DrawDream()
    {
        float t=visit.Time;
        frame.Fill(new Color(t is >5.7f and <5.85f?"c3c4cf":"100f1f"));
        for(int i=0;i<11;i++)Ring(new(240,150),38+i*11,"252438");
        int lift=(int)(Math.Max(0,t-3)*Math.Sin(t*6));
        for(int i=0;i<7;i++){
            float a=i*MathF.Tau/7+1.57f;
            int x=240+(int)(159*Math.Cos(a)),y=142+(int)(78*Math.Sin(a));
            Oval(x,y,23,7,"0c0914");
            Box(x-17,y-8,35,7,"403e54");
            if(i<(visit.Scene==Visit.Beat.SecondDream?3:1)){
                Oval(x-6,y-13,18,8,"555166");
                for(int d=-1;d<=1;d+=2)Stroke(x+10,y-12,x+23,y-16+d*9,2,"ac997d");
                continue;
            }
            for(int j=0;j<39;j++){
                int w=9+j/10;
                Box(x-w,y-47+j,w*2,1,"39384b");
                Box(x-w,y-47+j,4,1,"69667b");
            }
            Oval(x,y-53,11,12,"504c60");
            Oval(x-3,y-55,7,8,"696477");
            Box(x-7,y-54,14,3,"242134");
        }
        Oval(240,150,30+lift,8+lift,"050611");
        if(t>3)Stroke(214,151,176,173+lift,2,"09081a");
        if(t>4)Label(visit.Scene==Visit.Beat.SecondDream?"The floor rises and falls like a chest.":"Something moves beneath the stone.",145,249);
    }

    void DrawParchment()
    {
        Box(108,17,264,131,"42252b");
        Box(111,20,258,125,"cd9f61");
        Box(114,23,252,119,"e1ba78");
        for(int i=0;i<120;i++)Box(115+i*67%248,25+i*13%113,2,1,"d2a66a");
        Stroke(236,112,243,81,4,"956034");
        Stroke(243,81,164,58,3,"956034");Stroke(243,81,310,54,3,"956034");
        for(int i=0;i<22;i++){
            int x=133+i*23%59,y=32+i*11%33;
            Box(x-1,y+5,3,10,"80562f");
            for(int j=0;j<12;j++){
                int w=j/2-j%4/2;
                Box(x-w,y+j,2*w+1,1,"284738");Box(x-w,y+j,w+1,1,j%4==0?"8c9940":"536531");
            }
        }
        for(int i=0;i<6;i++){
            int x=286+i*11,y=33+i*7%20;
            for(int j=0;j<16;j++){
                int w=j*3/4;
                Box(x-w,y+j,w*2+1,1,"763b31");Box(x-w,y+j,w,1,j<5?"ffe7b3":"bd6132");
                Box(x+w,y+j,1,1,"472431");
            }
        }
        for(int i=0;i<252;i++)Box(114+i,97+(int)(Math.Sin(i*.048)*5),1,4,"547d79");
        for(int i=0;i<9;i++)Box(231,91+i*2,13,1,i%2==0?"644632":"ad6a32");
        for(int i=-1;i<=1;i++){
            int x=235+i*14;
            Box(x-5,111,11,8,"82552d");
            for(int j=0;j<7;j++)Box(x-j,105+j,1+j*2,1,"943827");
            Box(x-1,114,3,5,"4e3529");
        }
        void Key(string text,int x,int y){
            Box(x-4,y-3,Width(text)+8,15,"563c30");
            Label(text,x,y);
        }
        if(visit.Flooded){
            Stroke(240,81,240,38,3,"956034");
            Stroke(181,38,300,38,3,"956034");
            Key("Coast",150,32);Key("Expanse",223,32);Key("Reach",299,32);
        }
        Key("Weald",143,69);Key("Peaks",306,69);Key("Willowbrook",211,120);
    }
}
