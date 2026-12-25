using Godot;
using System;
using System.Linq;

// Reads the button table with Godot. The rules for changing it are in Rules/Buttons.cs.
public partial class Room
{
    static Bind Pad(JoyButton button)=>new('b',(int)button);
    static Bind Pull(JoyAxis trigger)=>new('t',(int)trigger);
    static Bind On(Key key)=>new('k',(int)key);
    static Bind Click(MouseButton button)=>new('m',(int)button);
    readonly Buttons buttons=new(deed=>deed switch{
        Deed.Act=>new[]{Pad(JoyButton.A),default,On(Key.E),On(Key.Enter)},
        Deed.Sword=>new[]{Pad(JoyButton.B),Pull(JoyAxis.TriggerRight),On(Key.Space),Click(MouseButton.Left)},
        Deed.Special=>new[]{Pad(JoyButton.Y),default,On(Key.R),default},
        Deed.Heal=>new[]{Pad(JoyButton.X),default,On(Key.H),default},
        Deed.Guard=>new[]{Pull(JoyAxis.TriggerLeft),default,On(Key.Shift),Click(MouseButton.Right)},
        Deed.QuickUp=>new[]{Pad(JoyButton.DpadUp),default,On(Key.Key1),default},
        Deed.QuickRight=>new[]{Pad(JoyButton.DpadRight),default,On(Key.Key2),default},
        Deed.QuickDown=>new[]{Pad(JoyButton.DpadDown),default,On(Key.Key3),default},
        Deed.QuickLeft=>new[]{Pad(JoyButton.DpadLeft),default,On(Key.Key4),default},
        Deed.LastWeapon=>new[]{Pad(JoyButton.LeftShoulder),default,On(Key.Q),default},
        Deed.NextWeapon=>new[]{Pad(JoyButton.RightShoulder),default,On(Key.F),default},
        Deed.Map=>new[]{Pad(JoyButton.Back),default,On(Key.M),default},
        Deed.Pack=>new[]{Pad(JoyButton.Start),default,On(Key.I),On(Key.Tab)},
        Deed.WalkUp=>new[]{default,default,On(Key.W),On(Key.Up)},
        Deed.WalkLeft=>new[]{default,default,On(Key.A),On(Key.Left)},
        Deed.WalkDown=>new[]{default,default,On(Key.S),On(Key.Down)},
        _=>new[]{default,default,On(Key.D),On(Key.Right)}
    });
    readonly System.Collections.Generic.HashSet<int> pulled=new();

    /// <summary>The button that this event presses down, or an empty one. Triggers count once for each pull.</summary>
    Bind Fresh(InputEvent e)
    {
        switch(e){
            case InputEventJoypadButton {Pressed:true} pad:return Pad(pad.ButtonIndex);
            case InputEventKey {Pressed:true,Echo:false} key:return On(key.Keycode);
            case InputEventMouseButton {Pressed:true,ButtonIndex:not (MouseButton.WheelUp or MouseButton.WheelDown or MouseButton.WheelLeft or MouseButton.WheelRight)} mouse:
                return Click(mouse.ButtonIndex);
            case InputEventJoypadMotion {Axis:JoyAxis.TriggerLeft or JoyAxis.TriggerRight} motion:
                int axis=(int)motion.Axis;
                bool held=pulled.Contains(axis);
                if(!TriggerDown(motion.AxisValue,held)){pulled.Remove(axis);return default;}
                pulled.Add(axis);
                return held?default:Pull(motion.Axis);
        }
        return default;
    }
    bool Held(Deed deed)
    {
        for(int place=0;place<Buttons.Places;place++)if(Down(buttons[deed,place]))return true;
        return false;
    }
    // The engine makes a new list for each question, so one frame asks once and keeps the numbers of the pads.
    readonly System.Collections.Generic.List<int> pads=new();
    // Nothing goes up or down in the middle of a frame. In most frames one question answers for every button.
    bool? anything;
    bool Anything=>anything??=Input.IsAnythingPressed();
    void ReadPads()
    {
        anything=null;
        using var list=(Godot.Collections.Array)Input.GetConnectedJoypads();
        pads.Clear();
        for(int i=0,count=list.Count;i<count;i++)pads.Add(list[i].AsInt32());
    }
    bool PadDown(JoyButton button)
    {
        foreach(int pad in pads)if(Input.IsJoyButtonPressed(pad,button))return true;
        return false;
    }
    bool Down(Bind bind)=>bind.Kind switch{
        't'=>pulled.Contains(bind.Code),
        'k'=>Anything && Input.IsKeyPressed((Key)bind.Code),
        'm'=>Anything && Input.IsMouseButtonPressed((MouseButton)bind.Code),
        'b'=>Anything && PadDown((JoyButton)bind.Code),
        _=>false
    };

    // The engine makes a new string for each question, and the prompts ask in every frame.
    static readonly System.Collections.Generic.Dictionary<int,string> keyNames=new();
    static string Named(Bind bind)=>bind.Kind switch{
        'b'=>(JoyButton)bind.Code switch{
            JoyButton.Back=>"View",JoyButton.Start=>"Menu",JoyButton.LeftShoulder=>"LB",JoyButton.RightShoulder=>"RB",
            JoyButton.LeftStick=>"L3",JoyButton.RightStick=>"R3",JoyButton.DpadUp=>"Pad up",JoyButton.DpadRight=>"Pad right",
            JoyButton.DpadDown=>"Pad down",JoyButton.DpadLeft=>"Pad left",var other=>other.ToString()},
        't'=>(JoyAxis)bind.Code==JoyAxis.TriggerLeft?"LT":"RT",
        'k'=>keyNames.TryGetValue(bind.Code,out var name)?name:keyNames[bind.Code]=OS.GetKeycodeString((Key)bind.Code),
        'm'=>(MouseButton)bind.Code switch{MouseButton.Left=>"Left click",MouseButton.Right=>"Right click",MouseButton.Middle=>"Middle click",var side=>"Mouse "+(side-MouseButton.Xbutton1+4)},
        _=>""
    };
    /// <summary>The player's own button for a deed, on the device in use.</summary>
    string ButtonFor(Deed deed)=>Named(buttons.First(deed,!keys));
    string ActKey=>ButtonFor(Deed.Act);
    protected override string SpecialName=>ButtonFor(Deed.Special);
    string WalkName=>keys?string.Join(' ',new[]{Deed.WalkUp,Deed.WalkLeft,Deed.WalkDown,Deed.WalkRight}.Select(ButtonFor)):"Left stick";

    // Guard can be a button to hold, or one press to raise and one to lower.
    bool guardPress,guardRaised,lockOn=true;
    bool WantsGuard=>guardPress?guardRaised:Held(Deed.Guard);

    /// <summary>Four gold corners on the ground around the foe that the traveller faces.</summary>
    void DrawMark()
    {
        if(visit.Hero is not {Mark:{} foe,Fight:{} fight})return;
        int x=(int)foe.Enemy.X-cx,y=(int)foe.Enemy.Y-cy+1;
        int wide=(foe.Life>4 || fight.IsBoss(foe)?27:19)+(int)(1.5f+1.5f*MathF.Sin(clock*6)),deep=wide*5/9;
        foreach(int u in new[]{-1,1})foreach(int v in new[]{-1,1}){
            int a=x+u*wide,b=y+v*deep;
            Box(Math.Min(a,a-u*7)-1,b-1,10,4,"21142a");Box(a-1,Math.Min(b,b-v*4)-1,4,8,"21142a");
            Box(Math.Min(a,a-u*7),b,8,2,"ffda79");Box(a,Math.Min(b,b-v*4),2,6,"ffda79");
        }
    }

    float quickAt=-9;
    void Drawn(bool changed){quickAt=clock;if(changed)visit.Hero.CancelSwing();}
    const float QuickSeconds=1.1f;
    /// <summary>The four quick weapons. They show for a moment after a change, then leave the picture free.</summary>
    void QuickCross()
    {
        float age=clock-quickAt;
        if(age<0 || age>QuickSeconds || visit.Vision!=null)return;
        int x=View.Left+48-(int)(Math.Max(0,age-QuickSeconds+.12f)*700),y=View.Top+126;
        var quick=visit.Gear.QuickWeapons();
        for(int i=0;i<Inventory.QuickCount;i++){
            int a=x+Ways[i].X*24,b=y+Ways[i].Y*24;
            bool on=quick[i]!=null && quick[i]==visit.Gear.Item(Inventory.WeaponSlot);
            Box(a-12,b-12,24,24,"0e0b18");Box(a-11,b-11,22,22,on?"ffda79":quick[i]==null?"4a3330":"8a5a35");Box(a-10,b-10,20,20,on?"5b3d31":"2a1f30");
            if(quick[i]!=null)ItemIcons.Draw(frame,quick[i],a,b);
        }
        Box(x-2,y-6,5,13,"0e0b18");Box(x-6,y-2,13,5,"0e0b18");Box(x-1,y-5,3,11,"a08a78");Box(x-5,y-1,11,3,"a08a78");
    }
}
