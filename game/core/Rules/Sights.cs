using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

// Things to look at, people to talk to and small things to pick up. Each chapter adds its own.
public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        // Small things from the road, such as the warm stone.
        public HashSet<string> Found {get;set;}=new();
    }
    /// <summary>Something that answers when the traveller stops beside it.</summary>
    /// <param name="Tell">The lines. "Name|line" is said by that name, and a plain line by the traveller. True means heard before.</param>
    /// <param name="Art">The walking picture of a person. Empty for a thing.</param>
    /// <param name="Note">What the journal keeps, or an empty line.</param>
    /// <param name="There">Whether it answers now. A person who does not answer still stands there.</param>
    /// <param name="Here">Whether it is there at all. Somebody who comes and goes stands beside the road and never blocks it.</param>
    internal sealed record Sight(string Name,string Area,Vector2 At,float Reach,Func<Visit,bool,string[]> Tell,string Art="",
        Func<Visit,string> Note=null,Func<Visit,bool> There=null,Func<Visit,bool> Here=null)
    {
        internal bool Stands(Visit visit)=>Here?.Invoke(visit)!=false;
    }
    internal static readonly List<Sight> Sights=new();
    /// <summary>A small thing that lies on the road or in a hall until somebody takes it.</summary>
    internal sealed record Oddment(string Name,string Area,Vector2 At,string[] Lines,string Note);
    internal static readonly List<Oddment> Oddments=new();
    internal bool Holds(string oddment)=>Progress.Found.Contains(oddment);

    Oddment OddmentHere
    {
        get{
            foreach(var o in Oddments)if(o.Area==Progress.Area && !Holds(o.Name) && Vector2.Distance(Feet,o.At)<30)return o;
            return null;
        }
    }
    Sight SightHere()
    {
        Sight best=null;
        float near=float.MaxValue;
        foreach(var one in Sights){
            float far=one.Area==Progress.Area?Vector2.Distance(Feet,one.At):float.MaxValue;
            if(far<one.Reach && far<near && one.There?.Invoke(this)!=false && one.Stands(this)){best=one;near=far;}
        }
        return best;
    }
    /// <summary>The name of what can be looked at from here. Nobody looks around in the middle of a fight.</summary>
    string SightNear()
    {
        if(Map!=Place.Country || Chamber is not null && Hero.Fight?.Cleared==false)return "";
        return OddmentHere is {} thing?"Take the "+thing.Name:SightHere()?.Name??"";
    }
    bool SightStory(string who)
    {
        if(OddmentHere is {} thing && who=="Take the "+thing.Name){
            Progress.Found.Add(thing.Name);
            foreach(string line in thing.Lines)Say("Traveller",line);
            return true;
        }
        if(SightHere() is not {} sight || sight.Name!=who)return false;
        foreach(string line in sight.Tell(this,HeardFrom(who)))
            if(line.Split('|') is {Length:2} said)Say(said[0],said[1]);else Say("Traveller",line);
        Progress.Asked.Add(who);
        return true;
    }
    static bool KnownSight(string who)=>Sights.Exists(s=>s.Name==who);
    IEnumerable<string> SightNotes()
    {
        foreach(var thing in Oddments)if(Holds(thing.Name) && thing.Note!="")yield return thing.Note;
        var told=new HashSet<string>();
        foreach(var sight in Sights)
            if(sight.Note!=null && HeardFrom(sight.Name) && sight.Note(this) is {Length:>0} note && told.Add(note))yield return note;
    }
    void ValidateSights()
    {
        if(Progress.Found==null || Progress.Found.Any(name=>!Oddments.Exists(o=>o.Name==name)))
            throw new InvalidDataException("Unknown find in the pack");
    }
}
