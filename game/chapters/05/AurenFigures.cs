using System;

static partial class Bestiary
{
    /// <summary>What Auren's body is doing. His arms move freely, so <see cref="Room"/> draws them.</summary>
    internal const int Stands=0,Remembers=1,Forgets=2,Clings=3;
    const string Mantle="160a22 321a48 54306e 7c5296 b48ec4",MantleFar="0f0718 24123a 3e2354 5a3a72 846498",Crowned="4e2c18 91602a d29c3e f6d06c fff6c8",
        Wine="2a0a14 581824 8c2c34 c05048 f0967a",WineFar="1c0810 40121e 681f2a 923a3a c06a58",Bare="6a5a68 a898a0 dccfcc f6eee4 ffffff",Cream="5a4030 94744c c8a870 ecd8a4 fff8dc",CreamFar="443026 725838 a08450 c4a878 e4d0a0",Nothing="010102 020204 040308 06050c 0a0814";
    static void Remembered()
    {
        All["Auren"]=new(190,190,166,36,Auren);
        All["Auren Red"]=new(170,140,120,20,YoungRed);
        All["Auren Bright"]=new(180,140,120,18,YoungBright);
        All["Auren Child"]=new(80,84,72,9,YoungestAuren);
        All["Old Throne"]=new(110,130,112,30,OldThrone);
        All["Empty Robe"]=new(130,60,44,40,EmptyRobe);
    }
    // A robe in deep folds from the shoulders to a torn hem.
    static void Folds(Clay c,string near,string far,float sx,float sy,float wide,float hem,float sway,int folds,float thick,Pose p=default)
    {
        for(int pass=0;pass<2;pass++)for(int i=-folds;i<=folds;i++){
            if((Math.Abs(i)%2==1)==(pass==1))continue;
            float t=i/(float)folds,late=1.4f*MathF.Abs(t)+.5f*t,x=t*hem+sway*(1+.4f*MathF.Sin(i*2.1f))+1.6f*Wave(p,1.8f+late),low=-5+(i*i*5%7)*.8f;
            c.Tube(pass==0?far:near,(u,v)=>(int)MathF.Floor(v*3+u*2.4f+30)%3==0?-1:0,sx+t*wide*.62f,sy,thick*.72f,sx*.6f+t*wide*.92f+sway*.2f,sy*.62f,thick*.95f,sx*.2f+t*hem*.86f+sway*.6f+.9f*Wave(p,.9f+late),sy*.26f,thick*1.08f,x,low-3,thick*.92f);
            // The hem has been torn into long points.
            for(int k=-1;k<=1;k++)c.Spike(pass==0?far:near,x+k*thick*.55f,low-2,1.57f+k*.16f,5+(i*3+k*5+30)%4*1.6f,thick*.6f,1+(k==0?1:0));
        }
    }
    /// <summary>A tall robe with a crown on it. There is very little of him left inside.</summary>
    static void Auren(Clay c,Pose p)
    {
        int mode=p.Rank;
        float s=p.Step,w=p.Wind,h=p.Hit,bow=mode==Forgets?13:mode==Clings?9:0,lean=(mode==Clings?-9:mode==Remembers?-3:0)+3*h-2*w;
        float sx=lean,sy=-76+bow*.7f+p.Breath*.8f-3*w+7*h+Inhale(p);
        Folds(c,Mantle,MantleFar,sx,sy+4,24,44,s*1.4f,5,9.4f,p);
        // The front opens over a panel of worn gold. Small empty frames are sewn on it.
        c.Plate(Crowned,2,(u,v)=>(int)MathF.Floor(u*.6f+90)%3==0?-1:0,sx-7,sy+6,sx+7,sy+6,sx*.3f+10+s,-7,sx*.3f-10+s,-7);
        for(int j=0;j<5;j++){
            float y=sy+16+j*11.5f,x=sx*(1-j*.15f)+s*j*.2f,r=3.4f+j*.35f;
            c.Plate("2a1408 5a3416 91602a c08a3c e8bc64",2,x-r,y-4,x+r,y-4,x+r,y+4.6f,x-r,y+4.6f);
            c.Plate(j<3?"d8d0cc e8e2dc f4f0ea fffcf6 ffffff":Nothing,2,x-r+1.6f,y-2.4f,x+r-1.6f,y-2.4f,x+r-1.6f,y+3,x-r+1.6f,y+3);
        }
        foreach(int d in new[]{-1,1})c.Line(sx+d*8,sy+8,sx*.3f+d*11.5f+s,-8,"f6d06c");
        // A collar of old fur, with holes where the moths have been, and a chain that is too heavy.
        for(int i=-5;i<=5;i++){float a=i/5f;c.Ball(sx+a*24,sy+3+a*a*5,6.4f-MathF.Abs(a)*1.4f,5.2f,"6a5a58 9a8880 ccbcae ece0d0 fffaf0",a*.5f,(u,v)=>(int)(u*7+v*5+i+90)%5==0?-1:0);if(i%2!=0)c.Dot(sx+a*24-1,sy+4+a*a*5,2,3,"2a1a24");}
        for(int i=-6;i<=6;i++){float a=i/6f;c.Ball(sx+a*19,sy+9+(1-a*a)*10,2.2f,2,Crowned);}
        c.Ball(sx,sy+21,4.6f,4.8f,Crowned);c.Ball(sx,sy+21,2.6f,2.8f,Nothing);
        // The hood. Inside it there are only two small lights.
        float hx=sx+(mode==Remembers?-3:0)+s*.3f,hy=sy-15+bow*.5f+Inhale(p,1)-Inhale(p);
        c.Ball(hx,hy+3,17,18.5f,Mantle,0,(u,v)=>(int)(MathF.Atan2(v,u)*5+30)%3==0?-1:0);
        c.Soft=true;c.Tube(Mantle,hx-15,hy+8,4.4f,hx-15.5f,hy-3,4.8f,hx-9,hy-13,4.8f,hx,hy-16.5f,5,hx+9,hy-13,4.8f,hx+15.5f,hy-3,4.8f,hx+15,hy+8,4.4f);c.Soft=false;
        c.Ball(hx,hy+4,11.4f,13.4f,Nothing);
        for(int i=0;i<3;i++)c.Line(hx-9+i,hy+12+i*1.5f,hx+9-i,hy+12+i*1.5f,"0d0716");
        if(mode==Forgets){c.Line(hx-6,hy+6,hx-3,hy+6,"a88a58");c.Line(hx+3,hy+6,hx+6,hy+6,"a88a58");}
        else foreach(int d in new[]{-1,1}){
            float ex=hx+d*4.4f+(mode==Remembers?-2:0),ey=hy+4;
            c.Dot(ex-1,ey,3,1,"c8842c");c.Dot(ex,ey-1,1,3,"c8842c");c.Dot(ex,ey,1,1,w>0||h>0?"ffffff":"fff4b8");
            if(w>0||h>0){c.Dot(ex-2,ey,5,1,"f6d06c");c.Dot(ex,ey-2,1,5,"f6d06c");c.Dot(ex,ey,1,1,"ffffff");}
        }
        // The crown was made for a larger head, and it has sunk into the cloth.
        float cy=hy-14;
        for(int i=-3;i<=3;i++){float a=i/3f;c.Spike(Crowned,hx+a*15,cy+a*a*2,-1.57f+a*.16f,(i%2==0?17:10)+(i==0?3:0),5.6f,3-(i&1));if(i%2==0)c.Ball(hx+a*15+a*2.4f,cy-(i==0?20:17)+a*a*2,1.9f,1.9f,"fff6c8 fffae0 ffffff ffffff ffffff");}
        c.Tube(Crowned,(u,v)=>(int)(u*22)%2==0?-1:0,hx-17,cy+2,3.6f,hx-9,cy+5,4.2f,hx,cy+6,4.4f,hx+9,cy+5,4.2f,hx+17,cy+2,3.6f);
        for(int i=-2;i<=2;i++)c.Ball(hx+i*7,cy+5-i*i*.6f,2.1f,2.3f,i==0?Nothing:i%2==0?"3a0a18 7a1c30 c03c48 f08078 ffd8c8":"0e2440 1a4668 2c7c98 58b8c4 b4f0e8");
    }
    /// <summary>The king as a young man in red. He wore a mask to every dance.</summary>
    static void YoungRed(Clay c,Pose p)
    {
        float s=p.Step,w=p.Wind,h=p.Hit,lean=-5*w+10*h,sx=lean,sy=-52-2*w+5*h+p.Breath*.6f+Inhale(p);
        Folds(c,Wine,WineFar,sx,sy+4,14,24-4*h,s*1.6f-5*h,4,6.4f,p);
        c.Plate(Crowned,2,(u,v)=>(int)MathF.Floor(u*.8f+90)%2==0?-1:0,sx-3.4f,sy+4,sx+3.4f,sy+4,sx*.3f+5,-6,sx*.3f-5,-6);
        c.Tube(WineFar,sx+8,sy+6,4.4f,sx+15-6*w,sy+16,3.8f,sx+12-8*w+6*h,sy+25,2.8f);c.Ball(sx+12-8*w+6*h,sy+27,2.4f,2.6f,Bare);
        // A half cape, buttoned on one shoulder.
        c.Plate(WineFar,2,(u,v)=>(int)MathF.Floor(u*.4f+90)%3==0?-1:0,sx-11,sy+1,sx-2,sy-1,sx-6-3*h+Wave(p,2.1f),sy+30,sx-19-6*h-s+1.8f*Wave(p,2.5f),sy+34,sx-17-4*h+.8f*Wave(p,1.3f),sy+14);
        for(int i=-3;i<=3;i++)c.Ball(sx+i*3.6f,sy+2+i*i*.3f,2.5f,2.3f,Crowned);
        float hx=sx+1+2*h,hy=sy-11+Inhale(p,1)-Inhale(p);
        // A pointed hood, and a white mask that smiles a little.
        c.Tube(Wine,(u,v)=>(int)(u*9)%3==0?-1:0,hx,hy+3,10.6f,hx-1,hy-5,8.6f,hx-5-2*h,hy-15,4.6f,hx-10-4*h,hy-22,1);
        c.Ball(hx+1,hy+2,7.6f,9,Nothing);c.Ball(hx+2,hy+2,6.2f,8,"8a8088 c4bcbc ece6e0 fffcf6 ffffff");
        foreach(int d in new[]{-1,1}){c.Ball(hx+2+d*2.7f,hy+.5f,1.5f,2,Nothing);c.Line(hx+2+d*2.7f,hy+3,hx+2+d*2.7f,hy+5,"c05048");}
        c.Line(hx,hy+7,hx+4,hy+7,"581824");c.Dot(hx-1,hy+6,1,1,"581824");c.Dot(hx+5,hy+6,1,1,"581824");
        // A long sleeve and a blade like a needle.
        float gx=h>0?sx+31:w>0?sx-7:sx+18,gy=h>0?sy+7:w>0?sy-9:sy+20,a=h>0?.06f:w>0?-.35f:1.05f,ca=MathF.Cos(a),sa=MathF.Sin(a);
        c.Tube(Wine,(u,v)=>(int)(u*8)%2==0?-1:0,sx-6,sy+5,5,(sx+gx)/2-2,(sy+gy)/2+(w>0?-2:6),4.8f,gx-ca*3,gy-sa*3,5.4f);
        c.Plate("5a6c88 98acc4 d4e4f0 ffffff ffffff",3,gx-sa*1.7f,gy+ca*1.7f,gx+ca*42,gy+sa*42,gx+sa*1.7f,gy-ca*1.7f);
        c.Ball(gx,gy,4.4f,4,Crowned);c.Ball(gx-ca*2,gy-sa*2,2.8f,2.6f,Bare);
    }
    /// <summary>The king in his armour, on the day he won. His face still has its features, and they are proud.</summary>
    static void YoungBright(Clay c,Pose p)
    {
        const string mail="4a3018 8a6430 ccA050 f4d484 fffbe0",mailFar="38240f 6a4a22 9c7836 c4a058 e8d090",hair="2a1410 5a2c18 8c4c24 bc7838 e8b068";
        float s=p.Step,w=p.Wind,h=p.Hit,lean=-4*w+10*h,dip=2*w+4*h,hip=-24+dip*.7f,sx=lean,sy=-46+dip+p.Breath*.5f+Inhale(p);
        c.Plate(Mantle,2,(u,v)=>(int)MathF.Floor(u*.35f+90)%3==0?-1:0,sx-8,sy,sx+4,sy,sx-2+Wave(p,2),-9,sx-14-s*2-6*h+1.7f*Wave(p,2.3f),-5,sx-24-s*3-8*h+2.2f*Wave(p,2.7f),-10);
        for(int d=1;d>=-1;d-=2){
            float foot=d*7+s*d*-2+(d>0?9:-7)*h,up=Resting(p)?0:Math.Max(0,-p.Lift*d);
            string m=d>0?mailFar:mail;
            c.Tube(m,d*4,hip,5,(d*4+foot)/2+2,-13-up,4.2f,foot,-4-up,3.6f);c.Ball((d*4+foot)/2+3,-13-up,3.8f,3.6f,m);c.Tube(m,foot-2,-2.6f-up,2.8f,foot+7,-1.8f-up,2);
        }
        c.Tube(mail,(u,v)=>u is >.4f and <.5f?-2:0,0,hip-1,8.4f,(hip+sy)*.0f+sx*.5f,(hip+sy)/2,8.2f,sx,sy+4,10);
        c.Plate(Mantle,2,(u,v)=>(int)(u*.6f+90)%3==0?-1:0,-5,hip-2,6,hip-2,5-s,hip+13,0,hip+16,-5-s,hip+13);
        c.Line(sx-6,sy+4,sx,sy+10,"8a6430");c.Line(sx+6,sy+4,sx,sy+10,"8a6430");c.Ball(sx,sy+5,2.6f,3,"3a0a18 7a1c30 c03c48 f08078 ffd8c8");
        c.Tube(mailFar,sx+8,sy+3,4.2f,sx+14-5*w,sy+12,3.6f,sx+19-14*w+3*h,sy+15-10*w,3);
        for(int d=1;d>=-1;d-=2)for(int i=1;i>=0;i--)c.Ball(sx+d*(10+i),sy+2+i*3,6-i*.6f,4.8f,d>0?mailFar:mail,d*.3f);
        float hx=sx+1.5f+2*h,hy=sy-10+Inhale(p,1)-Inhale(p);
        c.Tube(mail,sx,sy-1,4.4f,hx,hy+5,4);
        c.Ball(hx-1.5f,hy-1,8,8.6f,hair,0,(u,v)=>(int)(u*4+v*3+20)%2==0?-1:0);
        c.Ball(hx+1,hy+1,6.2f,7.2f,"5a3428 9c6448 d89a70 f4c89c fff0d4");
        c.Tube(hair,hx-4,hy-5,2.6f,hx+2,hy-7,2.8f,hx+7,hy-4,1.6f);c.Tube(hair,hx-6,hy-2,2.4f,hx-7,hy+6,2);
        c.Dot(hx+1,hy,2,2,"2a1014");c.Dot(hx+5,hy,2,2,"2a1014");c.Line(hx,hy-2,hx+2,hy-2,"5a2c18");c.Line(hx+5,hy-2,hx+7,hy-2,"5a2c18");c.Line(hx+2,hy+5,hx+5,hy+5,"8a3c30");
        for(int i=-2;i<=2;i++)c.Spike(Crowned,hx+i*3.2f,hy-7+Math.Abs(i)*.6f,-1.57f+i*.12f,i%2==0?8:5,3.2f,3);
        c.Tube(Crowned,hx-7.5f,hy-5.5f,1.7f,hx,hy-7.5f,2,hx+7.5f,hy-5.5f,1.7f);
        // A broad golden sword. He used both hands for it.
        float gx=h>0?sx+22:w>0?sx-9:sx+17,gy=h>0?sy+11:w>0?sy-10:sy+13,a=h>0?.35f:w>0?-2.3f:-1.05f,ca=MathF.Cos(a),sa=MathF.Sin(a);
        c.Tube("2a1a18 4a2e24 7a4c34 a87450 d0a078",gx-ca*9,gy-sa*9,1.8f,gx+ca*3,gy+sa*3,1.8f);c.Ball(gx-ca*11,gy-sa*11,2.8f,2.8f,Crowned);
        c.Plate("8a6c40 ccb078 f4e4b4 fffbe8 ffffff",2,(u,v)=>{float k=(u-gx)*-sa+(v-gy)*ca;return MathF.Abs(k)<.8f?-1:k<0?1:0;},gx+ca*4-sa*3.6f,gy+sa*4+ca*3.6f,gx+ca*36-sa*3,gy+sa*36+ca*3,gx+ca*45,gy+sa*45,gx+ca*36+sa*3,gy+sa*36-ca*3,gx+ca*4+sa*3.6f,gy+sa*4-ca*3.6f);
        c.Tube(Crowned,gx+ca*4-sa*9,gy+sa*4+ca*9,1.7f,gx+ca*4,gy+sa*4,2.4f,gx+ca*4+sa*9,gy+sa*4-ca*9,1.7f);
        c.Tube(mail,sx-8,sy+4,4.4f,(sx-8+gx)/2-2,(sy+4+gy)/2+(w>0?-2:5),3.9f,gx,gy,3.2f);c.Ball(gx,gy,3.4f,3.2f,mail);
    }
    /// <summary>The youngest. The crown is much too large. Rank 0 waits, 1 looks up and asks, 2 sits down.</summary>
    static void YoungestAuren(Clay c,Pose p)
    {
        bool sits=p.Rank==2,asks=p.Rank==1;
        float s=p.Step,sy=(sits?-16:-23)+p.Breath*.6f+Inhale(p);
        Folds(c,Cream,CreamFar,0,sy+3,8,sits?17:13,s*.8f,3,4.6f,p);
        c.Line(0,sy+4,0,-6,"d29c3e");c.Line(1,sy+4,1,-6,"91602a");
        for(int i=0;i<3;i++)c.Ball(.5f,sy+6+i*5,1.3f,1.3f,Crowned);
        // One sleeve is longer than his arm. He has a wooden horse in the other hand.
        c.Tube(CreamFar,-6,sy+4,3,-9,sy+10,2.8f,-9.5f+s*.4f,sy+15,2.4f);
        float ax=asks?12:9,ay=asks?sy-2:sy+9;
        c.Tube(Cream,6,sy+4,3.1f,(6+ax)/2+1,(sy+4+ay)/2+2,2.8f,ax,ay,2.4f);
        const string wood="3a2018 6e4428 a8703c d8a060 f4d090";
        c.Tube(wood,ax+1,ay+3,2.4f,ax+7,ay+3,2.4f);c.Tube(wood,ax+7,ay+2,1.8f,ax+9,ay-3,1.7f,ax+12,ay-3,1.2f);
        foreach(int d in new[]{0,6}){c.Line(ax+1+d,ay+5,ax+d,ay+9,"a8703c");c.Line(ax+3+d,ay+5,ax+3+d,ay+9,"6e4428");}
        c.Line(ax,ay+2,ax-3,ay+5,"d8a060");c.Dot(ax+10,ay-4,1,1,"2a1014");c.Line(ax+4,ay,ax+4,ay+4,"8c2c34");
        float hy=sy-7-(asks?1:0)+Inhale(p,1)-Inhale(p);
        c.Ball(0,hy+1,9,9.4f,Cream,0,(u,v)=>(int)(MathF.Atan2(v,u)*4+30)%3==0?-1:0);
        c.Tube(Cream,-4,hy-6,3.4f,0,hy-10,2.4f,-2+s*.4f,hy-14,1);
        c.Ball(asks?1.5f:.5f,hy+(asks?1:2),6.4f,6.6f,Nothing);
        // Large eyes, wide open. There is nothing bad in them.
        foreach(int d in new[]{-1,1}){float ex=(asks?2:.5f)+d*2.8f,ey=hy+(asks?0:2);c.Dot(ex-1,ey-1,2,3,"fff4b8");c.Dot(ex-1,ey-1,1,1,"ffffff");}
        for(int i=-2;i<=2;i++)c.Spike(Crowned,i*4.4f+1,hy-5+Math.Abs(i)*.8f,-1.57f+i*.1f,i%2==0?8:5,3.6f,3);
        c.Tube(Crowned,-9,hy-3,2.1f,1,hy-5.5f,2.5f,11,hy-2,2.1f);
    }
    static void OldThrone(Clay c,Pose p)
    {
        const string wood="1c1014 3a2024 643a34 96604c cc9870",seat="2a0a1c 541838 842c50 b4506c e08c94";
        foreach(int d in new[]{-1,1})c.Tube(wood,d*18,-4,3.6f,d*19,-22,3,d*17,-30,3);
        c.Plate(wood,2,(u,v)=>(int)(u*.3f+90)%4==0?-1:0,-23,-86,-14,-95,0,-100,14,-95,23,-86,23,-24,-23,-24);
        c.Plate(Crowned,2,-19,-83,-12,-90,0,-94,12,-90,19,-83,19,-30,-19,-30);
        c.Plate(seat,2,(u,v)=>((int)MathF.Floor(u*.16f+90)+(int)MathF.Floor(v*.13f+90))%2==0?-1:0,-16,-81,-10,-87,0,-90,10,-87,16,-81,16,-32,-16,-32);
        for(int j=0;j<4;j++)for(int i=-1;i<=1;i++)c.Ball(i*9+(j&1)*4-2,-78+j*13,1.4f,1.4f,Crowned);
        c.Plate(seat,3,-20,-33,20,-33,25,-23,-25,-23);c.Tube(Crowned,-25,-22,2.2f,25,-22,2.2f);
        c.Plate(wood,1,-24,-21,24,-21,24,-13,-24,-13);for(int i=-2;i<=2;i++)c.Ball(i*9,-17,2.6f,2.6f,Crowned);
        foreach(int d in new[]{-1,1}){
            // The arms have been worn pale by two hands.
            c.Tube(wood,d*21,-46,3,d*26,-45,3.6f,d*27,-38,3.4f);c.Tube(wood,d*25,-40,2.6f,d*24,-24,2.6f);c.Ball(d*26,-46,4.4f,3.6f,"6a5040 a08468 d0b898 f0e0c4 ffffff");
            c.Tube(wood,d*22,-14,3.6f,d*24,-2,3.2f);c.Ball(d*24,-2,4,3,Crowned);
        }
        c.Ball(0,-98,7,5.4f,Crowned);c.Ball(0,-98,4,2.4f,Nothing);c.Dot(-1,-99,2,2,"fff6c8");
        foreach(int d in new[]{-1,1})c.Spike(Crowned,d*20,-86,-1.57f+d*.2f,16,5,3);
    }
    static void EmptyRobe(Clay c,Pose p)
    {
        // Cloth on the floor, and a crown that has rolled a little way.
        for(int i=0;i<9;i++){float a=i*.7f;c.Tube(i%2==0?MantleFar:Mantle,(u,v)=>(int)(u*7+v*2+20)%3==0?-1:0,MathF.Cos(a)*8,-8+MathF.Sin(a)*3,8,MathF.Cos(a)*26,-6+MathF.Sin(a)*8,6.6f,MathF.Cos(a+.3f)*42,-4+MathF.Sin(a+.3f)*12,3);}
        c.Ball(-3,-13,16,7.5f,Mantle,.1f);c.Ball(-3,-13,10,4.4f,Nothing);
        c.Plate(Crowned,2,6,-8,16,-6,34,4,28,9,10,0);
        for(int i=-2;i<=2;i++)c.Spike(Crowned,40+i*3,-9-Math.Abs(i)*-.6f,-1.2f+i*.1f,i%2==0?12:7,4,3);
        c.Tube(Crowned,31,-9,2.4f,40,-5,3,49,-6,2.4f);c.Ball(40,-5,1.8f,2,"3a0a18 7a1c30 c03c48 f08078 ffd8c8");
    }
}
