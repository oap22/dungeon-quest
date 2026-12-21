using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    // The shadow of an armoured body, laid down and to the right like Canvas.Cast.
    void Loom(int x,int y,int half,int height)
    {
        frame.Contact(x+1,y,half+3,Math.Max(4,half/3),.5f);
        var night=new Godot.Color("12142b");
        int reach=height*11/20;
        for(int row=0;row<reach;row+=2){
            float t=row/(float)reach;
            int w=(int)(half*(t<.62f?1-.15f*t:t<.72f?.62f:.55f*MathF.Sqrt(Math.Max(0,1-(t-.72f)*3.4f))+.12f));
            for(int i=-w;i<=w;i++)frame.Tint(x+i+(int)(row*1.15f),y+row/2,night,.46f*(1-.4f*t));
        }
    }
    // Weapons pivot at the gauntlet. Never move the boot shadow off the simulation point.
    void Knight(Foe f,V aim,bool kneeling,bool shield,string cloth,string role)
    {
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        bool lord=role is "Caelan" or "Castellan";
        bool charge=f.Attack>1.65f,cut=f.Attack is <=1.65f and >1.22f;
        int b=y+(kneeling?10:charge?-3:cut?3:0);
        string steel=f.Flash>0?"fffee1":role=="Perfect Knight"?"a1e2e6":role=="Molten Sentinel"?"e57538":"9baabc";
        const string dark="171525",edge="efbd69";
        Loom(x,y,lord?18:14,60);
        // Broad sabatons stay planted while the body above them moves.
        for(int d=-1;d<=1;d+=2){
            int a=x+8*d;
            frame.Contact(a,y+1,8,3,.45f);
            Stroke(x+6*d,b-18,a,y-5,9,dark);Stroke(x+6*d-1,b-16,a-1,y-6,5,d<0?steel:"6b7690");
            Box(a-3,y-14,2,8,d<0?"e0e7e5":"9baabc");Box(a-4,y-15,8,3,dark);Box(a-3,y-14,6,1,edge);
            Box(a-6,y-6,12,8,dark);Box(a-5,y-5,10,3,d<0?steel:"6b7690");Box(a-5,y-5,5,1,"e0e7e5");Box(a-5,y-2,10,2,"40465c");
        }
        int wave=(int)(Math.Sin(clock*4)*3);
        for(int i=0;i<26;i++){
            int r=10+i*(lord?10:6)/26,a=x-r+wave*i/26;
            Box(a,b-33+i,2*r,1,dark);
            Box(a+2,b-33+i,2*r-4,1,i==24?edge:cloth);
            if(i==24)continue;
            for(int j=0;j<3;j++)Box(a+4+j*r/2,b-33+i,2,1,"362338");
            frame.Tint(a+2,b-33+i,Canvas.Ink("ffd9b0"),.4f);frame.Tint(a+3,b-33+i,Canvas.Ink("ffd9b0"),.25f);
            for(int j=2*r-3-r/2;j<2*r-2;j++)frame.Tint(a+j,b-33+i,Canvas.Ink("12142b"),.42f);
        }
        for(int i=0;i<4;i++){
            int r=11-i,a=b-32+i*4;
            Box(x-r,a,r*2,5,dark);Box(x-r+1,a,2*r-3,3,"475064");
            Box(x-r+2,a,r,2,steel);Box(x-r+3,a,4,1,"e0e7e5");Box(x+r-6,a,4,3,"343a50");
        }
        Box(x-9,b-17,19,3,"43252a");Box(x-2,b-18,5,4,edge);
        Oval(x,b-40,11,11,dark);Oval(x,b-41,9,9,"535773");
        Oval(x-2,b-43,7,6,steel);Box(x-6,b-47,5,1,"fbf5d6");Box(x-7,b-46,2,2,"fbf5d6");Box(x+5,b-48,3,6,"3c4159");
        Box(x-8,b-42,17,6,dark);Box(x-1,b-50,3,16,edge);
        for(int d=-1;d<=1;d+=2){
            Box(x+d*4-1,b-40,3,2,charge?"ff5e3c":"ffdf93");
            int a=x+d*(lord?14:11);
            Oval(a,b-29,7,7,dark);Oval(a,b-30,6,5,"545b6d");
            Box(a-4,b-34,8,2,steel);Box(a-5,b-29,11,2,edge);
            if(lord || role=="Thornbound"){
                Stroke(a,b-33,a+d*6,b-43,4,dark);
                Stroke(a,b-34,a+d*6,b-43,2,role=="Thornbound"?"81b778":edge);
            }
        }
        if(lord || role=="Twins"){
            for(int j=0;j<12;j++){
                int a=x+j*2,h=b-51-j*(11-j)/6+wave*j/12;
                Box(a,h,3,7,dark);Box(a,h,2,5,role=="Caelan"?"5ba3c0":"c74748");
                Box(a,h,2,1,edge);
            }
        }
        int gx=x-15,gy=b-17;
        V dir=cut?aim:charge?new(-.85f,-.53f):new(-.26f,-.96f);
        int u=gx+(int)(dir.X*(lord?43:32)),v=gy+(int)(dir.Y*(lord?43:32));
        Stroke(gx,gy,u,v,6,dark);
        if(role=="Binder" || role=="Horror"){
            Stroke(gx,gy,u,v,2,edge);Oval(u,v,7,7,dark);Oval(u,v,5,5,"9c6ec5");
            Diamond(u,v,charge?"ff9052":"ffe9ae");
        }else{
            Stroke(gx,gy,u,v,3,steel);Stroke(gx-1,gy,u-1,v,1,"fbf6dc");
            int dx=(int)(8*dir.Y),dy=(int)(8*dir.X);
            Stroke(gx-dx,gy+dy,gx+dx,gy-dy,3,edge);
        }
        Oval(gx,gy+2,4,4,dark);Box(gx-2,gy,5,3,steel);
        if(cut)for(int j=0;j<5;j++)Box(u-6+j*3,v-2-j*j%7,2,2,edge);
        if(!shield)return;
        int sx=x+12;
        for(int i=-10;i<=10;i++){
            int h=32-i*i/10;
            Box(sx+i,b-33,1,h,dark);Box(sx+i,b-32,1,h-3,edge);
            if(Math.Abs(i)<9)Box(sx+i,b-30,1,h-7,i<0?"364462":"262740");
        }
        Box(sx-1,b-30,3,23,edge);Box(sx-7,b-24,15,2,edge);Diamond(sx,b-23,"fff6bf");
    }

    void Reliquary(int x,int y,string kind,string light)
    {
        Loom(x,y,13,34);Oval(x,y,16,5,"1c192d");Oval(x,y-3,15,5,"766175");Oval(x-2,y-4,11,3,"94808f");
        Box(x-10,y-23,21,21,"211e33");
        for(int i=-2;i<=2;i++){
            Box(x+4*i,y-22,3,18,i<0?"907978":"55475c");
            Box(x+4*i,y-20,1,14,i<0?"c5a27a":"726278");
        }
        Box(x-14,y-26,29,6,"251d2e");Box(x-13,y-25,27,3,"bd8859");
        if(kind=="Wind"){
            for(int i=-3;i<=3;i++){
                int h=8+(int)(4*Math.Sin(clock*9+i+x))-Math.Abs(i);
                Box(x+i*2,y-26-h,2,h,"ff7941");Box(x+i*2,y-26-h/2,2,h/2,"ffe783");
            }
        }else if(kind=="Hammer"){
            Stroke(x-7,y-26,x+6,y-39,4,"754731");Stroke(x,y-43,x+11,y-33,7,"313349");
            Stroke(x,y-44,x+11,y-34,3,light);
        }else if(kind is "Glass" or "Mirror" or "Stars"){
            Oval(x,y-35,9,10,"211932");Oval(x,y-35,8,9,"d69e56");Oval(x,y-35,6,7,"43829b");
            Stroke(x-4,y-34,x+1,y-40,2,light);
            if(kind=="Stars")Ring(new(x,y-35),12,light);
        }else{
            int h=y-34+(int)(Math.Sin(clock*3+x)*2);
            for(int i=-6;i<=6;i++)Box(x-6+Math.Abs(i),h+i,13-2*Math.Abs(i),1,i<0?light:"765689");
            Box(x-2,h-3,2,4,"fff9dc");
        }
    }
}
