using Godot;
using System;

public partial class Room
{
    Image riverHall;
    (string area,bool claimed,bool cleared) riverDesign;
    void RiverInterior(bool wood)
    {
        var hall=visit.Chamber;
        var key=(visit.Progress.Area,visit.Has(hall.Object),visit.Hero.Fight.Cleared);
        if(key!=riverDesign){
            riverHall?.Dispose();
            var paint=new RiverPaint(480,270,107+hall.X*37+hall.Y*179);
            riverHall=paint.Interior(visit,wood);
            riverDesign=key;
        }
        frame.BlitRect(riverHall,new(0,0,480,270),Vector2I.Zero);
        var district=visit.Current;
        void Exit(string id,int x,int y,bool vertical){
            if(id=="")return;
            bool open=visit.PassageOpen(id);
            int w=vertical?54:44,h=vertical?40:50;
            Box(x,y,w,h,"100e1a");
            for(int i=0;i<5;i++){
                int a=x+(vertical?0:i*9),b=y+(vertical?i*8:0);
                Box(a,b,vertical?54:8,vertical?7:50,open?"514345":"653939");
                Box(a,b,vertical?54:1,vertical?1:50,open?"917363":"d97949");
            }
            if(!open){
                Stroke(x+3,y+2,x+w-4,y+h-3,4,"312231");
                Stroke(x+3,y+h-3,x+w-4,y+2,4,"312231");
                int u=x+w/2,v=y==0?31:y+h/2;
                Oval(u,v-4,6,7,"e99749");Oval(u,v-4,4,5,"231829");
                Box(u-8,v-3,17,13,"b16834");Box(u-7,v-3,15,2,"ffda82");Box(u-1,v,3,6,"221924");
            }
        }
        Exit(district.West,21,120,false);Exit(district.East,416,120,false);
        Exit(district.North,213,0,true);Exit(district.South,213,230,true);
        if(hall.Object=="Water release" && visit.Has(hall.Object)){
            for(int i=0;i<24;i++){
                int x=i%2==0?71:395;
                Box(x+i*7%12,55+(i*11+(int)(clock*43))%132,2,5,"79c2c4");
            }
        }
        if(hall.Object=="Fountain"){
            for(int i=0;i<12;i++){
                float p=(clock*1.4f+i/12f)%1;
                Box(240+(int)((i%2==0?-26:26)*p),122-(int)(53*p*(1-p)),2,2,"97d9d2");
            }
        }
        for(int i=0;i<18;i++){
            int x=(i%2==0?66:386)+i*31%29,y=217-(int)(clock*14+i*37)%167;
            Box(x,y,1,2,wood?"90ae6f":"d88449");
        }
    }
}

internal sealed partial class RiverPaint
{
    void Wheel(int x,int y,int r,int metal)
    {
        for(int i=0;i<16;i++){
            double angle=i*Math.PI/8;
            int a=x+(int)(Math.Cos(angle)*r),b=y+(int)(Math.Sin(angle)*r);
            Beam(a-3,b-3,7,7,metal);
        }
        Disc(x,y,r,r,Ink);Disc(x,y-1,r-2,r-2,metal);Disc(x,y,r-5,r-5,Ink);
        for(int i=0;i<8;i++){
            double angle=i*Math.PI/4;
            Line(x,y,x+(int)(Math.Cos(angle)*(r-3)),y+(int)(Math.Sin(angle)*(r-3)),metal,2);
        }
        Disc(x,y,6,6,Ink);Disc(x,y,4,4,Shade(metal,36));Disc(x,y,2,2,Ink);
    }
    void Ivy(int x,int y,int h)
    {
        for(int i=0;i<h;i++){
            int a=x+(int)(4*Math.Sin(i*.17)),b=y+i;
            Rect(a,b,2,1,0x666443);
            if(i%3!=0)continue;
            int u=a+Next(9)-5;
            Rect(u,b,4,4,0x192930);Rect(u,b,3,3,Next(2)==0?0x52703e:0x375540);
            Rect(u,b,2,1,0x91a451);
        }
    }
    internal Image Interior(Visit visit,bool wood)
    {
        var hall=visit.Chamber;
        string room=hall.Name;
        bool active=visit.Has(hall.Object);
        int baseColor=wood?0x344342:0x413341;
        Rect(0,0,480,270,0x100f1b);
        Masonry(31,32,418,210,baseColor,wood?10:14);
        if(room is "Mine Lift" or "Survey Office" or "Archive" or "Silent Threshold"){
            for(int y=38;y<239;y+=11){
                int joint=110+Next(256);
                Beam(35,y,joint-35,12,Shade(0x473635,Next(10)));
                Beam(joint,y,445-joint,12,Shade(0x48383b,Next(10)));
                Rect(joint-5,y+5,2,2,0x96806c);Rect(joint+3,y+5,2,2,0x96806c);
            }
        }
        if(room is "Atrium" or "Hall of Offerings" or "Western Shrine" or "Caldera" or "Crown of Roots"){
            for(int i=0;i<180;i++){
                double a=i*Math.PI/90;
                for(int r=69;r<76;r+=5)
                    Rect(239+(int)(Math.Cos(a)*r),140+(int)(Math.Sin(a)*r*.72),3,2,wood?0x61644d:0x735044);
                if(i%15==0)Disc(240+(int)(Math.Cos(a)*72),141+(int)(Math.Sin(a)*52),3,3,0x977341);
            }
        }
        if(room=="Obsidian Bridge"){
            foreach(int x in new[]{18,420}){
                Rect(x,15,42,230,0x2c1829);
                for(int i=0;i<140;i++)Rect(x+Next(31),31+Next(189),10,2,Shade(0xda5024,Next(45)));
            }
            for(int j=0;j<16;j++){
                Beam(65,37+j*12,350,13,0x35303f);
                for(int n=0;n<4;n++)Rect(71+n*111,42+j*12,2,2,0x7b6865);
            }
        }
        Masonry(21,0,438,40,wood?0x354442:0x493642);
        Masonry(21,230,438,40,wood?0x384344:0x48323c);
        for(int d=-1;d<=1;d+=2){
            int x=240+d*199;
            if(room!="Obsidian Bridge")Masonry(x-22,0,44,270,wood?0x344242:0x45313c,15);
            for(int y=0;y<270;y+=45)Beam(x-24,y,48,7,wood?0x545c52:0x715044);
            Beam(x-7,0,14,270,wood?0x523b34:0x34303d);
            for(int j=0;j<6;j++)Beam(x-10,j*45+14,20,7,0x776050);
            Line(x,72,x-d*73,0,Ink,9);Line(x+1,74,x-d*73+1,2,0x735043,6);
            Line(x+2,75,x-d*73+2,3,0xb48655);
            if(wood){
                for(int i=0;i<8;i++)Ivy(x+Next(28)-14,i%2==0?4:176,27+Next(43));
                for(int i=0;i<3;i++)Ivy(240+d*(45+i*40),0,23+Next(31));
            }else{
                for(int i=0;i<27;i++){
                    int b=10*i;
                    Beam(x-5,b,10,10,0x735047);Rect(x-2,b+2,4,6,Ink);
                }
                for(int i=0;i<5;i++)Beam(240+d*112+i*9,9,8,26,0x5c4749);
            }
            int u=240+d*162;
            switch(room){
                case "Watch of Briars":case "Thorn Labyrinth":
                    for(int i=0;i<8;i++){
                        int b=42+Next(44),a=u+Next(16);
                        Line(u,30,a,b,Ink,4);Line(u,30,a,b,0x876543,2);
                        Line(a,b,a+6,b-9,0xd2a355);
                    }
                    break;
                case "Survey Office":
                    Beam(u-31,6,63,46,0x6f4436);
                    Rect(u-25,11,51,35,0xb09163);
                    for(int j=0;j<4;j++){
                        int a=u-20+j*9;
                        Line(a,37-j*3,a+6,29-j*3,0x73523f);
                        Line(a+6,29-j*3,a+10,34-j*3,0x73523f);
                    }
                    Line(u-14,14,u+12,43,0x8c4134,2);
                    Wheel(u+d*28,47,11,0xa97942);
                    break;
                case "Archive":
                    Beam(u-39,4,80,56,0x563936);
                    for(int j=0;j<3;j++){
                        for(int i=0;i<14;i++){
                            int a=u-34+i*5,b=18+j*16;
                            Rect(a,b-Next(6)-7,4,10,Shade(i%2==0?0x74433b:0x476056,Next(38)-14));
                            Rect(a,b-4,3,1,0xc39a60);
                        }
                        Beam(u-37,18+j*16,75,5,0x845c44);
                    }
                    break;
                case "Hall of Offerings":
                    for(int i=-1;i<=1;i++){
                        int a=u+i*21;
                        Beam(a-9,20,19,31,0x48524c);
                        Beam(a-11,15,23,9,0x70644b);
                        Disc(a,29,5,6,0x18292e);
                        Disc(a,28,3,4,0x79c6a2);
                    }
                    break;
                case "Hanging Gardens":
                    for(int i=-1;i<=1;i++){
                        int a=u+i*24,b=51-12*Math.Abs(i);
                        Line(a,0,a,b,0xa57c4c,2);Disc(a,b,12,8,0x91543d);
                        Beam(a-13,b-7,27,6,0xad754c);Ivy(a,b-11,24+Next(16));
                        for(int k=0;k<6;k++)Disc(a+Next(21)-10,b-10-Next(5),2,2,0xf6bb73);
                    }
                    break;
                case "Western Shrine":case "Atrium":case "Silent Threshold":
                    Window(u-12,8,24,27,true);
                    for(int i=0;i<3;i++)Beam(u-18+i*12,44,10,18,0x60544a);
                    break;
                case "Mine Lift":case "Copper Press":case "Obsidian Bridge":
                    Wheel(u,36,room=="Copper Press"?30:21,0x9a6040);
                    if(room=="Obsidian Bridge")for(int j=0;j<18;j++)Beam(x-4*d-5,47+j*10,10,11,0x74616a);
                    break;
                case "The Anvil":
                    Beam(u-28,7,56,13,0x724738);
                    for(int i=-2;i<=2;i++){
                        int a=u+i*10;
                        Beam(a-3,16,7,25,0x4a4c59);
                        Rect(a-1,19,1,20,0xaaa6a1);
                        Beam(a-5,15,11,5,0xaa7945);
                    }
                    break;
                case "Lower Smelter":case "Caldera":
                    bool cooled=active || room=="Caldera" && visit.Hero.Fight.Cleared;
                    Beam(u-29,11,58,39,0x543641);
                    for(int i=0;i<7;i++)Rect(u-23+i*7,18,4,24,cooled?0x5298ae:0xd24c24);
                    Wash(u,39,61,63,cooled?0x3dbacd:0xff571d,.45);
                    break;
            }
            if(room=="Lower Smelter"){
                Beam(u-9,47,18,37,0x57434a);
                Beam(u-12,72,24,8,0x856049);
                Rect(u-6,80,12,103,active?0x36798c:0x86332a);
                Rect(u-3,80,3,103,active?0x64a6b1:0xd66032);
            }
            Wash(x,134,108,200,Ink,.42);
            Lamp(x,94);Lamp(x,192);
            Wash(x,163,47,63,wood?0x35cebd:0xed5419,.18);
        }
        // Recessed fittings around the pickup. Shared code draws the item last.
        if(hall.Object!="" && visit.Hero.Fight.Cleared){
            Disc(240,133,35,13,Ink);Disc(240,130,31,12,0x74604a);
            Disc(240,129,28,10,0x2e2631);
            switch(hall.Object){
                case "Heavy switch":
                    Beam(208,123,64,15,0x614145);
                    Beam(211,active?124:113,58,12,active?0x4a8878:0xaf703f);
                    break;
                case "Chain":
                    for(int i=0;i<8;i++)Beam(208+i*8,121+i%2*3,10,8,0x746571);
                    break;
                case "Water release":
                    Wheel(215,120,14,0xa76e45);Wheel(265,120,14,0xa76e45);
                    Beam(219,130,42,8,active?0x478787:0x694249);break;
                case "Fountain":
                    Disc(240,124,28,10,0x488494);Disc(240,121,22,7,0x63b0ad);break;
                case "Thorns":
                    if(!active)for(int i=0;i<8;i++)Ivy(210+Next(60),108,25);
                    break;
                case "Inscription":
                    Masonry(209,101,62,30,0x5c5654);
                    for(int i=0;i<5;i++)Rect(213,106+i*5,54,1,0xc9a66f);
                    break;
                case "West brazier":case "East brazier":
                    for(int d=-1;d<=1;d+=2){
                        Beam(235+d*26,111,10,22,0x765448);
                        if(active)Lamp(240+d*26,104);
                    }
                    break;
            }
            Wash(240,125,60,40,wood?0x67e2a9:0xffa948,.15);
        }
        Wash(159,29,58,185,wood?0xa9d7bd:0xffab72,.15);
        return Bake();
    }
}
