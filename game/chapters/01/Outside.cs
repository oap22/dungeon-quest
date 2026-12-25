using Godot;
using System;

public partial class Room
{
    // Some districts of the old capital keep the rain out.
    partial void Roofed(ref bool roofed);
    void Outline(string key,int x,int y,Rect2I source)
    {
        var img=art[key];
        var color=new Color("ffdd78");
        for(int j=0;j<source.Size.Y;j++)for(int i=0;i<source.Size.X;i++){
            if(img.GetPixel(source.Position.X+i,source.Position.Y+j).A<.4f)continue;
            int a=x+i-cx,b=y+j-cy;
            frame.FillRect(new(a-1,b-1,3,3),color);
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
        // Rooms end with the traveller. Flames, steam and lifted arms go below him.
        if(visit.Counter!="")ShopLife();else if(visit.Map==Visit.Place.Inn)TavernLife();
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
        var source=art[id].GetRegion(crop);
        for(int level=0;level<=10;level++){
            var layer=(Image)source.Duplicate();
            for(int y=0;y<crop.Size.Y;y++)for(int x=0;x<crop.Size.X;x++){
                var c=source.GetPixel(x,y);
                if(c.A==0 || (id=="tree"? y>=60 : c.G<=c.R || c.G<=c.B))continue;
                c.A*=1-level*.052f;
                layer.SetPixel(x,y,c);
            }
            art[id+level]=layer;
        }
        source.Dispose();
    }
    void Trees(bool foreground,bool bridge)
    {
        var feet=visit.Feet;
        void Draw(string key,int x,int y,int left,int top,int radius,int height){
            if((feet.Y<y)!=foreground)return;
            float edge=Math.Min(radius+12-Math.Abs(feet.X-x),feet.Y-y+height);
            float fade=Math.Clamp(edge/20,0,1);
            fade*=Math.Clamp((y-feet.Y)/12,0,1);

            SwayingTree(key,(int)Math.Round(10*fade),left,top);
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
            for(int j=0;j<deep;j++)g.Tint(x,318+j,Canvas.Ink("12142b"),.5f-.4f*j/deep);
        }
        g.BlendRect(art["bridge"],new(0,0,720,318),Vector2I.Zero);
        // Water darkens below the arch. The parapet shades the road surface.
        var piers=Canvas.Covered(art["bridge"]);
        var arch=Canvas.Ink("0c1a30");
        for(int y=262;y<300;y++)for(int x=140;x<330;x++)
            if(!piers[y*720+x])g.Tint(x,y,arch,.55f*(1-(y-262)/68f));
        for(int x=98;x<372;x++)for(int j=0;j<5;j++)
            g.Tint(x,205-(int)(9*MathF.Sin((x-98)/274f*MathF.PI))+j,Canvas.Ink("14152c"),.34f-j*.06f);
        g.Cast(art["west"],new(0,0,182,176),new(0,0),176,.34f,.24f);
        g.Cast(art["east"],new(278,0,190,174),new(278,0),174,.34f,.24f);
        WornStep(g);
        g.CastBlock(438,196,206,62,44,.4f);
        // The porch side of the inn and the lane share worn earth and loose stones.
        for(int x=440;x<645;x++){
            if(x is >522 and <570)continue;
            g.Tint(x,200,Canvas.Ink("14152c"),.3f);g.Tint(x,201,Canvas.Ink("14152c"),.2f);
        }
        Lay("inn");
        InnEaves(g);
        if(roadsideState.Boarded){BoardedWindow(g,587,150);InnSign(g);}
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
        waterWidth=g.Width;
        openWater=new bool[g.Width*g.Height];
        var banks=Canvas.Covered(art["banks"]);
        for(int y=0;y<g.Height;y++)g.MarkWater(openWater,y,91,390,banks,piers);
        return g;
    }
    // Feet have worn the corners between the lane and the steps round.
    void WornStep(Canvas g)
    {
        var earth=new Canvas(art["banks"]);
        for(int x=476;x<606;x++)for(int y=188;y<222;y++){
            if(x is >=520 and <563)continue;
            int away=x<520?520-x:x-562;
            // The edge steps in clusters, like every other edge of the lane.
            int bite=Hash(x/5+(Hash(x/11,8)&1),17)%5-2;
            float edge=(x<520?199+away*.42f:196+away*.36f)+bite*.9f+4*(Noise(x,y,7)-.5f);
            if(y<edge-3 || y>(x<520?218:209))continue;
            var c=earth.GetPixel(x,y+28);
            // A puddle lies in that strip. Take dry ground from beside it.
            for(int k=1;k<9 && c.B>c.R*.9f;k++)c=earth.GetPixel(x+k*9,y+28-k%3);
            if(c.B>c.R*.9f)continue;
            bool shade=Noise(x,5,9)>.52f;
            if(y<edge && Hash(x/3,y)%5<2)continue;
            g.SetPixel(x,y,y<edge?Canvas.Ink((x/3+y)%3==0?"5f6a38":"6e5a38"):y<edge+2 && shade?c.Darkened(.2f):c);
        }
        // Grass and two pebbles lean over the edge.
        foreach(var (x,y) in new[]{(481,217),(490,211),(499,208),(507,204),(572,201),(584,205)})Tuft(g,x,y,Hash(x,45));
        Rock(g,495,212,3,2);Rock(g,513,205,3,2);
    }
    // The roof hangs over all four sides of the wall, as on the houses of the green.
    static void InnEaves(Canvas g)
    {
        const int left=439,right=644,top=34,eave=109,foot=196;
        var night=Canvas.Ink("14152c");
        for(int y=top;y<eave;y++)for(int i=0;i<4;i++){
            g.SetPixel(left-4+i,y,g.GetPixel(left+4+i,y));
            var c=g.GetPixel(right-8+i,y);
            g.SetPixel(right+i,y,i==3?c.Lerp(night,.45f):c.Lerp(night,.16f));
        }
        for(int x=left-4;x<right+4;x++){
            Dab(g,x,top-3,1,1,"2a2438");
            Dab(g,x,top-2,1,1,(x-left+8)%9==0?"5a3c50":x<590?"c08a84":"946470");
            Dab(g,x,top-1,1,2,(x-left+8)%9==0?"4a3548":x<590?"94646c":"70495a");
            if(x<left || x>=right)continue;
            // Night blue below the eave, in steps that follow the wall.
            for(int j=0;j<6;j++)g.Tint(x,eave+j,night,j<2?.5f:j<4?.34f:.18f);
        }
        for(int y=eave;y<foot;y++)for(int i=0;i<8;i++)g.Tint(right-1-i,y,night,i<4?.34f:.18f);
        // The gable stands out from the roof and shades the tiles on its right.
        for(int y=46;y<102;y++){
            int slope=545+(int)((y-44)*.81f)+3;
            for(int i=0;i<8;i++)g.Tint(slope+i,y,night,i<4?.46f:.24f);
        }
        // So does the chimney.
        for(int y=58;y<72;y++)for(int i=0;i<6;i++)if(i<y-54)g.Tint(610+i,y+2,night,.34f);
    }
    // The sign hangs on its bracket in front of the boards and shades their ends.
    void InnSign(Canvas g)
    {
        for(int y=144;y<162;y++)for(int x=612;x<636;x++)
            if(x>633 || y>159)g.Tint(x,y,Canvas.Ink("0e1024"),.4f);
        g.BlendRect(art["inn"],new(612,142,22,18),new(612,142));
        Dab(g,611,144,1,16,"14101c");Dab(g,611,160,23,1,"14101c");
        for(int j=0;j<3;j++)g.Tint(612,142+j,Canvas.Ink("14101c"),.2f);
    }
    // Rain has lifted the river over the low bank. The lane stays dry.
    static void Flood(Canvas g)
    {
        for(int x=0;x<720;x++){
            int edge=288+(int)(Noise(x,1,46)*12+Noise(x,2,11)*5);
            for(int y=edge;y<360;y++){
                int deep=y-edge;
                if(deep<2){g.Tint(x,y,Canvas.Ink(deep==0?"a9cfcf":"24414f"),.75f);continue;}
                float cover=Math.Min(.86f,.5f+deep*.012f);
                g.Tint(x,y,Canvas.Ink(Noise(x,y*3,31)>.55f?"2f6375":"28566b"),cover);
                if(Hash(x/9,y)%23==0)g.Tint(x,y,Canvas.Ink("8fbcc0"),.6f);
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
            WillowRiver();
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
                for(int j=0;j<9;j++)for(int i=-34;i<36;i++)frame.Tint(x+i+3,y-40+j,Canvas.Ink("12142b"),.5f-j*.05f);
                for(int i=0;i<7;i++){
                    Box(x-34+i*10,y-61,10,18,i%2==0?"964434":"deb870");
                    Box(x-34+i*10,y-59,10,5,i%2==0?"b4584a":"f3d79a");
                    Oval(x-29+i*10,y-43,5,4,i%2==0?"743534":"b68651");
                }
                Box(x-35,y-63,72,3,"3c2529");Box(x-35,y-63,72,1,"a87248");
                for(int j=0;j<34;j++){
                    int a=Hash(j,51)%720+(int)(4*MathF.Sin(clock+j)),b=306+Hash(j,52)%50;
                    if(a is >90 and <376)continue;
                    for(int i=0;i<5+j%7;i++)frame.Tint(a+i-cx,b-cy,Colors.LightCyan,.3f);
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
            if(cy+View.Bottom>586)for(int i=0;i<96;i++){
                float seconds=4+i%4,at=clock/seconds+Hash(i,94)%83/83f;
                int turn=(int)at;
                float age=at-turn;
                Glint(8+Hash(i*3+turn,95)%880+(int)((age-.5f)*14),560+Hash(turn*7+1,i+96)%78,4+i%5,age,.3f);
            }
            if(cx+View.Right>840)EastWater();
            RainRings(44,0,550,900,88);RainRings(34,896,0,150,640);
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
        Evening();Corners();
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
        frame.Grade(red,green,blue);
    }
    void Corners()
    {
        if(visit.Fallen>0 && !visit.Progress.Blessed)frame.Vignette(.3f+Math.Min(.3f,visit.Fallen*.043f));
    }
    void Sprinkle(bool bridge)
    {
        var water=new Color("c5e5f2");
        void Drop(int x,int y,float amount)=>frame.Tint(x,y,water,amount);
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
        for(int i=0;i<187+visit.Fallen*224;i++){
            int fall=(int)(clock*(115+i%5*17));
            int y=Down(i*193+fall-cy);
            int x=Across(i*83-cx-slant*fall/5);
            int length=3+i%5;
            for(int j=0;j<length;j++)
                Drop(x-slant*j/4,y+j,(.18f+.36f*j/length)*(i%3==0?1:.68f));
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
