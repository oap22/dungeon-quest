using Godot;
using System;

// Relics, tools and blessings. Each one has a fixed place, like the gear.
public partial class Room
{
    static readonly string[] relicPlaces={"relic-spring","relic-growth","relic-flame","relic-tides","relic-memory","relic-winter","relic-valor"},
        toolPlaces={"lantern","hammer","hook","greaves"};
    const int BlessingPlaces=8;
    int relic;
    static Rect2I RelicCell(int i)=>i<relicPlaces.Length?new(40+i*32,67,26,26):new(40+(i-relicPlaces.Length)*32,114,26,26);
    Visit.Find Kept(int i)
    {
        bool boon=i<relicPlaces.Length;
        string icon=boon?relicPlaces[i]:toolPlaces[i-relicPlaces.Length];
        return Array.Find(visit.Keepsakes(),find=>find.Icon==icon && find.Kind==Visit.FindKind.Boon==boon);
    }
    void BrowseRelics(int dx,int dy)
    {
        bool tool=relic>=relicPlaces.Length;
        int first=tool?relicPlaces.Length:0,count=tool?toolPlaces.Length:relicPlaces.Length,at=(relic-first+dx+count)%count;
        relic=dy==0?first+at:tool?at:relicPlaces.Length+Math.Min(at,toolPlaces.Length-1);
    }
    void UseRelic()
    {
        if(Kept(relic) is not {Kind:Visit.FindKind.Boon} kept)return;
        notice=visit.Choose(kept.Title)?"":"This relic sleeps for now";
    }
    void DrawRelics()
    {
        TextAt(40,54,"RELICS",11,"ffdb99");TextAt(40+Width("RELICS")+8,54,"one at a time");
        TextAt(40,101,"TOOLS",11,"ffdb99");TextAt(40+Width("TOOLS")+8,101,"always with you");
        TextAt(40,148,"BLESSINGS",11,"ffdb99");
        for(int i=0;i<relicPlaces.Length+toolPlaces.Length;i++){
            var kept=Kept(i);
            Cubby(RelicCell(i),kept?.Icon??"",i==relic,kept!=null && visit.Boon==kept.Title);
        }
        for(int i=0;i<BlessingPlaces;i++)Cubby(new(40+i*28,161,26,26),"",false);
        Rim(new(272,56,166,155),"805036","241b21");
        var chosen=Kept(relic);
        if(chosen==null)TextAt(280,64,"Not found yet",11,FaintInk);
        else{
            int y=64;
            foreach(var line in Wrap(chosen.Title,148)){TextAt(280,y,line,11,"ffdb99");y+=12;}
            y+=4;
            foreach(var line in Wrap(chosen.Effect,148)){TextAt(280,y,line);y+=12;}
            if(visit.Boon==chosen.Title)TextAt(280,y+4,"In use",11,"77dbcc");
        }
        if(notice!="")TextAt(54,225,notice);
        else if(chosen?.Kind==Visit.FindKind.Boon && visit.Boon!=chosen.Title)Hint(("A","Enter","Use this relic"),("B","Backspace","Close"));
        else Hint(("B","Backspace","Close"));
    }
}
