using System;
using System.Collections.Generic;


public sealed partial class Visit
{
    public const int ChapterNumber=1;
    internal int StoryChapter=>Progress.CastleOpen?5:Progress.Passage?4:Progress.SecondDream?3:Progress.FirstDream?2:1;
    internal string StoryName=>Progress.Blessed?"WHEN THE RAIN STOPS":StoryChapter switch{2=>"BEYOND THE RIVER",3=>"THE FRACTURED KINGDOM",4=>"THE HOLLOW KINGDOM",5=>"THE VEILED KING",_=>ChapterTitle.ToUpperInvariant()};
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
    // Only story beats explicitly marked as leads belong in the journal.
    public enum Lead { Flour=1, Water=2, Window=3, Mill=4, Weapon=5, Chart=6 }
    public record Quote(int Chapter,string Speaker,string Text);
    public static Quote Source(Lead lead)=>lead switch {
        Lead.Flour => new(ChapterNumber,"Nella","A sack of grain used to fill both these bins. Now it barely fills one. Same weight, half the flour."),
        Lead.Water => new(ChapterNumber,"Farmer","The spring feeds the good rows. The failing ones get their water from the abandoned mill."),
        Lead.Window => new(ChapterNumber,"Bram","That hooded fellow by the window has news of an adventure. I have a feeling that would be of interest for you."),
        Lead.Mill => new(ChapterNumber,"Stranger","There is an old mill upstream. Beneath it lies something considerably older."),
        Lead.Weapon => new(ChapterNumber,"Stranger","I would suggest acquiring a weapon first. The village shopkeeper should be able to accommodate you."),
        Lead.Chart => new(ChapterNumber,"Oswin","My brother kept a chart of the old waterways. He never brought it home."),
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
            if(Missing)entries.Add("Someone is waiting for me in Willowbrook.");
            if(Progress.Drawing)entries.Add(Progress.Blessed?"A picture of the day Willowbrook saved you.":"A picture of the day you saved Willowbrook.");
            if(Progress.Letter)entries.Add("The stranger left a sealed letter and a larger map.");
            else if(Progress.RegionMap)entries.Add("The drawbridge stands east of the Willowbrook market. Beyond it lie the Weald and the Peaks.");
            if(Tidehook)entries.Add("A coiled Tidehook lay inside the cathedral chart case.");
            if(Progress.Lighthouse)entries.Add("Three lights answered Iris from the bay.");
            if(Progress.Spring)entries.Add("The white stag left the Relic of Spring.");
            if(AldrenFallen)entries.Add("The mill turns again. The water is clear.");
            if(MetPip)
                entries.Add("Nella brought only half the usual bread to the inn.");
            if(Progress.InsigniaReturned)entries.Add("Hilda remembered every soldier of Eirik's company.");
            else if(Progress.Taken.Contains("glacier:Frostwalker Greaves"))entries.Add("Silver wings on the collars of Eirik's company.");
            if(Progress.Historian)entries.Add("Zahra recorded how King Azhar gave a child his last water.");
            if(Known.HasFlag(Clue.Bread)) entries.Add("The same grain yields half the flour.");
            if(Known.HasFlag(Clue.Water)) entries.Add("Only crops fed by mill water are failing.");
            if(Known.HasFlag(Clue.Wheat)) entries.Add("Ripe wheat has nearly empty husks.");
            if(Quest)entries.Add("The stranger spoke of something older than the mill.");
            if(Progress.Traded)entries.Add("Oswin took back the rusty pair and gave me a warrior sword and shield.");
            else if(CanTrade)entries.Add("Oswin wants his rusty sword and shield back. He has a better pair to trade.");
            else if(Armed)entries.Add("Oswin lent me a rusty sword and shield.");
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
    void Choose(string person,string question)
    {
        bool bar=person=="Bram";
        var replies=new List<Reply>();
        void Add(string text,string response)=>replies.Add(new(text,response));
        if(Known.HasFlag(Clue.Bread))
            Add("Nella says the grain gives her half the flour.",bar?
                "She still sends the first loaf over every morning. Even now.":
                "A baker weighs the cost of a harvest more precisely than any king.");
        if(Known.HasFlag(Clue.Water))
            Add("Why is only the mill water harming the crops?",bar?
                "Good question. That wheel hasn't turned in years, but the water still runs.":
                "Even a silent wheel casts a long shadow. I would follow that water upstream.");
        if(Known.HasFlag(Clue.Wheat))
            Add("I found empty husks in the wheat.",bar?
                "A field full of gold and barely enough for a loaf. Makes no sense.":
                "A fine appearance can conceal a great deal, can it not?");
        if(bar){
            Add("I'm looking for adventure.","You've picked a fine day for it. Someone here has been asking about the old mill.");
            Add("I heard there's trouble with the harvest.","Aye. Some blame the water from the old mill. Nobody knows for sure.");
            Add("Just passing through.","So was I, once. Before you go, you might like to hear an offer.");
        } else {
            Add("What do you mean by that?","Most travellers come in out of the rain. You came looking for a reason to go back out.");
            Add("Bram said you knew about the mill.","He has a good ear, our host. I know a little of what lies beneath it.");
            Add("Who are you?","A fellow traveller. For the moment, that is introduction enough.");
        }
        pages.Enqueue(()=>{Speaker=person;Line=question;Options=replies.ToArray();});
    }
    void ReplyTo(int index)
    {
        if(Speaker=="Forge"){Smith(index);return;}
        if(Speaker=="Memory"){PickMemory(index);return;}
        if(Speaker=="Elowen"){TradeBottle(index);return;}
        if(Map==Place.Store){
            if(index==2){Advance();return;}
            if(index==0 && CanTrade)OfferTrade();
            if(index==1 && Quest && !Armed){
                Say("Oswin","Nothing grows right downstream anymore. Find out what happened to our water.");
                Say("Oswin","When the wheel turns again, meet Bram at the tavern. He'll want to hear what you found.");
                Say(Lead.Chart);
                pages.Enqueue(()=>{EquipLoan();Advance();});
            }
        }
        if(index==0 && Counter is "room" or "mari"){
            if(!Pack(Counter=="room"?"bread":"potion")){
                Options=Array.Empty<Reply>();
                Line="Your pack is full. I'll keep it here for you.";
                return;
            }
            Coins--;
            if(Counter=="room"){Bread++;HandingBread=true;}else {if(Potion)Progress.ExtraFills++;Potion=true;}
        }
        if(Map==Place.Bakery && !AldrenFallen && !Known.HasFlag(Clue.Bread)){
            Say(Lead.Flour);Learn(Clue.Bread);
        }
        string answer=Options[index].Answer;

        Options=Array.Empty<Reply>();
        Selected=0;
        Line=answer;
    }
    public bool MetPip {get;private set;}
    void Outside()
    {
        Say("Bram","Pip! Other way. You're soaking my customers.");
        pages.Enqueue(()=>Next(Beat.Splash));
        Say("Nella","I'm afraid that's all I've got for you today.");
        Say("Bram","Half a basket? You've been eating them on the way over again?");
        pages.Enqueue(()=>{MetPip=true;Advance();});
        Say("Nella","I wish. Father's barely brought in enough grain to keep the ovens going.");
        Say("Bram","Another poor harvest?");
        Say("Nella","Worse than the last.");
        pages.Enqueue(()=>Next(Beat.NellaApproach));
        Say("Nella","Oh! Forgive me. We don't often see unfamiliar faces around here.");
        Say("Nella","Bram's got the warmest fire in Willowbrook. I'll be at the bakery across the green if you'd like a loaf.");
        pages.Enqueue(()=>Next(Beat.Part));
        Advance();
    }
    void Speak()
    {
        if(BesideLocal){LocalStory();return;}
        if(Target=="Memories"){Album();return;}
        if(FarewellTalk(Target) || NightTalk(Target) || HarvestConversation(Target))return;
        switch(Target){
            case "Elowen":Elowen();return;
            case "Mill road":
                if(Armed){GoUpstream();return;}
                Say("Traveller","I feel a little exposed out here without a weapon.");break;
            case "Corn":
                Say("Traveller","The stalks along this ditch are brown all the way to the roots.");break;
            case "General store":Transfer(Place.Store,new(240,218),"n");return;
            case "Bakery":Transfer(Place.Bakery,new(240,218),"n");return;
            case "Apothecary":Transfer(Place.Apothecary,new(240,218),"n");return;
            case "Oswin":
                Facing="n";
                Speaker="Oswin";
                Line=CanTrade?"You got my brother's wheel turning! Bring those rusty things here. I have a proper sword and shield for you.":
                    AldrenFallen && !Progress.FirstDream?
                    "I heard my brother's wheel turning this morning. Bram heard it all the way from the tavern.":
                    "Mind the globe. Last fellow spun it so hard he lost an island.";
                Options=new[]{
                    CanTrade?new Reply("Trade the rusty sword and shield.","Rust and all. You brought them home."):
                    new Reply("How are you doing?","A little stiff. Bram says I should retire. I keep telling him I already did."),
                    new Reply("What can you do to help me?",!Quest?
                        "Bram mentioned a guest asking after adventurers. Unusual company for him.":Armed?
                        "That shield still bears my brother's initials. Take care of it, will you?":
                        "Going below the mill? My brother used to tend that wheel. Let me find you something sturdy."),
                    new Reply("Just browsing. Goodbye.","")
                };
                return;
            case "Nella" when Map==Place.Bakery: case "Mari":
                bool loaf=Map==Place.Bakery;
                Facing="n";
                string who=loaf?"Nella":"Mari";
                if(loaf && AldrenFallen)Say(who,"The flour bins are full again. Bram saved you a seat by the fire.");
                if(!loaf && AldrenFallen && !Progress.FirstDream)Say(who,"The well runs clear again. Even the mint by the bank has come back.");
                if(loaf && !AldrenFallen && (Bread==2 || Coins==0) && !Known.HasFlag(Clue.Bread)){
                    Say(Lead.Flour);Learn(Clue.Bread);
                }
                if(loaf?Bread==2:Filled>=Bottles)Say(who,loaf?"Two loaves are enough for that little pack.":"Your bottle is still full.");
                else if(Coins==0)Say(who,"Keep your last things. Come by when you have a coin.");
                else pages.Enqueue(()=>{
                    Speaker=who; Line=$"One coin. You have {Coins}.";
                    Options=new[]{new Reply(loaf?"Buy a loaf":"Fill my bottle",loaf?"Still warm.":"One healing potion. Bring the bottle back."),new Reply("Maybe later.","I'll be here.")};
                });
                break;
            case "Tavern": Enter();return;
            case "Door": if(InShop)LeaveShop();else Exit();return;
            case "Pip":
                Say("Pip","Bet I can make it splash all the way to the bakery!");break;
            case "Nella":
                Say("Nella","Six for Bram, two for the boat... Sorry. I keep losing count.");
                Say(Lead.Flour);
                Learn(Clue.Bread);break;
            case "Farmer":
                Say("Farmer","Same seed. Sowed both before lunch. Take a look.");
                Say(Lead.Water);
                Learn(Clue.Water);break;
            case "Drawbridge":
                Say("Traveller","The drawbridge is up and the winch is dead. It must run off the mill wheel.");break;
            case "Wheat":
                Say("Traveller","It looks ripe. But when I rub the heads between my palms, only two grains fall out.");
                Learn(Clue.Wheat);break;
            case "Bram":
                if(!entered && !Quest){entered=true;Facing="n";Welcome();return;}
                Say("Bram",Quest?"That fellow left without touching his drink.":
                    "By the window, on your right. Hasn't touched his drink all evening.");break;
            case "Stranger":
                Facing="n";
                Say("Stranger","Ah. A traveller. How fortunate.");
                Choose("Stranger","I had begun to wonder when someone of your disposition might wander in.");
                Say("Stranger","Their fields wither, their harvests diminish, and yet the rain continues to fall. Curious, wouldn't you agree?");
                Say(Lead.Mill);
                Say("Stranger","There you may find the answer to their troubles. And a rather handsome reward for your efforts.");
                Say("Stranger","Treasure awaits beyond the village. Power, too, should you wish it. Have I piqued your interest?");
                Say(Lead.Weapon);
                Say("Stranger","Until we meet again, traveller.");
                pages.Enqueue(()=>Next(Beat.Depart));break;
        }
        Advance();
    }
    void Learn(Clue clue)=>pages.Enqueue(()=>{Known|=clue;Advance();});
    void Welcome()
    {
        Say("Bram","Come in, come in, leave the rain on the mat. Ha ha ha!");
        Choose("Bram","What brings you to our little corner of the kingdom?");
        Say(Lead.Window);
        pages.Enqueue(()=>{barCamera=Camera;Next(Beat.Look);});
        Advance();
    }
}
