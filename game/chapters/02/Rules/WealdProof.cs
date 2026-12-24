using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

public sealed partial class Visit
{
    /// <summary>For checks: stand here at once.</summary>
    internal void PutAt(Vector2 p){Hero.EnterEncounter(Hero.Fight,p,Array.IndexOf(Directions,Facing));Feet=p;}
    /// <summary>A traveller who has beaten Aldren and stands somewhere in the Weald.</summary>
    internal static Visit At(string area,Vector2 feet,params string[] taken)
    {
        var v=new Visit();
        v.Mill.Restore(new(-1,297,227,111,MillRoute.LiftTicks,true));
        v.Quest=true;v.EquipLoan();
        v.Scene=Beat.Free;v.Map=Place.Country;v.Feet=feet;
        v.Progress.Victories=new[]{"Aldren"};
        v.Progress.Spring=v.Progress.RegionMap=v.Progress.FirstDream=true;
        v.Progress.Area=area;
        v.Progress.Visited.Add(area);
        foreach(string item in taken)v.Progress.Taken.Add(item);
        return v;
    }
    /// <summary>Checks the shut road, the people, the hollow tree, the sealed stairs, old saves and the chart.</summary>
    internal static void CheckWeald()
    {
        void Need(bool ok,string what){if(!ok)throw new InvalidDataException("Weald: "+what);}
        void Walk(Visit v,Vector2 way,int frames){for(int i=0;i<frames && !v.Transitioning;i++)v.Step(1f/60,way,false);}
        List<string> Talk(Visit v)
        {
            var heard=new List<string>();
            v.Step(1f/60,default,true);
            for(int i=0;i<12 && v.Line!="";i++){heard.Add(v.Speaker+": "+v.Line);v.Step(1f/60,default,true);}
            Need(v.Line=="" && !v.Locked,"talk ends");
            return heard;
        }

        // The slide holds along its whole width, straight on and at a slant.
        for(int x=364;x<=456;x+=4)foreach(float slant in new[]{-1f,-.4f,0,.4f,1f}){
            var v=At("crossroads",new(x,220));
            Walk(v,new(slant,-1),320);
            Need(v.Progress.Area=="crossroads" && !v.Transitioning && v.Feet.Y>=SlideFoot,"crossed the slide from "+x);
        }
        var shut=At("crossroads",new(410,220));
        Walk(shut,-Vector2.UnitY,200);
        Need(shut.Target==Slide && Talk(shut).Count==1,"slide explains itself");
        var open=At("crossroads",new(410,220));
        open.Progress.SecondDream=true;
        Need(!Array.Exists(open.Current.Solid,b=>b.Holds(new(410,60))) && !open.ClosedPass,"slide remains");
        Walk(open,-Vector2.UnitY,60);
        Need(open.Target=="","slide still answers");
        if(country.ContainsKey("junction")){
            Walk(open,-Vector2.UnitY,300);
            Need(open.Transitioning && open.destinationArea=="junction","north road open");
        }

        foreach(var one in Wayfarers){
            var beside=one.At+new Vector2(0,24);
            var before=At(one.Area,beside);
            if(!before.Current.Open(beside)){beside=one.At-new Vector2(0,24);before=At(one.Area,beside);}
            Need(before.Current.Open(beside) && before.Target==one.Name,"reach "+one.Name);
            Need(!before.Current.Open(one.At),"solid "+one.Name);
            // The cart ruts stay clear on both sides of the middle.
            for(int i=-18;i<=18;i+=6){
                Need(before.Current.Open(new(one.At.X,260+i)),"road blocked by "+one.Name);
                Need(before.Current.Open(new(410+i,one.At.Y)),"lane blocked by "+one.Name);
            }
            var first=Talk(before);
            Need(first.Count>0 && first.All(l=>l.StartsWith(one.Name)) && before.WealdNotes().Length>0,"clue from "+one.Name);
            var after=At(one.Area,beside,"grove:Relic of Growth");
            Need(!Talk(after).SequenceEqual(first) && !after.WealdNotes().SequenceEqual(before.WealdNotes()),"new line from "+one.Name);
        }
        var rowan=At("deepwood",new(480,285));
        Need(string.Join(' ',Talk(rowan)) is var told && told.Contains("Tobin") && told.Contains("oak") && told.Contains("north"),"Rowan explains");

        CheckHaunts(At,Need);
        CheckGuide(At,Need);

        var stages=new HashSet<string>();
        for(int stage=0;stage<4;stage++){
            var v=At("deepwood",new(108,284));
            if(stage>0)v.Progress.Taken.Add("grove:Relic of Growth");
            if(stage==2)v.Progress.Victories=new[]{"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara"};
            if(stage==3)v.Progress.Blessed=true;
            Need(v.Target==Eyes,"hollow tree in reach");
            var lines=Talk(v);
            stages.Add(string.Join('|',lines));
            // Chapter V owns these names.
            Need(!lines.Exists(l=>l.Contains("Auren") || l.Contains("king") || l.Contains("prison")),"hollow tree tells too much");
        }
        Need(stages.Count==4,"hollow tree changes");

        foreach(string door in SecretDoors.Where(d=>d!="burrow" && sites.ContainsKey(d))){
            var v=At(SecretHomes[door],Stair+new Vector2(0,24));
            Need(!v.StairOpen && v.Target==Sealed && !v.Current.Open(Stair),"sealed stair "+door);
            Need(Talk(v).Single().Contains(Seals[door].Clue) && !v.Transitioning && v.Progress.Asked.Contains(door),"stair clue "+door);
            Need(v.WealdNotes().Contains(Seals[door].Note),"stair note "+door);
        }

        // Saves from before this work, including ones that stood where something solid stands now.
        foreach(var (area,x,y) in new[]{("crossroads",410f,40f),("crossroads",366f,150f),("crossroads",298f,206f),("mossroad",502f,205f),("elderhollow",476f,322f),
            ("deepwood",322f,216f),("deepwood",520f,320f),("deepwood",694f,229f),("mossroad",410f,120f),("grove",120f,260f),("grove",700f,260f),("deepwood",410f,260f)}){
            var root=JsonNode.Parse(At(area,new(x,y)).Save()).AsObject();
            root["Progress"].AsObject().Remove("Asked");
            var v=Resume(root.ToJsonString());
            Need(v.Progress.Asked.Count==0 && v.Current.Open(v.Feet),"old save at "+area);
            Need(area!="deepwood" || x!=410 || v.Feet==new Vector2(x,y),"moved a free traveller");
            var from=v.Feet;
            foreach(var way in new[]{Vector2.UnitX,-Vector2.UnitX,Vector2.UnitY})Walk(v,way,20);
            Need(v.Feet!=from,"stuck in "+area);
            Resume(v.Save());
        }
        var spoiled=JsonNode.Parse(At("deepwood",District.Center).Save()).AsObject();
        spoiled["Progress"]["Asked"]=new JsonArray("Nobody");
        bool refused=false;
        try{Resume(spoiled.ToJsonString());}catch(InvalidDataException){refused=true;}
        Need(refused,"unknown name accepted");

        foreach(string area in country.Keys.Where(a=>!a.Contains('/') && !SecretDoors.Contains(a)))Need(Spots.ContainsKey(area),"no chart place for "+area);
        Need(Spots.Values.Select(s=>(s.X,s.Y)).Distinct().Count()==Spots.Count,"two places share a spot");
        foreach(string area in country.Keys){
            var v=new Visit{Map=Place.Country};
            v.Progress.Area=area;
            Need(Spots.ContainsKey(v.ChartPlace) && (area.Split('/')[0]=="burrow" || v.ChartPlace!="home"),"chart loses "+area);
        }
        var early=At("elderhollow",District.Center);
        Need(early.Roads().Contains(("elderhollow","deepwood")) && !early.Reached("deepwood") && !early.Roads().Any(r=>r.To=="grove"),"chart shows neighbours only");
    }

    // The packs on the roads: they warn, they hurt, they can be beaten, and they come back after a death.
    static void CheckHaunts(Func<string,Vector2,string[],Visit> at,Action<bool,string> need)
    {
        foreach(var (area,spot) in new[]{("mossroad",new Vector2(250,260)),("deepwood",new Vector2(410,170))}){
            // Swinging on one spot costs hearts, but never more than half a heart at once. A rootling only swings back.
            var idle=at(area,spot,Array.Empty<string>());
            idle.EnterPatrol();
            need(idle.Band is WealdBand,"no pack in "+area);
            float last=idle.Hero.Hearts;
            for(int i=0;i<1500 && idle.Progress.Area==area && idle.Hero.Hearts>1;i++){
                idle.Step(1f/60,default,false,attack:i%50==0);
                need(last-idle.Hero.Hearts<=.5f,"hard bite in "+area);
                last=idle.Hero.Hearts;
                foreach(var one in ((WealdBand)idle.Band).Wilds.Pack)need(one.Body.Life<=0 || idle.Current.Open(one.Body.Enemy),one.Kind+" left the road");
            }
            need(idle.Hero.Hearts<=1,"harmless pack in "+area);
            var v=at(area,spot,Array.Empty<string>());
            v.EnterPatrol();
            var pack=((WealdBand)v.Band).Wilds;
            for(int i=0;i<9000 && v.Band!=null;i++){
                v.Hero.ChangeHealth(v.Hero.MaxHearts-v.Hero.Hearts);
                var goal=pack.Pack.Where(w=>w.Body.Life>0).MinBy(w=>Vector2.Distance(w.Body.Enemy,v.Feet));
                var gap=goal.Body.Enemy-v.Feet;
                bool close=gap.Length()<36 && !goal.Buried;
                v.Step(1f/60,close?gap*.001f:Vector2.Normalize(gap+new Vector2(.01f,0)),false,attack:close && v.Hero.SwingTime<=0,aim:gap);
            }
            need(v.Band==null && v.Progress.SafeRoads.Contains(area),"pack cannot be beaten in "+area);
            need(Resume(v.Save()).Band==null,"pack returns on reload in "+area);
            v.LoseDrops();
            need(!v.Progress.SafeRoads.Contains(area),"pack stays gone after a death in "+area);
            v.EnterPatrol();
            need(v.Band!=null,"pack returns after a death in "+area);
            v.Progress.Victories=new[]{"Aldren","Sylvaran"};
            v.EnterPatrol();
            need(v.Band==null,"pack outlives the Everroot in "+area);
        }
        need(!Haunts.ContainsKey("elderhollow") && !Haunts.ContainsKey("grove"),"village and grove stay safe");
        foreach(var (area,p) in new[]{("mossroad",new Vector2(410,120)),("grove",new Vector2(200,260)),("grove",new Vector2(620,260))})
            need(!country[area].Road(p),"blind lane in "+area);
    }
    // Each talk moves the first journal note on to the next person or place.
    static void CheckGuide(Func<string,Vector2,string[],Visit> at,Action<bool,string> need)
    {
        var v=at("mossroad",District.Center,Array.Empty<string>());
        var steps=new List<string>{v.Goal.Note};
        void Next(string word,Action change)
        {
            change();
            need(v.Goal.Note!=steps[^1] && v.Goal.Note.Contains(word),"guide to "+word+": "+v.Goal.Note);
            need(v.Notes[0]==v.Goal.Note,"journal starts with the goal");
            steps.Add(v.Goal.Note);
        }
        void Go(string area){v.Progress.Area=area;v.Progress.Visited.Add(area);}
        need(steps[0].Contains("Mossroad"),"guide starts on Mossroad");
        Next("Elderhollow",()=>v.Progress.Asked.Add("Hesper"));
        Next("Tobin",()=>Go("elderhollow"));
        Next("Deepwood",()=>v.Progress.Asked.Add("Tobin"));
        Next("Rowan",()=>Go("deepwood"));
        Next("Silent Grove",()=>v.Progress.Asked.Add("Rowan"));
        Next("Elder Sanctum",()=>Go("grove"));
        // Someone who talks to nobody still gets a direction in every place.
        v=at("deepwood",District.Center,Array.Empty<string>());
        need(v.Goal.Note.Contains("Rowan")==false || v.Goal.Note.Contains("Deepwood"),"silent traveller");
        v.Progress.Visited.Add("mossroad");v.Progress.Visited.Add("pass");v.Progress.Area="pass";
        need(v.Goal.Note.Contains("Ironhaven"),"the Peaks keep their own goal");
    }
}
