using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

// Auren: he pays for every great attack with a memory, and the room no longer knows which way is down.
public partial class Room
{
    Image[] memoryRooms;
    /// <summary>The room as it stands. Angle tips it before and during a turn, in radians.</summary>
    /// <param name="turn">0, 1 or 2.</param>
    void MemoryFloor(int turn,float angle=0)
    {
        memoryRooms??=new Image[MemoryRoom.Turns];
        Image Baked(int k)
        {
            if(memoryRooms[k]!=null)return memoryRooms[k];
            var paint=new RiverPaint(View.Width,View.Height,311+k*17,-View.Left,-View.Top);
            paint.MemoryRoom(k);
            return memoryRooms[k]=paint.Bake();
        }
        if(MathF.Abs(angle)<.002f){frame.BlitRect(Baked(turn),new(0,0,View.Width,View.Height),Canvas.Window.Position);return;}
        // Past the half way point the next floor is already under the walls.
        bool past=MathF.Abs(angle)>MathF.PI/4;
        var from=new Canvas(Baked(past?(turn+1)%MemoryRoom.Turns:turn));
        float a=past?angle-MathF.Sign(angle)*MathF.PI/2:angle,c=MathF.Cos(a),s=MathF.Sin(a),grow=1+.42f*MathF.Abs(MathF.Sin(a*2))*.0f;
        Color night=Canvas.Ink("08050e"),far=Canvas.Ink("5a4a80");
        Parallel.For(View.Top,View.Bottom,y=>{
            for(int x=View.Left;x<View.Right;x++){
                float dx=(x-240)*grow,dy=(y-135)*grow;
                int u=(int)MathF.Round(240+dx*c+dy*s)-View.Left,v=(int)MathF.Round(135-dx*s+dy*c)-View.Top;
                // Outside the room there is only the dark, and a few lights in it.
                if((uint)u<View.Width && (uint)v<View.Height)frame.SetPixel(x,y,from.GetPixel(u,v));
                else frame.SetPixel(x,y,Speck(u,v)<.004f?far:night);
            }
        });
    }
    /// <summary>One picture in its frame.</summary>
    /// <param name="burn">0 is whole. Between 0 and 1 it burns. 1 is white, and he does not know what was on it.</param>
    /// <param name="over">The frame hangs upside down.</param>
    void MemoryPicture(V at,Memory what,float burn,bool over=false)
    {
        int cx=(int)at.X,cy=(int)at.Y;
        const int w=MemoryRoom.HalfWide,h=MemoryRoom.HalfHigh;
        Box(cx-w+3,cy-h+4,w*2,h*2,"1c0e20");
        for(int j=-h;j<=h;j++)for(int i=-w;i<=w;i++){
            int e=Math.Min(w-Math.Abs(i),h-Math.Abs(j));
            if(e>5)continue;
            bool lit=i<-w+6&&-i*h>=Math.Abs(j)*w||j<-h+6&&-j*w>=Math.Abs(i)*h;
            bool carve=(i*3+j*5&15)<5;
            Box(cx+i,cy+j,1,1,e==0||e==5?"24120a":e==1?(lit?"fff0b0":"91602a"):e==2?(carve?"f6d06c":"d29c3e"):e==3?(carve?"91602a":"c08a3c"):lit?"6a3e1c":"e8bc64");
        }
        // Leaves of gold at the corners.
        foreach(int a in new[]{-1,1})foreach(int b in new[]{-1,1}){Box(cx+a*(w-3)-2,cy+b*(h-3)-2,5,5,"24120a");Box(cx+a*(w-3)-1,cy+b*(h-3)-1,3,3,"f6d06c");Box(cx+a*(w-3)-1,cy+b*(h-3)-1,1,1,"fffbe0");}
        for(int j=-h+6;j<=h-6;j++)for(int i=-w+6;i<=w-6;i++){
            float edge=2;
            if(burn>0){
                float n=.5f+.25f*MathF.Sin(i*.55f+j*.31f+cx)+.25f*MathF.Sin(j*.62f-i*.27f),d=MathF.Sqrt(i*i+j*j)/27f;
                edge=(d*.62f+n*.38f)-burn*1.12f;
            }
            string ink;
            if(burn>=1||edge<0){
                // White canvas. It is not even dirty.
                ink=(i+j)%9==0?"dcd4d0":i-j>12?"e4dedb":"f8f5f0";
                if(burn<1&&edge>-.05f)ink="fffbe0";
            }else if(edge<.05f)ink="ffd878";else if(edge<.09f)ink="f07830";else if(edge<.15f)ink="6a2418";
            else ink=Painted(what,i,over?-j:j);
            frame.SetPixel(cx+i,cy+j,Canvas.Ink(ink));
        }
        // Thick varnish over old paint.
        if(burn<=0)for(int k=0;k<16;k++){frame.Tint(cx-w+9+k,cy-h+22-k,Canvas.Ink("ffffff"),.20f);frame.Tint(cx-w+10+k,cy-h+24-k,Canvas.Ink("ffffff"),.10f);}
        if(burn is >0 and <1){
            for(int i=0;i<30;i++){
                float t=(clock*(.5f+Speck(i,3)*.6f)+Speck(i,4))%1;
                Box((int)(cx-w+Speck(i,5)*w*2+6*MathF.Sin(t*6+i)),(int)(cy+h*.5f-t*68),i%5==0?2:1,1,t<.4f?"fffbe0":t<.7f?"ffb040":"c04a24");
            }
            for(int i=-w+6;i<=w-6;i++){float f=(10+7*MathF.Sin(clock*9+i*.8f)+5*MathF.Sin(clock*15+i*1.7f))*MathF.Sin(burn*MathF.PI);for(int j=0;j<f;j++)Box(cx+i,cy+h-7-j,1,1,j<f*.35f?"fff4c0":j<f*.7f?"ffb648":"e8622c");}
            frame.Glow(cx,cy,92,80,Canvas.Ink("ff9a40"),.85f*MathF.Sin(burn*MathF.PI));
        }
    }
    // Small paintings, worked out from simple shapes. (0,0) is the middle, 32 wide and 44 high.
    static string Painted(Memory what,int x,int y)
    {
        bool In(float cx,float cy,float rx,float ry)=>(x-cx)*(x-cx)/(rx*rx)+(y-cy)*(y-cy)/(ry*ry)<1;
        bool Line(float ax,float ay,float bx,float by,float r){float dx=bx-ax,dy=by-ay,t=Math.Clamp(((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy),0,1),u=x-ax-t*dx,v=y-ay-t*dy;return u*u+v*v<r*r;}
        float grain=MathF.Sin(x*.8f+y*.3f)+MathF.Sin(y*.9f-x*.2f);
        switch(what){
            case Memory.Blow:
                // A fist of light comes down, and the ground breaks under it.
                if(Line(0,9,-13,19,1)||Line(0,9,12,20,1)||Line(0,9,-3,21,1)||Line(0,9,-15,11,1)||Line(0,9,15,12,1))return "fffbe0";
                if(In(0,8,5,5))return "ffffff";
                if(In(0,2,7,7))return x<0?"fff0b0":"f6c860";
                if(Line(0,0,7,-24,4))return x<3-y*.2f?"b48ec4":"7c5296";
                if(In(0,8,14,10))return "e08a38";
                return y>9?grain>0?"3e2a30":"302026":grain>.8f?"7a3a3c":"5c2832";
            case Memory.Hand:
                // One finger, and a straight line of light.
                if(y is >=-4 and <=-1&&x>-3)return y is -3 or -2?"ffffff":"ffd878";
                if(y is >=-7 and <=2&&x>0&&(x+y&1)==0)return "f0a848";
                if(Line(-8,-1,-2,-2,1.6f)||In(-9,0,4,4))return "f6eee4";
                if(Line(-16,9,-10,1,4))return "7c5296";
                return grain>.7f?"2c4a5c":y>10?"1c2c3c":"24404f";
            case Memory.Turn:
                // A lamp that hangs to the side, and chairs in the air.
                if(Line(-16,-6,2,-3,.8f))return "d29c3e";if(In(5,-3,4,6))return In(5,-3,2,3)?"ffffff":"f6d06c";
                foreach(var (a,b) in new[]{(-8f,8f),(9f,13f),(-4f,-15f)}){
                    // Each chair is tipped a different way: a seat, a tall back and two legs.
                    float t=a*.31f+b*.2f,c=MathF.Cos(t),s=MathF.Sin(t),u=(x-a)*c+(y-b)*s,v=-(x-a)*s+(y-b)*c;
                    if(Math.Abs(v)<1.1f&&Math.Abs(u)<4)return "f0c088";if(Math.Abs(u+3.4f)<.8f&&v is >-8 and <5||Math.Abs(u-3.4f)<.8f&&v is >0 and <5)return "cc9870";if(u is >-3.4f and <-1.6f&&v is >-8 and <-4)return "96604c";
                }
                return x-y>15||x-y<-19?"8a6438":((x+y+60)/5&1)==0?"5e3260":"42204c";
            case Memory.Mother:
                // Somebody has scratched out the face.
                if(y is >-13 and <0&&In(0,-6,6.5f,7.5f)&&(Math.Abs((x*3+y*5+90)%11)<4||Math.Abs((x*4-y*3+90)%13)<3))return "120a16";
                if(In(0,-6,6,7))return x<0?"f4c89c":"d89a70";
                if(In(0,-8,9,10)&&y<4)return grain>.3f?"8c4c24":"5a2c18";
                if(In(0,20,13,18)&&y>2)return x*x<9&&y<9?"f4c89c":(x+90)%5==0?"541838":x<0?"b4506c":"842c50";
                return grain>.6f?"5c8078":"44685f";
            case Memory.Crown:
                if(y is >=2 and <=8&&Math.Abs(x)<11)return y is 2 or 8?"91602a":(x+30)%5==0?"c03c48":"f6d06c";
                if(y is <2 and >-9&&Math.Abs(x)<11&&Math.Abs((x+55)%7-3)<(y+10)*.33f)return x<0?"fff6c8":"d29c3e";
                if(Line(-14,22,-9,8,4)||Line(14,22,9,8,4))return "f4c89c";
                return In(0,0,15,15)?grain>0?"c08a3c":"a87430":grain>.4f?"6a3e2c":"502a24";
            case Memory.Red:
                if(In(1,-7,4.6f,6))return x is -1 or 3&&y is -8 or -7?"120a16":"fffcf6";
                if(In(0,-8,8,9)||Line(-1,-14,-5,-20,2))return x<0?"c05048":"8c2c34";
                if(y>-2&&Math.Abs(x)<5+(y+2)*.42f)return Math.Abs(x)<2?"f6d06c":(x+60)%4==0?"581824":"a83c3c";
                return grain>.5f?"241a34":"1a1228";
            case Memory.Armour:
                if(Line(9,-18,9,16,1.4f))return "fffbe8";if(Line(5,6,13,6,1.2f))return "d29c3e";
                if(In(-2,-9,4.6f,5.6f))return "f4c89c";if(In(-2,-11,6,6.4f))return y<-15?"f6d06c":"8c4c24";
                if(In(-2,14,10,16)&&y>-3)return x<-4?"fff0b8":x<2?"ccA050":"8a6430";
                return y<2?grain>.5f?"c0a4b4":"a08098":"6a7850";
            case Memory.Child:
                if(In(-2,4,4,4))return (x is -4 or -1)&&y==4?"fff4b8":"0a0814";if(In(-2,3,6,6))return "ecd8a4";
                if(y>8&&Math.Abs(x+2)<4+(y-8)*.4f)return x<-2?"ecd8a4":"c8a870";
                if(Line(8,16,13,16,1.8f)||Line(13,16,15,11,1.2f)||Line(8,17,8,21,.8f)||Line(12,17,12,21,.8f))return "a8703c";
                // A very large empty chair stands behind him.
                if(Math.Abs(x)<11&&y>-20)return Math.Abs(x)>8||y<-17?"96604c":"541838";
                return grain>.5f?"4a5a78":"3a4866";
            default:
                // Brown hair, a red scarf, and the paint is still wet.
                if(In(0,-6,5,6))return (x is -2 or 2)&&y==-6?"2a1014":"f4c89c";if(In(0,-9,7,6.5f))return "8a5230";
                if(In(0,2,8,4))return y<2?"d8443c":"a82c30";if(Line(5,3,10,15,2.4f))return "c0383a";
                if(In(0,18,11,15)&&y>3)return x*x<5?"6a4a3c":"4a5a4c";
                if((x*7+90)%23==0&&y>4&&y<4+(x*x%17))return "d8443c";
                return grain>.4f?"6a5a80":"52446a";
        }
    }
    /// <summary>His sleeve and his hand. They move freely.</summary>
    /// <param name="fire">How strongly the hand burns.</param>
    void AurenArm(V shoulder,V elbow,V hand,float spread=.3f,float fire=0,bool red=false)
    {
        if(visit.Challenge is MemoryTrial {Hurt:true}){
            // The arm flashes together with the body, in the same tone.
            var before=frame.Duplicate();
            AurenSleeve(shoulder,elbow,hand,spread,red);
            int x0=(int)MathF.Min(shoulder.X,MathF.Min(elbow.X,hand.X))-24,x1=(int)MathF.Max(shoulder.X,MathF.Max(elbow.X,hand.X))+24,
                y0=(int)MathF.Min(shoulder.Y,MathF.Min(elbow.Y,hand.Y))-24,y1=(int)MathF.Max(shoulder.Y,MathF.Max(elbow.Y,hand.Y))+30;
            for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)
                if(frame.Has(x,y) && frame.GetPixel(x,y)!=before.GetPixel(x,y))frame.Tint(x,y,Canvas.Ink("fff3c8"),.66f);
        }else AurenSleeve(shoulder,elbow,hand,spread,red);
        if(fire>0)AurenFire(hand,V.Normalize(hand-elbow),fire);
    }
    void AurenSleeve(V shoulder,V elbow,V hand,float spread,bool red)
    {
        int cloth=red?7:6;
        var gap=V.Normalize(hand-elbow);
        Bone(8,false,new Vector3(elbow.X+gap.X*8,elbow.Y+gap.Y*8,3.2f),new Vector3(hand.X,hand.Y,2.6f));
        // The sleeve is wide at the end, and its edge hangs down.
        var cuff=hand-gap*9;
        Bone(cloth,true,new Vector3(shoulder.X,shoulder.Y,8.5f),new Vector3((shoulder.X+elbow.X)/2,(shoulder.Y+elbow.Y)/2+3,7.8f),new Vector3(elbow.X,elbow.Y,7.4f),new Vector3((elbow.X+cuff.X)/2,(elbow.Y+cuff.Y)/2+1,7.8f),new Vector3(cuff.X,cuff.Y+1,9));
        for(int i=-3;i<=3;i++)for(int j=0;j<11+(i*i*5+(int)hand.X)%7;j++)Box((int)(cuff.X-gap.X*2+i*2),(int)(cuff.Y+6+j),2,1,j<3?(red?"c05048":"7c5296"):(i&1)==0?(red?"8c2c34":"54306e"):(red?"581824":"321a48"));
        for(int i=0;i<12;i++){float a=i*MathF.Tau/12;Box((int)(cuff.X+gap.X*3+7*MathF.Cos(a)*MathF.Abs(gap.Y)+2*MathF.Cos(a)),(int)(cuff.Y+1+gap.Y*3+8*MathF.Sin(a)),2,1,"f6d06c");}
        float way=MathF.Atan2(gap.Y,gap.X);
        for(int i=-2;i<=2;i++){
            float a=way+i*spread,b=a+i*.10f;
            V one=hand+new V(MathF.Cos(a),MathF.Sin(a))*8,two=one+new V(MathF.Cos(b),MathF.Sin(b))*7;
            Bone(8,false,new Vector3(hand.X,hand.Y,1.9f),new Vector3(one.X,one.Y,1.6f),new Vector3(two.X,two.Y,.8f));
        }
        Knuckle(8,hand.X,hand.Y,4.2f,3.8f);
    }
    void AurenFire(V hand,V gap,float fire)
    {
        for(int i=0;i<70*fire;i++){
            float t=(clock*(.9f+Speck(i,13)*.8f)+Speck(i,14))%1,a=i*2.4f,r=9*(1-t*.5f);
            int x=(int)(hand.X+gap.X*7+r*MathF.Cos(a)+3*MathF.Sin(t*7+i)),y=(int)(hand.Y+gap.Y*7+r*.8f*MathF.Sin(a)-t*32);
            Box(x,y,t<.35f?3:t<.7f?2:1,t<.35f?3:2,t<.25f?"ffffff":t<.5f?"ffe28a":t<.75f?"ff9a38":"b84424");
        }
        frame.Glow((int)(hand.X+gap.X*6),(int)(hand.Y+gap.Y*6),(int)(64*fire),(int)(56*fire),Canvas.Ink("ffb050"),.85f*fire);
    }
    /// <summary>One of the kings, the child, the throne or the empty robe. The place is on the floor.</summary>
    void Figure(string name,V at,int side,Pose pose,bool hurt=false)
    {
        var kind=Bestiary.All[name];
        var trial=visit.Challenge as MemoryTrial;
        var age=trial==null?null:Array.Find(trial.Ages,a=>a.Name==name);
        bool cloth=name is not ("Old Throne" or "Empty Robe"),king=name=="Auren";
        // Whoever stands still breathes. The caller only knows two pictures of rest.
        bool walks=king?trial?.Moving==true && pose.Rank==Bestiary.Stands:age?.Moving==true;
        if(cloth && !walks && (pose.Frame<=1 || pose.Rank==Bestiary.Clings && pose.Frame<8))pose=pose with {Frame=Bestiary.RestFrame(clock+at.X*.013f)};
        var body=Model(name,pose,side).Body;
        var cell=new Rect2I(0,0,kind.Width,kind.Height);
        var corner=new Vector2I((int)at.X-kind.Width/2,(int)at.Y-kind.Foot);
        float high=age==null?0:Leaps(trial,age);
        if(high>0)frame.Contact((int)at.X+(int)high/5,(int)(at.Y+high),(int)(kind.Girth*(1-high/90)),Math.Max(3,(int)(kind.Girth*(1-high/90)/3)),.42f);
        else{
            // While the room turns he hangs in it, and there is no floor for his shadow.
            if(!king || trial?.Now is not (MemoryTrial.Turn.Turning or MemoryTrial.Turn.Cling))frame.Cast(body,cell,corner,kind.Foot,.34f,king?.46f:.5f);
            frame.Contact((int)at.X,(int)at.Y,kind.Girth+6,Math.Max(4,kind.Girth/3),.55f);
        }
        frame.BlendRect(hurt?Flash(body):body,cell,corner);
    }
    /// <summary>How high a younger king is in his jump. The shadow stays on the boards.</summary>
    static float Leaps(MemoryTrial t,MemoryTrial.Age a)
    {
        if(t.Marks.Find(m=>m.By>=0 && t.Ages[m.By]==a && m.Shown) is not {Down:false,Kind:MemoryTrial.What.Fall,Time:<.32f} one)return 0;
        float u=1-one.Time/.32f;
        return 46*4*u*(1-u);
    }
    /// <summary>A younger king climbs out of a picture. Progress 0 is paint, and 1 stands on the floor.</summary>
    void StepsOut(string name,V picture,V floor,int side,float progress)
    {
        var kind=Bestiary.All[name];
        var body=Model(name,new((int)(clock*6)&7),side).Body;
        const int w=MemoryRoom.HalfWide-6,h=MemoryRoom.HalfHigh-6;
        // The canvas behind him is a black hole.
        for(int j=-h;j<=h;j++)for(int i=-w;i<=w;i++)Box((int)picture.X+i,(int)picture.Y+j,1,1,Speck(i,j)<.03f?"5a3a72":"06040a");
        frame.Glow((int)picture.X,(int)picture.Y,54,48,Canvas.Ink("b080d8"),.5f);
        float t=progress*progress*(3-2*progress);
        var foot=V.Lerp(picture+new V(0,h+16),floor,t);
        int low=(int)(picture.Y+h);
        for(int y=0;y<kind.Height;y++)for(int x=0;x<kind.Width;x++){
            var c=body.GetPixel(x,y);
            if(c.A<=0)continue;
            int u=(int)foot.X-kind.Width/2+x,v=(int)foot.Y-kind.Foot+y;
            // Behind the frame only what fits in it can be seen. The upper half leans out first.
            bool inside=Math.Abs(u-picture.X)<=w&&v>=picture.Y-h&&v<=low;
            if(progress<.35f&&!inside)continue;
            if(progress<.7f&&v>low&&y>kind.Foot-(kind.Foot<100?6:22))continue;
            // Paint runs off him as he comes.
            if(Speck(x>>1,y>>1)>.45f+progress)c=c.Lerp(Canvas.Ink("b48ec4"),.45f);
            frame.SetPixel(u,v,c);
        }
        for(int i=0;i<9;i++){int x=(int)picture.X-w+3+i*4,n=(int)(Speck(i,17)*26*progress);for(int j=0;j<n;j++)Box(x,low+j,1,1,i%2==0?"8c2c34":"54306e");}
    }
    /// <summary>The ground of the great blow. Before it lands, light gathers in cracks.</summary>
    /// <param name="progress">0 to 1 is the warning. 1 to 2 is the blow.</param>
    void GreatBlow(V at,float progress)
    {
        const float r=MemoryRoom.Blow;
        bool now=progress>1;
        float age=now?progress-1:0,grown=now?1:progress;
        for(int i=0;i<13;i++){
            float a=i*MathF.Tau/13+.2f,b=a;var p=at;
            int n=(int)(r*(.7f+Speck(i,21)*.34f)*grown);
            for(int j=0;j<n;j++){
                b+=(Speck(i*90+j,22)-.5f)*.42f;b+=(a-b)*.06f;
                p+=new V(MathF.Cos(b),MathF.Sin(b)*.74f);
                int w=now?j<n*.5f?4:2:j<n*.4f?2:1;
                Box((int)p.X-w/2,(int)p.Y,w,now?2:1,now?age<.4f?"ffffff":"ffe28a":j<n*.6f?"fff0b0":"f0a040");
            }
        }
        if(!now){
            for(int i=0;i<230;i++){float a=i*MathF.Tau/230;if(i%10<7||Late(progress))Box((int)(at.X+r*MathF.Cos(a)),(int)(at.Y+r*.74f*MathF.Sin(a)),Late(progress)?2:1,Late(progress)?2:1,Warning(progress));}
            frame.Glow((int)at.X,(int)at.Y,(int)(r*progress)+8,(int)(r*.74f*progress)+6,Canvas.Ink("ffb050"),.4f);
            return;
        }
        for(int k=0;k<3;k++){
            float q=r*(age*1.3f-k*.12f);if(q<4)continue;
            int n=(int)(q*7);
            for(int i=0;i<n;i++){float a=i*MathF.Tau/n;for(int j=0;j<5-k;j++)frame.Tint((int)(at.X+(q-j)*MathF.Cos(a)),(int)(at.Y+(q-j)*.74f*MathF.Sin(a)),Canvas.Ink(j==0?"ffffff":"ffd070"),(1-age)*.9f);}
        }
        // A pillar of light stands where his hand came down.
        for(int y=View.Top;y<at.Y;y++){float w=(13+3*MathF.Sin(y*.2f-clock*20))*(1-age);for(float k=-w;k<=w;k++)frame.Tint((int)(at.X+k),y,Canvas.Ink(MathF.Abs(k)<w*.5f?"ffffff":"ffd878"),(1-MathF.Abs(k)/(w+1))*1.1f);}
        for(int i=0;i<60;i++){float a=i*2.4f,far=(18+Speck(i,24)*62)*MathF.Sqrt(age),lift=(12+Speck(i,25)*46)*4*age*(1-age);Box((int)(at.X+far*MathF.Cos(a)),(int)(at.Y+far*.7f*MathF.Sin(a)-lift),i%3+1,i%2+1,i%4==0?"ffffff":i%3==0?"ffd070":"6a4050");}
        frame.Glow((int)at.X,(int)at.Y,130,96,Canvas.Ink("ffe0a0"),1-age);
    }
    /// <summary>The hand of light: a thin line, then a beam from wall to wall.</summary>
    void HandOfLight(V hand,V way,float progress)
    {
        way=V.Normalize(way);
        var side=new V(-way.Y,way.X);
        bool now=progress>1;
        float age=now?progress-1:0,half=MemoryRoom.Beam;
        for(float t=8;t<700;t+=now?.55f:1){
            var c=hand+way*t;
            if(c.X<View.Left-20||c.X>View.Right+20||c.Y<View.Top-20||c.Y>View.Bottom+20)break;
            if(!now){
                if((int)(t/6)%3!=2||Late(progress))foreach(int d in new[]{-1,1}){var p=c+side*(d*half);Box((int)p.X,(int)p.Y,Late(progress)?2:1,Late(progress)?2:1,Warning(progress));}
                if(((int)t&3)==0)Box((int)c.X,(int)c.Y,1,1,"fff0b0");
                continue;
            }
            float w=half*(1-age*age)*(1+.10f*MathF.Sin(t*.13f-clock*30));
            for(float k=-w;k<=w;k+=.55f){
                var p=c+side*k;float e=MathF.Abs(k)/w;
                if(e<.45f)frame.SetPixel((int)p.X,(int)p.Y,Canvas.Ink("ffffff"));
                else frame.Tint((int)p.X,(int)p.Y,Canvas.Ink(e<.75f?"fff0b0":"ffb648"),e<.75f?.9f:.65f);
            }
        }
        if(now)for(int i=0;i<40;i++){float t=30+Speck(i,28)*380,k=(Speck(i,29)-.5f)*52*(1+age);var p=hand+way*(t+clock*260%60)+side*k;Stroke((int)p.X,(int)p.Y,(int)(p.X+way.X*9),(int)(p.Y+way.Y*9),1,i%2==0?"fff6c8":"ffc860");}
        frame.Glow((int)hand.X,(int)hand.Y,now?90:46,now?74:40,Canvas.Ink("ffe0a0"),now?1-age:.6f*progress);
    }
    /// <summary>The lamp. It swings to the wall that will be the next floor.</summary>
    /// <param name="angle">0 hangs straight down. Positive is to the right.</param>
    /// <param name="fixedAt">Where the chain is fixed. On the last floor the lamp stands up from the ground.</param>
    void MemoryLamp(float angle,V? fixedAt=null)
    {
        V hook=fixedAt??new(240,View.Top-6),way=new(MathF.Sin(angle),MathF.Cos(angle)),side=new(way.Y,-way.X);
        const float length=74;
        for(float t=0;t<length-12;t+=1){var p=hook+way*t;Box((int)p.X,(int)p.Y,2,1,(int)(t/3)%2==0?"d29c3e":"5a3416");}
        var c=hook+way*length;
        for(int i=-24;i<=24;i++){var p=c+side*i+way*(i*i*-.012f+4);Box((int)p.X-1,(int)p.Y-1,3,4,"24120a");Box((int)p.X,(int)p.Y,2,2,i<0?"f6d06c":"b07c34");}
        for(float t=-14;t<8;t+=.7f){var p=c+way*t;float w=t<-8?2:t<0?4:5-t*.5f;for(float k=-w;k<=w;k+=.8f){var q=p+side*k;Box((int)q.X,(int)q.Y,1,1,MathF.Abs(k)>w-1?"24120a":k<0?"f6d06c":"91602a");}}
        for(int i=-2;i<=2;i++){
            var p=c+side*(i*11)-way*(2+i*i*1.4f);
            // The wax leans with the lamp. The flames still know which way is up.
            for(float t=0;t<7;t+=.7f){var q=p-way*t;Box((int)q.X-1,(int)q.Y,3,1,"f4e8cc");}
            var f=p-way*8;
            for(int j=0;j<9;j++){int w=j<3?1:j<6?1:0;Box((int)(f.X+MathF.Sin(clock*9+i+j*.4f)*.8f)-w,(int)f.Y-j,w*2+1,1,j<4?"fffbe0":j<6?"ffd060":"f08a30");}
        }
        frame.Glow((int)c.X,(int)c.Y,120,96,Canvas.Ink("ffb860"),.55f);
        frame.Glow((int)(c.X+way.X*96),(int)(c.Y+way.Y*110),190,120,Canvas.Ink("ff9c50"),.34f);
    }
    /// <summary>The side of the room that will be the next floor, and dust that already slides to it.</summary>
    /// <param name="to">-1 for the left wall, 1 for the right wall.</param>
    void TurnWarning(int to,float progress)
    {
        for(int y=MemoryRoom.WallFoot;y<=Arena.Bottom;y++)for(int k=0;k<34;k++){int x=to<0?Arena.Left+k:Arena.Right-k;if(((x&1)*2+(y&1)*3&3)*.25f<(1-k/34f)*progress)frame.Tint(x,y,Canvas.Ink("ffb754"),.34f);}
        for(int y=MemoryRoom.WallFoot;y<=Arena.Bottom;y++)if((y/7)%3!=2||Late(progress))Box(to<0?Arena.Left+33:Arena.Right-34,y,Late(progress)?2:1,1,Warning(progress));
        for(int i=0;i<70;i++){
            float t=(clock*(.4f+Speck(i,31)*.5f)+Speck(i,32))%1,x=to<0?460-t*470:20+t*470,y=58+Speck(i,33)*212+t*t*8;
            Box((int)x,(int)y,2+(int)(t*8*progress),1,i%4==0?"fff0c8":i%2==0?"b09098":"7a5a70");
        }
    }
    /// <summary>A chair that has let go of the last floor.</summary>
    /// <param name="progress">0 to 1 it falls. 1 to 2 it is broken wood.</param>
    void FallingChair(V at,float progress)
    {
        const float r=MemoryRoom.Chair;
        if(progress<1){
            frame.Contact((int)at.X,(int)at.Y,(int)(6+18*progress),(int)(4+12*progress),.30f+.35f*progress);
            for(int i=0;i<100;i++){float a=i*MathF.Tau/100;if(i%10<7||Late(progress))Box((int)(at.X+r*MathF.Cos(a)),(int)(at.Y+r*.74f*MathF.Sin(a)),Late(progress)?2:1,1,Warning(progress));}
            if(progress<.45f)return;
            float t=(progress-.45f)/.55f,lift=(1-t*t)*250;
            Spun("Butler Chair",at-new V(0,24+lift),progress*7+at.X);
            return;
        }
        float age=progress-1;
        for(int i=0;i<15;i++){
            float a=i*2.4f+at.X,far=(7+Speck(i,36)*25)*MathF.Min(1,age*3),b=a*1.7f,hop=22*MathF.Max(0,MathF.Sin(MathF.Min(1,age*2.4f)*MathF.PI))*Speck(i,37),l=4+Speck(i,38)*9;
            V p=at+new V(far*MathF.Cos(a),far*.7f*MathF.Sin(a)-hop),q=p+new V(MathF.Cos(b)*l,MathF.Sin(b)*l*.6f);
            Stroke((int)p.X,(int)p.Y+1,(int)q.X,(int)q.Y+1,3,"1c1014");Stroke((int)p.X,(int)p.Y,(int)q.X,(int)q.Y,2,i%4==0?"842c50":"96604c");Stroke((int)p.X,(int)p.Y-1,(int)q.X,(int)q.Y-1,1,i%4==0?"b4506c":"cc9870");
        }
        PressBurst(at,age*2);
    }
    void Spun(string name,V at,float angle)
    {
        var kind=Bestiary.All[name];
        var body=Model(name,new(0),1).Body;
        float c=MathF.Cos(angle),s=MathF.Sin(angle);
        int r=Math.Max(kind.Width,kind.Height)/2+8;
        for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++){
            int u=(int)MathF.Round(x*c+y*s)+kind.Width/2,v=(int)MathF.Round(-x*s+y*c)+kind.Height/2+6;
            if((uint)u>=kind.Width||(uint)v>=kind.Height)continue;
            var ink=body.GetPixel(u,v);
            if(ink.A>0)frame.SetPixel((int)at.X+x,(int)at.Y+y,ink);
        }
    }
}
