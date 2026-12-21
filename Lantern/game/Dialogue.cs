using Godot;
using System;
using System.Collections.Generic;

public partial class Room
{
    readonly Dictionary<char,(int left,int width)> metrics=new();
    void MeasureFont()
    {
        // The tavern font has no numerals. Reuse the menu's five-column digits.
        foreach(string key in new[]{"type","dark","gold"}){
            var ink=new Color(key switch {"type"=>"fff1cc","gold"=>"ffc671",_=>"352333"});
            for(int d=0;d<10;d++)
                for(int x=0;x<5;x++){
                    byte bits=Convert.ToByte(Small[26+d].Substring(x*2,2),16);
                    for(int y=0;y<7;y++)
                        if((bits & (1<<y))!=0)art[key].SetPixel((16+d)*6+x,y+1,ink);
                }
        }
        for(int code=33;code<=122;code++){
            int n=code-32,l=5,r=-1;
            for(int i=0;i<5;i++)for(int j=0;j<9;j++)
                if(art["type"].GetPixel(n%64*6+i,n/64*10+j).A>0){l=Math.Min(l,i);r=Math.Max(r,i);}
            if(r>=l)metrics[(char)code]=(l,r-l+1);
        }
    }
    char Glyph(char c)=>metrics.ContainsKey(c)?c:'?';
    int Width(string s)
    {
        int w=0;
        foreach(char c in s)w+=c==' '?4:metrics[Glyph(c)].width+1;
        return w;
    }
    void Label(string s,int x,int y,string color="type")
    {
        foreach(char c in s){
            if(c==' '){x+=4;continue;}
            char glyph=Glyph(c);
            int n=glyph-32;
            var (l,w)=metrics[glyph];
            frame.BlendRect(art[color],new(n%64*6+l,n/64*10,w,9),new(x,y));
            x+=w+1;
        }
    }
    List<string> Wrap(string s,int width)
    {
        var lines=new List<string>();
        string row="";
        foreach(var word in s.Split(' ')){
            var next=row==""?word:row+" "+word;
            if(Width(next)>width){lines.Add(row);row=word;}
            else row=next;
        }
        // Keep short endings like Bram's laugh together.
        if(lines.Count>0 && Width(row)<width/4){
            string previous=lines[^1];
            int split=previous.LastIndexOf(". ",StringComparison.Ordinal);
            if(split>0 && Width(previous[(split+2)..]+" "+row)<=width){
                row=previous[(split+2)..]+" "+row;
                lines[^1]=previous[..(split+1)];
            }
        }
        lines.Add(row);
        return lines;
    }
    void Box(int x,int y,int w,int h,string hex)=>frame.FillRect(new(x,y,w,h),new Color(hex));
    void Panel(int top,int height,int inset=0)
    {
        // Crop the middle, keeping both ornate ends at native pixel scale.
        int half=218-inset,cap=Math.Min(34,height/2);
        void Strip(int src,int dest,int rows){
            frame.BlendRect(art["panel"],new(0,src,half,rows),new(240-half,dest));
            frame.BlendRect(art["panel"],new(436-half,src,half,rows),new(240,dest));
        }
        Strip(0,top,cap);
        for(int i=cap;i<height-cap;i++)Strip(33,top+i,1);
        Strip(68-cap,top+height-cap,cap+2);
    }
    void Portrait(string name,int x,int y)
    {
        string id=name switch {"Oswin"=>"keeper","Mari"=>"03","Stranger"=>"hood","Bram"=>"02","Pip"=>"08","Nella"=>"05","Farmer"=>"15",_=>"idle-s"};
        var face=art["face"+id];
        frame.BlendRect(art["cameo"],new(0,0,49,49),new(x-24,y-24));
        for(int j=-18;j<=18;j++){
            int w=(int)Math.Sqrt(360-j*j);
            frame.BlendRect(face,new(24-w,20+j,2*w+1,1),new(x-w,y+j));
        }
    }
    void PreparePortraits()
    {
        foreach(var id in "keeper 03 hood 02 08 05 15 idle-s".Split()){
            var im=art[id].GetRegion(new(12,id=="08"?10:2,24,24));
            im.Resize(48,48,Image.Interpolation.Nearest);
            art["face"+id]=im;
        }
    }
    void Diamond(int x,int y,string color)
    {
        for(int k=-3;k<=3;k++){int w=3-Math.Abs(k);Box(x-w,y+k,2*w+1,1,color);}
    }
    void Dialogue()
    {
        if(visit.Journal){
            int j=63;
            Panel(25,220);
            Label("WILLOWBROOK    /    "+(visit.Quest?"THE FAILING HARVEST":"FIELD NOTES"),44,43,"gold");
            Box(44,57,388,1,"945f40");
            foreach(string note in visit.Notes){
                Diamond(47,j+3,"d9a15b");
                foreach(string s in Wrap(note,368)){Label(s,59,j);j+=12;}
                j+=5;
            }
            return;
        }
        if(visit.Line==""){
            if(visit.Notice>0 && !visit.Armed){
                Box(103,11,274,32,"1a1d2e");
                Box(103,11,274,1,"dca764");
                Label("JOURNAL   /   The Failing Harvest",119,17,"gold");
                Label("Ask the shopkeeper about a weapon.",119,30);
            }
            return;
        }
        const int inset=46,left=22+inset+64,right=458-inset-16;
        var lines=Wrap(visit.Line,right-left-22);
        int n=visit.Options.Length;
        int h=54+Math.Max(0,lines.Count-2)*11+(n>0?6+n*12:0);
        int top=259-h;
        if(n==0 && visit.Feet.Y-cy>top+9 && visit.Scene!=Visit.Beat.Arrival)top=10;
        if(visit.Counter!=""){
            // Keep the shelves and both characters visible above the counter prompt.
            if(n==2){
                Panel(212,52,inset);
                Label(visit.Speaker.ToUpperInvariant(),84,221,"gold");
                Label(visit.Line,145,221);
                for(int i=0;i<2;i++){
                    int x=85+i*154;
                    if(visit.Selected==i)Box(x-3,237,142,14,"f5c779");
                    Label(visit.Options[i].Text,x+6,240,visit.Selected==i?"dark":"type");
                }
                return;
            }
            top=265-h;
        }
        Panel(top,h,inset);
        Portrait(visit.Speaker,left-31,top+27);
        Label(visit.Speaker.ToUpperInvariant(),left,top+10,"gold");
        int divider=left+Width(visit.Speaker.ToUpperInvariant())+10;
        Box(divider,top+13,right-divider,1,"71513f");
        Diamond(divider,top+13,"edb864");
        int y=top+24;
        foreach(string line in lines){Label(line,left+6,y);y+=11;}
        if(n>0){
            y=top+h-10-n*12;
            for(int i=0;i<n;i++,y+=12){
                bool active=i==visit.Selected;
                if(active){
                    Box(left-3,y-2,right-left+3,12,"a56134");
                    Box(left-2,y-1,right-left+1,10,"f5c779");
                }
                Diamond(left+6,y+3,active?"763d29":"947454");
                Label(visit.Options[i].Text,left+16,y,active?"dark":"type");
            }
        }else{
            int arrow=top+h-20+(int)MathF.Round(2*MathF.Sin(clock*MathF.Tau));
            for(int j=0;j<5;j++)Box(right-10+j,arrow+j,9-2*j,1,"ffcf76");
        }
    }
}
