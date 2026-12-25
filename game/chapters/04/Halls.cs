using Godot;
using System;
using System.Collections.Generic;

public partial class Room
{
    Canvas relief;
    string reliefKey;
    int reliefFrom,reliefRows;
    void DrawRelief()
    {
        bool unlit=AllDark;
        string key=visit.Progress.Area+(visit.Progress.Blessed?"-dawn":unlit?"-dark":"");
        if(key!=reliefKey){
            var openings=new List<Rect2I>();
            relief=Stonework.Hall(visit,unlit,openings);
            reliefKey=key;
            // Rows without any opening are copied in one piece, which is much faster than blending them.
            int run=0,length=0;
            reliefFrom=reliefRows=0;
            for(int y=View.Top;y<View.Bottom;y++){
                if(openings.Exists(o=>y>=o.Position.Y && y<o.End.Y)){length=0;continue;}
                if(length++==0)run=y;
                if(length>reliefRows){reliefRows=length;reliefFrom=run;}
            }
        }
        void Rows(int y,int n,bool solid)
        {
            var part=new Rect2I(View.Left,y,View.Width,n);
            if(n>0){if(solid)frame.BlitRect(relief,part,part.Position);else frame.BlendRect(relief,part,part.Position);}
        }
        Rows(View.Top,reliefFrom-View.Top,false);
        Rows(reliefFrom,reliefRows,true);
        Rows(reliefFrom+reliefRows,View.Bottom-reliefFrom-reliefRows,false);
        int lit=Sconce();
        bool cold=visit.Current.Chapter==5 && visit.Chamber.Y<=-4 && !visit.Progress.Blessed;
        foreach(var (x,y) in Stonework.Sconces){
            if(lit--<=0)break;
            int beat=(int)(clock*9+x+y*3)%4,h=7+beat%3;
            Box(x-2,y-h+2,5,h,cold?"6a5fd8":"e8742e");Box(x-1,y-h+(beat==1?0:1),3,h,cold?"a9b4ff":"ffb347");
            Box(x,y-h/2,1,h/2+1,"fff5c4");
            // The light on the floor has two steps, not a slow wave.
            if((beat/2+(int)(clock*3+y)&1)==0)frame.Glow(x+(x<240?18:-18),y+38,50,24,Canvas.Ink(cold?"8f86ff":"ffa044"),visit.Progress.Blessed?.04f:.09f);
        }
        // Dust turns over slowly in the window light.
        for(int i=0;i<16;i++){
            float t=(clock*.05f+i*.137f)%1;
            if(MathF.Sin(clock*1.3f+i*2)>-.1f)Box(8+i*67%440+(int)(t*38),20+(int)(t*110),1,1,cold?"a5a4d8":"e8cfa0");
        }
        // The hall was painted over the drops that lie behind the traveller.
        DrawSpoils(true);
    }
}

internal partial class Stonework
{
    // The castle of chapter 5 draws these. Without it, the hall stays plain.
    partial void Pictures(bool gallery);
    partial void SkyBelow();
    partial void NoFloor();
    internal static readonly (int X,int Y)[] Sconces={(-27,24),(-27,200),(507,24),(507,200)};
    internal static Canvas Hall(Visit visit,bool unlit,List<Rect2I> openings)
    {
        var h=visit.Chamber;
        var s=new Stonework(new(),132+h.X*7+h.Y*89,visit.Progress.Blessed){dark=unlit};
        s.Interior(visit);
        openings.AddRange(s.cleared);
        return s.c;
    }

    // Stage coordinates. The floor fills the whole Arena. Doors belong to the shared hall.
    const int L=Arena.Left,T=Arena.Top,Rt=Arena.Right,B=Arena.Bottom;
    void Interior(Visit visit)
    {
        var h=visit.Chamber;
        var d=visit.Current;
        bool keep=d.Chapter==5,crypt=keep && h.Y<=-4,abyss=keep && h.Y<=-7;
        bool arms=visit.Temple.Door=="armory";
        face=abyss?0x4d466f:crypt?0x465470:keep?0x7b5e6c:arms?0x5c6872:0x6a6480;
        int floor=abyss?0x3f3a5c:crypt?0x3d4a60:keep?0x675257:arms?0x4e5a5e:0x5a556a;
        if(dawn){
            // Morning stone is pale and warm, even in the crypts.
            face=abyss?0x9a8494:crypt?0x7d8890:keep?0xa5877f:arms?0x868f86:0x978c98;
            floor=abyss?0x84707e:crypt?0x6c7678:keep?0x8f766a:arms?0x747c72:0x827884;
        }
        int pane=dawn?0xffcf7e:crypt?0x8a78c8:keep?Lamplight:0x7cb4d0;
        if(abyss)Abyss();else Masonry(face);
        ground=floor;
        laid.Clear();
        if(!Ground(h.Name) && (!keep || !Paved(h.Name)))Slabs(L,T,Rt-L,B-T,floor,keep && !crypt?24:20,keep);
        bool ledgers=!keep && !arms;
        // The Castellan's hall brings its own carpet, with a frayed edge.
        if(keep && !crypt && h.Name!="Empty Throne")Carpet(192,T,288,B,dawn?0x9c3a4a:0x7a2c44);
        else if(h.Name is "Cathedral Gates" or "Hall of Records" or "Grand Cathedral" or "Knight's Chapel" or "Hall of Heroes")
            Carpet(196,T,284,visit.Current.South==""?262:B,dawn?0x56709c:0x3f4c74);
        aisle=c.GetPixel(240,200)!=Hue(ground) && (keep && !crypt || h.Name is "Cathedral Gates" or "Hall of Records");
        Inlay(d,abyss?"abyss":crypt?"crypt":keep?"keep":arms?"arms":"",abyss || crypt);
        Used(h);
        Figure(h,visit,pane,abyss,arms);
        if(!abyss)Backwall(h,visit,face,pane,keep,crypt,arms);
        else{
            if(h.Name!="Hall of the Seven")foreach(int x in new[]{10,76,142,338,404,470}){
                Lancet(x,3,40,13,pane);Glow(x,-10,30,30,pane,.6);
            }
            if(h.Name=="Hall of the Seven")for(int i=0;i<7;i++){
                int x=i<4?-8+i*60:300+(i-4)*66;
                Wheel(x,-19,15,7,Relics[i]);Glow(x,-14,30,34,Relics[i],.8);Reflect(x,Relics[i]);
            }
        }
        // Walls throw their shade across the first stones of the floor.
        if(ledgers)Ledgers(h);
        Litter(h);
        Shade(L,T,Rt-L,4,.42);Shade(L,T+4,Rt-L,4,.22);
        if(!abyss){Shade(L,T+8,9,B-T-8,.36);Shade(L+9,T+8,5,B-T-8,.17);}
        // The pools lie on the floor. The columns stand in front of them and keep their own shade.
        if(!dark)foreach(var (x,y) in Sconces){
            int side=x<240?1:-1,fire=Fire(crypt);
            Glow(x+side*20,y+38,70,36,fire,dawn?.2:.44);
            // In daylight the light ends sooner.
            if(!dawn)Glow(x+side*12,y+38,116,60,fire,.2);
            if(dawn){Warmth(x+side*13,y+38,30,17,.13);Warmth(x+side*13,y+38,18,10,.15);}
        }
        foreach(int side in new[]{0,1})foreach(int foot in new[]{60,114,226,276}){
            int x=side==0?-28:508;
            Column(x,foot,50,10,Tone(face,14),side==0);
        }
        foreach(var (x,y) in Sconces){
            if(dawn)Flush(x,y,x<240?1:-1);
            Rect(x-4,y+3,9,3,Ink);Rect(x-3,y+3,7,2,Brass);Rect(x-1,y+5,3,6,Ink);Rect(x,y+5,1,5,Gold);
            if(dark)continue;
            // Only the side that looks into the hall is lit.
            int side=x<240?1:-1;
            Glow(x+side*3,y-2,13,20,Fire(crypt),dawn?.12:.34);Glow(x+side*9,y+4,16,30,Fire(crypt),dawn?.06:.2);
        }
        if(d.North!=""){
            foreach(int x in new[]{206,274})Column(x,T+3,54,7,Tone(face,20));
            Ledge(198,-45,84,Tone(face,20));
        }
        Doors(d,face);
    }

    /// <summary>In the morning a torch is only a pale spot.</summary>
    int Fire(bool crypt)=>dawn?0xffdcae:crypt?0x8f86ff:0xffa044;
    const int Peach=0xffb894;
    /// <summary>The shaft is warm beside the flame. The light runs down its round side and thins out.</summary>
    void Flush(int x,int y,int side)
    {
        var hue=Hue(0xffcd9a);
        void Warm(int i,int j,float amount)=>c.Tint(x+side*i,y+j,hue,amount);
        for(int j=-5;j<16;j++){
            // It touches the flame, passes the bracket, and stays on the edge that looks into the hall.
            int from=j<2?3:j<4?4:j<8?5:j<11?6:7,wide=j<4?3:j<8?2:1;
            if(j>11 && (j&1)==0)continue;
            for(int i=0;i<wide;i++)Warm(from+i,j,j<4?.5f:j<8?.42f:.32f);
            // One paler step on each side joins it to the stone.
            if(j is >-5 and <8){Warm(from+wide,j,from+wide<8?.2f:0);if(from>4)Warm(from-1,j,.2f);}
        }
    }
    /// <summary>One flat ring of torch light, with a broken edge.</summary>
    void Warmth(int x,int y,int rx,int ry,double amount)
    {
        var hue=Hue(Peach);
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            double d=i*i/(double)(rx*rx)+j*j/(double)(ry*ry);
            if(d<.74 || d<1 && (x+i+y+j&1)==0)c.Tint(x+i,y+j,hue,(float)amount);
        }
    }
    /// <summary>Colour of the hall's walls.</summary>
    int face;
    void Masonry(int face)
    {
        c.Fill(Hue(Tone(face,-74)));
        Slabs(-80,-45,46,360,Tone(face,-58),15);Slabs(514,-45,46,360,Tone(face,-58),15);
        Slabs(-80,288,640,28,Tone(face,-58),14);
        // Left wall in shade, right wall in the light
        Wall(-38,-45,22,324,Tone(face,-30),13);Wall(496,-45,22,324,Tone(face,-6),13);
        Rect(-40,-45,2,330,Tone(face,-10));Rect(-41,-45,1,330,Ink);Rect(518,-45,2,330,Tone(face,20));Rect(520,-45,1,330,Ink);
        Ledge(-40,280,560,Tone(face,2));
        Wall(L,-45,Rt-L,56,face,11);
        Ledge(L,-44,Rt-L,Tone(face,16));Shade(L,-37,Rt-L,4,.35);
        Rect(L,4,Rt-L,7,Tone(face,-24));Rect(L,4,Rt-L,1,Tone(face,26));Rect(L,10,Rt-L,1,Ink);
    }
    // Loose stone over open night. The floor breaks off beyond the last step.
    void Abyss()
    {
        int Lit(int color)=>dawn?(int)(Hue(color).Lerp(Hue(0xe0b49c),.45f).ToRgba32()>>8):color;
        int[] sky=dawn?new[]{0xf6cf9c,0xe8a98c,0xc98790,0x9f7393}:new[]{0x3a2c5e,0x2b2450,0x1e1b3e,0x151430};
        for(int y=-45;y<315;y+=3)for(int x=-80;x<560;x+=4){
            double n=Cloud(x,y,70)+Cloud(x*2,y*2,60)*.4;
            Rect(x,y,4,3,sky[n>1?0:n>.82?1:n>.62?2:3]);
        }
        for(int i=0;i<(dawn?20:150);i++){
            int x=R(640)-80,y=R(360)-45;
            Rect(x,y,1,1,i%3==0?0xe9e4ff:0x8b80c0);
            if(i%19==0){Rect(x-1,y,3,1,0xcfc8ff);Rect(x,y-1,1,3,0xcfc8ff);}
        }
        for(int x=L-8;x<Rt+8;){
            int w=15+R(18),h=14+R(18);
            Rect(x-1,B,w+1,h+1,Ink);Rect(x,B,w-1,h,Lit(0x3a345a));Rect(x,B,w-1,3,Lit(0x6d6494));Rect(x,B+h-5,w-1,5,Lit(0x262243));
            if(R(3)==0){Rect(x+3,B+h+5,7,5,Ink);Rect(x+4,B+h+5,5,4,Lit(0x4d466f));}
            h=5+R(9);
            Rect(x-1,T-h-1,w+1,h+1,Ink);Rect(x,T-h,w-1,h,Lit(0x5a5280));Rect(x,T-h,w-1,1,Lit(0x8f86b8));
            x+=w;
        }
        foreach(int side in new[]{0,1})for(int y=T-4;y<B+6;){
            int h=12+R(14),w=8+R(16),x=side==0?L-w:Rt;
            Rect(x-1,y-1,w+2,h+1,Ink);Rect(x,y,w,h-1,Lit(0x4d466a));Rect(x,y,w,1,Lit(0x827aa8));Rect(x,y+h-4,w,3,Lit(0x2c2749));
            y+=h;
        }
    }
    void Doors(Visit.District d,int face)
    {
        if(d.North!="")Clear(213,-38,54,49);
        if(d.South!=""){
            foreach(int x in new[]{204,267}){Rect(x-1,277,11,20,Ink);Rect(x,278,9,17,Tone(face,-6));Rect(x,278,9,3,Tone(face,40));}
            Clear(213,B,54,37);
        }
        foreach(bool east in new[]{false,true}){
            if((east?d.East:d.West)=="")continue;
            int x=east?Rt:-56;
            foreach(int y in new[]{110,170}){Rect(x-2,y-1,45,11,Ink);Rect(x-1,y,43,8,Tone(face,2));Rect(x-1,y,43,2,Tone(face,38));Rect(x-1,y+6,43,2,Tone(face,-30));}
            Clear(x,120,41,50);
        }
    }

    void Ellipse(int x,int y,int rx,int ry,int color,int w=1)
    {
        int n=(rx+ry)*4;
        for(int i=0;i<n;i++){
            double a=i*Math.Tau/n;
            Rect(x+(int)Math.Round(rx*Math.Sin(a)),y+(int)Math.Round(ry*Math.Cos(a)),w,1,color);
        }
    }
    void Seal(int rx,int ry,int color,bool lit)
    {
        int dim=Tone(color,-34);
        Ellipse(240,146,rx+13,ry+8,dim,2);Ellipse(240,146,rx+9,ry+5,color,2);Ellipse(240,146,rx-9,ry-5,dim);
        for(int i=0;i<42;i++){
            double a=i*Math.Tau/42;
            int x=240+(int)(rx*Math.Sin(a)),y=146+(int)(ry*Math.Cos(a));
            Rect(x-1,y-1,2,3,dim);if(i%2==0)Rect(x-2,y,4,1,dim);
        }
        for(int i=0;i<7;i++){
            double a=i*Math.Tau/7,b=a+3*Math.Tau/7;
            int x=240+(int)((rx-9)*Math.Sin(a)),y=146-(int)((ry-5)*Math.Cos(a));
            Line(x,y,240+(int)((rx-9)*Math.Sin(b)),146-(int)((ry-5)*Math.Cos(b)),dim);
        }
        for(int i=0;i<7;i++){
            double a=i*Math.Tau/7;
            int x=240+(int)(rx*Math.Sin(a)),y=146-(int)(ry*Math.Cos(a));
            Disc(x,y,9,5,Ink);Disc(x,y,8,4,color);Disc(x-1,y,5,2,lit?Relics[i]:dim);
            if(lit)Glow(x,y,26,14,Relics[i],.6);
        }
    }

    void Figure(Visit.Hall h,Visit visit,int pane,bool abyss,bool arms)
    {
        if(arms){
            // Six memorial brasses. A knight's light returns with each seal.
            for(int i=0;i<6;i++){
                int x=82+58*i;
                bool lit=h.Name=="Mastery" || i==Array.IndexOf(visit.Temple.Rooms,h)-2;
                Rect(x-12,68,24,90,Ink);Rect(x-11,69,22,88,Tone(Stone,-26));Rect(x-11,69,22,1,Tone(Stone,20));Rect(x-11,69,1,88,Tone(Stone,6));
                // Dull bronze, let into the stone. Only the light makes it shine.
                int brass=lit?Brass:Tone(0x6b5c5a,dawn?26:0),high=lit?Tone(Brass,40):Tone(brass,15);
                Ellipse(x,80,6,6,brass,2);Rect(x-1,88,3,56,Tone(brass,-6));Rect(x-1,88,1,56,high);Rect(x+2,89,1,55,Tone(Stone,-44));
                Rect(x-7,96,15,3,brass);Rect(x-7,96,15,1,high);Rect(x-7,99,15,1,Tone(Stone,-44));Rect(x-4,146,9,2,brass);Rect(x-6,150,13,1,brass);
                Disc(x,80,3,3,lit?Gold:Tone(Stone,-38));
                if(lit){Rect(x-1,78,2,2,0xfff6cc);Glow(x,82,34,26,0xffcf70,.9);}
            }
            // The sparring line below
            Ellipse(240,206,120,38,Tone(ground,-24),2);Ellipse(240,207,120,38,Tone(ground,14));Ellipse(240,206,112,34,Tone(ground,-14));
            return;
        }
        if(h.Name=="Final Descent"){
            // Broad steps, worn hollow in the middle by everyone who went down.
            int stair=dawn?0x9c8590:0x5b5480;
            Rect(170,T,140,B-T,Tone(stair,-46));
            for(int i=0;i<15;i++){
                int y=T+4+i*17,fall=8-i*2;
                Rect(178,y,124,12,Tone(stair,fall));
                for(int x=178;x<302;x+=31)Rect(x+i%2*13,y+1,1,11,Tone(stair,fall-24));
                Rect(178,y,124,2,Tone(stair,fall+38));Rect(222,y,38,1,Tone(stair,fall+20));
                Rect(218,y+2,44,4,Tone(stair,fall+13));Rect(224,y+6,32,2,Tone(stair,fall+7));
                Rect(178,y+12,124,5,Tone(stair,fall-34));Rect(178,y+15,124,2,Tone(stair,fall-50));
            }
            foreach(int x in new[]{170,302})for(int y=T;y<B;y+=22){
                int n=Math.Min(21,B-y);
                Rect(x,y,8,n,Tone(stair,16));Rect(x,y,8,1,Tone(stair,48));Rect(x,y,1,n,Tone(stair,40));Rect(x+7,y,1,n,Tone(stair,-30));
                if(n>15)Diamond(x+4,y+10,Tone(stair,-22));
            }
            Shade(178,T,6,B-T,.3);Shade(310,T+4,5,B-T-4,.35);
        }else if(h.Name=="Forbidden Archives")Woven(92,102,388,196,dawn?0x4f6f86:0x34506c);
        else if(h.Name=="Memory Vault")Lids();
        else if(abyss)Seal(128,67,dawn?0xa68c94:0x7c62a4,h.Name is "Hall of the Seven" or "The Dream Chamber");
        else if(h.Guardian=="Caelan" || h.Name=="Central Nave")Seal(104,58,0x8a7466,false);
        else if(h.Name=="Observatory"){
            SkyBelow();
            for(int i=0;i<4;i++){
                int r=46+34*i;
                Ellipse(240,146,r,(int)(r*.66),i%2==0?0x9c8a72:0x6d6474,2);
                double a=i*1.9+.6;
                int x=240+(int)(r*Math.Sin(a)),y=146+(int)(r*.66*Math.Cos(a));
                Disc(x,y,6,4,Ink);Disc(x,y,5,3,new[]{0xe0ac54,0x6aa6c8,0xc67a66,0xb9a6e0}[i]);
            }
        }else if(h.Name=="Laboratory")Workshop();
        else if(h.Name=="Prison"){
            foreach(int x in new[]{70,410})Grate(x,196);
        }
        if(h.Name=="Primordial Bridge")for(int i=0;i<9;i++){
            // The span is splitting. Light from below shows in the breaks.
            int x=L+44+i*50,y=i%2==0?T+18:B-10;
            if(x is >190 and <290)continue;
            for(int j=0;j<7;j++){
                int u=x+R(17)-7,v=y+(i%2==0?8:-8);
                Line(x,y,u,v,Ink,4);Line(x,y,u,v,dawn?0xffd890:j<4?0x9d7be0:0x604a98,j<3?2:1);
                x=u;y=v;
            }
            Glow(x,y,30,30,dawn?0xffd890:0x9d7be0,.5);
        }
        if(h.Name=="The Dream Chamber")NoFloor();
        if(h.Name=="The Dream Chamber")for(int i=1;i<7;i++){
            // Roots of the broken seal
            double a=i*Math.Tau/7;
            int x=240+(int)(136*Math.Sin(a)),y=146-(int)(71*Math.Cos(a));
            for(int j=0;j<9;j++){
                int u=x+(int)(11*Math.Sin(a))+R(8)-4,v=y-(int)(6*Math.Cos(a))+R(5)-2;
                Line(x,y,u,v,Ink,5-j/3);Line(x,y,u,v,dawn?0xdfbf74:j<4?0x9a6cc4:0x65488c,j<5?2:1);
                x=u;y=v;
            }
        }
    }
    /// <summary>A small window without sun behind it leaves one short, faint patch.</summary>
    void Reflect(int x,int color)=>Shaft(x-8,T+5,17,26,color,.16,Rt);

    // Small flat traces of what each room was for
    void Litter(Visit.Hall h)
    {
        int[] at={24,46,58,214,83,247,150,226,330,238,398,226,446,206,462,60,30,150,452,120,318,40,136,48};
        if(h.Name=="Memorial Hall")return;
        for(int i=0;i<at.Length;i+=2){
            int x=at[i]+R(12)-6,y=at[i+1]+R(8)-4;
            // Only the edge of the throne room is worn. Its middle stays free for the fight.
            if(h.Name=="Empty Throne" && x is >34 and <430 && y is >34 and <240)continue;
            switch(h.Name){
                case "Forbidden Archives": case "Hall of Records": case "Trial Register":
                    Shade(x+1,y+1,10,8,.4);Rect(x,y,10,7,0xcdb994);Rect(x,y,10,1,0xeadbb6);for(int j=2;j<6;j+=2)Rect(x+2,y+j,5+R(2),1,0x8a755f);
                    if(i%3==0){Shade(x+15,y+5,9,7,.4);Rect(x+13,y+3,9,6,0xb9a482);Rect(x+15,y+5,5,1,0x7c6a58);}
                    break;
                case "Treasury":
                    // Nobody dropped anything where people walk.
                    if(y is <36 or >244)for(int j=0;j<5;j++){int u=x+R(20),v=y+R(7);Rect(u,v+1,3,1,Ink);Rect(u,v,3,1,Tone(Brass,j%2*20-10));}
                    break;
                case "Fountain Garden":
                    if(y is <60 or >216)for(int j=0;j<4;j++){int u=x+R(22),v=y+R(10);Rect(u,v+1,3,1,Ink);Rect(u,v,2+R(2),1,R(3)==0?0xd87a84:Tone(Leaf,20));}
                    break;
                case "Prison":
                    // Straw, but none of it over the two pits
                    for(int j=0;j<9;j++){int u=x+R(22),v=y+R(9);if(v>186 && v<240 && (u is >34 and <100 or >374 and <440))continue;Line(u,v,u+4+R(4),v+R(4)-2,R(2)==0?0x7f6c4c:0x625341);}
                    break;
                case "Laboratory": case "Observatory": case "Memory Vault":
                    if(i%4==0)for(int j=0;j<4;j++)Rect(x+j*4,y+(j%2)*2,3,1,0x8fa0b4);
                    break;
                case "Armory": case "Trial of Force": case "Defense": case "Precision": case "Mobility": case "Endurance": case "Adaptation": case "Mastery": case "Empty Throne": case "Grand Cathedral":
                    // Cuts left by old bouts
                    Line(x,y,x+12+R(8),y+4+R(4),Tone(Slate,-44));Line(x,y+1,x+12,y+6,Tone(Stone,-6));
                    if(i%6==0)Rubble(x+8,y+12,2);
                    break;
                default:
                    if(i%8==0)Rubble(x,y,2);
                    break;
            }
        }
    }

    void Backwall(Visit.Hall h,Visit visit,int face,int pane,bool keep,bool crypt,bool arms)
    {
        bool shafts=true;
        int stained=0;
        // Orange on the ground means danger. A lit window only makes the stone paler.
        bool lamplit=!dawn && !dark && pane==Lamplight;
        int spill=dawn?0xffd58a:lamplit?0xc9b0a6:pane;
        double strength=dawn?.3:lamplit?.11:.2;
        for(int side=0;side<2;side++){
            int a=side==0?-10:290,mid=a+100;
            int[] three={a+30,mid,a+170},four={a+22,a+74,a+126,a+178};
            void Windows(){foreach(int x in three)Lancet(x,1,40,15,pane);}
            switch(h.Name){
                case "Precision":
                    // Large ones for the first week, small ones for the last.
                    for(int k=0;k<4;k++){int n=side*4+k;if(n==6)Gap(four[k],16);else Butt(four[k],new[]{2,1,0,2,0,1,1,2}[n],new[]{3,1,4,0,2,0,0,5}[n]);}
                    shafts=false;break;
                case "Defense":
                    for(int k=0;k<4;k++){
                        int n=side*4+k,hue=n%3==0?Wine:0x41578a;
                        if(n is 1 or 6)DentedShield(four[k],hue);else if(n is 3 or 7)SplitShield(four[k],hue);else if(n==5)Gap(four[k],17);else Shield(four[k],-17,n==2?14:18,hue);
                    }
                    shafts=false;break;
                case "Mobility":
                    for(int x=a+8,k=0;x<a+190;x+=26,k++){
                        // Two pegs without a pair, and one pole that never came back
                        if(k==(side==0?4:1)){foreach(int i in new[]{4,18}){Rect(x+i,-20,4,5,Ink);Rect(x+i,-20,3,3,Brass);Rect(x+i,-20,3,1,Gold);}continue;}
                        Line(x,2,x+22,-34,Ink,6);Line(x,1,x+22,-35,Tone(Wood,20),4);Line(x-1,0,x+21,-36,Tone(Wood,54));
                        if(k==(side==0?1:5))continue;
                        Line(x+22,2,x,-34,Ink,5);Line(x+22,1,x,-35,Tone(Silver,24),2);
                    }
                    shafts=false;break;
                case "Endurance":
                    // Lower to higher, from the wall to the middle
                    for(int k=0;k<4;k++)StepBlock(four[k],side==0?k+1:4-k);
                    shafts=false;break;
                case "Adaptation": case "Mastery":
                    Wheel(mid,-17,20,h.Name=="Mastery"?7:6,h.Name=="Mastery"?Wine:0x5f86a4);
                    // The morning takes the colour of the glass.
                    stained=h.Name=="Mastery"?0xa86a78:0x7aa4bc;
                    three=new[]{mid};Banner(a+34,-36,42,0x5d4d7a,12);Banner(a+166,-36,42,0x5d4d7a,12);
                    break;
                case "Trial Register": case "Hall of Records": case "Forbidden Archives":
                    Shelf(a+8,-36,80,3);Shelf(a+108,-36,80,3);
                    shafts=false;break;
                case "Armory": WallRack(a+8,184,side==0?2:4);shafts=false;break;
                case "Trial of Force":
                    for(int k=0;k<4;k++)if((k+side)%2==0)PracticeBlades(four[k]);else SplitShield(four[k],k<2?Wine:0x41578a);
                    shafts=false;break;
                case "Knight's Chapel":
                    for(int k=0;k<4;k++)if(side==1 && k==1)Votives(four[k]);else Helm(four[k],k+side*2);
                    shafts=false;break;
                case "Prison":
                    for(int k=0;k<2;k++){
                        int x=a+8+k*98;
                        Rect(x-2,-36,88,42,Ink);Rect(x,-34,84,40,0x10141f);Rect(x+4,-4,60,8,0x1d2433);Rect(x+8,-7,26,4,0x4d4a52);
                        for(int i=0;i<84;i+=9){Rect(x+i+1,-34,4,41,Slate);Rect(x+i+1,-34,1,41,0x9298a0);}
                        foreach(int y in new[]{-24,-6}){Rect(x,y,84,4,Slate);Rect(x,y,84,1,0x9298a0);}
                        Rect(x+38,-14,11,10,Ink);Rect(x+39,-13,9,8,Brass);Rect(x+42,-10,2,4,Ink);
                    }
                    shafts=false;break;
                case "Treasury":
                    foreach(int x in new[]{a+30,a+170})Lancet(x,1,40,13,pane);
                    foreach(int x in new[]{a+30,mid,a+170}){
                        for(int i=0;i<44;i++){int u=R(52)-26,v=R(Math.Max(1,17-Math.Abs(u)/2));Rect(x+u-1,9-v,4,3,Tone(Brass,-40));Rect(x+u-1,8-v,3,2,i%3==0?Gold:Brass);}
                        if(x==mid){Rect(x-17,-18,34,24,Ink);Rect(x-16,-17,32,9,Tone(Wood,30));Rect(x-16,-8,32,13,Wood);foreach(int i in new[]{-14,10})Rect(x+i,-17,4,22,Brass);Rect(x-4,-11,8,8,Gold);Rect(x-1,-8,2,3,Ink);}
                        Glow(x,0,40,20,0xffc860,.8);
                    }
                    // The chest in the middle has no window behind it.
                    three=new[]{a+30,a+170};
                    break;
                case "Fountain Garden":
                    Lancet(a+18,1,40,13,pane);Lancet(a+182,1,40,13,pane);three=new[]{a+18,a+182};
                    WallBasin(mid);
                    Ivy(mid-50,-24,6,true);Ivy(mid+48,-24,6,true);
                    break;
                case "Hall of Heroes": case "Empty Throne": case "Grand Cathedral":
                    foreach(int x in four){
                        // The throne and the curtains stand in front of this wall. One window shows between each pair.
                        if(h.Name=="Empty Throne" && x!=(side==0?four[1]:four[2]))continue;
                        if(h.Name=="Empty Throne"){Lancet(side==0?63:417,1,40,9,pane);continue;}
                        if(x==four[1] || x==four[2])Lancet(x,1,40,14,pane);
                        else if(h.Name=="Hall of Heroes")Effigy(x,side*2+(x==four[0]?0:1));
                        else Banner(x,-36,43,keep?Wine:0x41578a,13);
                    }
                    three=h.Name=="Empty Throne"?new[]{side==0?63:417}:new[]{four[1],four[2]};
                    break;
                case "Gilded Vestibule": case "Gallery of Eyes":
                    if(side==1)Pictures(h.Name=="Gallery of Eyes");
                    shafts=false;break;
                case "Ballroom":
                    Panels(a);
                    shafts=false;break;
                case "Laboratory":
                    Glassware(a+30,side);Glassware(a+170,side+2);Wheel(mid,-17,18,7,pane);if(!dawn)Glow(mid,-17,30,28,pane,.4);
                    three=new[]{mid};
                    break;
                case "Memory Vault":
                    Windows();Drawers(a+65,side==0?3:9);Drawers(a+135,side==0?9:1);
                    break;
                case "Observatory":
                    foreach(int x in three){Wheel(x,-17,18,h.Name=="Observatory"?12:7,pane);if(!dawn)Glow(x,-17,30,28,pane,.4);}
                    break;
                case "Trial of Wisdom": case "Trial of Resolve": case "Cathedral Gates":
                    three=new[]{a+22,mid,a+178};Lancet(a+22,1,40,14,pane);Lancet(a+178,1,40,14,pane);
                    Wheel(mid,-17,20,h.Name=="Trial of Resolve"?4:8,h.Name=="Trial of Resolve"?0xc86a34:pane);
                    if(h.Name=="Trial of Resolve")stained=0xd8947c;
                    break;
                case "Memorial Hall":
                    foreach(int x in four)if(side==1 && x==four[1])BareRail(x,13);else Banner(x,-36,43,0x4d6088,13);
                    shafts=false;
                    break;
                default: Windows();break;
            }
            // Slim half columns part the bays.
            if(h.Name is not ("Prison" or "Trial Register" or "Hall of Records" or "Forbidden Archives" or "Mobility" or "Precision" or "Defense" or "Endurance" or "Memory Vault"
                or "Armory" or "Knight's Chapel" or "Trial of Force" or "Hall of Heroes" or "Empty Throne" or "Grand Cathedral" or "Memorial Hall"))
                foreach(int x in new[]{a+65,a+135})
                    Column(x,T,50,5,Tone(face,20),false);
            if(!keep && !arms && h.Name.StartsWith("Tr"))Ivy(side==0?2:478,-28,4);
            if(shafts)foreach(int x in three){
                bool tinted=dawn && stained!=0 && x==mid;
                Shaft(x-14,T+5,30,58,tinted?stained:spill,tinted?.22:strength,Rt);
            }
        }
        if(visit.Current.North!="")return;
        // A closed north wall still has a centre.
        if(h.Name=="Chamber of the Oath" || !keep){Lancet(240,3,46,24,dawn?0xffd98c:0x5f9ac4);Wheel(240,-20,14,7,0x5490b8);Shaft(226,T+5,30,arms?48:58,spill,strength,Rt);foreach(int x in new[]{206,274})Column(x,T+3,54,7,Tone(face,20));}
        else if(crypt){Rect(214,-34,52,42,Ink);Wheel(240,-13,18,7,pane);foreach(int x in new[]{206,274})Column(x,T+3,54,7,Tone(face,20));}
        else{Banner(240,-37,46,Wine,20);foreach(int x in new[]{206,274})Column(x,T+3,54,7,Tone(face,20));}
    }
}
