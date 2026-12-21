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
            Oval(x,y,17,6,"221831");
            Box(x-10,y-18,20,19,"382935");Box(x-8,y-16,16,15,hue);
            Box(x-12,y-20,24,5,"d19651");Box(x-9,y-19,18,2,"f9db89");
            Ring(new(x,y-10),5,"f9db89");
            Oval(x,y-24,6,4+(int)(Math.Sin(visit.Time*4)*2),"fff3aa");
        }
        foreach(var foe in visit.Hero.Fight.Foes){
            if(foe.Life<=0)continue;
            int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
            if(foe.Attack is >0 and <.9f)Ring(foe.Enemy,75,"ff9654");
            Sentinel(x,y,hue,foe.Flash>0,visit.Chamber.Gear!="",foe.Attack<.5f);
            if(visit.Temple.Door=="burrow"){
                Oval(x-10,y-38,5,6,"784a43");Oval(x+10,y-38,5,6,"784a43");
                Oval(x,y-27,5,3,"d89480");Box(x-2,y-28,4,2,"221921");
                Stroke(x-6,y-3,x-24,y-8,2,"c48272");
            }
        }
    }
    partial void DrawSecretEntry()
    {
        if(visit.Gear.Item(22)=="adventurer"){
            int x=(int)Math.Round(visit.Feet.X-visit.Camera.X);
            int y=(int)Math.Round(visit.Feet.Y-visit.Camera.Y);
            Box(x-5,y-28,10,13,"17395d");
            for(int i=0;i<7;i++)Box(x-3+i%4*2,y-26+i/4*4,1,1,"f2c967");
        }
        }
    }
}
