using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using V=System.Numerics.Vector2;

// The halls below the Old Mines. The first two are rock, the next three are flesh and ribs, and the last ones hold a sky.
internal sealed partial class RiverPaint
{
    /// <summary>Where the stars are in the walls. The live drawing uses the same places. Size 3 is an eye.</summary>
    internal static (int X,int Y,int Size)[] WallStars(int depth)
    {
        var random=new Random(911);
        var list=new System.Collections.Generic.List<(int,int,int)>();
        for(int i=0;i<(depth>=3?150:46);i++){
            int side=i%4,x,y;
            if(side<2){x=L-14+random.Next(R-L+28);y=Crown+7+random.Next(T-Crown-15);}
            else{x=side==2?View.Left+2+random.Next(L-View.Left-8):R+7+random.Next(View.Right-R-9);y=View.Top+4+random.Next(View.Height-8);}
            // The doors and the lamps stay clear.
            if(Math.Abs(x-240)<46 && y<T+4 || (x<L || x>R) && y is >84 and <192)continue;
            list.Add((x,y,i%9==0?3:i%4==0?2:1));
        }
        return list.ToArray();
    }
    // Wet red flesh, or the night with a red rim.
    (Weave Broad,Weave Fine) MeatRows(int wide,int x,int top,int bottom,bool night)=>night?
        (new(this,wide,x+700,1,38,top*1.3f,bottom*1.3f),new(this,wide,x+50,1,11,top,bottom)):
        (new(this,wide,x,.8f,23,top*1.4f,bottom*1.4f),new(this,wide,x,1,7,top*1.7f,bottom*1.7f));
    static void MeatRow((Weave Broad,Weave Fine) meat,Span<float> broad,Span<float> fine,int y,bool night)
    {
        meat.Broad.Row(broad,y*(night?1.3f:1.4f));meat.Fine.Row(fine,night?y:y*1.7f);
    }
    static int Meat(float broad,float fine,int c,bool night)
    {
        if(night){
            float cloud=broad+.35f*fine;
            int tone=cloud>.75f?30:cloud>.45f?19:cloud>.15f?9:cloud<-.6f?-7:0;
            return Shade(cloud>.45f?0x251a48:0x120d28,tone/2);
        }
        int lump=broad>.42f?17:broad>.14f?7:broad<-.42f?-17:broad<-.16f?-8:0;
        return Shade(c,lump+(fine>.6f?9:fine<-.62f?-9:0));
    }
    void Vein(int x,int y,double angle,int length,int c)
    {
        double u=x,v=y;
        for(int i=0;i<length;i++){
            int w=i<length/3?2:1;
            Rect((int)u,(int)v+1,w+1,w,Shade(c,-46));Rect((int)u,(int)v,w,w,c);
            if(i%5==1)Rect((int)u,(int)v,1,1,Shade(c,40));
            angle+=(Next(9)-4)*.09;
            u+=Math.Cos(angle);v+=Math.Sin(angle);
            if(i==length/2 && length>14)Vein((int)u,(int)v,angle+(Next(2)==0?.8:-.8),length/2,Shade(c,-10));
        }
    }
    /// <summary>One curved bone. It rises from the floor and leans into the room.</summary>
    void RibBone(int x,int foot,int top,int lean,int thick,int c)
    {
        for(int pass=0;pass<2;pass++)for(int y=top;y<=foot;y++){
            double t=(foot-y)/(double)(foot-top);
            int a=x+(int)(lean*t*t),w=(int)Math.Round(thick*(1-.35*t)+(t<.12?(.12-t)*28:0));
            if(pass==0){Rect(a-w/2-1,y,w+2,1,0x1c0e18);Dusk(a+w/2+2,y,4,1,.34);continue;}
            int ring=y%9==0?-12:0;
            Rect(a-w/2,y,w,1,Shade(c,ring));Rect(a-w/2,y,Math.Max(1,w/4),1,Shade(c,34+ring));Rect(a+w/2-w/3,y,Math.Max(1,w/3),1,Shade(c,-38+ring));
        }
        Rect(x-thick/2-4,foot-1,thick+8,3,0x1c0e18);Rect(x-thick/2-3,foot-1,thick+6,2,Shade(c,-30));
    }
    partial void PaintBody(HallStone s,Visit visit)
    {
        int depth=Visit.Depth(visit.Progress.Area);
        if(depth<2)return;
        bool night=depth==3,last=visit.Chamber.Guardian!="",beds=visit.Chamber.Secret;
        int wall=s.Wall,bone=night?0x8d7f92:0xc3ab95;
        // Walls and wall tops are one skin. Only a ridge shows where the wall turns up.
        var skin=MeatRows(View.Width,View.Left,View.Top,View.Bottom,night);
        var ragged=new Weave(this,View.Width,View.Left,1,9,View.Top,View.Bottom);
        Parallel.For(View.Top,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> broad=stackalloc float[View.Width],fine=stackalloc float[View.Width],rough=stackalloc float[View.Width];
            MeatRow(skin,broad,fine,y,night);ragged.Row(rough,y);
            for(int x=View.Left;x<View.Right;x++){
                bool floor=x>=L && x<=R && y>=T && y<=B;
                if(floor)continue;
                bool face=y>=Crown && y<T && x>=L-20 && x<=R+20,side=!face && y>=Crown && y<=B+4 && (x>=L-21 && x<L || x>R && x<=R+21);
                int c=Meat(broad[x-View.Left],fine[x-View.Left],wall,night);
                if(!night){
                    c=Shade(c,face?(y<Crown+12?6:y<T-10?0:-16):side?x<L?-24:-4:-30);
                    // Wet light runs along the folds.
                    if(face && Noise(x*.7f,y*2.2f,13) is >.5f and <.58f)c=Shade(c,38);
                }else if(!face && !side)c=Shade(c,-5);
                int ridge=Math.Min(Math.Abs(y-Crown),(y>=Crown && y<=B+4)?Math.Min(Math.Abs(x-(L-22)),Math.Abs(x-(R+22))):99);
                if(x<L-24 || x>R+24)ridge=y>=Crown && y<=B+4?Math.Min(Math.Abs(x-(L-22)),Math.Abs(x-(R+22))):99;
                ridge+=(int)(1.6f*rough[x-View.Left]);
                if(ridge<4)c=Shade(night?0x3d2038:wall,ridge<1?30:ridge<2?12:-26);
                Pix(x,y,c);
            }
        });
        // The near lip of the floor.
        Rect(L-22,B+1,R-L+44,4,Shade(night?0x3d2038:wall,-34));Rect(L-22,B+1,R-L+44,1,Shade(night?0x3d2038:wall,16));
        BodyFloor(s,visit,night,last,beds);
        if(!night)for(int i=0;i<15;i++){
            int x=L+10+i*32+Next(16);
            if(Math.Abs(x-240)<44)continue;
            Vein(x,Crown+6+Next(8),1.2+Next(8)*.1,18+Next(12),i%3==0?0x7d3f6a:0x9a3a44);
        }
        if(!night)for(int i=0;i<12;i++)Vein(i%2==0?View.Left+4+Next(20):R+26+Next(12),View.Top+8+i*21,Next(7)*.9,22+Next(20),i%3==0?0x5f3055:0x74303a);
        foreach(var (x,y,size) in WallStars(depth)){
            if(!night)Disc(x,y,size+2,size+1,0x1c0f2a);
            Rect(x,y,1,1,size==1?0xa99ec8:0xf0ead8);
        }
        // Ribs take the place of the piers, and go on over the top of the wall.
        foreach(int x in new[]{L+12,86,164,316,394,R-12}){
            int lean=x<240?9:-9;
            RibBone(x,T+1,View.Top-6,lean,11,bone);
        }
        foreach(int y in new[]{62,214})foreach(int d in new[]{-1,1})for(int i=0;i<46;i++){
            // Along the side walls the ribs lie across the skin.
            int x=d<0?L-1-i:R+1+i,v=y-(int)(i*i*.006),w=9-i/12;
            Rect(x,v-w/2-1,1,w+2,0x1c0e18);Rect(x,v-w/2,1,w,Shade(bone,i%8==0?-20:-6));Rect(x,v-w/2,1,2,Shade(bone,26));Rect(x,v+w/2-2,1,2,Shade(bone,-42));
        }
        // Where the wall meets the floor.
        for(int x=L;x<=R;x++){int h=2+(int)(2.5f*(1+Noise(x,3,8)));Rect(x,T,1,h,Shade(night?0x3d2038:wall,-52));Rect(x,T,1,1,Shade(night?0x3d2038:wall,-20));}
    }
    void Pix(int x,int y,int c){x+=left;y+=top;if(x>=0 && y>=0 && x<width && y<height)pixels[y*width+x]=c;}

    void BodyFloor(HallStone s,Visit visit,bool night,bool last,bool beds)
    {
        if(last)return;
        if(night && !beds){
            // Black glass over a sky. The seams of the plates are the only sign that there is a floor.
            var sky=MeatRows(R-L+1,L+311,T+97,B+97,true);
            Parallel.For(T,B+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
                Span<float> broad=stackalloc float[R-L+1],fine=stackalloc float[R-L+1];
                MeatRow(sky,broad,fine,y+97,true);
                for(int x=L;x<=R;x++){
                int c=Meat(broad[x-L],fine[x-L],0,true);
                float lean=((x-y*.8f)%67+67)%67;
                if(lean<5)c=Shade(c,9);
                Pix(x,y,c);
                }
            });
            for(int i=0;i<230;i++){int x=L+2+Next(R-L-4),y=T+3+Next(B-T-5);Pix(x,y,i%7==0?0xf4ecd4:i%3==0?0x8f86b8:0x564c80);}
            for(int k=0;k<5;k++)for(int x=L;x<=R;x++){
                int y=T+9+k*43+(int)(9*Noise(x,k*50,44));
                if(y<B){Pix(x,y,0x6a6590);Pix(x,y+1,0x090616);}
            }
            for(int k=0;k<8;k++)for(int y=T;y<=B;y++){
                int x=L+24+k*61+(int)(10*Noise(y,k*77,39));
                if(x<R && (y/43+k)%2==0){Pix(x,y,0x5b5682);Pix(x+1,y,0x090616);}
            }
            // The bridge: old stone from the south door to the north one, and one arm to the west.
            for(int y=T;y<=B;y+=13){
                int from=208+Next(7),to=272-Next(7);
                Rect(from-1,y,to-from+2,13,0x0a0714);
                for(int x=from;x<to;){int w=Math.Min(14+Next(10),to-x),c=Shade(0x453c52,Next(15)-8);Rect(x,y,w-1,12,c);Rect(x,y,w-1,1,Shade(c,22));Rect(x,y+11,w-1,1,Shade(c,-20));x+=w;}
            }
            return;
        }
        if(beds){
            Rect(L,T,R-L+1,B-T+1,0x2b1f2c);
            for(int y=T;y<B;y+=12)for(int x=L-Next(50);x<R;){
                int w=50+Next(60),a=Math.Max(L,x),q=Math.Min(R+1,x+w)-a-1,c=Shade(0x4a3a40,Next(13)-6);x+=w;
                if(q>0){Rect(a,y,q,11,c);Rect(a,y,q,1,Shade(c,14));Rect(a+2,y+5,2,2,Shade(c,-28));}
            }
            foreach(var f in visit.Fittings)Cot((int)f.Body.At.X,(int)(f.Body.At.Y+f.Body.Deep),f.Body.At.Y>150);
            return;
        }
        // Soft dark ground, ridged like a palate. The miners laid boards over it.
        var ground=MeatRows(R-L+1,L+90,T+400,B+400,false);
        var bends=new Weave(this,R-L+1,L,1,37,T,B);
        Parallel.For(T,B+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> broad=stackalloc float[R-L+1],fine=stackalloc float[R-L+1],bend=stackalloc float[R-L+1];
            MeatRow(ground,broad,fine,y+400,false);bends.Row(bend,y);
            for(int x=L;x<=R;x++){
                float ridge=MathF.Sin((y+5*bend[x-L])*.42f);
                Pix(x,y,Shade(Meat(broad[x-L],fine[x-L],s.Floor,false),ridge>.75f?8:ridge<-.8f?-9:0));
            }
        });
        for(int i=0;i<9;i++)Vein(L+20+Next(R-L-40),T+20+Next(B-T-40),Next(60)*.1,20+Next(16),Shade(s.Floor,20));
        void Boards(int x,int y,int w,int h,bool across)
        {
            Dusk(x+3,y+3,w,h,.35);
            for(int i=0;i<(across?w:h);i+=9){
                int off=Next(5)-2,c=Shade(0x5b4440,Next(15)-7);
                if(across){Rect(x+i-1,y+off-1,10,h+2,Ink);Rect(x+i,y+off,8,h,c);Rect(x+i,y+off,1,h,Shade(c,20));Rect(x+i+3,y+off+4,2,2,Shade(c,-30));Rect(x+i+3,y+off+h-6,2,2,Shade(c,-30));}
                else{Rect(x+off-1,y+i-1,w+2,10,Ink);Rect(x+off,y+i,w,8,c);Rect(x+off,y+i,w,1,Shade(c,20));Rect(x+off+4,y+i+3,2,2,Shade(c,-30));Rect(x+off+w-6,y+i+3,2,2,Shade(c,-30));}
            }
        }
        if(visit.Current.South!="")Boards(218,151,44,B-151,false);
        if(visit.Current.North!="")Boards(218,T+4,44,104-T,false);
        if(visit.Current.West!="")Boards(L+2,128,193-L,36,true);
        if(visit.Current.East!="")Boards(286,128,R-288,36,true);
    }
    /// <summary>A miner's bed seen from the foot. The last one has been slept in.</summary>
    void Cot(int x,int y,bool used)
    {
        const int w=15,d=40;
        Slant(x-w,y,w*2,d-6,9);
        Rect(x-w-1,y-d-7,w*2+2,d+8,Ink);Rect(x-w,y-d-6,w*2,8,0x6b4a3e);Rect(x-w,y-d-6,w*2,1,0xa07860);
        Rect(x-w,y-d+2,w*2,d-5,0xb5ab9c);Rect(x-w,y-d+2,2,d-5,0xd8cfba);
        Rect(x-9,y-d+3,18,8,0x7d7468);Rect(x-9,y-d+2,18,7,0xe4dcc6);Rect(x-8,y-d+3,8,1,0xfff8e2);
        int c=used?0x8c3f45:0x54606e;
        for(int j=0;j<d-17;j++){
            // The used blanket is thrown to one side.
            int from=used?x-w+Math.Max(0,18-j):x-w,wide=x+w-from;
            Rect(from,y-d+13+j,wide,1,Shade(c,j==0?30:j/4%2*-9));
            if(used)Rect(from,y-d+13+j,2,1,Shade(c,34));
        }
        if(!used)Rect(x-w,y-d+15,w*2,2,0x8f9cab);
        else{Disc(x-7,y-20,4,6,0xa39888);Rect(x-5,y-d+5,7,3,0xbdb39c);}
        Rect(x-w,y-4,w*2,5,0x5a3d34);Rect(x-w,y-4,w*2,1,0x94705a);
        foreach(int a in new[]{x-w-1,x+w-3}){Rect(a,y-9,4,11,Ink);Rect(a+1,y-8,2,9,0x8a6652);}
    }
}

public partial class Room
{
    /// <summary>One beat of the mountain: hard, then soft, then nothing. From 0 to 1.</summary>
    float Beat(float behind=0)
    {
        float t=(clock-behind)%visit.BeatSeconds;
        if(t<0)t+=visit.BeatSeconds;
        float hit=t<.07f?t/.07f:MathF.Exp(-(t-.07f)*7),second=t<.3f?0:t<.36f?(t-.3f)/.06f:MathF.Exp(-(t-.36f)*8);
        return Math.Clamp(hit+.55f*second,0,1);
    }
    (int X,int Y,int Size)[] wallStars;
    int starDepth;
    /// <summary>Stars that are eyes turn to the lamp. The dark glass shows them all.</summary>
    void WatchingStar(int x,int y,float beat,bool blink)
    {
        float near=V.Distance(new(x,y),visit.Feet);
        bool glass=visit.Holds(Visit.DarkGlass),open=near<(glass?400:118) && !blink && (clock*.23f+x*.137f)%1>.05f;
        if(!open){
            if(!blink){Box(x-2,y,5,1,"d8d0f0");Box(x,y-2,1,5,"d8d0f0");Box(x,y,1,1,"ffffff");}
            else Box(x-2,y,5,1,"4a3f6a");
            return;
        }
        int a=Math.Clamp((int)((visit.Feet.X-x)/40),-2,2),b=visit.Feet.Y>y+30?1:visit.Feet.Y<y-30?-1:0;
        Oval(x,y,6,4,"08050f");Oval(x,y,5,3,"efe6cf");Oval(x+a,y+b,2,2,glass?"e8923c":"6f4fb0");Box(x+a,y+b-1,1,3,"08050f");
        Box(x-3,y-3,6,1,"6d4a6e");
        if(glass)for(int i=0;i<16;i++){float t=i*MathF.Tau/16;Box(x+(int)MathF.Round(9*MathF.Cos(t)),y+(int)MathF.Round(7*MathF.Sin(t)),1,1,"ffc36a");}
        frame.Glow(x,y,15,12,Canvas.Ink("c9b4ff"),.2f+.2f*beat);
    }
    /// <summary>A light that follows the beat. Between two beats it is too weak to change a pixel.</summary>
    void Swell(int x,int y,int rx,int ry,Color color,float amount){if(amount*256>=1)frame.Glow(x,y,rx,ry,color,amount);}
    void BodyMotion()
    {
        int depth=Visit.Depth(visit.Progress.Area);
        if(depth==0)return;
        HearBeat(visit.Progress.Area);
        float beat=Beat();
        // Every lamp swells with the beat.
        foreach(int x in new[]{Arena.Left+12,86,394,Arena.Right-12})Swell(x,18,34,30,Canvas.Ink("ffb060"),.3f*beat);
        if(depth>=2){
            if(starDepth!=depth){starDepth=depth;wallStars=RiverPaint.WallStars(depth);}
            // After the win every star is lit, and now and then they all blink at once.
            bool won=visit.MinesQuiet,blink=won && clock%8.5f is >6.9f and <7.12f;
            for(int i=0;i<wallStars.Length;i++){
                var (x,y,size)=wallStars[i];
                if(size==3){WatchingStar(x,y,beat,blink);continue;}
                if(blink){Box(x,y,1,1,"241a44");continue;}
                float glint=.5f+.5f*MathF.Sin(clock*1.3f+i*2.1f);
                if(!won && i%3==0)continue;
                Box(x,y,1,1,glint+beat>.8f?"ffffff":"a99ec8");
                if(size==2 && glint+beat>1.1f){Box(x-1,y,3,1,"d8d0f0");Box(x,y-1,1,3,"d8d0f0");}
            }
            foreach(int x in new[]{43,125,355,437})Swell(x,20,44,30,Canvas.Ink(depth==3?"8d6cff":"ff4a4a"),(depth==3?.26f:.34f)*beat);
            foreach(int y in new[]{40,240}){Swell(-28,y,30,60,Canvas.Ink(depth==3?"8d6cff":"ff4a4a"),.3f*Beat(.08f));Swell(508,y,30,60,Canvas.Ink(depth==3?"8d6cff":"ff4a4a"),.3f*Beat(.08f));}
        }
        if(visit.Progress.Area=="mines/5")SkyBelow(beat);
        if(visit.Hidden("mines/7") && visit.Progress.Area=="mines/5")BrokenArch();
    }
    /// <summary>Under the glass something long passes and hides the stars. After the win nothing hides them.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void SkyBelow(float beat)
    {
        bool won=visit.MinesQuiet,blink=won && clock%8.5f is >6.9f and <7.12f;
        for(int i=0;i<44;i++){
            int x=Arena.Left+8+i*97%(Arena.Right-Arena.Left-16),y=Arena.Top+12+i*61%(Arena.Bottom-Arena.Top-20);
            if(x is >200 and <280)continue;
            float hide=won?1:MathF.Abs(y-(145+70*MathF.Sin(x*.011f+clock*.21f)));
            if(hide<20 || blink)continue;
            float glint=.5f+.5f*MathF.Sin(clock*1.1f+i*1.7f);
            Box(x,y,1,1,"efe8ff");
            if(i%4==0 && glint+beat>.9f){Box(x-1,y,3,1,"b9aee0");Box(x,y-1,1,3,"b9aee0");}
        }
        if(won)return;
        // The dark back of it, a little darker than the sky.
        uint dark=Canvas.Bits("020106");
        const int weight=(int)(.6f*256);
        var pixels=frame.Pixels;
        for(int x=Arena.Left;x<=Arena.Right;x+=2){
            if(x is >204 and <276)continue;
            int y=(int)(145+70*MathF.Sin(x*.011f+clock*.21f)),half=13+(int)(4*MathF.Sin(x*.05f+clock*.6f));
            // Each step darkens two rows of this pair of columns.
            for(int j=-half;j<=half;j+=2)if(y+j>Arena.Top+3 && y+j<Arena.Bottom){
                int at=(y+j+frame.OffsetY)*frame.Width+x+frame.OffsetX;
                pixels[at]=Canvas.Mix(pixels[at],dark,weight);pixels[at+1]=Canvas.Mix(pixels[at+1],dark,weight);
                at+=frame.Width;
                pixels[at]=Canvas.Mix(pixels[at],dark,weight);pixels[at+1]=Canvas.Mix(pixels[at+1],dark,weight);
            }
        }
    }
    /// <summary>The gap in the east wall, with the stump of a bridge.</summary>
    void BrokenArch()
    {
        int x=Arena.Right+1;
        Box(x,100,View.Right-x,74,"04020a");
        for(int i=0;i<14;i++)Box(x+3+i*13%38,106+i*29%62,1,1,i%3==0?"ffffff":"8f86b8");
        foreach(int y in new[]{98,172}){Box(x,y,View.Right-x,5,"1c0e18");Box(x,y+1,View.Right-x,3,"8d7f92");Box(x,y+1,View.Right-x,1,"c4b6c4");}
        for(int i=0;i<4;i++){Box(x-2,124+i*12,9-i%2*3,11,"0a0714");Box(x-2,125+i*12,8-i%2*3,9,"5a5068");Box(x-2,125+i*12,8-i%2*3,1,"8d829a");}
        // The old chain still hangs, and turns.
        for(int j=0;j<7;j++)Box(x+16+(int)(2*MathF.Sin(clock*.9f+j*.3f)),103+j*5,2,4,j%2==0?"7d768c":"4a4458");
    }
}
