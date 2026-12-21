using Godot;
using System;
using System.IO;
using System.Linq;

public partial class Room
{
    static readonly Page[] chapterTabs={Page.Inventory,Page.Journal,Page.Map,Page.Saves,Page.Settings};
    static readonly Page[] innTabs=chapterTabs.Append(Page.Chest).ToArray();
    protected override Page[] Tabs=>visit.AtInn?innTabs:chapterTabs;
    protected override Inventory Items=>visit.Gear;
    protected override string Location=>visit.Current?.Name ?? (visit.Map==Visit.Place.Mill?"Old Mill":visit.Map==Visit.Place.Riverside?"Mill road":"Willowbrook");
    protected override string Detail=>$"Chapter {visit.StoryChapter}";
    // Keep manual saves separate from the three automatic checkpoints and autosave.
    protected override string SlotFile(int index)=>ChapterFile(index+4);
    protected override Inventory Preview(string file)=>Visit.Resume(File.ReadAllText(file)).Gear;
    protected override void Store(string file)=>Visit.WriteSave(file,visit.Save());
    protected override void Restore(string file)
    {
        visit=Visit.Resume(File.ReadAllText(file));
        mill=null;
        lastArea=-1;
        lastSave=null;
        journalRow=0;
        areaMap?.Dispose();areaMap=null;
    }
    protected override void WeaponChanged()=>visit.Hero.CancelSwing();
    protected override void MenuVisibility(bool open)
    {
        areaMap?.Dispose();areaMap=null;
        attack=talk=stickHeld=false;
        select=journalRow=notePage=0;
    }
    protected override void DrawCurrency()
    {
        ItemIcons.Draw(board,"coin",416,85);
        TextAt(426,81,visit.Coins.ToString());
    }
    protected override string Description(string id)=>id switch {
        "potion"=>$"H / X   +2 hearts   {visit.Filled}/{visit.Bottles} filled",
        "map"=>"A chart of the old mill.",
        _=>Inventory.Description(id)
    };
    protected override void TextAt(int x,int y,string text,int size=11,string color="f5e4bf")
        =>PrintOn(board,text,x,y+2,color=="f5e4bf"?"type":"gold");

    int journalRow,setting,notePage,notePages=1;
    protected override void BrowseExtra(int dx,int dy)
    {
        if(page==Page.Chest){BrowseChest(dx,dy);return;}
        if(page==Page.Journal){
            int count=1+Speakers().Length;
            journalRow=(journalRow+dy+count)%count;
            notePage=dy!=0?0:(notePage+notePages+dx)%notePages;
        }else{
            setting=(setting+dy+3)%3;
            if(dx!=0)ChangeSetting(dx);
        }
    }
    const int ChapterNumber=Visit.ChapterNumber;
    IGrouping<string,Visit.Quote>[] Speakers()=>visit.Heard.Select(Visit.Source)
        .Where(q=>q.Chapter==ChapterNumber).GroupBy(q=>q.Speaker).ToArray();
    protected override void DrawExtra()
    {
        if(page==Page.Chest){DrawChest();return;}
        if(page==Page.Settings){DrawSettings();return;}
        Rim(new(39,54,401,158),"805036","281e23");
        var speakers=Speakers();
        TextAt(43,56,$"CHAPTER {visit.StoryChapter}    /    {visit.StoryName}",11,"ffdb99");
        Ink(new(151,73,1,132),"71513f");
        for(int i=0;i<=speakers.Length;i++){
            int y=80+i*21;
            string name=i==0?"Quest notes":speakers[i-1].Key;
            if(name=="Stranger")name="???";
            if(i==journalRow)Rim(new(41,y-3,100,18),"ffda79","644435");
            TextAt(50,y,name,11,i==journalRow?"ffda79":"f5e4bf");
        }
        var entries=journalRow==0?visit.Notes:speakers[journalRow-1].Select(q=>q.Text);
        int top=78;
        if(journalRow>0){
            var who=speakers[journalRow-1].Key;
            Portrait(who,188,95,board);
            TextAt(221,88,who=="Stranger"?"???":who.ToUpperInvariant(),11,"ffda79");
            Ink(new(221,104,208,1),"71513f");
            top=125;
        }
        var lines=entries.SelectMany(entry=>Wrap(entry,255).Select((line,i)=>(line,first:i==0))).ToArray();
        int rows=(208-top)/12;
        notePages=Math.Max(1,(lines.Length+rows-1)/rows);
        notePage=Math.Min(notePage,notePages-1);
        foreach(var (line,first) in lines.Skip(rows*notePage).Take(rows)){
            if(first)Ink(new(163,top+4,4,4),"d9a15b");
            TextAt(174,top,line);
            top+=12;
        }
        TextAt(40,225,notePages>1?$"Left / Right   Page {notePage+1} of {notePages}     Up / Down   Speaker":"D-pad   Browse      LB / RB   Tabs      B   Inventory");
    }

    Image areaMap;
    Vector2I areaPin;
    void PrepareAreaMap()
    {
        // Only the area being visited. Interiors use their visible room.
        bool bridge=visit.Map==Visit.Place.Bridge,green=visit.Map==Visit.Place.Green;
        Image source=green?art["meadow"]:bridge?art["river"]:frame;
        areaMap=source.GetRegion(new Rect2I(Vector2I.Zero,source.GetSize()));
        if(bridge)foreach(string key in terrain.Skip(1).Append("shade").Append("yard"))
            areaMap.BlendRect(art[key],new Rect2I(Vector2I.Zero,art[key].GetSize()),Vector2I.Zero);
        Vector2 feet=visit.Map==Visit.Place.Mill?new(visit.Mill.X,visit.Mill.Y):new(visit.Feet.X,visit.Feet.Y);
        if(!green && !bridge)feet-=new Vector2(cx,cy);
        float scale=Math.Min(235f/source.GetWidth(),144f/source.GetHeight());
        Vector2I size=(Vector2I)((Vector2)source.GetSize()*scale);
        areaMap.Resize(size.X,size.Y,Image.Interpolation.Nearest);
        areaPin=new Vector2I(162,134)-size/2+(Vector2I)(feet*scale);
    }
    protected override void DrawMap()
    {
        Rim(new(40,58,245,152),"ac713f","211925");
        var m=visit.Mill;
        if(visit.Chamber!=null)DrawRooms(visit.Chart(),visit.Temple.Name);
        else if(visit.Map==Visit.Place.Mill && m.Room>=0){
            var rooms=Enumerable.Range(0,7).Select(i=>new DungeonChart.Room(i,i==6?1:0,i==6?-1:-i,(visit.Progress.MillVisits & 1<<i)!=0)).ToArray();
            var doors=Enumerable.Range(0,5).Select(i=>new DungeonChart.Door(i,i+1)).Append(new DungeonChart.Door(1,6)).ToArray();
            DrawRooms(new DungeonChart(rooms,doors,m.Room,m.Map).Visible(),"Old Mill");
            if(m.Map && !visit.Progress.Cache){
                ItemIcons.Draw(board,"coin",189,167);
                TextAt(299,191,"Coin   Treasure");
            }
        }else{
            if(areaMap==null)PrepareAreaMap();
            var size=areaMap.GetSize();
            board.BlitRect(areaMap,new(Vector2I.Zero,size),new Vector2I(162,134)-size/2);
            Pin(areaPin.X,areaPin.Y);
            TextAt(296,72,Location,12,"ffdb99");
            TextAt(296,96,"Current area");
            Pin(302,137);TextAt(315,131,"You are here");
            if(visit.Progress.RegionMap && visit.Map is Visit.Place.Inn or Visit.Place.Green or Visit.Place.Bridge){
                Ink(new(294,120,145,88),"51322e");
                Ink(new(296,122,141,84),"815438");
                TextAt(302,129,"Weald",11,"ffdb99");
                TextAt(393,129,"Peaks",11,"ffdb99");
                for(int i=0;i<34;i++){
                    Ink(new(332+i,144+i/2,2,2),"d4b574");
                    Ink(new(400-i,144+i/2,2,2),"d4b574");
                }
                Ink(new(365,160,3,22),"d4b574");
                Ink(new(299,170,135,4),"5c9baa");
                for(int i=0;i<5;i++)Ink(new(361,167+i*2,11,1),"ecc18c");
                TextAt(335,185,"Willowbrook",11,"ffdb99");
            }
        }
        TextAt(40,225,"LB / RB   Tabs      B   Inventory");
    }
}
