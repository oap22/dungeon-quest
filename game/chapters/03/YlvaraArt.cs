using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

/// <summary>Where Ylvara is and what her four hands are doing. The same shape is used above and below the ice.</summary>
sealed class WinterShape
{
    /// <summary>The place where she meets the ice.</summary>
    public V Stand=LakeIce.Stand;
    /// <summary>Four places on the ice: upper left, upper right, lower left, lower right.</summary>
    public V[] Hands={new(118,176),new(362,176),new(164,226),new(318,230)};
    /// <summary>How high each real hand is over its place, from 0 to 1.</summary>
    public float[] Lift={.5f,.5f,.4f,.4f};
    /// <summary>0 stands straight. 1 has bent down to the ice.</summary>
    public float Bend;
    /// <summary>1 while the reflection has just been hurt.</summary>
    public float Flinch;
}

// Ylvara: above the ice only the snow on her can be seen. Under the ice is all of her.
public partial class Room
{
    /// <summary>One limb of the reflection: deep blue glass with a bright, sharp edge.</summary>
    void BelowLimb(IReadOnlyList<V> points,float thick,float thin,float power,bool ribs=false)
    {
        var line=Fine(points);
        int n=line.Count,wide=View.Width;
        if(n<2)return;
        float total=0;
        for(int i=1;i<n;i++)total+=V.Distance(line[i],line[i-1]);
        var (run,size,way)=TraceBody(line,left=>ribs?Figure(total-left):thin+(thick-thin)*MathF.Min(1,left/150));
        int water=ribs?(int)points[0].Y+1:-999;
        Color[] ink={Canvas.Ink("0f3868"),Canvas.Ink("1c5798"),Canvas.Ink("327fc4"),Canvas.Ink("5aabe4"),Canvas.Ink("96d6f8"),Canvas.Ink("d8f6ff")};
        Color rim=Canvas.Ink("f0fdff"),soft=Canvas.Ink("9adcf8"),bone=Canvas.Ink("bdeaff"),lake=Canvas.Ink("143a66");
        if(bodyY1>=0)Parallel.For(bodyY0,bodyY1+1,y=>{
            for(int x=bodyX0;x<=bodyX1;x++){
                int at=y*wide+x;
                if(bodyNear[at]>1||y+View.Top<water-2)continue;
                // Right under the broken ice she is almost as dark as the lake.
                float under=ribs?y+View.Top-water-IceBreak(x+View.Left-points[0].X):99;
                if(under<0)continue;
                int i=bodyAt[at];
                float px=x+View.Left-line[i].X,py=y+View.Top-line[i].Y,r=size[i];
                float along=px*way[i].X+py*way[i].Y,off=px*-way[i].Y+py*way[i].X,s=run[i]+along,q=off/r,edge=r-MathF.Sqrt(px*px+py*py);
                float nx=-way[i].Y*q,ny=way[i].X*q,z=MathF.Sqrt(Math.Max(0,1-q*q)),grain=((x&1)*2+(y&1)*3&3)*.25f;
                // Light comes from below her, so the lower side is bright.
                float l=nx*-.35f+ny*.55f+z*.34f+(grain-.375f)*.14f;
                l+=.10f*MathF.Sin(s*.13f+q*3+clock*.8f)+.07f*MathF.Sin(s*.29f-q*5);
                int tone=l>.72f?5:l>.48f?4:l>.24f?3:l>.02f?2:l>-.2f?1:0;
                var paint=ink[tone];
                if(ribs){
                    // The body is clear enough to show what holds it up.
                    float spine=MathF.Abs(q+.10f*MathF.Sin(s*.05f)),rib=(s+7*MathF.Abs(q))%6.5f;
                    bool cage=MathF.Abs(q)<.86f && s is >46 and <80 or >96 and <124;
                    if(s<36){
                        // Long folds of a dress, up to the water.
                        float fold=MathF.Sin(q*9+s*.05f);
                        paint=fold>.55f?ink[Math.Min(5,tone+1)]:fold<-.5f?ink[Math.Max(0,tone-2)]:paint;
                    }else if(spine<.10f && s%6<4)paint=bone;
                    else if(cage)paint=rib<1.8f?paint.Lerp(bone,.72f):rib<3.4f?ink[0]:paint;
                }
                if(edge<1.15f)paint=rim;else if(edge<2.4f && r>4)paint=soft;
                if(ribs && under<11){
                    // Two dark steps under the ice, each cut along the slant of its own face.
                    var (first,second)=IceSteps(x+View.Left-points[0].X);
                    if(under<first)paint=edge<1.15f?ink[1]:tone<2?ink[0]:lake;
                    else if(under<second)paint=edge<1.15f?ink[3]:paint==ink[0]||paint==ink[1]?ink[0]:paint==ink[2]?ink[1]:ink[2];
                }
                frame.Tint(x+View.Left,y+View.Top,paint,power*(edge<1.15f?1:.93f));
            }
        });
    }
    // How far below her line the ice breaks at one place around her. It has broken in four broad faces.
    static readonly int[] iceBreak=IceFaces();
    static int IceBreak(float x)=>iceBreak[Math.Clamp((int)MathF.Round(x)+60,0,120)];
    /// <summary>How far down the two dark steps reach in the face at one place.</summary>
    static (int,int) IceSteps(float x)
    {
        ReadOnlySpan<int> at=stackalloc int[]{-61,-25,-16,4,18,29,61},left=stackalloc int[]{0,4,5,5,2,4},right=stackalloc int[]{4,2,5,2,4,1};
        int i=0;
        while(i<5 && x>=at[i+1])i++;
        float t=(x-Math.Max(at[i],-34))/(Math.Min(at[i+1],36)-Math.Max(at[i],-34)),first=left[i]+(right[i]-left[i])*t;
        return ((int)MathF.Round(first),(int)MathF.Round(first*1.5f+3));
    }
    static int[] IceFaces()
    {
        float[] at={-60,-37,-25,-12,-11,3,4,17,18,29,38,61},deep={7,6,2,0,4,5,2,3,-1,1,5,7};
        var faces=new int[121];
        for(int x=-60,i=1;x<=60;x++){
            while(x>=at[i])i++;
            faces[x+60]=(int)MathF.Round(deep[i-1]+(deep[i]-deep[i-1])*(x-at[i-1])/(at[i]-at[i-1]));
        }
        return faces;
    }
    // Half of her width on the way down: a dress, a waist, a chest, and then all of it once more.
    static float Figure(float s)
    {
        ReadOnlySpan<float> at=stackalloc float[]{0,14,30,42,52,64,76,86,94,106,118,128,140,170},wide=stackalloc float[]{34,29,18,9,13,18,15,8,7.5f,14,15,8,4.5f,4.5f};
        for(int i=1;i<at.Length;i++)if(s<at[i]){float t=(s-at[i-1])/(at[i]-at[i-1]);t=t*t*(3-2*t);return wide[i-1]+(wide[i]-wide[i-1])*t;}
        return 4.5f;
    }
    // Close points, so that a thin limb has a smooth edge.
    static List<V> Fine(IReadOnlyList<V> line)
    {
        var some=new List<V>{line[0]};
        for(int i=1;i<line.Count;i++){
            int steps=Math.Max(1,(int)(V.Distance(line[i],line[i-1])/1.3f));
            for(int k=1;k<=steps;k++)some.Add(V.Lerp(line[i-1],line[i],k/(float)steps));
        }
        return some;
    }
    /// <summary>One limb above the ice. There is no body, only snow that lies on it, and a bend in what is behind.</summary>
    /// <param name="snow">1 is well covered. 0 is bare.</param>
    void AboveLimb(IReadOnlyList<V> points,float thick,float thin,float snow,int seed)
    {
        var line=Fine(points);
        int n=line.Count,wide=View.Width;
        if(n<2)return;
        // The snow promises a queen: a dress, a waist, a chest and one long neck.
        float total=0;
        for(int i=1;i<n;i++)total+=V.Distance(line[i],line[i-1]);
        bool dress=thick>14;
        var (run,size,way)=TraceBody(line,left=>dress?MathF.Min(Figure((total-left)*1.02f),total-left>66?MathF.Max(5,17-(total-left-66)*.6f):99):thin+(thick-thin)*MathF.Min(1,left/130));
        int water=(int)points[0].Y-2;
        Color white=Canvas.Ink("fafeff"),light=Canvas.Ink("dcecf6"),mid=Canvas.Ink("a8c6da"),low=Canvas.Ink("6c90ae"),glass=Canvas.Ink("d4ecfa"),shade=Canvas.Ink("16283e");
        for(int y=bodyY0;y<=bodyY1;y++)for(int x=bodyX0;x<=bodyX1;x++){
            int at=y*wide+x;
            if(bodyNear[at]>1||dress && y+View.Top>=water+IceBreak(x+View.Left-points[0].X))continue;
            shapeMask[at]=true;
            int i=bodyAt[at];
            float px=x+View.Left-line[i].X,py=y+View.Top-line[i].Y,r=size[i];
            float along=px*way[i].X+py*way[i].Y,off=px*-way[i].Y+py*way[i].X,s=run[i]+along,q=off/r,edge=r-MathF.Sqrt(px*px+py*py);
            float ny=way[i].X*q,nx=-way[i].Y*q,grain=((x&1)*2+(y&1)*3&3)*.25f;
            // Snow settles on what faces up and on the windward side. It falls off in lumps.
            if(snow<.05f)continue;
            float lump=MathF.Sin(s*.19f+seed)+MathF.Sin(s*.083f+q*2.3f+seed*2)+MathF.Sin(s*.43f-q*3.1f+seed);
            float lie=-ny*1.25f-nx*.75f+lump*.26f+(snow-1)*1.7f+(grain-.375f)*.42f+(MathF.Abs(way[i].Y)>.8f?.12f:0);
            int u=x+View.Left,v=y+View.Top;
            if(lie>.34f){frame.SetPixel(u,v,lie>.86f?white:lie>.54f?light:mid);continue;}
            // Lumps hold on lower down, each a few flakes wide.
            int a=(int)MathF.Floor((s+off*.3f)/7),b=(int)MathF.Floor(off/5+30);
            float cell=Speck(a+seed*9,b),cx=(s+off*.3f)/7-a-.5f,cy=off/5+30-b-.5f;
            if(cell<.42f*snow && cx*cx+cy*cy<.10f+cell*.32f){frame.SetPixel(u,v,cy-cx*.4f<0?light:mid);continue;}
            // The rest is clear. It is a little darker than the air, bends what is behind it, and has a faint edge.
            if(edge<1.2f){frame.Tint(u,v,glass,(nx+ny<0?.62f:.30f)*MathF.Max(.3f,snow));continue;}
            var behind=frame.GetPixel(u+(int)(q*6),v+(int)(ny*4));
            frame.Tint(u,v,behind.Lerp(shade,.34f),.85f*MathF.Max(.3f,snow));
        }
    }
    bool[] shapeMask;
    // A long hand: a palm and five fingers with an extra joint.
    void WinterHand(V at,float angle,float spread,bool below,float power)
    {
        for(int i=0;i<5;i++){
            float a=angle+(i-2)*spread,b=a+(i-2)*.16f,c=b+(i-2)*.10f+.12f;
            V one=at+new V(MathF.Cos(a),MathF.Sin(a)*.75f)*9,two=one+new V(MathF.Cos(b),MathF.Sin(b)*.75f)*8,three=two+new V(MathF.Cos(c),MathF.Sin(c)*.75f)*6;
            if(below){
                if(power<.3f)continue;
                Stroke((int)at.X,(int)at.Y,(int)one.X,(int)one.Y,3,"96d6f8");Stroke((int)one.X,(int)one.Y,(int)two.X,(int)two.Y,2,"d8f6ff");Stroke((int)two.X,(int)two.Y,(int)three.X,(int)three.Y,1,"ffffff");
            }else if(Speck(i,(int)(power*9)+3)<power+.25f){
                Stroke((int)at.X,(int)at.Y,(int)one.X,(int)one.Y,2,"dcecf6");Stroke((int)at.X,(int)at.Y+1,(int)one.X,(int)one.Y+1,1,"8fb0c8");
                Stroke((int)one.X,(int)one.Y,(int)two.X,(int)two.Y,1,"fafeff");Stroke((int)two.X,(int)two.Y,(int)three.X,(int)three.Y,1,"c4dcea");
            }
        }
    }
    static List<V> WinterArm(V shoulder,V hand,int arm,float lift,float height,bool below)
    {
        int d=arm%2==0?-1:1;
        bool upper=arm<2;
        if(below){
            // Under the ice an arm goes straight out to its place, with one joint too many.
            var gap=hand-shoulder;var side=V.Normalize(new V(-gap.Y,gap.X)+new V(.01f,0));
            float bow=upper?-d*17:d*13;
            return DeepArms.Curve(new[]{shoulder-gap*.1f,shoulder,shoulder+gap*.32f+side*bow,shoulder+gap*.63f-side*bow*.45f,shoulder+gap*.86f+side*bow*.25f,hand,hand+gap*.05f});
        }
        // Above, each arm has one high, sharp elbow, like a wading bird.
        var end=hand-new V(0,lift*height);
        V elbow=new(shoulder.X+(end.X-shoulder.X)*.66f,MathF.Min(shoulder.Y+(upper?-22:4),end.Y-34)-lift*(upper?10:4));
        return DeepArms.Curve(new[]{shoulder-new V(d*8,-6),shoulder,V.Lerp(shoulder,elbow,.55f)-new V(0,3),elbow-new V(d*3,0),elbow+new V(d*3,5),V.Lerp(elbow,end,.5f)+new V(d*3,0),end,end+new V(0,5)});
    }
    /// <summary>All of her, under the ice. This is the warning for every blow, so it is always bright.</summary>
    /// <param name="power">1 is there. It goes to 0 when she has gone.</param>
    void WinterBelow(WinterShape her,float power=1)
    {
        var o=her.Stand;
        float t=clock,shake=her.Flinch*4*MathF.Sin(t*60),lean=6*MathF.Sin(t*.7f);
        V Down(float x,float y)=>o+new V(x+shake+lean*y/150,y);
        frame.Glow((int)o.X,(int)o.Y+66,150,96,Canvas.Ink("4aa0e8"),.55f*power);
        V chest=Down(8,62),neck=Down(-4,122),head=Down(1,138);
        // Hair floats out in the dark water, all of it to one side.
        for(int i=0;i<15;i++){
            V p=head+new V(-5+i*.8f,-2+i%4);
            float a=2.7f-i*.17f;
            for(int j=0;j<52;j++){
                a+=.030f*MathF.Sin(j*.16f+i+t*.9f);
                p+=new V(MathF.Cos(a),MathF.Sin(a)*.62f)*1.15f;
                frame.Tint((int)p.X,(int)p.Y,Canvas.Ink(j<16?"96d6f8":j<36?"5aabe4":"327fc4"),power*(.9f-j*.014f));
                if(j<24 && i%3==0)frame.Tint((int)p.X,(int)p.Y+1,Canvas.Ink("d8f6ff"),power*.6f);
            }
        }
        V[] shoulders={Down(-9,56),Down(22,58),Down(-13,104),Down(13,102)};
        for(int i=3;i>=0;i--){
            BelowLimb(WinterArm(shoulders[i],her.Hands[i],i,0,0,true),i<2?9.5f:8,3.2f,power);
            var gap=her.Hands[i]-shoulders[i];
            WinterHand(her.Hands[i]-V.Normalize(gap)*8,MathF.Atan2(gap.Y/.75f,gap.X),.42f,true,power);
        }
        // The body turns once on the way down, and it is far too long.
        BelowLimb(DeepArms.Curve(new[]{Down(0,-14),Down(0,0),Down(-4,28),chest,Down(2,94),Down(-3,110),neck,head,head+new V(0,8)}),32,9,power,true);
        // A small, long face, upside down. The eyes are open, and so is the mouth.
        for(int j=-15;j<=15;j++)for(int i=-10;i<=10;i++){
            float w=9-(j<0?j*j/70f:0),d=i*i/(w*w)+j*j/225f;
            if(d>1)continue;
            float l=i*.5f+j*.55f;
            frame.Tint((int)head.X+i,(int)head.Y+j,Canvas.Ink(d>.80f?"f0fdff":l<-4?"327fc4":l<1?"5aabe4":l<5?"96d6f8":"d8f6ff"),power);
        }
        foreach(int d in new[]{-1,1})for(int j=-4;j<=4;j++){
            int w=j is < -2 or > 2?1:2,x=(int)head.X+d*4+(int)(d*j*-.35f);
            for(int k=-w;k<w;k++)frame.Tint(x+k,(int)head.Y+2+j,Canvas.Ink(j is >=-1 and <=0&&k==0?(her.Flinch>0?"ffffff":"fff2c0"):"061430"),power);
        }
        int gape=her.Flinch>0?5:3;
        for(int j=0;j<gape;j++)for(int k=-2+(j==0||j==gape-1?1:0);k<=1;k++)frame.Tint((int)head.X+k,(int)head.Y-7-j,Canvas.Ink("061430"),power);
        // The crown points down. It is made of the same ice as she is.
        for(int i=-4;i<=4;i++){
            float a=1.57f-i*.26f,length=(i%2==0?25:16)-MathF.Abs(i);
            var root=head+new V(i*2.1f,13-MathF.Abs(i)*.6f);
            var tip=root+new V(MathF.Cos(a),MathF.Sin(a)*.85f)*length;
            Stroke((int)root.X,(int)root.Y,(int)tip.X,(int)tip.Y,2,"5aabe4");Stroke((int)root.X,(int)root.Y,(int)tip.X,(int)tip.Y,1,"f0fdff");
            if(i%2==0){var m=(root+tip)*.5f;Stroke((int)m.X,(int)m.Y,(int)(m.X+MathF.Sign(i+.1f)*7),(int)m.Y+5,1,"d8f6ff");}
        }
    }
    /// <summary>Where she meets the ice, it has broken in broad faces. Only a few of its edges catch the light.</summary>
    void WaterEdge(WinterShape her,float power)
    {
        if(power<=0)return;
        var o=her.Stand;
        int Edge(int x)=>(int)o.Y+1+IceBreak(x);
        for(int x=-33;x<=33;x++){
            // The ice is thick. Its cut side is dark, and darker where a face turns away.
            int top=Edge(x);bool away=IceBreak(x+1)>IceBreak(x-1);
            frame.Tint((int)o.X+x,top-1,Canvas.Ink("0f3868"),power*.75f);
            frame.Tint((int)o.X+x,top,Canvas.Ink(away?"0f3868":"1c5798"),power*.7f);
        }
        // Short lights, one on each face that looks up to the left. They move a little and come and go.
        for(int i=0;i<3;i++){
            float beat=MathF.Sin(clock*(.6f+i*.17f)+i*2.3f);
            int from=(i==0?-21:i==1?6:20)+(int)(2*beat),length=(i==1?5:7)+(int)(2*beat);
            for(int k=0;k<length;k++)frame.Tint((int)o.X+from+k,Edge(from+k)-1,Canvas.Ink(k<length-2?"e6f8ff":"8cc6ea"),power*(.75f+.2f*beat));
        }
    }
    /// <summary>What can be seen of her above the ice.</summary>
    /// <param name="snow">1 in the storm. 0 when it has all fallen off.</param>
    void WinterAbove(WinterShape her,float snow)
    {
        shapeMask??=new bool[View.Width*View.Height];
        Array.Clear(shapeMask);
        var o=her.Stand;
        float b=her.Bend,sway=3*MathF.Sin(clock*.9f);
        V Up(float x,float y){float t=y/140;return o+new V(x+sway*t-b*t*t*46,-y*.80f*(1-b*.52f*t*t));}
        V[] shoulders={Up(-13,88),Up(13,88),Up(-15,58),Up(15,58)};
        if(snow>.05f)frame.Contact((int)o.X,(int)o.Y+1,34,6,.35f);
        for(int i=3;i>=0;i--){
            var arm=WinterArm(shoulders[i],her.Hands[i],i,her.Lift[i],i<2?70:46,false);
            AboveLimb(arm,i<2?8.5f:7,3.2f,snow,i*3+1);
            if(snow>.05f)WinterHand(arm[^1],1.57f+(i%2==0?.3f:-.3f),.5f,false,snow);
        }
        AboveLimb(DeepArms.Curve(new[]{Up(0,-4),Up(0,0),Up(-4,34),Up(4,68),Up(0,98),Up(1,118),Up(2,132),Up(2,140)}),33,7,snow,5);
        // The crown holds the most snow. It is the first thing that a traveller sees.
        var head=Up(2,128);
        AboveLimb(DeepArms.Curve(new[]{head+new V(0,12),head+new V(0,8),head,head-new V(0,8),head-new V(0,12)}),9,8,snow,9);
        if(snow<.05f)return;
        for(int i=-4;i<=4;i++){
            float a=-1.57f+i*.27f-b*.7f,length=((i&1)==0?23:14)-Math.Abs(i);
            var root=head+new V(i*2.2f,-8+Math.Abs(i)*.6f);
            for(int j=0;j<length;j++){
                var p=root+new V(MathF.Cos(a+j*.008f*i),MathF.Sin(a+j*.008f*i))*j;
                if(Speck(i+9,j>>1)<.86f*snow){Box((int)p.X,(int)p.Y,2,1,"fafeff");Box((int)p.X,(int)p.Y+1,2,1,"8fb0c8");}
                if((i&1)==0 && j==(int)(length*.55f))for(int k=0;k<9;k++)Box((int)p.X+k*(i<0?-1:1),(int)p.Y-k/2,1,1,"dcecf6");
            }
        }
        // Lumps of snow slide off and fall.
        for(int i=0;i<26;i++){float t=(clock*.5f+Speck(i,81))%1;var p=o+new V((Speck(i,82)-.5f)*90,-124*Speck(i,83)*(1-t*t));Box((int)p.X,(int)p.Y,i%4==0?2:1,i%5==0?2:1,"e8f4fb");}
    }
    /// <summary>The place that the hand below has struck, and that the real hand will strike next.</summary>
    void ReachMark(V at,float progress)
    {
        const float r=LakeIce.Reach;
        for(int i=0;i<10;i++){
            // The blow from below leaves a white star inside the ice.
            float a=i*.628f+at.X,b=a;
            var p=at;
            int n=(int)((12+Speck(i,91)*22)*MathF.Min(1,progress*2.5f));
            for(int j=0;j<n;j++){b+=(Speck(i*50+j,92)-.5f)*.5f;p+=new V(MathF.Cos(b),MathF.Sin(b)*.7f);Box((int)p.X,(int)p.Y,j<n/3?2:1,1,j<n*.6f?"ffffff":"a8dcf6");}
        }
        frame.Glow((int)at.X,(int)at.Y,44,32,Canvas.Ink("9adcff"),.7f*(1-progress*.6f));
        // The ground fills from the middle. She is bright under it, so the color must be warm.
        for(int y=-(int)(r*.7f);y<=r*.7f;y++)for(int x=-(int)r;x<=r;x++){
            float d=MathF.Sqrt(x*x+y*y/.49f)/r;
            if(d<1 && (x+y&1)==0)frame.Tint((int)at.X+x,(int)at.Y+y,Canvas.Ink(d<progress?"ffb754":"3a1420"),d<progress?.5f:.45f);
        }
        for(int i=0;i<170;i++){float a=i*MathF.Tau/170;if(i%10<7||Late(progress))Box((int)MathF.Round(at.X+r*MathF.Cos(a)),(int)MathF.Round(at.Y+r*.7f*MathF.Sin(a)),2,2,Warning(progress));}
    }
    /// <summary>Ice that has been broken. It shows nothing that is under it.</summary>
    /// <param name="mend">0 is fresh. 1 has closed again.</param>
    void BrokenIce(V at,float reach,float mend=0)
    {
        for(int y=-(int)(reach*.7f)-2;y<=reach*.7f+2;y++)for(int x=-(int)reach-2;x<=reach+2;x++){
            float v=y/.7f,a=MathF.Atan2(v,x),d=MathF.Sqrt(x*x+v*v),lobe=reach*(1+.10f*MathF.Sin(a*5+at.X)+.08f*MathF.Sin(a*11+at.Y))*(1-mend*.75f);
            if(d>lobe)continue;
            int u=(int)at.X+x,w=(int)at.Y+y;
            // Plates of white ice at every angle, with black water between them.
            float best=1e9f,next=1e9f,face=0;
            int ca=(int)MathF.Floor(u/15f),cb=(int)MathF.Floor(w/10f);
            for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
                float ox=(ca+i+Speck(ca+i,cb+j+400))*15-u,oy=((cb+j+Speck(ca+i+77,cb+j+400))*10-w)*1.45f,e=ox*ox+oy*oy;
                if(e<best){next=best;best=e;face=Speck(ca+i+5,cb+j+433);}else if(e<next)next=e;
            }
            float seam=MathF.Sqrt(next)-MathF.Sqrt(best),grain=((u&1)*2+(w&1)*3&3)*.25f;
            string ink=seam<1.5f?"050c18":seam<2.6f?(x+y<0?"f4fcff":"5f86a4"):face+grain*.18f>.80f?"e4f2fa":face+grain*.18f>.5f?"c0d8e8":face+grain*.18f>.25f?"98b8ce":"7698b2";
            if(d>lobe-2)ink="f4fcff";
            frame.SetPixel(u,w,Canvas.Ink(ink));
        }
        for(int i=0;i<8;i++){
            float b=i*.785f+at.X*.1f;var p=at+new V(MathF.Cos(b)*reach,MathF.Sin(b)*reach*.7f);
            for(int j=0;j<13+Speck(i,95)*20;j++){b+=(Speck(i*40+j,96)-.5f)*.5f;p+=new V(MathF.Cos(b),MathF.Sin(b)*.7f);Box((int)p.X,(int)p.Y,1,1,j<9?"f4fcff":"8fc4e0");}
        }
    }
    /// <summary>White lines that grow over the ice, and the spikes that come up from them.</summary>
    /// <param name="path">The places that the line runs through.</param>
    /// <param name="progress">0 to 1 the line grows. 1 to 2 the spikes stand and break.</param>
    void IceSpikes(IReadOnlyList<V> path,float progress)
    {
        float length=0;
        for(int i=1;i<path.Count;i++)length+=V.Distance(path[i],path[i-1]);
        float seen=length*MathF.Min(1,progress*1.4f),run=0;
        for(int i=1;i<path.Count;i++){
            float part=V.Distance(path[i],path[i-1]);
            for(float t=0;t<part && run+t<seen;t+=1){
                var p=V.Lerp(path[i-1],path[i],t/part)+new V(0,1.6f*MathF.Sin((run+t)*.4f));
                int k=(int)(run+t);
                Box((int)p.X,(int)p.Y,2,2,"ffffff");
                // Small feathers of frost leave the line on both sides.
                if(k%7==0)foreach(int d in new[]{-1,1})for(int j=0;j<7;j++)Box((int)p.X+j,(int)p.Y+d*(j*3/4+1),1,1,j<4?"d8f2fe":"84b8d4");
            }
            run+=part;
        }
        if(progress<1)return;
        float age=progress-1,rise=MathF.Min(1,age*5)*(age>.7f?(1-age)/.3f:1);
        run=0;
        for(int i=1;i<path.Count;i++){
            float part=V.Distance(path[i],path[i-1]);
            for(float t=4;t<part;t+=11){
                var p=V.Lerp(path[i-1],path[i],t/part);
                int id=i*50+(int)t;
                for(int j=0;j<3;j++){
                    float tall=(20+Speck(id+j,97)*18)*rise*(j==1?1:.62f);
                    if(tall>2)Shard(p+new V((j-1)*6,j==1?2:3),new((j-1)*tall*.38f+(Speck(id,98)-.5f)*8,-tall),j==1?8:5);
                }
                frame.Contact((int)p.X,(int)p.Y+2,9,3,.3f);
            }
            run+=part;
        }
    }
    /// <summary>The storm. It lies over everything.</summary>
    void Snowstorm(float strength)
    {
        for(int i=0;i<520*strength;i++){
            float speed=130+Speck(i,41)*190,x=View.Left+((Speck(i,42)*760-clock*speed)%760+760)%760-60,y=View.Top+(Speck(i,43)*400+clock*speed*.24f)%400-20;
            int w=speed>250?7:speed>190?5:3;
            string ink=i%5==0?"ffffff":i%3==0?"d4e6f2":"9cbcd2";
            for(int k=0;k<w;k++)Box((int)x+k,(int)y-k/4,1,1,ink);
        }
        for(int band=0;band<4;band++){
            // Long veils of snow blow low over the ice.
            float y=60+band*62+9*MathF.Sin(clock*.6f+band);
            for(int x=View.Left;x<View.Right;x++){
                float h=6*MathF.Sin(x*.021f+clock*1.7f+band*2)+3*MathF.Sin(x*.057f+clock*2.6f);
                for(int j=0;j<9;j++)if(((x+(int)(clock*160)&3)+j&3)==0)frame.Tint(x,(int)(y+h+j),Canvas.Ink("d8eaf6"),.34f*strength);
            }
        }
    }
    /// <summary>The snow has stopped in the air. It leaves out one shape. Call this after WinterAbove.</summary>
    void StillSnow(float amount)
    {
        for(int i=0;i<6200*amount;i++){
            int x=View.Left+(int)(Speck(i,51)*View.Width),y=View.Top+(int)(Speck(i,52)*(LakeIce.Shore+190-View.Top));
            int at=(y-View.Top)*View.Width+x-View.Left;
            if(shapeMask!=null && shapeMask[at])continue;
            int s=i%9==0?2:1;
            Box(x,y,s,s,i%3==0?"ffffff":i%2==0?"cfe2ee":"94b4ca");
        }
        if(shapeMask==null)return;
        // Flakes have stopped against her, so the edge of the gap is drawn in snow.
        int wide=View.Width;
        for(int y=1;y<View.Height-1;y++)for(int x=1;x<wide-1;x++){
            int at=y*wide+x;
            if(shapeMask[at]){frame.Tint(x+View.Left,y+View.Top,Canvas.Ink("0a1628"),.38f*amount);continue;}
            if((shapeMask[at-1]||shapeMask[at+1]||shapeMask[at-wide]||shapeMask[at+wide]) && Speck(x,y)<.46f*amount)frame.SetPixel(x+View.Left,y+View.Top,Canvas.Ink(Speck(y,x)<.6f?"ffffff":"b4d0e2"));
        }
    }
    /// <summary>The white wind: it blows out from her, and only the lee of a stone is safe.</summary>
    /// <param name="shelter">The ground that the wind does not reach.</param>
    /// <param name="progress">0 to 1 is the warning. Above 1 it blows.</param>
    void WhiteWind(V from,Func<V,bool> shelter,float progress)
    {
        bool now=progress>1;
        float t=clock;
        Color line=Canvas.Ink(Warning(progress)),dark=Canvas.Ink("050c18"),white=Canvas.Ink("ffffff"),pale=Canvas.Ink("d8ecf8"),blue=Canvas.Ink("9cc2da");
        Parallel.For(LakeIce.Shore+1,Arena.Bottom+1,y=>{for(int x=Arena.Left;x<=Arena.Right;x++){
            var p=new V(x,y);
            bool safe=shelter(p);
            if(!now){
                if(!safe)continue;
                bool edge=!shelter(p+new V(1.5f,0))||!shelter(p-new V(1.5f,0))||!shelter(p+new V(0,1.5f))||!shelter(p-new V(0,1.5f));
                if(edge)frame.SetPixel(x,y,line);else frame.Tint(x,y,dark,.32f);
                continue;
            }
            if(safe)continue;
            var d=p-from;
            float far=d.Length(),a=MathF.Atan2(d.Y,d.X);
            float flow=MathF.Sin(a*34+MathF.Sin(far*.04f-t*10)*1.6f)+MathF.Sin(a*57+far*.03f-t*14),grain=((x&1)*2+(y&1)*3&3)*.25f;
            float tone=.40f+flow*.22f+MathF.Max(0,.7f-far*.012f)+(grain-.375f)*.3f;
            if(tone>.72f)frame.SetPixel(x,y,white);else if(tone>.45f)frame.Tint(x,y,pale,.75f);else if(tone>.22f)frame.Tint(x,y,blue,.5f);
        }});
    }
}
