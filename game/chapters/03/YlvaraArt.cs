using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;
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
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void BelowLimb(IReadOnlyList<V> points,float thick,float thin,float power,bool ribs=false)
    {
        var line=Fine(points);
        int n=line.Count;
        if(n<2)return;
        float total=0;
        for(int i=1;i<n;i++)total+=V.Distance(line[i],line[i-1]);
        body.Trace(line,left=>ribs?Figure(total-left):thin+(thick-thin)*MathF.Min(1,left/150));
        int first=ribs?body.From((int)points[0].Y+1):0;
        Vector<float> F(float v)=>new(v);
        Vector<int> I(int v)=>new(v);
        static Vector<float> Abs(Vector<float> v)=>Vector.Abs(v);
        Vector<int> Below(Vector<float> a,float b)=>Vector.LessThan(a,F(b));
        Vector<int> Over(Vector<float> a,float b)=>Vector.GreaterThan(a,F(b));
        bool Close(Vector<float> a,float b,float gap)=>Vector.LessThanAny(Abs(a-F(b)),F(gap));
        float drift=clock*.8f;
        for(int k=first;k<body.Count;k+=Vector<float>.Count){
            Vector<float> s=new(body.S,k),q=new(body.Q,k),r=new(body.R,k),edge=new(body.Edge,k);
            // Light comes from below her, so the lower side is bright.
            var plain=new Vector<float>(body.Nx,k)*-.35f+new Vector<float>(body.Ny,k)*.55f+new Vector<float>(body.Z,k)*.34f+(new Vector<float>(body.Grain,k)-F(.375f))*.14f;
            Vector<float> one=s*.13f+q*3f+F(drift),two=s*.29f-q*5f;
            var l=plain+(Wave.Near(one)*.10f+Wave.Near(two)*.07f);
            // The quick sines will do, except next to a limit.
            if(Close(l,.72f,2e-6f)||Close(l,.48f,2e-6f)||Close(l,.24f,2e-6f)||Close(l,.02f,2e-6f)||Close(l,-.2f,2e-6f))l=plain+(Wave.Exact(one)*.10f+Wave.Exact(two)*.07f);
            var tone=Vector<int>.Zero-Over(l,.72f)-Over(l,.48f)-Over(l,.24f)-Over(l,.02f)-Over(l,-.2f);
            var paint=tone;
            if(ribs){
                // The body is clear enough to show what holds it up.
                var width=Abs(q);
                var spine=Abs(q+Wave.Near(s*.05f)*.10f);
                if(Close(spine,.10f,1e-6f))spine=Abs(q+Wave.Exact(s*.05f)*.10f);
                var rib=BodyTrace.Rest(s+width*7f,6.5f);
                var cage=Below(width,.86f)&(Over(s,46)&Below(s,80)|Over(s,96)&Below(s,124));
                var inner=Vector.ConditionalSelect(Below(rib,1.8f),tone+I(6),Vector.ConditionalSelect(Below(rib,3.4f),I(0),tone));
                paint=Vector.ConditionalSelect(cage,inner,paint);
                paint=Vector.ConditionalSelect(Below(spine,.10f)&Below(BodyTrace.Rest(s,6),4),I(12),paint);
                var skirt=Below(s,36);
                if(skirt!=Vector<int>.Zero){
                    // Long folds of a dress, up to the water.
                    var fold=Wave.Near(q*9f+s*.05f);
                    if(Close(fold,.55f,1e-6f)||Close(fold,-.5f,1e-6f))fold=Wave.Exact(q*9f+s*.05f);
                    var cloth=Vector.ConditionalSelect(Over(fold,.55f),Vector.Min(I(5),tone+I(1)),Vector.ConditionalSelect(Below(fold,-.5f),Vector.Max(I(0),tone-I(2)),tone));
                    paint=Vector.ConditionalSelect(skirt,cloth,paint);
                }
            }
            paint=Vector.ConditionalSelect(Below(edge,2.4f)&Over(r,4),I(14),paint);
            paint=Vector.ConditionalSelect(Below(edge,1.15f),I(13),paint);
            paint.CopyTo(body.Pick,k);
        }
        uint[] to=frame.Pixels;
        int bright=Canvas.Weight(power),clear=Canvas.Weight(power*.93f);
        var at=body.At.AsSpan(0,body.Count);var picked=body.Pick.AsSpan(0,body.Count);
        for(int k=first;k<at.Length;k++){int pick=picked[k];ref uint pixel=ref to[at[k]];pixel=Canvas.Mix(pixel,glassInks[pick],pick==13?bright:clear);}
    }
    // Six tones of glass, the same six with a bone behind them, a bone, the sharp edge and the soft one.
    static readonly uint[] glassInks=[..Inks("0f3868 1c5798 327fc4 5aabe4 96d6f8 d8f6ff")[0],..Inks(.72f,"bdeaff","0f3868 1c5798 327fc4 5aabe4 96d6f8 d8f6ff")[0],..Inks("bdeaff f0fdff 9adcf8")[0]];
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
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void AboveLimb(IReadOnlyList<V> points,float thick,float thin,float snow,int seed)
    {
        var line=Fine(points);
        int n=line.Count;
        if(n<2)return;
        // The snow promises a queen: a dress, a waist, a chest and one long neck.
        float total=0;
        for(int i=1;i<n;i++)total+=V.Distance(line[i],line[i-1]);
        bool dress=thick>14;
        body.Trace(line,left=>dress?MathF.Min(Figure((total-left)*1.02f),total-left>66?MathF.Max(5,17-(total-left-66)*.6f):99):thin+(thick-thin)*MathF.Min(1,left/130));
        int count=dress?body.From((int)points[0].Y+1):body.Count;
        var at=body.At.AsSpan(0,count);
        foreach(int i in at)shapeMask[i]=true;
        if(count>0){maskFirst=Math.Min(maskFirst,at[0]/View.Width);maskLast=Math.Max(maskLast,at[^1]/View.Width);}
        if(snow<.05f)return;
        Vector<float> F(float v)=>new(v);
        bool Close(Vector<float> a,float b)=>Vector.LessThanAny(Vector.Abs(a-F(b)),F(2e-6f));
        float bare=(snow-1)*1.7f;
        for(int k=0;k<count;k+=Vector<float>.Count){
            // Snow settles on what faces up and on the windward side. It falls off in lumps.
            Vector<float> s=new(body.S,k),q=new(body.Q,k);
            Vector<float> a=s*.19f+F(seed),b=s*.083f+q*2.3f+F(seed*2),c=s*.43f-q*3.1f+F(seed);
            var lie=Lie(Wave.Near(a)+Wave.Near(b)+Wave.Near(c));
            if(Close(lie,.34f)||Close(lie,.54f)||Close(lie,.86f))lie=Lie(Wave.Exact(a)+Wave.Exact(b)+Wave.Exact(c));
            lie.CopyTo(body.A,k);
            Vector<float> Lie(Vector<float> lump)=>-new Vector<float>(body.Ny,k)*1.25f-new Vector<float>(body.Nx,k)*.75f+lump*.26f+F(bare)+(new Vector<float>(body.Grain,k)-F(.375f))*.42f
                +Vector.ConditionalSelect(Vector.GreaterThan(Vector.Abs(new Vector<float>(body.Steep,k)),F(.8f)),F(.12f),Vector<float>.Zero);
        }
        uint white=Canvas.Bits("fafeff"),light=Canvas.Bits("dcecf6"),mid=Canvas.Bits("a8c6da"),glass=Canvas.Bits("d4ecfa");
        if(shadeTable==null){
            // What is behind her goes a third of the way to a dark blue.
            var table=new uint[1024];
            for(int v=0;v<256;v++){
                uint one=Canvas.Bits(Canvas.Unpack((uint)v*0x01010101).Lerp(Canvas.Ink("16283e"),.34f));
                for(int c=0;c<4;c++)table[c*256+v]=one&0xffu<<c*8;
            }
            shadeTable=table;
        }
        uint[] to=frame.Pixels,shade=shadeTable;
        int upper=Canvas.Weight(.62f*MathF.Max(.3f,snow)),lower=Canvas.Weight(.30f*MathF.Max(.3f,snow)),clear=Canvas.Weight(.85f*MathF.Max(.3f,snow));
        // In order, because the clear parts show pixels that this limb has already painted.
        for(int k=0;k<at.Length;k++){
            float lie=body.A[k];
            ref uint pixel=ref to[at[k]];
            if(lie>.34f){pixel=lie>.86f?white:lie>.54f?light:mid;continue;}
            // Lumps hold on lower down, each a few flakes wide.
            float s=body.S[k],off=body.Off[k];
            int a=(int)MathF.Floor((s+off*.3f)/7),b=(int)MathF.Floor(off/5+30);
            float cell=Speck(a+seed*9,b);
            if(cell<.42f*snow){
                float cx=(s+off*.3f)/7-a-.5f,cy=off/5+30-b-.5f;
                if(cx*cx+cy*cy<.10f+cell*.32f){pixel=cy-cx*.4f<0?light:mid;continue;}
            }
            // The rest is clear. It is a little darker than the air, bends what is behind it, and has a faint edge.
            float ny=body.Ny[k];
            if(body.Edge[k]<1.2f){pixel=Canvas.Mix(pixel,glass,body.Nx[k]+ny<0?upper:lower);continue;}
            int x=Math.Clamp(at[k]%View.Width+(int)(body.Q[k]*6),0,View.Width-1),y=Math.Clamp(at[k]/View.Width+(int)(ny*4),0,View.Height-1);
            uint behind=to[y*View.Width+x];
            pixel=Canvas.Mix(pixel,shade[behind&255]|shade[256+(behind>>8&255)]|shade[512+(behind>>16&255)]|shade[768+(behind>>24)],clear);
        }
    }
    static uint[] shadeTable;
    // The rows of the picture that the shape touches.
    int maskFirst=View.Height,maskLast=-1;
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
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void WinterBelow(WinterShape her,float power=1)
    {
        var o=her.Stand;
        float t=clock,shake=her.Flinch*4*MathF.Sin(t*60),lean=6*MathF.Sin(t*.7f);
        V Down(float x,float y)=>o+new V(x+shake+lean*y/150,y);
        frame.Glow((int)o.X,(int)o.Y+66,150,96,Canvas.Ink("4aa0e8"),.55f*power);
        V chest=Down(8,62),neck=Down(-4,122),head=Down(1,138);
        // Hair floats out in the dark water, all of it to one side.
        uint hair=Canvas.Bits("96d6f8"),hair2=Canvas.Bits("5aabe4"),hair3=Canvas.Bits("327fc4"),gleam=Canvas.Bits("d8f6ff");
        int strand=Canvas.Weight(power*.6f),whole=Canvas.Weight(power);
        for(int i=0;i<15;i++){
            V p=head+new V(-5+i*.8f,-2+i%4);
            float a=2.7f-i*.17f;
            for(int j=0;j<52;j++){
                int faint=Canvas.Weight(power*(.9f-j*.014f));
                a+=.030f*MathF.Sin(j*.16f+i+t*.9f);
                p+=new V(MathF.Cos(a),MathF.Sin(a)*.62f)*1.15f;
                frame.Tint((int)p.X,(int)p.Y,j<16?hair:j<36?hair2:hair3,faint);
                if(j<24 && i%3==0)frame.Tint((int)p.X,(int)p.Y+1,gleam,strand);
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
            frame.Tint((int)head.X+i,(int)head.Y+j,Canvas.Bits(d>.80f?"f0fdff":l<-4?"327fc4":l<1?"5aabe4":l<5?"96d6f8":"d8f6ff"),whole);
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
        // Where she meets the ice there is one hard white line.
        for(int x=-46;x<=46;x++)frame.Tint((int)(o.X+x),(int)o.Y,Canvas.Ink("ffffff"),power*(1-MathF.Abs(x)/52f));
    }
    /// <summary>What can be seen of her above the ice.</summary>
    /// <param name="snow">1 in the storm. 0 when it has all fallen off.</param>
    void WinterAbove(WinterShape her,float snow)
    {
        shapeMask??=new bool[View.Width*View.Height];
        // Only the rows that the last shape touched.
        if(maskLast>=maskFirst)Array.Clear(shapeMask,maskFirst*View.Width,(maskLast-maskFirst+1)*View.Width);
        maskFirst=View.Height;maskLast=-1;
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
        uint warm=Canvas.Bits("ffb754"),cold=Canvas.Bits("3a1420");int full=Canvas.Weight(.5f),less=Canvas.Weight(.45f);
        for(int y=-(int)(r*.7f);y<=r*.7f;y++)for(int x=-(int)r;x<=r;x++){
            float d=MathF.Sqrt(x*x+y*y/.49f)/r;
            if(d<1 && (x+y&1)==0)frame.Tint((int)at.X+x,(int)at.Y+y,d<progress?warm:cold,d<progress?full:less);
        }
        for(int i=0;i<170;i++){float a=i*MathF.Tau/170;if(i%10<7||Late(progress))Box((int)MathF.Round(at.X+r*MathF.Cos(a)),(int)MathF.Round(at.Y+r*.7f*MathF.Sin(a)),2,2,Warning(progress));}
    }
    readonly Dictionary<(V,float),(float Far,float Lobe,uint Paint)[]> brokenPlates=new();
    /// <summary>For each pixel around a hole: how far it is from the middle, where the edge is on that side, and its paint.</summary>
    static (float,float,uint)[] BreakIce(V at,float reach)
    {
        var all=new List<(float,float,uint)>();
        uint[] ink=Inks("050c18 f4fcff 5f86a4 e4f2fa c0d8e8 98b8ce 7698b2")[0];
        for(int y=-(int)(reach*.7f)-2;y<=reach*.7f+2;y++)for(int x=-(int)reach-2;x<=reach+2;x++){
            float v=y/.7f,a=MathF.Atan2(v,x),d=MathF.Sqrt(x*x+v*v),lobe=reach*(1+.10f*MathF.Sin(a*5+at.X)+.08f*MathF.Sin(a*11+at.Y));
            if(d>lobe){all.Add((d,lobe,0));continue;}
            int u=(int)at.X+x,w=(int)at.Y+y;
            // Plates of white ice at every angle, with black water between them.
            float best=1e9f,next=1e9f,face=0;
            int ca=(int)MathF.Floor(u/15f),cb=(int)MathF.Floor(w/10f);
            for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){
                float ox=(ca+i+Speck(ca+i,cb+j+400))*15-u,oy=((cb+j+Speck(ca+i+77,cb+j+400))*10-w)*1.45f,e=ox*ox+oy*oy;
                if(e<best){next=best;best=e;face=Speck(ca+i+5,cb+j+433);}else if(e<next)next=e;
            }
            float seam=MathF.Sqrt(next)-MathF.Sqrt(best),grain=((u&1)*2+(w&1)*3&3)*.25f;
            all.Add((d,lobe,ink[seam<1.5f?0:seam<2.6f?x+y<0?1:2:face+grain*.18f>.80f?3:face+grain*.18f>.5f?4:face+grain*.18f>.25f?5:6]));
        }
        return all.ToArray();
    }
    /// <summary>Ice that has been broken. It shows nothing that is under it.</summary>
    /// <param name="mend">0 is fresh. 1 has closed again.</param>
    void BrokenIce(V at,float reach,float mend=0)
    {
        // Only the size changes while a hole mends, so the plates are worked out once for each place.
        if(!brokenPlates.TryGetValue((at,reach),out var plates)){
            if(brokenPlates.Count>=48)brokenPlates.Clear();
            plates=brokenPlates[(at,reach)]=BreakIce(at,reach);
        }
        int n=0;
        float left=1-mend*.75f;uint white=Canvas.Bits("f4fcff");
        for(int y=-(int)(reach*.7f)-2;y<=reach*.7f+2;y++)for(int x=-(int)reach-2;x<=reach+2;x++){
            var (d,wide,paint)=plates[n++];
            float lobe=wide*left;
            if(d>lobe)continue;
            frame.FillRect((int)at.X+x,(int)at.Y+y,1,1,d>lobe-2?white:paint);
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
    // Speed, column and row of each flake.
    static (float,float,float)[] stormFlakes;
    /// <summary>The storm. It lies over everything.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Snowstorm(float strength)
    {
        if(stormFlakes==null){
            stormFlakes=new (float,float,float)[520];
            for(int i=0;i<520;i++)stormFlakes[i]=(130+Speck(i,41)*190,Speck(i,42)*760,Speck(i,43)*400);
        }
        uint bright=Canvas.Bits("ffffff"),soft=Canvas.Bits("d4e6f2"),dim=Canvas.Bits("9cbcd2"),veil=Canvas.Bits("d8eaf6");
        for(int i=0;i<520*strength;i++){
            var (speed,column,line)=stormFlakes[i];
            float x=View.Left+((column-clock*speed)%760+760)%760-60,y=View.Top+(line+clock*speed*.24f)%400-20;
            int w=speed>250?7:speed>190?5:3;
            uint ink=i%5==0?bright:i%3==0?soft:dim;
            for(int k=0;k<w;k++)frame.FillRect((int)x+k,(int)y-k/4,1,1,ink);
        }
        int thin=Canvas.Weight(.34f*strength),blown=(int)(clock*160)&3;
        for(int band=0;band<4;band++){
            // Long veils of snow blow low over the ice.
            float y=60+band*62+9*MathF.Sin(clock*.6f+band);
            for(int x=View.Left;x<View.Right;x++){
                float h=6*MathF.Sin(x*.021f+clock*1.7f+band*2)+3*MathF.Sin(x*.057f+clock*2.6f);
                for(int j=(4-(x+blown&3))&3;j<9;j+=4)frame.Tint(x,(int)(y+h+j),veil,thin);
            }
        }
    }
    /// <summary>The snow has stopped in the air. It leaves out one shape. Call this after WinterAbove.</summary>
    void StillSnow(float amount)
    {
        if(stillFlakes==null){
            stillFlakes=new int[6200];
            for(int i=0;i<6200;i++)stillFlakes[i]=(int)(Speck(i,52)*(LakeIce.Shore+190-View.Top))*View.Width+(int)(Speck(i,51)*View.Width);
        }
        uint white=Canvas.Bits("ffffff"),pale=Canvas.Bits("cfe2ee"),grey=Canvas.Bits("94b4ca"),cold=Canvas.Bits("b4d0e2"),night=Canvas.Bits("0a1628");
        uint[] to=frame.Pixels;
        for(int i=0;i<6200*amount;i++){
            int at=stillFlakes[i];
            if(shapeMask!=null && shapeMask[at])continue;
            uint ink=i%3==0?white:i%2==0?pale:grey;
            if(i%9==0)frame.FillRect(at%View.Width+View.Left,at/View.Width+View.Top,2,2,ink);else to[at]=ink;
        }
        if(shapeMask==null)return;
        // Flakes have stopped against her, so the edge of the gap is drawn in snow.
        int wide=View.Width,dark=Canvas.Weight(.38f*amount);
        for(int y=Math.Max(1,maskFirst-1);y<Math.Min(View.Height-1,maskLast+2);y++){
            // Most of a row is far from her.
            int row=y*wide,from=wide,end=-1;
            for(int up=-1;up<=1;up++){
                var line=shapeMask.AsSpan(row+up*wide,wide);
                int one=line.IndexOf(true);
                if(one>=0){from=Math.Min(from,one);end=Math.Max(end,line.LastIndexOf(true));}
            }
            for(int x=Math.Max(1,from-1);x<=Math.Min(wide-2,end+1);x++){
                int at=row+x;
                if(shapeMask[at]){to[at]=Canvas.Mix(to[at],night,dark);continue;}
                if((shapeMask[at-1]||shapeMask[at+1]||shapeMask[at-wide]||shapeMask[at+wide]) && Speck(x,y)<.46f*amount)to[at]=Speck(y,x)<.6f?white:cold;
            }
        }
    }
    static int[] stillFlakes;
    /// <summary>The white wind: it blows out from her, and only the lee of a stone is safe.</summary>
    /// <param name="shelter">The ground that the wind does not reach.</param>
    /// <param name="fires">Which fires burn. With the place it says where the shelter is.</param>
    /// <param name="progress">0 to 1 is the warning. Above 1 it blows.</param>
    void WhiteWind(V from,int fires,Func<V,bool> shelter,float progress)
    {
        const int wide=Arena.Right-Arena.Left+1,high=Arena.Bottom-LakeIce.Shore,room=wide+16;
        if(windTurn==null || windFrom!=from){
            // The way and the distance from her to each pixel, as far as they do not change with the clock.
            windTurn??=new float[room*high];windReach??=new float[room*high];windNear??=new float[room*high];windDrift??=new float[room*high];windGrain??=new float[room*high];
            Parallel.For(0,high,j=>{for(int i=0;i<wide;i++){
                int x=Arena.Left+i,y=LakeIce.Shore+1+j,at=j*room+i;
                var d=new V(x,y)-from;
                float far=d.Length(),a=MathF.Atan2(d.Y,d.X),grain=((x&1)*2+(y&1)*3&3)*.25f;
                windTurn[at]=a*34;windReach[at]=far*.04f;windDrift[at]=a*57+far*.03f;windNear[at]=MathF.Max(0,.7f-far*.012f);windGrain[at]=(grain-.375f)*.3f;
            }});
        }
        if(windSafe==null || windFrom!=from || windFires!=fires){
            // 0 is open, 1 is safe and 2 is the border of the safe ground.
            windSafe??=new uint[room*high];
            Parallel.For(0,high,j=>{for(int i=0;i<wide;i++){
                var p=new V(Arena.Left+i,LakeIce.Shore+1+j);
                windSafe[j*room+i]=!shelter(p)?0u:!shelter(p+new V(1.5f,0))||!shelter(p-new V(1.5f,0))||!shelter(p+new V(0,1.5f))||!shelter(p-new V(0,1.5f))?2u:1u;
            }});
        }
        windFrom=from;windFires=fires;
        uint[] to=frame.Pixels;
        if(progress<=1){
            uint line=Canvas.Bits(Warning(progress)),dark=Canvas.Bits("050c18");int weight=Canvas.Weight(.32f);
            for(int j=0;j<high;j++){
                int row=(LakeIce.Shore+1+j-View.Top)*View.Width+Arena.Left-View.Left;
                for(int i=0;i<wide;i++){uint safe=windSafe[j*room+i];if(safe>0)to[row+i]=safe==2?line:Canvas.Mix(to[row+i],dark,weight);}
            }
            return;
        }
        Vector<float> F(float v)=>new(v);
        Vector<uint> U(uint v)=>new(v);
        bool Close(Vector<float> a,float b)=>Vector.LessThanAny(Vector.Abs(a-F(b)),F(2e-6f));
        Vector<uint> white=U(Canvas.Bits("ffffff")),pale=U(Canvas.Bits("d8ecf8")),blue=U(Canvas.Bits("9cc2da")),much=U((uint)Canvas.Weight(.75f)),half=U((uint)Canvas.Weight(.5f));
        float fast=clock*10,faster=clock*14;
        for(int j=0;j<high;j++){
            int row=(LakeIce.Shore+1+j-View.Top)*View.Width+Arena.Left-View.Left;
            for(int i=0;i<wide;i+=Vector<float>.Count){
                int at=j*room+i;
                var open=Vector.Equals(new Vector<uint>(windSafe,at),Vector<uint>.Zero)&Vector.LessThan(Vector.ConvertToInt32(Wave.Steps),new Vector<int>(wide-i)).As<int,uint>();
                if(open==Vector<uint>.Zero)continue;
                Vector<float> a=new(windTurn,at),inner=new Vector<float>(windReach,at)-F(fast),b=new Vector<float>(windDrift,at)-F(faster);
                var tone=Tone(Wave.Near(a+Wave.Near(inner)*1.6f)+Wave.Near(b));
                if(Close(tone,.72f)||Close(tone,.45f)||Close(tone,.22f))tone=Tone(Wave.Exact(a+Wave.Exact(inner)*1.6f)+Wave.Exact(b));
                Vector<float> Tone(Vector<float> flow)=>F(.40f)+flow*.22f+new Vector<float>(windNear,at)+new Vector<float>(windGrain,at);
                Vector<uint> top=Vector.AsVectorUInt32(Vector.GreaterThan(tone,F(.72f))),middle=Vector.AsVectorUInt32(Vector.GreaterThan(tone,F(.45f))),least=Vector.AsVectorUInt32(Vector.GreaterThan(tone,F(.22f)));
                var under=new Vector<uint>(to,row+i);
                var over=Canvas.Mix(under,Vector.ConditionalSelect(middle,pale,blue),Vector.ConditionalSelect(middle,much,half)&least);
                Vector.ConditionalSelect(open,Vector.ConditionalSelect(top,white,over),under).CopyTo(to,row+i);
            }
        }
    }
    float[] windTurn,windReach,windNear,windDrift,windGrain;uint[] windSafe;
    V windFrom;int windFires=-1;
}
