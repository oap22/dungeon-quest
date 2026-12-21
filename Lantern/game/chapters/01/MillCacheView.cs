using System;

public partial class Room
{
    void MillDetails()
    {
        var m=visit.Mill;
        if(m.Room==1 && m.Map){
            Box(429,118,36,57,"231825");
            for(int i=0;i<5;i++)Box(429,118+i*12,5,10,"a5794e");
            Box(430,119,34,4,"bb7847");
            Box(430,169,34,4,"bb7847");
            for(int i=0;i<4;i++)Box(435+i*7,146+i*4,5,2,"73513b");
        }
        if(m.Room<2)return;
        if(m.Room==6){
            Box(0,0,480,270,"151622");
            for(int j=0;j<14;j++)for(int i=-1;i<16;i++){
                int x=i*32+j%2*16,y=j*19;
                Box(x,y,31,18,j<4?"433440":"3a3439");
                Box(x,y,31,2,j<4?"765049":"544345");
                Box(x+6,y+6,11,1,"493338");
            }
            for(int i=0;i<80;i++){
                int x=i*91%472,y=95+i*53%158;
                Box(x,y,3+i%5,1,"51423e");
                Box(x-1,y+1,2,1,"211c2b");
            }
            for(int x=0;x<480;x+=24){
                Box(x,57,23,11,"231c28");Box(x,58,21,6,"674339");
                Box(x+1,58,20,1,"ac7350");Box(x+5,61,2,2,"33212b");
            }
            foreach(int x in new[]{22,85,365,455}){
                Box(x-6,0,14,86,"221a25");
                Box(x-4,0,9,81,"654238");
                Box(x-4,0,2,81,"ab7254");
                for(int j=0;j<3;j++)Box(x-6,19+j*24,14,3,"342a30");
                Box(x-11,79,23,11,"211c29");Box(x-9,80,19,6,"85654c");
            }
            for(int i=0;i<3;i++){
                int y=195+19*i;
                Box(0,y,480,17,"2c2124");
                for(int x=0;x<480;x+=30){
                    Box(x+1,y+1,28,14,"58392e");Box(x+2,y+1,26,2,"8d5c3b");
                    Box(x+3,y+5,17,1,"372627");Box(x+24,y+4,2,2,"bd8651");
                }
            }
            for(int j=0;j<3;j++){
                int x=128+95*j;
                Oval(x,152,44,9,"262231");Oval(x,151,39,6,"37404a");
                if((visit.Progress.Sluices & 1<<j)!=0)
                    for(int k=0;k<16;k++)Box(x-31+(k*17+(int)(clock*10))%60,148+k*5%7,6,1,"71a6ac");
            }
            Box(0,120,32,58,"0c0b16");
            Box(65,92,359,10,"271b24");
            for(int i=0;i<3;i++){
                int x=(int)Visit.Wheels[i].X;
                bool on=(visit.Progress.Sluices & 1<<i)!=0;
                Box(x-17,68,34,51,"201726");
                for(int j=0;j<9;j++)Box(x-14+j*3,71+(on?(int)(clock*35+j*7)%16:0),3,31,
                    on?j%2==0?"569aa0":"7cc1ba":"604944");
                Oval(x,111,18,18,"261d28");Oval(x,111,16,16,"ad7348");Oval(x,111,13,13,"34242e");
                for(int k=0;k<6;k++){
                    double a=k*Math.PI/3+(on?.52:0);
                    Stroke(x,111,x+(int)(15*Math.Cos(a)),111+(int)(15*Math.Sin(a)),3,"d6a052");
                }
                Oval(x,111,5,5,on?"91fff4":"935144");
            }
            Box(382,151,39,22,"291928");Box(384,153,35,17,"925033");
            Box(385,154,33,8,visit.Progress.Cache?"251b26":"bd7240");
            for(int i=0;i<2;i++)Box(389+21*i,152,4,19,"e7b361");
            if(!visit.Progress.Cache)Box(398,160,6,5,"ffe297");
            string hint=visit.AtCache?visit.Progress.Sluices==7?"A / E   Open coffer":"The lock has three water gauges.":
                visit.AtWheel>=0 && visit.Progress.Sluices!=7?"A / E   Turn wheel":"";
            Label(hint,240-Width(hint)/2,243,"gold");
        }
        foreach(int x in new[]{56,424}){
            Box(x-1,5,3,36,"30212b");Box(x-7,35,15,21,"221725");
            Box(x-5,37,11,16,"b35932");Box(x-3,39,7,12,"ffb143");
            Oval(x,47,2,3+(int)(clock*8)%2,"fff4a2");
            Box(x-8,36,17,2,"92502d");Box(x-8,53,17,2,"92502d");
        }
        if(m.Room==4 && !visit.Progress.RootsClear)
            for(int i=0;i<12;i++){
                int x=218+i*4;
                Stroke(x,34,x+3,68+i%3*5,4,"30452d");
                Oval(x+3,51+i%4*5,3,6,"729148");
            }
        if(m.Room is 3 or 5 && !visit.Hero.Fight.Cleared)
            for(int i=0;i<8;i++)Box(218+i*6,228,4,32,"664443");
        if(visit.AtLift)Label("A / E   Ride lift outside",163,244,"gold");
    }
}
