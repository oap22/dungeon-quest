using System;

public partial class Room
{
    void RestoredGuardian()
    {
        int beat=(int)(clock*6)%thirdAurora.Length;
        thirdAurora[beat]??=Aurora(beat*MathF.Tau/thirdAurora.Length);
        frame.BlendRect(thirdAurora[beat],new(Arena.Left,0,Arena.Right-Arena.Left,96),new(Arena.Left,0));
        for(int j=0;j<4;j++){
            int x=40+(int)((clock*26+110*j)%400),y=66+j*9+(int)(Math.Sin(clock+j)*12),h=(int)(9*Math.Sin(clock*4+j));
            frame.Contact(x+10,y+46,9,3,.25f);
            Stroke(x-12,y-h,x,y,4,"2f5878");Stroke(x,y,x+12,y-h,4,"2f5878");
            Stroke(x-12,y-h-1,x,y-1,2,"f2ffff");Stroke(x,y-1,x+12,y-h-1,2,"b9dbea");
            Oval(x,y,6,3,"2f5878");Oval(x-1,y-1,5,2,"fffadd");Box(x+5,y-1,3,1,"f0b04c");
            Stroke(x-9,y+2,x-4,y+1,1,"a6e6ed");
        }
    }
    readonly Canvas[] thirdAurora=new Canvas[48];
    static Canvas Aurora(float turn)
    {
        // One frame of a loop. The light thins out toward both walls.
        var sky=new Canvas(Arena.Right-Arena.Left,96,-Arena.Left,0);
        for(int j=0;j<3;j++)for(int i=0;i<Arena.Right-Arena.Left;i++){
            float thin=Math.Min(1,Math.Min(i,Arena.Right-Arena.Left-1-i)/90f);
            int y=48+j*11+(int)(13*Math.Sin(i*.022+turn+j*.6)),h=(int)((26+7*Math.Sin(i*.11+2*turn+j))*thin);
            var hue=Canvas.Ink(j==0?"57b9c4":j==1?"72dbb1":"9399d9");
            for(int k=0;k<h;k++){
                hue.A=k<4?.6f:k<h/3?.38f:k<h*2/3?.22f:.1f;
                if(sky.GetPixel(Arena.Left+i,y-k).A<hue.A)sky.SetPixel(Arena.Left+i,y-k,hue);
            }
        }
        return sky;
    }
}
