using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using V=System.Numerics.Vector2;

// The practice room: one menu to pick a foe, its model, its level and the setup, then fight it.
// QUEST_PRACTICE names a folder for its notes and memory. Story saves are never read or written.
// Use Practice.command to start it. The rules are in Rules/Practice.cs.
public partial class Room
{
    enum Pick { Group, Foe, Model, Level, Timing, Learns, Part, Beaten, Crowd, Blessing, Second, Weapon, Shield, Potions, Fight, Resume, Forget, Quit }
    string practice;
    bool choosing;
    /// <summary>A fight that the menu has stopped. A change to the setup ends it.</summary>
    bool halted;
    PracticeSetup setup=new();
    PracticeMemory lore=new();
    List<BrainFile> models=new();
    readonly List<(string Foe,string Text)> bouts=new();
    int pickRow;
    float hush,settle,fought;
    int wounds;
    string verdict="",modelTrouble="";
    string LoreFile=>Path.Combine(practice,"memory.json");
    string SetupFile=>Path.Combine(practice,"setup.json");

    void OpenPractice(string folder)
    {
        practice=saveRoot=folder;
        Directory.CreateDirectory(folder);
        ReadSettings();
        LoadModels(ProjectSettings.GlobalizePath("res://models"));
        T Old<T>(string file) where T:class
        {
            try{return File.Exists(file)?JsonSerializer.Deserialize<T>(File.ReadAllText(file)):null;}
            catch(Exception ex) when(ex is IOException or JsonException or UnauthorizedAccessException){GD.Print(Path.GetFileName(file)+" cannot be read. It starts fresh.");return null;}
        }
        lore=Old<PracticeMemory>(LoreFile) ?? new();
        if(!Habit.Valid(lore.Habits))lore.Habits=new float[Habit.Count];
        if(!Habit.Valid(lore.VeyronKnows))lore.VeyronKnows=new float[Habit.Count];
        lore.Grudges??=new();lore.Brains??=new();
        setup=Known(PracticeRoom.Fit(Old<PracticeSetup>(SetupFile) ?? new()));
        choosing=true;
        Stage();
        pickRow=Rows().IndexOf(Pick.Fight);
    }
    void LoadModels(string folder)
    {
        models=new();
        if(!Directory.Exists(folder))return;
        foreach(string file in Directory.GetFiles(folder,"*.json",SearchOption.AllDirectories).Order()){
            try{models.Add(BrainFile.Read(File.ReadAllText(file)));}
            catch(Exception ex) when(ex is IOException or InvalidDataException or UnauthorizedAccessException){
                modelTrouble=Path.GetFileName(file)+" does not load";
                GD.PushWarning($"{file}: {ex.Message}");
            }
        }
    }

    // What the menu offers for this foe.
    PracticeFoe Rival=>PracticeRoom.Find(setup.Foe);
    /// <summary>Someone in this fight has a net that chooses its moment.</summary>
    bool Times=>Rival.Net!=null && Array.Exists(visit.Hero.Fight.Foes,f=>Poise.Has(visit.Hero.Fight.KindOf?.Invoke(f) ?? Rival.Net.Name));
    string Moment=>!Times?"":setup.Timing?", picks its moment":", strikes at once";
    BrainFile[] Trained=>Rival.Net is {} net?models.Where(m=>m.Enemy==net.Name && m.Inputs==net.Inputs && m.Outputs==net.Outputs).ToArray():Array.Empty<BrainFile>();
    BrainFile Picked=>Trained.FirstOrDefault(m=>m.Name==setup.Model);
    BrainFile.Level Grade=>Picked?.Levels.FirstOrDefault(l=>l.Name==setup.Level);
    string[] Grades=>new[]{PracticeRoom.Untrained}.Concat(Picked?.Levels.Select(l=>l.Name) ?? new[]{"Full"}).ToArray();
    /// <summary>A file may have gone since the last visit.</summary>
    PracticeSetup Known(PracticeSetup s)
    {
        setup=s;
        if(Picked==null)setup=setup with {Model=PracticeRoom.GameNet};
        if(!Grades.Contains(setup.Level))setup=setup with {Level=Grades[^1]};
        return setup;
    }
    List<Pick> Rows()
    {
        var rows=new List<Pick>{Pick.Group,Pick.Foe,Pick.Model};
        if(Rival.Net!=null)rows.Add(Pick.Level);
        if(Times)rows.Add(Pick.Timing);
        if(Rival.Learns)rows.Add(Pick.Learns);
        if(Rival.Parts.Length>1)rows.Add(Pick.Part);
        if(Rival.Most>0)rows.Add(Pick.Beaten);
        if(Rival.Crowd>1)rows.Add(Pick.Crowd);
        rows.Add(Pick.Blessing);
        if(Array.IndexOf(PracticeRoom.Blessings,setup.Blessing)>=0)rows.Add(Pick.Second);
        rows.AddRange(new[]{Pick.Weapon,Pick.Shield,Pick.Potions,Pick.Fight});
        if(halted)rows.Add(Pick.Resume);
        rows.Add(Pick.Forget);rows.Add(Pick.Quit);
        return rows;
    }
    static T Next<T>(T[] all,T now,int step)=>all[((Math.Max(0,Array.IndexOf(all,now))+step)%all.Length+all.Length)%all.Length];
    /// <summary>Puts the picked fight on the stage. It starts when the menu closes.</summary>
    void Stage()
    {
        visit=PracticeRoom.Start(setup,setup.Level==PracticeRoom.Untrained?null:Grade?.Brain,lore);
        mill=null;halted=false;
        fought=settle=0;wounds=0;
    }
    void Change(Pick row,int step)
    {
        var foes=PracticeRoom.Foes;
        PracticeSetup Meet(PracticeFoe foe)=>PracticeRoom.Against(setup,foe);
        var next=row switch{
            Pick.Group=>Meet(foes.First(f=>f.Group==Next(PracticeRoom.Groups,Rival.Group,step))),
            Pick.Foe=>Meet(Next(foes.Where(f=>f.Group==Rival.Group).ToArray(),Rival,step)),
            Pick.Model when Rival.Net!=null=>setup with {Model=Next(new[]{PracticeRoom.GameNet}.Concat(Trained.Select(m=>m.Name)).ToArray(),setup.Model,step)},
            Pick.Level=>setup with {Level=Next(Grades,setup.Level,step)},
            Pick.Timing=>setup with {Timing=!setup.Timing},
            Pick.Learns=>setup with {Learns=!setup.Learns},
            Pick.Part=>setup with {Part=(setup.Part+step+Rival.Parts.Length)%Rival.Parts.Length},
            Pick.Beaten=>setup with {Beaten=(setup.Beaten+step+Rival.Most+1)%(Rival.Most+1)},
            Pick.Crowd=>setup with {Crowd=(setup.Crowd+step+Rival.Crowd)%Rival.Crowd},
            Pick.Blessing=>setup with {Blessing=Next(new[]{PracticeRoom.StoryGifts,""}.Concat(PracticeRoom.Blessings).ToArray(),setup.Blessing,step)},
            Pick.Second=>setup with {Second=Next(PracticeRoom.Blessings.Where(b=>b!=setup.Blessing).Prepend("").ToArray(),setup.Second,step)},
            Pick.Weapon=>setup with {Weapon=Next(Inventory.Weapons,setup.Weapon,step)},
            Pick.Shield when !Inventory.TwoHanded(setup.Weapon)=>setup with {Shield=Next(PracticeRoom.Shields,setup.Shield,step)},
            Pick.Potions=>setup with {Potions=(setup.Potions+step+PracticeRoom.MostPotions+1)%(PracticeRoom.MostPotions+1)},
            _=>setup
        };
        if(next==setup)return;
        Known(PracticeRoom.Fit(next));
        verdict="";
        Stage();
    }
    void Choose(Pick row)
    {
        switch(row){
            case Pick.Quit:GetTree().Quit();return;
            case Pick.Forget:
                lore=new();verdict="The foes have forgotten you.";
                Keep();Stage();
                return;
            case Pick.Resume:break;
            default:
                Stage();
                try{File.WriteAllText(SetupFile,JsonSerializer.Serialize(setup));}
                catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){GD.PushWarning(ex.Message);}
                break;
        }
        choosing=halted=false;
        attack=talk=false;verdict="";
    }
    void Keep()
    {
        try{File.WriteAllText(LoreFile,JsonSerializer.Serialize(lore));}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){GD.PushWarning(ex.Message);}
    }

    /// <summary>True when the menu, or the key that opens it, has used the input.</summary>
    bool PracticeInput(InputEvent e,Bind hit)
    {
        bool menu=hit==On(Key.Escape) || buttons.Has(Deed.Pack,hit) || buttons.Has(Deed.Map,hit);
        if(!choosing){
            if(!menu)return false;
            // The last blow has landed. The result comes by itself.
            if(settle==0){choosing=halted=true;pickRow=Rows().IndexOf(Pick.Resume);}
            return true;
        }
        if(hush>0)return true;
        var rows=Rows();
        pickRow=Math.Clamp(pickRow,0,rows.Count-1);
        if(menu){if(halted)Choose(Pick.Resume);return true;}
        int down=0,right=0;
        if(e is InputEventKey{Pressed:true} key){
            down=key.Keycode is Key.Down or Key.S?1:key.Keycode is Key.Up or Key.W?-1:0;
            right=key.Keycode is Key.Right or Key.D?1:key.Keycode is Key.Left or Key.A?-1:0;
        }
        if(e is InputEventJoypadButton{Pressed:true} pad){
            down=pad.ButtonIndex==JoyButton.DpadDown?1:pad.ButtonIndex==JoyButton.DpadUp?-1:0;
            right=pad.ButtonIndex==JoyButton.DpadRight?1:pad.ButtonIndex==JoyButton.DpadLeft?-1:0;
        }
        if(e is InputEventJoypadMotion{Axis:JoyAxis.LeftX or JoyAxis.LeftY} stick){
            // One push of the stick is one step.
            if(Math.Abs(stick.AxisValue)<.3f)titleStick=false;
            else if(!titleStick && Math.Abs(stick.AxisValue)>.6f){
                titleStick=true;
                if(stick.Axis==JoyAxis.LeftY)down=Math.Sign(stick.AxisValue);else right=Math.Sign(stick.AxisValue);
            }
        }
        if(e is InputEventMouse mouse){
            var at=Pointer(mouse);
            int line=(at.Y-PickTop+3)/PickStep;
            if(at.X<PickLeft-8 || at.X>PickLeft+PickWide || at.Y<PickTop-3 || line>=rows.Count)return true;
            pickRow=line;
            if(mouse is not InputEventMouseButton{Pressed:true} click || click.ButtonIndex is not (MouseButton.Left or MouseButton.Right))return true;
            if(rows[line]>=Pick.Fight)Choose(rows[line]);
            else Change(rows[line],click.ButtonIndex==MouseButton.Left?1:-1);
            return true;
        }
        if(down!=0)pickRow=(pickRow+down+rows.Count)%rows.Count;
        else if(right!=0){
            var row=rows[pickRow];
            Change(row,right);
            // Rows come and go with the foe. Stay on the same one.
            pickRow=Math.Max(0,Rows().IndexOf(row));
        }
        else if(Button(e,JoyButton.A,Key.Enter) || Button(e,JoyButton.A,Key.E) || Button(e,JoyButton.A,Key.KpEnter)){
            var row=rows[pickRow];
            Choose(row>=Pick.Fight?row:Pick.Fight);
        }
        return true;
    }
    /// <summary>Follows the fight and opens the menu with the result when it is over.</summary>
    void WatchPractice(float dt,float before)
    {
        if(practice==null || choosing)return;
        bool fell=visit.Practice.Fell,won=visit.PracticeWon;
        if(settle==0){
            if(!visit.Locked)fought+=dt;
            if(visit.Hero.Hearts<before-.01f)wounds++;
            if(visit.PracticeLeft(setup.Foe)){Stage();choosing=true;verdict="You walked away.";pickRow=Rows().IndexOf(Pick.Fight);return;}
            if(!fell && !won)return;
        }
        settle+=dt;
        // Let the last blow be seen.
        if(settle<(fell?.9f:1.5f))return;
        PracticeRoom.Finish(visit,setup,lore);
        Keep();
        string result=$"{(fell?"You fell":"You won")} after {fought:F0} s. {wounds} hits on you, {wounds/Math.Max(1,fought)*60:F1} a minute.";
        string against=Rival.Net==null?Rival.Name:$"{Rival.Name}, {setup.Model}, {setup.Level}{Moment}";
        bouts.Insert(0,(setup.Foe,$"{(Rival.Net==null?"":Times?(setup.Timing?"Picks its moment: ":"Strikes at once: "):$"{setup.Model}, {setup.Level}: ")}{(fell?"fell":"won")}, {fought:F0} s, {wounds/Math.Max(1,fought)*60:F1}"));
        string line=$"{DateTime.Now:MMM d HH:mm}. {against}, learns {(setup.Learns?"yes":"no")}, {Rival.Parts[setup.Part]}, {setup.Beaten} beaten, blessings: {(setup.Blessing==""?"none":setup.Blessing)}{(setup.Second==""?"":" and "+setup.Second)}, {setup.Weapon}, {(setup.Shield==""?"no shield":setup.Shield)}, {setup.Potions} potions. {result}";
        try{File.AppendAllText(Path.Combine(practice,"fights.txt"),line+"\n");}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){GD.PushWarning(ex.Message);}
        GD.Print(line);
        Stage();
        verdict=result;choosing=true;hush=.5f;
        pickRow=Rows().IndexOf(Pick.Fight);
    }

    const int PickLeft=View.Left+22,PickTop=View.Top+58,PickStep=15,PickWide=296;
    (string Name,string Value) Show(Pick row)=>row switch{
        Pick.Group=>("Kind",Rival.Group),
        Pick.Foe=>("Enemy",Rival.Name),
        Pick.Model=>("Model",Rival.Net==null?"No net yet: fixed rules":setup.Model),
        Pick.Level=>("Level",setup.Level==PracticeRoom.Untrained?"Untrained: picks at random":setup.Level),
        Pick.Timing=>("When it strikes",setup.Timing?"Picks its moment":"As soon as it can"),
        Pick.Learns=>(Rival.Net==null?"Knows your habits":"Learns from you",setup.Learns?"Yes, and remembers":"No"),
        Pick.Part=>("Start at",Rival.Parts[setup.Part]),
        Pick.Beaten=>("Guardians beaten",$"{setup.Beaten} ({StreetRun.StartHearts+setup.Beaten} hearts)"),
        Pick.Crowd=>("How many",setup.Crowd==0?$"All {Rival.Crowd}":setup.Crowd.ToString()),
        Pick.Blessing=>("Blessing",setup.Blessing==""?"None":setup.Blessing),
        Pick.Second=>("Second blessing",setup.Second==""?"None":setup.Second),
        Pick.Weapon=>("Weapon",Inventory.Name(setup.Weapon)),
        Pick.Shield=>("Shield",Inventory.TwoHanded(setup.Weapon)?"None: both hands are full":setup.Shield==""?"None":Inventory.Name(setup.Shield)),
        Pick.Potions=>("Potions",setup.Potions.ToString()),
        Pick.Fight=>(verdict.StartsWith("You")?"Fight again":"Fight",""),
        Pick.Resume=>("Go on with this fight",""),
        Pick.Forget=>("Make them all forget me",""),
        _=>("Quit","")
    };
    void DrawPractice()
    {
        // The picked fight stands to the right of the menu.
        var stage=frame.Duplicate();
        frame.Fill(Canvas.Ink("0e0b18"));
        frame.BlitRect(stage,new(View.Left+110,View.Top,View.Width-110,View.Height),new(View.Left+110+160,View.Top));
        frame.Wash(Canvas.Ink("0e0b18"),.35f);
        int wide=PickWide+22,right=View.Left+wide;
        Box(View.Left,View.Top,wide,View.Height,"1c1525");
        Box(right,View.Top,1,View.Height,"8a5a35");Box(right+1,View.Top,1,View.Height,"2a1f30");
        Label("Practice room",PickLeft,View.Top+16,"gold");
        if(verdict!="")Label(verdict,PickLeft,View.Top+34);
        var rows=Rows();
        pickRow=Math.Clamp(pickRow,0,rows.Count-1);
        for(int i=0;i<rows.Count;i++){
            int y=PickTop+i*PickStep;
            var (name,value)=Show(rows[i]);
            bool on=i==pickRow;
            if(on){Box(PickLeft-8,y-4,PickWide,PickStep,"48303f");Box(PickLeft-8,y-4,2,PickStep,"ffc671");}
            Label(name,PickLeft,y,rows[i]>=Pick.Fight?"gold":"type");
            if(value=="")continue;
            Label(value,PickLeft+118,y,on?"gold":"type");
            if(on && !(rows[i]==Pick.Model && Rival.Net==null) && !(rows[i]==Pick.Shield && Inventory.TwoHanded(setup.Weapon))){
                Label("<",PickLeft+107,y,"gold");
                Label(">",PickLeft+118+Width(value)+5,y,"gold");
            }
        }
        // What the picked model is, and how strong it was in training.
        int note=View.Bottom-(modelTrouble==""?52:64);
        void Say(string text){foreach(string line in Fold(text,PickWide-14)){Label(line,PickLeft,note);note+=12;}}
        if(modelTrouble!="")Say(modelTrouble);
        if(Rival.Net!=null){
            if(setup.Level==PracticeRoom.Untrained)Say("It has learned nothing. Compare the others with this one.");
            else if(Picked!=null)Say(Picked.About+(Grade?.HitsPerMinute is {} pace?$" {pace:F1} hits a minute in training.":""));
            else if(Times && BrainFile.Stored(Rival.Net.Name)==null)Say("Your habits decide how it strikes. "+(setup.Timing?"A trained net decides when.":"It strikes as soon as it can."));
            else Say(Rival.Net.About);
        }
        Label(keys?"Arrows: change   Enter: fight   Esc: back":$"D-pad: change   A: fight   {ButtonFor(Deed.Pack)}: back",PickLeft,View.Bottom-16,"faint");
        // The last fights with this foe, the newest on top, to compare two models.
        var past=bouts.Where(b=>b.Foe==setup.Foe).Take(5).Select(b=>b.Text).ToArray();
        for(int i=0;i<past.Length;i++){
            int x=right+12,y=View.Bottom-16-(past.Length-1-i)*13;
            string text=past[i];
            Box(x-4,y-2,Width(text)+8,13,"1c1525");
            Label(text,x,y,i==0?"gold":"type");
        }
        if(past.Length>0){
            int y=View.Bottom-16-past.Length*13;
            const string head="Last fights: time, hits on you a minute";
            Box(right+8,y-2,Width(head)+8,13,"1c1525");
            Label(head,right+12,y);
        }
    }
    IEnumerable<string> Fold(string text,int width)
    {
        string line="";
        foreach(string word in text.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            string longer=line==""?word:line+" "+word;
            if(line!="" && Width(longer)>width){yield return line;line=word;}
            else line=longer;
        }
        if(line!="")yield return line;
    }
    /// <summary>During the fight, a small line under the place name says who stands there.</summary>
    void DrawRival()
    {
        string text=Rival.Net==null?Rival.Name:$"{Rival.Name}: {setup.Model}, {setup.Level}{Moment}";
        int x=View.Right-Width(text)-10;
        Box(x-4,View.Top+26,Width(text)+8,14,"1c1525");
        Label(text,x,View.Top+29,"gold");
    }
}
