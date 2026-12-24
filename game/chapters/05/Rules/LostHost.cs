using System;
using System.Linq;
using System.Numerics;

// The Castle of the Veil. Auren paid for each room with a memory, and the rooms do not agree with each other.
// His servants all have his voice, and they get younger on the way down.
public sealed partial class Visit
{
    internal const string SmallShoe="small shoe",OldLetter="old letter",MusicBox="music box";
    internal const string FallLine="The throne tips. There is nothing under it. He looks at me politely, all the way down.";
    const string LastPicture="The newest painting";
    /// <summary>What Auren gave away, and what he says when somebody gives it back.</summary>
    internal static readonly (string Name,string[] Words)[] GivenAway={
        (SmallShoe,new[]{"That is very small. Whose was it?","...I had a step I could not reach. Somebody lifted me."}),
        (MusicBox,new[]{"I don't know this.","...Four notes. And then she would turn out the light."}),
        (OldLetter,new[]{"This is not my name. Is it?","...She wrote. She did write."})};
    /// <summary>The people who serve in the castle, by the height of their picture. All of them are the same man.</summary>
    internal static readonly (string Name,string Area,Vector2 At,int Tall)[] Servants={
        ("Old servant","keep",new(500,222),40),("Servant","keep/0",new(384,58),43),("Young servant","keep/5",new(384,58),41),
        ("Page","keep/7",new(96,58),32),("Smallest page","keep/14",new(384,58),24)};
    /// <summary>The last painting shows the hall as it is now. Whoever looks twice sees that somebody stands behind them.</summary>
    internal bool PaintedCompany=>HeardFrom(LastPicture);
    internal bool HostGone=>Progress.Victories.Contains("Auren") || Progress.Blessed;

    static void CastleSights()
    {
        Oddments.Add(new(SmallShoe,"keep/4",new(384,212),new[]{"A child's shoe, on a cushion of its own, in the middle of all this gold.","The gold is dusty. The shoe is not."},
            "I have a small shoe from the treasury. Somebody took good care of it."));
        Oddments.Add(new(MusicBox,"keep/3",new(96,212),new[]{"A music box. It plays four notes, and then it stops.","I wait for the fifth note. I think that everybody here does."},
            "The music box from the garden plays four notes of a song."));
        Oddments.Add(new(OldLetter,"keep/9",new(96,212),new[]{"A letter, folded very small. It has been read so often that it falls apart.","\"You do not have to finish it. Come home when you like. The door is open.\" There is no name on it."},
            "The old letter says: You do not have to finish it. Come home when you like."));

        NeedleSight();
        void Serve(string name,Func<Visit,bool,string[]> tell,Func<Visit,string> note)
        {
            var one=Servants.First(s=>s.Name==name);
            Sights.Add(new(name,one.Area,one.At,40,(v,again)=>Array.ConvertAll(tell(v,again),line=>line.Contains('|')?line:name+"|"+line),"",note,null,
                v=>!v.HostGone && (v.Chamber==null || v.Hero.Fight?.Cleared!=false)));
        }
        void Thing(string name,string area,float x,float y,float reach,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> here=null)=>
            Sights.Add(new(name,area,new(x,y),reach,(v,again)=>v.HostGone && here==null?new[]{"It is only a room now, and a small one. I don't know how I ever got lost in here."}:tell(v,again),"",note,null,here));

        // The servants, from the oldest to the youngest.
        Serve("Old servant",(v,again)=>again?new[]{"I have served in this house all my life. I could not tell you one thing about it."}:
            new[]{"Good evening. You are expected. Mind the floor. It is there today.","Traveller|I know that voice. I can't think from where."},
            v=>"An old servant at the castle told me to mind the floor, because it is there today.");
        Serve("Servant",(v,again)=>again?new[]{"The ball is upstairs. You go down to get there."}:
            new[]{"May I take your coat? No? Everybody leaves something here.","Traveller|It is the same voice as outside. It is only younger."},
            v=>"The servants in the castle all have the same voice, at different ages.");
        Serve("Young servant",(v,again)=>again?new[]{"The music stopped a long time ago. Nobody has told them."}:
            new[]{"Please do not look up. It makes them shy.","He knew that a ball has guests. He was not sure where they stand."},
            v=>"At the ball, some of the guests stand on the ceiling.");
        Serve("Page",(v,again)=>again?new[]{"This one is about a dog. I think I had a dog."}:
            new[]{"I'm not allowed to read these. He gave them away. One book for each room.","The kitchen was a whole summer. We don't even cook."},
            v=>"Somebody paid for each room of the castle with a memory.");
        Serve("Smallest page",(v,again)=>v.Holds(OldLetter)?
            again?new[]{"The door is open. She said so. I'll go when I have found the door."}:
            new[]{"Has my mother come?","Traveller|No. But she wrote.","That's her hand! I can't read yet. What does it say?","Traveller|It says that you can come home when you like."}:
            again?new[]{"I'll wait here. She knows the way."}:
            new[]{"Has my mother come? She said she would fetch me when I was finished.","Is it finished?"},
            v=>v.Holds(OldLetter)?"I read the letter to the smallest page.":"The smallest page in the castle waits for his mother.");

        // The upper rooms. They are what something asleep thinks that a castle is.
        Thing("Portraits","keep/0",96,52,42,(v,again)=>new[]{"A man in a red coat. Next to him, the same man, older. Next to him, the same man.","Somebody has scratched out every face. The scratches come from behind the canvas."},
            v=>"All the portraits in the castle show one man. His face is scratched out.");
        Thing(LastPicture,"keep/1",320,52,40,(v,again)=>v.HostGone?new[]{"It is a painting of an empty hall. I wave. Nobody waves back."}:
            v.Gear.Item(Inventory.WeaponSlot)=="sword"?new[]{"It is a painting of this hall, with me in it. I hold this sword.","The paint is old. It is cracked all over."}:
            again?new[]{"In the painting, somebody stands behind me.","I look over my shoulder. Then I look at the painting again, and they are closer."}:
            new[]{"It is a painting of this hall. Somebody stands in it, in front of a painting.","I lift my arm, to be sure. The paint is still wet."},
            v=>"There is a painting in the castle of me, in front of the painting.",v=>true);
        Thing("Roses","keep/3",384,212,42,(v,again)=>new[]{"The roses have no back. I walk around one, and it turns with me.","Whoever made this garden only ever saw it from a window."},
            v=>"The roses in the castle garden have no back.");
        Thing("Wallpaper","keep/6",384,52,42,(v,again)=>again?new[]{"I flatten it again, and hold it until it stays."}:
            new[]{"The wallpaper is loose here. Behind it there is more wallpaper, and that one is warm.","It moves a little, in and out. I flatten it again."},
            v=>"Behind the wallpaper of the castle, something is warm.");

        // The lower rooms, which are higher up.
        Thing("Names on the cells","keep/8",96,52,42,(v,again)=>new[]{"There is a name over each cell. \"Auren, six.\" \"Auren, eleven.\" \"Auren, twenty.\"","The doors are open. They have all got out."},
            v=>"The cells in the castle prison have names on them: Auren, six. Auren, eleven. Auren, twenty.");
        Thing("Telescope","keep/10",96,212,44,(v,again)=>again?new[]{"I count the Seven again. The dark place in the middle has moved."}:
            new[]{"The telescope points at the floor. I look into it, and there are the stars.","I find the Seven. There is a dark place in the middle of them. It blinks."},
            v=>"The telescope in the castle points down, and there are stars there too.");
        Thing("List of prices","keep/11",384,212,44,(v,again)=>new[]{"\"The stairs: the name of my horse. The garden: the smell of rain. The ballroom: her face.\"",
            "The last line has no room next to it. \"To win: the reason.\""},v=>"Auren kept a list of what he paid. The last line says: To win: the reason.");
        Thing("The edge","keep/12",384,212,42,(v,again)=>new[]{"I drop a stone over the edge, and I listen.",again?"I step to the side. It lands where I stood.":"After a while, it lands behind me."},
            v=>"I dropped a stone from the bridge in the castle. It landed behind me.");
        Thing("The stairs down","keep/14",96,212,44,(v,again)=>new[]{"I have only gone down since I came in here. I count the steps.","There is a window. I am higher than the roof."},
            v=>"All the stairs down in the castle lead up.");
        Thing("The hole","keep/15",240,58,44,(v,again)=>again?new[]{"I listen again. Nothing yet."}:new[]{"His throne hung here, over nothing at all.","I lie down on the floor and listen for him to land. I listen until I am cold."},
            v=>"There is a hole under the place of Auren's throne. I never heard him land.",v=>v.HostGone);
    }
}
