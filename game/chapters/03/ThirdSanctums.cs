using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public partial class Room
{
    Canvas thirdMasonry;
    /// <param name="Open">The way out of the lake or the desert is free.</param>
    readonly record struct Masonry(string Area,bool Open);
    // The old hall stays on the screen while the next one is painted, so there are two.
    Several<Masonry,Canvas> thirdBaked;
    Several<Masonry,Canvas> ThirdBaked=>thirdBaked??=new(2,facts=>{
        var (site,room)=Visit.Indoor(facts.Area);
        return new ThirdHall(room,site.Door=="undertow",site.Door=="tomb",facts.Open).Paint(Visit.Country(facts.Area));
    },old=>{if(old!=thirdMasonry)Canvas.Retire(old);});
    Masonry MasonryNow(string area)=>new(area,Visit.Indoor(area).Site.Door switch{"undertow"=>false,"tomb"=>visit.DoorOpen,_=>visit.LakeClear});
    partial void ThirdAhead(string area)
    {
        // The rooms of the three guardians have walls of their own.
        var (site,room)=Visit.Indoor(area);
        if(site.Door is "undertow" or "tomb" or "glacier" && room.Guardian=="")ThirdBaked.Promise(MasonryNow(area),art);
    }

    void SanctuaryStone(bool sea,bool sand)
    {
        thirdMasonry=Veiled(ThirdBaked,MasonryNow(visit.Progress.Area),thirdMasonry??Night());
        // Door bars and locks are dynamic and already rendered by DrawHall.
        void Copy(int x,int y,int right,int bottom)=>frame.BlitRect(thirdMasonry,new(x,y,right-x,bottom-y),new(x,y));
        const int west=Arena.Left-40,east=Arena.Right+41,north=Arena.Top-52,south=Arena.Bottom+36;
        var here=visit.Current;
        Copy(View.Left,View.Top,View.Right,north);
        Copy(View.Left,north,213,Arena.Top);Copy(267,north,View.Right,Arena.Top);
        if(here.North=="")Copy(213,north,267,Arena.Top);
        Copy(View.Left,Arena.Top,View.Right,120);
        Copy(here.West==""?View.Left:Arena.Left,120,here.East==""?View.Right:Arena.Right,170);
        if(here.West!="")Copy(View.Left,120,west,170);
        if(here.East!="")Copy(east,120,View.Right,170);
        Copy(View.Left,170,View.Right,Arena.Bottom);
        Copy(View.Left,Arena.Bottom,213,south);Copy(267,Arena.Bottom,View.Right,south);
        if(here.South=="")Copy(213,Arena.Bottom,267,south);
        Copy(View.Left,south,View.Right,View.Bottom);
        if(sea)Swell();
        if(sand)ExpanseHall();
        // Flames, sea lamps or cold candles stand beside the north door.
        foreach(int x in new[]{193,287})for(int k=-2;k<=2;k++){
            int h=8+(int)(Math.Sin(clock*7+k*1.9+x)*3)-Math.Abs(k)*2;
            Box(x+k*2-1,-17-h,2,h,sea?"3fb7b0":sand?"ef7f39":"6fbfe8");
            if(Math.Abs(k)<2)Box(x+k*2-1,-17-h/2,2,h/2,sea?"c6fff0":sand?"ffe28a":"eefcff");
        }
        for(int i=0;i<26;i++){
            // Rising bubbles of light, drifting gold dust or falling snow.
            int x=Arena.Left+(int)((i*97+clock*(sea?2:sand?5:7)+9*Math.Sin(clock*.6+i))%500);
            int y=Arena.Top+(int)(((i*61+clock*(sea?-7:sand?3:13))%250+250)%250);
            if(Math.Sin(clock*.8+i*2)>.1)Box(x,y,1,1,sea?"62a8a3":sand?"c4915e":"b9dbea");
        }
    }
}

/// <summary>One guardian hall, baked for the whole window. Walls stand on the edges of the walkable floor.</summary>
internal sealed partial class ThirdHall:ThirdForm
{
    readonly bool sea,sand;
    readonly Visit.Hall room;
    readonly Random random;
    readonly string[] stone,wall;
    readonly string trim,glint,edge;
    const int Left=Arena.Left,Right=Arena.Right,Top=Arena.Top,Bottom=Arena.Bottom;

    internal ThirdHall(Visit.Hall room,bool sea,bool sand,bool open):base(Canvas.Raw())
    {
        this.room=room;this.sea=sea;this.sand=sand;this.open=open;
        random=new Random(73*room.X+311*room.Y);
        // Joint, shadow, two middles, light, glint.
        stone=(sea?"152833 1f3742 28444d 2d4c54 3b626a 4d7b7f":sand?"331f2a 4a2e34 5b3b3a 664240 80543f a06a49":"1a2540 283854 33455f 3a4f6a 4e6884 6d8ca6").Split(' ');
        wall=(sea?"0e1c29 1a323d 27474f 335a60 548079 7fa99b":sand?"24161f 422831 5d3a38 774b3f a86c46 d99c5c":"131b31 24324d 344864 456080 6d8da8 a9c8d8").Split(' ');
        trim=sea?"78948b":sand?"c4874d":"8baec5";
        glint=sea?"73d6cc":sand?"ffce76":"b4e5ff";
        edge=stone[0];
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Dark(int x,int y,int w,int h,float amount)
    {
        uint night=Canvas.Bits("0b0d1f");
        int from=Math.Max(x,View.Left),to=Math.Min(x+w,View.Right),end=Math.Min(y+h,View.Bottom);
        if(to<=from)return;
        for(int b=Math.Max(y,View.Top);b<end;b++)Canvas.Mix(sheet.Pixels.AsSpan((b-View.Top)*View.Width+from-View.Left,to-from),night,Canvas.Weight(amount));
    }
    internal Canvas Paint(Visit.District doors)
    {
        Box(View.Left,View.Top,View.Width,View.Height,wall[0]);
        Floor();
        North();
        Side(true);Side(false);
        South();
        Edges();
        if(sea)Pews();
        if(sand)Names();
        if(!sea && !sand)FloorWindow();
        Light();
        Frames(doors);
        return sheet;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Floor()
    {
        int row=sand?18:sea?13:15;
        for(int y=Top;y<Bottom;y+=row)for(int x=Left-random.Next(20);x<Right;){
            int w=random.Next(row+6,3*row),h=Math.Min(row,Bottom-y);
            int from=Math.Max(x,Left),to=Math.Min(x+w,Right);
            x+=w;
            if(to-from<2)continue;
            w=to-from;
            // Stones near the middle are calm. Worn and lifted ones lie along the walls.
            bool calm=from>70 && to<410 && y>50 && y<235;
            string body=stone[random.Next(calm?5:4)==0?3:2];
            if(!calm && random.Next(5)==0)body=stone[1];
            Box(from,y,w,h,stone[0]);Box(from+1,y+1,w-1,h-1,body);
            Box(from+1,y+1,w-2,1,stone[calm?3:4]);Box(from+1,y+1,1,h-2,stone[3]);
            Box(from+2,y+h-1,w-2,1,stone[1]);
            if(random.Next(3)==0 && w>12)Box(from+random.Next(2,w-9),y+random.Next(3,Math.Max(4,h-3)),random.Next(3,8),1,random.Next(2)==0?stone[1]:stone[3]);
            if(!calm && random.Next(6)==0 && w>10){
                int a=from+random.Next(4,w-5);
                Line(a,y+1,a+random.Next(-5,5),y+h-2,1,stone[0]);
            }
        }
        // A pale border course frames the fighting floor.
        for(int side=0;side<2;side++){
            int x=side==0?Left+13:Right-18,y=side==0?Top+17:Bottom-16;
            Box(x,Top+17,5,Bottom-Top-28,stone[0]);Box(x+1,Top+18,3,Bottom-Top-30,stone[3]);Box(x+1,Top+18,1,Bottom-Top-30,stone[4]);
            Box(Left+13,y,Right-Left-26,5,stone[0]);Box(Left+14,y+1,Right-Left-28,3,stone[3]);Box(Left+14,y+1,Right-Left-28,1,stone[4]);
        }
        for(int k=0;k<4;k++){
            int x=k%2==0?Left+15:Right-16,y=k<2?Top+19:Bottom-14;
            Oval(x,y,6,5,stone[0]);Oval(x,y,5,4,stone[4]);Oval(x,y,2,2,trim);
        }
        // Recessed inlay, low enough contrast to leave the targeting rings distinct.
        int count=sea?8:sand?7:6;
        for(int layer=1;layer>=0;layer--){
            string hue=layer==1?stone[0]:stone[4];
            for(int i=0;i<count;i++){
                double a=i*Math.Tau/count;
                for(int s=-1;s<=1;s+=2){
                    int x=240+(int)(82*Math.Sin(a)),y=145+layer+(int)(60*Math.Cos(a));
                    int u=240+(int)(35*Math.Sin(a+s*.43)),v=145+layer+(int)(25*Math.Cos(a+s*.43));
                    Line(x,y,u,v,2,hue);Line(u,v,240,145+layer,1,hue);
                }
            }
            for(int i=0;i<220;i++){
                double a=i*Math.Tau/220;
                if(i%11>1)Box(240+(int)(96*Math.Cos(a)),145+layer+(int)(71*Math.Sin(a)),2,1,hue);
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Bricks(int x,int y,int w,int h,int lift)
    {
        for(int b=0;b<h;b+=9)for(int a=-random.Next(12);a<w;){
            int width=random.Next(14,29),from=Math.Max(a,0),to=Math.Min(a+width,w),tall=Math.Min(9,h-b);
            a+=width;
            if(to-from<2)continue;
            Box(x+from,y+b,to-from,tall,wall[0]);
            Box(x+from+1,y+b,to-from-1,tall-1,wall[random.Next(4)==0?1+lift:2]);
            Box(x+from+1,y+b,to-from-2,1,wall[3]);
            if(tall>5)Box(x+from+1,y+b+tall-2,to-from-1,1,wall[1]);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void North()
    {
        Bricks(View.Left,View.Top,View.Width,Top-View.Top-6,0);
        Dark(View.Left,View.Top,View.Width,9,.5f);Dark(View.Left,View.Top+9,View.Width,5,.25f);
        // The skirting and the shadow at the foot of the wall.
        Box(Left-4,Top-8,Right-Left+8,8,wall[0]);Box(Left-4,Top-7,Right-Left+8,4,wall[3]);Box(Left-4,Top-7,Right-Left+8,1,wall[5]);
        for(int x=Left;x<Right;x+=22)Box(x,Top-6,1,4,wall[1]);
        Dark(Left,Top,Right-Left,5,.5f);Dark(Left,Top+5,Right-Left,5,.28f);
        for(int side=0;side<2;side++)for(int i=0;i<4;i++){
            int a=side==0?14+i*51:466-i*51,post=side==0?a+25:a-25;
            Pilaster(post);
            Niche(a);
        }
        Pilaster(-11);Pilaster(491);
        for(int side=0;side<2;side++)Brazier(side==0?193:287);
    }
    void Pilaster(int x)
    {
        Box(x-6,View.Top,13,Top-View.Top-1,wall[0]);
        Box(x-5,View.Top,11,Top-View.Top-2,wall[2]);
        Box(x-5,View.Top,3,Top-View.Top-2,wall[4]);Box(x-1,View.Top,1,Top-View.Top-4,wall[1]);Box(x+2,View.Top,1,Top-View.Top-4,wall[1]);
        Box(x+4,View.Top,2,Top-View.Top-2,wall[1]);
        Box(x-8,-37,17,6,wall[0]);Box(x-7,-36,15,3,wall[4]);Box(x-7,-36,15,1,wall[5]);
        Box(x-8,Top-9,17,9,wall[0]);Box(x-7,Top-8,15,6,wall[3]);Box(x-7,Top-8,15,1,wall[5]);
        Dark(x+7,-31,4,Top+20,.32f);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Niche(int a)
    {
        // Each house keeps its own window: sea glass, a sun disc or arrow slits.
        for(int j=-13;j<=13;j++){
            int rise=sand?0:sea?(int)(Math.Pow(Math.Abs(j)/13.0,1.6)*13):Math.Abs(j);
            Box(a+j,-37+rise,1,37-rise,wall[0]);
            if(Math.Abs(j)<12)Box(a+j,-35+rise,1,34-rise,j<-8?wall[1]:wall[4]);
            if(Math.Abs(j)<9)Box(a+j,-32+rise,1,30-rise,"080b19");
        }
        if(sea){
            for(int j=-7;j<=7;j++){
                int top=-29+(int)(Math.Pow(Math.Abs(j)/13.0,1.6)*13);
                for(int y=top;y<-4;y++){
                    int pane=(y+40)/7+(j+9)/5;
                    Box(a+j,y,1,1,(j+9)%5==0 || (y+40)%7==0?"17323d":pane%4==0?"b8f0dd":pane%4==1?"58bfb9":pane%4==2?"3a96a0":"78d3c4");
                }
            }
            Oval(a,-20,4,4,"17323d");Oval(a,-20,3,3,"f3e6a4");
        }else if(sand){
            Orb(a,-19,9,9,"3a2230 8f5434 c98a48 f0bd69 fff0b4");Oval(a,-19,5,5,"3a2230");Orb(a,-19,3,3,"8f5434 c98a48 f0bd69 fff0b4 ffffff");
            for(int j=-1;j<=1;j++)Line(a,-9,a+j*8,-3,1,"c98a48");
        }else{
            for(int s=-1;s<=1;s+=2)for(int y=-22;y<-3;y++){Box(a+s*4-1,y,3,1,y%6==0?"4b7ea5":"a8def2");Box(a+s*4-1,y,1,1,"e9fbff");}
            for(int j=-11;j<12;j+=3)Box(a+j,-1,2,random.Next(3,10),j%2==0?"e4f6fb":"9cc5d8");
        }
        Box(a-15,-3,31,4,wall[0]);Box(a-14,-3,29,2,trim);Box(a-14,-3,20,1,wall[5]);
    }
    void Brazier(int x)
    {
        Box(x-1,-8,3,16,wall[0]);
        Orb(x,-13,9,5,sea?"15252c 2f5257 55807e 8fb8a6 d6efdc":sand?"2b1a22 7a4632 b97a42 eab868 fff0bf":"162036 3d5675 6d8dab a9cbdd ecfaff");
        Box(x-8,-17,17,3,edge);Box(x-7,-17,15,1,trim);
        Box(x-5,7,11,3,wall[0]);Box(x-4,7,9,1,trim);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Side(bool west)
    {
        int x=west?View.Left:Right,w=west?Left-View.Left:View.Right-Right;
        Bricks(x,Top-6,w,View.Bottom-Top+6,0);
        Dark(x,Top-6,w,View.Bottom-Top+6,.42f);
        // Engaged columns march along the wall and leave their shadow on the floor.
        int inner=west?Left:Right,post=west?Left-19:Right+19;
        Box(west?Left-39:Right,Top-6,39,View.Bottom,wall[0]);
        Box(west?Left-38:Right+1,Top-6,37,View.Bottom,wall[1]);
        for(int y=Top-6;y<View.Bottom;y+=9)Box(west?Left-38:Right+1,y,37,1,wall[0]);
        for(int j=-11;j<=11;j++){
            string hue=j is -11 or 11?wall[0]:j<-7?wall[3]:j<-4?wall[5]:j<1?wall[4]:j<6?wall[3]:wall[2];
            if((j+12)%5==0)hue=j<2?wall[2]:wall[1];
            Box(post+j,Top-6,1,View.Bottom,hue);
        }
        for(int y=Top+13;y<View.Bottom;y+=66){
            Box(post-16,y,33,15,wall[0]);
            Box(post-15,y+1,31,4,wall[5]);Box(post-15,y+4,31,5,wall[3]);Box(post-13,y+9,27,4,wall[2]);
            Box(post+6,y+2,10,11,wall[1]);Box(post-15,y+1,20,1,glint);
            Dark(post-11,y+15,23,6,.42f);
        }
        for(int k=0;k<4;k++)Dress(post,Top+48+k*66,west);
        Box(inner-(west?3:0),Top-6,3,View.Bottom,wall[0]);
        if(west){Dark(Left,Top,7,Bottom-Top,.46f);Dark(Left+7,Top,6,Bottom-Top,.24f);}
        else Box(Right+1,Top-6,1,View.Bottom,wall[4]);
    }
    void Dress(int x,int y,bool west)
    {
        if(sand){
            // Inset faience on the outer faces of the pylons.
            Plate(x-8,y-16,17,30,"24161f 1d4650 2c6b72 4c9c97 9adcc0");
            for(int s=-1;s<=1;s+=2){Line(x,y-12,x+s*5,y-1,1,trim);Line(x,y+10,x+s*5,y-1,1,trim);}
            Orb(x,y-1,3,4,"8f5434 c98a48 f0bd69 fff0b4 ffffff");
        }else if(sea){
            for(int j=0;j<3;j++){
                int a=x+random.Next(-14,13),b=y-random.Next(20,34);
                for(int k=0;k<34;k++){
                    int u=a+(int)(Math.Sin(k*.3+j)*2.4);
                    Box(u,b+k,2,1,k%5==0?"5f9a7c":"2e645a");
                    if(k%4==0)Box(u+(k%8==0?2:-2),b+k,3,2,"6fa386");
                }
            }
        }else{
            Box(x-9,y-24,19,44,wall[0]);
            for(int i=-8;i<=8;i++){
                int length=38+(8-Math.Abs(i))/2;
                Box(x+i,y-22,1,length,(i+9)%6<2?"9c4256":(i+9)%6<4?"7b3049":"56243d");
            }
            Box(x-10,y-24,21,3,trim);Box(x-8,y-21,17,1,"3a1a30");
            for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)Line(x,y+3-j*7,x+s*6,y-4-j*7,2,j==0?"f4fdff":trim);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void South()
    {
        // The near wall is seen from behind, so only its worn top catches light.
        Bricks(View.Left,Bottom+5,View.Width,View.Bottom-Bottom,0);
        Dark(View.Left,Bottom+5,View.Width,View.Bottom-Bottom,.5f);
        for(int x=Left-6;x<Right+6;){
            int w=random.Next(18,34);
            Box(x,Bottom,w,9,wall[0]);Box(x+1,Bottom+1,w-1,5,wall[3]);Box(x+1,Bottom+1,w-2,1,wall[5]);Box(x+1,Bottom+5,w-1,2,wall[2]);
            x+=w;
        }
        for(int side=0;side<2;side++)for(int i=0;i<5;i++){
            int a=side==0?18+i*42:462-i*42;
            Box(a-9,Bottom+12,19,22,wall[0]);
            if(room.Name is "Caravan Ledger" or "Frozen Guardhouse" or "Pilgrim's Hall"){
                for(int j=0;j<3;j++){Box(a-7+j*5,Bottom+14,4,17,j==i%3?wall[4]:wall[2]);Box(a-7+j*5,Bottom+18,4,1,trim);Box(a-7+j*5,Bottom+27,4,1,trim);}
            }else{Box(a-8,Bottom+13,17,20,wall[1]);Box(a-6,Bottom+15,13,16,wall[2]);Box(a-6,Bottom+15,13,1,trim);Oval(a,Bottom+23,4,5,wall[0]);Oval(a,Bottom+23,2,3,trim);}
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Edges()
    {
        // Silt and weed, blown sand or snow gather where nobody walks.
        string low=sea?"254b4b":sand?"8a5540":"7f9db5",high=sea?"3a6a5c":sand?"b57a4e":"c3dbe6";
        uint pale=Canvas.Bits(high),dull=Canvas.Bits(low);
        var waves=new double[Right-Left];
        for(int i=0;i<waves.Length;i++)waves[i]=4*Math.Sin((i+Left)*.09+room.X);
        for(int y=Top;y<Bottom;y++){
            int end=Math.Min(y-Top,Bottom-1-y);
            var row=sheet.Pixels.AsSpan((y-View.Top)*View.Width+Left-View.Left,Right-Left);
            for(int x=Left;x<Right;x++){
                int side=Math.Min(x-Left,Right-1-x),d=Math.Min(side,end);
                // Nothing reaches this far in, so the middle of a row is left out.
                if(d>26){x=Right-28;continue;}
                int corner=Math.Min(side*2/3+end,99);
                double wave=waves[x-Left],more=Math.Max(0,20-corner*.5);
                // The other two waves add 6 at most. Often it does not matter what they are.
                if(d>5+wave+6.001+more)continue;
                if(d>=5+wave-9.001+more){
                    double reach=5+wave+4*Math.Sin(y*.11+x*.031)+2*Math.Sin(x*.31+y*.27)+more;
                    if(d<reach-3)row[x-Left]=pale;else if(d<reach)row[x-Left]=dull;
                }else row[x-Left]=pale;
            }
        }
        for(int k=0;k<4;k++){
            int x=k%2==0?Left+20:Right-22,y=k<2?Top+24:Bottom-9;
            if(k==random.Next(4))continue;
            Rubble(x,y);
        }
        if(room.Name is "Broken Causeway" or "Drowned Crypt" or "Storm Stair")for(int side=-1;side<=1;side+=2){
            int x=240+side*193;
            for(int j=0;j<19;j++){
                int u=x+random.Next(-8,8);
                Line(x,Top+j*14,u,Top+14+j*14,3,edge);Line(x+2,Top+j*14,u+2,Top+14+j*14,1,stone[4]);
                if(j%3==0)Line(u,Top+14+j*14,u-side*random.Next(9,19),Top+19+j*14,1,edge);
                x=u;
            }
        }
    }
    void Rubble(int x,int y)
    {
        sheet.Contact(x+3,y+1,17,5,.5f);
        if(sea){
            // A fallen drum of a column and a few shells.
            Limb(x-9,y-6,x+9,y-4,7,7,"101f2b 28444d 47707a 7ea39c c3dccb");
            Orb(x+10,y-4,5,7,"101f2b 28444d 47707a 7ea39c c3dccb");Oval(x+10,y-4,2,3,"28444d");
            Box(x-14,y+1,4,3,"e7cfa6");Box(x-13,y,2,1,"fff3d2");Box(x+17,y+3,3,2,"d98f7c");
        }else if(sand){
            // Clay jars left for the king.
            Orb(x-7,y-8,7,9,"331b24 7a4334 a9653f d69355 f6cd88");Box(x-10,y-19,7,4,"331b24");Box(x-9,y-18,5,2,"d69355");
            Box(x-12,y-9,11,2,"2c6b72");
            Orb(x+8,y-5,6,6,"331b24 6d3a36 96563d bd7c4b e9b878");Box(x+5,y-13,7,4,"331b24");Box(x+6,y-12,5,2,"bd7c4b");
        }else{
            for(int i=-2;i<=2;i++){
                int h=27-Math.Abs(i)*6;
                for(int j=0;j<h;j++){
                    int w=Math.Min(4,j/2),a=x+i*6+i*(h-j)/7;
                    Box(a-w-1,y-h+j,2*w+2,1,"1c3a5c");Box(a-w,y-h+j,w,1,"9fdcec");Box(a,y-h+j,w,1,"4684a8");
                    if(w>2)Box(a-w,y-h+j,1,1,"effdff");
                }
            }
            for(int i=-15;i<16;i+=3)Box(x+i,y-1-random.Next(2),4,3,"d5ecf3");
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Light()
    {
        // Every window lays a slanted, paned patch of light on the floor.
        var glow=Canvas.Ink(sea?"74ded2":sand?"ffc46a":"b5e2ff");
        for(int side=0;side<2;side++)for(int i=0;i<4;i++){
            int a=side==0?14+i*51:466-i*51;
            for(int j=0;j<58;j++)for(int k=-9;k<=9;k++){
                if((k+9)%6==0 || j%19==0 || j>44 && (j+k)%2==0)continue;
                int x=a+k+13+j*2/5,y=Top+8+j;
                if(x<Right)sheet.Tint(x,y,glow,.15f-.0018f*j);
            }
        }
        var flame=Canvas.Ink(sea?"5fd8cf":sand?"ff9a48":"9ad4ff");
        foreach(int x in new[]{193,287}){sheet.Glow(x,-14,44,38,flame,.6f);sheet.Glow(x+3,Top+14,58,30,flame,.42f);}
        for(int side=0;side<2;side++)sheet.Glow(side==0?14:466,-18,36,28,glow,.25f);
        sheet.Glow(240,150,150,96,Canvas.Ink(sea?"5fa9a6":sand?"d99a62":"7fa9cf"),.2f);
    }
    void Frames(Visit.District doors)
    {
        const string gold="1a1626 5a3f3a 8a6248 bd9060 efcf90";
        if(doors.North!=""){
            foreach(int x in new[]{204,267})Plate(x,View.Top,9,Top-View.Top+1,gold);
            sheet.Glow(240,Top+16,38,24,Canvas.Ink("ffd9a0"),.3f);
        }
        if(doors.South!="")foreach(int x in new[]{204,267})Plate(x,Bottom,9,View.Bottom-Bottom,gold);
        foreach(bool west in new[]{true,false}){
            if((west?doors.West:doors.East)=="")continue;
            int x=west?Left-41:Right;
            Plate(x,111,41,9,gold);Plate(x,170,41,9,gold);
            Dark(x,179,41,6,.4f);
        }
    }
}
