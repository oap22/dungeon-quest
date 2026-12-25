using System;

public partial class Room
{
    /// <summary>The lights over the lake when she has gone. There are others in them, and they hang upside down.</summary>
    void LakeLights()
    {
        int beat=(int)(clock*6)%thirdAurora.Length;
        thirdAurora[beat]??=Aurora(beat*MathF.Tau/thirdAurora.Length);
        frame.BlendRect(thirdAurora[beat],new(Arena.Left,0,Arena.Right-Arena.Left,96),new(Arena.Left,-52));
        for(int j=0;j<4;j++){
            float x=70+(clock*3+113*j)%340,y=-34+j*5+2*MathF.Sin(clock*.5f+j);
            for(int k=0;k<32;k++){
                // A dress above, one long neck below it, and a small head.
                float w=k<8?4-k*.3f:k<13?1.2f:k<18?1.9f:k<27?.8f:1.6f;
                for(float i=-w;i<=w;i++)frame.Tint((int)(x+i+MathF.Sin(clock*.7f+k*.12f+j)),(int)y+k,Canvas.Ink("f0fdff"),.55f*(1-MathF.Abs(i)/(w+1)));
            }
            foreach(int d in new[]{-1,1})for(int k=0;k<17;k++)frame.Tint((int)(x+d*(2+k*.7f)),(int)(y+14+k*.8f+2*MathF.Sin(clock+k*.3f)),Canvas.Ink("d8f6ff"),.4f-k*.018f);
        }
    }
    readonly Canvas[] thirdAurora=new Canvas[48];
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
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
