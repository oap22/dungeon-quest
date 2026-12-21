using Godot;
using System;

public partial class Room
{
    partial void ThirdDetails()
    {
        if(visit.Challenge is not ThirdTrial trial)return;
        string door=visit.Temple.Door;
        bool coast=door=="undertow",desert=door=="tomb";
        string stone=coast?"183943":desert?"46352e":"273244";
        string glow=coast?"38c9bc":desert?"ffc45e":"9de9ff";
        for(int x=70;x<410;x+=68){
            int h=75+(x*19%79);Box(x,130-h,9,h,stone);Box(x+2,130-h,5,h-5,coast?"326b6c":desert?"987447":"506078");
            Oval(x-5,121-h,18,8,glow);Box(x+3,123-h,2,11,"f4e6ba");
        }
        for(int y=62;y<224;y+=25){Box(82,y,315,2,stone);for(int x=95+(y%3)*9;x<390;x+=57)Box(x,y+3,3,3,glow);}
        var foes=visit.Hero.Fight.Foes;
        if(visit.Hero.Fight.Cleared)return;
        if(!trial.Boss){
            var f=foes[0];
            if(f.Attack is >.65f and <1.3f)Ring(f.Enemy,48,"ffa673");
            Sentinel((int)f.Enemy.X,(int)f.Enemy.Y,glow,f.Flash>0,visit.Chamber.Gear!="",f.Attack<.75f);
            return;
        }
        if(trial.Ylvara)DrawWinter(trial,foes[0]);
        else if(coast)DrawTides(trial,foes[0]);
        else{
            if(trial.Clock>trial.Span-1.65f){
                for(int a=68;a<416;a+=8)for(int b=60;b<230;b+=8)
                    if((a-240)*(a-240)+(b-145)*(b-145)<3844)Box(a,b,4,3,"f69a61");
            }
            foreach(var f in foes){
                if(f!=foes[0] && f.Life>0)Sentinel((int)f.Enemy.X,(int)f.Enemy.Y,"b5a571",f.Flash>0,false,false);
            }
            int y=96+(int)(Math.Sin(visit.Time*2)*3);
            Box(205,y-43,70,69,"bd8c42");Box(215,y-57,51,21,"ecd487");Box(222,y-35,36,11,"312840");Box(231,y-32,8,3,"bd3d6a");Box(251,y-32,8,3,"bd3d6a");
            Ring(new(240,145),40,"fff5aa");
        }
        if(trial.Window>0)Ring(foes[0].Enemy,34,"fff5ac");
        for(int i=0;i<trial.Tier+1;i++)Diamond(117+i*10,251,"bd7ed8");
        Box(150,249,180,6,"24132a");Box(151,250,(int)(178*foes[0].Life/(8+trial.Tier)),4,glow);
    }
}
