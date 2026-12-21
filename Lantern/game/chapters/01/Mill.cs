using Godot;
using System;
using System.Collections.Generic;

partial class Mill
{
    readonly Dictionary<string,Image> art = new();
    readonly MillRoute route;
    readonly Visit owner;
    readonly Action<int,int> drawHero;
    Canvas vault, gallery;
    Image Art(string file)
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

    void Outside(Canvas img, int f)
    {
        int wheel=owner.AldrenFallen?f:f/4;
        img.BlitRect(Art("mill/wheel"), new Rect2I(wheel/2%16*144,wheel/32%12*150,144,150), new(52,40));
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
            img.FillRect(new Rect2I(x,y,size,size),new Color(phase<24?"d9f0d7":"91c1bd"));
            if(i%5==0 && y+4<177)img.SetPixel(x+side,y+4,new Color("e6edc9"));
        }
        // Small reed clumps grow from the wet edge, with moving tips and
        // reflected green light. Keep the machinery silhouette unobstructed.
        for(int i=0;i<13;i++)
        {
            int x=72+i*13;
            int rootY=181+(i%3)*3;
            int sway=(int)Math.Round(Math.Sin(f*.08+i*1.7)*2);
            img.FillRect(new Rect2I(x,rootY-8+sway,1,8),new Color("526c45"));
            img.FillRect(new Rect2I(x-2,rootY-11+sway,2,3),new Color(i%3==0?"b9c16b":"80964d"));
            if(i%3==0)img.SetPixel(x+1,rootY-5,new Color("d4cc7e"));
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
            int x = 84+i*37%66, y = (i*67+f*3)%288;
            if (y<42 || y>178 && y<270)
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

    void Ground(Canvas img)
    {
        var all=new Rect2I(0,0,480,270);
        if(route.Room<2){
            img.BlitRect(Art(route.Room switch {-1=>"mill/approach",0=>"mill/entry",_=>"mill/cellar"}),all,Vector2I.Zero);
            return;
        }
        if(vault==null){
            vault=new(480,270);
            SanctuaryArt.Vault(vault,Art("court"));
            gallery=vault.Duplicate();
            SanctuaryArt.Gallery(gallery);
            // The Vault arch is open. The Gallery portcullis stays shut.
            vault.FillRect(new(223,36,35,31),new Color("121326"));
            for(int i=0;i<4;i++){
                var step=new Rect2I(215-i*3,225+i*3,50+i*6,2);
                foreach(var floor in new[]{vault,gallery})floor.FillRect(step,new Color("796750"));
            }
        }
        img.BlitRect(route.Room==2?vault:gallery,all,Vector2I.Zero);
    }

    public void Render(Canvas img)
    {
        int f=route.Frame,px=route.X,py=route.Y;
        img.Fill(new Color("0b0d17"));
        Ground(img);
        if (route.Room==-1) Outside(img,f);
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
        if (route.Room==-1)
        {
            for (int i=0;i<86;i++)
            {
                int x=(480+i*97-f%96*5)%480, y=(i*43+f*9)%288;
                for(int j=0;j<4 && y+j<270;j++)
                    img.SetPixel(x,y+j,img.GetPixel(x,y+j).Lerp(Colors.LightCyan,.23f));
            }
        }
    }
}
