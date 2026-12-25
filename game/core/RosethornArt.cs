using Godot;
using System;
using V=System.Numerics.Vector2;

// Rosethorn, the Briar Queen: a porcelain mask that needs a flower to be somebody.
static partial class Bestiary
{
    const string Petal="2a0a20 5e1433 a12748 d85a68 ffb09e",PetalOld="24161f 4a2a36 74454a 9c6c66 c6a08c",Stem="10231f 1d4030 34684a 64995a b2cc84",
        Porcelain="6c6f92 aab0c8 dcdee4 f6f3ec ffffff",RuffRed="1c0a22 400f33 6f1b42 a83852 e07a78";
    internal static readonly string[] Skies={"2b2450","16325c","2f1f55","123c46","45183f"};
    // The light catches the rolled lip of a petal. Its base lies in shadow.
    static int Lip(float u,float v)=>v<-.62f?1:v>.5f?-1:v>-.42f && v<-.3f?-1:MathF.Abs(MathF.IEEERemainder(u*5+v*.8f,1))<.09f && v>-.3f?-1:0;
    static void PetalRing(Clay c,string ramp,float cx,float cy,float rx,float ry,int count,float w,float h,float shift,bool front)
    {
        // The far half lies behind everything that stands in the rose, the near half in front.
        for(int pass=0;pass<count;pass++){
            int i=front?pass:count-1-pass;
            float a=MathF.PI*(i+.5f)/count+shift*(i%2==0?1:-1);
            float u=MathF.Cos(a),v=(front?1:-1)*MathF.Sin(a);
            c.Ball(cx+u*rx,cy+v*ry-(front?0:h*.3f),w*(1-.24f*Math.Abs(u)),h*(front?1:.9f),ramp,u*(front?-.55f:.55f),Lip);
        }
    }
    internal static void GreatRose(Clay c,bool front,int beat,bool old)
    {
        string dye=old?PetalOld:Petal;float b=MathF.Sin(beat*MathF.Tau/8)*.9f;
        if(!front){
            for(int d=-1;d<=1;d+=2){
                c.Leaf(d*44,-14,d>0?.25f:MathF.PI-.25f,48,old?PetalOld:Stem);c.Leaf(d*38,-4,d>0?.5f:MathF.PI-.5f,36,old?PetalOld:Stem);
                c.Leaf(d*40,-38,d>0?-.4f:MathF.PI+.4f,40,old?PetalOld:Stem);
            }
            PetalRing(c,dye,0,-30,52,20+b,6,23,20,.05f,false);PetalRing(c,dye,0,-36,37,15+b,5,20,18,0,false);PetalRing(c,dye,0,-41,22,9,4,15,15,.06f,false);
            c.Ball(0,-40,20,10,"08050f 0f0a1c 1a1230 2b2450 3c3470");
            for(int i=0;i<16;i++)c.Dot(-15+i*7%31,-46+i*5%13,1,1,i%3==0?"ffffff":"8fa0e0");
            return;
        }
        PetalRing(c,dye,0,-34,21,8,4,14,11,.05f,true);PetalRing(c,dye,0,-28,38,13+b,5,20,14,0,true);
        PetalRing(c,dye,0,-19,53,16+b,7,22,15,.04f,true);PetalRing(c,dye,0,-10,40,9,5,22,12,0,true);
        // Dew on the lips.
        for(int i=0;i<9;i++)c.Dot(-48+i*12,-20+i*7%15,1,1,"ffe6dc");
    }
    /// <param name="open">3 is open, 0 is a bud.</param>
    internal static void SmallFlower(Clay c,bool front,int open,int look,int kind,bool old)
    {
        string dye=old?PetalOld:Petal;
        if(open==0){
            if(front)return;
            c.Leaf(-4,-3,MathF.PI-.3f,16,Stem);c.Leaf(4,-3,.3f,16,Stem);
            for(int i=-2;i<=2;i++)c.Ball(i*4,-13,6,13,dye,i*.16f,Lip);
            c.Ball(0,-11,6,14,dye,0,Lip);
            for(int d=-1;d<=1;d+=2)c.Leaf(d*3,-2,d>0?-1f:MathF.PI+1f,13,Stem);
            return;
        }
        float spread=.5f+open/6f,l=look*2.4f;
        if(!front){
            c.Leaf(-14,-2,MathF.PI+.1f,16,Stem);c.Leaf(14,-2,-.1f,16,Stem);c.Leaf(-8,2,MathF.PI-.5f,14,Stem);c.Leaf(8,2,.5f,14,Stem);
            PetalRing(c,dye,l*.5f,-8,18*spread,8*spread,4,10,11-open,.08f,false);
            // Each flower has its own piece of night, and no two are the same.
            string sky=Skies[kind];
            c.Ball(l,-8,14*spread,7.4f*spread,$"05040b 0a0814 {new Color("0a0814").Lerp(new Color(sky),.5f).ToHtml(false)} {sky} {new Color(sky).Lerp(new Color("8fa0e0"),.35f).ToHtml(false)}",0,(u,v)=>-1);
            var random=new Random(kind*7+3);
            for(int i=0;i<15;i++){
                float a=(float)random.NextDouble()*MathF.Tau,r=MathF.Sqrt((float)random.NextDouble())*.8f;
                c.Dot(l+MathF.Cos(a)*r*14*spread,-8+MathF.Sin(a)*r*7*spread,1,1,i%4==0?"ffffff":i%4==1?"ffd9a0":"8f9ce0");
            }
            return;
        }
        PetalRing(c,dye,l*.5f,-3,17*spread,6*spread,5,9.6f,7.4f+(3-open)*1.6f,.06f,true);
        c.Dot(-10+l,-5,1,1,"ffe6dc");c.Dot(8+l,-2,1,1,"ffe6dc");
    }
    /// <summary>The queen above the petals.</summary>
   
    internal readonly record struct QueenPose(float NearX=-19,float NearY=-32,float FarX=19,float FarY=-32,float Bend=0,float Drop=0,float Tilt=0,float Sway=0,bool Asleep=false,int Crack=0,int Look=1);
    internal static void Queen(Clay c,QueenPose p)
    {
        float s=p.Sway,x=p.Bend,y=p.Drop;
        // A collar of dark petals and briar stands behind her head.
        for(int i=0;i<11;i++){
            float a=-MathF.PI*(i+.5f)/11;
            c.Spike(Stem,x+MathF.Cos(a)*9,-53+y+MathF.Sin(a)*9,a+s*.04f,(i%2==0?19:13),4,2);
        }
        for(int i=0;i<7;i++){float a=-MathF.PI*(i+.5f)/7;c.Ball(x+MathF.Cos(a)*12,-50+y+MathF.Sin(a)*11,7,9,RuffRed,a+MathF.PI/2,Lip);}
        Arm(1,p.FarX,p.FarY);
        // Her dress is a bud that never opened.
        c.Plate(RuffRed,2,(u,v)=>MathF.Cos(u*1.1f+v*.05f)>.55f?1:MathF.Cos(u*1.1f+v*.05f)<-.5f?-1:0,-5+x*.8f,-36+y,5+x*.8f,-36+y,9+x*.3f,-14,13,0,-13,0,-9+x*.3f,-14);
        c.Tube(Stem,x*.3f,-13,3.6f,x*.75f,-30+y,5.6f,x,-41+y,2.6f);
        c.Plate(RuffRed,2,x*.8f-7,-37+y,x*.8f+7,-37+y,x*.6f+5,-22+y,x*.6f-5,-22+y);
        // One rose is pinned at her collar.
        for(int i=0;i<5;i++){float a=i*MathF.Tau/5-1.3f;c.Ball(x*.8f+MathF.Cos(a)*3,-34+y+MathF.Sin(a)*2.6f,3.4f,3,Petal,a);}
        c.Ball(x*.8f,-34+y,2.4f,2.2f,Petal);c.Dot(x*.8f-1,-35+y,2,1,"ffe6dc");
        c.Leaf(x*.4f,-15,2.6f,11,Stem);c.Leaf(x*.4f,-15,.5f,11,Stem);
        Arm(-1,p.NearX,p.NearY);
        Mask(c,x+p.Tilt*2,-50+y,p.Tilt*.22f,p.Asleep,p.Crack,p.Look);
        // A braid of roses on her forehead.
        for(int i=0;i<5;i++){float u=-8+i*4;c.Ball(x+p.Tilt*2+u,-61+y+MathF.Abs(u)*.28f+p.Tilt*u*.2f,2.8f,2.6f,i%2==0?Petal:RuffRed);c.Dot(x+p.Tilt*2+u-.5f,-62+y+MathF.Abs(u)*.28f+p.Tilt*u*.2f,1,1,"ffb09e");}

        void Arm(int d,float hx,float hy)
        {
            float sx=x*.8f+d*7,sy=-34+y,ex=(sx+hx)/2+d*4,ey=(sy+hy)/2+5;
            c.Tube(Stem,(u,v)=>(int)(u*13)%4==0?-1:0,sx,sy,2.8f,ex,ey,2.3f,hx,hy,1.8f);
            c.Spike(Stem,ex,ey,d>0?.6f:2.5f,5,3,3);c.Leaf(sx,sy,d>0?-.3f:MathF.PI+.3f,9,Stem);
            float a=MathF.Atan2(hy-ey,hx-ex);
            for(int i=-2;i<=2;i++)c.Line(hx,hy,hx+MathF.Cos(a+i*.42f)*(8-Math.Abs(i)),hy+MathF.Sin(a+i*.42f)*(8-Math.Abs(i)),i==0?"b2cc84":"64995a");
        }
    }
    internal static void Mask(Clay c,float x,float y,float turn,bool asleep,int crack,int look)
    {
        c.Ball(x,y+1,9.6f,12.4f,Porcelain,turn);
        c.Soft=true;c.Ball(x,y+7,5.4f,5,Porcelain,turn);c.Soft=false;
        float t=turn*8;
        // Thin brows, a small nose, a mouth that somebody painted on.
        c.Line(x-7,y-4-t*.3f,x-2,y-5-t*.1f,"8a7f9a");c.Line(x+2,y-5+t*.1f,x+7,y-4+t*.3f,"8a7f9a");
        c.Line(x,y,x-1,y+4,"c4c6d4");c.Dot(x-1,y+4,3,1,"aab0c8");
        c.Dot(x-2,y+7,5,1,"a12748");c.Dot(x-1,y+8,3,1,"d85a68");c.Dot(x-3,y+6.4f,1,1,"a12748");c.Dot(x+3,y+6.4f,1,1,"a12748");
        c.Dot(x-7,y+3,3,2,"f2c4bc");c.Dot(x+5,y+3,3,2,"f2c4bc");
        if(asleep){
            for(int d=-1;d<=1;d+=2){c.Line(x+d*4-2.4f,y-1,x+d*4,y,"3a2f4e");c.Line(x+d*4,y,x+d*4+2.4f,y-1,"3a2f4e");c.Dot(x+d*4-2,y+1,1,1,"8a7f9a");c.Dot(x+d*4+2,y+1,1,1,"8a7f9a");}
        }else for(int d=-1;d<=1;d+=2){
            // There is nobody behind the eyes. There is a star.
            c.Dot(x+d*4-3,y-1,6,2,"0a0714");c.Dot(x+d*4-2,y-2,4,4,"0a0714");
            c.Dot(x+d*4-1+look,y-1,1,2,"ffffff");c.Dot(x+d*4-2+look,y-1,3,1,"b9c4ff");
        }
        if(crack>0){c.Line(x+8,y-8,x+5,y-5,"1a1230");c.Line(x+5,y-5,x+6,y-2,"1a1230");}
        if(crack>1){c.Line(x+6,y-2,x+2,y+3,"1a1230");c.Line(x+5,y-5,x+1,y-8,"1a1230");}
        if(crack>2){c.Plate("05040b 0a0814 14102a 2b2450 3c3470",1,x+4,y-10,x+9,y-7,x+9,y-1,x+5,y-4);c.Dot(x+7,y-6,1,1,"ffffff");c.Line(x+2,y+3,x-3,y+10,"1a1230");}
    }
    internal static void ThornClump(Clay c,float up,int kind)
    {
        for(int i=0;i<5;i++){
            float a=-MathF.PI/2+(i-2)*.42f+(kind%3-1)*.12f;
            c.Spike(Stem,(i-2)*2.6f,1,a,(i==2?25:i%2==0?15:20)*up,6,2);
            c.Line((i-2)*2.6f,-2,(i-2)*2.6f+MathF.Cos(a)*18*up,-2+MathF.Sin(a)*(i==2?20:14)*up,i%2==0?"d85a68":"b2cc84");
        }
    }
}

public partial class Room
{
    void DrawRosethorn(Rosethorn queen)
    {
        bool gone=queen.Beaten;
        int crack=gone?0:Math.Min(3,(int)((1-queen.Life/queen.FullLife)*4));
        foreach(var blow in queen.Blows)Briar(blow);
        // The mask runs under the grass.
        if(!gone && queen.State==Rosethorn.Do.Travel){
            var at=queen.Bump;
            for(int i=0;i<16;i++){
                float a=i*2.4f,r=3+i%5*3;
                int x=(int)(at.X+MathF.Cos(a+clock*2)*r),y=(int)(at.Y+MathF.Sin(a+clock*2)*r*.5f-2-MathF.Abs(MathF.Sin(clock*11+i))*5);
                Box(x,y,i%3==0?3:2,2,i%4==0?"ffb09e":i%4==1?"d85a68":"3c2b26");
            }
            frame.Glow((int)at.X,(int)at.Y,20,10,Canvas.Ink("ff8f9a"),.35f);
        }
        for(int i=0;i<5;i++){
            int k=i;var flower=queen.Flowers[i];
            Sorted(flower.At.Y,()=>Bloom(queen,k,flower,gone,crack));
        }
        if(gone){
            // She lies on a grave without a name, and there is no crack in her face.
            float t=queen.Float,ease=t*t*(3-2*t);
            var from=queen.Past?Rosethorn.Grave:queen.Body.Enemy-new V(0,queen.Now==0?90:56);
            var at=V.Lerp(from,Rosethorn.Grave-new V(0,2),ease);
            float wave=MathF.Sin(t*9)*(1-t)*12;
            Sorted(Rosethorn.Grave.Y+1,()=>{
                if(queen.After<1.2f && !queen.Past)return;
                var model=Sculpt("mask"+(t<1?(int)(t*8)%3:9),40,44,24,1,c=>Bestiary.Mask(c,0,0,t<1?MathF.Sin(t*9)*.4f:0,true,0,0));
                frame.Contact((int)at.X,(int)(Rosethorn.Grave.Y+6),11,4,.4f);
                frame.BlendRect(model.Body,new(0,0,40,44),new((int)(at.X+wave)-20,(int)at.Y-24));
                if(t>=1)for(int i=0;i<5;i++){int x=(int)Rosethorn.Grave.X-18+i*9,y=(int)Rosethorn.Grave.Y+12+i%2*3;Box(x,y-4,1,4,"34684a");Box(x-1,y-6,3,3,"f6f3ec");Box(x,y-5,1,1,"ffd98a");}
            });
        }
        // Petals drift through the air all the time.
        nearer.Add(()=>{
            for(int i=0;i<(gone?9:18);i++){
                float t=(clock*.07f+i*.137f)%1;
                int x=(int)(Arena.Left+(i*97%512+t*70+MathF.Sin(clock+i)*9)%512),y=(int)(-20+t*300);
                Box(x,y,i%3==0?3:2,(int)(clock*4+i)%2+1,i%4==0?"ffb09e":i%2==0?"d85a68":"a12748");
            }
        });
    }
    void Bloom(Rosethorn queen,int k,Rosethorn.Flower flower,bool gone,int crack)
    {
        int x=(int)flower.At.X,y=(int)flower.At.Y,beat=(int)(clock*3+k)&7;
        var d=visit.Feet-flower.At;
        int look=Math.Clamp((int)MathF.Round(d.X/55),-2,2);
        bool here=queen.Now==k && !queen.Past && !(gone && queen.After>1.2f);
        bool wilt=gone && (queen.Past || queen.After>1.6f);
        // 3 open, 0 closed. The lantern's light folds it, and it opens again slowly.
        int open=wilt?k==0?3:0:flower.Shut<=0?3:flower.Shut<.5f?2:flower.Shut<1?1:0;
        int foot=k==0?8:0;
        if(k==0){
            var back=Sculpt($"rose-b{beat}{wilt}",250,150,120,1,c=>Bestiary.GreatRose(c,false,beat,wilt));
            frame.Contact(x,y-24,84,24,.55f);
            Lay(back,120,x,y-foot);
        }else{
            frame.Contact(x,y,24,8,.45f);
            Lay(Sculpt($"bloom-b{k}{open}{look}{wilt}",90,60,44,1,c=>Bestiary.SmallFlower(c,false,open,look,k,wilt)),44,x,y);
        }
        if(here)QueenHere(queen,k,x,y,crack);
        if(k==0)Lay(Sculpt($"rose-f{beat}{wilt}",250,150,120,1,c=>Bestiary.GreatRose(c,true,beat,wilt)),120,x,y-foot);
        else if(open>0)Lay(Sculpt($"bloom-f{k}{open}{look}{wilt}",90,60,44,1,c=>Bestiary.SmallFlower(c,true,open,look,k,wilt)),44,x,y);
        if(!gone && !flower.Open && flower.Shut>1)for(int i=0;i<4;i++){float t=(clock*.8f+i*.25f)%1;Box(x-6+i*4,(int)(y-24-t*14),1,2,"ffd98a");}
    }
    void QueenHere(Rosethorn queen,int k,int x,int y,int crack)
    {
        float part=queen.Part,up=1;
        if(queen.Beaten)up=1;
        else if(queen.State==Rosethorn.Do.Travel)return;
        else if(queen.State==Rosethorn.Do.Rise)up=1-MathF.Pow(1-part,3);
        else if(queen.State==Rosethorn.Do.Sink)up=1-part*part;
        int beat=(int)(clock*4)&7;float s=MathF.Sin(beat*MathF.Tau/8);
        int q=Math.Min(4,(int)(part*5));float t=q/4f;
        int look=Math.Clamp((int)MathF.Round((visit.Feet.X-x)/60),-1,1);
        var pose=queen.Beaten?new Bestiary.QueenPose(-17,-14,17,-14,0,6,0,0,true,3,0):queen.Dizzy>0?new(-15-s,-12,15-s,-12,s*2,7,s,s,true,crack,0):queen.State switch{
            // The arms go up with the petals.
            Rosethorn.Do.Storm=>new(-15-15*t,-34-26*t,15+15*t,-34-26*t,0,-3*t,0,s,false,crack,look),
            Rosethorn.Do.Close=>new(-26+22*t,-44+16*t,26-22*t,-44+16*t,look*3,2*t,look*.5f,s,false,crack,look),
            Rosethorn.Do.Wall=>new(-24,-20-30*t,22,-48+32*t,look*2,0,-look*.6f*t,s,false,crack,look),
            Rosethorn.Do.Tired=>new(-14+s,-11,14+s,-11,look*7,9,look*1.1f,s*.5f,true,crack,look),
            _=>new(-20-s,-26-s*2,20-s,-26+s*2,s*1.4f,-s,s*.3f,s,false,crack,look)};
        string key=queen.Beaten?"queen-end":queen.Dizzy>0?$"queen-d{beat}{crack}":$"queen-{queen.State}{(queen.State is Rosethorn.Do.Storm or Rosethorn.Do.Close or Rosethorn.Do.Wall?q:0)}{beat}{look}{crack}";
        float size=k==0?1.1f:1;
        var model=Sculpt(key+k/1%1+(k==0?"L":""),150,130,112,1,c=>{c.Scale=size;Bestiary.Queen(c,pose);});
        int down=(int)((1-up)*90),shown=Math.Max(1,112-down);
        var shake=Shaken(queen.Body)-queen.Body.Enemy;
        var cell=new Rect2I(0,0,150,shown);
        frame.BlendRect(queen.Body.Flash>.09f?Flash(model.Body):model.Body,cell,new(x-75+(int)shake.X,y-(k==0?38:9)-112+down));
        if(queen.Dizzy>0)Stars(x,y-(k==0?116:76));
        if(queen.State==Rosethorn.Do.Storm)for(int i=0;i<14;i++){
            // The petals lift first.
            float a=i*2.4f,r=26+i%4*9;int px=(int)(x+MathF.Cos(a)*r),py=(int)(y-4+MathF.Sin(a)*r*.5f-part*(18+i%5*7)-MathF.Sin(clock*20+i)*1.5f);
            Box(px,py,4,2,"a12748");Box(px,py,2,1,"ffb09e");
        }
    }
    void Briar(Danger blow)
    {
        MarkGround(blow);
        float t=blow.Age;
        switch(blow.Kind){
            case "petals" when blow.Landed && t<.5f:
                nearer.Add(()=>{
                    for(int i=0;i<90;i++){
                        float a=blow.Angle+(i*.618f%1*2-1)*blow.Half,r=(t*620+i*.377f%1*150-60);
                        if(r<12 || r>blow.Size+40)continue;
                        int x=(int)(blow.At.X+MathF.Cos(a)*r),y=(int)(blow.At.Y+MathF.Sin(a)*r-10-i%3*5);
                        Streak(x-MathF.Cos(a)*9,y-MathF.Sin(a)*9,x,y,1,"6f1b42");Box(x-2,y-1,5,3,"5e1433");Box(x-1,y-1,3,2,i%3==0?"ffb09e":"d85a68");
                    }
                });
                break;
            case "flower":
                if(!blow.Landed){
                    // The shadows of eight petals close around the mark.
                    float r=blow.Size*(1.05f-blow.Progress*.7f);
                    for(int i=0;i<8;i++){
                        float a=i*MathF.Tau/8+blow.Progress*.6f;var c=blow.At+new V(MathF.Cos(a),MathF.Sin(a))*r;
                        for(int j=-9;j<=9;j++)for(int k=-9;k<=9;k++){
                            float u=j*MathF.Cos(a)+k*MathF.Sin(a),v=k*MathF.Cos(a)-j*MathF.Sin(a);
                            if(u*u/81+v*v/42<1 && blow.Holds(c+new V(j,k)))frame.Tint((int)c.X+j,(int)c.Y+k,Canvas.Ink("3a0a26"),.45f);
                        }
                    }
                }else if(t<.45f){
                    int q=t<.07f?0:t<.3f?1:2;
                    Sorted(blow.At.Y+12,()=>Lay(Sculpt("snap"+q,110,110,84,1,c=>{
                        c.Scale=q==1?2.3f:q==0?1.9f:2;
                        for(int d=-1;d<=1;d+=2)c.Leaf(d*4,3,d>0?.1f:MathF.PI-.1f,17,Bestiary.StemRamp);
                        for(int i=-3;i<=3;i++)c.Ball(i*4,-10,6.4f,q==0?10:14,Bestiary.PetalRamp,i*(q==1?-.12f:.2f),Bestiary.LipMark);
                        for(int i=-1;i<=1;i++)c.Ball(i*7,-7,7,12,Bestiary.PetalRamp,i*.1f,Bestiary.LipMark);
                    }),84,(int)blow.At.X,(int)blow.At.Y+10));
                }
                break;
            case "thorns":
                var way=blow.To-blow.At;float length=way.Length();
                if(!blow.Landed){
                    // The ground cracks along the line.
                    var side=new V(-way.Y,way.X)/length;var old=blow.At;
                    for(float d=0;d<length*Math.Min(1,blow.Progress*1.6f);d+=9){
                        var p=blow.At+way*(d/length)+side*(MathF.Sin(d*1.7f)*3.4f);
                        Streak(old.X,old.Y,p.X,p.Y,2,"0f0810");Streak(old.X,old.Y+2,p.X,p.Y+2,1,"7a5640");old=p;
                    }
                }else if(t<blow.Live+.25f){
                    float up=Math.Min(1,t*9)*Math.Clamp((blow.Live+.25f-t)*4,0,1);int q=Math.Max(1,(int)(up*4));int n=0;
                    for(float d=0;d<=length;d+=11){
                        var p=blow.At+way*(d/length);int kind=n++;
                        Sorted(p.Y+3,()=>Lay(Sculpt($"thorn{q}{kind%3}",50,44,34,kind%2==0?1:-1,c=>Bestiary.ThornClump(c,q/4f,kind)),34,(int)p.X,(int)p.Y+4));
                    }
                }
                break;
        }
    }

    // A garden that somebody planted on old graves.
    static void BriarCourt(Brush b)
    {
        const int T=Arena.Top;
        var random=new Random(21);
        // Trunks behind trunks, and mist between them. No star shows here. The flowers have them all.
        for(int y=-45;y<T+4;y++)for(int x=-80;x<560;x++){
            if(x<Arena.Left || x>=Arena.Right)continue;
            float mist=MathF.Sin(x*.021f+1)*4+MathF.Sin(x*.057f)*3;
            float light=(y+45+mist)/60f*3+(((x&1)*2+(y&1)*3)&3)*.22f;
            string[] air={"0b1020","101a2c","16283a","1f3a46"};
            string ink=air[Math.Clamp((int)light,0,3)];
            for(int layer=0;layer<3;layer++){
                int gap=layer switch{0=>13,1=>23,_=>47},w=layer switch{0=>4,1=>7,_=>13};
                int u=((x+layer*11+(int)(MathF.Sin(y*.09f+layer+x/gap)*1.5f))%gap+gap)%gap;
                if(u>=w)continue;
                ink=layer switch{0=>u==0?"1b3040":"132433",1=>u==0?"203444":u>4?"0a1220":"101d2b",_=>u<2?"2f4a50":u>9?"070b16":u%4==0?"16232c":"0f1a24"};
            }
            b.Box(x,y,1,1,ink);
        }
        // Earth, moss and old grass.
        string[] soil={"171820","20231f","2c3026","3a3d2c","4c4a33"};
        for(int y=T;y<=Arena.Bottom+2;y++)for(int x=Arena.Left;x<Arena.Right;x++){
            float n=MathF.Sin(x*.043f+MathF.Sin(y*.061f)*2)+MathF.Sin(y*.07f+MathF.Sin(x*.037f)*2.3f)+.6f*MathF.Sin(x*.19f+y*.13f);
            float d=MathF.Sqrt((x-240)*(x-240)/3.4f+(y-150)*(y-150)*1.2f);
            float light=1.7f+n*.36f+Math.Max(0,1.2f-d/100)-Math.Max(0,(MathF.Abs(x-240)-190)/60f)+(((x&1)*2+(y&1)*3)&3)*.24f-.36f-(y<T+14?.7f:0);
            b.Box(x,y,1,1,soil[Math.Clamp((int)light,0,4)]);
        }
        for(int i=0;i<520;i++){
            int x=random.Next(Arena.Left+2,Arena.Right-4),y=random.Next(T+6,Arena.Bottom),h=random.Next(2,5);
            string ink=i%5==0?"5f7a48":i%2==0?"3d5236":"2b3d2e";
            b.Box(x,y-h,1,h,ink);b.Box(x+1,y-h+1,1,h-1,i%5==0?"3d5236":"22301f");if(i%3==0)b.Box(x-1,y-h+1,1,1,ink);
        }
        // The roots run from the great rose to each flower.
        foreach(var at in new V[]{new(84,116),new(396,116),new(132,226),new(348,226)}){
            for(int pass=0;pass<4;pass++)for(float t=0;t<=1;t+=.004f){
                var p=Rosethorn.Root(at,t);float w=4.6f-t*1.8f;p.X+=MathF.Sin(t*17)*2.4f;p.Y+=MathF.Sin(t*23)*1.6f;
                if(pass==0)b.Oval(p.X+2,p.Y+3,w,w*.6f,"12131a");
                else if(pass==1)b.Oval(p.X,p.Y,w,w*.72f,"10231f");
                else if(pass==2)b.Oval(p.X,p.Y-.5f,w-1.2f,w*.72f-1,(int)(t*90)%5==0?"1d4030":"28543c");
                else{b.Box((int)(p.X-w*.4f),(int)(p.Y-w*.4f),1,1,"64995a");if((int)(t*250)%19==0){int d=(int)(t*250)/19%2==0?-1:1;b.Box((int)p.X,(int)(p.Y+d*w*.8f),2,1,"b2cc84");b.Box((int)p.X,(int)(p.Y+d*(w*.8f+1)),1,1,"d85a68");}}
            }
        }
        // Headstones. The names are gone. Somebody still brings flowers.
        void Stone(int x,int y,int kind)=>b.Set(x,y,60,64,c=>{
            const string slate="1a2230 2f3d4a 4d5f68 768a88 a8bab0";
            Func<float,float,int> worn=(u,v)=>((int)MathF.Floor(u*.7f+40)*7+(int)MathF.Floor(v*.6f+60)*5)%11==0?-1:0;
            c.Plate(slate,1,-15,1,15,1,13,-5,-13,-5);
            if(kind%3==0){c.Plate(slate,2,worn,-10,-4,10,-4,10,-26,6,-32,0,-34,-6,-32,-10,-26);}
            else if(kind%3==1){c.Plate(slate,2,worn,-3,-4,4,-4,4,-36,-3,-36);c.Plate(slate,2,-10,-23,11,-23,11,-30,-10,-30);c.Ball(.5f,-27,4,4,slate);}
            else{c.Plate(slate,2,worn,-11,-4,9,-4,11,-22,3,-30,-9,-27);c.Line(3,-29,-2,-18,"1a2230");c.Line(-2,-18,1,-10,"1a2230");}
            for(int i=0;i<3;i++)c.Line(-5,-22+i*4,5-i%2*3,-22+i*4,"2f3d4a");
            c.Ball(-9,-2,5,3,"1d3324 2f5236 4c7a48 7ca45c b8d088");c.Ball(8,-5,3,4,"1d3324 2f5236 4c7a48 7ca45c b8d088");
            if(kind%2==0){c.Ball(3,-2,2,2,"5e1433 a12748 d85a68 ffb09e ffe6dc");c.Ball(7,-1,2,2,"5e1433 a12748 d85a68 ffb09e ffe6dc");}
        },13);
        int k=0;
        foreach(var (x,y) in new[]{(20,42),(62,36),(110,40),(370,40),(420,36),(462,42),(6,92),(476,94),(4,176),(478,178),(30,256),(452,258)})Stone(x,y,k++);
        // One flat grave in the middle. It has no name and no moss: it waits.
        int gx=(int)Rosethorn.Grave.X,gy=(int)Rosethorn.Grave.Y;
        for(int y=-14;y<=16;y++)for(int x=-29;x<=31;x++){
            bool top=y<12 && Math.Abs(x)<=28 && !(Math.Abs(x)>25 && (y<-11 || y>9));
            if(!top){if(y>-12 && x>-26)b.Box(gx+x,gy+y,1,1,"14151d");continue;}
            bool rim=Math.Abs(x)>26||y<-12||y>10,line=Math.Abs(x) is 23 && Math.Abs(y)<9||y is -9 or 8 && Math.Abs(x)<24;
            float light=2.2f+(((x&1)*2+(y&1)*3)&3)*.2f-(x+y)*.012f;
            b.Box(gx+x,gy+y,1,1,rim?y<-12||x<-26?"a8bab0":"2f3d4a":line?"3f4f5a":light>2.45f?"82958f":"6d807e");
        }
        b.Line(gx+12,gy-12,gx+7,gy-3,1,"3f4f5a");b.Line(gx+7,gy-3,gx+11,gy+5,1,"3f4f5a");
        for(int i=0;i<170;i++){int x=random.Next(Arena.Left+4,Arena.Right-6),y=random.Next(T+10,Arena.Bottom-2);b.Box(x,y+1,3,1,"14151d");b.Box(x,y,i%3==0?3:2,1,i%4==0?"d85a68":i%2==0?"a12748":"6f1b42");if(i%4==0)b.Box(x,y,1,1,"ffb09e");}
        // The wood does not end at a line. Trunks stand with their feet in the soil, and roots come out of it.
        for(int x=Arena.Left;x<Arena.Right;x++){
            int u=((x+22+(int)(MathF.Sin(T*.09f+2+x/47)*1.5f))%47+47)%47,low=u<13?5-Math.Abs(u-6)/2:(int)(1.6f+1.4f*MathF.Sin(x*.31f)+MathF.Sin(x*.83f));
            for(int y=0;y<low;y++)b.Box(x,T+y,1,1,u<13?u<2?"2f4a50":u>9?"070b16":"0f1a24":"0f1a24");
            if(low>0)b.Box(x,T+low,1,1,"14151d");
        }
        for(int i=0;i<34;i++){
            int x=random.Next(Arena.Left+18,Arena.Right-22),h=random.Next(4,8);
            if(i%3==0){int w=random.Next(9,20),d=i%2==0?1:-1;for(int q=0;q<w;q++){int y=T+1+(int)(3.2f*MathF.Sin(q*.24f)+q*.16f);b.Box(x+d*q,y+1,1,2,"0d1018");b.Box(x+d*q,y,1,q<w/2?2:1,"24383a");b.Box(x+d*q,y,1,1,q<w/2?"3c565a":"2f4a50");}}
            else for(int q=-2;q<=2;q++){int g=h-Math.Abs(q);b.Line(x+q,T+4,x+q*1.8f,T+4-g,1,q<0?"5f7a48":q==0?"3d5236":"22301f");}
        }
        // A hedge closes the sides. Old bushes stand among small ones, and they lean out over the wall.
        void Shrub(int x,int y,int w,int h,int rose)
        {
            var leaves=new Random(x*7+y);
            int n=w>7?7:5;
            var lumps=new (float X,float Y,float R)[n];
            for(int i=0;i<n;i++){
                float a=MathF.Tau*i/(n-1)+.5f+(float)leaves.NextDouble()*.5f;
                lumps[i]=i==n-1?(x,y,Math.Min(w,h)*.62f):(x+MathF.Cos(a)*w*.52f,y+MathF.Sin(a)*h*.56f,Math.Min(w,h)*(.42f+.12f*(float)leaves.NextDouble()));
            }
            // The highest lumps are farthest away, so they come first.
            Array.Sort(lumps,(p,q)=>p.Y.CompareTo(q.Y));
            foreach(var (u,v,r) in lumps)b.Oval(u+3,v+4,r+1,r,"0a1418");
            foreach(var (u,v,r) in lumps)b.Oval(u,v,r+1.6f,r+1.2f,"10231f");
            foreach(var (u,v,r) in lumps){
                float shade=(u-x)/w+(v-y)/h;
                b.Oval(u+.6f,v+1,r+.6f,r,"10231f");
                b.Oval(u,v,r,r-.6f,shade>.55f?"16302a":"1d4030");
                if(shade<=.55f)b.Oval(u-1,v-1.4f,r*.72f,r*.58f,"28543c");
                if(shade<=.1f)b.Oval(u-1.6f,v-2.2f,r*.5f,r*.34f,"3f7048");
                if(shade<-.35f)b.Box((int)(u-r*.45f),(int)(v-r*.55f),2,1,"64995a");
                for(int i=0;i<2;i++){int a=(int)(u+(leaves.NextDouble()-.5)*r*1.4),c=(int)(v+leaves.NextDouble()*r*.6);b.Box(a,c,2,1,shade>.4f?"1d4030":"28543c");b.Box(a+1,c+1,2,1,"10231f");}
            }
            for(int i=0;i<rose;i++){
                int a=x-w/3+i*w/2+leaves.Next(3),c=y-h/3+i*h*2/5+leaves.Next(3);
                b.Oval(a,c,2,2,"a12748");b.Box(a-1,c-1,2,1,"d85a68");b.Box(a-1,c-2,1,1,"ffb09e");b.Box(a,c+2,2,1,"5e1433");
            }
        }
        foreach(var (d,list) in new[]{
            (-1,new[]{(T-1,9,15,1),(T+17,6,7,0),(T+32,9,13,2),(T+49,7,7,0),(T+58,5,6,1),(T+76,10,15,1),(T+95,7,8,0),(T+107,8,10,1),(T+122,6,7,0),(T+137,10,14,2),(T+158,7,9,0),(T+169,5,6,0),(T+184,9,12,1),(T+201,6,7,1),(T+218,10,14,1),(T+238,7,9,0),(T+249,9,10,1)}),
            (1,new[]{(T+1,10,16,2),(T+21,7,8,0),(T+30,5,6,0),(T+45,9,12,1),(T+61,6,7,1),(T+71,8,9,0),(T+90,10,15,2),(T+110,6,7,0),(T+126,9,12,0),(T+142,7,7,1),(T+151,5,6,0),(T+168,10,14,1),(T+188,8,9,0),(T+198,6,7,1),(T+216,9,13,1),(T+233,6,7,0),(T+247,10,12,1)})}){
            int one=0;
            // Dark twigs behind it all, so that no wall looks through.
            for(int y=T+4;y<Arena.Bottom-2;y++){
                int w=6+(int)(1.6f*MathF.Sin(y*.23f+d)+1.3f*MathF.Sin(y*.61f)),x=d<0?Arena.Left+1-w:Arena.Right-1;
                b.Box(x,y,w,1,"0a1418");if(y%5<2)b.Box(x+1+y*3%4,y,2,1,"16302a");
            }
            foreach(var (y,w,h,rose) in list){one++;Shrub(d<0?Arena.Left+3-w+one%2:Arena.Right-3+w-one%3,y,w,h,rose);}
        }
    }
}
static partial class Bestiary
{
    internal const string StemRamp=Stem,PetalRamp=Petal;
    internal static int LipMark(float u,float v)=>Lip(u,v);
}
