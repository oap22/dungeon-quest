using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Shattered Expanse: the names, the two people who come back, the cord and the wall that forgot it was a door.</summary>
static class ExpanseChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Expanse check: "+message);}
    static readonly string[] roads={"caravan","sunhaven","glassdunes","tomb"};
    static Visit Road(string area,params string[] found)
    {
        var v=Visit.At(area,new(410,260));
        foreach(string one in found)v.Progress.Found.Add(one);
        return v;
    }
    static Visit Tomb(string area,params string[] found)
    {
        var save=HallChecks.Hall("tomb/0");
        save["Items"][0]="sunmirror";save["Items"][1]="crescent";
        var progress=save["Progress"].AsObject();
        progress["Taken"]=new JsonArray(new[]{"Map","Sunmirror","Open Cistern"}.Select(id=>(JsonNode)("tomb:"+id)).ToArray());
        var visited=progress["Visited"].AsArray();
        foreach(int i in Enumerable.Range(0,5))if(!visited.Any(n=>(string)n=="tomb/"+i))visited.Add("tomb/"+i);
        for(int i=visited.Count-1;i>=0;i--)if((string)visited[i] is "tomb/5" or "tomb/6")visited.RemoveAt(i);
        progress["Clears"]=new JsonArray(Enumerable.Range(0,5).Select(i=>(JsonNode)("tomb/"+i)).ToArray());
        progress["Area"]=area;
        progress["Opened"]=new JsonArray();
        progress["Found"]=new JsonArray(found.Select(f=>(JsonNode)f).ToArray());
        save["X"]=240;save["Y"]=200;
        return Visit.Resume(save.ToJsonString());
    }
    static Visit.Sight Named(string name)=>Visit.Sights.Find(s=>s.Name==name);
    static string Look(Visit v,string name)
    {
        var sight=Named(name);
        Require(PeaksChecks.Stand(v,sight.At,sight.Reach,name)!=null,"cannot reach "+name);
        return PeaksChecks.Talk(v);
    }

    internal static void Run()
    {
        // Everything that is there from the start answers, survives a save, and leaves the road free.
        foreach(var sight in Visit.Sights.Where(s=>roads.Contains(s.Area))){
            var v=Road(sight.Area);
            if(!sight.Stands(v))continue;
            Require(Look(v,sight.Name).Length>0 && Visit.Resume(v.Save()).Progress.Asked.Contains(sight.Name),sight.Name+" says nothing");
            if(sight.Art=="")continue;
            if(sight.Here==null)Require(!v.Current.Open(sight.At),sight.Name+" is not solid");
            else Require(!v.Current.Road(sight.At) || !v.Current.Open(sight.At) || sight.At.Y<216,sight.Name+" stands on the road");
            for(int i=-18;i<=18;i+=6)Require(v.Current.Open(new(sight.At.X,260+i)),"road blocked by "+sight.Name);
        }
        foreach(var thing in Visit.Oddments.Where(o=>roads.Contains(o.Area))){
            var v=Road(thing.Area);
            Require(PeaksChecks.Stand(v,thing.At,30,"Take the "+thing.Name)!=null,"cannot take the "+thing.Name);
            PeaksChecks.Talk(v);
            Require(Visit.Resume(v.Save()).Holds(thing.Name),thing.Name+" is not kept");
        }
        // A name brings Layla back. It needs the chisel.
        var bare=Road("caravan");
        Require(!Named("Layla").Stands(bare) && !Named("Cut the name on the stone").Stands(bare),"Layla is there too early");
        var road=Road("caravan",Visit.Chisel);
        Require(Look(road,"Cut the name on the stone").Contains("Is it my turn"),"the stone stays blank");
        road=Visit.Resume(road.Save());
        Require(road.LaylaBack && !Named("Cut the name on the stone").Stands(road) && Look(road,"Layla").Contains("ten carts"),"Layla does not stay");
        // The blank tag needs the chisel and the name.
        var town=Road("sunhaven",Visit.Chisel);
        Require(Look(town,"Blank tag").Contains("bread") && !Named("Cut the name on the tag").Stands(town),"a name out of nowhere");
        town.Progress.Asked.Add("A baker's stone");
        Require(Look(town,"Cut the name on the tag").Contains("Idris: Idris.") && town.IdrisBack,"the tag stays blank");
        Require(Look(town,"Idris").Contains("knead"),"Idris is gone again");
        // The cord: a new number at each stop, and always the same one beside a hidden door.
        var cord=Road("glassdunes",Visit.MeasuringCord);
        cord.PutAt(new(620,260));
        Require(Enumerable.Range(0,20).Select(cord.Paces).Distinct().Count()>15 && Enumerable.Range(0,99).All(i=>cord.Paces(i)!=Visit.TruePaces),"the cord agrees with itself");
        cord.PutAt(new(330,250));
        Require(cord.CordAgrees && cord.Paces(1)==cord.Paces(2),"the cord misses the sealed stair");
        // The smooth wall is a door once it has a name.
        var wall=Tomb("tomb/4",Visit.MeasuringCord);
        Require(Look(wall,"Smooth wall").Contains("Seven") && !wall.PassageOpen(Visit.OlderCity) && wall.CordAgrees,"the wall opens by itself");
        wall=Tomb("tomb/4",Visit.Chisel);
        Look(wall,"Cut the name on the wall");
        Require(wall.PassageOpen(Visit.OlderCity),"the wall stays shut");
        for(int i=0;i<200 && wall.Progress.Area!=Visit.OlderCity;i++)wall.Step(1f/60,new(1,0),wall.Rewards.Count>0);
        for(int i=0;i<90;i++)wall.Step(1f/60,default,false);
        wall=Visit.Resume(wall.Save());
        Require(wall.Progress.Area==Visit.OlderCity,"no way into the older city");
        foreach(var sight in Visit.Sights.Where(s=>s.Area==Visit.OlderCity))Require(Look(wall,sight.Name).Length>0,sight.Name);
        for(int i=0;i<300 && wall.Progress.Area!="tomb/4";i++)wall.Step(1f/60,Vector2.Normalize(new Vector2(-1,(145-wall.Feet.Y)*.05f)),false);
        Require(wall.Progress.Area=="tomb/4","no way back");
        foreach(var sight in Visit.Sights.Where(s=>s.Area is "tomb/0" or "tomb/1" or "tomb/2" or "tomb/3"))
            Require(Look(Tomb(sight.Area),sight.Name).Length>0,sight.Name);
        // After the win the bricks are out, and nobody in Sunhaven says the same as before.
        var after=Road("sunhaven");after.Progress.Taken.Add("tomb:Relic of Memory");
        Require(after.DoorOpen && Look(after,"Small door").Contains("footprints"),"the door stays bricked up");
        foreach(string name in new[]{"Yusra","Hakim"}){
            string before=Look(Road("sunhaven"),name);
            Require(Look(after,name)!=before,name+" does not notice the win");
        }
        Console.WriteLine("PASS the Expanse: names, the chisel, the cord, the older city and the open door");
    }
}
