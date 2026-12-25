using System;
using System.Collections.Generic;
using Godot;
using V=System.Numerics.Vector2;

// The coast while the sea is out: wet sand, boats on their sides, and windows that are still lit.
internal sealed partial class ThirdLandscape
{
    // Foam and wet edges turn to damp sand while the sea is away.
    static readonly Dictionary<string,string> dried=new(){
        ["8fcabf"]="8d8674",["4a908f"]="55534f",["4a9694"]="55534f",["3f8a8d"]="4b4a4c",["6fb3ae"]="7a7467",["2f7079"]="45464a",["4d9698"]="66625c",
        ["77bcb2"]="7f796b",["5aa5a0"]="66625c",["79bfb6"]="8d8674",["326976"]="45464a",["7bcdbe"]="7f796b",["64a7a5"]="a59c88",["2c4f55"]="3c4a4e"};
    static string Dried(string color)=>dried.TryGetValue(color,out var hue)?hue:color;
    /// <summary>The same street with the sea in it. Only the Flooded Quarter has one.</summary>
    internal Image Risen;

    void Seabed()
    {
        // The last water stands in shallow pools and shows the sky.
        for(int n=0;n<44;n++){
            int x=rng.Next(W),y=rng.Next(H),w=rng.Next(9,34);
            if(Edge(x-w,y)<8 || Edge(x+w,y)<8 || Firm(x,y)>0 || Firm(x-w,y-Drop)>0 || Firm(x+w,y-Drop)>0)continue;
            E(x,y,w,Math.Max(2,w/5),"33363e");E(x+1,y+1,w-2,Math.Max(1,w/5-1),"44586a");
            B(x-w/2,y-1,w*2/3,1,"8aa3b0");B(x+w/4,y+1,w/3,1,"6d8797");
        }
        for(int n=0;n<250;n++){
            int x=rng.Next(4,W-8),y=rng.Next(4,H-4);
            if(Edge(x,y)<5 || Firm(x,y)>0)continue;
            if(n%5==0){B(x,y,3,2,"e2cfae");B(x+1,y-1,1,1,"fff0d2");B(x,y+2,4,1,"2f3037");}
            else if(n%5==1){
                // Kelp lies the way the water left, to the deep.
                for(int k=0;k<9;k++)B(x+(int)(2*Math.Sin(k*.9+n)),y-k*2,2,2,k%3==0?"5f7a4e":"34503f");
            }else if(n%5==2){B(x,y,6,1,"a59c88");B(x+1,y-1,2,1,"c9c0ac");B(x+5,y-1,1,3,"a59c88");}
            else B(x,y,rng.Next(3,8),1,"a59c88");
        }
        if(area!="salthaven" && area!="quarter"){
            int left=area=="saltroad"?2:6;
            for(int n=0;n<200 && left>0;n++){
                int x=rng.Next(30,W-30),y=rng.Next(20,H-12);
                if(Edge(x,y)<34 || Plot(x,y) || Firm(x,y)>0 || Firm(x,y-Drop)>0 || Firm(x,y-Drop-14)>0)continue;
                Skylight(x,y);left--;
            }
        }
        if(area=="shoals")Skylight(232,205);
        if(area=="saltroad"){Put(574,204,62,66,()=>Stranded(1),44);Put(176,366,62,66,()=>Stranded(-1),44);}
        if(area=="graveyard")Put(676,190,62,66,()=>Stranded(1),44);
    }
    // The roof window of a house that stands under the sand.
    void Skylight(int x,int y)
    {
        E(x,y+2,19,8,"2b2c34");
        for(int j=0;j<9;j++){B(x-14+j/3,y-5+j,29-j/2,1,j%3==0?"3a2a30":"5b3a3c");B(x-14+j/3,y-5+j,3,1,"8a5a4c");}
        B(x-8,y-4,17,9,Ink);
        for(int i=0;i<3;i++){B(x-7+i*5,y-3,4,7,"db773f");B(x-7+i*5,y-3,4,5,"ffc261");B(x-7+i*5,y-2,2,2,"fff2ae");}
        B(x-12,y+5,27,1,"8d8674");
        lights.Add((x,y,30));
    }
    void Stranded(int side)
    {
        // A fishing boat on its side. The mast points away from the town.
        void Line(int x,int y,int u,int v,string hue,int n)=>L(side*x-(n>>1),y,side*u-(n>>1),v,hue,n);
        Line(-6,-14,30,-60,Ink,6);Line(-6,-14,30,-60,"8a5a49",4);Line(-7,-15,29,-61,"cd9468",1);
        Line(7,-36,-22,-44,Ink,4);Line(7,-36,-22,-44,"8a5a49",2);
        for(int k=0;k<14;k++)Line(-22+k*2,-43+k/2,-24+k*2,-20+k%4*3,k%3==0?"8c8371":"b9ac90",2);
        for(int j=0;j<27;j++){
            float t=j/26f;
            int half=(int)(45*MathF.Sqrt(1-(t-.35f)*(t-.35f)*1.35f)),lean=(int)((t-.5f)*8)*side;
            string body=j<3?"b9805a":j%6==0?"2f2029":j<12?"3c2a30":j<20?"7a4a40":"5a3639";
            B(lean-half-1,-27+j,half*2+2,1,Ink);B(lean-half,-27+j,half*2,1,body);
            // Open side: ribs and dark. Below it the round hull.
            if(j is >3 and <12)for(int i=-half+7;i<half-4;i+=11)B(lean+i,-27+j,2,1,"8a5a49");
            else if(j>=12 && j%6!=0)B(lean-half,-27+j,half/2,1,j<20?"9a6250":"714545");
        }
        for(int n=0;n<9;n++)B(rng.Next(-32,30),-6+rng.Next(5),rng.Next(3,9),2,n%2==0?"4d6a4c":"6c8a5c");
        E(0,1,44,3,"3f3e42");B(-34,1,62,1,"8d8674");
    }
    // Steps lead from the sunken street up to the roofs on both sides.
    void Street()
    {
        foreach(int side in new[]{-1,1}){
            int edgeX=side<0?(int)Visit.WestRoof:(int)Visit.EastRoof;
            for(int y=186;y<340;y++){B(edgeX+(side<0?0:-1),y,2,1,"b98360");B(edgeX+(side<0?2:-3),y,2,1,"38282f");}
            for(int k=0;k<3;k++){
                int x=side<0?edgeX+3+k*6:edgeX-9-k*6;
                B(x-1,214,8,94,"2b1f2b");
                for(int y=215;y<306;y+=9){B(x,y,6,8,k==0?"85594a":k==1?"734c43":"613f3a");B(x,y,6,1,"ac7c5e");}
            }
        }
        // Worn cobbles show through the sand.
        for(int n=0;n<330;n++){
            int x=rng.Next(364,446),y=rng.Next(0,H-8),w=rng.Next(8,14);
            if(n%3==0 && mid[y*W+x]<.5f)continue;
            if(x<370 && y is >206 and <312 || x+w>444 && y is >206 and <312)continue;
            B(x,y,w,7,"33343b");B(x+1,y+1,w-2,5,n%2==0?"5f625f":"545859");B(x+1,y+1,w-3,1,"858679");
        }
    }
    // Everything that is not a roof, a house or a post can be under water.
    void Flood(Image bare)
    {
        var whole=canvas.Image;
        byte[] low=bare.GetData(),built=Built.GetData(),all=whole.GetData();
        int step=all.Length/(W*H);
        var water=Array.ConvertAll("10303f 163f50 1d5163 2f7078 62aaa6 bfeee0".Split(' '),c=>Canvas.Ink(c));
        var swell=Field(37,9);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(decking[i])continue;
            bool same=true;
            for(int k=0;k<step && same;k++)same=low[i*step+k]==built[i*step+k];
            // Stones and boats in the sand go under too. Houses stand on posts and stay dry.
            if(!same && Plot(x,y))continue;
            float slope=swell[Math.Min(y+2,H-1)*W+x]-swell[i],tone=1.5f+slope*6+(broad[i]-.5f)*1.4f;
            if(i>0 && decking[i-1] || i>=W && decking[i-W])tone+=1.6f;
            var c=water[Math.Clamp((int)(tone+.5f),0,4)];
            for(int k=0;k<3;k++)all[i*step+k]=(byte)((k==0?c.R8:k==1?c.G8:c.B8));
        }
        Built.Dispose();
        Risen=Image.CreateFromData(W,H,false,whole.GetFormat(),all);
    }
    bool[] decking;
    Image Built;
    // Arms as thick as houses. They come out of the sand and hold the cathedral down.
    void Arms()
    {
        void Arm(V from,V over,V to,int thick,int seed)
        {
            for(int layer=0;layer<5;layer++)for(int k=0;k<=130;k++){
                float t=k/130f,s=1-t;
                var p=s*s*from+2*s*t*over+t*t*to;
                int r=(int)(thick*(1-.62f*t)),x=(int)p.X+(int)(3*MathF.Sin(t*9+seed)),y=(int)p.Y;
                var way=V.Normalize(2*s*(over-from)+2*t*(to-over));
                if(layer==0){if(k%3==0)canvas.Contact(x+r/2,y+r,r+3,r/2+2,.12f);}
                else if(layer==1)E(x,y,r+1,r+1,"0b1c28");
                else if(layer==2)E(x,y,r,r,k%9==0?"123a48":"17495a");
                else if(layer==3)E(x-r/4,y-r/4,Math.Max(1,r*2/3),Math.Max(1,r*2/3),k%9==0?"1b5f6d":"22707c");
                else{
                    if(k%4==0)E(x-r/2,y-r/2,Math.Max(1,r/4),Math.Max(1,r/4),"3f9a96");
                    if(k%8==4){
                        // The round marks, on the side that holds.
                        int u=x+(int)(way.Y*-r*.55f*seed),v=y+(int)(way.X*r*.55f*seed),m=Math.Max(2,r/4);
                        E(u,v,m+1,m+1,"0f3240");E(u,v,m,m,"9fc9b0");E(u,v,Math.Max(1,m/2),Math.Max(1,m/2),"2b5d63");
                    }
                }
            }
            // Sand is pushed up where it comes out.
            for(int i=0;i<40;i++){int x=(int)from.X+rng.Next(-thick-14,thick+14),y=(int)from.Y+thick/2+rng.Next(-3,9);B(x,y,rng.Next(4,12),3,i%3==0?"938976":i%3==1?"787166":"605c58");}
        }
        Arm(new(52,196),new(120,-70),new(286,34),30,1);
        Arm(new(232,196),new(196,60),new(330,66),22,1);
        Arm(new(716,190),new(690,-60),new(520,86),32,-1);
    }
}

internal sealed partial class ThirdHall
{
    // The benches are bolted down with their seats to the floor, all along the north wall.
    void Pews()
    {
        if(room.Name is not ("Pilgrim's Hall" or "Beneath the Altar" or "Tide Gate"))return;
        int n=0;
        foreach(int x in new[]{36,86,136,300,350,400}){
            uint seed=ThirdLandscape.Mixed(x,(int)mark,51);
            int y=Top+2;
            Dark(x+1,y+13,45,4,.46f);Dark(x+43,y+1,5,13,.34f);
            // The back lies flat behind it. Then the underside of the seat, in two boards, with its thickness in front.
            Box(x,y-1,43,5,"1c1420");Box(x+1,y,41,3,"4d3336");Box(x+1,y,41,1,"7a5044");
            Box(x,y+3,43,12,"1c1420");
            bool gap=n==(int)(mark%6);
            Box(x+1,y+4,41,4,"7f5648");Box(x+1,y+4,41,1,"b9896a");
            if(gap){Box(x+1,y+8,41,3,"2a1c28");Box(x+1,y+8,9,3,"6d4840");Box(x+36,y+8,6,3,"6d4840");}
            else{Box(x+1,y+8,41,3,"6d4840");Box(x+1,y+8,41,1,"94674f");}
            Box(x+1,y+11,41,3,"4a3034");Box(x+1,y+11,41,1,"5d3d3a");
            for(int k=0;k<4;k++)Box(x+4+(int)(seed>>k*3&31),y+5+k%2*4,4+k,1,"5d3d3a");
            foreach(int a in new[]{x+4,x+33}){
                // Legs in the air, a batten across the boards and an iron bolt.
                Box(a-1,y+3,7,9,"1c1420");Box(a,y+4,5,7,"94674f");Box(a,y+4,1,7,"cd9f78");Box(a+4,y+4,1,7,"5d3d3a");
                Box(a,y-9,5,13,"1c1420");Box(a+1,y-8,3,12,"85594a");Box(a+1,y-8,1,12,"c08e6c");Box(a+1,y-8,3,1,"dcb08a");
                Box(a+1,y+12,3,3,"9fa7a0");Box(a+1,y+12,1,1,"e4ece0");
            }
            if(seed%3!=1)for(int k=0;k<6;k++){int a=x+12+k*2+(int)(seed%9);Box(a,y+4+k%3,2,3+(k+(int)seed&3),k%2==0?"3f7a68":"2e645a");Box(a,y+4+k%3,1,1,"6fa386");}
            n++;
        }
    }
}

public partial class Room
{
    AudioStreamPlayer coastBell;
    AudioStreamWav bellSound;
    int lastToll=-1;
    partial void SeaBreath(ref float breath)
    {
        // The room breathes with the chest, and all sound stops when it does.
        if(!titleActive && visit.Chamber!=null && visit.Challenge is DeepTrial t){
            breath=t.Holding?0:.1f+.4f*MathF.Abs(t.Flow);
            if(t.Holding)breathLevel=0;
            return;
        }
        if(visit.Breathes)breath=MathF.Max(breath,visit.Wind<0?.16f*-visit.Wind:.42f*visit.Wind);
    }
    void Toll()
    {
        int toll=visit.BellRings?(int)(visit.BreathTime/1.1f):-1;
        if(toll==lastToll)return;
        lastToll=toll;
        if(toll<0 || titleActive)return;
        if(coastBell==null){
            coastBell=new AudioStreamPlayer{Bus="Effects"};AddChild(coastBell);
            bellSound=OneShot(1.4f,s=>{Ring(s,0,294,.24f,3.4f);Ring(s,0,296,.14f,3);});
        }
        coastBell.Stream=bellSound;coastBell.PitchScale=visit.Progress.Area=="quarter"?1:1.5f;
        coastBell.VolumeDb=visit.Progress.Area=="quarter"?-4:-13;coastBell.Play();
    }
    /// <summary>The floor of the cathedral lifts and sinks with the breath below. After the win it lies still.</summary>
    void Swell()
    {
        if(visit.SeaStill)return;
        for(int y=Arena.Top;y<Arena.Bottom-2;y+=2){
            int lift=(int)MathF.Round(1.6f*MathF.Sin(y*.045f-clock*1.15f));
            if(lift==0)continue;
            int from=Math.Clamp(y+lift,Arena.Top,Arena.Bottom-3);
            frame.BlitRect(thirdMasonry,new(Arena.Left+8,from,Arena.Right-Arena.Left-16,2),new(Arena.Left+8,y));
        }
    }
    static readonly (int X,int Y)[] seaChairs={(604,206),(640,203),(676,206)};
    partial void FarStands(string area,Action<int,Action> stand)
    {
        if(visit.Current.Chapter!=3)return;
        ExpanseStands(area,stand);
        ReachStands(area,stand);
        if(area=="quarter")SeaInStreet();
        if(area=="shoals"){
            if(visit.Breathes)WetPrints();
            foreach(var (x,y) in seaChairs)stand(y,()=>SeaChair(x-cx,y-cy));
        }
    }
    void SeaInStreet()
    {
        int front=(int)visit.WaveFront;
        if(front<=0 || ((FracturedLands)section).Risen is not {} sea)return;
        int shown=Math.Min(front-cy,View.Bottom);
        if(shown>View.Top)frame.BlitRect(sea,new(cx+View.Left,cy+View.Top,View.Width,shown-View.Top),new(View.Left,View.Top));
        for(int i=0;i<60;i++){
            int x=(i*97+(int)(clock*(i%2==0?21:-17)))%820,y=i*53%520;
            if(x<0)x+=820;
            if(y<front && Visit.InStreet(new(x,0)) && Visit.InStreet(new(x+10,0)))Box(x-cx,y-cy,10,1,i%3==0?"9fe0d2":"4f9ea2");
        }
        if(front>=530)return;
        // Foam on the edge. It is the exact line that carries you off.
        for(int x=Math.Max(0,cx+View.Left);x<Math.Min(820,cx+View.Right);x+=3){
            if(sea.GetPixel(x,front)==landscape.GetPixel(x,front))continue;
            int y=front+(int)(3*MathF.Sin(x*.11f+clock*6))-cy;
            Box(x-cx,y-5,3,7,"7fd0c4");Box(x-cx,y-1,3,3,"f4fffa");Box(x-cx,y-9,2,2,"d8fff0");
        }
    }
    void WetPrints()
    {
        // From the chairs over the road, and south to the town.
        V[] way={new(640,214),new(604,248),new(520,286),new(452,330),new(424,420),new(414,518)};
        int side=1,n=0;
        for(int i=0;i+1<way.Length;i++){
            var step=way[i+1]-way[i];
            float length=step.Length();
            var across=new V(-step.Y,step.X)/length;
            for(float d=0;d<length;d+=11,n++){
                var p=way[i]+step*(d/length)+across*(4*side);side=-side;
                int x=(int)p.X-cx,y=(int)p.Y-cy;
                Oval(x,y,2,3,"1d2a36");Box(x-1,y-4,3,1,"1d2a36");
                if((n*5+(int)(clock*2))%13==0)Box(x,y-1,1,2,"8fb4c4");
            }
        }
    }
    void SeaChair(int x,int y)
    {
        if(x<View.Left-20 || x>View.Right+20)return;
        bool back=!visit.SeaStill;
        if(back)frame.Contact(x+1,y,11,4,.5f);else ChairInWater(x,y);
        foreach(int a in new[]{x-8,x+6}){Box(a-1,y-(back?32:15),4,back?33:16,"1c1420");Box(a,y-(back?31:14),2,back?31:14,"8a5a49");Box(a,y-(back?31:14),1,back?31:14,"b9805a");}
        if(!back){
            // Turned around: the seat and the front of the backrest face the town.
            foreach(int a in new[]{x-8,x+6}){Box(a-1,y-36,4,20,"1c1420");Box(a,y-35,2,18,"7a4a40");}
            for(int j=0;j<3;j++){Box(x-8,y-34+j*6,17,4,"1c1420");Box(x-7,y-33+j*6,15,2,"9a6250");}
            // The sea stands over the feet.
            foreach(int a in new[]{x-8,x+6}){Box(a-1,y-3,4,5,"0f3048");Box(a-2,y-4,6,1,"3b8389");}
            Box(x-9,y-17,20,7,"1c1420");Box(x-8,y-16,18,4,"b9805a");Box(x-8,y-16,18,1,"e0ac7c");Box(x-8,y-12,18,1,"6d443c");
            return;
        }
        Box(x-10,y-15,21,5,"1c1420");Box(x-9,y-14,19,3,"9a6250");
        for(int j=0;j<3;j++){Box(x-8,y-31+j*6,17,4,"1c1420");Box(x-7,y-30+j*6,15,2,"a86f55");Box(x-7,y-30+j*6,15,1,"cd9468");}
        if(!visit.Holds(Visit.NamePlates)){Box(x-3,y-25,8,4,"5a3f2a");Box(x-2,y-24,6,2,"f0bc71");}
        if((clock*1.3f+x*.1f)%2<.5f)Box(x+3,y-9+(int)((clock*1.3f+x*.1f)%2*16),1,2,"8fb4c4");
    }
    // The picture of the legs and of the seat, in still strips, and one thin ring.
    void ChairInWater(int x,int y)
    {
        foreach(int a in new[]{x-8,x+6})for(int j=0;j<7;j++)if(j!=4)Box(a,y-2+j,2,1,j<4?"3a3038":"273243");
        for(int j=0;j<4;j++)Box(x-8+(j==2?3:0),y+6+j,j==2?12:18-j,1,j<2?"46383c":"273243");
        for(int i=-16;i<=16;i++){
            int down=(int)MathF.Round(5*MathF.Sqrt(1-i*i/272f));
            if((i+20)%11<8)Box(x+i,y-3+down,1,1,"2f7079");
            if((i+27)%13<4)Box(x+i,y-3-down,1,1,"2f7079");
        }
    }
    partial void FarOddity(string name,int x,int y)
    {
        if(ExpanseOddity(name,x,y))return;
        if(ReachOddity(name,x,y))return;
        if(name==Visit.TideBell){
            // The shadow of the post, of its arm and of the bell.
            var night=Canvas.Ink("12142b");
            for(int i=0;i<16;i++)for(int k=0;k<2;k++)frame.Tint(x-4+i,y+k+(int)(i*.43f),night,.36f);
            for(int i=0;i<9;i++)frame.Tint(x+12+i,y+7+i/8,night,.3f);
            for(int j=-2;j<=2;j++)for(int i=-5;i<=5;i++)if(i*i+j*j*6<=26)frame.Tint(x+15+i,y+4+j,night,.3f);
            frame.Contact(x-5,y,5,2,.5f);
            Box(x-7,y-24,3,25,"241c22");Box(x-6,y-23,1,23,"a0765c");Box(x-7,y-25,12,3,"241c22");Box(x-6,y-24,10,1,"a0765c");
            // An iron hook holds the bell.
            Box(x+2,y-22,3,3,"241c22");Box(x+3,y-22,1,3,"9a9ca4");
            SmallBell(x+3,y-20,visit.BreathTime is >=Visit.OutEnds-2 and <Visit.InStarts && visit.Breathes);
        }
        // The name plates are drawn on their chairs.
    }
    void SmallBell(int x,int y,bool rings)
    {
        int sway=rings?(int)MathF.Round(2*MathF.Sin(clock*17)):0;
        Box(x-1+sway/2,y,3,2,"3c2a1c");Oval(x+sway,y+5,4,4,"3c2a1c");Box(x-5+sway,y+6,11,4,"3c2a1c");
        Oval(x+sway,y+5,3,3,"d79a45");Box(x-4+sway,y+7,9,2,"e8b45c");Box(x-2+sway,y+3,1,4,"ffe9a8");
        if(rings)for(int d=-1;d<=1;d+=2)for(int k=0;k<2;k++){int r=8+k*4+(int)(clock*9)%3;Box(x+d*r,y+3-k,1,5+k*2,"ffe19b");}
    }
    /// <summary>Wind over the sand, the bell and the lamps on the roofs. Drawn on the ground, under the traveller.</summary>
    void CoastLife(string area)
    {
        if(!visit.OnCoast)return;
        Toll();
        float wind=visit.Wind;
        if(wind!=0)for(int i=0;i<46;i++){
            // Out is north, to the deep. In is south, to the town. The sand shows the way.
            float speed=(wind<0?95:190)*(.7f+i%5*.12f),travel=clock*speed+i*131;
            int y=(int)(travel%430),x=(i*173+(int)(20*MathF.Sin(clock*.5f+i)))%700-30;
            if(wind<0)y=430-y;
            int length=(int)((5+i%7)*MathF.Abs(wind)*(wind<0?1:1.7f));
            for(int k=0;k<length;k++)frame.Tint(View.Left+x+k/4,View.Top+y-30+k,Canvas.Ink("d9ceb4"),.5f*k/length);
        }
        if(visit.BellRings && visit.Holds(Visit.TideBell))
            SmallBell((int)visit.Feet.X-cx+17,(int)visit.Feet.Y-cy-52,true);
        if(area!="quarter")return;
        bool rings=visit.BellRings;
        if(rings){
            int x=310-cx,y=386-cy;
            for(int d=-1;d<=1;d+=2)for(int k=0;k<3;k++){int r=17+k*6+(int)(clock*10)%5;Box(x+d*r,y-5-k*2,2,10+k*4,"ffe19b");}
        }
        // Two lamps mark each stair. They burn brighter while the bell rings.
        foreach(int x in new[]{338,475})foreach(int y in new[]{211,311}){
            int a=x-cx,b=y-cy;
            bool lit=rings || visit.WaveFront>0;
            var night=Canvas.Ink("12142b");
            for(int i=0;i<22;i++)for(int k=0;k<(i>16?5:2);k++)frame.Tint(a+3+i,b+i/2+k-(i>16?1:0),night,.34f);
            frame.Contact(a+1,b,6,2,.42f);
            Box(a-1,b-24,4,25,"241c22");Box(a,b-23,1,23,"b27a58");Box(a+1,b-23,1,23,"5f3c38");
            Box(a-3,b-2,8,3,"241c22");Box(a-2,b-2,6,1,"b27a58");Box(a-2,b-1,6,1,"6f4740");
            Box(a-3,b-33,8,10,"241c22");
            if(lit){Box(a-2,b-32,6,8,"ffb347");Box(a-1,b-31,3,5,"fff6c4");}
            else{
                // Cold glass under an iron cap.
                Box(a-2,b-31,6,7,"5a5460");Box(a-2,b-31,2,7,"857d84");Box(a-2,b-31,1,3,"aaa3a4");Box(a+1,b-31,1,7,"3a333c");
                Box(a-4,b-34,10,3,"241c22");Box(a-3,b-34,8,1,"8d8a92");Box(a-3,b-33,8,1,"57535f");Box(a-1,b-36,4,2,"241c22");Box(a,b-35,2,1,"8d8a92");
            }
            if(lit){
                float pulse=.45f+.25f*MathF.Sin(clock*9);
                frame.Glow(a+1,b-28,40,32,Canvas.Ink("ffb347"),pulse);
                int toRoof=x<400?-1:1,hop=(int)(clock*5)%3*5;
                for(int j=-3;j<=3;j++)Box(a-toRoof*24+toRoof*(hop-Math.Abs(j)),b+(y<260?26:-26)+j,2,1,"ffe19b");
            }
        }
    }
}
