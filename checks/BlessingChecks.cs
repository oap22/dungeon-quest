using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Life blessings, the cost of a boss blow, and the hearts of a memory.</summary>
static class BlessingChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Blessing check: "+message);}
    static Visit Open(JsonNode save)=>Visit.Resume(save.ToJsonString());
    /// <summary>Sylvaran's hall with everything in hand to enter it.</summary>
    internal static JsonNode Crown()
    {
        var save=HallChecks.Hall("grove/0");
        var progress=save["Progress"];
        JsonArray List(params string[] ids)=>new(ids.Select(id=>(JsonNode)id).ToArray());
        progress["Area"]="grove/8";
        progress["Visited"]=List(Enumerable.Range(0,9).Append(14).Select(i=>"grove/"+i).ToArray());
        progress["Taken"]=List(new[]{"Map","Fountain","Ember Lantern","Thorns","West brazier","Inscription","East brazier"}.Select(x=>"grove:"+x).ToArray());
        return save;
    }
    static void Wait(Visit v,float seconds){for(float t=0;t<seconds;t+=1f/60)v.Step(1f/60,default,false);}
    static float FirstWound(Visit v)
    {
        for(int i=0;i<60*20;i++){
            float before=v.Hero.Hearts;
            v.Step(1f/60,default,false);
            if(v.Hero.Hearts<before)return before-v.Hero.Hearts;
        }
        throw new Exception("Blessing check: nothing hurts in "+v.Progress.Area);
    }

    internal static void Run()
    {
        for(int won=0;won<8;won++){
            float cost=Visit.BlowCost(won);
            Require(MathF.Ceiling((StreetRun.StartHearts+won)/cost) is 3 or 4,"three or four blows after "+won+" victories");
            Require(won==0 || cost>=Visit.BlowCost(won-1),"blows never get lighter");
        }
        // Aldren's blessing is already in this save.
        var v=Open(Crown());
        Require(v.Hero.MaxHearts==4,"an old save receives its hearts");
        v.Hero.ChangeHealth(9);
        Require(FirstWound(v)==1.5f,"the needle of the second guardian costs a heart and a half");
        Require(FirstWound(Open(HallChecks.Hall("grove/1")))==.5f,"a wolf bites as before");

        v=Open(Crown());
        foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;
        Wait(v,.2f);
        Require(v.Progress.Victories.Length==2 && v.Hero.MaxHearts==4 && !v.Rewards.Any(r=>r.Title=="Life Blessing"),"the guardian falls first");
        Wait(v,1);
        Require(v.Hero.MaxHearts==5 && v.Hero.Hearts==5 && v.Rewards.Count(r=>r.Title=="Life Blessing" && r.Raised)==1,"the blessing fills five hearts");
        Wait(v,5);
        Require(v.Hero.MaxHearts==5 && v.Rewards.Count==0,"one blessing for one guardian");
        var again=Visit.Resume(v.Save());
        Require(again.Hero.MaxHearts==5 && again.Hero.Hearts==5,"the hearts survive a save");
        Wait(again,3);
        Require(again.Hero.MaxHearts==5 && again.Rewards.Count==0,"a reload grants nothing");
        var greedy=JsonNode.Parse(v.Save());
        greedy["Progress"]["Health"]=6;
        bool refused=false;
        try{Open(greedy);}catch(InvalidDataException){refused=true;}
        Require(refused,"more health than hearts");

        // Saved in the moment between the fall and the gift.
        v=Open(Crown());
        foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;
        Wait(v,.2f);
        Require(Visit.Resume(v.Save()).Hero.MaxHearts==5,"an early save keeps the heart");

        // Memories lists Aldren first. He is met again with three hearts.
        v.Hero.ChangeHealth(-1);
        float health=v.Hero.Hearts;
        var memory=v.BeginMemory();
        Require(memory.Rank==0 && memory.Hero.MaxHearts==3 && memory.Hero.Hearts==3,"the hearts of that day");
        Require(v.Hero.Hearts==health,"a memory leaves the waking hero alone");
        // The hero wears what the traveller carries, also right after a change. (The Visit keeps the last answer.)
        int limit=Visit.CarryLimit;
        try{
            v=Open(Crown());
            v.Progress.Victories=new[]{"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
            void Worn(string when)
            {
                Wait(v,1f/60);
                var all=Gift.None;
                foreach(var one in v.Carrying)all|=one.Gift;
                Require(v.Hero.Gifts.Carried==all,"wrong blessings "+when);
            }
            Visit.CarryLimit=2;Worn("after seven victories");
            Require(v.Hero.Gifts.Carried==(Gift.StillHeart|Gift.Hush),"the last two work");
            v.Carry("Aldren");Worn("after one choice");
            v.Carry("Varkun");Worn("after two choices");
            Require(v.Hero.Gifts.Carried==(Gift.HeldDoor|Gift.SecondBeat),"the two chosen ones work");
            v.Carry("Aldren");Worn("after the same choice again");
            Visit.CarryLimit=1;Worn("with room for one");
            v.Progress.Victories=new[]{"Aldren","Sylvaran"};v.Progress.Carried.Clear();Worn("with fewer victories");
        }
        finally{Visit.CarryLimit=limit;}
        Console.WriteLine("PASS life blessings, saves, boss blows and memories");
    }
}
