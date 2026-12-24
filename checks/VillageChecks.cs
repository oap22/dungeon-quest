using System;
using System.Linq;
using System.Numerics;

/// <summary>What Willowbrook forgets after each part of the story, and what the wheat does.</summary>
static class VillageChecks
{
    static readonly string[] order={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Village check: "+message);}
    static void Wait(Visit v,float seconds,Vector2 way=default){for(float t=0;t<seconds;t+=1f/60)v.Step(1f/60,way,false);}

    static Visit Stand(int fallen,string place,Vector2 at,bool over=false)
    {
        var save=BlessingChecks.Crown();
        save["Place"]=(int)Enum.Parse<Visit.Place>(place);save["X"]=at.X;save["Y"]=at.Y;
        save["Progress"]["Area"]="";
        var v=Visit.Resume(save.ToJsonString());
        v.Progress.Victories=order[..fallen];
        v.Progress.Blessed=over;
        v.Progress.Farewell=over?5:0;
        return v;
    }
    /// <summary>Everything that one press of the action button leads to, without choosing an answer.</summary>
    static string Talk(Visit v)
    {
        string said="";
        v.Step(1f/60,default,true);
        for(int i=0;i<12 && v.Line!="";i++){
            said+=v.Speaker+": "+v.Line+"\n";
            if(v.Options.Length>0)break;
            v.Step(1f/60,default,true);
        }
        return said;
    }

    internal static void Run()
    {
        var road=Visit.BlueDoor+new Vector2(0,12);
        for(int fallen=1;fallen<=7;fallen++){
            var v=Stand(fallen,"Road",road);
            Require(v.NameLost && v.HouseLost==(fallen>=3) && v.BakerLost==(fallen>=6) && v.DoorsShut==(fallen>=7),"losses after "+fallen);
            Require(v.Target=="Blue door" && Talk(v).Contains("I remember a blue door")==(fallen>=3),"blue door after "+fallen);
            v=Stand(fallen,"Road",Visit.NextDoor+new Vector2(0,12));
            Require(Talk(v).Contains("always a garden")==(fallen>=3),"neighbour after "+fallen);

            v=Stand(fallen,"Green",Visit.MillSign);
            Require(v.Target=="Mill sign" && Talk(v).Contains("only wood"),"blank sign after "+fallen);
            v=Stand(fallen,"Bakery",new(202,186));
            Require(v.Target==(fallen>=6?"Bread":"Nella"),"who stands in the bakery after "+fallen);
            v=Stand(fallen,"Store",new(240,175));
            Require(v.Target=="Oswin" && !Talk(v).Contains("brother"),"Oswin has no brother after "+fallen);
            v=Stand(fallen,"Green",new(190,284));
            Require(v.Target=="Bakery" && (Talk(v)!="")==(fallen>=7),"bakery door after "+fallen);
            v=Stand(fallen,"Green",new(208,524));
            v.Step(1f/60,default,true);
            Require(v.Transitioning,"the store stays open after "+fallen);
        }

        // The bread can still be bought, and the coins still add up.
        var shop=Stand(6,"Bakery",new(202,186));
        int coins=shop.Coins,bread=shop.Bread;
        Require(coins>0 && bread<2,"the save can buy bread");
        Require(Talk(shop).Contains("apron") && shop.Options.Length==2,"an apron and a choice");
        shop.Step(1f/60,default,true);
        Require(shop.Coins==coins-1 && shop.Bread==bread+1,"a coin for a loaf");

        // Everything is back when the story is over.
        var home=Stand(7,"Bakery",new(202,186),over:true);
        Require(!home.NameLost && !home.HouseLost && !home.BakerLost && !home.DoorsShut && home.Target=="Nella","home again");

        // Wheat: nothing, then a few stalks, then a ring around somebody who stands still, then all of it.
        var field=new Vector2(387,150);
        var w=Stand(1,"Green",field);Wait(w,3);
        Require(w.WheatLean==0,"straight after the first guardian");
        w=Stand(3,"Green",field);Wait(w,3);
        Require(w.WheatLean==1 && w.WheatFew && !w.WheatAll,"a few stalks lean in");
        w=Stand(6,"Green",field);
        Wait(w,.3f);Require(w.WheatLean==0,"the ring waits");
        Wait(w,2);Require(w.WheatLean==1 && !w.WheatFew,"the ring closes on a still traveller");
        Wait(w,1,Vector2.UnitY);Require(w.WheatLean==0,"the ring opens when they walk");
        w=Stand(7,"Green",field);Wait(w,.5f,Vector2.UnitY);Wait(w,2);
        Require(w.WheatAll && w.WheatLean==1,"the whole field leans");
        w=Stand(7,"Green",field,over:true);Wait(w,3);
        Require(w.WheatLean==0,"ordinary wheat again");

        // It rustles for one second longer than the steps.
        w=Stand(1,"Green",field);Wait(w,.4f,Vector2.UnitY);
        Require(w.Rustling,"rustle under the steps");
        Wait(w,.8f);Require(w.Rustling,"rustle after the steps");
        Wait(w,.4f);Require(!w.Rustling,"then silence");

        // The carving is solid and can be read.
        w=Stand(1,"Green",Visit.Carving+new Vector2(0,20));
        Require(w.Target=="Old carving" && Talk(w).Contains("fingers"),"the old carving");
        Wait(w,1,-Vector2.UnitY);
        Require(w.Feet.Y>=Visit.Carving.Y+7,"nobody walks through the carving");
        Require(Stand(1,"Green",Visit.Carving).Feet.Y==Visit.Carving.Y+8,"an old save steps out of the carving");
        w=Stand(1,"Bridge",Visit.Boards);
        Require(w.Target=="Boarded window" && Talk(w).Contains("There's a draft."),"the boarded window");
        Console.WriteLine("PASS what Willowbrook forgets, the bread, the wheat, the carving");
    }
}
