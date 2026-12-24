using System;
using System.Collections.Generic;


public sealed partial class Visit
{
    public const int ChapterNumber=1;
    internal int StoryChapter=>Progress.Rippled && !Progress.Returned?6:Progress.CastleOpen?5:Progress.Passage?4:Progress.SecondDream?3:Progress.FirstDream?2:1;
    internal string StoryName=>Progress.Rippled && !Progress.Returned?"UNDER THE PUDDLE":Progress.Blessed?"WHEN THE RAIN STOPS":StoryChapter switch{2=>"BEYOND THE RIVER",3=>"THE FRACTURED KINGDOM",4=>"THE HOLLOW KINGDOM",5=>"THE VEILED KING",_=>ChapterTitle.ToUpperInvariant()};
    public const string ChapterTitle="The Failing Harvest";
    public MillRoute Mill { get; } = new();
    public Inventory Gear { get; } = new() { Slots = new string[Inventory.SlotCount] };
    // Story progress tracks the loan even when the sword is in the bag. The trade keeps the promise.
    public bool Armed => Progress.Traded || Array.IndexOf(Gear.Slots,"rusty-sword")>=0 || Progress.Chest.Contains("rusty-sword");
    bool Pack(string item)
    {
        int slot=Array.FindIndex(Gear.Slots,0,Inventory.BagSize,string.IsNullOrEmpty);
        if(slot<0)return false;
        Gear.Slots[slot]=item;
        return true;
    }
    public string Counter=>Map switch {
        Place.Store=>Armed?"oswin-return":"oswin",Place.Bakery=>"room",Place.Apothecary=>"mari",_=>""
    };
    public int Coins { get; private set; }=3;
    public bool HandingBread {get;private set;}
    public int Bread { get; private set; }
    public bool Potion { get; private set; }
    void GoUpstream()=>Transfer(Place.Riverside,RiverPoint(RiverLength-28),"n");
    [Flags] public enum Clue { None=0, Bread=1, Water=2, Wheat=4 }
    public Clue Known { get; private set; }
    public bool Quest { get; private set; }
    // Flour, Water, Window and Weapon belong to the first version of the opening. Older saves still hold them.
    // Only story beats explicitly marked as leads belong in the journal.
    public enum Lead { Flour=1, Water=2, Window=3, Mill=4, Weapon=5, Chart=6 }
    public record Quote(int Chapter,string Speaker,string Text);
    public static Quote Source(Lead lead)=>lead switch {
        Lead.Flour => new(ChapterNumber,"Nella","One sack of grain used to fill both bins. Now it fills one. Something is wrong with our wheat."),
        Lead.Water => new(ChapterNumber,"Farmer","Rows with spring water grow fine. Rows with water from the old mill die. Something is wrong up there."),
        Lead.Window => new(ChapterNumber,"Bram","Talk to that hooded man by the window. He's been asking for someone who wants an adventure."),
        Lead.Mill => new(ChapterNumber,"Stranger","There is a mill up the river. The wheel has stopped. Something under it is much older than the mill."),
        Lead.Weapon => new(ChapterNumber,"Stranger","I would suggest acquiring a weapon first. The village shopkeeper should be able to accommodate you."),
        Lead.Chart => new(ChapterNumber,"Oswin","My brother Corben runs the mill. He drew a map of the tunnels under it. It's still down there. Find it."),
        _=>throw new ArgumentOutOfRangeException(nameof(lead))
    };
    readonly List<Lead> heard=new();
    public IReadOnlyList<Lead> Heard=>heard;
    void Say(Lead lead)=>pages.Enqueue(()=>{
        var quote=Source(lead);
        Speaker=quote.Speaker;
        Line=quote.Text;
        if(!heard.Contains(lead))heard.Add(lead);
    });
    public string[] Notes {
        get {
            var entries=new List<string>();
            if(Goal.Note is {Length:>0} next)entries.Add(next);
            if(Progress.Drawing)entries.Add(Progress.Blessed?"A picture of the day Willowbrook saved you.":"A picture of the day you saved Willowbrook.");
            if(Progress.Letter)entries.Add("The stranger left a sealed letter and a larger map.");
            else if(Progress.RegionMap)entries.Add("The drawbridge stands east of the Willowbrook market.");
            if(Tidehook)entries.Add("A coiled Tidehook lay inside the cathedral chart case.");
            if(Progress.Lighthouse)entries.Add("Three lights answered Iris from the bay.");
            if(Progress.Spring)entries.Add("The white stag left the Relic of Spring.");
            if(AldrenFallen)entries.Add("The mill turns again. The wheat is full of grain.");
            if(MetPip)entries.Add("A child by the inn said that I came back. I have never been here.");
            if(Progress.InsigniaReturned)entries.Add("Hilda remembered every soldier of Eirik's company.");
            else if(Progress.Taken.Contains("glacier:Frostwalker Greaves"))entries.Add("Silver wings on the collars of Eirik's company.");
            if(Progress.Historian)entries.Add("Zahra recorded how King Azhar gave a child his last water.");
            foreach(var gift in Carrying)entries.Add($"{gift.Name}. {gift.Effect}");
            if(Known.HasFlag(Clue.Bread)) entries.Add("The same grain yields half the flour.");
            if(Known.HasFlag(Clue.Water)) entries.Add("Only crops fed by mill water are failing.");
            if(Known.HasFlag(Clue.Wheat)) entries.Add("Ripe wheat has nearly empty husks.");
            if(Quest)entries.Add("The stranger spoke of something older than the mill.");
            if(Progress.Traded)entries.Add("Oswin took the rusty pair and gave me a warrior sword and shield.");
            else if(CanTrade)entries.Add("Oswin wants the rusty sword and shield. He has a better pair to trade.");
            else if(Armed)entries.Add("Somebody left a sword by the road. The grip is worn. My hand fits it.");
            if(Progress.Deaths>0 && Array.IndexOf(Gear.Slots,"rusty-sword")>=0)
                entries.Add(Progress.Deaths==1?"There is a notch in the rusty sword. I don't remember cutting it.":$"There are {Progress.Deaths} notches in the rusty sword. I don't remember cutting them.");
            if(Mill.Map)entries.Add("I found a water-stained chart.");
            if(entries.Count==0)entries.Add("Nothing recorded yet.");
            return entries.ToArray();
        }
    }
    public string Speaker { get; private set; }="";
    public string Line { get; private set; }="";
    public record Reply(string Text, string Answer);
    public Reply[] Options { get; private set; }=Array.Empty<Reply>();
    public int Selected { get; private set; }
    readonly Queue<Action> pages=new();
    void Say(string speaker,string line) => pages.Enqueue(()=>{
        Speaker=speaker;
        Line=line;
    });
    void Advance()
    {
        HandingBread=false;
        Line=Speaker="";
        Selected=0;
        Options=Array.Empty<Reply>();
        if(pages.TryDequeue(out var show)) show();
    }
    void ReplyTo(int index)
    {
        if(Speaker=="Forge"){Smith(index);return;}
        if(Speaker=="Memory"){PickMemory(index);return;}
        if(Speaker=="Blessings"){PickBlessing(index);return;}
        if(Speaker=="Elowen"){TradeBottle(index);return;}
        if(Speaker=="Innkeeper"){AnswerInn(index);return;}
        if(Map==Place.Store){
            if(Options[index].Answer==""){Advance();return;}
            if(index==0 && CanTrade)OfferTrade();
            if(Options[index].Text==AskBlade)ReturnBlade();
        }
        if(index==0 && Counter is "room" or "mari"){
            if(!Pack(Counter=="room"?"bread":"potion")){
                Options=Array.Empty<Reply>();
                Line=Speaker=="Traveller"?"My pack is full.":"Your pack is full. I'll keep it here for you.";
                return;
            }
            Coins--;
            if(Counter=="room"){Bread++;HandingBread=true;}else {if(Potion)Progress.ExtraFills++;Potion=true;}
        }
        string answer=Options[index].Answer;

        Options=Array.Empty<Reply>();
        Selected=0;
        Line=answer;
    }
    public bool MetPip {get;private set;}
    void Speak()
    {
        if(BesideLocal){LocalStory();return;}
        if(Target=="Memories"){Album();return;}
        if(ArrivalTalk(Target))return;
        if(FarewellTalk(Target) || NightTalk(Target) || HarvestConversation(Target))return;
        switch(Target){
            case "Elowen":Elowen();return;
            case "Mill road":GoUpstream();return;
            case "General store":Transfer(Place.Store,new(240,218),"n");return;
            case "Bakery":Transfer(Place.Bakery,new(240,218),"n");return;
            case "Apothecary":Transfer(Place.Apothecary,new(240,218),"n");return;
            case "Oswin":
                Facing="n";
                Speaker="Oswin";
                Line=CanTrade?"The mill wheel is turning! Bring that old sword here. I have a proper sword and shield for you.":
                    AldrenFallen && !Progress.FirstDream?
                    "I heard the mill wheel this morning. Bram heard it all the way from the tavern.":
                    "Mind the globe. Last fellow spun it so hard he lost an island.";
                Options=new[]{
                    CanTrade?new Reply("Trade the rusty sword and shield.","Rust and all. You brought them home."):
                    new Reply("How are you doing?","A little stiff. Bram says I should retire. I keep telling him I already did."),
                    new Reply("What can you do to help me?",AldrenFallen?"I sell what I have. Come back when the bridge is down, and I'll have more.":
                        Armed?"The mill is up the north road, between the fields. Follow the river. And keep that shield up.":
                        "Not much. My door is open, but my shelves of food are empty."),
                    new Reply("Just browsing. Goodbye.","")
                };
                if(KeepsBlade)Options=new[]{Options[0],Options[1],new Reply(AskBlade,"I never put it on a shelf. Here. Take it."),Options[2]};
                return;
            case "Nella" when Map==Place.Bakery: case "Mari":
                bool loaf=Map==Place.Bakery;
                Facing="n";
                string who=loaf?"Nella":"Mari";
                if(loaf && AldrenFallen && Progress.Loaves==1 && Bread<2 && Array.Exists(Gear.Slots[..Inventory.BagSize],string.IsNullOrEmpty)){
                    Say(who,"The wheat is good again! I said I'd bake you a whole loaf. Here.");
                    pages.Enqueue(()=>{Pack("bread");Bread++;Progress.Loaves++;HandingBread=true;Speaker=who;Line="No, keep your coin. Go and see Bram. He wants to thank you.";});
                    break;
                }
                if(loaf && AldrenFallen)Say(who,"Both flour bins are full again! Go and see Bram. He wants to thank you.");
                if(!loaf && BakerLost)Say(who,"There is fresh bread every morning. I never see who bakes it.");
                if(!loaf && AldrenFallen && !Progress.FirstDream)Say(who,"There is bread again. You did that! Bram is looking for you at the inn.");
                if(loaf?Bread==2:Filled>=Bottles)Say(who,loaf?"You already have two loaves.":"Your bottle is still full.");
                else if(Coins==0)Say(who,"It costs one coin. Come back when you have one.");
                else pages.Enqueue(()=>{
                    Speaker=who; Line=$"One coin. You have {Coins}.";
                    Options=new[]{new Reply(loaf?"Buy a loaf":"Fill my bottle",loaf?"Still warm.":"Drink it when you're hurt. It heals two hearts."),new Reply("Maybe later.","I'll be here.")};
                });
                break;
            case "Tavern": Enter();return;
            case "Door": if(InShop)LeaveShop();else Exit();return;
            case "Drawbridge":
                Say("Traveller","The drawbridge is up. The old mill powers it, and the mill has stopped.");break;
            case "Bram":
                Say("Bram","The old mill is up the north road from the market. Follow the river. Be careful.");break;
        }
        Advance();
    }
}
