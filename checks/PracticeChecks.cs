using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Every fight of the practice room starts, runs and ends without the story.</summary>
static class PracticeChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Practice check: "+message);}
    /// <summary>Walks at the foes and swings. Says how the fight went.</summary>
    /// <param name="lasts">Nobody falls, so there is time for lessons.</param>
    static (int Hits,float Dealt) Brawl(Visit v,float seconds,bool lasts=false)
    {
        int hits=0;
        float life=v.Hero.Fight.Foes.Sum(f=>f.Life),full=life;
        for(int i=0;i<seconds*60 && !v.Practice.Fell && !v.PracticeWon;i++){
            float before=v.Hero.Hearts;
            if(lasts)v.Hero.ChangeHealth(9);
            if(lasts && v.Hero.Fight.Foes.Sum(f=>f.Life)<full/2)foreach(var one in v.Hero.Fight.Foes)one.Life=full/v.Hero.Fight.Foes.Length;
            var foe=v.Hero.Fight.Foes.Where(f=>f.Life>0).OrderBy(f=>Vector2.Distance(f.Enemy,v.Hero.Feet)).FirstOrDefault();
            var way=foe==null?default:foe.Enemy-v.Hero.Feet;
            v.Step(1f/60,way.Length()>26?Vector2.Normalize(way):default,i%30==0 && (v.Line!="" || v.RoomPrompt!=""),attack:v.Hero.SwingTime<=0,aim:way);
            if(v.Hero.Hearts<before)hits++;
            if(v.Hero.Fight!=null)life=v.Hero.Fight.Foes.Sum(f=>f.Life);
        }
        return (hits,v.PracticeWon?full:full-life);
    }
    internal static void Run()
    {
        var foes=PracticeRoom.Foes;
        Require(foes.Select(f=>f.Id).Distinct().Count()==foes.Length && foes.All(f=>PracticeRoom.Groups.Contains(f.Group)),"each foe once");
        foreach(string name in new[]{"Aldren","Old Hollow","Varkun","Nerath","Azhar","Ylvara","Caelan","Auren","The thing below"})Require(foes.Any(f=>f.Name==name && f.Group==PracticeRoom.Guardians),name+" is there");
        foreach(var foe in foes){
            var setup=PracticeRoom.Against(new(),foe);
            for(int part=0;part<foe.Parts.Length;part++)foreach(int beaten in new[]{0,foe.Usual,foe.Most}.Distinct()){
                var v=PracticeRoom.Start(setup with {Part=part,Beaten=beaten});
                string where=$"{foe.Name}, part {part}, {beaten} beaten";
                Require(!v.Locked && v.Hero.Fight is {Cleared:false} && !v.Practice.Fell,"a fight starts: "+where);
                Require(v.Hero.Hearts==StreetRun.StartHearts+beaten,"full hearts: "+where);
                var (hits,dealt)=Brawl(v,part==0 && beaten==foe.Usual?40:3);
                if(part==0 && beaten==foe.Usual)Require(hits>0 || dealt>0,"someone gets hurt: "+where);
            }
            for(int n=1;n<foe.Crowd;n++)
                Require(PracticeRoom.Start(setup with {Crowd=n}).Hero.Fight.Foes.Count(f=>f.Life>0)==n,$"{foe.Name}: {n} foes");
        }
        // Walking away from a band by the river ends the fight. It is not a win.
        foreach(var foe in foes.Where(f=>f.Id.StartsWith("River:"))){
            var v=PracticeRoom.Start(PracticeRoom.Against(new(),foe));
            Require(!v.PracticeLeft(foe.Id),"at the start nobody has left: "+foe.Name);
            for(int i=0;i<900 && !v.PracticeLeft(foe.Id);i++){
                v.Hero.ChangeHealth(v.Hero.MaxHearts);
                v.Step(1f/60,Encounter.Unit(Visit.RiverPoint(v.Feet.Y+20)-v.Feet),false);
            }
            Require(v.PracticeLeft(foe.Id) && !v.PracticeWon,"one can walk away: "+foe.Name);
        }
        // The last fight ends when the seven hearts are back.
        var below=PracticeRoom.Start(PracticeRoom.Against(new(),PracticeRoom.Find("Below")) with {Weapon="saber",Shield="greatshield",Part=2});
        var careful=new BelowProof(below);
        for(int i=0;i<60*600 && !below.PracticeWon && !below.Practice.Fell;i++)careful.Act();
        Require(below.PracticeWon || below.Practice.Fell,"the last fight ends");
        foreach(string weapon in Inventory.Weapons)foreach(string shield in PracticeRoom.Shields){
            var v=PracticeRoom.Start(new(){Weapon=weapon,Shield=shield,Potions=PracticeRoom.MostPotions});
            Require(v.Gear.Valid() && v.Gear.Item(Inventory.WeaponSlot)==weapon && v.Filled==PracticeRoom.MostPotions,weapon+" with "+shield);
        }
        // Any one or two blessings, none, or the last two won.
        Gift Carries(PracticeSetup setup){var v=PracticeRoom.Start(setup);v.Step(1f/60,default,false);return v.Hero.Gifts.Carried;}
        foreach(var one in Visit.Blessings)foreach(var two in Visit.Blessings)
            Require(Carries(new(){Blessing=one.Name,Second=two.Name})==(one.Gift|two.Gift),one.Name+" with "+two.Name);
        Require(Carries(new(){Blessing="",Beaten=6})==Gift.None && Carries(new(){Beaten=1})==Gift.HeldDoor,"no blessings, or those of the story");
        for(int part=0;part<3;part++)Require(((HollowTrial)PracticeRoom.Start(new(){Part=part}).Challenge).Part==part+1,"Old Hollow starts at part "+(part+1));
        Remembers();
        Console.WriteLine($"PASS practice room: {foes.Length} fights start, hurt and end");
    }
    /// <summary>Lessons stay with their model and level, habits are shared, and a foe that may not learn does not.</summary>
    static void Remembers()
    {
        var file=BrainFile.Read(BrainChecks.Sample().ToJsonString());
        var memory=new PracticeMemory();
        var strong=new PracticeSetup{Model=file.Name,Level="Strong"};
        void Play(PracticeSetup setup,Brain brain)
        {
            var v=PracticeRoom.Start(setup,brain,memory);
            Require(((HollowTrial)v.Challenge).Mind.Brain==(brain ?? ((HollowTrial)v.Challenge).Mind.Brain),"the picked net fights");
            Brawl(v,60);
            Require(v.Practice.Fell || v.PracticeWon,"the fight ends");
            PracticeRoom.Finish(v,setup,memory);
        }
        Play(strong with {Learns=false},file.Levels[1].Brain);
        Require(memory.Fights==1 && memory.Grudges.Count==0 && memory.Habits.All(h=>h==0),"no lessons when learning is off");
        Play(strong,file.Levels[1].Brain);
        var grudge=memory.Grudges["Old Hollow|Sample|Strong"];
        int taken=grudge.Counts.Sum();
        Require(taken>0 && memory.Habits.Any(h=>h!=0),"lessons and habits stay");
        Play(new(){Level=PracticeRoom.Untrained},null);
        Require(memory.Grudges.Count==2 && grudge.Counts.Sum()==taken,"each model keeps its own lessons");
        Play(strong,file.Levels[1].Brain);
        Require(memory.Grudges["Old Hollow|Sample|Strong"].Counts.Sum()>taken,"lessons go on in the next fight");
        // A net with a memory of its own finds it again in the next fight, and only if it may learn.
        foreach(string design in new[]{"recurrent","attention","council"}){
            // While his designs wait for new training, a net of the same shape with weights by chance shows the same thing.
            Brain net;string model,grade;
            if(BrainFile.Stored("Old Hollow",design) is {} stored)(net,model,grade)=(stored.Levels[^1].Brain,stored.Name,stored.Levels[^1].Name);
            else{
                var plan=NetSchool.Plans(HollowTrial.Plan).First(p=>p.File==design);
                var shape=Design.Make(plan.Kind,HollowTrial.Plan.Inputs,HollowTrial.Plan.Outputs,plan.Shape);
                var dice=new Random(7);
                net=new NetBrain(shape,Enumerable.Range(0,shape.Weights).Select(_=>(float)dice.NextDouble()*.4f-.2f).ToArray());
                (model,grade)=(plan.Name,"By chance");
                Console.WriteLine($"NOTE Old Hollow has no trained model {design}. A net by chance takes its place in this check");
            }
            var setup=new PracticeSetup{Model=model,Level=grade};
            string key="Old Hollow|"+model+"|"+grade;
            float[] Fight(bool learns)
            {
                var v=PracticeRoom.Start(setup with {Learns=learns},net,memory);
                var start=((HollowTrial)v.Challenge).Mind.Brain.Remember();
                Brawl(v,60);
                PracticeRoom.Finish(v,setup with {Learns=learns},memory);
                return start;
            }
            Require(Fight(false).All(x=>x==0) && !memory.Brains.ContainsKey(key),design+" keeps nothing when learning is off");
            bool fresh=Fight(true).All(x=>x==0);
            var kept=memory.Brains.GetValueOrDefault(key);
            Require(fresh && kept?.Any(x=>x!=0)==true,design+" remembers its first fight");
            memory=System.Text.Json.JsonSerializer.Deserialize<PracticeMemory>(System.Text.Json.JsonSerializer.Serialize(memory));
            Require(Fight(true).SequenceEqual(kept),design+" finds its memory again");
            Require(!memory.Brains[key].SequenceEqual(kept),design+" goes on learning in the next fight");
            Require(Fight(false).All(x=>x==0),design+" starts fresh when learning is off");
        }
        // The bosses of the hidden dungeons keep their lessons in another place.
        foreach(string name in Cunning.Choices.Keys){
            var boss=PracticeRoom.Foes.Single(f=>f.Name==name);
            var setup=PracticeRoom.Against(new(),boss);
            foreach(bool learns in new[]{false,true}){
                var v=PracticeRoom.Start(setup with {Learns=learns},null,memory);
                Brawl(v,20,true);
                PracticeRoom.Finish(v,setup with {Learns=learns},memory);
                string key=PracticeRoom.Key(boss.Net,setup);
                Require(memory.Grudges.TryGetValue(key,out var kept)==learns && (!learns || kept.Counts.Sum()>0),name+(learns?" keeps lessons":" learns nothing"));
            }
        }
        // A small foe with a net listens to the picked model, on a road and by the river too, but only if the model is for its kind.
        var small=PracticeRoom.Foes.Where(f=>f.Net?.Regular==true).ToArray();
        Require(new[]{"Mill:4","River:1","River:3","River:5","River:6","mossroad","deepwood","grove/1"}.All(id=>small.Any(f=>f.Id==id)),"small foes offer models");
        foreach(var foe in small)foreach(bool own in new[]{true,false}){
            var stub=new WitChecks.Stub(Wit.West);
            var setup=PracticeRoom.Against(new(),foe);
            var v=Visit.PracticeAt(setup,foe,new(stub,false,false){Kind=own?foe.Net.Name:"Nobody"},null);
            // It walks about unhurt and swings now and then, so that every kind gets to choose.
            for(int i=0;i<60*40 && !v.PracticeWon && !v.PracticeLeft(foe.Id) && !(own && stub.Asked>0);i++){
                v.Hero.ChangeHealth(9);
                var way=v.Hero.Fight.Foes.Where(f=>f.Life>0).Select(f=>f.Enemy-v.Hero.Feet).FirstOrDefault();
                v.Step(1f/60,way.Length()>60?Vector2.Normalize(way):default,i%30==0 && v.Line!="",attack:i%80==0,aim:way);
            }
            Require(stub.Asked>0==own,$"{foe.Name} {(own?"never asked its model":"asked a model of another kind")}");
        }
        // Every net that a foe registers can be picked somewhere.
        foreach(var net in PracticeRoom.Learners.Values)Require(PracticeRoom.Foes.Any(f=>f.Net?.Name==net.Name),"no fight offers the net of "+net.Name);
        Require(PracticeRoom.Find("Below") is {Id:"Below",Net:null},"the thing below has no net to pick");
        // The room writes the memory to a file.
        var again=System.Text.Json.JsonSerializer.Deserialize<PracticeMemory>(System.Text.Json.JsonSerializer.Serialize(memory));
        Require(again.Habits.SequenceEqual(memory.Habits) && again.Grudges["Old Hollow|Sample|Strong"].Valid(HollowTrial.Plan.Cells),"memory survives a file");
        // Damage in a file never stops the room.
        var odd=PracticeRoom.Fit(new(){Foe="nowhere",Weapon="spoon",Shield="door",Part=9,Beaten=99,Crowd=-4,Potions=80,Model=null});
        Require(PracticeRoom.Start(odd).Hero.Fight!=null,"a strange setup still starts");
    }
}
