using System.Numerics;

public sealed partial class Visit
{
    internal bool AtLift=>Mill.Room==5 && Shrine?.Phase==Sanctuary.Move.Quiet &&
        Progress.Spring && !Memory && Vector2.Distance(Hero.Feet,Sanctuary.Altar)<34;
    internal static readonly Vector2[] Wheels={new(128,133),new(223,133),new(318,133)};
    internal static readonly Vector2 Coffer=new(401,171);
    static bool BehindBasins(Vector2 p)=>p.X>98 && p.X<350 && p.Y<150;
    Vector2 CacheFloor(Vector2 p)
    {
        p=Encounter.Inside(p);
        // Wheels and their basins fill the back wall. The doorway lane at y 151 stays open.
        if(BehindBasins(p)){
            if(Hero.Feet.X<=98 || Hero.Feet.X>=350)p.X=Hero.Feet.X;
            else p.Y=150;
        }
        var d=Vector2.Abs(p-Coffer);
        if(Progress.Sluices!=7 || d.X>=21 || d.Y>=13)return p;
        // Someone standing here while the coffer comes down can still walk out.
        var from=Vector2.Abs(Hero.Feet-Coffer);
        return from.X<21 && from.Y<13?p:Hero.Feet;
    }
    internal int AtWheel=>System.Array.FindIndex(Wheels,p=>Vector2.Distance(Hero.Feet,p)<33);
    internal const float LowerSeconds=2.2f;
    /// <summary>Seconds until the coffer reaches the floor. Zero once it has landed.</summary>
    internal float Lowering {get;private set;}
    internal bool UnderCoffer=>Progress.Sluices!=7 && Vector2.Distance(Hero.Feet,Coffer)<40;
    internal bool AtCache=>Progress.Sluices==7 && Lowering==0 && !Progress.Cache && Vector2.Distance(Hero.Feet,Coffer)<32;
    void OperateSluice()
    {
        if(Progress.Sluices!=7 && AtWheel>=0){
            // Each wheel also turns its neighbour across the central axle.
            Progress.Sluices^=AtWheel switch {0=>3,1=>2,_=>6};
            if(Progress.Sluices==7)Lowering=LowerSeconds;
        }else if(AtCache){
            Progress.Cache=true;
            GainGold(3);
            GainHeart();
            Progress.Health=Hero.Hearts;
        }
    }
}
