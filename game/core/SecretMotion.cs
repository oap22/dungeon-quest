using Godot;
using System;
using System.Collections.Generic;

// The hidden dungeons breathe: fire, water, sand and the head of each puzzle.
public partial class Room
{
    Image secretShell;
    List<(RiverPaint.Alive Kind,int X,int Y,int Wide,int High)> lively=new();
    /// <summary>The castle stone of the armory gets its own floor for each trial.</summary>
    partial void TrialStone(ref bool painted);

    /// <summary>Give each hidden room its own things. This runs once for each bake of the hall.</summary>
    void DressSecret()
    {
        if(visit.Temple.Door=="armory"){
            bool painted=false;
            TrialStone(ref painted);
            if(painted)DrawWindows();
            return;
        }
        if(hallShell==secretShell)return;
        var hall=visit.Chamber;
        var paint=new RiverPaint(View.Width,View.Height,107+hall.X*37+hall.Y*179,-View.Left,-View.Top).Shell(visit).Dressed(visit);
        hallShell.Dispose();
        hallShell=secretShell=paint.Bake();
        lively=paint.Lively;
        // The old picture is on the screen already, for this one frame.
        frame.BlitRect(hallShell,new(0,0,View.Width,View.Height),Canvas.Window.Position);
        LightMasonry();
        DrawWindows();
        // What stands nearer than the hero waits in the list already.
        if(!visit.Challenge.SortsFurniture)foreach(var (y,draw) in Furniture())if(y<=visit.Feet.Y)draw();
    }

    static readonly Image[] blazes=new Image[4];
    /// <summary>One of four pictures of a coal fire behind its grate. The tall tongue stands left of the middle.</summary>
    static Image Blaze(int step)
    {
        if(blazes[step]!=null)return blazes[step];
        var fire=new byte[30*24*4];
        void Dot(int x,int y,int ink){if(x is <0 or >=30 || y is <0 or >=24)return;int at=(y*30+x)*4;fire[at]=(byte)(ink>>16);fire[at+1]=(byte)(ink>>8);fire[at+2]=(byte)ink;fire[at+3]=255;}
        // Foot, height and lean of the three tongues, then of their hotter hearts.
        (float X,float H,float Lean,float W)[] tongues=step switch{
            0=>new[]{(11f,16f,2f,5f),(18f,10f,-1f,4f),(23f,7f,2f,3f),(6f,8f,-1f,3f)},
            1=>new[]{(11f,17f,-1f,4.6f),(18f,11f,2f,4f),(23f,6f,0f,3f),(6f,7f,1f,3f)},
            2=>new[]{(11f,14f,-3f,5f),(18f,12f,1f,4.2f),(23f,8f,-1f,3f),(6f,6f,-1f,3f)},
            _=>new[]{(11f,15f,1f,5.2f),(18f,9f,-2f,4f),(23f,9f,1f,3f),(6f,9f,0f,3f)}};
        foreach(var (scale,ink) in new[]{(1f,0x8e2c1c),(.72f,0xd8542a),(.42f,0xff9a4c),(.2f,0xffd9a0)})
            foreach(var (x,h,lean,w) in tongues){
                float tall=h*scale;
                for(int j=0;j<tall;j++){
                    // A tongue is round at its foot and swings to a point.
                    float t=j/tall,half=(w*(scale*.6f+.4f)-(scale<.9f?1:0))*MathF.Pow(1-t,.75f)*(j==0?.8f:1),at=x+lean*t*t*(h/16)*2.2f;
                    for(int i=(int)MathF.Round(at-half);i<=(int)MathF.Round(at+half-.6f);i++)Dot(i,18-j,ink);
                }
            }
        foreach(var (x,r) in new[]{(6,3),(12,4),(18,3),(24,3)}){
            for(int j=-r+1;j<r;j++)for(int i=-r;i<=r;i++)if(i*i+j*j<=r*r)Dot(x+i,19+j,j==-r+1||i*i+j*j>r*r-3?j<0?0xc8482a:0x2a141c:i+j<-1?0x7c2f24:0x45202a);
            if((x/6+step)%4<2)Dot(x-1,18,0xff9a4c);
        }
        for(int x=3;x<30;x+=6)for(int y=9;y<20;y++){Dot(x,y,0x231821);Dot(x+1,y,y%5==0?0x231821:0x3c2a32);}
        return blazes[step]=Image.CreateFromData(30,24,false,Image.Format.Rgba8,fire);
    }
    static readonly string[] FallInk={"4f97a8","8ccbd0","b9e2e0","2f6a80"};
    void SecretLife()
    {
        foreach(var (kind,x,y,wide,high) in lively){
            float t=clock+(x*7+y*3)%50*.13f;
            switch(kind){
                case RiverPaint.Alive.Fall:
                    for(int i=0;i<34;i++){
                        int lane=i*17%wide,len=5+i%5*2,b=(int)(t*(58+i%4*9)+i*23)%(high+len)-len;
                        int from=Math.Max(0,b),to=Math.Min(high,b+len);
                        if(to>from)Box(x+lane,y+from,i%5==0?2:1,to-from,FallInk[i%4]);
                    }
                    // Foam throws itself about at the foot.
                    for(int i=0;i<9;i++){int hop=(int)(t*8+i*3)%4;Box(x+i*wide/9+hop,y+high-1-hop,3,1,hop<2?"f0fbf6":"b9e2e0");}
                    for(int i=0;i<3;i++){float p=(t*.5f+i/3f)%1;int r=(int)(wide/2*p)+8;Box(x+wide/2-r,y+high+3+(int)(5*p),5,1,p<.7f?"8ccbd0":"4f8a9c");Box(x+wide/2+r-4,y+high+3+(int)(5*p),5,1,p<.7f?"8ccbd0":"4f8a9c");}
                    break;
                case RiverPaint.Alive.Coal:
                    if(wide==0)frame.BlendRect(Blaze((int)(t*7.5f)&3),new(0,0,30,24),new(x-15,y-19));
                    else for(int i=0;i<3;i++)Box(x-2+i%2*2,y-12+(int)(t*26+i*5)%13,1,3,i==0?"ffc07a":"e8622c");
                    for(int i=0;i<2;i++){float p=(t*.42f+i*.5f)%1;if(p<.8f)Box(x+(int)(7*MathF.Sin(p*7+i*3+x)),y-10-(int)(p*30),1,1,p<.4f?"ffc07a":"c8502a");}
                    break;
                case RiverPaint.Alive.Melt:
                    for(int i=0;i<high/14;i++){int b=(int)(t/.12f+i*14)%high;if(b%12 is >4 or <1 && b+3<high)Box(x+(i*3)%3,y+b,3,3,i%3==0?"e0602c":"c2441f");}
                    break;
                case RiverPaint.Alive.Porthole:{
                    int rock=(int)MathF.Round(1.4f*MathF.Sin(t*1.3f));
                    for(int j=0;j<3;j++){int b=1+j*3+rock,w=(int)MathF.Sqrt(Math.Max(0,96-b*b));Box(x-w+1,y+b,2*w-1,1,wide==1?j==0?"b4e2e0":"79b2b8":j==0?"79b2b8":"3a6a7c");}
                    break;}
                case RiverPaint.Alive.Drip:{
                    float p=t%(2.2f+x%7*.15f);
                    if(p<.35f)Box(x,y-(int)(46*(1-p/.35f)*(1-p/.35f)),1,3,"b9e2e0");
                    else if(p<1.3f){float q=(p-.35f)/.95f;int r=2+(int)((wide-3)*q),v=1+(int)(3*q);for(int i=0;i<14;i++){float a=i*MathF.Tau/14;Box(x+(int)(r*MathF.Cos(a)),y+(int)(v*MathF.Sin(a)),2,1,q<.5f?"b4dcdc":"6d9aa4");}}
                    break;}
                case RiverPaint.Alive.Petal:{
                    float p=t%7/5;
                    if(p<1){int a=x+(int)(12*MathF.Sin(p*9)+p*16),b=y-26+(int)(p*62);Box(a,b,2,1,"d57f94");Box(a+((int)(t*4)&1),b+1,1,1,"a84a68");}
                    break;}
                case RiverPaint.Alive.Leaf:{
                    int sway=(int)MathF.Round(1.3f*MathF.Sin(t*1.1f));
                    Box(x,y-14,1,9,"3f4c36");Box(x+sway/2,y-5,1,5,"3f4c36");Box(x+sway-1,y,4,3,"192930");Box(x+sway-1,y,3,2,"52703e");Box(x+sway-1,y,2,1,"91a451");Box(x-sway-2,y-6,3,2,"375540");Box(x-sway-2,y-6,1,1,"91a451");
                    break;}
                case RiverPaint.Alive.Sand:{
                    // Some of the leaks run all the time. Others stop, and then the last grains fall.
                    float run=wide==0?0:t%(5+wide),stop=2.2f+wide*.6f;
                    int first=run<stop?0:(int)((run-stop)*60),last=wide>0 && run<.6f?(int)(run*70):high;
                    last=Math.Min(high,last);
                    if(first<last){
                        Box(x,y+first,1,last-first,"a47c50");if(first<high/3 && last>high/3)Box(x+1,y+high/3,1,last-high/3,"8a6844");
                        for(int i=0;i<5;i++){int b=(int)(t*44+i*high/5f)%high;if(b>=first && b<last-1)Box(x+(b>high/2?i%2:0),y+b,1,2,"dcb880");}
                    }
                    Box(x-4,y+high-1,10,2,"8a6844");Box(x-3,y+high-1,7,1,"b58a58");Box(x-2,y+high-2,4,1,"dcb47a");
                    break;}
                case RiverPaint.Alive.Star:{
                    // One painted star after another is bright for a moment.
                    float p=(clock+x*.37f)%5.2f/.9f;
                    if(p<1){int r=p is >.3f and <.7f?3:2;Box(x-r,y,2*r+1,1,"8fa6d8");Box(x,y-r,1,2*r+1,"8fa6d8");Box(x-1,y,3,1,"ffffff");Box(x,y-1,1,3,"ffffff");}
                    break;}
                case RiverPaint.Alive.Glint:{
                    float p=t%2.4f/.5f;
                    if(p<1){int b=y+3+(int)(p*(high-6));Box(x-1,b,3,2,"ffffff");Box(x-3,b+1,2,1,"e4fbff");if(p is >.3f and <.7f){Box(x,b-3,1,8,"ffffff");Box(x-4,b,9,1,"e4fbff");}}
                    break;}
                case RiverPaint.Alive.Tail:{
                    // It was here a moment ago.
                    float p=t%6.5f;
                    if(p<1.1f){int len=(int)(14*(1-p/1.1f));for(int i=0;i<len;i++){int b=y+2+(int)(2*MathF.Sin(i*.6f+t*14)*i/14f);Box(x+3+i,b+1,1,1,"3a2028");Box(x+3+i,b,1,i<6?2:1,i%4==0?"96505e":"c97f80");}}
                    else if(p is >3 and <5.4f && p%1.2f>.12f){Box(x-3,y-1,1,1,"d8a0a0");Box(x+1,y-1,1,1,"d8a0a0");}
                    break;}
                case RiverPaint.Alive.Belt:
                    for(int i=0;i<wide;i+=10)Box(x+(i+(int)(t*14))%wide,y,3,2,"6d6068");
                    for(int i=0;i<4;i++){
                        // Rough billets ride past. The hall never runs out of them.
                        int a=(int)(t*14+i*wide/4)%wide;
                        if(a<8 || a>wide-10)continue;
                        Box(x+a-6,y-7,13,7,"1c1524");Box(x+a-5,y-6,11,6,i%2==0?"7a6e74":"8a5648");Box(x+a-5,y-6,11,1,i%2==0?"b4a8a6":"d8805a");Box(x+a+4,y-5,2,5,"4a4048");
                    }
                    break;
                case RiverPaint.Alive.Spore:
                    for(int i=0;i<5;i++){float p=(t*.16f+i*.2f)%1;if(p<.85f)Box(x+i*wide/2-wide+(int)(5*MathF.Sin(p*8+i*2)),y+8-(int)(p*32),1,1,p<.5f?"c8f4d8":"6fa89a");}
                    break;
                case RiverPaint.Alive.Lamp:{
                    int a=x+(int)MathF.Round(2.4f*MathF.Sin(t*1.2f));
                    Stroke(x,y-1,a,y+4,1,"2c211f");
                    Box(a-4,y+4,9,11,"1c1524");Box(a-3,y+5,7,9,"8a7350");Box(a-2,y+7,5,6,"f0a040");Box(a-1,y+8+((int)(t*7)&1),3,4,"ffe0a0");Box(a-4,y+4,9,2,"c0a068");
                    frame.Glow(a,y+10,24,18,Canvas.Ink("ffb45c"),.36f);
                    break;}
                case RiverPaint.Alive.Pool:
                    for(int i=0;i<5;i++){int a=(int)(wide*.4f*MathF.Sin(t*.35f+i*2.1f)),w=6+(int)(4*MathF.Sin(t*.9f+i));Box(x+a-w,y-4+i*2,2*w,1,i%2==0?"36584e":"1d3438");}
                    break;
                case RiverPaint.Alive.Water:
                    for(int i=0;i<6;i++){int a=(int)(t*5+i*wide/6)%Math.Max(1,wide-10);if(MathF.Sin(t*1.4f+i*2)>-.3f)Box(x+a,y+i%3*2,5+i%3*2,1,i%2==0?"9cd0dc":"6a9ab4");}
                    break;
                case RiverPaint.Alive.Thread:{
                    // A light runs along the thread from one spindle to the next.
                    float p=t%3.2f/1.1f;
                    if(p<1){int a=x+(int)(wide*p),b=y+(int)(4*p*(1-p)*high);Box(a-2,b,5,1,"ffffff");Box(a,b-1,1,3,"ffffff");}
                    break;}
            }
        }
    }

    /// <summary>The post that holds a room's puzzle. The head belongs to the dungeon, and its second stage shows what has changed.</summary>
    void SecretPost(SecretTrial trial)
    {
        int x=(int)trial.Station.X,y=(int)trial.Station.Y,step=(int)(visit.Time*7)%6;
        bool done=trial.Stage>0;
        string door=visit.Temple.Door;
        var s=HallStone.For(door);
        string Tone(int c,int d)=>new Color((uint)RiverPaint.Mixed(c,d)<<8|255).ToHtml(false);
        string dark=Tone(s.Wall,-52),low=Tone(s.Wall,-14),mid=Tone(s.Wall,18),lit=Tone(s.Wall,58),trim=Tone(s.Trim,20),shine=Tone(s.Trim,64);
        frame.CastBlock(x-11,y,22,8,18);frame.Contact(x+1,y,16,5,.45f);
        // The foot is the same everywhere.
        Box(x-13,y-5,26,8,"1c1524");Box(x-12,y-4,24,6,low);Box(x-12,y-4,24,1,lit);Box(x+5,y-3,7,5,dark);
        Box(x-9,y-16,18,12,"1c1524");Box(x-8,y-15,16,11,mid);Box(x-8,y-15,3,11,lit);Box(x+3,y-15,5,11,low);Box(x-8,y-6,16,1,dark);
        int top=y-17;
        switch(door){
            case "burrow":
                // A spout, and a bottle on its hook.
                Box(x-10,top-13,8,15,"1c1524");Box(x-9,top-12,6,14,mid);Box(x-9,top-12,2,14,lit);
                Box(x-9,top-14,15,6,"1c1524");Box(x-8,top-13,13,4,mid);Box(x-8,top-13,13,1,lit);
                Box(x+3,top-8,2,2,"1c1524");
                if(!done)Box(x+3,top-7+step%3,2,2,step<3?"b9e2e0":"4f97a8");
                Box(x,top-5,9,8,"1c1524");Box(x+2,top-7,5,3,"1c1524");Box(x+1,top-4,7,6,"5d8a84");Box(x+3,top-6,3,2,"a8d0c4");
                if(done){Box(x+1,top-3,7,5,"4f97a8");Box(x+1,top-3+(step<3?0:1),7,1,"b9e2e0");}
                Box(x+2,top-3,1,3,"e0f4ec");
                break;
            case "thorncourt":
                Oval(x-1,top-1,8,3,"1a2a2a");Oval(x-2,top-2,6,2,"3d5c44");
                Stroke(x,top-2,x+(step<3?0:1),top-11,3,"1a2a2a");Stroke(x,top-2,x+(step<3?0:1),top-11,1,"6b9c62");
                int nod=step<3?0:1;
                if(done){
                    // Lit: the bud has let go of its first petals.
                    frame.Glow(x+nod,top-16,24,20,Canvas.Ink("cfeaa0"),.45f);
                    foreach(int d in new[]{-1,1}){Oval(x+nod+d*5,top-14,4,3,"24443c");Oval(x+nod+d*5,top-15,3,2,"9cc890");Box(x+nod+d*5-1,top-16,2,1,"d6f0b8");}
                    Oval(x+nod,top-16,3,4,"d6f0b8");Box(x+nod-1,top-18,2,4,"fbffe4");
                }else{Oval(x+nod,top-15,4,6,"24443c");Oval(x+nod,top-15,3,5,"8d3c59");Oval(x+nod-1,top-16,1,3,"d57f94");Box(x+nod,top-19,1,8,"5a2440");}
                break;
            case "crucible":
                // An anvil. The bar cools between the blow and the water.
                Box(x-5,top-5,10,7,"1c1524");Box(x-4,top-5,8,6,"4a434c");Box(x-4,top-5,2,6,"7a6e74");
                Box(x-13,top-11,25,7,"1c1524");Box(x-11,top-10,22,5,"5d5560");Box(x-11,top-10,22,1,"c4b8b4");Box(x-14,top-10,4,3,"1c1524");Box(x-13,top-9,3,1,"8c8288");
                Box(x-6,top-14,15,4,"1c1524");Box(x-5,top-13,13,2,done?"c2441f":step<3?"f08a48":"e0702f");Box(x-5,top-13,done?4:8,1,done?"ec7a40":"ffd08a");
                if(done)Box(x+4,top-14,5,3,"7a6e74");
                for(int i=0;i<3;i++)if((step+i*2)%6<4)Box(x-3+i*4,top-16-(step+i*2)%6*2,1,1,i==1?"ffc07a":"c8502a");
                break;
            case "blackwake":
                // A small derrick with its wheel and hook.
                Box(x-8,top-15,5,17,"1c1524");Box(x-7,top-14,3,16,"7a5a44");Box(x-7,top-14,1,16,"b8946a");
                Stroke(x-6,top-13,x+7,top-16,4,"1c1524");Stroke(x-6,top-13,x+7,top-16,2,"97765a");
                Oval(x+7,top-14,4,4,"1c1524");Oval(x+7,top-14,3,3,"a58d5e");
                {float a=done?step*MathF.PI/9:step*.05f;for(int i=0;i<3;i++)Box(x+7+(int)MathF.Round(2*MathF.Cos(a+i*2.09f)),top-14+(int)MathF.Round(2*MathF.Sin(a+i*2.09f)),1,1,"3a2f2c");}
                Box(x+10,top-13,1,done?7:9,"d4c4a0");
                if(done){Box(x+5,top-7+(step<3?0:1),11,8,"1c1524");Box(x+6,top-6+(step<3?0:1),9,6,"80593c");Box(x+6,top-6+(step<3?0:1),9,1,"b8845c");}
                else{int sway=step<3?0:1;Box(x+9+sway,top-4,3,1,"8f9eb4");Box(x+11+sway,top-3,1,3,"8f9eb4");Box(x+8+sway,top-1,3,1,"c6d2da");Box(x+8+sway,top-2,1,1,"c6d2da");}
                break;
            case "khepra":{
                // A bronze mirror on a fork. It leans to the sun step by step.
                Stroke(x-7,top+1,x-9,top-9,3,"1c1524");Stroke(x+7,top+1,x+9,top-9,3,"1c1524");Stroke(x-7,top+1,x-9,top-9,1,shine);Stroke(x+7,top+1,x+9,top-9,1,trim);
                int tilt=done?6:new[]{7,6,5,4,5,6}[step];
                Oval(x,top-10,9,tilt+2,"1c1524");Oval(x,top-10,8,tilt+1,"8a5c30");Oval(x-1,top-11,6,Math.Max(1,tilt-1),done?"fff0b8":"d2a24e");
                Box(x-4,top-12,4,1,"fff6d8");
                if(done)frame.Glow(x,top-10,26,20,Canvas.Ink("ffe2a0"),.4f+.03f*(step<3?step:6-step));
                break;}
            default:{
                // An ice spindle that winds one pale thread.
                Box(x-1,top-22,3,24,"1c1524");Box(x,top-21,1,22,"c9a462");
                for(int j=0;j<16;j++){int w=1+(int)(5*MathF.Sin(j*MathF.PI/16));Box(x-w-1,top-18+j,2*w+3,1,"1c1524");Box(x-w,top-18+j,2*w+1,1,(j+step)%6<2?"ffffff":(j+step)%6<4?"b4cce8":"8ea6d4");Box(x+w,top-18+j,1,1,"6a80b4");}
                if(done){Oval(x,top-10,7,4,"5f93b8");Oval(x-1,top-11,5,2,"d9f6ff");for(int i=-1;i<2;i++)Box(x+i*5,top-7,1,4+i*i,"b4e2f0");}
                else Stroke(x+4,top-8+step/2,x+13,top+6,1,"b4cce8");
                break;}
        }
    }
}

internal sealed partial class RiverPaint
{
    internal static int Mixed(int c,int d)=>Shade(c,d);
}
