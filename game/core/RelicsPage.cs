using Godot;
using System;

// Relics, tools and blessings. Each one has a fixed place, like the gear.
public partial class Room
{
    static readonly string[] relicPlaces={"relic-spring","relic-growth","relic-flame","relic-tides","relic-memory","relic-winter","relic-valor"},
        toolPlaces={"lantern","hammer","hook","greaves"};
    static int FirstBlessing=>relicPlaces.Length+toolPlaces.Length;
    static int RelicPlaces=>FirstBlessing+Visit.Blessings.Length;
    // The first place of each row, and one more for the end.
    static int[] RelicRows=>new[]{0,relicPlaces.Length,FirstBlessing,RelicPlaces};
    int relic;
    static Rect2I RelicCell(int i)=>i<relicPlaces.Length?new(40+i*32,67,26,26):i<FirstBlessing?new(40+(i-relicPlaces.Length)*32,114,26,26):
        new(40+(i-FirstBlessing)*28,161,26,26);
    Visit.Blessing Gifted(int i)=>i>=FirstBlessing && Array.IndexOf(visit.Earned,Visit.Blessings[i-FirstBlessing])>=0?Visit.Blessings[i-FirstBlessing]:null;
    Visit.Find Kept(int i)
    {
        if(i>=FirstBlessing)return null;
        bool boon=i<relicPlaces.Length;
        string icon=boon?relicPlaces[i]:toolPlaces[i-relicPlaces.Length];
        return Array.Find(visit.Keepsakes(),find=>find.Icon==icon && find.Kind==Visit.FindKind.Boon==boon);
    }
    void BrowseRelics(int dx,int dy)
    {
        int row=Array.FindLastIndex(RelicRows,first=>first<=relic),at=relic-RelicRows[row],next=(row+dy+3)%3;
        int count=RelicRows[next+1]-RelicRows[next];
        relic=RelicRows[next]+(dy==0?(at+dx+count)%count:Math.Min(at,count-1));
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
        for(int i=0;i<FirstBlessing;i++){
            var kept=Kept(i);
            Cubby(RelicCell(i),kept?.Icon??"",i==relic,kept!=null && visit.Boon==kept.Title);
        }
        if(visit.ChoosesBlessings)TextAt(40+Width("BLESSINGS")+8,148,"choose at an inn");
        for(int i=FirstBlessing;i<RelicPlaces;i++){
            var gift=Gifted(i);
            Cubby(RelicCell(i),gift==null?"":Visit.BlessingIcon(gift.From),i==relic,gift!=null && Array.IndexOf(visit.Carrying,gift)>=0);
        }
        Rim(new(272,56,166,155),"805036","241b21");
        var chosen=Kept(relic);
        if(Gifted(relic) is {} blessing){
            TextAt(280,64,blessing.Name,11,"ffdb99");
            int y=80;
            foreach(var line in Wrap(blessing.Effect,148)){TextAt(280,y,line);y+=12;}
            if(Array.IndexOf(visit.Carrying,blessing)>=0)TextAt(280,y+4,"You carry it",11,"77dbcc");
        }
        else if(chosen==null)TextAt(280,64,"Not found yet",11,FaintInk);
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
