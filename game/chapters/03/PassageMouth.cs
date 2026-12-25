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
