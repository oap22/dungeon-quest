using System;
using System.Collections.Generic;

// The city has one plan, and each district built it with its own hands. Walls, posts and lamps keep
// their places and their size. Only what they are made of changes.
internal partial class Stonework
{
    /// <summary>The district that is being drawn.</summary>
    string place="";
    int Rim=>place switch{"sewers"=>0x5c6c6e,"homes"=>0x7c6f6e,"market"=>0x80706c,"royal"=>0x968992,"gardens"=>0x949088,"armory"=>0x7a8086,"keep"=>0x7d7290,"barracks"=>0x74717c,_=>Stone};
    const int Iron=0x4a4c5c;

    void Foot(int x,int y,int w){Shade(x+2,y+14,w,3,.4);Shade(x+3,y+17,w,3,.2);}

    // Low walls with uneven stones hide every ruler line between road and quay.
    void Kerb(int x,int right,int y,bool green)
    {
        int start=x;
        switch(place){
            case "library": Balusters(x,right,y,Wood,0x1e1420,true);break;
            case "royal": case "gardens": Balusters(x,right,y,Rim,0x2a2734,false);break;
            case "sewers": BrickLip(x,right,y);break;
            case "homes": FieldWall(x,right,y);break;
            case "market":
                for(int k=R(2);x<right;k++){
                    int w=Math.Min(k%2==0?26+R(12):44+R(20),right-x);
                    if(k%2==0)Blocks(x,x+w,y,13);else Rails(x,w,y);
                    x+=w;
                }
                break;
            case "barracks": Squared(x,right,y,22,true);break;
            case "armory": Squared(x,right,y,40,false);break;
            default: Blocks(x,right,y,15);break;
        }
        if(green)Verge(start,y+1,right-start,5);
    }
    void Blocks(int x,int right,int y,int wide)
    {
        while(x<right){
            int w=Math.Min(13+R(wide),right-x),j=R(3)-1,face=Tone(Rim,Patch(x,y,50,5)+R(3)*4-6);
            if(R(9)==0 && w>12){
                Shade(x,y+8,w,7,.42);Rubble(x+w/2,y+10,4);
            }else{
                Rect(x-1,y+j-1,w+1,15-j,Tone(face,-68));
                Rect(x,y+j,w-1,5,Tone(face,20));Rect(x,y+j,w-1,1,Tone(face,48));Rect(x,y+j,1,5,Tone(face,36));
                Rect(x,y+j+5,w-1,7-j,Tone(face,-14));Rect(x,y+11,w-1,2,Tone(face,-38));
                if(R(3)==0)Rect(x+3+R(Math.Max(1,w-8)),y+j+7,4,1,Tone(face,-34));
                Foot(x,y,w);
            }
            x+=w;
        }
    }
    /// <summary>A rail on short turned posts, in oak or in white stone.</summary>
    void Balusters(int x,int right,int y,int color,int gap,bool oak)
    {
        int w=right-x;
        Rect(x-1,y-2,w+1,16,Tone(color,-70));Rect(x,y+4,w-1,6,gap);
        Rect(x,y-1,w-1,5,Tone(color,oak?14:20));Rect(x,y-1,w-1,1,Tone(color,oak?52:50));Rect(x,y+3,w-1,1,Tone(color,-26));
        for(int i=3;i<w-4;i+=7){
            Rect(x+i,y+4,4,6,Tone(color,-34));Rect(x+i,y+4,2,6,Tone(color,30));Rect(x+i+2,y+4,1,6,Tone(color,-4));
            // Turned: a round belly between two rings
            Rect(x+i-1,y+6,1,2,Tone(color,14));Rect(x+i+4,y+6,1,2,Tone(color,-40));
        }
        Rect(x,y+10,w-1,3,Tone(color,-12));Rect(x,y+10,w-1,1,Tone(color,24));Rect(x,y+12,w-1,1,Tone(color,-40));
        for(int i=oak?50:42;i<w-20;i+=oak?56:49){
            // A square stile every few steps
            Rect(x+i-1,y-2,12,16,Tone(color,-70));Rect(x+i,y-1,10,5,Tone(color,30));Rect(x+i,y-1,10,1,Tone(color,60));
            Rect(x+i,y+4,10,9,Tone(color,-4));Rect(x+i,y+4,2,9,Tone(color,22));Rect(x+i+8,y+4,2,9,Tone(color,-30));Rect(x+i+3,y+6,4,5,Tone(color,-24));Rect(x+i+3,y+10,4,1,Tone(color,16));
        }
        Foot(x,y,w);
    }
    void BrickLip(int x,int right,int y)
    {
        int w=right-x;
        Rect(x-1,y-1,w+1,15,Tone(Rim,-64));
        for(int i=0;i<w-1;i+=6){
            int face=Tone(Rim,Patch(x+i,y,40,5)+R(3)*4-4),n=Math.Min(5,w-1-i);
            Rect(x+i,y,n,5,Tone(face,14));Rect(x+i,y,n,1,Tone(face,36));
            // Water stands on some of them.
            if(R(4)==0)Rect(x+i+1,y+1,3,1,0x9cc0bc);
        }
        for(int row=0;row<2;row++)for(int i=-row*5;i<w-1;i+=11){
            int a=Math.Max(0,i),n=Math.Min(i+10,w-1)-a,face=Tone(Rim,R(3)*4-20-row*9);
            if(n<1)continue;
            Rect(x+a,y+6+row*4,n,3,face);Rect(x+a,y+6+row*4,n,1,Tone(face,10));
        }
        // Green runs down where the lip leaks.
        for(int i=R(20);i<w-6;i+=16+R(34)){int h=4+R(7);Rect(x+i,y+3,3,h,Tone(Leaf,-24));Rect(x+i,y+3,1,h-1,Tone(Leaf,4));Rect(x+i+3,y+4,1,h/2,Tone(Leaf,-34));}
        Foot(x,y,w);
    }
    /// <summary>Stones from the field, laid by the people who live here.</summary>
    void FieldWall(int x,int right,int y)
    {
        int w=right-x;
        Rect(x-1,y+1,w+1,13,Tone(Rim,-66));
        for(int row=0;row<2;row++)for(int i=-row*4;i<w-2;){
            int n=8+R(8),a=Math.Max(0,i),m=Math.Min(i+n,w-1)-a,b=y+(row==0?R(2)-1:7),face=Tone(Rim,Patch(x+i,y,34,6)+R(4)*5-10-row*16),h=row==0?7:6;
            if(m>3){
                Rect(x+a,b,m,h+1,Tone(face,-56));
                Rect(x+a+1,b,m-2,h,face);Rect(x+a,b+1,m,h-2,face);
                Rect(x+a+1,b,m-3,row==0?2:1,Tone(face,row==0?36:16));Rect(x+a+m-2,b+2,1,h-3,Tone(face,-22));
                if(row==0 && R(3)==0){Rect(x+a+1,b-1,m-3,2,Tone(Leaf,-10));Rect(x+a+2,b-1,Math.Max(1,m-6),1,Tone(Leaf,dawn?34:20));if(R(2)==0)Rect(x+a+2+R(4),b+1,1,3,Tone(Leaf,-16));}
            }
            i+=n;
        }
        // A box of flowers here and there
        for(int i=34+R(30);i<w-26;i+=74+R(50)){
            int u=x+i;
            Rect(u-1,y-5,22,8,Ink);Rect(u,y-4,20,6,Tone(Wood,10));Rect(u,y-4,20,1,Tone(Wood,46));Rect(u,y+1,20,1,Tone(Wood,-26));
            for(int k=0;k<5;k++)Bush(u+2+k*4,y-6-k%2,3,3,k%2==0?new[]{0xd8788a,0xe0b06a,0xb48ae0}[(i/3)%3]:0,false);
        }
        Foot(x,y,w);
    }
    /// <summary>Two rails between posts, where a wall was never finished.</summary>
    void Rails(int x,int w,int y)
    {
        Shade(x+3,y+12,w,3,.3);
        foreach(int d in new[]{1,7}){Rect(x-1,y+d-1,w+1,6,Ink);Rect(x,y+d,w-1,4,Tone(Wood,d==1?20:2));Rect(x,y+d,w-1,1,Tone(Wood,d==1?54:30));Rect(x,y+d+3,w-1,1,Tone(Wood,-26));}
        for(int i=5+R(4);i<w-4;i+=19+R(5)){Rect(x+i-1,y-3,7,18,Ink);Rect(x+i,y-2,5,16,Tone(Wood,8));Rect(x+i,y-2,2,16,Tone(Wood,36));Rect(x+i,y-2,5,2,Tone(Wood,60));Rect(x+i+2,y+3,1,1,Ink);Rect(x+i+2,y+9,1,1,Ink);}
        for(int i=0;i<w/16;i++)Rect(x+R(Math.Max(1,w-8)),y+3+R(2)*6,5,1,Tone(Wood,-12));
    }
    /// <summary>Dressed blocks of one length. Soldiers clamp theirs with iron.</summary>
    void Squared(int x,int right,int y,int wide,bool iron)
    {
        int start=x;
        while(x<right){
            int w=Math.Min(wide,right-x),face=Tone(Rim,Patch(x,y,70,4)+R(3)*3-3);
            if(right-x-w<8)w=right-x;
            Rect(x-1,y-1,w+1,15,Tone(face,-68));
            Rect(x,y,w-1,5,Tone(face,18));Rect(x,y,w-1,1,Tone(face,50));Rect(x,y,1,5,Tone(face,36));Rect(x+w-2,y+1,1,4,Tone(face,-6));
            Rect(x,y+5,w-1,8,Tone(face,-14));Rect(x+2,y+7,w-5,4,Tone(face,-22));Rect(x+2,y+10,w-5,1,Tone(face,2));Rect(x,y+12,w-1,1,Tone(face,-40));
            if(iron && x>start){Rect(x-5,y+1,9,3,Ink);Rect(x-4,y+1,7,2,Tone(Iron,10));Rect(x-4,y+1,7,1,0x8d8f9c);}
            Foot(x,y,w);
            x+=w;
        }
    }
    void KerbSide(int x,int y,int bottom)
    {
        if(bottom<=y)return;
        int h=bottom-y;
        if(place is "library" or "market"){
            // A rail seen from above, over its own shade
            Shade(x+9,y+3,5,h,.4);Shade(x+14,y+6,3,h,.2);
            Rect(x-1,y-1,10,h+1,Tone(Wood,-70));Rect(x,y,8,h-1,Tone(Wood,14));Rect(x,y,2,h-1,Tone(Wood,48));Rect(x+6,y,2,h-1,Tone(Wood,-22));
            for(int j=6;j<h-8;j+=13)Rect(x+3,y+j,1,6,Tone(Wood,-4));
            for(int j=22;j<h-10;j+=34){Rect(x-2,y+j-1,12,8,Tone(Wood,-70));Rect(x-1,y+j,10,6,Tone(Wood,28));Rect(x-1,y+j,10,1,Tone(Wood,62));Rect(x+3,y+j+2,2,2,Tone(Wood,-34));}
            return;
        }
        if(place is "royal" or "gardens"){
            Shade(x+9,y+3,5,h,.4);Shade(x+14,y+6,3,h,.2);
            Rect(x-1,y-1,10,h+1,Tone(Rim,-70));Rect(x,y,8,h-1,Tone(Rim,20));Rect(x,y,1,h-1,Tone(Rim,52));Rect(x+2,y,1,h-1,Tone(Rim,-4));Rect(x+5,y,1,h-1,Tone(Rim,34));Rect(x+7,y,1,h-1,Tone(Rim,-30));
            for(int j=26;j<h-8;j+=33)Rect(x,y+j,8,1,Tone(Rim,-34));
            return;
        }
        int long_=place is "barracks"?22:place is "armory"?36:0;
        var sprigs=new List<(int X,int Y,bool Left)>();
        while(y<bottom){
            int n=Math.Min(long_>0?long_:place is "homes"?7+R(6):place is "sewers"?6:11+R(12),bottom-y),j=long_>0 || place is "sewers"?0:R(3)-1,face=Tone(Rim,Patch(x,y,50,5)+R(3)*4-6);
            Shade(x+9,y+3,5,n,.4);Shade(x+14,y+6,3,n,.2);
            Rect(x+j-1,y-1,10-j,n+1,Tone(face,-68));
            Rect(x+j,y,8-j,n-1,Tone(face,14));Rect(x+j,y,8-j,1,Tone(face,46));Rect(x+j,y,1,n-1,Tone(face,40));Rect(x+7,y,1,n-1,Tone(face,-26));
            // Moss grows out of the joint below, never over a whole stone.
            if(place=="homes" && R(5)==0 && n>5)sprigs.Add((x+j+R(3),y+n-1,R(2)==0));
            if(place=="sewers" && R(5)==0)Rect(x+2,y+2,4,1,0x9cc0bc);
            if(place=="barracks" && n==22){Rect(x+2,y+n-4,4,7,Ink);Rect(x+3,y+n-3,2,5,0x7a7c8a);}
            y+=n;
        }
        foreach(var (u,v,left) in sprigs)Moss(u,v,left);
    }
    /// <summary>A sprig in two tones on top of a side wall. It leans over the edge that faces the street light.</summary>
    void Moss(int x,int y,bool left)
    {
        int leaf=Tone(Leaf,-10),lit=Tone(Leaf,dawn?34:20);
        Rect(x,y,5,1,Tone(Leaf,-30));Rect(x,y-1,6,1,leaf);Rect(x+1,y-2,4,1,leaf);Rect(x+2,y-3,2,1,leaf);
        Rect(x+1,y-2,2,1,lit);Rect(x+2,y-3,1,1,lit);Rect(x+4,y-1,1,1,lit);
        // Two threads hang down over the side.
        if(left){Rect(x-1,y-1,1,3,leaf);Rect(x-1,y-1,1,1,lit);}else{Rect(x+6,y-1,1,2,leaf);Rect(x+5,y,1,3,Tone(Leaf,-22));}
    }
    void Post(int x,int foot,int h)
    {
        int stone=Rim;
        c.CastBlock(x-6,foot,13,8,h/2+4,.36f);
        void Pier(int color){Rect(x-7,foot-h,15,h+1,Ink);Rect(x-6,foot-h,4,h,Tone(color,18));Rect(x-2,foot-h,5,h,Tone(color,-6));Rect(x+3,foot-h,4,h,Tone(color,-32));Rect(x-6,foot-3,13,3,Tone(color,-36));}
        switch(place){
            case "library":
                Pier(Wood);
                if(h>12){Rect(x-4,foot-h+4,9,h-10,Tone(Wood,-40));Rect(x-3,foot-h+5,7,h-12,Tone(Wood,-12));Rect(x-3,foot-h+5,1,h-12,Tone(Wood,-46));}
                Ledge(x-8,foot-h-4,17,Tone(Wood,10));
                // Three books, put away by nobody
                Rect(x-6,foot-h-8,13,4,Ink);Rect(x-5,foot-h-7,11,2,0x4b7480);Rect(x-5,foot-h-7,11,1,0x78a0a4);Rect(x+4,foot-h-7,2,2,0xd8c8a4);
                Rect(x-5,foot-h-12,12,5,Ink);Rect(x-4,foot-h-11,10,3,0x8c4348);Rect(x-4,foot-h-11,10,1,0xb8686a);Rect(x+4,foot-h-11,2,3,0xd8c8a4);
                Rect(x-6,foot-h-15,10,4,Ink);Rect(x-5,foot-h-14,8,2,0x8a6a46);Rect(x-5,foot-h-14,8,1,0xb8946a);
                break;
            case "sewers":
                Rect(x-6,foot-4,13,5,Ink);Rect(x-5,foot-4,11,3,Tone(stone,14));Rect(x-5,foot-4,11,1,Tone(stone,40));
                Rect(x-2,foot-h-7,5,h+4,Ink);Rect(x-1,foot-h-7,1,h+3,0x7d8790);Rect(x,foot-h-7,2,h+3,Iron);
                Rect(x-4,foot-h/2-3,9,4,Ink);Rect(x-3,foot-h/2-2,7,2,0x6a5a54);Rect(x-3,foot-h/2-2,3,1,0x9a8274);
                Disc(x,foot-h-9,4,4,Ink);Disc(x,foot-h-9,3,3,Iron);Disc(x-1,foot-h-10,1,1,0xa4aeb4);
                break;
            case "homes":
                Pier(stone);
                for(int j=4;j<h-3;j+=6){Rect(x-6,foot-j,13,1,Tone(stone,-52));Rect(x-3+j%4*2,foot-j-5,1,5,Tone(stone,-52));}
                Rect(x-8,foot-h-3,17,5,Ink);Rect(x-7,foot-h-2,15,3,Tone(stone,24));Rect(x-7,foot-h-2,15,1,Tone(stone,50));
                Bush(x,foot-h-5,6,4,0,false);
                break;
            case "market":
                Pier(Wood);Rect(x-6,foot-h/2,13,2,Tone(Wood,-40));Rect(x-4,foot-h/2-2,2,1,0x9a94a0);Rect(x+3,foot-h/2-2,2,1,0x7a7482);
                Rect(x-8,foot-h-4,17,6,Ink);Rect(x-7,foot-h-3,15,4,Tone(Wood,34));Rect(x-7,foot-h-3,15,1,Tone(Wood,66));Rect(x-7,foot-h,15,1,Tone(Wood,-8));
                break;
            case "barracks":
                Pier(stone);Rect(x-7,foot-h+5,15,4,Ink);Rect(x-6,foot-h+6,13,2,Iron);Rect(x-6,foot-h+6,5,1,0x8d8f9c);
                Rect(x-9,foot-h-3,19,5,Ink);Rect(x-8,foot-h-2,17,3,Iron);Rect(x-8,foot-h-2,17,1,0x8d8f9c);
                for(int j=0;j<8;j++){int w=j;Rect(x-w-1,foot-h-11+j,2*w+3,1,Ink);Rect(x-w,foot-h-11+j,2*w+1,1,Tone(Iron,-10));Rect(x-w,foot-h-11+j,w+1,1,Tone(Iron,34));}
                break;
            case "royal": case "gardens":
                Pier(stone);if(h>12){Rect(x-4,foot-h+4,9,h-10,Tone(stone,-34));Rect(x-3,foot-h+5,8,h-11,Tone(stone,-14));}
                Ledge(x-9,foot-h-4,19,Tone(stone,16));
                if(place=="royal"){Disc(x,foot-h-9,5,5,Ink);Disc(x,foot-h-9,4,4,Tone(stone,-4));Disc(x-1,foot-h-10,2,2,Tone(stone,54));Rect(x-3,foot-h-6,7,2,Tone(stone,-20));Rect(x,foot-h-15,1,2,Tone(stone,30));}
                else{
                    // An urn that still has something green in it
                    Bush(x,foot-h-14,6,4,x<410?0xf0b8c0:0xc65264,false);
                    for(int j=0;j<7;j++){int w=j<2?6:j<5?5-(j-2):3;Rect(x-w-1,foot-h-11+j,2*w+3,1,Ink);Rect(x-w,foot-h-11+j,2*w+1,1,Tone(stone,-8));Rect(x-w,foot-h-11+j,w,1,Tone(stone,34));}
                }
                break;
            case "armory":
                Pier(stone);
                Rect(x-9,foot-h-4,19,6,Ink);Rect(x-8,foot-h-3,17,4,Tone(stone,20));Rect(x-8,foot-h-3,17,1,Tone(stone,54));Rect(x-8,foot-h,17,1,Tone(stone,-20));
                if(h>12){
                    // Laurel, cut in the stone
                    for(int i=0;i<14;i++){double a=i*Math.Tau/14+.2;if(i==3)continue;int u=x+(int)Math.Round(4*Math.Cos(a)),v=foot-h/2+(int)Math.Round(5*Math.Sin(a));Rect(u,v,2,2,Tone(stone,-44));Rect(u,v,1,1,Tone(stone,i>6?44:18));}
                }
                break;
            default:
                Pier(stone);Ledge(x-8,foot-h-4,17,Tone(stone,14));
                Disc(x,foot-h-9,5,5,Ink);Disc(x,foot-h-9,4,4,Tone(stone,-6));Disc(x-1,foot-h-10,2,2,Tone(stone,50));
                break;
        }
    }

    void Lamp(int x,int y)
    {
        c.Contact(x,y,7,3);
        for(int i=0;i<26;i++)Shade(x+2+i,y+i/2,i>20?7:2,1,.3);
        void Stem(int color,int half,int top){Rect(x-half-1,y-top,2*half+3,top-1,Ink);Rect(x-half,y-top,Math.Max(1,half),top-2,Tone(color,30));Rect(x-half+Math.Max(1,half),y-top,half+1,top-2,Tone(color,-26));}
        // The lantern itself: three panes, and the flame behind the middle one
        void Panes(int frameColor)
        {
            Rect(x-7,y-52,15,17,Ink);
            for(int j=-1;j<2;j++){Rect(x+j*4-1,y-50,3,13,dark?0x3a3a4e:j==0?0xfff0ab:0xf9a549);Rect(x+j*4-1,y-50,3,3,dark?0x55566c:0xe07a35);}
            Rect(x-8,y-36,17,2,frameColor);Rect(x-8,y-36,8,1,Tone(frameColor,46));
        }
        void Hat(int color,int wide,int rows)
        {
            for(int j=0;j<rows;j++){int w=wide*(j+1)/rows;Rect(x-w-1,y-52-rows+j,2*w+3,1,Ink);Rect(x-w,y-52-rows+j,2*w+1,1,Tone(color,-14));Rect(x-w,y-52-rows+j,Math.Max(1,w),1,Tone(color,30));}
            Rect(x-wide-1,y-52,2*wide+3,1,Ink);
        }
        switch(place){
            case "homes": case "market":
                Disc(x,y-1,4,2,Ink);Stem(Wood,1,36);Rect(x-5,y-34,11,1,Ink);
                Line(x-5,y-31,x-2,y-26,Tone(Wood,-30),2);Line(x+5,y-31,x+2,y-26,Tone(Wood,-30),2);
                Panes(Wood);Hat(place=="homes"?0x5c4a5c:0x7a4c3c,9,7);
                break;
            case "sewers":
                Rect(x-5,y-4,11,5,Ink);Rect(x-4,y-3,9,3,Tone(Iron,12));Rect(x-4,y-3,9,1,0x8d949c);Stem(Iron,1,36);
                Panes(Iron);
                // A hood of iron keeps the drops off.
                for(int j=0;j<8;j++){int w=(int)(10*Math.Sqrt(1-(7-j)*(7-j)/64.0));Rect(x-w-1,y-59+j,2*w+3,1,Ink);Rect(x-w,y-59+j,2*w+1,1,Tone(Iron,-12));Rect(x-w,y-59+j,w,1,Tone(Iron,22));}
                Rect(x-10,y-52,21,2,Ink);Rect(x-10,y-52,9,1,0x8d949c);
                break;
            case "barracks": case "walls":
                Disc(x,y-1,5,2,Ink);Rect(x-4,y-3,9,2,Iron);Stem(Iron,1,36);Rect(x-3,y-20,7,3,Ink);Rect(x-2,y-19,5,1,0x8d8f9c);
                Panes(Iron);foreach(int b in new[]{-46,-41})Rect(x-7,y+b,15,1,Ink);
                Hat(Iron,8,8);Rect(x,y-64,1,5,Ink);
                break;
            case "royal": case "gardens":
                Rect(x-6,y-4,13,5,Ink);Rect(x-5,y-3,11,3,Tone(Rim,18));Rect(x-5,y-3,11,1,Tone(Rim,50));
                Stem(0x5a6470,1,36);foreach(int b in new[]{-10,-22}){Rect(x-3,y+b,7,3,Ink);Rect(x-2,y+b,5,1,0xa4acb0);}
                foreach(int s in new[]{-1,1}){Rect(x+s*4,y-34,2,3,0x5a6470);Rect(x+s*6,y-37,2,4,0x5a6470);}
                Panes(0x6c7680);
                foreach(int s in new[]{-1,1}){Rect(x+s*8,y-48,1,9,Ink);}
                Hat(0x6c7680,8,5);Rect(x-2,y-61,5,4,Ink);Rect(x-1,y-60,3,2,Brass);Rect(x-1,y-60,1,1,Gold);
                break;
            case "armory":
                Rect(x-7,y-5,15,6,Ink);Rect(x-6,y-4,13,4,Tone(Rim,10));Rect(x-6,y-4,13,1,Tone(Rim,44));Stem(Rim,3,36);
                Panes(Rim);Hat(Rim,10,5);Rect(x-2,y-60,5,4,Ink);Rect(x-1,y-59,3,3,Tone(Rim,14));
                break;
            default:
                Disc(x,y-1,5,2,Ink);Rect(x-2,y-39,5,38,Ink);Rect(x-1,y-37,1,35,Tone(Brass,26));Rect(x,y-37,2,35,Tone(Brass,-30));
                Panes(Brass);Hat(Brass,7,8);Rect(x-1,y-60,3,2,Gold);
                break;
        }
        if(dark)return;
        Stirs(Stir.Lamp,x,y-37);
        Glow(x,y-44,40,36,0xffa040,dawn?.3:.85,(u,v)=>u>=x-5 && u<=x+5 && v>=y-50 && v<y-37);
        Glow(x+4,y+2,58,25,0xff9a3c,dawn?.18:.8);
    }

    /// <summary>Somebody carried a table out here. It stands on one low course of stone, not in the wall.</summary>
    void Dais(int x,int y,int half)
    {
        int left=x-half-9,right=x+half+9,top=y-27,foot=y+17;
        // Where a table reaches into the crossing, the stone stops at the wall and people can pass.
        int beyond=Math.Max(0,right-271);
        if(beyond>0)right=271;
        int face=Tone(Rim,-2),w=right-left;
        c.CastBlock(left,foot+5,w,foot-top,5,.36f);
        Rect(left-1,top-1,w+2,foot-top+7,Ink);
        Slabs(left,top,w,foot-top,face,11);
        Rect(left,top,w,1,Tone(face,30));Rect(left,top,1,foot-top,Tone(face,34));Rect(right-1,top+1,1,foot-top-1,Tone(face,-22));
        Rect(left,foot-1,w,1,Tone(face,40));Rect(left,foot,w,5,Tone(face,-26));Rect(left,foot+4,w,1,Tone(face,-46));
        for(int i=left+9+R(9);i<right-4;i+=17+R(9)){Rect(i,foot,1,4,Tone(face,-50));Rect(i+1,foot,1,3,Tone(face,-10));}
        if(beyond>0){
            // Only the front strip goes on, behind the wall.
            int start=356;
            Rect(271,start-1,beyond+1,foot-start+7,Ink);Slabs(271,start,beyond,foot-start,face,11);
            Rect(271,start,beyond,1,Tone(face,30));Rect(271,foot-1,beyond,1,Tone(face,40));Rect(271,foot,beyond,5,Tone(face,-26));Rect(271,foot+4,beyond,1,Tone(face,-46));
            Rect(270+beyond,start+1,1,foot-start-1,Tone(face,-22));Shade(271,start,beyond,3,.4);
            for(int i=280;i<268+beyond;i+=19)Rect(i,foot,1,4,Tone(face,-50));
        }
        // The wall ends against it with one dressed stone on each side.
        foreach(int u in beyond==0?new[]{left-8,right+1}:new[]{left-8}){
            Rect(u-1,top-15,10,17,Ink);Rect(u,top-14,8,6,Tone(face,24));Rect(u,top-14,8,1,Tone(face,54));Rect(u,top-8,8,9,Tone(face,-12));Rect(u,top-8,2,9,Tone(face,10));Rect(u,top-1,8,2,Tone(face,-38));
        }
        // Shade under the cloth and under each chair
        int reach=beyond>0?270+beyond:x+half+6;
        Shade(x-half+1,Math.Max(y-3,beyond>0?y:0),reach-x+half-3,6,.36);Shade(x-half+4,y+6,reach-x+half-6,3,.2);
        for(int u=x-half+20;u<x+half;u+=34)foreach(int v in new[]{y-19,y+9})if(u<262 || v>y)c.Contact(u+2,v,10,3,.4f);
    }
}
