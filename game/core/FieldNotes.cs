using Godot;
using System;
using System.IO;
using System.Linq;

public partial class Room
{
    static readonly Page[] chapterTabs={Page.Gear,Page.Relics,Page.Map,Page.Journal,Page.System};
    protected override Page[] Tabs=>chapterTabs;
    protected override Inventory Items=>visit.Gear;
    protected override string Location=>visit.Current?.Name ?? (visit.Map==Visit.Place.Dark?"":visit.Map==Visit.Place.Road?"Forest road":visit.Map==Visit.Place.Mill?"Old Mill":visit.Map==Visit.Place.Riverside?"Mill road":"Willowbrook");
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
    }
    protected override void WeaponChanged()=>visit.Hero.CancelSwing();
    protected override void MenuVisibility(bool open)
    {
        attack=talk=stickHeld=guardRaised=false;
        BackExtra();
        select=journalRow=0;
    }
    protected override void DrawCurrency()
    {
        // The purse hangs over the detail panel.
        string coins=visit.Coins.ToString();
        int x=264-Width(coins);
        TextAt(x,54,coins);
        Icon("coin",x-9,60);
    }
    protected override string Description(string id)=>id=="potion"?$"Gives two hearts back. {visit.Filled} of {visit.Bottles} bottles filled.":
        id=="rapier" && visit.Progress.Blessed?"The plate has a name again. Answer a blow.":Inventory.Text(id);
    protected override void Consume(string id)
    {
        if(visit.Consume(id))return;
        notice=id=="apple"?"You keep it for the road":visit.Locked?"Finish the scene first":"Your hearts are full";
    }
    protected override void TextAt(int x,int y,string text,int size=11,string color="f5e4bf")
    {
        Print(x,y+2,text,color switch{"f5e4bf"=>"type",DarkInk=>"dark",FaintInk=>"faint",_=>"gold"});
    }
    protected override void LayText(int x,int y,string text,string tone)=>PrintOn(board,text,x,y,tone);
    protected override void LayFace(string name,int x,int y)=>Portrait(name,x,y,board);

    protected override int TextWidth(string text)=>Width(text);
    protected override string[] Lines(string text,int width)=>Wrap(text,width).ToArray();
    int journalRow,notePage,noteLimit;
    bool reading;
    const int VisibleEntries=5,ReaderRows=9;
    static Rect2I NoteRect(int i)=>new(49,80+i*25,372,23);
    static int WindowStart(int index,int count,int rows)=>Math.Clamp(index-rows/2,0,Math.Max(0,count-rows));
    protected override bool BackExtra()
    {
        bool open=LeaveSystem() || reading;
        reading=false;
        notePage=0;
        return open;
    }
    protected override void ClickExtra(Vector2I p,bool click)
    {
        if(page==Page.Relics){
            for(int i=0;i<RelicPlaces;i++)if(RelicCell(i).HasPoint(p)){
                if(relic!=i)notice="";
                relic=i;
                if(click)PressExtra();
            }
            return;
        }
        if(!click)return;
        if(page==Page.System){ClickSystem(p);return;}
        if(page!=Page.Journal)return;
        if(reading){
            if(p.Y is >=80 and <205)BrowseExtra(0,p.Y<142?-1:1);
            return;
        }
        int count=Speakers().Length+visit.Topics().Length,first=WindowStart(journalRow,count,VisibleEntries);
        for(int i=0;i<VisibleEntries && first+i<count;i++)if(NoteRect(i).HasPoint(p)){
            journalRow=first+i;
            reading=true;
            return;
        }
    }
    protected override void BrowseExtra(int dx,int dy)
    {
        if(page==Page.Relics)BrowseRelics(dx,dy);
        else if(page==Page.System)BrowseSystem(dx,dy);
        else if(reading)notePage=Math.Clamp(notePage+dy+dx*ReaderRows,0,noteLimit);
        else if(dx>0)reading=true;
        else{
            int count=visit.Topics().Length+Speakers().Length;
            journalRow=(journalRow+dy+count)%count;
        }
    }
    protected override void PressExtra()
    {
        notice="";
        if(page==Page.Relics)UseRelic();
        else if(page==Page.System)PressSystem();
        else reading=true;
    }
    protected override void SecondExtra(){if(page==Page.System)SecondSystem();}
    IGrouping<string,Visit.Quote>[] Speakers()=>visit.Heard.Select(Visit.Source)
        .Where(q=>q.Chapter==Visit.ChapterNumber).GroupBy(q=>q.Speaker).ToArray();
    void ScrollMark(int x,int y,int h,int offset,int total,int rows)
    {
        if(total<=rows)return;
        int thumb=Math.Max(5,h*rows/total);
        Ink(new(x,y,2,h),"644435");
        Ink(new(x,y+(h-thumb)*offset/(total-rows),2,thumb),"efbc72");
    }
    protected override void DrawExtra()
    {
        if(page==Page.Relics){DrawRelics();return;}
        if(page==Page.System){DrawSystem();return;}
        Rim(new(40,56,400,155),"805036","241b21");
        var speakers=Speakers();
        var topics=visit.Topics();
        string Name(int i)=>i<topics.Length?topics[i].Name:speakers[i-topics.Length].Key=="Stranger"?"???":speakers[i-topics.Length].Key;
        var entries=topics.Select(t=>t.Lines).Concat(speakers.Select(p=>p.Select(q=>q.Text).ToArray())).ToArray();
        void Diamond2(int x,int y,string color){for(int k=-3;k<=3;k++){int w=3-Math.Abs(k);Ink(new(x-w,y+k,2*w+1,1),color);}}
        journalRow=Math.Min(journalRow,entries.Length-1);
        if(!reading){
            TextAt(56,60,$"CHAPTER {visit.StoryChapter}    /    {visit.StoryName}",11,"ffdb99");
            Ink(new(52,74,375,1),"71513f");
            int first=WindowStart(journalRow,entries.Length,VisibleEntries);
            for(int i=first;i<Math.Min(first+VisibleEntries,entries.Length);i++){
                var r=NoteRect(i-first);
                int y=r.Position.Y+5;
                if(i==journalRow)Rim(r,"ca884c","54332b");
                // Pages have a gold mark. People have a small grey one.
                if(i<topics.Length)Diamond2(60,y+5,i==0?"ffe28a":"d99a4c");
                else Ink(new(59,y+4,3,3),"8d8791");
                if(i==topics.Length && i>first)Ink(new(52,r.Position.Y-2,375,1),"71513f");
                TextAt(70,y,Short(Name(i),87),11,i<topics.Length?"ffdb99":"f5e4bf");
                TextAt(164,y,Short(entries[i][0],246));
            }
            ScrollMark(429,81,121,first,entries.Length,VisibleEntries);
            Hint(("A","Enter","Read"),("B","Backspace","Close"));
            return;
        }
        if(journalRow>=topics.Length)Face(speakers[journalRow-topics.Length].Key,78,97);
        else Icon("map",78,97);
        string title=Name(journalRow);
        TextAt(116,61,Short(title,300),11,"ffda79");
        Ink(new(116,75,304,1),"71513f");
        var content=entries[journalRow].AsEnumerable();
        if(Width(title)>300)content=content.Prepend(title);
        var lines=content.SelectMany(entry=>Wrap(entry,292).Select((line,i)=>(line,first:i==0))).ToArray();
        noteLimit=Math.Max(0,lines.Length-ReaderRows);
        notePage=Math.Min(noteLimit,notePage);
        int top=81;
        foreach(var (line,first) in lines.Skip(notePage).Take(ReaderRows)){
            if(first)Ink(new(116,top+4,4,4),"d9a15b");
            TextAt(127,top,line);
            top+=14;
        }
        ScrollMark(429,81,121,notePage,lines.Length,ReaderRows);
        string side=keys?"Arrows":"D-pad";
        if(noteLimit>0)Hint((side,side,"Scroll"),("B","Backspace","Back"));else Hint(("B","Backspace","Back"));
    }

    protected override void DrawMap()
    {
        var m=visit.Mill;
        bool hall=visit.Chamber!=null,mill=visit.Map==Visit.Place.Mill && m.Room>=0;
        if(visit.Forgetting>0){
            Rim(new(40,58,400,152),"ac713f","211925");
            TextAt(150,130,"You can't remember this place.");
            TextAt(53,225,"LB / RB   Tabs      B   Inventory");
            return;
        }
        if(!hall && !mill){DrawRegion();return;}
        Rim(new(40,58,245,152),"ac713f","211925");
        Rim(new(290,58,150,152),"805036","241b21");
        if(hall)DrawRooms(visit.Chart(),visit.Temple.Name);
        else{
            var rooms=Enumerable.Range(0,7).Select(i=>new DungeonChart.Room(i,i==6?1:0,i==6?-1:-i,(visit.Progress.MillVisits & 1<<i)!=0)).ToArray();
            var doors=Enumerable.Range(0,5).Select(i=>new DungeonChart.Door(i,i+1)).Append(new DungeonChart.Door(1,6)).ToArray();
            DrawRooms(new DungeonChart(rooms,doors,m.Room,m.Map).Visible(),"Old Mill");
            if(m.Map && !visit.Progress.Cache){
                Icon("coin",189,167);
                TextAt(299,191,"Coin   Treasure");
            }
        }
        Hint(("B","Backspace","Close"));
    }
}
