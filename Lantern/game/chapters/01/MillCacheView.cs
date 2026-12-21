using System;

public partial class Room
{
    void MillDetails()
    {
        var m=visit.Mill;
        if(m.Room is 1 or 2 or 3 or 4) MillInteriorDetails();
        if(m.Room==1 && m.Map){
            // The wall opens on a short stair down to the wheel room.
            Box(432,116,44,64,"14111a");
            for(int i=0;i<5;i++){
                // Each step down stands lower and shorter in the dark.
                int x=434+i*8,y=124+i*4,h=50-i*7;
                Box(x,y,8,h,i switch{0=>"615a5c",1=>"4c454a",2=>"3b353b",3=>"2c272d",_=>"211d26"});
                Box(x,y,1,h,i switch{0=>"a0958f",1=>"7a6f70",2=>"5a5256",_=>"3b353b"});
                Box(x+5,y,3,h,i switch{0=>"443e44",1=>"353037",2=>"28232b",_=>"1c1820"});
            }
            Box(432,116,44,8,"3a2526");Box(432,117,44,5,"875433");Box(432,117,44,1,"b98148");
            Box(432,174,44,6,"3a2526");Box(432,175,44,3,"875433");Box(432,175,44,1,"b98148");
        }
        if(m.Room<2)return;
        if(m.Room==6){
            for(int j=0;j<3;j++){
                int x=(int)Visit.Wheels[j].X;
                bool on=(visit.Progress.Sluices&(1<<j))!=0;
                for(int i=0;i<7;i++){
                    Box(x-13,66+i*8,27,7,on?"1c2c38":"5e3a2b");
                    Box(x-13,66+i*8,27,1,on?"3a565b":"a0724e");
                    Box(x-13,72+i*8,27,1,on?"121d28":"3a2526");
                }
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
            frame.CastBlock(380,170,43,16,15);frame.Contact(404,170,27,6,.5f);
            Box(380,132,43,38,"1b131b");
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
            string hint=visit.AtCache?visit.Progress.Sluices==7?"A / E   Open coffer":"The lock has three water gauges.":
                visit.AtWheel>=0 && visit.Progress.Sluices!=7?"A / E   Turn wheel":"";
            Label(hint,240-Width(hint)/2,Foot(243),"gold");
        }
        if(m.Room==6)foreach(int x in new[]{24,424})
            Oval(x,33,1,3+(int)(clock*8)%2,"fffbd8");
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
}
