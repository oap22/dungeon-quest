using System;
using System.Linq;
using System.Numerics;

// The Ashen Peaks. The mine goes down into a body made of night sky, and everything in it keeps one slow beat.
public sealed partial class Visit
{
    internal const string WarmStone="warm stone",StarIron="star iron",DarkGlass="dark glass";
    const string HiddenBridge="mines/7";
    /// <summary>Places where the beat can be felt.</summary>
    internal bool InPeaks=>Map==Place.Country && (Progress.Area is "pass" or "ironhaven" or "mines" || Progress.Area.StartsWith("mines/"));
    /// <summary>Seconds from one beat to the next. Nothing slows it down once the last room is quiet.</summary>
    internal float BeatSeconds=>MinesCooled?1.05f:1.7f;
    /// <summary>How deep the traveller is inside the mountain, from 0 on the road to 3 above the sky.</summary>
    internal static int Depth(string area)=>area switch{"mines/0" or "mines/1"=>1,"mines/2" or "mines/3" or "mines/4"=>2,"mines/5" or "mines/6" or "mines/7"=>3,_=>0};
    /// <summary>How strongly the warm stone answers, from 0 to 1. It answers to hidden rooms everywhere, not only here.</summary>
    internal float StonePull {
        get {
            if(!Holds(WarmStone) || Map!=Place.Country)return 0;
            float Near(Vector2 at,float far)=>Math.Clamp(1-Vector2.Distance(Feet,at)/far,0,1);
            if(HiddenDoor is {} door)return .25f+.75f*Near(door.At,240);
            foreach(var (id,area) in SecretHomes)if(Chamber is null && area==Progress.Area && !Progress.Visited.Contains(id+"/0"))
                return Near(Stair,260);
            return 0;
        }
    }

    static void PeaksSights()
    {
        Oddments.Add(new(WarmStone,"pass",new(612,216),new[]{"Snow all around it, and none on it. The stone is warm.","It beats in my hand. Slowly. Like something asleep."},
            "The warm stone beats. It beats faster near a hidden room."));
        Oddments.Add(new(DarkGlass,"ironhaven",new(590,216),new[]{"A piece of black glass, for looking into the furnace.","I look at the sky through it. One star is still there. It closes, and opens again."},
            "The dark glass shows which stars are eyes."));
        Oddments.Add(new(StarIron,"mines",new(196,212),new[]{"A lump of ore, tied down with a rope. It pulls at the rope, up.","I cut the rope and hold on. It wants to fall into the sky."},
            "The star iron falls up. It could lift something heavy."));

        void Thing(string name,string area,float x,float y,float reach,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> there=null)=>
            Sights.Add(new(name,area,new(x,y),reach,tell,"",note,there));
        void Person(string name,string art,string area,float x,float y,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null)=>
            Sights.Add(new(name,area,new(x,y),34,(v,again)=>Array.ConvertAll(tell(v,again),line=>name+"|"+line),art,note));

        // 1. The pass. Snow lies on everything except the rock itself.
        Thing("Bare rock","pass",226,214,34,(v,again)=>new[]{"Snow on the road, and none on the rock. I put my hand on it.",
            v.MinesCooled?"It is hot now.":"It is warm. Like the side of a cow."});
        Thing("Stand still","pass",716,226,36,(v,again)=>v.MinesCooled?new[]{"I stop. The ground does not wait for me. It goes faster than I walk."}:
            new[]{"I stop walking. Something goes on without me. Thump. Thump.","My steps were in time with it. I don't know since when."},
            v=>v.MinesCooled?"The mountain beats faster than it did.":"There is a slow beat in the ground on the way to Ironhaven.");

        // 2. Ironhaven. Someone is missing from every list, and nobody asks who.
        Person("Gunnar","06","ironhaven",684,227,(v,again)=>v.Progress.Blessed?new[]{"Twelve down, twelve up. I counted them at the lift myself.","...Yes. Twelve."}:
            v.MinesCooled?new[]{"The fire is out! The crew goes down again in the morning.","I ordered thirteen lamps. I don't know why I wrote thirteen."}:
            new[]{"We send down twelve. Some nights we count thirteen.","No, nobody is missing. That's the trouble. One too many, that's not something you send a search for.",
                "The mines are north. The fire started at the very bottom. Can you put it out?"},
            v=>v.MinesCooled?"":"Ironhaven sends twelve miners down. Some nights thirteen come up.");
        Person("Dag","16","ironhaven",552,224,(v,again)=>v.MinesCooled?new[]{"I can't keep up today. My arm wants to go faster than the iron does."}:
            new[]{"Good rhythm, isn't it? Everyone in town hammers like this. Nobody taught us.","Try it. Hit the anvil off the beat. ...You can't, can you?"},
            v=>"Everyone in Ironhaven hammers in the same slow time. Nobody taught them.");
        Person("Sigrid","14","ironhaven",166,228,(v,again)=>v.Progress.Blessed?new[]{"I had a word for it once. A belt? A hand? Something you put around a thing, so that it stays small.","It's gone, dear. Mind the step."}:
            v.MinesCooled?new[]{"You killed the snake. So they tell me. It lay in a ring, didn't it? All the way round.","My grandmother drew it like that. A ring, and a light inside. She never drew it with its mouth open.","Is it louder, or am I old?"}:
            new[]{"My grandmother drew the snake for us, in the ash. Always in a ring. Always asleep.","There was a light in the middle of the ring. I asked her which of them was the bad one.",
                "I don't remember what she said. Isn't that silly? I remember that she cried."},
            v=>v.MinesCooled?"":"Sigrid's grandmother drew the snake in a ring around a light. She would not say which one was the bad one.");
        Person("Siv","10","ironhaven",366,322,(v,again)=>v.MinesCooled?new[]{"I can't skip any more. The ground goes too fast."}:
            new[]{"I don't need anyone to count for me when I skip. The ground does it.","One. One. One. One."});
        Thing("Door with no number","ironhaven",343,202,24,(v,again)=>new[]{"Every door here has a number. This one has a clean square where a number was.",
            again?"I knock. A chair moves. Nobody comes.":"There is a lamp on inside, and a plate on the table. Nobody I ask knows who lives here."},
            v=>"One door in Ironhaven has no number. Nobody asks why.");
        Thing("Lamp hooks","ironhaven",748,226,34,(v,again)=>new[]{"Thirteen hooks for thirteen lamps. Twelve have a name under them.",
            v.MinesCooled?"All thirteen lamps are lit.":"The last hook has no name. Its lamp is the only one that is lit."},
            v=>"The lamp rack in Ironhaven has thirteen hooks and twelve names.");

        // 3. The Old Mines. The rails run into something that is not rock.
        Thing("Pale post","mines",366,146,34,(v,again)=>new[]{"The roof stands on these. They come up on both sides, and bend, and almost meet.",
            "Nobody cut them. They are not wood. I count them on the way in. I should not have done that. They are ribs."},
            v=>"The posts in the Old Mines are ribs. The mine is inside something.");
        Thing("Side tunnel","mines",640,216,40,(v,again)=>v.TunnelClosed?new[]{"There was a tunnel here. The wall has closed over it. It is still soft.","The rails go straight into it."}:
            new[]{"The crew's side tunnel. Lamps, a coat on a nail, a warm wind. It blows out. Then it blows in.","The walls are wet and red. The miners say it is iron in the water."},
            v=>v.TunnelClosed?"Every tunnel in the Old Mines closes behind you. It heals.":"");
        Thing("Listen at the shaft","mines/0",125,36,40,(v,again)=>v.MinesCooled?new[]{"Nobody is down there today. One pick is still going."}:
            new[]{"The crew is far below. I count the picks. Ten. Eleven. Twelve.","Thirteen. It starts a little after all the others."},
            v=>"I counted thirteen picks in the mine. The last one starts late.");
        Thing("Healed wall","mines/1",18,145,36,(v,again)=>new[]{"This was a tunnel, on the chart. The wall has closed.","A boot sticks out at the bottom. I pull. It comes out easily. There is nothing in it."});
        Thing("Soft wall","mines/2",125,36,36,(v,again)=>new[]{"Someone has nailed iron plates over the wall here. Under them it is red, and it gives a little when I press.",
            v.Holds(WarmStone)?"The wall and the stone beat together.":"It presses back."});
        Func<Visit,bool,string[]> star=(v,again)=>v.Holds(DarkGlass)?new[]{"I hold up the dark glass. This star has an edge. And lashes. It is looking at my lamp."}:
            new[]{"A light, deep in the meat of the wall. It is very small, or very far away.",v.MinesCooled?"It went out before. Now it is lit again. They all are.":"It is a star. I move my lamp. The star moves too."};
        Thing("Star in the wall","mines/3",125,36,36,star,v=>v.Holds(DarkGlass)?"Some of the stars in the mine are eyes. They follow the lamp.":"There are stars inside the walls of the mine.");
        Thing("Star in the wall","mines/4",355,36,36,star);

        // 4. Below the Foundry the floor ends.
        Thing("Look down","mines/5",96,212,44,(v,again)=>new[]{"The floor is black glass. There is a sky under it. I know our stars. These are not ours.",
            v.MinesCooled?"They are all lit. While I look, they go out, all of them, and come back. Like a blink.":"Something long moves between them and hides them, one after the other."},
            v=>"There is a sky under the floor of the Foundry.");
        Thing("Fallen bridge","mines/5",Arena.Right-6,145,34,(v,again)=>{
            if(!v.Holds(StarIron))return new[]{"There was a bridge here, to a door in the dark. Its stones hang far below, among the stars.","Something would have to pull them up."};
            v.Progress.Opened.Add(HiddenBridge);
            v.Rewards.Add(new("star",1,0,"A hidden room","The star iron falls up, and takes the old bridge with it."));
            return new[]{"I tie the star iron to the chain of the old bridge, and let go."};
        },v=>v.Progress.Opened.Contains(HiddenBridge)?"":"A bridge has fallen on the east side of the Obsidian Bridge. Something that falls up could raise it.",v=>v.Hidden(HiddenBridge));
        Thing("Made beds","mines/7",96,120,60,(v,again)=>new[]{"Twelve beds in a row, made up tight. Dust on all of them."});
        Thing("The last bed","mines/7",240,196,44,(v,again)=>new[]{"The thirteenth bed. The blanket is thrown back. It is warm.",
            v.MinesCooled?"There is a lamp under it, with no name. It is lit.":"There is a name cut in the frame. Someone has cut it out again."},
            v=>"There is a room with thirteen beds behind the fallen bridge. The last one was warm.");
        Thing("Look up","mines/6",240,60,60,(v,again)=>new[]{"The light in the middle is quiet. The stars have all come back, more than I can count.","They blink. All of them, once, together."},
            v=>"When the great snake died, all the stars in the mountain lit up again. Then they blinked.");
    }
    internal bool MinesQuiet=>MinesCooled || Progress.Victories.Contains("Varkun");
    /// <summary>The side tunnel heals shut while the traveller is below.</summary>
    internal bool TunnelClosed=>Progress.Visited.Contains("mines/1");
}
