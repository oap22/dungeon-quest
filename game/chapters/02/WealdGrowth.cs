using System;

// What Old Hollow did to the Weald: great roots along every road and the houses they broke.
internal sealed partial class RiverPaint
{
    int RootBark=>relieved||dawn?0x75675a:blight?0x4a2c50:0x46303a;
    /// <summary>A thick root lies along a curve, wide at the start and thin at the end. Joined is the first part that has grown into a larger root and has no outline there.</summary>
    void GreatRoot(int x0,int y0,int x1,int y1,int bend,int thick,bool thorns=true,float joined=0)
    {
        float dx=x1-x0,dy=y1-y0,far=MathF.Max(1,MathF.Sqrt(dx*dx+dy*dy));
        int steps=(int)(far*1.5f);
        (int X,int Y,int R) At(int i)
        {
            float t=i/(float)steps,hump=MathF.Sin(t*MathF.PI)*bend+MathF.Sin(t*9+x0)*thick*.35f;
            return((int)(x0+dx*t-dy/far*hump),(int)(y0+dy*t+dx/far*hump),Math.Max(1,(int)MathF.Round(thick*(1-t*.82f))));
        }
        // Across the root, from the lit side at -1 to the dark side at 1.
        (int X,int Y) Side(int i,float across)
        {
            var (x,y,r)=At(i);var a=At(Math.Max(0,i-3));var b=At(Math.Min(steps,i+3));
            float u=b.Y-a.Y,v=a.X-b.X,n=MathF.Max(1,MathF.Sqrt(u*u+v*v));
            if(u+v*1.2f<0){u=-u;v=-v;}
            return(x+(int)MathF.Round(u/n*r*across),y+(int)MathF.Round(v/n*r*across));
        }
        int c=RootBark,rim=(int)(steps*joined);
        shade++;
        for(int i=rim;i<=steps;i++){var(x,y,r)=At(i);Shadow(x+2+r/4,y+2+r/3,r+1,r+1);}
        for(int i=rim;i<=steps;i++){var(x,y,r)=At(i);Disc(x,y,r+1,r+1,Ink);}
        for(int i=0;i<=steps;i++){var(x,y,r)=At(i);Disc(x,y,r,r,Shade(c,-40));}
        for(int i=0;i<=steps;i++){
            var(_,_,r)=At(i);
            if(r<2)continue;
            var (x,y)=Side(i,-.2f);
            Disc(x,y,Math.Max(1,r*3/4),Math.Max(1,r*3/4),Shade(c,-8));
        }
        for(int i=0;i<=steps;i++){
            var(_,_,r)=At(i);
            if(r<4)continue;
            var (x,y)=Side(i,-.42f);
            Disc(x,y,Math.Max(1,r/3),Math.Max(1,r/3),Shade(c,12));
        }
        for(int i=0;i<=steps;i++){
            var(_,_,r)=At(i);
            // The strip of light breaks where the bark folds. Splits run along the root.
            if(r>1 && i%23<16){var (x,y)=Side(i,-.7f);Rect(x,y,r>6?2:1,1,Shade(c,42));}
            if(r>3 && (i+9)%31<22){var (x,y)=Side(i,.02f+.12f*MathF.Sin(i*.11f));Rect(x,y,1,1,Shade(c,-56));}
            if(r>5 && i%27<15){var (x,y)=Side(i,.48f);Rect(x,y,1,1,Shade(c,-72));}
            if(r>7 && (i+4)%37<13){var (x,y)=Side(i,-.4f);Rect(x,y,1,1,Shade(c,-28));}
        }
        for(int i=6;thorns && i<steps-4;i+=11){
            var(x,y,r)=At(i);
            if(relieved||dawn){
                // Dead wood carries moss and new flowers.
                if(i%2==0){Disc(x,y-r,3,2,0x5f8a4a);Rect(x-1,y-r-2,2,2,new[]{0xf0d072,0xe59aa8,0xe8e6d8}[i%3]);}
                continue;
            }
            int s=i%2==0?-1:1;
            Rect(x,y+s*(r+1)-1,2,3,Ink);Rect(x,y+s*(r+2)-1,1,2,0xb08a94);
        }
    }
    /// <summary>Where a great root comes up: broken ground and a spread foot. Draw it before the root. Way points along the root.</summary>
    void RootFoot(int x,int y,int thick,int wayX,int wayY,int ground,bool slabs)
    {
        // A torn hole, darkest under the root.
        for(int j=-thick;j<=thick;j++)for(int i=-thick-7;i<=thick+7;i++){
            float d=i*i/(float)((thick+6)*(thick+6))+j*j/(float)((thick-2)*(thick-2))+.3f*Lattice((x+i)/4,(y+j)/3);
            if(d<1)Rect(x+i,y+j,1,1,d>.8f?Shade(ground,-52):Shade(0x2b2024,j<0?-20:0));
        }
        // Lifted pieces lean away from it.
        for(int i=0;i<(slabs?7:10);i++){
            double a=i*Math.Tau/(slabs?7:10)+.3;
            if(Math.Cos(a)*wayX+Math.Sin(a)*wayY>.75)continue;
            int u=x+(int)(Math.Cos(a)*(thick+5)),v=y+(int)(Math.Sin(a)*(thick-1)),w=slabs?7+i%3*2:4+i%3,h=slabs?4:3;
            int t=slabs?Shade(ground,8):Shade(0x5a4638,i%3*7-6);
            Dusk(u-w/2+2,v+1,w+1,h,.5);
            Rect(u-w/2-1,v-h,w+2,h+2,Shade(t,-78));Rect(u-w/2,v-h+1,w,h,Shade(t,-22));Rect(u-w/2,v-h+1,w,h-2,t);Rect(u-w/2,v-h+1,w-1,1,Shade(t,30));
        }
        // Side roots hold the ground.
        foreach(float turn in new[]{2.2f,-2.2f,2.9f,-1.3f}){
            float co=MathF.Cos(turn),si=MathF.Sin(turn),u=wayX*co-wayY*si,v=wayX*si+wayY*co;
            int length=thick+3+(turn>2.5f?3:0),px=x,py=y;
            for(int k=1;k<=length;k++){
                int a=x+(int)(u*k),b=y+(int)(v*k*.7f+k*k*.02f),w=Math.Max(1,(length-k)*(thick/2)/length);
                Dusk(a+1,b+w,w+2,2,.2);Disc(a,b,w+1,w+1,Ink);
            }
            for(int k=1;k<=length;k++){
                int a=x+(int)(u*k),b=y+(int)(v*k*.7f+k*k*.02f),w=Math.Max(1,(length-k)*(thick/2)/length);
                Disc(a,b,w,w,Shade(RootBark,-26));Rect(a-w/2-1,b-w+1,Math.Max(1,w),1,Shade(RootBark,16));
            }
        }
    }
    /// <summary>The foot of a very thick root. It grows wider over the last part and parts into three that hold the ground. Draw it after the root.</summary>
    void RootSpread(int x,int y,int thick,int d)
    {
        // Lifted earth, darkest at the lower right.
        for(int j=-6;j<=26;j++)for(int i=-34;i<=36;i++){
            float u=i/35f,v=(j-9)/16f,n=u*u+v*v+.3f*Lattice((x+i)/4,(y+j)/3);
            if(n<1)Rect(x+i,y+j,1,1,n>.82f?0x4a4034:i+j*2>26?0x211b22:0x352c2a);
        }
        for(int i=0;i<9;i++){
            int a=x-30+i*8+Next(4),b=y+16+(i*5+3)%9-Math.Abs(i-4),w=5+i%3*2;
            Dusk(a+2,b+1,w+1,3,.5);Rect(a-1,b-4,w+2,5,0x221b1e);Rect(a,b-3,w,3,0x4f4238);Rect(a,b-3,w-1,1,0x77684f);
        }
        int near=thick*7/10;
        // The trunk swells, then the two outer roots leave it, and the middle one lies in front.
        for(int k=0;k<24;k++){
            int half=thick+k*k*(thick*2/5+1)/576;var c=RootBark;
            int mid=x-d*(24-k)/9;
            Rect(mid-half-1,y-22+k,2*half+3,1,Ink);
            Rect(mid-half,y-22+k,2*half+1,1,Shade(c,-8));Rect(mid-half+2,y-22+k,half*2/3,1,Shade(c,12));Rect(mid+half/2,y-22+k,half/2+1,1,Shade(c,-40));
            if(k%7<5)Rect(mid-half+3,y-22+k,2,1,Shade(c,42));
            if(k%9<6){Rect(mid-half/4+k/8,y-22+k,1,1,Shade(c,-56));Rect(mid+half/3,y-22+k,1,1,Shade(c,-72));}
        }
        GreatRoot(x-near,y-9,x-29,y+13,-4,near,true,.3f);
        GreatRoot(x+near,y-9,x+31,y+11,5,near,true,.3f);
        GreatRoot(x,y-8,x-d*5,y+23,-3*d,near+1,true,.36f);
    }
    // Roots push out of the forest towards the road. There are more of them closer to the temple.
    void Overgrowth(string area)
    {
        var (count,thick)=area switch{"mossroad"=>(7,3),"elderhollow"=>(6,3),"deepwood"=>(20,5),"grove"=>(26,7),_=>(0,0)};
        if(relieved||dawn)count/=3;
        for(int i=0,tries=0;i<count && tries<4000;tries++){
            int x=20+Next(width-40),y=24+Next(height-40);
            if(Edge(x,y) is >-20 or <-46 || Kept(area,x,y,8))continue;
            float gx=Edge(x+7,y)-Edge(x-7,y),gy=Edge(x,y+7)-Edge(x,y-7),g=MathF.Sqrt(gx*gx+gy*gy);
            if(g<2)continue;
            // Lean along the road, so the tip only touches its border.
            int side=Next(2)*2-1,run=22+Next(16)+thick*4;
            float ux=gx/g*.75f-gy/g*side*.8f,uy=gy/g*.75f+gx/g*side*.8f;
            int a=x+(int)(ux*run),b=y+(int)(uy*run);
            if(Edge(a,b) is >7 or <-14 || Kept(area,a,b,4) || Edge((x+a)/2,(y+b)/2)>3)continue;
            // It does not pass behind the rune stones.
            if(area=="grove" && (Kept(area,(x+a)/2,(y+b)/2,14) || Kept(area,x,y,16) || Kept(area,a,b,12)))continue;
            int w=Math.Max(2,thick-1+Next(3)),bend=(Next(2)*2-1)*(5+Next(8));
            Stand(Math.Max(y,b)+2,()=>GreatRoot(x,y,a,b,bend,w));
            i++;
        }
    }
    /// <summary>A cottage that a root came up through. Its front wall stands at y. Side -1 breaks the left half of the roof.</summary>
    void Ruin(int x,int y,bool mending,int side=1)
    {
        const int half=48;
        Slant(x-half,y,half*2,24,34);
        Masonry(x-half,y-9,half*2,9,0x5f5860,8);
        Rect(x-half,y-50,half*2,42,Ink);
        for(int i=0;i<half*2-2;i+=8)
        {
            // Boards are missing where the root pushed them out.
            int a=x-half+1+i,near=Math.Abs(a+4-(x+side*20)),cut=near<16?20-near/2+Next(6):0,c=Shade(0x744a36,Next(17)-8);
            Rect(a,y-49+cut,7,40-cut,c);Rect(a,y-49+cut,1,40-cut,Shade(c,26));Rect(a+6,y-49+cut,1,40-cut,Shade(c,-30));
            if(cut>0)Rect(a+2,y-52+cut,2,4,c);
        }
        int door=x-side*8;
        Rect(door-10,y-40,20,40,Ink);Rect(door-8,y-38,16,38,0x1c1520);
        // The door hangs from one hinge.
        for(int j=0;j<34;j++)Rect(door-12+j/6,y-36+j,9,1,j%9==0?0x4a2f2a:0x8a5a3e);
        Window(x-side*34-7,y-37,15,15,mending);
        Beam(x-half-1,y-50,5,42,0x573835);Beam(x+half-4,y-50,5,42,0x573835);
        Shakes(x-half-8,y-56,half*2+16,7,5,0x5b4238);
        Shakes(x-half-8,y-56,half*2+16,2,5,0x4b5842);
        // The hole in the roof, with rafters across the dark.
        int hx=x+side*20;
        for(int j=-24;j<=22;j++){
            int w=(int)(19*Math.Sqrt(Math.Max(0,1-j*j/600.0)))+(j*7%5+5)%5-2;
            Rect(hx-w-1,y-76+j,2*w+2,1,0x3a2620);Rect(hx-w+1,y-76+j,Math.Max(0,2*w-2),1,0x15101a);
        }
        foreach(int a in new[]{-11,0,11}){Line(hx+a-3,y-58,hx+a+2,y-88+Math.Abs(a)/2,Ink,4);Line(hx+a-3,y-58,hx+a+2,y-88+Math.Abs(a)/2,0x7d5038,2);}
        Masonry(x-side*30-7,y-122,14,26,0x5a505a,7);Rect(x-side*30-9,y-124,18,4,Ink);Rect(x-side*30-8,y-123,16,2,0x857a80);
        for(int i=0;i<7;i++){int a=hx-22+Next(44),b=y+2-Next(6);Rect(a-1,b-3,9,4,Ink);Rect(a,b-2,7,2,Shade(0x6a463c,Next(30)-10));}
        if(mending){
            // Neighbours have stacked new boards against the wall. The root is dry and split.
            for(int i=0;i<4;i++){Rect(hx-8+i*6,y-36+i,5,35-i,Ink);Rect(hx-7+i*6,y-35+i,3,33-i,0xc08f5c);}
            GreatRoot(hx,y-60,hx+side*10,y-100,side*4,5);
        }else{
            GreatRoot(hx-side*2,y-2,hx+side*17,y-122,side*-17,11);
            GreatRoot(hx-side*4,y-60,hx-side*34,y-98,side*9,6);
            GreatRoot(hx,y-4,hx+side*48,y+2,side*-6,7);
            Mushrooms(hx+side*24,y-1);
        }
        Fern(x-half-8,y+1,13);Fern(x+half+7,y+1,12);
    }
    // The temple door at the head of the Silent Grove, held in the roots of the old tree.
    void TempleFront()
    {
        Rect(330,0,160,40,Ink);
        Masonry(331,0,158,38,0x5d6f66,12);
        Rect(331,30,158,9,Ink);Rect(332,31,156,6,0x7f8f80);Rect(332,31,156,1,0xc0cbb0);
        Rect(362,0,96,30,0x0c0c14);
        for(int i=0;i<4;i++){Rect(362,30+i*9,96,9,Shade(0x55645c,i*7-20));Rect(362,30+i*9,96,1,Shade(0x55645c,i*7+14));Rect(362,38+i*9,96,1,Ink);}
        foreach(int d in new[]{-1,1}){
            int x=410+d*63;
            Disc(x,17,9,9,Ink);Disc(x,17,8,8,0x8fa08c);Disc(x,17,6,6,0x3c4d47);
            int glow=relieved||dawn?0xf0d072:blight?0xc07ad0:0x7fe0b4;
            Rect(x-1,12,2,11,glow);Rect(x-4,14,8,2,glow);Rect(x-3,18,2,2,glow);Rect(x+2,18,2,2,glow);
            Wash(x,17,20,18,glow,.3);
        }
        if(relieved||dawn){Ivy(340,34,20);Ivy(470,34,24);return;}
        foreach(int d in new[]{-1,1}){
            // Each root has a foot in the forest floor. The temple stands in their grip.
            RootFoot(410+d*118,196,9,-d,-1,0x46624a,false);
            RootFoot(410+d*200,238,7,-d,-1,0x46624a,false);RootFoot(410+d*170,352,8,-d,0,0x46624a,false);
            GreatRoot(410+d*150,150,410+d*56,22,d*24,12);
            GreatRoot(410+d*118,196,410+d*62,96,d*-18,9);
            GreatRoot(410+d*96,12,410+d*30,33,d*7,7);
            GreatRoot(410+d*200,238,410+d*168,180,d*7,7);
            GreatRoot(410+d*170,352,410+d*104,346,d*-8,8);
            RootSpread(410+d*150,146,12,d);
            // Ferns and mushrooms have taken one side of it.
            Fern(410+d*150+21,166,12);Fern(410+d*150+32,162,10);Mushrooms(410+d*150+19,168);
        }
        Wash(410,16,60,30,0x7ce0b8,.25);
    }
}
