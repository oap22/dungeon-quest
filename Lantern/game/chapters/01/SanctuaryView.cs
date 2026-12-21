using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void Stroke(int x,int y,int u,int v,int size,string color)
    {
        int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=steps;i++)
            Box(x+(u-x)*i/steps-size/2,y+(v-y)*i/steps-size/2,size,size,color);
    }

    void Oval(int x,int y,int w,int h,string color)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(float)(h*h)));
            Box(x-r,y+i,2*r+1,1,color);
        }
    }

    void Ring(V center,float radius,string color)
    {
        for(int i=0;i<80;i++){
            float angle=i*MathF.Tau/80;
            Box((int)(center.X+Math.Cos(angle)*radius),(int)(center.Y+Math.Sin(angle)*radius),2,1,color);
        }
    }

    void SanctuaryFloor()
    {
        int f=(int)(clock*12);
        bool restored=visit.AldrenFallen;
        for(int y=75;y<225;y++){
            if((y+2)%19==0)Box(26,y,429,1,"21363e");
            for(int x=42+(y/19%2)*22;x<448;x+=44)
                Box(x,y,1,1,"23313e");
        }
        for(int i=0;i<4;i++){
            var p=Sanctuary.Pillars[i];
            Stroke((int)p.X,(int)p.Y,240,130,10,"21343f");
            Stroke((int)p.X,(int)p.Y,240,130,6,restored?"479397":"35535f");
        }
        int count=visit.Shrine?.Rising==true?250:110;
        for(int i=0;i<count;i++){
            int x=32+i*79%409,y=82+(i*59+f/4)%140;
            Box(x,y,3+(i+f/3)%7,1,restored?"6dbcb0":i%3==0?"43627a":"273f51");
        }
        for(int i=0;i<28;i++){
            int x=i*71%421+27;
            int end=visit.Mill.Room==4?95+i*47%122:49+i*7%25;
            int a=x;
            for(int y=0;y<end;y+=7){
                int b=a+(int)(6*Math.Sin(i+y*.09));
                int width=1+(end-y)*5/end;
                Stroke(a,y,b,y+7,width+2,"181629");
                Stroke(a,y,b,y+7,width,"4d363a");
                Stroke(a-1,y,b-1,y+7,1,"795540");
                if((y+i)%6==0)Oval(a+3,y,4,2,"597447");
                a=b;
            }
        }
        if(visit.Mill.Room!=5)return;
        foreach(var p in Sanctuary.Pillars){
            int x=(int)p.X,y=(int)p.Y;
            Oval(x,y,19,8,"111629");
            Box(x-14,y-7,29,10,"4f565e");
            Box(x-12,y-41,25,36,"242839");
            for(int j=0;j<4;j++){
                Box(x-11,y-39+j*9,22,8,"464854");
                Box(x-10,y-39+j*9,13,7,"787260");
                Box(x-9,y-39+j*9,3,7,"a99875");
            }
            Box(x-15,y-48,31,11,"302f40");
            Box(x-14,y-47,29,6,"878273");
            Box(x-12,y-48,24,3,"b2a681");
            Stroke(x,y-11,x,y-30,2,"232639");
            for(int d=-1;d<=1;d+=2){
                Stroke(x,y-20,x+d*6,y-27,2,"282736");
                Stroke(x,y-21,x+d*6,y-28,1,"d9aa66");
                Oval(x+d*11,y-39,4,2,"617447");
            }
        }
    }

    void Rootling(Foe foe)
    {
        int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
        int lift=foe.Attack>0?13:0;
        Box(x-15,y-lift-38,31,5,"1c101b");
        Box(x-14,y-lift-37,(int)Math.Ceiling(29*foe.Life/3),3,"e86852");
        Oval(x,y,17,5,"171726");
        for(int d=-1;d<=1;d+=2){
            for(int i=0;i<3;i++){
                Stroke(x,y-lift-5,x+d*(9+i*4),y-i*3,4,"382632");
                Stroke(x,y-lift-6,x+d*(9+i*4),y-i*3-1,2,"945331");
            }
            Stroke(x,y-lift-7,x+d*10,y-lift-23,4,"694026");
            Oval(x+d*9,y-lift-22,6,3,"739249");
        }
        Oval(x,y-lift-8,9,9,"442c36");
        Oval(x-1,y-lift-9,7,7,foe.Flash>0?"ffe6a6":"976540");
        if(lift>0){
            Box(x-6,y-lift-10,13,4,"29192b");
            for(int d=-1;d<=1;d+=2)Box(x+d*4-1,y-lift-9,3,2,"ff9f3c");
            if(foe.Attack>1.86f)Ring(foe.Enemy,18,"faac48");
        }
    }

    void Stag(Sanctuary shrine)
    {
        var phase=shrine.Phase;
        var p=shrine.Stag.Enemy;
        if(phase==Sanctuary.Move.Quiet){
            if(!visit.Progress.Spring){
                Oval(240,130,11,4,"284346");
                int hover=114+(int)(2*Math.Sin(clock*4));
                for(int i=-9;i<=9;i++){
                    int w=(10-Math.Abs(i))*2/3;
                    Box(240-w,hover+i,2*w+1,1,"ffc973");
                    if(w>1)Box(242-w,hover+i,2*w-2,1,"71f1ba");
                }
            }
            return;
        }
        if(shrine.ImpactPoint is V hit){
            for(int j=0;j<9;j++){
                float a=j*2.4f;
                int u=(int)hit.X,v=(int)hit.Y;
                for(int k=1;k<6;k++){
                    int x1=u+(int)(Math.Cos(a+k%2*.75)*10),y1=v+(int)(Math.Sin(a+k%2*.75)*9);
                    Stroke(u,v,x1,y1,2,"1a1929");Stroke(u,v+1,x1,y1+1,1,"64584d");
                    u=x1;v=y1;
                }
                if(shrine.Dust>0){
                    float t=1-shrine.Dust/.7f;
                    Oval(u,v-(int)(Math.Sin(t*Math.PI)*17),2+(int)(4*t),2,"bd9873");
                }
            }
        }
        bool white=phase==Sanctuary.Move.Bow;
        if(white){
            for(int j=0;j<48;j++){
                float t=(2.6f-shrine.Time+j*.043f)%2;
                int a=(int)p.X+(int)(Math.Cos(j*2.4f+t)*t*48),b=(int)p.Y-(int)(t*67);
                Box(a,b,2,3,j%2==0?"fff5ab":"89f9bf");
            }
        }
        int x=(int)p.X,y=(int)p.Y;
        if(phase==Sanctuary.Move.Rear)Ring(p,61,"ff8959");
        if(phase==Sanctuary.Move.Ripple){
            Ring(shrine.Target,34,"ffc690");
            Ring(shrine.Target,shrine.Time*27,"ff884b");
        }
        if(phase==Sanctuary.Move.Scrape){
            for(int i=24;i<300;i+=8){
                var q=p+shrine.Direction*i;
                if(Encounter.Inside(q)!=q)break;
                Box((int)q.X,(int)q.Y,3,2,"ffbb65");
            }
        }
        string ink=white?"605464":"170f20",dark=white?"aaa5a3":"36263a",
            mid=white?"dedbd0":"62394b",light=white?"fffbee":"ae6853",
            glow=phase==Sanctuary.Move.Thorns?"ffbd4b":white?"a3bd58":"d99758";
        int bow=white?(int)(19*Math.Sin(shrine.Time*Math.PI/2.6)):phase==Sanctuary.Move.Stunned?14:0;
        int bob=phase==Sanctuary.Move.Rear?-10:(int)(2*Math.Sin(clock*5));
        int stride=phase==Sanctuary.Move.Charge?(int)(8*Math.Sin(clock*25)):0;
        Oval(x,y,30,7,"171a29");
        for(int d=-1;d<=1;d+=2){
            for(int back=0;back<2;back++){
                int foot=x+d*(11+back*9)+stride*(back==0?d:-d);
                int fy=y-back*10;
                if(phase==Sanctuary.Move.Scrape && d==1 && back==0)fy-=(int)(8*Math.Abs(Math.Sin(shrine.Time*4.5)));
                if(phase==Sanctuary.Move.Rear && back==0)fy-=17;
                Stroke(x+d*14,y-29+bob,foot,fy-3,7,ink);
                Stroke(x+d*14,y-29+bob,foot,fy-4,4,mid);
                Box(foot-3,fy-4,7,4,ink);
            }
        }
        Oval(x,y-33+bob,23,21,ink);
        Oval(x,y-34+bob,21,19,dark);
        for(int d=-1;d<=1;d+=2){
            Oval(x+13*d,y-34+bob,8,14,mid);
            for(int j=0;j<4;j++)
                Stroke(x+4*d,y-20-j*4+bob,x+15*d,y-24-j*4+bob,2,light);
        }
        int h=y-46+bow+bob;
        for(int d=-1;d<=1;d+=2){
            Stroke(x+7*d,h,x+26*d,h-8,7,ink);
            Stroke(x+8*d,h-1,x+24*d,h-9,4,mid);
            for(int layer=0;layer<2;layer++){
                string color=layer==0?ink:glow;
                int w=layer==0?6:3;
                Stroke(x+d*6,h-4,x+d*30,h-17,w,color);
                Stroke(x+d*30,h-17,x+d*39,h-37,w-1,color);
                Stroke(x+d*17,h-11,x+d*15,h-29,w-1,color);
                Stroke(x+d*26,h-16,x+d*27,h-33,w-1,color);
                Stroke(x+d*34,h-26,x+d*46,h-31,w-1,color);
            }
            if(white){
                Oval(x+d*36,h-35,5,3,"83b75c");
                Oval(x+d*26,h-30,4,2,"c3cd73");
            }
        }
        Oval(x,h,14,13,ink);
        Oval(x,h,12,12,shrine.Stag.Flash>0?"fff0b7":mid);
        for(int d=-1;d<=1;d+=2){
            Stroke(x+d*11,h-4,x+d*4,h+10,5,dark);
            Stroke(x+d*10,h-2,x+d*5,h+1,2,white?"ffb52d":"ff632b");
        }
        Oval(x,h+9,6,11,light);
        Oval(x,h+17,5,4,ink);
        if(white){
            for(int i=0;i<42;i++)Box(x+(i*41)%95-48,y-(i*29+(int)(clock*45))%93,2,2,"ffd579");
        }else{
            Box(168,12,144,7,"241626");
            Box(170,14,(int)(140*shrine.Stag.Life/Sanctuary.Life),3,shrine.Vulnerable?"ffe69a":"cb6746");
        }
    }
}
