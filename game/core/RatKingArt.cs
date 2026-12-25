using Godot;
using System;
using V=System.Numerics.Vector2;

// His Majesty, the Rat King. All that he wears was taken from the village.
static partial class Bestiary
{
    const string RatFur="23172a 41303c 69504e 957462 c4a283",RatDark="1a1222 30222f 4e3a40 6f5650 977a66",RatBelly="54404a 8a6c5e bd9a78 e0c59a f6e6c0",
        RatPink="5a2a40 96505e c97f80 eab0a0 fbdcc6",Curtain="33101f 62192e 98293a c94f4c ec8f6c",Lining="3a2a44 6a5272 a08aa0 d2bfc4 f4ead8",
        Gilt="59301f 95602a d49a38 f6cb5e fff2ae",Rind="8a4a1c c47a24 eeb03c fbd766 fff4b4",Silver="2a2f48 56627e 8f9eb4 c6d2da ffffff";
    /// <summary>One moment of the king, measured from his feet. He faces +x.</summary>
    internal readonly record struct RatPose(float Lean=0,float Sink=0,float Breath=0,float Step=0,float Head=0,float Nod=0,float Slip=0,
        float Mouth=0,float NearX=-20,float NearY=-34,float FarX=40,float FarY=-46,float Fork=9,bool Plate=false,bool Shut=false,bool Stare=false,bool Bite=false);

    static int RatHair(float u,float v)
    {
        // Short tufts in uneven rows.
        float row=MathF.Floor(v*9),x=u*12+row*2.7f+MathF.Sin(v*13)*.8f;
        float f=x-MathF.Floor(x);
        return f<.16f?-1:f>.84f && ((int)(row*7+x)&3)==0?1:0;
    }
    static int RatFluff(float u,float v)=>((int)MathF.Floor(u*9+MathF.Sin(v*8)*1.4f+40)+(int)MathF.Floor(v*8+40)*3)%7==0?-1:0;
    internal static void RatKingBody(Clay c,RatPose p)
    {
        float s=p.Step,y=p.Sink+p.Breath,l=p.Lean;
        // A long ringed tail, curled behind him.
        c.Tube(RatPink,(u,v)=>(int)(u*34)%2==0?-1:0,-24+l*.2f,-10,5.4f,-46,-5,4.6f,-64,-9-s*2,3.8f,-74,-22-s*3,3,-68,-34-s*4,2.2f,-58,-35-s*3,1.3f);
        // The cape was a tavern curtain. Its brass rings are still on it.
        float cx=-6+l*.4f;
        c.Plate(Lining,1,cx+16,-66+y,cx+34,-26,cx+38-s,-5,cx-34-s*2,-4,cx-30,-40);
        c.Plate(Curtain,2,(u,v)=>{
                float open=(v+76)/76,a=(u-cx+10)/(16+34*open);
                float fold=MathF.Cos(a*11+MathF.Sin(v*.07f)*.5f+s*.2f);
                return (fold>.5f?1:fold<-.55f?-1:0)+(v>-9 && v<-6?2:0);
            },cx+10,-73+y,cx-20,-70+y,cx-34,-46,cx-45-s*2,-16,cx-50-s*3,-3,cx-38-s*2,-7,cx-28-s*2,-1,cx-16-s,-6,cx-4,-1,cx+10,-6);
        // Broad feet with long toes.
        void Foot(float x,float raise,bool back)
        {
            string skin=back?"4a2238 7c4052 aa6670 cc9088 e4bcaa":RatPink;
            c.Tube(back?RatDark:RatFur,RatFluff,x-4,-15-raise,9,x-1,-7-raise,7);
            c.Ball(x+5,-4-raise,12,4.6f,skin);
            for(int i=0;i<4;i++){c.Ball(x+11+i*2.4f,-5+i*1.5f-raise,3.4f,2.1f,skin);c.Spike(Bone,x+13+i*2.4f,-5+i*1.5f-raise,.1f,5,2,4);}
        }
        Foot(16-s*4,Math.Max(0,-s)*3,true);
        // The far arm lies behind the belly.
        Arm(true);
        // A great round body with a pale belly.
        float bx=l*.5f,by=-38+y*.7f;
        c.Ball(bx,by,36,34,RatFur,0,RatHair);
        c.Ball(bx+3,by-20,26,19,RatFur,0,RatHair);
        c.Soft=true;c.Ball(bx+12,by+5,24,26,RatBelly,.1f,RatFluff);c.Soft=false;
        c.Dot(bx+17,by+13,2,2,"8a6c5e");c.Dot(bx+16,by+14,1,1,"54404a");
        // A belt of string holds the pantry keys and a stolen spoon.
        c.Tube("4a3626 7a5a38 a88652 d0b27a f0dcae",(u,v)=>(int)(u*40)%2==0?-1:0,bx-32,by+15,1.8f,bx-10,by+21,1.9f,bx+14,by+22,1.9f,bx+33,by+13,1.8f);
        c.Tube(Gilt,bx+4,by+24,2.4f,bx+4.2f,by+25,2.4f);c.Dot(bx+3.5f,by+24.5f,2,1,"3a2030");
        c.Line(bx+4,by+27,bx+4,by+34,"d49a38");c.Dot(bx+5,by+31,2,1,"f6cb5e");c.Dot(bx+5,by+33,2,1,"f6cb5e");
        c.Tube(Silver,bx-8,by+20,1.2f,bx-9,by+29,1);c.Ball(bx-9,by+32,2.6f,3.6f,Silver);
        Foot(-14+s*4,Math.Max(0,s)*3,false);
        Neck();
        Head();
        Arm(false);

        void Neck()
        {
            // Curtain rings and a medal cut from a tin plate.
            float nx=l*.75f+4,ny=-70+y;
            c.Tube(Curtain,nx-24,ny+2,5.4f,nx-6,ny+8,5.6f,nx+16,ny+6,5);
            for(int i=0;i<6;i++){float t=i/5f,a=nx-24+42*t,b=ny+5+MathF.Sin(t*3.1f)*8;c.Ball(a,b,3.3f,3.5f,Gilt);c.Dot(a-1,b,2,2,"62192e");}
            c.Plate(Silver,2,nx+6,ny+16,nx+11,ny+15,nx+12,ny+23,nx+5,ny+23);
            c.Ball(nx+9,ny+28,6.6f,6.4f,Silver);c.Ball(nx+9,ny+28,3.8f,3.7f,Gilt);c.Dot(nx+8,ny+26,2,4,"95602a");c.Dot(nx+7,ny+27,4,1,"fff2ae");
        }
        void Head()
        {
            float hx=l+9+p.Head,hy=-86+y+p.Nod;
            // Far ear, skull, near ear with a bite out of it.
            c.Ball(hx+11,hy-17,11,12,RatDark,.2f);c.Ball(hx+12,hy-16,7.4f,8.6f,"4a2238 7c4052 aa6670 cc9088 e4bcaa",.2f);
            c.Ball(hx,hy,22,18.5f,RatFur,.08f,RatHair);
            // Cheeks and a long snout.
            c.Tube(RatFur,RatFluff,hx+8,hy+3,14,hx+22,hy+5,9.6f,hx+33,hy+6,6.2f);
            float jaw=3+9*p.Mouth;
            if(p.Mouth>.05f){
                c.Tube(RatDark,hx+10,hy+12,7,hx+24,hy+11+jaw,4.4f);
                c.Plate("2a0a18 4a1428 8a2c40 c8586a f09a94",1,hx+12,hy+10,hx+31,hy+9,hx+26,hy+10+jaw,hx+15,hy+12+jaw*.7f);
                c.Ball(hx+20,hy+10+jaw*.62f,5,2.4f,"6a2038 9c3a50 cc6470 ec9a94 ffc8b8");
            }else c.Line(hx+12,hy+14,hx+31,hy+11,"23172a");
            // Two proud teeth.
            c.Plate(Bone,3,hx+27,hy+9,hx+30,hy+9,hx+30,hy+15,hx+27,hy+15);c.Plate(Bone,3,hx+30.5f,hy+9,hx+33,hy+8.5f,hx+33,hy+14,hx+30.5f,hy+15);
            c.Ball(hx+38,hy+3,5.6f,4.8f,RatPink);c.Dot(hx+36,hy,3,1,"fff0e4");c.Dot(hx+39,hy+4,1,2,"5a2a40");
            c.Soft=true;c.Ball(hx+15,hy+10,8,4.6f,RatBelly,.1f,RatFluff);c.Soft=false;
            for(int i=0;i<4;i++){
                float t=(i-1.5f)*3.6f+s*.8f;
                c.Line(hx+30,hy+7+i*.5f,hx+41,hy+7+t*1.5f,"a08aa0");c.Line(hx+41,hy+7+t*1.5f,hx+49,hy+9+t*2.2f,"d2bfc4");
                c.Line(hx+20,hy+8+i*.8f,hx+4,hy+10+t*1.2f,"d2bfc4");
            }
            // Small bright eyes under a heavy brow.
            foreach(var (ex,w) in new[]{(hx+9f,5.2f),(hx+22f,4.2f)}){
                if(p.Shut){c.Line(ex-4,hy-3,ex,hy-1,"1a1222");c.Line(ex,hy-1,ex+4,hy-3,"1a1222");continue;}
                c.Ball(ex,hy-3,w,p.Stare?5.4f:4.6f,"0c0814 140e1e 1e1628 2c2238 4a3c5a");
                c.Ball(ex+1.4f,hy-3,w*.56f,p.Stare?3.4f:2.8f,"6a3a10 b46a18 f0a830 ffd860 fff8c0");
                c.Dot(ex+2,hy-5,1,p.Stare?4:3,"140e1e");c.Dot(ex-1,hy-6,2,2,"ffffff");
                c.Line(ex-5,hy-8-(p.Stare?2:0),ex+4,hy-7,"23172a");c.Line(ex-5,hy-9-(p.Stare?2:0),ex+4,hy-8,"23172a");
            }
            c.Ball(hx-11,hy-15,13,14,RatFur,-.25f,RatFluff);c.Ball(hx-10,hy-13.5f,9,10.4f,RatPink,-.25f);
            c.Ball(hx-9,hy-11,5,6.6f,"5a2a40 7c3c50 a85e68 c98484 eab0a0",-.25f);
            c.Dot(hx-24,hy-19,4,3,"23172a");c.Line(hx-20,hy-26,hx-17,hy-22,"96505e");
            c.Ball(hx-13,hy-3,2.6f,2.8f,Gilt);c.Dot(hx-14,hy-3,2,1,"41303c");
            Crown(c,hx+3+p.Slip*9,hy-18+p.Slip*13,-.1f+p.Slip*.22f);
            if(p.Bite)c.Plate(Rind,3,hx+30,hy+6,hx+48,hy+2,hx+46,hy+14,hx+32,hy+17);
        }
        void Arm(bool back)
        {
            string fur=back?RatDark:RatFur,skin=back?"4a2238 7c4052 aa6670 cc9088 e4bcaa":RatPink;
            float sx=back?18+l*.7f:-22+l*.7f,sy=-58+y,hx=back?p.FarX:p.NearX,hy=back?p.FarY:p.NearY;
            float ex=(sx+hx)/2+(back?5:-11),ey=(sy+hy)/2+9;
            if(back && p.Fork<9)Fork(c,hx,hy,p.Fork);
            if(back && p.Plate){c.Ball(hx+5,hy-9,12,12.6f,Lining);c.Ball(hx+5,hy-9,8,8.6f,Silver);c.Ball(hx+5,hy-9,4,4.4f,"2a4a86 4a78b4 86b0d8 c4e0f0 ffffff");}
            c.Tube(fur,RatFluff,sx,sy,10,ex,ey,8,hx,hy,5.4f);
            c.Ball(hx,hy,5.4f,4.8f,skin);
            for(int i=0;i<4;i++)c.Ball(hx+3+i*.6f,hy-3.4f+i*2.4f,3,1.6f,skin,.1f);
            if(!back){for(int i=0;i<2;i++)c.Ball(hx+4,hy-1+i*3,1.7f,1.6f,Gilt);c.Dot(hx+4,hy-1,1,1,"c94f4c");}
        }
    }
    // A stolen crown. It was made for a much larger head, or a much smaller kingdom.
    static void Crown(Clay c,float x,float y,float turn)
    {
        float cos=MathF.Cos(turn),sin=MathF.Sin(turn);
        V At(float u,float v)=>new(x+u*cos-v*sin,y+u*sin+v*cos);
        void Bar(string ramp,int level,params float[] p){for(int i=0;i<p.Length;i+=2){var q=At(p[i],p[i+1]);p[i]=q.X;p[i+1]=q.Y;}c.Plate(ramp,level,p);}
        Bar("3a1420 5c1c2c 8a2a3a b84a4a dc7a68",2,-17,-2,17,-2,14,-10,-14,-10);
        for(int i=0;i<5;i++){
            float u=-16+i*8,tall=i==2?19:i%2==0?14:11;
            Bar(Gilt,i<2?3:2,u-4.4f,0,u+4.4f,0,u+2.8f,-6,u,-tall,u-2.8f,-6);
            var tip=At(u,-tall-1);c.Ball(tip.X,tip.Y,2.3f,2.3f,i==2?"4a1230 8a1f44 d23a56 f88078 ffd8c8":Gilt);
        }
        Bar(Gilt,2,-18,-2,18,-2,18.6f,6,-18.6f,6);
        var (a,b)=(At(-18,-1),At(18,-1));c.Line(a.X,a.Y,b.X,b.Y,"fff2ae");
        (a,b)=(At(-18,5),At(18,5));c.Line(a.X,a.Y,b.X,b.Y,"95602a");
        for(int i=0;i<4;i++){
            var g=At(-12+i*8,2);
            c.Ball(g.X,g.Y,2.6f,2.4f,i%2==0?"102a5a 1f4f9a 3f86d2 8cc6f0 ffffff":"0f3a2e 1f6a4a 3fa86c 90dc9a f4fff0");
        }
    }
    // The tavern's meat fork, as long as a man.
    static void Fork(Clay c,float x,float y,float angle)
    {
        float u=MathF.Cos(angle),v=MathF.Sin(angle);
        c.Tube(Wood,Grain,x-u*34,y-v*34,2.6f,x+u*26,y+v*26,2.4f);
        c.Tube(Gilt,x-u*36,y-v*36,3.4f,x-u*33,y-v*33,3.4f);c.Tube(Gilt,x+u*24,y+v*24,3.2f,x+u*28,y+v*28,3.4f);
        c.Tube(Silver,x+u*28,y+v*28,2.4f,x+u*38,y+v*38,2.2f);
        for(int i=-1;i<=1;i++){
            float a=x+u*38-v*i*6.4f,b=y+v*38+u*i*6.4f;
            if(i!=0)c.Tube(Silver,x+u*36,y+v*36,1.9f,a,b,1.9f);
            c.Spike(Silver,a-u,b-v,angle,i==0?25:21,4,3);
        }
    }
    internal static void RatBall(Clay c,float turn)
    {
        // Rolled up: fur, belly, cape and one gold ring go round and round.
        c.Ball(0,-27,29,28,RatFur,turn,RatHair);
        float u=MathF.Cos(turn),v=MathF.Sin(turn);
        c.Soft=true;c.Ball(u*9,-27+v*9,16,18,RatBelly,turn,RatFluff);c.Soft=false;
        V On(float a,float r)=>new(MathF.Cos(turn+a)*r,-27+MathF.Sin(turn+a)*r);
        var p=On(2.3f,17);var q=On(3.1f,24);var r=On(3.9f,18);var o=On(3.1f,8);
        c.Plate(Curtain,2,p.X,p.Y,q.X,q.Y,r.X,r.Y,o.X,o.Y);
        var e=On(-.9f,20);c.Ball(e.X,e.Y,8,8,RatFur);c.Ball(e.X,e.Y,5,5,RatPink);
        var f=On(.9f,22);c.Ball(f.X,f.Y,7,5,RatPink,turn);
        var g=On(1.7f,23);c.Ball(g.X,g.Y,6,4.4f,RatPink,turn);
        var h=On(-.2f,24);Crown(c,h.X,h.Y,turn+1.4f);
        float[] tail=new float[27];
        for(int i=0;i<9;i++){var t=On(1.8f+i*.36f,28);tail[i*3]=t.X;tail[i*3+1]=t.Y;tail[i*3+2]=3.4f-i*.24f;}
        c.Tube(RatPink,(a,b)=>(int)(a*22)%2==0?-1:0,tail);
    }
    /// <summary>The ball is coming open: his back is still round, his nose is still in his belly, and both feet have found the air.</summary>
    internal static void RatUncurl(Clay c)
    {
        c.Tube(RatPink,(u,v)=>(int)(u*26)%2==0?-1:0,-20,-8,5.2f,-40,-5,4.4f,-56,-9,3.4f,-64,-19,2.4f,-58,-27,1.4f);
        // The far foot kicks up.
        c.Tube(RatDark,RatFluff,14,-12,9,25,-12,6.4f);
        c.Ball(33,-15,6,8.6f,"4a2238 7c4052 aa6670 cc9088 e4bcaa",.35f);
        for(int i=0;i<3;i++)c.Spike(Bone,35+i*3.2f,-22+i*2.6f,-1.1f+i*.3f,5,2,4);
        c.Ball(-3,-32,33,31,RatFur,-.1f,RatHair);
        // The curtain is still wound round his back.
        c.Plate(Curtain,2,(u,v)=>{float fold=MathF.Sin((u*.55f+v)*.33f);return fold>.55f?1:fold<-.6f?-1:0;},-2,-64,-16,-61,-29,-50,-37,-34,-38,-17,-32,-4,-23,-7,-19,-3,-18,-18,-15,-34,-6,-48,6,-56);
        // The head hangs forward on the chest.
        c.Ball(22,-61,8,9,RatDark,.6f);c.Ball(23,-60,5,6,"4a2238 7c4052 aa6670 cc9088 e4bcaa",.6f);
        c.Ball(13,-48,19,16,RatFur,.5f,RatHair);
        c.Tube(RatFur,RatFluff,19,-43,12,27,-34,8.4f,31,-27,5.6f);
        c.Ball(33,-24,4.8f,4.4f,RatPink);c.Dot(31,-27,3,1,"fff0e4");
        foreach(var (x,y,w) in new[]{(16f,-47f,4.8f),(27f,-44f,3.8f)}){
            c.Ball(x,y,w,4.8f,"0c0814 140e1e 1e1628 2c2238 4a3c5a");c.Ball(x+1.2f,y+1,w*.56f,3,"6a3a10 b46a18 f0a830 ffd860 fff8c0");
            c.Dot(x+2,y-1,1,3,"140e1e");c.Dot(x-1,y-3,2,2,"ffffff");
        }
        // The belly swallows the chin.
        c.Soft=true;c.Ball(12,-19,23,17,RatBelly,-.12f,RatFluff);c.Soft=false;
        c.Ball(0,-61,12,11,RatFur,-.5f,RatFluff);c.Ball(1,-59.5f,8,8,RatPink,-.5f);c.Ball(2,-57.5f,4.4f,5,"5a2a40 7c3c50 a85e68 c98484 eab0a0",-.5f);
        // The near arm lets go of the knee, and the near foot sticks straight out.
        c.Tube(RatFur,RatFluff,-16,-40,9,-13,-25,7.4f,2,-20,5);
        c.Ball(4,-19,5,4.4f,RatPink);for(int i=0;i<3;i++)c.Ball(8,-22+i*2.6f,3,1.6f,RatPink,.1f);
        c.Tube(RatFur,RatFluff,-10,-11,10,6,-8,7);
        c.Ball(17,-8,6.4f,8.4f,RatPink,.2f);c.Ball(16,-6,3.2f,4,"5a2a40 96505e c97f80 eab0a0 fbdcc6");
        for(int i=0;i<4;i++){c.Ball(16+i*2.6f,-15+i*1.8f,2.4f,2.2f,RatPink);c.Spike(Bone,17+i*2.8f,-17+i*1.8f,-1.2f+i*.3f,4.6f,2,4);}
        Crown(c,3,-66,-.42f);
    }
    /// <summary>The best cheese in the world.</summary>
    internal static void Wheel(Clay c,float x,float y,float r,bool cut)
    {
        c.Ball(x+3,y+3,r,r,"5a3018 8a4a1c b87424 dc9c34 f4c860");
        c.Ball(x,y,r,r,Rind);c.Ball(x-.6f,y-.6f,r*.9f,r*.9f,"d08a2c f0b23c fbd766 ffeb9a fffbdc");
        foreach(var (u,v,w) in new[]{(-.42f,-.25f,.17f),(.3f,-.4f,.12f),(.12f,.16f,.2f),(-.3f,.42f,.13f),(.55f,.2f,.1f),(-.02f,-.62f,.09f),(.4f,.56f,.09f),(-.68f,.12f,.07f)}){
            c.Ball(x+u*r,y+v*r,w*r,w*r*.92f,"8a4a1c b46c22 d08a2c e8a838 f6c654");
            c.Ball(x+u*r+w*r*.2f,y+v*r+w*r*.22f,w*r*.6f,w*r*.55f,"b46c22 d08a2c e4a436 f2bc4a fbd766");
        }
        if(cut)c.Plate("2a1a1a 3a2424 4a2f28 5c3c30 74503c",1,x,y,x+r*1.1f,y-r*.7f,x+r*1.2f,y+r*.1f);
    }
    // One of his subjects. It has a spoon and an opinion.
    internal static void Squire(Clay c,int frame,int kind)
    {
        float s=MathF.Sin(frame*MathF.Tau/8),hop=Math.Max(0,s)*3;
        c.Tube(RatPink,-6,-3,1.6f,-13,-2,1.3f,-17,-7-s,.8f);
        c.Ball(0,-9-hop,8,9,RatFur,0,RatFluff);c.Soft=true;c.Ball(2,-7-hop,5,6,RatBelly);c.Soft=false;
        c.Ball(3,-1.5f,3.6f,1.8f,RatPink);c.Ball(-3,-1.5f,3.6f,1.8f,RatPink);
        c.Ball(5,-24-hop,4,4.4f,RatDark);c.Ball(1,-19-hop,7,6,RatFur);c.Tube(RatFur,4,-18-hop,4,9,-17-hop,2.2f);
        c.Ball(-3,-24-hop,4.6f,5,RatFur);c.Ball(-3,-23.5f-hop,3,3.4f,RatPink);
        c.Dot(11,-18-hop,2,2,"eab0a0");c.Dot(4,-21-hop,2,2,"140e1e");c.Dot(4,-21-hop,1,1,"ffd860");
        float a=-1.4f+s*.25f,hx=9,hy=-11-hop;
        if(kind%2==0){c.Tube(Silver,hx,hy+7,1,hx+MathF.Cos(a)*16,hy+MathF.Sin(a)*16,1);c.Ball(hx+MathF.Cos(a)*18,hy+MathF.Sin(a)*18,3,4,Silver);}
        else{c.Ball(hx+2,hy-1,7,7.4f,Lining);c.Ball(hx+2,hy-1,4,4.4f,"2a4a86 4a78b4 86b0d8 c4e0f0 ffffff");}
        c.Ball(hx-1,hy,2.2f,2,RatPink);
        if(kind==0)c.Plate("2a4a5a 3f6f7a 5f9a98 92c8b4 d0f0d4",2,-6,-26-hop,8,-27-hop,6,-30-hop,-3,-30-hop);
        if(kind==2)c.Plate(Curtain,2,-6,-14-hop,8,-13-hop,7,-10-hop,-6,-10-hop);
    }
}

public partial class Room
{
    void DrawRatKing(RatKing king)
    {
        // Fork and roll cut a groove. Plates throw a shadow.
        foreach(var blow in king.Blows){
            MarkGround(blow);
            if(blow.Kind=="plate")FlyingPlate(blow);
        }
        for(int i=0;i<king.Cheeses.Length;i++){var one=king.Cheeses[i];Sorted(one.At.Y,()=>CheeseStand(one));}
        // His court watches from the edges.
        (int X,int Y)[] seats={(118,30),(338,32),(464,150),(18,150),(452,238)};
        for(int i=0;i<seats.Length;i++){
            var (x,y)=seats[i];int k=i;
            bool wild=king.State is RatKing.Do.Crash or RatKing.Do.Stuck || king.Beaten && !king.Past;
            int beat=(int)(clock*(wild?14:6)+i*3)&7;
            if(king.Past){
                // The fight is over. Each of them bobs once, then it looks about for a while.
                float own=clock*3+i*2.7f;int turn=(int)own%(12+i%3);
                beat=turn<8?turn:(int)(own/7)%5==i && turn>9?6:0;
            }
            Sorted(y,()=>Plant(Sculpt($"squire{k%3}-{beat}",56,52,42,visit.Feet.X<x?-1:1,c=>Bestiary.Squire(c,beat,k%3)),42,x,y,8));
        }
        if(king.Squeeze>=1)return;
        if(king.Beaten && king.Squeeze>0){Squeezing(king);return;}
        var at=Shaken(king.Body);
        float x0=at.X,y0=at.Y;
        int side=king.Side;
        bool hurt=king.Body.Flash>.09f;
        if(king.State==RatKing.Do.Roll && king.Dizzy<=0){
            int turn=(int)(king.Travel/7)&15;
            Sorted(y0,()=>{
                Plant(Sculpt("ball"+turn,120,100,78,side,c=>Bestiary.RatBall(c,turn*MathF.Tau/16)),78,x0,y0,24,hurt,3*MathF.Abs(MathF.Sin(king.Travel*.06f)));
                for(int i=0;i<3;i++)Dust((int)(x0-side*(18+i*9)),(int)y0,(clock*3+i*.33f)%1,side);
            });
            Shouted(king,x0,y0-66);
            return;
        }
        var (key,pose)=RatStance(king);
        // The ball comes open: feet out first, and the crown last.
        bool uncurls=king.State==RatKing.Do.Crash && king.T<.08f;
        var model=uncurls?Sculpt("unroll",250,190,160,side,Bestiary.RatUncurl):Sculpt(key,250,190,160,side,c=>Bestiary.RatKingBody(c,pose));
        float shake=king.State==RatKing.Do.Crash && king.T<.25f?MathF.Sin(king.T*90)*2:0;
        Sorted(y0,()=>{
            Plant(model,160,x0+shake,y0,34,hurt);
            if(king.State is RatKing.Do.Crash || king.Dizzy>0)Stars(x0+side*(uncurls?6:16),y0-(uncurls?92:118),20);
            if(king.State is RatKing.Do.Crash or RatKing.Do.Stuck && king.T<.4f)Dust((int)x0,(int)y0,king.T/.4f,0);
            if(king.State==RatKing.Do.Charge)for(int i=0;i<3;i++)Dust((int)(x0-side*(18+i*9)),(int)y0,(clock*3+i*.33f)%1,side);
            if(king.State==RatKing.Do.Eat)for(int i=0;i<6;i++){
                float t=(clock*1.6f+i/6f)%1;
                Box((int)(x0+side*(46+i*3%9)+side*t*10*(i%2*2-1)),(int)(y0-82+t*t*50),2,2,i%2==0?"fbd766":"eeb03c");
            }
        });
        Shouted(king,x0+side*14,y0-124,-side);
    }
    // Each stance has a few steps, so that he is always in motion.
    (string,Bestiary.RatPose) RatStance(RatKing king)
    {
        int beat=(int)(clock*7)&7,stride=(int)(king.Travel/5)&7;
        float wave=MathF.Sin(beat*MathF.Tau/8),step=MathF.Sin(stride*MathF.Tau/8);
        float part=king.Part;
        int q=Math.Min(4,(int)(part*5));float t=q/4f;
        if(king.Beaten){
            bool runs=king.After is >1.3f and <4;
            return runs?($"flee{stride}",new(10,2*MathF.Abs(step),Step:step*1.4f,Mouth:.8f,NearX:-34,NearY:-70-step*8,FarX:34,FarY:-74+step*8,Slip:.35f,Stare:true)):
                ($"yield{beat}",new(-4,6,wave,Mouth:.5f+.4f*wave,NearX:-40,NearY:-86+wave*2,FarX:42,FarY:-90-wave*2,Slip:.5f,Stare:true));
        }
        if(king.Dizzy>0)return ($"dizzy{beat}",new(wave*3,5,wave,Head:wave*3,Slip:1,Mouth:.35f,NearX:-30,NearY:-24,FarX:36,FarY:-26,Shut:true));
        switch(king.State){
            case RatKing.Do.Tuck:return ($"tuck{q}",new(-6-8*t,6+16*t,Nod:14*t,Head:-8*t,NearX:-10+22*t,NearY:-40,FarX:30-14*t,FarY:-42,Mouth:.7f*(1-t),Stare:true));
            case RatKing.Do.Crash:return ($"crash{beat}",new(wave*3-4,9,wave,Head:wave*4,Nod:wave*2,Slip:1,Mouth:.5f,NearX:-32,NearY:-20,FarX:38,FarY:-22,Shut:true));
            case RatKing.Do.Bow:return ($"bow{q}",new(6+14*t,2+4*t,Head:4+10*t,Nod:22*t,NearX:-26-10*t,NearY:-44-14*t,FarX:36+4*t,FarY:-44+8*t,Fork:-1.2f+1.15f*t,Slip:.25f*t));
            case RatKing.Do.Charge:return ($"charge{stride}",new(18,4+MathF.Abs(step)*2,Step:step*1.5f,Head:4,Nod:8,Mouth:.8f,NearX:14,NearY:-40,FarX:44,FarY:-42,Fork:-.02f,Stare:true));
            case RatKing.Do.Stuck when king.At.Y<RatKing.Front+8:return ($"crash{beat}",new(wave*3-4,9,wave,Head:wave*4,Nod:wave*2,Slip:1,Mouth:.5f,NearX:-32,NearY:-20,FarX:38,FarY:-22,Shut:true));
            case RatKing.Do.Stuck:return ($"stuck{beat}",new(-10+wave*3,4,wave,Mouth:.35f,NearX:20+wave*3,NearY:-46,FarX:42+wave*2,FarY:-46,Fork:-.02f,Shut:beat%4<2));
            case RatKing.Do.Look:return ($"look{beat}",new(-2,1,wave*.6f,Nod:4,Head:3,FarX:44,FarY:-68+wave,Plate:true,Stare:true));
            case RatKing.Do.Throw:return part<.5f?("throw0",new(12,2,Mouth:.7f,NearX:-34,NearY:-50,FarX:58,FarY:-66,Stare:true)):("throw1",new(-6,1,Mouth:.2f,NearX:-28,NearY:-40,FarX:24,FarY:-88,Plate:true,Stare:true));
            case RatKing.Do.Search:return ($"search{beat}",new(wave*2,2,Head:wave*8,Nod:3,NearX:-24-wave*4,NearY:-48,FarX:34+wave*6,FarY:-40,Mouth:.2f));
            case RatKing.Do.Eat:return ($"eat{beat&3}",new(8,4,wave,Head:4,Nod:6+(beat&1)*3,Mouth:(beat&1)*.7f,NearX:26,NearY:-66,FarX:42,FarY:-66,Bite:true,Shut:true));
            case RatKing.Do.Fetch:return ($"fetch{stride}",new(8,1+MathF.Abs(step),Step:step*1.2f,Head:3,Mouth:.4f,NearX:-20+step*6,NearY:-46,FarX:44,FarY:-60-step*4,Stare:true));
            default:return ($"stroll{stride}-{beat/4}",new(step*1.5f,MathF.Abs(step)*1.5f,beat<4?.6f:-.4f,Step:step,Nod:step,NearX:-24,NearY:-36,FarX:50,FarY:-48,Fork:-1.3f+step*.05f));
        }
    }
    // A plate turns in the air above its shadow, then it breaks.
    void FlyingPlate(Danger blow)
    {
        int x=(int)blow.At.X,y=(int)blow.At.Y;
        if(!blow.Landed){
            float p=blow.Progress,high=150*(1-p)*(1-p)+4+60*MathF.Sin(p*MathF.PI)*(1-p);
            int wide=Math.Max(2,(int)(9*MathF.Abs(MathF.Cos(clock*11+x))));
            frame.Contact(x,y,4+(int)(9*p),2+(int)(3*p),.3f+.3f*p);
            nearer.Add(()=>{
                int b=y-(int)high;
                Oval(x,b,wide+2,10,"2a2f48");Oval(x,b,wide+1,9,"f4ead8");Oval(x,b,Math.Max(1,wide-2),7,"c6d2da");Oval(x,b,Math.Max(1,wide-4),4,"4a78b4");
            });
            return;
        }
        float age=blow.Age/.5f;
        if(age>=1)return;
        for(int i=0;i<12;i++){
            float a=i*2.4f,far=6+age*(18+i%4*5);
            int u=x+(int)(MathF.Cos(a)*far),v=y+(int)(MathF.Sin(a)*far*.6f-22*age*(1-age)*(1+i%3));
            Box(u-1,v-1,i%3==0?5:4,4,"2a2f48");Box(u,v,i%3==0?3:2,2,i%4==0?"4a78b4":"f4ead8");
        }
        Dust(x,y,age,0);
    }
    void CheeseStand(RatKing.Cheese one)
    {
        int x=(int)one.At.X+(one.Shake>0?(int)(MathF.Sin(one.Shake*80)*2):0),y=(int)one.At.Y;
        string key=one.Left<=0?"crumbs":one.Left<2?"wedge":"wheel";
        Plant(Sculpt(key,70,64,54,1,c=>{
            c.Tube(Bestiary.Wood,-13,-2,2.4f,-9,-10,2.2f);c.Tube(Bestiary.Wood,13,-2,2.4f,9,-10,2.2f);c.Tube(Bestiary.Wood,0,0,2.4f,0,-9,2.2f);
            c.Ball(0,-11,19,5,Bestiary.Wood,0,(u,v)=>(int)MathF.Floor(v*4+20)%2==0?-1:0);
            if(key=="crumbs"){for(int i=0;i<9;i++)c.Ball(-13+i*3.3f,-13+i*7%4,2.6f-i%2,1.8f,"8a4a1c c47a24 eeb03c fbd766 fff4b4");return;}
            // A tall round of cheese that stands on its side.
            c.Ball(0,-15,17,5.4f,"8a4a1c b46c22 d08a2c e4a436 f2bc4a");
            Bestiary.Wheel(c,0,-31,18,key=="wedge");
        }),54,x,y,20);
        if(one.Left>0){float p=.5f+.5f*MathF.Sin(clock*2+x);if(p>.93f)Box(x-9,y-44,2,2,"fffbe0");}
    }
    // The hole is made for a mouse. He has decided that it is large enough.
    void Squeezing(RatKing king)
    {
        int x=(int)RatKing.Hole.X,y=(int)RatKing.Hole.Y;
        float s=king.Squeeze;
        int kick=(int)(clock*12)&3;
        float inside=s<.75f?s*14:10+(s-.75f)*180;
        Sorted(y+12,()=>{
            var model=Sculpt("rump"+kick,130,120,100,1,c=>{
                float k=MathF.Sin(kick*MathF.Tau/4)*5;
                c.Plate("33101f 62192e 98293a c94f4c ec8f6c",2,(u,v)=>(int)MathF.Floor(u*.25f+40)%2==0?-1:0,-30,-66,30,-66,38,-20,20,-13,4,-19,-14,-12,-38,-20);
                c.Ball(0,-34,33,29,"23172a 41303c 69504e 957462 c4a283",0,(u,v)=>(int)MathF.Floor(u*11+v*3+40)%4==0?-1:0);
                c.Tube("5a2a40 96505e c97f80 eab0a0 fbdcc6",(u,v)=>(int)(u*26)%2==0?-1:0,0,-26,5,14,-14,4.4f,30+k,-16,3.4f,40+k,-30,2.4f,34+k,-42,1.4f);
                for(int d=-1;d<=1;d+=2){c.Tube("23172a 41303c 69504e 957462 c4a283",d*17,-16,9,d*21,-7-d*k,6);c.Ball(d*23,-3-d*k,7,9,"5a2a40 96505e c97f80 eab0a0 fbdcc6",d*.3f);for(int i=0;i<3;i++)c.Ball(d*23-4+i*4,3-d*k,2.2f,2.6f,"5a2a40 96505e c97f80 eab0a0 fbdcc6");}
            });
            // The wall hides the part that is already through.
            int gone=(int)inside;
            var cell=new Rect2I(0,Math.Min(119,gone),130,Math.Max(1,120-gone));
            frame.Contact(x,y+8,30,7,.5f);
            frame.BlendRect(model.Body,cell,new(x-65+(int)(MathF.Sin(clock*30)*(s<.75f?1.4f:0)),y+10-100+gone-(int)(inside*.7f)));
            if(s>.75f)Dust(x,y+10,(s-.75f)*4,0);
        });
        Shouted(king,x,y+58);
    }

    // The hall is dug, not built. Everything in it had an owner.
    static void ThroneRoom(Brush b)
    {
        const int T=Arena.Top;
        var random=new Random(11);
        // Through the broken wall lies a night sky. There is no moon in it. The king has the moon.
        bool Hole(int x,int y)
        {
            float a=MathF.Atan2(y+10,(x-96)*.5f),r=MathF.Sqrt((x-96)*(x-96)/2400f+(y+10)*(y+10)/330f);
            return r<1+.09f*MathF.Sin(a*5)+.06f*MathF.Sin(a*11+1);
        }
        for(int y=-36;y<16;y++)for(int x=36;x<156;x++){
            if(Hole(x,y))continue;
            bool near=Hole(x-3,y)||Hole(x+3,y)||Hole(x,y-3)||Hole(x,y+3);
            if(near)b.Box(x,y,1,1,Hole(x+2,y)||Hole(x,y+2)?"2a1a1e":(x*7+y*3)%5==0?"a87c50":"7a563c");
        }
        b.Sky(Hole,36,-36,156,16,5);
        for(int i=0;i<5;i++){int x=60+i*17;b.Line(x,-30+i%2*4,x+(i%3-1)*5,-14+i%3*7,2,"3a2620");b.Line(x,-30+i%2*4,x+(i%3-1)*5,-14+i%3*7,1,"6e4c36");}
        // Cold light falls from it onto the floor.
        for(int y=T+4;y<T+96;y++)for(int x=34;x<210;x++){
            float u=(x-(96+(y-T)*.35f))/46,v=(y-T)/92f;
            if(u*u<1-v*.4f && ((x&1)*2+(y&1)*3&3)<3-v*3)b.Sheet.SetPixel(x,y,new Color(.45f,.55f,.95f,.10f*(1-v)));
        }
        // A carpet sewn from three tavern curtains.
        for(int y=T+30;y<Arena.Bottom+2;y++){
            int part=(y-T)/78,wob=(int)(2*MathF.Sin(y*.13f));
            string[] dye=part switch{0=>new[]{"4a1626","6e2032","8c2f3c"},1=>new[]{"22304e","2f4468","415c80"},_=>new[]{"3f2a4a","594066","74587e"}};
            for(int x=208+wob;x<=272+wob;x++){
                int e=Math.Min(x-208-wob,272+wob-x);
                string ink=e<2?"2a1420":e is 4 or 5?"c98f3e":(y-T)%78<2?"d8b070":(x*3+y*5)%17<2?dye[2]:(x/8+y/8)%2==0?dye[1]:dye[0];
                b.Sheet.SetPixel(x,y,new Color(ink,.88f));
            }
            if((y-T)%78==1)for(int x=212;x<270;x+=6)b.Line(x+wob,y-3,x+wob+3,y+3,1,"f0dcae");
        }
        // The moon stands behind the throne. He stole it, or so he says. It smells of cheese.
        b.Set(240,46,150,120,c=>{Bestiary.Wheel(c,0,-54,42,false);});
        for(int i=0;i<260;i++){
            float a=i*2.4f,r=47+i%9*2.4f;int x=240+(int)(MathF.Cos(a)*r),y=0-8+(int)(MathF.Sin(a)*r*.9f);
            if(y<T-3 && b.Sheet.GetPixel(x,y).A==0)b.Sheet.SetPixel(x,y,new Color(1,.86f,.45f,.16f*(1-i%9/10f)));
        }
        // The throne: two chairs, a shop sign and all the cushions in Willowbrook.
        b.Set(240,46,150,110,c=>{
            const string wood="33201f 5a3628 865636 b27f48 dcb478",dye="38122a 641f3c 98324c cc5a5e f09a80";
            for(int d=-1;d<=1;d+=2){
                c.Tube(wood,d*27,0,4.4f,d*27,-58,3.8f);c.Ball(d*27,-62,5.4f,5.4f,"59301f 95602a d49a38 f6cb5e fff2ae");
                c.Tube(wood,d*31,-24,3.4f,d*33,0,3.4f);c.Tube(wood,d*24,-25,4,d*36,-25,3.6f);
            }
            c.Plate(wood,2,(u,v)=>(int)MathF.Floor(v*.3f+90)%3==0?-1:0,-25,-56,25,-56,25,-10,-25,-10);
            c.Plate(dye,2,(u,v)=>((int)MathF.Floor((u+v)*.12f+90)+(int)MathF.Floor((u-v)*.12f+90))%2==0?0:-1,-20,-51,20,-51,20,-20,-20,-20);
            for(int j=0;j<3;j++)for(int i=0;i<4;i++)c.Dot(-14+i*9+j%2*2,-46+j*10,1,1,"ffd860");
            c.Plate(wood,3,-20,-68,20,-68,24,-57,-24,-57);
            c.Ball(0,-63,4,3.6f,"5a5a68 9a9890 d8d2bc f2ecd4 fffdf0");c.Tube(Bestiary.Wood,-12,-63,1,12,-63,1);
            c.Ball(0,-17,25,8,"24355a 38568a 5a86ba 94bfdc d8f0f4");c.Ball(3,-11,26,7,dye);c.Ball(-2,-5,29,6,"3f3a1a 6a6428 9c9640 ccc66c f0eeb0");
            for(int d=-1;d<=1;d+=2)c.Ball(d*28,-4,2.4f,3,"59301f 95602a d49a38 f6cb5e fff2ae");
        },34);
        // Heaps of loot along the wall and in the corners.
        void Heap(int x,int y,int wide,int seed)
        {
            b.Set(x,y,wide*2+60,90,c=>{
                var r=new Random(seed);
                for(int i=0;i<wide;i++){
                    float u=(float)(r.NextDouble()*2-1)*wide*.8f,v=-(float)r.NextDouble()*(wide*.62f)*(1-MathF.Abs(u)/wide);
                    c.Ball(u,v-1,3,1.9f,i%7==0?"2a2f48 56627e 8f9eb4 c6d2da ffffff":"59301f 95602a d49a38 f6cb5e fff2ae",(float)r.NextDouble()-.5f);
                }
                float top=-wide*.5f;
                switch(seed%4){
                    case 0:for(int i=0;i<5;i++)c.Ball(6,top-3-i*3,11-i%2,3,"3a2a44 6a5272 a08aa0 d2bfc4 f4ead8");c.Ball(6,top-18,4.4f,3.6f,"24355a 38568a 5a86ba 94bfdc d8f0f4");break;
                    case 1:c.Tube("33201f 5a3628 865636 b27f48 dcb478",-8,top+6,2,-16,top-24,1.8f);c.Ball(-17,top-28,5,7,"2a2f48 56627e 8f9eb4 c6d2da ffffff");
                        c.Ball(8,top-6,9,9,"4a2c2a 7c4831 b2743c e0a451 ffe08f");c.Dot(5,top-8,6,2,"4a2c2a");c.Tube("4a2c2a 7c4831 b2743c e0a451 ffe08f",8,top-15,3,8,top-19,3.6f);break;
                    case 2:c.Plate("33201f 5a3628 865636 b27f48 dcb478",2,-14,top-22,12,top-26,14,top-6,-12,top-2);c.Ball(0,top-14,6,6,"59301f 95602a d49a38 f6cb5e fff2ae");c.Dot(-2,top-16,4,4,"641f3c");break;
                    default:c.Ball(-4,top-7,10,8,"152f3d 1f4d55 2f7370 53a18e 98d3ab");c.Tube("152f3d 1f4d55 2f7370 53a18e 98d3ab",4,top-9,2.6f,14,top-15,2);c.Ball(-4,top-15,3,2.4f,"59301f 95602a d49a38 f6cb5e fff2ae");break;
                }
            },wide);
        }
        Heap(176,T+22,17,0);Heap(306,T+22,18,1);Heap(8,T+30,20,3);Heap(476,T+30,18,2);Heap(6,266,18,1);Heap(474,268,20,0);Heap(150,268,11,3);Heap(330,269,12,2);
        // Candles in bottles.
        foreach(var (x,y) in new[]{(196,T+36),(284,T+36),(22,T+92),(458,T+92)}){
            b.Set(x,y,24,40,c=>{c.Ball(0,-5,4,5,"173a2c 27604a 3f8c66 7cc494 d4f4d0");c.Tube("173a2c 27604a 3f8c66 7cc494 d4f4d0",0,-10,1.8f,0,-14,1.6f);c.Tube(Bestiary.Bone,0,-15,1.7f,0,-22,1.6f);c.Dot(-2,-17,1,3,"fff5d3");});
        }
        // The way out for a king.
        int hx=(int)RatKing.Hole.X;
        b.Oval(hx,T-9,15,14,"120a14");b.Box(hx-15,T-9,31,11,"120a14");
        b.Oval(hx,T-8,12,11,"060309");b.Box(hx-12,T-8,25,10,"060309");
        for(int i=0;i<12;i++){float a=MathF.PI+i*MathF.PI/11;b.Box(hx+(int)(MathF.Cos(a)*15)-2,T-9+(int)(MathF.Sin(a)*14)-1,5,3,i%2==0?"8a6244":"6a4a38");}
        b.Box(hx-3,T-13,2,2,"ffd860");b.Box(hx+4,T-13,2,2,"ffd860");
        for(int i=0;i<30;i++){int x=random.Next(-10,490),y=random.Next(T+24,270);if(Math.Abs(x-240)>40){b.Box(x,y,2,1,"d49a38");b.Box(x,y,1,1,"fff2ae");}}
    }
}
