using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// The Frostbound Reach. Something as big as the valley lies under Mirror Lake.
// You never see it move. You only see that it has moved.
public sealed partial class Visit
{
    internal const string Flags="bundle of flags",IceLens="ice lens";
    /// <summary>The queen who kept the ice is dead. The lake is clear to the bottom, and nothing lies under it.</summary>
    internal bool LakeClear=>Progress.Victories.Contains("Ylvara") || Progress.Taken.Contains("glacier:Relic of Winter");
    /// <summary>Clear ice, with something below it.</summary>
    internal bool OnDarkIce=>Map==Place.Country && Progress.Area is "watch" or "caverns";
    /// <summary>Where the shape can lie, by the middle of the part that shows.</summary>
    internal static readonly Vector2[] ShapeSpots={new(330,268),new(410,150),new(604,262),new(410,410),new(470,262)};
    internal const float SquallEvery=11,SquallLength=1.3f;
    internal int ShapePlace {get;private set;}
    /// <summary>Where the shape lay before, oldest first. Whoever carries the flags puts one down each time.</summary>
    internal readonly List<Vector2> ShapeMarks=new();
    float lakeTime;
    int shapeMoves;
    bool shapeMoved;
    /// <summary>Snow blows over the ice and hides it, from 0 to 1. The shape is somewhere else when it ends.</summary>
    internal float Squall=>!OnDarkIce || LakeClear?0:MathF.Max(0,1-MathF.Abs(lakeTime-(SquallEvery-SquallLength))/SquallLength);

    void StepShape(float dt)
    {
        // In a fight the snow stays away and the shape lies still.
        if(!OnDarkIce || LakeClear || Band!=null)return;
        lakeTime+=dt;
        if(!shapeMoved && lakeTime>=SquallEvery-SquallLength){shapeMoved=true;MoveShape();}
        if(lakeTime>=SquallEvery){lakeTime=0;shapeMoved=false;}
    }
    void MoveShape()
    {
        if(Holds(Flags)){
            ShapeMarks.Add(ShapeSpots[ShapePlace]+new Vector2(shapeMoves%3*11-11,shapeMoves%2*14-7));
            if(ShapeMarks.Count>6)ShapeMarks.RemoveAt(0);
        }
        // Always another place than the last one.
        NextPlace();
    }
    static readonly int[] shapeWay={1,0,3,2,4,0,2,1,3,4};
    /// <summary>Where it will lie next.</summary>
    internal int NextShape=>shapeWay[shapeMoves%shapeWay.Length];
    void NextPlace(){ShapePlace=NextShape;shapeMoves++;}
    void StartShape()
    {
        ShapeMarks.Clear();lakeTime=0;shapeMoved=false;
        if(OnDarkIce)NextPlace();
    }

    static void ReachSights()
    {
        Oddments.Add(new(Flags,"greyhold",new(262,214),new[]{"A bundle of small red flags, tied with string. There is a note on it. \"For the lake. Take what you need.\"",
            "The bundle is smaller than it should be. They go through a lot of flags."},"I carry flags for the lake. I put one down each time the shape has moved."));
        Oddments.Add(new(IceLens,"tower",new(620,214),new[]{"A piece of ice, ground round and smooth. It does not melt in my hand.","I hold it over the snow, and I see the ground. I decide not to hold it over the lake. Then I do it anyway."},
            "The ice lens shows what is under my feet."));

        void Thing(string name,string area,float x,float y,float reach,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> here=null)=>
            Sights.Add(new(name,area,new(x,y),reach,tell,"",note,null,here));
        void Person(string name,string art,string area,float x,float y,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null)=>
            Sights.Add(new(name,area,new(x,y),34,(v,again)=>Array.ConvertAll(tell(v,again),line=>name+"|"+line),art,note));

        // 1. Northern Road and Whitewood. Everything here is asleep, and it looks rested.
        Thing("Signpost","frostroad",300,212,34,(v,again)=>new[]{"South, the Junction. North, Greyhold. One arm is blank, and it points straight down.",
            v.LakeClear?"Someone has turned it. Now it points up.":"There is no path down."},v=>v.LakeClear?"":"A signpost on the Northern Road has a blank arm that points down.");
        Thing("Frozen fox","whitewood",560,212,34,(v,again)=>v.LakeClear?new[]{"The ice is wet. The fox has closed one eye. I think it is dreaming."}:
            new[]{"A fox, in a block of ice, in the middle of a jump. It is not dead. It is not asleep either.","It is the only thing on this road that looks calm."},
            v=>v.LakeClear?"":"There is a fox frozen in the Whitewood. It is not dead.");

        // 2. Greyhold. It is only the light.
        Person("Ketil","15","greyhold",222,231,(v,again)=>v.Progress.Blessed?new[]{"I've taken all the flags in. Sixty-three. My wife is making a blanket."}:
            v.LakeClear?new[]{"Nothing under there today. So where do I put the flag? I walked until it felt right.","It was our own street. I didn't like that. I left it there."}:
            again?new[]{"No, I never looked where the line goes. Why? Did you?"}:
            new[]{"One flag every morning, right above it. So that we know. That's sixty-one now. They make a nice line.","Above what? Oh, nothing. It's only the light."},
            v=>v.LakeClear?"Ketil put his last flag in the middle of Greyhold.":"Ketil puts a flag above the shape each morning. The flags make a line, and it goes to the town.");
        Person("Marit","10","greyhold",628,231,(v,again)=>v.LakeClear?new[]{"You can see all the way down! There's a big smooth place at the bottom. Like where a dog slept."}:
            new[]{"When I skate, it doesn't do anything. When I stop and look, it's closer.","Mama says it's only the light."},
            v=>v.LakeClear?"There is a big smooth place at the bottom of the lake, like the bed of a dog.":"The shape under the ice comes closer when nobody looks.");
        Person("Torvald","14","greyhold",470,324,(v,again)=>v.Progress.Blessed?new[]{"Apples! On a tree! I had to ask what they were."}:
            v.LakeClear?new[]{"I dreamed last night. I am eighty-one, and I never had a dream before. Nobody here did.","I was lying on something very big, and it was turning over."}:
            again?new[]{"She said that whatever is frozen can't dream. We always thought she meant the potatoes."}:
            new[]{"In my family we have told this for three hundred years. We had summer here. Then the winter came, in one night, in June. The dragon made it. On purpose.","People threw stones at the sky. One woman didn't. She put on her coat, and she said thank you. We come from her."},
            v=>v.LakeClear?"Nobody in Greyhold ever had a dream until now.":"Torvald's family tells that the dragon made the winter on purpose. Whatever is frozen can't dream.");
        Thing("House with no door","greyhold",531,196,24,(v,again)=>new[]{"There is a step, and a mat, and a wall. No door. I walk around the house. No door.",
            v.LakeClear?"The mat is wet. Someone has wiped their feet.":"There is a light on inside. Everyone I ask says: \"What house?\""},
            v=>"A house in Greyhold has a step and a mat, but no door.");

        // 3. Mirror Lake.
        Thing("Look down","watch",330,272,40,(v,again)=>v.LakeClear?new[]{"I can see to the bottom. Stones, a boot, an old flag. There is nothing else down there.","I look for a long time."}:
            again?new[]{"It is not where it was. Nothing moved."}:
            new[]{"The ice is black, and very clear. There is something under it. I can't see where it ends.","Snow blows over the ice. When it is gone, the dark is somewhere else."},
            v=>v.LakeClear?"Mirror Lake is clear to the bottom. There is nothing under it.":"Something as big as the valley lies under Mirror Lake. I never see it move. I only see that it has moved.");
        Thing("The line of flags","watch",690,292,34,(v,again)=>new[]{"One flag for each morning. The old ones are pale, and far out on the lake. The new ones are here, by the road.",
            v.LakeClear?"There is no new one today.":"They do not go around. They come this way, a few steps each day."},v=>"The newest flags on the lake are the ones closest to Greyhold.");

        // 4. Up the mountain.
        Thing("Look back","frostpass",640,234,40,(v,again)=>v.LakeClear?new[]{"The lake is bright from up here, like an open eye. A long crack goes from the shore to the town."}:
            new[]{"From up here I can see the whole lake at once. The dark goes from one side to the other, and under the hills.","I was not looking at a thing in the lake. The lake is a window in the thing."},
            v=>v.LakeClear?"A crack goes from Mirror Lake to Greyhold.":"From the pass I saw that the shape is much bigger than the lake.");
        Thing("The watchman's book","tower",523,196,28,(v,again)=>new[]{"\"Shape at the north shore.\" \"Shape at the south shore.\" A line for each night, for years.",
            "The last line says: \"Shape not seen. Will look behind me.\""},v=>"The last watchman wrote: Shape not seen. Will look behind me.");
        Thing("Ice on the ceiling","caverns",560,232,40,(v,again)=>v.LakeClear?new[]{"The ice drips. Under my feet there is only rock."}:
            new[]{"The floor is ice here too, and there is something dark below. But the lake is a mile down the mountain.","I stamp on it, once. I don't do that again."},
            v=>v.LakeClear?"":"The shape is under the Glacial Caverns too, a mile above the lake.");
        Thing("Words on the gate","glacier",508,196,34,(v,again)=>new[]{"STAY COLD. The letters are as big as I am. Someone has scratched under it, small: \"please\".",
            v.LakeClear?"Water runs out of the letters.":"The bars are on the inside. The dragon can come out. She does not."},
            v=>v.LakeClear?"":"The words on the citadel gate say: Stay cold. The bars are on the inside.");

        // 5. The citadel.
        Thing("Window in the floor","glacier/0",96,212,46,(v,again)=>v.LakeClear?new[]{"Clear ice, and under it the mountain, going down. It is empty all the way."}:
            new[]{"There is ice in the middle of the floor, polished like a window. All the chairs in this place stand around it.","This was never a throne room. It was a watch."},
            v=>"There are windows of ice in the floor of the citadel. Somebody watched through them.");
        Thing("Made beds of ice","glacier/1",384,212,46,(v,again)=>new[]{"The guards lie in the ice with their hands folded. Nobody put them there. Their boots are next to the beds, in a row.",
            v.LakeClear?"One of them has turned on his side.":"They lay down by themselves, so that they would not dream."},v=>"The guards of the citadel froze themselves, so that they would not dream.");
        Thing("Card on the brazier","glacier/3",96,212,46,(v,again)=>new[]{"\"Do not light.\" There is a wax seal on it, and under the seal: \"However cold you are.\""},
            v=>"A card in the citadel said that the braziers must not be lit.");
        Thing("Tally","glacier/4",384,212,46,(v,again)=>new[]{"The dragon has scratched the winters into the stone. Three hundred and twelve.","The scratches get shallow at the end."},
            v=>"Ylvara counted three hundred and twelve winters.");
        Thing("Look under the ice","glacier/5",240,196,50,(v,again)=>new[]{"The ice is clear now, all the way down through the mountain. I look for the dark.","There isn't any."},
            v=>"When the dragon died, I looked for the shape under the ice. It was not there.",v=>v.LakeClear);
    }
}
