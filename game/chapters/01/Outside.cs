using Godot;
using System;

public partial class Room
{
    // Some districts of the old capital keep the rain out.
    partial void Roofed(ref bool roofed);
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Outline(string key,int x,int y,Rect2I source)
    {
        var sheet=Canvas.Read(art[key]);
        uint color=Canvas.Bits("ffdd78");
        for(int j=0;j<source.Size.Y;j++){
            var row=sheet.Pixels.AsSpan((source.Position.Y+j)*sheet.Width+source.Position.X,source.Size.X);
            for(int i=0;i<row.Length;i++){
                // Solid parts only: 102 of 255 is .4.
                if(row[i]>>24<102)continue;
                int from=i;
                while(i+1<row.Length && row[i+1]>>24>=102)i++;
                frame.FillRect(x+from-cx-1,y+j-cy-1,i-from+3,3,color);
            }
        }
    }
    void Person(string who,string id,int x,int y,int row=0,int pose=-1)
    {
        if(pose<0)pose=(int)(clock*3+x)%12;
        if(visit.Target==who)Outline(id,x-24,y-47,new(pose*48,row*54,48,54));
        Actor(id,x,y,row,pose);
    }
    void Hero()
    {
        // Round relative to the same camera sample, once, at the foot pivot.
        int x=(int)Math.Round(visit.Feet.X-visit.Camera.X)+cx;
        int y=(int)Math.Round(visit.Feet.Y-visit.Camera.Y)+cy;
        if(visit.Armed && !(visit.BesideLocal && visit.Line!="")){
            DrawEquipped(x-cx,y-cy);
            return;
        }
        Actor((visit.Moving?"run-":"idle-")+visit.Facing,x,y,0,
            visit.Moving?(int)(visit.Distance/1.5f)%24:(int)(clock*12)%48);
    }
    // Cache opacity steps at load. Only foliage fades, never bark or ground shadows.
    void PrepareLeaves(string id,Rect2I crop)
    {
        var plate=Canvas.Read(art[id]);
        int w=crop.Size.X,h=crop.Size.Y;
        var source=new uint[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int u=x+crop.Position.X,v=y+crop.Position.Y;
            if((uint)u<(uint)plate.Width && (uint)v<(uint)plate.Height)source[y*w+x]=plate.Pixels[v*plate.Width+u];
        }
        var all=crowns[id]=new Canvas.Sheet[11];
        for(int level=0;level<=10;level++){
            var (trip,thin)=(leafTrip,leafThin[level]);
            var layer=(uint[])source.Clone();
            for(int i=0;i<layer.Length;i++){
                uint p=layer[i],r=p&255,g=p>>8&255,b=p>>16&255;
                if(p>>24==0 || (id=="tree"? i>=60*w : g<=r || g<=b))continue;
                layer[i]=trip[r]|(uint)trip[g]<<8|(uint)trip[b]<<16|(uint)thin[p>>24]<<24;
            }
            all[level]=new(layer,w,h);
            art[id+level]=Image.CreateFromData(w,h,false,Image.Format.Rgba8,System.Runtime.InteropServices.MemoryMarshal.AsBytes<uint>(layer).ToArray());
        }
    }
    // What the engine makes of a byte that it reads and writes back, plain and at each step of fading.
    static readonly byte[] leafTrip;
    static readonly byte[][] leafThin=LeafSteps(out leafTrip);
    static byte[][] LeafSteps(out byte[] trip)
    {
        var bytes=new byte[1024];
        for(int i=0;i<1024;i++)bytes[i]=(byte)(i/4);
        using var ramp=Image.CreateFromData(256,1,false,Image.Format.Rgba8,bytes);
        var inks=new Color[256];
        for(int i=0;i<256;i++)inks[i]=ramp.GetPixel(i,0);
        var steps=new byte[11][];
        trip=new byte[256];
        for(int level=0;level<=10;level++){
            steps[level]=new byte[256];
            for(int i=0;i<256;i++){var c=inks[i];c.A*=1-level*.052f;ramp.SetPixel(i,0,c);}
            var made=ramp.GetData();
            for(int i=0;i<256;i++){steps[level][i]=made[4*i+3];trip[i]=made[4*i];}
        }
        return steps;
    }
    // The faded crowns by name and step, so a frame builds no names.
    readonly System.Collections.Generic.Dictionary<string,Canvas.Sheet[]> crowns=new();
    Canvas.Sheet Crown(string key,int step)
    {
        if(!crowns.TryGetValue(key,out var all))crowns[key]=all=new Canvas.Sheet[11];
        return all[step]??=Canvas.Read(art[key+step]);
    }
    void Trees(bool foreground,bool bridge)
    {
        var feet=visit.Feet;
        void Draw(string key,int x,int y,int left,int top,int radius,int height){
            if((feet.Y<y)!=foreground)return;
            // Every crown is smaller than this. The rest are out of sight.
            if(left-cx>=View.Right || top-cy>=View.Bottom || left-cx<=View.Left-240 || top-cy<=View.Top-200)return;
            float edge=Math.Min(radius+12-Math.Abs(feet.X-x),feet.Y-y+height);
            float fade=Math.Clamp(edge/20,0,1);
            fade*=Math.Clamp((y-feet.Y)/12,0,1);

            var crown=Crown(key,(int)Math.Round(10*fade));
            frame.BlendRect(crown,new(0,0,crown.Width,crown.Height),new(left-cx,top-cy));
        }
        if(bridge){
            Draw("west",83,174,0,0,92,151);
            Draw("east",367,172,260,0,92,151);
        }else foreach(var tree in Visit.Trees){
            int x=(int)tree.X,y=(int)tree.Y;
            Draw(Kind(tree),x,y,x-32,y-76,30,74);
        }
    }
    // A second crown shape keeps neighbours from looking like copies.
    static string Kind(System.Numerics.Vector2 tree)=>(int)tree.X%4==1?"elm":"tree";
    void PlantArt()
    {
        if(art.ContainsKey("elm"))return;
        foreach(var key in new[]{"elm","bush"})
            Load(key,ProjectSettings.GlobalizePath("res://art/town/"+key+".png"));
        PrepareLeaves("elm",new(0,0,64,80));
    }
    Canvas roadside;
    (bool Flooded,bool Spilled,bool Hungry,bool Boarded) roadsideState;
    // The still parts of the bridge scene in one picture.
    Canvas Roadside()
    {
        var g=new Canvas(720,360);
        void Lay(string key)=>g.BlendRect(art[key],new(Vector2I.Zero,art[key].GetSize()),Vector2I.Zero);
        Lay("river");Lay("shallows");Lay("banks");
        if(roadsideState.Flooded)Flood(g);
        // The piers stand in their own shade instead of a square fade.
        for(int x=96;x<374;x++){
            if(x is >150 and <318)continue;
            int deep=8+(int)(Noise(x,3,13)*12);
            for(int j=0;j<deep;j++)g.Tint(x,318+j,Canvas.Bits("12142b"),Canvas.Weight(.5f-.4f*j/deep));
        }
        g.BlendRect(art["bridge"],new(0,0,720,318),Vector2I.Zero);
        // Water darkens below the arch. The parapet shades the road surface.
        var arch=Canvas.Read(art["bridge"]);
        for(int x=140;x<330;x++)for(int y=262;y<300;y++){
            float d=(y-262)/68f;
            // 25 of 255 is less than a tenth.
            if(arch.Pixels[y*arch.Width+x]>>24<26)g.Tint(x,y,Canvas.Bits("0c1a30"),Canvas.Weight(.55f*(1-d)));
        }
        for(int x=98;x<372;x++)for(int j=0;j<5;j++)
            g.Tint(x,205-(int)(9*MathF.Sin((x-98)/274f*MathF.PI))+j,Canvas.Bits("14152c"),Canvas.Weight(.34f-j*.06f));
        g.Cast(art["west"],new(0,0,182,176),new(0,0),176,.34f,.24f);
        g.Cast(art["east"],new(278,0,190,174),new(278,0),174,.34f,.24f);
        g.CastBlock(438,196,206,62,44,.4f);
        // The porch side of the inn and the lane share worn earth and loose stones.
        for(int x=440;x<645;x++){
            if(x is >522 and <570)continue;
            g.Tint(x,200,Canvas.Bits("14152c"),Canvas.Weight(.3f));g.Tint(x,201,Canvas.Bits("14152c"),Canvas.Weight(.2f));
        }
        Lay("inn");
        if(roadsideState.Boarded)BoardedWindow(g,587,150);
        for(int i=0;i<26;i++){
            int x=390+Hash(i,41)%326,y=i%2==0?204+Hash(i,42)%6:266+Hash(i,43)%8;
            if(x is >500 and <592 && y<220)continue;
            if(i%3==0)Rock(g,x,y,2+i%2,2);
            Tuft(g,x+4,y+1,Hash(i,44));
        }
        if(roadsideState.Spilled)Puddle(g,474,254,40,8);else Puddle(g,480,253,29,6);Puddle(g,636,243,17,4);
        foreach(var (from,to) in new[]{(0,81),(389,527),(577,716)}){
            var parts=new System.Collections.Generic.List<Rect2I>{new(0,5,to-from,3),new(0,13,to-from,3)};
            for(int x=from==0?0:2;x<to-from;x+=24)parts.Add(new(x,0,4,22));
            Shadow(g,from,326,22,.36f,parts.ToArray());
        }
        if(roadsideState.Hungry)Bowl(g,565,207);
        Lay("shade");Lay("yard");
        return g;
    }
    // Rain has lifted the river over the low bank. The lane stays dry.
    static void Flood(Canvas g)
    {
        for(int x=0;x<720;x++){
            int edge=288+(int)(Noise(x,1,46)*12+Noise(x,2,11)*5);
            for(int y=edge;y<360;y++){
                int deep=y-edge;
                if(deep<2){g.Tint(x,y,Canvas.Bits(deep==0?"a9cfcf":"24414f"),Canvas.Weight(.75f));continue;}
                float cover=Math.Min(.86f,.5f+deep*.012f);
                g.Tint(x,y,Canvas.Bits(Noise(x,y*3,31)>.55f?"2f6375":"28566b"),Canvas.Weight(cover));
                if(Hash(x/9,y)%23==0)g.Tint(x,y,Canvas.Bits("8fbcc0"),Canvas.Weight(.6f));
            }
        }
    }
    void Outdoors(bool bridge)
    {
        if(bridge){
            var state=(visit.Flooded,visit.Progress.Blessed && visit.Progress.Farewell>=4,visit.Starving,!visit.Progress.Blessed);
            if(roadside==null || roadsideState!=state){
                roadsideState=state;
                roadside=Roadside();
            }
            frame.BlitRect(roadside,new(cx+View.Left,cy+View.Top,View.Width,View.Height),Canvas.Window.Position);
            Trees(false,bridge);
            // Lamps stand in front of the willows.
            Stamp("yard",100,128,new(100,128,16,58));Stamp("yard",354,128,new(354,128,16,58));
            int pip=491,lift=0;
            if(visit.PuddleJoke){
                pip=446;
                if(visit.Scene==Visit.Beat.Splash){
                    float jump=Math.Clamp((visit.Time-.15f)/.6f,0,1);
                    pip+=(int)(45*jump);
                    lift=(int)(15*MathF.Sin(jump*MathF.PI));
                    if(visit.Time>.72f && visit.Time<1.04f)
                        for(int i=-4;i<=4;i++)Box(481+i*4-cx,250-cy-(int)(Math.Abs(i)*3*MathF.Sin((visit.Time-.72f)*9)),2,2,"cfecfc");
                }
            }
            if(visit.Starving){HungryBridge();Overhead(true);return;}
            if(visit.Flooded){
                lift=42;
                int x=491-cx,y=212-cy;
                for(int j=0;j<9;j++)frame.TintRow(x-31,y-40+j,70,Canvas.Bits("12142b"),Canvas.Weight(.5f-j*.05f));
                for(int i=0;i<7;i++){
                    Box(x-34+i*10,y-61,10,18,i%2==0?"964434":"deb870");
                    Box(x-34+i*10,y-59,10,5,i%2==0?"b4584a":"f3d79a");
                    Oval(x-29+i*10,y-43,5,4,i%2==0?"743534":"b68651");
                }
                Box(x-35,y-63,72,3,"3c2529");Box(x-35,y-63,72,1,"a87248");
                for(int j=0;j<34;j++){
                    int a=Hash(j,51)%720+(int)(4*MathF.Sin(clock+j)),b=306+Hash(j,52)%50;
                    if(a is >90 and <376)continue;
                    frame.TintRow(a-cx,b-cy,5+j%7,Canvas.Bits(Colors.LightCyan),Canvas.Weight(.3f));
                }
            }else if(visit.Progress.Blessed){
                int stage=visit.Progress.Farewell;
                if(stage>=4){
                    lift=(int)(17*Math.Max(0,Math.Sin(clock*4)));
                    for(int j=0;j<20 && !visit.Progress.Rippled && visit.Scene!=Visit.Beat.Ripple || j<20 && visit.Credits;j++){
                        float t=(clock*1.3f+j*.073f)%1;
                        Box(472+(int)((j%2==0?1:-1)*t*39)-cx,251-(int)(t*(1-t)*68)-cy,2,2,"d3f3ff");
                    }
                }
                bool wrong=visit.Progress.Rippled && !visit.Progress.Returned || visit.Scene==Visit.Beat.Ripple;
                if(wrong)lift=0;
                // In the last scene Bram is back at his door.
                if(visit.Scene==Visit.Beat.Last)Person("Bram","02",540,211);
                else Person("Bram","02",453,254-(visit.Credits?lift:0));
                if(stage<=2 || stage==5){
                    // Bram's rain bucket: staves, two hoops and a bright surface.
                    int x=567-cx,y=239-cy;
                    frame.Contact(x+3,y,10,3,.45f);
                    Box(x-7,y-14,14,14,"4a2f2b");Oval(x,y,6,2,"4a2f2b");
                    for(int i=0;i<6;i++)Box(x-6+i*2,y-13,2,14,i<2?"b07a4a":i<4?"8f5d39":"6b4430");
                    Box(x-7,y-10,14,2,"8d8a86");Box(x-7,y-4,14,2,"6b686c");Box(x-7,y-10,5,1,"d0ccbc");
                    Oval(x,y-14,7,3,"5b3a2c");Oval(x,y-14,6,2,"5fa3b4");Box(x-4,y-15,4,1,"cfeef0");
                }
            }else if(visit.PuddleJoke)Person("Bram","02",540,211);
            else{
                lift=(int)(16*Math.Max(0,Math.Sin(clock*4)));
                Actor("02",453,254-(int)(13*Math.Max(0,Math.Sin(clock*4-1))));
                for(int i=0;i<10;i++){
                    float t=(clock*1.3f+i*.051f)%1;
                    Box(472+(int)((i%2==0?1:-1)*t*39)-cx,251-(int)(t*(1-t)*52)-cy,2,2,"a4c7cb");
                }
            }
            bool played=visit.Progress.Blessed && PuddleScene();
            if(!played && visit.Feet.Y<254-lift)Hero();
            // At the very end Pip looks past the traveller, at the bridge.
            bool past=visit.Scene==Visit.Beat.Last && visit.Time>Visit.DrawingTo;
            if(!visit.Gathering)Person("Pip","08",pip,254-(visit.Scene==Visit.Beat.Last?0:lift),visit.PuddleJoke || past?9:3);
            if(visit.Line==Visit.GuessWho){
                // A paper mask on a stick, with the hair of the traveller.
                int mx=pip-cx,my=254-lift-cy-33;
                Oval(mx,my,7,8,"3a2a30");Oval(mx,my,6,7,"f2e6cc");Box(mx-5,my-7,11,3,"7a4630");
                foreach(int side in new[]{-3,2})Box(mx+side,my-1,2,2,"241c2c");Box(mx-2,my+3,5,1,"b0504a");Box(mx+5,my+5,1,9,"8a5a44");
            }
            if(played){Overhead(bridge);return;}
            if(visit.Feet.Y>=254-lift)Hero();
        }else{
            PlantArt();
            frame.BlitRect(Willowbrook(),new(cx+View.Left,cy+View.Top,View.Width,View.Height),Canvas.Window.Position);
            LeaningWheat();
            Trees(false,bridge);
            // Moving highlights on the water below the docks.
            if(cy+View.Bottom>586)for(int i=0;i<180;i++){
                int y=586+i*29%49;
                int x=45+i*163%704;
                if(x<302 || y<594)continue;
                x+=(int)MathF.Round(3*MathF.Sin(i+clock*MathF.Tau/4))-cx;
                y-=cy;
                if(y<View.Top || y>=View.Bottom)continue;
                frame.TintRow(x,y,6,0xffffffff,Canvas.Weight(.13f));
            }
            if(cx+View.Right>840)EastWater();
            BridgeBehind();FarBank();
            // Draw in foot-height order when passing behind someone.
            bool drawn=false;
            void Before(int y){
                if(!drawn && visit.Feet.Y<y){Hero();drawn=true;}
            }
            if(visit.Starving){HungryGreen(Before);if(!drawn)Hero();Overhead(false);return;}
            Before((int)Visit.Post.Y-7);LeaningPost((int)Visit.Post.X,(int)Visit.Post.Y);
            Before(104);Person("Farmer","15",385,104);
            if(visit.AldrenFallen){
                Before(134);HarvestCart(322-cx,134-cy);
                Before(141);Actor("07",303,141,3);
            }
            if(visit.AldrenFallen && !visit.Gathering){Before(214);Actor("03",330,214,3);Actor("16",352,216,3);}
            Before(285);Well(704-cx,285-cy);
            if(visit.AldrenFallen){Before(308);HarvestCart(475-cx,308-cy);}
            Before(322);Actor("09",442,322,3);
            if(visit.AldrenFallen)Actor("06",500,322);
            if(visit.AldrenFallen && !visit.Gathering){Before(456);Actor("04",690,456,3);Actor("12",714,458,3);}
            Before(381);GatePost(true);
            Before((int)Visit.Carving.Y);StagCarving((int)Visit.Carving.X,(int)Visit.Carving.Y);
            Before(465);Actor("14",543,465,6);
            Outfall(530-cx,535-cy);
            Before(592);Actor("13",261,592,3);
            if(!drawn)Hero();
        }
        Overhead(bridge);
    }
    // Splashes, crowns, light and weather over everyone.
    void Overhead(bool bridge)
    {
        if(visit.Moving && visit.Scene==Visit.Beat.Free && !visit.Progress.Blessed){
            int x=(int)visit.Feet.X,y=(int)visit.Feet.Y;
            bool wet=bridge?Math.Abs(x-480)<44 && Math.Abs(y-253)<14:
                Math.Abs(x-385)<26 && Math.Abs(y-350)<12;
            if(wet){
                float t=visit.Distance%17/17;
                for(int i=-3;i<=3;i++)
                    Box(x-cx+(int)(i*(3+3*t)),y-cy-(int)(t*(1-t)*(20+8*Math.Abs(i))),2,2,"c2f4ff");
            }
        }
        Trees(true,bridge);
        EveningCorners();
        VillageWeatherDetails(bridge);
        if(visit.Map==Visit.Place.Green){GreenLifeDetails();Festival();BridgeLight();}
        Sprinkle(bridge);
    }
    // Each fallen guardian brings a deeper blue evening until the blessing.
    (float Red,float Green,float Blue) Sky()
    {
        if(visit.Progress.Blessed)return (1.05f,1.02f,.94f);
        float t=Math.Min(1,visit.Fallen/7f);
        return (.97f-.41f*t,.97f-.33f*t,1-.08f*t);
    }
    void Evening()
    {
        var (red,green,blue)=Sky();
        frame.Evening(red,green,blue,0);
    }
    float CornerShade=>visit.Fallen>0 && !visit.Progress.Blessed?.3f+Math.Min(.3f,visit.Fallen*.043f):0;
    void Corners()
    {
        if(CornerShade is >0 and var dark)frame.Corners(dark);
    }
    // The same as Evening and then Corners, in one walk over the picture.
    void EveningCorners()
    {
        var (red,green,blue)=Sky();
        frame.Evening(red,green,blue,CornerShade);
    }
    void Sprinkle(bool bridge)
    {
        uint water=Canvas.Bits("c5e5f2");
        void Drop(int x,int y,float amount)=>frame.Tint(x,y,water,Canvas.Weight(amount));
        // World fixed weather wraps around the window.
        static int Across(double x)=>View.Left+Mathf.PosMod((int)x,View.Width);
        static int Down(double y)=>View.Top-7+Mathf.PosMod((int)y,View.Height+8);
        bool restored=visit.Progress.Blessed;
        if(restored){
            // Leave the homecoming and the first daylight minute clear.
            if(visit.Progress.Farewell<5 || morningClock%265<120)return;
            float shower=Math.Clamp(Math.Min(morningClock%265-120,265-morningClock%265)/24,0,1);
            for(int j=0;j<(int)(187*shower);j++){
                int y=Down(clock*93+137*j-cy);
                int x=Across(clock*11+j*57-cx);
                Drop(x,y,.39f);Drop(x,y+1,.23f);
            }
            return;
        }
        if(visit.Progress.Still)return;
        if(visit.Map==Visit.Place.Country && visit.Progress.Area is "greyhold" or "glacier" or "frostroad" or "watch" or "whitewood" or "frostpass" or "caverns" or "crystalabyss" or "tower" or "pass"){
            int flakes=visit.Progress.Area=="pass"?190:visit.Progress.Taken.Contains("glacier:Relic of Winter")?121:434;
            for(int j=0;j<flakes;j++){
                int y=Down(clock*(19+j%19)+j*83-cy);
                int x=Across(clock*(7+j%13)+j*41-cx+7*Math.Sin(clock+j));
                Drop(x,y,.75f);if(j%3==0)Drop(x+1,y,.55f);
            }
            return;
        }
        if(visit.Fallen>=2){
            float flash=clock%11;
            bool lightning=visit.Fallen>=3 && (flash<.08f || flash is >.19f and <.24f);
            if(lightning)frame.Wash(new Color(.81f,.91f,1),.24f*FlashPart);
            else if(visit.Map==Visit.Place.Country)frame.Wash(new Color(.05f,.06f,.16f),visit.Fallen*.061f);
        }
        bool roofed=false;
        Roofed(ref roofed);
        if(roofed)return;
        // In the famine the rain comes straight down. Nothing blows the wheat over.
        int slant=visit.Starving && visit.Map!=Visit.Place.Mill?0:1;
        // Five speeds, five lengths and two strengths of drop, each worked out once.
        Span<int> falls=stackalloc int[5],weights=stackalloc int[5*7*2];
        for(int k=0;k<5;k++){
            falls[k]=(int)(clock*(115+k*17));
            for(int j=0;j<3+k;j++)for(int near=0;near<2;near++)
                weights[(k*7+j)*2+near]=Canvas.Weight((.18f+.36f*j/(3+k))*(near==0?1:.68f));
        }
        var pixels=frame.Pixels;
        int wide=frame.Width,high=frame.Height;
        for(int i=0;i<187+visit.Fallen*224;i++){
            int k=i%5,fall=falls[k],near=i%3==0?0:1;
            int y=View.Top-7+Mathf.PosMod(i*193+fall-cy,View.Height+8)+frame.OffsetY;
            int x=View.Left+Mathf.PosMod(i*83-cx-slant*fall/5,View.Width)+frame.OffsetX;
            for(int j=0;j<3+k;j++){
                int u=x-slant*j/4,v=y+j;
                if((uint)u>=(uint)wide || (uint)v>=(uint)high)continue;
                ref uint at=ref pixels[v*wide+u];
                at=Canvas.Mix(at,water,weights[(k*7+j)*2+near]);
            }
        }
        void Ripple(int x,int y){
            float age=(clock*1.6f+x*.17f)%1;
            int r=1+(int)(age*5);
            float alpha=.8f*(1-age);
            x-=cx;y-=cy;
            Drop(x-r,y,alpha);Drop(x+r,y,alpha);
            for(int i=1-r;i<r;i++){
                Drop(x+i,y+1,alpha);Drop(x+i,y-1,alpha*.6f);
            }
        }
        if(bridge){Ripple(463,252);Ripple(485,254);Ripple(496,250);Ripple(636,243);}
        else if(visit.Map==Visit.Place.Green){Ripple(331,376);Ripple(412,259);Ripple(578,346);Ripple(100,523);}
    }
    static readonly string[] terrain="river shallows banks bridge inn".Split();
}
