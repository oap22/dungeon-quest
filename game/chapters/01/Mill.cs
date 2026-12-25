using Godot;
using System;
using System.Collections.Generic;

partial class Mill
{
    readonly Dictionary<string,Image> art = new();
    readonly MillRoute route;
    readonly Visit owner;
    readonly Action<int,int> drawHero;
    internal Image Art(string file)
    {
        if (art.TryGetValue(file,out var cached)) return cached;
        var root=file.StartsWith("mill/",StringComparison.Ordinal)?"res://chapters/01/art/":"res://art/";
        var img = Image.LoadFromFile(ProjectSettings.GlobalizePath(root + file + ".png"));
        if (img == null || img.IsEmpty()) throw new Exception(file);
        img.Convert(Image.Format.Rgba8);
        return art[file] = img;
    }

    public Mill(Visit visit,Action<int,int> drawHero)
    {
        owner=visit;
        route=visit.Mill;
        this.drawHero=drawHero;
        var flour=Art("mill/flour");
        boots=new(PuddleAt,(x,y)=>flour.GetPixel(x,y).R>.5f);
        route.Footstep+=(p,d,a,b,t)=>boots.Step(new((int)p.X,(int)p.Y),d,a,b,t);
        route.ChangedRoom+=boots.Reset;
    }

    static bool PuddleAt(int x,int y)
    {
        foreach(var p in leaks)
            if (PoolEdge(p,x-p.X,y-p.Y)>=0) return true;
        return false;
    }

    WetBoots boots;

    static readonly (int X,int Y)[] reeds={(76,214),(74,252),(161,236),(160,284)};
    readonly Canvas[,] reedPoses=new Canvas[4,3];
    void Outside(Canvas img, int f)
    {
        bool free=owner.AldrenFallen;
        int wheel=free?f:0;
        img.BlitRect(Art("mill/wheel"), new Rect2I(wheel/2%16*144,wheel/32%12*150,144,150), new(52,40));
        // The wheel frames carry a strip of the old lawn.
        for(int y=150;y<190;y++)for(int x=164;x<196;x++)img.SetPixel(x,y,Ground(img.GetPixel(x,y),x,y,free));
        if(!free){StillRace(img,f);Bound(img,f);return;}
        Freed(img,f);
        // Each paddle that leaves the river throws drops off its lower edge. They rise in short arcs and fall back.
        for(int i=0;i<44;i++)
        {
            float age=f*.034f+i*.618f;
            int turn=(int)age,seed=Room.Hash(i,turn);
            age-=turn;
            int x=88+seed%64+(int)(age*(8+seed/64%15)),y=174-(x-115)/6-(int)(age*(1-age)*(30+seed/16%34))+(int)(age*5);
            int size=age<.45f && i%3!=0?2:1;
            img.FillRect(new Rect2I(x,y,size,size),new Color(age<.35f?"e6f5e4":age<.7f?"b7dcd2":"86b3b5"));
        }
        // Runnels hang from the paddles on the rising side and drip.
        for(int i=0;i<9;i++)
        {
            int own=f+i*13,part=own%34,seed=Room.Hash(i,own/34);
            int x=146+seed%22,y=112+seed/32%42+part*part/40;
            if(y<172)img.FillRect(new Rect2I(x,y,1,part<9?1+part/3:3),new Color(part<9?"86b3b5":"c5e6df"));
        }
        // Foam breaks where the lower paddles go under.
        for(int x=82;x<166;x++)
        {
            float broken=Room.Noise(x-f/3+400,f/7,7);
            if(broken<.36f)continue;
            int y=173-(x-115)/6+(int)(Room.Noise(x+f/5,9,9)*5);
            img.FillRect(new Rect2I(x,y,1,broken>.62f?2:1),new Color(broken>.7f?"f1f8ea":broken>.5f?"c2e2da":"7fb0b0"));
        }
        // Reeds stand against the two race walls and bend with the draught of the wheel.
        for(int i=0;i<4;i++)
        {
            var (x,y)=reeds[i];
            double draught=Math.Sin(f*.05+i*1.7);
            var clump=reedPoses[i,draught>.5?2:draught<-.5?0:1]??=Room.ReedPose(i*3+1,draught>.5?1:draught<-.5?-1:0);
            img.BlendRect(clump,new(-22,-40,44,48),new(x-22,y-40));
        }
        // Wet stones at the foot of the wheel scatter a few distinct glints.
        for(int i=0;i<21;i++)
        {
            int x=87+(i*29+f*2)%83;
            int y=177+(i*13)%18;
            img.SetPixel(x,y,new Color(i%4==0?"d4dfbd":"86a9a0"));
            if(i%4==0)img.SetPixel(x+1,y,new Color("b5d0b9"));
        }
        for (int i=0; i<120; i++)
        {
            int x = 84+i*37%66, y = (i*67+f*3)%360-45;
            if (y<42 || y>178)
                img.FillRect(new(x,y,2+i%6,1), new Color(i%3==0?"6ca2a5":"417685"));
        }
        for (int i=0; i<96; i++)
        {
            int age = (i*17+f)%32;
            int x = 103+i*31%46 + (int)(3*Math.Sin((age+i)*.32));
            int y = 168-(x-115)/4+age+i%4;
            img.FillRect(new(x,y,1+i%4,1),new Color(age<8?"b3d7cc":age<18?"67969a":"39626c"));
        }
    }

    void Lift(Canvas img, int tick, int f)
    {
        if (tick<14) return;
        float level = Mathf.SmoothStep(0,1,Math.Clamp((tick-14)/40f,0,1));
        float lift = Mathf.SmoothStep(0,1,Math.Clamp((tick-26)/46f,0,1));
        int top = 130 + (int)Math.Ceiling(23*(1-lift));
        var deck = Art("mill/deck");
        // Reveal the damp channel walls and a broken line of foam below the gate.
        int fall = (int)(level*13);
        for (int y=0;y<fall;y++)
            img.FillRect(new(190,79+y,100,1),new Color(y%6==0?"181925":"36313a"));
        for (int i=0;i<65;i++)
        {
            int x=190+i*37%97;
            img.FillRect(new(x,79+fall+(i+f/3)%3,3,1),new Color("81b7ae"));
        }
        // Falling water leaves the wall edges dark and slows the surface ripples.
        for (int y=79+fall;y<232;y++)
        {
            for (int x=190;x<290;x++)
            {
                int edge = Math.Min(x-190,289-x);
                var water = img.GetPixel(x,y);
                img.SetPixel(x,y,water.Darkened(level*(.18f+Math.Max(0,9-edge)*.045f)));
            }
        }
        if (lift<=0) return;
        for (int x=0;x<120;x++)
        {
            float ripple = Mathf.Sin(x*.24f+f*.32f)*2+Mathf.Sin(x*.53f-f*.25f);
            int edge = (int)(lift*78 + ripple - 9);
            for (int y=0;y<63;y++)
            {
                float opacity = Math.Clamp((edge-y+12)/12f,0,1);
                if (opacity<=0) continue;
                var wet = img.GetPixel(180+x,top+y);
                var color = deck.GetPixel(x,y);
                if (y>=edge && y<edge+2) color = new Color("c5ece1");
                img.SetPixel(180+x,top+y,wet.Lerp(color,opacity));
            }
            // Small curls of white water trail the lip.
            if (edge>0 && edge<62)
            {
                int spray = (f*5+x*37)%17;
                if (spray<6)
                    img.SetPixel(180+x,top+edge+spray+1,new Color("9cd0c5"));
            }
            // Runnels drain over the front lip and separate into drops.
            if (edge>45 && tick<MillRoute.LiftTicks && x%9<2)
            {
                int length = Math.Max(0, (int)((1-lift)*54)+x%7);
                img.FillRect(new(180+x,top+48,1,length),new Color("8fbebe"));
                img.SetPixel(180+x,top+49+length+(f+x)%9,new Color("bfebe0"));
            }
        }
    }

    void Cellar(Canvas img,int f)
    {
        int drain = route.Drain;
        if(owner.AldrenFallen)PitGear(img,f);
        // Drop the upstream gate before exposing the wet causeway.
        for (int row=0;row<Math.Min(40,drain*2);row++)
        {
            img.FillRect(new(209,39+row,62,1),new Color((row%8) switch
                { 0=>"ae8153",7=>"302632",_=>"654335" }));
            foreach(int x in new[]{216,261})
                img.FillRect(new(x,39+row,4,1),new Color(row%8==3?"aa9982":"40373b"));
        }
        for (int i=0;i<106;i++)
        {
            int y=79+(i*43+f*2)%152;
            img.FillRect(new(195+i*31%87,y,4,1),new Color("66999e"));
        }
        Lift(img,drain,f);
        if (route.Docked)
        {
            foreach (int x in new[]{179,291})
                foreach (int y in new[]{126,182})
                    img.FillRect(new(x, y, 8, 2),new Color("ffcf71"));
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

    void Dust(Canvas img, int tick)
    {
        var light=Art("mill/shafts");
        double angle=Math.Tau*(tick%192)/192;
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
            float intensity=light.GetPixel(x,y).R;
            if (intensity<.08f) continue;
            float opacity=intensity*(float)(.62+.23*Math.Cos(2*a)+.13*Math.Sin(seed));
            var color=flour ? new Color("fff4d5") : new Color("e1f7ff");
            void Speck(int u,int v,float alpha)
            {
                img.SetPixel(u,v,img.GetPixel(u,v).Lerp(color,alpha));
            }
            Speck(x,y,opacity);
            if (i%9==0)
            {
                Speck(x+1,y,opacity*.65f);
                Speck(x,y+1,opacity*.4f);
            }
        }
    }

    static readonly string[] rooms={"approach","entry","cellar","vault","gallery","roots","spring","cache"};

    public void Render(Canvas img)
    {
        int f=route.Frame,px=route.X,py=route.Y;
        var room=Art("mill/"+rooms[route.Room+1]);
        if(route.Room==-1){
            if(approach==null || approachFree!=owner.AldrenFallen)approach=Approach(approachFree=owner.AldrenFallen);
            img.BlitRect(approach,Canvas.Window,Canvas.Window.Position);
            Outside(img,f);
        }else img.BlitRect(room,new(Vector2I.Zero,room.GetSize()),Canvas.Window.Position);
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
            for(int x=-w;x<=w;x++)
                img.SetPixel(px+x,py+y,img.GetPixel(px+x,py+y).Darkened(.4f));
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
                    img.SetPixel(x,y+j,img.GetPixel(x,y+j).Lerp(Colors.LightCyan,.23f));
            }
        }
    }
}
