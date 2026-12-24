using System;
using System.Numerics;

internal sealed partial class ThirdTrial
{
    internal string HallName=>World.Chamber.Name;
    internal bool High=>World.Progress.HighTide;
    internal bool Sentinel=>Species=="Bronze Sentinel";
    internal bool ShieldGone;
    internal float Platform;
    internal bool Pulling;
    bool released;
    internal bool Released {
        get=>released;
        private set {
            released=value;
            if(value)World.Progress.Devices.Add(World.Progress.Area);
        }
    }
    internal static bool IsDevice(string name)=>name is "Drowned Crypt" or "Choir Balcony" or "Starwell"
        or "Hall of Mirrors" or "Royal Passage" or "Warm Watch" or "Storm Stair";
    internal Vector2 ChartPoint=>Vector2.Lerp(new(342,93),Visit.Plinth,Platform);
    internal static readonly Vector2 Wheel=new(240,145);
    internal static readonly Vector2 Chain=new(174,96);
    internal static readonly Vector2 Cleat=new(163,145);
    internal bool Nearby(Vector2 p,float radius=28)=>Vector2.Distance(World.Hero.Feet,p)<radius;
    internal override bool Allows(Visit.Hall next)
    {
        if(HallName=="Grand Nave"){
            if(next.X<0)return !High;
            if(next.X>0)return High;
        }
        if(HallName=="Drowned Crypt" && next.X==-2)return World.Has("Crypt chain");
        if(HallName=="Choir Balcony" && next.X==2)return World.Has("Choir bridge");
        return true;
    }
    internal override bool Sealed=>!Released && IsDevice(HallName);
    void SetDevice()
    {
        released=World.Progress.Devices.Contains(World.Progress.Area) ||
            World.Chamber.Object!="" && World.Has(World.Chamber.Object);
        if(Released)Platform=1;
        if(HallName is not ("Grand Nave" or "Choir Balcony"))return;
        Battle.Boundary=WaterBoundary;
        // A prior version had no water collision in the two wing entrances.
        if(WaterBoundary(World.Feet)!=World.Feet)
            World.Hero.PullTo(HallName=="Grand Nave"?Wheel:Cleat,400);
    }
    Vector2 WaterBoundary(Vector2 p)
    {
        var q=Visit.FloorPoint(p);
        bool crossing=Math.Abs(q.Y-145)<24;
        if(HallName=="Grand Nave"){
            if(!crossing || High)q.X=Math.Max(168,q.X);
            if(!crossing || !High)q.X=Math.Min(312,q.X);
        }else if(!Released)q.X=Math.Min(176,q.X);
        else if(q.X>176 && q.X<316 && !crossing)q.Y=Math.Clamp(q.Y,122,168);
        return q;
    }
    string DevicePrompt {
        get {
            if(HallName=="Grand Nave" && Nearby(Wheel))return High?"Drain nave":"Flood nave";
            if(Released || Pulling)return "";
            return HallName switch {
                "Drowned Crypt" when Nearby(Chain,52)=>"Hook chain",
                "Choir Balcony" when Nearby(Cleat)=>"Hook pontoon",
                "Starwell" when Nearby(ChartPoint,76)=>"Reel in chart",
                _=>PuzzlePrompt
            };
        }
    }
    bool UseDevice()
    {
        switch(DevicePrompt){
            case "Flood nave":case "Drain nave":World.Progress.HighTide=!High;return true;
            case "Hook chain":Released=true;return true;
            case "Hook pontoon":case "Reel in chart":Pulling=true;return true;
            default:return UsePuzzle();
        }
    }
    void StepDevice(float dt)
    {
        if(Puzzle){StepPuzzle(dt);return;}
        if(!Pulling)return;
        Platform=Math.Min(1,Platform+dt*.88f);
        if(Platform>=1){Pulling=false;Released=true;}
    }
    string ShieldPrompt=>!ShieldGone && World.Tidehook && Nearby(Battle.Foes[0].Enemy,98)?"Strip shield":"";
    internal Vector2 AnchorTip=>Vector2.Lerp(Battle.Foes[0].Enemy,Target,Math.Clamp(1-Math.Abs(Clock-2.2f)/.85f,0,1));
    void SentinelStep(Foe f,float dt)
    {
        if(ShieldGone)Strike(f,WeaponCombat.For(World.Gear.Item(20)).Damage);
        // The anchor waits while there is nobody to see, or no name for the throw.
        if(Clock<=dt && !Battle.Starts(f)){Clock=0;return;}
        if(Clock<.55f)Target=Battle.Seen(World.Hero.Feet);
        if(Clock>1.35f && Nearby(AnchorTip,16))Hit(f.Enemy);
        if(Clock>=3.2f)Clock=0;
    }
}
