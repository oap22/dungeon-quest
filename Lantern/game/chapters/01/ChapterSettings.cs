using Godot;
using System;
using System.IO;

public partial class Room
{
    int volume=100,deadZone=20;
    bool fullscreen;
    string SettingsFile=>Path.Combine(saveRoot,"settings.cfg");
    void ReadSettings()
    {
        var config=new ConfigFile();
        if(config.Load(SettingsFile)!=Error.Ok)return;
        volume=Math.Clamp(config.GetValue("play","volume",100).AsInt32(),0,100);
        deadZone=Math.Clamp(config.GetValue("play","deadZone",20).AsInt32(),20,60);
        fullscreen=config.GetValue("play","fullscreen",false).AsBool();
        ApplySettings();
    }
    void ApplySettings()
    {
        if(DisplayServer.GetName()!="headless")
            GetWindow().Mode=fullscreen?Window.ModeEnum.Fullscreen:Window.ModeEnum.Windowed;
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
        var config=new ConfigFile();
        config.SetValue("play","volume",volume);
        config.SetValue("play","fullscreen",fullscreen);
        config.SetValue("play","deadZone",deadZone);
        notice=config.Save(SettingsFile)==Error.Ok?"":"Could not save settings";
    }
    void DrawSettings()
    {
        string[] names={"Display","Master volume","Stick dead zone"};
        string[] values={fullscreen?"Fullscreen":"Windowed",volume+"%",deadZone+"%"};
        for(int i=0;i<names.Length;i++){
            int y=74+i*42;
            Rim(new(41,y-5,206,25),i==setting?"ffda79":"895234",i==setting?"644435":"241b21");
            TextAt(50,y,names[i]);
            TextAt(166,y,values[i],11,"ffdb99");
        }
        TextAt(45,196,notice);
        Rim(new(255,64,183,143),"895234","241b21");
        TextAt(266,72,"CONTROLLER GUIDE",11,"ffdb99");
        string[] controls={"Left stick    Walk","A    Interact / Confirm","B    Back / Attack","RT    Attack   Y   Special","LT    Guard   RS    Aim","X    Equip in bag","LB / RB    Change tab","Menu    Pause / Resume"};
        for(int i=0;i<controls.Length;i++)TextAt(266,89+14*i,controls[i]);
        TextAt(40,225,"D-pad   Select / Adjust      LB / RB   Tabs      B   Inventory");
    }
}
