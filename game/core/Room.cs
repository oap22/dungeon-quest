using System.Linq;
using Godot;
using System;
using System.Collections.Generic;
using V = System.Numerics.Vector2;

[Ready]
public partial class Room : SatchelScreen
{
    // Story proofs of later chapters.
    partial void CheckThirdPeers(string directory);
    readonly Shelf art=new();
    Visit visit = new();
    ImageTexture screen;
    int cx,cy;
    float clock,morningClock;
    // The traveller's eight directions, standing and running. Read when somebody first needs them.
    Image[] idle=>idles??=Array.ConvertAll(Visit.Directions,d=>art["idle-"+d]);
    Image[] jog=>jogs??=Array.ConvertAll(Visit.Directions,d=>art["run-"+d]);
    Image[] idles,jogs;
    bool talk, stickHeld, attack;
    public override void _Notification(int what)
    {
        if(what==NotificationApplicationFocusOut){pulled.Clear();attack=guardRaised=false;}
    }
    bool Horizontal=>visit.InShop && visit.Map!=Visit.Place.Store && visit.Options.Length==2;
    int select;
    public override void _Ready()
    {
        StockArt();
        MeasureFont();
        screen=ShowFrame();
        var proof=OS.GetEnvironment("QUEST_CHAPTER_TEST");
        saveRoot=OS.GetEnvironment("QUEST_SAVES") is {Length:>0} apart?apart:ProjectSettings.GlobalizePath("user://");
        if(OS.GetEnvironment("QUEST_LOOK") is {Length:>0} look){
            try{Look(look);Canvas.Files.Finish();}catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);Canvas.Files.Finish();}
            return;
        }
        if(OS.GetEnvironment("QUEST_BENCH") is {Length:>0} bench){
            WarmUp.Start();
            try{Bench(bench);}catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);}
            return;
        }
        if(OS.GetEnvironment("QUEST_TRIAL_TEST") is {Length:>0} tried){
            try{foreach(string one in tried.Split(' '))CheckTrial(one);GetTree().Quit();}catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);}
            return;
        }
        var restart=OS.GetEnvironment("QUEST_RESTART_TEST");
        if(restart!="" || proof!="" || OS.GetEnvironment("QUEST_TITLE_TEST")=="yes"){
            saveRoot=System.IO.Directory.CreateTempSubdirectory("chapter-test-").FullName;
            try{
                OpenTitle();
                if(restart!="")CheckRestart(restart);
                else if(OS.GetEnvironment("QUEST_PROOF_SHARE")=="help"){
                    if(HelpStory(proof))GetTree().Quit();
                    else GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
                }
                else if(proof!="")CheckChapter(proof);else CheckTitle();
                Canvas.Files.Finish();
            }catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);Canvas.Files.Finish();}
            return;
        }
        WarmUp.Start();
        if(OS.GetEnvironment("QUEST_PLAYTEST") is {Length:>0} folder){OpenPlaytest(folder);return;}
        if(OS.GetEnvironment("QUEST_PRACTICE") is {Length:>0} ring){OpenPractice(ring);return;}
        ReadSettings();
        // LastFight.command starts here. It keeps no saves.
        if(int.TryParse(OS.GetEnvironment("QUEST_DEPTH"),out int depth)){Rehearse(depth);if(rehearsal)return;}
        // TryWeapon.command starts here. It keeps no saves.
        if(OS.GetEnvironment("QUEST_WEAPON") is {Length:>0} weapon){OpenTrial(weapon);return;}
        OpenTitle();
    }
    // What the tools set when nobody plays.
    static readonly string[] tests={"QUEST_LOOK","QUEST_CHAPTER_TEST","QUEST_RESTART_TEST","QUEST_TITLE_TEST","QUEST_TRIAL_TEST"};
    /// <summary>One part of the story without a save.</summary>
    bool rehearsal;
    partial void Rehearse(int depth);
    /// <summary>Read the art of the first town on other threads. The title only needs one picture of it.</summary>
    void StockArt()
    {
        string root=ProjectSettings.GlobalizePath("res://chapters/01/art/chapter/"),town=ProjectSettings.GlobalizePath("res://art/");
        void Read(string key,string file)=>art.Later(()=>Load(key,file),key);
        void Leaves(string id,Rect2I crop)
        {
            var steps=crowns[id]=new(()=>PrepareLeaves(id,crop));
            art.Later(()=>_=steps.Value);
        }
        foreach(var key in "willowbrook keeper hall counter tables hood seats beer fire wave floor snug meadow panel cameo exit back trim light feast casks west east shade yard".Split())
            Read(key,root+key+".png");
        foreach(var key in terrain)Read(key,root+key+".png");
        art.Later(()=>{
            var im=Picture(root+"mantle.png");
            im.Resize(58*24,65*5,Image.Interpolation.Nearest);
            Canvas.Read(im);
            art["mantle"]=im;
        },"mantle");
        foreach(var id in "01 02 03 04 05 06 07 08 09 12 13 14 15 16 tree elm bush".Split())Read(id,town+"town/"+id+".png");
        foreach(var d in Visit.Directions){Read("run-"+d,town+"run-"+d+".png");Read("idle-"+d,town+"idle-"+d+".png");}
        Leaves("tree",new(0,0,64,80));
        Leaves("elm",new(0,0,64,80));
        Leaves("west",new(0,0,200,190));
        Leaves("east",new(260,0,220,190));
        art.Later(PreparePortraits,"10 11 17 facekeeper face03 facehood face02 face04 face09 face14 face08 face05 face06 face07 face11 face12 face13 face15 face16 face17 faceidle-s".Split());
        art.Start(Array.TrueForAll(tests,name=>OS.GetEnvironment(name)==""));
    }
    // Drawing works on plain numbers, so the thread that loads a picture also unpacks it.
    void Load(string key,string file)
    {
        var im=Picture(file);
        Canvas.Read(im);
        art[key]=im;
    }
    static Image Picture(string file)
    {
        var im=Image.LoadFromFile(file);
        if(im==null || im.IsEmpty()) throw new Exception(file);
        im.Convert(Image.Format.Rgba8);
        return im;
    }
    public override void _Input(InputEvent e)
    {
        MenuTouched(e);
        WatchDevice(e);
        var hit=Fresh(e);
        if(practice!=null && PracticeInput(e,hit))return;
        if(hit.Empty && e is InputEventJoypadMotion{Axis:JoyAxis.TriggerLeft or JoyAxis.TriggerRight})return;
        if(titleActive){TitleInput(e);return;}
        if(waiting>0){Listen(e,hit);return;}
        bool Hit(Deed deed)=>buttons.Has(deed,hit);
        // Escape always works, so nobody can lose the way out.
        bool escape=hit==On(Key.Escape);
        if(paused && escape && BackExtra())return;
        if(escape || Hit(Deed.Pack)){
            if(!visit.Transitioning)Pause(!paused || closing);
            return;
        }
        if(Hit(Deed.Map) && !visit.Memory && !visit.Transitioning && !closing){
            if(paused && page==Page.Map){Pause(false);return;}
            if(!paused)Pause(true);
            SelectPage(Page.Map);
            return;
        }
        if(paused){if(!closing)MenuInput(e);return;}
        if(visit.Line!="" && e is InputEventMouseButton{Pressed:true} mouse){DialogueMouse(mouse);return;}
        if(visit.ChartReveal>0 && Hit(Deed.Act)){
            Pause(true);SelectPage(Page.Map);return;
        }
        if(!visit.Locked && (visit.Hero.Fight!=null || visit.Map==Visit.Place.Country && visit.Hero.CanLight(visit.Gear)) && Hit(Deed.Special)){
            visit.Hero.Special(visit.Gear);return;
        }
        if(visit.Memory && Hit(Deed.Map)){visit=visit.Waking;mill=null;return;}
        if(visit.Locked){
            // In a talk, the directions choose an answer. Enter, Space and A always go on.
            bool Way(Deed walk,JoyButton pad,Key arrow)=>Hit(walk) || Button(e,pad,arrow);
            if(Horizontal?Way(Deed.WalkLeft,JoyButton.DpadLeft,Key.Left):Way(Deed.WalkUp,JoyButton.DpadUp,Key.Up))select=-1;
            else if(Horizontal?Way(Deed.WalkRight,JoyButton.DpadRight,Key.Right):Way(Deed.WalkDown,JoyButton.DpadDown,Key.Down))select=1;
            else if(Hit(Deed.Act) || Button(e,JoyButton.A,Key.Enter) || hit==On(Key.Space))talk=true;
            return;
        }
        if(Hit(Deed.Heal)){visit.Drink();return;}
        if(Hit(Deed.Guard))guardRaised=!guardRaised;
        if(visit.Hero.SwingTime<=0){
            if(Hit(Deed.LastWeapon))Drawn(visit.Gear.CycleWeapon(-1));
            if(Hit(Deed.NextWeapon))Drawn(visit.Gear.CycleWeapon(1));
            for(int i=0;i<Inventory.QuickCount;i++)if(Hit(Deed.QuickUp+i))Drawn(visit.Gear.DrawQuick(i));
        }
        if(Hit(Deed.Sword))attack=true;
        else if(Hit(Deed.Act))talk=true;
    }
    public override void _Process(double delta)
    {
        if(titleActive){AdvanceTitle((float)delta);Weather((float)delta);return;}
        if(choosing){
            clock+=(float)delta;hush=Math.Max(0,hush-(float)delta);
            Render();DrawPractice();
            screen.Update(frame.Image);
            return;
        }
        if(paused){
            AnimateMenu((float)delta);
            waiting=Math.Max(0,waiting-(float)delta);
            DrawPaused();
            return;
        }
        ReadPads();
        int Walk(Deed deed)=>Held(deed)?1:0;
        V move=new(Walk(Deed.WalkRight)-Walk(Deed.WalkLeft),Walk(Deed.WalkDown)-Walk(Deed.WalkUp));
        if(move==V.Zero && pads.Count>0) move=new(Input.GetJoyAxis(pads[0],JoyAxis.LeftX),Input.GetJoyAxis(pads[0],JoyAxis.LeftY));
        if(move.Length()<deadZone/100f)move=V.Zero;
        float dt=Math.Min(.05f,(float)delta);
        if(pads.Count>0){
            float axis=Input.GetJoyAxis(pads[0],Horizontal?JoyAxis.LeftX:JoyAxis.LeftY);
            if(!stickHeld && Math.Abs(axis)>.6f){select=Math.Sign(axis);stickHeld=true;}
            if(Math.Abs(axis)<.35f)stickHeld=false;
        }
        V aim=pads.Count==0?V.Zero:new(Input.GetJoyAxis(pads[0],JoyAxis.RightX),Input.GetJoyAxis(pads[0],JoyAxis.RightY));
        visit.Hero.SpecialHeld=Held(Deed.Special);
        PageDialogue();
        float hearts=visit.Hero.Hearts;
        StepPlayer(dt,move,aim);
        WatchBout(dt,hearts);WatchPractice(dt,hearts);
        WatchTrial(dt);
        if(CloseStory())return;
        select=0;talk=false;
        clock+=dt;
        morningClock=visit.Progress.Farewell==5?morningClock+dt:0;
        if(playtest==null && practice==null && !rehearsal)Checkpoint(dt);
        Score();Weather(dt);Knocking();
        Render();
        if(practice!=null)DrawRival();
        screen.Update(frame.Image);
    }
    void StepPlayer(float dt,V move,V aim)
    {
        float before=visit.Hero.Hearts;
        // The first time, the fight has to be lived through.
        if(visit.Vision is {Phase:<FirstFight.Move.Title} && !seenFight)talk=false;
        visit.Hero.LockOn=lockOn;
        visit.Step(dt,move,talk,select,attack,WantsGuard,aim);
        if(visit.Map is Visit.Place.Riverside or Visit.Place.Mill or Visit.Place.Dark && visit.Hero.Hearts<before){
            if(vibration && pads.Count>0)Input.StartJoyVibration(pads[0],.22f,.35f,.11f);
        }
        var next=visit.FollowMemory(dt);
        if(next!=visit){visit=next;mill=null;}
        attack=false;
        AgeDark(dt);
        HearBlades();
        AgeBelow(dt);
    }
    void DrawEquipped(int x,int y)
    {
        stage=(x,y);
        WakeWeapon();
        // Pose also puts on the clothes that Raise wears.
        var figure=outfit.Stance(visit.Hero,visit.Gear,idle,jog,clock);
        // A traveller who stands still holds the find up in both hands. A step or a swing ends the pose.
        if(visit.Rewards.Find(gift=>gift.Raised) is {} find && !visit.Hero.Moving && visit.Hero.SwingTime<=0 && !visit.Hero.Braced(visit.Gear))
            figure=outfit.Raise(idle,(int)(clock*12)%48,Math.Clamp(find.Age*4,0,1));
        DrawRewards(x,y,false);
        DawnLight(x,y);
        ArmsGround();
        Traveller(figure,x,y);
        Landing(x,y);
        ThornFlight(x,y);
        DrawRewards(x,y,true);
        DrawNearer();
    }
    // Everyone stands in the same light, with a dark contact point at the feet.
    void Figure(Image sheet,Rect2I cell,int x,int y,bool seated=false,int foot=47)
    {
        var at=new Vector2I(x-cell.Size.X/2,y-foot);
        if(!seated){
            frame.Cast(sheet,cell,at,foot,solid:foot==47?128:250); // The light of a swing casts no shadow.
            frame.Contact(x,y,9,3,.5f);
        }
        frame.BlendRect(sheet,cell,at);
    }
    // The traveller, from the picture that Outfit composed.
    void Figure(Outfit.Look look,int x,int y)
    {
        var at=new Vector2I(x-Outfit.Width/2,y-Outfit.Foot)+look.At;
        // The light of a swing casts no shadow.
        frame.Cast(look.Sheet,look.Crop,at,Outfit.Foot-look.At.Y,Outfit.Foot,solid:250);
        frame.Contact(x,y,9,3,.5f);
        frame.BlendRect(look.Sheet,look.Crop,at);
    }
    void Stamp(string key,int x=0,int y=0,Rect2I? crop=null)
    {
        var a=art[key];
        frame.BlendRect(a,crop??new Rect2I(Vector2I.Zero,a.GetSize()),new(x-cx,y-cy));
    }
    void Actor(string key,int x,int y,int row=0,int col=-1,bool sitting=false)
    {
        if(col<0)col=(int)(clock*3+x)%12;
        Figure(art[key],new(col*48,row*54,48,sitting?35:54),x-cx,y-cy,sitting);
    }
    // The hooded man at the window of the inn.
    void Mage()
    {
        int x=600,y=103,top=y-56;
        var cell=new Rect2I((int)(clock*14)%24*58,0,58,65);
        if(visit.Target=="Stranger")Outline("mantle",x-29,top,cell);
        Stamp("mantle",x-29,top,cell);
    }
    // Interface rows were placed on the old stage. Keep them on the window edge.
    static int Head(int y)=>y+View.Top;
    static int Foot(int y)=>y+View.Bottom-270;
    /// <param name="pause">Frames in which nothing could change the world behind an open menu. See PausedView.cs.</param>
    void Render(int pause=0)
    {
        if(!WorldKept(pause)){
            BossShown=false;
            cx=(int)Math.Round(visit.Camera.X); cy=(int)Math.Round(visit.Camera.Y);
            // The guest room and the dreams cover the whole window.
            if(!visit.Upstairs && !visit.Dreaming && !visit.WalkingDream)DrawWorld();
            if(visit.Credits)DrawCredits();
            if(visit.Upstairs)DrawBedroom();
            if(visit.Dreaming)DrawDream();
            if(visit.WalkingDream)DrawWalk();
            if(visit.Unfolded)DrawParchment();
            KeepWorld(pause);
        }
        if(paused)DrawMenu();
        else if(!choosing){QuickCross();InteractionPrompt();Dialogue();}
        if(visit.Darkness>0){
            frame.Wash(Colors.Black,visit.Darkness);
        }
        DrawDayCard();
        FarewellShade();
        Neighbours();
    }
    void DrawWorld()
    {
        if(visit.Map==Visit.Place.Mill){
            cx=cy=0;
            (mill??=new Mill(visit,DrawBattle)).Render(frame);
            Jolt();
            if(visit.Mill.Room>=0)DrawHealth();
            if(visit.ChartReveal>0){
                int x=visit.Mill.X,y=visit.Mill.Y-63;
                Box(x-13,y-10,26,20,"482536");Box(x-12,y-9,24,18,"ffdb91");
                Stroke(x-8,y+4,x+7,y-5,2,"765034");
                Box(x+5,y-6,4,4,"ae4134");
                Prompt("View map",Foot(249));
            }
        }
        else if(visit.Map==Visit.Place.Riverside)DrawRiver();
        else if(visit.Map==Visit.Place.Country)DrawCountry();
        else if(visit.Counter!="")Counter();
        else if(visit.Map==Visit.Place.Inn)Interior();
        else if(visit.Under)DrawBelow();
        else if(visit.Map==Visit.Place.Dark)DrawDark();
        else if(visit.Map==Visit.Place.Road)DrawRoad();
        else Outdoors(visit.Map==Visit.Place.Bridge);
        if(visit.Hero.Fight!=null && visit.Vision==null){
            DrawGifts();
            // The weapon's light is placed on the screen, not on the map.
            int ox=cx,oy=cy;
            cx=cy=0;
            DrawSignature();
            ArmsLight();
            cx=ox;cy=oy;
        }
        if(visit.Map==Visit.Place.Country && visit.Progress.Area=="keep/14"){
            int x=134,y=137;
            Oval(x,y,21,7,"251d28");Box(x-13,y-19,26,19,"764234");
            Box(x-9,y-22,18,12,"4f5262");Box(x-19,y-27,38,8,"313142");
            Box(x-20,y-29,40,3,"ded8c8");Box(x-11,y-31,19,3,"f27837");
        }
        DrawMark();
        DrawNight();
        if(visit.Memory){
            if(visit.EchoWarning)Ring(visit.EchoMark,42,"ff795c");
            string leave=ButtonFor(Deed.Map)+"   Leave memory";
            Box(View.Left+10,Foot(244),Width(leave)+16,17,"8a5a35");
            Box(View.Left+11,Foot(245),Width(leave)+14,15,"2a1f30");
            Label(leave,View.Left+18,Foot(249),"gold");
        }
    }
    void StockInn(string dawn)
    {
        Stock("shops/tavern"+dawn);Stock("shops/tavern-front"+dawn);
    }
    void Interior()
    {
        string dawn=visit.Progress.Blessed?"-dawn":"";
        StockInn(dawn);
        frame.Show(art["shops/tavern"+dawn],cx+216,cy);
        // Furniture that hides people is painted again over them.
        void Over(int x,int y,int width,int height)=>Stamp("shops/tavern-front"+dawn,x,y,new(x+216,y-50,width,height));
        DrawStairwell();
        for(int i=0;i<2;i++){
            int x=i==0?46:-170;
            Stamp("fire",x,50,new(((int)(clock*12)+i*5)%12*40,0,40,32));
            float pulse=.09f+.04f*MathF.Sin(clock*7+i*2)*MathF.Sin(clock*3.1f+i);
            frame.Glow(x+20-cx,96-cy,96,44,new("ff9a48"),pulse);
        }
        Person("Bram","02",240,94);
        Actor("01",179,94);
        if(visit.Scene==Visit.Beat.Wave)
        {
            int lift=(int)MathF.Round(10*MathF.Sin(MathF.PI*Math.Clamp((visit.Time-.1f)/.95f,0,1)));
            Stamp("wave",240,55,new(lift*26,0,26,24));
        }
        Over(130,50,200,80);
        // Guests face the bar, leaving Bram's sightline clear.
        Actor("06",185,130,6,-1,true);
        Actor("03",277,130,6,-1,true);
        int[] xs={40,91,141,362,405,447};
        string[] ids={"04","07","13","14","15","01"};
        for(int i=0;i<6;i++){
            int dir=(i%3) switch {0=>3,1=>0,_=>9};
            int talkBeat=(int)(clock*2+i)%9;
            if(i%3==1)dir=talkBeat<4?9:3;
            Actor(ids[i],xs[i],(i<3?193:200)-(talkBeat==0?1:0),dir,-1,true);
        }
        if(visit.GuestInBooth)Mage();
        if(visit.Progress.Farewell==5){Actor("hood",600,102);Diamond(600-cx,105-cy,"fbe393");}
        Over(560,57,90,73);
        Over(10,160,470,90);
        for(int i=0;i<6;i++){
            int lift=(int)(Math.Max(0,Math.Sin(clock*1.6+i*2)-.45)*33);
            int side=i%3==2?-1:1;
            Stamp("beer",xs[i]+side*(12-lift/3)-5,(i<3?173:180)-lift);
        }
        Actor("16",77,238,6,-1,true);
        Actor("07",124,238,6,-1,true);
        Actor("04",386,245,6,-1,true);
        Actor("15",431,245,6,-1,true);
        if(visit.SheIsHome)Person(Visit.OldWoman,"14",(int)Visit.HerSeat.X,(int)Visit.HerSeat.Y);
        // Server carries ale from the counter, sets it down, then walks back.
        float t=visit.ServiceTime;
        float d=Math.Clamp(t/2,0,1)-Math.Clamp((t-3)/2,0,1);
        int sy=visit.ServerY;
        bool walking=t<2 || (t>=3 && t<5);
        int stride=(int)((t<3?d:1-d)*94*24/20)%24;
        Actor("12",324,sy,walking?(t<2?1:7)+stride/12:3,walking?stride%12:-1);
        if(t<2.5f || t>5.7f){
            float reach=Math.Clamp((t-2)*2,0,1);
            if(t>5)reach=0;
            Stamp("beer",329+(int)(reach*13),sy-31);
        }
        if(t>=2.5f && t<5.7f)Stamp("beer",342,200);
        Hero();
    }
}
