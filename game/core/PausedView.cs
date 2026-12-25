using Godot;
using System;

// While the menu is open, the clock of the world stands still. Its picture is kept until an input can change something in it.
// A menu that also stands still is not drawn or sent again at all.
public partial class Room
{
    // Two drawings of the same thing come first, because a drawing may use what the one before it left behind.
    const int Settled=2;
    Canvas behind;
    (int X,int Y) behindAt;
    // Frames since an input, or since the picture itself last moved.
    int worldStill,menuStill;
    (Visit Visit,float Clock) worldShown;
    (bool Open,float Openness,int Seconds) menuShown;

    void MenuTouched(InputEvent e)
    {
        menuStill=0;
        // The pointer and a stick near its middle can point at something in the menu, and no more.
        if(e is not (InputEventMouseMotion or InputEventJoypadMotion {AxisValue:>-.25f and <.25f}))worldStill=0;
    }
    void DrawPaused()
    {
        var world=(visit,clock);
        // The seconds count down while the System page waits for a new button.
        var menu=(paused,openness,(int)Math.Ceiling(waiting));
        if(world!=worldShown)worldStill=menuStill=0;
        if(menu!=menuShown)menuStill=0;
        (worldShown,menuShown)=(world,menu);
        if(menuStill>=Settled)return;
        menuStill++;worldStill++;
        Render(worldStill);
        screen.Update(frame.Image);
    }
    bool WorldKept(int pause)
    {
        if(pause<=Settled)return false;
        frame.Blit(behind);
        (cx,cy)=behindAt;
        return true;
    }
    void KeepWorld(int pause)
    {
        if(pause!=Settled)return;
        (behind??=new()).Blit(frame);
        behindAt=(cx,cy);
    }
}
