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
        BackExtra();
        select=journalRow=0;
    }
    protected override void DrawCurrency()
    {
        string coins=visit.Coins.ToString();
        int x=435-Width(coins);
        ItemIcons.Draw(board,"coin",x-12,60);
        TextAt(x,54,coins);
    }
    protected override Keepsake[] Keepsakes=>visit.Keepsakes().Select(find=>new Keepsake(find.Icon,find.Title,find.Effect)).ToArray();
    protected override string Description(string id)=>id switch {
        "potion"=>$"H / X   +2 hearts   {visit.Filled}/{visit.Bottles} filled",
        "map"=>"A chart of the old mill.",
        _=>Inventory.Description(id)
    };
    protected override void TextAt(int x,int y,string text,int size=11,string color="f5e4bf")
    {
        if(y==225 && Width(text)>374)text=string.Join(" ",text.Split(' ',StringSplitOptions.RemoveEmptyEntries));
        PrintOn(board,text,x,y+2,color=="f5e4bf"?"type":"gold");
    }

    protected override int TextWidth(string text)=>Width(text);
    protected override void DescriptionAt(string text)
    {
        int y=DescriptionTop;
        foreach(var line in Wrap(text,189)){TextAt(242,y,line);y+=12;}
    }
    int journalRow,setting,notePage,noteLimit;
    bool reading,guide;
    const int VisibleEntries=5,ReaderRows=9;
    static Rect2I NoteRect(int i)=>new(49,80+i*25,372,23);
    static int WindowStart(int index,int count,int rows)=>Math.Clamp(index-rows/2,0,Math.Max(0,count-rows));
    protected override bool BackExtra()
    {
        bool open=reading || guide;
        reading=guide=false;
        notePage=0;
        return open;
    }
    protected override void ClickExtra(Vector2I p)
    {
        if(page==Page.Chest){ClickChest(p);return;}
        if(page==Page.Settings){
            if(guide)return;
            for(int i=0;i<4;i++)if(SettingRect(i).HasPoint(p)){
                setting=i;
                BrowseExtra(i!=3 && p.X is >=245 and <320?-1:1,0);
                return;
            }
        }
        if(page!=Page.Journal)return;
        if(reading){
            if(p.Y is >=80 and <205)BrowseExtra(0,p.Y<142?-1:1);
            return;
        }
        int count=Speakers().Length+1,first=WindowStart(journalRow,count,VisibleEntries);
        for(int i=0;i<VisibleEntries && first+i<count;i++)if(NoteRect(i).HasPoint(p)){
            journalRow=first+i;
            reading=true;
            return;
        }
    }
    protected override void BrowseExtra(int dx,int dy)
    {
        if(page==Page.Chest){BrowseChest(dx,dy);return;}
        if(page==Page.Journal){
            if(reading)notePage=Math.Clamp(notePage+dy+dx*ReaderRows,0,noteLimit);
            else if(dy==0 && dx>=0)reading=true;
            else{
                int count=1+Speakers().Length;
                journalRow=(journalRow+dy+count)%count;
            }
        }else if(!guide){
            setting=(setting+dy+4)%4;
            if(setting==3 && dx>0)guide=true;
            else if(dx!=0)ChangeSetting(dx);
        }
    }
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
        if(page==Page.Chest){DrawChest();return;}
        if(page==Page.Settings){DrawSettings();return;}
        Rim(new(40,56,400,155),"805036","241b21");
        var speakers=Speakers();
        string Name(int i)=>i==0?"Quest notes":speakers[i-1].Key=="Stranger"?"???":speakers[i-1].Key;
        var notes=visit.Notes;
        var entries=speakers.Select(s=>s.Select(q=>q.Text).ToArray()).Prepend(notes).ToArray();
        if(!reading){
            TextAt(56,60,$"CHAPTER {visit.StoryChapter}    /    {visit.StoryName}",11,"ffdb99");
            Ink(new(52,74,375,1),"71513f");
            int first=WindowStart(journalRow,entries.Length,VisibleEntries);
            for(int i=first;i<Math.Min(first+VisibleEntries,entries.Length);i++){
                var r=NoteRect(i-first);
                int y=r.Position.Y+5;
                if(i==journalRow)Rim(r,"ca884c","54332b");
                Ink(new(58,y+4,4,4),i==journalRow?"ffda79":"835434");
                TextAt(70,y,Short(Name(i),87),11,"ffdb99");
                TextAt(164,y,Short(entries[i][0],246));
            }
            ScrollMark(429,81,121,first,entries.Length,VisibleEntries);
            TextAt(53,225,"Up / Down   Browse      A / Enter   Read      B   Inventory");
            return;
        }
        if(journalRow>0)Portrait(speakers[journalRow-1].Key,78,97,board);
        else ItemIcons.Draw(board,"map",78,97);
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
        TextAt(53,225,noteLimit>0?"Up / Down   Scroll      Left / Right   Page      B   Back":"B / Backspace   Back");
    }

    Image areaMap;
    Vector2I areaPin;
    void PrepareAreaMap()
    {
        // Only the area being visited. Interiors use their visible room.
        bool bridge=visit.Map==Visit.Place.Bridge,green=visit.Map==Visit.Place.Green;
        Image source=green?Willowbrook().Image:bridge?art["river"]:frame.Image;
        areaMap=source.GetRegion(new Rect2I(Vector2I.Zero,source.GetSize()));
        if(bridge)foreach(string key in terrain.Skip(1).Append("shade").Append("yard"))
            areaMap.BlendRect(art[key],new Rect2I(Vector2I.Zero,art[key].GetSize()),Vector2I.Zero);
        Vector2 feet=visit.Map==Visit.Place.Mill?new(visit.Mill.X,visit.Mill.Y):new(visit.Feet.X,visit.Feet.Y);
        if(!green && !bridge)feet-=new Vector2(cx+View.Left,cy+View.Top);
        float scale=Math.Min(225f/source.GetWidth(),134f/source.GetHeight());
        Vector2I size=(Vector2I)((Vector2)source.GetSize()*scale);
        // Average each block, so roofs and paths survive the small scale.
        var world=new Canvas(areaMap);
        // Plates hold daylight. The chart shows the hour outside.
        if(green || bridge){
            var sky=Sky();
            world.Grade(sky.Red,sky.Green,sky.Blue);
        }
        Canvas.Forget(areaMap);
        areaMap=Image.CreateEmpty(size.X,size.Y,false,Image.Format.Rgba8);
        for(int y=0;y<size.Y;y++)for(int x=0;x<size.X;x++){
            int left=x*world.Width/size.X,right=Math.Max(left+1,(x+1)*world.Width/size.X);
            int top=y*world.Height/size.Y,bottom=Math.Max(top+1,(y+1)*world.Height/size.Y);
            Vector3 sum=Vector3.Zero;
            for(int j=top;j<bottom;j++)for(int i=left;i<right;i++){var c=world.GetPixel(i,j);sum+=new Vector3(c.R,c.G,c.B);}
            sum/=(right-left)*(bottom-top);
            areaMap.SetPixel(x,y,new(sum.X,sum.Y,sum.Z));
        }
        areaPin=new Vector2I(162,134)-size/2+(Vector2I)(feet*scale);
    }
    protected override void DrawMap()
    {
        Rim(new(40,58,245,152),"ac713f","211925");
        Rim(new(290,58,150,152),"805036","241b21");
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
            Parchment(new(44,62,237,144));
            var sheet=new Rect2I(new Vector2I(162,134)-size/2,size);
            Ink(new(sheet.Position+Vector2I.One*2,size),"8a5f3b");
            Ink(sheet.Grow(1),"4a2c28");
            board.BlitRect(areaMap,new(Vector2I.Zero,size),new Vector2I(162,134)-size/2);
            Pin(areaPin.X,areaPin.Y);
            TextAt(296,72,Location,12,"ffdb99");
            TextAt(296,96,"Current area");
            bool region=visit.Progress.RegionMap && visit.Map is Visit.Place.Inn or Visit.Place.Green or Visit.Place.Bridge;
            if(!region){Pin(302,137);TextAt(315,131,"You are here");}
            else{
                Rim(new(293,119,144,88),"9a6440","3a2526");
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
        TextAt(53,225,"LB / RB   Tabs      B   Inventory");
    }
}
