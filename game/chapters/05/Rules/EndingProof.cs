using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// Drives the same Visit actions as the player, starting at the junction after the sixth guardian.
internal sealed class EndingProof(Visit start,Action<Visit,string> capture)
{
    internal Visit V=start;
    Visit.Journey P=>V.Progress;
    Vector2 Feet=>V.Feet;
    void Need(bool ok,string label)
    {
        if(!ok)throw new Exception($"{label}: {P.Area} {V.Map} {Feet} {V.Target} {V.Line} {V.Hero.Hearts} hp {V.Gear.Item(20)} {V.Scene}");
    }
    void Tick(Vector2 move=default,bool use=false,bool attack=false,bool guard=false,Vector2 aim=default)
    {
        ticks++;
        V.Step(1f/60,move,use,attack:attack,guard:guard,aim:aim);
    }
    int ticks;
    internal float Elapsed=>ticks/60f;
    bool fell;
    void Finish()
    {
        for(int i=0;i<2000 && V.Locked;i++){
            if(V.Line==Visit.FallLine && !fell){fell=true;capture(V,"fall");}
            if(V.WalkingDream){
                Tick(V.DreamFeet.Y>75?-Vector2.UnitY:Vector2.Zero,V.DreamFeet.Y<=75);
            }else Tick(use:V.Line!="");
        }
        Need(!V.Locked,"transition timeout");
    }
    void Walk(float x,float y)
    {
        for(int i=0;i<1000;i++){
            var d=new Vector2(x,y)-Feet;
            if(d.Length()<1.5f)return;
            Tick(V.Steer(Feet,new(x,y)));
            if(P.Area is "market" or "keep" && i is 24 or 72)
                capture(V,P.Area+"-walk-"+i);
            if(V.Locked){Finish();return;}
        }
        Need(false,$"walk {x},{y}");
    }
    void Use(string target)
    {
        Need(V.Target==target,"use "+target);
        Tick(use:true);Finish();
    }
    void Door(char dir)
    {
        string old=P.Area;
        bool hall=V.Chamber!=null;
        if(hall)Walk(240,145);else Walk(410,260);
        if(dir=='N')Walk(hall?240:410,hall?-60:0);
        if(dir=='S')Walk(hall?240:410,520);
        if(dir=='W')Walk(hall?-60:0,hall?145:260);
        if(dir=='E')Walk(820,hall?145:260);
        Need(P.Area!=old,"door "+dir);
        V=Visit.Resume(V.Save());
        Street();
    }
    void Route(string path){foreach(char d in path)Door(d);}
    void Claim()
    {
        Walk(V.Reach.X,V.Reach.Y);
        var item=V.Chamber.Object;
        string key=V.Temple.Door+":"+item;
        Use(item);
        Need(P.Taken.Contains(key),"pickup "+item);
        V=Visit.Resume(V.Save());
    }
    string Blade=>P.Traded?"sword":"rusty-sword";
    void Equip(string id)
    {
        if(P.Traded && id.StartsWith("rusty-"))id=id[6..];
        if(V.Gear.Item(20)==id || V.Gear.Item(21)==id)return;
        if(Inventory.TwoHanded(id) && V.Gear.Item(21)!="")Need(V.Gear.Equip(21),"shield removal");
        Need(V.Gear.Equip(Array.IndexOf(V.Gear.Slots,id)),"equip "+id);
    }
    void Sword(){Equip("rusty-sword");Equip("rusty-shield");}
    void River(int sign)
    {
        for(int i=0;i<4500 && !V.Transitioning;i++){
            if(sign<0 && Feet.Y<=144){Walk(Visit.LostChild.X,132);Use("Pip");return;}
            if(!V.Hero.Fight.Cleared && V.Hero.Fight.Foes.Any(f=>f.Life>0 && Vector2.Distance(f.Enemy,Feet)<94))
                MillProof.Fight(V);
            Tick(Vector2.Normalize(Visit.RiverPoint(Feet.Y+sign*22)-Feet));
        }
        Finish();
    }
    void West()
    {
        if(V.Map==Visit.Place.Green && Feet.X>800){Walk(385,346);Walk(90,330);Walk(8,340);}
    }
    void Home()
    {
        West();Walk(544,234);Use("Tavern");Walk(240,140);Use("Bram");
    }
    void Leave(){Walk(240,350);Use("Door");Walk(544,234);}
    void East(){Walk(712,234);Walk(90,330);Walk(385,346);Walk(842,340);}
    void Passage()
    {
        Leave();East();Use("Stranger");Walk(1200,346);
        Door('N');Walk(410,260);Walk(502,205);Use("Northern Passage");
        Route("NNN");
    }
    void Escort()
    {
        Sword();Route("SS");Home();Leave();Walk(711,236);
        Walk(90,330);Walk(385,330);Walk(385,127);Walk(409,94);Walk(409,53);Walk(387,53);Use("Mill road");
        River(-1);Need(P.Escort,"escort");
        River(1);Walk(409,64);Walk(409,128);Walk(385,133);Walk(385,330);Walk(90,330);Walk(8,340);
        Home();Need(P.HeardKnight,"dream six");
        Passage();
    }
    void Meet(Horde horde,Encounter battle,string name)
    {
        int deaths=P.Deaths;
        for(int i=0;i<9000 && !battle.Cleared;i++){
            Need(P.Deaths==deaths && V.Hero.Fight==battle,"defeat or exit");
            if(V.Hero.Hearts<=1)V.Drink();
            if(i%15==0)capture(V,"Horde-"+name);
            if(horde.Pack.Find(f=>f.Body.Life>0 && f.Warning && f.Ready is >.6f and <.63f) is {} one)capture(V,"Windup-"+one.Kind);
            var (way,swing)=HordeProof.Next(V,horde);
            Tick(way,attack:swing);
        }
        Need(battle.Cleared,"fight timeout "+name);
    }
    /// <summary>Clears the street, if somebody holds it.</summary>
    void Street()
    {
        if(V.RoadFight is not {} road)return;
        Equip("hammer");
        string area=P.Area;
        Meet(road.Horde,road.Battle,area);
        Need(P.SafeRoads.Contains(area),"safe street "+area);
    }
    /// <summary>Sir Caelan shows his ground. The traveller reads the floor and nothing else.</summary>
    void Dine(DinnerTrial t)
    {
        var battle=V.Hero.Fight;
        var seen=new HashSet<string>();
        void View(string what){if(seen.Add(what))capture(V,"Caelan-"+what);}
        for(int i=0;i<60*300 && !battle.Cleared;i++){
            Need(V.Hero.Fight==battle,"lost fight with Caelan");
            if(V.Hero.Hearts<=1)V.Drink();
            // The parts are as long as in play, but the traveller of this check may not fall.
            if(V.Hero.Hearts<=1)V.Hero.ChangeHealth(3);
            var pad=Footwork.Careful(V,t);
            Tick(pad.Move,attack:pad.Attack,guard:pad.Guard,aim:pad.Aim);
            if(t.Stroke is {} one){
                string kind=(t.Hushing?"hush":one.Long>0?"strip":"arc")+"-"+t.Part+(t.Unseen?"-dark":"");
                if(!one.Down && one.Progress>.6f)View(kind);
                if(one.Down)View(kind+"-lands");
            }
            if(t.Noise is {Age:>.5f} && t.Hushing)View("noise");
            if(t.Open && t.Time<1.2f)View("open-"+t.Now+"-"+t.Part);
            if(t.Now==DinnerTrial.Turn.Hide && t.Time<.2f)View("smoke");
            if(t.Now==DinnerTrial.Turn.Change && t.Time<1.3f)View("change-"+t.Part);
            if(t.Now==DinnerTrial.Turn.Kindle && t.Kindled>.5f)View("kindles");
        }
        Need(battle.Cleared,"timeout with Caelan");
        View("falls");
        for(int i=0;i<2000 && V.Locked;i++)Tick(use:V.Line!="");
        View("silence");
        Finish();
    }
    /// <summary>Auren shows his ground too. A traveller who stands still loses, and the ritual ends in the room above.</summary>
    void Remember(MemoryTrial t,int loseAt)
    {
        var battle=V.Hero.Fight;
        int deaths=P.Deaths;
        if(loseAt>0){
            t.Skip(loseAt);
            for(int j=0;j<60*120 && (!V.Locked || V.Line is "What drawing?" or "Has my mother come?");j++)Tick(use:V.Line!="");
            Finish();
            Need(P.Area=="keep/14" && P.RitualSeen && !P.Blessed && P.Deaths==deaths && V.Hero.Hearts>0,"ritual recovery "+loseAt);
            Door('N');Use("Stranger");
            Need(V.Challenge is MemoryTrial {Part:1,Peaceful:false},"ritual restart");
            return;
        }
        var seen=new HashSet<string>();
        void View(string what){if(seen.Add(what))capture(V,"Auren-"+what);}
        for(int i=0;i<60*360 && !battle.Cleared;i++){
            Need(V.Hero.Fight==battle && P.Deaths==deaths,"lost fight with Auren");
            if(V.Hero.Hearts<=1)V.Drink();
            // The parts are as long as in play, but the traveller of this check may not fall.
            if(V.Hero.Hearts<=1)V.Hero.ChangeHealth(3);
            if(t.Now==MemoryTrial.Turn.Meadow){
                View("meadow");
                if(V.Target=="Show drawing"){Use("Show drawing");continue;}
            }
            if(V.Line!=""){View("says-"+t.Part);Tick(use:true);continue;}
            var pad=Footwork.Careful(V,t);
            Tick(pad.Move,attack:pad.Attack,guard:pad.Guard,aim:pad.Aim);
            foreach(var one in t.Marks){
                if(!one.Shown)continue;
                string kind=one.Kind+"-"+t.Part+(t.Floor==2?"-ceiling":"");
                if(!one.Down && one.Progress>.7f)View(kind);
                if(one.Time<-.08f)View(kind+"-lands");
            }
            if(t.Progress>.5f && t.Now is not (MemoryTrial.Turn.Rest or MemoryTrial.Turn.Strike or MemoryTrial.Turn.Wake or MemoryTrial.Turn.Go))View(t.Now+"-"+t.Part+(t.Now==MemoryTrial.Turn.Turning?"-"+t.Floor:""));
            if(t.Now==MemoryTrial.Turn.Rest && t.ChildStep>=1)View("child");
            if(t.Now==MemoryTrial.Turn.Ages && t.Ages[0].Step is >.4f and <.8f)View("steps-out");
        }
        Need(battle.Cleared,"timeout with Auren");
        Finish();
        View("gone");
    }
    void Fight(int loseAt=0)
    {
        var battle=V.Hero.Fight;
        if(V.Challenge is DinnerTrial){Equip("saber");Equip("greatshield");}
        else if(V.Challenge is MemoryTrial)Sword();
        else if(V.Challenge is RoyalTrial){Equip("saber");Equip("greatshield");}
        // The greatshield is their reward.
        else if(V.Challenge is TwinWardens)Equip("hammer");
        else if(V.Challenge is SecretTrial){Equip("rusty-sword");Equip("greatshield");}
        else Equip("hammer");
        int deaths=P.Deaths;
        if(V.Chamber.Enemy!="")capture(V,V.Chamber.Enemy+"-entry");
        if((V.Challenge as RoyalTrial)?.Horde is {} royal){Meet(royal,battle,V.Chamber.Enemy);Finish();return;}
        if((V.Challenge as OathTrial)?.Horde is {} city){Meet(city,battle,V.Chamber.Enemy);Finish();return;}
        if(V.Target is "Caelan" or "Stranger")Use(V.Target);
        if(V.Challenge is DinnerTrial dinner){Dine(dinner);return;}
        if(V.Challenge is MemoryTrial king){Remember(king,loseAt);return;}
        var pupil=new BoutPlayer();
        for(int i=0;i<12000 && !battle.Cleared;i++){
            Need(P.Deaths==deaths && V.Hero.Fight==battle,"defeat or exit");
            if(V.Hero.Hearts<=1)V.Drink();
            if(V.Challenge is Bout){
                var (step,look,strike)=pupil.Play(V,1f/60);
                Tick(step,use:pupil.Use,attack:strike,aim:look);
                if(V.Locked)Finish();
                continue;
            }
            var f=battle.Foes.Where(f=>f.Life>0).MinBy(f=>Vector2.Distance(f.Enemy,Feet));
            Vector2 goal=f.Enemy;
            bool attack=true,block=false;
            if(V.Challenge is RoyalTrial t){
                if(t.Active){
                    goal=t.Focus;
                    if(goal.Y<99 && Feet.Y>109 && Math.Abs(Feet.X-240)<32)goal=new(293,114);
                    attack=false;
                    if(V.Chamber.Enemy=="Hammer")Equip("hammer");
                    if(V.Target!="" && Vector2.Distance(goal,Feet)<32){Use(V.Target);continue;}
                }
            }else if(V.Challenge is OathTrial oath){
                if(oath.Lesson){
                    goal=OathTrial.Stones[OathTrial.Sequence[oath.Riddle]];
                    attack=false;
                    if(V.Target!="" && Vector2.Distance(goal,Feet)<32){Use(V.Target);continue;}
                }
                block=f.Attack is >1.22f and <2.05f;
            }
            if(V.Challenge is SecretTrial secret and not Bout){
                // Step off the ring, then strike while the foe rests.
                int k=Array.IndexOf(battle.Foes,f);
                if(f.Attack>SecretTrial.Rested && f.Attack<=SecretTrial.Settled+.1f && Vector2.Distance(Feet,secret.Mark(k))<secret.Reach+8){
                    var off=Feet-secret.Mark(k);
                    goal=V.Ground(Feet+(off.Length()<2?Vector2.UnitY:Vector2.Normalize(off))*60);
                    if(Vector2.Distance(goal,Feet)<20)goal=new(240,145);
                    attack=false;
                }
                block=f.Attack is >SecretTrial.Rested and <SecretTrial.Impact+.1f;
            }
            if(battle.Shot is {Reflected:false})block=true;
            var d=goal-Feet;
            bool reach=d.Length()<34 && attack;
            bool swing=reach && !block && V.Hero.SwingTime==0;
            var aim=battle.Shot is {Reflected:false} bolt?-bolt.Direction:f.Enemy-Feet;
            if(V.Gear.Item(21)=="")block=false;
            if(swing){if(V.Gear.Item(21)=="")Tick(Vector2.Normalize(d));else Tick(guard:true,aim:aim);}
            Tick(d.Length()>(attack?26:3)?Vector2.Normalize(d):default,attack:swing,guard:block || swing,aim:aim);
            if(V.Locked)Finish();
        }
        Need(battle.Cleared,"fight timeout");Finish();
    }
    internal void Retry(int phase){Door('N');Fight(phase);}
    void Take(char dir){Door(dir);Fight();Claim();}
    internal void Play()
    {
        Escort();
        Route("NN");Take('N');Door('N');
        Take('W');Door('E');Take('E');Door('W');
        Take('N');Take('N');Take('N');Take('N');Take('N');
        Need(P.SevenDream,"dream seven");
        Route("SSSSSSS");
        West();Walk(544,234);Use("Tavern");Walk(240,285);Walk(108,286);Use("Pip");
        Walk(240,285);Walk(240,140);int day=P.Day;Use("Bram");Need(P.Still && P.Day==day+1,"the still night");Passage();
        Need(P.CastleOpen,"castle");
        Route("EN");Take('N');Take('W');Door('E');Take('E');Door('W');
        Take('N');Take('N');Door('N');
        Take('W');Sword();Door('E');Take('E');Door('W');
        Take('N');Take('N');Take('N');Take('N');Take('N');
        Sword();Walk(134,137);
        for(int i=0;i<3;i++){Use("Forge");Need(P.Temper[Blade]==i+1,"temper");}
        V=Visit.Resume(V.Save());
        Need(P.Temper[Blade]==3,"upgraded sword");
        capture(V,"descent");
        Take('N');Need(P.Blessed && P.OriginalBlade,"blessing with Oswin's blade");
        Walk(451,230);Use("Bram");Walk(491,230);Use("Pip");Walk(567,238);Use("Bucket");
        Walk(472,230);Use("Pour");
        if(Visit.HasDepths){
            Use("Jump");Need(P.Rippled && !V.Credits,"the late ripple");
            V=Visit.Resume(V.Save());
            Need(V.Target=="Puddle" && V.Hero.MaxHearts==10,"no way down");
            Tick(use:true);
            for(int i=0;i<400 && !V.Under;i++)Tick();
            Need(V.Under && V.CanSave && Visit.Resume(V.Save()).Target=="Puddle","a save on the way down");
            Visit.PlayDepths(V,capture);
            Finish();
            Need(V.Returned && V.Hero.MaxHearts==3 && V.Map==Visit.Place.Bridge,"home with three hearts");
            V=Visit.Resume(V.Save());
            Need(V.Hero.MaxHearts==3,"three hearts in a save");
            Walk(462,230);Walk(567,238);Use("Bucket");Walk(472,230);Use("Pour");
        }
        Tick(use:true);Need(V.Credits,"jump");
        for(int i=0;i<540;i++)Tick();
        capture(V,"credits");Finish();
        Need(!Visit.HasDepths || V.Ended,"the last scene");
        V=Visit.Resume(V.Save());
        Need(P.Farewell==5 && P.Blessed,"morning");capture(V,"morning");
    }

    void Mechanism()
    {
        var trial=(SecretTrial)V.Challenge;
        Walk(V.Reach.X,V.Reach.Y);Tick(use:true);
        Need(!V.Has(V.Chamber.Object),"sealed mechanism bypass");
        for(int i=0;i<2;i++){
            var station=trial.Station;
            Walk(station.X,station.Y);Use(trial.Action);
        }
        Claim();
    }
    void Optional(string site)
    {
        if(site!="burrow"){Walk(410,260);Walk(322,250);}
        Need(site=="burrow"?V.Target=="Waterfall cave":V.Target.StartsWith("Enter the "),"entrance prompt "+V.Target);
        Use(V.Target);
        Need(P.Area==site+"/0" && V.Beyond!="","secret entrance");
        Door('N');Fight();Claim();
        if(site=="armory"){
            Take('W');Take('N');Door('E');Fight();Mechanism();Take('E');Take('S');Route("WN");
        }else{
            if(site=="thorncourt"){Door('N');Fight();}
            if(site!="burrow"){Take('W');Door('E');Take('E');Door('W');}
            if(site!="thorncourt"){Door('N');Fight();}
            Mechanism();
            Need(V.Has(V.Chamber.Object),"secret puzzle");
        }
        Door('N');Fight();capture(V,site);Claim();
        Route("SSSS");
        Need(!P.Area.StartsWith(site),"return home");
        V=Visit.Resume(V.Save());
    }
    internal void Postgame(Func<Visit,Visit> leaveMemory=null)
    {
        Walk(544,234);Use("Tavern");Walk(240,300);Walk(600,300);Walk(600,138);
        for(int i=0;i<V.Memories.Length*2;i++){
            string original=V.Save();
            Need(V.Target=="Memories","booth");
            Tick(use:true);
            if(i%2==0)V.Step(1f/60,default,true,select:2);
            V.Step(1f/60,default,true,select:i%2==0?-1:0);
            var copy=V.FollowMemory(0);
            Need(copy.Memory && !copy.CanSave && copy.Awakened==(i%2==0),"isolated replay");
            for(int j=0;j<30;j++)copy.Step(1f/60,default,false);
            if(leaveMemory!=null)Need(leaveMemory(copy)==V,"return from memory");
            Need(copy.Waking==V && V.Save()==original,"unchanged world");
        }
        Walk(600,300);Walk(240,300);Leave();
        Walk(712,234);Walk(90,330);Walk(385,330);Walk(385,524);Walk(530,535);
        Optional("burrow");Walk(385,524);Walk(385,346);Walk(1200,346);
        Route("WWN");Optional("thorncourt");Route("SEEEEN");Optional("crucible");
        Route("SWWNWWNNE");Optional("blackwake");Route("WSSEEEEN");Optional("khepra");
        Route("SWWNNNWNNN");Optional("crystalabyss");Route("SSSESSS");
        Walk(410,260);Walk(502,205);Use("Northern Passage");Route("NN");Optional("armory");
        Route("SSSSS");Walk(639,350);Walk(704,310);Use("Well");
        Need(P.AdventurerCloak && P.Blessed && P.Victories.Length==7 && V.Hero.MaxHearts==10,"seven secrets");
        V=Visit.Resume(V.Save());
    }
}
