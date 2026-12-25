using Godot;
using System;

public partial class Room
{
    // The plates hold the masonry. Only moving light and water are drawn here.
    void MillInteriorDetails()
    {
        int room=visit.Mill.Room;
        MillLamps();
        if(room==1){
            // Tiny glints on the metal straps beside the spillway.
            for(int i=0;i<4;i++)
                if(Math.Sin(clock*2+i*2)>.65)Box(187+i%2*104,127+i/2*65,2,1,"f3c080");
            return;
        }
        int time=(int)(clock*12);
        // Both windows let in the same light.
        Motes(room==3?42:134,13);Motes(room==3?438:347,13);
        if(room==3)MirrorGlint();
        if(room==4)RootRoom();
        if(room!=2)return;
        ChannelWater(5);
        // Drops from the vault ring the pool.
        int r=time%30;
        if(r<15)Box(96,143+r*3,1,4,"86b1bd");
        else for(int i=0;i<20;i++){
            int x=(int)(Math.Sin(i*2.4)*(r-15)*1.6),y=(int)(Math.Cos(i*2.4)*(r-15)*.4);
            Box(96+x,187+y,2,1,r<24?"7fa9b3":"3d6d7e");
        }
    }

    // Dust turns in the light under a window.
    void Motes(int window,int count)
    {
        int time=(int)(clock*4);
        for(int i=0;i<count;i++){
            int y=8+(i*37+time)%134;
            int x=window+(int)(y*.42f)+i*17%25-12+(int)(Math.Sin(clock+i)*3);
            if(Math.Sin(clock*1.6+i)>.1)Box(x,22+y,1,1,i%3==0?"c0cdc8":"72868f");
        }
    }

    // Two culverts feed the side channels.
    void ChannelWater(int width)
    {
        int time=(int)(clock*18);
        for(int side=0;side<2;side++){
            int x=side==0?-24:504;
            for(int k=-8;k<=8;k+=2)Box(x+k,59+(k*k+time)%20,1,width,"cfeee6");
            for(int i=0;i<26;i++){
                int y=88+(i*41+time/2)%146,u=x-18+i*23%34;
                Box(u,y,3+i%4,1,i%4==0?"6fa9a8":"2f6170");
            }
        }
    }
}
