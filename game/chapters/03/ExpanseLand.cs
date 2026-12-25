using System;
using System.Collections.Generic;
using Godot;
using V=System.Numerics.Vector2;

/// <summary>Names cut into stone. The same number always gives the same name.</summary>
static class NameCut
{
    // Each letter is a few straight cuts on three by five: a chisel makes no round ones.
    static readonly (int X,int Y,int W,int H)[][] letters={
        new[]{(0,0,1,5),(0,0,3,1)},new[]{(2,0,1,5),(0,2,3,1)},new[]{(1,0,1,5)},new[]{(0,0,1,3),(0,3,3,1),(2,3,1,2)},
        new[]{(0,0,3,1),(1,0,1,5)},new[]{(0,4,3,1),(2,1,1,4)},new[]{(0,0,1,5),(2,0,1,5),(0,2,3,1)},new[]{(0,2,3,1),(0,0,1,1),(2,4,1,1)},
        new[]{(0,0,1,5),(0,4,3,1)},new[]{(0,0,3,1),(2,0,1,3),(0,4,3,1)}};
    internal static int Width(int seed)=>(3+(seed*7&0xff)%3)*4-1;
    /// <param name="left">How many cuts are still there. The sand takes the last ones first.</param>
    internal static void Draw(Action<int,int,int,int,string> box,int x,int y,int seed,string dark,string light=null,int left=99)
    {
        int count=3+(seed*7&0xff)%3;
        for(int i=0;i<count;i++)foreach(var (a,b,w,h) in letters[(seed*(i*2+3)+i*i*5&0x7fff)%letters.Length]){
            if(left--<=0)return;
            if(light!=null)box(x+i*4+a+1,y+b+1,w,h,light);
            box(x+i*4+a,y+b,w,h,dark);
        }
    }
}

// The older city shows through the sand: doors for bodies that are not ours, and names on every stone.
internal sealed partial class ThirdLandscape
{
    const string OldInk="2a1d2c";
    static readonly string[] old="4a3a48 6f5c66 95838a bdaeac e6dacb".Split(' ');
    /// <summary>A stone with a name stands every few steps. The live ones wear away while you look.</summary>
    internal static readonly (int X,int Y,int Seed)[] Wearing={(436,210,5),(480,209,23),(172,330,31),(604,320,44)};
    void Older()
    {
        void Stone(int x,int y,int seed)=>Put(x,y,14,24,()=>NameStone(seed),9);
        if(area=="caravan"){
            foreach(var (x,y,_) in Wearing)Stone(x,y,-1);
            foreach(var (x,y,seed) in new[]{(458,206,11),(132,328,17),(214,331,52),(566,322,61),(648,325,13),(724,209,37),(128,208,71)})Stone(x,y,open && seed%2==0?-1:seed);
            Stone(700,212,-1);
            Put(604,203,22,112,()=>TallDoor(96,open),14);
            Seat(232,204);
        }else if(area=="glassdunes"){
            Put(526,199,22,112,()=>TallDoor(96,true),14);
            Put(676,196,20,90,()=>TallDoor(70,open,3),13);
            Put(140,196,24,140,()=>TallDoor(122,open,8),15);
            Put(206,470,22,112,()=>TallDoor(94,open,5),14);
            Stone(250,206,19);Stone(560,330,-1);Stone(262,334,27);
        }else if(area=="tomb"){
            foreach(int side in new[]{-1,1})Stone(410+side*62,30,41+side);
            foreach(var (x,y,seed) in new[]{(168,330,9),(236,334,15),(584,331,29),(656,328,33)})Stone(x,y,open?-1:seed);
        }else{
            foreach(var (x,y,seed) in new[]{(160,331,7),(664,334,39)})Stone(x,y,seed);
        }
        // Names lie in the paving too.
        for(int n=0;n<(area is "caravan" or "glassdunes"?26:80);n++){
            int x=rng.Next(100,W-120),y=rng.Next(8,H-14);
            if(Edge(x,y)>0 || Edge(x+20,y+6)>0)continue;
            NameCut.Draw(B,x,y,rng.Next(900),"8a5138","d9a468");
        }
    }
    void NameStone(int seed)
    {
        // A flat stone, set upright. Low on the left, where the sand comes from.
        for(int j=0;j<20;j++){
            int half=j<3?6+j:9;
            B(-half-1,-20+j,2*half+3,1,OldInk);
            B(-half,-20+j,2*half+1,1,j<2?old[4]:j>16?old[1]:old[2]);
            B(-half,-20+j,3,1,old[3]);B(half-2,-20+j,3,1,old[1]);
        }
        if(seed<0){B(-6,-15,12,9,old[3]);B(-5,-14,10,6,"a99a9b");}
        else NameCut.Draw(B,-NameCut.Width(seed)/2,-14,seed,OldInk,old[4]);
        E(0,1,14,2,"b06140");B(-13,0,9,2,"dc985c");
    }
    /// <summary>Twice as tall as a person, and as wide as one shoulder.</summary>
    void TallDoor(int h,bool ajar,int seed=1)
    {
        for(int k=0;k<3;k++){
            int w=17-k*2,y=-8*(k+1)+4;
            B(-w-1,y-1,2*w+3,9,OldInk);B(-w,y,2*w+1,7,old[1]);B(-w,y,2*w+1,2,old[4]);B(-w,y+2,3,5,old[2]);
        }
        int foot=-20,top=foot-h+12;
        B(-12,top-7,25,foot-top+7,OldInk);
        foreach(int side in new[]{-1,1}){
            int a=side<0?-11:7;
            for(int y=top-6;y<foot;y++){int tone=(y+200)%17==0?1:side<0?3:2;B(a,y,5,1,old[tone]);B(a,y,1,1,old[Math.Min(4,tone+1)]);}
            for(int y=top+4,n=0;y<foot-6;y+=9,n++)for(int j=0;j<3;j++)if((seed*13+n*5+j*3)%4!=0)B(a+1+j,y+j%2*2,1,3,old[0]);
        }
        B(-13,top-11,27,6,OldInk);B(-12,top-10,25,4,old[3]);B(-12,top-10,25,1,old[4]);
        B(-6,top,13,foot-top,OldInk);
        if(ajar){
            B(-5,top,11,foot-top,"08060f");B(-5,top,2,foot-top,"17101f");
            return;
        }
        for(int y=top;y<foot;y++){B(-5,y,11,1,(y+300)%23==0?old[0]:old[1]);B(-5,y,1,1,old[2]);}
        for(int y=top+6,n=0;y<foot-8;y+=8,n++)if(n%4!=2)NameCut.Draw(B,-4,y,(seed+n)*3&~1,OldInk,old[2],5);
        // The handle is where a face would be.
        B(3,top+h/3,2,4,"f0bc71");
    }
    void Seat(int x,int y)
    {
        // A cold fire, a full cup, and a cushion that is still pressed down.
        E(x,y,15,5,"4a2a30");for(int i=0;i<9;i++){double a=i*Math.Tau/9;E(x+(int)(14*Math.Cos(a)),y+(int)(5*Math.Sin(a)),4,3,i%2==0?"8a6a5c":"a98872");}
        L(x-8,y+1,x+7,y-3,"241820",3);L(x-6,y-3,x+8,y+2,"3a262a",3);
        E(x+30,y+3,12,5,Ink);E(x+30,y+2,11,4,"a4453e");E(x+30,y+2,7,2,"74313a");B(x+21,y-1,9,1,"d9785c");
        B(x+45,y-4,8,8,Ink);B(x+46,y-3,6,6,"cfa06e");B(x+46,y-3,6,2,"e9ac68");
    }
    /// <summary>The door that the tower of Sunhaven was built into. People live in the lowest part of it.</summary>
    void Bricked()
    {
        const int x=491,top=62,foot=178;
        B(x-14,top-8,29,foot-top+8,Ink);
        foreach(int side in new[]{-1,1}){
            int a=side<0?x-13:x+8;
            for(int y=top-7;y<foot;y++){int tone=(y+200)%17==0?1:side<0?3:2;B(a,y,6,1,old[tone]);B(a,y,1,1,old[Math.Min(4,tone+1)]);}
            for(int y=top+6,n=0;y<foot-8;y+=10,n++)for(int j=0;j<3;j++)if((n*5+j*3)%4!=0)B(a+1+j,y+j%2*2,1,3,old[0]);
        }
        B(x-15,top-12,31,6,Ink);B(x-14,top-11,29,4,old[3]);B(x-14,top-11,29,1,old[4]);
        B(x-7,top,15,foot-top,"08060f");
        if(open){
            // The bricks are out, and piled up beside the wall.
            for(int j=0;j<6;j++)for(int i=0;i<4-j/3;i++){B(x+18+i*8,foot-1-j*5,8,5,Ink);B(x+18+i*8,foot-1-j*5,7,4,(i+j)%3==0?"c98657":"a8603f");B(x+18+i*8,foot-1-j*5,7,1,"e8ad78");}
            return;
        }
        for(int j=0,y=top;y<foot-28;y+=5,j++)for(int i=-1;i<2;i++){
            int a=Math.Max(x-6,x-6+i*8+j%2*4),b=Math.Min(x+7,x+1+i*8+j%2*4);
            if(b>a){B(a,y,b-a,4,(i+j*2)%5==0?"c98657":"a8603f");B(a,y,b-a,1,"d99a68");}
        }
        B(x-7,foot-29,15,29,Ink);for(int i=0;i<4;i++)B(x-6+i*3+i/2,foot-27,3,27,i%2==0?"8d4c38":"733c33");
        B(x-6,foot-20,13,2,Ink);B(x+4,foot-13,2,2,Brass);
    }
}

internal sealed partial class ThirdHall
{
    readonly bool open;
    void Cut(int x,int y,int seed,string dark,string light,int left=99)=>NameCut.Draw((a,b,w,h,hue)=>Box(a,b,w,h,hue),x,y,seed,dark,light,left);
    /// <summary>A door as tall as the wall, and thinner than a person.</summary>
    void Narrow(int x,int foot,int top,bool ajar,int seed)
    {
        Box(x-9,top-2,19,foot-top+2,"1a121e");
        foreach(int side in new[]{-1,1}){
            int a=side<0?x-8:x+5;
            Box(a,top-1,4,foot-top+1,side<0?"95838a":"6f5c66");Box(a,top-1,1,foot-top+1,side<0?"bdaeac":"95838a");
            for(int y=top+3,n=0;y<foot-4;y+=7,n++)if((seed+n)%4!=0)Box(a+1+(seed+n)%2,y,1,4,"4a3a48");
        }
        Box(x-10,top-4,21,4,"1a121e");Box(x-9,top-3,19,2,"bdaeac");
        Box(x-4,top,9,foot-top,ajar?"050308":"54444f");
        if(ajar){Box(x-4,top,1,foot-top,"1a121e");return;}
        Box(x-4,top,1,foot-top,"7d6a74");
        for(int y=top+4,n=0;y<foot-6;y+=7,n++)if((seed+n)%3!=0)Cut(x-3,y,(seed*5+n)&~1,"2a1d2c",null,4);
        Box(x+3,top+(foot-top)/3,1,3,"f0bd69");
    }
    /// <summary>The king had every stone cut. The smooth ones had a name once.</summary>
    void Names()
    {
        bool street=room.Name=="The Older City";
        if(street){
            // A street that goes up, seen from the bottom of it.
            Bricks(View.Left,View.Top,View.Width,Top-View.Top-6,0);
            for(int i=0;i<15;i++){
                int x=-4+i*35,up=i*7%4*6;
                if(x is >196 and <286)continue;
                Narrow(x,Top-9-(i%3==1?17:0),View.Top+3+up/2,i%5==2 || open && i%4==1,i);
            }
            foreach(int side in new[]{-1,1})for(int i=0;i<3;i++)Narrow(240+side*(7+i*12)-(side<0?0:1),Top-9,View.Top+2+i*3,false,i+20);
            Table();
        }else foreach(int x in new[]{65,415}){
            Box(x-15,View.Top,31,Top-View.Top-8,wall[2]);
            Narrow(x,Top-1,View.Top+4,open,x);
        }
        // One name to a stone, and never over a joint or the border.
        int shown=0;
        for(int n=0;n<900 && shown<(street?20:52);n++){
            var slab=slabs[random.Next(slabs.Count)];
            int seed=random.Next(900),width=NameCut.Width(seed),x=slab.Position.X,y=slab.Position.Y,w=slab.Size.X,h=slab.Size.Y;
            if(w<width+7 || h<13 || used.Contains((x,y)) || x<Left+21 || x+w>Right-21 || y<Top+24 || y+h>Bottom-18)continue;
            bool calm=x+w>70 && x<410 && y+h>50 && y<235;
            if(calm && n%4!=0 || Inlaid(x+w/2,y+h/2))continue;
            used.Add((x,y));shown++;
            // Nothing is left of some of them but a clean place in the stone.
            if(seed%4==0 || open && seed%4==1){
                int part=Math.Min(w-8,28),a=x+4+random.Next(w-7-part);
                Box(a,y+4,part,h-8,stone[2]);Box(a+1,y+5,part-1,h-9,stone[calm?3:4]);Box(a+1,y+5,part-1,h-10,stone[3]);
                continue;
            }
            Cut(x+3+random.Next(w-width-6),y+4+random.Next(h-12),seed,stone[0],calm?null:stone[4]);
        }
        // Two signs fit between the column and the wall. The bands of the column stay clear.
        for(int k=0;k<14;k++)for(int side=0;side<2;side++){
            int y=Top+4+k*20,band=(y-Top-13+66)%66;
            if(y is >100 and <184 || band is <24 or >58)continue;
            NameCut.Draw((a,b,w,h,hue)=>{if(side==0?a+w<=Left-30:a+w<=Right+38)Box(a,b,w,h,hue);},side==0?Left-37:Right+31,y,random.Next(900),wall[0],wall[4]);
        }
    }
    readonly System.Collections.Generic.HashSet<(int,int)> used=new();
    // The ground of an inlay keeps its own marks.
    bool Inlaid(int x,int y)=>room.Name switch{
        "Tomb Gate"=>(x-240)*(x-240)/12000f+(y-145)*(y-145)/6800f<1,
        "Caravan Ledger"=>x is >75 and <410 && y is >50 and <240,
        "Royal Passage"=>(x-240)*(x-240)/14400f+(y-145)*(y-145)/8100f<1,_=>false};
    void Table()
    {
        // Six chairs, and a table that a person could walk under.
        for(int i=0;i<3;i++)foreach(int side in new[]{-1,1}){
            int x=240+side*(14+i*23),push=open && side>0 && i==1?9:0;
            Dark(x-6,Top+33+push,14,3,.4f);
            foreach(int a in new[]{x-5,x+4}){Box(a-1,Top-9+push,3,43,"1a121e");Box(a,Top-8+push,1,41,"95838a");}
            Box(x-5,Top+12+push,10,3,"1a121e");Box(x-4,Top+12+push,8,2,"bdaeac");
            for(int j=0;j<2;j++)Box(x-4,Top-6+push+j*6,8,2,"6f5c66");
        }
        foreach(int a in new[]{160,318}){Box(a-1,Top+4,5,37,"1a121e");Box(a,Top+4,3,36,"95838a");Box(a,Top+4,1,36,"bdaeac");}
        Box(152,Top+1,177,8,"1a121e");Box(153,Top+2,175,5,"95838a");Box(153,Top+2,175,2,"e6dacb");
        for(int i=0;i<6;i++){int x=168+i*28;Box(x-1,Top-10,5,12,"1a121e");Box(x,Top-9,3,11,"cf8a58");Box(x,Top-9,1,11,"f0bd8c");}
        Dark(154,Top+9,172,3,.35f);
    }
}

public partial class Room
{
    string wearingArea;
    float wearingSince;
    /// <summary>One name after another loses its cuts to the sand. It takes ten seconds, and none of them come back while you stay.</summary>
    int Worn(int place)=>(int)Math.Max(0,10-(clock-wearingSince-3-place*4)*1.1f);
    void Sand(int x,int y,int place)
    {
        float t=clock-wearingSince-3-place*4;
        if(t is <0 or >9.5f)return;
        for(int i=0;i<5;i++){float fall=(clock*1.4f+i*.2f)%1;Box(x-6+i*3+(int)(fall*4),y+(int)(fall*13),1,1,i%2==0?"f0c080":"c98a58");}
    }
    void Here()
    {
        if(wearingArea==visit.Progress.Area)return;
        wearingArea=visit.Progress.Area;wearingSince=clock;
    }
    void ExpanseStands(string area,Action<int,Action> stand)
    {
        if(!visit.InExpanse)return;
        Here();
        if(area=="caravan"){
            for(int i=0;i<ThirdLandscape.Wearing.Length;i++){
                var (x,y,seed) =ThirdLandscape.Wearing[i];
                int place=i;
                NameCut.Draw(Box,x-NameCut.Width(seed)/2-cx,y-14-cy,seed,"2a1d2c","e6dacb",Worn(place));
                Sand(x-cx,y-12-cy,place);
            }
            stand(204,()=>{
                // Layla's stone. One letter is left, until somebody cuts the rest.
                int x=548-cx,y=204-cy;
                frame.Contact(x+1,y,10,4,.46f);
                Box(x-11,y-23,23,24,"2a1d2c");Box(x-10,y-22,21,22,"95838a");Box(x-10,y-22,21,2,"e6dacb");Box(x-10,y-22,3,22,"bdaeac");Box(x+8,y-20,3,20,"6f5c66");
                Box(x-7,y-15,1,7,"2a1d2c");Box(x-7,y-9,4,1,"2a1d2c");
                if(!visit.LaylaBack){for(int i=0;i<3;i++)Box(x-1+i*4,y-13+i%2*2,2,2,"837279");return;}
                NameCut.Draw(Box,x-2,y-15,15,"2a1d2c","e6dacb",9);
                float glow=.25f+.15f*MathF.Sin(clock*2);frame.Glow(x,y-12,20,16,Canvas.Ink("ffc45e"),glow);
            });
        }
        if(area!="sunhaven")return;
        // Everybody wears a tag. The sand is in all of them.
        foreach(var one in Visit.Sights)if(one.Area==area && one.Art!="" && one.Stands(visit)){
            int x=(int)one.At.X-cx,y=(int)one.At.Y-cy;
            bool blank=one.Name!="Idris" && x+cx==640;
            stand((int)one.At.Y+1,()=>{if(blank)Fading(x,y);Tag(x+1,y-(one.Art=="10"?13:19),blank);});
        }
        stand(286,()=>Tag(499-cx,266-cy,false));
    }
    void Tag(int x,int y,bool blank)
    {
        Box(x-1,y-3,1,3,"3a2430");Box(x+3,y-3,1,3,"3a2430");
        Box(x-3,y-1,9,6,"2a1d2c");Box(x-2,y,7,4,"e8cfa4");Box(x-2,y,7,1,"fff0cf");
        if(!blank){Box(x-1,y+1,1,2,"4a2a2a");Box(x+1,y+1,1,2,"4a2a2a");Box(x+3,y+2,1,1,"4a2a2a");}
    }
    /// <summary>There is not enough left of this person to stop the light.</summary>
    void Fading(int x,int y)
    {
        int left=Math.Max(View.Left,x-20),top=Math.Max(View.Top,y-46);
        for(int b=top;b<Math.Min(View.Bottom,y+3);b++){
            bool gap=Mathf.PosMod(b+(int)(clock*5),7)<2;
            for(int a=left;a<Math.Min(View.Right,x+20);a++){
                int u=a+cx,v=b+cy;
                if(u<0 || v<0 || u>=landscape.GetWidth() || v>=landscape.GetHeight())continue;
                frame.Tint(a,b,landscape.GetPixel(u,v),gap?.75f:.42f);
            }
        }
    }
    /// <summary>Long, narrow feet, with a stride of three steps. They come from the tomb and do not go back.</summary>
    void LongPrints(V[] way,int dx,int dy)
    {
        int side=1;
        for(int i=0;i+1<way.Length;i++){
            var step=way[i+1]-way[i];
            float length=step.Length();
            step/=length;
            var across=new V(-step.Y,step.X);
            for(float d=12;d<length;d+=44){
                var p=way[i]+step*d+across*(8*side);side=-side;
                void Mark(float along,float over)=>
                    frame.Tint((int)MathF.Round(p.X+step.X*along+across.X*over)-dx,(int)MathF.Round(p.Y+step.Y*along*.85f+across.Y*over)-dy,Canvas.Ink("1d0f1c"),.6f);
                for(int k=-12;k<=7;k++){
                    float half=k<-11?1:k<-7?2:k<0?1:k<2?2:3;
                    for(float j=-half;j<=half;j++)Mark(k,j);
                }
                // Six toes.
                for(int j=0;j<6;j++)for(int k=0;k<(j is 0 or 5?3:5);k++)Mark(9+k,(j-2.5f)*2*(1+k*.06f));
            }
        }
    }
    /// <summary>The warm stone and the cord work here too.</summary>
    void FarAnswers()
    {
        StoneAnswers(Math.Clamp(clock-lastLife,0,.05f));lastLife=clock;
    }
    /// <summary>What lies on the ground of the desert, under everybody's feet.</summary>
    void ExpanseLife(string area)
    {
        FarAnswers();
        if(!visit.InExpanse || !visit.DoorOpen || visit.Progress.Blessed)return;
        if(area is "tomb" or "glassdunes")LongPrints(new V[]{new(410,0),new(410,520)},cx,cy);
        if(area=="sunhaven")LongPrints(new V[]{new(410,0),new(410,206),new(484,214),new(491,186)},cx,cy);
    }
    void ExpanseHall()
    {
        Here();
        string area=visit.Progress.Area;
        for(int i=0;i<3;i++){
            // Three names on the wall lose their cuts while you stand there.
            int x=new[]{128,336,474}[i],seed=i*17+4+visit.Chamber.X*5;
            Box(x-10,-49,21,9,"24161f");Box(x-9,-48,19,7,"a86c46");
            NameCut.Draw(Box,x-NameCut.Width(seed)/2,-47,seed,"24161f",null,Worn(i));
            Sand(x,-41,i);
        }
        if(visit.Hidden(Visit.OlderCity) && area=="tomb/4"){
            // No name, no door. The stone is as smooth as an egg.
            int x=Arena.Right+1;
            frame.BlendRect(smoothStone??=SmoothStone(),new(0,0,41,99),new(x,92));
            for(int i=0;i<5;i++)frame.Tint(x+10+i*4,128+i%3*5,Canvas.Ink("8a5f48"),.6f);
            if(visit.CordAgrees)frame.Glow(x+18,140,30,54,Canvas.Ink("ffe0a8"),.14f+.12f*MathF.Sin(clock*2.4f));
        }
        if(!visit.DoorOpen)return;
        if(area=="tomb/5"){
            // What he kept shut. It goes on above the roof.
            for(int i=0;i<4;i++)frame.Tint(222+i,0,Canvas.Ink("08060f"),.5f);
            Box(224,View.Top,33,Arena.Top-View.Top,"1a121e");
            Box(225,View.Top,7,Arena.Top-View.Top,"95838a");Box(225,View.Top,1,Arena.Top-View.Top,"e6dacb");Box(249,View.Top,7,Arena.Top-View.Top,"6f5c66");
            for(int y=View.Top+4;y<Arena.Top-5;y+=8){Box(227+y%3,y,1,5,"4a3a48");Box(251+y%2*2,y,1,5,"4a3a48");}
            Box(232,View.Top,17,Arena.Top-View.Top,"040208");
            for(int j=0;j<30;j++)for(int k=-16;k<=16;k++)if(MathF.Abs(k)<9+j*.4f)frame.Tint(240+k,Arena.Top+j,Canvas.Ink("040208"),.5f*(1-j/30f));
        }
        if(!visit.Progress.Blessed && area is "tomb/5" or "tomb/4" or "tomb/1" or "tomb/0")LongPrints(new V[]{new(240,Arena.Top),new(240,Arena.Bottom)},0,0);
    }
    static Canvas smoothStone;
    // Three broad planes with borders that bend, and one slow sheen. Only the foot is worn.
    static Canvas SmoothStone()
    {
        var c=new Canvas(41,99);
        // Its shadow falls on the wall to the right. The lamp below keeps its light.
        c.FillRect(new(38,3,3,96),new(Canvas.Ink("12142b"),.5f));c.FillRect(new(28,96,10,3),new(Canvas.Ink("12142b"),.5f));
        c.FillRect(new(0,0,38,96),Canvas.Ink("24161f"));
        for(int j=0;j<94;j++)for(int i=0;i<36;i++){
            float left=6+1.6f*MathF.Sin(j*.055f+.6f),right=27+1.8f*MathF.Sin(j*.043f+2.2f),sheen=i*1.3f+j*.4f-41+1.5f*MathF.Sin(j*.09f);
            string hue=i<left?"d3a27c":i>=right?"96694f":MathF.Abs(sheen)<5?"bf906c":"b98a68";
            int worn=2+(int)(3*ThirdLandscape.Drift(i,3,7,83));
            if(j>=94-worn)hue=i<left?"b98a68":i>=right?"6e4a3c":"96694f";
            if(j<2)hue=i<right?"e0b48c":"b98a68";
            c.SetPixel(i+1,j+1,Canvas.Ink(hue));
        }
        return c;
    }
    bool ExpanseOddity(string name,int x,int y)
    {
        if(name==Visit.Chisel){
            frame.Contact(x+2,y,11,3,.5f);
            Oval(x-4,y-4,7,5,"2a1d2c");Oval(x-4,y-5,6,4,"8a5a44");Box(x-8,y-10,8,3,"2a1d2c");Box(x-7,y-9,6,1,"cd9468");
            foreach(var (a,b) in new[]{(5,-2),(10,0)}){Box(x+a-3,y+b-4,8,5,"2a1d2c");Box(x+a-2,y+b-3,6,3,"bdaeac");Box(x+a-2,y+b-3,6,1,"e6dacb");}
            Stroke(x-1,y-6,x+7,y-13,3,"2a1d2c");Stroke(x-1,y-6,x+3,y-10,1,"c98a58");Stroke(x+3,y-10,x+7,y-13,1,"dfe8ee");
            return true;
        }
        if(name!=Visit.MeasuringCord)return false;
        frame.Contact(x,y,9,3,.5f);
        Oval(x,y-4,9,5,"2a1d2c");Oval(x,y-5,8,4,"d9b06c");Oval(x,y-5,4,2,"6e4a34");Oval(x,y-5,3,1,"2a1d2c");
        Stroke(x+7,y-3,x+17,y+1,2,"d9b06c");
        for(int i=0;i<4;i++)Box(x-6+i*7,y-7+i%2*4,2,2,"a4453e");
        return true;
    }
    V cordAt;
    int cordStop;
    float cordSince=float.MaxValue;
    /// <summary>The measuring cord. Stop, and it says how many paces it is to the nearest wall.</summary>
    partial void CordAnswers()
    {
        if(!visit.Holds(Visit.MeasuringCord))return;
        if(V.Distance(cordAt,visit.Feet)>1){cordAt=visit.Feet;cordSince=clock;return;}
        float t=clock-cordSince;
        if(t<.35f)return;
        if(cordSince!=float.MaxValue && lastMeasured!=cordSince){lastMeasured=cordSince;cordStop++;}
        bool agrees=visit.CordAgrees;
        if(visit.Hero.Fight is {Cleared:false} || visit.Line!="" || !agrees && (t>1.9f || !visit.InExpanse))return;
        bool hall=visit.Chamber!=null;
        int x=(int)visit.Feet.X-(hall?0:cx),y=(int)visit.Feet.Y-(hall?0:cy)-58,number=visit.Paces(cordStop);
        string text=number.ToString();
        int wide=text.Length*6+7;
        Box(x-wide/2-1,y-2,wide+2,13,"2a1d2c");Box(x-wide/2,y-1,wide,11,agrees?"ffe0a0":"d9b06c");
        for(int i=0;i<text.Length;i++)Number(text[i]-'0',x-text.Length*3+1+i*6,y+1,agrees?"9a2f2a":"3a2430");
        Stroke(x,y+11,x+3,y+17,1,"d9b06c");
        if(agrees)frame.Glow(x,y+4,26,18,Canvas.Ink("ffc45e"),.35f+.2f*MathF.Sin(clock*5));
    }
    float lastMeasured=-1;
    void Number(int n,int x,int y,string hue)
    {
        // Seven strokes, like the marks on a surveyor's post.
        int on=new[]{0x77,0x24,0x5d,0x6d,0x2e,0x6b,0x7b,0x25,0x7f,0x6f}[n];
        if((on&1)!=0)Box(x,y,4,1,hue);if((on&2)!=0)Box(x,y,1,4,hue);if((on&4)!=0)Box(x+3,y,1,4,hue);
        if((on&8)!=0)Box(x,y+3,4,1,hue);if((on&16)!=0)Box(x,y+3,1,4,hue);if((on&32)!=0)Box(x+3,y+3,1,4,hue);if((on&64)!=0)Box(x,y+6,4,1,hue);
    }
}
