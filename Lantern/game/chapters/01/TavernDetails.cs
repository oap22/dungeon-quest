using Godot;
using System;

public partial class Room
{
    void FurnishInn()
    {
        // Match the boards at the joins before laying the runner and side rugs.
        for(int y=107;y<270;y+=10){
            Stamp("snug",480,y,new(234,y%100,192,10));
        }
        for(int y=260;y<320;y+=12)
            Stamp("hall",199,y,new(199,162+(y-260)%24,82,12));
        int left=491-cx,top=151-cy;
        const int width=157,height=84;
        Box(left,top,width,height,"482431");
        Box(left+2,top+2,width-4,height-4,"86343f");
        for(int k=0;k<2;k++){
            int y=top+4+k*(height-9);
            Box(left+3,y,width-6,1,"c37946");
            for(int i=4;i<width-3;i+=5)Box(left+i,y+(k==0?-5:4),2,3,"cf9966");
        }
        for(int x=left+14;x<left+width-9;x+=21)
            for(int y=top+14;y<top+height-8;y+=18)
                for(int k=-6;k<=6;k++){
                    int w=6-Math.Abs(k);
                    Box(x-w,y+k,2*w+1,1,"632437");
                    Box(x-w,y+k,1,1,"c27a4c");Box(x+w,y+k,1,1,"bd7040");
                }
        foreach(int px in new[]{517,632}){
            int x=px-cx,y=253-cy;
            Oval(x,y,16,5,"291b25");
            for(int j=0;j<28;j++){
                int w=12+(int)(2*Math.Sin(j*.115));
                Box(x-w,y-30+j,w*2,1,"361d20");
                for(int i=-w+1;i<w-1;i++)
                    Box(x+i,y-30+j,1,1,j is 6 or 7 or 22 or 23?"514550":
                        j is 5 or 21?"977763":i%4==0?"52291d":i<1?"a7582d":"763820");
            }
            Oval(x,y-30,13,5,"2d1921");Oval(x,y-31,12,4,"c28045");Oval(x,y-31,10,3,"743820");
            Box(x-8,y-32,16,1,"51251d");Box(x-8,y-30,16,1,"ad6935");
        }
        foreach(int baseX in new[]{99,-117})for(int i=0;i<6;i++){
            int x=baseX-cx+i%3*10+i/3*3,y=104-cy-i/3*8;
            Stroke(x,y,x+6,y-4,8,"412326");
            Oval(x,y,5,4,"352024");Oval(x,y,4,3,"d49051");Oval(x,y,2,2,"8b4a2c");
        }
    }
}
