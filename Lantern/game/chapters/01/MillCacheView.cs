using System;

public partial class Room
{
    void MillDetails()
    {
        var m=visit.Mill;
        if(m.Room is 1 or 2 or 3 or 4) MillInteriorDetails();
        if(m.Room==1 && m.Map){
            Box(429,118,36,57,"231825");
            for(int i=0;i<5;i++)Box(429,118+i*12,5,10,"a5794e");
            Box(430,119,34,4,"bb7847");
            Box(430,169,34,4,"bb7847");
            for(int i=0;i<4;i++)Box(435+i*7,146+i*4,5,2,"73513b");
        }
        if(m.Room<2)return;
        if(m.Room==6){
            if(millSurfaces[6]==null)WheelMasonry();
            MillSurface(6);
            for(int j=0;j<3;j++){
                int x=(int)Visit.Wheels[j].X;
                bool on=(visit.Progress.Sluices&(1<<j))!=0;
                Box(x-17,66,34,61,"181822");
                Box(x-14,70,28,52,"4c3733");
                for(int i=0;i<6;i++){
                    Box(x-13,72+i*7,26,6,on?"253442":"79503a");
                    Box(x-13,72+i*7,26,1,on?"3a565b":"a0724e");
                }
                Oval(x,145,35,7,"181725");Oval(x,144,32,5,"32404b");
                if(on)for(int k=-11;k<=11;k++){
                    Box(x+k,76,1,68,k%3==0?"427588":"5c92a1");
                    Box(x+k,77+(k*k+(int)(clock*38))%60,1,6,"97d2ce");
                    Box(x+k,142+(k*k+(int)(clock*14))%4,2,1,"bbeee0");
                }
                Oval(x,108,20,20,"1d1824");Oval(x,108,18,18,"af7543");
                Oval(x,108,16,16,"60402f");Oval(x,108,14,14,"231e28");
                for(int k=0;k<8;k++){
                    double a=k*Math.PI/4+(on?clock*.36:0);
                    int tx=x+(int)(17*Math.Cos(a)),ty=108+(int)(17*Math.Sin(a));
                    Stroke(x,108,tx,ty,3,"995631");Stroke(x,107,tx,ty-1,1,"d6a259");
                    Box(tx,ty,2,2,"e7b56b");
                }
                Oval(x,108,6,6,"33242a");Oval(x,108,4,4,on?"8be4d0":"bd7b40");
            }
            // Coffer hardware: inset frame, hinge plates, lock and warm seam.
            Box(374,128,54,47,"151721"); Box(379,131,45,39,"221c27");
            Box(382,134,39,31,"70432e"); Box(385,137,33,23,"a45e36");
            Box(386,139,31,8,"d18a48"); Box(386,149,31,10,"633b31");
            Box(382,145,39,3,"e0a65c"); Box(397,145,9,12,"291e29");
            Box(399,147,5,8,"f1c273");
            foreach(int x in new[]{384,416}){Box(x,133,3,34,"d5a45d");Box(x,137,3,3,"33232b");}
            if(!visit.Progress.Cache) Box(401,148,2,7,"fff0a3");
            else {
                Box(383,129,37,20,"321e26");Box(385,130,33,12,"74462d");
                Box(385,145,33,8,"191628");Box(385,152,33,2,"9f6d42");
            }
            Box(0,121,34,59,"0b0b14");
            for(int i=0;i<5;i++)Box(30,121+i*12,5,11,"78513d");
            for(int i=0;i<6;i++)Box(0,148+i*5,30-i*3,2,"58413b");
            string hint=visit.AtCache?visit.Progress.Sluices==7?"A / E   Open coffer":"The lock has three water gauges.":
                visit.AtWheel>=0 && visit.Progress.Sluices!=7?"A / E   Turn wheel":"";
            Label(hint,240-Width(hint)/2,Foot(243),"gold");
        }
        if(m.Room==6)foreach(int x in new[]{56,424}){
            Box(x-1,5,3,36,"30212b");Box(x-7,35,15,21,"221725");
            Box(x-5,37,11,16,"b35932");Box(x-3,39,7,12,"ffb143");
            Oval(x,47,2,3+(int)(clock*8)%2,"fff4a2");
            Box(x-8,36,17,2,"92502d");Box(x-8,53,17,2,"92502d");
        }
        if(m.Room==4 && !visit.Progress.RootsClear)
            for(int i=0;i<8;i++){
                int x=220+i*5;
                Branch(x,36,x+3,64+i%3*4,3,"4d442e","88724b",i%2==0?4:-3);
                Bud(x+3,51+i%4*4,i%2==0?1:-1,true);
            }
        if(m.Room is 3 or 5 && (!visit.Hero.Fight.Cleared || visit.Shrine?.Ending==true))
            for(int i=0;i<8;i++)Box(218+i*6,228,4,32,"664443");
        if(visit.AtLift)Label("A / E   Ride lift outside",163,Foot(244),"gold");
    }

    void WheelMasonry()
    {
        Box(0,0,480,270,"121621");
        // Deep stone walls; staggered joints and damp mineral courses.
        for(int y=0;y<186;y+=19) for(int x=-30+(y/19%2)*16;x<480;x+=48){
            Box(x,y,46,17,y<57?"3b3035":"32333b");
            Box(x,y,46,2,y<57?"725044":"58606a");
            Box(x+5,y+7,1,1,"24232e");
            if((x+y)%5==0) Box(x+27,y+11,8,1,"48434a");
        }
        // Recessed beam sockets, iron straps and four load-bearing posts.
        Box(64,65,360,32,"1a1b25"); Box(70,69,347,20,"5b3b32");
        Box(75,70,336,3,"a46b43"); Box(78,85,329,3,"30242d");
        foreach(int x in new[]{30,78,402,450}){
            Box(x-8,0,18,103,"211a24"); Box(x-4,0,10,95,"5c3a31");
            Box(x-2,0,3,91,"a46e48");
            for(int y=21;y<90;y+=23){ Box(x-7,y,16,3,"29232b"); Box(x-5,y,12,1,"c08a54"); }
            Box(x-11,91,24,8,"181923"); Box(x-8,92,18,3,"b07747");
        }
        // Deck boards form an unmistakable foreground platform with bolts.
        Box(0,187,480,83,"151720");
        for(int row=0;row<4;row++){
            int y=193+row*18;
            Box(0,y,480,16,"34272b"); Box(0,y,480,2,"96613e");
            for(int x=(row%2)*23;x<480;x+=46){
                Box(x+1,y+4,40,1,"594039"); Box(x+8,y+9,22,1,"2b2228");
                Box(x+4,y+3,2,2,"c1955c"); Box(x+36,y+12,2,2,"c1955c");
            }
        }
    }
}
