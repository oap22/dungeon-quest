using Godot;
using System;
using System.Collections.Generic;

partial class Mill
{
    // The pictures never change, so every visit to the mill shares them.
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string,Lazy<Image>> art = new();
    readonly MillRoute route;
    readonly Visit owner;
    readonly Action<int,int> drawHero;
    static Image Art(string file)=>(art.TryGetValue(file,out var known)?known:art.GetOrAdd(file,new Lazy<Image>(()=>Load(file)))).Value;
    static Image Load(string file)
    {
        var root=file.StartsWith("mill/",StringComparison.Ordinal)?"res://chapters/01/art/":"res://art/";
        var img = Image.LoadFromFile(ProjectSettings.GlobalizePath(root + file + ".png"));
        if (img == null || img.IsEmpty()) throw new Exception(file);
        img.Convert(Image.Format.Rgba8);
        Canvas.Read(img);
        return img;
    }
    static bool stocked;
    /// <summary>Get the mill ready on another thread, because somebody comes near.</summary>
    internal static void Stock(Shelf shelf,bool free)
    {
        approach.Promise(free,shelf);
        if (stocked) return;
        stocked=true;
        foreach (string name in rooms) shelf.Soon(()=>Art("mill/"+name));
        shelf.Soon(()=>{foreach (string name in new[]{"flour","shafts","push","deck","plate","weight","map"}) Art("mill/"+name);});
    }

    public Mill(Visit visit,Action<int,int> drawHero)
    {
        owner=visit;
        route=visit.Mill;
        this.drawHero=drawHero;
        var flour=Canvas.Read(Art("mill/flour"));
        // Red above half, which is 128 of 255.
        boots=new(PuddleAt,(x,y)=>(uint)x<(uint)flour.Width && (uint)y<(uint)flour.Height && (flour.Pixels[y*flour.Width+x]&255)>=128);
        route.Footstep+=(p,d,a,b,t)=>boots.Step(new((int)p.X,(int)p.Y),d,a,b,t);
        route.ChangedRoom+=boots.Reset;
    }

    static bool PuddleAt(int x,int y)
    {
        for(int i=0;i<leaks.Length;i++){
            var p=leaks[i];
            // The sines never carry a pool past one and a half times its size.
            if(Math.Abs(x-p.X)<=p.Width*1.5f && Math.Abs(y-p.Y)<=p.Depth*1.5f && pools[i].Has(x-p.X,y-p.Y))return true;
        }
        return false;
    }

    WetBoots boots;

    // The recoloured lawn beside each frame of the wheel.
    readonly uint[][] lawns=new uint[192][];
    bool lawnFree;
    void Outside(Canvas img, int f)
    {
        bool free=owner.AldrenFallen;
        int wheel=free?f:0;
        img.BlitRect(Art("mill/wheel"), new Rect2I(wheel/2%16*144,wheel/32%12*150,144,150), new(52,40));
        // The wheel frames carry a strip of the old lawn.
        if(lawnFree!=free){Array.Clear(lawns);lawnFree=free;}
        ref var lawn=ref lawns[wheel/2%16+wheel/32%12*16];
        if(lawn==null){
            lawn=new uint[32*40];
            for(int y=150;y<190;y++)for(int x=164;x<196;x++)lawn[(y-150)*32+x-164]=Canvas.Bits(Ground(img.GetPixel(x,y),x,y,free));
        }
        img.BlitRect(new Canvas.Sheet(lawn,32,40),new(0,0,32,40),new(164,150));
        if(!free){StillRace(img,f);Bound(img,f);return;}
        Freed(img,f);
        // Spray breaks into irregular arcs around the wheel and catches light
        // as it turns. The old channel stays dark behind the bright droplets.
        for(int i=0;i<68;i++)
        {
            int phase=(f*3+i*17)%116;
            int side=i%2==0?-1:1;
            int x=117+side*(24+phase/3)+((i*11+f)%7)-3;
            int y=126-phase/2+(int)(3*Math.Sin((i+f*.12)*.7));
            if(x<82 || x>174 || y<32 || y>170)continue;
            int size=phase<24?2:1;
            img.FillRect(x,y,size,size,Canvas.Bits(phase<24?"d9f0d7":"91c1bd"));
            if(i%5==0 && y+4<177)img.Dot(x+side,y+4,Canvas.Bits("e6edc9"));
        }
        // Small reed clumps grow from the wet edge, with moving tips and
        // reflected green light. Keep the machinery silhouette unobstructed.
        for(int i=0;i<13;i++)
        {
            int x=72+i*13;
            int rootY=181+(i%3)*3;
            int sway=(int)Math.Round(Math.Sin(f*.08+i*1.7)*2);
            img.FillRect(x,rootY-8+sway,1,8,Canvas.Bits("526c45"));
            img.FillRect(x-2,rootY-11+sway,2,3,Canvas.Bits(i%3==0?"b9c16b":"80964d"));
            if(i%3==0)img.Dot(x+1,rootY-5,Canvas.Bits("d4cc7e"));
        }
        // Wet stones at the foot of the wheel scatter a few distinct glints.
        for(int i=0;i<21;i++)
        {
            int x=87+(i*29+f*2)%83;
            int y=177+(i*13)%18;
            img.Dot(x,y,Canvas.Bits(i%4==0?"d4dfbd":"86a9a0"));
            if(i%4==0)img.Dot(x+1,y,Canvas.Bits("b5d0b9"));
        }
        for (int i=0; i<120; i++)
        {
            int x = 84+i*37%66, y = (i*67+f*3)%360-45;
            if (y<42 || y>178)
                img.FillRect(x,y,2+i%6,1,Canvas.Bits(i%3==0?"6ca2a5":"417685"));
        }
        for (int i=0; i<96; i++)
        {
            int age = (i*17+f)%32;
            int x = 103+i*31%46 + (int)(3*Math.Sin((age+i)*.32));
            int y = 168-(x-115)/4+age+i%4;
            img.FillRect(x,y,1+i%4,1,Canvas.Bits(age<8?"b3d7cc":age<18?"67969a":"39626c"));
        }
    }

    void Lift(Canvas img, int tick, int f)
    {
        if (tick<14) return;
        float level = Mathf.SmoothStep(0,1,Math.Clamp((tick-14)/40f,0,1));
        float lift = Mathf.SmoothStep(0,1,Math.Clamp((tick-26)/46f,0,1));
        int top = 130 + (int)Math.Ceiling(23*(1-lift));
        var deck = Canvas.Read(Art("mill/deck"));
        // Reveal the damp channel walls and a broken line of foam below the gate.
        int fall = (int)(level*13);
        for (int y=0;y<fall;y++)
            img.FillRect(190,79+y,100,1,Canvas.Bits(y%6==0?"181925":"36313a"));
        for (int i=0;i<65;i++)
        {
            int x=190+i*37%97;
            img.FillRect(x,79+fall+(i+f/3)%3,3,1,Canvas.Bits("81b7ae"));
        }
        // Falling water leaves the wall edges dark and slows the surface ripples.
        for (int y=79+fall;y<232;y++)
        {
            for (int edge=0;edge<9;edge++)
            {
                float shade=level*(.18f+(9-edge)*.045f);
                img.Darken(190+edge,y,shade);img.Darken(289-edge,y,shade);
            }
            img.DarkenRow(199,y,82,level*(.18f+0*.045f));
        }
        if (lift<=0) return;
        Span<int> edges=stackalloc int[120];
        Span<float> parts=stackalloc float[120];
        Span<uint> boards=stackalloc uint[120];
        for (int x=0;x<120;x++)
        {
            float ripple = Mathf.Sin(x*.24f+f*.32f)*2+Mathf.Sin(x*.53f-f*.25f);
            edges[x] = (int)(lift*78 + ripple - 9);
        }
        var foam=Canvas.Bits("c5ece1");
        for (int y=0;y<63;y++)
        {
            deck.Pixels.AsSpan(y*deck.Width,120).CopyTo(boards);
            for (int x=0;x<120;x++)
            {
                int edge=edges[x];
                parts[x]=Math.Clamp((edge-y+12)/12f,0,1);
                if (y>=edge && y<edge+2) boards[x]=foam;
            }
            img.FadeRow(180,top+y,boards,parts);
        }
        for (int x=0;x<120;x++)
        {
            int edge=edges[x];
            // Small curls of white water trail the lip.
            if (edge>0 && edge<62)
            {
                int spray = (f*5+x*37)%17;
                if (spray<6)
                    img.Dot(180+x,top+edge+spray+1,Canvas.Bits("9cd0c5"));
            }
            // Runnels drain over the front lip and separate into drops.
            if (edge>45 && tick<MillRoute.LiftTicks && x%9<2)
            {
                int length = Math.Max(0, (int)((1-lift)*54)+x%7);
                img.FillRect(180+x,top+48,1,length,Canvas.Bits("8fbebe"));
                img.Dot(180+x,top+49+length+(f+x)%9,Canvas.Bits("bfebe0"));
            }
        }
    }

    void Cellar(Canvas img,int f)
    {
        int drain = route.Drain;
        // Drop the upstream gate before exposing the wet causeway.
        for (int row=0;row<Math.Min(40,drain*2);row++)
        {
            img.FillRect(209,39+row,62,1,Canvas.Bits((row%8) switch
                { 0=>"ae8153",7=>"302632",_=>"654335" }));
            foreach(int x in new[]{216,261})
                img.FillRect(x,39+row,4,1,Canvas.Bits(row%8==3?"aa9982":"40373b"));
        }
        for (int i=0;i<106;i++)
        {
            int y=79+(i*43+f*2)%152;
            img.FillRect(195+i*31%87,y,4,1,Canvas.Bits("66999e"));
        }
        Lift(img,drain,f);
        if (route.Docked)
        {
            foreach (int x in new[]{179,291})
                foreach (int y in new[]{126,182})
                    img.FillRect(x, y, 8, 2,Canvas.Bits("ffcf71"));
        }
        void Stamp(string name,int x,int y)
        {
            var tile=Art("mill/"+name);
            img.BlendRect(tile,new(Vector2I.Zero,tile.GetSize()),new(x,y));
        }
        Stamp("plate",105,93);
        Stamp("weight",107,route.Weight-32+(route.Weight==111?3:0));
        if (!route.Map) Stamp("map",354,116);
    }

    // The dust repeats after 192 steps. Each step is worked out once, when it first comes.
    static readonly (short X,short Y,float Part)[][] dust=new (short,short,float)[192][];
    static readonly System.Runtime.Intrinsics.Vector128<float> flourInk=Canvas.Quad(new Color("fff4d5")),dustInk=Canvas.Quad(new Color("e1f7ff"));
    (short X,short Y,float Part)[] Motes(int tick)
    {
        var light=Canvas.Read(Art("mill/shafts"));
        var motes=new (short X,short Y,float Part)[390];
        double angle=Math.Tau*tick/192;
        for (int i=0;i<390;i++)
        {
            // Keep individual eddies periodic. Flour near the millstone and
            // chute moves more slowly than the fine dust high in the rafters.
            double seed=i*2.399963;
            bool flour=i>=276;
            int source=flour ? (i%2==0 ? 184 : 381) : ((i%3) switch
                { 0=>184, 1=>381, _=>302 });
            int end=source==184 ? 193 : source==381 ? 153 : 107;
            double depth=(i*73%277)/277.0;
            double home=flour ? end-4-depth*46 : 25+depth*(end-18);
            double a=angle+seed;
            int y=(int)Math.Round(home+(flour?5:10)*Math.Sin(a)+3*Math.Sin(2*a+seed));
            int x=(int)Math.Round(source-.34*(home-14)+(i*47%69)-34+
                (flour?7:12)*Math.Cos(a)+4*Math.Sin(2*angle+seed));
            float intensity=(uint)x<(uint)light.Width && (uint)y<(uint)light.Height?(light.Pixels[y*light.Width+x]&255)/255f:0;
            // A part below zero is a mote outside the light.
            motes[i]=((short)x,(short)y,intensity<.08f?-1:intensity*(float)(.62+.23*Math.Cos(2*a)+.13*Math.Sin(seed)));
        }
        return motes;
    }
    void Dust(Canvas img, int tick)
    {
        var motes=dust[tick%192]??=Motes(tick%192);
        for (int i=0;i<motes.Length;i++)
        {
            var (x,y,opacity)=motes[i];
            if (opacity==-1) continue;
            var color=i>=276 ? flourInk : dustInk;
            img.Fade(x,y,color,opacity);
            if (i%9==0)
            {
                img.Fade(x+1,y,color,opacity*.65f);
                img.Fade(x,y+1,color,opacity*.4f);
            }
        }
    }

    static readonly string[] rooms={"approach","entry","cellar","vault","gallery","roots","spring","cache"};

    public void Render(Canvas img)
    {
        int f=route.Frame,px=route.X,py=route.Y;
        var room=Art("mill/"+rooms[route.Room+1]);
        if(route.Room==-1){
            img.BlitRect(approach.For(owner.AldrenFallen),Canvas.Window,Canvas.Window.Position);
            Outside(img,f);
        }else if(route.Room==0)img.BlitRect(WetEntry(room),Canvas.Window,Canvas.Window.Position);
        else img.BlitRect(room,new(Vector2I.Zero,room.GetSize()),Canvas.Window.Position);
        if (route.Room==1) Cellar(img,f);
        if (route.Room==0)
        {
            Leaks(img,f);
            Dust(img,f);
            boots.Draw(img,f,Vector2I.Zero,false);
        }
        for (int y=-4;y<=4;y++)
        {
            int w=(int)Math.Sqrt(16-y*y)*3;
            img.DarkenRow(px-w,py+y,2*w+1,.4f);
        }
        if(route.PushPose>=0)
            img.BlendRect(Art("mill/push"),new(route.PushPose*48,0,48,54),new(px-24,py-47));
        else drawHero(px,py);
        if (route.Room==0) boots.Draw(img,f,Vector2I.Zero,true);
        if (route.Room==-1 && !owner.Progress.Blessed)
        {
            for (int i=0;i<152;i++)
            {
                int x=(640+i*97-f%128*5)%640+View.Left, y=(i*43+f*9)%360+View.Top;
                for(int j=0;j<4;j++)
                    img.Fade(x,y+j,paleInk,.23f);
            }
        }
    }
}
