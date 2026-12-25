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

    static readonly string[] sleeves={"5f7fb4","8d74a8","2f8490","85709c","b8772f","5b86ac"};
    // Room.Interior moves the mugs by the same rule.
    int MugLift(int i)=>(int)(Math.Max(0,Math.Sin(clock*1.6+i*2)-.45)*33);
    void TavernLife()
    {
        for(int i=0;i<tavernCandles.Length;i++)Candle(tavernCandles[i].X-cx,tavernCandles[i].Y-cy,i+3);
        WetPanes(569-cx,12-cy,634-cx,72-cy,16);
        int[] seats={40,91,141,362,405,447};
        for(int i=0;i<6;i++){
            int lift=MugLift(i),side=i%3==2?-1:1,foot=i<3?193:200;
            int mx=seats[i]+side*(12-lift/3)-5-cx,my=foot-20-lift-cy;
            if(lift<1){
                for(int k=1;k<12;k++)frame.Tint(mx+k+1,my+14,Canvas.Ink("14102a"),k<11?.45f:.25f);
                continue;
            }
            // Shoulder, elbow and hand. The elbow drops as the mug comes near.
            int sx=seats[i]+side*4-cx,sy=foot-29-cy,hx=mx+(side>0?0:11),hy=my+8;
            int ex=(sx+hx)/2+side*(lift>9?2:1),ey=Math.Max(sy,hy)+(lift>9?3:1);
            var cloth=Canvas.Ink(sleeves[i]);
            void Sleeve(int size,int shift,Color ink)
            {
                foreach(var (a,b,u,v) in new[]{(sx,sy,ex,ey),(ex,ey,hx,hy)}){
                    int n=Math.Max(1,Math.Max(Math.Abs(u-a),Math.Abs(v-b)));
                    for(int k=0;k<=n;k++)frame.FillRect(new(a+(u-a)*k/n-size/2,b+(v-b)*k/n-size/2+shift,size,size),ink);
                }
            }
            Sleeve(4,0,cloth.Darkened(.72f));Sleeve(2,0,cloth);Sleeve(1,-1,cloth.Lightened(.22f));
            Box(hx-1,hy-2,4,4,"3a2220");Box(hx-1,hy-1,3,3,"b57a54");Box(hx-1,hy-1,3,1,"dba278");
        }
        // The waitress holds her mug by the handle.
        float t=visit.ServiceTime;
        if(t<2.5f || t>5.7f){
            int reach=t>5?0:(int)(Math.Clamp((t-2)*2,0,1)*13),x=329+reach-cx,y=visit.ServerY-31-cy;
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
        foreach(int x in new[]{108,126,250,268})Steam(x,133,x,16,.3f);
        WetPanes(-46,28,0,66,9);WetPanes(204,24,276,68,14);WetPanes(508,32,540,66,8);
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
        // The embers wake and sink in clusters.
        for(int x=329;x<376;x++){
            float glow=MathF.Sin(clock*(1.3f+(x/7)%3*.4f)+x/7*2.1f);
            for(int y=133;y<137;y++){
                if(frame.GetPixel(x,y).R<.55f)continue;
                frame.Tint(x,y,Canvas.Ink(glow>.2f?"ffd06a":glow>-.4f?"e8702c":"7a2c22"),glow>.2f?.6f:.7f);
            }
        }
        frame.Glow(bx,136,34,9,Canvas.Ink("ff8a3c"),.14f+.05f*MathF.Sin(clock*1.6f));
        WetPanes(-48,25,-3,68,10);WetPanes(511,28,548,66,8);
    }
}
