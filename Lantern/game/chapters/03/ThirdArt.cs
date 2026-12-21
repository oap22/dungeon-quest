using Godot;
using System;

public partial class Room
{
    partial void ThirdDetails()
    {
        if(visit.Challenge is not ThirdTrial)return;
        string door=visit.Temple.Door;
        bool coast=door=="undertow",desert=door=="tomb";
        string stone=coast?"183943":desert?"46352e":"273244";
        string glow=coast?"38c9bc":desert?"ffc45e":"9de9ff";
        for(int x=70;x<410;x+=68){
            int h=75+(x*19%79);Box(x,130-h,9,h,stone);Box(x+2,130-h,5,h-5,coast?"326b6c":desert?"987447":"506078");
            Oval(x-5,121-h,18,8,glow);Box(x+3,123-h,2,11,"f4e6ba");
        }
        for(int y=62;y<224;y+=25){Box(82,y,315,2,stone);for(int x=95+(y%3)*9;x<390;x+=57)Box(x,y+3,3,3,glow);}
        if(visit.Chamber.Guardian!=""){
            int y=96+(int)(Math.Sin(visit.Time*2)*3);
            if(coast){Oval(240,y,105,46,"1e5660");Oval(240,y-4,71,34,"287e83");Oval(214,y-10,12,7,"c4ffeb");Oval(266,y-10,12,7,"c4ffeb");}
            else if(desert){Box(205,y-43,70,69,"bd8c42");Box(215,y-57,51,21,"ecd487");Box(222,y-35,36,11,"312840");Box(231,y-32,8,3,"bd3d6a");Box(251,y-32,8,3,"bd3d6a");}
            else{Oval(240,y,85,38,"4a6578");Oval(201,y-22,25,14,"e8faff");Oval(279,y-22,25,14,"e8faff");Box(226,y-18,28,8,"292d49");Box(234,y-16,5,3,"ff6e88");Box(249,y-16,5,3,"ff6e88");}
        }
        if(visit.Temple.Door=="undertow")for(int i=0;i<8;i++)Box(90+i*39,205+(i%2)*5,31,2,i%2==0?"59d8c9":"8be5d7");
        if(visit.Temple.Door=="tomb")for(int i=0;i<5;i++){Box(103+i*58,49,35,25,"876445");Box(110+i*58,56,21,4,"f5cb70");}
        if(visit.Temple.Door=="glacier")for(int i=0;i<4;i++){Box(100+i*93,186,20,44,"496987");Box(106+i*93,169,8,17,"e1fbff");}
    }
}
