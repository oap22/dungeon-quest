using Godot;
using System;

internal sealed partial class ThirdLandscape
{
    // The bank around the northern passage: raised earth, its shadow to the lower right, and grass that hangs over the stones.
    void Mound(int x,int y)
    {
        var night=Canvas.Ink(Night);
        for(int j=0;j<64;j++){
            // The stones stop here on each side. The earth goes a little further.
            int row=j/7,span=39-row*row/3;
            for(int k=0;k<15;k++)canvas.Tint(x+span+k-1,y-j+k/2+2,night,k<9?.46f:(x+j+k)%2==0?.34f:.14f);
        }
        for(int k=0;k<5;k++)for(int i=-37;i<44-k;i++)canvas.Tint(x+i+k*2,y+k,night,k<3?.46f:.26f);
        for(int j=0;j<62;j++){
            int row=j/7,span=39-row*row/3,wide=6+(int)(3*Drift(j,x,9,71));
            for(int i=0;i<wide;i++){
                string left=i>wide-2?"24403d":i>wide-4?"41644c":"587c4d";
                B(x-span-i,y-j,1,1,left);
                if(i<wide-2)B(x+span+i,y-j,1,1,i<2?"3b5a48":"2b4a42");
            }
        }
        for(int i=-26;i<=26;i++){
            int high=8-i*i/110+(int)(2*Drift(i+90,y,7,73));
            for(int j=0;j<high;j++)B(x+i,y-56-j,1,1,j==high-1?i<8?"8fa765":"587c4d":j>high-4?i<8?"6b8a58":"41644c":"325247");
        }
        for(int n=0;n<26;n++){
            int row=(int)(Mixed(n,3,75)%9),span=40-row*row/3,side=n%2==0?-1:1,a=x+side*(span+(int)(Mixed(n,5,75)%6)),b=y-row*7-(int)(Mixed(n,7,75)%5);
            string blade=side<0?n%3==0?"8aa463":"6b8a58":n%3==0?"4c6f4e":"2b4a42";
            B(a,b-3,1,4,blade);B(a+2,b-4,1,5,blade);B(a-2,b-2,1,3,blade);
        }
    }
}

public partial class Room
{
    /// <summary>The way into the ground on the junction. The six marks are drawn over it.</summary>
    /// <param name="x">Middle of the foot of the opening on the screen.</param>
    /// <param name="y">Foot of the opening on the screen.</param>
    partial void PassageMouth(int x,int y,ref bool drawn){frame.BlendRect(passageMouth??=Mouth(),new(-46,-70,93,72),new(x-46,y-70));drawn=true;}
    static Canvas passageMouth;
    static Canvas Mouth()
    {
        var sheet=new Canvas(93,72,46,70);
        void Box(int x,int y,int w,int h,string hue)=>sheet.FillRect(new(x,y,w,h),Canvas.Ink(hue));
        // The dark inside. Three steps go down, and each one gets less light.
        for(int j=1;j<=52;j++){
            int row=(j-1)/7,span=32-row*row/3-5;
            Box(-span,-j,span*2,1,j<16?"241d2d":"1a1424");
        }
        Box(-27,-5,54,5,"4b4351");Box(-27,-5,54,1,"7d7482");Box(-27,-1,54,1,"2f2838");
        Box(-24,-9,48,4,"383042");Box(-24,-9,48,1,"564c60");
        Box(-20,-12,40,3,"2b2434");Box(-20,-12,40,1,"3d3547");
        // The reveal: light falls on the right jamb, and the left one lies in shade.
        for(int j=1;j<=50;j++){
            int row=(j-1)/7,span=32-row*row/3-5;
            Box(-span,-j,4,1,j%7==0?"1a1424":"332b3d");
            Box(span-4,-j,4,1,j%7==0?"3d3547":j<12?"5f5668":"756c7c");Box(span-4,-j,1,1,"8f8590");
        }
        for(int i=0;i<7;i++)for(int d=-1;d<=1;d+=2){
            uint seed=ThirdLandscape.Mixed(i,d+3,87);
            int span=32-i*i/3,wide=12+(int)(seed%4),x0=d<0?-span+7-wide:span-7,b=-i*7-7;
            bool cool=seed/8%3==0;
            Box(x0-1,b-1,wide+2,8,"1f1a28");
            Box(x0,b,wide,6,cool?"5c5666":"696270");
            Box(x0,b,wide-1,1,d<0?"c7b592":"a89a86");Box(x0,b+1,1,4,d<0?"9a8f8c":"7d7482");
            Box(x0+1,b+5,wide-1,1,"443c4c");Box(x0+wide-1,b+1,1,5,"443c4c");
            Box(x0+3+(int)(seed/64%5),b+3,3,1,"50485a");
            if(d>0)Box(x0+wide-4,b+2,3,3,"524a5a");
        }
        // Two long stones close the top. The joint is off the middle.
        foreach(var (a,w) in new[]{(-24,28),(4,21)}){
            Box(a-1,-60,w+2,12,"1f1a28");Box(a,-59,w,9,a<0?"736b78":"655e6c");
            Box(a,-59,w-1,1,a<0?"d6c49e":"b3a48c");Box(a,-58,1,7,"9a8f8c");Box(a+1,-51,w-1,1,"443c4c");Box(a+w-1,-58,1,8,"443c4c");
            Box(a+5,-55,6,1,"564e5e");Box(a+w-9,-53,4,1,"564e5e");
        }
        Box(-19,-48,38,3,"0f0b17");
        // Moss lies on the outer stones and grass hangs over the lintel.
        foreach(var (a,b,w) in new[]{(-38,-14,6),(-36,-29,5),(-31,-43,6),(31,-22,5),(28,-36,5),(-24,-60,13),(-4,-60,6),(13,-60,9)}){
            Box(a,b,w,2,"587c4d");Box(a,b,w*2/3,1,"8fa765");Box(a+1,b+2,w-3,1,"41644c");
            for(int k=1;k<w;k+=3)Box(a+k,b+2,1,2+k%3,"6b8a58");
        }
        foreach(int a in new[]{-18,-10,1,16}){Box(a,-64,1,5,"8aa463");Box(a+2,-63,1,4,"6d8a51");Box(a-2,-62,1,3,"4c6f4e");}
        return sheet;
    }
}
