using System.Numerics;

public sealed partial class Visit
{
    internal bool AtLift=>Mill.Room==5 && Shrine?.Phase==Sanctuary.Move.Quiet &&
        Progress.Spring && !Memory && Vector2.Distance(Hero.Feet,Sanctuary.Altar)<34;
    internal static readonly Vector2[] Wheels={new(128,121),new(223,121),new(318,121)};
    internal static readonly Vector2 Coffer=new(401,171);
    Vector2 CacheFloor(Vector2 p)
    {
        p=Encounter.Inside(p);
        var d=Vector2.Abs(p-Coffer);
        return d.X<21 && d.Y<13?Hero.Feet:p;
    }
    internal int AtWheel=>System.Array.FindIndex(Wheels,p=>Vector2.Distance(Hero.Feet,p)<33);
    internal bool AtCache=>!Progress.Cache && Vector2.Distance(Hero.Feet,Coffer)<32;
    void OperateSluice()
    {
        if(Progress.Sluices!=7 && AtWheel>=0){
            // Each wheel also turns its neighbour across the central axle.
            Progress.Sluices^=AtWheel switch {0=>3,1=>2,_=>6};
        }else if(AtCache && Progress.Sluices==7){
            Progress.Cache=true;
            Coins+=3;
            Hero.ChangeHealth(1);
            Progress.Health=Hero.Hearts;
        }
    }
}
