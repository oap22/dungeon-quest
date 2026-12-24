using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Auren: he pays with pictures, the castle turns, and his younger selves never strike together.</summary>
static class AurenChecks
{
    /// <summary>A save before the door of the Dream Chamber.</summary>
    internal static JsonNode Dream()=>NerathChecks.Below("keep",15,Enumerable.Range(0,16).ToArray(),new[]{"Map","West key","East key","Rest","Dance","Seal","Iron circuit","Glass circuit","Star circuit","Reflection","Crossing","Seven lights","Rest at the seal"});
    static readonly string[] seven={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Dream(),weapon,seven);
    internal static readonly BossFair Fair=new("Auren",Door,new[]{"Great Blow","Hand of Light","Falling Chairs","The Turn","Red Step","Bright Fall"},1.2f){Tell=t=>((MemoryTrial)t).Now.ToString()};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Auren check: "+message);}
    internal static void Run()
    {
        Fair.Run();
    }
}
