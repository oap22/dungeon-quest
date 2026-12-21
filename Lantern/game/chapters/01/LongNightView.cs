using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawNight()
    {
        var p=visit.Progress;
        bool away=visit.Map==Visit.Place.Country;
        if(away && p.Area=="junction"){
            int x=(int)Visit.PassageGate.X-cx,y=(int)Visit.PassageGate.Y-cy;
            for(int i=0;i<8;i++){
                int span=32-i*i/3;
                Box(x-span,y-i*7-7,span*2,7,"241d2d");
                for(int d=-1;d<=1;d+=2){
                    Box(x+d*span-6,y-i*7-7,13,6,"696270");
                    Box(x+d*span-5,y-i*7-7,11,1,"c7b592");
                }
            }
            for(int i=0;i<6;i++)Diamond(x-20+i*8,y-14,p.Passage?"ffda7b":"514e62");
        }
        if(away && p.Area=="gardens" && p.SevenDream)WhiteStag(320-cx,210-cy);
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==5 && p.SevenDream)WhiteStag(240,130);
        if(visit.BridgeGuest && visit.Map==Visit.Place.Bridge)Person("Stranger","hood",365,229);
        if(visit.Map==Visit.Place.Riverside && p.Searching && visit.Missing){
            for(int i=0;i<10;i++){
                int y=cy+30*i;
                int x=(int)Visit.RiverCenter(y)-cx+10*(i%2);
                Oval(x,y-cy,3,5,"58402d");Box(x-2,y-cy-5,4,2,"795035");
            }
            int toy=1770-cy,a=(int)Visit.RiverCenter(1770)-cx-21;
            Stroke(a,toy,a+13,toy-5,4,"d78b48");Stroke(a+5,toy-8,a+9,toy+4,3,"a34f39");
            if(Math.Abs(Visit.LostChild.Y-visit.Feet.Y)<190){
                var child=Visit.LostChild;
                Person("Pip","08",(int)child.X,(int)child.Y);
                if(visit.Line.StartsWith("The man from"))Box((int)child.X-cx-5,(int)child.Y-cy-29,11,3,"15101f");
            }
        }
        if(p.Escort && visit.Map is Visit.Place.Riverside or Visit.Place.Green or Visit.Place.Bridge or Visit.Place.Inn)
            Actor("08",(int)visit.Feet.X-23,(int)visit.Feet.Y+4,visit.Moving?4:3);
        if(p.Reunited && visit.Map==Visit.Place.Inn)Person("Pip","08",(int)Visit.FireSeat.X,(int)Visit.FireSeat.Y);
        if(visit.ShowDrawing)Drawing();
    }

    void WhiteStag(int x,int y)
    {
        Oval(x,y,21,5,"28303c");
        for(int d=-1;d<=1;d+=2){
            Stroke(x+d*12,y,x+d*10,y-20,3,"e6edd9");
            Stroke(x+14,y-36,x+14+d*15,y-51,2,"f3c96c");
            Stroke(x+14+d*8,y-44,x+14+d*9,y-55,2,"ffe897");
        }
        Oval(x,y-19,19,9,"ecf3da");
        Stroke(x+9,y-20,x+14,y-34,9,"fff7db");
        Oval(x+17,y-35,8,5,"fff8e3");
        Box(x+19,y-36,2,2,"b98237");
    }

    void Drawing()
    {
        Box(128,21,223,146,"4a2d32");Box(131,23,217,140,"f0d197");
        for(int j=0;j<7;j++)Stroke(141,136+j*2,335,133+j*2,1,j%2==0?"7bb9bd":"689aba");
        Stroke(150,121,149,73,2,"b56941");Stroke(149,73,179,44,2,"a45739");
        Stroke(179,44,211,72,3,"a45739");Stroke(210,72,211,125,2,"a45739");
        for(int j=0;j<12;j++){
            int x=207+(int)(24*Math.Cos(j*.524)),y=109+(int)(24*Math.Sin(j*.524));
            Stroke(207,109,x,y,1,"754534");Box(x-4,y-4,9,8,"986746");
        }
        WhiteStag(257,123);
        for(int j=0;j<3;j++){
            int x=291+j*19;
            Oval(x,102,7,7,"ce8050");
            Stroke(x,109,x,124,4,j==1?"a53c36":"555b98");
            Stroke(x-8,111,x+8,115,2,"70402b");
            for(int d=-1;d<=1;d+=2)Stroke(x,124,x+d*5,133,2,"75422e");
        }
        Stroke(306,111,278,52,5,"8fa4ab");Stroke(290,108,312,95,3,"a76e29");
        Label("PIP",312,39,"dark");
    }

    void DrawWalk()
    {
        frame.Fill(new Color("0b0c1c"));
        int pulse=(int)(Math.Sin(visit.Time*4)*4);
        for(int i=0;i<18;i++)Ring(new(240,137),30+i*10+pulse,"222035");
        for(int i=0;i<7;i++){
            var point=Visit.Effigy(i);
            int x=(int)point.X,y=(int)point.Y;
            Oval(x,y,27,8,"060714");
            if(i<6 || visit.Scene==Visit.Beat.Seven){
                Stroke(x-19,y-11,x+9,y-5,11,"44415a");
                Oval(x+18,y-6,7,7,"716782");
                for(int d=-1;d<=1;d+=2)Stroke(x+15,y-7,x+28,y-12+d*10,2,"ad926a");
            }else{
                Oval(x,y-27,14,18,"63596d");Box(x-12,y-31,24,4,"100e1b");
                Stroke(x-16,y-18,x-9,y,9,"8a7481");Stroke(x+11,y-20,x+14,y,5,"c7b698");
            }
            if(V.Distance(point,visit.DreamFeet)<=35)Label("A   Inspect",x-26,y+8,"gold");
        }
        DrawEquipped((int)visit.DreamFeet.X,(int)visit.DreamFeet.Y);
        Label(visit.DreamWords,240-Width(visit.DreamWords)/2,248,"gold");
    }
}
