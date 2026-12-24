using System;
using System.Linq;
using System.Numerics;

// The Forgotten Kingdom. Every table is set, the food is warm, and nobody is there.
// The game never says where they are.
public sealed partial class Visit
{
    internal const string HandBell="hand bell",PlaceCards="place cards";
    const string RingBell="Ring the hand bell",OwnPlace="The last card";
    /// <summary>A table in the street with one free place, and the clue that says whose it is.</summary>
    internal sealed record Supper(string Area,Vector2 At,int Seats,string Guest,string Clue)
    {
        internal string Card=>Guest+"'s place";
    }
    internal static readonly Supper[] Suppers={
        new("market",new(200,345),2,"Odo","Baker's apron"),new("homes",new(190,345),2,"Tilde","Marks on the door frame"),
        new("barracks",new(235,345),3,"Brand","Boots by the door"),new("royal",new(176,345),2,"Isaura","Card in a silver frame")};
    internal static readonly Supper LongTable=new("hollow",new(245,347),4,"","");
    internal bool InCity=>Map==Place.Country && (Progress.Area is "walls" or "market" or "homes" or "sewers" or "hollow" or "barracks" or "library" or "royal" or "gardens"
        || Progress.Area.StartsWith("gardens/"));
    /// <summary>Caelan has fallen, and nobody lights the candles any more.</summary>
    internal bool CandlesOut=>Progress.Victories.Contains("Caelan") && !Progress.Blessed;
    /// <summary>The free place has its card, and that room is at rest.</summary>
    internal bool Rests(string area)=>area=="hollow"?HeardFrom(OwnPlace):Array.Exists(Suppers,s=>s.Area==area && HeardFrom(s.Card));
    internal bool AllSeated=>Suppers.All(s=>HeardFrom(s.Card));
    float rung=-99;
    /// <summary>The houses are answering the bell now.</summary>
    internal bool BellAnswered=>Time-rung is >=.5f and <3.2f;
    internal bool BellRung=>Time-rung is >=0 and <.5f;

    static void CitySights()
    {
        Oddments.Add(new(PlaceCards,"library",new(604,216),new[]{"A stack of small white cards, for a dinner table. There is a name on each one.","Odo. Tilde. Brand. Isaura. The last one lies face down."},
            "I have place cards for the tables in the old city. At each table, one place is free."));
        Oddments.Add(new(HandBell,"barracks",new(700,216),new[]{"A small bell, for calling people to dinner.","The clapper is wrapped in wool. Somebody did not want it to ring. I take the wool off."},
            "The hand bell calls people to dinner. In the old city, somebody always answers."));

        void Thing(string name,string area,float x,float y,float reach,Func<Visit,bool,string[]> tell,Func<Visit,string> note=null,Func<Visit,bool> here=null)=>
            Sights.Add(new(name,area,new(x,y),reach,(v,again)=>v.Progress.Blessed && area!="hollow"?new[]{"It is quiet here. The good kind of quiet."}:tell(v,again),"",note,null,here));

        // The four free places, and the one that is left.
        foreach(var table in Suppers){
            Sights.Add(new(table.Card,table.Area,table.At,46,(v,again)=>new[]{"I put the card down at the free place. \""+table.Guest+".\"","The candle stands still. Behind me, a chair is pulled in."},"",
                v=>table.Guest+" has a place at the table again.",null,v=>v.Holds(PlaceCards) && v.HeardFrom(table.Clue) && !v.HeardFrom(table.Card) && !v.CandlesOut && !v.Progress.Blessed));
            Sights.Add(new("Table in the "+table.Area switch{"market"=>"market","homes"=>"lane","barracks"=>"yard",_=>"garden"},table.Area,table.At,46,(v,again)=>
                v.Progress.Blessed?new[]{"The table is cleared. All the chairs are pushed back, and one has fallen over.","Somebody has left the washing-up."}:
                v.CandlesOut?new[]{"The candle is out. It still smokes. The soup is still warm.","Quite near me, somebody puts down a spoon."}:
                v.Rests(table.Area)?new[]{"The bowls are empty now. The spoons lie side by side."}:
                again?new[]{"One place is free. There is no card at it."}:
                new[]{table.Area switch{
                    "market"=>"A table, in the middle of the market. Soup, bread, a candle. Nobody.","homes"=>"There is a table in the lane. The bread is cut. The knife is still rocking.",
                    "barracks"=>"A long table for soldiers. Every spoon lies on a folded cloth, so that it makes no sound.",_=>"A small table with silver plates. There is a bite out of the pear. It has not turned brown."},
                    table.Area=="market"?"It rains. The soup does not get any colder, or any fuller.":"One place is free."},
                "",v=>v.Progress.Blessed?"":"The tables in the old city are set, and the food is still warm."));
        }
        Sights.Add(new(OwnPlace,"hollow",LongTable.At,52,(v,again)=>{
            v.Hero.ChangeHealth(v.Hero.MaxHearts);v.Progress.Health=v.Hero.Hearts;
            v.Rewards.Add(new("star",1,0,"A warm dinner","You ate well. All your health is back."));
            return new[]{"One card is left. I turn it over. It says: Traveller. The ink is still wet.","I sit down. It is my favorite soup. I never told anyone what my favorite soup is.","I look for the salt. The salt stands next to my hand."};
        },"",v=>"The last place card was for me. The ink was wet.",null,v=>v.AllSeated && !v.HeardFrom(OwnPlace) && !v.CandlesOut && !v.Progress.Blessed));
        Thing("The long table","hollow",LongTable.At.X,LongTable.At.Y,52,(v,again)=>
            v.Progress.Blessed?v.Gear.Item(Inventory.WeaponSlot)=="dawnbringer"?new[]{"Every plate is full again, and somebody sits at each one. I lift the sword.","Nobody looks any different. Somebody passes the bread."}:new[]{"Every plate has been licked clean."}:
            v.CandlesOut?new[]{"The candles are out. Something pushes my chair in behind me."}:
            v.Rests("hollow")?new[]{"My plate is washed, and it is back in its place."}:
            new[]{"The longest table in the city. Every place has a card, but not the one at the end.","That chair is pulled out. I put my hand on the seat. It is warm."},
            v=>v.CandlesOut || v.Rests("hollow")?"":"On King's Square, one chair at the long table is pulled out for somebody.");
        foreach(string area in new[]{"walls","market","homes","hollow","barracks","royal","gardens"})
            Sights.Add(new(RingBell,area,new(410,area=="hollow"?300:260),area=="hollow"?24:30,(v,again)=>{
                v.rung=v.Time;
                return new[]{v.Progress.Blessed?"I ring it. Windows open, all the way up the street.":v.CandlesOut?"I ring it. Nobody answers. I have the feeling that everybody looks up.":
                    again?"The houses answer.":"I ring it, once. Every house answers, with one small bell. Then it is quiet again."};
            },"",v=>v.CandlesOut?"":"When I ring the hand bell, every house in the old city answers.",null,v=>v.Holds(HandBell)));

        // 1. Outer Walls. The rules of the house.
        Thing("House rules","walls",596,206,34,(v,again)=>new[]{"A board, painted in neat letters. \"Walk on the edges. Carry your shoes. Do not call out to anyone.\"",
            v.CandlesOut?"There is a new line at the bottom, in another hand. \"Now you may.\"":"\"Dinner is at the same time as always. Sir Caelan.\""},
            v=>v.CandlesOut?"":"A board at the city wall says: walk on the edges, carry your shoes, do not call out.");
        Thing("Bar of the gate","walls",224,206,34,(v,again)=>new[]{"The bar of the gate is on the inside. It has been lifted, and leaned against the wall.",
            v.CandlesOut?"Behind me, somebody puts it back.":"Somebody opened for me. The dust on the floor has no prints in it but mine."});

        // 2. Market, lane and barracks. Whose place is free.
        Thing("Apples","market",178,208,28,(v,again)=>new[]{"The apples are fresh. I put a coin in the dish and take one.",again?"There is change in the dish again.":"I look back. My change lies in the dish, counted out."});
        Thing("Baker's apron","market",640,208,32,(v,again)=>new[]{"An apron on a hook, still white with flour. \"Odo\" is stitched on the pocket.","The bread on the table is cut in very even slices. A baker did that."},
            v=>v.Rests("market")?"":"In the market hangs a baker's apron, with the name Odo.");
        Thing("Rocking chair","homes",303,186,30,(v,again)=>v.CandlesOut?new[]{"The chair has stopped. Somebody holds it from behind."}:
            again?new[]{"The knitting on the seat is longer than before."}:new[]{"The chair rocks. I wait for it to stop.","It does not stop. There is knitting on the seat, and the needles are warm."});
        Thing("Marks on the door frame","homes",650,206,32,(v,again)=>new[]{"Lines on a door frame, to measure a child. \"Tilde, four.\" \"Tilde, five.\" \"Tilde, six.\"","\"Tilde, six.\" \"Tilde, six.\" \"Tilde, six.\" The newest one is from today."},
            v=>v.Rests("homes")?"":"In the Shuttered Homes, somebody measures Tilde every year. Tilde is always six.");
        Thing("Boots by the door","barracks",145,206,34,(v,again)=>new[]{"Eleven pairs of boots, polished, in a row. They all point to the door.","The twelfth pair is full of mud, and still wet. The name inside is Brand."},
            v=>v.Rests("barracks")?"":"By the door of the barracks stand wet boots with the name Brand.");

        // 3. Library and sewers. Someone was here just now.
        Thing("Open book","library",220,214,34,(v,again)=>new[]{"The book lies open, and the chair is warm. Somebody has marked a line.",
            v.CandlesOut?"The page has been torn out.":"\"The candle burns lower while you read. If it does not, somebody has changed it.\""},v=>"");
        Thing("Listen","sewers",410,248,34,(v,again)=>v.CandlesOut?new[]{"I call hello. This time, somebody starts to answer.","Then it sounds as if somebody else puts a hand over their mouth."}:
            again?new[]{"Water. Only water. Very carefully, only water."}:
            new[]{"Somewhere above me, plates are being washed. I call hello.","The plates stop."},
            v=>v.CandlesOut?"In the old city, somebody nearly answered me.":"In the sewers I heard somebody wash plates. When I called, it stopped.");

        // 4. Palace and gardens.
        Thing("Card in a silver frame","royal",620,206,34,(v,again)=>new[]{"\"Lady Isaura, your place is by the window, as always.\"","A fan lies next to it. It is open, and it still moves a little."},
            v=>v.Rests("royal")?"":"A card in the Royal District invites Lady Isaura to dinner.");
        Thing("A ball","gardens",196,212,32,(v,again)=>v.CandlesOut?new[]{"The ball lies in the road. I roll it behind the hedge.","It comes back, much faster."}:
            again?new[]{"I roll the ball behind the hedge. I hear somebody get told off, without any words."}:
            new[]{"A ball rolls out from behind the hedge, and stops at my foot.","I roll it back. It does not come out again."},
            v=>v.CandlesOut?"":"A ball rolled out from behind a hedge in the Royal Gardens. Nobody was there.");

        // 5. The cathedral. Caelan's work.
        Thing("Shoes","gardens/0",96,40,46,(v,again)=>new[]{"Shoes, along both walls. Hundreds of them. Big ones, small ones, and one tiny pair.",
            v.CandlesOut?"They are still warm.":"You take your shoes off so that nobody hears you walk."},v=>"In the cathedral stand hundreds of shoes, from everyone in the city.");
        Thing("The city's book","gardens/1",96,212,46,(v,again)=>new[]{"A count of the people in the city, one line for each night. The same number, every night, for hundreds of years.",
            "Tonight's line is one higher. The ink is wet."},v=>"Every night, somebody counts the people in the empty city.");
        Thing("Caelan's list","gardens/7",96,212,46,(v,again)=>new[]{"\"Light the candles. Warm the soup. Cut the bread. Wash up.\" It is written in very small letters.",
            v.CandlesOut?"Nothing on the list is crossed out for tonight.":"\"Remind the little ones. Not a sound, until I say so.\""},
            v=>"Sir Caelan lights every candle in the city himself, every night.");
        Thing("Clean plates","gardens/8",384,40,46,(v,again)=>new[]{"Plates, washed and piled up as high as my head. The top one is still wet.","There is a towel, and next to it an iron glove."},v=>"");
        Thing("Apron","gardens/9",350,40,46,(v,again)=>new[]{"Behind the place where he stood, an apron hangs on a nail. It has been mended many times.","It is very dark in here. I count my own breath. I count more than one."},
            v=>"When Caelan fell, the candles went out, one after another. Then I heard a breath.",v=>v.CandlesOut);
    }
}
