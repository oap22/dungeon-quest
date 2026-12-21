using Godot;
using System;

public partial class Room
{
    Image relief;
    string reliefKey;
    void DrawRelief()
    {
        string key=visit.Progress.Area+(visit.Progress.Blessed?"-dawn":"");
        if(key!=reliefKey){
            relief?.Dispose();
            relief=Stonework.Hall(visit);
            reliefKey=key;
        }
        frame.BlendRect(relief,new(0,0,480,270),Vector2I.Zero);
    }
}

internal partial class Stonework
{
    internal static Image Hall(Visit visit)
    {
        var h=visit.Chamber;
        var s=new Stonework(480,270,132+h.X*7+h.Y*89,visit.Progress.Blessed);
        s.Interior(visit);
        return s.Bake();
    }

    void Interior(Visit visit)
    {
        var h=visit.Chamber;
        var d=visit.Current;
        bool keep=d.Chapter==5,crypt=keep && h.Y<=-4,voidHall=keep && h.Y<=-7;
        bool arms=visit.Temple.Door=="armory";
        int face=voidHall?0x29253f:crypt?0x2c3447:keep?0x634852:arms?0x3a414b:0x413c50;
        int pane=dawn?0xffc768:crypt?0x75649e:keep?0xe59f56:0x76a8bf;
        Rect(0,0,480,270,Ink);
        Blocks(60,44,360,196,face,13);
        Blocks(24,0,432,53,face-0x0c0a0b);
        Blocks(24,235,432,35,face-0x080907);
        Ledge(24,46,432);Ledge(25,236,430);
        if(voidHall){
            for(int i=0;i<470;i++){
                int x=R(480),y=R(270);
                if(x<58 || x>422 || y<45 || y>245)Rect(x,y,1,1,i%3==0?Silver:0x6b5288);
            }
        }
        // Inlaid border stays flush with the floor. Leave all four door approaches clear.
        for(int side=0;side<2;side++){
            int x=side==0?43:437;
            for(int y=0;y<270;y+=61)Pillar(x,y,60,17);
            for(int j=0;j<2;j++){
                int u=side==0?73:406,y=j==0?62:225;
                Rect(u,y-1,2,j==0?51:2,0x857063);
                Rect(u,177,2,49,0x857063);
                Rect(side==0?74:274,y,132,1,0x857063);
                Disc(u,y,5,5,Joint);Disc(u,y,3,3,Brass);
                Wheel(x,j==0?73:205,12,6,pane);
            }
            int a=side==0?70:286;
            switch(h.Name){
                case "Precision":
                    for(int i=a+12;i<a+134;i+=49){
                        Disc(i,24,17,17,Ink);Disc(i,24,15,15,Silver);Disc(i,24,11,11,Wine);
                        Disc(i,24,7,7,Silver);Disc(i,24,4,4,Wine);
                        Line(i,24,i-12,6,Wood,2);
                    }
                    break;
                case "Defense":
                    for(int i=a+14;i<a+135;i+=46){
                        Disc(i,22,16,20,Ink);Disc(i,22,14,18,Brass);Disc(i,21,12,16,0x45567c);
                        Rect(i-2,6,4,30,Silver);Rect(i-11,17,22,3,Silver);
                    }
                    break;
                case "Mobility":
                    for(int i=a;i<a+110;i+=22){
                        Line(i,39,i+22,5,Wood,6);Line(i,38,i+22,4,Brass);
                        Line(i,4,i+22,38,Ink,5);Line(i,4,i+22,38,Silver);
                    }
                    break;
                case "Endurance":
                    for(int i=a+17;i<a+135;i+=43)Pillar(i,0,46,15);
                    break;
                case "Adaptation": case "Mastery":
                    Wheel(a+63,23,20,6,h.Name=="Mastery"?Wine:Slate);
                    Banner(a+18,1,42,0x4d4265);Banner(a+108,1,42,0x4d4265);
                    break;
                case "Trial Register": case "Hall of Records": case "Forbidden Archives":
                    Shelf(a,0,126,3);
                    break;
                case "Armory": case "Knight's Chapel": case "Trial of Force":
                    for(int i=a+12;i<a+135;i+=36){
                        Line(i-11,8,i+10,41,Silver,3);Line(i+11,8,i-10,41,Silver,3);
                        Disc(i,24,9,11,Ink);Disc(i,23,7,9,Wine);Rect(i-1,17,2,13,Gold);
                    }
                    break;
                case "Prison":
                    Rect(a,0,126,46,Ink);
                    for(int i=a;i<a+126;i+=9){Rect(i,0,4,46,Slate);Rect(i,0,1,46,Silver);}
                    Rect(a,28,126,4,Joint);
                    break;
                case "Fountain Garden":
                    for(int i=0;i<12;i++)Ivy(a+R(120),15+R(26),6,true);
                    break;
                case "Hall of Heroes": case "Empty Throne": case "Grand Cathedral":
                    for(int i=a+10;i<a+135;i+=48)Banner(i,2,41,keep?Wine:0x374874);
                    break;
                default:
                    for(int i=a+10;i<a+132;i+=42){
                        if(arms)Banner(i,2,41,0x414e6a);
                        else if(h.Name is "Gallery of Eyes" or "Observatory" or "Laboratory" or "Ballroom")
                            Wheel(i,23,16,7,pane);
                        else Lancet(i,43,41,12,pane);
                    }
                    break;
            }
            if(!keep && !arms)for(int j=0;j<3;j++)Ivy(x,12+j*14,3);
            if(keep && !crypt)Banner(x,84,36,Wine);
        }
        if(keep && !crypt){
            for(int y=54;y<234;y+=8){
                Rect(189,y,102,8,Joint);Rect(191,y,98,8,0x742b41+R(6)*0x010101);
                foreach(int x in new[]{195,284}){
                    Rect(x,y,1,8,Brass);Line(x-3,y+4,x,y+1,Brass);Line(x,y+1,x+3,y+4,Brass);
                }
            }
        }
        if(h.Name=="Empty Throne"){
            // The central arch leads on to the archives. Flank it with the regalia.
            foreach(int x in new[]{183,297}){
                Pillar(x,0,51,14);
                Wheel(x,29,12,7,0x92423f);
            }
        }
        if(h.Name=="Treasury")for(int i=0;i<90;i++)
            Disc(79+R(112)+(i%2)*211,39-R(12),3,2,i%3==0?Gold:Brass);
        if(h.Guardian=="Caelan" || voidHall || h.Name is "Central Nave" or "Ballroom" or "Observatory" or "Memory Vault" || arms){
            int n=arms?8:7;
            for(int i=0;i<n;i++){
                double a=i*Math.Tau/n,b=a+Math.Tau*3/n;
                Line(240+(int)(83*Math.Sin(a)),145+(int)(71*Math.Cos(a)),
                    240+(int)(83*Math.Sin(b)),145+(int)(71*Math.Cos(b)),voidHall?0x57436a:0x786057);
                Disc(240+(int)(83*Math.Sin(a)),145+(int)(71*Math.Cos(a)),4,4,Brass);
            }
        }
        if(h.Name=="Final Descent")for(int i=0;i<14;i++)Ledge(195,58+i*12,90,Slate);
        if(h.Name=="Primordial Bridge")for(int i=0;i<2;i++)
            for(int j=0;j<13;j++)Ledge(65+i*329,56+j*14,20,Slate);
        if(h.Name=="Hall of the Seven")for(int i=0;i<7;i++)Wheel(96+48*i,251,10,7,pane);
        if(h.Name=="Chamber of the Oath")Wheel(240,23,21,7,0x4d7797);
        if(arms){
            // Complete the six fixed brass insets painted later by SecretDetails.
            for(int x=82;x<410;x+=58){
                Ledge(x-13,68,26,Brass);Ledge(x-13,154,26,Brass);
                Disc(x,66,5,5,Ink);Disc(x,66,3,3,HasRune(x)?Gold:Slate);
            }
            bool HasRune(int x)=>h.Name=="Mastery" || (x-82)/58==Array.IndexOf(visit.Temple.Rooms,h)-2;
        }
        if(h.Name is "Trial of Wisdom" or "Trial of Resolve" or "Cathedral Gates" or "Grand Cathedral"){
            for(int j=0;j<2;j++){
                int x=j==0?139:341;
                Wheel(x,23,20,h.Name=="Trial of Resolve"?4:8,h.Name=="Trial of Resolve"?0xbd6432:pane);
                for(int k=0;k<4;k++)Ivy(x-41+j*82,k*8+10,2);
            }
        }
        if(h.Name=="Fountain Garden"){
            foreach(int x in new[]{134,346}){
                Disc(x,34,47,14,Ink);Disc(x,32,46,12,Silver);Disc(x,32,42,10,0x397388);
                for(int i=-3;i<=3;i++){
                    Line(x,10,x+9*i,32,0x9be0dd);
                    Rect(x+9*i-3,33,7,1,0xadebcc);
                }
                Disc(x,12,11,4,Brass);Disc(x,10,10,3,0xc4e3db);
            }
        }
        if(h.Name=="Primordial Bridge"){
            for(int j=0;j<2;j++){
                int x=j==0?23:417;
                Rect(x,0,41,270,Ink);
                for(int i=0;i<80;i++)Rect(x+R(40),R(270),1,1,0x675686);
                for(int y=16;y<270;y+=44)Line(x+20,y-26,x+20,y+8,Brass,2);
            }
        }
        if(h.Name=="Observatory"){
            for(int i=0;i<3;i++){
                int radius=36+29*i;
                for(int j=0;j<420;j++){
                    double a=j*Math.Tau/420;
                    Rect(240+(int)(radius*Math.Sin(a)),143+(int)(radius*.72*Math.Cos(a)),1,1,0x8e795f);
                }
            }
        }
        if(h.Name=="The Dream Chamber"){
            for(int i=0;i<7;i++){
                double a=i*Math.Tau/7;
                int x=240+(int)(83*Math.Sin(a)),y=145+(int)(71*Math.Cos(a));
                for(int j=0;j<8;j++){
                    int u=x+(int)(6*Math.Sin(a))+R(8)-4,v=y+(int)(4*Math.Cos(a))+R(5)-2;
                    Line(x,y,u,v,Ink,3);Line(x,y,u,v,dawn?0xdfbf74:0x9467bd);
                    x=u;y=v;
                }
            }
        }
        if(!voidHall && !arms){
            // Narrow shafts from the clerestory fade out before the fighting line.
            foreach(int x in new[]{80,164,296,380}){
                for(int y=31;y<148;y++)for(int i=-14;i<=14;i++){
                    int offset=((x-y/5+i)+y*width)*4;
                    double t=(148-y)*(15-Math.Abs(i))/1755.0;
                    for(int k=0;k<3;k++)
                        pixels[offset+k]=(byte)Math.Min(255,pixels[offset+k]+t*t*((pane>>(16-8*k))&255)*.32);
                }
            }
        }
        for(int i=0;i<4;i++)Glow(43+i%2*394,73+i/2*132,52,pane);
        // Reveal the shared renderer's live lock state.
        if(d.West!="")Rect(24,120,41,50,-1);
        if(d.East!="")Rect(416,120,41,50,-1);
        if(d.North!="")Rect(213,4,54,52,-1);
        if(d.South!="")Rect(213,233,54,36,-1);
    }

    void Glow(int x,int y,int r,int color)
    {
        for(int j=Math.Max(0,y-r);j<Math.Min(height,y+r);j++)
        for(int i=Math.Max(0,x-r);i<Math.Min(width,x+r);i++){
            double t=1-Math.Sqrt((i-x)*(i-x)+(j-y)*(j-y))/r;
            if(t<=0)continue;
            int a=(j*width+i)*4;
            for(int k=0;k<3;k++)pixels[a+k]=(byte)Math.Min(255,pixels[a+k]+t*t*.43*((color>>(16-8*k))&255));
        }
    }
}
