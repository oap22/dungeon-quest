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
        Expect(!titleActive && visit.Scene==Visit.Beat.Arrival,"arrival");
        for(int i=0;i<1200 && !visit.CanSave;i++)visit.Step(1f/60,V.Zero,visit.Line!="");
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
        Expect(visit.Feet.X>x && !visit.Locked && visit.MetPip,"continue without replaying arrival");
        GD.Print("PASS title, blackout, arrival, slot selection, unreadable save, continue");
        GetTree().Quit();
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
        if(frame.SavePng(System.IO.Path.Combine(directory,"restart.png"))!=Error.Ok)throw new Exception("restart capture");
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
                if(frame.SavePng(System.IO.Path.Combine(directory,$"postgame-{tab}.png"))!=Error.Ok)
                    throw new Exception($"Postgame capture {tab}");
                _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=JoyButton.RightShoulder});
            }
            if(page!=Page.Inventory)throw new Exception("Postgame tabs did not wrap");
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
            Check(frame.SavePng($"{directory}/{name}.png")==Error.Ok,name);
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
        void Combat(string area){
            var hero=visit.Hero;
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
        }
        var start=visit.Feet;
        _Input(new InputEventKey{Pressed=true,Keycode=Key.I});
        _Process(0);
        _Process(.35);
        Check(paused && visit.Feet==start && visit.Time==0 && !visit.Armed && visit.Coins==3,"initial inventory");
        Shot("pack");
        Button(JoyButton.RightShoulder);Button(JoyButton.RightShoulder);Shot("bridge-map");
        Button(JoyButton.B);
        Button(JoyButton.B);
        Tick(300);Shot("bridge");
        Check(visit.Locked && visit.Speaker=="Bram" && !visit.MetPip,"automatic bridge opening");
        Button(JoyButton.X);Check(!paused,"X unbound");
        string greeting=visit.Line;
        Button(JoyButton.Start);Check(paused,"Menu opens inventory");Button(JoyButton.B);
        Check(!paused && greeting!="" && visit.Line==greeting,"resume dialogue");
        Tick(1,default,true);Tick(27);Shot("jump");
        Check(visit.Scene==Visit.Beat.Splash,"Pip jumps");
        Tick(24);Shot("splash");
        Tick(25);
        Check(visit.Speaker=="Nella","basket delivery");
        for(int i=0;i<10 && visit.Line!="";i++)Tick(1,default,true);
        Check(visit.Scene==Visit.Beat.NellaApproach,"Nella approaches");
        Tick(110);Shot("greeting");
        Check(visit.Scene==Visit.Beat.Greeting && visit.Speaker=="Nella","Nella greets traveller");
        Finish();
        Check(visit.Heard.Count==0 && visit.Scene==Visit.Beat.Free && visit.Notes[0].Contains("half the usual bread"),"opening complete");
        Walk(470,235);Tick(1,default,true);
        Check(visit.Speaker=="Pip","optional Pip conversation after opening");
        Finish();
        var legacy=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
        legacy["Version"]=1;
        legacy.Remove("Heard");
        legacy.Remove("Items");
        Check(Visit.Resume(legacy.ToJsonString()).Heard.Count==0,"legacy save");
        Walk(545,235);
        Tick(32,-V.UnitY);
        Check(!visit.Transitioning && visit.Map==Visit.Place.Bridge,"explicit tavern entry");
        Check(visit.Target=="Tavern","tavern door");
        Tick(1,default,true);Shot("Tavern");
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
        Check(visit.Locked && visit.Feet.Y==138 && visit.Heard.Count==0 && visit.Speaker=="Bram","automatic welcome");
        var bar=visit.Camera;
        var atBar=visit.Feet;
        Tick(1,V.UnitY);Shot("Bram");
        Tick(1,default,true);
        Check(visit.Options.Length==3,"Bram choices");
        Tick(1,default,true);Tick(1,default,true);
        Check(visit.Line==Visit.Source(Visit.Lead.Window).Text && visit.Camera==bar,"window clue before pan");
        Shot("window-clue");
        Tick(1,default,true);
        Check(visit.Scene==Visit.Beat.Look && visit.Line=="","pan after Bram");
        Tick(40,V.UnitX);
        Check(visit.Camera.X>bar.X && visit.Camera.X<Visit.WindowCamera.X && visit.Feet==atBar,"pan across tavern");
        Shot("pan-out");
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
        Tick(80,V.UnitX);
        Check(visit.Scene==Visit.Beat.Hold,"let the shot linger");
        Tick(50,V.UnitX);Shot("pan-back");
        Check(visit.Scene==Visit.Beat.Return && visit.Camera.X>bar.X && visit.Camera.X<Visit.WindowCamera.X,"pan back");
        Finish();Shot("bar-return");
        Check(visit.Camera==bar && visit.Feet==atBar && visit.Target=="Bram","return control at bar");
        Tick(1,default,true);Tick(1,default,true);
        Check(!visit.Locked && visit.Camera==bar && visit.Heard.Count==1,"no repeat pan");
        Walk(240,300);Walk(-12,300);Walk(-12,245);Walk(-169,245);Walk(-169,143);
        Check(visit.Feet.X< -160 && visit.Feet.Y<150,"second hearth access");
        Shot("second-fireplace");
        Walk(-169,245);Walk(-12,245);Walk(-12,300);Walk(240,300);
        Walk(240,347);Use("Door");Use("Tavern");
        Check(visit.Feet.Y==254 && !visit.Locked,"no repeat wave after greeting");
        Walk(240,300);Walk(600,300);Walk(600,138);Tick(30);Shot("booth");
        Check(visit.Target=="Stranger","booth interaction");
        Tick(1,default,true);Shot("Stranger");
        Tick(1,default,true);
        Check(visit.Options.Length==3,"stranger choices");
        for(int i=0;i<15 && visit.Line!="";i++)Tick(1,default,true);
        Check(visit.Scene==Visit.Beat.Depart && visit.StrangerFeet==new V(600,103),"rise from booth");
        for(int i=1;i<=550 && visit.Scene==Visit.Beat.Depart;i++){
            var previous=visit.StrangerFeet;
            Tick();
            if(visit.Scene!=Visit.Beat.Depart)break;
            Check(V.Distance(previous,visit.StrangerFeet)<2,"continuous departure");
            if(i==22 || i==171 || i==417)Shot("departure-"+i);
        }
        Check(visit.Quest && !visit.Armed,"quest");
        Check(visit.Heard.SequenceEqual(new[]{Visit.Lead.Window,Visit.Lead.Mill,Visit.Lead.Weapon}),"key dialogue");
        _Input(new InputEventKey{Pressed=true,Keycode=Key.J});
        Button(JoyButton.Y);
        Check(!paused,"no separate journal shortcut");
        Button(JoyButton.Start);Button(JoyButton.RightShoulder);Button(JoyButton.DpadDown);Button(JoyButton.DpadDown);
        Check(paused && page==Page.Journal && journalRow==2,"speaker selection");
        Shot("unknown");
        Button(JoyButton.A);Shot("reader");
        Check(reading && journalRow==2,"open speaker");
        Button(JoyButton.B);
        Check(!reading && journalRow==2 && page==Page.Journal,"reader focus");
        Mouse(100,90);
        Check(reading && journalRow==0,"click notes");
        Mouse(421,36);
        Check(!reading && page==Page.Journal,"click back");
        Button(JoyButton.Start);
        Walk(600,300);Walk(240,300);Walk(240,350);Use("Door");
        Walk(544,236);Walk(711,236);Walk(90,330);Walk(191,330);Walk(191,288);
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
        Shop("Bakery",202,180);
        Check(visit.Target=="Nella","bread counter");
        Tick(1,default,true);
        Button(JoyButton.DpadRight);Tick(1,default,false);
        Check(visit.Selected==1,"horizontal shop choices");
        Button(JoyButton.DpadLeft);Tick(1,default,false);
        Check(visit.Selected==0,"return to loaf");
        Shot("counter");
        Mouse(128,Foot(243));
        Check(visit.HandingBread && visit.Bread==1,"bakery handoff");
        Shot("bread-handoff");Finish();Leave();
        Check(visit.Heard.Count==4 && visit.Heard.Contains(Visit.Lead.Flour),"bakery clue recorded once");
        Walk(166,313);Check(visit.Target!="Nella","no duplicate baker");
        Walk(191,329);Walk(385,350);Walk(586,350);Walk(586,286);Shop("Apothecary",214,161);Use("Mari");Leave();
        Check(visit.Bread==1 && visit.Potion && visit.Coins==1,"purchases");
        Walk(586,350);Walk(385,350);Walk(385,524);Walk(209,524);Shop("General store",240,168);
        Tick(1,default,true);Shot("Oswin");
        Check(visit.Options.Length==3,"merchant options");
        Mouse(187,Foot(207));Finish();Check(!visit.Armed,"chat only");
        Tick(1,default,true);Button(JoyButton.DpadUp);Button(JoyButton.A);
        Check(!visit.Locked && !visit.Armed,"leave conversation");
        Tick(1,default,true);Button(JoyButton.DpadDown);Button(JoyButton.A);
        Finish();Leave();
        Check(visit.Armed && visit.Heard.Last()==Visit.Lead.Chart,"gear");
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
        Check(Items.Item(0)=="bread" && Items.Item(1)=="potion","purchase icons");
        Button(JoyButton.A);Button(JoyButton.DpadDown);Button(JoyButton.A);
        Check(Items.Item(5)=="bread","move bread");
        var legacyGear=System.Text.Json.Nodes.JsonNode.Parse(visit.Save()).AsObject();
        legacyGear["Version"]=1;
        legacyGear.Remove("Items");
        var upgraded=Visit.Resume(legacyGear.ToJsonString());
        Check(upgraded.Armed && upgraded.Gear.Item(0)=="bread" && upgraded.Gear.Item(1)=="potion","legacy gear");
        Button(JoyButton.DpadLeft);Button(JoyButton.DpadLeft);Button(JoyButton.DpadLeft);
        Button(JoyButton.X);
        Check(visit.Armed && Items.Item(20)=="" && Items.Item(0)=="rusty-sword","loan survives unequip");
        Button(JoyButton.LeftShoulder);Shot("settings");
        Mouse(360,177);Shot("guide");
        Check(guide && setting==3,"click controls");
        PressKey(Key.Backspace);
        Check(!guide && setting==3 && page==Page.Settings,"guide focus");
        PressKey(Key.Enter);Check(guide,"keyboard guide");
        Button(JoyButton.B);Button(JoyButton.DpadDown);
        Button(JoyButton.A);Check(!fullscreen,"window setting");Button(JoyButton.A);Check(fullscreen,"fullscreen setting");
        Button(JoyButton.DpadDown);Button(JoyButton.DpadLeft);Check(volume==95,"volume");
        Button(JoyButton.DpadRight);Button(JoyButton.DpadUp);
        Button(JoyButton.DpadDown);Button(JoyButton.DpadDown);Button(JoyButton.DpadRight);
        Check(deadZone==25,"dead zone");
        deadZone=20;ReadSettings();Check(deadZone==25,"persist settings");
        Button(JoyButton.LeftShoulder);Button(JoyButton.A);Shot("saves");
        Check(System.IO.File.Exists(SlotFile(0)),"manual save");
        Mouse(320,190);Check(confirm==Operation.Save,"overwrite confirmation");
        PressKey(Key.Backspace);Check(page==Page.Saves && confirm==Operation.None,"cancel overwrite");
        Mouse(390,190);Check(confirm==Operation.Load,"load confirmation");
        Button(JoyButton.B);Check(page==Page.Saves && confirm==Operation.None,"cancel load");
        Button(JoyButton.LeftShoulder);Shot("area");
        Button(JoyButton.LeftShoulder);Button(JoyButton.LeftShoulder);
        for(int i=0;i<5;i++)Button(JoyButton.DpadLeft);
        Button(JoyButton.X);
        Check(Items.Item(20)=="rusty-sword","equip");
        Button(JoyButton.Y);Check(System.IO.File.Exists(SlotFile(3)),"quicksave");
        Button(JoyButton.DpadDown);Button(JoyButton.X);Button(JoyButton.X);
        Check(Items.Item(0)=="rusty-sword" && Items.Item(5)=="bread" && visit.Armed,"restore positions");
        Button(JoyButton.Start);
        Button(JoyButton.B);
        Check(visit.Hero.SwingTime==0,"no swing while stowed");
        Check(Items.Equip(0),"re-equip loan");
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
        Walk(385,524);Walk(385,340);Tick(35);Shot("green");
        Walk(385,127);
        Tick(1,default,true);
        Check(!visit.Heard.Contains(Visit.Lead.Water),"queued clue hidden");
        Finish();
        Use("Farmer");
        Check(visit.Heard.Distinct().Count()==6 && visit.Heard.Count==6,"unique clues");
        Walk(422,127);Tick(30);Shot("fields");Use("Wheat");Walk(409,94);Walk(409,53);Walk(387,53);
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
        Button(JoyButton.Start);Button(JoyButton.RightShoulder);Shot("journal");
        Button(JoyButton.RightShoulder);Shot("chart");
        Check(visit.Mill.Map && !Items.Slots.Contains("map"),"chart separate from bag");
        Button(JoyButton.Start);
        Checkpoint(2);
        var restored=Visit.Resume(System.IO.File.ReadAllText(ChapterFile(3)));
        Check(restored.Heard.SequenceEqual(visit.Heard),"journal saved");
        Check(restored.Mill.Room==3 && restored.Mill.Map && restored.Armed && restored.Bread==1,"save");
        Until(n,()=>m.Room==4);Shot("rootlings");
        var casualty=Visit.Resume(visit.Save());
        for(int i=0;i<1800 && casualty.Mill.Room==4;i++){
            var toward=casualty.Hero.Fight.Foes[0].Enemy-casualty.Hero.Feet;
            casualty.Step(1f/60,toward.Length()>5?V.Normalize(toward):V.Zero,false);
        }
        for(int i=0;i<360 && casualty.Locked;i++)casualty.Step(1f/60,V.Zero,false);
        Check(casualty.Mill.Room==0,"rootlings return player to entrance");
        var afterDeath=Visit.Resume(casualty.Save()).Progress;
        Check(afterDeath.Mudbell && afterDeath.GalleryClear && afterDeath.VaultClear &&
            !afterDeath.RootsClear && afterDeath.Prizes.Count==0,"miniboss victories survive death and reload, drops do not");
        MillProof.Fight(visit);
        Center();
        Until(n,()=>m.Room==5);
        MillProof.Stag(visit,Shot);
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
        Walk(544,236);Shot("festival");Use("Tavern");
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
            Button(JoyButton.Start);
            Button(JoyButton.LeftShoulder);
            Check(page==Page.Chest,"settlement chest");
            foreach(var tab in Tabs)Check(Width(tab.ToString())<=TabRect(tab).Size.X-6,"inn tab "+tab);
            Check(40+Width("LB/RB")+4<=TabRect(Page.Inventory).Position.X,"shoulder hint gap");
            Mouse(100,36);Check(page==Page.Inventory,"inn tab hit");
            Button(JoyButton.LeftShoulder);
            Button(JoyButton.A);
            Check(visit.Progress.Chest.Count==1,"deposit");
            Button(JoyButton.DpadRight);Shot("inn-chest");
            Mouse(273,92);
            Check(visit.Progress.Chest.Count==0,"withdraw");
            var originalBag=(string[])Items.Slots.Clone();
            for(int i=0;i<6;i++)Items.Slots[i]="crescent";
            Button(JoyButton.DpadLeft);
            for(int i=0;i<5;i++)Mouse(125,135,MouseButton.WheelDown);
            Check(luggageRow==5,"chest scroll");
            Shot("ui-chest-full");
            // Three potions share one cell here and one row in the chest. The slots stay as they are.
            Array.Fill(Items.Slots,null,0,Inventory.BagSize);
            Items.Slots[0]="axe";Items.Slots[1]=Items.Slots[4]=Items.Slots[7]="potion";Items.Slots[2]=Items.Slots[3]="bread";
            Check(Packed().SequenceEqual(new[]{0,1,2}),"stacked chest rows");
            Button(JoyButton.DpadUp);Shot("ui-chest-stacks");
            SelectPage(Page.Inventory);
            Check(Shown(1)=="potion" && Shown(4)=="" && Shown(7)=="" && Shown(2)=="bread" && Shown(3)=="","one cell for each stack");
            void Drag(int from,int to){foreach(int i in new[]{from,to}){var p=Cell(i).GetCenter();Mouse(p.X,p.Y);}}
            Drag(1,12);
            Check(Shown(12)=="potion" && Shown(1)=="" && Items.Count("potion")==3,"move a stack");
            // The axe lands on a cell that hides a potion. The stack does not jump.
            Drag(0,4);
            Check(Shown(4)=="axe" && Shown(12)=="potion" && Shown(0)=="" && Items.Count("potion")==3,"drop onto a hidden potion");
            Drag(12,2);
            Check(Shown(2)=="potion" && Shown(12)=="bread" && Shown(3)=="","swap two stacks");
            cursor=2;Shot("ui-stacks");
            cursor=20;Button(JoyButton.DpadDown);
            Check(cursor==FirstTool && Keepsakes[0].Name=="Relic of Spring","tools and boons");
            Button(JoyButton.X);Button(JoyButton.A);
            Check(heldSlot<0 && Items.Slots.Count(id=>id=="potion")==3,"tools stay out of the bag");
            Shot("ui-tools");
            Button(JoyButton.DpadUp);Check(cursor==20,"leave tools");
            cursor=0;
            Items.Slots=originalBag;
            Button(JoyButton.Start);
            Checkpoint(2);
            System.IO.File.Copy(ChapterFile(3),System.IO.Path.Combine(directory,"chapter-two.json"),true);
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
                Button(JoyButton.Start);Button(JoyButton.RightShoulder);Shot("ui-list");
                PressKey(Key.Enter);Shot("ui-notes");
                Check(reading && noteLimit>0,"long journal");
                Mouse(190,110,MouseButton.WheelDown);
                Check(notePage==1,"wheel scroll");
                for(int i=0;i<20;i++)Button(JoyButton.DpadDown);
                Check(notePage==noteLimit,"last journal line");Shot("ui-notes-end");
                PressKey(Key.Escape);Check(!reading && paused,"keyboard back");
                Button(JoyButton.Start);
                visit=previous;
            }
            foreach(string item in WeaponCombat.All.Select(w=>w.Id).Concat(new[]{"rusty-shield","shield","buckler","sunmirror","greatshield","potion","bread","lantern","armor","adventurer","cloak","tunic"})){
                Check(Width(Inventory.Name(item))<=150 && Width("Moving "+Inventory.Name(item))<=189,"item name "+item);
                Check(Wrap(Description(item),189).Count<=2,"description "+item);
            }
            foreach(var find in Visit.Finds()){
                Check(Width(find.Title)<=180 && Wrap(find.Effect,189).Count<=2,"find text "+find.Title);
                Check(Width(find.Effect)+52<=View.Width,"gift line "+find.Title);
            }
            Check(Width("Both hands must be free first")<=189,"conflict notice");
            string token=new string('W',600);
            var split=Wrap(token,234);
            Check(split.All(line=>line.Length>0 && Width(line)<=234) && string.Concat(split)==token,"unbroken word");
            var replies=Enumerable.Range(0,12).Select(i=>new Visit.Reply(i==11?token:"Reply "+i,"")).ToArray();
            DrawSpeech(token,token,replies,11,false);
            Check(moreSpeech && answers.Count==0 && speechBounds.Position.Y>0,"read before choosing");
            Check(frame.SavePng(directory+"/ui-long.png")==Error.Ok,"long speech capture");
            DrawSpeech("Keeper","Choose",replies,11,false);
            Check(moreChoice && answers.Count==ChoiceRows && answers.All(a=>a.index==11 && speechBounds.Encloses(a.rect)),"long selected choice");
            Check(frame.SavePng(directory+"/ui-choice.png")==Error.Ok,"choice capture");
            CheckWealdView(directory);
            GD.Print("PASS measured UI, reader, guide, mouse, keyboard, controller and overflow");
            GD.Print("PASS drawbridge, crossroads, Mossroad and Elderhollow autosave");
        }else{
            Check(visit.Map==Visit.Place.Bridge && visit.CanSave,"prefix endpoint");
            Walk(544,230);Use("Tavern");
            Check(visit.Map==Visit.Place.Inn,"prefix remains playable");
            GD.Print("PASS Chapter One endpoint and backtracking");
        }
        OpenTitle();TitleRows(true);
        Check(rows.Exists(r=>r.Index==4) && rows.Exists(r=>r.Index==7),"manual saves on title");
        PaintTitle();Shot("slots");
        GD.Print("PASS bridge, splash, greeting, wave, walk-up, window pan, hold, return and departure");
        GD.Print("PASS Riverside both ways, Mudbell, Gloamwing, Rootlings, Aldren and separate relic reload");
        GD.Print("PASS Chapter from title through stranger, shops, mill, sluice, map, Vault, Gallery, save and return");
        GetTree().Quit();
    }
}
