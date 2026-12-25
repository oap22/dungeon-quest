using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

// What the bosses of the hidden dungeons share on the screen: baked bodies, painted rooms, marked ground and shouts.
public partial class Room
{
    readonly Dictionary<string,(Image Body,int Crown)> sculpts=new();
    string sculptRoom="";
    Canvas bossHall;
    /// <summary>A body modelled from clay. The key names the pose, and each pose is baked once.</summary>
    (Image Body,int Crown) Sculpt(string key,int width,int height,int foot,int side,Action<Clay> build)
    {
        key+=side;
        if(sculpts.TryGetValue(key,out var made))return made;
        var clay=new Clay(width,height,foot,side);
        build(clay);
        return sculpts[key]=(clay.Bake(),clay.Crown);
    }
    /// <summary>Stand a baked body on the ground with its shadow.</summary>
    void Plant((Image Body,int Crown) model,int foot,float x,float y,int girth,bool hurt=false,float lift=0,float shadow=.5f)
    {
        var body=Canvas.Read(model.Body);
        int w=body.Width,h=body.Height,px=(int)MathF.Round(x),py=(int)MathF.Round(y);
        var cell=new Rect2I(0,0,w,h);
        var at=new Vector2I(px-w/2,py-foot-(int)lift);
        if(lift<1)frame.Cast(model.Body,cell,at,foot,.34f,shadow);
        frame.Contact(px,py,girth,Math.Max(3,girth/4),.5f);
        if(hurt)frame.BlendRect(Flash(model.Body),cell,at);
        else frame.BlendRect(body,cell,at);
    }
    /// <summary>Where a wounded boss is drawn: it holds on the blade, then it catches up.</summary>
    V Shaken(Foe foe)
    {
        if(foe.Flash<=0)return foe.Enemy;
        var away=foe.Enemy-visit.Feet;
        return foe.Enemy-V.Normalize(away+new V(.01f,0))*3*Math.Clamp((foe.Flash-.04f)/.12f,0,1);
    }

    partial void ThirdBoutHall(Bout bout,Brush brush);
    partial void ThirdBout(Bout bout);
    partial void FourthBout(Bout bout);
    partial void FifthBout(Bout bout);
    void DrawBout(Bout bout)
    {
        string room=visit.Progress.Area;
        if(sculptRoom!=room){sculpts.Clear();bossHall=null;sculptRoom=room;}
        if(bossHall==null){
            bossHall=new Canvas();
            if(bout is RatKing)ThroneRoom(new(bossHall));
            else if(bout is SirVeyron)MasteryHall(new(bossHall));
            else if(bout is Rosethorn)BriarCourt(new(bossHall));
            else if(bout is IronColossus)SunForge(new(bossHall));
            else if(bout is SilasBlackwake)DrownedDeck(new(bossHall));
            else if(bout is Astraea)StarLoft(new(bossHall));
            else if(bout is Khepra)KingsDen(new(bossHall));
            else ThirdBoutHall(bout,new(bossHall));
        }
        frame.Blend(bossHall);
        DrawWindows();
        switch(bout){
            case RatKing king:DrawRatKing(king);break;
            case SirVeyron veyron:DrawVeyron(veyron);break;
            case Rosethorn queen:DrawRosethorn(queen);break;
            case IronColossus machine:DrawColossus(machine);break;
            case SilasBlackwake captain:DrawSilas(captain);break;
            case Astraea weaver:DrawAstraea(weaver);break;
            case Khepra old:DrawKhepra(old);break;
            default:ThirdBout(bout);FourthBout(bout);FifthBout(bout);break;
        }
        if(!bout.Beaten)BossBar(bout.Life/bout.FullLife,bout.Open?"f6ce60":"c34257",bout.Body.Flash>0);
        if(!bout.Beaten && bout.Body.Flash>0)nearer.Add(()=>Burst((int)bout.At.X,(int)bout.At.Y-30,bout.Body.Flash/.16f,bout.Body.HeavyHit));
    }

    /// <summary>A short line over the head of the one who shouts it. The fight goes on.</summary>
    void Shouted(Bout bout,float x,float y)
    {
        if(bout.Cry=="" || bout.CryAge>bout.CryFor)return;
        // The letters come fast, so that the words are read before the blow.
        string text=bout.Cry[..Math.Min(bout.Cry.Length,1+(int)(bout.CryAge*60))];
        int wide=Width(bout.Cry)+14;
        int left=Math.Clamp((int)x-wide/2,View.Left+4,View.Right-wide-4),top=Math.Max(View.Top+4,(int)y-20);
        // The hearts and the name of the room stay free.
        if(left<View.Left+80 || left+wide>View.Right-140)top=Math.Max(top,View.Top+24);
        int rise=(int)(3*Math.Max(0,1-bout.CryAge*8)),tip=Math.Clamp((int)x,left+8,left+wide-9);
        top+=rise;
        nearer.Add(()=>{
            Box(left+1,top-1,wide-2,19,"1a1220");Box(left-1,top+1,wide+2,15,"1a1220");
            Box(left+1,top,wide-2,17,"f6e7c4");Box(left,top+1,wide,15,"f6e7c4");
            Box(left+2,top+15,wide-4,1,"cda878");Box(left+2,top+1,wide-4,1,"fffbe8");
            for(int i=0;i<5;i++){Box(tip-4+i,top+17+i,9-2*i,1,"1a1220");if(i<4)Box(tip-3+i,top+16+i,7-2*i,1,"f6e7c4");}
            Label(text,left+7,top+4,"dark");
        });
    }

    static string Edge(Danger blow)=>blow.Progress>.76f && (int)(blow.Left*24)%2==0?"fff6d0":"ffb754";
    /// <summary>Colour the exact ground of a blow. The fill grows until it lands.</summary>
    void MarkGround(Danger blow,string ink="ffa53c",int roof=Arena.Top-2)
    {
        if(blow.Landed)return;
        uint hue=Canvas.Bits(ink),edge=Canvas.Bits(Edge(blow));
        float p=blow.Progress;
        int near=(int)(.36f*256),even=(int)(.24f*256),spot=(int)(.16f*256),thin=(int)(.07f*256),step=(int)(clock*14);
        var pixels=frame.Pixels;
        foreach(var (at,x,y,far) in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(GroundOf(blow,roof).Dots)){
            // The rim has no distance.
            if(float.IsNaN(far)){if((x+y+step)%6<4 || p>.76f)pixels[at]=edge;continue;}
            // A woven fill keeps the floor in view.
            pixels[at]=Canvas.Mix(pixels[at],hue,far<p?(x+y)%2==0?near:even:(x+y)%4==0?spot:thin);
        }
    }
    /// <summary>The pixels that one blow covers. The shape stays while the warning runs, so it is worked out once.</summary>
    sealed class Ground
    {
        internal (Danger.Form,V,V,float Size,float Hollow,float Angle,float Half,int Roof) Shape;
        internal long Used;
        internal readonly List<(int At,short X,short Y,float Far)> Dots=new();
    }
    readonly Ground[] grounds=new Ground[24];
    long groundTurn;
    bool[] groundHeld=System.Array.Empty<bool>();
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    Ground GroundOf(Danger blow,int roof)
    {
        var shape=(blow.Shape,blow.At,blow.To,blow.Size,blow.Hollow,blow.Angle,blow.Half,roof);
        var old=grounds[0]??=new();
        groundTurn++;
        for(int i=0;i<grounds.Length;i++){
            var one=grounds[i]??=new();
            if(one.Used>0 && one.Shape==shape){one.Used=groundTurn;return one;}
            if(one.Used<old.Used)old=one;
        }
        old.Used=groundTurn;old.Shape=shape;old.Dots.Clear();
        bool lane=blow.Shape==Danger.Form.Lane;
        float left=Math.Min(blow.At.X,lane?blow.To.X:blow.At.X)-blow.Size-2,right=Math.Max(blow.At.X,lane?blow.To.X:blow.At.X)+blow.Size+2;
        float top=Math.Min(blow.At.Y,lane?blow.To.Y:blow.At.Y)-blow.Size-2,foot=Math.Max(blow.At.Y,lane?blow.To.Y:blow.At.Y)+blow.Size+2;
        var way=blow.To-blow.At;
        float length=Math.Max(1,way.Length());
        int x0=(int)Math.Max(left,Arena.Left-4),x1=(int)MathF.Floor(Math.Min(right,Arena.Right+4)),y0=(int)Math.Max(top,roof),y1=(int)MathF.Floor(Math.Min(foot,Arena.Bottom+3));
        if(x1<x0||y1<y0)return old;
        // One more row and column on each side, for the rim.
        int wide=x1-x0+3,high=y1-y0+3;
        if(groundHeld.Length<wide*high)groundHeld=new bool[wide*high];
        var held=groundHeld;
        for(int j=0;j<high;j++)for(int i=0;i<wide;i++)held[j*wide+i]=blow.Holds(new(x0-1+i,y0-1+j));
        for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
            int k=(y-y0+1)*wide+x-x0+1;
            if(!held[k]||!frame.Has(x,y))continue;
            bool rim=!held[k-1]||!held[k+1]||!held[k-wide]||!held[k+wide];
            var at=new V(x,y);
            float far=rim?float.NaN:lane?V.Dot(at-blow.At,way)/(length*length):V.Distance(at,blow.At)/blow.Size;
            old.Dots.Add(((y+frame.OffsetY)*frame.Width+x+frame.OffsetX,(short)x,(short)y,far));
        }
        return old;
    }
    /// <summary>Lay one link after another along a hanging curve, from a to b.</summary>
    void Chain((Image Body,int Crown) link,int foot,V a,V b,float sag,int count,Func<float,V> bend=null)
    {
        for(int i=0;i<count;i++){
            float t=count<2?0:i/(count-1f);
            var p=V.Lerp(a,b,t)+new V(0,4*t*(1-t)*sag)+(bend?.Invoke(t) ?? default);
            Lay(link,foot,(int)MathF.Round(p.X),(int)MathF.Round(p.Y));
        }
    }
    void Lay((Image Body,int Crown) model,int foot,int x,int y,bool hurt=false)
    {
        var body=Canvas.Read(hurt?Flash(model.Body):model.Body);
        frame.BlendRect(body,new(0,0,body.Width,body.Height),new(x-body.Width/2,y-foot));
    }
    void Streak(float x,float y,float u,float v,int size,string hex)=>Stroke((int)MathF.Round(x),(int)MathF.Round(y),(int)MathF.Round(u),(int)MathF.Round(v),size,hex);
    /// <summary>Stars that turn over a dizzy head.</summary>
    void Stars(float x,float y,float wide=15)
    {
        for(int i=0;i<5;i++){
            float turn=clock*4.6f+i*MathF.Tau/5;
            int a=(int)(x+wide*MathF.Cos(turn)),b=(int)(y+wide*.3f*MathF.Sin(turn));
            Box(a-2,b,5,1,"7a4526");Box(a,b-2,1,5,"7a4526");Box(a-1,b,3,1,"ffe482");Box(a,b-1,1,3,"fffbe0");
        }
    }
}

/// <summary>A small set of brushes for painted rooms.</summary>
internal sealed class Brush(Canvas sheet)
{
    internal readonly Canvas Sheet=sheet;
    internal void Box(int x,int y,int w,int h,string hex)=>Sheet.FillRect(x,y,w,h,Canvas.Bits(hex));
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal void Oval(float x,float y,float w,float h,string hex)
    {
        for(int j=(int)-h;j<=h;j++){
            int r=(int)(w*MathF.Sqrt(Math.Max(0,1-j*j/(h*h))));
            Box((int)x-r,(int)y+j,2*r+1,1,hex);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal void Line(float x,float y,float u,float v,int size,string hex)
    {
        int steps=Math.Max(1,(int)Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=steps;i++)Box((int)MathF.Round(x+(u-x)*i/steps)-size/2,(int)MathF.Round(y+(v-y)*i/steps)-size/2,size,size,hex);
    }
    /// <summary>Lay a clay model into the room with its shadow.</summary>
    internal void Set(int x,int y,int width,int height,Action<Clay> build,int girth=0)
    {
        var clay=new Clay(width,height,height-8);
        build(clay);
        if(girth>0)for(int j=-girth/3-1;j<=girth/3+1;j++)for(int i=-girth;i<=girth+6;i++)
            if((i-3)*(i-3)/(float)(girth*girth)+j*j/(girth*girth/9f+1)<=1 && Sheet.GetPixel(x+i,y+j).A==0)Sheet.SetPixel(x+i,y+j,new Color(.05f,.05f,.13f,.5f));
        Sheet.BlendRect(clay.Bake(),new(0,0,width,height),new(x-width/2,y-height+8));
    }
    /// <summary>A hole into a sky that does not belong here.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal void Sky(Func<int,int,bool> inside,int left,int top,int right,int foot,int seed,string deep="070612",string haze="2a1f4e")
    {
        var random=new Random(seed);
        for(int y=top;y<=foot;y++)for(int x=left;x<=right;x++){
            if(!inside(x,y))continue;
            // Two soft bands of far light run across it.
            float band=MathF.Sin(x*.045f+y*.09f+seed)+.6f*MathF.Sin(x*.11f-y*.05f+seed*2);
            int dither=((x&1)*2+(y&1)*3)&3;
            float mix=MathF.Floor(Math.Clamp(band*.4f+.1f,0,1)*4+dither*.25f)/4;
            Sheet.SetPixel(x,y,Canvas.Ink(deep).Lerp(Canvas.Ink(haze),Math.Clamp(mix,0,1)*.8f));
            int roll=random.Next(190);
            if(roll<4)Sheet.SetPixel(x,y,Canvas.Ink(roll==0?"fff6dc":roll==1?"9fb4e8":"5a5c92"));
        }
    }
}
