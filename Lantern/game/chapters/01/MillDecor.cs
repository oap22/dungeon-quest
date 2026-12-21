using Godot;
using System;

public partial class Room
{
    // Keep the combat plane clear. Wear, damp and light belong to the surface.
    readonly Image[] millSurfaces=new Image[7];
    void MillSurface(int room)
    {
        if(millSurfaces[room]==null){
            var stone=new Random(558+room);
            var warm=new Color("efac58");
            var moss=new Color("314635");
            var cool=new Color(room==4?"89bb8a":"83c6dc");
            for(int y=24;y<238;y++)for(int x=16;x<464;x++){
                float edge=Math.Min(x-16,463-x);
                int seam=room==6?19:8;
                float wear=(float)stone.NextDouble()*.045f;
                var c=frame.GetPixel(x,y);
                if(c.R+c.G+c.B<.26f)continue;
                float falloff=.35f*Math.Max(0,1-edge/76)+.23f*Math.Max(0,1-Math.Abs(y-62)/15f);
                c=c.Darkened(falloff+wear);
                if(y%seam==1 && stone.Next(4)==0)c=c.Lerp(warm,.065f);
                if(room==6){
                    float distance=(edge-40)*(edge-40)+(y-48)*(y-48);
                    c=c.Lerp(warm,.33f*MathF.Exp(-distance/2300));
                    if(stone.Next(34)==0)c=c.Lightened(.055f);
                }else{
                    float lamp=(edge-22)*(edge-22)+(y-78)*(y-78);
                    c=c.Lerp(room==2?warm:cool,.19f*MathF.Exp(-lamp/1750));
                    if(room==4)c=c.Lerp(moss,.24f);
                    float ray=(x+y*.32f-(room==3?377:163))/28;
                    c=c.Lerp(cool,.15f*Math.Max(0,1-ray*ray)*Math.Max(0,1-y/183f));
                }
                frame.SetPixel(x,y,c);
            }
            millSurfaces[room]=frame.GetRegion(new(0,0,480,270));
        }else frame.BlitRect(millSurfaces[room],new(0,0,480,270),Vector2I.Zero);
    }

    void MillInteriorDetails()
    {
        int room=visit.Mill.Room;
        if(room==1){
            // Tiny glints on the metal straps beside the spillway.
            for(int i=0;i<4;i++)
                if(Math.Sin(clock*2+i*2)>.65)Box(187+i%2*104,127+i/2*65,2,1,"f3c080");
            return;
        }
        MillSurface(room);
        int time=(int)(clock*12);
        int light=room==3?377:163;
        Box(light-15,22,30,4,"171627");
        for(int i=0;i<4;i++)Box(light-13+i*7,23,5,2,"92adb6");
        for(int i=0;i<36;i++){
            int y=29+(i*37+time/3)%129;
            int x=light-y/3+i*17%31-15+(int)(Math.Sin(clock+i)*3);
            if(Math.Sin(clock*1.6+i)>.1)Box(x,y,1,1,i%3==0?"c0b7a2":"72838b");
        }
        for(int side=-1;side<=1;side+=2){
            int x=240+side*207;
            for(int j=0;j<3;j++){
                int y=46+j*57;
                if(room==4){
                    for(int k=0;k<3;k++){
                        int u=x-side*((k*7+j*5)%11),v=y+k*4+j*6;
                        Bud(u,v,-side,true);
                    }
                }else{
                    Box(x-5,y+48,11,4,"171625");Box(x-3,y+48,7,1,"584b42");
                }
            }
        }
        if(room==2){
            // A shallow leak in the low stones catches moving reflections.
            for(int i=0;i<44;i++){
                int y=i*7%17-8;
                int x=96+(i*17%65-32)*(80-y*y)/80;
                Box(x,188+y,5+i%6,1,i%4==0?"37495b":"29394c");
            }
            int r=time%30;
            if(r<15)Box(94,143+r*3,1,4,"86b1bd");
            else for(int i=0;i<20;i++)
                Box(95+(int)(Math.Sin(i*2.4)*(r-15)),188+(int)(Math.Cos(i*2.4)*(r-15)*.32),2,1,"719098");
        }
    }
}
