using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// The alphabet for menus, signs and speech. Upright strokes are two pixels wide.
public partial class Room
{
    const int GlyphCell=10,GlyphRow=16,GlyphTall=9;
    readonly Dictionary<char,(int left,int width)> metrics=new();
    // Rows run from the top of a capital to the lowest tail. Rows split by '/'.
    // Thin drawings gain a second pixel to the right of every dot.
    static readonly Dictionary<char,string> thin=new(){
        ['A']=" ### /#   #/#   #/#####/#   #/#   #/#   #",
        ['B']="#### /#   #/#   #/#### /#   #/#   #/#### ",
        ['C']=" ####/#/#/#/#/#/ ####",
        ['D']="#### /#   #/#   #/#   #/#   #/#   #/#### ",
        ['E']="####/#/#/###/#/#/####",
        ['F']="####/#/#/###/#/#/#",
        ['G']=" ####/#/#/#  ##/#   #/#   #/ ####",
        ['H']="#   #/#   #/#   #/#####/#   #/#   #/#   #",
        ['I']="###/ #/ #/ #/ #/ #/###",
        ['J']="   #/   #/   #/   #/   #/#  #/ ##",
        ['K']="#   #/#  #/# #/##/# #/#  #/#   #",
        ['L']="#/#/#/#/#/#/####",
        ['O']=" ### /#   #/#   #/#   #/#   #/#   #/ ### ",
        ['P']="#### /#   #/#   #/#### /#/#/#",
        ['Q']=" ### /#   #/#   #/#   #/#   #/#  # / ## #",
        ['R']="#### /#   #/#   #/#### /# #/#  #/#   #",
        ['S']=" ####/#/#/ ### /    #/    #/#### ",
        ['T']="#####/  #/  #/  #/  #/  #/  #",
        ['U']="#   #/#   #/#   #/#   #/#   #/#   #/ ### ",
        ['V']="#   #/#   #/#   #/#   #/#   #/ # #/  #",
        ['X']="#   #/#   #/ # #/  #/ # #/#   #/#   #",
        ['Y']="#   #/#   #/ # #/  #/  #/  #/  #",
        ['Z']="#####/    #/   #/  #/ #/#/#####",
        ['a']="// ###/    #/ ####/#   #/ ####",
        ['b']="#/#/#### /#   #/#   #/#   #/#### ",
        ['c']="// ###/#/#/#/ ###",
        ['d']="    #/    #/ ####/#   #/#   #/#   #/ ####",
        ['e']="// ### /#   #/#####/#/ ####",
        ['f']=" ##/#/###/#/#/#/#",
        ['g']="// ####/#   #/#   #/#   #/ ####/    #/ ### ",
        ['h']="#/#/#### /#   #/#   #/#   #/#   #",
        ['i']="#//#/#/#/#/#",
        ['j']="  #//  #/  #/  #/  #/  #/  #/##",
        ['k']="#/#/#  #/# #/##/# #/#  #",
        ['l']="#/#/#/#/#/#/#",
        ['n']="//#### /#   #/#   #/#   #/#   #",
        ['o']="// ### /#   #/#   #/#   #/ ### ",
        ['p']="//#### /#   #/#   #/#   #/#### /#/#",
        ['q']="// ####/#   #/#   #/#   #/ ####/    #/    #",
        ['s']="// ###/#/ ## /   #/### ",
        ['t']="#/#/###/#/#/#/ ##",
        ['u']="//#   #/#   #/#   #/#   #/ ####",
        ['v']="//#   #/#   #/#   #/ # #/  #",
        ['x']="//#   #/ # #/  #/ # #/#   #",
        ['y']="//#   #/#   #/#   #/#   #/ ####/    #/ ### ",
        ['z']="//#####/   #/  #/ #/#####",
        ['0']=" ### /#   #/#   #/#   #/#   #/#   #/ ### ",
        ['2']=" ### /#   #/    #/  ##/ #/#/#####",
        ['3']="#### /    #/    #/ ### /    #/    #/#### ",
        ['5']="#####/#/#### /    #/    #/#   #/ ### ",
        ['6']=" ### /#/#/#### /#   #/#   #/ ### ",
        ['7']="#####/    #/   #/   #/  #/  #/  #",
        ['8']=" ### /#   #/#   #/ ### /#   #/#   #/ ### ",
        ['9']=" ### /#   #/#   #/ ####/    #/    #/ ### ",
        ['!']="#/#/#/#/#//#",['?']=" ### /#   #/    #/  ##/  #//  #",
        ['.']="/////#/#",[',']="/////#/#/#",[':']="//#/#///#",[';']="//#///#/#/#",
        ['(']=" #/#/#/#/#/#/ #",[')']="#/ #/ #/ #/ #/ #/#",['[']="##/#/#/#/#/#/##",[']']="##/ #/ #/ #/ #/ #/##",
        ['-']="///###",['_']="//////#####",['/']="   #/   #/  #/  #/ #/#/#",
        ['\\']="#/#/ #/  #/  #/   #/   #",['<']="/  #/ #/#/ #/  #",['>']="/#/ #/  #/ #/#",
        ['=']="//####//####",['|']="#/#/#/#/#/#/#",['\'']="#/#",['^']="  #/ # #"
    };
    // Drawn as they stand: a second pixel would close their gaps.
    static readonly Dictionary<char,string> full=new(){
        ['M']="##   ##/### ###/#######/## # ##/##   ##/##   ##/##   ##",
        ['N']="##   ##/###  ##/#### ##/## ####/##  ###/##   ##/##   ##",
        ['W']="##   ##/##   ##/##   ##/## # ##/#######/### ###/##   ##",
        ['m']="//####### /## ## ##/## ## ##/## ## ##/## ## ##",
        ['w']="//## ## ##/## ## ##/## ## ##/########/ ##  ## ",
        ['r']="//## ##/#####/##/##/##",
        ['1']="  ##/####/  ##/  ##/  ##/  ##/######",
        ['4']="   ## /  ### / # ## /#  ## /######/   ## /   ## ",
        ['"']="## ##/## ##/ #  #",['+']="/  ##/  ##/######/  ##/  ##",
        ['%']="##  ##/##  ##/   ##/  ##/ ##/##  ##/##  ##",
        ['*']="/# ## #/ ####/######/ ####/# ## #",
        ['#']=" ## ##/ ## ##/#######/ ## ##/#######/ ## ##/ ## ##",
        ['&']=" ###/## ##/ ###/#### ##/## ###/##  ##/ ### ##",
        ['@']=" ##### /##   ##/## ####/## # ##/## ####/##/ #####",
        ['~']="///### ##/## ###"
    };
    static readonly (string Key,string Ink)[] inks={("type","fff1cc"),("gold","ffc671"),("dark","352333"),("faint","94693f"),("paper","dcb676")};

    void MeasureFont()
    {
        var sheets=inks.Select(ink=>{
            art[ink.Key]=Image.CreateEmpty(GlyphCell*GlyphRow,GlyphCell*6,false,Image.Format.Rgba8);
            return (Sheet:art[ink.Key],Color:new Color(ink.Ink));
        }).ToArray();
        void Cut(char letter,string drawing,int thick)
        {
            int n=letter-32,wide=0,y=0;
            foreach(string row in drawing.Split('/')){
                for(int x=0;x<row.Length;x++)if(row[x]=='#')
                    for(int k=0;k<thick;k++){
                        foreach(var (sheet,color) in sheets)
                            sheet.SetPixel(n%GlyphRow*GlyphCell+x+k,n/GlyphRow*GlyphCell+y,color);
                        wide=Math.Max(wide,x+k+1);
                    }
                y++;
            }
            metrics[letter]=(0,wide);
        }
        foreach(var (letter,drawing) in thin)Cut(letter,drawing,2);
        foreach(var (letter,drawing) in full)Cut(letter,drawing,1);
    }
    char Glyph(char c)=>c switch{'“' or '”'=>'"','’'=>'\'','−' or '·'=>'-',_=>metrics.ContainsKey(c)?c:'?'};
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
            int n=glyph-32,w=metrics[glyph].width;
            target.BlendRect(art[color],new(n%GlyphRow*GlyphCell,n/GlyphRow*GlyphCell,w,GlyphTall),new(x,y));
            x+=w+1;
        }
    }
}
