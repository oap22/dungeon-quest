using Godot;
using System;
using V=System.Numerics.Vector2;

// Short moments of the Chapter III creatures that are more than one pose.
public partial class Room
{
    /// <summary>A door that nobody saw before, and what unfolds out of it.</summary>
    void TallDoor(global::Doorway tall,int x,int y,int way)
    {
        // It is too tall and too thin. At the end the stone closes behind the one who came out.
        int high=(int)(96*Math.Clamp(tall.Awake*4+.3f,0,1)),step=Math.Clamp((int)((tall.Awake-(global::Doorway.Unfolds-.3f))*10+1),0,3),half=13-step*3;
        if(high>8)frame.CastBlock(x-half,y,half*2,2,high/8,.30f);
        Box(x-half,y-high,half*2,high,"0b070d");
        // One tone of depth: the side and the ceiling of the passage, and a little floor.
        Box(x-half+3,y-high,Math.Min(3,half),high,"1a0f16");Box(x-half+3,y-high,half*2-6,Math.Min(high,4),"1a0f16");
        for(int j=0;j<Math.Min(high,5);j++)Box(x-half+3+j/2,y-1-j,Math.Max(0,half*2-6-j),1,"2c1a1e");
        // Narrow jambs, lit on the left and in shade on the right. The joints do not meet.
        string[] lit={"c0896a","94604a","5e3832"},dark={"7c4c3e","5e3832","3a2026"};
        for(int k=0;k<3;k++){Box(x-half+k,y-high,1,high,lit[k]);Box(x+half-3+k,y-high,1,high,dark[k]);}
        for(int j=17;j<high-4;j+=19){Box(x-half,y-j,3,1,"3a2026");Box(x-half,y-j+1,2,1,"d8a884");Box(x+half-3,y-j-7,3,1,"2a161c");Box(x+half-3,y-j-6,2,1,"94604a");}
        // The lintel lies over both, and its shadow falls into the opening.
        Box(x-half-2,y-high-4,half*2+4,1,"d8a884");Box(x-half-2,y-high-3,half*2+4,2,"94604a");Box(x+half,y-high-3,2,2,"5e3832");Box(x-half-2,y-high-1,half*2+4,1,"3a2026");
        if(high>12)Box(x-half+3,y-high,half*2-6,1,"050308");
        Box(x-half-1,y-1,half*2+2,1,"b07a5e");Box(x-half-1,y,half*2+2,1,"4a2a2c");
        if(tall.Awake<0)return;
        var kind=Bestiary.All[tall.Art];
        // First only a hand. Then it stands up in three moves.
        if(step>0)Pedestal(tall.Art,new(0,5-step),way,x,y);
        else frame.BlendRect(Model(tall.Art,HordePose(tall),way).Body,new(0,0,kind.Width,kind.Height),new(x-kind.Width/2+way*9,y-kind.Foot));
    }
    /// <summary>The Ice Mender lets go of its block. The block turns in the air, and its shadow runs ahead on the ground.</summary>
    void ThrowIce(Mender troll,int way)
    {
        float fly=troll.Striking?1:troll.Warning?Math.Max(0,(troll.Ready-.6f)/.4f):0;
        var pose=HordePose(troll);
        // From here on the hands are empty. They stay up beside the block until it is on its way, then push after it.
        if(fly>0)pose=new(fly<.25f?10:fly<.6f?11:12,Bestiary.Threw);
        else if(pose.Hit>0)pose=pose with {Rank=Bestiary.Threw};
        Beast(troll.Art,troll.Body,pose,way);
        if(fly<=0)return;
        V ground=V.Lerp(troll.Body.Enemy,troll.Target,fly);
        float lift=MathF.Sin(fly*MathF.PI)*34+62*(1-fly)+8*fly;
        int x=(int)ground.X-cx,y=(int)ground.Y-cy,size=Math.Max(6,13-(int)(lift/9));
        frame.Contact(x+(int)(lift*.25f),y+(int)(lift*.1f),size,size/3,Math.Max(.2f,.46f-lift*.003f));
        // The middle of the drawing is 14 above its foot.
        var kind=Bestiary.All["Thrown Ice"];
        int turn=troll.Striking?0:(int)(fly*9)%3;
        frame.BlendRect(Model("Thrown Ice",new(turn),1).Body,new(0,0,kind.Width,kind.Height),new(x-kind.Width/2,(int)(y-lift+14)-kind.Foot));
    }
    /// <summary>Snow that something pushes up from below: a cracked mound in front, and a broken tail along the way it came.</summary>
    void SnowRidge(Tunneler deep)
    {
        // Sixteen ways are enough, so that each ridge is baked once.
        int turn=(int)MathF.Round(MathF.Atan2(deep.Aim.Y,deep.Aim.X)*16/MathF.Tau)&15;
        float a=turn*MathF.Tau/16,u=MathF.Cos(a),v=MathF.Sin(a);
        int x=(int)deep.Body.Enemy.X-cx,y=(int)deep.Body.Enemy.Y-cy;
        Lay(Sculpt("snow-ridge"+turn,96,96,48,1,c=>Bestiary.Ridge(c,u,v)),48,x,y);
        // Crumbs roll off the mound on both sides while it digs.
        for(int i=0;i<3;i++){
            float t=(clock*1.3f+i*.37f)%1,k=(i==1?-1:1)*(5+8*t),back=-3-i*3;
            int s=i==0?2:1,px=(int)(x+u*back-v*k),py=(int)(y+v*back+u*k*.6f-5*MathF.Sin(t*MathF.PI));
            Box(px,py,s,s,t<.7f?"ffffff":"abc5d9");Box(px,py+s,s,1,"6484aa");
        }
    }
    Image foamLand;
    bool[] foamBed;
    /// <summary>The bare bed of the sea in a coast district. Raised roads, docks, roofs, boats and rocks are not part of it.</summary>
    bool[] SeaBed()
    {
        if(foamLand==landscape && foamBed!=null)return foamBed;
        foamLand=landscape;
        int w=landscape.GetWidth(),h=landscape.GetHeight();
        byte[] all=landscape.GetData();
        int step=all.Length/(w*h);
        // The tones of the ground itself, from FracturedLands.cs: damp sand, or water once the sea is back.
        var tones=Array.ConvertAll((visit.SeaStill?"0c2740 0f2e47 13374f 184459 215a68 3a8086":"2d2d37 403f44 565250 6c665d 857c6c a0947d").Split(' '),c=>Canvas.Ink(c));
        // How much of the ground lies around each pixel. A lone stone does not cut the foam, a roof does.
        var sum=new int[(w+1)*(h+1)];
        for(int y=0;y<h;y++)for(int x=0,line=0;x<w;x++){
            int at=(y*w+x)*step;
            foreach(var c in tones)if(Math.Abs(all[at]-c.R8)<7 && Math.Abs(all[at+1]-c.G8)<7 && Math.Abs(all[at+2]-c.B8)<7){line++;break;}
            sum[(y+1)*(w+1)+x+1]=sum[y*(w+1)+x+1]+line;
        }
        foamBed=new bool[w*h];
        const int near=4;
        for(int y=near;y<h-near;y++)for(int x=near;x<w-near;x++){
            int a=(y-near)*(w+1),b=(y+near+1)*(w+1);
            foamBed[y*w+x]=sum[b+x+near+1]-sum[a+x+near+1]-sum[b+x-near]+sum[a+x-near]>=60;
        }
        return foamBed;
    }
    /// <summary>The sea comes in and goes out with something's breath. It stays on the floor of a hall, and on the bed of the sea outside.</summary>
    void SeaFoam(float time)
    {
        float turn=time%ThirdFolk.Breath/ThirdFolk.Breath,full=.5f-.5f*MathF.Cos(turn*MathF.Tau),shift=(ThirdFolk.SeaComesIn(time)?1:-1)*(turn*2%1)*44;
        bool hall=visit.Chamber!=null;
        var bed=hall || landscape==null?null:SeaBed();
        int wide=bed==null?0:landscape.GetWidth(),tall=bed==null?0:landscape.GetHeight();
        Color light=Canvas.Ink("e6fff8"),shade=Canvas.Ink("6fb7b0");
        int left=hall?Arena.Left+2:View.Left,right=hall?Arena.Right-2:View.Right-1,top=hall?Arena.Top+6:View.Top,low=hall?Arena.Bottom-3:View.Bottom-1;
        // Five lengths of foam. The long ones are bright in the middle, and every line runs out thin.
        ReadOnlySpan<int> lengths=stackalloc int[]{46,18,31,11,24};
        for(int row=0;row<7;row++){
            int k=row*3,next=View.Left-110+row*31;
            while(next<View.Right+50){
                int length=lengths[k%5],gap=20+k*7%5*6;
                float strength=.6f+.4f*length/46f;
                for(int i=0;i<length;i++){
                    int at=next+i,end=Math.Min(i,length-1-i);
                    int x=(int)(at+shift+row*17),y=(int)(View.Top+row*44+20+4*MathF.Sin(at*.09f+row));
                    if(x<left || x>right || y<top || y>=low)continue;
                    if(bed!=null && ((uint)(x+cx)>=(uint)wide || (uint)(y+cy)>=(uint)tall || !bed[(y+cy)*wide+x+cx]))continue;
                    float fade=strength*(end<3?.45f:end<6?.75f:1);
                    frame.Tint(x,y,light,(.18f+.42f*full)*fade);
                    if(end>=4)frame.Tint(x,y+1,shade,(.12f+.36f*full)*fade);
                }
                next+=length+gap;k++;
            }
        }
    }
}

static partial class Bestiary
{
    /// <summary>The snow over a digger that moves along (u, v). (0,0) is the front of it.</summary>
    internal static void Ridge(Clay c,float u,float v)
    {
        // One long back, as high as it is wide. It gets thin towards the tail and falls apart there.
        for(int y=-46;y<=46;y++)for(int x=-46;x<=46;x++){
            float t=-(x*u+y*v),o=y*u-x*v;
            if(t<-2 || t>38)continue;
            float half=7.6f-t*.13f+1.1f*MathF.Sin(t*.55f+(o>0?1.7f:0))+.7f*MathF.Sin(t*1.3f+o*.2f),q=(o-1.6f*MathF.Sin(t*.21f))/half;
            if(MathF.Abs(q)>1 || t>21 && MathF.Sin(t*1.05f+.6f)+q*q*.5f>.78f)continue;
            // Lit from the upper left, with a blue foot on the other side.
            float l=(v*.50f-u*.86f)*q+.16f*MathF.Sin(t*.8f+o*.9f)+.14f;
            c.Dot(x,y-(MathF.Abs(q)<.5f?1:0),1,2,snowInk[l>.62f?4:l>.24f?3:l>-.18f?2:l>-.56f?1:0]);
        }
        // The mound in front is pushed up from below, in three lumps that touch.
        Lumps(c,snowInk,0,-1.5f,8.6f,5.4f,-v*7-u*3,u*5-v*3,5,3.6f,v*7-u*4,-u*5-v*4-1,4.6f,3.4f,u*6+v*3,v*5-u*3+1,3.4f,2.4f);
        // Its back has cracked open where it is highest.
        c.Line(-6,-4,-2,-2,"6484aa");c.Line(-2,-2,1,-4,"6484aa");c.Line(1,-4,5,-2,"86a5c4");c.Line(-2,-2,-1,1,"86a5c4");c.Line(-6,-3,-3,-1,"ffffff");c.Line(2,-3,5,-1,"ffffff");
        // Two flat plates of crust have slid off in front.
        c.Dot(u*11-2,v*8,4,2,"d5e6ef");c.Dot(u*11-2,v*8+2,4,1,"6484aa");c.Dot(u*9-v*6,v*8+u*4+1,3,1,"ffffff");c.Dot(u*9-v*6,v*8+u*4+2,3,1,"6484aa");
    }
}
