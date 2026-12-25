using System;

// What hangs on the back walls. Each hall has its own things, all of them against the wall.
internal partial class Stonework
{
    /// <summary>Swords of ash wood on pegs. Years of blows have eaten the edges.</summary>
    void PracticeBlades(int x)
    {
        Shade(x-18,-29,40,30,.22);
        Rect(x-20,-37,41,6,Ink);Rect(x-19,-36,39,4,Wood);Rect(x-19,-36,39,1,Tone(Wood,48));Rect(x-19,-33,39,1,Tone(Wood,-26));
        for(int k=0;k<4;k++){
            int u=x-15+k*10,h=k==2?17:29,ash=k%2==0?0xa58a62:0x8f7250;
            Rect(u-2,-33,5,9,Ink);Rect(u-1,-32,3,7,Tone(Wood,k%2*14-8));
            Rect(u-4,-25,9,4,Ink);Rect(u-3,-24,7,2,Tone(Wood,30));
            Rect(u-2,-22,5,h-3,Ink);Rect(u-1,-22,3,h-4,ash);Rect(u-1,-22,1,h-4,Tone(ash,30));Rect(u+1,-22,1,h-4,Tone(ash,-26));
            for(int n=0;n<3;n++){int v=-19+R(Math.Max(1,h-9));Rect(R(2)==0?u-2:u+1,v,2,2,Ink);}
            // One has snapped.
            if(h<20){Rect(u-1,-22+h-5,1,2,Tone(ash,42));Rect(u+1,-22+h-6,1,4,ash);}
        }
    }
    void SplitShield(int x,int hue)
    {
        Shield(x,-17,17,hue);
        int back=Tone(face,-22),v=-35;
        for(int u=x+5;v<1;v++){
            u+=v%5 is 0 or 1?-1:v%5==3?1:0;
            int gap=v<-17?1+(-17-v)/5:1;
            Rect(u-1,v,gap+3,1,Ink);Rect(u,v,gap,1,back);Rect(u-2,v,1,1,0xd2a878);
        }
    }
    /// <summary>A helm on a stone bracket. Their owners kept watch here for one night each.</summary>
    void Helm(int x,int kind)
    {
        Rect(x-11,-7,23,4,Ink);Rect(x-10,-6,21,2,Tone(face,34));for(int j=0;j<7;j++)Rect(x-7+j,-3+j,15-2*j,1,Tone(face,j<2?-18:4-j*4));
        Shade(x+6,-24,9,17,.3);
        int steel=kind%3==1?0x857a74:0x77788a;
        Disc(x,-19,9,11,Ink);Disc(x,-19,8,10,Tone(steel,-22));Disc(x-1,-20,7,9,steel);Disc(x-3,-23,4,5,Tone(steel,30));Rect(x-5,-27,3,2,Tone(steel,66));
        Rect(x-8,-9,17,3,Ink);Rect(x-7,-9,15,2,Tone(steel,-10));Rect(x-7,-9,7,1,Tone(steel,30));
        Rect(x-7,-20,14,3,Ink);
        if(kind%4==0){Rect(x-1,-30,3,23,Tone(steel,-34));Rect(x-1,-30,1,23,Tone(steel,40));}
        else if(kind%4==1){for(int j=0;j<4;j++)Rect(x-5+j*3,-15,1,3,Ink);Rect(x-1,-20,2,12,Tone(steel,-34));}
        else if(kind%4==2){for(int i=0;i<9;i++)Rect(x-5+i,-31-(i<5?i/2:(8-i)/2),1,5,Tone(Wine,i<4?20:-14));}
        else{Rect(x-2,-17,5,10,Ink);Rect(x-8,-25,2,8,Tone(steel,44));}
    }
    void Votives(int x)
    {
        Rect(x-20,-9,41,6,Ink);Rect(x-19,-8,39,3,Tone(face,32));Rect(x-19,-8,39,1,Tone(face,56));Rect(x-19,-5,39,1,Tone(face,-26));
        foreach(int d in new[]{-13,11}){Rect(x+d,-3,4,6,Ink);Rect(x+d,-3,3,5,Tone(face,2));}
        for(int k=0;k<6;k++){
            int u=x-16+k*6,h=new[]{9,5,12,7,10,4}[k];
            Rect(u-1,-9-h,5,h+1,Ink);Rect(u,-8-h,3,h,0xd9cdb4);Rect(u,-8-h,1,h,0xf4ead2);Rect(u+2,-6-h,1,3,0xb09a86);
            if(dark || k==5)continue;
            Rect(u,-12-h,2,3,0xf39a3c);Rect(u,-11-h,1,2,0xfff0b0);
        }
        if(!dark)Glow(x,-16,34,24,0xffa850,dawn?.2:.5);
    }
    /// <summary>A knight in stone, in a niche of his own between the windows.</summary>
    void Effigy(int x,int kind)
    {
        for(int i=-13;i<=13;i++){
            int top=-41+(int)(i*i/14.0);
            Rect(x+i,top-2,1,2,Tone(face,i<3?40:12));Rect(x+i,top,1,6-top,Tone(face,-52+(i>5?12:0)));
        }
        Rect(x-15,-28,2,32,Tone(face,30));Rect(x+14,-28,2,32,Tone(face,-26));
        Rect(x-12,0,25,7,Ink);Rect(x-11,1,23,3,Tone(Stone,34));Rect(x-11,4,23,2,Tone(Stone,-18));
        int[] fold={-6,30,14,-12,20,-6,-28,-40};
        for(int j=0;j<24;j++){
            int w=5+j/6;
            Rect(x-w-1,-23+j,2*w+3,1,Ink);
            for(int i=-w;i<=w;i++)Rect(x+i,-23+j,1,1,Tone(Stone,fold[Math.Min(7,(i+w)*8/(2*w+1))]));
        }
        Disc(x-6,-22,3,3,Ink);Disc(x-6,-22,2,2,Tone(Stone,40));Disc(x+6,-22,3,3,Ink);Disc(x+6,-22,2,2,Tone(Stone,-20));
        Disc(x,-29,5,6,Ink);Disc(x,-29,4,5,Tone(Stone,-6));Disc(x-1,-31,2,3,Tone(Stone,40));Rect(x-3,-30,7,2,Ink);
        if(kind%2==0){Rect(x-1,-19,3,20,Ink);Rect(x-1,-19,1,19,Tone(Stone,60));Rect(x,-19,1,19,Tone(Stone,6));Rect(x-5,-18,11,2,Tone(Stone,30));Rect(x-5,-16,11,1,Ink);}
        else for(int j=0;j<15;j++){int w=j<8?5:5-(j-7)*5/8;Rect(x-w-3,-14+j,2*w+3,1,Ink);Rect(x-w-2,-14+j,2*w+1,1,Tone(Stone,j==0?56:8));Rect(x-w-2,-14+j,Math.Max(1,w),1,Tone(Stone,28));}
    }
    /// <summary>One long rack. Some hooks have been empty for a long time.</summary>
    void WallRack(int x,int w,int gaps)
    {
        Rect(x,-38,w,46,Tone(face,-30));Rect(x,-38,w,2,Tone(face,-50));
        void Rail(int y){Rect(x-2,y-1,w+4,7,Ink);Rect(x-1,y,w+2,5,Wood);Rect(x-1,y,w+2,1,Tone(Wood,50));Rect(x-1,y+3,w+2,2,Tone(Wood,-24));}
        Rail(2);
        for(int k=0;k*13+8<w;k++){
            int u=x+7+k*13,kind=(k*5+gaps)%4;
            if(k%7==gaps || (k+gaps)%9==5){Rect(u-1,-26,3,4,Ink);Rect(u-1,-26,2,2,Brass);continue;}
            Shade(u+3,-30,3,32,.3);
            if(kind<2){
                Rect(u-1,-24,4,27,Ink);Rect(u,-24,2,27,Tone(Wood,18));Rect(u,-24,1,27,Tone(Wood,46));
                for(int j=0;j<13;j++){int half=j<7?j/2:(13-j)/2;if(kind==1 && j>4)half=2;Rect(u-half-1,-38+j,2*half+4,1,Ink);Rect(u-half,-38+j,half+1,1,Tone(Silver,44));Rect(u+1,-38+j,half+1,1,Tone(Silver,-18));}
                if(kind==1){Rect(u+2,-32,6,10,Ink);Rect(u+3,-31,4,8,Silver);Rect(u+3,-31,1,8,Tone(Silver,46));}
            }else if(kind==2){
                Rect(u-2,-37,5,8,Ink);Rect(u-1,-36,2,6,Tone(Wood,24));Rect(u-5,-30,11,4,Ink);Rect(u-4,-29,9,2,Tone(Brass,-6));
                Rect(u-2,-27,5,30,Ink);Rect(u-1,-27,1,29,Tone(Silver,48));Rect(u,-27,2,29,Tone(Silver,-22));
            }else{
                Rect(u-1,-34,4,37,Ink);Rect(u,-34,2,37,Tone(Wood,4));Rect(u,-34,1,37,Tone(Wood,34));
                for(int i=0;i<5;i++){Disc(u+1,-33+i,3,3,Ink);}
                Disc(u+1,-31,4,4,Ink);Disc(u+1,-31,3,3,Slate);Disc(u,-32,1,1,0xb0b2bc);
            }
        }
        Rail(-22);
    }
    /// <summary>Two shelves of glass. What is left in it has settled.</summary>
    void Glassware(int x,int seed)
    {
        Rect(x-28,-39,56,46,Ink);Rect(x-27,-38,54,44,Tone(face,-44));Rect(x-27,-38,54,2,Tone(face,-60));
        Rect(x-28,-39,2,46,Tone(Wood,26));Rect(x+26,-39,2,46,Tone(Wood,-26));
        int[] dregs={0x4f8d84,0x7a5a94,0x9a6448,0x5a7a9a};
        foreach(int foot in new[]{-18,3}){
            Rect(x-28,foot,56,5,Ink);Rect(x-27,foot,54,3,Wood);Rect(x-27,foot,54,1,Tone(Wood,46));
            for(int k=0;k<5;k++){
                int u=x-21+k*10+R(3),kind=(k*3+seed+foot)&3,hue=dregs[(k+seed+(foot<0?1:0))&3];
                if((k+seed)%6==4)continue;
                int glass=dawn?0xc8d0c0:0x7f93a8;
                if(kind==0){
                    // A round flask with a long neck
                    Rect(u-1,foot-15,3,7,Tone(glass,-34));Rect(u-1,foot-15,1,7,glass);Disc(u,foot-5,5,4,Tone(glass,-44));Disc(u,foot-5,4,3,Tone(glass,-22));Rect(u-3,foot-5,7,2,hue);Rect(u-2,foot-3,5,1,Tone(hue,-20));Rect(u-3,foot-7,2,2,Tone(glass,50));
                }else if(kind==1){
                    Rect(u-3,foot-13,7,13,Tone(glass,-40));Rect(u-2,foot-12,5,12,Tone(glass,-20));Rect(u-2,foot-6,5,6,hue);Rect(u-2,foot-12,1,11,Tone(glass,44));Rect(u-4,foot-14,9,2,Tone(glass,14));
                }else if(kind==2){
                    for(int j=0;j<11;j++){int w=1+j*4/10;Rect(u-w-1,foot-11+j,2*w+3,1,Tone(glass,-42));Rect(u-w,foot-11+j,2*w+1,1,j>6?hue:Tone(glass,-18));Rect(u-w,foot-11+j,1,1,Tone(glass,40));}
                    Rect(u-1,foot-14,3,3,Tone(glass,-10));
                }else{Rect(u-3,foot-7,8,7,Ink);Rect(u-2,foot-6,6,6,0x8a7460);Rect(u-2,foot-6,6,1,0xc0a888);Rect(u-1,foot-9,4,2,0x5a4a44);}
            }
        }
    }
    /// <summary>Small drawers from the floor to the top of the wall. One stands open.</summary>
    void Drawers(int x,int open)
    {
        Rect(x-10,-39,21,50,Ink);
        for(int k=0;k<6;k++){
            int y=-38+k*8,tone=k==open?16:k%2*4-6;
            Rect(x-9,y,19,7,Tone(face,tone));Rect(x-9,y,19,1,Tone(face,tone+22));Rect(x-9,y+6,19,1,Tone(face,tone-26));
            Rect(x-1,y+3,3,2,Ink);Rect(x-1,y+2,2,1,Tone(Brass,20));
            if(k==open){Rect(x-9,y,19,3,Ink);Rect(x-7,y+1,15,2,0x0f1120);Rect(x-10,y+7,21,2,Ink);Shade(x-8,y+9,20,2,.4);}
        }
    }
    /// <summary>Plaster fields under a gilt rail. The guests hang in front of them.</summary>
    void Panels(int a)
    {
        int plaster=Tone(face,-8),gilt=Tone(Brass,-14);
        Rect(a+2,-37,196,41,plaster);
        for(int i=a+2;i<a+198;i+=14)for(int j=-37;j<4;j+=8)Rect(i,j,14,8,Tone(plaster,Patch(i,j,30,3)));
        foreach(int x in new[]{a+31,a+100,a+169}){
            int w=x==a+100?28:25;
            Rect(x-w,-33,2*w+1,31,Tone(face,18));Rect(x-w,-33,2*w+1,1,Tone(face,38));Rect(x-w,-33,1,31,Tone(face,32));
            Rect(x-w+2,-31,2*w-3,27,Tone(face,-30));Rect(x-w+3,-30,2*w-4,26,Tone(plaster,-9));Rect(x-w+3,-5,2*w-4,1,Tone(face,20));
            // An oval in low relief: a wreath without anything in it.
            Ellipse(x,-17,13,9,Tone(face,-34),2);Ellipse(x-1,-18,13,9,Tone(face,24));
            for(int i=0;i<10;i++){double t=i*Math.Tau/10;Rect(x+(int)(13*Math.Cos(t))-1,-18+(int)(9*Math.Sin(t)),3,2,Tone(face,i is >2 and <8?28:2));}
            foreach(int s in new[]{-1,1}){Rect(x+s*(w-6)-1,-29,3,3,Tone(face,16));Rect(x+s*(w-6)-1,-8,3,3,Tone(face,16));}
        }
        Rect(a+2,-39,196,3,Tone(gilt,-30));Rect(a+2,-39,196,1,Tone(gilt,24));
        Rect(a+2,-1,196,4,Ink);Rect(a+2,-1,196,2,gilt);Rect(a+2,-1,196,1,Tone(gilt,34));
        for(int i=a+6;i<a+196;i+=9)Rect(i,0,3,1,Tone(gilt,-34));
    }
    /// <summary>A stone face over a deep basin. The jet is drawn live on top of this still one.</summary>
    void WallBasin(int x)
    {
        Rect(x-26,-8,53,19,Ink);
        Rect(x-25,-7,51,5,Tone(Stone,30));Rect(x-25,-7,51,1,Tone(Stone,60));Rect(x-21,-5,43,4,Tone(Stone,-54));Rect(x-20,-4,41,3,0x2f7488);Rect(x-20,-4,41,1,0x225767);
        for(int j=0;j<11;j++){int w=25-j*j/14;Rect(x-w,-1+j,2*w+1,1,Tone(Stone,j<1?18:j<5?-4:j<8?-18:-32));Rect(x-w,-1+j,4,1,Tone(Stone,j<5?26:0));Rect(x+w-5,-1+j,6,1,Tone(Stone,-40));}
        for(int i=-16;i<=16;i+=8)Rect(x+i,1,1,7,Tone(Stone,-28));
        Disc(x,-25,14,14,Ink);Disc(x,-25,12,12,Tone(Stone,-10));Disc(x-1,-26,11,11,Tone(Stone,14));Disc(x-4,-30,6,5,Tone(Stone,42));
        // Heavy brows, a flat nose, and an open mouth.
        foreach(int s in new[]{-1,1}){Rect(x+s*5-2,-30,5,2,Tone(Stone,s<0?56:10));Rect(x+s*5-1,-28,3,2,Ink);}
        Rect(x-1,-28,3,6,Stone);Rect(x-1,-28,1,6,Tone(Stone,48));
        Disc(x,-19,4,3,Ink);
        for(int i=-3;i<=3;i++)Rect(x+i,-19,1,16,i is -3 or 3?0x4d9aa8:i%2==0?0xc4e8e4:0x7fc0c8);
        Rect(x-7,-4,15,2,0xbfe4e0);Rect(x-10,-3,21,1,0x7fc0c8);
    }
}
