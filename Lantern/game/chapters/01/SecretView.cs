using Godot;
using System;

public partial class Room
{
    partial void SecretDetails()
    {
        if(visit.Challenge is not SecretTrial)return;
        string hue=visit.Temple.Door switch{"burrow"=>"a4644b","thorncourt"=>"ad4567","blackwake"=>"2e8876",
            "crucible"=>"d76430","armory"=>"7b88a9","khepra"=>"9369a2",_=>"4798ba"};
        if(visit.Challenge is SecretTrial {Mechanism:true} mechanism){
            int x=(int)mechanism.Station.X,y=(int)mechanism.Station.Y;
            // A stone post with a dial. Its lamp flickers until the work is done.
            frame.CastBlock(x-11,y,22,8,18);frame.Contact(x+1,y,16,5,.45f);
            Box(x-13,y-4,26,7,"1c1524");Box(x-12,y-4,24,5,"6a5a60");Box(x-12,y-4,24,1,"a8958e");Box(x+4,y-3,8,4,"463a47");
            Box(x-10,y-21,20,18,"1c1524");Box(x-9,y-20,18,16,"574955");Box(x-9,y-20,4,16,"84727a");Box(x+4,y-20,5,16,"3b303f");
            Oval(x,y-12,6,6,"1c1524");Oval(x,y-12,5,5,hue);Oval(x-1,y-13,3,2,"f9db89");
            float turn=visit.Time*.8f+mechanism.Stage*1.6f;
            Stroke(x,y-12,x+(int)(4*Math.Cos(turn)),y-12+(int)(4*Math.Sin(turn)),1,"2a1c28");
            Box(x-13,y-24,26,5,"1c1524");Box(x-12,y-23,24,3,"b2743c");Box(x-12,y-23,24,1,"ffe08f");
            int flame=(int)(Math.Sin(visit.Time*9)*1.6);
            frame.Glow(x,y-30,30,24,Canvas.Ink("ffb04c"),.34f);
            Oval(x,y-27,4,5+flame/2,"e8692c");Oval(x,y-27,3,3,"ffc862");Box(x-1,y-28,2,3,"fffbe0");
        }
        foreach(var foe in visit.Hero.Fight.Foes){
            if(foe.Life<=0)continue;
            int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
            if(foe.Attack is >0 and <.9f)Ring(foe.Enemy,75,"ff9654");
            Sentinel(x,y,hue,foe.Flash>0,visit.Chamber.Gear!="",foe.Attack<.5f);
        }
    }
}
