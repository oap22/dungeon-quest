using System;
using System.Linq;
using System.Text.Json.Nodes;

/// <summary>Nerath: arms in the fog, the face, and the breath that breaks.</summary>
static class NerathChecks
{
    /// <summary>A save before the door of the deepest room under the cathedral.</summary>
    internal static JsonNode Deep()
    {
        var save=HallChecks.Hall("grove/0");
        var progress=save["Progress"];
        progress["Area"]="undertow/5";
        progress["Visited"]=new JsonArray(new[]{0,1,6,2,3,4,5}.Select(i=>(JsonNode)("undertow/"+i)).ToArray());
        progress["Taken"]=new JsonArray(new[]{"Map","Tidehook","Star Chart","Flood Valve"}.Select(id=>(JsonNode)("undertow:"+id)).ToArray());
        save["Items"][0]="trident";
        return save;
    }
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Deep(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Azhar","Ylvara"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Nerath",Door,new[]{"Press","Sweep","Held Breath","Ink","Beak"},1.1f){Tell=t=>((DeepTrial)t).Now.ToString()};
    internal static void Run()=>Fair.Run();
}
