using System;
using System.Linq;
using System.Numerics;

// Engine-check driver: real Visit.Step input from an Inn save through each peer order.
internal sealed class ThirdProof(Visit initial,Action<Visit,string> capture=null,bool allowChant=false)
{
    const float Dt=1f/60;
    internal Visit Game=initial;
    int ticks;
    internal float Elapsed=>ticks*Dt;
    Visit.Journey P=>Game.Progress;
    void Need(bool ok,string message){if(!ok)throw new Exception($"Chapter III {message}: {P.Area} {Game.Feet} {Game.Target}");}
    readonly System.Collections.Generic.HashSet<string> views=new();
    void Observe()
    {
        if(capture==null || Game.Locked || Game.Current?.Chapter!=3)return;
        void Once(string name){
            if(views.Add(name))capture(Game,"View-"+name);
        }
        if(Game.Chamber!=null){
            string room=Game.Chamber.Name;
            Once(room);
            if(Game.Challenge is ThirdTrial t && t.Boss && !Game.Hero.Fight.Cleared){
                if(t.Nerath && t.Sea==ThirdTrial.Tide.Slam || t.Ylvara && t.Move==ThirdTrial.Frost.Bite){
                    if(t.Clock>t.Duration-.02f)Once(room+"-contact");
                    else if(t.Clock>t.Duration*.6f)Once(room+"-prepare");
                }
                if(t.Azhar && t.Light<=0 && t.Clock is >1.1f and <1.95f)
                    Once(room+(t.Clock>1.93f?"-contact":"-prepare"));
                if(t.Ylvara && t.Move==ThirdTrial.Frost.Dive)Once("flight-"+(int)(t.Clock*10));
                if(t.Ylvara && t.Move==ThirdTrial.Frost.Sweep && t.Clock<.025f ||
                   t.Nerath && t.Sea==ThirdTrial.Tide.Sweep && t.Clock<.025f ||
                   t.Azhar && t.Light<=0 && t.Clock is >=1.95f and <1.98f)Once(room+"-impact");
            }
            if(Game.Hero.Fight is {Cleared:false} battle){
                float attack=battle.Foes[0].Attack;
                if(attack is >1 and <1.1f)Once(room+"-windup");
                if(Game.Chamber.Enemy=="Golden Executioner"?attack is >0 and <.02f:attack is >.65f and <.72f)Once(room+"-strike");
            }
            return;
        }
        var p=Game.Feet;
        string area=P.Area;
        if(Math.Abs(p.X-410)<3 && Math.Abs(p.Y-260)<3)
            Once(area+(P.Victories.Length==3?"":"-return"));
        if(Math.Abs(p.Y-150)<2 || Math.Abs(p.X-310)<2 || Math.Abs(p.X-510)<2)
            Once(area+"-approach");
        if(Math.Abs(p.Y-99)<2)Once(area+"-north");
        if(Math.Abs(p.Y-99)<2 && P.Taken.Contains("undertow:Relic of the Tides") && area is "quarter" or "salthaven")
            Once(area+"-drained");
        if(area=="quarter" && p.Y is >90 and <175 && P.Victories.Length==3)
            Once("current-"+(int)(p.Y/10));
        if(area=="quarter" && Math.Abs(p.Y-368)<2)Once(area+"-south");
    }
    void Tick(Vector2 move=default,bool use=false,bool attack=false,bool guard=false,Vector2 aim=default)
    {
        Game.Step(Dt,move,use,attack:attack,guard:guard,aim:aim);
        ticks++;
        Observe();
    }
    void Finish(){for(int i=0;i<1800&&Game.Locked;i++)Tick(use:Game.Line.Length>0);Need(!Game.Locked,"transition timeout");try{Game=Visit.Resume(Game.Save());}catch(Exception e){throw new Exception($"reload failed at {Game.Map}/{P.Area} {Game.Feet}, door {Game.Current?.Name}, chamber {Game.Chamber?.Name}: {e.Message}",e);}}
    void Walk(float x,float y){for(int i=0;i<900;i++){var d=new Vector2(x,y)-Game.Feet;if(d.Length()<1.4f)return;Tick(Game.Steer(Game.Feet,new(x,y)));if(Game.Locked){Finish();return;}}Need(false,$"walk {x},{y}");}
    /// <summary>One frame of a careful player: leave a blow that is on its way, wait for what is hidden, hit what is open.</summary>
    void FightHorde(Horde horde,Func<Vector2,bool> free)
    {
        var feet=Game.Feet;
        var one=horde.Pack.Where(f=>f.Body.Life>0).OrderBy(f=>f.Bare?0:1).ThenBy(f=>Vector2.DistanceSquared(f.Body.Enemy,feet)).FirstOrDefault();
        if(one==null){Tick();return;}
        var gap=one.Body.Enemy-feet;
        if(horde.Threatens(feet)){
            for(int far=10;far<=80;far+=10)for(int i=0;i<16;i++){
                float a=MathF.Atan2(-gap.Y,-gap.X)+(i%2==0?1:-1)*((i+1)/2)*MathF.PI/8;
                var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
                if(horde.Threatens(feet+way*far) || !free(feet+way*far) || !free(feet+way*8) || !Game.Hero.Fight.Clear(feet+way*4,feet))continue;
                Tick(way);return;
            }
        }
        var step=gap.Length()>.01f?Vector2.Normalize(gap):Vector2.Zero;
        // Standing still draws out what hides below.
        if(!one.Bare)Tick(gap.Length()>120?step:default);
        else if(gap.Length()>22)Tick(Game.Chamber!=null?Game.Steer(feet,one.Body.Enemy):step,attack:gap.Length()<34 && Game.Hero.SwingTime==0);
        else if(Game.Hero.SwingTime==0)Tick(step,attack:true);
        else Tick();
    }
    void PatrolCheck()
    {
        var patrol=Game.RoadFight;
        Need(patrol!=null,"missing patrol");
        var area=P.Area;
        int rank=P.Victories.Length;
        Equip("hammer");
        for(int i=0;i<4000 && !patrol.Battle.Cleared;i++){
            Need(!Game.Locked && Game.RoadFight==patrol,"lost patrol "+area);
            if(Game.Hero.Hearts<=1)Game.Drink();
            FightHorde(patrol.Horde,p=>Game.Current.Open(p));
            var one=patrol.Horde.Pack.Find(f=>f.Body.Life>0 && f.Warning && f.Ready is >.6f and <.63f);
            if(i%15==0)capture?.Invoke(Game,"Patrol-"+area);
            if(one!=null)capture?.Invoke(Game,"Windup-"+one.Kind);
        }
        Need(patrol.Battle.Cleared && P.SafeRoads.Contains(area),"road clear "+area);
        Game=Visit.Resume(Game.Save());
        Need(Game.RoadFight==null && Game.Hero.Fight==null && P.Victories.Length==rank,"durable road clear");
    }
    void Door(char d){bool hall=Game.Chamber!=null;var from=P.Area;if(hall)Walk(240,145);else Walk(410,260);switch(d){case 'N':Walk(hall?240:410,hall?-60:0);break;case 'S':Walk(hall?240:410,hall?340:520);break;case 'E':Walk(hall?560:820,hall?145:260);break;case 'W':Walk(hall?-60:0,hall?145:260);break;}Need(P.Area!=from,"blocked "+d);}
    void Claim(){Walk(Game.Reach.X,Game.Reach.Y);Need(Game.Chamber!=null,"left dungeon");string reward=Game.Chamber.Gear;Tick(use:true);if(Game.Chamber.Guardian!="")capture?.Invoke(Game,"Restored-"+Game.Chamber.Guardian);Need(Game.Has(Game.Chamber.Object),"pickup "+Game.Chamber.Object);Finish();Game=Visit.Resume(Game.Save());}
    // The run that traded with Oswin carries the warrior pair.
    void Equip(string item){if(P.Traded && item.StartsWith("rusty-"))item=item[6..];int slot=Array.IndexOf(Game.Gear.Slots,item);if(slot<0||slot>=Inventory.BagSize)return;if(Inventory.TwoHanded(item)&&Game.Gear.Item(21)!="")Game.Gear.Equip(21);Game.Gear.Equip(slot);}
    void Rest(){capture?.Invoke(Game,P.Area);var gate=Visit.InnGate(P.Area);Walk(gate.X,gate.Y);Need(Game.Target=="Inn","inn");int day=P.Day;Tick(use:true);Need(Game.Speaker=="Innkeeper","innkeeper");Tick(use:true);Finish();Need(P.Day==day+1 && Game.Hero.Hearts==Game.Hero.MaxHearts && Game.Current.Open(Game.Feet),"a night at the inn");}
    void Fight()
    {
        Equip("rusty-sword");Equip("rusty-shield");
        var battle=Game.Hero.Fight;
        var t=(ThirdTrial)Game.Challenge;
        Need(t.Rank==P.Victories.Length,"encounter order after revisiting");
        if(t.Duel)capture?.Invoke(Game,Game.Chamber.Enemy);
        if(t.Boss)capture?.Invoke(Game,Game.Chamber.Enemy+t.Tier);
        if(!t.Boss && Game.Chamber.Gear=="")Equip("hammer");
        if(t.Azhar || t.Executioner || t.Duel)Equip("hammer");
        int court=0,waiting=-1;bool raised=false,countered=false,unarmed=false;
        if(t.Nerath)Equip("trident");
        int flights=0;bool anchored=false;
        if(t.Ylvara)Equip("winter");
        float entered=Game.Hero.Hearts;string enemy=Game.Chamber.Enemy;
        for(int i=0;i<7200 && !battle.Cleared;i++){
            Need(Game.Hero.Fight==battle,"lost fight with "+enemy+" on frame "+i+", entered with "+entered+" hearts");
            if(Game.Hero.Hearts<=1)Game.Drink();
            if(t.Horde!=null){FightHorde(t.Horde,p=>Game.Ground(p)==p);continue;}
            var foe=battle.Foes[0];
            var d=foe.Enemy-Game.Feet;
            if(t.Sentinel && !t.ShieldGone){
                if(t.Prompt=="Strip shield"){capture?.Invoke(Game,"Bronze");Tick(use:true);}
                else Tick(Vector2.Normalize(d));
                continue;
            }
            if(t.Sentinel && t.Clock>=.55f && t.Clock<2.9f){
                var sidestep=t.Target.Y>145?-Vector2.UnitY:Vector2.UnitY;
                Tick(Math.Abs(Game.Feet.Y-t.Target.Y)<62?sidestep:default);
                continue;
            }
            if(t.Duel && t.Pose==ThirdTrial.Stance.Frenzy && !unarmed){
                capture?.Invoke(Game,"Lancer-unarmed");unarmed=true;
            }
            if(t.Duel && (!t.Open || t.Pose==ThirdTrial.Stance.Embedded)){
                if(t.Pose==ThirdTrial.Stance.Ice){
                    Tick(Vector2.Normalize(d),use:t.Prompt=="Ember Lantern");continue;
                }
                if(t.Pose==ThirdTrial.Stance.Parry && !allowChant && !countered){
                    if(d.Length()<31 && Game.Hero.SwingTime==0){
                        Tick(Vector2.Normalize(d));Tick(attack:true);
                    }else Tick(d.Length()>24?Vector2.Normalize(d):default);
                    continue;
                }
                if(t.Pose==ThirdTrial.Stance.Counter && !countered){
                    capture?.Invoke(Game,"Eirik-counter");countered=true;
                }
                if(t.Pose==ThirdTrial.Stance.Embedded){
                    if(t.Clock<.02f)capture?.Invoke(Game,"Lancer-hook");
                    if(!allowChant){
                        var toHook=t.Spear-Game.Feet;
                        Tick(toHook.Length()>40?Vector2.Normalize(toHook):default,use:t.Prompt=="Hook trident");
                    }else Tick();
                    continue;
                }
                if(t.DuelDanger(Game.Feet)){
                    var direction=t.Pose is ThirdTrial.Stance.Wave or ThirdTrial.Stance.Sweep?
                        new Vector2(0,t.Target.Y<145?1:-1):new Vector2(t.Target.X<240?1:-1,0);
                    Tick(direction);
                }else Tick();
                continue;
            }
            if(t.Nerath && t.Sea!=ThirdTrial.Tide.Head){
                var p=Game.Feet;
                if(t.Sea==ThirdTrial.Tide.Hook){Tick(use:true);continue;}
                if(t.Sea==ThirdTrial.Tide.Grapple){Tick();continue;}
                if(t.Sea==ThirdTrial.Tide.Exposed){
                    var arm=t.Arm.Enemy-p;
                    if(arm.Length()<32 && Game.Hero.SwingTime==0){
                        Tick(Vector2.Normalize(arm));Tick(attack:true);
                    }else Tick(arm.Length()>25?Vector2.Normalize(arm):default);
                    continue;
                }
                if(t.Sea is ThirdTrial.Tide.Rising or ThirdTrial.Tide.Flood){
                    var toPost=ThirdTrial.Posts[t.Post]-p;
                    if(t.Prompt=="Anchor"){Tick(use:true);anchored=true;continue;}
                    if(t.Sea==ThirdTrial.Tide.Flood){
                        Need(!t.Wet(p) && anchored,"flood shelter");
                        if(t.Clock<.02f)capture?.Invoke(Game,"Tide-"+t.Tier);
                    }
                    Tick(toPost.Length()>10?Vector2.Normalize(toPost):default);
                    continue;
                }
                var safe=t.Sea==ThirdTrial.Tide.Sweep?new Vector2(p.X,t.Target.Y<145?214:74):
                    new Vector2(t.Target.X<240?385:95,p.Y);
                if(t.UnderArm(p))Tick(Vector2.Normalize(safe-p));else Tick();
                continue;
            }
            if(t.Ylvara && t.Move!=ThirdTrial.Frost.Exhausted){
                if((flights&(1<<t.Flight))==0){
                    flights|=1<<t.Flight;
                    capture?.Invoke(Game,"Winter-"+t.Tier+"-"+t.Flight);
                }
                var goal=ThirdTrial.Fires[ThirdTrial.NearestFire(Game.Feet)];
                if(t.Flight<2 && t.Frozen(goal)){
                    foreach(var p in ThirdTrial.Fires)
                        if(!t.Frozen(p) && (t.Frozen(goal) || Vector2.Distance(p,Game.Feet)<Vector2.Distance(goal,Game.Feet)))goal=p;
                }
                if(t.Move==ThirdTrial.Frost.Whiteout && t.Waves==0 && t.Clock>=4){
                    Need(t.Warm(Game.Feet),"warmth before absolute winter");
                    if(t.Clock<4.02f)capture?.Invoke(Game,"Whiteout-"+t.Tier);
                }
                var walk=goal-Game.Feet;
                Tick(walk.Length()>8?Vector2.Normalize(walk):default,use:Game.Target=="Ember Brazier");
                continue;
            }
            if(t.Azhar){
                int living=battle.Foes.Skip(1).Count(f=>f.Life>0);
                Need(t.Cap==4+t.Tier*2 && living<=t.Cap && t.Reserve>=0,"finite court");
                if(allowChant && t.Chant>0){
                    if(waiting<0)waiting=t.Reserve;
                    var retreat=new Vector2(430,235)-Game.Feet;
                    Tick(retreat.Length()>10?Vector2.Normalize(retreat):default);
                    if(t.Chant==0){
                        Need(t.Reserve<waiting && living<battle.Foes.Skip(1).Count(f=>f.Life>0),"mass resurrection");
                        raised=true;
                        capture?.Invoke(Game,"Raised-"+t.Tier);
                    }
                    continue;
                }
                if((court & (1<<t.CourtPhase))==0){
                    court|=1<<t.CourtPhase;
                    Need(t.CourtPhase!=1 || t.Doubles==t.Tier+1,"royal copies");
                    capture?.Invoke(Game,"Court-"+t.Tier+"-"+t.CourtPhase);
                }
            }
            if(t.Azhar && raised && t.Prompt!=""){Tick(use:true);continue;}
            if(t.Azhar && raised){
                var close=battle.Foes.Skip(1).Where(f=>f.Life>0).MinBy(f=>Vector2.Distance(f.Enemy,Game.Feet));
                if(close!=null && Vector2.Distance(close.Enemy,Game.Feet)<39){
                    var direction=Vector2.Normalize(close.Enemy-Game.Feet);
                    Tick(direction,attack:Game.Hero.SwingTime<=0);
                    continue;
                }
            }
            bool act=t.Azhar && t.Window<=0;
            var delta=act?new Vector2(240,145)-Game.Feet:d;
            bool block=foe.Attack is >.62f and <1.05f || battle.Shot is {Reflected:false};
            var aim=battle.Shot is {Reflected:false} shot?-shot.Direction:d;
            if(!act && !block && d.Length()<34 && Game.Hero.SwingTime==0){
                if(Game.Gear.Item(21)=="")Tick(Vector2.Normalize(d));
                else Tick(guard:true,aim:d);
                Tick(attack:true);
            }else Tick(delta.Length()>24?Vector2.Normalize(delta):default,use:act && Game.Target!="",guard:block,aim:aim);
        }
        if(t.Duel && !t.Lancer && !allowChant)Need(countered,"Eirik parry");
        if(t.Lancer)Need(t.Disarmed!=allowChant && unarmed==t.Disarmed,"lancer disarm path");
        if(t.Azhar)Need(court==7 && (allowChant?raised && !t.Interrupted:t.Interrupted),"resurrection outcome");
        if(t.Nerath)Need(anchored && t.HighWater,"tide and hook");
        if(t.Ylvara)Need(flights==7 && t.Waves==2+t.Tier,"winter phases");
        Need(battle.Cleared,"timeout "+string.Join(',',battle.Foes.Select(f=>f.Life)));Finish();
    }
    void ClearSite(string door)
    {
        Door('N');Need(P.Area==door+"/0","dungeon entry");
        Fight();
        Door('N');Fight();if(Game.Chamber.Object!="")Claim(); // chart
        if(door=="undertow"){
            Door('N');
            Need(!P.HighTide && Game.PassageOpen(Game.Current.West) && !Game.PassageOpen(Game.Current.East),"low tide");
            if(allowChant)ChangeTide();
            Wing(!allowChant);ChangeTide();Wing(allowChant);
            Need(Game.Gear.Slots.Contains("trident") || P.Chest.Contains("trident"),"guaranteed trident");
        }else{
            Door('W');Fight();Puzzles();Claim();
            Door('E');Door('E');Fight();Puzzles();Claim();
            Door('W');
        }
        Door('N');Fight();Puzzles();Claim();
        Door('N');Fight();Claim();
        for(int i=0;i<6 && Game.Chamber!=null;i++)Door('S');
        Need(Game.Chamber==null,"dungeon exit");
    }
    void ChangeTide()
    {
        bool before=P.HighTide;
        Walk(240,145);Tick(use:true);Finish();
        Need(P.HighTide!=before && Game.PassageOpen(Game.Current.West)==before &&
            Game.PassageOpen(Game.Current.East)!=before,"nave valve and reload");
        capture?.Invoke(Game,P.HighTide?"HighTide":"LowTide");
    }
    void ActAt(int x,int y,string prompt,int delay=0)
    {
        Walk(x,y);Need(Game.Target==prompt,"missing "+prompt);
        capture?.Invoke(Game,prompt);
        Tick(use:true);for(int i=0;i<delay;i++)Tick();
    }
    void Wing(bool west)
    {
        char enter=west?'W':'E',leave=west?'E':'W';
        Door(enter);Fight();
        Need(!Game.Available && !Game.PassageOpen(west?Game.Current.West:Game.Current.East),"sealed wing");
        if(west)ActAt(174,112,"Hook chain");
        else ActAt(154,145,"Hook pontoon",70);
        Finish();Need(Game.Available,"restored wing device");
        Claim();Door(enter);Fight();
        if(!west){
            ActAt(308,119,"Reel in chart",70);
            Finish();Need(Game.Available,"chart on dry land");
        }
        Claim();Door(leave);Door(leave);
    }
    void Puzzles()
    {
        var t=(ThirdTrial)Game.Challenge;
        if(!t.Puzzle)return;
        Walk(240,131);Tick(use:true);
        Need(!Game.Has(Game.Chamber.Object) && !Game.Available,"sealed puzzle");
        switch(t.HallName){
            case "Hall of Mirrors":
                ActAt(139,98,"Turn mirror");ActAt(337,98,"Turn mirror",40);break;
            case "Royal Passage":
                Equip("rusty-sword");Equip("sunmirror");Walk(240,145);
                for(int i=0;i<40;i++)Tick(guard:true,aim:-Vector2.UnitX);
                Need(!Game.Available,"wrong beam");
                for(int i=0;i<40;i++)Tick(guard:true,aim:Vector2.UnitX);
                break;
            case "Warm Watch":
                ActAt(104,100,"Ember Lantern");ActAt(376,100,"Ember Lantern");
                ActAt(141,193,"Push ice",70);ActAt(316,216,"Push ice",50);break;
            case "Storm Stair":
                Equip("hammer");Walk(240,115);Tick(-Vector2.UnitY);Tick(attack:true);
                for(int i=0;i<65;i++)Tick();
                break;
        }
        Need(Game.Available,"device "+t.HallName);
        capture?.Invoke(Game,t.HallName);
        Finish();Need(Game.Available,"solved after reload");
    }
    void Meet(string name,int x=498,int y=285)
    {
        Walk(410,260);Walk(x+(x>410?-25:25),y);
        Need(Game.Target==name,"meet "+name);
        Tick(use:true);
        capture?.Invoke(Game,name+"-"+P.Victories.Length);
        if(P.Lighthouse && name is "Iris" or "Finn")capture?.Invoke(Game,name=="Finn"?"Homecoming":"Beacon");
        if(name=="Finn")Need(Game.Line.Contains(P.Lighthouse?"Three crews":P.Remembered("Nerath")?"bakery":"upstairs"),"Finn's account");
        if(name=="Zahra" && P.Victories.Contains("Azhar")){
            Need(Game.Line=="Beautiful, isn't it?","statue");
            Tick(use:true);Need(Game.Line=="King Azhar.","king");
            Tick(use:true);Need(Game.Line=="Is that his name?","forgetting");
        }
        Finish();
        if(name=="Zahra")Need(P.Historian && Game.Notes.Any(s=>s.Contains("King Azhar")),"historian's notes");
        if(name=="Hilda")Need(P.InsigniaReturned,"insignia");
        Walk(410,260);
    }
    void Lake()
    {
        Walk(410,260);
        Walk(388,151);
        for(int i=0;i<12;i++)Tick();
        if(Game.Gripping){
            Need(Game.WeakIce==-1,"greaves on weak ice");
            for(int i=0;i<60;i++)Tick();
            Need(Vector2.Distance(Game.Feet,new(388,151))<3,"lost grip");
        }else{
            capture?.Invoke(Game,"MirrorLake");
            Need(Game.WeakIce==0,"missing ice warning");
            Game=Visit.Resume(Game.Save());
            for(int i=0;i<48;i++)Tick();
            Need(Game.WeakIce==-1 && Game.Feet.X>=424 && Game.Current.Open(Game.Feet),"ice recovery");
        }
    }
    char Hub(string id)=>id switch{"salthaven"=>'W',"sunhaven"=>'E',_=>'N'};
    void Route(string path){foreach(char direction in path)Door(direction);}
    void Survey()
    {
        if(capture==null)return;
        Walk(410,260);Walk(410,91);Walk(410,260);
        if(P.Area=="graveyard"){Walk(410,429);capture(Game,"Wreck-south");Walk(410,260);}
    }
    void VisitPeer(string hub,string dungeon)
    {
        char road=Hub(hub);Door(road);
        if(hub=="salthaven"){
            Door('W');Rest();Door('N');Meet("Finn");Door('N');Meet("Iris");
            Need(!P.Lighthouse,"unearned light");
            if(capture!=null && allowChant){Door('E');Survey();Door('W');}
            Door('N');ClearSite(dungeon);
            Door('S');
            if(allowChant){Meet("Iris");Need(P.Lighthouse,"lighthouse restoration");}
            Door('S');Meet("Finn");Door('S');Meet("Maren");Door('E');Door('E');
        }
        else if(hub=="sunhaven"){
            Door('E');Rest();Meet("Zahra");Door('N');Door('N');ClearSite(dungeon);
            Door('S');Door('S');Meet("Zahra");Door('W');Door('W');
        }
        else{
            Route("NN");Rest();Survey();Meet("Freya");Door('W');Lake();Door('N');
            if(allowChant){Door('E');Walk(410,260);capture?.Invoke(Game,"Tower");Survey();Door('W');}
            Route("NN");ClearSite(dungeon);
            Route("SSS");Need(Game.Gripping,"missing greaves");Lake();Door('E');Meet("Hilda",312,286);Meet("Oren",454,211);Route("SSS");
        }
    }
    internal void Play(string[] order)
    {
        Need(order.Length==3&&order.Distinct().Count()==3,"bad order");
        // Leave the inn through the real bridge and enter the common junction.
        Walk(240,350);Tick(use:true);Finish();Walk(544,235);Walk(712,234);Walk(90,330);Walk(385,346);Walk(850,346);Walk(1200,346);Walk(410,260);Walk(410,0);Need(P.Area=="junction","junction entry");
        foreach(var trip in new[]{("WWNNN","SSSEE"),("EENN","SSWW"),("NNNWNNN","SSSESSS")}){
            foreach(char direction in trip.Item1){
                Door(direction);
                if(!allowChant && ThirdFolk.Routes.ContainsKey(P.Area)){
                    PatrolCheck();
                    if(P.Area is "shoals" or "frostpass"){
                        Door('E');PatrolCheck();Door('W');
                    }
                }
            }
            Door('N');
            Need(Game.Chamber!=null && Game.Challenge.Rank==3,"first inspection");
            Game=Visit.Resume(Game.Save());
            Door('S');
            foreach(char direction in trip.Item2)Door(direction);
            Need(P.Area=="junction" && P.Victories.Length==3,"early departure");
        }
        foreach(string peer in order){var(h,d)=peer switch{"coast"=>("salthaven","undertow"),"expanse"=>("sunhaven","tomb"),"reach"=>("greyhold","glacier"),_=>throw new Exception(peer)};VisitPeer(h,d);}
        Need(P.Victories.TakeLast(3).Order().SequenceEqual(order.Select(p=>p switch{"coast"=>"Nerath","expanse"=>"Azhar",_=>"Ylvara"}).Order()),"three guardians cleared");
        Need(Game.Hero.MaxHearts==9,"six life blessings");
    }
}
