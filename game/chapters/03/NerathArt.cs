using System;
using System.Collections.Generic;
using System.Numerics;
using Color=Godot.Color;
using V=System.Numerics.Vector2;

/// <summary>What one of Nerath's arms looks like.</summary>
enum ArmLook { Whole, Spent, Hurt, Pale }

// Nerath: a face over a grey chest, and six arms that hold the breath down.
public partial class Room
{
    static readonly uint[][] armInks=Inks("08181e 143e42 22645f 3f8f7c 86c4a2","1a2226 32504e 547a70 82a890 c4dcb4","6a3c34 d08a68 ffd8a8 fff4d8 ffffff","0a1418 122c30 1c4644 2c625a 4c8674");
    // The same paints with a little of the light that comes back from the water.
    static readonly uint[][] armShine=Inks(.3f,"5fb0a0","08181e 143e42 22645f 3f8f7c 86c4a2","1a2226 32504e 547a70 82a890 c4dcb4","6a3c34 d08a68 ffd8a8 fff4d8 ffffff","0a1418 122c30 1c4644 2c625a 4c8674");
    static readonly uint[] suckers=Inks("050d12 f6e6b8 cdb88a 8a7860 5a4a44")[0],suckerShine=Inks(.3f,"5fb0a0","050d12 f6e6b8 cdb88a 8a7860 5a4a44")[0];
    static uint[][] Inks(params string[] ramps)=>Array.ConvertAll(ramps,ramp=>Array.ConvertAll(ramp.Split(' '),Canvas.Bits));
    static uint[][] Inks(float part,string to,params string[] ramps)=>Array.ConvertAll(ramps,ramp=>Array.ConvertAll(ramp.Split(' '),hex=>Canvas.Lerp(hex,to,part)));
    readonly BodyTrace body=new();
    /// <summary>One arm along any line, from the shoulder to the tip.</summary>
    /// <param name="side">Which side of the line the suckers are on, 1 or -1.</param>
    /// <param name="thick">Half of its thickness at the shoulder.</param>
    void DeepArm(IReadOnlyList<V> points,int side,ArmLook look=ArmLook.Whole,float thick=20)
    {
        var line=Thin(points);
        if(line.Count<2)return;
        body.Trace(line,left=>thick*MathF.Min(1,.2f+.8f*MathF.Pow(left/330,.62f)),side,true);
        body.Light(-.52f,-.66f,.54f);
        uint[] ink=armInks[(int)look],shine=armShine[(int)look],to=frame.Pixels;
        Vector<float> F(float v)=>new(v);
        Vector<int> I(int v)=>new(v);
        bool hurt=look==ArmLook.Hurt,pale=look==ArmLook.Pale;
        for(int n=0;n<body.Count;n+=Vector<float>.Count){
            Vector<float> s=new(body.S,n),off=new(body.Off,n),q=new(body.Q,n),r=new(body.R,n),edge=new(body.Edge,n),l=new(body.A,n);
            var tone=Vector<int>.Zero-Vector.GreaterThan(l,F(.80f))-Vector.GreaterThan(l,F(.52f))-Vector.GreaterThan(l,F(.16f))-Vector.GreaterThan(l,F(-.2f));
            // Blotches lie along the back. The quick sum will do, except next to a limit.
            var spot=Wave.Near(s*.11f+Wave.Near(off*.3f)*1.7f)+Wave.Near(s*.047f+off*.35f)+Wave.Near(s*.31f-off*.22f)*.6f;
            if(Vector.LessThanAny(Vector.Abs(spot-F(1.45f)),F(2e-5f))||Vector.LessThanAny(Vector.Abs(spot+F(1.5f)),F(2e-5f)))
                spot=Wave.Exact(s*.11f+Wave.Exact(off*.3f)*1.7f)+Wave.Exact(s*.047f+off*.35f)+Wave.Exact(s*.31f-off*.22f)*.6f;
            var bright=Vector.LessThan(q,F(.25f))&Vector.GreaterThan(spot,F(1.45f))&Vector.LessThan(tone,I(4));
            var dull=Vector.LessThan(q,F(.3f))&Vector.LessThan(spot,F(-1.5f))&Vector.GreaterThan(tone,I(0));
            tone=tone-bright+Vector.AndNot(dull,bright);
            // Fine rings run round the inner side.
            var rest=s-Vector.ConvertToSingle(Vector.ConvertToInt32(s/6f))*6f;
            var ring=Vector.LessThan(s,Vector<float>.Zero)|Vector.GreaterThanOrEqual(rest,Vector<float>.Zero)&Vector.LessThan(rest,Vector<float>.One);
            ring&=Vector.GreaterThan(q,F(-.1f))&Vector.LessThan(q,F(.42f))&Vector.GreaterThan(r,F(5));
            tone=Vector.Max(Vector<int>.Zero,tone+ring);
            // Two rows of suckers, large on the shoulder and small at the tip. The outer side of a thick arm has none.
            // Places 5 to 8 in the paints are the suckers.
            var open=Vector.GreaterThan(q,F(.15f))|Vector.LessThan(r,F(6.2f));
            if(open!=Vector<int>.Zero){
                var gap=Vector.Max(F(4.2f),r*.68f);
                var lit=tone;
                for(int k=0;k<2;k++){
                    var cell=Vector.Floor(s/gap+F(k*.5f))+F(.5f)-F(k*.5f);
                    Vector<float> ds=s-cell*gap,dq=(q-F(k==0?.76f:.44f))*r,cup=Vector.Max(F(1.1f),gap*(k==0?.40f:.34f));
                    var d=(ds*ds+dq*dq*(k==0?1.9f:1.35f))/(cup*cup);
                    var hit=open&(Vector.LessThan(d,F(1.05f))|Vector.LessThan(d,F(1.5f))&Vector.GreaterThan(tone,I(1)));
                    if(k==1)hit&=Vector.GreaterThanOrEqual(r,F(4));
                    if(hit==Vector<int>.Zero)continue;
                    Vector<int> pick;
                    if(hurt)pick=I(4);
                    else{
                        pick=Vector.ConditionalSelect(Vector.LessThan(d,F(1.05f)),I(7),I(1));
                        pick=Vector.ConditionalSelect(Vector.LessThan(d,F(.62f)),Vector.ConditionalSelect(Vector.GreaterThan(ds-dq*side*.3f,Vector<float>.Zero),I(5),I(6)),pick);
                        pick=Vector.ConditionalSelect(Vector.LessThan(d,F(.16f))&Vector.GreaterThan(r,F(7)),I(8),pick);
                    }
                    lit=Vector.ConditionalSelect(hit,pick,lit);
                    // The first row lies over the second.
                    open&=~hit;
                }
                tone=lit;
            }
            // The lower edge takes a little light from the water.
            if(!pale)tone-=Vector.LessThan(edge,F(2.4f))&Vector.LessThan(l,F(-.25f))&Vector.GreaterThan(new Vector<float>(body.Grain,n),F(.4f))&I(-9);
            tone=Vector.ConditionalSelect(Vector.LessThan(edge,F(1.1f))&Vector.GreaterThan(r,F(2.4f)),I(18),tone);
            tone.CopyTo(body.Pick,n);
        }
        Span<uint> all=stackalloc uint[19];
        ink.CopyTo(all);suckers.AsSpan(1).CopyTo(all[5..]);shine.CopyTo(all[9..]);suckerShine.AsSpan(1).CopyTo(all[14..]);all[18]=suckers[0];
        var at=body.At.AsSpan(0,body.Count);var picked=body.Pick.AsSpan(0,body.Count);
        for(int n=0;n<at.Length;n++)to[at[n]]=all[picked[n]];
    }
    /// <summary>One of the six arms at a place on the ground, with its shadow and its warning.</summary>
    /// <param name="lift">1 is raised. 0 is pressed down.</param>
    void PressArm(int arm,V tip,float lift,ArmLook look=ArmLook.Whole)
    {
        int d=arm%2==0?1:-1;
        frame.Contact((int)tip.X-d*6,(int)tip.Y+5,(int)(26+16*lift),(int)(8+7*lift),.62f-.24f*lift);
        DeepArm(DeepArms.Line(arm,tip,lift,look==ArmLook.Spent?0:clock),-d,look);
        if(look==ArmLook.Spent)Ring(tip+new V(-d*4,-3),22+1.5f*MathF.Sin(clock*6),"ffd25e");
    }
    /// <summary>The circle that an arm is about to press. Progress runs from 0 to 1.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void PressWarning(V at,float progress)
    {
        const float r=DeepArms.Press;
        uint dark=Canvas.Bits("06121a");int weight=Canvas.Weight(.34f);
        for(int y=-(int)r;y<=r;y++)for(int x=-(int)r;x<=r;x++){
            float d=MathF.Sqrt(x*x+y*y);
            if(d<r*progress && ((x&1)*2+(y&1)*3&3)*.25f<.55f)frame.Tint((int)at.X+x,(int)at.Y+y,dark,weight);
        }
        for(int i=0;i<150;i++){
            float a=i*MathF.Tau/150;
            if(i%10>6 && !Late(progress))continue;
            Box((int)MathF.Round(at.X+r*MathF.Cos(a)),(int)MathF.Round(at.Y+r*MathF.Sin(a)),2,2,Warning(progress));
        }
    }
    /// <summary>Stone and water thrown up where an arm lands.</summary>
    void PressBurst(V at,float age)
    {
        if(age is <0 or >1)return;
        for(int i=0;i<80;i++){
            float a=i*2.4f,far=(12+Speck(i,4)*52)*MathF.Sqrt(age),h=(10+Speck(i,9)*34)*4*age*(1-age);
            int x=(int)(at.X+MathF.Cos(a)*far),y=(int)(at.Y+MathF.Sin(a)*far*.6f-h);
            Box(x,y,i%4==0?4:i%2==0?2:1,i%4==0?3:i%2==0?2:1,i%5==0?"dceee0":i%3==0?"7fa8a0":i%2==0?"4a6a6c":"26383e");
        }
        for(int i=0;i<90;i++){float a=i*MathF.Tau/90;if((i/3)%4==3)continue;Box((int)(at.X+(16+46*age)*MathF.Cos(a)),(int)(at.Y+(9+26*age)*MathF.Sin(a)),2,1,age<.4f?"e8f6ea":"6f9a96");}
    }

    /// <summary>The grey chest in the floor. It is the clock of the whole fight.</summary>
    /// <param name="breath">0 is empty. 1 is full.</param>
    /// <param name="held">It has stopped. The veins stand out.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void GreyChest(float breath,bool held)
    {
        float wide=DeepArms.ChestWide-5+9*breath,high=DeepArms.ChestHigh-3+6*breath,swell=6+12*breath;
        float cx=DeepArms.Chest.X,cy=DeepArms.Chest.Y;
        // Broken paving leans on it all the way round.
        if(pavers==null){
            pavers=new (float,float,float)[34];
            for(int i=0;i<34;i++){float a=i*MathF.Tau/34+.12f*MathF.Sin(i*7);pavers[i]=(Speck(i,61),MathF.Cos(a),MathF.Sin(a));}
        }
        uint[] stone=chestStone;
        foreach(var (h,u,v) in pavers){
            float x=cx+u*(wide+1+h*5),y=cy+v*(high+2+h*3),size=8+h*8,tip=(3+4*breath)*(v<0?.5f:1);
            // Each piece tips up on its inner edge as the chest fills.
            V one=new(x-size,y+u*tip*1.2f-tip*.3f),two=new(x+size*.9f,y-u*tip*1.2f-tip*.3f);
            int deep=(int)(6+h*4+tip*.6f);
            for(float k=0;k<=1;k+=.5f/size){
                var p=one+(two-one)*k;
                int cut=(int)(2*MathF.Abs(k-.5f)*(2+h*2)),left=(int)p.X,over=(int)p.Y;
                for(int j=cut;j<deep;j++)frame.FillRect(left,over+j,1,1,stone[j==cut?0:j<deep*.5f?1:j<deep-1?2:3]);
            }
        }
        int x0=(int)(cx-wide)-1,x1=(int)(cx+wide)+1,y0=(int)(cy-high-swell)-1,y1=(int)(cy+high)+1;
        ChestSkin(breath,held,wide,high,swell,x0,x1,y0,y1);
        // The skin has marks where the arms have pressed for a very long time.
        uint mark=Canvas.Bits("3a2c38");int weight=Canvas.Weight(.35f);
        foreach(var rest in DeepArms.Rests)for(int i=0;i<26;i++){float a=i*MathF.Tau/26;int x=(int)(rest.X+17*MathF.Cos(a)),y=(int)(rest.Y-swell*.5f+6*MathF.Sin(a));frame.Tint(x,y,mark,weight);}
    }
    static (float,float,float)[] pavers;
    static readonly uint[] chestStone=Inks("90aaa4 54716f 26393f 0a1418")[0];
    // Five tones of skin and one of bone, then the same with a vein over them: at rest, and held.
    const string chestRamp="1e2528 343d3f 4f5a5b 707b79 97a19a c2c8bc 262e31";
    static readonly uint[] chestInk=Inks(chestRamp)[0],chestVein=Inks(.5f,"4a4650",chestRamp)[0],chestHeld=Inks(.85f,"5a2c3c",chestRamp)[0];
    const int chestLeft=80,chestTop=56,chestWide=328,chestHigh=152;
    // The grain of the skin never changes.
    float[] chestGrain;
    readonly float[] chestTops=new float[chestWide],chestLows=new float[chestWide],chestU=new float[chestWide],chestRound=new float[chestWide],
        chestBow=new float[chestWide],chestCage=new float[chestWide],chestBelly=new float[chestWide],chestPlate=new float[chestWide],chestLine=new float[chestWide];
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void ChestSkin(float breath,bool held,float wide,float high,float swell,int x0,int x1,int y0,int y1)
    {
        if(chestGrain==null){
            chestGrain=new float[chestWide*chestHigh];
            for(int j=0;j<chestHigh;j++)for(int i=0;i<chestWide;i++){
                int x=i+chestLeft,y=j+chestTop;
                float grain=((x&1)*2+(y&1)*3&3)*.25f,skin=MathF.Sin(x*.19f+MathF.Sin(y*.27f)*2)+MathF.Sin(y*.33f+MathF.Sin(x*.09f)*2.4f);
                chestGrain[j*chestWide+i]=skin*.035f+(grain-.375f)*.13f;
            }
        }
        float cx=DeepArms.Chest.X,cy=DeepArms.Chest.Y;
        // What depends on the column alone.
        for(int x=x0;x<=x1+Vector<float>.Count;x++){
            int i=x-chestLeft;
            float u=(x-cx)/wide;
            chestU[i]=u;
            if(MathF.Abs(u)>=1){chestTops[i]=1e9f;chestLows[i]=-1e9f;chestRound[i]=0;continue;}
            // The far edge rises with the breath. The near edge stays on the floor.
            float round=MathF.Sqrt(1-u*u),side=MathF.Abs(u);
            chestTops[i]=cy-round*high-swell*MathF.Pow(round,.7f);chestLows[i]=cy+round*high;
            chestRound[i]=1-u*.88f*(u*.88f);
            chestBow[i]=MathF.Sqrt(side);
            chestCage[i]=Math.Clamp((side-.075f)*14,0,1)*Math.Clamp((.95f-side)*12,0,1);
            chestBelly[i]=Math.Clamp((.62f-side)*6,0,1);
            chestPlate[i]=side<.10f?side<.012f?-.05f:(u<0?.10f:.02f)+(MathF.Abs(side-.072f)<.016f?-.20f:0):0;
            chestLine[i]=.1f*MathF.Sin(u*31);
        }
        uint night=Canvas.Bits("0a1014");
        uint[] ink=chestInk,cut=held?chestHeld:chestVein,to=frame.Pixels;
        Vector<float> F(float v)=>new(v);
        Vector<float> Clamp(Vector<float> v)=>Vector.Min(Vector.Max(v,Vector<float>.Zero),Vector<float>.One);
        Vector<uint> Pick(Vector<int> when,uint yes,Vector<uint> no)=>Vector.ConditionalSelect(Vector.AsVectorUInt32(when),new Vector<uint>(yes),no);
        float strong=1.4f-.3f*breath,sink=.30f-.18f*breath,draw=breath*.10f,vein=held?.03f:.013f;
        for(int y=y0;y<=y1;y++){
            int row=(y-View.Top)*View.Width-View.Left,grain=(y-chestTop)*chestWide;
            for(int x=x0;x<=x1;x+=Vector<float>.Count){
                int i=x-chestLeft;
                Vector<float> top=new(chestTops,i),low=new(chestLows,i),Y=F(y);
                var inside=Vector.GreaterThanOrEqual(Y,top)&Vector.LessThanOrEqual(Y,low);
                if(inside==Vector<int>.Zero)continue;
                Vector<float> u=new(chestU,i),side=Vector.Abs(u);
                var v=(Y-top)/Vector.Max(Vector<float>.One,low-top)*2f-Vector<float>.One;
                var rim=Vector.LessThan(Vector.Min(Y-top,low-Y),F(1.2f))|Vector.LessThan(Vector<float>.One-side,F(.008f));
                var ny=v*.74f;var nz=Vector.SquareRoot(Vector.Max(F(.02f),new Vector<float>(chestRound,i)-ny*ny));
                var l=u*.88f*-.46f+ny*-.42f+nz*.68f;
                // It lies on its back with the head away from the door. Ribs leave the breastbone, bend down and go under.
                var bow=(v+F(1.05f))*3.1f+new Vector<float>(chestBow,i)*.4f-side*side*3.6f-F(draw);
                var frac=bow-Vector.Floor(bow);
                // Under the last rib the belly falls in.
                var belly=Clamp((v-F(.58f)+side*.75f)*7f)*new Vector<float>(chestBelly,i);
                var cage=new Vector<float>(chestCage,i)*(Vector<float>.One-belly);
                var bone=Vector.ConditionalSelect(Vector.LessThan(frac,F(.10f)),F(-.46f),Vector.ConditionalSelect(Vector.LessThan(frac,F(.22f)),F(-.24f),
                    Vector.ConditionalSelect(Vector.LessThan(frac,F(.36f)),F(.02f),Vector.ConditionalSelect(Vector.LessThan(frac,F(.62f)),F(.17f),Vector.ConditionalSelect(Vector.LessThan(frac,F(.8f)),F(.07f),F(-.10f))))));
                l+=bone*cage*strong;
                l-=belly*sink*Vector.ConditionalSelect(Vector.LessThan(v,F(.8f)),Vector<float>.One,F(.5f));
                // The breastbone is a long flat plate with a dent below it. Two collarbones end at the top.
                l+=Vector.ConditionalSelect(Vector.LessThan(belly,F(.5f)),new Vector<float>(chestPlate,i),Vector<float>.Zero);
                var collar=v+F(.80f)-side*.36f;
                var bump=Vector.ConditionalSelect(Vector.LessThan(Vector.Abs(collar),F(.06f)),F(.26f),
                    Vector.ConditionalSelect(Vector.GreaterThan(collar,F(.05f))&Vector.LessThan(collar,F(.17f)),F(-.34f),Vector<float>.Zero));
                l+=Vector.ConditionalSelect(Vector.GreaterThan(side,F(.06f))&Vector.LessThan(side,F(.62f)),bump,Vector<float>.Zero);
                l+=new Vector<float>(chestGrain,grain+i);
                // Thin branching vessels under the skin. The quick sines will do, except close to the limit.
                Vector<float> under=v*3.1f+u*5f,line=Line(Wave.Near(u*9f+Wave.Near(under)*1.3f));
                if(Vector.LessThanAny(Vector.Abs(line-F(vein)),F(.0001f)))line=Line(Wave.Exact(u*9f+Wave.Exact(under)*1.3f));
                Vector<float> Line(Vector<float> wave)
                {
                    var path=wave*.5f-v*.9f+new Vector<float>(chestLine,i);
                    var round=path*1.4f+F(12582912)-F(12582912);
                    return Vector.Abs(path-round/1.4f);
                }
                var veined=Vector.LessThan(line,F(vein))&Vector.GreaterThan(side,F(.1f))&Vector.LessThan(side,F(.93f));
                Vector<int> five=Vector.GreaterThan(l,F(.86f)),four=Vector.GreaterThan(l,F(.68f)),three=Vector.GreaterThan(l,F(.46f)),two=Vector.GreaterThan(l,F(.22f)),one=Vector.GreaterThan(l,F(-.04f));
                var rib=Vector.GreaterThan(cage,F(.7f))&Vector.LessThan(frac,F(.05f));
                Vector<uint> Paint(uint[] ramp)=>Pick(rib,ramp[6],Pick(five,ramp[5],Pick(four,ramp[4],Pick(three,ramp[3],Pick(two,ramp[2],Pick(one,ramp[1],new Vector<uint>(ramp[0])))))));
                var paint=Paint(ink);
                if(veined!=Vector<int>.Zero)paint=Vector.ConditionalSelect(Vector.AsVectorUInt32(veined),Paint(cut),paint);
                paint=Pick(rim,night,paint);
                Vector.ConditionalSelect(Vector.AsVectorUInt32(inside),paint,new Vector<uint>(to,row+x)).CopyTo(to,row+x);
            }
        }
    }
    /// <summary>Mist at the edge of the chest. It is drawn in on a breath in, and blown out on a breath out.</summary>
    /// <param name="flow">1 is out, -1 is in, 0 is held.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void ChestAir(float flow)
    {
        if(flow==0)return;
        uint mist=Canvas.Bits("c4dcd8"),pale=Canvas.Bits("e4f2ec");
        for(int i=0;i<120;i++){
            float h=Speck(i,71),t=(clock*(.45f+h*.25f)+Speck(i,72))%1;
            if(flow<0)t=1-t;
            float a=i*2.4f,u=MathF.Cos(a),v=MathF.Sin(a),far=1.02f+t*.62f;
            float x=DeepArms.Chest.X+u*DeepArms.ChestWide*far+4*MathF.Sin(t*6+i),y=DeepArms.Chest.Y+v*DeepArms.ChestHigh*(1+t*1.0f)-t*14*MathF.Abs(flow);
            int w=(int)(3+t*9);
            float fade=MathF.Abs(flow)*(.42f-.34f*t);
            int thick=Canvas.Weight(fade),thin=Canvas.Weight(fade*.8f);
            for(int k=0;k<w;k++)frame.Tint((int)x+(int)(k*u),(int)y+(k&1),mist,thick);
            for(int k=0;k<w*.6f;k++)frame.Tint((int)x+2+(int)(k*u),(int)y-2,pale,thin);
        }
    }

    static float[] fogNoise;
    const int fogWide=256,fogHigh=128,fogRow=fogWide+View.Width+32;
    // A cloud that joins at its edges, so it can roll for ever.
    static float[] Fog()
    {
        if(fogNoise!=null)return fogNoise;
        var made=new float[fogWide*fogHigh];
        foreach(var (cell,weight) in new[]{(32,.5f),(16,.28f),(8,.15f),(4,.07f)}){
            int across=fogWide/cell/2,down=fogHigh/cell;
            for(int y=0;y<fogHigh;y++)for(int x=0;x<fogWide;x++){
                float a=x/(cell*2f),b=y/(float)cell;
                int i=(int)a,j=(int)b;
                a-=i;b-=j;a*=a*(3-2*a);b*=b*(3-2*b);
                float N(int u,int v)=>Speck(u%across+cell*50,v%down+cell*90);
                made[y*fogWide+x]+=weight*((N(i,j)*(1-a)+N(i+1,j)*a)*(1-b)+(N(i,j+1)*(1-a)+N(i+1,j+1)*a)*b);
            }
        }
        // Each row goes on for one more window, so that a row of the screen is one run of numbers.
        var rolled=new float[fogRow*fogHigh];
        for(int y=0;y<fogHigh;y++)for(int x=0;x<fogRow;x++)rolled[y*fogRow+x]=made[y*fogWide+x%fogWide];
        return fogNoise=rolled;
    }
    /// <summary>Fog over the room.</summary>
    /// <param name="level">How thick it is near the floor, from 0 to 1.</param>
    /// <param name="bank">The fog is much thicker above this height on the screen. The face hides there.</param>
    /// <param name="clear">Fills one row with how much each place is blown clear, from 0 to 1. False when the row stays as it is.</param>
    /// <param name="still">The air has stopped.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void DeepFog(float level,float bank,Func<int,float[],bool> clear=null,bool still=false)
    {
        var noise=Fog();
        float t=still?0:clock;
        int a=(int)(t*11)%fogWide,b=fogWide-1-(int)(t*7)%fogWide,lanes=Vector<float>.Count;
        uint[] to=frame.Pixels;
        Vector<float> F(float v)=>new(v);
        Span<float> two=stackalloc float[lanes];
        Vector<uint> ink0=new(fogInks[0]),ink1=new(fogInks[1]),ink2=new(fogInks[2]),ink3=new(fogInks[3]);
        for(int y=View.Top;y<View.Bottom;y++){
            float wall=Math.Clamp((bank-y)/46f+.5f,0,1);
            wall*=wall*(3-2*wall);
            int row1=(y+View.Height)%fogHigh*fogRow+(View.Left+a+View.Width)%fogWide,row2=(y*2+View.Height+37)%fogHigh*fogRow+(View.Left+b+View.Width)%fogWide;
            bool open=clear!=null && clear(y,fogOpen);
            // The pattern repeats every two pixels, and a group holds an even number of them.
            for(int i=0;i<lanes;i++)two[i]=((i&1)*2+(y&1)*3&3)*.055f;
            var grain=new Vector<float>(two);
            int row=(y-View.Top)*View.Width;
            for(int x=0;x<View.Width;x+=lanes){
                var n=new Vector<float>(noise,row1+x)*.62f+new Vector<float>(noise,row2+x)*.38f;
                var d=level*(n*2.6f-F(.72f))+wall*(F(.62f)+n*.75f);
                if(open)d*=Vector<float>.One-new Vector<float>(fogOpen,x);
                var step=Vector.ConvertToInt32((d+grain)*5f);
                var seen=Vector.GreaterThan(d,F(.08f))&Vector.GreaterThan(step,Vector<int>.Zero);
                if(seen==Vector<int>.Zero)continue;
                var weight=Vector.AsVectorUInt32(Vector.ConvertToInt32(Vector.Min(F(.94f),Vector.ConvertToSingle(step)*.17f)*256f)&seen);
                var tone=Vector.ConvertToInt32((n*1.9f-F(.42f)+grain)*4f);
                var ink=Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(tone,new Vector<int>(2))),ink3,Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(tone,Vector<int>.One)),ink2,
                    Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(tone,Vector<int>.Zero)),ink1,ink0)));
                Canvas.Mix(new Vector<uint>(to,row+x),ink,weight).CopyTo(to,row+x);
            }
        }
    }
    static readonly uint[] fogInks=Inks("3a565c 5c7c80 86a4a2 b2c8c0")[0];
    readonly float[] fogOpen=new float[View.Width+16];
    /// <summary>The fog pulls back from the band that an arm will sweep, and two amber lines show its edges.</summary>
    void SweepWarning(float line,float progress)
    {
        for(int x=Arena.Left;x<=Arena.Right;x++){
            if((x/7)%3==2 && !Late(progress))continue;
            Box(x,(int)(line-DeepArms.Sweep),1,Late(progress)?2:1,Warning(progress));Box(x,(int)(line+DeepArms.Sweep),1,Late(progress)?2:1,Warning(progress));
        }
        for(int i=0;i<40;i++){
            // Curls of fog slide away from the band.
            float t=(clock*.9f+Speck(i,33))%1,x=Arena.Left+Speck(i,34)*(Arena.Right-Arena.Left),side=i%2==0?-1:1;
            float y=line+side*(DeepArms.Sweep-8+t*18);
            for(int k=0;k<10;k++)frame.Tint((int)x+k,(int)(y+2*MathF.Sin(k*.6f+i)),Canvas.Bits("c4dcd8"),Canvas.Weight(.5f*(1-t)*progress));
        }
    }
    static float SweepClear(int y,float line,float progress)=>Math.Clamp((DeepArms.Sweep+7-MathF.Abs(y-line))/7,0,1)*MathF.Min(1,progress*1.5f);

    /// <summary>His face. The place is the point between his eyes.</summary>
    void NerathFace(V at,int mode)
    {
        bool still=mode is Bestiary.OnYou or Bestiary.OnLeft or Bestiary.OnRight or Bestiary.Lost;
        frame.BlendRect(Model("Nerath Face",new(still?0:(int)(clock*3.2f)&7,mode),1).Body,new(0,0,Bestiary.FaceWide,Bestiary.FaceHigh),new((int)at.X-Bestiary.FaceWide/2,(int)at.Y-Bestiary.FaceFoot));
    }
    /// <summary>The held breath: colour leaves the room, and his look lies on whoever is in it.</summary>
    /// <param name="amount">0 to 1 as it starts.</param>
    void HeldBreath(V face,V you,float amount)
    {
        frame.Wash(Canvas.Ink("0a1a20"),.30f*amount);
        foreach(int d in new[]{-1,1}){
            var eye=face+new V(d*41,5);
            var way=you+new V(0,-14)-eye;
            float length=way.Length();
            way/=length;
            var side=new V(-way.Y,way.X);
            uint gaze=Canvas.Bits("ffe9a0");
            for(float t=12;t<length;t+=.8f){
                float half=6+t*.075f;
                int fade=Canvas.Weight((.24f-.12f*t/length)*amount);
                for(float k=-half;k<=half;k+=.9f){
                    var p=eye+way*t+side*k;
                    int x=(int)p.X,y=(int)p.Y;
                    if(((x&1)*2+(y&1)*3&3)*.25f<.55f-.3f*MathF.Abs(k)/half)frame.Tint(x,y,gaze,fade);
                }
            }
            frame.Glow((int)eye.X,(int)eye.Y,52,34,Canvas.Ink("ffd878"),.75f*amount);
        }
        // A pale ring closes round your feet. It does not move while you do not.
        for(int i=0;i<64;i++){float a=i*MathF.Tau/64;if(i%8<6)Box((int)(you.X+17*MathF.Cos(a)),(int)(you.Y+1+7*MathF.Sin(a)),1,1,"fff0b0");}
    }
    /// <summary>Ink on the floor. Before it lands, only its edge shows.</summary>
    /// <param name="progress">0 to 1 is the warning. 1 to 2 it lies there and thins out.</param>
    void DeepInk(V at,float reach,float progress)
    {
        if(progress<1){
            for(int i=0;i<110;i++){float a=i*MathF.Tau/110;if(i%9<6||Late(progress))Box((int)(at.X+reach*MathF.Cos(a)),(int)(at.Y+reach*.7f*MathF.Sin(a)),2,Late(progress)?2:1,Warning(progress));}
            return;
        }
        float age=progress-1;
        int r=(int)reach+8;
        uint rim=Canvas.Bits("1c1430"),bright=Canvas.Bits("5a4a8a"),sheen=Canvas.Bits("30265a"),black=Canvas.Bits("04030a"),ink=Canvas.Bits("0c0a1a");
        for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++){
            float a=MathF.Atan2(y/.7f,x),d=MathF.Sqrt(x*x+y*y/.49f);
            float lobe=reach*(1+.10f*MathF.Sin(a*5+at.X)+.07f*MathF.Sin(a*9+clock*1.2f)+.05f*MathF.Sin(a*14-clock));
            if(d>lobe)continue;
            float grain=((x&1)*2+(y&1)*3&3)*.25f,edge=lobe-d;
            if(grain<age-.35f+.5f*(1-edge/reach)*age)continue;
            float shine=MathF.Sin(x*.23f+MathF.Sin(y*.31f+clock)*1.6f)+MathF.Sin(y*.41f-x*.1f+clock*.7f);
            int u=(int)at.X+x,v=(int)at.Y+y;
            frame.FillRect(u,v,1,1,edge<1.4f?rim:shine>1.55f?bright:shine>1.2f?sheen:shine<-1.3f?black:ink);
        }
        for(int i=0;i<16;i++){float a=i*2.4f,d=reach*(1.05f+Speck(i,5)*.4f);if(age<.6f)Knob((int)(at.X+d*MathF.Cos(a)),(int)(at.Y+d*.7f*MathF.Sin(a)),1+i%3);}
        void Knob(int x,int y,int s){Box(x,y,s+1,s,"0c0a1a");Box(x,y,1,1,"30265a");}
    }
    /// <summary>The ground that the beak will bite.</summary>
    void BeakWarning(V at,float progress)
    {
        for(int i=0;i<150;i++){
            float a=i*MathF.Tau/150;
            if(i%10>6 && !Late(progress))continue;
            Box((int)(at.X+DeepArms.Beak*MathF.Cos(a)),(int)(at.Y+DeepArms.Beak*.8f*MathF.Sin(a)),2,2,Warning(progress));
        }
        frame.Contact((int)at.X,(int)at.Y,(int)(DeepArms.Beak*progress),(int)(DeepArms.Beak*.8f*progress),.5f);
    }
}
