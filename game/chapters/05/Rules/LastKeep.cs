using System;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    static partial void RegisterFifth()
    {
        PracticeRoom.Teach("King's Guard","Binder","Unwritten","Horror");
        MemoryTrial.Plan.Register("Auren");
        CastleSights();
        country["royal"]=country["royal"] with {East="keep"};
        country.Add("keep",new(5,"The Seven Statues",West:"royal"));
        RegisterSite(5,"Castle of the Veil","keep",FifthHall,
            new(0,0,"Gilded Vestibule"),
            new(0,-1,"Gallery of Eyes","Map","King's Guard"),
            new(-1,-1,"Armory","West key","Binder","Map"),
            new(1,-1,"Fountain Garden","East key","Unwritten","Map"),
            new(2,-1,"Treasury","Rest","Horror","East key"),
            new(0,-2,"Ballroom","Dance","Unwritten","West key|East key"),
            new(0,-3,"Empty Throne","Seal","Castellan","Dance"),
            new(0,-4,"Forbidden Archives","",Requires:"Seal"),
            new(-1,-4,"Prison","Iron circuit","Hammer","Seal"),
            new(1,-4,"Memory Vault","Glass circuit","Mirror","Seal"),
            new(0,-5,"Observatory","Star circuit","Stars","Seal"),
            new(0,-6,"Laboratory","Reflection","Perfect Knight","Iron circuit|Glass circuit|Star circuit"),
            new(0,-7,"Primordial Bridge","Crossing","Horror","Reflection"),
            new(0,-8,"Hall of the Seven","Seven lights","Pedestals","Crossing"),
            new(0,-9,"Final Descent","Rest at the seal",Requires:"Seven lights"),
            new(0,-10,"The Dream Chamber","Return the relics","Auren","Rest at the seal"));
    }

    static Trial FifthHall(Visit v)=>v.Chamber.Enemy switch{
        "Perfect Knight"=>new PerfectKnight(v),"Castellan"=>new Castellan(v),"Auren"=>new MemoryTrial(v),_=>new RoyalTrial(v)};

    internal void Reveal()
    {
        if(!Progress.RitualSeen){
            Say("Traveller","Where is the mage?");
            Say("Stranger","Who?");
            Say("Auren","I am Auren. They would have known me, of course. The seven who bound me here.");
            Say("Auren","You saved those people. Every last one of them. You simply did a little more than that.");
            pages.Enqueue(()=>{
                Speaker="Auren";Line="I chose you.";
                Options=new[]{new Reply("Why me?","No history here. Only a hunger for adventure."),
                    new Reply("What did you do to Bram?","I put a stranger in his memories. I could never make him love you."),
                    new Reply("And the relics?","A key. And now you carry every piece.")};
            });
            Say("Auren","An outsider. No past here. I made a place for you in their memories.");
            Say("Auren","Sons inherit their fathers' wars. Give them a choice and they begin again. I can take that choice away.");
            Say("Auren","For centuries, I thought humanity needed a better king. I was wrong. It needs a god.");
            Say("Auren","The seal is broken. All that remains is the death of a great warrior.");
            Say("Auren","A rusty sword. A silent mill. And look at you now. You have become magnificent.");
            Say("Auren","That ends here.");
            pages.Enqueue(()=>{Progress.RitualSeen=true;Advance();});
            Advance();
        }
    }
    internal void SpeakAtSeal(string who,params string[] words){foreach(string line in words)Say(who,line);Advance();}
    internal void LastChoice()
    {
        pages.Enqueue(()=>{
            Speaker="Auren";Line="Do you have any idea what they'll do with their freedom?";
            Options=new[]{new Reply("That's for them to decide.","..."),new Reply("They'll make mistakes. Just like you did.","..."),new Reply("They'll remember.","...")};
        });
        // He believes that the whole plan was his.
        if(Progress.Deaths>0){
            Say("Traveller","Every time I fell, you called me back. Why?");
            Say("Auren","I never called you back. I thought that was you.");
        }
        // The last thing that he could pay with was the reason he began.
        Say("Auren","I had one more. I was keeping it for the end. ...What was it for?");
        Say("Auren","I'm sorry. Have we met?");
        Say("Traveller",FallLine);
        Say("Traveller","I listen for him to land.");
        // The traded sword carries the same maker's mark.
        Progress.OriginalBlade=Gear.Item(20) is "rusty-sword" or "sword";
        foreach(string spirit in Progress.Victories)Say(spirit,spirit switch{
            "Aldren"=>"Grass breaks through the stone. Long hands take hold of the doorway.",
            "Sylvaran"=>"Roots stitch the cracks above you.",
            "Varkun"=>"In the cooling crystal you see your own reflection.",
            "Nerath"=>"The floor stops shaking. Something heavy holds it down.",
            "Azhar"=>"You remembered.",
            "Ylvara"=>"One snowflake lands in your palm. It doesn't melt.",
            _=>"He says nothing. He looks at the floor."});
        Advance();
    }
    internal void Release()
    {
        Progress.Blessed=true;
        Bless("Auren");
        Say("Rowan","A leaf. Look, Tobin. A real leaf!");
        Say("Maren","I can see the old tideline.");
        Say("Zahra","Azhar. Our king.");
        Say("Freya","The herd has come back.");
        Say("Azhar","I wanted so much to know what came next.");
        pages.Enqueue(()=>{RestAtInn();Transfer(Place.Bridge,new(406,235),"e");Advance();});
        Advance();
    }
    partial void RitualLoss(ref bool handled)
    {
        if(Chamber.Enemy!="Auren" || Memory)return;
        handled=true;
        RestAtInn();
        Say("Auren","Rest now. You've earned it.");
        Say("Willowbrook","Every face turns towards you at once. The ritual is complete.");
        pages.Enqueue(()=>{ToDistrict("keep/14",new(240,180),"n");Advance();});
        Advance();
    }
}
