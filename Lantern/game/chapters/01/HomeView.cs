using Godot;
using System;

public partial class Room
{
    void HarvestCart(int x,int y)
    {
        if(x<View.Left-40 || x>=View.Right+40 || y<View.Top || y>=View.Bottom+45)return;
        frame.CastBlock(x-22,y,44,9,16);frame.Contact(x+2,y,30,6);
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
        if(!art.ContainsKey("dream"))
            Load("dream",ProjectSettings.GlobalizePath("res://chapters/01/art/mill/dream.png"));
        var floor=art["dream"];
        frame.BlitRect(floor,new(Vector2I.Zero,floor.GetSize()),Canvas.Window.Position);
        if(t is >5.7f and <5.85f)frame.Wash(new("c3c4cf"),.72f);
        int lift=(int)(Math.Max(0,t-3)*Math.Sin(t*6));
        // Seven hooded statues stand on plinths. Each dream finds more of them fallen.
        foreach(int i in new[]{3,4,2,5,1,6,0}){
            float a=i*MathF.Tau/7+1.57f;
            int x=240+(int)(159*Math.Cos(a)),y=142+(int)(78*Math.Sin(a));
            frame.CastBlock(x-17,y+4,35,9,16,.5f);frame.Contact(x+2,y+4,24,6,.6f);
            Box(x-19,y-8,39,13,"100e1c");
            Box(x-18,y-7,37,5,"5f5f7c");Box(x-18,y-7,37,1,"8f92b4");
            Box(x-18,y-2,37,6,"34334a");Box(x-18,y-2,37,1,"232236");Box(x+12,y-1,7,5,"29283c");
            if(i<(visit.Scene==Visit.Beat.SecondDream?3:1)){
                Stroke(x-15,y-12,x+6,y-11,13,"100e1c");Stroke(x-14,y-12,x+5,y-11,10,"4a495f");
                Stroke(x-14,y-15,x+4,y-14,3,"77778f");
                Oval(x+17,y-5,8,7,"100e1c");Oval(x+17,y-5,7,6,"504c60");Oval(x+15,y-7,4,3,"77778f");
                for(int d=-1;d<=1;d++)Box(x-24+d*5,y+6+d*d,3,2,"5f5f7c");
                continue;
            }
            for(int j=0;j<40;j++){
                int w=j<6?6+j:j<20?12-(j-6)/5:10+(j-20)/5;
                Box(x-w-1,y-47+j,w*2+2,1,"100e1c");
                for(int k=-w;k<w;k++){
                    float u=(float)k/w+.16f*MathF.Sin(k*1.3f+j*.05f);
                    Box(x+k,y-47+j,1,1,u<-.62f?"7f81a0":u<-.1f?"58586f":u<.5f?"403f54":"2b2a3d");
                }
            }
            for(int j=0;j<23;j++){
                // A peaked cowl runs down into the shoulders.
                int w=(int)(9.5f*MathF.Sqrt(MathF.Min(1,(j+1)/11f)))-(j>17?(j-17)/2:0);
                Box(x-w-1,y-65+j,w*2+2,1,"100e1c");
                for(int k=-w;k<w;k++){
                    float u=(float)k/w;
                    Box(x+k,y-65+j,1,1,u<-.6f?"7f81a0":u<-.1f?"58586f":u<.6f?"403f54":"2b2a3d");
                }
            }
            Oval(x+1,y-52,5,7,"14121f");
            Stroke(x-6,y-31,x+1,y-25,4,"6b6c86");Stroke(x+6,y-31,x+1,y-25,4,"4c4b61");
        }
        Oval(240,150,30+lift,8+lift,"050611");
        if(t>3)Stroke(214,151,176,173+lift,2,"09081a");
        if(t>4)Label(visit.Scene==Visit.Beat.SecondDream?"The floor rises and falls like a chest.":"Something moves beneath the stone.",145,249);
    }

    void DrawParchment()
    {
        frame.CastBlock(110,148,260,8,10,.5f);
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
