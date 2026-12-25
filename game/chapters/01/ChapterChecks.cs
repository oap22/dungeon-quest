using System.Linq;
using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void CheckTitle()
    {
        void Press(JoyButton button)=>_Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=button});
        void Expect(bool ok,string name){if(!ok)throw new Exception(name);}
        Expect(rows.Count==2 && rows[0].Action==Choice.New,"first launch");
        Press(JoyButton.A);AdvanceTitle(.5f);
        Expect(frame.GetPixel(250,120)==Colors.Black && visit.Time==0,"blackout");
        AdvanceTitle(.61f);
        Expect(!titleActive && visit.Map==Visit.Place.Dark && !visit.CanSave,"first fight");
        StepPlayer(1f/60,V.Zero,V.Zero);talk=true;StepPlayer(1f/60,V.Zero,V.Zero);talk=false;
        Expect(visit.Vision.Phase==FirstFight.Move.Black,"no skip the first time");
        for(int i=0;i<60*60 && visit.Vision!=null;i++)StepPlayer(1f/60,V.Zero,V.Zero);
        Expect(visit.Map==Visit.Place.Road && visit.Scene==Visit.Beat.Arrival && seenFight,"arrival");
        seenFight=false;ReadSettings();
        Expect(seenFight,"remember the first fight");
        visit=Visit.Begin();OpenDark();talk=true;
        StepPlayer(1f/60,V.Zero,V.Zero);talk=false;
        Expect(visit.Vision.Phase==FirstFight.Move.Rain,"skip to the title");
        for(int i=0;i<1200 && !visit.CanSave;i++)StepPlayer(1f/60,V.Zero,V.Zero);
        Checkpoint(2);
        float x=visit.Feet.X;
        for(int i=0;i<30;i++)visit.Step(1f/60,V.UnitX,false);
        Checkpoint(2);
        System.IO.File.SetLastWriteTimeUtc(ChapterFile(0),DateTime.UtcNow.AddHours(-1));
        System.IO.File.WriteAllText(ChapterFile(1),"broken");
        OpenTitle();
        Expect(rows.Count==4 && rows[0].Index==3,"latest readable");
        Press(JoyButton.DpadDown);Press(JoyButton.DpadDown);Press(JoyButton.A);
        Expect(choosingSlot && rows.Count==3,"load list");
        Press(JoyButton.B);
        Expect(!choosingSlot && rows[selection].Action==Choice.Load,"back");
        Press(JoyButton.A);
        _Input(new InputEventMouseButton{Position=new Vector2(111,RowY(0))-Canvas.Window.Position,ButtonIndex=MouseButton.Left,Pressed=true});
        Expect(visit.Feet.X==x,"mouse load");
        AdvanceTitle(1.2f);
        OpenTitle();
        _Input(new InputEventKey{Pressed=true,Keycode=Key.Enter});
        Expect(visit.Feet.X>x && !visit.Locked && visit.Map==Visit.Place.Road,"continue without replaying arrival");
        AdvanceTitle(1.2f);
        CheckPaused(Expect);
        GD.Print("PASS title, blackout, arrival, slot selection, unreadable save, continue, still pictures behind the menu");
        GetTree().Quit();
    }

    /// <summary>A paused frame that draws less must show the same as one that draws everything.</summary>
    void CheckPaused(Action<bool,string> expect)
    {
        var shown=new Canvas();
        // The last frames in a row draw nothing new, so a change that they missed would stay on the screen.
        void Same(string name)
        {
            for(int i=0;i<4;i++)_Process(1f/60);
            shown.Blit(frame);
            // This one draws everything. It leaves the counts alone, so the next frame still trusts what it kept.
            Render();
            expect(frame.Pixels.AsSpan().SequenceEqual(shown.Pixels),name);
        }
        void Tap(Key key){_Input(new InputEventKey{Pressed=true,Keycode=key});}
        string[] gear={"axe","sword","shield","tunic","cloak"};
        foreach(string item in gear)Items.Add(item);
        // A traveller without a trade carries no arms.
        visit.Progress.Traded=true;
        Tap(Key.I);
        for(int i=0;i<30;i++)Same("the menu comes down");
        uint[] before=behind.Pixels.AsSpan().ToArray();
        foreach(string item in gear){
            // Choose the item, then put it on.
            cursor=Array.IndexOf(GearPlaces,item);
            Tap(Key.Enter);Same("put on "+item);
            expect(Inventory.Worn(Items.Find(item)),item+" is on");
            expect(!behind.Pixels.AsSpan().SequenceEqual(before),"the world shows "+item);
            before=behind.Pixels.AsSpan().ToArray();
        }
        _Input(new InputEventMouseMotion{Position=(Vector2)Cell(0).GetCenter()-Canvas.Window.Position});
        Same("pointer");
        foreach(var tab in Tabs){Same("page "+page);Tap(Key.F);}
        Tap(Key.Escape);
        for(int i=0;i<30 && paused;i++)_Process(1f/60);
        expect(!paused,"the menu goes up");
    }

    void CheckRestart(string directory)
    {
        System.IO.File.Copy(System.IO.Path.Combine(directory,"chapter-two.json"),ChapterFile(3));
        OpenTitle();
        if(rows[0].Action!=Choice.Continue)throw new Exception("No Continue after restart");
        _Input(new InputEventKey{Pressed=true,Keycode=Key.Enter});
        AdvanceTitle(1.2f);
        if(visit.Progress.Area!="elderhollow" || !visit.Progress.FirstDream || !visit.Progress.Spring ||
            !visit.Progress.Mudbell || !visit.Armed || visit.Hero.Hearts!=visit.Hero.MaxHearts)
            throw new Exception("Lost campaign progress at restart");
        frame.Keep(System.IO.Path.Combine(directory,"restart.png"));
        GD.Print("PASS fresh process Continue to Elderhollow after Spring and first dream");
        string morning=System.IO.Path.Combine(directory,"postgame.json");
        if(System.IO.File.Exists(morning)){
            Visit.WriteSave(ChapterFile(3),System.IO.File.ReadAllText(morning));
            OpenTitle();
            _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=JoyButton.A});
            AdvanceTitle(1.2f);
            if(!visit.Progress.Blessed || !visit.Progress.AdventurerCloak || visit.Progress.Farewell!=5)
                throw new Exception("Lost the morning after credits");
            GD.Print("PASS fresh process Continue after credits, cloak and blessing");
            _Input(new InputEventKey{Pressed=true,Keycode=Key.I});
            _Process(.35);
            foreach(var tab in Tabs){
                if(!paused || page!=tab)throw new Exception($"Postgame menu missed {tab}");
                Render();
                frame.Keep(System.IO.Path.Combine(directory,$"postgame-{tab}.png"));
                _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=JoyButton.RightShoulder});
            }
            if(page!=Page.Gear)throw new Exception("Postgame tabs did not wrap");
            GD.Print("PASS postgame menu cycle");
        }
        GetTree().Quit();
    }

    partial void CheckPeers(string directory);
    partial void CheckWealdView(string directory);
    void CheckChapter(string directory)
    {
        void Check(bool ok,string message){
            if(!ok)throw new Exception($"{message}: {visit.Map} {visit.Feet} {visit.Scene} {visit.Target} {visit.Line} mill {visit.Mill.Room} {visit.Mill.X},{visit.Mill.Y}");
        }
        void Shot(string name){
            if(!titleActive)Render();
            frame.Keep($"{directory}/{name}.png");
        }
        void Tick(int n=1,V dir=default,bool use=false){
            for(int i=0;i<n;i++){
                clock+=1f/60;
                visit.Step(1f/60,dir,use);
            }
        }
        void Finish(){
            for(int i=0;i<1500 && visit.Locked;i++){
                var from=(visit.Map,visit.Mill.Room);
                Tick(1,default,visit.Line!="");
                if(from!=(visit.Map,visit.Mill.Room)){
                    Check(visit.Darkness==1,"transfer under black");
                    Render();Check(frame.GetPixel(240,130)==Colors.Black,"black frame");
                }
            }
            Check(!visit.Locked,"scene finished");
        }
        void Walk(int x,int y){
            var d=new V(x,y)-visit.Feet;
            int n=(int)Math.Round(d.Length()*60/92);
            for(int i=0;i<n && !visit.Transitioning;i++)Tick(1,V.Normalize(d));
            Finish();
        }
        void Use(string target){
            Check(visit.Target==target,target);
            Tick(1,default,true);
            Shot(target);
            Finish();
        }
        Check(SceneFilePath==Campaign.Scene(Visit.ChapterNumber),"campaign entry");
        for(int i=1;Campaign.Scene(i) is string scene;i++)
            Check(ResourceLoader.Exists(scene),"missing chapter "+i);
        Shot("title");
        selection=rows.FindIndex(row=>row.Action==Choice.New);
        _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=JoyButton.A});
        for(int i=0;i<70;i++)AdvanceTitle(1f/60);
        Check(!titleActive,"New Game");
        void Button(JoyButton button){
            _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=button});
            _Process(paused?.35:0);
        }
        void Mouse(int x,int y,MouseButton button=MouseButton.Left){
            _Input(new InputEventMouseButton{Position=new Vector2(x,y)-Canvas.Window.Position,Pressed=true,ButtonIndex=button});
            _Process(0);
        }
        void PressKey(Key key){
            _Input(new InputEventKey{Pressed=true,Keycode=key});
            _Process(0);
        }
        void Trigger(JoyAxis axis,float value)=>_Input(new InputEventJoypadMotion{Axis=axis,AxisValue=value});
        void CombatFrames(int count,V move=default,V aim=default){
            for(int i=0;i<count;i++){clock+=1f/60;StepPlayer(1f/60,move,aim);}
        }
        // Every row of the System page, by controller, keyboard and mouse.
        void SystemPageChecks(){
            Button(JoyButton.LeftShoulder);Shot("settings");
            Check(page==Page.System && systemRow==SaveRow && !inside,"system page");
            Button(JoyButton.A);Button(JoyButton.A);Shot("saves");
            Check(System.IO.File.Exists(SlotFile(0)),"manual save");
            Mouse(200,75);Check(confirm==Operation.Save,"overwrite confirmation");
            PressKey(Key.Backspace);Check(inside && confirm==Operation.None,"cancel overwrite");
            Button(JoyButton.B);Button(JoyButton.DpadDown);Button(JoyButton.A);Button(JoyButton.A);
            Check(systemRow==LoadRow && confirm==Operation.Load,"load confirmation");
            Button(JoyButton.B);Check(page==Page.System && inside && confirm==Operation.None,"cancel load");
            Button(JoyButton.B);Button(JoyButton.DpadDown);Button(JoyButton.A);Button(JoyButton.DpadLeft);
            Check(volume==95,"volume");
            Button(JoyButton.DpadRight);Button(JoyButton.DpadDown);
            for(int i=0;i<20;i++)Button(JoyButton.DpadLeft);
            Check(volume==100 && musicVolume==0 && AudioServer.IsBusMute(AudioServer.GetBusIndex("Music")) && !AudioServer.IsBusMute(0) && !AudioServer.IsBusMute(AudioServer.GetBusIndex("Rain")),"music alone");
            Shot("sound");
            musicVolume=100;ApplySettings();
            Button(JoyButton.B);Button(JoyButton.DpadDown);Button(JoyButton.A);
            Button(JoyButton.A);Check(!fullscreen,"window setting");Button(JoyButton.A);Check(fullscreen,"fullscreen setting");
            Button(JoyButton.B);Button(JoyButton.DpadDown);PressKey(Key.Enter);
            Check(inside && systemRow==ControlsRow && column==2,"keyboard opens controls at the keys");Shot("guide");
            // A new button takes the place of the old one, and the prompts follow.
            Button(JoyButton.DpadLeft);Button(JoyButton.DpadLeft);Button(JoyButton.A);
            Check(waiting>0,"waits for a button");Shot("guide-wait");
            PressKey(Key.K);Check(waiting>0,"a key is not a controller button");
            Button(JoyButton.Y);
            Check(waiting<=0 && ActKey=="Y" && SpecialName=="A" && page==Page.System,"buttons change places");
            for(int i=0;i<4;i++)Button(JoyButton.DpadDown);
            Button(JoyButton.DpadRight);Button(JoyButton.A);Trigger(JoyAxis.TriggerRight,1);Trigger(JoyAxis.TriggerRight,0);
            Check(buttons.Has(Deed.Guard,Pull(JoyAxis.TriggerRight)) && !buttons.Has(Deed.Sword,Pull(JoyAxis.TriggerRight)) && buttons.Has(Deed.Sword,Pad(JoyButton.B)),"spare trigger moves");
            Button(JoyButton.A);PressKey(Key.Escape);Check(waiting<=0 && inside && paused,"Escape cancels");
            Button(JoyButton.A);_Process(6);Check(waiting<=0 && inside,"waiting ends by itself");
            string own=buttons.Write(Deed.Guard);
            buttons.Reset();ReadSettings();Check(buttons.Write(Deed.Guard)==own && ActKey=="Y","own buttons persist");
            Mouse(300,84);PressKey(Key.K);
            Check(ButtonFor(Deed.Act)=="K" && buttons.Has(Deed.Act,On(Key.Enter)),"mouse picks a key place");
            Button(JoyButton.X);Check(ActKey=="Y","reset asks first");Button(JoyButton.X);Check(ActKey=="A","reset all buttons");
            for(int i=0;i<Buttons.Deeds.Length;i++)Button(JoyButton.DpadDown);
            Check(line==0,"rows wrap");
            Button(JoyButton.DpadUp);Shot("guide-walk");Check(column>=Buttons.PadPlaces,"walking has no pad button");
            Button(JoyButton.B);Button(JoyButton.DpadDown);Button(JoyButton.A);Shot("comfort");
            Button(JoyButton.A);Check(guardPress,"guard by one press");Button(JoyButton.A);Check(!guardPress,"guard by holding");
            Button(JoyButton.DpadDown);Button(JoyButton.A);Check(!lockOn,"lock on off");lockOn=true;ReadSettings();Check(!lockOn,"persist lock on");Button(JoyButton.A);Check(lockOn,"lock on");Button(JoyButton.DpadUp);
            Button(JoyButton.DpadUp);Button(JoyButton.DpadRight);Check(deadZone==25,"dead zone");
            deadZone=20;ReadSettings();Check(deadZone==25,"persist settings");
            Button(JoyButton.B);Button(JoyButton.DpadDown);Button(JoyButton.A);Shot("quit");
            Check(systemRow==QuitRow && inside && !titleActive,"quit asks first");
            Button(JoyButton.B);Button(JoyButton.DpadDown);Check(systemRow==SaveRow && !inside,"system rows wrap");
        }
        void Combat(string area){
            var hero=visit.Hero;
            // The guard by hand first, in every direction.
            lockOn=false;
            Trigger(JoyAxis.TriggerLeft,1);
            for(int i=0;i<8;i++){
                var aim=new V(MathF.Cos(i*MathF.PI/4),MathF.Sin(i*MathF.PI/4));
                CombatFrames(7,default,aim);
                Check(hero.Facing==i && hero.Blocks(aim,Items) && !hero.Blocks(-aim,Items),"guard "+i);
                Shot(area+"-block-"+i);
                Trigger(JoyAxis.TriggerRight,1);
                CombatFrames(4);
                Check(!hero.Guarding(Items) && !hero.Hits(aim*30,Items),"windup");
                CombatFrames(5);
                Check(hero.Hits(aim*30,Items) && !hero.Hits(-aim*30,Items),"hit "+i);
                Shot(area+"-strike-"+i);
                CombatFrames(6);
                Trigger(JoyAxis.TriggerRight,.45f);
                Trigger(JoyAxis.TriggerRight,.8f);
                CombatFrames(6);
                Check(hero.Guarding(Items) && hero.SwingTime==0,"no repeated attack");
                Trigger(JoyAxis.TriggerRight,0);
            }
            Trigger(JoyAxis.TriggerLeft,0);
            CombatFrames(7);
            Check(hero.Facing==7 && !hero.Guarding(Items),"release retains aim");
            lockOn=true;
        }
        // On a copy of the fight, so the story goes on as it was.
        void LockOnChecks(){
            var story=visit;
            visit=Visit.Resume(visit.Save());mill=null;
            for(int i=0;i<240 && (visit.Transitioning || visit.Hero.Feet.Y>180);i++)CombatFrames(1,new(0,-1));
            var hero=visit.Hero;
            Trigger(JoyAxis.TriggerLeft,1);CombatFrames(4);
            var first=hero.Mark;
            Check(first!=null && hero.Fight.Foes.All(f=>f.Life<=0 || V.Distance(f.Enemy,hero.Feet)>=V.Distance(first.Enemy,hero.Feet)-4),"lock on");
            Check(Encounter.InArc(first.Enemy-hero.Feet,hero.Facing,.8f),"face the marked foe");
            Shot("lock-on");
            var other=hero.Fight.Foes.First(f=>f.Life>0 && f!=first);
            CombatFrames(3,default,V.Normalize(other.Enemy-first.Enemy));
            Check(hero.Mark!=null && hero.Mark!=first,"the right stick changes the foe");
            Shot("lock-on-next");
            Trigger(JoyAxis.TriggerLeft,0);CombatFrames(2);
            Check(hero.Mark==null,"let go of the foe");
            visit=story;mill=null;
        }
        // The first fight. Nobody can win it, and it never lasts long.
        Check(visit.Map==Visit.Place.Dark && visit.Vision.Phase==FirstFight.Move.Black && !visit.CanSave,"starts in the dark");
        void Dark(Func<bool> done,Func<V> move=null,Func<bool> block=null,Action each=null){
            for(int i=0;i<60*100 && !done();i++){
                clock+=1f/60;
                if(block?.Invoke()==true)pulled.Add((int)JoyAxis.TriggerLeft);else pulled.Remove((int)JoyAxis.TriggerLeft);
                StepPlayer(1f/60,move?.Invoke()??V.Zero,V.Zero);
                each?.Invoke();
            }
            pulled.Clear();
            Check(done(),"first fight runs");
        }
        var fight=visit.Vision;
        float opened=clock;
        Dark(()=>fight.Fighting);
        Dark(()=>fight.Fought>.25f);Shot("dark-first-swing");
        Dark(()=>fight.Wounds==1);
        Check(fight.Phase==FirstFight.Move.Gap,"it pulls back when it is hit");
        Dark(()=>fight.Phase==FirstFight.Move.Sweep && fight.Time>1.2f);Shot("dark-lights");
        Dark(()=>fight.Phase==FirstFight.Move.Shadow && fight.Time>.5f);Shot("dark-shadow");
        // Always step to the same side. It learns that, so the same step stops working.
        V Side(int way)=>fight.Phase==FirstFight.Move.Shadow?fight.Across*way:V.Zero;
        int[] landed=new int[3],strikes=new int[3];
        int lastStrikes=0,lastLanded=0;
        void Tally(){
            if(fight.Strikes==lastStrikes)return;
            strikes[fight.Part]++;landed[fight.Part]+=fight.Landed-lastLanded;
            lastStrikes=fight.Strikes;lastLanded=fight.Landed;
            visit.Hero.ChangeHealth(visit.Hero.MaxHearts);
        }
        Dark(()=>fight.Part==2 && fight.Phase==FirstFight.Move.Shadow && fight.Ahead==1,()=>Side(1),null,Tally);
        Shot("dark-reflection");
        Check(strikes[0]>=2 && landed[0]==0,"slow strikes can be stepped away from");
        Check(strikes[1]>=3 && landed[1]>=strikes[1]-1,$"it learns the side {landed[1]}/{strikes[1]}");
        Dark(()=>fight.Phase==FirstFight.Move.Still,()=>Side(1),null,Tally);
        Check(!fight.Lost && fight.Fought is >=FirstFight.FightSeconds and <FirstFight.FightSeconds+5,"it ends after half a minute");
        Dark(()=>fight.Time>1.5f,()=>V.UnitX);Shot("dark-still");
        Check(visit.Hero.Feet.X>fight.StillAt.X+20,"the traveller can still walk");
        Dark(()=>fight.Phase==FirstFight.Move.Lights && fight.Time>1.1f);Shot("dark-going-out");
        Dark(()=>fight.Phase==FirstFight.Move.Stopped && fight.Time>.4f);Shot("dark-stopped");
        Dark(()=>fight.Phase==FirstFight.Move.Word && fight.Time>1);Shot("again");
        Dark(()=>fight.Phase==FirstFight.Move.Title && fight.Time>3);Shot("title-card");
        float length=clock-opened;
        GD.Print($"first fight to title {length:F1} s, strikes {strikes[0]} {strikes[1]} {strikes[2]}, landed {landed[0]} {landed[1]} {landed[2]}");
        Check(length<45,"the opening fight stays short");
        // The other habit is learned too, a change of habit beats it, and a shield works.
        (int Hits,int Strikes) Late(Func<FirstFight,V> move,bool shield){
            visit=Visit.Begin();var f=visit.Vision;
            Dark(()=>f.Part==1 && f.Phase==FirstFight.Move.Gap || f.Lost,()=>f.Phase==FirstFight.Move.Shadow?-f.Across:V.Zero);
            int hits=f.Landed,count=f.Strikes;
            Dark(()=>f.Part==2 || !f.Fighting,()=>shield?V.Zero:move(f),()=>shield && f.Phase>=FirstFight.Move.Sweep,()=>visit.Hero.ChangeHealth(1));
            return (f.Landed-hits,f.Strikes-count);
        }
        var left=Late(f=>f.Phase==FirstFight.Move.Shadow?-f.Across:V.Zero,false);
        Check(left.Hits>=left.Strikes-1,$"learned the left side {left}");
        var fooled=Late(f=>f.Phase==FirstFight.Move.Shadow?f.Across*-f.Side:V.Zero,false);
        Check(fooled.Hits==0,$"a new habit fools it {fooled}");
        // Standing still loses early, and that leads to the same end.
        visit=Visit.Begin();fight=visit.Vision;
        Dark(()=>!fight.Fighting && fight.Phase!=FirstFight.Move.Black);
        Check(fight.Lost && fight.Phase==FirstFight.Move.Still && fight.Fought<FirstFight.FightSeconds,"losing early");
        Dark(()=>visit.Vision==null);

        var start=visit.Feet;
        Check(visit.Map==Visit.Place.Road && visit.Scene==Visit.Beat.Arrival && visit.Locked,"walks in on the forest road");
        _Input(new InputEventKey{Pressed=true,Keycode=Key.I});
        _Process(0);
        _Process(.35);
        Check(paused && visit.Feet==start && !visit.Armed && visit.Coins==3 && visit.Hero.Hearts==visit.Hero.MaxHearts &&
            Items.Slots.All(string.IsNullOrEmpty),"empty hands");
        Shot("pack");
        Button(JoyButton.RightShoulder);Button(JoyButton.RightShoulder);Shot("road-map");
        Button(JoyButton.B);
        Check(!paused,"B closes the pack from any page");
        Tick(40);Shot("road-forest");
        Finish();
        Check(visit.Map==Visit.Place.Road && visit.CanSave,"control before the bridge");
        Walk(560,235);Shot("road-wheat");
        Walk(738,235);Shot("road-farmer");
        Check(visit.Target=="Farmer","farmer at the field edge");
        Tick(1,default,true);Check(visit.Line=="Best year I ever grew.","best year");
        Button(JoyButton.X);Check(!paused,"X unbound");
        Button(JoyButton.Start);Check(paused,"Menu opens inventory");Button(JoyButton.B);
        Check(!paused && visit.Line=="Best year I ever grew.","resume dialogue");
        Tick(1,default,true);Tick(80);Shot("empty-head");
        Check(visit.Scene==Visit.Beat.Husk && visit.Line=="","he opens another head");
        Tick(60);Check(visit.Line=="Best year I ever grew.","he says it again");Finish();
        Walk(1110,235);Shot("road-door-open");
        Check(visit.NextDoorShut<1,"the door still stands open");
        Walk(1209,235);Shot("road-door-shut");
        Check(visit.NextDoorShut==1,"the door shuts");
        Walk(1209,212);Use("Neighbour");
        Walk(1439,235);Walk(1439,212);Shot("blue-door");
        Check(visit.Target=="Blue door","the blue door");
        Tick(1,default,true);Check(visit.Line=="We have nothing left. Please.","nothing left");Finish();
        Check(Visit.Resume(visit.Save()).Map==Visit.Place.Road,"save on the road");
        Walk(1439,235);
        for(int i=0;i<300 && !visit.Transitioning;i++)Tick(1,V.UnitX);
        Finish();
        Check(visit.Map==Visit.Place.Bridge && visit.Target=="","over the bridge");
        Walk(250,232);Shot("bridge");
        for(int i=0;i<400 && visit.Line=="";i++)Tick(1,V.UnitX);
        Shot("you-came-back");
        Check(visit.Speaker=="Pip" && visit.Line=="You came back.","you came back");
        Tick(1,default,true);Tick(30);Shot("bram-comes-out");
        Check(visit.Scene==Visit.Beat.Fetch,"Bram fetches Pip");
        for(int i=0;i<60 && visit.Line=="";i++)Tick();
        Check(visit.Line=="Inside, Pip. Now.","inside");
        Shot("inside-pip");
        Tick(1,default,true);Check(visit.Line=="Don't mind him. He's just a child.","just a child");
        Tick(1,default,true);Tick(50);Shot("pip-looks-back");
        Finish();
        Check(visit.MetPip && visit.Heard.Count==0 && !visit.Fetching && visit.Notes.Length==1,"alone again");
        var legacy=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
        legacy["Version"]=1;
        legacy.Remove("Heard");
        legacy.Remove("Items");
        Check(Visit.Resume(legacy.ToJsonString()).Heard.Count==0,"legacy save");
        Walk(545,235);Walk(545,211);
        Check(visit.Target=="Tavern","inn door");
        Tick(1,default,true);Shot("inn-shut");
        Check(visit.Map==Visit.Place.Bridge && visit.Line.StartsWith("I'd feed you if I could."),"the inn stays shut");
        Finish();
        // Leave. The road goes dark and leads back over the same bridge, every time.
        for(int turn=1;turn<=2;turn++){
            Walk(480,235);
            for(int i=0;i<900 && !visit.Transitioning;i++)Tick(1,-V.UnitX);
            Finish();
            Check(visit.Map==Visit.Place.Road && visit.Feet.X>1400,"back on the road");
            for(int i=0;i<1500 && !visit.Transitioning;i++){
                Tick(1,-V.UnitX);
                if(turn==1 && i>300 && Math.Abs(visit.Feet.X-150)<.8f)Shot("road-dark");
            }
            Finish();
            Check(visit.Map==Visit.Place.Bridge && visit.Progress.Loops==turn,"the same bridge");
            visit=Visit.Resume(visit.Save());
            for(int i=0;i<500 && visit.Line=="";i++)Tick(1,V.UnitX);
            Check(visit.Line=="You came back.","he says it every time");
            Tick(1,default,true);Tick(60);
            Check(!visit.Locked && !visit.Fetching,"nobody comes to the door");
        }
        Walk(544,236);
        for(int i=0;i<300 && !visit.Transitioning;i++)Tick(1,V.UnitX);
        Finish();
        Check(visit.Map==Visit.Place.Green && !visit.Quest,"the green");
        var offerProbe=visit.Save();
        // Around him to the north: he still speaks first.
        Walk(90,330);Walk(191,330);Walk(191,288);
        Check(visit.Target=="Bakery","bakery door");Tick(1,default,true);Shot("shut-door");
        Check(visit.Speaker=="Voice inside" && visit.Map==Visit.Place.Green,"bakery stays shut");Finish();
        Walk(191,330);Walk(250,330);Walk(352,248);
        for(int i=0;i<120 && visit.Line=="";i++)Tick(1,-V.UnitY);
        Check(visit.Speaker=="Stranger","nobody passes without the offer");
        visit=Visit.Resume(offerProbe);
        Walk(230,328);Shot("stranger-far");
        for(int i=0;i<300 && visit.Line=="";i++)Tick(1,V.UnitX);
        Check(visit.Line=="They have shut every door on you. I have something better.","the offer");
        Shot("offer");
        Tick(1,default,true);Tick(1,default,true);
        Check(visit.Murmuring,"under his breath");Shot("something-you-once-held");
        Tick(1,default,true);Tick(30);
        Check(visit.Scene==Visit.Beat.Hush && visit.Line=="","he stops");
        Tick(60);
        Check(visit.Options.Length==3,"one question");Shot("offer-choices");
        Button(JoyButton.DpadDown);Button(JoyButton.DpadUp);
        Tick(1,default,true);Check(visit.Line=="Did I say that?","did I say that");
        Tick(1,default,true);Check(visit.Line==Visit.Source(Visit.Lead.Mill).Text,"the mill");
        Tick(1,default,true);Tick(1,default,true);Tick(50);Shot("up-the-river");
        Check(visit.Scene==Visit.Beat.Upstream,"he looks up the river");
        Finish();
        Walk(354,328);
        Check(visit.Quest && !visit.Armed && visit.Target=="Stranger","quest");
        Tick(1,default,true);Check(visit.Line=="It is only a short walk.","a short walk");Finish();
        Check(visit.Heard.SequenceEqual(new[]{Visit.Lead.Mill}),"key dialogue");
        _Input(new InputEventKey{Pressed=true,Keycode=Key.J});
        Button(JoyButton.Y);
        Check(!paused,"no separate journal shortcut");
        Button(JoyButton.Start);for(int i=0;i<3;i++)Button(JoyButton.RightShoulder);
        Button(JoyButton.DpadDown);
        Check(paused && page==Page.Journal && journalRow==1,"speaker selection");
        Shot("unknown");
        Button(JoyButton.A);Shot("reader");
        Check(reading && journalRow==1,"open speaker");
        Button(JoyButton.B);
        Check(!reading && journalRow==1 && page==Page.Journal,"reader focus");
        Mouse(100,90);
        Check(reading && journalRow==0,"click notes");
        Mouse(60,230);
        Check(!reading && page==Page.Journal,"click back");
        Button(JoyButton.Start);
        // The mill road does not open without something to fight with.
        var beforeBread=visit.Save();
        Walk(330,322);
        for(int i=0;i<200 && visit.Scene!=Visit.Beat.Bread;i++)Tick(1,-V.UnitY);
        Check(visit.Scene==Visit.Beat.Bread,"Nella comes out");
        Tick(40);Shot("nella-comes");
        for(int i=0;i<300 && visit.Line=="";i++)Tick();
        Check(visit.Line=="Take it. It's the last of what I have.","her last bread");Shot("last-bread");
        Finish();
        Check(visit.Bread==1 && visit.Coins==3 && visit.Progress.Loaves==1 && Items.Item(0)=="bread","bread for nothing");
        Check(Visit.Resume(visit.Save()).Bread==1,"save with bread");
        visit.Hero.ChangeHealth(-2);Button(JoyButton.X);
        Check(visit.Hero.Hearts==2 && visit.Bread==0 && Items.Item(0)=="","bread heals a little");
        Check(Visit.Resume(visit.Save()).Progress.Eaten==1,"save after a meal");
        visit=Visit.Resume(beforeBread);
        Walk(330,322);
        for(int i=0;i<200 && visit.Scene!=Visit.Beat.Bread;i++)Tick(1,-V.UnitY);
        Finish();
        Walk(387,235);Walk(387,53);Shot("mill-road-unarmed");
        Check(visit.Target=="Mill road","mill road");
        Tick(1,default,true);Check(visit.Map==Visit.Place.Green && visit.Line.Contains("nothing to fight with"),"not without a sword");Finish();
        Walk(387,118);Shot("sword-in-the-mud");
        Check(visit.Target=="Rusty sword","sword in the mud");
        Tick(1,default,true);Tick(40);Shot("rusty-sword");Finish();
        Check(visit.Armed && Items.Item(20)=="rusty-sword" && Items.Item(21)=="rusty-shield" &&
            visit.Notes[^1]=="Somebody left a sword by the road. The grip is worn. My hand fits it.","gear");
        Walk(387,235);Walk(440,350);Walk(385,350);Walk(385,524);Walk(209,524);
        void Shop(string door,int x,int front){
            Use(door);
            Tick(90);
            Check(visit.InShop && visit.Line=="" && visit.Feet.Y==218,"free entry "+door);
            Check(Visit.Resume(visit.Save()).Map==visit.Map,"resume "+door);
            Shot(door+"-inside");
            Walk(x,front+6);
            Tick(45,-V.UnitY);
            Check(visit.Feet.Y>=front && visit.Feet.Y<front+2,"solid counter "+door);
            Shot(door+"-stop");
            Check(visit.Line=="","wait to talk");
        }
        void Leave(){Walk(240,220);Use("Door");}
        Shop("General store",240,168);
        Tick(1,default,true);Shot("Oswin");
        Check(visit.Line=="I know that sword. I sold it to you.","he knows the sword");
        for(int i=0;i<3;i++)Tick(1,default,true);
        Check(visit.Scene==Visit.Beat.Hush,"he keeps looking at it");
        Tick(90);Check(visit.Line==Visit.Source(Visit.Lead.Chart).Text,"the map");
        Finish();
        Check(visit.Heard.SequenceEqual(new[]{Visit.Lead.Mill,Visit.Lead.Chart}),"clues");
        Tick(1,default,true);Shot("Oswin-again");
        Check(visit.Options.Length==3,"merchant options");
        Mouse(187,Foot(207));Finish();
        Tick(1,default,true);Button(JoyButton.DpadUp);Button(JoyButton.A);
        Check(!visit.Locked,"leave conversation");
        Leave();
        // Compare identical foot pivots, from carry through recovery and brace.
        using(var review=Image.CreateEmpty(7*Outfit.Width,8*Outfit.Height,false,Image.Format.Rgba8)){
            review.Fill(Color.FromHtml("30384a"));
            var standard=new Inventory();
            standard.Equip(1);
            for(int d=0;d<8;d++){
                void Cell(Image strip,int pose,int column) =>
                    review.BlendRect(strip,new(pose*Outfit.Width,0,Outfit.Width,Outfit.Height),new(column*Outfit.Width,d*Outfit.Height));
                Cell(outfit.Strip(idle[d],standard,d,false),0,0);
                Cell(outfit.Strip(idle[d],Items,d,false),0,1);
                var cut=outfit.AttackStrip(idle,jog,d);
                Cell(cut,5,2);Cell(cut,11,3);Cell(cut,14,4);Cell(cut,20,5);
                Cell(outfit.Strip(idle[d],Items,d,false,3),0,6);
            }
            review.Resize(review.GetWidth()*2,review.GetHeight()*2,Image.Interpolation.Nearest);
            Check(review.SavePng($"{directory}/rusty.png")==Error.Ok,"gear comparison");
        }
        Combat("green");
        Button(JoyButton.Start);Shot("equipped");
        Trigger(JoyAxis.TriggerRight,1);Trigger(JoyAxis.TriggerRight,0);
        Check(!attack,"no attack in inventory");
        Check(Items.Item(0)=="bread" && Items.Count("bread")==1,"bread icon");
        var legacyGear=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
        legacyGear["Version"]=1;legacyGear["Coins"]=2;
        legacyGear.Remove("Items");
        var upgraded=Visit.Resume(legacyGear.ToJsonString());
        Check(upgraded.Armed && upgraded.Gear.Item(0)=="bread","legacy gear");
        Check(Chosen=="rusty-sword","the page opens on the first weapon");
        Button(JoyButton.A);
        Check(visit.Armed && Items.Item(20)=="" && Items.Has("rusty-sword"),"loan survives unequip");
        SystemPageChecks();
        Button(JoyButton.RightShoulder);
        Check(page==Page.Gear,"pages wrap");
        Button(JoyButton.A);
        Check(Items.Item(20)=="rusty-sword","one press equips");
        Button(JoyButton.Y);Button(JoyButton.A);
        Check(page==Page.System && System.IO.File.Exists(SlotFile(3)),"quicksave");
        Button(JoyButton.B);Button(JoyButton.RightShoulder);Button(JoyButton.A);
        Check(Items.Item(20)=="","put away again");
        Button(JoyButton.LeftShoulder);Button(JoyButton.DpadDown);Button(JoyButton.A);Button(JoyButton.A);Button(JoyButton.A);
        Check(Items.Item(20)=="rusty-sword" && Items.Has("bread") && visit.Armed && !paused,"load closes the pack");
        Button(JoyButton.Start);Button(JoyButton.A);Button(JoyButton.Start);
        Button(JoyButton.B);
        Check(visit.Hero.SwingTime==0,"no swing while stowed");
        Check(Items.Equip(Items.Find("rusty-sword")),"re-equip loan");
        var oldSave=Visit.Resume(visit.Save());
        Check(oldSave.Gear.Item(20)=="rusty-sword" && oldSave.Gear.Item(21)=="rusty-shield","loan restored");
        Trigger(JoyAxis.TriggerLeft,1);
        CombatFrames(10,V.UnitX,V.UnitY);
        Check(visit.Hero.Moving && visit.Hero.Facing==2 && visit.Hero.TravelDirection==0,"strafe");
        Shot("strafe");
        Trigger(JoyAxis.TriggerLeft,0);
        Button(JoyButton.B);CombatFrames(9,V.UnitX);
        Check(visit.Hero.Moving && visit.Hero.SwingTime>0,"running attack");
        Shot("running-attack");
        Walk(385,524);Walk(385,350);Walk(440,350);Walk(440,300);Walk(400,240);Tick(35);Shot("green");
        Walk(387,127);
        Walk(422,127);Tick(30);Shot("fields");Use("Wheat");Walk(395,94);Walk(387,53);
        Use("Mill road");
        void RiverWalk(int direction){
            Check(visit.Map==Visit.Place.Riverside,"river entry");
            for(int i=0;i<4800 && !visit.Transitioning;i++){
                var feet=visit.Feet;
                if(i==800){
                    var restoredRoad=Visit.Resume(visit.Save());
                    Check(restoredRoad.Feet==feet && restoredRoad.Progress.BankClears==visit.Progress.BankClears,
                        "river reload");
                    visit=restoredRoad;
                    mill=null;
                }
                if(i%360==120)Shot($"river-{direction}-{i}");
                var fight=visit.Hero.Fight;
                if(!fight.Cleared && fight.Foes.Any(f=>f.Life>0 && V.Distance(f.Enemy,feet)<94)){
                    Shot("bank-"+i);
                    MillProof.Fight(visit);
                    Check(fight.Cleared,"bank clear");
                }
                var target=Visit.RiverPoint(visit.Feet.Y+direction*22);
                var delta=target-visit.Feet;
                Tick(1,V.Normalize(delta));
            }
            Finish();
            Check(visit.Progress.Deaths==0,"river survival");
        }
        var roadStart=visit.Save();
        var probe=System.Text.Json.Nodes.JsonNode.Parse(roadStart).AsObject();
        probe["X"]=Visit.RiverChest.X;probe["Y"]=Visit.RiverChest.Y;
        visit=Visit.Resume(probe.ToJsonString());
        Check(visit.BesideChest && V.Distance(visit.Feet,Visit.RiverChest)>=15,"chest collision and legacy recovery");
        int beforeChest=visit.Coins;
        Button(JoyButton.A);Tick(1,default,true);
        Check(visit.Progress.RiverChest && visit.Coins==beforeChest+1,"chest at full health");
        visit=Visit.Resume(visit.Save());
        Check(!visit.BesideChest,"chest stayed open");
        visit=Visit.Resume(roadStart);
        RiverWalk(-1);
        Check(visit.Map==Visit.Place.Mill,"upstream");
        var m=visit.Mill;
        void Until(V dir,Func<bool> done){
            for(int i=0;i<500 && !done();i++)Tick(1,dir);
            Check(done(),"walk "+dir);
            if(visit.Transitioning)Finish();
        }
        var n=-V.UnitY;var s=V.UnitY;var e=V.UnitX;var w=-V.UnitX;
        foreach(int hz in new[]{60,120,144,240}){
            var motion=new MillRoute();
            for(int i=0;i<hz/2;i++){
                motion.Update(1f/hz,e);
                Check(motion.X==297 || motion.Moving,"no idle flicker "+hz);
            }
            for(int i=0;i<hz/8;i++){
                motion.Update(1f/hz,new V(1,i%2==0 ? .37f : .43f));
                Check(motion.Facing=="e" && motion.Y==227,"stick boundary stability");
            }
            motion.Update(1f/hz,V.Zero);
            Check(!motion.Moving,"release");
            for(int i=0;i<hz;i++)motion.Update(1f/hz,e);
            Check(!motion.Moving && motion.X==383,"wall stop");
        }
        Shot("approach");Until(n,()=>m.Room==0);Shot("floor");
        bool walking=false;
        for(int i=0;i<96;i++){
            visit.Step(1f/120,n,false);
            walking|=m.Moving;
            Check(!walking || m.Moving,"120 Hz mill walk");
            if(i%8==0)Shot($"step-{i/8:00}");
        }
        Until(n,()=>m.Room==1);
        Shot("sluice");
        Tick(60,e);Check(m.X<=171 && !m.Map,"flood blocks crossing");
        Until(w,()=>m.X<=130);Until(n,()=>m.AtBar);Tick(55,n);Shot("push");
        Until(n,()=>m.Weight==111);Tick(185);Check(m.Docked,"lift");
        Until(s,()=>m.Y>=171);Until(e,()=>m.X>=313);
        Until(n,()=>m.Y<=88);Until(e,()=>m.X>=358);Tick(15,n);
        Check(!m.Map && m.Room==1,"arch requires physical pickup");
        Tick(60,s);
        Check(m.Y==120,"approach pedestal from north");
        Tick(30,s);
        Check(m.Y==120,"empty pedestal still solid");
        Check(m.Map && visit.ChartReveal>0,"chart");Shot("map");Finish();
        void Center(){
            for(int i=0;i<480 && Math.Abs(m.X-240)>2;i++)Tick(1,m.X<240?e:w);
            Tick(5);
            Check(Math.Abs(m.X-240)<=3,"line up with arch");
        }
        Until(e,()=>m.X>=406);
        Until(s,()=>m.Y>=151);
        Until(e,()=>m.Room==6);
        Shot("wheel-room");
        Check(!visit.AtCache && visit.Lowering==0,"coffer hangs out of reach");
        // A save from before the wheels were solid may stand on top of one.
        var stranded=Visit.Resume(visit.Save());
        stranded.Mill.Restore(stranded.Mill.Capture() with {X=223,Y=121});
        stranded=Visit.Resume(stranded.Save());
        float held=stranded.Hero.Feet.X;
        for(int i=0;i<30;i++)stranded.Step(1f/60,e,false);
        Check(stranded.Hero.Feet.X>held+10 && stranded.Hero.Feet.Y>=150,"old save steps off the wheels");
        foreach(int x in new[]{128,223,318}){
            Until(e,()=>m.X>=x);
            Until(n,()=>m.Y<=152);
            Tick(1,default,true);
        }
        Check(visit.Progress.Sluices==7,"connected sluices");
        Until(e,()=>m.X>=400);Until(s,()=>m.Y>=153);
        Check(visit.Lowering>0 && !visit.AtCache,"coffer still coming down");
        Shot("coffer-lowering");
        for(int i=0;i<200 && visit.Lowering>0;i++)Tick(1);
        Tick(20,s);
        Check(m.Y<=158 && visit.AtCache,"solid coffer within reach");
        int gold=visit.Coins;
        Tick(1,default,true);Tick(1,default,true);
        Check(visit.Progress.Cache && visit.Coins==gold+3,"one treasure award");
        visit=Visit.Resume(visit.Save());m=visit.Mill;mill=null;
        Check(visit.Progress.Cache && m.Room==6,"saved cache");
        Shot("wheel-room-open");
        Until(w,()=>m.Room==1);Until(n,()=>m.Y<=106);Until(w,()=>m.X<=358);
        Until(n,()=>m.Room==2);Shot("vault");
        var exitProbe=new MillRoute();
        exitProbe.Restore(m.Capture());
        exitProbe.TrackFight(new(240,84),n,false);
        Check(!exitProbe.ChangingRoom,"crab room locked");
        exitProbe.TrackFight(new(240,222),s,false);
        Check(!exitProbe.ChangingRoom,"crab room retreat locked");
        exitProbe.TrackFight(new(240,84),n,true);
        Check(exitProbe.ChangingRoom,"crab room opens");
        exitProbe.Arrive();
        exitProbe.TrackFight(new(240,222),s,false);
        Check(!exitProbe.ChangingRoom,"gallery retreat locked");
        LockOnChecks();
        MillProof.Fight(visit);
        Check(visit.Progress.Mudbell && visit.Progress.VaultClear,"defeat Mudbell and both crabs");
        Center();Combat("vault");
        Until(n,()=>m.Room==3);Shot("gallery");
        MillProof.Fight(visit);
        Check(visit.Progress.GalleryClear,"defeat Gloamwing");
        Check(visit.Progress.FallenFoes.Contains(20) && visit.Progress.FallenFoes.Contains(30),"miniboss loot");
        var cleared=Visit.Resume(visit.Save());
        Check(cleared.Progress.Prizes.Count==visit.Progress.Prizes.Count,"persistent loot");
        Center();Combat("gallery");
        Check(m.Room==3,"Gallery before sanctuary");
        Button(JoyButton.Back);Shot("chart");
        Button(JoyButton.RightShoulder);Shot("journal");
        Check(visit.Mill.Map && !Items.Slots.Contains("map"),"chart separate from bag");
        Button(JoyButton.Start);
        Checkpoint(2);
        var restored=Visit.Resume(System.IO.File.ReadAllText(ChapterFile(3)));
        Check(restored.Heard.SequenceEqual(visit.Heard),"journal saved");
        Check(restored.Mill.Room==3 && restored.Mill.Map && restored.Armed && restored.Bread==1,"save");
        Until(n,()=>m.Room==4);Shot("rootlings");
        var casualty=Visit.Resume(visit.Save());
        // At full health this duel is nearly even, so the careless player comes in with a wound.
        casualty.Hero.ChangeHealth(-1);
        for(int i=0;i<1800 && casualty.Mill.Room==4;i++){
            var toward=casualty.Hero.Fight.Foes[0].Enemy-casualty.Hero.Feet;
            // The copy only swings back, so this one swings without a step aside.
            casualty.Step(1f/60,toward.Length()>28?V.Normalize(toward):V.Zero,false,0,i%40==0,false,V.Normalize(toward));
        }
        for(int i=0;i<360 && casualty.Locked;i++)casualty.Step(1f/60,V.Zero,false);
        Check(casualty.Mill.Room==0,"the late copy returns a careless player to the entrance");
        var afterDeath=Visit.Resume(casualty.Save()).Progress;
        Check(afterDeath.Mudbell && afterDeath.GalleryClear && afterDeath.VaultClear &&
            !afterDeath.RootsClear && afterDeath.Prizes.Count==0,"miniboss victories survive death and reload, drops do not");
        MillProof.Fight(visit);
        Center();
        Until(n,()=>m.Room==5);
        MillProof.Aldren(visit,Shot);
        Check(visit.AldrenFallen && !visit.Progress.Spring,"defeat before reward");
        visit=Visit.Resume(visit.Save());m=visit.Mill;mill=null;
        Check(visit.AldrenFallen && !visit.Progress.Spring && visit.Shrine.Phase==Sanctuary.Move.Quiet,"reward pending");
        Center();
        Until(m.Y>130?n:s,()=>visit.NearSpring);
        Shot("relic");
        Tick(1,default,true);
        visit=Visit.Resume(visit.Save());m=visit.Mill;mill=null;
        Check(visit.Progress.Spring && visit.Progress.Victories.Length==1,"Relic of Spring");
        var returnSave=visit.Save();
        Tick(1,default,true);Finish();
        Check(m.Room==-1 && visit.Progress.Spring,"relic lift");
        visit=Visit.Resume(returnSave);m=visit.Mill;mill=null;
        Until(s,()=>m.Room==4);Until(s,()=>m.Room==3);
        Until(s,()=>m.Room==2);Until(s,()=>m.Room==1);
        Until(w,()=>m.X<=320);Until(s,()=>m.Y>=157);Until(w,()=>m.X<=169);Until(s,()=>m.Y>=202);
        Until(w,()=>m.X<=111);Until(s,()=>m.Room==0);Until(s,()=>m.Room==-1);
        Until(s,()=>visit.Transitioning);Finish();
        RiverWalk(1);
        Check(visit.Map==Visit.Place.Green && visit.Mill.Map,"return");
        Shot("home");
        Walk(409,64);Walk(409,128);Walk(385,133);Walk(385,330);Walk(90,330);Walk(8,340);
        Check(visit.Map==Visit.Place.Bridge,"return to tavern street");
        for(int i=0;i<400 && visit.Line=="";i++)Tick(1,-V.UnitX);
        Check(visit.Line=="Pip! Jump the other way. You're soaking my customers.","first return");Shot("return");
        Tick(1,default,true);Tick(27);Shot("jump");
        Check(visit.Scene==Visit.Beat.Splash,"Pip jumps");
        Tick(24);Shot("splash");Finish();
        Check(visit.Progress.Splashed && !visit.PuddleJoke,"one joke");
        Walk(544,236);Tick(32,-V.UnitY);Shot("festival");
        Check(visit.Map==Visit.Place.Bridge && visit.Target=="Tavern","explicit tavern entry");
        Tick(1,default,true);
        for(int i=0;i<120 && visit.Transitioning;i++){
            var before=visit.Map;
            Tick();
            if(before!=visit.Map){
                Render();
                Check(visit.Darkness==1 && frame.GetPixel(240,130)==Colors.Black,"inn under black");
            }
        }
        Check(visit.Map==Visit.Place.Inn && visit.Scene==Visit.Beat.Wave && visit.Time==0
            && visit.Darkness==0 && visit.Camera==Visit.WaveCamera,"wave starts after fade");
        Tick(34,V.UnitY);Shot("wave");
        Check(visit.Scene==Visit.Beat.Wave && visit.Feet.Y==254,"wait for Bram");
        Tick(90);Shot("walk-up");
        Check(visit.Scene==Visit.Beat.Approach && visit.Moving && visit.Feet.Y is >138 and <254,"approach");
        Tick(100);Shot("bar");
        Check(visit.Locked && visit.Feet.Y==138 && visit.Speaker=="Bram","automatic welcome");
        var bar=visit.Camera;
        var atBar=visit.Feet;
        for(int i=0;i<4 && visit.Line!="";i++)Tick(1,default,true);
        Check(visit.Scene==Visit.Beat.Look && visit.Line=="","pan after Bram");
        Tick(40,V.UnitX);
        Check(visit.Camera.X>bar.X && visit.Camera.X<Visit.WindowCamera.X && visit.Feet==atBar,"pan across tavern");
        Button(JoyButton.Start);
        var pausedCamera=visit.Camera;
        _Process(.25);
        Check(paused && visit.Camera==pausedCamera,"pause pan");
        Button(JoyButton.B);
        Tick(55,V.UnitX);
        Check(visit.Scene==Visit.Beat.Hold && visit.Camera==Visit.WindowCamera && !visit.CanSave,"hold at window");
        Shot("window");
        for(int y=59;y<=62;y++)for(int x=599;x<=601;x++)
            Check(frame.GetPixel(x-cx,y-cy).ToHtml(false)=="060713","hood visible at window");
        Finish();
        Check(visit.Camera==bar && visit.Feet==atBar && visit.Target=="Bram","return control at bar");
        Walk(240,300);Walk(-12,300);Walk(-12,245);Walk(-169,245);Walk(-169,143);
        Check(visit.Feet.X< -160 && visit.Feet.Y<150,"second hearth access");
        Shot("second-fireplace");
        Walk(-169,245);Walk(-12,245);Walk(-12,300);Walk(240,300);
        Walk(240,347);Use("Door");Use("Tavern");
        Check(visit.Feet.Y==254 && !visit.Locked,"no repeat wave after greeting");
        Walk(240,300);Walk(600,300);Walk(600,138);
        Check(visit.Target=="Stranger","guest returned");
        Tick(1,default,true);
        for(int i=0;i<10 && !visit.Unfolded;i++)Tick(1,default,true);
        Check(visit.Unfolded,"trade map");Shot("trade-map");Finish();
        Button(JoyButton.Start);Button(JoyButton.RightShoulder);Button(JoyButton.RightShoulder);
        Shot("trade-map-pause");Button(JoyButton.Start);
        Walk(600,300);Walk(240,300);Walk(240,140);
        Check(visit.Target=="Bram","free night");
        Tick(1,default,true);Tick(1,default,true);
        Check(!visit.Dreaming && visit.Line.Contains("stairs"),"Bram offers the room");
        Tick(1,default,true);
        Check(visit.Scene==Visit.Beat.Sleep && visit.Night==Visit.Nap.Stairs && !visit.CanSave,"to the stairs");
        int day=visit.Progress.Day,falling=0,beside=0,lying=0;
        bool climbed=false,dark=false;
        while(visit.Scene==Visit.Beat.Sleep && falling<900){
            Tick();falling++;
            climbed|=visit.Night==Visit.Nap.Stairs && V.Distance(visit.Feet,Visit.StairFoot)<8;
            if(visit.Upstairs){if(visit.InBed)lying++;else beside++;}
            if(visit.Upstairs && visit.InBed && !visit.LampLit)dark=true;
            if(falling is 100 or 260 or 330 or 420)Shot("sleep-"+falling);
        }
        Check(climbed && beside>60 && lying>120 && dark,"stairs, bedroom, bed and lamp before the dream");
        Check(falling is >=480 and <=720,"eight to twelve seconds before the dream: "+falling);
        Check(visit.Scene==Visit.Beat.FirstDream && visit.Darkness>.9f && visit.Progress.Day==day+1,"dream fades in");
        Check(visit.Dreaming,"first dream");Tick(270);Shot("first-dream");
        Check(visit.Darkness==0,"clear dream");
        for(int i=0;i<600 && !visit.Upstairs;i++)Tick();
        Check(visit.InBed && visit.Progress.FirstDream,"wake in the same bed");
        Tick(110);Shot("morning");
        Check(visit.CardShade==1 && visit.DayCard=="Day 2, morning","morning card");
        for(int i=0;i<600 && visit.Line=="";i++)Tick();
        Check(visit.Goal is {Note.Length:>0,Speech.Length:>0} && visit.Notes[0]==visit.Goal.Note,"journal opens with the goal");
        Check(visit.Speaker=="Bram" && visit.Line.Contains("drawbridge") && visit.Map==Visit.Place.Inn && visit.Feet.Y==138,"Bram after waking");
        Finish();
        // The action button moves the night along.
        var hasty=Visit.Resume(visit.Save());
        hasty.Step(1f/60,V.Zero,true);
        int presses=0;
        for(int i=0;i<300 && hasty.Locked;i++){hasty.Step(1f/60,V.Zero,i%14==0);presses++;}
        Check(presses<200 && hasty.Progress.Day==day+2 && hasty.Map==Visit.Place.Bridge && hasty.Facing=="s" && hasty.CanSave,
            "a later rest ends outside the tavern");
        Check(Visit.Resume(hasty.Save()).Progress.Day==day+2,"saved day");
        var undated=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
        undated["Progress"].AsObject().Remove("Day");undated["Progress"].AsObject().Remove("BridgeDown");
        Check(Visit.Resume(undated.ToJsonString()).Progress is {Day:1,BridgeDown:false},"save without a day");
        Check(visit.Progress.FirstDream && visit.Progress.RegionMap,"morning");
        Checkpoint(2);
        GD.Print("PASS harvest, booth, regional map, free night and first dream");
        Walk(240,350);Use("Door");
        Walk(544,230);Walk(712,234);Walk(90,330);Walk(385,346);
        // Before the night the leaf stands up and shuts the road.
        var evening=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
        evening["Progress"]["FirstDream"]=false;
        evening["X"]=845;evening["Y"]=345;
        var early=Visit.Resume(evening.ToJsonString());
        foreach(var way in new[]{V.UnitX,new V(1,-.4f),new V(1,.4f)})for(int i=0;i<240;i++)early.Step(1f/60,way,false);
        Check(early.Map==Visit.Place.Green && early.Feet.X<=Visit.BridgeStop && early.BridgeAngle>1,"raised bridge blocks");
        early=Visit.Resume(evening.ToJsonString());
        Check(early.Target=="Drawbridge","raised bridge explains itself");
        // Saves from the bridge that ran north, and from the bank that is water now.
        foreach(var (oldX,oldY) in new[]{(930,64),(900,200),(995,276),(985,430),(1003,600)}){
            evening["Progress"]["FirstDream"]=true;
            evening["X"]=oldX;evening["Y"]=oldY;
            var moved=Visit.Resume(evening.ToJsonString());
            Check(moved.Feet==Visit.TownBank && Visit.Walkable(Visit.Place.Green,moved.Feet),"old bridge save "+oldX);
        }
        Walk(775,346);
        Check(visit.Progress.BridgeDown && visit.BridgeAngle==0,"the bridge comes down");
        var lowering=Visit.Resume(evening.ToJsonString());
        lowering.Step(1f/60,V.Zero,false);
        Check(lowering.Scene==Visit.Beat.Lowering,"lowering starts by the river");
        float angle=lowering.BridgeAngle;
        for(int i=0;i<100;i++)lowering.Step(1f/60,V.UnitX,false);
        Check(lowering.BridgeAngle<angle && lowering.BridgeAngle>0 && lowering.Feet==Visit.TownBank,"half down");
        for(int i=0;i<150;i++)lowering.Step(1f/60,V.Zero,false);
        Check(!lowering.Locked && Visit.Resume(lowering.Save()).Progress.BridgeDown,"lowered once");
        Walk(960,346);Shot("east-road");
        Tick(60,V.UnitY);Check(visit.Feet.Y<Visit.BridgeBottom,"south rail");
        Tick(90,-V.UnitY);Check(visit.Feet.Y>Visit.BridgeTop,"north rail");
        Walk(960,346);Walk(1200,346);
        if(Campaign.Scene(2)!=null){
            Check(visit.Progress.Area=="crossroads","cross drawbridge");
            Shot("drawbridge");
            Walk(410,520);
            Check(visit.Map==Visit.Place.Green && visit.Facing=="w" && visit.Feet.X<Visit.BridgeWest,"back on the town side");
            Shot("town-side");
            Walk(1200,346);
            Check(visit.Progress.Area=="crossroads","cross again");
            GD.Print($"PASS stairs, bedroom, {falling/60f:F1} s before the dream, day card, raised bridge, lowering, both crossings, old bridge saves");
            Walk(410,260);Shot("crossroads");
            Walk(8,260);
            Check(visit.Progress.Area=="mossroad","west road");
            // This route only tests the road. Chapter II tests the wolves on it.
            visit.Progress.SafeRoads.Add("mossroad");visit.EnterPatrol();
            Walk(8,260);
            Check(visit.Progress.Area=="elderhollow" && visit.Progress.LastInn=="elderhollow","second settlement");
            Walk(410,260);Shot("elderhollow");
            foreach(var tab in Tabs)Check(Width(tab.ToString())<=TabRect(tab).Size.X-6,"tab "+tab);
            var (originalBag,originalQuick)=((string[])Items.Slots.Clone(),(string[])Items.QuickWeapons().Clone());
            string shieldId=Items.Item(21);
            foreach(string id in new[]{"saber","hammer","fang","crescent","potion","potion","potion","bread"})Items.Add(id);
            Items.Quick=null;
            Vector2I At(string id)=>Cell(Array.IndexOf(GearPlaces,id)).GetCenter();
            Button(JoyButton.Start);
            Mouse(At("saber").X,At("saber").Y);
            Check(Items.Item(20)=="saber" && Items.Item(21)==shieldId && shieldId!="","click to equip");
            Mouse(At("hammer").X,At("hammer").Y);
            Check(Items.Item(20)=="hammer" && Items.Item(21)=="" && Items.Stowed==shieldId,"two hands put the shield away");Shot("ui-two-hands");
            Mouse(At("saber").X,At("saber").Y);
            Check(Items.Item(21)==shieldId && Items.Stowed==null,"the shield comes back");
            Button(JoyButton.X);Check(placing,"quick weapon waits for a side");Shot("ui-cross");
            Button(JoyButton.DpadLeft);
            Check(!placing && Items.QuickWeapons()[3]=="saber" && Chosen=="saber","quick weapon on the left");
            PressKey(Key.Key1);Check(Items.QuickWeapons()[0]=="saber","number keys set a quick weapon");
            cursor=Array.IndexOf(GearPlaces,"rapier");
            Button(JoyButton.A);Button(JoyButton.X);Check(!placing && Items.Item(20)=="saber","an empty place does nothing");Shot("ui-unknown");
            for(int from=0;from<GearPlaces.Length;from++)foreach(var way in new[]{JoyButton.DpadUp,JoyButton.DpadRight,JoyButton.DpadDown,JoyButton.DpadLeft}){
                cursor=from;Button(way);
                Check(cursor>=0 && cursor!=from,"no dead end at "+GearPlaces[from]);
            }
            cursor=Array.IndexOf(GearPlaces,"potion");Shot("ui-stacks");
            visit.Hero.ChangeHealth(visit.Hero.MaxHearts);
            Button(JoyButton.A);Check(Items.Count("potion")>=3 && notice!="","full hearts keep the potion");
            Button(JoyButton.RightShoulder);
            Check(page==Page.Relics && Kept(0)?.Title=="Relic of Spring","relics have places");Shot("ui-tools");
            Button(JoyButton.DpadDown);Check(relic==relicPlaces.Length,"down to the tools");
            Button(JoyButton.DpadDown);Check(relic==FirstBlessing && Gifted(relic)?.From=="Aldren" && Gifted(relic+1)==null,"blessings have places");Shot("ui-blessings");
            Button(JoyButton.DpadLeft);Check(relic==RelicPlaces-1,"blessings wrap");Button(JoyButton.DpadRight);Button(JoyButton.DpadUp);
            Button(JoyButton.DpadUp);Button(JoyButton.A);Check(visit.Boon=="Relic of Spring","use a relic");
            Button(JoyButton.Start);
            // The same four weapons without the pack.
            Check(!paused,"pack closed");
            Items.SetQuick(1,"hammer");
            Button(JoyButton.DpadRight);
            Check(Items.Item(20)=="hammer" && quickAt==clock,"quick weapon on the D-pad");Shot("ui-quick");
            PressKey(Key.Key1);Check(Items.Item(20)=="saber" && Items.Item(21)==shieldId,"quick weapon on key 1");
            Button(JoyButton.RightShoulder);Check(Items.Item(20)=="hammer","next quick weapon");
            Button(JoyButton.LeftShoulder);Check(Items.Item(20)=="saber","weapon before");
            Mouse(300,200);CombatFrames(2);Check(visit.Hero.SwingTime>0,"left click swings");CombatFrames(60);
            guardPress=true;Trigger(JoyAxis.TriggerLeft,1);Trigger(JoyAxis.TriggerLeft,0);
            CombatFrames(6);Check(visit.Hero.Guarding(Items),"one press raises the shield");
            Trigger(JoyAxis.TriggerLeft,1);Trigger(JoyAxis.TriggerLeft,0);
            CombatFrames(6);Check(!visit.Hero.Guarding(Items),"the next press lowers it");guardPress=false;
            Button(JoyButton.Back);Check(paused && page==Page.Map,"map button");
            Button(JoyButton.Back);Check(!paused,"map button closes the map");
            Items.Slots=originalBag;Items.Quick=originalQuick;Items.Stowed=null;
            Checkpoint(2);
            // Another process may wait for this file, so it appears complete.
            string second=System.IO.Path.Combine(directory,"chapter-two.json");
            System.IO.File.Copy(ChapterFile(3),second+".part",true);
            System.IO.File.Move(second+".part",second,true);
            CheckPeers(directory);
            string postgame=System.IO.Path.Combine(directory,"postgame.json");
            if(System.IO.File.Exists(postgame)){
                var previous=visit;
                visit=Visit.Resume(System.IO.File.ReadAllText(postgame));
                var rested=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
                rested["Place"]=(int)Visit.Place.Inn;rested["X"]=240;rested["Y"]=140;
                var guest=Visit.Resume(rested.ToJsonString());
                int nights=guest.Progress.Day;
                for(int i=0;i<600 && (i==0 || guest.Locked);i++)guest.Step(1f/60,V.Zero,i==0 || guest.Line!="");
                Check(guest.Map==Visit.Place.Bridge && guest.Progress.Day==nights+1 && nights>4,"a night after the credits");
                Button(JoyButton.Start);for(int i=0;i<3;i++)Button(JoyButton.RightShoulder);
                Shot("ui-list");
                PressKey(Key.Enter);Shot("ui-notes");
                Check(reading && noteLimit>0,"long journal");
                Mouse(190,110,MouseButton.WheelDown);
                Check(notePage==1,"wheel scroll");
                for(int i=0;i<=noteLimit;i++)Button(JoyButton.DpadDown);
                Check(notePage==noteLimit,"last journal line");Shot("ui-notes-end");
                PressKey(Key.Escape);Check(!reading && paused,"keyboard back");
                Button(JoyButton.Start);
                visit=previous;
            }
            foreach(string item in WeaponCombat.All.Select(w=>w.Id).Concat(new[]{"rusty-shield","shield","buckler","sunmirror","greatshield","potion","bread","lantern","armor","adventurer","cloak","tunic"})){
                Check(Lines(Inventory.Name(item),90).Length<=2 && Width(Inventory.Name(item))<=150,"item name "+item);
                Check(Lines(Description(item),150).Length<=(WeaponCombat.IsKnown(item)?2:5),"description "+item);
                Check(Width(Inventory.Description(item))+52<=View.Width,"gift line "+item);
            }
            foreach(var find in Visit.Finds()){
                Check(Width(find.Title)<=180 && Wrap(find.Effect,189).Count<=2,"find text "+find.Title);
                Check(Width(find.Effect)+52<=View.Width,"gift line "+find.Title);
            }
            foreach(var weapon in WeaponCombat.All)Check(CapWidth("Space")+4+Width(weapon.Signature)<=150,"special "+weapon.Id);
            foreach(Deed deed in Buttons.Deeds){
                Check(50+Width(DeedName(deed))<=buttonColumns[0]-6,"deed name "+deed);
                for(int i=0;i<Buttons.Places;i++)
                    Check(buttonColumns[i]+CapWidth(Named(buttons[deed,i]))<=(i<3?buttonColumns[i+1]-4:430),"button name "+Named(buttons[deed,i]));
            }
            string token=new string('W',600);
            var split=Wrap(token,234);
            Check(split.All(line=>line.Length>0 && Width(line)<=234) && string.Concat(split)==token,"unbroken word");
            var replies=Enumerable.Range(0,12).Select(i=>new Visit.Reply(i==11?token:"Reply "+i,"")).ToArray();
            DrawSpeech(token,token,replies,11,false);
            Check(moreSpeech && answers.Count==0 && speechBounds.Position.Y>0,"read before choosing");
            frame.Keep(directory+"/ui-long.png");
            DrawSpeech("Keeper","Choose",replies,11,false);
            Check(moreChoice && answers.Count==ChoiceRows && answers.All(a=>a.index==11 && speechBounds.Encloses(a.rect)),"long selected choice");
            frame.Keep(directory+"/ui-choice.png");
            CheckWealdView(directory);
            GD.Print("PASS measured UI, reader, guide, mouse, keyboard, controller and overflow");
            GD.Print("PASS drawbridge, crossroads, Mossroad and Elderhollow autosave");
        }else{
            Check(visit.Map==Visit.Place.Bridge && visit.CanSave,"prefix endpoint");
            Walk(544,230);Use("Tavern");
            Check(visit.Map==Visit.Place.Inn,"prefix remains playable");
            GD.Print("PASS Chapter One endpoint and backtracking");
        }
        QuitToTitle();
        Check(titleActive && !paused,"quit to title");
        TitleRows(true);
        Check(rows.Exists(r=>r.Index==4) && rows.Exists(r=>r.Index==7),"manual saves on title");
        PaintTitle();Shot("slots");
        GD.Print("PASS first fight, forest road, shut doors, the loop, the offer, last bread and the sword in the mud");
        GD.Print("PASS Riverside both ways, Mudbell, Gloamwing, Rootlings, Aldren and separate relic reload");
        GD.Print("PASS Chapter from title through stranger, store, puddle, wave, window pan, mill, sluice, map, Vault, Gallery, save and return");
        GetTree().Quit();
    }
}
