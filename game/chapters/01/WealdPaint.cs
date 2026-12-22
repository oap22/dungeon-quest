using System;

// The rockslide that shuts the north road. Painted once with the ground.
internal sealed partial class RiverPaint
{
    void Rock(int x,int y,int r,int c)
    {
        int tall=r+Next(r/3+1),lean=Next(7)-3;
        // Each side breaks at its own height, so no two stones share an outline.
        double west=.25+Next(50)/100.0,rise=.25+Next(50)/100.0;
        double Side(double t,double knee)=>t<knee?1-.1*t/knee:.9-(t-knee)/(1-knee)*(.45+.35*(1-knee));
        Ground(x+r/3,y+1,r+4,Math.Max(3,r/3),.55);
        for(int j=0;j<=tall;j++){
            double t=j/(double)tall;
            // Broad shoulders and a flat top read as broken stone.
            int a=x+lean*j/tall,b=y-j,from=a-(int)(r*Side(t,west)),to=a+(int)(r*Side(t,rise));
            Rect(from-1,b,to-from+3,1,Ink);
            int ridge=from+(to-from)*2/5+(int)(t*r*.3),step=j>tall*3/4?22:j<tall/5?-20:0;
            Rect(from,b,ridge-from,1,Shade(c,(from>a-r*.8?34:20)+step));
            Rect(ridge,b,to-ridge+1,1,Shade(c,(to<a+r*.8?-10:-26)+step));
        }
        // One crack runs down from the crown.
        int u=x+lean+r/6;
        for(int j=2;j<tall*2/3;j++){if(j%4==0)u+=Next(3)-1;Rect(u,y-tall+j,1,1,Shade(c,-58));}
        for(int i=0;i<r/3;i++)Rect(x-r+3+Next(r),y-3-Next(tall*2/3),2,1,Shade(c,34));
    }
    void Splinter(int x,int y,int a,int b,int size)
    {
        // A snapped beam. The pale end is fresh wood.
        for(int j=0;j<size+2;j++)Line(x,y-1+j,a,b-1+j,Ink,1);
        for(int j=0;j<size;j++)Line(x,y+j,a,b+j,j==0?0xc08a5c:j<size/2+1?0x8a5c42:0x5e3f34,1);
        int side=Math.Sign(a-x);
        for(int j=0;j<size;j++)Rect(side>0?a:a-3-j%3,b+j,4+j%3,1,0xe2bd86);
    }
    void Rockslide()
    {
        int earth=0x5c4d47,stone=0x7b6f7e;
        // The scar in the cliff shows where the hill let go.
        for(int j=0;j<118;j++){
            int mid=566-j*3/4+(int)(5*Noise(3,j,11)),half=17+j/4;
            for(int i=-half;i<=half;i++){
                float n=Noise(mid+i,j,6);
                if(Math.Abs(i)>half-4+3*n)continue;
                Rect(mid+i,j,1,1,Shade(earth,n>.4f?14:n<-.3f?-20:Math.Abs(i)>half-7?-26:0));
            }
        }
        // Loose earth from bank to bank.
        for(int y=26;y<151;y++)for(int x=334;x<500;x++){
            float edge=Math.Min(Math.Min(y-32,146-y)*1.1f,Math.Min(x-343,492-x)*1.2f)+9*Noise(x,y,13);
            if(edge<0)continue;
            float n=Noise(x,y,7);
            Rect(x,y,1,1,Shade(earth,edge<3?-34:n>.35f?13:n<-.35f?-17:0));
        }
        Dusk(352,146,118,6,.35);
        Splinter(372,58,352,24,6);
        foreach(var (x,y,r) in new[]{(532,40,12),(515,64,14),(366,66,19),(404,60,22),(444,64,24),(482,72,20)})Rock(x,y,r,Shade(stone,Next(17)-10));
        void Rubble(int y,int n){for(int i=0;i<n;i++)Rock(346+(i*138+Next(90))/n,y+Next(9)-4,5+Next(4),Shade(stone,Next(23)-16));}
        Rubble(77,9);
        Splinter(424,86,466,38,7);Splinter(392,92,358,66,6);
        foreach(var (x,y,r) in new[]{(352,96,18),(388,98,25),(432,102,28),(474,104,22),(500,98,13)})Rock(x,y,r,Shade(stone,Next(17)-8));
        Rubble(114,9);
        // A whole pine came down with the hill.
        Fallen(350,124,92);
        Splinter(446,122,488,86,6);
        foreach(var (x,y,r) in new[]{(348,130,16),(376,134,20),(412,136,18),(446,134,22),(478,132,18)})Rock(x,y,r,Shade(stone,Next(17)-4));
        foreach(var (x,y,r) in new[]{(341,146,8),(361,149,10),(384,150,8),(402,151,6),(430,150,9),(452,151,7),(469,149,11),(488,145,8)})Rock(x,y,r,Shade(stone,Next(17)));
        for(int i=0;i<34;i++){int x=346+Next(140),y=149+Next(9);Rect(x,y+1,4,2,Shade(0x7f6a52,-46));Rect(x,y,3,2,Shade(stone,Next(30)-8));}
    }
}
