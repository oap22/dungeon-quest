using Godot;
using System.Linq;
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
    char Glyph(char c)=>c=='’'?'\'':metrics.ContainsKey(c)?c:'?';
    int Width(string s)
    {
        int w=0;
        foreach(char c in s)w+=c==' '?4:metrics[Glyph(c)].width+1;
        return w;
    }
    void Label(string s,int x,int y,string color="type")=>PrintOn(frame,s,x,y,color);
    void PrintOn(Canvas target,string s,int x,int y,string color)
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
    string Short(string text,int width)
    {
        if(Width(text)<=width)return text;
        int end=0,remaining=width-Width("...");
        while(end<text.Length && (remaining-=Width(text[end].ToString()))>=0)end++;
        int space=text[..end].LastIndexOf(' ');
        if(space>end/2 && text[end]!=' ')end=space;
        return text[..end].TrimEnd(' ','.',',')+"...";
    }
    List<string> Wrap(string text,int width)
    {
        var lines=new List<string>();
        foreach(string paragraph in text.Split('\n')){
            string row="";
            int used=0;
            foreach(string word in paragraph.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
                if(used>0 && used+4+Width(word)>width){
                    lines.Add(row);row="";used=0;
                }
                if(used>0){row+=" ";used+=4;}
                foreach(char c in word){
                    int advance=metrics[Glyph(c)].width+1;
                    if(used+advance>width){lines.Add(row);row="";used=0;}
                    row+=c;
                    used+=advance;
                }
            }
            lines.Add(row);
        }
        return lines;
    }
    void Box(int x,int y,int w,int h,string hex)=>frame.FillRect(new(x,y,w,h),Canvas.Ink(hex));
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
    void Portrait(string name,int x,int y,Canvas target=null)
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
    const int SpeechRows=5,ChoiceRows=6;
    int speechPage,choicePage,lastChoice;
    string lastSpeech="";
    bool moreSpeech,moreChoice;
    Rect2I speechBounds;
    readonly List<(Rect2I rect,int index)> answers=new();

    void Dialogue()
    {
        if(lastSpeech!=visit.Line){
            lastSpeech=visit.Line;
            speechPage=choicePage=0;
        }
        if(lastChoice!=visit.Selected){lastChoice=visit.Selected;choicePage=0;}
        if(visit.Line=="")return;
        DrawSpeech(visit.Speaker,visit.Line,visit.Options,visit.Selected,Horizontal);
    }
    void DrawSpeech(string speaker,string text,Visit.Reply[] options,int selected,bool horizontal)
    {
        answers.Clear();
        moreSpeech=moreChoice=false;
        const int left=132,right=396,inset=46;
        string name=speaker.ToUpperInvariant();
        if(horizontal && Width(name)<=54 && Width(text)<=246 && options.All(o=>Width(o.Text)<=130)){
            speechBounds=new(68,Foot(212),344,52);
            Panel(Foot(212),52,inset);
            Label(name,84,Foot(221),"gold");
            Label(text,145,Foot(221));
            for(int i=0;i<2;i++){
                int x=85+i*154;
                answers.Add((new(x-3,Foot(237),142,14),i));
                if(selected==i)Box(x-3,Foot(237),142,14,"f5c779");
                Label(options[i].Text,x+6,Foot(240),selected==i?"dark":"type");
            }
            return;
        }
        var lines=Wrap(text,234);
        // Keep the nameplate short while retaining the complete attribution.
        if(Width(name)>238)lines.InsertRange(0,Wrap(speaker,234));
        int start=speechPage*SpeechRows;
        moreSpeech=lines.Count>start+SpeechRows;
        var visible=lines.Skip(start).Take(SpeechRows).ToArray();
        var choices=new List<(string line,int index)>();
        int focus=0;
        if(!moreSpeech)for(int i=0;i<options.Length;i++){
            var reply=Wrap(options[i].Text,222);
            if(i==selected){
                focus=choices.Count;
                moreChoice=reply.Count>(choicePage+1)*ChoiceRows;
            }
            foreach(string line in reply.Skip(i==selected?choicePage*ChoiceRows:0).Take(ChoiceRows))
                choices.Add((line,i));
        }
        int count=Math.Min(ChoiceRows,choices.Count);
        int first=Math.Min(focus,choices.Count-count);
        int h=36+Math.Max(2,visible.Length)*13+(count>0?5+count*15:0);
        int top=visit.InShop && visit.Map!=Visit.Place.Store?Foot(265)-h:Foot(259)-h;
        if(options.Length==0 && (visit.Map==Visit.Place.Mill?visit.Shrine?.Stag.Enemy.Y:visit.Feet.Y-cy)>top+9 && visit.Scene!=Visit.Beat.Arrival)top=Head(10);
        speechBounds=new(68,top,344,h);
        Panel(top,h,inset);
        if(speaker=="Aldren")AldrenPortrait(left-31,top+31);
        else Portrait(speaker,left-31,top+31);
        string title=Short(name,238);
        Label(title,left,top+11,"gold");
        int divider=left+Width(title)+10;
        Box(divider,top+15,right-divider,1,"71513f");
        Diamond(divider,top+15,"edb864");
        int y=top+26;
        foreach(string line in visible){Label(line,left,y);y+=13;}
        y=top+h-10-count*15;
        int previous=-1;
        foreach(var (line,i) in choices.Skip(first).Take(count)){
            bool active=i==selected;
            answers.Add((new(left-3,y-3,right-left+3,15),i));
            if(active)Box(left-3,y-3,right-left+3,15,"f5c779");
            if(previous!=i)Diamond(left+6,y+4,active?"763d29":"947454");
            previous=i;
            Label(line,left+16,y,active?"dark":"type");
            y+=15;
        }
        if(choices.Count>count)Label($"{selected+1}/{options.Length}",left-45,top+h-23,"gold");
        if(count==0 || moreChoice){
            Label("A",right-22,top+h-22,moreChoice?"dark":"gold");
            int arrow=top+h-20+(int)MathF.Round(2*MathF.Sin(clock*MathF.Tau));
            for(int j=0;j<5;j++)Box(right-10+j,arrow+j,9-2*j,1,moreChoice?"763d29":"ffcf76");
        }
    }
    void DialogueMouse(InputEventMouseButton mouse)
    {
        var p=Pointer(mouse);
        if(!speechBounds.HasPoint(p))return;
        if(mouse.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp){
            int step=mouse.ButtonIndex==MouseButton.WheelDown?1:-1;
            if(step<0 && choicePage>0)choicePage--;
            else if(step<0 && speechPage>0 && answers.Count==0)speechPage--;
            else if(step>0 && (moreSpeech || moreChoice))talk=true;
            else if(answers.Count>0)select=step;
        }else if(mouse.ButtonIndex==MouseButton.Left){
            if(answers.Count==0)talk=true;
            foreach(var (rect,index) in answers)if(rect.HasPoint(p)){
                select=index-visit.Selected;
                talk=index==visit.Selected || Width(visit.Options[index].Text)<=222;
                break;
            }
        }
    }
    void PageDialogue()
    {
        if(visit.Line=="" || visit.Line!=lastSpeech)return;
        if(moreSpeech)select=0;
        if(!talk)return;
        if(moreSpeech){speechPage++;talk=false;}
        else if(select!=0 && visit.Options.Length>0){
            int target=(visit.Selected+select+visit.Options.Length)%visit.Options.Length;
            if(Width(visit.Options[target].Text)>222)talk=false;
            else speechPage=choicePage=0;
        }
        else if(moreChoice && select==0){choicePage++;talk=false;}
        else speechPage=choicePage=0;
    }
}
