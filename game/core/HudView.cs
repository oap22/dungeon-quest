using Godot;
using System;

// The hearts, the item slots, the boss bar and the place name.
// They hang on the walls of a hall, 12 pixels from the window edge, so the floor stays clear.
public partial class Room
{
    const int HudRim=12,HeartsInRow=5,HeartStep=14,Slot=21,BossWidth=200;
    const float HealRate=3.4f,HurtFlash=.22f,HurtShake=.25f;

    // What the player saw a moment ago. The changes below start the motion.
    Visit hudVisit;
    float hudClock,shownHearts,hurtFrom,hurtAt,bossAt,bossHitAt,bossLife,bossTrail,placeAt;
    float bossSeen;
    string bossName="",placeName="";
    (float Part,string Color,bool Flash)? bossNow;
    bool BossShown {get;set;}

    void DrawHealth()
    {
        DrawNearer();
        DrawFallen();
        float dt=clock-hudClock;
        if(hudVisit!=visit || dt<0){
            // A loaded game or a dream starts at rest.
            hudVisit=visit;dt=0;
            shownHearts=visit.Hero.Hearts;
            hurtAt=bossAt=bossHitAt=placeAt=clock-1;
            bossSeen=clock;bossTrail=bossLife=bossNow?.Part??0;
            bossName=BossTitle();placeName="";
        }
        hudClock=clock;
        DrawHearts(dt);
        DrawSlots();
        DrawBossBar(dt);
        if(visit.Revival>0){
            const string whisper="A whisper draws you back.";
            int width=Width(whisper);
            Box(225-width/2,Head(23),width+30,23,"160f21");
            Box(230-width/2,Head(24),width+20,1,"89435e");
            Label(whisper,240-width/2,Head(30),"gold");
        }
    }

    void DrawHearts(float dt)
    {
        var hero=visit.Hero;
        if(hero.Hearts<shownHearts){hurtFrom=shownHearts;hurtAt=clock;shownHearts=hero.Hearts;}
        else shownHearts=Math.Min(hero.Hearts,shownHearts+dt*HealRate);
        float age=clock-hurtAt;
        int shake=age<HurtShake?(int)MathF.Round(MathF.Sin(age*70)*2*(1-age/HurtShake)):0;
        bool beat=hero.Low && hero.Hearts>0 && clock%.8f<.16f;
        int strike=HeartBeat();
        var gift=visit.Rewards.Find(r=>r.Kind.StartsWith("life-"));
        for(int i=0;i<hero.MaxHearts;i++){
            int x=View.Left+HudRim+i%HeartsInRow*HeartStep+shake,y=Head(HudRim)+i/HeartsInRow*HeartStep-(beat?1:strike);
            if(strike>0)frame.Glow(x+5,y+5,11,11,Canvas.Ink("ff8a7a"),.55f);
            // A heart that fills up lifts a little.
            if(shownHearts<hero.Hearts && i==(int)shownHearts)y-=(int)MathF.Round(MathF.Sin(shownHearts%1*MathF.PI)*2);
            if(gift!=null && i==hero.MaxHearts-1){
                // The new heart drops into place in a ring of sparks.
                float since=gift.Age,far=8+since*5;
                frame.Glow(x+5,y+5,20,20,Canvas.Ink("ffd98a"),Math.Clamp(1.1f-since*.35f,.15f,.9f));
                for(int k=0;k<8 && since<1.9f;k++){
                    float turn=k*MathF.PI/4+since;
                    Box(x+5+(int)(MathF.Cos(turn)*far),y+5+(int)(MathF.Sin(turn)*far),2,2,k%2==0?"fff6d0":"ffb06a");
                }
                y-=since<.5f?3:since<.8f?1:0;
            }
            Heart(x,y,Math.Clamp(shownHearts-i,0,1),age<HurtFlash?Math.Clamp(hurtFrom-i,0,1):0);
            KeptPart(x,y,i);
        }
    }
    /// <summary>Kept Memory: the health that can still come back shows pale, and blinks near the end.</summary>
    void KeptPart(int x,int y,int index)
    {
        var gifts=visit.Hero.Gifts;
        if(gifts.Wound<=0 || gifts.WoundTime<.8f && clock%.2f>=.1f)return;
        int from=(int)(Math.Clamp(visit.Hero.Hearts-index,0,1)*11),to=(int)MathF.Ceiling(Math.Clamp(visit.Hero.Hearts+gifts.Wound-index,0,1)*11);
        for(int row=0;row<heart.Length;row++)for(int j=from;j<to;j++)
            if(heart[row][j] is not ('.' or 'k'))frame.Tint(x+j,y+row,Canvas.Ink("ffe9b8"),.75f);
    }

    static readonly string[] heart={
        ".kkk...kkk.",
        "krrrk.krrrk",
        "krhhrkrrrrk",
        "krhrrrrrrdk",
        "krrrrrrrrdk",
        "krrrrrrrddk",
        ".krrrrrddk.",
        "..krrrddk..",
        "...krddk...",
        "....kdk....",
        ".....k....."};
    /// <summary>One heart. The part between fill and lost turns white: the player just lost it.</summary>
    void Heart(int x,int y,float fill,float lost=0)
    {
        int full=Math.Clamp((int)MathF.Ceiling(fill*11),0,11),white=Math.Max(full,Math.Clamp((int)MathF.Ceiling(lost*11),0,11));
        var drawn=heartCells[full*12+white]??=PaintHeart(full,white);
        frame.BlendRect(drawn,drawn.Bounds,new(x,y));
    }
    // Every heart by its full columns and the last white one.
    static readonly Canvas[] heartCells=new Canvas[144];
    static Canvas PaintHeart(int fill,int lost)
    {
        var cell=new Canvas(12,12);
        for(int row=0;row<heart.Length;row++)for(int j=0;j<11;j++){
            char k=heart[row][j];
            if(k=='.')continue;
            bool full=j<fill,white=!full && j<lost;
            cell.FillRect(j+1,row+1,1,1,Canvas.Bits("120c1a"));
            cell.FillRect(j,row,1,1,Canvas.Bits(k=='k'?"2c1226":white?"fff3c8":k switch{'h'=>full?"ffe0cf":"6d5468",'d'=>full?"8f1f3c":"3a2a40",_=>full?row<4?"f0525a":"d43148":"4d3a50"}));
        }
        return cell;
    }

    // The potion and the lantern hang under the hearts, once the player owns them.
    void DrawSlots()
    {
        int rows=(visit.Hero.MaxHearts+HeartsInRow-1)/HeartsInRow;
        int x=View.Left+HudRim,y=Head(HudRim)+rows*HeartStep+5;
        if(visit.Filled>0 || visit.Progress.Drunk>0){
            ItemSlot(x,y,"potion",false,visit.Filled==0?1:0);
            Tag(x+15,y+13,visit.Filled.ToString());
            x+=Slot+4;
        }
        float wait=LanternWait();
        if(wait<0 && !visit.Progress.Taken.Contains("grove:Ember Lantern"))return;
        bool use=wait==0 || wait<0 && visit.Target=="Ember Lantern";
        ItemSlot(x,y,"lantern",use,wait>0?Math.Min(1,wait/6):0);
        if(use){
            if(clock%1.2f<.6f)frame.Glow(x+10,y+10,14,14,Canvas.Ink("ffd27a"),.35f);
            Tag(x+15,y+13,ActKey);
        }else if(wait>0)Tag(x+15,y+13,((int)MathF.Ceiling(wait)).ToString());
    }
    /// <summary>A framed icon. A shade covers it from the top while it is empty or not ready.</summary>
    void ItemSlot(int x,int y,string item,bool bright,float shade)
    {
        Box(x,y,Slot,Slot,"140e1a");Box(x+1,y+1,Slot-2,Slot-2,bright?"e2ae68":"6e4530");Box(x+2,y+2,Slot-4,Slot-4,"241a28");
        ItemIcons.Draw(frame,item,x+10,y+10);
        int dark=(int)MathF.Ceiling((Slot-4)*shade);
        if(dark>0)frame.Shade(x+2,y+2,Slot-4,dark,Canvas.Bits("0d0a14"),Canvas.Weight(.72f));
    }
    void Tag(int x,int y,string text)
    {
        Box(x-1,y-1,Width(text)+3,11,"140e1a");
        Label(text,x+1,y);
    }

    /// <summary>A guardian calls this each frame of its fight. The bar is drawn with the rest of the HUD.</summary>
    void BossBar(float part,string color,bool flash)=>bossNow=(Math.Clamp(part,0,1),color,flash);
    string BossTitle()=>visit.Map==Visit.Place.Mill?visit.Mill.Room>=4?"Aldren":"Mudbell":
        visit.Chamber is not {} hall?"":(hall.Guardian!=""?hall.Guardian:hall.Enemy) switch{"Sylvaran"=>"Old Hollow","Twins"=>"Aldric and Lyra",var name=>name};
    void DrawBossBar(float dt)
    {
        BossShown=bossNow!=null;
        if(bossNow is not {} now)return;
        bossNow=null;
        string name=BossTitle();
        if(name!=bossName || clock-bossSeen>.5f){bossName=name;bossAt=clock;bossHitAt=clock-1;bossLife=bossTrail=now.Part;}
        bossSeen=clock;
        if(now.Part<bossLife)bossHitAt=clock;
        bossLife=now.Part;
        // The lost part waits, then drains.
        if(clock-bossHitAt>.3f)bossTrail-=dt*.45f;
        bossTrail=Math.Max(bossTrail,bossLife);
        float age=clock-bossAt,rise=1-MathF.Pow(1-Math.Clamp(age/.5f,0,1),3),fill=Math.Clamp((age-.35f)/.6f,0,1);
        int x=240-BossWidth/2,y=Foot(249)+(int)MathF.Round((1-rise)*21),wide=Width(name);
        if(wide>0)frame.Shade(240-wide/2-6,y-15,wide+12,12,Canvas.Bits("0d0a14"),Canvas.Weight(.72f));
        Label(name,240-wide/2,y-13,"gold");
        Box(x-3,y,BossWidth+6,9,"130d1c");Box(x-2,y+1,BossWidth+4,7,"8a5a35");Box(x-2,y+1,BossWidth+4,1,"dca25c");
        Box(x-1,y+2,BossWidth+2,5,"2a1826");
        int life=(int)MathF.Ceiling(BossWidth*bossLife*fill);
        Box(x,y+3,(int)MathF.Ceiling(BossWidth*bossTrail*fill),3,"f3dba0");
        Box(x,y+3,life,3,now.Flash?"fff3c8":now.Color);
        if(!now.Flash)Box(x,y+3,life,1,"ffe2a0");
        foreach(int pin in new[]{x-3,x+BossWidth+2}){Box(pin-1,y+1,3,7,"130d1c");Box(pin,y+2,1,5,"eab568");Box(pin-1,y+4,3,1,"eab568");}
    }

    /// <summary>A carved board names the hall when the player walks in. Then it slides up and out.</summary>
    void NamePlate(string name)
    {
        if(name!=placeName){
            if(placeName!="")placeAt=clock;
            placeName=name;
        }
        float age=clock-placeAt,gone=Math.Max(1-age/.25f,(age-3)/.35f);
        if(gone>=1)return;
        int width=Width(name)+22,x=View.Right-HudRim-width,y=Head(HudRim)-(int)(Math.Max(0,gone)*30);
        frame.Contact(x+width/2+2,y+18,width/2,3,.4f);
        Box(x+1,y-1,width-2,18,"140e1a");Box(x,y,width,16,"140e1a");
        Box(x+1,y,width-2,16,"6e4530");Box(x+1,y,width-2,1,"c98f5c");Box(x+1,y+15,width-2,1,"3f2528");
        Box(x+3,y+2,width-6,12,"33212a");Box(x+3,y+2,width-6,1,"1a121e");Box(x+3,y+13,width-6,1,"8a5a3c");
        foreach(int a in new[]{x+4,x+width-6}){Box(a,y+7,2,2,"ffd48a");Box(a,y+9,2,1,"5a3428");}
        Label(name,x+11,y+4,"gold");
    }

    /// <summary>Film the HUD for review, 20 frames a second. The fight stands still.</summary>
    void HudFilm(string folder,string save,string place)
    {
        visit=Visit.Peek(save,place.TrimEnd('!'),null,true);
        mill=null;titleActive=false;clock=7;
        visit.Hero.ChangeHealth(visit.Hero.MaxHearts);
        // Begin before the player walks in, so that the bar and the board arrive on film.
        hudVisit=visit;hudClock=clock;shownHearts=visit.Hero.Hearts;bossName="";placeName="-";hurtAt=clock-1;
        for(int i=0;i<150;i++){
            if(i==50)visit.Hero.Fight.Foes[0].Life*=.8f;
            if(i==80)visit.Hero.ChangeHealth(-1);
            if(i==110)visit.Hero.ChangeHealth(1);
            Render();
            frame.SavePng(System.IO.Path.Combine(folder,$"hud-{i:000}.png"));
            clock+=.05f;
        }
    }
}
