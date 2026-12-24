using Godot;
using System.IO;

// Both scenes share the timber menu and its input. Each owns its world and save format.
public abstract partial class SatchelScreen : Node2D
{
    protected readonly Canvas frame = new();
    // Child nodes and pointer events use stage coordinates, like the drawing code.
    protected ImageTexture ShowFrame()
    {
        Position=new(-View.Left,-View.Top);
        var texture=ImageTexture.CreateFromImage(frame.Image);
        AddChild(new Sprite2D{Texture=texture,Centered=false,Position=-Position});
        return texture;
    }
    protected static Vector2I Pointer(InputEventMouse mouse)=>(Vector2I)mouse.Position+new Vector2I(View.Left,View.Top);
    protected bool paused;
    protected abstract Inventory Items { get; }
    protected abstract string Location { get; }
    protected abstract string Detail { get; }
    protected abstract Inventory Preview(string file);
    protected abstract void Store(string file);
    protected abstract void Restore(string file);
    protected abstract string SlotFile(int index);
    protected abstract void DrawMap();
    protected virtual void WeaponChanged() {}
    protected virtual void MenuVisibility(bool open) {}
    protected virtual void DrawCurrency() {}
    protected virtual void DrawExtra() {}
    protected virtual void BrowseExtra(int dx,int dy) {}
    /// <summary>Hints name the button of the device the player touched last. A plugged-in pad starts first.</summary>
    protected bool keys=Input.GetConnectedJoypads().Count==0;
    protected void WatchDevice(InputEvent e)
    {
        if(e is InputEventKey or InputEventMouseButton)keys=true;
        else if(e is InputEventJoypadButton or InputEventJoypadMotion {AxisValue:>.5f or <-.5f})keys=false;
    }
    /// <summary>The button that starts a weapon's special move.</summary>
    protected virtual string SpecialName=>"";
    protected virtual string Description(string id)=>Inventory.Text(id);
    protected virtual Page[] Tabs=>PracticeTabs;
    static readonly Page[] PracticeTabs={Page.Gear,Page.Saves,Page.Map};
    // Separate press/release thresholds keep analog trigger noise from repeating attacks.
    protected static bool TriggerDown(float value, bool held) => value >= (held ? .25f : .55f);

    protected static bool Button(InputEvent e, JoyButton pad, Key key) =>
        e is InputEventJoypadButton j && j.Pressed && j.ButtonIndex == pad ||
        e is InputEventKey k && k.Pressed && !k.Echo && k.Keycode == key;
    protected Label Caption(int y)
    {
        var label = new Label { Position = new Vector2(8, y) };
        label.AddThemeFontSizeOverride("font_size", 10);
        label.AddThemeConstantOverride("outline_size", 3);
        label.AddThemeColorOverride("font_color", Color.FromHtml("fff2cd"));
        AddChild(label);
        return label;
    }
}

public partial class Street
{
    Inventory gear = new();
    protected override Inventory Items=>gear;
    protected override string Location=>run.Fight?.Gallery==true?"Gloam Gallery":run.Fight!=null?"Lantern Vault":run.Village==null?"V5 street":"Lantern town";
    protected override string Detail=>run.Fight!=null?"Underground":rain?"Rain":"Clear";
    protected override string SlotFile(int index)=>Path.Combine(saveRoot,"state-"+index+".json");
    protected override Inventory Preview(string file)=>SaveGame.Read(file).Gear;
    protected override void Store(string file)=>SaveGame.Write(file,new(run,gear,rain,camera,cameraY));
    protected override void Restore(string file)
    {
        var state=SaveGame.Read(file);
        gear=state.Gear;
        run=state.Run;
        rate=run.Rate;
        rain=state.Rain;
        camera=state.Camera;
        cameraY=state.CameraY;
    }
    protected override void MenuVisibility(bool open)
    {
        interact=restart=switchMap=false;
        status.Visible=help.Visible=!open;
    }
    protected override void WeaponChanged()=>run.CancelSwing();
    protected override void DrawCurrency(){if(run.HasKey)ItemIcons.Draw(board,"key",423,85);}
}
