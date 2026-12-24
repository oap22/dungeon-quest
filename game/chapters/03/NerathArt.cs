using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

/// <summary>What one of Nerath's arms looks like.</summary>
enum ArmLook { Whole, Spent, Hurt, Pale }

// Nerath: a face over a grey chest, and six arms that hold the breath down.
public partial class Room
{
    static readonly string[][] armRamps={
        "08181e 143e42 22645f 3f8f7c 86c4a2".Split(' '),
        "1a2226 32504e 547a70 82a890 c4dcb4".Split(' '),
        "6a3c34 d08a68 ffd8a8 fff4d8 ffffff".Split(' '),
        "0a1418 122c30 1c4644 2c625a 4c8674".Split(' ')};
    readonly Color[][] armInks=new Color[armRamps.Length][];
    /// <summary>One arm along any line, from the shoulder to the tip.</summary>
    /// <param name="side">Which side of the line the suckers are on, 1 or -1.</param>
    /// <param name="thick">Half of its thickness at the shoulder.</param>
    void DeepArm(IReadOnlyList<V> points,int side,ArmLook look=ArmLook.Whole,float thick=20)
    {
        var line=Thin(points);
        int n=line.Count,wide=View.Width;
        if(n<2)return;
        var (run,size,way)=TraceBody(line,left=>thick*MathF.Min(1,.2f+.8f*MathF.Pow(left/330,.62f)));
        float total=run[n-1];
        var ink=armInks[(int)look]??=Array.ConvertAll(armRamps[(int)look],Canvas.Ink);
        Color night=Canvas.Ink("050d12"),pad=Canvas.Ink("f6e6b8"),mid=Canvas.Ink("cdb88a"),dim=Canvas.Ink("8a7860"),hole=Canvas.Ink("5a4a44"),glow=Canvas.Ink("5fb0a0");
        if(bodyY1>=0)Parallel.For(bodyY0,bodyY1+1,y=>{
            for(int x=bodyX0;x<=bodyX1;x++){
                int at=y*wide+x;
                if(bodyNear[at]>1)continue;
                int i=bodyAt[at];
                float px=x+View.Left-line[i].X,py=y+View.Top-line[i].Y,r=size[i];
                float along=px*way[i].X+py*way[i].Y,off=(px*-way[i].Y+py*way[i].X)*side,s=total-run[i]-along,q=off/r;
                float edge=r-MathF.Sqrt(px*px+py*py);
                if(edge<1.1f && r>2.4f){frame.SetPixel(x+View.Left,y+View.Top,night);continue;}
                float nx=-way[i].Y*q*side,ny=way[i].X*q*side,z=MathF.Sqrt(Math.Max(0,1-q*q));
                float l=nx*-.52f+ny*-.66f+z*.54f;
                float grain=((x&1)*2+(y&1)*3&3)*.25f;
                int tone=l>.80f?4:l>.52f?3:l>.16f?2:l>-.2f?1:0;
                // Blotches lie along the back. Fine rings run round the inner side.
                float spot=MathF.Sin(s*.11f+MathF.Sin(off*.3f)*1.7f)+MathF.Sin(s*.047f+off*.35f)+.6f*MathF.Sin(s*.31f-off*.22f);
                if(q<.25f && spot>1.45f && tone<4)tone++;else if(q<.3f && spot<-1.5f && tone>0)tone--;
                if(q>-.1f && q<.42f && s%6<1&&r>5)tone=Math.Max(0,tone-1);
                var paint=ink[tone];
                // Two rows of suckers, large on the shoulder and small at the tip.
                float gap=MathF.Max(4.2f,r*.68f);
                for(int k=0;k<2;k++){
                    float cell=MathF.Floor(s/gap+k*.5f)+.5f-k*.5f,ds=s-cell*gap,dq=(q-(k==0?.76f:.44f))*r;
                    float cup=MathF.Max(1.1f,gap*(k==0?.40f:.34f)),d=(ds*ds+dq*dq*(k==0?1.9f:1.35f))/(cup*cup);
                    if(r<4 && k==1)continue;
                    if(d<.16f && r>7)paint=hole;
                    else if(d<.62f)paint=(ds-dq*side*.3f>0?pad:mid);
                    else if(d<1.05f)paint=dim;
                    else if(d<1.5f && tone>1)paint=ink[1];
                    else continue;
                    if(look==ArmLook.Hurt)paint=ink[4];
                    break;
                }
                if(edge<2.4f && l<-.25f && grain>.4f && look!=ArmLook.Pale)paint=paint.Lerp(glow,.3f);
                frame.SetPixel(x+View.Left,y+View.Top,paint);
            }
        });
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
    /// <param name="others">Places of the same attack. All of them share one outline.</param>
    void PressWarning(V at,float progress,V[] others=null)
    {
        const float r=DeepArms.Press;
        for(int y=-(int)r;y<=r;y++)for(int x=-(int)r;x<=r;x++){
            float d=MathF.Sqrt(x*x+y*y);
            if(d<r*progress && ((x&1)*2+(y&1)*3&3)*.25f<.55f)frame.Tint((int)at.X+x,(int)at.Y+y,Canvas.Ink("06121a"),.34f);
        }
        for(int i=0;i<150;i++){
            float a=i*MathF.Tau/150;
            if(i%10>6 && !Late(progress))continue;
            if(others!=null && Array.Exists(others,o=>o!=at && V.Distance(o,at+r*new V(MathF.Cos(a),MathF.Sin(a)))<r-1))continue;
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
    void GreyChest(float breath,bool held)
    {
        float wide=DeepArms.ChestWide-5+9*breath,high=DeepArms.ChestHigh-3+6*breath,swell=6+12*breath;
        float cx=DeepArms.Chest.X,cy=DeepArms.Chest.Y;
        Color night=Canvas.Ink("0a1014");
        var ink=Array.ConvertAll(new[]{"1e2528","343d3f","4f5a5b","707b79","97a19a","c2c8bc"},Canvas.Ink);
        Color vein=Canvas.Ink(held?"5a2c3c":"4a4650"),rib=Canvas.Ink("262e31");
        // Broken paving leans on it all the way round.
        for(int i=0;i<34;i++){
            float a=i*MathF.Tau/34+.12f*MathF.Sin(i*7),h=Speck(i,61),u=MathF.Cos(a),v=MathF.Sin(a);
            float x=cx+u*(wide+1+h*5),y=cy+v*(high+2+h*3),size=8+h*8,tip=(3+4*breath)*(v<0?.5f:1);
            // Each piece tips up on its inner edge as the chest fills.
            V one=new(x-size,y+u*tip*1.2f-tip*.3f),two=new(x+size*.9f,y-u*tip*1.2f-tip*.3f);
            int deep=(int)(6+h*4+tip*.6f);
            for(float k=0;k<=1;k+=.5f/size){
                var p=one+(two-one)*k;
                int cut=(int)(2*MathF.Abs(k-.5f)*(2+h*2));
                for(int j=cut;j<deep;j++)Box((int)p.X,(int)p.Y+j,1,1,j==cut?"90aaa4":j<deep*.5f?"54716f":j<deep-1?"26393f":"0a1418");
            }
        }
        int x0=(int)(cx-wide)-1,x1=(int)(cx+wide)+1,y0=(int)(cy-high-swell)-1,y1=(int)(cy+high)+1;
        Parallel.For(y0,y1+1,y=>{
            for(int x=x0;x<=x1;x++){
                float u=(x-cx)/wide;
                if(MathF.Abs(u)>=1)continue;
                // The far edge rises with the breath. The near edge stays on the floor.
                float round=MathF.Sqrt(1-u*u),top=cy-round*high-swell*MathF.Pow(round,.7f),low=cy+round*high;
                if(y<top||y>low)continue;
                float v=(y-top)/MathF.Max(1,low-top)*2-1;
                if(MathF.Min(y-top,low-y)<1.2f||1-MathF.Abs(u)<.008f){frame.SetPixel(x,y,night);continue;}
                float nx=u*.88f,ny=v*.74f,nz=MathF.Sqrt(MathF.Max(.02f,1-nx*nx-ny*ny));
                float l=nx*-.46f+ny*-.42f+nz*.68f,side=MathF.Abs(u);
                // It lies on its back with the head away from the door. Ribs leave the breastbone, bend down and go under.
                float low1=MathF.Sqrt(side),bow=(v+1.05f)*3.1f+low1*.4f-side*side*3.6f-breath*.10f,frac=bow-MathF.Floor(bow);
                float cage=Math.Clamp((side-.075f)*14,0,1)*Math.Clamp((.95f-side)*12,0,1);
                // Under the last rib the belly falls in.
                float belly=Math.Clamp((v-.58f+side*.75f)*7,0,1)*Math.Clamp((.62f-side)*6,0,1);
                cage*=1-belly;
                float bone=frac<.10f?-.46f:frac<.22f?-.24f:frac<.36f?.02f:frac<.62f?.17f:frac<.8f?.07f:-.10f;
                l+=bone*cage*(1.4f-.3f*breath);
                l-=belly*(.30f-.18f*breath)*(v<.8f?1:.5f);
                // The breastbone is a long flat plate with a dent below it. Two collarbones end at the top.
                float plate=1-cage;
                if(side<.10f && belly<.5f)l+=side<.012f?-.05f:(u<0?.10f:.02f)+(MathF.Abs(side-.072f)<.016f?-.20f:0);
                float collar=v+.80f-side*.36f;
                if(side is >.06f and <.62f)l+=MathF.Abs(collar)<.06f?.26f:collar is >.05f and <.17f?-.34f:0;
                float grain=((x&1)*2+(y&1)*3&3)*.25f;
                float skin=MathF.Sin(x*.19f+MathF.Sin(y*.27f)*2)+MathF.Sin(y*.33f+MathF.Sin(x*.09f)*2.4f);
                l+=skin*.035f+(grain-.375f)*.13f;
                int tone=l>.86f?5:l>.68f?4:l>.46f?3:l>.22f?2:l>-.04f?1:0;
                var paint=ink[tone];
                if(cage>.7f && frac<.05f)paint=rib;
                // Thin branching vessels under the skin.
                float path=MathF.Sin(u*9+MathF.Sin(v*3.1f+u*5)*1.3f)*.5f-v*.9f+.1f*MathF.Sin(u*31);
                float line=MathF.Abs(path-MathF.Round(path*1.4f)/1.4f);
                if(line<(held?.03f:.013f) && side is >.1f and <.93f)paint=paint.Lerp(vein,held?.85f:.5f);
                frame.SetPixel(x,y,paint);
            }
        });
        // The skin has marks where the arms have pressed for a very long time.
        foreach(var rest in DeepArms.Rests)for(int i=0;i<26;i++){float a=i*MathF.Tau/26;int x=(int)(rest.X+17*MathF.Cos(a)),y=(int)(rest.Y-swell*.5f+6*MathF.Sin(a));frame.Tint(x,y,Canvas.Ink("3a2c38"),.35f);}
    }
    /// <summary>Mist at the edge of the chest. It is drawn in on a breath in, and blown out on a breath out.</summary>
    /// <param name="flow">1 is out, -1 is in, 0 is held.</param>
    void ChestAir(float flow)
    {
        if(flow==0)return;
        for(int i=0;i<120;i++){
            float h=Speck(i,71),t=(clock*(.45f+h*.25f)+Speck(i,72))%1;
            if(flow<0)t=1-t;
            float a=i*2.4f,u=MathF.Cos(a),v=MathF.Sin(a),far=1.02f+t*.62f;
            float x=DeepArms.Chest.X+u*DeepArms.ChestWide*far+4*MathF.Sin(t*6+i),y=DeepArms.Chest.Y+v*DeepArms.ChestHigh*(1+t*1.0f)-t*14*MathF.Abs(flow);
            int w=(int)(3+t*9);
            float fade=MathF.Abs(flow)*(.42f-.34f*t);
            for(int k=0;k<w;k++)frame.Tint((int)x+(int)(k*u),(int)y+(k&1),Canvas.Ink("c4dcd8"),fade);
            for(int k=0;k<w*.6f;k++)frame.Tint((int)x+2+(int)(k*u),(int)y-2,Canvas.Ink("e4f2ec"),fade*.8f);
        }
    }

    float[] fogNoise;
    const int fogWide=256,fogHigh=128;
    // A cloud that joins at its edges, so it can roll for ever.
    float[] Fog()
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
        return fogNoise=made;
    }
    /// <summary>Fog over the room.</summary>
    /// <param name="level">How thick it is near the floor, from 0 to 1.</param>
    /// <param name="bank">The fog is much thicker above this height on the screen. The face hides there.</param>
    /// <param name="clear">How much each place is blown clear, from 0 to 1.</param>
    /// <param name="still">The air has stopped.</param>
    void DeepFog(float level,float bank,Func<int,int,float> clear=null,bool still=false)
    {
        var noise=Fog();
        float t=still?0:clock;
        int a=(int)(t*11)%fogWide,b=fogWide-1-(int)(t*7)%fogWide;
        Color[] inks={Canvas.Ink("3a565c"),Canvas.Ink("5c7c80"),Canvas.Ink("86a4a2"),Canvas.Ink("b2c8c0")};
        Parallel.For(View.Top,View.Bottom,y=>{
            float wall=Math.Clamp((bank-y)/46f+.5f,0,1);
            wall*=wall*(3-2*wall);
            int row1=(y+View.Height)%fogHigh*fogWide,row2=(y*2+View.Height+37)%fogHigh*fogWide;
            for(int x=View.Left;x<View.Right;x++){
                float n=noise[row1+(x+a+View.Width)%fogWide]*.62f+noise[row2+(x+b+View.Width)%fogWide]*.38f;
                float d=level*(n*2.6f-.72f)+wall*(.62f+n*.75f);
                if(clear!=null)d*=1-clear(x,y);
                if(d<=.08f)continue;
                float grain=((x&1)*2+(y&1)*3&3)*.055f;
                int step=(int)((d+grain)*5);
                if(step<=0)continue;
                frame.Tint(x,y,inks[Math.Clamp((int)((n*1.9f-.42f+grain)*4),0,3)],MathF.Min(.94f,step*.17f));
            }
        });
    }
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
            for(int k=0;k<10;k++)frame.Tint((int)x+k,(int)(y+2*MathF.Sin(k*.6f+i)),Canvas.Ink("c4dcd8"),.5f*(1-t)*progress);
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
            for(float t=12;t<length;t+=.8f){
                float half=6+t*.075f,fade=(.24f-.12f*t/length)*amount;
                for(float k=-half;k<=half;k+=.9f){
                    var p=eye+way*t+side*k;
                    int x=(int)p.X,y=(int)p.Y;
                    if(((x&1)*2+(y&1)*3&3)*.25f<.55f-.3f*MathF.Abs(k)/half)frame.Tint(x,y,Canvas.Ink("ffe9a0"),fade);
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
        for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++){
            float a=MathF.Atan2(y/.7f,x),d=MathF.Sqrt(x*x+y*y/.49f);
            float lobe=reach*(1+.10f*MathF.Sin(a*5+at.X)+.07f*MathF.Sin(a*9+clock*1.2f)+.05f*MathF.Sin(a*14-clock));
            if(d>lobe)continue;
            float grain=((x&1)*2+(y&1)*3&3)*.25f,edge=lobe-d;
            if(grain<age-.35f+.5f*(1-edge/reach)*age)continue;
            float shine=MathF.Sin(x*.23f+MathF.Sin(y*.31f+clock)*1.6f)+MathF.Sin(y*.41f-x*.1f+clock*.7f);
            int u=(int)at.X+x,v=(int)at.Y+y;
            if(edge<1.4f)frame.SetPixel(u,v,Canvas.Ink("1c1430"));
            else frame.SetPixel(u,v,Canvas.Ink(shine>1.55f?"5a4a8a":shine>1.2f?"30265a":shine<-1.3f?"04030a":"0c0a1a"));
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
