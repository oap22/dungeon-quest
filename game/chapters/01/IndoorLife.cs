using Godot;
using System;
using System.Collections.Generic;

// What lives in the four rooms of Willowbrook: candle flames, arms that lift a mug, the cauldron, rain on the glass.
public partial class Room
{
    // The painted candles of the tavern in room coordinates: the middle of the wick and the row above the wax.
    static readonly (int X,int Y)[] tavernCandles={
        (188,319),(291,319),(-142,189),(-142,261),(57,186),(123,186),(379,193),(429,193),(204,80),(305,77),(576,81)};
    static readonly string[][] flameShapes={
        new[]{"   "," o "," y ","oyo","ywy","ywy","oyo"},
        new[]{" o "," y "," y ","oyy","ywy","ywy","oyo"},
        new[]{"o  "," o ","oy ","oyo","ywy","ywy","oyo"},
        new[]{"  o"," o "," yo","oyo","ywy","ywy","oyo"}};
    static readonly string[][] tallFlames={
        new[]{"     ","  o  ","  o  "," oyo "," oyo ","oyyyo","oywyo","oywyo","oywyo"," oyo "},
        new[]{"  o  ","  o  ","  y  "," oyo "," oyo ","oyyyo","oywyo","oywyo","oywyo"," oyo "},
        new[]{"     "," o   "," oo  "," oyo ","oyyo ","oyyyo","oywyo","oywyo","oywyo"," oyo "},
        new[]{"     ","   o ","  oo "," oyo "," oyyo","oyyyo","oywyo","oywyo","oywyo"," oyo "}};
    /// <summary>One candle flame over its painted one. x is the middle and y the lowest row, both on the stage.</summary>
    void Candle(int x,int y,int seed,bool tall=false,string room=null)
    {
        if(x<View.Left-26 || x>=View.Right+26 || y<View.Top-20 || y>=View.Bottom+30)return;
        // The shapes come in a loose order, so two candles never beat together.
        int turn=(int)(clock*7+seed*2.7f);
        float breath=.07f*MathF.Sin(clock*2.3f+seed*1.9f)+.05f*MathF.Sin(clock*5.1f+seed);
        if(room!=null)Pool(room,x,y-3,tall?26:16,tall?20:12,"ffb45a",.24f,breath*3);
        else frame.Glow(x,y-3,12,9,Canvas.Ink("ffb45a"),.2f*(1+breath));
        var rows=(tall?tallFlames:flameShapes)[Hash(turn,seed)%4];
        for(int j=0;j<rows.Length;j++)for(int i=0;i<rows[j].Length;i++){
            string ink=rows[j][i] switch{'o'=>"f59a35",'y'=>"ffd862",'w'=>"fffad0",_=>""};
            if(ink!="")Box(x-rows[j].Length/2+i,y-rows.Length+1+j,1,1,ink);
        }
    }
    readonly Dictionary<(string,int,int,int),Canvas[]> pools=new();
    /// <summary>A pool of light on a painted wall. Six strengths are baked, so a breathing lamp only copies pixels.</summary>
    void Pool(string room,int x,int y,int rx,int ry,string ink,float amount,float breath)
    {
        if(!pools.TryGetValue((room,x,y,rx),out var steps)){
            pools[(room,x,y,rx)]=steps=new Canvas[6];
            for(int i=0;i<steps.Length;i++){
                steps[i]=new(rx*2+1,ry*2+1);
                steps[i].BlitRect(art[room],new(x-rx-View.Left,y-ry-View.Top,rx*2+1,ry*2+1),Vector2I.Zero);
                steps[i].Glow(rx,ry,rx,ry,Canvas.Ink(ink),amount*(.8f+i*.08f));
            }
        }
        var step=steps[Math.Clamp((int)(3+breath*3),0,5)];
        frame.BlitRect(step,new(0,0,step.Width,step.Height),new Vector2I(x-rx,y-ry));
    }
    /// <summary>Drops run down the panes that lie in a part of the stage.</summary>
    void WetPanes(int left,int top,int right,int bottom,int count)
    {
        float rain=RainNow();
        for(int i=0;i<(int)(count*rain);i++){
            // A drop waits, runs on and waits again.
            float t=clock*(.16f+i%4*.05f)+Hash(i,left+7)%61/61f;
            int turn=(int)t;
            float part=t-turn,run=part+.045f*MathF.Sin(part*25);
            int x=left+Hash(turn,i+left)%(right-left),y=top+(int)(run*(bottom-top+6))-6;
            for(int j=0;j<5;j++){
                int a=x+(Hash(i,(y+j)/6)&1),b=y+j;
                if(a<View.Left || a>=View.Right || b<top || b>=bottom || !Watery(frame.GetPixel(a,b)))continue;
                frame.Tint(a,b,Canvas.Ink(j==4?"e6f4f6":"bcd8e2"),j==4?.65f:.16f+j*.06f);
            }
        }
    }

    // Both tones of each sleeve come from the guest's own coat.
    static readonly (string Cloth,string Fold)[] sleeves={
        ("4f6590","2f3c55"),("7d5f90","483652"),("2f6570","1d3a46"),("785475","463144"),("4f6896","3a4a69"),("6b4634","3f2a26")};
    /// <summary>How high a guest holds the mug. It goes up, stays at the mouth for .4 s and comes down faster.</summary>
    int MugLift(int i)
    {
        // The hand is on the mug from .47 to 2.67 of each turn. See the reach in TavernLife.
        float turn=(clock*1.6f+i*2)%MathF.Tau,part=turn<1.35f?(turn-.47f)/.88f:Math.Min(1,(2.55f-turn)/.55f);
        part=Math.Clamp(part,0,1);
        return (int)(18*part*part*(3-2*part));
    }
    // The posts of the tavern carry its crossbeams. Each entry holds the left edge and the width.
    static readonly (int X,int Wide)[] tavernPosts={(-12,24),(120,16),(301,16),(351,16),(468,14),(551,14)};
    /// <summary>The ceiling over the back wall: long boards, darker towards the top, and the ends of the crossbeams.</summary>
    void Ceiling(int rows)
    {
        int foot=-cy,top=View.Top;
        for(int j=0;j<rows-6;j++){
            // Three boards. The lowest one catches the most light from the room.
            int up=rows-7-j,board=Math.Min(2,up/11),row=up-board*11,y=top+j;
            string face=board==0?"38242a":board==1?"2f1e25":"261820",lit=board==0?"4a3032":board==1?"3c272d":"2f1f27";
            bool seam=row==0;
            Box(View.Left,y,View.Width,1,seam?"1a1019":row==10?lit:face);
            if(seam)continue;
            // Board ends and short strokes of grain stay with the room when the camera moves.
            for(int a=-160+board*83;a<640;a+=211)if(row<10)Box(a-cx,y,1,1,"1a1019");
            for(int k=0;k<9;k++){
                int s=Hash(k,board+71);
                if(s%8+2==row)Box(-150+k*88+s/9%60-cx,y,9+s/7%14,1,k%2==0?lit:"1f141c");
            }
        }
        // The wall plate below the boards.
        Box(View.Left,foot-6,View.Width,6,"3c2529");Box(View.Left,foot-6,View.Width,1,"1a1019");
        Box(View.Left,foot-5,View.Width,1,"5a3a30");Box(View.Left,foot-1,View.Width,1,"6d4634");
        foreach(var (x,wide) in tavernPosts){
            int a=x-cx,high=Math.Min(rows,17),b=foot-high;
            Box(a-1,b,wide+2,high,"1a1019");Box(a,b+1,wide,high-1,"4c3029");
            Box(a,b+1,wide,1,"8a5a38");Box(a,b+1,2,high-1,"6d4634");Box(a+wide-3,b+2,3,high-2,"38242a");
            // End grain in the sawn face, and its shade on the plate.
            Box(a+4,b+5,wide-8,1,"38242a");Box(a+5,b+9,wide-10,1,"5f3f33");Box(a+4,b+13,wide-8,1,"38242a");
            Box(a+wide+1,foot-4,3,3,"2a1b22");
        }
    }
    void TavernLife()
    {
        // The camera can rise above the room. A ceiling beam fills that strip.
        if(-cy>View.Top){
            int rows=-cy-View.Top;
            if(rows>10)Ceiling(rows);
            else{
                Box(View.Left,View.Top,View.Width,rows,"1d1420");
                for(int j=1;j<rows;j++)Box(View.Left,View.Top+rows-1-j,View.Width,1,j<4?"3c2529":"2a1b22");
                Box(View.Left,-cy-1,View.Width,1,"6d4634");
            }
        }
        for(int i=0;i<tavernCandles.Length;i++)Candle(tavernCandles[i].X-cx,tavernCandles[i].Y-cy,i+3);
        WetPanes(569-cx,12-cy,634-cx,72-cy,16);
        int[] seats={40,91,141,362,405,447};
        for(int i=0;i<6;i++){
            int lift=MugLift(i),side=i%3==2?-1:1,foot=i<3?193:200;
            int mx=seats[i]+side*(12-lift/3)-5-cx,my=foot-20-lift-cy;
            if(lift<1)for(int k=1;k<12;k++)frame.Tint(mx+k+1,my+14,Canvas.Ink("14102a"),k<11?.45f:.25f);
            // The arm goes out from the chest before the mug leaves the table and comes back after it.
            float reach=Math.Clamp((MathF.Sin(clock*1.6f+i*2)-.12f)/.33f,0,1);
            if(reach<.1f)continue;
            // The hand closes on the near side of the mug.
            int hx=mx+(side>0?0:11),hy=my+8;
            if(reach<1){
                int rest=seats[i]+side*3-cx;
                hx=rest+(int)MathF.Round((hx-rest)*reach);hy+=(int)MathF.Round(-6*(1-reach)*(1-reach));
            }
            var (cloth,fold)=sleeves[i];
            // The elbow climbs with the mug and draws back, so the sleeve stays short and close to the chest.
            int sx=seats[i]-side-cx,sy=foot-28-cy,ex=seats[i]+side*(lift<7?3:lift<11?2:lift<15?1:0)-cx,ey=Math.Min(foot-21-lift/2,foot-22-lift/4)-cy;
            ey=Math.Max(ey,sy+2);
            // Two pixels of cloth and one dark pixel on the lower side.
            void Limb(int a,int b,int u,int v,string ink,int back,int drop)
            {
                int n=Math.Max(1,Math.Max(Math.Abs(u-a),Math.Abs(v-b)));
                for(int k=0;k<=n;k++)Box(a+(int)MathF.Round((u-a)*k/(float)n)-back,b+(int)MathF.Round((v-b)*k/(float)n)+drop,2,2,ink);
            }
            int cuff=hx-side;
            Limb(sx,sy,ex,ey,fold,side,0);Limb(ex,ey,cuff,hy,fold,side,1);
            Limb(sx,sy,ex,ey,cloth,0,0);Limb(ex,ey,cuff,hy,cloth,0,0);
            Box(hx-1,hy-2,4,4,"3a2220");Box(hx-1,hy-1,3,3,"b57a54");Box(hx-1,hy-1,3,1,"dba278");
        }
        // The waitress holds her mug by the handle.
        float t=visit.ServiceTime;
        if(t<2.5f || t>5.7f){
            int reach=t>5?0:(int)(Math.Clamp((t-2)*2,0,1)*16),x=326+reach-cx,y=visit.ServerY-31-cy;
            Box(x-2,y+6,4,4,"3a2220");Box(x-1,y+7,3,2,"b57a54");Box(x-1,y+7,3,1,"dba278");
        }
    }

    void ShopLife()
    {
        if(visit.Map==Visit.Place.Store)StoreLife();
        else if(visit.Map==Visit.Place.Bakery)BakeryLife();
        else ApothecaryLife();
    }
    void StoreLife()
    {
        string room="shops/"+visit.Counter switch{"oswin-return"=>"store-return",_=>"store"}+(visit.Progress.Blessed?"-dawn":"");
        foreach(int lamp in new[]{179,302}){
            // Lay the wall again where single motes were lit. The lamp gives one calm pool in two steps.
            Pool(room,lamp,58,34,38,"ffb45a",.2f,.6f*MathF.Sin(clock*1.9f+lamp)+.4f*MathF.Sin(clock*4.7f+lamp*2));
            int beat=Hash((int)(clock*7),lamp)%4;
            var rows=tallFlames[beat];
            for(int j=0;j<rows.Length;j++)for(int i=0;i<5;i++)
                if(rows[j][i]!=' ')Box(lamp-2+i,50+j,1,1,rows[j][i]=='o'?"ffe679":rows[j][i]=='y'?"fff3a8":"fffff0");
        }
        Candle(34,97,5,false,room);
        // The small lamp by the window: only the light behind its glass moves.
        Pool(room,486,42,20,18,"ffa85a",.16f,.6f*MathF.Sin(clock*2.1f)+.4f*MathF.Sin(clock*6.3f));
        WetPanes(13,28,54,66,9);WetPanes(503,28,540,66,9);
    }
    void BakeryLife()
    {
        // The oven breathes on the bricks and on the bread below.
        string room="shops/bakery"+(visit.Progress.Blessed?"-dawn":"");
        float heat=.6f*MathF.Sin(clock*2.7f)+.4f*MathF.Sin(clock*6.1f+1);
        Pool(room,125,113,45,21,"ff9a48",.2f,heat);
        // The bricks over the arch stay clean. Sparks die inside the mouth.
        frame.BlitRect(art[room],new(104-View.Left,37-View.Top,50,16),new Vector2I(104,37));
        ovenFire??=OvenFire();
        var fire=ovenFire[(int)(clock*11)%ovenFire.Length];
        frame.BlendRect(fire,new(0,0,fire.Width,fire.Height),new Vector2I(OvenX,OvenY));
        foreach(int x in new[]{108,126,250,268})Steam(x,133,x,16,.3f);
        WetPanes(-46,28,0,66,9);WetPanes(204,24,276,68,14);WetPanes(508,32,540,66,8);
    }
    // Half the width of the oven mouth for each row from the top of the arch.
    static readonly int[] arch={3,8,11,13,15,16,17,18,19,20,20,21,22,22,23,23,23,24,24,24,24,24,24,24,24,24,24,24,24,24,24,24,24,24,24};
    const int OvenX=105,OvenY=58;
    static Canvas[] ovenFire;
    // Twelve pictures of the oven mouth: soot, side bricks, two logs, embers and a low wide fire.
    static Canvas[] OvenFire()
    {
        const int mid=24,high=35,hearth=30;
        (int X,float Tall,float Wide,int Beat,float Turn)[] tongues={
            (9,8,5,1,.4f),(16,12,6,2,2.1f),(24,14.5f,7,1,4.2f),(33,11,6,2,5.3f),(40,7.5f,5,1,3.1f)};
        var film=new Canvas[12];
        for(int f=0;f<film.Length;f++){
            var g=film[f]=new Canvas(mid*2+1,high);
            float turn=f*MathF.Tau/film.Length;
            bool Mouth(int x,int y)=>y>=0 && y<high && Math.Abs(x-mid)<=arch[y];
            void Dot(int x,int y,string ink){if(Mouth(x,y))g.SetPixel(x,y,Canvas.Ink(ink));}
            for(int y=0;y<high;y++)for(int x=0;x<=mid*2;x++){
                if(!Mouth(x,y))continue;
                // Soot in three flat steps, darkest under the crown.
                float far=MathF.Sqrt((x-mid)*(x-mid)*.45f+(y-hearth)*(y-hearth))+2*(Noise(x+7,y*2,6)-.5f);
                string ink=far>21?"1d1218":far>15.5f?"32191d":"4c2422";
                int side=arch[y]-Math.Abs(x-mid);
                bool rim=y<2 || !Mouth(x-1,y-1) || !Mouth(x+1,y-1);
                // The bricks of the mouth show their inner side and catch the fire low down.
                if(side<3 && y>8)ink=(y+(x<mid?0:3))%6==0?"3a1a1c":side==0?"6a3024":y>17?side==2?"d8743a":"a04a2c":"7c3a28";
                else if(rim)ink="6a3024";
                g.SetPixel(x,y,Canvas.Ink(ink));
            }
            // Four flat layers share the tongues, so they run together at the foot.
            foreach(var (size,ink) in new[]{(1f,"b83a24"),(.8f,"ee6a28"),(.58f,"ffae3a"),(.34f,"ffe88c")})
                foreach(var (x,tall,wide,beat,lag) in tongues){
                    float rise=tall*(1+.2f*MathF.Sin(turn*beat+lag))*(size*.92f+.08f),bend=2.6f*MathF.Sin(turn+lag*1.7f);
                    for(int j=0;j<=(int)rise;j++){
                        float t=j/rise,half=wide*(size*.9f+.1f)*MathF.Pow(1-t,.75f)-.3f;
                        float at=x+bend*t*t;
                        for(int a=(int)MathF.Ceiling(at-half);a<=at+half;a++)if(Math.Abs(a-mid)<21)Dot(a,hearth-j,ink);
                    }
                }
            // Logs cross under the flames. Their ends are pale and the upper edges glow.
            void Log(int x,int y,int long_,int lean)
            {
                for(int i=0;i<long_;i++){
                    int b=y+i*lean/long_;
                    Dot(x+i,b,i%7==3?"ffb04a":"c4562c");Dot(x+i,b+1,"5a2a24");Dot(x+i,b+2,i%9<5?"3c1c20":"2a1519");
                }
                for(int j=0;j<3;j++){Dot(x-1,y+j,j==1?"e0a060":"9a5a38");Dot(x+long_,y+lean+j,j==1?"b87a48":"6a3c2c");}
            }
            Log(8,hearth-1,17,2);Log(23,hearth+1,17,-2);
            int k=0;
            foreach(int x in new[]{11,24,37}){
                // Each heap of embers brightens in its own time.
                bool hot=MathF.Sin(turn+k++*2.1f)>0;
                for(int i=-4;i<=4;i++){Dot(x+i,high-1,Math.Abs(i)>2?"7a2c22":hot?"ffb04a":"d8582a");if(Math.Abs(i)<3)Dot(x+i,high-2,i==-1?hot?"ffe88c":"ffb04a":hot?"ee6a28":"a83a24");}
            }
            foreach(var (x,from,way) in new[]{(19,2,1),(31,8,-1)}){
                int age=(f+12-from)%12;
                if(age<8)Dot(x+way*(int)MathF.Round(1.6f*MathF.Sin(age*.9f)+age*.3f),15-(int)(age*1.5f),age<3?"ffe88c":age<6?"ffae3a":"b83a24");
            }
        }
        return film;
    }
    // One thin curl of steam that bends as it climbs.
    void Steam(int x,int y,int seed,int height,float ink)
    {
        float phase=clock*.42f+Hash(seed,5)%53/53f;
        for(int j=0;j<height;j++){
            float up=j/(float)height,gap=(up*1.6f-phase)%1;
            if(gap<0)gap+=1;
            if(gap>.62f)continue;
            int a=x+(int)MathF.Round((1+3*up)*MathF.Sin(up*5+clock*1.1f+seed));
            float amount=ink*(1-up)*(gap<.12f || gap>.5f?.5f:1);
            frame.Tint(a,y-j,Canvas.Ink("e6ecdf"),amount);frame.Tint(a+1,y-j,Canvas.Ink("b9c8c4"),amount*.7f);
        }
    }
    void ApothecaryLife()
    {
        string room="shops/apothecary"+(visit.Progress.Blessed?"-dawn":"");
        Candle(283,107,1,true,room);Candle(93,159,2,true,room);Candle(-2,107,4,false,room);
        // Flame under the still.
        int beat=Hash((int)(clock*8),3)%3;
        Pool(room,476,130,20,13,"ff9a48",.22f,MathF.Sin(clock*3));
        Box(473,126,7,6,"5a2a24");
        for(int i=0;i<7;i++){
            int tall=(i is 0 or 6?1:i is 1 or 5?3:5)+((i+beat)%3==0?1:0);
            Box(473+i,132-tall,1,tall,i is 0 or 6?"d8502a":"f58a30");if(i is >1 and <5)Box(473+i,133-tall/2-1,1,tall/2,"ffe07a");
        }
        // The brew: a slow turn of the surface, then bubbles that swell, burst into a ring and start elsewhere.
        const int bx=352,by=106;
        frame.BlitRect(art[room],new(326-View.Left,88-View.Top,54,28),new Vector2I(326,88));
        bool Brew(int x,int y)=>frame.GetPixel(x,y) is {G:>.55f} c && c.G>c.R*1.25f;
        for(int k=0;k<34;k++){
            float a=k*.055f+clock*.35f,r=.72f;
            foreach(float half in new[]{0,MathF.PI}){
                int x=bx+(int)(21*r*MathF.Cos(a+half)),y=by+(int)(6.5f*r*MathF.Sin(a+half));
                if(Brew(x,y))frame.Tint(x,y,Canvas.Ink("d2ffcf"),.5f*k/34);
            }
        }
        for(int i=0;i<7;i++){
            float at=clock*(.55f+i%3*.12f)+i*.37f;
            int turn=(int)at;
            float t=at-turn;
            int x=bx-17+Hash(turn,i+61)%35,y=by-3+Hash(i,turn+62)%8;
            if(!Brew(x,y) || !Brew(x-3,y) || !Brew(x+3,y))continue;
            if(t<.62f){
                int r=t<.2f?1:2;
                Disc(frame,x,y-(t<.42f?0:1),r,r,"3da67a");Disc(frame,x,y-(t<.42f?0:1),r-1,r-1,"a4f2b2");Box(x-1,y-r,1,1,"f2ffe6");
                if(t>.42f)Box(x-2,y+2,5,1,"2f8a68");
            }else if(t<.86f){
                int r=t<.74f?3:4;
                for(int a=-r;a<=r;a++){
                    int b=Math.Abs(a)==r?0:Math.Abs(a)>=r-1?1:2;
                    if(Brew(x+a,y+b))frame.Tint(x+a,y+b,Canvas.Ink("e2ffd8"),.7f);if(Brew(x+a,y-b))frame.Tint(x+a,y-b,Canvas.Ink("e2ffd8"),.5f);
                }
            }
        }
        Steam(340,100,7,24,.34f);Steam(352,98,12,28,.4f);Steam(365,101,17,22,.34f);
        // Two logs, embers and low flames that lick up the belly of the pot.
        potFire??=PotFire();
        var fire=potFire[(int)(clock*10)%potFire.Length];
        frame.BlendRect(fire,new(0,0,fire.Width,fire.Height),new Vector2I(bx-fire.Width/2,122));
        frame.Glow(bx,136,34,9,Canvas.Ink("ff8a3c"),.14f+.05f*MathF.Sin(clock*1.6f));
        WetPanes(-48,25,-3,68,10);WetPanes(511,28,548,66,8);
    }
    static Canvas[] potFire;
    // Twelve pictures of the fire under the cauldron. The belly of the pot ends on row 10, the floor begins on row 16.
    static Canvas[] PotFire()
    {
        const int mid=26,ground=14;
        (int X,float Tall,float Wide,int Beat,float Turn)[] tongues={
            (9,4.5f,5,1,.4f),(17,6,5.6f,2,2.1f),(26,5,6,1,4.2f),(35,6.5f,5.6f,2,5.3f),(43,4.5f,5,1,3.1f)};
        var film=new Canvas[12];
        for(int f=0;f<film.Length;f++){
            var g=film[f]=new Canvas(mid*2+1,18);
            float turn=f*MathF.Tau/film.Length;
            void Dot(int x,int y,string ink)=>g.SetPixel(x,y,Canvas.Ink(ink));
            // The bed of ash is a flat oval, so the pot stands over a hearth.
            for(int y=11;y<=17;y++)for(int x=0;x<=mid*2;x++){
                float u=(x-mid)*(x-mid)/676f,v=(y-13)*(y-13)/(y<13?6f:17f),d=u*u+v;
                if(d<=1)Dot(x,y,d>.8f?"1d1218":y<13?"2a1519":"3c1c20");
            }
            // Cover the last sparks of the painted strip beside the bed.
            foreach(int x in new[]{1,2,3,49,50,51})for(int y=11;y<13;y++)if(g.GetPixel(x,y).A==0)Dot(x,y,"262b2d");
            // The lowest edge of the iron takes the glow.
            for(int x=mid-15;x<=mid+15;x++){
                int y=10-(int)((x-mid)*(x-mid)/70f);
                Dot(x,y,Math.Abs(x-mid+(int)(3*MathF.Sin(turn)))<9?"c4562c":"7a3a2c");
            }
            foreach(var (size,ink) in new[]{(1f,"b83a24"),(.76f,"ee6a28"),(.5f,"ffae3a"),(.26f,"ffe88c")})
                foreach(var (x,tall,wide,beat,lag) in tongues){
                    float rise=tall*(1+.28f*MathF.Sin(turn*beat+lag))*(size*.9f+.1f),bend=1.6f*MathF.Sin(turn+lag*1.7f);
                    for(int j=0;j<=(int)rise;j++){
                        float t=j/rise,half=wide*(size*.9f+.1f)*MathF.Pow(1-t,.8f)-.2f,at=x+bend*t*t;
                        for(int a=(int)MathF.Ceiling(at-half);a<=at+half;a++)Dot(a,ground-j,ink);
                    }
                }
            // The tongues run together at the foot.
            for(int x=6;x<=46;x++)if(g.GetPixel(x,ground) is {G:<.3f})Dot(x,ground,(x+f/3)%5==0?"ee6a28":"b83a24");
            void Log(int x,int y,int long_,int lean)
            {
                for(int i=0;i<long_;i++){int b=y+i*lean/long_;Dot(x+i,b,i%5==2?"d8743a":"8a4530");Dot(x+i,b+1,i%8<5?"5a2a24":"4c2422");}
                foreach(int j in new[]{0,1}){Dot(x-1,y+j,j==0?"e0a060":"9a5a38");Dot(x+long_,y+lean+j,j==0?"b87a48":"6a3c2c");}
            }
            Log(10,14,14,1);Log(28,15,14,-1);
            // Loose embers between and beside the logs, each with its own pulse.
            foreach(var (x,y) in new[]{(7,15),(12,16),(18,17),(25,15),(27,16),(33,17),(40,16),(45,15)}){
                float glow=MathF.Sin(turn+x*1.7f);
                Dot(x,y,glow>.3f?"ffb04a":glow>-.4f?"d8582a":"7a2c22");Dot(x+1,y,glow>.3f?"d8582a":"7a2c22");
            }
        }
        return film;
    }
}
