using Godot;
using System;
using System.Collections.Generic;
using Vector3=Point3;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    const string OldRobe="10131f 262d46 434e6c 6f7d98 a9b6c4",OldRobeFar="0c0e18 1b2034 313a56 525e7c 8290a8",HornInk="4a4440 847a68 bcae8c e6dab4 fff8dc",WaxInk="6a5a54 a89482 dcc8a8 f4e8cc fffcf0",HairInk="4a5468 7c8aa0 b4c2ce e2eaec ffffff";
    // Seen from behind. He never turns around.
    static void Doorkeeper(Clay c,Pose p)
    {
        float s=p.Step,rise=p.Breath*1.4f,top=-60-rise;
        // The robe: torn folds in two layers. Old thread still shows on the hem.
        for(int pass=0;pass<2;pass++)for(int i=0;i<9;i++){
            if(i%2==pass)continue;
            float k=i-4,x0=k*2.9f,x1=k*8.1f+s*(i%2==0?.7f:-.5f),mid=k*5.4f,hem=-4+(i*5%4)*1.6f-Math.Abs(k)*.9f;
            int number=i;
            c.Plate(pass==0?OldRobeFar:OldRobe,2,(u,v)=>{
                float t=Math.Clamp((v-top-10)/(hem-top-10),0,1),along=x0+(x1-x0)*t,off=(u-along)/(2+3.4f*t);
                int tone=off<-.5f?1:off>.5f?-1:0;
                // Small signs of a door with antlers above it, in worn thread.
                int row=(int)(v-hem+60)-46,col=(int)MathF.Floor(u-along+20)-20;
                if(row is >=0 and <7&&((number*7+row)%5!=0)&&(row>2?Math.Abs(col)==1||row==3&&col==0:Math.Abs(col)==1+(2-row)/1.5f))tone=2;
                if(row==9&&(u+number)%3!=0)tone=1;
                if(((int)(u*2.1f+v*.7f+90)+number*3)%17==0)tone--;
                return tone;
            },x0-3,top+10,x0+3,top+10,mid+4,-34,x1+5,hem-4,x1+4,hem+3,x1+2,hem-1,x1,hem+5,x1-2,hem,x1-4,hem+4,x1-5,hem-4,mid-4,-34);
            for(int n=-1;n<2;n++)c.Line(x1+n*3.4f,hem+2,x1+n*3.4f+s*.8f,hem+6+(i+n+1)%3,n==0?"6f7d98":"262d46");
        }
        // The robe is open at the back. The bones show under thin skin.
        c.Plate(Pallor,1,(u,v)=>{
            float t=(v-top)/34,o=Math.Abs(u);
            float rib=MathF.Abs((v-top-o*.55f+40)%5.2f-2.6f);
            return (rib<.8f?-1:rib>2?1:0)+(u>3?-1:0)+(o>9-7*t?-1:0);
        },-11,top+4,11,top+4,9,top+18,3,top+36,0,top+41,-3,top+36,-9,top+18);
        for(int i=0;i<8;i++){float y=top+2+i*4.8f;c.Ball(0,y,2.7f-i*.16f,2,"5a5a68 9a9890 d8d2bc f2ecd4 fffdf0");c.Dot(-1,y-1,1,1,"ffffff");}
        // The torn edges of the opening fold back.
        foreach(int d in new[]{-1,1}){c.Tube(OldRobe,(u,v)=>(int)(u*17)%3==0?-1:0,d*12,top+3,3,d*10,top+19,2.4f,d*4,top+36,1.8f,d*1.5f,top+43,1);}
        // A mantle of long tatters over narrow shoulders.
        for(int row=2;row>=0;row--)for(int i=0;i<4+row;i++)foreach(int d in new[]{-1,1}){
            float a=.30f+i*(1.1f/(4+row)),x=d*(9+i*(9f/(4+row))+row),y=top+2+i*1.3f+row*3;
            c.Spike(row%2==0?OldRobe:OldRobeFar,x,y,1.57f-d*(.08f+i*.1f)+s*.02f*d,11+row*3+(i*3+row)%4,4.6f,2+(i+row)%2);
        }
        c.Tube(OldRobe,(u,v)=>v<-.5f?1:(int)(u*29)%5==0?-1:0,-20,top+8,4.4f,-10,top+1,5.6f,0,top-1,5.4f,10,top+1,5.6f,20,top+8,4.4f);
        // Candles that someone once put here. The wax has run down for longer than a life.
        foreach(var (x,y,h) in new[]{(-18f,5f,5f),(-13.5f,1f,8f),(-9f,0f,4f),(12f,1f,6f),(17f,4f,8f)}){
            c.Ball(x,top+y,3,2.2f,WaxInk);c.Tube(WaxInk,x-1.6f,top+y,1.1f,x-1.8f,top+y+6+h*.4f,.7f);c.Tube(WaxInk,x+1.4f,top+y,1,x+1.6f,top+y+3+h*.3f,.6f);
            c.Tube(WaxInk,x,top+y,2,x,top+y-h,1.7f);
            float f=(p.Frame+(int)x+20)%4;
            c.Spike("8a3a1c d8702c ffb84c ffe48c ffffff",x,top+y-h-1,-1.57f+(f-1.5f)*.12f,5+f%2,2.8f);c.Dot(x,top+y-h-2,1,1,"ffffff");
        }
        // The head hangs forward against the door. Thin white hair falls to both sides.
        float hx=s*.3f,hy=top-9+s*.4f;
        for(int d=-1;d<=1;d+=2){
            c.Tube(HornInk,(u,v)=>(int)(u*19)%3==0?-1:0,hx+d*5,hy-4,2,hx+d*11,hy-9,1.7f,hx+d*14,hy-17,1.3f,hx+d*10,hy-25,.6f);
            c.Tube(HornInk,hx+d*12,hy-11,1.3f,hx+d*18,hy-14,1,hx+d*20,hy-20,.5f);
            c.Tube(HornInk,hx+d*13.6f,hy-18,1,hx+d*17,hy-23,.8f,hx+d*16,hy-28,.4f);
            c.Ball(hx+d*8,hy+1,2,3,Pallor,d*.3f);
        }
        c.Ball(hx,hy,8,8.8f,Pallor,0,(u,v)=>(MathF.Abs(u-.25f*MathF.Sin(v*5))<.07f&&v<.2f?-2:0)+(v>.6f?-1:0));
        for(int i=0;i<10;i++){
            float k=(i-4.5f)/4.5f,x=hx+k*7.4f,l=17+(i*7%5)*2.6f;
            c.Tube(HairInk,(u,v)=>u>.7f?-1:0,x,hy-2+3*k*k,1.5f,x+k*4.4f,hy+7,1.3f,x+k*6+s*(.4f+.1f*(i%3)),hy+l,.5f);
        }
    }
}

// The skin of Aldren: long limbs with sinews, veins and joints of horn.
public partial class Room
{
    static float SkinSpot(int i,int seed){uint h=(uint)(i*73856093^seed*19349663);h=(h^h>>13)*2654435761;return (h>>16)/65536f;}
    /// <summary>One arm along a curve through its joints.</summary>
    /// <param name="kind">The ramp: 0 is alive, 1 is broken, 2 was struck just now.</param>
    /// <param name="elbows">How many of the points after the shoulder are real joints.</param>
    void AldrenLimb(int kind,int arm,int elbows,params Vector3[] p)
    {
        var ink=Bones(kind);
        var cloth=Array.ConvertAll((kind==2?"8a6a5a e8d0b0 fff3d8 ffffff ffffff":"10131f 262d46 434e6c 6f7d98 a9b6c4").Split(' '),Canvas.Ink);
        Color night=Canvas.Ink("0c0d18"),vein=Canvas.Ink(kind==1?"3a3a68":"6a86a8"),rim=Canvas.Ink(kind==1?"3c3f6c":"646cac");
        Vector3 At(int i)=>p[Math.Clamp(i,0,p.Length-1)];
        Vector3 Curve(int k,float t)
        {
            Vector3 a=At(k-1),b=At(k),c=At(k+1),d=At(k+2);
            return .5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t);
        }
        // Horn grows out of the elbows. From far away it makes the arms look like antlers.
        for(int k=1;k<=elbows;k++){
            V a=new(At(k-1).X,At(k-1).Y),b=new(At(k).X,At(k).Y),c=new(At(k+1).X,At(k+1).Y);
            var turn=V.Normalize(b-a+new V(.01f,0))-V.Normalize(c-b+new V(.01f,0));
            var way=turn.Length()<.25f?new V(arm%2==0?-.8f:.8f,-.6f):V.Normalize(turn);
            V across=new(-way.Y,way.X);float bend=arm%2==0?1:-1,size=k==1?1.15f:.85f;
            void Horn(V from,V to,V end,float wide)=>Bone(kind==2?2:4,true,new(from.X,from.Y,wide),new(to.X,to.Y,wide*.7f),new(end.X,end.Y,.4f));
            Horn(b+way*3,b+way*9*size+across*bend*1.5f,b+way*15*size-new V(0,4*size),2.4f*size);
            Horn(b+way*2-across*bend*2,b+way*6*size-across*bend*5*size,b+way*9*size-across*bend*8*size,1.6f*size);
        }
        var spots=new List<(V At,V Side,float R,float Run,float Joint)>();
        var marks=new float[p.Length];
        float run=0;
        for(int k=0;k<p.Length-1;k++){
            var gap=p[k+1]-p[k];
            int steps=Math.Max(2,(int)(1.7f*MathF.Sqrt(gap.X*gap.X+gap.Y*gap.Y)));
            var last=Curve(k,0);
            for(int i=1;i<=steps;i++){
                var here=Curve(k,i/(float)steps);
                float dx=here.X-last.X,dy=here.Y-last.Y,length=MathF.Max(.001f,MathF.Sqrt(dx*dx+dy*dy));
                run+=length;last=here;
                spots.Add((new(here.X,here.Y),new(-dy/length,dx/length),here.Z,run,0));
            }
            marks[k+1]=run;
        }
        for(int i=0;i<spots.Count;i++){
            var q=spots[i];
            float near=99;
            for(int k=1;k<=elbows;k++)near=Math.Min(near,Math.Abs(q.Run-marks[k]));
            // A swollen joint, a thin place beside it, and muscle between two joints.
            float r=q.R*(1+.30f*MathF.Exp(-near*near/14)-.20f*MathF.Exp(-(near-11)*(near-11)/30)+.10f*MathF.Min(1,near/26)*(.5f+.5f*MathF.Sin(q.Run*.07f+arm)));
            spots[i]=q with{R=r,Joint=near};
        }
        float band=marks[^1]*(.60f+arm%3*.06f);
        bool tied=arm is 0 or 3 or 5;V knot=default;
        for(int pass=0;pass<2;pass++)foreach(var o in spots){
            bool sleeve=o.Run<17;
            float r=Math.Max(.6f,o.R)+(sleeve?1.4f:0),wide=r+(pass==0?1:0);
            if(tied&&Math.Abs(o.Run-band)<1)knot=o.At;
            for(float v=-wide;v<=wide;v+=.55f){
                int x=(int)MathF.Round(o.At.X+o.Side.X*v),y=(int)MathF.Round(o.At.Y+o.Side.Y*v);
                if(pass==0){frame.SetPixel(x,y,night);continue;}
                float q=v/r,round=MathF.Sqrt(Math.Max(0,1-q*q)),fall=(o.Side.X*boneLight.X+o.Side.Y*boneLight.Y)*q,l=fall+round*.54f;
                int tone=l>.80f?4:l>.52f?3:l>.16f?2:l>-.2f?1:0;
                if(sleeve||o.Run<20+5*MathF.Sin(q*5+arm)){
                    if(((int)(o.Run*.9f+q*3+30))%5==0)tone--;
                    frame.SetPixel(x,y,cloth[Math.Clamp(tone,0,4)]);
                    continue;
                }
                if(tied&&Math.Abs(o.Run-band-q)<1.5f){frame.FillRect(x,y,1,1,Canvas.Bits(tone>=3?"e08a78":tone==2?"b04a50":tone==1?"7a2a3a":"4a1626"));continue;}
                if(o.Joint<7){
                    // Skin in rings over the joint, with a bright cap of bone.
                    if(o.Joint>2&&(int)o.Run%3==0)tone--;
                    if(o.Joint<2&&Math.Abs(q+.25f)<.4f)tone++;
                }else{
                    // Two sinews twist along the limb. A vein crosses them.
                    for(int k=0;k<2;k++){
                        float c=.05f+.42f*MathF.Sin(o.Run*.05f+arm*1.3f+k*2.5f),d=q-c;
                        if(d is >-.10f and <.10f)tone++;else if(d is >.10f and <.32f)tone--;
                    }
                    float path=-.2f+.45f*MathF.Sin(o.Run*.085f+arm*2.1f);
                    if(Math.Abs(q-path)*r<.55f&&SkinSpot((int)(o.Run/8),arm)<.6f&&tone is >0 and <4){frame.SetPixel(x,y,vein);continue;}
                    if(SkinSpot((int)(o.Run/2)*7+(int)(q*4+4),arm+20)<.05f)tone--;
                }
                // A little cold light from the crack in the door on the shaded edge.
                if(tone<=1&&round<.5f&&fall<0){frame.SetPixel(x,y,rim);continue;}
                frame.SetPixel(x,y,ink[Math.Clamp(tone,0,4)]);
            }
        }
        if(!tied||knot==default)return;
        // Paper strips on a red cord. Somebody wrote a wish on each one, and nobody can read them now.
        for(int k=0;k<3;k++){
            float sway=MathF.Sin(clock*1.7f+k*1.4f+arm);
            int long0=8+(k*5+arm)%4;
            for(int i=-1;i<=long0;i++){
                int x=(int)MathF.Round(knot.X+(k-1)*5+sway*i*.18f)-1,y=(int)knot.Y+3+i+(k==1?1:0);
                Box(x-1,y,5,1,"17121f");
                if(i<0||i==long0)continue;
                Box(x,y,3,1,i%3==0||kind==1?"c4b494":"efe2c4");Box(x+2,y,1,1,"a08c70");
                if(i%3==1)Box(x+(i+k)%2,y,1,1,"5a2a34");
            }
        }
    }
    /// <summary>A finger with two visible joints and a dark nail. The tip is where the old, plain finger ended.</summary>
    void AldrenDigit(int kind,Vector3 a,Vector3 b,Vector3 e)
    {
        Bone(kind,false,a,b,e);
        if(kind==2)return;
        var ink=Bones(kind);
        void Joint(float x,float y,float r)
        {
            int u=(int)MathF.Round(x),v=(int)MathF.Round(y);
            if(r>1.3f){Box(u-1,v-1,3,3,"8b9db6");frame.SetPixel(u-1,v-1,ink[4]);frame.SetPixel(u,v-1,ink[4]);frame.SetPixel(u-1,v,ink[4]);frame.SetPixel(u,v,ink[3]);frame.SetPixel(u+1,v+1,ink[1]);frame.SetPixel(u,v+1,ink[1]);}
            else{frame.SetPixel(u,v,ink[4]);frame.SetPixel(u+1,v+1,ink[1]);}
        }
        Joint(b.X,b.Y,b.Z);Joint((b.X+e.X)/2,(b.Y+e.Y)/2,b.Z*.7f);
        // The nail is long and split, like old horn.
        V tip=new(e.X,e.Y),from=new(b.X+(e.X-b.X)*.62f,b.Y+(e.Y-b.Y)*.62f),way=tip-from;
        float n=Math.Max(1,way.Length());way/=n;
        for(float t=0;t<=n+1.5f;t+=.5f){
            var q=from+way*t;float wide=Math.Max(0,b.Z*.7f*(1-t/(n+1.5f)));
            for(float k=-wide;k<=wide;k+=.6f)frame.FillRect((int)MathF.Round(q.X-way.Y*k),(int)MathF.Round(q.Y+way.X*k),1,1,Canvas.Bits(k<-wide*.3f?"b8a490":t<1?"d8c8b0":"54404a"));
        }
    }
    /// <summary>The back of a hand, with a cord to each finger.</summary>
    void AldrenPalm(int kind,V at,float rx,float ry,V way)
    {
        Knuckle(kind,at.X,at.Y,rx,ry);
        if(kind==2)return;
        var ink=Bones(kind);
        V side=new(-way.Y,way.X);
        for(int i=-1;i<=2;i++)for(float t=-ry*.7f;t<ry*.85f;t+=.6f){
            var q=at+side*((i-.5f)*(rx*.26f+t*.10f))+way*t;
            frame.SetPixel((int)MathF.Round(q.X),(int)MathF.Round(q.Y),ink[t<0?3:4]);
            frame.SetPixel((int)MathF.Round(q.X+side.X),(int)MathF.Round(q.Y+side.Y),ink[1]);
        }
    }
}
