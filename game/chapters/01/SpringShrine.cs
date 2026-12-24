using Godot;
using System;

public partial class Room
{
    void SanctuaryFloor()
    {
        if(visit.Mill.Room!=5)return;
        ChannelWater(4);
        foreach(int x in new[]{24,134,346})Motes(x,15);
        var shrine=visit.Shrine;
        bool clear=shrine.Phase is Sanctuary.Move.Release or Sanctuary.Move.Quiet;
        int tick=(int)(clock*19);
        for(int i=-8;i<=8;i++){
            int x=240+i*2,y=48+Math.Abs(i)/2;
            Box(x,y,2,71-y,i%3==0?"417887":"305462");
            Box(x,y+(tick+i*i)%15,1,5,clear?"d4ffe5":"6ca6ba");
            Box(x+i,69+(tick+i*i)%4,4,1,"91c6cd");
        }
        for(int i=0;i<26;i++){
            int x=218+(i*23+tick/3)%40,y=127+i%6;
            Box(x,y,3,1,clear?"7bccc3":"3b5561");
        }
        for(int i=0;i<4;i++)if(!shrine.Fallen[i])Pillar(Sanctuary.Pillars[i],clear,tick);
    }
    void Pillar(System.Numerics.Vector2 p,bool clear,int tick)
    {
        int x=(int)p.X,y=(int)p.Y;
        Oval(x,y,21,8,"131323");
        for(int j=0;j<5;j++){
            int top=y-8-j*9,w=j is 0 or 4?16:12;
            Box(x-w,top,w*2,10,"211e2a");
            Box(x-w+1,top,w*2-2,8,"49404a");Box(x-w+2,top,w+3,7,"786456");
            Box(x-w+3,top,3,7,"aa906c");Box(x-w+1,top,w*2-3,1,"c2ad86");
            Box(x+7,top,2,8,"353040");
        }
        Oval(x,y-45,16,5,"bc9964");Oval(x,y-45,14,4,"473738");
        for(int k=-1;k<=1;k++){
            int h=3+(tick+x+k*3)%4;
            Oval(x+3*k,y-48,4,h,clear?"4cbe9e":"de702c");
            Oval(x+3*k,y-48,2,h/2,clear?"daffdf":"ffdc7a");
        }
        Box(x-4,y-34,9,17,"332538");Diamond(x,y-26,clear?"95ffe5":"ffc669");
    }
}
