using System;
using System.Linq;
using Godot;

public partial class Room
{
    partial void CheckWealdView(string directory)
    {
        // A sign without a drawing is printed as a question mark.
        foreach(char c in "()\"';:=*#%+-.,!?/&0123456789")
            if(Glyph(c)!=c)throw new Exception("No drawing for "+c);
        var before=visit;
        visit=Visit.Peek(before.Save(),"elderhollow",new(497,250),false);
        visit.Step(1f/60,default,true);
        if(visit.Speaker!="Elowen" || visit.Options.Length!=3 || visit.Options.Any(o=>o.Text.Any(c=>c!=' ' && Glyph(c)!=c)))
            throw new Exception("Elowen's answers");
        Render();
        if(frame.SavePng(System.IO.Path.Combine(directory,"elowen-answers.png"))!=Error.Ok)throw new Exception("Elowen capture");
        visit=before;
        // Every place on the chart has room for its name.
        foreach(var spot in Visit.Spots.Values)
            if(Wrap(spot.Name,NameWidth) is var lines && (lines.Count>2 || string.Join(' ',lines)!=spot.Name))
                throw new Exception("Chart name "+spot.Name);
        GD.Print("PASS brackets, Elowen's answers and chart names");
    }
}
