using Godot;
using System;
using System.IO;

public partial class Room
{
    // Loudness and dead zone in percent. Shake and flashes: 0 off, 1 less, 2 full.
    int volume=100,musicVolume=100,rainVolume=100,effectVolume=100,deadZone=20,shake=2,flashes=2;
    bool fullscreen=true,vibration=true;
    string SettingsFile=>Path.Combine(saveRoot,"settings.cfg");
    void ReadSettings()
    {
        var config=new ConfigFile();
        if(config.Load(SettingsFile)!=Error.Ok){ApplySettings();return;}
        int Number(string name,int usual,int low,int high)=>Math.Clamp(config.GetValue("play",name,usual).AsInt32(),low,high);
        volume=Number("volume",100,0,100);
        musicVolume=Number("music",100,0,100);
        rainVolume=Number("rain",100,0,100);
        effectVolume=Number("effects",100,0,100);
        deadZone=Number("deadZone",20,20,60);
        shake=Number("shake",2,0,2);
        flashes=Number("flashes",2,0,2);
        vibration=config.GetValue("play","vibration",true).AsBool();
        lockOn=config.GetValue("play","lockOn",true).AsBool();
        guardPress=config.GetValue("play","guardPress",false).AsBool();
        if(!buttons.Read(deed=>config.GetValue("buttons",deed.ToString(),"").AsString()))buttons.Reset();
        // Older files hold "fullscreen=false" from the old default, not from a choice, so this key is new.
        fullscreen=!config.GetValue("play","windowed",false).AsBool();
        seenFight=config.GetValue("play","seenFight",false).AsBool();
        ApplySettings();
    }
    bool fitted;
    // Fullscreen fills the width or the height of any screen. A window opens at the largest whole multiple of the picture that the
    // screen can hold, so pixels stay square. Later resizing is the player's.
    void FitWindow()
    {
        var window=GetWindow();
        if(fullscreen){window.Mode=Window.ModeEnum.Fullscreen;fitted=false;return;}
        window.Mode=Window.ModeEnum.Windowed;
        if(fitted)return;
        fitted=true;
        var room=DisplayServer.ScreenGetUsableRect(window.CurrentScreen);
        var border=window.GetSizeWithDecorations()-window.Size;
        var picture=window.ContentScaleSize;
        int scale=Math.Max(1,Math.Min((room.Size.X-border.X)/picture.X,(room.Size.Y-border.Y)/picture.Y));
        window.Size=picture*scale;
        window.Position=room.Position+new Vector2I((room.Size.X-window.Size.X)/2,border.Y+(room.Size.Y-border.Y-window.Size.Y)/2);
    }
    void ApplySettings()
    {
        if(DisplayServer.GetName()!="headless")FitWindow();
        Loudness("Master",volume);
        Loudness("Music",musicVolume);
        Loudness("Rain",rainVolume);
        Loudness("Effects",effectVolume);
    }
    // Each kind of sound has its own bus, and all of them end in Master.
    static void Loudness(string name,int percent)
    {
        int bus=AudioServer.GetBusIndex(name);
        if(bus<0){
            bus=AudioServer.BusCount;
            AudioServer.AddBus(bus);
            AudioServer.SetBusName(bus,name);
        }
        AudioServer.SetBusVolumeDb(bus,Mathf.LinearToDb(Math.Max(.0001f,percent/100f)));
        AudioServer.SetBusMute(bus,percent==0);
    }
    float ShakePart=>shake/2f;
    float FlashPart=>flashes switch{0=>0,1=>.35f,_=>1};

    // The System page: a list on the left, and what it opens on the right.
    static readonly string[] systemRows={"Save","Load","Sound","Screen","Controls","Comfort","Quit to title"};
    const int SaveRow=0,LoadRow=1,ControlsRow=4,QuitRow=6;
    int systemRow,line,column;
    bool inside,resetting;
    // Seconds left to press the new button for a deed.
    float waiting;
    sealed record Setting(string Name,Func<string> Value,Action<int> Change,string Help="",bool Slider=false);
    Setting[] Settings=>systemRow switch{
        2=>new[]{Level("All sound",()=>volume,v=>volume=v),Level("Music",()=>musicVolume,v=>musicVolume=v),
            Level("Rain",()=>rainVolume,v=>rainVolume=v),Level("Effects",()=>effectVolume,v=>effectVolume=v)},
        3=>new Setting[]{new("Display",()=>fullscreen?"Fullscreen":"Windowed",_=>fullscreen=!fullscreen)},
        5=>new Setting[]{
            new("Guard button",()=>guardPress?"Press once":"Hold",_=>{guardPress=!guardPress;guardRaised=false;},"Hold it, or press once to raise and lower."),
            new("Lock on",()=>lockOn?"On":"Off",_=>lockOn=!lockOn,"The guard button turns you to the nearest foe."),
            new("Screen shake",()=>part[shake],by=>shake=Mathf.PosMod(shake+by,3)),
            new("Bright flashes",()=>part[flashes],by=>flashes=Mathf.PosMod(flashes+by,3),"Lightning and other white flashes."),
            new("Vibration",()=>vibration?"On":"Off",_=>vibration=!vibration),
            new("Stick dead zone",()=>deadZone+"%",by=>deadZone=Math.Clamp(deadZone+by*5,20,60),"More, if you walk without touching the stick.",true)},
        _=>Array.Empty<Setting>()
    };
    static readonly string[] part={"Off","Less","Full"};
    static Setting Level(string name,Func<int> get,Action<int> set)=>new(name,()=>get()+"%",by=>set(Math.Clamp(get()+by*5,0,100)),"",true);

    bool LeaveSystem()
    {
        bool open=inside || waiting>0;
        if(waiting>0)waiting=0;else inside=false;
        resetting=false;
        return open;
    }
    void BrowseSystem(int dx,int dy)
    {
        resetting=false;
        if(!inside){
            if(dy!=0)systemRow=(systemRow+dy+systemRows.Length)%systemRows.Length;
            else if(dx>0)EnterSystem();
            return;
        }
        if(systemRow is SaveRow or LoadRow)slot=(slot+dy+4)%4;
        else if(systemRow==ControlsRow){
            line=(line+dy+Buttons.Deeds.Length)%Buttons.Deeds.Length;
            // Walking has no pad button. The left stick does it.
            int first=Buttons.Deeds[line]>=Deed.WalkUp?Buttons.PadPlaces:0;
            column=Math.Clamp(column+dx,first,Buttons.Places-1);
        }else if(Settings is {Length:>0} rows){
            line=(line+dy+rows.Length)%rows.Length;
            if(dx!=0)Change(rows[line],dx);
        }
    }
    void EnterSystem(){inside=true;line=0;column=keys?Buttons.PadPlaces:0;notice="";}
    void Change(Setting setting,int by){setting.Change(by);ApplySettings();SaveSettings();}
    void PressSystem()
    {
        notice="";
        if(!inside){EnterSystem();return;}
        switch(systemRow){
            case SaveRow:StateAction(Operation.Save);break;
            case LoadRow:
                StateAction(Operation.Load);
                if(notice.StartsWith("Loaded"))Pause(false);
                break;
            case ControlsRow:waiting=WaitSeconds;resetting=false;break;
            case QuitRow:QuitToTitle();break;
            default:if(!Settings[line].Slider)Change(Settings[line],1);break;
        }
    }
    void SecondSystem()
    {
        if(!inside || systemRow!=ControlsRow)return;
        notice="";
        if(!resetting){resetting=true;return;}
        resetting=false;
        buttons.Reset();
        SaveSettings();
    }
    const float WaitSeconds=5;
    /// <summary>The next button of the right device becomes the new one. Escape always cancels.</summary>
    void Listen(InputEvent e,Bind hit)
    {
        if(e is InputEventKey{Pressed:true,Keycode:Key.Escape}){waiting=0;return;}
        if(hit.Empty || hit.OnPad!=column<Buttons.PadPlaces || hit==Pad(JoyButton.Guide))return;
        waiting=0;
        var spare=buttons.Set(Buttons.Deeds[line],column,hit);
        SaveSettings();
        if(spare is Deed deed)notice=$"{Named(hit)} is the only button for: {DeedName(deed)}";
    }
    protected override void QuickSave()
    {
        SelectPage(Page.System);
        if(systemRow!=SaveRow || slot!=3)confirm=Operation.None;
        LeaveSystem();
        systemRow=SaveRow;inside=true;slot=3;
        StateAction(Operation.Save);
    }
    void QuitToTitle()
    {
        paused=closing=inside=false;openness=0;
        MenuVisibility(false);
        // A playtest has no title of its own.
        if(playtest!=null){GetTree().Quit();return;}
        Checkpoint(2);
        music?.Stop();
        lastCredits=lastBlessing=false;
        OpenTitle();
    }
    void SaveSettings()
    {
        var config=new ConfigFile();
        config.SetValue("play","volume",volume);
        config.SetValue("play","music",musicVolume);
        config.SetValue("play","rain",rainVolume);
        config.SetValue("play","effects",effectVolume);
        config.SetValue("play","shake",shake);
        config.SetValue("play","flashes",flashes);
        config.SetValue("play","vibration",vibration);
        config.SetValue("play","lockOn",lockOn);
        config.SetValue("play","guardPress",guardPress);
        foreach(Deed deed in Buttons.Deeds)config.SetValue("buttons",deed.ToString(),buttons.Write(deed));
        config.SetValue("play","windowed",!fullscreen);
        config.SetValue("play","deadZone",deadZone);
        config.SetValue("play","seenFight",seenFight);
        notice=config.Save(SettingsFile)==Error.Ok?"":"Could not save settings";
    }
    static Rect2I SystemRect(int i)=>new(44,60+i*21,110,19);
    static Rect2I SettingRect(int i)=>new(168,60+i*21,266,19);
    static Rect2I SlotRect(int i)=>new(168,60+i*37,266,34);
    const int DeedRows=9;
    static readonly int[] buttonColumns={156,222,288,362};
    int FirstDeed=>WindowStart(line,Buttons.Deeds.Length,DeedRows);
    static Rect2I DeedRect(int row)=>new(44,75+row*15,386,15);
    static string DeedName(Deed deed)=>deed switch{
        Deed.Act=>"Act, talk, open",Deed.Sword=>"Sword",Deed.Special=>"Special move",Deed.QuickUp=>"Quick weapon 1",Deed.QuickRight=>"Quick weapon 2",
        Deed.QuickDown=>"Quick weapon 3",Deed.QuickLeft=>"Quick weapon 4",Deed.LastWeapon=>"Weapon before",Deed.NextWeapon=>"Weapon after",
        Deed.WalkUp=>"Walk up",Deed.WalkLeft=>"Walk left",Deed.WalkDown=>"Walk down",Deed.WalkRight=>"Walk right",_=>deed.ToString()
    };
    void ClickSystem(Vector2I p)
    {
        if(inside && systemRow==ControlsRow){
            for(int i=0;i<DeedRows;i++)if(DeedRect(i).HasPoint(p)){
                line=FirstDeed+i;
                column=Array.FindLastIndex(buttonColumns,x=>p.X>=x-4);
                BrowseSystem(0,0);
                if(p.X>=buttonColumns[0]-4)PressSystem();
                return;
            }
            return;
        }
        for(int i=0;i<systemRows.Length;i++)if(SystemRect(i).HasPoint(p)){
            LeaveSystem();
            confirm=Operation.None;
            systemRow=i;
            EnterSystem();
            return;
        }
        if(systemRow is SaveRow or LoadRow){
            for(int i=0;i<4;i++)if(SlotRect(i).HasPoint(p)){
                if(slot!=i)confirm=Operation.None;
                inside=true;slot=i;
                PressSystem();
                return;
            }
        }else for(int i=0;i<Settings.Length;i++)if(SettingRect(i).HasPoint(p)){
            inside=true;line=i;
            if(p.X>=340)Change(Settings[i],p.X<389?-1:1);
            return;
        }
    }
    void DrawSystem()
    {
        if(inside && systemRow==ControlsRow){DrawControls();return;}
        Rim(new(40,56,118,155),"805036","241b21");
        for(int i=0;i<systemRows.Length;i++){
            bool on=i==systemRow;
            if(on)Rim(SystemRect(i),inside?"8f6240":"e9ab60","54332b");
            TextAt(52,63+i*21,systemRows[i],11,on?"ffdb99":"f5e4bf");
        }
        Rim(new(164,56,274,155),"805036","241b21");
        if(systemRow is SaveRow or LoadRow)DrawSaveSlots();
        else if(systemRow is ControlsRow or QuitRow){
            int y=66;
            string words=systemRow==ControlsRow?"See and change every button, for a controller and for the keyboard and mouse.":
                visit.CanSave?"Go back to the title. The game saves first.":"Go back to the title. You are in the middle of a scene, so the game goes back to the last autosave.";
            foreach(var text in Wrap(words,250)){TextAt(176,y,text);y+=13;}
        }else{
            var rows=Settings;
            for(int i=0;i<rows.Length;i++){
                bool on=inside && i==line;
                int y=63+i*21;
                if(on)Rim(SettingRect(i),"e9ab60","54332b");
                TextAt(176,y,rows[i].Name,11,on?"ffdb99":"f5e4bf");
                string value=rows[i].Value();
                TextAt(390-Width(value)/2,y,value,11,"ffdb99");
                for(int j=0;j<4;j++){Ink(new(350-j,y+3+j,1,7-2*j),"d49b5c");Ink(new(428+j-3,y+3+j,1,7-2*j),"d49b5c");}
            }
            if(inside && rows[line].Help!=""){Ink(new(172,190,258,1),"71513f");TextAt(174,193,rows[line].Help);}
        }
        if(notice!="" && confirm==Operation.None){TextAt(54,225,notice);return;}
        if(!inside)Hint(("A","Enter","Open"),("Y","F5","Quicksave"),("B","Backspace","Close"));
        else if(confirm!=Operation.None)Hint(("A","Enter",confirm==Operation.Save?"Save over it":"Load it"),("B","Backspace","Cancel"));
        else if(systemRow is SaveRow or LoadRow)Hint(("A","Enter",systemRows[systemRow]),("B","Backspace","Back"));
        else if(systemRow==QuitRow)Hint(("A","Enter","Quit to title"),("B","Backspace","Back"));
        else{
            string side=keys?"Arrows":"D-pad";
            Hint((side,side,"Choose and change"),("B","Backspace","Back"));
        }
    }
    void DrawSaveSlots()
    {
        for(int i=0;i<4;i++){
            var r=SlotRect(i);
            bool on=inside && i==slot;
            Rim(r,on?"ffd07a":"674233",on?"54332b":"2d2024");
            TextAt(177,r.Position.Y+4,Slots[i],11,on?"ffdb99":"f5e4bf");
            TextAt(177,r.Position.Y+17,on && confirm!=Operation.None?confirm==Operation.Save?"Save over this one?":"Leave this journey and load?":slotDates[i]??"Empty",11,"bfc8d2");
            if(savedGear[i]==null || on && confirm!=Operation.None)continue;
            for(int item=0;item<3;item++)if(savedGear[i].Item(Inventory.WeaponSlot+item) is {Length:>0} id)
                ItemIcons.Draw(board,id,350+item*28,r.Position.Y+17);
        }
    }
    void DrawControls()
    {
        Rim(new(40,56,398,155),"805036","241b21");
        TextAt(50,59,"CONTROLS",11,"ffda79");
        TextAt(buttonColumns[0],59,"CONTROLLER",11,"ffda79");
        TextAt(buttonColumns[2],59,"KEYBOARD AND MOUSE",11,"ffda79");
        Ink(new(48,72,382,1),"71513f");
        int first=FirstDeed;
        for(int i=0;i<DeedRows;i++){
            Deed deed=Buttons.Deeds[first+i];
            var r=DeedRect(i);
            int y=r.Position.Y+2;
            bool on=first+i==line;
            if(on)Ink(r,"54332b");
            TextAt(50,y-1,DeedName(deed),11,on?"ffdb99":"f5e4bf");
            for(int place=0;place<Buttons.Places;place++){
                int x=buttonColumns[place];
                if(deed>=Deed.WalkUp && place<Buttons.PadPlaces){if(place==0)TextAt(x,y-1,"Left stick");continue;}
                bool chosen=on && place==column;
                string name=chosen && waiting>0?"?":Named(buttons[deed,place]);
                if(chosen)Ink(new(x-3,r.Position.Y,(name==""?13:CapWidth(name))+6,15),clock%1<.5f || waiting<=0?"fff0b8":"b98a52");
                if(name!="")Cap(name,x,y);
                else{Ink(new(x,y,13,12),"1a1218");Ink(new(x+4,y+6,5,1),"6d5a58");}
            }
        }
        ScrollMark(433,75,DeedRows*15,first,Buttons.Deeds.Length,DeedRows);
        if(waiting>0)TextAt(54,225,$"Press the new {(column<Buttons.PadPlaces?"controller button":"key or mouse button")} for: {DeedName(Buttons.Deeds[line])}   {(int)Math.Ceiling(waiting)}");
        else if(resetting)Hint(("X","X","Yes, reset every button"),("B","Backspace","Back"));
        else if(notice!="")TextAt(54,225,notice);
        else Hint(("A","Enter","Change"),("X","X","Reset all"),("B","Backspace","Back"));
    }
}
