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
        System.IO.File.SetLastWriteTimeUtc(SlotFile(0),DateTime.UtcNow.AddHours(-1));
        System.IO.File.WriteAllText(SlotFile(1),"broken");
        OpenTitle();
        Expect(rows.Count==4 && rows[0].Index==3,"latest readable");
        Press(JoyButton.DpadDown);Press(JoyButton.DpadDown);Press(JoyButton.A);
        Expect(choosingSlot && rows.Count==3,"load list");
        Press(JoyButton.B);
        Expect(!choosingSlot && rows[selection].Action==Choice.Load,"back");
        Press(JoyButton.A);
        _Input(new InputEventMouseButton{Position=new(111,RowY(0)),ButtonIndex=MouseButton.Left,Pressed=true});
        Expect(visit.Feet.X==x,"mouse load");
        AdvanceTitle(1.2f);
        OpenTitle();
        _Input(new InputEventKey{Pressed=true,Keycode=Key.Enter});
        Expect(visit.Feet.X>x,"continue");
        GD.Print("PASS title, blackout, arrival, slot selection, unreadable save, continue");
        GetTree().Quit();
    }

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
            for(int i=0;i<1500 && visit.Locked;i++)Tick(1,default,visit.Line!="");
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
        Shot("title");
        selection=rows.FindIndex(row=>row.Action==Choice.New);
        _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=JoyButton.A});
        for(int i=0;i<70;i++)AdvanceTitle(1f/60);
        Check(!titleActive,"New Game");
        Tick(300);Shot("bridge");Finish();
        Walk(545,235);Use("Tavern");
        Walk(240,300);Walk(600,300);Walk(600,138);Tick(30);Shot("booth");Use("Stranger");
        Check(visit.Quest && !visit.Armed,"quest");
        Walk(600,300);Walk(240,300);Walk(240,350);Use("Door");
        Walk(544,236);Walk(711,236);Walk(90,330);Walk(191,330);Walk(191,288);
        Use("Bakery");
        Walk(191,329);Walk(385,350);Walk(586,350);Walk(586,286);Use("Mari");
        Check(visit.Bread==1 && visit.Potion && visit.Coins==1,"purchases");
        Walk(586,350);Walk(385,350);Walk(385,524);Walk(209,524);Use("Oswin");
        Check(visit.Armed,"gear");
        Walk(385,524);Walk(385,340);Tick(35);Shot("green");
        Walk(385,127);Use("Farmer");Walk(422,127);Use("Wheat");Walk(409,94);Walk(409,53);Walk(387,53);
        Use("Mill road");
        Check(visit.Map==Visit.Place.Mill,"upstream");
        var m=visit.Mill;
        void Until(V dir,Func<bool> done){
            for(int i=0;i<500 && !done();i++)Tick(1,dir);
            Check(done(),"walk "+dir);
        }
        var n=-V.UnitY;var s=V.UnitY;var e=V.UnitX;var w=-V.UnitX;
        Shot("approach");Until(n,()=>m.Room==0);Shot("floor");Until(n,()=>m.Room==1);
        Shot("sluice");
        Tick(60,e);Check(m.X<=171 && !m.Map,"flood blocks crossing");
        Until(w,()=>m.X<=130);Until(n,()=>m.AtBar);Tick(55,n);Shot("push");
        Until(n,()=>m.Weight==111);Tick(185);Check(m.Docked,"lift");
        Until(s,()=>m.Y>=171);Until(e,()=>m.X>=313);
        Until(n,()=>m.Y<=88);Until(e,()=>m.X>=358);Tick(15,n);
        Check(!m.Map && m.Room==1,"arch requires physical pickup");
        Until(s,()=>m.Y>=151);
        Check(m.Map,"chart");Shot("map");
        Until(n,()=>m.Room==2);Shot("vault");Until(n,()=>m.Room==3);Shot("gallery");
        Tick(300,n);Check(m.Room==3,"sealed");
        visit.Step(.01f,V.Zero,false,0,true);Shot("journal");Tick(1,default,true);
        Checkpoint(2);
        var restored=Visit.Resume(System.IO.File.ReadAllText(SlotFile(3)));
        Check(restored.Mill.Room==3 && restored.Mill.Map && restored.Armed && restored.Bread==1,"save");
        Until(s,()=>m.Room==2);Until(s,()=>m.Room==1);
        Until(s,()=>m.Y>=157);Until(w,()=>m.X<=169);Until(s,()=>m.Y>=202);
        Until(w,()=>m.X<=111);Until(s,()=>m.Room==0);Until(s,()=>m.Room==-1);
        Until(s,()=>visit.Transitioning);Finish();
        Check(visit.Map==Visit.Place.Green && visit.Mill.Map,"return");
        Shot("home");
        GD.Print("PASS Chapter from title through stranger, shops, mill, sluice, map, Vault, Gallery, save and return");
        GetTree().Quit();
    }
}
