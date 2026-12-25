using System;
using System.Numerics;

static class MillChecks
{
    const string Vault="""
        {"Version":1,"Place":3,"X":297,"Y":227,"Facing":"n","Armed":true,"Quest":true,
         "Coins":3,"Mill":{"Room":2,"X":240,"Y":208,"Weight":111,"Drain":72,"Map":true}}
        """;
    static readonly Lazy<string> shrine=new(()=>{
        var state=System.Text.Json.Nodes.JsonNode.Parse(Visit.Resume(Vault).Save());
        state["Mill"]["Room"]=5;state["Mill"]["Y"]=211;
        return state.ToJsonString();
    });
    /// <summary>A save at the door of Aldren's room, with what a traveller carries by then.</summary>
    internal static Visit Door()
    {
        var visit=Visit.Resume(shrine.Value);
        if(visit.Shrine==null || visit.Gear.Item(Inventory.WeaponSlot)=="")throw new Exception("The start is not in front of Aldren with a weapon");
        return visit;
    }
    internal static void WriteStart(string file)=>System.IO.File.WriteAllText(file,Door().Save());
    public static void Run()
    {
        var visit=Visit.Resume(Vault);
        for(int i=0;i<1200 && visit.Mill.Room==2;i++)visit.Step(1f/60,-Vector2.UnitY,false);
        if(visit.Mill.Room!=0 || visit.Progress.Deaths!=1 || !visit.Mill.Map)
            throw new Exception("Vault bypass or lost chart on death");
        if(visit.Progress.Killers.Count!=1)
            throw new Exception("The rusty sword forgot its killer");
        visit=Visit.Resume(Vault);
        MillProof.Fight(visit);
        for(int i=0;i<600 && visit.Mill.Room==2;i++)
            visit.Step(1f/60,new Vector2(Math.Clamp(240-visit.Mill.X,-1,1),-1),false);
        while(visit.Transitioning)visit.Step(1f/60,Vector2.Zero,false);
        if(visit.Mill.Room!=3 || !visit.Progress.Mudbell)throw new Exception("Vault gate");
        visit.Progress.Killers.Add("Mudbell");
        visit=Visit.Resume(visit.Save());
        if(!visit.Progress.Killers.SetEquals(new[]{"Mudbell"}))throw new Exception("The rusty sword lost its memory in a save");
        MillProof.Fight(visit);
        if(!Visit.Resume(visit.Save()).Hero.Fight.Cleared)throw new Exception("Gallery did not stay clear");
        void North(){
            int room=visit.Mill.Room;
            for(int i=0;i<600 && visit.Mill.Room==room;i++)
                visit.Step(1f/60,new Vector2(Math.Clamp(240-visit.Mill.X,-1,1),-1),false);
            for(int i=0;i<100 && visit.Transitioning;i++)visit.Step(1f/60,Vector2.Zero,false);
            if(visit.Mill.Room!=room+1)throw new Exception("No north exit");
        }
        North();
        if(visit.Hero.Fight.Kind(visit.Copy.Body)!="Rootling")throw new Exception("The axe doesn't know the wooden copy");
        MillProof.Fight(visit);
        North();
        MillProof.Aldren(visit);
        Console.WriteLine($"PASS mill combat, death, chart, gates and reload with {visit.Hero.Hearts} hearts");
    }
}
