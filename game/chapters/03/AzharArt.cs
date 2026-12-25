using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

/// <summary>What has happened to one name on the wall.</summary>
enum NameState { Plain, Lit, Broken, Blank, Yours }

static partial class Bestiary
{
    /// <summary>What the king's head is doing.</summary>
    internal const int Reads=0,Speaks=1,Stares=2,Bows=3;
    const string RoyalGold="54301c 94602a d49c3e f6d06c fff6c4",KingBlue="0e2440 1a4668 2c7c98 58b8c4 b4f0e8",KingCloth="1a0c22 3a1d44 63335f 94557c d09aa8",KingClothFar="12081a 28142f 482545 6c3c5c 94627a",
        KingSkin="3a3036 6c5e5c a4968a d6cab4 fbf4e0",Unlit="07040c 0a0610 0f0914 160d1b 24161f";
    static void FoldedKing()
    {
        All["Folded King Head"]=new(170,170,92,20,KingHead);
        All["Folded King Robe"]=new(190,140,124,58,KingRobe);
        Add("King Shoulder",64,64,14,KingShoulder);
    }
    /// <summary>A gold mask on a face that it was not made for. (0,0) is the middle of the face, and the neck comes in from above.</summary>
    static void KingHead(Clay c,Pose p)
    {
        int mode=p.Rank;
        float s=mode==Bows?0:p.Step,nod=mode==Bows?7:mode==Reads?2+s:s*.6f,gape=mode==Speaks?1:0;
        // The striped cloth falls behind the face in two long wings.
        for(int d=-1;d<=1;d+=2){
            c.Plate(KingBlue,2,(u,v)=>(int)MathF.Floor(v/5f+MathF.Abs(u)*.03f+40)%2==0?-9:0,d*8,-34+nod,d*24,-32+nod,d*37,-8+nod,d*44,24+nod,d*31,31+nod,d*14,18+nod);
            c.Plate(RoyalGold,2,(u,v)=>(int)MathF.Floor(v/5f+MathF.Abs(u)*.03f+40)%2==0?0:-9,d*8,-34+nod,d*24,-32+nod,d*37,-8+nod,d*44,24+nod,d*31,31+nod,d*14,18+nod);
        }
        for(int d=-1;d<=1;d+=2)for(int j=0;j<12;j++){
            // Every second stripe is gold, with a thin dark line below it.
            float y=-30+j*5+nod,inner=j<2?6:11+j*.4f,outer=j<5?22+j*3.7f:37+(j-5)*1.1f;
            if(j>10){outer=36;}
            c.Tube(j%2==0?RoyalGold:KingBlue,d*inner,y,2.6f,d*outer,y+2.4f,2.4f);
        }
        // Two braided ends hang on his chest.
        for(int d=-1;d<=1;d+=2)for(int j=0;j<5;j++)c.Ball(d*(21+j*.4f),28+j*6+nod+s*(j*.15f),6-j*.4f,4,j%2==0?RoyalGold:KingBlue,d*.25f);
        // The face is smooth, long and pale. Nothing on it was ever finished.
        c.Ball(0,nod,18,26,KingSkin,0,(u,v)=>MathF.Abs(u)>.72f?-1:0);
        c.Soft=true;c.Ball(0,16+nod,12,14+3*gape,KingSkin);c.Soft=false;
        for(int d=-1;d<=1;d+=2){c.Tube(KingSkin,(u,v)=>-1,d*13,2+nod,1.6f,d*11,12+nod,2.2f,d*7,20+nod,1.4f);}
        // Its left half still wears the gold mask. The rest has broken away along a crack.
        c.Plate(RoyalGold,3,(u,v)=>u<-13?-1:(v+90)%11<1?-1:u>-4&&v<4?1:0,-3,-25+nod,-10,-23+nod,-17,-12+nod,-18.5f,2+nod,-16,14+nod,-10,23+nod,-4,27+nod,1,21+nod,-2,14+nod,3,8+nod,-1,1+nod,4,-6+nod,0,-13+nod,3,-20+nod);
        float[] crack={3,-20,0,-13,4,-6,-1,1,3,8,-2,14,1,21};
        for(int i=0;i+3<crack.Length;i+=2){c.Line(crack[i],crack[i+1]+nod,crack[i+2],crack[i+3]+nod,"54301c");c.Line(crack[i]+1,crack[i+1]+nod,crack[i+2]+1,crack[i+3]+nod,"3a3036");}
        // More cracks run back into the gold.
        c.Line(-1,-12+nod,-8,-16+nod,"94602a");c.Line(-8,-16+nod,-13,-15+nod,"94602a");c.Line(-2,14+nod,-9,16+nod,"94602a");
        // The gold eye is painted. The other is only a hole.
        float eye=-3+nod;
        c.Ball(-9,eye,5.6f,3.2f,"54301c 94602a fff6c4 fffbe6 ffffff",.08f);
        c.Line(-15,eye-3,-9,eye-5,"14243a");c.Line(-9,eye-5,-3,eye-2,"14243a");c.Line(-15,eye+2,-18,eye+5,"14243a");c.Line(-14,eye+3,-8,eye+4,"14243a");
        c.Line(-14,eye-7,-8,eye-9,"1a4668");c.Line(-8,eye-9,-3,eye-7,"1a4668");
        c.Ball(-9,eye+(mode==Stares?0:1.4f),2,2.4f,"0a1420 0e2440 1a4668 2c7c98 58b8c4");
        c.Ball(9,eye,4.8f,mode==Bows?1.2f:7+gape*1.5f,Unlit,-.08f);
        if(mode!=Bows){
            string spark=mode==Stares?"fff6c4":mode==Speaks?"ffd878":"d49c3e";
            c.Dot(8,eye+(mode==Stares?-1:3),mode==Stares?3:2,mode==Stares?3:2,spark);
            if(mode==Stares){c.Dot(9,eye-3,1,7,"f6d06c");c.Dot(6,eye,7,1,"f6d06c");c.Dot(9,eye,1,1,"ffffff");}
        }
        c.Tube(KingSkin,2,4+nod,1.5f,4,11+nod,2.4f);c.Dot(3,13+nod,2,1,"3a3036");c.Dot(-3,13+nod,2,1,"54301c");
        // When he reads a name, the mouth opens much too far.
        c.Ball(1,21+nod+gape*4,3.2f+gape*3.4f,1.1f+gape*10,Unlit);
        if(gape>0)for(int i=-2;i<=2;i++){c.Spike(KingSkin,1+i*2.3f,16+nod+MathF.Abs(i),1.57f,5,1.8f,3);c.Spike(KingSkin,1+i*2.1f,34+nod-MathF.Abs(i)*1.3f,-1.57f,4,1.8f,2);}
        // A crown of thin gold rays, with a snake in the middle that is not made of metal.
        c.Tube(RoyalGold,-23,-26+nod,3.4f,-12,-31+nod,3.8f,0,-33+nod,4,12,-31+nod,3.8f,23,-26+nod,3.4f);
        for(int i=-4;i<=4;i++)c.Spike(RoyalGold,i*5.4f,-31+nod+MathF.Abs(i)*1.2f,-1.57f+i*.13f,(i%2==0?30:19)-MathF.Abs(i)*1.5f,4,3-(i&1));
        for(int i=-2;i<=2;i++)c.Ball(i*9,-29+nod+MathF.Abs(i)*.8f,2.2f,2.2f,i==0?"5a1420 9c2430 dc4a40 ff8f6c ffd8b8":KingBlue);
        c.Tube(RoyalGold,0,-32+nod,2.2f,3+s,-38+nod,2.6f,-2,-44+nod,2.6f,1+s*1.5f,-50+nod,2.2f);
        c.Ball(1+s*1.5f,-52+nod,3.4f,2.8f,RoyalGold);c.Dot(-1+s*1.5f,-53+nod,2,1,"c02828");c.Dot(3+s*1.5f,-53+nod,2,1,"c02828");
    }
    /// <summary>A lap of the robe that covers the place where an arm begins. (0,0) is the shoulder, and the collar is on the left.</summary>
    static void KingShoulder(Clay c,Pose p)
    {
        float s=p.Step*.5f;
        c.Tube(KingClothFar,-3,3,5,3,8,6,6,15+s,4.6f);
        c.Tube(KingCloth,(u,v)=>(int)MathF.Floor(v*3+u*2+30)%3==0?-1:0,-5,-1,4.6f,1,1,7,8,8,7.4f,11,15+s,5);
        // The same gold thread as along the hem.
        for(int i=0;i<4;i++)c.Dot(5+i*4,17+s-MathF.Abs(i-1),2,1,"d49c3e");
        c.Line(5,19+s,12,20+s,"94602a");c.Line(12,20+s,17,17+s,"94602a");
    }
    /// <summary>The robe where he stands. The long body rises out of the top, at (0,-96).</summary>
    static void KingRobe(Clay c,Pose p)
    {
        float s=p.Step;
        // Too many long toes show under the hem.
        for(int i=-7;i<=7;i++){
            float x=i*8.6f;
            c.Tube(KingSkin,x*.9f,-9,2.8f,x,-3+(i&1),2.4f,x*1.06f+MathF.Sign(i)*3,3+(i&1)*2,1.4f);c.Dot(x*1.06f+MathF.Sign(i)*3,3+(i&1)*2,2,1,"3a3036");
        }
        for(int pass=0;pass<2;pass++)for(int i=-5;i<=5;i++){
            if((Math.Abs(i)%2==1)==(pass==1))continue;
            float hem=i*12.4f+s*MathF.Sin(i*1.7f),low=-9+(i*i%3)*2;
            c.Tube(pass==0?KingClothFar:KingCloth,(u,v)=>(int)MathF.Floor(v*3+u*2+30)%3==0?-1:0,i*3.6f,-98,6.5f,i*5.2f,-70,8,i*8.4f,-36,9.4f,hem,low-8,9.6f,hem*1.02f,low,7);
            // Gold thread along the hem, with names in it.
            // It follows the round of each fold: it hangs lowest in the middle, turns dark on the shaded side, and is gone in the gaps.
            for(int k=-8;k<=8;k++){
                float q=k/8.6f;
                int sag=(int)MathF.Round(2.4f*(1-q*q));
                string gold=pass==1 && k is >-7 and <1?"d49c3e":"94602a";
                if(k is >-8 and <7 && ((k+8)/2*5+i*3&3)!=0)c.Dot(hem+k,low-10+sag,1,1,gold);
                if(k<8)c.Dot(hem+k,low-7+sag,1,1,k is >-6 and <-1 && pass==1?"d49c3e":"94602a");
            }
        }
        // A stiff panel of blue and gold runs down the front.
        c.Plate(RoyalGold,2,-11,-90,11,-90,15,2,-15,2);
        for(int j=0;j<13;j++){
            float y=-87+j*6.9f,w=9.6f+j*.32f;
            c.Plate(j%2==0?KingBlue:RoyalGold,j%2==0?2:3,-w,y,w,y,w+.3f,y+5,-w-.3f,y+5);
            if(j%2==1)for(int i=-2;i<=2;i++){c.Dot(i*4-1,y+1,(j+i&1)==0?1:3,1,"54301c");c.Dot(i*4,y+3,(j*3+i&3)==0?3:1,1,"54301c");}
            else{c.Dot(-1,y+1,3,3,"f6d06c");c.Dot(0,y+2,1,1,"5a1420");}
        }
        c.Tube(RoyalGold,-23,-88,3.4f,0,-84,4.4f,23,-88,3.4f);
        for(int i=-3;i<=3;i++)c.Ball(i*7,-86+MathF.Abs(i)*-.6f+2,2.4f,2.4f,i%2==0?"5a1420 9c2430 dc4a40 ff8f6c ffd8b8":KingBlue);
    }
}

// Azhar: too tall for his own tomb, so he folds through its doors.
public partial class Room
{
    static readonly string[][] royalRamps={"150a1c 34193d 5c2f59 8a4e76 bd8499 ecc4b4".Split(' '),"3e2f28 705a46 a68a66 d0b688 efdcb2 fffbe6".Split(' '),"6a3c34 d08a68 ffd8a8 fff4d8 ffffff ffffff".Split(' ')};
    readonly Color[][] royalInks=new Color[3][];
    /// <summary>His body or one of his arms, along any line. The thin end is last.</summary>
    /// <param name="linen">An arm in wound cloth. Without it, the body in purple with the bones of the back showing.</param>
    /// <param name="starts">How far the first end stands in a door.</param>
    /// <param name="ends">The same for the last end.</param>
    /// <param name="lit">How bright that door is. In a bright door the arm goes into the light.</param>
    /// <param name="door">The door, or -1 for his own. Only what lies inside its opening takes its dark or its light.</param>
    /// <param name="first">Draw only from here on, in pixels along the line.</param>
    /// <param name="last">Draw only up to here.</param>
    void RoyalLimb(IReadOnlyList<V> points,bool linen,float thick,float thin,bool struck=false,float starts=0,float ends=0,float lit=0,int door=-1,float first=-99,float last=1e9f)
    {
        var line=Thin(points);
        int n=line.Count,wide=View.Width;
        if(n<2)return;
        var (run,size,way)=TraceBody(line,left=>thin+(thick-thin)*MathF.Min(1,left/210));
        int kind=struck?2:linen?1:0;
        var ink=royalInks[kind]??=Array.ConvertAll(royalRamps[kind],Canvas.Ink);
        Color night=Canvas.Ink("100812"),thread=Canvas.Ink("e0aa48"),word=Canvas.Ink("7a3626"),bone=Canvas.Ink("ece0c4"),bone2=Canvas.Ink("a49884");
        float lap=linen?8.5f:17,total=run[n-1];
        // It takes the tone that already lies behind it, in three steps, until only the door is left.
        // The cloth is wound in three strips, and no two of them end at the same depth.
        float[] strips={14,19.5f,15.5f};
        var sill=door<0?TombDoors.Middle:TombDoors.Frame(door);
        int half=door<0?34:15,tall=door<0?91:84;
        bool Opening(int x,int y){float j=sill.Y-1-y;return j>=0 && j<tall && MathF.Abs(x-sill.X)<=half-j*half/(tall*4);}
        if(bodyY1>=0)Parallel.For(bodyY0,bodyY1+1,y=>{
            for(int x=bodyX0;x<=bodyX1;x++){
                int at=y*wide+x;
                if(bodyNear[at]>1)continue;
                int i=bodyAt[at];
                float px=x+View.Left-line[i].X,py=y+View.Top-line[i].Y,r=size[i];
                float along=px*way[i].X+py*way[i].Y,off=px*-way[i].Y+py*way[i].X,s=run[i]+along,q=off/r,edge=r-MathF.Sqrt(px*px+py*py);
                if(s<first || s>=last)continue;
                float nx=-way[i].Y*q,ny=way[i].X*q,z=MathF.Sqrt(Math.Max(0,1-q*q)),l=nx*-.52f+ny*-.60f+z*.56f;
                float grain=((x&1)*2+(y&1)*3&3)*.25f;
                // Each turn of the cloth lies over the one before, at a changing angle.
                float slant=(linen?5.5f:9)*q+(linen?2:4)*MathF.Sin(s*.031f+1)*q*q,turn=(s+slant)/lap,part=turn-MathF.Floor(turn);
                int band=(int)MathF.Floor(turn);
                // It goes into the door turn by turn, and only inside the opening.
                float deep=starts+ends<=0?0:MathF.Max(starts-s-slant,ends-(total-s-slant)),gone=0;
                if(deep>0 && Opening(x+View.Left,y+View.Top)){
                    float end=linen?strips[((q<-.40f?0:q<.24f?1:2)+door+1)%3]:18;
                    if(deep>end)continue;
                    gone=deep>end*.70f?.84f:deep>end*.36f?.60f:.30f;
                }
                if(edge<1.1f && gone<=0){frame.SetPixel(x+View.Left,y+View.Top,night);continue;}
                l+=(Speck(band,linen?3:4)-.5f)*.16f+(part<.10f?-.55f:part<.24f?.17f:part>.86f?-.16f:0)+(grain-.375f)*.10f;
                int tone=l>.92f?5:l>.70f?4:l>.46f?3:l>.16f?2:l>-.18f?1:0;
                var paint=ink[tone];
                // Names are written along the turns.
                bool names=Speck(band,linen?11:12)<(linen?.62f:.42f);
                if(names && part is >.40f and <.72f && MathF.Abs(q)<.72f){
                    int a=(int)MathF.Floor((off+r)/2.6f),b=(int)((part-.40f)/.11f);
                    if(Speck(a*3+band*7,b+20)<.52f)paint=linen?word.Lerp(ink[1],.25f):thread.Lerp(ink[2],l<.2f?.5f:.1f);
                }
                if(!linen){
                    // The bones of the back push through on the outer side.
                    float knob=(s%12)-6,dq=(q+.70f)*r;
                    float d=knob*knob*.09f+dq*dq*.10f;
                    if(d<1 && s>14)paint=d<.45f?(knob+dq<0?bone:bone2):ink[0];
                    else if(d<1.7f && s>14)paint=ink[1];
                }
                if(gone>0)paint=paint.Lerp(frame.GetPixel(x+View.Left,y+View.Top),gone);
                frame.SetPixel(x+View.Left,y+View.Top,paint);
            }
        });
        if(!linen)return;
        // Loose ends hang down and move a little.
        for(int i=3;i<n-3;i++){
            if(run[i]<starts || run[n-1]-run[i]<ends || run[i]<first || run[i]>=last || Speck(i,(int)thick+31)>.10f)continue;
            int length=7+(int)(Speck(i,32)*15);
            for(int j=0;j<length;j++){
                int x=(int)(line[i].X+2*MathF.Sin(clock*1.6f+i+j*.25f)*j/length),y=(int)(line[i].Y+size[i]-1+j);
                Box(x,y,j<length-3?3:2,1,j%6==5?"705a46":"d0b688");Box(x,y,1,1,"efdcb2");
            }
        }
    }
    /// <summary>A hand with six long fingers.</summary>
    /// <param name="angle">The way the fingers point, in radians.</param>
    /// <param name="close">0 is spread. 1 is a fist around something.</param>
    void KingHand(V at,float angle,float close)
    {
        if(shading){for(int i=-1;i<=1;i++)ShadeSpot(at+new V(MathF.Cos(angle+i*.5f),MathF.Sin(angle+i*.5f))*9+Fall(7),7,2);return;}
        for(int i=0;i<6;i++){
            // Two joints in each finger, and one too many fingers.
            float k=i-2.5f,a=angle+k*(.27f-.09f*close),b=a+(k<0?1:-1)*close*1.25f+.22f*MathF.Sin(clock*1.7f+i)*(1-close),one=15-MathF.Abs(k)*1.2f,two=14-MathF.Abs(k)*1.6f;
            V root=at+new V(MathF.Cos(angle+k*.55f),MathF.Sin(angle+k*.55f))*3.4f,mid=root+new V(MathF.Cos(a),MathF.Sin(a))*one,tip=mid+new V(MathF.Cos(b),MathF.Sin(b))*two;
            Bone(4,false,new Vector3(root.X,root.Y,2.1f),new Vector3(mid.X,mid.Y,1.9f),new Vector3(tip.X,tip.Y,.9f));
            Box((int)tip.X,(int)tip.Y,1,1,"3a2416");
        }
        Knuckle(4,at.X,at.Y,4.6f,4.2f);
    }
    /// <summary>The great curved blade. The grip is held at the first point.</summary>
    void KingBlade(V grip,float angle,float size,float light=0)
    {
        V way=new(MathF.Cos(angle),MathF.Sin(angle)),side=new(-way.Y,way.X);
        if(shading){for(int i=-10;i<34;i+=2)ShadeSpot(grip+way*i+Fall(8),2.4f,2);for(float t=0;t<=1;t+=.034f)ShadeSpot(At(t)+Fall(8+4*t),size*.105f*MathF.Pow(MathF.Sin(MathF.PI*Math.Clamp(.10f+.86f*t,0,1)),.62f)+.6f,2);return;}
        for(int i=-14;i<34;i++){
            var p=grip+way*i;
            for(int k=-2;k<=2;k++){var q=p+side*k;frame.SetPixel((int)MathF.Round(q.X),(int)MathF.Round(q.Y),Canvas.Ink(MathF.Abs(k)==2?"1c0f0c":i is < -10 or > 29?k<0?"fff0b0":"d49c3e":(i+40)%6<2?"b07c38":k<0?"8a5836":"5a3424"));}
        }
        // The line of the blade goes straight on, then turns back like a hook.
        V At(float t){float a=t*2.5f-.35f;return grip+way*(32+size*(.52f*t+.40f*MathF.Sin(a)+.14f))+side*(size*(.62f*(1-MathF.Cos(a*.95f))-.06f));}
        for(float t=0;t<=1;t+=.0022f){
            var p=At(t);var d=V.Normalize(At(t+.01f)-At(t-.01f));V out1=new(d.Y,-d.X);
            float w=size*.105f*MathF.Pow(MathF.Sin(MathF.PI*Math.Clamp(.10f+.86f*t,0,1)),.62f)+1;
            for(float k=-w-1;k<=w+1;k+=.55f){
                var q=p+out1*k;
                float e=k/w;
                string ink=MathF.Abs(k)>w?"1c0f0c":e>.72f?"ffffff":e>.38f?"fff3c4":e>-.05f?"ecc878":e>-.45f?"b98a46":"7e5630";
                // Names are cut along the back of the blade.
                if(e is >-.38f and <-.06f && (int)(t*size*.9f)%5<2 && t<.8f)ink="5a3424";
                frame.SetPixel((int)MathF.Round(q.X),(int)MathF.Round(q.Y),Canvas.Ink(ink));
            }
        }
        if(light>0){var m=At(.5f);frame.Glow((int)m.X,(int)m.Y,(int)(size*.8f),(int)(size*.6f),Canvas.Ink("ffe8a0"),light);}
    }
    /// <summary>The stone that he reads from.</summary>
    void KingTablet(V at,float glow)
    {
        int x=(int)at.X,y=(int)at.Y;
        if(shading){
            // Darkest right under the lower edge.
            for(int j=-13;j<=28;j++){ShadeRow(x-18,x+33,y+j,1);if(j<25)ShadeRow(x-20,x+30,y+j,2);if(j<21)ShadeRow(x-21,x+26,y+j,3);}
            return;
        }
        for(int j=-17;j<=17;j++){
            int w=22-(MathF.Abs(j)>14?2:0);
            Box(x-w-1,y+j,w*2+3,1,"2a1a12");if(Math.Abs(j)==17)continue;
            Box(x-w,y+j,w*2+1,1,j<-14?"ecd09a":j>13?"7a5632":(j*7&5)==0?"b98d55":"c09660");Box(x-w,y+j,1,1,"ecd09a");Box(x+w-1,y+j,2,1,"8a6238");
        }
        for(int k=0;k<5;k++)for(int i=0;i<34;i+=4){
            float h=Speck(i,k+44);
            if(h>.82f)continue;
            string ink=glow>.3f?"fffbe0":"3c2417";
            Box(x-17+i,y-12+k*6,h<.4f?3:1,1,ink);Box(x-17+i+(h<.2f?2:0),y-12+k*6,1,3,ink);if(h is >.4f and <.6f)Box(x-17+i,y-10+k*6,3,1,ink);
        }
        if(glow>0)frame.Glow(x,y,58,46,Canvas.Ink("ffdc88"),glow);
    }
    /// <summary>One name on the wall.</summary>
    /// <param name="amount">For a lit stone, how strong the light is. For a broken one, the time since it broke, 0 to 1.</param>
    void WallName(int index,NameState state,float amount=1)
    {
        var p=TombDoors.Stone(index);
        int x=(int)p.X,y=(int)p.Y;
        if(state==NameState.Plain)return;
        if(state==NameState.Lit){
            for(int j=-7;j<8;j++)for(int i=-13;i<13;i++)frame.Tint(x+i,y+j,Canvas.Ink(MathF.Abs(i)<9&&MathF.Abs(j)<5?"fff6c8":"ffcf6c"),(.62f+.12f*MathF.Sin(clock*6))*amount);
            for(int k=0;k<3;k++)for(int i=0;i<19;i+=4)if(Speck(i+index*9,k+50)<.8f){Box(x-10+i,y-4+k*4,3,1,"b0501c");if((i+k)%3==0)Box(x-10+i,y-4+k*4,1,3,"b0501c");}
            frame.Glow(x,y,44,34,Canvas.Ink("ffd070"),.85f*amount);
            for(int i=0;i<7;i++){float t=(clock*.6f+i*.143f)%1;Box(x-10+i*3+(int)(2*MathF.Sin(t*6+i)),y+4-(int)(t*22),1,1,"fff0b0");}
            return;
        }
        // The face of the stone is smooth and paler than the wall. That is worse than a hole.
        for(int j=-7;j<8;j++)for(int i=-13;i<13;i++){
            float n=Speck(x+i>>1,y+j>>1);
            Box(x+i,y+j,1,1,j==-7||i==-13?"d8bc8c":j==7||i==12?"6a4c30":n>.8f?"b8986c":n<.15f?"a08058":"ac8c62");
        }
        if(state==NameState.Yours){
            for(int i=0;i<18;i+=3){Box(x-9+i,y-1,(i&1)==0?2:1,1,"5a1c14");Box(x-9+i,y-1,1,(i%4)+2,"5a1c14");}
            frame.Glow(x,y,30,22,Canvas.Ink("ffb070"),.35f);
            return;
        }
        if(state==NameState.Broken){
            foreach(var (a,b,u,v) in new[]{(-13,-3,-4,1),(-4,1,2,-6),(-4,1,3,7),(3,7,6,3),(2,-6,13,-2)})Stroke(x+a,y+b,x+u,y+v,1,"2a1a12");
            for(int i=0;i<16;i++){
                float t=amount,h=Speck(i,60);
                if(t<1)Box((int)(x+(h-.5f)*50*t),(int)(y-20*t*(1-t)*4*Speck(i,61)+t*t*50),i%3==0?3:2,i%2+1,i%2==0?"d8bc8c":"8a6238");
            }
            if(amount<.4f)frame.Glow(x,y,50,40,Canvas.Ink("fff0b0"),1-amount*2.5f);
        }
    }
    /// <summary>Light in one of the six doors.</summary>
    /// <param name="light">0 is dark. 1 is a blade on its way.</param>
    void TombLight(int door,float light)
    {
        if(light<=0)return;
        var f=TombDoors.Frame(door);
        for(int j=3;j<84;j++){
            int w=15-j*15/336,y=(int)f.Y-1-j;
            for(int i=-w;i<=w;i++){
                // Brightest low in the middle. It flickers like a fire a long way in.
                float ray=1.15f-MathF.Abs(i)/(w+1f)*.62f-j/84f*.42f+.09f*MathF.Sin(clock*7+j*.05f)+.05f*MathF.Sin(clock*11+i*.4f),grain=((((int)f.X+i)&1)*2+(y&1)*3&3)*.07f;
                frame.Tint((int)f.X+i,y,Canvas.Ink(ray+grain>1.02f?"fffbe0":ray+grain>.80f?"ffe08a":ray+grain>.56f?"ffb648":ray+grain>.34f?"d87c30":"8a4424"),light*.96f);
            }
        }
        for(int i=0;i<12;i++){float t=(clock*.4f+Speck(i,71))%1;Box((int)f.X-12+(int)(Speck(i,72)*24),(int)f.Y-4-(int)(t*76),1,1,"ffffff");}
        frame.Glow((int)f.X,(int)f.Y-30,60,70,Canvas.Ink("ffc060"),.45f*light);
        f=TombDoors.Feet[door];
        const int foot=TombDoors.WallFoot;
        // The light falls into the room.
        var way=TombDoors.Out(door);
        for(int t=0;t<70;t+=1)for(int k=-15-t/3;k<=15+t/3;k++){
            int x=(int)(f.X+way.X*t+way.Y*k),y=(int)(f.Y+way.Y*t+MathF.Abs(way.X)*k);
            if(y<foot||((x&1)*2+(y&1)*3&3)*.25f>.8f-t*.010f)continue;
            frame.Tint(x,y,Canvas.Ink("ffc860"),light*(.42f-t*.0052f));
        }
    }
    /// <summary>The edge of the ground that the blade will cut in front of a door.</summary>
    void SwingWarning(int door,float progress)
    {
        var f=TombDoors.Feet[door];
        for(int i=0;i<300;i++){
            float a=i*MathF.Tau/300;
            var p=f+new V(MathF.Cos(a),MathF.Sin(a))*TombDoors.Reach;
            if(p.Y<=TombDoors.WallFoot||p.X<Arena.Left||p.X>Arena.Right||p.Y>Arena.Bottom||i%10>6&&!Late(progress))continue;
            Box((int)p.X,(int)p.Y,2,2,Warning(progress));
        }
    }
    /// <summary>The whole floor lights up except the place at the dark door.</summary>
    void DarkDoorWarning(int dark,float progress)
    {
        var f=TombDoors.Feet[dark];
        for(int y=TombDoors.WallFoot+1;y<=Arena.Bottom;y++)for(int x=Arena.Left;x<=Arena.Right;x++){
            float d=V.Distance(new(x,y),f);
            if(MathF.Abs(d-TombDoors.Safe)<.8f){Box(x,y,Late(progress)?2:1,1,Warning(progress));continue;}
            if(d<TombDoors.Safe){frame.Tint(x,y,Canvas.Ink("0c0818"),.30f);continue;}
            if((x+y*2)%7==0)frame.Tint(x,y,Canvas.Ink("ffc860"),.16f+.30f*progress);
        }
    }
    /// <summary>The path of the blade in the air, just after it has passed.</summary>
    void BladeTrail(V center,float from,float to,float reach)
    {
        for(float t=0;t<=1;t+=.004f){
            float a=from+(to-from)*t,wide=reach*.30f*t;
            for(float k=0;k<wide;k+=.8f){
                int x=(int)(center.X+MathF.Cos(a)*(reach-k)),y=(int)(center.Y+MathF.Sin(a)*(reach-k)*.92f);
                if(((x&1)*2+(y&1)*3&3)*.25f<t*1.1f-k/wide*.5f)frame.Tint(x,y,Canvas.Ink(k<2?"ffffff":k<wide*.4f?"fff0b8":"ffc060"),.35f+.5f*t);
            }
        }
    }
    /// <summary>Sparks and a bright line where the blade drags on the floor before a long swing.</summary>
    void BladeScrape(V from,V to,float progress)
    {
        var end=from+(to-from)*progress;
        Stroke((int)from.X,(int)from.Y,(int)end.X,(int)end.Y,2,"3a2416");Stroke((int)from.X,(int)from.Y-1,(int)end.X,(int)end.Y-1,1,"ffcf6c");
        for(int i=0;i<34;i++){
            float t=(clock*2.1f+Speck(i,15))%1,a=-2.6f+Speck(i,16)*2.1f,far=8+34*t;
            Box((int)(end.X+MathF.Cos(a)*far),(int)(end.Y+MathF.Sin(a)*far*.8f+t*t*22),t<.4f?2:1,1,t<.35f?"ffffff":t<.7f?"ffd070":"d0602c");
        }
        frame.Glow((int)end.X,(int)end.Y,40,30,Canvas.Ink("ffc060"),.6f);
    }
    /// <summary>His shadow comes out of a door before he does.</summary>
    void KingShadow(int door,float progress,V way,float length)
    {
        var f=TombDoors.Feet[door];float grow=length/150;var side=new V(-way.Y,way.X);
        var dark=new HashSet<(int,int)>();
        void Spot(V p,float r){for(float b=-r;b<=r;b++)for(float a=-r;a<=r;a++)if(a*a+b*b<=r*r && p.Y+b>TombDoors.WallFoot)dark.Add(((int)MathF.Round(p.X+a),(int)MathF.Round(p.Y+b)));}
        V Place(float t,float k)=>f+way*t*grow+side*(k+7*MathF.Sin(t*.03f));
        // The robe, the thin body, the wide cloth on the head, and the rays of the crown.
        for(float t=0;t<150*progress;t+=1.2f/grow){
            float half=t<52?24-t*.27f:t<96?9:t<128?9+15*MathF.Sin((t-96)/32*1.9f):0;
            for(float k=-half;k<=half;k+=1.4f)Spot(Place(t,k),1.2f);
        }
        if(progress>.86f)for(int i=-3;i<=3;i++)for(int t=0;t<18-Math.Abs(i)*3;t++)Spot(Place(124+t,i*(5+t*.12f)),1.6f-t*.06f);
        foreach(int d in new[]{-1,1})for(float t=0;t<=Math.Clamp(progress*1.6f-.5f,0,1);t+=.015f){
            // Long arms reach out ahead of him, inside the ground that he will step on.
            var p=Place(54+t*88+26*MathF.Sin(t*3.1f)*(1-t),d*(9+13*MathF.Sin(t*2.1f)));
            Spot(p,3.4f-t);
            if(t>.97f)for(int i=-2;i<=3;i++)for(int k=0;k<15;k++)Spot(p+(way*MathF.Cos(i*.3f)+side*MathF.Sin(i*.3f))*k,.7f);
        }
        foreach(var (x,y) in dark)frame.Tint(x,y,Canvas.Ink("0a0614"),.55f);
    }
    /// <summary>The robe, the long body that bends under the ceiling, and the head that hangs from it.</summary>
    /// <param name="foot">Where he stands.</param>
    /// <param name="head">The middle of his face.</param>
    void FoldedKing(V foot,V head,int mode,bool struck=false)
    {
        if(shading){HeadShade(head,foot.Y+14);return;}
        int side=head.X>=foot.X?1:-1;
        frame.Contact((int)foot.X,(int)foot.Y+2,74,17,.6f);
        RoyalLimb(KingSpine(foot,head),false,24,13,struck);
        StampKing("Folded King Robe",foot,1,0);
        StampKing("Folded King Head",head,-side,mode);
    }
    /// <summary>The line of the long body, from the robe under the ceiling to the face.</summary>
    List<V> KingSpine(V foot,V head)
    {
        int side=head.X>=foot.X?1:-1;
        float sway=2*MathF.Sin(clock*1.1f),roof=View.Top+20,gap=MathF.Abs(head.X-foot.X);
        var top=foot-new V(0,88);
        return DeepArms.Curve(new V[]{top+new V(0,30),top+new V(0,8),top+new V(-side*10,-24+sway),new(foot.X-side*(12-gap*.08f),MathF.Min(roof+22,top.Y-40)),new(foot.X+side*gap*.42f,roof-6),new(head.X+side*7,roof+20+sway),head+new V(side*4,-26),head+new V(0,-6)});
    }
    /// <summary>How much of an arm out of a door lies behind him, because he stands in front of that door.</summary>
    float BehindKing(IReadOnlyList<V> arm,V foot,V head)
    {
        var spine=KingSpine(foot,head);
        bool Covers(V p)
        {
            float up=foot.Y+4-p.Y;
            if(up is >-6 and <104 && MathF.Abs(p.X-foot.X)<68-up*.42f)return true;
            foreach(var q in spine)if(V.DistanceSquared(p,q)<26*26)return true;
            return false;
        }
        var line=Thin(arm);
        float run=0;
        for(int i=0;i<line.Count;i++){if(i>0)run+=V.Distance(line[i],line[i-1]);if(!Covers(line[i]))return run;}
        return 0;
    }
    void StampKing(string part,V at,int side,int mode)
    {
        if(shading)return;
        var kind=Bestiary.All[part];
        frame.BlendRect(Model(part,new((int)(clock*3)&7,mode),side).Body,new(0,0,kind.Width,kind.Height),new((int)at.X-kind.Width/2,(int)at.Y-kind.Foot));
    }
    /// <summary>One of his arms from the shoulder, over an elbow, to the hand.</summary>
    /// <param name="from">A place behind the shoulder, inside a door. The arm grows out of the dark there.</param>
    /// <param name="into">How much of the hand's end is already in the dark of another door.</param>
    /// <param name="high">How high the shoulder is above the floor. Only the shadow needs it.</param>
    /// <param name="door">The door that one end is in, or -1 for his own.</param>
    void KingArm(V shoulder,V elbow,V hand,bool struck=false,float thick=10,V? from=null,float into=0,float high=8,float lit=0,int door=-1,float first=-99,float last=1e9f)
    {
        var line=ArmLine(shoulder,elbow,hand,from);
        if(shading){
            var strip=Fine(line);
            for(int i=0;i<strip.Count;i+=4){float t=i/(float)strip.Count,h=high+(9-high)*t;ShadeSpot(strip[i]+Fall(h),thick+(5.5f-thick)*t-1,h<26?2:1);}
            return;
        }
        RoyalLimb(line,true,thick,6.5f,struck,from==null?0:24,into,lit,door,first,last);
    }
    static List<V> ArmLine(V shoulder,V elbow,V hand,V? from=null)=>
        DeepArms.Curve(new[]{from??shoulder+(shoulder-elbow)*.2f,shoulder,shoulder+(elbow-shoulder)*.55f+new V(0,5),elbow,elbow+(hand-elbow)*.5f+new V(0,-4),hand,hand+(hand-elbow)*.1f});
    // His shadows lie on the wall and on the floor, below every warning. They are one flat shape in three steps.
    bool shading;
    byte[] shadeDepth;
    static V Fall(float high)=>new(3+high*.34f,2+high*.92f);
    void ShadeRow(int from,int to,int y,int depth)
    {
        int v=y-View.Top;
        if(v<0||v>=View.Height)return;
        bool floor=y>TombDoors.WallFoot;
        if(floor && y>Arena.Bottom)return;
        from=Math.Max(from,floor?Arena.Left:View.Left);to=Math.Min(to,floor?Arena.Right:View.Right-1);
        if(to<from)return;
        shadeTop=Math.Min(shadeTop,v);shadeLow=Math.Max(shadeLow,v);
        byte deep=(byte)depth;
        foreach(ref byte old in shadeDepth.AsSpan(v*View.Width+from-View.Left,to-from+1))if(old<deep)old=deep;
    }
    int shadeTop,shadeLow;
    void ShadeSpot(V p,float r,int depth)
    {
        for(int b=(int)-r;b<=r;b++){int half=(int)MathF.Sqrt(r*r-b*b);ShadeRow((int)p.X-half,(int)p.X+half,(int)p.Y+b,depth);}
    }
    /// <summary>The shadow of the head. It is wide and pale while the head is high.</summary>
    void HeadShade(V head,float ground)
    {
        float high=Math.Clamp(ground-head.Y-26,0,130),wide=30+high*.10f,tall=wide*.30f;
        int x=(int)(head.X+4+high*.16f),y=(int)ground+4;
        void Oval(float size,int depth)
        {
            float a=wide*size,b=tall*size;
            for(int j=(int)-b;j<=b;j++){int half=(int)(a*MathF.Sqrt(1-j*j/(b*b)));ShadeRow(x-half,x+half,y+j,depth);}
        }
        Oval(1,1);if(high<=70)Oval(.67f,high<25?3:2);
    }
    void KingShades(TombTrial t)
    {
        shadeDepth??=new byte[View.Width*View.Height];Array.Clear(shadeDepth);
        shading=true;(shadeTop,shadeLow)=(View.Height,-1);
        if(t.Swing is {} swing)SwingBand(t,swing);
        if(t.Part==1)KingInDoor(t);else KingInRoom(t);
        shading=false;
        var night=Canvas.Ink("0c0a24");
        ReadOnlySpan<float> dark=stackalloc float[]{0,.20f,.32f,.46f};
        for(int v=shadeTop;v<=shadeLow;v++){
            var row=shadeDepth.AsSpan(v*View.Width,View.Width);
            for(int u=row.IndexOfAnyExcept((byte)0);u>=0 && u<View.Width;u++)if(row[u]!=0)frame.Tint(u+View.Left,v+View.Top,night,dark[row[u]]);
        }
    }
    /// <summary>The fires between the doors.</summary>
    void TombFires(float heat=1)
    {
        foreach(int x in new[]{66,190,290,414}){
            int y=TombDoors.WallFoot-10;
            for(int i=-7;i<=7;i++){
                float h=heat*(15-MathF.Abs(i)*1.5f)*(.75f+.35f*MathF.Sin(clock*8+i*1.7f+x)+.2f*MathF.Sin(clock*13+i*2.9f));
                for(int j=0;j<h;j++)Box(x+i,y-j,1,1,j<h*.3f?"fff4c0":j<h*.6f?"ffc050":j<h*.85f?"f07a30":"b03e24");
            }
            frame.Glow(x,y+8,92,72,Canvas.Ink("ff9c44"),.42f*heat);
        }
    }
    /// <summary>Long wet prints lead from the open door to the way out. No body made them that anybody saw.</summary>
    void LongFootprints()
    {
        for(int i=0;i<9;i++){
            // The stone with the relic stands here.
            if(i is 1 or 2)continue;
            int d=i%2==0?-1:1;
            float x=240+d*8+6*MathF.Sin(i*1.3f),y=60+i*25;
            for(int j=0;j<19;j++){
                // A narrow heel, almost no arch, and a ball with six toes.
                float half=j<4?1.2f+j*.4f:j<11?2.6f-(j-4)*.22f:1.2f+(j-11)*.36f;
                for(int k=(int)-half;k<=half;k++)frame.Tint((int)x+k+(j>10?d*(j-10)/5:0),(int)y+j,Canvas.Ink("1e120c"),.66f);
            }
            for(int k=0;k<6;k++){int far=k==0||k==5?0:k is 1 or 4?2:3;for(int j=0;j<3;j++)frame.Tint((int)x-5+k*2+d*2,(int)y+20+far+j-1,Canvas.Ink("1e120c"),.66f);}
        }
    }
}
