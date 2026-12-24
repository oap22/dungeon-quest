using System;
using System.Linq;
using System.Numerics;

// The Drowned Coast. The tide does not follow the moon. The sea comes in when something breathes out.
public sealed partial class Visit
{
    internal const string TideBell="tide bell",NamePlates="name plates";
    const string Swept="The sea";
    static readonly string[] coastRoads={"saltroad","salthaven","quarter","shoals","graveyard","undertow"};
    /// <summary>The last breath in, held since the guardian of the coast died. The sea lies flat.</summary>
    internal bool SeaStill=>Progress.Victories.Contains("Nerath") || Progress.Taken.Contains("undertow:Relic of the Tides");
    internal bool OnCoast=>Map==Place.Country && Array.IndexOf(coastRoads,Progress.Area)>=0;
    internal bool Breathes=>OnCoast && !SeaStill;

    // One breath: the wind goes out, stops, comes in and stops again.
    internal const float OutEnds=8,InStarts=10.5f,InEnds=14.5f,BreathLength=16,WaveStarts=9;
    /// <summary>Seconds into this breath. It waits while somebody talks or fights.</summary>
    internal float BreathTime {get;private set;}
    bool swept;
    /// <summary>The wind has stopped and is about to turn.</summary>
    internal bool Hush=>Breathes && BreathTime is >=OutEnds and <InStarts;
    /// <summary>The wind over the sand, from -1 (out, to the deep) to 1 (in, to the town).</summary>
    internal float Wind=>!Breathes?0:BreathTime<OutEnds?-MathF.Min(1,MathF.Min(BreathTime+.4f,OutEnds-BreathTime)):
        BreathTime is >=InStarts and <InEnds?MathF.Min(1,MathF.Min(BreathTime-InStarts,InEnds-BreathTime)*2):0;
    /// <summary>The bell of the Flooded Quarter rings by itself before the sea comes in. A tide bell in the pack rings along earlier.</summary>
    internal bool BellRings=>Breathes && (Progress.Area=="quarter"?BreathTime>=(Holds(TideBell)?3:5) && BreathTime<InStarts:Holds(TideBell) && BreathTime>=OutEnds-2 && BreathTime<InStarts);
    /// <summary>How far down the street the sea has come, from the north. Nothing below this line is wet.</summary>
    internal float WaveFront=>!Breathes || Progress.Area!="quarter" || BreathTime<WaveStarts?-20:
        BreathTime<InStarts?-20+560*(BreathTime-WaveStarts)/(InStarts-WaveStarts):
        BreathTime<InEnds?540:540-560*(BreathTime-InEnds)/(BreathLength-InEnds);
    internal const float WestRoof=345,EastRoof=468;
    /// <summary>The street of the Quarter lies between two rows of roofs.</summary>
    internal static bool InStreet(Vector2 p)=>p.X is >WestRoof and <EastRoof;

    void StepBreath(float dt,ref Vector2 delta)
    {
        if(!Breathes)return;
        if(swept){
            swept=false;
            if(!HeardFrom(Swept)){
                Progress.Asked.Add(Swept);
                Say("Traveller","The sea picks me up, and puts me down where I came in. It did not even get my hair wet.");
                Say("Traveller","The bell rings first. When I hear it, I get up on a roof.");
                Advance();
            }
            return;
        }
        // Nobody has to read the tide in the middle of a fight.
        if(Band!=null)return;
        BreathTime=(BreathTime+dt)%BreathLength;
        if(Progress.Area!="quarter")return;
        float front=WaveFront;
        if(front<0)return;
        if(!InStreet(Feet)){
            if(InStreet(Feet+delta))delta.X=0;
            return;
        }
        if(Feet.Y>=front)return;
        swept=true;
        delta=Vector2.Zero;
        BreathTime=0;
        ToDistrict("quarter",new(410,470),"n");
    }
    // The first bell in the Quarter comes early enough to meet it on the way through.
    void StartBreath()=>BreathTime=Progress.Area=="quarter"?2:0;

    static void CoastSights()
    {
        Oddments.Add(new(TideBell,"saltroad",new(652,288),new[]{"A small bell on a hook. It has no clapper.","It rings anyway. Then the wind turns."},
            "The tide bell rings before the breath turns."));
        Oddments.Add(new(NamePlates,"shoals",new(640,222),new[]{"Each chair has a brass plate on the back, with a name. I take them. Someone in town may want them.","Wenna. Josse. Maren."},
            "I took three name plates from the chairs on the sea floor. Wenna, Josse and Maren."));

        void Thing(string name,string area,float x,float y,float reach,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> there=null)=>
            Sights.Add(new(name,area,new(x,y),reach,tell,"",note,there));
        // When the wind turns, the whole town stops talking until it is over.
        void Person(string name,string art,float x,float y,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null)=>
            Sights.Add(new(name,"salthaven",new(x,y),34,(v,again)=>Array.ConvertAll(tell(v,again),line=>name+"|"+line),art,note,v=>!v.Hush));

        Thing(Swept,"quarter",0,0,0,(v,again)=>Array.Empty<string>(),v=>v.SeaStill?"":"In the Flooded Quarter a bell rings before the sea comes in. The roofs are safe.");

        // 1. Windward Cliffs. The sea is not there.
        Thing("Look for the sea","saltroad",250,228,36,(v,again)=>v.SeaStill?new[]{"There it is. Flat, like a plate. There is not one wave on it."}:
            new[]{"I look for the sea, and there is only sand. It goes all the way out.","There is a dark line at the end of it. It could be water. It could be the place where the sand stops."},
            v=>v.SeaStill?"The sea is back. It does not move at all.":"The sea has gone out much too far. The boats lie on the sand.");
        Thing("Boat on its side","saltroad",566,228,34,(v,again)=>v.SeaStill?new[]{"It floats again. It does not rock."}:
            new[]{"The boat lies on its side. Its rope is still tied to the post, and pulled tight.","The rope points out to the deep. The sea did not go down. It was pulled."});
        Thing("Feel the wind","saltroad",136,228,34,(v,again)=>v.SeaStill?new[]{"No wind. I wet my finger, and hold it up. Nothing."}:
            new[]{"The wind blows out for a long time. Then it stops. Then it blows in.","It is warm when it blows in. It smells of fish."},
            v=>v.SeaStill?"":"The wind on the coast blows out, stops, and blows in. It never misses a turn.");

        // 2. Salthaven. Everybody counts.
        Person("Nettie","10",222,231,(v,again)=>v.Progress.Blessed?new[]{"I stopped counting. Mother says I may sleep in my own bed again.","I got to nine thousand."}:
            v.SeaStill?new[]{"Two hundred. Two hundred and one. Two hundred and two.","Why is everyone dancing? It isn't finished yet."}:
            new[]{"A hundred and ninety-eight. A hundred and ninety-nine. Two hundred. Now it turns!","In is two hundred. Out is two hundred. Yesterday it was ninety."},
            v=>v.SeaStill?"Nettie still counts at the door. She is past two hundred.":"Salthaven counts the wind. In is two hundred, out is two hundred. One day it was only ninety.");
        Person("Wenna","14",322,322,(v,again)=>v.Holds(NamePlates) && !again?new[]{"That is my name. Where did you find it?","On a chair? Down there? No, dear. I have never been down there.","...Don't look at my shoes."}:
            v.SeaStill?new[]{"Listen to that. Nothing! We are going to sing all night."}:
            new[]{"When the wind turns, we stop talking. You should too. It is only polite.","It can hear the difference between wind and people."},
            v=>v.SeaStill?"":"When the wind turns, the whole town of Salthaven stops talking until it is over.");
        Person("Josse","16",628,231,(v,again)=>v.Progress.Blessed?new[]{"My hands don't hurt any more. I can't think why they did."}:
            v.SeaStill?new[]{"They say it's dead, and they dance. Good. Good.","I woke up last night with my hands flat on the floor. I was pressing. My arms still hurt."}:
            new[]{"My grandfather was a diver. He saw the big one, down there. Eight arms, he said, and it needs all of them for one thing.",
                "He never told us what. He put his hands flat on the table, like this, and pushed.","He would not let go until my mother took the plates away."},
            v=>v.SeaStill?"":"Josse's grandfather saw the big one in the deep. He said it needs all of its arms for one thing. He pressed his hands flat on the table.");
        Thing("Marks on the wall","salthaven",506,198,26,(v,again)=>new[]{"Lines, cut in fives. Rows and rows of them, all over the wall and the door.",
            v.SeaStill?"The last row goes on, around the corner and down to the floor. Nobody has drawn a line through it.":"Someone counts every breath. One row is much shorter than the others."},
            v=>"The doors of Salthaven are full of counting marks.");

        // 3. The Flooded Quarter.
        Thing("Bell rope","quarter",318,328,34,(v,again)=>v.SeaStill?new[]{"The rope hangs still. The bell has not rung since."}:
            new[]{"Nobody holds the rope. It moves by itself, a little before the wind turns.","The bell rings, and the sea comes. The sea never comes first."},
            v=>v.SeaStill?"":"The bell in the Flooded Quarter rings by itself before the sea comes in.");
        Thing("Wet line","quarter",512,328,30,(v,again)=>v.SeaStill?new[]{"The line of weed is dry now. It is higher than my head."}:
            new[]{"There is a line of weed on the wall, higher than my head. It is still dripping."});

        // 4. Pilgrim's Causeway. Three chairs that face the deep.
        Thing("Three chairs","shoals",640,222,44,(v,again)=>v.SeaStill?new[]{"Someone has turned the chairs around. They face the town now."}:
            new[]{"Three kitchen chairs on the sea floor. They face the deep. The seats are wet, and one is warm."},
            v=>v.SeaStill?"The chairs on the sea floor have been turned. They face the town.":"There are three kitchen chairs on the sea floor. They face the deep.");
        Thing("Wet footprints","shoals",452,328,34,(v,again)=>new[]{"Bare feet, and wet. They start at the chairs, and they go to the town.","There are no footprints that go back."},
            v=>v.SeaStill?"":"Wet footprints go from the chairs to Salthaven. None go back.",v=>!v.SeaStill);
        Thing("Window in the sand","shoals",232,232,36,(v,again)=>v.SeaStill?new[]{"The light is still on, under the water."}:
            new[]{"A window, flat in the sand, with a lamp behind it. I kneel down and look in.","A kitchen, full of water. Someone inside closes the curtain."},
            v=>"There are lit windows in the sea floor.");

        // 5. The cathedral, and the arms that hold it down.
        Thing("Arm in the sand","undertow",318,214,40,(v,again)=>v.SeaStill?new[]{"There are long dents in the roof, where something held on."}:
            new[]{"I thought that it was a wall. Then I see the round marks along it. Each one is as big as a table.","It goes up out of the sand, over the roof, and presses down. It does not move. It is working."},
            v=>v.SeaStill?"":"Huge arms come out of the sand and press down on the Sunken Cathedral.");
        Thing("The floor moves","undertow/0",96,60,44,(v,again)=>v.SeaStill?new[]{"I stand still, and I wait for the floor. It does not move."}:
            new[]{"The floor goes up a little, and goes down a little. I move with it, like in a boat.","There is no water under a cathedral."},
            v=>v.SeaStill?"":"The floor of the Sunken Cathedral goes up and down, all the time.");
        Thing("Benches","undertow/1",96,40,44,(v,again)=>new[]{"All the benches are bolted down with their seats to the floor.","The people here did not look up when they prayed. They lay down, and listened."},
            v=>"The benches in the cathedral all face down, to the floor.");
        Thing("Crack in the floor","undertow/4",96,212,44,(v,again)=>v.SeaStill?new[]{"No air comes out, and none goes in. I wait for a long time."}:
            new[]{"Warm air comes out of the crack, for a long time. Then it goes back in, and pulls at my hair."});
        Thing("Dents in the floor","undertow/5",240,70,60,(v,again)=>new[]{"Eight long dents in the stone, where his arms lay.","The stone between them is bent up. Something pushed from the other side."},
            v=>"In the lowest room, the stone is bent up between the marks of eight arms.");
        Thing("Numbers in the deck","blackwake/0",96,60,46,(v,again)=>new[]{"Numbers, cut into the deck. In, two hundred. Out, two hundred. A crew did this for years. Then nobody relieved them.",
            v.SeaStill?"The last number is not finished. Someone is still cutting it.":"The last number is not finished."},
            v=>"The crew of the Blackwake cut the breaths of the sea into the deck. The last number is not finished.");
    }
}
