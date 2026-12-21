using System;
using System.Collections.Generic;


public sealed partial class Visit
{
    public MillRoute Mill { get; } = new();
    public Inventory Gear { get; } = new() { Slots = new string[Inventory.SlotCount] };
    public bool Armed => Gear.Item(Inventory.WeaponSlot)=="sword";
    public string Counter { get; private set; }="";
    public int Coins { get; private set; }=3;
    public int Bread { get; private set; }
    public bool Potion { get; private set; }
    void GoUpstream()=>Transfer(Place.Mill,new(297,227),"n");
    public string Objective => Map==Place.Mill && Mill.Room==3 ? "The Gallery gate is sealed. The stairs lead back south." :
        Map==Place.Mill && Mill.Room==2 ? "The Gallery lies through the north arch." :
        Map==Place.Mill && Mill.Map ? "The chart marks a passage north of the sluice." :
        Map==Place.Mill ? "Find the chart beneath the mill." :
        Armed ? "Take the north track past the farmer to the mill." :
        Quest ? "Find Oswin at the shop by the docks, south of the bakery." :
        Map==Place.Inn ? "Find the stranger by the east window." : "Visit Bram at the inn beside the bridge.";
    [Flags] public enum Clue { None=0, Bread=1, Water=2, Wheat=4 }
    public Clue Known { get; private set; }
    public bool Quest { get; private set; }
    // Only story beats explicitly marked as leads belong in the journal.
    public enum Lead { Flour=1, Water=2, Window=3, Mill=4, Weapon=5, Chart=6 }
    public record Quote(int Chapter,string Speaker,string Text);
    public static Quote Source(Lead lead)=>lead switch {
        Lead.Flour => new(1,"Nella","A sack of grain used to fill both these bins. Now it barely fills one. Same weight, half the flour."),
        Lead.Water => new(1,"Farmer","The spring feeds the good rows. The failing ones get their water from the abandoned mill."),
        Lead.Window => new(1,"Bram","That hooded fellow by the window has news of an adventure. I have a feeling that would be of interest for you."),
        Lead.Mill => new(1,"Stranger","There is an old mill upstream. Beneath it lies something considerably older."),
        Lead.Weapon => new(1,"Stranger","I would suggest acquiring a weapon first. The village shopkeeper should be able to accommodate you."),
        Lead.Chart => new(1,"Oswin","The path runs north past the wheat. Look for a chart in the sluice room."),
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
    public bool PackOpen { get; private set; }
    public bool Journal { get; private set; }
    public string[] Notes {
        get {
            var entries=new List<string> { Objective };
            if(Known.HasFlag(Clue.Bread)) entries.Add("The same grain yields half the flour.");
            if(Known.HasFlag(Clue.Water)) entries.Add("Only crops fed by mill water are failing.");
            if(Known.HasFlag(Clue.Wheat)) entries.Add("Ripe wheat has nearly empty husks.");
            if(Quest)entries.Add("Investigate what lies beneath the old mill.");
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
        Line=Speaker="";
        Selected=0;
        Options=Array.Empty<Reply>();
        if(pages.TryDequeue(out var show)) show(); else Counter="";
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
        if(index==0 && Counter is "room" or "mari"){
            Coins--;
            if(Counter=="room")Bread++;else Potion=true;
        }
        string answer=Options[index].Answer;

        Options=Array.Empty<Reply>();
        Selected=0;
        Line=answer;
    }
    void Outside()
    {
        Say("Bram","Pip! Other way. You're soaking my customers.");
        pages.Enqueue(()=>Next(Beat.Splash));
        Say("Nella","I'm afraid that's all I've got for you today.");
        Say("Bram","Half a basket? You've been eating them on the way over again?");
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
        switch(Target){
            case "Mill road":
                if(Armed){GoUpstream();return;}
                Say("Traveller",Objective);break;
            case "Corn":
                Say("Traveller","The stalks along this ditch are brown all the way to the roots.");break;
            case "Oswin":
                Counter="oswin";
                if(!Quest)Say("Oswin","Looking for work? Bram has a guest asking after adventurers.");
                else if(Armed)Say("Oswin","Follow the track north across the little plank bridge. Keep going past the wheat.");
                else {
                    Say("Oswin","Below the old mill? My brother used to tend that wheel. Nothing grows right downstream anymore.");
                    Say("Oswin","Take this sword and shield. Find out what's happened to our water.");
                    Say(Lead.Chart);
                    pages.Enqueue(()=>{
                        EquipLoan();
                        Advance();
                    });
                }
                break;
            case "Bakery": case "Mari":
                bool loaf=Target=="Bakery";
                string who=loaf?"Nella":"Mari";
                Counter=loaf?"room":"mari";
                if(loaf?Bread==2:Potion)Say(who,loaf?"Two loaves are enough for that little pack.":"Your bottle is still full.");
                else if(Coins==0)Say(who,"Keep your last things. Come by when you have a coin.");
                else pages.Enqueue(()=>{
                    Speaker=who; Line=$"One coin. You have {Coins}.";
                    Options=new[]{new Reply(loaf?"Buy a loaf":"Fill my bottle",loaf?"Still warm.":"One healing potion. Bring the bottle back."),new Reply("Maybe later.","I'll be here.")};
                });
                break;
            case "Tavern": Enter();return;
            case "Door": Exit();return;
            case "Pip": Say("Pip","Bet I can make it splash all the way to the bakery!");break;
            case "Nella":
                Say("Nella","Six for Bram, two for the boat... Sorry. I keep losing count.");
                Say(Lead.Flour);
                Learn(Clue.Bread);break;
            case "Farmer":
                Say("Farmer","Same seed. Sowed both before lunch. Take a look.");
                Say(Lead.Water);
                Learn(Clue.Water);break;
            case "Wheat":
                Say("Traveller","It looks ripe. But when I rub the heads between my palms, only two grains fall out.");
                Learn(Clue.Wheat);break;
            case "Bram":
                Say("Bram",Quest?"Try the shop across the green. And come back in one piece.":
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
        pages.Enqueue(()=>Next(Beat.Look));
        Advance();
    }
}
