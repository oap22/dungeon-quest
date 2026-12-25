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
    static readonly (string Key,string Ink)[] inks={("type","fff1cc"),("gold","ffc671"),("dark","352333"),("faint","94693f")};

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
        CutStencils();
    }
    // The same letters as bits, so that printing does not search or read a picture.
    readonly ushort[] stencils=new ushort[GlyphRow*6*GlyphTall];
    readonly byte[] advance=new byte[128],shown=new byte[128];
    readonly uint[] tones=new uint[inks.Length];
    void CutStencils()
    {
        var sheet=Canvas.Read(art["type"]);
        foreach(var (letter,(_,wide)) in metrics)for(int j=0;j<GlyphTall;j++)for(int x=0;x<wide;x++)
            if(sheet.Pixels[((letter-32)/GlyphRow*GlyphCell+j)*sheet.Width+(letter-32)%GlyphRow*GlyphCell+x]!=0)stencils[(letter-32)*GlyphTall+j]|=(ushort)(1<<x);
        for(int c=0;c<128;c++)shown[c]=(byte)(c==' '?' ':Glyph((char)c));
        for(int c=0;c<128;c++)advance[c]=(byte)(c==' '?4:metrics[Glyph((char)c)].width+1);
        // The ink as the engine stored it.
        for(int i=0;i<inks.Length;i++)tones[i]=Array.Find(Canvas.Read(art[inks[i].Key]).Pixels,p=>p!=0);
    }
    uint Tone(string color)
    {
        for(int i=0;i<inks.Length;i++)if(inks[i].Key==color)return tones[i];
        throw new KeyNotFoundException(color);
    }
    char Glyph(char c)=>c switch{'“' or '”'=>'"','’'=>'\'','−' or '·'=>'-',_=>metrics.ContainsKey(c)?c:'?'};
    /// <summary>Room that one letter takes, with the gap after it.</summary>
    int Advance(char c)=>c<128?advance[c]:advance[Glyph(c)];
    ReadOnlySpan<ushort> Stencil(char c)=>stencils.AsSpan(((c<128?shown[c]:Glyph(c))-32)*GlyphTall,GlyphTall);
    int Width(string s)
    {
        int w=0;
        foreach(char c in s)w+=Advance(c);
        return w;
    }
    void Label(string s,int x,int y,string color="type")=>PrintOn(frame,s,x,y,color);
    void PrintOn(Canvas target,string s,int x,int y,string color)=>PrintOn(target,s,x,y,Tone(color));
    void PrintOn(Canvas target,string s,int x,int y,uint ink)
    {
        foreach(char c in s){
            if(c!=' ')target.Stencil(Stencil(c),x,y,ink);
            x+=Advance(c);
        }
    }
}
