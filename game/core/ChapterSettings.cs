using Godot;
using System;
using System.IO;

public partial class Room
{
    int volume=100,deadZone=20;
    bool fullscreen=true;
    string SettingsFile=>Path.Combine(saveRoot,"settings.cfg");
    void ReadSettings()
    {
        var config=new ConfigFile();
        if(config.Load(SettingsFile)!=Error.Ok){ApplySettings();return;}
        volume=Math.Clamp(config.GetValue("play","volume",100).AsInt32(),0,100);
        deadZone=Math.Clamp(config.GetValue("play","deadZone",20).AsInt32(),20,60);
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
        AudioServer.SetBusVolumeDb(0,Mathf.LinearToDb(Math.Max(.0001f,volume/100f)));
        AudioServer.SetBusMute(0,volume==0);
    }
    void ChangeSetting(int delta)
    {
        switch(setting){
            case 0: fullscreen=!fullscreen;break;
            case 1: volume=Math.Clamp(volume+delta*5,0,100);break;
            case 2: deadZone=Math.Clamp(deadZone+delta*5,20,60);break;
            default:return;
        }
        ApplySettings();
        SaveSettings();
    }
    void SaveSettings()
    {
        var config=new ConfigFile();
        config.SetValue("play","volume",volume);
        config.SetValue("play","windowed",!fullscreen);
        config.SetValue("play","deadZone",deadZone);
        config.SetValue("play","seenFight",seenFight);
        notice=config.Save(SettingsFile)==Error.Ok?"":"Could not save settings";
    }
    static Rect2I SettingRect(int index)=>new(82,66+index*33,316,27);
    void DrawSettings()
    {
        Rim(new(40,56,400,155),"805036","241b21");
        if(guide){
            string[] actions={"Walk","Interact / Confirm","Attack","Guard / Special","Aim","Potion","Cycle weapon","Move / Equip in bag","Change tab","Back","Pause / Resume"};
            string[] pad={"Left stick","A","B or RT","LT / Y","Right stick","X","LB / RB","A / X","LB / RB","B","Menu"};
            string[] keys={"WASD or arrows","E or Enter","Space","Shift / R","", "H","Q / F","Enter / E","Shift Tab / Tab","Backspace","Esc or I"};
            TextAt(61,60,"CONTROLS",11,"ffda79");
            TextAt(219,60,"CONTROLLER",11,"ffda79");
            TextAt(320,60,"KEYBOARD",11,"ffda79");
            Ink(new(57,74,366,1),"71513f");
            for(int i=0;i<actions.Length;i++){
                int y=76+i*12;
                TextAt(61,y,actions[i]);
                TextAt(219,y,pad[i],11,"ffdb99");
                TextAt(320,y,keys[i]);
            }
            TextAt(53,225,"B / Backspace   Settings");
            return;
        }
        string[] names={"Display","Master volume","Stick dead zone","Controls guide"};
        string[] values={fullscreen?"Fullscreen":"Windowed",volume+"%",deadZone+"%","Open"};
        for(int i=0;i<names.Length;i++){
            var r=SettingRect(i);
            int y=r.Position.Y+7;
            Rim(r,i==setting?"e9ab60":"674233",i==setting?"54332b":"302125");
            TextAt(98,y,names[i]);
            TextAt(320-Width(values[i])/2,y,values[i],11,"ffdb99");
            for(int j=0;j<4;j++){
                if(i!=3)Ink(new(268-j,y+3+j,1,7-2*j),"d49b5c");
                Ink(new(372+j,y+3+j,1,7-2*j),"d49b5c");
            }
        }
        TextAt(53,225,notice!=""?notice:"Arrows   Select and adjust      A   Open      B   Back");
    }
}
