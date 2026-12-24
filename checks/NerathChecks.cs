using System;
using System.Linq;
using System.Text.Json.Nodes;

/// <summary>Nerath: arms in the fog, the face, and the breath that breaks.</summary>
static class NerathChecks
{
    /// <summary>A save before the door of the deepest room under the cathedral.</summary>
    internal static JsonNode Deep()=>Below("undertow",5,new[]{0,1,6,2,3,4,5},new[]{"Map","Tidehook","Star Chart","Flood Valve"},"trident");
    /// <summary>A save in one room of a dungeon.</summary>
    /// <param name="found">What the rooms before it held.</param>
    /// <param name="gear">What lies in the pack because of that.</param>
    internal static JsonNode Below(string door,int room,int[] visited,string[] found,params string[] gear)
    {
        var save=HallChecks.Hall("grove/0");
        var progress=save["Progress"];
        progress["Area"]=door+"/"+room;
        progress["Visited"]=new JsonArray(visited.Select(i=>(JsonNode)(door+"/"+i)).ToArray());
        progress["Taken"]=new JsonArray(found.Select(id=>(JsonNode)(door+":"+id)).ToArray());
        for(int i=0;i<gear.Length;i++)save["Items"][i]=gear[i];
        return save;
    }
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Deep(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Azhar","Ylvara"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Nerath",Door,new[]{"Press","Sweep","Held Breath","Ink","Beak"},1.1f){Tell=t=>((DeepTrial)t).Now.ToString()};
    internal static void Run()=>Fair.Run();
}
