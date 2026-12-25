using System;

// The household of the Forgotten Kingdom. They keep the people quiet, and the people are afraid of you.
static partial class Bestiary
{
    static partial void Household()
    {
        Add("Watchman",184,112,14,Watchman);
        Oathbound();
        Add("Hound",72,52,12,Hound);
        Add("Hound Table",116,64,40,HoundTable);
        Add("Hound Print",14,24,1,(c,p)=>{foreach(var (x,y) in new[]{(-3,-3),(-1,-5),(1,-5),(3,-3)})c.Dot(x,y,1,1,"1d141c");c.Dot(-1,-3,3,2,"1d141c");});
        Add("Bell Ringer",124,152,14,BellRinger,66);
        Add("Butler",100,92,13,Butler);
        Add("Butler Chair",44,64,10,(c,p)=>DinnerChair(c));
    }
    const string Plate1="1b2130 343e50 5c6a7c 8e9eaa d0dce0",Plate0="141824 262e3e 424e60 6a7888 9caab4",Royal="1c1230 32204e 503474 74529a a484c4",Evening="0e0c16 1a1726 2a2639 433d55 6a6280",Glove="6a6678 a09cac d4d0d8 f4f2f0 ffffff",
        Dark="07040c 0a0610 0f0914 160d1b 24161f";
    /// <summary>A guard who stands on the inside of the door. Rank 0 is still, rank 1 has turned to you.</summary>
    static void Watchman(Clay c,Pose p)
    {
        bool awake=p.Rank==1||p.Wind>0||p.Hit>0;
        float w=p.Wind,h=p.Hit,live=awake?1:0,s=p.Step*live,lean=-4*w+8*h,dip=2*w+4*h,hip=-26+dip*.5f;
        void Leg(int d)
        {
            float foot=d*5+s*d*-2.5f+(d>0?9:-7)*h-(d<0?4:0)*w,up=Math.Max(0,-p.Lift*d)*2*live;
            string metal=d>0?Plate0:Plate1;
            c.Tube(metal,d*4,hip,4.6f,(d*4+foot)/2+1.5f,-14-up,3.8f,foot,-4-up,3.4f);
            c.Ball((d*4+foot)/2+2,-14-up,3.4f,3.2f,metal);
            c.Tube(metal,foot-2,-2.4f-up,2.6f,foot+5,-1.8f-up,2);
        }
        float sx=lean,sy=-49+dip+p.Breath*.4f*live;
        // The spear stands straight until something makes a sound.
        float gx,gy,ax,ay;
        if(h>0)(gx,gy,ax,ay)=(sx+16+6*h,sy+10,1,.04f);
        else if(w>0)(gx,gy,ax,ay)=(sx+9-10*w,sy+9-2*w,.98f,-.18f+.2f*w);
        else(gx,gy,ax,ay)=(sx+16,sy+13,.02f*s,-1);
        float back=h>0?26:w>0?24:31,front=h>0?38:w>0?42:44;
        void Spear()
        {
            c.Tube(Wood,Grain,gx-ax*back,gy-ay*back,1.5f,gx+ax*front,gy+ay*front,1.4f);
            float a=MathF.Atan2(ay,ax);
            c.Spike(Whetted,gx+ax*front,gy+ay*front,a,15,7,3);c.Ball(gx+ax*front,gy+ay*front,2.4f,2.4f,Brass);
        }
        Leg(1);
        c.Tube(Plate0,sx+9,sy+3,4,sx+13+(gx-sx-13)*.3f,sy+11,3.4f,gx,gy,2.8f);
        Leg(-1);
        c.Tube(Plate1,0,hip,8,sx*.5f,(hip+sy)/2,9,sx,sy+4,10.5f);
        // A tabard with no arms on it. Somebody picked out the thread.
        c.Plate(Royal,2,(u,v)=>Math.Abs(u-sx*.5f)<1?-1:(int)MathF.Floor(u*.3f+90)%3==0?-1:0,sx-6,sy+1,sx+7,sy+1,sx*.4f+8,hip,8-s,-13,3,-11,-3,-13,-7-s,-11,sx*.4f-7,hip);
        c.Tube(Brass,sx*.3f-8,hip-2,1.5f,sx*.3f+9,hip-2,1.5f);
        if(h==0&&w==0)Spear();
        for(int d=1;d>=-1;d-=2)c.Ball(sx+d*10,sy+2,5.6f,5,d>0?Plate0:Plate1);
        // The slit has the shape of a T. Asleep, it is only dark.
        float turn=awake?2:0,hx=sx+turn*.6f,hy=sy-10+2*h;
        c.Tube(Plate0,sx,sy-1,4,hx,hy+5,4);
        c.Ball(hx,hy,8,9.4f,Plate1,0,(u,v)=>Math.Abs(u-.12f*turn)<.08f?1:0);
        c.Plate(Plate1,2,hx-7,hy+1,hx+7.5f,hy+1,hx+5,hy+10,hx-4,hy+10);
        c.Dot(hx-4+turn,hy-1,9,2,"0a0810");c.Dot(hx+turn-.5f,hy+1,2,6,"0a0810");
        if(awake)for(int d=0;d<2;d++)c.Dot(hx-2.5f+turn+d*5,hy-1,2,1,w>0||h>0?"fff3c8":"b8a6d8");
        c.Tube(Brass,hx-7,hy-3.5f,1,hx,hy-5,1.2f,hx+7.5f,hy-3.5f,1);
        if(h>0||w>0)Spear();
        // The near arm hangs open, a little in front of whoever stands behind it.
        float nx=h>0||w>0?gx-ax*14:sx-14,ny=h>0||w>0?gy-ay*14:sy+20;
        c.Tube(Plate1,sx-10,sy+4,4,sx-15,sy+12,3.6f,nx,ny,3);
        c.Ball(nx,ny,3.2f,3,Plate0);c.Ball(gx,gy,3,2.9f,Plate0);
    }
    /// <summary>Two eyes and nothing else. Rank 1 is the moment when a blow shows where the rest of it is.</summary>
    static void Hound(Clay c,Pose p)
    {
        float w=p.Wind,h=p.Hit,x=12-3*w+10*h,y=-17+5*w-7*h+p.Breath*.5f;
        if(p.Rank==1){
            // Dust hangs on the coat for a moment.
            float[] line={-24,-22,-18,-26,-8,-25,2,-27,8,-31,14,-29,22,-23,20,-19,11,-18,8,-12,8,-1,4,-1,4,-12,-12,-13,-15,-7,-13,-1,-17,-1,-20,-8,-19,-17,-24,-22};
            for(int i=0;i+3<line.Length;i+=2)for(float t=0;t<1;t+=.2f)c.Dot(line[i]+(line[i+2]-line[i])*t,line[i+1]+(line[i+3]-line[i+1])*t,1,1,"cbb8dc");
        }
        bool blink=p.Frame==6&&p.Rank==0;
        string glow=w>0||h>0?"ffe07c":"8a7a58",core=w>0||h>0?"fffbe0":"d8c488";
        for(int d=0;d<2;d++){
            float ex=x+d*7;
            if(blink){c.Dot(ex,y,3,1,"3a3040");continue;}
            c.Dot(ex-1,y,5,1,glow);c.Dot(ex,y-1,3,3,glow);c.Dot(ex+1,y,1,1,core);
            if(w>0||h>0)c.Dot(ex+1,y-1,1,3,"2a1218");
        }
        if(h>0)for(int i=0;i<5;i++){c.Dot(x-1+i*3,y+6,1,2+i%2,"f4f2f0");c.Dot(x+i*3,y+11-i%2,1,2,"f4f2f0");}
        else if(w>.5f)for(int i=0;i<4;i++)c.Dot(x+i*3,y+5,1,1,"c8c0c8");
    }
    /// <summary>A set table. The cloth moves with whatever is under it, and lifts before the jump.</summary>
    static void HoundTable(Clay c,Pose p)
    {
        const string cloth="5a4c5c 94869a c8bcc4 ece4dc fffaf0";
        float w=Math.Max(p.Wind,p.Hit),s=p.Step;
        foreach(int d in new[]{-1,1}){c.Tube(Wood,Far,d*36,-24,2.2f,d*38,-4,1.8f);c.Tube(Wood,Grain,d*40,-20,2.4f,d*42,-1,2);}
        c.Plate(Dark,0,-36,-22,36,-22,34,-3,-34,-3);
        // The hem hangs in points. One of them is pushed out from inside.
        float Hem(int i)=>-9-(i%2)*4+(i>=5&&i<=7?-9*w-(i==6?1.5f+s*1.5f:0):0);
        var edge=new System.Collections.Generic.List<float>{-43,-29,43,-29};
        for(int i=8;i>=0;i--){edge.Add(-46+i*11.5f+(i==6?3*w:0));edge.Add(Hem(i));}
        c.Plate(cloth,2,(u,v)=>{
            float fold=(u+60)/11.5f%1;
            return v<-27?1:fold<.18f?-2:fold<.34f?-1:Math.Abs(u-23)<9?1:0;
        },edge.ToArray());
        c.Plate(cloth,3,-43,-34,43,-34,45,-28,-45,-28);
        // Dinner is still warm.
        for(int d=-1;d<=1;d+=2){
            c.Ball(d*25,-32,9,2.6f,Glove);c.Ball(d*25,-34.5f,5,2.6f,"4a2018 7c3c22 b06a34 d69a52 f4cc84");
            for(int i=0;i<3;i++)c.Dot(d*25-2+i%2*3+MathF.Round(s*(i%2==0?1:-1)),-40-i*3,1,2,"a89eb0");
        }
        c.Tube(Glove,0,-33,1.9f,0,-43,1.7f);c.Leaf(0,-43,-1.57f+s*.12f,7,"8a3a1c d2702c f6b048 ffe08f fffbe0");
        c.Tube(Brass,-3,-32,1.2f,3,-32,1.2f);
    }
    /// <summary>One pull, and every candle goes out. The rope goes up into the dark.</summary>
    static void BellRinger(Clay c,Pose p)
    {
        float w=p.Wind,h=p.Hit,s=p.Step,swing=h>.9f?-.36f:h>0?.2f:.12f*w+.02f*s,x=20,top=-88;
        float bx=x+MathF.Sin(swing)*-26,by=top+34;
        // The bell is as heavy as he is.
        for(int y=-138;y<top;y+=2)c.Dot(x,y,2,1,y<-120?"3a2c38":"8a6a4a");
        c.Tube(Wood,x-5,top,2,x+6,top,2);
        void Bell(float u,float v,out float px,out float py){float a=MathF.Cos(swing),b=MathF.Sin(swing);px=x+u*a-v*b;py=top+u*b+v*a;}
        var ring=new System.Collections.Generic.List<float>();
        foreach(var (u,v) in new[]{(-4f,3f),(4f,3f),(9f,7f),(12f,16f),(14f,26f),(20f,34f),(-20f,34f),(-14f,26f),(-12f,16f),(-9f,7f)}){Bell(u,v,out float px,out float py);ring.Add(px);ring.Add(py);}
        Bell(-swing*60,38,out float cx,out float cy);
        c.Ball(cx,cy,3.6f,3.6f,Brass);
        c.Plate(Brass,2,(u,v)=>{float t=(u-x)/18;return t<-.45f?1:t<-.2f?2:t>.55f?-2:t>.2f?-1:0;},ring.ToArray());
        Bell(-20,34,out float ax,out float ay);Bell(20,34,out float dx,out float dy);
        c.Tube(Brass,ax,ay,1.8f,dx,dy,1.8f);
        Bell(-12,17,out ax,out ay);Bell(12,17,out dx,out dy);c.Line(ax,ay,dx,dy,"7c4831");c.Line(ax,ay+2,dx,dy+2,"7c4831");
        // A long robe with a tall, narrow hood. He pulls with his whole back.
        float lean=-3*w+4*h,sink=5*w-2*h,sx=-14+lean,sy=-46+sink+p.Breath*.4f;
        c.Plate(Royal,2,(u,v)=>{float f=MathF.Cos((u+14)*.62f+v*.03f);return f>.6f?1:f<-.5f?-2:0;},sx-7,sy,sx+7,sy,-3+lean*.4f,-24,1,-1,-7,-3,-14,0,-21,-3,-29,-1,-25+lean*.4f,-24);
        float hx=sx+1.5f,hy=sy-9;
        c.Spike(Royal,hx-1,hy-5,-1.75f,13,11,2);
        c.Ball(hx,hy,8.6f,9.6f,Royal);
        c.Ball(hx+1.5f,hy+1,5.6f,7,Dark);c.Ball(hx+2,hy+1.5f,4.6f,6,Pale);
        c.Line(hx,hy,hx+1,hy+1,Tones(Pale,1));c.Line(hx+4,hy+1,hx+5,hy,Tones(Pale,1));
        // The sleeves fall back from thin wrists. Both hands are on the rope of the bell.
        float rx=x-9+swing*20,ry=top+42+12*w-6*h;
        c.Line(x-2,top+36,rx,ry+9,"b8976c");c.Line(x-1,top+36,rx+1,ry+9,"866a54");
        for(int d=1;d>=-1;d-=2){
            float gy=ry+(d>0?0:6),ex=(sx+rx)/2+1,ey=(sy+gy)/2+7;
            c.Tube(Royal,d>0?Far:null,sx+d*3+2,sy+4,4.2f,ex,ey,4.6f,rx-6,gy+3,3.6f);
            c.Tube(Pale,rx-6,gy+2,1.7f,rx,gy,1.9f);c.Ball(rx,gy,2.4f,2.3f,Pale);
        }
    }
    static void DinnerChair(Clay c)
    {
        c.Tube(Wood,Far,-8,-22,1.6f,-9,-3,1.5f);c.Tube(Wood,Far,8,-23,1.6f,9,-4,1.5f);
        c.Tube(Wood,Grain,8,-22,1.8f,10,-48,1.7f);c.Tube(Wood,Grain,-6,-24,1.8f,-5,-50,1.7f);
        foreach(int y in new[]{-46,-39,-32})c.Tube(Wood,Grain,-5,y-1,1.8f,1,y-3,2,9,y,1.8f);
        c.Plate(Royal,2,-10,-22,8,-25,12,-20,-7,-17);
        c.Tube(Wood,Grain,-8,-18,1.8f,-8,-1,1.6f);c.Tube(Wood,Grain,11,-20,1.8f,12,-1,1.6f);c.Tube(Wood,Grain,-8,-9,1.2f,12,-10,1.2f);
    }
    /// <summary>He holds one finger to his lips. In a windup the other hand has already found your chair.</summary>
    static void Butler(Clay c,Pose p)
    {
        // One step lighter than the coats at the table, because he walks in the rain at night.
        const string suit="0c0b16 1d1b2e 302e46 4c4a68 7a7898",lining="14121f 25203a 3b3458 5a5080 8078a8",hairs="3a3846 5e5c6c 8c8a98 b8b6c0 e6e4e8";
        bool rests=Resting(p);
        float w=p.Wind,h=p.Hit,s=rests?0:p.Step,lean=-2*w+9*h,dip=3*h,hip=-24+dip,wave=rests?Wave(p,1.2f):p.Step,late=rests?Wave(p,2.2f):p.Lift;
        float breath=rests?Inhale(p):p.Breath*.4f,nod=rests?Inhale(p,1):breath;
        float sx=lean,sy=-48+dip+breath;
        // The two tails of his coat hang behind the legs. They swing a moment after he does.
        for(int d=1;d>=-1;d-=2){
            float u=sx*.4f+d*2.4f-1.5f,ex=d*6-3*h-2-w+wave*1.1f+(d>0?0:late*.5f);
            c.Plate(d>0?lining:suit,d>0?1:2,(x,y)=>y>-14?0:y<-20?-1:0,u-3.4f,hip-4,u+3.4f,hip-4,ex+2.6f,-9,ex-.6f,-6,ex-3.6f,-10);
        }
        for(int d=1;d>=-1;d-=2){
            float foot=d*3.8f+s*d*-3+(d>0?8:-6)*h,up=rests?0:Math.Max(0,-p.Lift*d)*1.6f,knee=(d*3+foot)/2+.8f;
            // A pressed crease runs down the front of each leg.
            c.Tube(suit,(u,v)=>(d>0?-1:0)+(Math.Abs(v-.15f)<.16f?1:0),d*3.2f,hip,3.6f,knee,-12-up,3,foot,-3-up,2.5f);
            c.Ball(foot+2,-1.8f-up,4.8f,2.3f,"07060e 100e1a 1e1c2e 383650 6e6c8c");c.Dot(foot+1,-3.4f-up,2,1,"8a88a8");
        }
        c.Tube(suit,(u,v)=>v>.62f?-1:0,0,hip-1,6.2f,sx*.6f,(hip+sy)/2,6.8f,sx,sy+3,8.2f);
        // Shirt, waistcoat and two lapels.
        c.Plate(Glove,2,(x,y)=>x>sx+4?-1:0,sx-2,sy-1,sx+6,sy-1,sx*.8f+3,sy+15);
        c.Plate(lining,2,sx*.8f,sy+13,sx*.8f+5.2f,sy+13,sx*.7f+4.4f,sy+19,sx*.7f+.4f,sy+19);
        c.Line(sx-3,sy,sx*.8f+2,sy+15,"7a7898");c.Line(sx-4,sy+1,sx*.8f+1,sy+15,"0c0b16");
        c.Line(sx+7,sy,sx*.8f+4,sy+15,"4c4a68");c.Line(sx+8,sy+1,sx*.8f+5,sy+15,"0c0b16");
        c.Line(sx*.7f+1.6f,sy+19,sx*.45f+1,hip-3,"0c0b16");
        for(int d=-1;d<=1;d+=2)c.Spike(Sash,sx+2.5f+d*5,sy+1,d>0?3.14f:0,5.5f,5,2);
        for(int i=0;i<2;i++)c.Dot(sx*.7f+2,sy+12+i*4,1,1,"e0a451");
        // Grey hair, combed flat. The face has been polished until nothing was left on it.
        float hx=sx+2,hy=-58+dip+nod,tilt=.12f*w-.1f*h;
        c.Tube(Pale,Far,sx+1,sy,2.7f,hx,hy+5,2.7f);
        c.Ball(hx,hy,7.2f,8.8f,Pale,tilt);
        c.Line(hx-1,hy,hx,hy+1,Tones(Pale,1));c.Line(hx+4,hy+1,hx+5,hy,Tones(Pale,1));
        if(w>.5f||h>0)for(int d=0;d<2;d++)c.Dot(hx-1+d*5,hy,1,2,"150d1c");
        c.Ball(hx-2,hy-5,7,4.4f,hairs,tilt-.05f,(u,v)=>(int)MathF.Floor(v*6+u*2+20)%2==0?-1:0,.3f);
        c.Tube(hairs,Far,hx-6,hy-3,1.8f,hx-6.2f,hy+2,1.2f);
        // The finger stays where it is, even when he runs. At rest the wrist turns a little.
        float turn=rests?late:0,wx=hx+7.8f,wy=hy+8.4f;
        c.Tube(suit,Far,sx+7,sy+3,3.3f,sx+14,sy+10,3.1f,wx+.6f,wy+2,2.5f);
        c.Ball(wx,wy,1.9f,1.7f,Glove,0,Far);
        c.Ball(hx+7.5f,hy+7,2.7f,2.6f,Glove);c.Tube(Glove,hx+6.5f,hy+6,1.1f,hx+4,hy+3,.8f);
        c.Dot(hx+8+turn*.7f,hy+4.4f,1,2,"d4d0d8");
        if(w>0||h>0){
            float gx=sx+(h>0?27:21),gy=sy+(h>0?9:16-8*w);
            c.Tube(suit,sx-7,sy+3,3.6f,sx+(h>0?8:5),sy+(h>0?12:15),3.4f,gx-3,gy+1,2.7f);
            c.Ball(gx-3,gy+1,1.8f,2.6f,Glove,0,Far);
            for(int i=-2;i<=2;i++)c.Spike(Glove,gx,gy,(h>0?.1f:-.3f)+i*.36f,8,2,3);
            c.Ball(gx,gy,3,2.8f,Glove);
        }
        else{
            // A thin gap keeps the arm apart from the coat.
            c.Line(sx-5.4f,sy+9,sx-5.4f,sy+21,"0c0b16");c.Line(sx-4.6f,sy+9,sx-4.6f,sy+20,"25203a");
            c.Tube(suit,sx-7,sy+3,3.5f,sx-10.8f,sy+13,3.1f,sx-9.4f,sy+21.6f,2.5f);
            c.Ball(sx-9.2f,sy+23,2.5f,1.3f,Glove,0,Far);c.Ball(sx-8.9f,sy+25.4f,2.6f,2.8f,Glove);
            c.Dot(sx-8,sy+27.4f,1,1,"a09cac");
        }
        // Light on the shoulder that faces the lamps.
        c.Line(sx-9,sy+1,sx-6,sy-.4f,"a4a2c0");
    }
}
