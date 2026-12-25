using Godot;
using System;

public partial class Room
{
    void SanctuaryFloor()
    {
        if(visit.Mill.Room!=5)return;
        ChannelWater(4);
        foreach(int x in new[]{24,134,346,456})Motes(x,11);
        var shrine=visit.Shrine;
        bool clear=shrine.Phase is Sanctuary.Move.Release or Sanctuary.Move.Quiet;
        SpringPool(clear);
        for(int i=0;i<4;i++)if(!shrine.Fallen[i])Pillar(Sanctuary.Pillars[i],clear);
    }
    void Pillar(System.Numerics.Vector2 p,bool clear)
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
        // The top drum takes one step of light from the fire.
        Box(x-10,y-39,18,2,clear?"8fb59a":"c8854e");
        Oval(x,y-45,16,5,"bc9964");Oval(x,y-45,14,4,"473738");
        BrazierFire(x,y,clear);
        Box(x-4,y-34,9,17,"332538");Diamond(x,y-26,clear?"95ffe5":"ffc669");
    }
}
