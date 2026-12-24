using System;
using System.Linq;
using System.Numerics;

// Action-only route. Start from the chapter proof's real title-to-Elderhollow save.
internal sealed class PeerProof(Visit initial,Action<Visit,string> capture)
{
    internal Visit Game=initial;
    Visit.Journey P=>Game.Progress;
    Vector2 Feet=>Game.Feet;
    const float Frame=1f/60;
    void Check(bool predicate,string name)
    {
        if(!predicate)throw new Exception($"{name} at {P.Area} {Feet}, hearts {Game.Hero.Hearts}, deaths {P.Deaths}, target {Game.Target}, weapon {Game.Gear.Item(20)}, items {string.Join(',',P.Taken)}");
    }
    void Tick(Vector2 input=default,bool talk=false,bool attack=false,bool guard=false,Vector2 aim=default)
        =>Game.Step(Frame,input,talk,attack:attack,guard:guard,aim:aim);
    void Finish()
    {
        for(int i=0;i<240 && Game.Locked;i++)Tick();
        Check(!Game.Locked,"transition");
        Visit.Resume(Game.Save());
    }
    void Walk(float x,float y)
    {
        Tick();
        for(int i=0;i<650 && !Game.Locked;i++){
            var d=new Vector2(x,y)-Feet;
            if(d.Length()<1.1f)return;
            if(Threat() is Wild)Clash();
            Tick(Game.Steer(Feet,new(x,y)));
            if(Game.Chamber==null && !Game.Locked){
                if(Math.Abs(Feet.Y-99)<1)View("north");
                if(Math.Abs(Feet.Y-380)<1)View("south");
                if(Math.Abs(Feet.X-190)<1 || Math.Abs(Feet.X-620)<1)View(Feet.X<410?"west":"east");
            }
        }
        Check(Game.Locked,"walk to "+x+","+y);
        Finish();
    }
    // A pack on the road stops the walk until it is beaten.
    Wild Threat()=>(Game.Band as WealdBand)?.Wilds.Pack.Where(w=>w.Body.Life>0 && Vector2.Distance(w.Body.Enemy,Feet)<130)
        .MinBy(w=>Vector2.Distance(w.Body.Enemy,Feet));
    void Clash()
    {
        string area=P.Area;
        var wilds=((WealdBand)Game.Band).Wilds;
        View("pack");
        for(int i=0;i<5400 && Game.Band!=null;i++){
            Check(P.Area==area && !Game.Locked,"road fight");
            var foe=wilds.Pack.Where(w=>w.Body.Life>0).MinBy(w=>Vector2.Distance(w.Body.Enemy,Feet));
            var gap=foe.Body.Enemy-Feet;
            var dust=wilds.Clouds.Find(c=>Vector2.Distance(c.At,Feet)<c.Radius+8);
            Vector2 way=Wilds.Unit(gap);
            bool hit=!foe.Buried && gap.Length()<34;
            // Step out of the dust and off the breaking ground. Raise the shield at a jump.
            if(dust!=null)way=Wilds.Unit(Feet-dust.At);
            else if(foe.Buried && foe.Warning)way=-way;
            else if(gap.Length()<24 && !foe.Buried)way=Vector2.Zero;
            if(wilds.Threatens(Feet)){way=Aside(wilds.Threatens,p=>Game.Current.Open(p),gap);hit=false;}
            bool block=foe.Kind=="Briarwolf" && foe.Body.Attack is >1.15f and <1.9f;
            if(hit && !block && Game.Hero.SwingTime==0)Tick(attack:true,aim:gap);
            else Tick(way,guard:block,aim:gap);
            View(foe.Buried?"tunnel":foe.Warning?"tell":foe.Striking?"strike":"pack");
            if(wilds.Clouds.Count>0)View("dust");
        }
        Check(Game.Band==null && P.SafeRoads.Contains(area),"road is clear");
        View("calm");
    }
    /// <summary>The nearest way out of a blow that a careful player can see coming.</summary>
    Vector2 Aside(Func<Vector2,bool> threat,Func<Vector2,bool> free,Vector2 gap)
    {
        for(int far=10;far<=80;far+=10)for(int i=0;i<16;i++){
            float a=MathF.Atan2(-gap.Y,-gap.X)+(i%2==0?1:-1)*((i+1)/2)*MathF.PI/8;
            var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
            if(!threat(Feet+way*far) && free(Feet+way*far) && free(Feet+way*8) && Game.Hero.Fight.Clear(Feet+way*4,Feet))return way;
        }
        return Wilds.Unit(-gap);
    }
    // Observe the existing route without adding steps or changing the save.
    readonly System.Collections.Generic.HashSet<string> seen=new();
    void View(string phase)
    {
        if(Game.Current?.Chapter!=2)return;
        string id=(Game.Chamber?.Name.Replace(' ','-')??P.Area)+"-"+phase+"-"+P.Victories.Length;
        if(seen.Add(id))capture(Game,id);
    }
    void Door(char direction)
    {
        bool inside=Game.Chamber!=null;
        string from=P.Area;
        View("entry");
        if(inside)Walk(240,145);else Walk(410,260);
        View("center");
        if(Game.Current?.Settlement==true && seen.Add(P.Area+"-tour-"+P.Victories.Length)){
            var original=Game;
            Game=Visit.Resume(Game.Save());
            Walk(410,260);Walk(307,329);View("market");
            Walk(410,260);Walk(166,251);View("lodge");
            Walk(410,260);Walk(627,251);View("workshop");
            Game=original;
        }
        switch(direction){
            case 'N':Walk(inside?240:410,inside?-60:0);break;
            case 'S':Walk(inside?240:410,520);break;
            case 'E':Walk(820,inside?145:260);break;
            case 'W':Walk(inside?-60:0,inside?145:260);break;
        }
        Check(P.Area!=from,"closed "+direction);
    }
    void Route(string route){foreach(char door in route)Door(door);}
    void Claim()
    {
        View("reward");
        string item=Game.Chamber.Object;
        // The object is solid, and its interact radius reaches past its edge.
        var stand=Game.Reach;
        while(Game.Challenge is RiverTrial river && river.Maze(Feet) is Vector2 thorn){
            int burnt=Game.Burnt;
            Walk(thorn.X,thorn.Y);
            Check(Game.Target=="Burn the brambles","bramble prompt");
            View("bramble");
            Tick(talk:true);
            Check(Game.Burnt==burnt+1,"bramble burns");
            for(int i=0;i<20;i++)Tick();
            View("burning");
        }
        Walk(stand.X,stand.Y);
        Check(Game.Ground(Game.Spot)!=Game.Spot,"solid "+item);
        Check(Game.Target!="","no prompt at "+item);
        int shown=Game.Rewards.Count;
        Tick(talk:true);
        Check(Game.Has(item),"pickup "+item);
        Check(Game.Rewards.Count>shown && Game.Rewards.Skip(shown).Any(r=>!r.Small),"silent pickup "+item);
        for(int i=0;i<40;i++)Tick();
        View("found");
        if(item=="Inscription"){
            Check(Game.Line!="","stone reads out");
            capture(Game,"inscription-text");
            FinishTalk();
            Check(Game.Target=="Read the stone","stone reads again");
        }
        Game=Visit.Resume(Game.Save());
    }
    void Hoard()
    {
        var chest=Game.HoardAt.Value;
        Walk(chest.X-32,chest.Y+4);
        Check(Game.Target=="Open chest" && Game.Ground(chest)!=chest,"gold chest");
        int coins=Game.Coins;
        Tick(talk:true);
        View("chest");
        Check(Game.Coins==coins+Visit.HoardGold && Game.HoardOpen,"chest gold");
        Tick(talk:true);
        Game=Visit.Resume(Game.Save());
        Tick();
        Check(Game.Coins==coins+Visit.HoardGold && Game.Target!="Open chest","chest opens once");
    }
    void Equip(string item)
    {
        if(P.Traded && item=="rusty-sword")item="sword";
        var gear=Game.Gear;
        if(gear.Item(20)==item)return;
        if(Inventory.TwoHanded(item) && gear.Item(21)!="")Check(gear.Equip(21),"stow shield");
        Check(gear.Equip(Array.IndexOf(gear.Slots,item)),"equip "+item);
        if(!Inventory.TwoHanded(item) && gear.Item(21)=="")Check(gear.Equip(Array.IndexOf(gear.Slots,P.Traded?"shield":"rusty-shield")),"raise shield");
    }
    /// <summary>One frame against the Everroot by a player who reads every warning.</summary>
    internal static void FaceEverroot(Visit v,RiverTrial t)
    {
        var battle=v.Hero.Fight;
        var tree=battle.Foes[0];
        Vector2 feet=v.Feet,goal=new(t.SafeX,104),aim=tree.Enemy-feet;
        bool strike=false,guard=battle.Shot is {Reflected:false};
        if(guard)aim=-battle.Shot.Direction;
        // A rootling draws back before it jumps in a straight line. Step out of the line.
        var root=battle.Foes[1];
        var from=feet-root.Enemy;
        var line=t.Aim(1);
        float side=line.X*from.Y-line.Y*from.X;
        bool jump=root.Life>0 && root.Attack>1.15f && from.Length()<115 && Vector2.Dot(from,line)>-10 && Math.Abs(side)<30;
        bool seized=t.Grab>RiverTrial.GraspRise && Vector2.Distance(feet,t.Grasp)<RiverTrial.GraspReach+4;
        if(seized || jump)guard=false;
        if(t.Clock<t.Warning+.03f){}
        else if(seized){
            // Leave the ring by the nearer side, and keep clear of the trunk above.
            var away=feet-t.Grasp;
            if(Math.Abs(away.X)<4)away.X=t.Grasp.X<240?6:-6;
            goal=v.Ground(feet+Wilds.Unit(away+new Vector2(0,feet.Y<110?16:0))*40);
        }
        else if(jump)goal=v.Ground(feet+new Vector2(-line.Y,line.X)*(side<0?-30:30));
        else{
            var add=battle.Foes.Skip(1).Where(f=>f.Life>0).OrderBy(f=>Vector2.Distance(f.Enemy,feet)).FirstOrDefault();
            var foe=t.Opening>0 && (add==null || Vector2.Distance(add.Enemy,feet)>34)?tree:add;
            if(foe!=null){goal=foe.Enemy;strike=Vector2.Distance(goal,feet)<34;}
        }
        // Come out from behind the trunk first.
        if(!strike && feet.Y<92 && Math.Abs(feet.X-240)<27 && ((goal.X-240)*(feet.X-240)<=0 || goal.Y>feet.Y+8))
            goal=feet+new Vector2(goal.X<240?-40:40,feet.Y<77?-4:12);
        var way=goal-feet;
        if(guard)v.Step(1f/60,default,false,guard:true,aim:aim);
        else if(strike && v.Hero.SwingTime<=0)v.Step(1f/60,way*.001f,false,attack:true,aim:way);
        else v.Step(1f/60,way.Length()>(strike?25:3)?Vector2.Normalize(way):default,false,aim:aim);
    }
    void Win()
    {
        string area=P.Area;
        var trial=(RiverTrial)Game.Challenge;
        var battle=Game.Hero.Fight;
        int deaths=P.Deaths;
        View("encounter");
        if(trial.Roots || trial.Serpent)capture(Game,Game.Chamber.Enemy+trial.Rank);
        for(int i=0;i<5400 && !battle.Cleared;i++){
            Check(deaths==P.Deaths && P.Area==area,"defeat or exit");
            if(Game.Hero.Hearts<=1.25f && trial.Roots)Game.Drink();
            var foe=battle.Foes.Where(f=>f.Life>0).MinBy(f=>Vector2.Distance(f.Enemy,Feet));
            Vector2 goal=foe.Enemy;
            bool use=false,hit=true,block=false;
            if(trial.Serpent){
                goal=RiverTrial.Outlets[trial.Outlet];
                use=trial.Opening==0 && Vector2.Distance(Feet,goal)<32;
                hit=trial.Opening>0;
                if(trial.Clock<trial.Warning+.1f && trial.Clock>.55f){
                    goal=new Vector2(trial.Mark.X<240?trial.Mark.X+65:trial.Mark.X-65,trial.Mark.Y<145?87:210);
                }
            }else{
                use=Game.Target is "Ember Lantern" or "Burn the brambles";
                block=Game.Gear.Item(21)!="" && foe.Attack is >1.15f and <1.94f || battle.Shot is {Reflected:false};
                if(trial.Horde is {} horde){
                    block=battle.Shot is {Reflected:false};
                    if(horde.Threatens(Feet)){goal=Feet+Aside(horde.Threatens,p=>Game.Ground(p)==p,foe.Enemy-Feet)*40;hit=false;}
                }else if(trial.Pack is {} pack){
                    var wild=pack.Pack[Array.IndexOf(battle.Foes,foe)];
                    var dust=pack.Clouds.Find(c=>Vector2.Distance(c.At,Feet)<c.Radius+8);
                    hit=!wild.Buried;
                    if(wild.Buried && !wild.Warning && Vector2.Distance(foe.Enemy,Feet)<30)goal=Feet;
                    if(pack.Threatens(Feet)){goal=Feet+Aside(pack.Threatens,p=>Game.Ground(p)==p,foe.Enemy-Feet)*40;hit=false;}
                    else if(dust!=null){goal=Game.Ground(Feet+Wilds.Unit(Feet-dust.At)*40);hit=false;}
                    else if(wild.Buried && wild.Warning && Vector2.Distance(foe.Enemy,Feet)<34){goal=Game.Ground(Feet+Wilds.Unit(Feet-foe.Enemy)*40);hit=false;}
                    else if(trial.Maze(Feet) is Vector2 way && !Game.ClearWay(Feet,foe.Enemy)){goal=way;hit=false;}
                }
            }
            var delta=goal-Feet;
            bool reach=hit && delta.Length()<34;
            var move=delta.Length()> (hit?25:4)?Game.Steer(Feet,goal):Vector2.Zero;
            if(trial.Roots)FaceEverroot(Game,trial);
            else if(reach && Game.Hero.SwingTime==0 && !block){
                Tick(guard:true,aim:delta);
                if(Game.Gear.Item(21)=="")Tick(Vector2.Normalize(delta));
                Tick(attack:true);
            }else Tick(move,use,false,block,battle.Shot is {Reflected:false} bolt?-bolt.Direction:foe.Enemy-Feet);
            if(trial.Roots || trial.Serpent){
                if(trial.Clock>=trial.Warning && trial.Clock<trial.Warning+.18f)View("strike");
                if(trial.Opening>0)View("opening");
                if(i%15==0 && trial.Cycle==0)View("cycle-"+i);
                if(trial.Cycle==1)View("repeat");
                if(trial.Grasping)View(trial.Grab>RiverTrial.GraspRise?"grasp-tell":"grasp");
                if(trial.Phase>0 && trial.Clock>trial.Warning*.7f)View("part-"+(trial.Phase+1)+"-burst-"+(trial.Wave+1));
            }else if(trial.Recharge is >5 and <5.6f)View("lantern");
            else if(foe.Attack>1.65f)View("tell");
            else if(foe.Attack>1.1f)View("strike");
            if((i==60 || i==105) && (trial.Roots || trial.Serpent))
                capture(Game,Game.Chamber.Enemy+trial.Rank+(i==60?"-tell":"-impact"));
        }
        View("cleared");
        Check(battle.Cleared && deaths==P.Deaths && P.Area==area,"combat");
        Finish();
    }

    void Rest()
    {
        var gate=Visit.InnGate(P.Area);
        Walk(410,260);Walk(gate.X,gate.Y);
        View("inn");
        Check(Game.Target=="Inn","inn sign");
        int day=P.Day;
        string area=P.Area;
        // Walking into the door asks. The first answer goes to bed.
        for(int i=0;i<30 && Game.Line=="";i++)Tick(-Vector2.UnitY);
        Check(Game.Speaker=="Innkeeper","inn door opens");
        capture(Game,area+"-innkeeper");
        Tick(talk:true);
        Check(Game.Scene==Visit.Beat.Sleep,"rest");
        for(int i=0;i<100;i++)Tick();
        Check(Game.Darkness==1 && Game.CardShade==1 && Game.DayCard==$"Day {day+1}, morning","day card");
        capture(Game,area+"-day-card");
        Finish();
        Check(P.Day==day+1 && P.Area==area && Game.Current.Open(Feet) && Game.Target=="","outside the inn door");
        Check(Game.Hero.Hearts==Game.Hero.MaxHearts,"inn healing");
    }
    void Scout()
    {
        Door('N');Win();Claim();
        Check(Game.Chart().HasMap,"chart");
        Door('S');Door('S');
        Game=Visit.Resume(Game.Save());
    }
    void Grove()
    {
        Equip("rusty-sword");
        Door('N');Door('E');Win();Hoard();Door('W');
        Door('N');Claim();
        Door('N');Claim();Hoard();
        Door('W');Win();Claim();
        Door('W');Win();
        Wall("grove/11",new(2,145),"Three old marks");Door('W');Claim();
        Check(Game.Gear.Slots.Contains("briar"),"secret weapon");
        Equip("briar");
        for(int swing=0;swing<2;swing++){
            Tick(attack:true,guard:true,aim:Vector2.UnitX);
            for(int i=0;i<(swing==0?40:9);i++)Tick();
        }
        Check(Game.Hero.Fight.Thorns.Count==1,"thorn in the hall");
        View("thorn");
        for(int i=0;i<60;i++)Tick();
        Equip("rusty-sword");
        Door('E');Door('N');Win();Claim();
        Route("SEEE");Win();Claim();
        Door('N');Win();
        Door('E');Win();Claim();
        Wall("grove/13",new(240,250));Door('S');Hoard();
        Route("NWSW");
        Door('N');Win();Stones();
        Equip("briar");
        Door('N');Win();Claim();
        Equip("rusty-sword");
        // The light where the relic lay leads straight out.
        Walk(Game.Reach.X,Game.Reach.Y);
        View("way-out");
        Check(Game.Target=="Step into the light","way out");
        Tick(talk:true);Finish();
        Check(P.Area=="grove","back on the road");
        Route("SS");
    }
    /// <summary>The last door opens only after the four stones wake in the right order.</summary>
    void Stones()
    {
        var trial=(RiverTrial)Game.Challenge;
        void Tread(int stone){
            // From the middle of the floor, no path crosses another stone.
            Walk(240,157);Walk(RiverTrial.Stones[stone].At.X,RiverTrial.Stones[stone].At.Y);
        }
        Check(!Game.PassageOpen("grove/8") && Game.Goal.Note.Contains("Four carved stones"),"last door waits for the stones");
        Check(Game.WealdNotes().Any(note=>note.Contains("Seed, root, leaf, flower")),"journal keeps the clue");
        Tread(0);Check(trial.Woken==1,"seed wakes");
        Tread(3);Check(trial.Woken==0 && trial.Sour>0,"a wrong stone puts them to sleep");
        View("stones-wrong");
        for(int i=0;i<4;i++){Tread(i);Check(trial.Woken==i+1,"stone "+i);if(i==2)View("stones");}
        Check(Game.PassageOpen("grove/8") && Game.Goal.Note.Contains("awake"),"the last door opens");
        for(int i=0;i<30;i++)Tick();
        View("stones-done");
        Walk(240,157);
    }
    /// <summary>A hidden room cannot be entered or seen on the chart before its wall burns.</summary>
    void Wall(string room,Vector2 stand,string prompt="Burn the dry roots")
    {
        Check(!Game.PassageOpen(room) && Game.Chart().Rooms.All(r=>!r.Secret || r.Visited),"secret is out: "+room);
        // The weapon room gives nothing away from a few steps off.
        if(prompt!="Burn the dry roots"){Walk(40,145);Check(Game.Target=="","the deep secret shows too early");}
        Walk(stand.X,stand.Y);
        View("dry-wall");
        Check(Game.Target==prompt,"dry wall prompt "+Game.Target);
        Tick(talk:true);
        for(int i=0;i<25;i++)Tick();
        View("wall-burns");
        Check(Game.PassageOpen(room),"wall stays shut "+room);
        for(int i=0;i<80;i++)Tick();
        Game=Visit.Resume(Game.Save());
    }
    void Foundry()
    {
        Route("NN");Win();Claim();Hoard();
        Door('W');Win();Claim();
        Route("EE");Win();Equip("hammer");Claim();
        Equip("rusty-sword");
        Route("WN");Win();Claim();
        Equip("hammer");
        Door('N');Win();Claim();
        Route("SSSSSS");
    }
    void ReturnHome()
    {
        Route(P.Area=="ironhaven"?"WW":"EE");
        Door('S');
        // The drawbridge lands east of the market.
        Walk(385,346);Walk(90,330);Walk(8,340);
        Walk(470,235);
        Check(Game.Target=="Pip","awning");
        Tick(talk:true);capture(Game,"awning");
        FinishTalk();
        Walk(544,234);Tick(talk:true);Finish();
        Walk(240,140);
        Check(Game.Target=="Bram","letter");
        Tick(talk:true);
        for(int i=0;i<12 && Game.Line!="";i++){
            if(Game.Speaker=="Letter")capture(Game,"letter");
            Tick(talk:true);
        }
        bool bed=false;
        for(int i=0;i<900 && Game.Scene==Visit.Beat.Sleep;i++){Tick();bed|=Game.Upstairs && Game.InBed;}
        Check(bed && Game.Scene==Visit.Beat.SecondDream,"second dream");
        for(int i=0;i<300;i++)Tick();
        capture(Game,"three-fallen");
        for(int i=0;i<900 && Game.Locked;i++)Tick(talk:Game.Line!="");
        Check(P.Letter && P.SecondDream && P.PipAtAwning,"second morning");
        Game=Visit.Resume(Game.Save());
    }
    // Oswin swaps the rusty loan. This run plays every later chapter with the new pair.
    void Trade()
    {
        Walk(240,350);Tick(talk:true);Finish();
        Walk(712,234);Walk(90,330);Walk(385,346);Walk(385,524);Walk(209,524);
        Check(Game.Target=="General store","store door");
        Tick(talk:true);Finish();
        Walk(240,174);
        Check(Game.CanTrade && Game.Notes.Any(note=>note.Contains("better pair")),"journal points to the trade");
        Tick(talk:true);
        Check(Game.Speaker=="Oswin" && Game.Line.Contains("proper sword") && Game.Options[0].Text.StartsWith("Trade"),"trade offer");
        capture(Game,"trade-offer");
        for(int i=0;i<12 && Game.Line!="";i++)Tick(talk:true);
        Check(P.Traded && !Game.CanTrade && Game.Armed && Game.Rewards.Count==2,"trade");
        for(int i=0;i<40;i++)Tick();
        capture(Game,"trade-done");
        Check(new[]{"sword","shield"}.All(id=>Game.Gear.Slots.Contains(id)) && !Game.Gear.Slots.Any(id=>id?.StartsWith("rusty")==true),"new pair");
        Finish();
        Tick(talk:true);
        Check(!Game.Options[0].Text.StartsWith("Trade"),"one trade");
        // Oswin kept the old sword. The run goes on without it.
        Check(Game.Options.Length==4 && Game.Options[2].Text.Contains("rusty sword"),"the old sword is still there");
        for(int i=0;i<3;i++)Game.Step(Frame,default,false,1);
        Tick(talk:true);
        var kept=Game;
        Game=Visit.Resume(kept.Save());
        for(int i=0;i<3;i++)Tick();
        Tick(talk:true);
        for(int i=0;i<2;i++)Game.Step(Frame,default,false,1);
        Tick(talk:true);
        Check(Game.Gear.Slots.Contains("rusty-sword") && Game.Gear.Slots.Contains("sword"),"the old sword comes back");
        Tick(talk:true);Finish();
        Game=Visit.Resume(Game.Save());
        Tick(talk:true);
        Check(Game.Options.Length==3,"it comes back once");
        Game=kept;
        Walk(240,220);Tick(talk:true);Finish();
        Walk(385,524);Walk(385,346);Walk(90,330);Walk(8,340);Walk(544,234);Tick(talk:true);Finish();
        Walk(240,140);
        Game=Visit.Resume(Game.Save());
    }
    void FinishTalk()
    {
        for(int i=0;i<50 && Game.Line!="";i++)Tick(talk:true);
        Finish();
    }
    internal void Play(bool westFirst)
    {
        View("arrival");
        Route("NNN");Scout();
        Route("SSEEEENN");Scout();
        Route("S");Rest();Route("WWWW");Rest();
        if(westFirst){
            Route("NNN");Grove();
            Route("EEEE");Rest();Route("NN");Foundry();
        }else{
            Route("EEEE");Rest();Route("NN");Foundry();
            Route("WWWW");Rest();Route("NNN");Grove();
        }
        Check(P.Victories.SequenceEqual(westFirst?new[]{"Aldren","Sylvaran","Varkun"}:new[]{"Aldren","Varkun","Sylvaran"}),"order");
        Check(P.Taken.Contains("grove:Relic of Growth") && P.Taken.Contains("mines:Relic of Flame"),"relics");
        Check(Game.Hero.MaxHearts==6,"three life blessings");
        ReturnHome();
        if(!westFirst)Trade();
    }
}
