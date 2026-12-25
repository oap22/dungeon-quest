using System;
using System.Collections.Generic;
using Godot;

public abstract partial class CountryLayer : Node2D
{
    /// <summary>What paints the lands of this chapter. It runs on other threads too, so it must not touch the node.</summary>
    internal abstract Func<LandFacts,Image,Terrain> Painter {get;}
}
/// <summary>Everything that the ground of a land depends on. A painter may ask for nothing else.</summary>
/// <param name="Shut">The pass is closed.</param>
/// <param name="Two">At least two guardians have fallen.</param>
/// <param name="Still">The sea has gone out. Chapter III knows.</param>
/// <param name="Open">The door of the desert is open. Chapter III knows this too.</param>
/// <param name="Dark">The candles of the city are out. Chapter IV knows.</param>
readonly record struct LandFacts(string Area,bool Blessed,bool CastleOpen,bool Shut,bool Sylvaran,bool Varkun,bool Two,bool Still=false,bool Open=false,bool Dark=false);
/// <summary>The finished ground of a land, with what its painter noted down on the way.</summary>
internal sealed record Terrain(Image Picture)
{
    /// <summary>Open water where the sea may sparkle. Empty inland.</summary>
    internal Vector2I[] Glints=Array.Empty<Vector2I>();
    /// <summary>The Flooded Quarter with the sea in its street.</summary>
    internal Image Risen;
    internal bool[] Ice;
    internal void Dispose(){Picture.Dispose();Risen?.Dispose();}
}

public partial class Room
{
    partial void DrawPassage();
    partial void KeepStands(Action<int,Action> stand);
    partial void WealdLife(string area);
    partial void Stairway(string area);
    partial void HollowEyes();
    partial void WealdStands(string area,Action<int,Action> stand);
    partial void CityStands(Action<int,Action> stand);
    partial void CityLife();
    partial void ThirdFacts(ref LandFacts facts);
    partial void FourthFacts(ref LandFacts facts);
    // The land that is on the screen, and its picture.
    Terrain ground;
    Image landscape;
    readonly Dictionary<int,Func<LandFacts,Image,Terrain>> painters=new();
    Several<LandFacts,Terrain> lands;
    /// <summary>The lands that were seen last, and those that other threads have painted ahead. One takes 4 to 8 MB.</summary>
    Several<LandFacts,Terrain> Lands
    {
        get {
            if(lands!=null)return lands;
            var tree=art["tree"];
            // Another thread only looks at the numbers.
            Canvas.Read(tree);
            return lands=new(4,facts=>painters[Visit.Country(facts.Area).Chapter](facts,tree),land=>land.Dispose());
        }
    }
    LandFacts LandNow(string area)
    {
        var progress=visit.Progress;
        LandFacts facts=new(area,progress.Blessed,progress.CastleOpen,visit.ShutPass(area),
            Array.IndexOf(progress.Victories,"Sylvaran")>=0,Array.IndexOf(progress.Victories,"Varkun")>=0,progress.Victories.Length>=2);
        ThirdFacts(ref facts);FourthFacts(ref facts);
        // The scene of a chapter names its painter.
        int chapter=Visit.Country(area).Chapter;
        if(!painters.ContainsKey(chapter)){
            var section=GD.Load<PackedScene>(Campaign.Scene(chapter)).Instantiate<CountryLayer>();
            painters[chapter]=section.Painter;
            section.Free();
        }
        return facts;
    }
    void DrawCountry()
    {
        if(visit.Chamber!=null){DrawHall();return;}
        var district=visit.Current;
        // The scenery can change even while the camera stays in town.
        var progress=visit.Progress;
        ground=Lands.For(LandNow(progress.Area));
        landscape=ground.Picture;
        frame.Show(landscape,cx,cy);
        DrawWindows();
        // Everything that stands in the street is drawn in the order of its feet.
        standing.Clear();
        void Stand(int y,Action draw)=>standing.Add((y,draw));
        string area=visit.Progress.Area;
        if(area is "deepwood" or "graveyard" or "mines" or "glassdunes" or "glacier" or "hollow")Stairway(area);
        if(area=="deepwood")HollowEyes();
        WealdStands(area,Stand);
        if(district.Chapter==4)CityStands(Stand);
        if(area=="elderhollow")Stand(225,()=>{
            int a=497-cx,b=225-cy;
            Box(a-29,b-58,58,31,"3f2630");
            Box(a-27,b-56,54,24,"6d4436");
            for(int j=-1;j<=1;j++)ItemIcons.Draw(frame,"potion",a+j*17,b-46);
            Person("Elowen","12",497,225);
            Box(a-31,b-11,62,13,"452532");Box(a-30,b-10,60,6,"bb8251");Box(a-30,b-10,60,1,"e0ac74");Box(a-30,b-3,60,4,"87513c");
        });
        if(area=="gardens" && progress.SevenDream)Stand(190,()=>LongDoor(320-cx,198-cy,true));
        if(area=="ironhaven")Stand(215,()=>Anvil(500-cx,215-cy));
        if(area=="elderhollow")Stand(196,()=>{
            // The post stands behind the barrels, so draw them again in front of it.
            InnSign(313-cx,200-cy);
            frame.BlitRect(landscape,new(286,186,52,24),new(286-cx,186-cy));
        });
        else if(district.Settlement)Stand(214,()=>InnSign(357-cx,214-cy));
        if(area=="greyhold"){
            Stand(286,()=>Person("Hilda","15",312,286));
            Stand(211,()=>Person("Oren","03",454,211));
            if(visit.Progress.InsigniaReturned)
                for(int i=0;i<5;i++)Diamond(294+i*8-cx,298-cy,"c1e3fa");
        }
        if(visit.Local=="Iris")Stand(250,()=>{
            int x=531-cx,y=250-cy;
            frame.CastBlock(x-16,y,32,12,30);
            for(int i=0;i<70;i++){
                int half=10+i/11;
                string c=(i/15)%2==0?"c9af90":"97483b";
                Box(x-half-1,y-70+i,half*2+2,1,"2b2230");
                Box(x-half,y-70+i,half*2,1,c);
                Box(x-half,y-70+i,half/2,1,(i/15)%2==0?"ecd8b4":"bf6650");
                Box(x+half/3,y-70+i,half-half/3,1,(i/15)%2==0?"97806f":"6e3335");
            }
            Box(x-4,y-15,8,15,"2b2230");Box(x-3,y-14,6,14,"6d4436");
            Box(x-15,y-88,30,18,"342d40");Box(x-10,y-86,20,12,visit.Progress.Lighthouse?"ffed93":"4d5965");
            Box(x-1,y-86,2,12,"342d40");Box(x-16,y-72,32,3,"8b7f86");
            for(int j=0;j<15;j++){Box(x-j-1,y-103+j,j*2+3,1,"2b2230");Box(x-j,y-103+j,j*2+1,1,"8d3a35");Box(x-j,y-103+j,j,1,"c75d47");}
        });
        if(visit.Local=="Zahra")Stand(249,()=>{
            int x=526-cx,y=245-cy;
            frame.CastBlock(x-17,y+3,34,10,24);
            Oval(x,y,22,8,"685446");Box(x-17,y-12,34,13,"a97e50");Box(x-17,y-12,34,3,"dcb47a");Box(x+9,y-9,8,10,"86603f");
            Box(x-10,y-43,14,30,"c5a776");Box(x-10,y-43,4,30,"e6cb98");Box(x,y-43,4,30,"97794f");Oval(x-4,y-50,8,10,"deb875");
            if(visit.Progress.Taken.Contains("tomb:Relic of Memory")){
                Oval(x,y+4,30,7,"216680");Oval(x,y+3,25,4,"46a7ae");
                for(int i=0;i<5;i++)Box(x+7,y-29+(int)(visit.Time*20+i*7)%31,2,3,"bdffff");
            }
            Stroke(x,y-40,x+14,y-31,5,"e6c590");Oval(x+15,y-25,5,6,"cead77");Box(x+10,y-21,10,10,"bd935c");
        });
        if(visit.Local!="")Stand(285,()=>Person(visit.Local,visit.Local switch{"Maren"=>"03","Zahra"=>"05","Iris"=>"12","Freya"=>"06","Rowan"=>"17",_=>"07"},498,285));
        if(district.Chapter==5)KeepStands(Stand);
        standing.Sort((a,b)=>a.Y.CompareTo(b.Y));
        foreach(var (y,draw) in standing)if(y<=visit.Feet.Y)draw();
        DrawPassage();
        if(district.Chapter==4)CityLife();
        WealdLife(area);
        Hero();
        foreach(var (y,draw) in standing)if(y>visit.Feet.Y)draw();
        Sprinkle(false);
        DrawHealth();
    }

    readonly List<(int Y,Action Draw)> standing=new();
    void InnSign(int x,int y)
    {
        frame.CastBlock(x-2,y,5,3,14);
        Box(x-3,y-3,8,4,"2a1f28");Box(x-2,y-3,6,3,"6d6266");Box(x-2,y-3,6,1,"a09290");
        Box(x-2,y-45,6,43,"2f1f24");Box(x-1,y-44,4,42,"8a5a3c");Box(x-1,y-44,1,42,"d09a62");
        Box(x-3,y-42,33,4,"2f1f24");Box(x-2,y-41,31,2,"a56f48");Box(x-2,y-41,31,1,"dba66c");
        foreach(int a in new[]{x+7,x+25})Box(a,y-38,1,4,"b8a894");
        Box(x+3,y-34,27,16,"2f1f24");Box(x+4,y-33,25,14,"7a4b36");Box(x+4,y-33,25,1,"c98f5c");Box(x+4,y-20,25,1,"4c2e2b");
        Label("INN",x+8,y-30,"gold");
        Box(x-1,y-52,4,8,"2f1f24");Oval(x+1,y-49,4,5,"ffac47");Oval(x+1,y-50,2,3,"fff6ae");Box(x-3,y-55,9,2,"2f1f24");
        frame.Glow(x+1,y-45,30,26,Canvas.Ink("ff9a3c"),.26f);
    }
    void Anvil(int x,int y)
    {
        frame.CastBlock(x-13,y,26,7,14);
        Oval(x,y,18,5,"251d28");
        Box(x-13,y-18,26,19,"2b2028");Box(x-12,y-17,24,17,"764234");Box(x-12,y-17,7,17,"9c6144");Box(x+5,y-17,7,17,"54302b");
        Box(x-13,y-13,26,3,"3c3e4d");Box(x-13,y-5,26,3,"3c3e4d");
        Box(x-9,y-23,18,7,"2b2c3a");Box(x-8,y-23,15,6,"4f5262");Box(x-8,y-23,4,6,"7a7e8e");
        Box(x-19,y-29,38,7,"23232f");Box(x-23,y-28,5,3,"23232f");Box(x-18,y-28,36,5,"4a4d5e");
        Box(x-22,y-28,40,1,"cfd0cc");Box(x-18,y-27,36,1,"858a98");
        Box(x-9,y-31,17,3,"c8431e");Box(x-9,y-31,17,1,"ffb347");Box(x-3,y-31,6,1,"fff0b0");
        frame.Glow(x,y-28,26,16,Canvas.Ink("ff7a2c"),.3f);
    }
    // The way down to a secret hall lies flush with the road.
    void SunkenStair(int x,int y,bool open=true)
    {
        frame.Contact(x,y-6,37,15);
        Box(x-32,y-24,64,34,"241f2a");
        foreach(int side in new[]{-1,1})for(int j=0;j<4;j++){
            int a=x+side*27-5,b=y-23+j*8;
            Box(a,b,10,7,"77696b");Box(a,b,10,2,"ab9a8e");Box(a+7,b+2,3,5,"574b55");
        }
        for(int i=0;i<5;i++){int a=x-22+i*9;Box(a,y-24,8,5,"8d7d78");Box(a,y-24,8,1,"c4b19c");}
        for(int j=0;j<6;j++){
            int b=y-18+j*4,half=21;
            Box(x-half,b,half*2,4,j switch{0=>"14121d",1=>"1c1925",2=>"292430",3=>"3a323c",4=>"4e434a",_=>"645659"});
            if(j>0)Box(x-half,b,half*2,1,j switch{1=>"25202d",2=>"3a333e",3=>"544850",4=>"706066",_=>"96847c"});
        }
        Box(x-32,y+6,64,5,"3a323c");Box(x-31,y+6,62,3,"85766f");Box(x-31,y+6,62,1,"b9a691");
        if(!open)return;
        Diamond(x,y-27,"f7c26d");
        frame.Glow(x,y-20,30,18,Canvas.Ink("f7b04d"),.22f);
    }
}
