using System;
using Godot;

// The house of a man who gave everything away: pictures without a face, servants with one voice,
// guests on the ceiling, and a floor with stars under it.
internal partial class Stonework
{
    internal static readonly int[] Portraits={20,90,160,390,460};
    /// <summary>The pictures on the back wall. Eyes and the newest painting are drawn live.</summary>
    partial void Pictures(bool gallery)
    {
        int[] coats={0x8c2a48,0x7a2c44,0x5d3a6a,0x41578a,0x6d4e42};
        for(int i=0;i<Portraits.Length;i++)Picture(Portraits[i],gallery?i:i+2,coats[(gallery?i:i+2)%5]);
        Frame(320,gallery?46:28,gallery?34:38,gallery?0x4a3440:0x2a2032);
        if(!gallery)Picture(320,1,coats[1]);
    }
    void Frame(int x,int w,int h,int ground)
    {
        int left=x-w/2,top=-40;
        Shade(left+2,top+4,w+7,h+7,.4);
        Rect(left-4,top-4,w+8,h+8,Ink);Rect(left-3,top-3,w+6,h+6,Brass);Rect(left-3,top-3,w+6,1,Gold);Rect(left-3,top-3,1,h+6,Gold);
        Rect(left-3,top+h+2,w+6,1,Tone(Brass,-40));Rect(left+w+2,top-3,1,h+6,Tone(Brass,-40));
        Rect(left-1,top-1,w+2,h+2,Ink);Rect(left,top,w,h,ground);
        Diamond(x,top-3,Gold);Diamond(x,top+h+3,Gold);
    }
    /// <summary>One man, at one age. The canvas is empty again in the new morning.</summary>
    void Picture(int x,int age,int coat)
    {
        Frame(x,28,38,dawn?0xd9c8a6:0x2a2032);
        if(dawn)return;
        for(int j=0;j<38;j++)Tint(x-14,j-40,28,1,0x6d4e5a,.3*(1-j/38d));
        int size=age%5<2?0:age%5==4?-2:1,neck=-21+(age%5==4?3:0);
        for(int j=0;j<-2-neck;j++){int half=Math.Min(13,4+j);Rect(x-half,neck+j,half*2+1,1,j<1?Tone(coat,30):coat);Rect(x+half/2,neck+j,half/2+1,1,Tone(coat,-22));}
        Rect(x-1,neck+2,3,-4-neck,0xcdb994);foreach(int j in new[]{5,10})Rect(x-1,neck+j,2,1,Gold);
        Disc(x,neck-6,7+size,8+size,Ink);Disc(x,neck-7,6+size,7+size,age%5==3?0x8e8097:0x4a3440);Disc(x,neck-5,5+size,6+size,0xdc9b70);Disc(x+2,neck-4,3+size,5+size,0xab6656);
        if(age%5==2){Rect(x-6,neck-15,13,3,Brass);foreach(int k in new[]{-6,0,5})Rect(x+k,neck-18,2,4,Gold);}
        // The scratches come from behind. The canvas curls outward.
        for(int i=0;i<9;i++){
            int u=x-8+R(5),v=neck-12+R(12),to=x+3+R(6),down=neck-12+R(13);
            Line(u,v,to,down,i%3==0?0x120c18:i%3==1?0xf0e2c8:0x1c1424);
        }
    }
    /// <summary>There is no floor in the middle of the Observatory. There is a sky.</summary>
    partial void SkyBelow()
    {
        for(int y=T+18;y<B-12;y++)for(int x=L+90;x<Rt-90;x++){
            double u=(x-240)/160d,v=(y-146)/108d,far=u*u+v*v;
            if(far>=1)continue;
            double cloud=Cloud(x,y,46)+Cloud(x*2,y*2,40)*.4;
            Tint(x,y,1,1,cloud>.98?0x3a3470:cloud>.8?0x231f4c:0x120f2c,far>.94?.55:.9);
        }
        for(int i=0;i<230;i++){
            int x=L+90+R(Rt-L-180),y=T+18+R(B-T-30);
            double u=(x-240)/152d,v=(y-146)/100d;
            if(u*u+v*v>=1)continue;
            Rect(x,y,1,1,i%3==0?0xf2ecff:0x8b80c0);
            if(i%23==0){Rect(x-1,y,3,1,0xcfc8ff);Rect(x,y-1,1,3,0xcfc8ff);}
        }
        Ellipse(240,146,161,109,Tone(Brass,-30),2);Ellipse(240,146,158,106,Ink,2);
    }
    /// <summary>Under his throne there is nothing at all.</summary>
    partial void NoFloor()
    {
        Disc(240,30,55,16,Tone(0x3f3a5c,34));Disc(240,31,53,15,Ink);Disc(240,32,50,13,0x07060f);
        for(int i=0;i<13;i++){double a=i*Math.Tau/13+.2;int x=240+(int)(53*Math.Sin(a)),y=30+(int)(15*Math.Cos(a));Line(x,y,x+(int)(12*Math.Sin(a))+R(5)-2,y+(int)(6*Math.Cos(a)),Ink,2);}
    }
}

public partial class Room
{
    float fallClock=-1,hostClock,danceClock;

    partial void KeepStands(Action<int,Action> stand)
    {
        CityMotion();
        if(visit.HostGone)return;
        var one=Visit.Servants[0];
        if(visit.Progress.Area==one.Area)stand((int)one.At.Y,()=>Servant((int)one.At.X-cx,(int)one.At.Y-cy,one.Tall,true));
    }

    /// <summary>What stands and hangs in the halls of the castle, behind everybody who fights there.</summary>
    void HostThings()
    {
        float dt=Math.Clamp(clock-hostClock,0,.1f);
        hostClock=clock;
        // When the needle comes out of the wall, the dance misses a beat.
        if((visit.Challenge as RoyalTrial)?.Quiet is not >0)danceClock+=dt;
        string area=visit.Progress.Area;
        bool gone=visit.HostGone;
        if(area is "keep/0" or "keep/1" && !gone)WatchingEyes();
        if(area=="keep/1")NewestPainting(320,-23);
        if(area=="keep/5" && !gone)Ball();
        if(visit.NeedleHangs)MaskOnTheWall((int)Visit.NeedleWall.X,-14);
        if(area=="keep/6")LooseWallpaper(gone);
        if(area=="keep/10" && !gone)SomethingBetweenStars();
        if(area=="keep/15")HangingThrone(dt);
        if(area=="keep/3"){WallJet(90);WallJet(390);Roses(384,196);}
        if(area=="keep/10")Telescope(96,200);
        if(area=="keep/14")Sorted(137,()=>SealStand(134,137));
        if(area=="keep/11")PriceList(384,200);
        foreach(var one in Visit.Servants)
            if(one.Area==area && !gone && visit.Hero.Fight?.Cleared!=false)Servant((int)one.At.X,(int)one.At.Y-14,one.Tall,false);
        foreach(var thing in Visit.Oddments)if(thing.Area==area && !visit.Holds(thing.Name) && visit.Hero.Fight?.Cleared!=false)Keepsake(thing.Name,(int)thing.At.X,(int)thing.At.Y);
    }

    void WatchingEyes()
    {
        foreach(int x in Stonework.Portraits){
            int look=Math.Clamp((int)(visit.Feet.X-x)/60,-1,1);
            if((clock+x*.37f)%5.3f<.16f)continue;
            Box(x-3,-27,3,2,"120c18");Box(x-2+look,-27,1,1,"ffdc89");
        }
    }
    /// <summary>A small picture of this hall, with whoever stands in it. The paint is wet.</summary>
    void NewestPainting(int x,int y)
    {
        int left=x-23,top=y-17;
        Box(left,top,46,34,"5b4650");Box(left,top,46,9,"7b5e6c");Box(left,top+9,46,1,"241c2c");
        Box(left+18,top+10,10,24,"7a2c44");Box(left+19,top+1,8,8,"181222");
        foreach(int a in new[]{4,11,38})Box(left+a,top+2,4,5,"c98f42");
        Box(left+29,top+2,7,5,"c98f42");Box(left+30,top+3,5,3,"5b4650");Box(left+32,top+4,1,1,"c33a3c");
        void Figure(float px,float py,string coat,string head,int tall)
        {
            int u=left+2+(int)((px-Arena.Left)/(Arena.Right-Arena.Left)*41),v=top+12+(int)((py-Arena.Top)/(Arena.Bottom-Arena.Top)*19);
            Box(u-1,v-tall,3,tall,coat);Box(u-1,v-tall-2,3,2,head);Box(u-2,v,5,1,"2c2030");
        }
        var p=visit.Feet;
        if(visit.PaintedCompany && !visit.HostGone){
            float near=Math.Clamp((160-Math.Abs(p.X-320))/160,0,1);
            Figure(Math.Min(p.X+72-42*near,Arena.Right-6),p.Y+20-8*near,"0c0914","0c0914",7);
        }
        if(!visit.HostGone)Figure(p.X,p.Y,"c33a3c","8a4a2c",5);
        if(visit.Gear.Item(Inventory.WeaponSlot)=="sword" && !visit.HostGone){
            // Whoever painted this knew the sword, a long time ago.
            int u=left+2+(int)((p.X-Arena.Left)/(Arena.Right-Arena.Left)*41),v=top+12+(int)((p.Y-Arena.Top)/(Arena.Bottom-Arena.Top)*19);
            Box(u+2,v-9,1,6,"ecffff");Box(u+1,v-4,3,1,"ffdf83");
            int[] cracks={3,2,12,7, 12,7,10,15, 12,7,22,10, 22,10,27,3, 22,10,24,19, 24,19,14,25, 24,19,35,24, 35,24,43,18, 35,24,33,32, 14,25,6,31, 27,3,40,8};
            for(int i=0;i<cracks.Length;i+=4)Stroke(left+cracks[i],top+cracks[i+1],left+cracks[i+2],top+cracks[i+3],1,"1c1424");
            return;
        }
        for(int i=0;i<3;i++){float t=(clock*.06f+i*.31f)%1;Box(left+7+i*15,top+34-(int)(6*(1-t)),1,(int)(9*t),i==1?"7a2c44":"7b5e6c");}
    }

    // One figure, right way up or hanging by its feet from the ceiling.
    void Guest(int x,int foot,bool above,string[] gown,bool crowned,float angle)
    {
        void P(int a,int up,int w,int h,string hue)=>Box(x+a,above?foot+up:foot-up-h,w,h,hue);
        int sway=(int)MathF.Round(MathF.Sin(angle-.3f)*2);
        if(visit.Hero.Dawn>0){
            // The light finds a coat and a mask, and nobody in between.
            for(int k=0;k<25;k++){
                int half=k<17?9-k*6/17:4,s=k<6?sway:0;
                P(-half+s,k,2,1,"fff6b8");P(half-1+s,k,2,1,"ffe178");
                if(k%4==1)P(-half+2+s,k,half*2-2,1,"4a3a58");else P(-half+2+s,k,half*2-2,1,"0b0a18");
            }
            P(-2,28,5,7,"fffbe0");P(-1,32,1,1,"120b1c");P(1,32,1,1,"120b1c");P(-1,30,1,2,"e0a83a");
            return;
        }
        // Six drawn turns make one circle. Seen from the side, a gown is narrow and one arm is out of sight.
        const string ink="140f1e",skin="e8dcd0",shade="c9b4ac";
        int pose=(int)MathF.Floor(angle/MathF.Tau*6+.5f);
        pose=(pose%6+6)%6;
        float open=MathF.Abs(MathF.Cos(angle)),behind=angle-.45f;
        bool side=open<.45f;
        int way=MathF.Cos(angle)>=0?1:-1,turn=MathF.Sin(angle)>=0?1:-1;
        int hem=6+(int)MathF.Round(4*MathF.Abs(MathF.Cos(behind))),waist=(int)MathF.Round(2*MathF.Sin(angle)),swing=(int)MathF.Round(3*MathF.Sin(behind));
        int late=(int)MathF.Floor(behind/MathF.Tau*12);
        late=(late%3+3)%3;
        // The far arm lies behind the cloth.
        if(!side){P(waist-way*7-(way>0?0:1),17,3,7,ink);P(waist-way*6-(way>0?1:0),17,2,6,shade);P(waist-way*7,15,2,3,skin);}
        for(int k=0;k<18;k++){
            float t=k<3?0:k<14?(k-2)/12f:1;
            // A bell of cloth: the hem trails, and the waist leads.
            int half=(int)MathF.Round(hem+(3-hem)*MathF.Pow(t,.8f)),s=(int)MathF.Round(-swing*(1-t)*(1-t)+waist*t);
            P(-half-1+s,k,half*2+3,1,ink);
            if(k==0){for(int f=-half+1+late;f<half-1;f+=5)P(f+s,0,3,1,gown[2]);continue;}
            int folds=hem>8?5:hem>6?4:3;
            for(int f=0;f<=folds;f++){
                int from=-half+Math.Clamp((f*3-late)*(2*half+1)/(folds*3-1),0,2*half+1),to=-half+Math.Clamp(((f+1)*3-late)*(2*half+1)/(folds*3-1),0,2*half+1),wide=to-from;
                if(wide<1)continue;
                int light=from<-half/3?0:from<half/2?1:2;
                P(from+s,k,wide,1,gown[Math.Min(3,light+1)]);
                P(from+s,k,Math.Max(1,wide/2),1,gown[light]);
                if(wide>2)P(to-1+s,k,1,1,gown[3]);
            }
            if(k==2)P(-half+s,k,half*2+1,1,gown[0]);
        }
        // Waist, bodice and shoulders
        int chest=side?2:3;
        P(waist-chest-1,17,chest*2+3,9,ink);P(waist-chest,18,chest*2+1,7,gown[1]);P(waist-chest,18,1,7,gown[0]);P(waist+chest-1,18,2,7,gown[2]);
        P(waist-chest,17,chest*2+1,1,"e0b04a");
        if(side)P(waist+turn,20,1,4,gown[3]);else P(waist-1,19,1,5,"e0b04a");
        if(!side)foreach(int d in new[]{-1,1}){P(waist+d*(chest+1)-(d<0?1:0),23,2,3,ink);P(waist+d*(chest+1),23,1,2,gown[d<0?0:2]);}
        // The near arm: on the partner, lifted over both of them, or hidden by the body.
        void Arm(int a,int up,string hue){P(waist+way*a-(way<0?1:0),up,2,2,hue);}
        if(pose is 0 or 3)for(int k=0;k<6;k++)Arm(4+k,22+(k<3?-k/2:k-4),k<4?skin:"fff6ea");
        else if(pose is 1 or 4){for(int k=0;k<5;k++)Arm(3+k,23+k*2,k%2==0?skin:shade);Arm(8,33,"fff6ea");Arm(8,34,"fff6ea");}
        // Hair and mask. The face finds whoever walks below.
        int look=Math.Clamp((int)(visit.Feet.X-x)/70,-1,1),head=waist+(side?0:look);
        string hair=crowned?"4a3440":"6b5a78",shine=crowned?"6a4c58":"8f7c9a";
        P(head-3,24,7,1,ink);P(head-4,25,9,1,ink);P(head-5,26,11,7,ink);P(head-4,33,9,1,ink);P(head-3,34,7,1,ink);
        P(head-4,26,9,7,hair);P(head-3,33,7,1,shine);
        int m=side?head-turn:head,wide2=side?2:3;
        if(side){P(head+turn*3,26,2,6,hair);P(head+turn*3,31,1,2,shine);P(head+turn*4,24,2,4,ink);P(head+turn*4+(turn>0?0:1),25,1,3,hair);}
        P(m-2,25,5,1,"cfc2ba");P(m-wide2,26,wide2*2+1,6,"f6f0e0");P(m-2,32,5,1,"fffaf0");P(m+wide2,26,1,6,"cfc2ba");
        P(m-2+look,29,1,2,"120b1c");P(m+1+look,29,1,2,"120b1c");P(m-2+look,27,1,2,"e0a83a");
        if(crowned)for(int a=-3;a<=3;a+=3){P(head+a,34,1,3,"ffdc89");P(head+a,34,1,1,"c98f42");}
    }
    static readonly string[][] gowns={new[]{"8a4a86","5a2a58","3c1a40","27102c"},new[]{"b04a60","7a2c44","541c32","380f22"},new[]{"5574a8","2f4a78","203456","142238"},new[]{"a07850","6a4a34","4a3224","30201a"}};
    void WallJet(int x)
    {
        // Light runs down the jet, and the basin answers with two rings.
        for(int k=0;k<5;k++){
            int run=(int)(clock*34+k*5.3f+k%2*2)%14,u=x-2+k*3%5;
            Box(u,-18+run,1,Math.Min(4,15-run),"f4fffa");
        }
        int beat=(int)(clock*7)%4,step=(int)(clock*5)%2;
        Box(x-5+beat,-5-beat%2,2,1,"e9fbf6");Box(x+4-beat,-6+beat%3,1,2,"e9fbf6");Box(x-7,-4,3,1,step==0?"dff2ea":"7fc0c8");Box(x+5,-4,3,1,step==1?"dff2ea":"7fc0c8");
        foreach(int d in new[]{-1,1})Box(x+d*(step==0?11:16)-2,-3,4,1,"a9d9d6");
        if(step==1)foreach(int d in new[]{-1,1})Box(x+d*10-1,-2,3,1,"5fa3b0");
    }
    void Ball()
    {
        // The music stopped long ago, and nobody has told them.
        void Pair(int x,int foot,bool above,int kind,float speed)
        {
            // They walk round each other, and the pair follows a small arc.
            float a=danceClock*speed+kind*1.7f,way=danceClock*speed*.4f+kind;
            int far=(int)MathF.Round(11*MathF.Cos(a)),near=(int)MathF.Round(2*MathF.Sin(a)),drift=(int)MathF.Round(6*MathF.Sin(way)),dip=(int)MathF.Round(2*MathF.Cos(way*2));
            void One(){Guest(x+drift-far,foot+dip+near,above,gowns[kind%4],false,a);}
            void Other(){Guest(x+drift+far,foot+dip-near,above,gowns[(kind+1)%4],kind==2,a+MathF.PI);}
            if(near>0){Other();One();}else{One();Other();}
        }
        foreach(var (x,kind) in new[]{(56,0),(124,1),(340,2),(410,3)}){
            Pair(x,-44,true,kind,.9f+kind*.07f);
            // Their shadows are down here, where nobody stands.
            float a=danceClock*(.9f+kind*.07f)+kind*1.7f;
            for(int j=-3;j<=3;j++)for(int i=-15;i<=15;i++)if(i*i/225f+j*j/9f<1)frame.Tint(x+(int)MathF.Round(6*MathF.Sin(danceClock*(.9f+kind*.07f)*.4f+kind))+i,24+j,Canvas.Ink("0b0a18"),.3f+.05f*MathF.Cos(a));
        }
    }
    /// <summary>The king's own mask, with a needle through the forehead. The gold thread moves, and there is no wind.</summary>
    void MaskOnTheWall(int x,int y)
    {
        frame.Glow(x,y,24,22,Canvas.Ink("ffdc89"),.28f+.05f*MathF.Sin(clock*2));
        Oval(x+1,y+2,9,12,"140f1e");Oval(x,y,8,11,"7a6a70");Oval(x,y-1,7,10,"f6f0e0");Oval(x+2,y+1,4,7,"dcd2c2");
        foreach(int side in new[]{-1,1}){Box(x+side*3-1,y-2,3,2,"120b1c");Box(x+side*3-1,y+1,1,4,"e0a83a");}
        Box(x-1,y+5,3,1,"b02a3c");Box(x+2,y+4,1,1,"b02a3c");
        Stroke(x+1,y-6,x+19,y-17,3,"140f1e");Stroke(x+1,y-6,x+19,y-17,1,"ffffff");Box(x,y-6,2,2,"120b1c");Box(x+18,y-19,3,3,"dbe6ee");
        for(int i=0;i<26;i++){float t=i/26f;Box(x+19+(int)(3*MathF.Sin(t*5+clock*1.2f)*t),y-17+i,1,1,i%5==0?"fff0b0":"e0b04a");}
    }
    void LooseWallpaper(bool still)
    {
        // One strip has come off the wall, and it breathes.
        int x=384;
        float breath=still?0:.5f+.5f*MathF.Sin(clock*1.1f);
        int open=3+(int)(3*breath);
        for(int j=0;j<40;j++){
            int bow=(int)(open*MathF.Sin(j/40f*MathF.PI));
            Box(x-10,j-36,20,1,"140f1e");Box(x-9+bow/2,j-36,18-bow,1,j%8<4?"8a5a68":"7d4f60");
            if(j%8==2)Box(x-5+j%3*4,j-36,2,2,"c98f7a");
            Box(x+9-bow,j-36,bow,1,"d9c0b0");
        }
        if(still || breath<.6f)return;
        frame.Tint(x-9,-18,Canvas.Ink("ffb870"),.9f);frame.Tint(x-9,-17,Canvas.Ink("ffb870"),.9f);
    }
    /// <summary>A dark place among the stars below the floor. Sometimes it shuts.</summary>
    void SomethingBetweenStars()
    {
        float beat=clock%7.5f,open=beat<.5f?Math.Abs(beat-.25f)*4:1;
        int x=240+(int)(18*MathF.Sin(clock*.11f)),y=146+(int)(9*MathF.Sin(clock*.17f));
        for(int j=-22;j<=22;j++){
            float v=j/(22*Math.Max(.05f,open));
            if(v*v>=1)continue;
            int half=(int)(44*(1-v*v));
            for(int i=-half;i<=half;i++)frame.Tint(x+i,y+j,Canvas.Ink("05040d"),.72f);
        }
        if(open<.2f)return;
        for(int k=0;k<7;k++){
            float a=k*MathF.Tau/7+clock*.05f;
            int u=240+(int)(78*MathF.Sin(a)),v=146-(int)(48*MathF.Cos(a)),b=(int)(clock*2+k*3)%5==0?1:0;
            Box(u-2-b,v,5+b*2,1,"e9e4ff");Box(u,v-2-b,1,5+b*2,"e9e4ff");
        }
    }

    /// <summary>All of them are the same man. Nobody can say what his face looks like, and they were there.</summary>
    void Servant(int x,int y,int tall,bool old)
    {
        float s=tall/42f;
        int I(float v)=>(int)MathF.Round(v*s);
        int bow=old?3:0,breath=MathF.Sin(clock*1.7f+x)>.3f?1:0;
        bool child=tall<28;
        string coat=child?"c9b8ac":"4a2450",dark=child?"9a8a92":"2f1638",light=child?"f0e4d6":"7a4a80";
        frame.Contact(x,y,I(11),3,.5f);
        if(!child)foreach(int a in new[]{-1,1}){Box(x+I(a*4)-I(2)-1,y-I(11),I(4)+2,I(11)+1,"140f1e");Box(x+I(a*4)-I(2),y-I(11),I(4),I(10),a<0?"efe6dc":"b9aeb4");Box(x+I(a*4)-I(2)-(a<0?1:0),y-2,I(5),2,"221a2a");}
        else foreach(int a in new[]{-2,2})Box(x+a-1,y-3,3,3,"dcb8a0");
        int hem=child?y-3:y-I(9),top=y-I(30)-breath,n=hem-top;
        for(int j=0;j<n;j++){
            int half=I(5)+j*I(4)/n+(j<2?-1:0),lean=bow*(n-j)/n;
            Box(x-half-1+lean,top+j,half*2+3,1,"140f1e");Box(x-half+lean,top+j,half*2+1,1,coat);Box(x-half+lean,top+j,1,1,light);Box(x+half/2+lean,top+j,half/2+1,1,dark);
            if(!child){Box(x-1+lean,top+j,3,1,j<n/2?"efe6dc":coat);if(j%5==3 && j>n/3)Box(x+lean,top+j,1,1,"e0b04a");}
        }
        // One hand behind the back, one with a candle.
        int hx=x-I(10)+bow,hy=y-I(20);
        Box(x-I(7)-1+bow,top+I(3),I(4)+1,I(8),"140f1e");Box(x-I(7)+bow,top+I(3),I(3),I(7),coat);Box(hx-1,hy-1,I(5)+2,I(3)+2,"140f1e");Box(hx,hy,I(5),I(3),"ffffff");
        Box(hx-1,hy-3,5,2,"b98a3c");Box(hx,hy-9,3,6,"efe6cf");Box(hx+1,hy-12-(int)(clock*8+x)%2,1,3,"ffd070");Box(hx+1,hy-11,1,1,"ffffff");
        frame.Glow(hx+1,hy-10,30,24,Canvas.Ink("ffa040"),.4f);
        int head=child?6:I(7),fx=x+bow+(old?1:0),fy=top-head+2;
        Oval(fx,fy,head+1,head+2,"140f1e");Oval(fx,fy-1,head,head+1,old?"d6d0dc":child?"8a5a3c":"6b4a40");Oval(fx,fy+1,head-1,head,"dc9b70");Oval(fx+2,fy+2,head-3,head-1,"b87458");
        // The same scratches as in the pictures. They do not stay in one place.
        int beat=(int)(clock*7);
        for(int i=0;i<6;i++){
            int r=(beat+i*31+x)*7919%97,q=(beat/2+i*17)*104729%89;
            Stroke(fx-head+1+r%4,fy-head/2+q%(head+2),fx+head-2-q%3,fy-head/2+r%(head+3),1,i%3==0?"f0e2c8":"1c1424");
        }
    }

    void Keepsake(string name,int x,int y)
    {
        frame.Contact(x,y,9,2,.5f);
        frame.Glow(x,y-6,22,14,Canvas.Ink("ffdc89"),.3f+.06f*MathF.Sin(clock*2));
        if(name==Visit.SmallShoe){
            Oval(x,y-3,12,5,"140f1e");Oval(x,y-4,11,4,"7a2c44");Oval(x-1,y-5,8,2,"a8505c");
            Box(x-6,y-12,12,8,"140f1e");Box(x-5,y-11,5,6,"8a5a44");Box(x-5,y-8,10,3,"a87050");Box(x-5,y-11,5,1,"dca474");Box(x-1,y-9,2,1,"efe6cf");Box(x-5,y-5,10,1,"4a3024");
        }else if(name==Visit.MusicBox){
            Box(x-9,y-11,18,12,"140f1e");Box(x-8,y-10,16,10,"5f3a4c");Box(x-8,y-10,16,2,"8f5a6c");Box(x-6,y-6,12,1,"e0b04a");Box(x-1,y-7,3,4,"e0b04a");
            float a=clock*2;Box(x+8,y-7,4,2,"b98a3c");Box(x+11,y-7+(int)(2*MathF.Sin(a)),2,3,"ffe9ae");
            Box(x-1,y-18,3,7,"140f1e");Box(x+(MathF.Sin(a)>0?0:-1),y-17,2,6,"f0e4d6");Box(x-2,y-13,5,2,"dca4b0");
        }else if(name==Visit.OldLetter){
            Box(x-9,y-8,18,9,"140f1e");Box(x-8,y-7,16,7,"dcc8a0");Box(x-8,y-7,16,1,"fff0cc");Box(x-1,y-7,1,7,"a88a60");Box(x-8,y-4,16,1,"a88a60");
            for(int i=0;i<2;i++){Box(x-6,y-6+i*4,4,1,"6b5a78");Box(x+1,y-6+i*4,5,1,"6b5a78");}
        }
    }
    /// <summary>The place where the king's armour is mended: two steps and a bowl, cut from the stone of the abyss.</summary>
    void SealStand(int x,int y)
    {
        bool dawn=visit.Progress.Blessed;
        string ink="17132a",top=dawn?"cdb6be":"8d84b4",lit=dawn?"b79fa9":"726a9c",stone=dawn?"9c8590":"5b5480",shade=dawn?"7d6874":"423c62",deep=dawn?"5f4e5c":"2e2947";
        frame.CastBlock(x-18,y,37,9,18,.36f);frame.Contact(x,y+1,20,3,.36f);
        void Block(int half,int up,int high)
        {
            int left=x-half,v=y-up-high,w=half*2+1;
            Box(left-1,v-1,w+2,high+2,ink);Box(left,v,w,high,stone);Box(left,v,w,2,top);Box(left,v+2,2,high-2,lit);Box(x+half/2,v+2,half-half/2+1,high-2,shade);Box(left,v+high-1,w,1,deep);
        }
        Block(18,0,7);Block(14,7,5);
        Box(x-9,y-4,1,3,deep);Box(x+6,y-3,1,2,deep);Box(x+13,y-7,3,1,stone);
        // The shaft narrows, and carries a shallow bowl.
        for(int j=0;j<8;j++){int half=j<2?8:j<6?7:9;Box(x-half-1,y-19+j-1,half*2+3,2,ink);}
        for(int j=0;j<8;j++){int half=j<1?9:j<6?7:8;Box(x-half,y-20+j,half*2+1,1,stone);Box(x-half,y-20+j,2,1,lit);Box(x+3,y-20+j,half-2,1,shade);}
        for(int j=0;j<7;j++){int half=j<2?17:j<4?15:j<6?12:9;Box(x-half-1,y-27+j,half*2+3,2,ink);}
        for(int j=0;j<7;j++){int half=j<2?17:j<4?15:j<6?12:9;Box(x-half,y-27+j,half*2+1,1,j<1?top:stone);Box(x-half,y-27+j,3,1,j<1?top:lit);Box(x+half/2,y-27+j,half-half/2+1,1,j<1?lit:shade);}
        Oval(x,y-27,15,3,ink);Oval(x,y-27,14,2,deep);
        // Embers: three colours, six times in a second
        int beat=(int)(clock*6);
        for(int i=0;i<9;i++){
            int u=x-9+i*2+(i%3==0?1:0),v=y-27+(i%2==0?0:-1),glow=(beat+i*5)%4;
            Box(u,v,2,2,glow==0?"7a2f34":glow==3?"ffd27a":"e8742e");
        }
        for(int i=0;i<4;i++){int h=2+(beat*3+i*5)%4;Box(x-6+i*4,y-28-h,2,h,"e8742e");Box(x-6+i*4,y-28-h/2,1,h/2+1,"ffd27a");}
        frame.Glow(x,y-28,30,20,Canvas.Ink("ff8a3c"),beat%3==0?.34f:.26f);
    }
    void Roses(int x,int y)
    {
        frame.CastBlock(x-22,y,44,5,14);
        for(int j=0;j<20;j++){int half=22-j*j/40;Box(x-half-1,y-j,half*2+3,1,"140f1e");Box(x-half,y-j,half*2+1,1,j%4==0?"3f6b45":"2f5238");}
        // They turn to whoever walks by.
        int look=Math.Clamp((int)(visit.Feet.X-x)/24,-2,2);
        foreach(var (a,b) in new[]{(-15,6),(-7,13),(1,7),(9,14),(16,6),(-1,18)}){
            Oval(x+a,y-b,4,4,"5a1a30");Oval(x+a+look/2,y-b-1,3,3,"c4414a");Box(x+a+look,y-b-1,2,2,"ff9a90");
        }
    }
    void Telescope(int x,int y)
    {
        frame.CastBlock(x-6,y,12,4,20);
        Stroke(x-9,y,x,y-20,3,"140f1e");Stroke(x+9,y,x,y-20,3,"140f1e");Stroke(x-9,y,x,y-20,1,"a87050");Stroke(x+9,y,x,y-20,1,"8a5a44");
        Stroke(x-11,y-34,x+13,y-7,9,"140f1e");Stroke(x-11,y-34,x+13,y-7,6,"b98a3c");Stroke(x-12,y-33,x+11,y-7,1,"ffe9ae");
        Oval(x+13,y-6,6,4,"140f1e");Oval(x+13,y-6,4,2,"8f86ff");
    }
    void PriceList(int x,int y)
    {
        frame.CastBlock(x-9,y,18,4,22);
        Box(x-2,y-22,5,23,"140f1e");Box(x-1,y-22,3,22,"8a5a44");Box(x-9,y-2,19,4,"140f1e");Box(x-8,y-1,17,2,"8a5a44");
        Box(x-13,y-40,27,21,"140f1e");Box(x-12,y-39,25,19,"dcc8a0");Box(x-12,y-39,25,1,"fff0cc");
        for(int i=0;i<5;i++){Box(x-10,y-36+i*3,8+i*3%5,1,"4a4458");if(i<4)Box(x+4,y-36+i*3,6,1,"8c2f48");}
    }

    /// <summary>His throne hangs over nothing. When he falls, it tips, and the chains go quiet.</summary>
    void HangingThrone(float dt)
    {
        bool falling=visit.Line==Visit.FallLine || fallClock>=0 && visit.Locked,won=visit.Hero.Fight?.Cleared==true || visit.HostGone;
        if(falling)fallClock+=fallClock<0?1:dt;else if(!won)fallClock=-1;
        // While he says his last words, the empty throne still hangs there.
        float t=falling?fallClock:won && !(fallClock<0 && visit.Challenge is MemoryTrial {Ended:true})?99:0;
        const int x=240;
        float swing=MathF.Sin(clock*(won?2.2f:.8f))*(won?3:1.2f);
        int seat=26;
        foreach(int a in new[]{-15,15})for(int j=-45;j<(t>0?-14:seat-40);j+=4){
            int s=(int)(swing*(j+45)/40);
            Box(x+a+s-1,j,3,3,"140f1e");Box(x+a+s,j,1,j%8==3?3:2,"b98a3c");
        }
        if(t>3)return;
        // Falling things get small, and they take a long time to do it.
        float size=1/(1+t*2.4f),tip=Math.Min(1,t*1.5f);
        int y=seat+(int)(8*tip),sx=(int)(swing*(1-tip));
        void Part(int a,int up,int w,int h,string hue)
        {
            float lean=tip*.35f;
            int u=x+sx+(int)((a+up*lean)*size),v=y-(int)((up+h)*size);
            Box(u,v,Math.Max(1,(int)MathF.Ceiling(w*size)),Math.Max(1,(int)MathF.Ceiling(h*size)),hue);
        }
        Part(-17,0,35,5,"140f1e");Part(-16,1,33,3,"8a6a50");
        Part(-14,4,29,44,"140f1e");Part(-13,5,27,42,"b98a3c");Part(-13,5,2,42,"ffe9ae");Part(10,5,3,42,"7a5a2c");
        Part(-9,16,18,28,"5a1a30");Part(-9,16,5,28,"8c2a48");Part(-11,12,22,6,"a8405c");
        foreach(int a in new[]{-10,-1,8})Part(a,47,3,5,"ffdc89");
        foreach(int a in new[]{-17,13}){Part(a,8,5,14,"140f1e");Part(a+1,9,3,12,"d8a24c");}
        // He sits down before he goes, like a guest who has been asked to wait.
        if(!won)return;
        Part(-9,12,19,17,"140f1e");Part(-8,12,17,16,"793047");Part(-8,12,3,16,"9c4a5e");Part(-6,28,13,14,"140f1e");Part(-5,29,11,12,"c7bcc1");Part(-3,30,7,7,"1c1424");
    }
}
