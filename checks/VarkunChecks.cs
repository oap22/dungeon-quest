using System.Linq;
using System.Text.Json.Nodes;

/// <summary>Varkun around the heart.</summary>
static class VarkunChecks
{
    internal static JsonNode Caldera()
    {
        var save=HallChecks.Hall("mines/5");
        var progress=save["Progress"];
        progress["Area"]="mines/6";
        progress["Visited"].AsArray().Add("mines/6");
        progress["Taken"].AsArray().Add("mines:Chain");
        return save;
    }
    internal static Visit Door(string weapon,bool late)=>late?BossFair.Open(Caldera(),weapon,"Aldren","Sylvaran"):BossFair.Open(Caldera(),weapon);
    internal static readonly BossFair Fair=new("Varkun",Door,new[]{"Dive","Tail","Squeeze","Bite","Breath","Cold"}){Tell=t=>((HeartTrial)t).Now.ToString()};
    internal static void Run()=>Fair.Run();
}
