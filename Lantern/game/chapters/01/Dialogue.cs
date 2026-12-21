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
            string[] percent={"##  #","##  #","   # ","  #  "," #   ","#  ##","#  ##"};
            for(int y=0;y<7;y++)for(int x=0;x<5;x++)
                if(percent[y][x]=='#')art[key].SetPixel(30+x,y+1,ink);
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
    void Label(string s,int x,int y,string color="type")=>PrintOn(frame,s,x,y,color);
    void PrintOn(Image target,string s,int x,int y,string color)
    {
        foreach(char c in s){
            if(c==' '){x+=4;continue;}
            char glyph=Glyph(c);
            int n=glyph-32;
            var (l,w)=metrics[glyph];
            target.BlendRect(art[color],new(n%64*6+l,n/64*10,w,9),new(x,y));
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
    void Portrait(string name,int x,int y,Image target=null)
    {
        target??=frame;
        string id=name switch {
            "Hilda"=>"15","Freya"=>"06","Iris" or "Elowen"=>"12","Zahra"=>"05",
            "Maren" or "Oren"=>"03","Auren"=>"hood","Eirik"=>"07",
            "Oswin"=>"keeper","Mari"=>"03","Stranger"=>"hood","Bram"=>"02","Pip"=>"08","Nella"=>"05","Farmer"=>"15",_=>"idle-s"};
        var face=art["face"+id];
        target.BlendRect(art["cameo"],new(0,0,49,49),new(x-24,y-24));
        for(int j=-18;j<=18;j++){
            int w=(int)Math.Sqrt(360-j*j);
            target.BlendRect(face,new(24-w,20+j,2*w+1,1),new(x-w,y+j));
        }
    }
    void PreparePortraits()
    {
        foreach(var id in "keeper 03 hood 02 08 05 06 07 12 15 idle-s".Split()){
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
        if(visit.Line=="")return;
        const int inset=46,left=22+inset+64,right=458-inset-16;
        var lines=Wrap(visit.Line,right-left-22);
        int n=visit.Options.Length;
        int h=54+Math.Max(0,lines.Count-2)*11+(n>0?6+n*12:0);
        int top=259-h;
        if(n==0 && (visit.Map==Visit.Place.Mill?visit.Shrine?.Stag.Enemy.Y:visit.Feet.Y-cy)>top+9 && visit.Scene!=Visit.Beat.Arrival)top=10;
        if(visit.InShop && visit.Map!=Visit.Place.Store){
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
        if(visit.Speaker=="Aldren")AldrenPortrait(left-31,top+27);
        else Portrait(visit.Speaker,left-31,top+27);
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
            Label("A",right-22,top+h-20,"gold");
            int arrow=top+h-20+(int)MathF.Round(2*MathF.Sin(clock*MathF.Tau));
            for(int j=0;j<5;j++)Box(right-10+j,arrow+j,9-2*j,1,"ffcf76");
        }
    }
}
