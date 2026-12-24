using System.Linq;
using Godot;
using System;
using System.Collections.Generic;
using V = System.Numerics.Vector2;

public partial class Room : SatchelScreen
{
    // Story proofs of later chapters.
    partial void CheckThirdPeers(string directory);
    readonly Dictionary<string,Image> art = new();
    Visit visit = new();
    ImageTexture screen;
    int cx,cy;
    float clock,morningClock;
    readonly Image[] idle=new Image[8], jog=new Image[8];
    bool talk, stickHeld, attackDown, guardDown, attack;
    public override void _Notification(int what)
    {
        if(what==NotificationApplicationFocusOut)attackDown=guardDown=attack=false;
    }
    bool Horizontal=>visit.InShop && visit.Map!=Visit.Place.Store && visit.Options.Length==2;
    int select;
    public override void _Ready()
    {
        string root=ProjectSettings.GlobalizePath("res://chapters/01/art/chapter/");
        foreach (var key in "willowbrook keeper hall counter tables hood seats beer fire wave floor snug meadow panel cameo type dark gold exit mantle back trim light feast casks".Split())
            Load(key,root+key+".png");
        foreach(var key in terrain.Concat(new[]{"west","east","shade","yard"}))Load(key,root+key+".png");
        var town=ProjectSettings.GlobalizePath("res://art/");
        foreach (var id in "01 02 03 04 05 06 07 08 09 12 13 14 15 16".Split()) Load(id,town+"town/"+id+".png");
        foreach (var d in Visit.Directions)
            foreach (var mode in new[]{"run-","idle-"}) Load(mode+d,town+mode+d+".png");
        for(int i=0;i<8;i++){
            idle[i]=art["idle-"+Visit.Directions[i]];
            jog[i]=art["run-"+Visit.Directions[i]];
        }
        Load("tree",town+"town/tree.png");
        PrepareLeaves("tree",new(0,0,64,80));
        PrepareLeaves("west",new(0,0,200,190));
        PrepareLeaves("east",new(260,0,220,190));
        art["mantle"].Resize(58*24,65*5,Image.Interpolation.Nearest);
        MeasureFont(); PreparePortraits();
        screen=ShowFrame();
        var proof=OS.GetEnvironment("QUEST_CHAPTER_TEST");
        saveRoot=ProjectSettings.GlobalizePath("user://");
        if(OS.GetEnvironment("QUEST_LOOK") is {Length:>0} look){
            try{Look(look);}catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);}
            return;
        }
        var restart=OS.GetEnvironment("QUEST_RESTART_TEST");
        if(restart!="" || proof!="" || OS.GetEnvironment("QUEST_TITLE_TEST")=="yes"){
            saveRoot=System.IO.Directory.CreateTempSubdirectory("chapter-test-").FullName;
            try{
                OpenTitle();
                if(restart!="")CheckRestart(restart);else if(OS.GetEnvironment("QUEST_THIRD_PEERS")!=""){CheckThirdPeers(proof);GetTree().Quit();}
                else if(proof!="")CheckChapter(proof);else CheckTitle();
            }catch(Exception ex){GD.PrintErr(ex);GetTree().Quit(1);}
            return;
        }
        if(OS.GetEnvironment("QUEST_PLAYTEST") is {Length:>0} folder){OpenPlaytest(folder);return;}
        ReadSettings();
        OpenTitle();
    }
    void Load(string key,string file)
    {
        var im=Image.LoadFromFile(file);
        if(im==null || im.IsEmpty()) throw new Exception(file);
        im.Convert(Image.Format.Rgba8);
        art[key]=im;
    }
    // Prompts name the button of the device the player touched last. A plugged-in pad starts first.
    bool keys=Input.GetConnectedJoypads().Count==0;
    string ActKey=>keys?"E":"A";
    public override void _Input(InputEvent e)
    {
        if(e is InputEventKey or InputEventMouseButton)keys=true;
        else if(e is InputEventJoypadButton or InputEventJoypadMotion {AxisValue:>.5f or <-.5f})keys=false;
        if(e is InputEventJoypadMotion trigger){
            if(trigger.Axis==JoyAxis.TriggerLeft){
                guardDown=TriggerDown(trigger.AxisValue,guardDown);
                return;
            }
            if(trigger.Axis==JoyAxis.TriggerRight){
                bool down=TriggerDown(trigger.AxisValue,attackDown);
                if(down && !attackDown && !titleActive && !paused && !visit.Locked)attack=true;
                attackDown=down;
                return;
            }
        }
        if(titleActive){TitleInput(e);return;}
        if(paused && e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape} && BackExtra())return;
        if(Button(e,JoyButton.Start,Key.Escape) || e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.I}){
            if(!visit.Transitioning)Pause(!paused || closing);
            return;
        }
        if(paused){if(!closing)MenuInput(e);return;}
        if(visit.Line!="" && e is InputEventMouseButton{Pressed:true} mouse){DialogueMouse(mouse);return;}
        if(visit.ChartReveal>0 && Button(e,JoyButton.A,Key.E)){
            Pause(true);SelectPage(Page.Map);return;
        }
        if(!visit.Locked && visit.Hero.Fight!=null && Button(e,JoyButton.Y,Key.R)){
            visit.Hero.Special(visit.Gear);return;
        }
        if(visit.Memory && Button(e,JoyButton.Back,Key.M)){visit=visit.Waking;mill=null;return;}
        if(Button(e,JoyButton.X,Key.H)){visit.Drink();return;}
        if(!visit.Locked && visit.Hero.SwingTime<=0){
            if(Button(e,JoyButton.LeftShoulder,Key.Q))visit.Gear.CycleWeapon(-1);
            if(Button(e,JoyButton.RightShoulder,Key.F))visit.Gear.CycleWeapon(1);
        }
        if(!visit.Locked && Button(e,JoyButton.B,Key.Space)){attack=true;return;}
        if (e is InputEventKey {Pressed:true,Echo:false} k)
        {
            if(Horizontal?k.Keycode is Key.Left or Key.A:k.Keycode is Key.Up or Key.W)select=-1;
            if(Horizontal?k.Keycode is Key.Right or Key.D:k.Keycode is Key.Down or Key.S)select=1;
            if(k.Keycode==Key.E || k.Keycode==Key.Enter || k.Keycode==Key.Space) talk=true;
        }
        if(e is InputEventJoypadButton {Pressed:true} button){
            if(button.ButtonIndex==JoyButton.A)talk=true;
            if(button.ButtonIndex==(Horizontal?JoyButton.DpadLeft:JoyButton.DpadUp))select=-1;
            if(button.ButtonIndex==(Horizontal?JoyButton.DpadRight:JoyButton.DpadDown))select=1;
        }
    }
    public override void _Process(double delta)
    {
        if(titleActive){AdvanceTitle((float)delta);return;}
        if(paused){
            AnimateMenu((float)delta);
            Render();
            screen.Update(frame.Image);
            return;
        }
        int Down(Key a,Key b)=>Input.IsKeyPressed(a)||Input.IsKeyPressed(b)?1:0;
        V move=new(Down(Key.D,Key.Right)-Down(Key.A,Key.Left),Down(Key.S,Key.Down)-Down(Key.W,Key.Up));
        var pads=Input.GetConnectedJoypads();
        if(move==V.Zero && pads.Count>0) move=new(Input.GetJoyAxis(pads[0],JoyAxis.LeftX),Input.GetJoyAxis(pads[0],JoyAxis.LeftY));
        if(move.Length()<deadZone/100f)move=V.Zero;
        float dt=Math.Min(.05f,(float)delta);
        if(pads.Count>0){
            float axis=Input.GetJoyAxis(pads[0],Horizontal?JoyAxis.LeftX:JoyAxis.LeftY);
            if(!stickHeld && Math.Abs(axis)>.6f){select=Math.Sign(axis);stickHeld=true;}
            if(Math.Abs(axis)<.35f)stickHeld=false;
        }
        V aim=pads.Count==0?V.Zero:new(Input.GetJoyAxis(pads[0],JoyAxis.RightX),Input.GetJoyAxis(pads[0],JoyAxis.RightY));
        visit.Hero.SpecialHeld=Input.IsKeyPressed(Key.R) || pads.Count>0 && Input.IsJoyButtonPressed(pads[0],JoyButton.Y);
        PageDialogue();
        float hearts=visit.Hero.Hearts;
        StepPlayer(dt,move,aim);
        WatchBout(dt,hearts);
        select=0;talk=false;
        clock+=dt;
        morningClock=visit.Progress.Farewell==5?morningClock+dt:0;
        if(playtest==null)Checkpoint(dt);
        Score();
        Render(); screen.Update(frame.Image);
    }
    void StepPlayer(float dt,V move,V aim)
    {
        float before=visit.Hero.Hearts;
        visit.Step(dt,move,talk,select,attack,guardDown || Input.IsKeyPressed(Key.Shift),aim);
        if(visit.Map is Visit.Place.Riverside or Visit.Place.Mill && visit.Hero.Hearts<before){
            var pads=Input.GetConnectedJoypads();
            if(pads.Count>0)Input.StartJoyVibration(pads[0],.22f,.35f,.11f);
        }
        var next=visit.FollowMemory(dt);
        if(next!=visit){visit=next;mill=null;}
        attack=false;
    }
    void DrawEquipped(int x,int y)
    {
        // Pose also puts on the clothes that Raise wears.
        var figure=outfit.Pose(visit.Hero,visit.Gear,idle,jog,clock);
        // A traveller who stands still holds the find up in both hands. A step or a swing ends the pose.
        if(visit.Rewards.Find(gift=>gift.Raised) is {} find && !visit.Hero.Moving && visit.Hero.SwingTime<=0 && !visit.Hero.Braced(visit.Gear))
            figure=outfit.Raise(idle,(int)(clock*12)%48,Math.Clamp(find.Age*4,0,1));
        DrawRewards(x,y,false);
        Figure(figure,new(0,0,Outfit.Width,Outfit.Height),x,y,foot:Outfit.Foot);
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
    // Sample the route further back for each successive fold. The trailing
    // edge rounds a corner about half a second after the shoulders.
    void Train(float t)
    {
        var now=Visit.Glide(t);
        float phase=t*6;
        Color deep=new("151122"),light=new("514867"),rim=new("776887"),
              thread=new("8c80a9"),edge=new("110f20");
        for(int i=64;i>=0;i--){
            float u=i/64f;
            var lag=Visit.Glide(t-.55f*u)-now;
            float wave=MathF.Sin(phase-7*u);
            int x=(int)MathF.Round(now.X+5+lag.X*.73f+u*wave*2)-cx;
            if(x<View.Left || x>=View.Right)continue;
            int top=(int)MathF.Round(now.Y-32+12*u+lag.Y*.38f+u*wave*3)-cy;
            int len=(int)(26-15*u+3*u*MathF.Sin(phase-10*u));
            for(int j=0;j<len;j++){
                int y=top+j;
                if(y<View.Top || y>=View.Bottom)continue;
                float v=(float)j/len;
                if(u>.77f+.23f*MathF.Sin(v*8+1)*MathF.Sin(v*8+1))continue;
                float fold=MathF.Cos(v*15-2*u+.6f*wave);
                var color=deep.Lerp(light,.4f+.29f*fold);
                if(j==0)color=rim;
                if(j==len-2)color=thread;
                if(j==len-1)color=edge;
                frame.SetPixel(x,y,color);
            }
        }
    }
    void Mage(bool moving)
    {
        float t=moving?visit.Time:0;
        var feet=moving?visit.StrangerFeet:new V(600,103);
        int x=(int)MathF.Round(feet.X),y=(int)MathF.Round(feet.Y);
        int row=0,col=(int)(clock*14)%24;
        if(t>=.5f && t<.8f){row=3;col=(int)((t-.5f)*80);}
        else if(t>=1.1f && t<1.37f){row=4;col=(int)((t-1.1f)*24/.27f);}
        else if(t>=1.37f && t<1.58f)row=2;
        else if(t>=1.58f && t<1.89f){row=3;col=(int)((t-1.58f)*24/.31f);}
        else if(t>=.8f && t<4.9f)row=1;
        else if(t>=4.9f && t<5.3f){row=4;col=(int)((t-4.9f)*60);}
        else if(t>=5.3f)row=2;
        int top=y-56-(int)MathF.Round(Math.Min(t*2,1)*1.5f*MathF.Sin(t*4));
        var cell=new Rect2I(Math.Clamp(col,0,23)*58,row*65,58,65);
        if(visit.Target=="Stranger")Outline("mantle",x-29,top,cell);
        if(t>=1.35f){
            for(int j=-2;j<=2;j++){
                int w=12-2*Math.Abs(j);
                var shadow=new Rect2I(x-cx-w,y-cy+j,2*w,1);
                frame.FillRect(shadow,new Color("291c2b"));
            }
            for(int i=0;i<7;i++){
                float age=(t*1.6f+i*.37f)%1;
                int px=x-cx+(int)(MathF.Sin(i*7)*12+age*(t<5?22:0));
                int py=y-cy-3-(int)(age*(t<5?13:27));
                frame.Tint(px,py,new Color("b1baf2"),1-age);
            }
        }
        Stamp("mantle",x-29,top,cell);
    }
    // Interface rows were placed on the old stage. Keep them on the window edge.
    static int Head(int y)=>y+View.Top;
    static int Foot(int y)=>y+View.Bottom-270;
    void Render()
    {
        cx=(int)Math.Round(visit.Camera.X); cy=(int)Math.Round(visit.Camera.Y);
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
        else Outdoors(visit.Map==Visit.Place.Bridge);
        if(visit.Hero.Fight!=null)DrawSignature();
        if(visit.Map==Visit.Place.Country && visit.Progress.Area=="keep/14"){
            int x=134,y=137;
            Oval(x,y,21,7,"251d28");Box(x-13,y-19,26,19,"764234");
            Box(x-9,y-22,18,12,"4f5262");Box(x-19,y-27,38,8,"313142");
            Box(x-20,y-29,40,3,"ded8c8");Box(x-11,y-31,19,3,"f27837");
        }
        DrawNight();
        if(visit.Memory){
            if(visit.EchoWarning)Ring(visit.EchoMark,42,"ff795c");
            Box(View.Left+10,Foot(244),Width("Back / M   Leave memory")+16,17,"8a5a35");
            Box(View.Left+11,Foot(245),Width("Back / M   Leave memory")+14,15,"2a1f30");
            Label("Back / M   Leave memory",View.Left+18,Foot(249),"gold");
        }
        if(visit.Credits)DrawCredits();
        if(visit.Upstairs)DrawBedroom();
        if(visit.Dreaming)DrawDream();
        if(visit.WalkingDream)DrawWalk();
        if(visit.Unfolded)DrawParchment();
        if(paused)DrawMenu();
        else {InteractionPrompt();Dialogue();}
        if(visit.Darkness>0){
            frame.Wash(Colors.Black,visit.Darkness);
        }
        DrawDayCard();
    }
    void Interior()
    {
        string dawn=visit.Progress.Blessed?"-dawn":"";
        foreach(var name in new[]{"tavern","tavern-front"})
            if(!art.ContainsKey(name+dawn))
                Load(name+dawn,ProjectSettings.GlobalizePath($"res://chapters/01/art/shops/{name}{dawn}.png"));
        frame.Show(art["tavern"+dawn],cx+216,cy);
        // Furniture that hides people is painted again over them.
        void Over(int x,int y,int width,int height)=>Stamp("tavern-front"+dawn,x,y,new(x+216,y-50,width,height));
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
        bool departing=visit.Scene==Visit.Beat.Depart;
        if(departing && visit.Time>=.5f && visit.Time<8.2f)Train(visit.Time);
        if(visit.GuestInBooth && (!departing || visit.Time<1.35f))Mage(departing);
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
        if(departing && visit.Time>=1.35f && visit.Time<8.2f)Mage(true);
    }
}
