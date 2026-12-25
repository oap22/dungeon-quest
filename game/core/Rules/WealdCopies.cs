using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// The Weald copies in wood whatever it felt above its roots, and gets one thing wrong each time.
// Real things from the village make a copy stop and look.
public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        // Real things that the traveller carries: a cup, a key and a shoe.
        public HashSet<string> Real {get;set;}=new();
    }
    internal const string TreeDoor="Door in a tree",FirstSign="Signpost",OddSign="Second signpost",Chairs="Chairs",Gap="Doorstep",
        Knock="Knock on the door",Guest="Someone by the fire",Sleepers="Wooden sleeper",EmptyBed="Empty bed";
    static readonly string[] copyNames={TreeDoor,FirstSign,OddSign,Chairs,Gap,Knock,Guest,Sleepers,EmptyBed};

    /// <summary>A real thing and the place where somebody left it.</summary>
    internal sealed record RealThing(string Name,string Area,Vector2 At,string Found);
    internal static readonly RealThing[] RealThings={
        new("cup","elderhollow",new(604,312),"A real cup, white and thin. Somebody left it out for the forest to look at."),
        new("key","mossroad",new(684,212),"A real key, on a nail beside the wooden door. It doesn't fit. There is no keyhole."),
        new("shoe","deepwood",new(566,218),"A real shoe, a small one. The wooden doors have all been set down facing it.")};
    internal bool Carries(string thing)=>Progress.Real.Contains(thing);
    RealThing ThingHere
    {
        get{
            foreach(var t in RealThings)if(t.Area==Progress.Area && !Carries(t.Name) && Vector2.Distance(Feet,t.At)<26)return t;
            return null;
        }
    }

    internal static readonly Vector2 DoorTree=new(708,214),SignOne=new(770,212),SignTwo=new(236,322),ChairSpot=new(646,322),GapSpot=new(724,214),
        GuestSpot=new(782,286);
    /// <summary>Doors that stand without houses along the Deepwood road. The lean is in pixels at the top.</summary>
    internal static readonly (Vector2 At,int Lean)[] StreetDoors={
        (new(334,68),2),(new(486,92),-3),(new(332,146),-2),(new(488,170),2),
        (new(138,322),-3),(new(196,326),2),(new(252,322),-2),(new(590,326),3),(new(646,322),-2)};
    /// <summary>Four rows of sleepers beside the last road. The rows get better towards the temple.</summary>
    internal static readonly (Vector2 At,int Row)[] SleeperBeds={
        (new(256,496),0),(new(328,500),0),(new(492,500),0),(new(564,496),0),
        (new(254,460),1),(new(327,464),1),(new(493,464),1),(new(566,460),1),
        (new(256,424),2),(new(328,428),2),(new(492,428),2),(new(564,424),2),
        (new(254,388),3),(new(327,392),3),(new(493,392),3),(new(566,388),3)};
    internal static readonly Vector2 LastSleeper=new(312,356),LastBed=new(510,356);
    /// <summary>Nothing carved moves again once the old tree has let go.</summary>
    internal bool CopiesStill=>GroveFreed || Progress.Blessed;
    bool LightShows=>Progress.Taken.Contains("grove:Ember Lantern");

    string CopyNear()
    {
        bool Near(Vector2 point,float r)=>Vector2.Distance(Feet,point)<r;
        if(ThingHere is {} thing)return "Take the "+thing.Name;
        switch(Progress.Area){
            case "mossroad":return Near(DoorTree,34)?TreeDoor:Near(SignOne,26)?FirstSign:Near(SignTwo,34)?OddSign:"";
            case "elderhollow":return Near(ChairSpot,46)?Chairs:Near(GapSpot,24)?Gap:"";
            case "deepwood":return Near(GuestSpot,76)?Guest:Array.Exists(StreetDoors,d=>Near(d.At,36))?Knock:"";
            case "grove":return Near(LastSleeper,40)?"Last sleeper":Near(LastBed,40)?EmptyBed:Array.Exists(SleeperBeds,b=>Near(b.At,42))?Sleepers:"";
        }
        return "";
    }
    /// <summary>How often somebody has knocked, and how long ago. The drawing plays the sound.</summary>
    internal int Knocks {get;private set;}

    bool CopyStory(string who)
    {
        void I(string line)=>Say("Traveller",line);
        if(ThingHere is {} thing && who=="Take the "+thing.Name){
            Progress.Real.Add(thing.Name);
            I(thing.Found);
            if(Progress.Real.Count==1)I("Set it down near a wooden thing, and see what the wooden thing does.");
            return true;
        }
        bool again=HeardFrom(who);
        switch(who){
            case TreeDoor:
                I("A door in a tree. It has hinges on both sides, so it can never open.");
                if(CopiesStill)I("The bark has started to grow over it.");
                else if(LightShows)I("In the lantern light the grain runs straight through the door and into the tree. It is all one piece.");
                break;
            case FirstSign:I("Elderhollow, straight ahead.");break;
            case OddSign:
                I("Another sign for Elderhollow. The letters are almost letters.");
                if(LightShows)I("In the lantern light the sign has no nails. The post grew it.");
                break;
            case Chairs:
                if(CopiesStill)I("A new chair. Four legs, all the same length. It is perfect.");
                else I(again?"The second chair still has five legs. No two are the same length.":"Two chairs beside the trees. One is a real chair. The other one has five legs.");
                if(LightShows)I(CopiesStill?"In the lantern light I can see the grain. It has no joints at all.":"In the lantern light I can see the grain. Nobody cut that second chair. It grew.");
                break;
            case Gap:
                I("A doorstep between two houses, and no house. The step is worn in the middle.");
                break;
            case Knock:
                Knocks++;
                I(CopiesStill?"I knock twice. Nothing knocks back.":(Knocks%3) switch{1=>"I knock twice. Something knocks back, three times.",
                    2=>"I knock twice. It knocks before I have finished.",_=>"I lift my hand. It knocks first."});
                if(!again)I("There is no house behind this door. I can walk around it.");
                break;
            case Guest:
                if(CopiesStill){
                    I("It stopped with one hand held out to the fire. The fingertips are burned.");
                    break;
                }
                if(!again){
                    I("Good evening. May I sit down?");
                    Say("Wooden guest","Good evening. May I sit down?");
                    I("It is made of wood. It has a cloak like mine.");
                }else{
                    Say("Wooden guest","Where did you get that cloak?");
                    I("Where did you get that...");
                    I("I had not said it yet.");
                }
                break;
            case Sleepers:
                int row=SleeperBeds.MinBy(b=>Vector2.DistanceSquared(b.At,Feet)).Row;
                I(row switch{0=>"A log with a line cut across it. The line may be a mouth.",1=>"It has arms now. One is longer than the other.",
                    2=>"It has hands and a face. I count six fingers.",_=>"This one has eyelids. It breathes out. I wait, and it does not breathe in."});
                break;
            case "Last sleeper":
                I("The last one. It wears a cloak like mine, with the same tear in the hem.");
                break;
            case EmptyBed:
                I("This bed is empty. It is just my size.");
                break;
            default:return false;
        }
        Progress.Asked.Add(who);
        return true;
    }
    static bool KnownCopy(string who)=>who=="Last sleeper" || Array.IndexOf(copyNames,who)>=0;

    // Things that lie on the ground during this fight. They are back in the pack when it ends.
    readonly List<(string Name,Vector2 At)> laid=new();
    Encounter laidIn;
    internal IReadOnlyList<(string Name,Vector2 At)> Laid=>laidIn!=null && Hero.Fight==laidIn && !laidIn.Cleared?laid:Array.Empty<(string,Vector2)>();
    /// <summary>Set to true if a wooden copy stands close enough to notice a thing at this place. It stops to look when asked.</summary>
    partial void ShowCopy(Vector2 at,bool now,ref bool noticed);
    string FreeThing=>Array.Find(RealThings,t=>Carries(t.Name) && !Laid.Any(l=>l.Name==t.Name))?.Name;
    internal string LurePrompt {
        get {
            if(Progress.Real.Count==0 || FreeThing is not {} thing || Hero.Fight is not {Cleared:false})return "";
            bool noticed=false;
            ShowCopy(Feet,false,ref noticed);
            return noticed?"Set down the "+thing:"";
        }
    }
    bool SetDown()
    {
        if(LurePrompt=="")return false;
        string thing=FreeThing;
        if(laidIn!=Hero.Fight){laid.Clear();laidIn=Hero.Fight;}
        laid.Add((thing,Feet));
        bool noticed=false;
        ShowCopy(Feet,true,ref noticed);
        return true;
    }
}
