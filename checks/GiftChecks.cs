using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The eight blessings, one rule at a time, and how many the traveller carries.</summary>
static class GiftChecks
{
    const float Frame=1f/60;
    static void Require(bool ok,string message){if(!ok)throw new Exception("Gift check: "+message);}
    static bool Close(float a,float b)=>Math.Abs(a-b)<.001f;

    /// <summary>An open floor, a traveller in the middle and foes that only stand there.</summary>
    sealed class Floor
    {
        internal readonly StreetRun Hero=new();
        internal readonly Encounter Fight;
        internal readonly Inventory Gear=new(){Slots=new string[Inventory.SlotCount]};
        internal float Theirs;
        internal Floor(Gift gifts,params float[] lives)
        {
            Fight=new(){Boundary=p=>p,Foes=lives.Select((life,i)=>new Foe{Life=life,Enemy=new(200+i*200,100)}).ToArray()};
            Fight.Pattern=(_,_,dt)=>Theirs+=dt;
            Hero.EnterEncounter(Fight,new(170,100),0);
            Hero.Gifts.Carried=gifts;
            Gear.Slots[Inventory.WeaponSlot]="sword";
            Gear.Slots[Inventory.ShieldSlot]="shield";
            Tick();
        }
        internal void Tick(float seconds=Frame,Vector2 move=default)
        {
            for(int i=(int)MathF.Round(seconds/Frame);i>0;i--)Hero.Step(move,false,Frame,Gear);
        }
        internal float Hit(float damage=1,int foe=0)
        {
            float before=Fight.Foes[foe].Life;
            Fight.Damage(Fight.Foes[foe],Vector2.UnitX,damage,0,false);
            return before-Fight.Foes[foe].Life;
        }
        /// <summary>A blow from the front. Returns what it cost.</summary>
        internal float Blow(float hearts=1,float side=1,Encounter.AttackKind kind=Encounter.AttackKind.Melee)
        {
            Fight.Impact=0;
            float before=Hero.Hearts;
            Fight.ResolveHit(Hero,Gear,new(side,0),kind,hearts);
            return before-Hero.Hearts;
        }
    }

    internal static void Run()
    {
        HeldDoor();Growth();SecondBeat();HeldBreath();CutName();StillHeart();Hush();KeptMemory();MillRoad();Carry();
        Console.WriteLine("PASS eight blessings, each with and without its gift");
        Console.WriteLine("PASS the mill road and its copy with The Hush, Cut Name and Held Breath");
        Console.WriteLine("PASS two blessings or all eight, the change at an inn, and old saves");
    }

    static void HeldDoor()
    {
        float Guarded(Gift gift,out float moved)
        {
            var f=new Floor(gift,9);
            f.Hero.GuardHeld=true;
            f.Tick();
            float x=f.Hero.Feet.X,cost=f.Blow(2);
            f.Tick(.5f);
            moved=Math.Abs(f.Hero.Feet.X-x);
            return cost;
        }
        float plain=Guarded(Gift.None,out float back),held=Guarded(Gift.HeldDoor,out float still);
        Require(Close(held*2,plain) && held>0,"a blocked blow costs half");
        Require(back>5 && still==0,"a blocked blow does not push");
        var f=new Floor(Gift.HeldDoor,9){Hero={GuardHeld=true}};
        f.Tick();
        float start=f.Hero.Feet.X;
        Require(Close(f.Blow(1,-1),1),"a blow from behind costs the same");
        f.Tick(.5f);
        Require(f.Hero.Feet.X>start+5,"a blow from behind still pushes");
        float Shot(Gift gift)
        {
            var g=new Floor(gift,9);
            g.Fight.Shot=new Bolt{Position=g.Fight.Foes[0].Enemy-new Vector2(17,0),Direction=Vector2.UnitX,ReturnDamage=Bolt.OakDamage};
            g.Tick(.2f);
            return 9-g.Fight.Foes[0].Life;
        }
        Require(Shot(Gift.None)>0 && Close(Shot(Gift.HeldDoor),Shot(Gift.None)*Gifts.ShotShare),"a returned shot hits harder");
    }

    static void Growth()
    {
        var f=new Floor(Gift.None,9);
        f.Blow(9);
        Require(f.Hero.Hearts==0,"a killing blow kills");
        f=new Floor(Gift.Growth,9);
        f.Blow(9);
        Require(f.Hero.Hearts==Gifts.LastBreath && f.Blow(9)==0,"left standing, with a moment to get away");
        f.Tick(Gifts.GraceSeconds+.1f);
        f.Blow(9);
        Require(f.Hero.Hearts==0,"only once in a fight");
        f=new Floor(Gift.Growth,9);
        f.Blow(9);
        f.Hero.EnterEncounter(f.Fight,f.Hero.Feet,0);
        f.Blow(9);
        Require(f.Hero.Hearts>0,"ready again in the next fight");
    }

    static void SecondBeat()
    {
        var f=new Floor(Gift.SecondBeat,20);
        Require(string.Join(" ",Enumerable.Range(0,6).Select(_=>f.Hit()))=="1 1 2 1 1 2","every third hit lands twice");
        // A guardian who cannot be hurt now does not use up a beat.
        f=new Floor(Gift.SecondBeat,20);
        f.Fight.LifeFloor=foe=>foe.Life;
        for(int i=0;i<5;i++)f.Hit();
        Require(f.Hero.Gifts.Beats==0,"a glancing hit is no beat");
        f.Fight.LifeFloor=_=>19.5f;
        f.Hit();
        Require(f.Fight.Foes[0].Life==19.5f,"no beat goes past the end of a phase");
    }

    static void HeldBreath()
    {
        foreach(var gift in new[]{Gift.None,Gift.HeldBreath}){
            var f=new Floor(gift,1,9);
            f.Hit();
            f.Theirs=0;
            Require(gift==Gift.None || f.Blow()==0,"a frozen enemy cannot hurt");
            f.Tick(.9f);
            Require(gift==Gift.None?f.Theirs>.8f:f.Theirs==0,"the others stop: "+gift);
            Require(f.Hit(1,1)==1,"the traveller can still strike");
            f.Tick(.5f);
            Require(f.Theirs>.3f && f.Blow()==1,"then they go on");
        }
        var late=new Floor(Gift.HeldBreath,2,9);
        late.Gear.Slots[Inventory.WeaponSlot]="crescent";
        late.Hero.Swing(late.Gear);
        for(int i=0;i<90 && !late.Fight.Stopped;i++){
            late.Fight.Strike(late.Fight.Foes[0],late.Hero,late.Gear,Vector2.UnitX);
            late.Tick(Frame);
        }
        Require(late.Fight.Foes[0].Life==0 && late.Fight.Stopped,"the late cut of a weapon counts too");
        var last=new Floor(Gift.HeldBreath,1);
        last.Hit();
        Require(!last.Fight.Stopped,"nobody is left to stop");
        var poison=new Floor(Gift.HeldBreath,1,9);
        poison.Fight.Foes[0].Poison=1;
        poison.Tick(1.1f);
        Require(poison.Fight.Foes[0].Life==0 && poison.Fight.Stopped,"poison counts too");
    }

    static void CutName()
    {
        void Charge(Floor f,float seconds)
        {
            f.Gear.Slots[Inventory.WeaponSlot]="trident";
            f.Hero.SpecialHeld=true;
            f.Hero.Special(f.Gear);
            f.Tick(seconds);
            f.Hero.SpecialHeld=false;
            f.Tick(.1f);
        }
        foreach(bool open in new[]{true,false}){
            var f=new Floor(Gift.CutName,20);
            var foe=f.Fight.Foes[0];
            f.Fight.SignatureAllowed=_=>open;
            f.Fight.Used("sweep");
            Charge(f,.2f);
            Require(!f.Fight.Banned("sweep"),"half a charge cuts nothing");
            f.Tick(2);
            Charge(f,.8f);
            Require(f.Fight.Banned("sweep") && !f.Fight.Banned("reach"),"a full charge takes the last attack");
            Require(!f.Fight.Starts(foe,"sweep") && f.Fight.Starts(foe,"reach"),"other attacks remain");
            f.Tick(Gifts.CutSeconds-.5f);
            Require(f.Fight.Banned("sweep"),"for ten seconds");
            f.Tick(1);
            Require(f.Fight.Starts(foe,"sweep"),"and then it comes back");
        }
        var none=new Floor(Gift.None,20);
        none.Fight.Used("sweep");
        Charge(none,.8f);
        Require(!none.Fight.Banned("sweep"),"no gift, no cut");
    }

    static void StillHeart()
    {
        var f=new Floor(Gift.StillHeart,9);
        f.Tick(Gifts.IceSeconds-.5f);
        Require(!f.Hero.Gifts.Ice && f.Blow()==1,"no ice yet");
        f.Tick(Gifts.IceSeconds-.5f);
        Require(!f.Hero.Gifts.Ice,"a wound starts the count again");
        f.Tick(1);
        Require(f.Hero.Gifts.Ice && f.Blow(3)==0 && !f.Hero.Gifts.Ice && f.Blow()==1,"the ice takes one hit and breaks");
        f.Tick(Gifts.IceSeconds+.1f);
        f.Gear.Slots[Inventory.WeaponSlot]="crescent";
        f.Fight.Foes[0].Enemy=new(400,100);
        float hearts=f.Hero.Hearts;
        f.Hero.Swing(f.Gear);
        f.Tick(1.2f);
        Require(f.Hero.Hearts==hearts && !f.Hero.Gifts.Ice,"the ice also takes your own late cut");
        f.Fight.Foes[0].Life=0;
        f.Tick(Gifts.IceSeconds+1);
        Require(!f.Hero.Gifts.Ice,"no ice in an empty room");
    }

    static void Hush()
    {
        var f=new Floor(Gift.Hush,20);
        f.Tick(Gifts.StillSeconds-.5f);
        f.Tick(.1f,Vector2.UnitY);
        f.Tick(Gifts.StillSeconds-.5f);
        Require(!f.Fight.Unseen,"a step starts the count again");
        f.Tick(.6f);
        Require(f.Fight.Unseen && !f.Fight.Starts(f.Fight.Foes[0]),"nobody attacks what they cannot see");
        var at=f.Hero.Feet;
        f.Tick(.5f,Vector2.UnitY);
        Require(f.Fight.Unseen && f.Fight.Seen(f.Hero.Feet)==at && f.Hero.Feet!=at,"they remember the last place");
        Require(f.Hit()==Gifts.HushShare && !f.Fight.Unseen && f.Hit()==1,"one strong hit ends it");
        f.Tick(Gifts.StillSeconds+.1f);
        Require(f.Fight.Unseen && f.Blow()==1 && !f.Fight.Unseen,"a wound ends it");
        f.Tick(Gifts.StillSeconds+.1f);
        f.Tick(Gifts.HushSeconds,Vector2.UnitY);
        Require(!f.Fight.Unseen,"it fades by itself, so a guardian never waits for ever");
    }

    /// <summary>A traveller who comes back to the mill road brings later blessings.</summary>
    static void MillRoad()
    {
        foreach(var kind in new[]{"Strawman","Neighbour","Plough Horse","Mower","Corn Doll"}){
            (Floor,MillFolk) Meet()
            {
                var f=new Floor(Gift.None,1);
                var band=kind=="Corn Doll"?Enumerable.Range(0,5).Select(i=>(kind,new Vector2(150+i*10,120),9f)).ToArray():new[]{(kind,new Vector2(200,100),9f)};
                var folk=new MillFolk(Visit.Resume(HallChecks.Fresh().ToJsonString()),f.Fight,band);
                f.Fight.Foes=folk.Foes;f.Fight.Pattern=folk.Tick;
                return (f,folk);
            }
            bool Attacks(Floor f,float seconds)
            {
                float hearts=f.Hero.Hearts;
                bool begun=false;
                for(float t=0;t<seconds;t+=Frame){f.Tick();begun|=f.Fight.Foes.Any(foe=>foe.Attack>0);}
                return begun || f.Hero.Hearts<hearts;
            }
            var (plain,_)=Meet();
            Require(Attacks(plain,9),kind+" attacks a traveller it sees");
            var (hush,_)=Meet();
            hush.Hero.Gifts.Pose(Gift.Hush,hush.Fight);
            Require(!Attacks(hush,Gifts.HushSeconds-.2f),kind+" leaves an unseen traveller alone");
            hush.Hero.Gifts.Carried=Gift.None;
            Require(Attacks(hush,9),kind+" goes on when the traveller shows again");
            var (cut,_)=Meet();
            foreach(var foe in cut.Fight.Foes){foe.Cut="attack";foe.CutTime=Gifts.CutSeconds;}
            Require(!Attacks(cut,Gifts.CutSeconds-.2f),kind+" cannot use a name that is cut");
            var (held,_)=Meet();
            held.Tick(1);
            var before=held.Fight.Foes.Select(foe=>foe.Enemy).ToArray();
            held.Hero.Gifts.Pose(Gift.HeldBreath,held.Fight);
            held.Tick(.9f);
            Require(before.SequenceEqual(held.Fight.Foes.Select(foe=>foe.Enemy)),kind+" stops with the others");
        }
        (Floor,Mimic) Copy()
        {
            var f=new Floor(Gift.None,9);
            var copy=new Mimic(f.Fight.Foes[0],(_,to)=>to);
            f.Fight.Pattern=(hero,gear,dt)=>copy.Tick(f.Fight,hero,gear,dt);
            f.Tick(.1f);
            return (f,copy);
        }
        foreach(var gift in new[]{Gift.None,Gift.Hush,Gift.CutName}){
            var (f,copy)=Copy();
            if(gift==Gift.Hush)f.Hero.Gifts.Pose(gift,f.Fight);
            if(gift==Gift.CutName){copy.Body.Cut="attack";copy.Body.CutTime=9;}
            f.Hero.Swing(f.Gear);
            f.Tick(.1f);
            Require(copy.Warning==(gift==Gift.None),"the copy swings back unless "+gift);
        }
        var (stop,late)=Copy();
        stop.Hero.Gifts.Pose(Gift.HeldBreath,stop.Fight);
        var at=late.Body.Enemy;
        stop.Tick(.9f,Vector2.UnitY);
        Require(late.Body.Enemy==at,"the copy stops too");
        stop.Tick(.8f);
        Require(Math.Abs(late.Body.Enemy.Y-at.Y)<20,"it does not catch up on the steps it missed");
    }

    static void KeptMemory()
    {
        foreach(var gift in new[]{Gift.None,Gift.KeptMemory}){
            var f=new Floor(gift,20);
            f.Blow(1.5f);
            f.Tick(1);
            f.Hit();
            Require(f.Hero.Hearts==(gift==Gift.None?1.5f:3),"a quick answer heals the wound: "+gift);
            f.Hit();
            Require(f.Hero.Hearts<=3,"once for each wound");
        }
        var late=new Floor(Gift.KeptMemory,20);
        late.Blow();
        late.Tick(Gifts.MemorySeconds+.1f);
        late.Hit();
        Require(late.Hero.Hearts==2,"too late");
    }

    static readonly string[] order={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    static void Carry()
    {
        int limit=Visit.CarryLimit;
        try{
            for(int won=0;won<=7;won++){
                var v=new Visit();
                v.Progress.Victories=order[..won];
                foreach(int most in new[]{2,8}){
                    Visit.CarryLimit=most;
                    Require(v.Carrying.Select(b=>b.From).SequenceEqual(order[..won].TakeLast(most)),"the newest "+most+" of "+won);
                    Require(v.ChoosesBlessings==(won>most),"a choice only when there is one");
                }
                v.Step(Frame,default,false);
                Require(BitOperations.PopCount((uint)v.Hero.Gifts.Carried)==won,"all "+won+" work");
            }
            var end=new Visit();
            end.Progress.Victories=order;
            Require(end.Earned.Length==7,"Auren's comes last");
            end.Progress.Blessed=true;
            Require(end.Earned.Length==8 && end.Carrying.Length==8,"all eight");
            Visit.CarryLimit=2;
            Require(end.Carrying[^1].From=="Auren","the newest of eight");
            end.Carry("Aldren");
            Require(end.Carrying.Select(b=>b.From).SequenceEqual(new[]{"Auren","Aldren"}),"a chosen one takes the older place");
            end.MemoryRank=1;
            Require(end.Earned.Single().From=="Aldren" && end.Carrying.Length==1,"a memory knows only its own time");

            // A save keeps the choice. An old save has none and gets the newest.
            var save=BlessingChecks.Crown();
            Require(!save["Progress"].AsObject().ContainsKey("Carried"),"this save is older than the blessings");
            var old=Visit.Resume(save.ToJsonString());
            Require(old.Carrying.Single().Gift==Gift.HeldDoor,"an old save has Aldren's gift");
            save["Progress"]["Carried"]=new JsonArray("Aldren");
            Require(Visit.Resume(Visit.Resume(save.ToJsonString()).Save()).Progress.Carried.Single()=="Aldren","the choice survives a save");
            foreach(var bad in new[]{new JsonArray("Caelan"),new JsonArray("Aldren","Aldren"),null}){
                save["Progress"]["Carried"]=bad;
                bool refused=false;
                try{Visit.Resume(save.ToJsonString());}catch(InvalidDataException){refused=true;}
                Require(refused,"a blessing nobody gave");
            }

            // An innkeeper lets the traveller change them, one page for each.
            var inn=BlessingChecks.Crown();
            var gate=Visit.InnGate("ironhaven");
            inn["X"]=gate.X;inn["Y"]=gate.Y+5;
            inn["Progress"]["Area"]="ironhaven";
            inn["Progress"]["Visited"].AsArray().Add((JsonNode)"ironhaven");
            var guest=Visit.Resume(inn.ToJsonString());
            guest.Progress.Victories=order[..3];
            guest.Step(Frame,default,true);
            Require(guest.Speaker=="Innkeeper" && guest.Options.Length==3,"the innkeeper offers it");
            guest.Step(Frame,default,false,2);guest.Step(Frame,default,true);
            Require(guest.Speaker=="Blessings" && guest.Line.StartsWith("Held Door"),"the first page");
            guest.Step(Frame,default,true);
            Require(guest.Carrying.Select(b=>b.From).SequenceEqual(new[]{"Varkun","Aldren"}),"Held Door takes the place of Growth");
            guest.Step(Frame,default,false,2);guest.Step(Frame,default,true);
            Require(guest.Speaker=="" && guest.Line=="","done");

            // A new blessing says its name, and the room it takes.
            var hall=Visit.Resume(BlessingChecks.Crown().ToJsonString());
            foreach(var foe in hall.Hero.Fight.Foes)foe.Life=0;
            for(int i=0;i<90;i++)hall.Step(Frame,default,false);
            Require(hall.Rewards.Any(r=>r.Title=="Growth") && hall.Carrying.Length==2 && hall.Progress.Carried.Single()=="Sylvaran","Sylvaran gives Growth");
        }finally{Visit.CarryLimit=limit;}
    }
}
