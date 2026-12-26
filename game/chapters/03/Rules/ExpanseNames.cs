using System;
using System.Linq;
using System.Numerics;

// The Shattered Expanse. A city that was not built for people, with a name cut into every stone of it.
// The sand wears the names away, and when a name is gone, so is the person.
public sealed partial class Visit
{
    internal const string MeasuringCord="measuring cord",Chisel="chisel and name stones";
    internal const string OlderCity="tomb/6";
    const string LaylaStone="Cut the name on the stone",IdrisTag="Cut the name on the tag",BakerStone="A baker's stone";
    /// <summary>The guard is dead. The door that he watched is open, and something has walked out of it.</summary>
    internal bool DoorOpen=>Progress.Victories.Contains("Azhar") || Progress.Taken.Contains("tomb:Relic of Memory");
    internal bool InExpanse=>Map==Place.Country && (Progress.Area is "caravan" or "sunhaven" or "glassdunes" or "tomb" || Progress.Area.StartsWith("tomb/"));
    internal bool LaylaBack=>HeardFrom(LaylaStone);
    internal bool IdrisBack=>HeardFrom(IdrisTag);

    /// <summary>The number the cord always gives beside a hidden door.</summary>
    internal const int TruePaces=7;
    /// <summary>The cord lies near a door that nobody has found.</summary>
    internal bool CordAgrees
    {
        get {
            if(!Holds(MeasuringCord) || Map!=Place.Country)return false;
            if(HiddenDoor is {} door)return Vector2.Distance(Feet,door.At)<150;
            foreach(var (id,area) in SecretHomes)
                if(Chamber is null && area==Progress.Area && !Progress.Visited.Contains(id+"/0"))return Vector2.Distance(Feet,Stair)<130;
            return false;
        }
    }
    /// <summary>What the cord measures at this stop. It is another number each time, except beside a hidden door.</summary>
    internal int Paces(int stop)
    {
        if(CordAgrees)return TruePaces;
        int number=2+(stop*37+Progress.Area.Length*11)%47;
        return number==TruePaces?49:number;
    }

    static void ExpanseSights()
    {
        Oddments.Add(new(Chisel,"caravan",new(676,214),new[]{"A chisel, and a bag of flat stones to try it on. It lies next to a stone with half a name.",
            "Whoever had it stopped in the middle of a letter."},"With the chisel I can cut a worn name again."));
        Oddments.Add(new(MeasuringCord,"glassdunes",new(604,216),new[]{"A cord with a knot for every pace. I measure the road. Nineteen. I measure it again. Thirty-one.",
            "The cord is fine. It is the road."},"The measuring cord gives a new number each time I stop. Near a hidden door it always gives seven."));

        void Thing(string name,string area,float x,float y,float reach,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> here=null)=>
            Sights.Add(new(name,area,new(x,y),reach,tell,"",note,null,here));
        void Person(string name,string art,string area,float x,float y,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> here=null)=>
            Sights.Add(new(name,area,new(x,y),34,(v,again)=>Array.ConvertAll(tell(v,again),line=>line.Contains('|')?line:name+"|"+line),art,note,null,here));

        // 1. Caravan Road. Stones with names stand along it, and someone is missing from the camp.
        Thing("Name stones","caravan",458,210,30,(v,again)=>new[]{"A row of stones, with a name on each. No dates, and no graves. Only names.",
            v.DoorOpen?"More of them are blank than before.":"Some are blank. Not empty. Worn. The sand does it."},
            v=>"Stones with names stand all along the Caravan Road. The sand wears the names away.");
        Thing("Door in the sand","caravan",604,208,28,(v,again)=>v.DoorOpen?new[]{"The slab is gone. I look in. There is no other side."}:
            new[]{"A door, with no house. It is twice as tall as me, and I would have to go through it sideways.","The step in front of it comes up to my knee."},
            v=>v.DoorOpen?"":"There are doors in the desert that are too tall and too thin for people.");
        Thing("Place at the fire","caravan",238,212,32,(v,again)=>v.LaylaBack?new[]{"Nine carts went through here, and somebody left the tenth."}:
            new[]{"Someone was sitting here. The cup is full. The tea has sand in it.","The oxen are still tied up. They look at the empty seat."});
        Thing("Worn stone","caravan",548,208,26,(v,again)=>new[]{"This stone is nearly blank. There is one letter left. L.","With a chisel, I could follow the dents."},
            v=>v.LaylaBack?"":"On the Caravan Road, one stone has only an L left.",v=>!v.Holds(Chisel) && !v.LaylaBack);
        Thing(LaylaStone,"caravan",548,208,26,(v,again)=>new[]{"One letter is left, and dents where the others were. I follow the dents. L, A, Y, L, A.","Layla|Is it my turn to drive?"},
            v=>"I cut the name Layla into her stone again. Then she was there.",v=>v.Holds(Chisel) && !v.LaylaBack);
        Person("Layla","12","caravan",512,212,(v,again)=>v.Progress.Blessed?new[]{"I found the others! They say they waited for me. They say they never knew why they were waiting."}:
            v.DoorOpen?new[]{"Someone used to read my name out loud, every night, a long way off. I think that is why I was only half gone.","Nobody read it last night."}:
            again?new[]{"I will stay close to my stone, if it's all the same to you."}:
            new[]{"I only sat down for a moment. Where is everyone? There were ten carts.","It wasn't dark, and it wasn't sleep. It was like a word that you can't find. I was the word."},
            v=>v.DoorOpen?"Layla says that someone read her name aloud every night. Now nobody does.":"",v=>v.LaylaBack);

        // 2. Sunhaven. They wear their names, and they live in somebody else's doors.
        Person("Yusra","10","sunhaven",222,231,(v,again)=>v.Progress.Blessed?new[]{"Everybody knows everybody today! Ask me a name. Any name!"}:
            v.DoorOpen?new[]{"Somebody very tall was at our door last night. He had to bend down three times.","He could not read my tag. So I read it to him."}:
            new[]{"This is my tag. I cut it myself! Every morning, because the sand takes it.","If it's gone, your mother calls you to breakfast, and stops in the middle."},
            v=>v.DoorOpen?"Yusra read her name to somebody very tall.":"In Sunhaven everyone wears a tag, and cuts their name into it again each morning.");
        Person("Hakim","15","sunhaven",322,322,(v,again)=>v.Progress.Blessed?new[]{"My father's stone is by the well. I can read it from here."}:
            v.DoorOpen?new[]{"The king lies down at last, they say. He read his names aloud in there every night. I could hear it from my bed. Like rain.","It was so quiet last night. I got up, and closed all the doors."}:
            again?new[]{"The doors were here before us. We only made them smaller."}:
            new[]{"My father cut names for the king. All day, all his life. He said the king had them cut on the inside of the wall as well.",
                "I asked him, who reads the inside of a wall? He said, nobody should."},
            v=>v.DoorOpen?"Azhar read his names aloud in his tomb every night. Now it is quiet.":"Hakim's father cut names for King Azhar, on the inside of the wall too.");
        Person("Blank tag","14","sunhaven",640,213,(v,again)=>new[]{again?"Does it say anything yet?":"What does mine say? It was deep this morning. I felt it with my thumb.",
            "I should be somewhere. It is early, and it is hot, and my hands smell of bread."},
            v=>v.IdrisBack?"":"One tag in Sunhaven is blank. Its owner smells of bread, and does not know who they are.",
            v=>!v.IdrisBack && !(v.Holds(Chisel) && v.HeardFrom(BakerStone)));
        // The same person, once the traveller has a chisel and has read the baker's stone.
        Person(IdrisTag,"14","sunhaven",640,213,(v,again)=>new[]{"Blank tag|What does mine say?","Traveller|I cut it slowly. I, D, R, I, S. A baker. They wait for you at home.","Idris|Idris. I'm Idris! ...The bread! I left the bread in!"},
            v=>"I cut the name Idris into the blank tag, and the baker remembered.",v=>!v.IdrisBack && v.Holds(Chisel) && v.HeardFrom(BakerStone));
        Person("Idris","14","sunhaven",640,213,(v,again)=>v.DoorOpen && !v.Progress.Blessed?new[]{"I bake one more than we need now. In the morning it is gone. The bites are so narrow."}:
            new[]{"It burned, all of it. It was the best morning of my life.","I cut it deeper now. And I say it out loud when I knead. Idris, Idris, Idris."},
            null,v=>v.IdrisBack);
        Thing("Small door","sunhaven",491,196,24,(v,again)=>v.DoorOpen?new[]{"The bricks are out. All of them, up to the roof. They are stacked beside the wall, very neatly.","The footprints stop here. Long, narrow feet, going in."}:
            new[]{"There is a small wooden door at the bottom of a very tall one. The rest is filled in with bricks.","The bricks are ours. The door is not. The handle is where my face is."},
            v=>v.DoorOpen?"The long footprints go to a tall door in Sunhaven. Its bricks are out.":"Every door in Sunhaven is a small door inside a tall one.");

        // 3. Glass Dunes. The way does not add up.
        Thing(BakerStone,"glassdunes",250,210,32,(v,again)=>new[]{"The sand has turned this one over, so the name is still sharp.","Idris. Baker of Sunhaven. They wait for him at home."},
            v=>v.IdrisBack?"":"A stone in the Glass Dunes says: Idris, baker of Sunhaven.");
        Thing("Look through the tall door","glassdunes",526,204,28,(v,again)=>v.DoorOpen?new[]{"I look through it. The road on the other side is empty now. There are prints on it."}:
            new[]{"Through the door I see the same road. Somebody stands on it, with my pack, and looks through a door.","I turn around. There is a door behind me. There was not."},
            v=>v.DoorOpen?"":"Through a tall door in the Glass Dunes I saw somebody with my pack.");
        Thing("Count the turns","glassdunes",700,240,34,(v,again)=>new[]{"I go around the big rock. Right, right, right, right. Then I should be back at my own footprints.",
            again?"Five times, today.":"I am. But the rock is on the other side."},v=>"In the Glass Dunes, four turns to the right do not bring you back.");

        // 4. The tomb. The king had every wall of it cut.
        Thing("High steps","tomb",312,198,30,(v,again)=>v.DoorOpen?new[]{"Prints on the steps. Whoever made them did not have to climb."}:
            new[]{"The small gate is for the king's people. The frame around it is much older, and goes all the way up.","The old steps come up to my waist. Someone has cut little steps into them."},
            v=>v.DoorOpen?"":"The gate of the tomb stands inside a much older and taller one.");
        Thing("The king's own hand","tomb",508,198,32,(v,again)=>new[]{"Names, from the bottom to the top. I can see where he sat, and where he had to stand on something.",
            v.DoorOpen?"The lowest rows are already smooth.":"The oldest are beautiful. The last ones shake."},
            v=>v.DoorOpen?"":"Azhar cut every name he knew into stone, with his own hand.");
        Thing("Wall of names","tomb/0",96,212,46,(v,again)=>new[]{"On the walls, on the floor, on the jars. Salma. Omar. Omar's donkey. Nobody was too small.",
            "Between them there are smooth places. I put my hand on one, and I feel sorry. I don't know for whom."},
            v=>"Every stone in the tomb has a name on it. There are smooth places in between.");
        Thing("Rows without a name","tomb/1",384,212,46,(v,again)=>new[]{"A list, cut into the floor. A name, the day it was cut, and the day it was gone.",
            "The oldest rows have only the two days."},v=>"Azhar kept a list of the names that the sand took.");
        Thing("Behind the mirror","tomb/2",96,212,46,(v,again)=>new[]{"There is a name on the back of the mirror, cut the wrong way around.","It is for someone who looks out of it."});
        Thing("Cup","tomb/3",96,212,46,(v,again)=>new[]{"A clay cup, as long as my arm and as thin as my wrist. There are dents in it for the fingers.","I put my hand on it. There is one dent left over."},
            v=>"The cups in the older city are made for six fingers.");
        Thing("Smooth wall","tomb/4",Arena.Right-6,145,34,(v,again)=>new[]{"The names stop here. This piece of wall is as smooth as an egg, and as tall as a door.",
            v.Holds(MeasuringCord)?"I measure to it. Seven. I measure again. Seven.":"There was a name here once. I can feel it with my thumb."},
            v=>v.Progress.Opened.Contains(OlderCity)?"":"A piece of wall in the Royal Passage has lost its name. It is as tall as a door.",v=>v.Hidden(OlderCity) && !v.Holds(Chisel));
        Thing("Cut the name on the wall","tomb/4",Arena.Right-6,145,34,(v,again)=>{
            v.Progress.Opened.Add(OlderCity);
            v.Rewards.Add(new("star",1,0,"A hidden room","The wall reads its own name, and remembers that it is a door."));
            return new[]{"I feel for the dents with my thumb, and I cut along them. I can't read what I write."};
        },v=>"I cut the name of a wall in the Royal Passage again. It was a door.",v=>v.Hidden(OlderCity) && v.Holds(Chisel));
        Thing("Doors with no floor","tomb/6",96,56,46,(v,again)=>new[]{"A street. Doors on both sides, up and up, with no floor in front of them.","They were not lazy. They did not need one."},
            v=>"Behind the Royal Passage is a street of a much older city.");
        Thing("Table in the street","tomb/6",240,56,46,(v,again)=>new[]{"The table is as high as my chin. Six chairs, and a cup in front of each one.",
            v.DoorOpen?"One chair is pushed back.":"All the chairs are pushed in. There is no dust on them."});
        Thing("Azhar's last work","tomb/6",384,56,46,(v,again)=>new[]{"The king's names stop in the middle of this wall. The chisel is still in the last one.",
            "He did not cut names on this side to remember them. He cut them like you pile chairs against a door."},
            v=>"Azhar's names were not only for remembering. He piled them up against a door.");
        // 5. What the guard watched.
        Thing("Open door","tomb/5",240,34,40,(v,again)=>new[]{"There is a door behind the place where he sat. It was a wall before. It is open, and it is taller than the room.",
            "Footprints come out of it. None go in."},v=>"There is an open door behind Azhar's seat. Footprints come out of it.",v=>v.DoorOpen);
        Thing("The last blank stone","tomb/5",96,212,46,(v,again)=>new[]{"One stone was still blank, when I came in. Now it has a name.","The letters are old and full of sand. It is my name."},
            v=>"The last blank stone in the tomb has my name on it. The letters are old.",v=>v.DoorOpen);
    }
}
