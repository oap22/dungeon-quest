using System;
using System.Numerics;

// What Willowbrook forgets. Each part of the story takes a larger thing: a name, a house, then a person.
// Nobody in the village notices. What was lost comes home when the story is over.
public sealed partial class Visit
{
    /// <summary>The village is whole again when the story is over.</summary>
    internal bool Restored=>Progress.Farewell==5;
    /// <summary>After Aldren: the miller's sign is blank wood, and people only say "the miller".</summary>
    internal bool NameLost=>Fallen>=1 && !Restored;
    /// <summary>After the Weald and the Peaks: the house with the blue door is a garden.</summary>
    internal bool HouseLost=>Fallen>=3 && !Restored;
    /// <summary>After the coast, the desert and the north: Nella. The bread still appears.</summary>
    internal bool BakerLost=>Fallen>=6 && !Restored;
    /// <summary>After Caelan the shops shut. The inn and Oswin's store stay open, because the story needs them.</summary>
    internal bool DoorsShut=>Fallen>=7 && !Progress.Blessed;

    /// <summary>Seconds since the traveller last took a step.</summary>
    internal float Stillness {get;private set;}
    /// <summary>The wheat goes on rustling for one second after the traveller stops.</summary>
    internal bool Rustling=>BesideWheat && Stillness<(Restored?.05f:1);
    /// <summary>After three guardians a few stalks lean in. After six a ring does. After seven the whole field does.</summary>
    internal bool WheatFew=>Fallen is >=3 and <6;
    internal bool WheatAll=>Fallen>=7;
    /// <summary>How far the wheat bends to the traveller, 0 to 1. The ring only closes on somebody who stands still.</summary>
    internal float WheatLean {get;private set;}
    bool BesideWheat=>Map==Place.Road && Feet.X>470 || Map==Place.Green && Feet.Y<215 || Map==Place.Riverside && Starving && Feet.Y>2330;
    Vector2 lastStep;
    void AgeWheat(float dt)
    {
        // This runs before the traveller moves, so it looks at the step before.
        Stillness=Feet!=lastStep?0:Stillness+dt;
        lastStep=Feet;
        bool bends=!Progress.Blessed && (WheatFew || WheatAll || Fallen==6 && Stillness>.35f);
        WheatLean=Math.Clamp(WheatLean+(bends?dt:-dt*1.6f)*.9f,0,1);
    }

    /// <summary>The carved stag on the green. Nobody remembers who made it.</summary>
    internal static readonly Vector2 Carving=new(440,432);
    internal static readonly Vector2 Boards=new(612,208),BreadStand=new(136,306),MillSign=new(344,121);

    string VillageTarget()
    {
        bool Near(Vector2 point,float r)=>Vector2.Distance(Feet,point)<=r;
        if(Map==Place.Bridge && !Progress.Blessed && Near(Boards,17))return "Boarded window";
        if(Map!=Place.Green)return "";
        if(Near(Carving,30))return "Old carving";
        if((Starving || BakerLost) && Near(BreadStand,18))return "Bread stand";
        if(NameLost && Near(MillSign,17))return "Mill sign";
        return "";
    }
    bool VillageTalk(string target)
    {
        switch(target){
            case "Boarded window":
                Say("Traveller","Somebody nailed this window shut. It faces the mill.");
                Say("Bram","There's a draft.");
                break;
            case "Old carving":
                Say("Traveller","An old stag. It has too many antlers, and they bend like fingers.");
                break;
            case "Bread stand" when Starving:
                Say("Voice inside","That one's for looking at.");
                break;
            case "Bread stand":
                Say("Traveller","Fresh bread. I didn't see anyone put it here.");
                break;
            case "Mill sign":
                Say("Traveller","There was a name on this sign. Now it is only wood.");
                break;
            case "Bakery" or "Apothecary" when DoorsShut:
                Say("Voice inside","We don't know you. Please go.");
                break;
            case "Blue door" when HouseLost:
                Say("Traveller","Flowers, and an empty bowl. I remember a blue door.");
                break;
            case "Neighbour" when HouseLost:
                Say("Voice inside","The garden? It was always a garden.");
                break;
            case "Bread" when Bread>=2:
                Say("Traveller","The oven is hot, and nobody is here. I have enough bread.");
                break;
            case "Bread" when Coins==0:
                Say("Traveller","The oven is hot, and nobody is here. I have no coin to leave.");
                break;
            case "Bread":
                Facing="n";
                Say("Traveller","The oven is hot, and nobody is here. An apron hangs on its hook.");
                pages.Enqueue(()=>{
                    Speaker="Traveller";Line="The loaves are one coin each.";
                    Options=new[]{new Reply("Leave a coin and take a loaf","It is still warm."),new Reply("Leave it","Who baked this?")};
                });
                break;
            default:return false;
        }
        Advance();
        return true;
    }
}
