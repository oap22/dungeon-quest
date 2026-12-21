using Godot;
using System;
using System.Collections.Generic;

partial class Mill
{
    readonly Dictionary<string,Image> art = new();
    readonly MillRoute route;
    readonly Inventory gear;
    readonly Outfit outfit=new();
    Image vault, gallery;
    Image Art(string file)
    {
        if (art.TryGetValue(file,out var cached)) return cached;
        var img = Image.LoadFromFile(ProjectSettings.GlobalizePath("res://art/" + file + ".png"));
        if (img == null || img.IsEmpty()) throw new Exception(file);
        img.Convert(Image.Format.Rgba8);
        return art[file] = img;
    }

    public Mill(Visit visit)
    {
        route=visit.Mill;
        gear=visit.Gear;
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

    void Outside(Image img, int f)
    {
        img.BlitRect(Art("mill/wheel"), new Rect2I(f/2%16*144,f/32%12*150,144,150), new(52,40));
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

    void Lift(Image img, int tick, int f)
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

    void Cellar(Image img,int f)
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

    void Dust(Image img, int tick)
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

    Image Ground()
    {
        if(route.Room<2)return Art(route.Room switch {-1=>"mill/approach",0=>"mill/entry",_=>"mill/cellar"});
        if(vault==null){
            vault=Image.CreateEmpty(480,270,false,Image.Format.Rgba8);
            SanctuaryArt.Vault(vault,Art("court"));
            gallery=(Image)vault.Duplicate();
            SanctuaryArt.Gallery(gallery);
            // The Vault arch is open. The Gallery portcullis stays shut.
            vault.FillRect(new(223,36,35,31),new Color("121326"));
            for(int i=0;i<4;i++){
                var step=new Rect2I(215-i*3,225+i*3,50+i*6,2);
                foreach(var floor in new[]{vault,gallery})floor.FillRect(step,new Color("796750"));
            }
        }
        return route.Room==2?vault:gallery;
    }

    public void Render(Image img)
    {
        int f=route.Frame,px=route.X,py=route.Y;
        img.BlitRect(Ground(),new(0,0,480,270),Vector2I.Zero);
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
        int direction=Array.IndexOf(Directions,route.Facing);
        bool moving=route.Moving;
        var hero=outfit.Strip(Art((moving?"run-":"idle-")+route.Facing),gear,direction,moving);
        int width=Outfit.Width;
        int pose=moving?(int)Math.Round(route.Distance/1.5)%24:f/2%48;
        if(route.PushPose>=0){
            hero=Art("mill/push");
            width=48;
            pose=route.PushPose;
        }
        img.BlendRect(hero,new(pose*width,0,width,54),new(px-width/2,py-47));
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
    static readonly string[] Directions="e se s sw w nw n ne".Split();
}
