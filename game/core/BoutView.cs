using Godot;
using System;
using System.Numerics;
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
    readonly Molds<string> sculptMolds=new();
    readonly HashSet<string> held=new();
    /// <summary>A body that goes round in eight beats. While one beat shows, a second thread models the next one.</summary>
    /// <param name="build">Works away from this thread, so it may only use values that never change.</param>
    (Image Body,int Crown) Sculpt(string key,int beat,int width,int height,int foot,int side,Action<Clay,int> build)
    {
        string Name(int turn)=>$"{key}/{turn}/{side}";
        string name=Name(beat);
        if(sculpts.TryGetValue(name,out var made)){
            // A pose that holds for two frames will go on to its next beat.
            int next=beat+1&7;
            if(held.Add(name) && Name(next) is var then && !sculpts.ContainsKey(then))sculptMolds.Soon(then,()=>Model(next));
            return made;
        }
        if(!sculptMolds.Take(name,out made)){
            var clay=Model(beat);
            made=(clay.Bake(),clay.Crown);
        }
        return sculpts[name]=made;
        Clay Model(int turn)
        {
            var clay=new Clay(width,height,foot,side);
            build(clay,turn);
            return clay;
        }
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
        if(sculptRoom!=room){sculpts.Clear();sculptMolds.Clear();held.Clear();bossHall=null;sculptRoom=room;}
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
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
        for(int j=0;j<high;j++)HeldRow(blow,x0-1,y0-1+j,held.AsSpan(j*wide,wide));
        // The canvas can be smaller than the hall.
        x0=Math.Max(x0,-frame.OffsetX);x1=Math.Min(x1,frame.Width-1-frame.OffsetX);
        int left0=(int)Math.Max(left,Arena.Left-4)-1,top0=y0-1,count=0;
        if(x1<x0)return old;
        old.Dots.EnsureCapacity(System.MemoryExtensions.Count(held.AsSpan(0,wide*high),true));
        System.Runtime.InteropServices.CollectionsMarshal.SetCount(old.Dots,old.Dots.Capacity);
        var dots=System.Runtime.InteropServices.CollectionsMarshal.AsSpan(old.Dots);
        V middle=blow.At;float size=blow.Size,square=length*length;
        for(int y=y0;y<=y1;y++){
            if((uint)(y+frame.OffsetY)>=(uint)frame.Height)continue;
            int row=(y-top0)*wide-left0,start=(y+frame.OffsetY)*frame.Width+frame.OffsetX;
            for(int x=x0;x<=x1;x++){
                int k=row+x;
                if(!held[k])continue;
                bool rim=!held[k-1]||!held[k+1]||!held[k-wide]||!held[k+wide];
                var at=new V(x,y);
                float far=rim?float.NaN:lane?V.Dot(at-middle,way)/square:V.Distance(at,middle)/size;
                dots[count++]=(start+x,(short)x,(short)y,far);
            }
        }
        System.Runtime.InteropServices.CollectionsMarshal.SetCount(old.Dots,count);
        return old;
    }
    /// <summary>Which pixels of a row a blow covers. Strips settle all that is clear, and the rule itself settles the pixels near an edge.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void HeldRow(Danger blow,int from,int y,Span<bool> held)
    {
        // Far more than the sums below can be wrong.
        const float near=.02f,slant=.001f;
        bool lane=blow.Shape==Danger.Form.Lane,fan=blow.Shape==Danger.Form.Fan;
        // The cosine only falls between nothing and half a turn.
        if(fan && blow.Half is not (>=0 and <=3.14f) || blow.Hollow>0 && lane){
            for(int i=0;i<held.Length;i++)held[i]=blow.Holds(new(from+i,y));
            return;
        }
        var way=blow.To-blow.At;
        int strip=Vector<float>.Count;
        Vector<float> size=new(blow.Size),hollow=new(blow.Hollow),edge=new(near),none=Vector<float>.Zero,one=Vector<float>.One;
        Vector<float> dy=new(y-blow.At.Y),downs=dy*dy,cos=new(MathF.Cos(blow.Angle)),sin=new(MathF.Sin(blow.Angle)*(y-blow.At.Y)),open=new(MathF.Cos(blow.Half)),tilt=new(slant);
        Vector<float> wayX=new(way.X),wayY=new(way.Y),part=new(1/Math.Max(.01f,way.LengthSquared())),middle=new(blow.At.X);
        Span<float> steps=stackalloc float[strip];
        for(int i=0;i<strip;i++)steps[i]=i;
        var step=new Vector<float>(steps);
        for(int i=0;i<held.Length;i+=strip){
            var dx=new Vector<float>(from+i)+step-middle;
            Vector<int> yes,maybe;
            if(lane){
                var t=Vector.Min(one,Vector.Max(none,(dx*wayX+dy*wayY)*part));
                Vector<float> u=dx-wayX*t,v=dy-wayY*t,gap=Vector.SquareRoot(u*u+v*v)-size;
                yes=Vector.LessThan(gap,none);maybe=Vector.LessThan(Vector.Abs(gap),edge);
            }else{
                var far=Vector.SquareRoot(dx*dx+downs);
                yes=Vector.LessThan(far,size);maybe=Vector.LessThan(Vector.Abs(far-size),edge);
                if(blow.Hollow>0){yes&=Vector.GreaterThanOrEqual(far,hollow);maybe|=Vector.LessThan(Vector.Abs(far-hollow),edge);}
                if(fan){
                    var over=dx*cos+sin-open*far;
                    yes&=Vector.GreaterThan(over,none);
                    maybe|=Vector.LessThan(Vector.Abs(over),tilt*far)|Vector.LessThan(far,new Vector<float>(2));
                }
            }
            for(int k=Math.Min(strip,held.Length-i)-1;k>=0;k--)held[i+k]=maybe[k]!=0?blow.Holds(new(from+i+k,y)):yes[k]!=0;
        }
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
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
    /// <summary>One pixel in a finished colour. Large areas ask for their colours once.</summary>
    internal void Dot(int x,int y,uint ink)=>Sheet.FillRect(x,y,1,1,ink);
    internal static uint[] Inks(params string[] hexes)=>Array.ConvertAll(hexes,Canvas.Bits);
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
        // The haze has five steps. The last three inks are stars.
        var inks=new uint[8];
        for(int i=0;i<5;i++)inks[i]=Canvas.Bits(Canvas.Ink(deep).Lerp(Canvas.Ink(haze),i/4f*.8f));
        inks[5]=Canvas.Bits(Canvas.Ink("fff6dc"));inks[6]=Canvas.Bits(Canvas.Ink("9fb4e8"));inks[7]=Canvas.Bits(Canvas.Ink("5a5c92"));
        for(int y=top;y<=foot;y++)for(int x=left;x<=right;x++){
            if(!inside(x,y))continue;
            // Two soft bands of far light run across it.
            float band=MathF.Sin(x*.045f+y*.09f+seed)+.6f*MathF.Sin(x*.11f-y*.05f+seed*2);
            int dither=((x&1)*2+(y&1)*3)&3;
            int mix=(int)MathF.Floor(Math.Clamp(band*.4f+.1f,0,1)*4+dither*.25f),roll=random.Next(190);
            Dot(x,y,inks[roll<4?roll<2?5+roll:7:Math.Min(mix,4)]);
        }
    }
}
