using System;
using System.Collections.Generic;
using Godot;

// What can be seen of the people of the city: a shadow behind the glass, wet prints that step aside,
// and a table that somebody set a moment ago.
public partial class Room
{
    /// <summary>A shadow in a window or a door. The small ones wave, and the tall one beside them pulls them back.</summary>
    /// <param name="Foot">Lower edge of the window.</param>
    readonly record struct Shy(string Area,int X,int Foot,int Tall,bool Small=false);
    static readonly Shy[] shyPeople={
        new("market",130,122,30,true),new("market",684,122,33),new("homes",123,191,16),new("homes",280,125,15,true),new("homes",510,125,16),new("homes",633,191,16),
        new("barracks",145,188,31),new("barracks",176,150,34),new("royal",100,140,38),new("royal",232,140,36,true),new("royal",656,140,38),
        new("gardens",318,136,22),new("gardens",502,136,20,true),new("hollow",316,92,34),new("hollow",504,92,34)};
    readonly float[] shyAway=new float[shyPeople.Length];
    float cityClock,candleClock=-1;
    AudioStreamPlayer cityVoice;
    AudioStreamWav doorSound,houseBells,ownBell,wholeBreath;
    bool bellHeard,answerHeard;

    void CityVoice(ref AudioStreamWav sound,float seconds,Action<float[]> fill,float volume,float pitch=1)
    {
        if(titleActive)return;
        if(cityVoice==null){cityVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(cityVoice);}
        cityVoice.Stream=sound??=OneShot(seconds,fill);cityVoice.VolumeDb=volume;cityVoice.PitchScale=pitch;cityVoice.Play();
    }
    static void SoftDoor(float[] s)
    {
        Thump(s,0,.3f);Thump(s,.13f,.12f);
    }
    /// <summary>Hundreds of people who held their breath for a very long time.</summary>
    static void AllBreathe(float[] s)
    {
        var random=new Random(9);
        float low=0,lower=0;
        for(int i=0;i<s.Length;i++){
            float t=i/(float)s.Length,air=(float)random.NextDouble()*2-1,open=MathF.Pow(MathF.Sin(MathF.PI*MathF.Pow(t,1.7f)),2);
            low+=(air-low)*(.05f+.3f*t*open);lower+=(low-lower)*.03f;
            s[i]+=(low-lower)*open*1.1f;
        }
    }

    partial void CityStands(Action<int,Action> stand)
    {
        string area=visit.Progress.Area;
        foreach(var table in Visit.Suppers)if(table.Area==area)stand((int)table.At.Y,()=>SetTable(table,(int)table.At.X-cx,(int)table.At.Y-cy));
        if(area=="hollow")stand((int)Visit.LongTable.At.Y,()=>SetTable(Visit.LongTable,(int)Visit.LongTable.At.X-cx,(int)Visit.LongTable.At.Y-cy));
        if(area=="homes")stand(180,()=>RockingChair(303-cx,180-cy));
        if(area=="barracks")stand(203,()=>{for(int i=0;i<5;i++)Boots(120+i*12+(i>2?6:0)-cx,203-cy,i==4);});
        if(area=="walls")stand(200,()=>RuleBoard(596-cx,200-cy));
        if(area=="market")stand(200,()=>HungApron(640-cx,200-cy));
        if(area=="gardens" && !visit.Progress.Blessed)stand(209,()=>Ball(196-cx,209-cy));
        foreach(var thing in Visit.Oddments)if(thing.Area==area && !visit.Holds(thing.Name)){
            int x=(int)thing.At.X-cx,y=(int)thing.At.Y-cy;
            stand((int)thing.At.Y,()=>{if(thing.Name==Visit.HandBell)HandBell(x,y);else if(thing.Name==Visit.PlaceCards)Cards(x,y);});
        }
    }
    partial void CityLife()
    {
        float dt=Math.Clamp(clock-cityClock,0,.1f);
        cityClock=clock;
        if(visit.BellRung!=bellHeard){
            bellHeard=visit.BellRung;
            if(bellHeard)CityVoice(ref ownBell,.9f,s=>{Ring(s,0,660,.24f,7);Ring(s,.16f,660,.17f,8);},-6);
        }
        bool answer=visit.BellAnswered && !visit.CandlesOut;
        if(answer!=answerHeard){
            answerHeard=answer;
            if(answer)CityVoice(ref houseBells,2.6f,s=>{for(int i=0;i<9;i++)Ring(s,.08f+i*.17f+i%3*.05f,440+i*173%350,.055f+i%4*.014f,6);},-8);
        }
        ShadowsInWindows(dt,answer);
        if(!visit.Progress.Blessed)PrintsStepAside();
        // Caelan is dead. They have left the tables.
        if(visit.CandlesOut)Closer(3);
    }

    void ShadowsInWindows(float dt,bool answer)
    {
        if(visit.Progress.Blessed)return;
        string area=visit.Progress.Area;
        bool rest=visit.Rests(area),dark=visit.CandlesOut;
        // Lyra's Saber hums, and they hear it from far away.
        float near=dark?0:rest?46:visit.Gear.Item(20)=="saber"?320:118;
        for(int i=0;i<shyPeople.Length;i++){
            var one=shyPeople[i];
            // Aldren's open door stands in front of the west window of the gardens.
            if(one.Area!=area || area=="gardens" && one.X==318 && visit.Progress.SevenDream){shyAway[i]=0;continue;}
            float far=new Vector2(visit.Feet.X-one.X,(visit.Feet.Y-Math.Max(one.Foot,190))*1.3f).Length();
            bool hide=far<near && !answer;
            float was=shyAway[i];
            shyAway[i]=Math.Clamp(was+(hide?dt*2.6f:-dt*(answer?6:.45f)),0,1);
            if(was<.5f && shyAway[i]>=.5f)CityVoice(ref doorSound,.5f,SoftDoor,-15,.9f+i%4*.08f);
            if(shyAway[i]>=1)continue;
            int x=one.X-cx,foot=one.Foot-cy,slide=(int)(shyAway[i]*9);
            float ink=.86f*(1-shyAway[i]);
            bool wave=one.Small && !dark && far<near+110;
            ShadowBody(x+slide+(one.Small?3:0),foot,one.Tall,ink,false);
            if(one.Small)ShadowBody(x-6+slide,foot,one.Tall*3/5,ink,wave && shyAway[i]<.1f);
        }
    }
    void ShadowBody(int x,int foot,int tall,float ink,bool wave)
    {
        uint night=Canvas.Bits("0b0a18");
        int weight=Part(ink);
        int head=Math.Max(3,tall/7),wide=Math.Max(4,tall/5);
        for(int j=0;j<tall;j++){
            int half=j<head*2?(int)MathF.Sqrt(Math.Max(0,head*head-(j-head)*(j-head))):Math.Min(wide,2+(j-head*2)*2);
            frame.Veil(x-half,foot-tall+j,half*2+1,1,night,weight);
        }
        if(!wave)return;
        int swing=(int)MathF.Round(2*MathF.Sin(clock*7));
        for(int j=0;j<7;j++)for(int i=0;i<2;i++)frame.Tint(x-wide-j/2+i+(j>3?swing:0),foot-tall+head*2+3-j,night,weight);
    }
    static readonly (string Area,int X,int Y,int Way)[] wetPrints={("walls",250,262,-1),("walls",560,266,1),("market",500,262,1),("market",330,268,-1),("homes",250,266,1),
        ("homes",540,262,-1),("hollow",610,266,1),("barracks",300,268,1),("barracks",560,262,-1),("library",300,264,1),("royal",300,264,-1),("royal",560,266,1),("gardens",520,264,-1),("gardens",290,262,1),("sewers",560,264,1)};
    readonly float[] asideSteps=new float[wetPrints.Length];
    /// <summary>Two wet prints in the road. When the traveller comes close, they walk to the edge and wait there.</summary>
    void PrintsStepAside()
    {
        string area=visit.Progress.Area;
        for(int i=0;i<wetPrints.Length;i++){
            var (home,x,y,way)=wetPrints[i];
            if(home!=area){asideSteps[i]=0;continue;}
            float far=MathF.Abs(visit.Feet.X-x);
            if(asideSteps[i]>0 || far<70 && !visit.CandlesOut)asideSteps[i]=Math.Min(8,asideSteps[i]+Math.Clamp(clock-cityStep,0,.1f)*5);
            int steps=(int)asideSteps[i];
            for(int k=0;k<=steps;k++){
                float fade=k==steps?.62f:Math.Max(.1f,.5f-(steps-k)*.1f);
                Pair(x+way*k*2-cx,y+(way>0?-1:1)*k*5-cy,k==steps || k==0,k%2==0,fade);
            }
        }
        cityStep=clock;
        void Pair(int x,int y,bool both,bool left,float ink)
        {
            foreach(int side in new[]{-1,1}){
                if(!both && side<0!=left)continue;
                for(int j=0;j<6;j++)for(int i=0;i<3;i++)if(j!=3 && !(j==0 && i==(side<0?0:2)))frame.Tint(x+side*3+i-1,y+j-3,Canvas.Ink("0f1526"),ink);
                frame.Tint(x+side*3,y-2,Canvas.Ink("b9cfe0"),ink*.6f);
            }
        }
    }
    float cityStep;

    readonly Dictionary<int,Canvas> cloths=new();
    // The cloth hangs down in folds, and is ironed. (0,0) is the middle of its foot.
    static Canvas Cloth(int half)
    {
        var g=new Canvas(half*2+3,28,half+1,27);
        void Box(int x,int y,int w,int h,string hex)=>g.FillRect(x,y,w,h,Canvas.Bits(hex));
        Box(-half-1,-27,half*2+3,28,"191527");
        for(int a=-half;a<=half;a++){
            int fold=(a+half)%13;
            Box(a,-26,1,17,a<-half+3?"fff4de":"e6d8c4");
            Box(a,-9,1,8-(fold==6?1:0),fold<2?"9a8a92":fold<7?"c9b8ac":"b3a29f");
        }
        Box(-half,-26,half*2+1,1,"fff8ea");Box(-half,-10,half*2+1,1,"8c2f48");Box(-half,-4,half*2+1,1,"a8505c");
        return g;
    }
    void SetTable(Visit.Supper table,int x,int y)
    {
        int half=table.Seats*17+4;
        if(x+half<View.Left-10 || x-half>View.Right+10)return;
        bool cleared=visit.Progress.Blessed,dark=visit.CandlesOut,rest=visit.Rests(table.Area),turned=dark;
        frame.CastBlock(x-half,y,half*2,8,12);
        for(int i=0;i<table.Seats;i++){
            Chair(x-half+20+i*34,y-20-(cleared?5:0),false,cleared && i==1);
            LitGuest(x-half+20+i*34,y-20,27+i*5%7,TableLight(x-half+20+i*34,y),true,i);
        }
        if(!cloths.TryGetValue(half,out var cloth))cloths[half]=cloth=Cloth(half);
        frame.Blend(cloth,x,y);
        for(int i=0;i<table.Seats*2 && !cleared;i++){
            int a=x-half+20+i/2*34,b=i%2==0?y-22:y-14;
            bool free=i==table.Seats*2-1;
            Oval(a,b,6,3,"8d7f86");Oval(a,b-1,6,3,"fbf3e6");Oval(a,b-1,4,2,free && !rest?"e2d6ca":"b0603a");
            if(!free || rest){Box(a-2,b-2,3,1,"e59a5c");Box(a+1,b-1,2,1,"7f9a4c");}
            Box(a+8,b-2,1,4,"8f8a98");Box(a-9,b-2,1,4,"b9b4c0");
            if(rest && free){Box(a-3,b+2,8,4,"191527");Box(a-2,b+2,6,3,"ffffff");Box(a-1,b+3,4,1,"4a4458");}
            if(dark || (free && !rest))continue;
            for(int k=0;k<4;k++){
                float t=(clock*.32f+k*.25f+i*.37f)%1;
                frame.Tint(a+(int)(2*MathF.Sin(t*7+i)),b-4-(int)(t*13),Canvas.Ink("f7f2ff"),.5f*(1-t));
                frame.Tint(a+1+(int)(2*MathF.Sin(t*7+i)),b-4-(int)(t*13),Canvas.Ink("f7f2ff"),.3f*(1-t));
            }
        }
        for(int i=0;i<table.Seats-1;i++){
            int a=x-half+37+i*34;
            if(!cleared && i%2==0){
                Oval(a+7,y-16,6,3,"191527");Oval(a+7,y-17,5,3,"b0703c");Box(a+4,y-19,6,1,"e6ae6c");Box(a+7,y-18,1,2,"7c4628");Box(a+9,y-18,1,2,"7c4628");
            }
            Oval(a-3,y-14,3,1,"6d4a34");Box(a-5,y-28,5,14,"191527");Box(a-4,y-27,3,13,"efe6cf");Box(a-4,y-27,1,13,"ffffff");
            if(cleared)continue;
            if(dark){
                Box(a-3,y-29,1,2,"191527");
                for(int k=0;k<8;k++){float t=(clock*.22f+k*.125f)%1;frame.Tint(a-3+(int)(3*MathF.Sin(t*6)),y-31-(int)(t*22),Canvas.Ink("c9c6d8"),.5f*(1-t));}
                continue;
            }
            // Near a table at rest, the flame stands quite still.
            int lean=rest?0:(int)MathF.Round(1.4f*MathF.Sin(clock*5+i*2)+.8f*MathF.Sin(clock*11));
            Box(a-4,y-33,3,5,"f39a3c");Box(a-4+Math.Sign(lean),y-36,2,4,"ffc95c");Box(a-3,y-32,1,3,"fff7cf");
            frame.Glow(a-3,y-30,44,30,Canvas.Ink("ffa040"),.5f+(rest?0:.05f*lean));
        }
        for(int i=0;i<table.Seats;i++){
            bool free=i==table.Seats-1;
            Chair(x-half+20+i*34+(free && !rest && !cleared?9:0),y+(cleared?13+i*5%7:free && !rest?14:7),true,cleared && i==0);
            // One chair is free. It is the one that is pulled out.
            if(!free || rest)LitGuest(x-half+20+i*34,y-3,24+i*3%6,TableLight(x-half+20+i*34,y),true,i+7);
        }
    }
    /// <summary>How well Dawnbringer shows a seat. When the candles are out, nobody sits any more.</summary>
    float TableLight(int x,int y)=>visit.CandlesOut || visit.Progress.Blessed || !visit.Hero.Shows(new(x+cx,y+cy))?0:DawnLeft;
    /// <param name="back">Seen from behind: the back of the chair is nearest.</param>
    void Chair(int x,int y,bool back,bool fallen)
    {
        if(fallen){
            Box(x-10,y-7,20,8,"191527");Box(x-9,y-6,11,6,"8a5a44");Box(x-9,y-6,11,1,"c08a60");foreach(int j in new[]{-5,-1}){Box(x+2,y+j,8,1,"a87050");}
            return;
        }
        int top=back?y-19:y-22;
        Box(x-7,top-1,15,back?20:17,"191527");
        foreach(int a in new[]{x-6,x+5}){Box(a,top,2,back?18:15,"8a5a44");Box(a,top,1,back?18:15,"b57f5a");}
        Box(x-6,top,13,3,"a87050");Box(x-6,top,13,1,"dca474");Box(x-4,top+5,9,2,"74493a");
        if(back){Box(x-6,top+9,13,4,"8c2f48");Box(x-6,top+9,13,1,"c4596a");Box(x-4,top+13,9,4,"241c2c");}
    }
    void RockingChair(int x,int y)
    {
        bool still=visit.CandlesOut || visit.Progress.Blessed || visit.Rests("homes");
        float tilt=still?0:MathF.Sin(clock*1.9f)*.16f;
        frame.Contact(x,y,14,3,.5f);
        void Part(int a,int b,int w,int h,string hue){for(int j=0;j<h;j++)Box(x+a+(int)MathF.Round(-(b+j)*tilt),y+b+j,w,1,hue);}
        for(int a=-13;a<=13;a++)Box(x+a,y-(int)(a*a*.022f+a*tilt*.5f)-1,1,2,"5b382d");
        Part(-9,-36,19,37,"191527");
        foreach(int a in new[]{-8,7}){Part(a,-35,2,34,"8a5a44");Part(a,-35,1,34,"c08a60");}
        for(int a=-5;a<=5;a+=3)Part(a,-32,2,16,"74493a");
        Part(-8,-35,17,3,"a87050");Part(-8,-35,17,1,"e0ac74");Part(-8,-16,17,4,"a4453e");Part(-8,-16,17,1,"d9785c");
        // The knitting hangs over the edge. It is long.
        Part(-3,-18,7,13,"d8c8a4");for(int j=-17;j<-5;j+=3)Part(-3,j,7,1,"5f86a4");Part(-6,-19,12,1,"d6dbe6");
    }
    void Boots(int x,int y,bool mud)
    {
        foreach(int a in new[]{0,4}){Box(x+a-1,y-9,5,10,"191527");Box(x+a,y-8,3,8,mud?"6b5038":"4a3a48");Box(x+a,y-8,1,8,mud?"94714c":"8d7690");Box(x+a-1,y-2,4,2,mud?"7d6040":"2f2636");}
        if(mud){Oval(x+3,y+1,8,2,"54402f");Box(x+1,y-10,5,1,"d6dbe6");}
    }
    void RuleBoard(int x,int y)
    {
        frame.CastBlock(x-15,y,30,4,18);
        foreach(int a in new[]{x-12,x+10}){Box(a-1,y-36,4,37,"191527");Box(a,y-35,2,35,"8a5a44");}
        Box(x-17,y-42,35,23,"191527");Box(x-16,y-41,33,21,"d9c8a6");Box(x-16,y-41,33,1,"fff0cc");Box(x-16,y-22,33,2,"9d8a70");
        for(int i=0;i<4;i++)Box(x-13,y-37+i*4,26-i*5%9,1,i==3?"8c2f48":"4a4458");
        if(visit.CandlesOut)Box(x-8,y-20,17,1,"171528");
    }
    void HungApron(int x,int y)
    {
        frame.CastBlock(x-2,y,5,3,16);Box(x-2,y-41,5,42,"191527");Box(x-1,y-40,3,40,"8a5a44");Box(x-1,y-40,1,40,"c08a60");
        Box(x-9,y-40,19,4,"191527");Box(x-8,y-39,17,2,"a87050");
        if(visit.Rests("market") || visit.Progress.Blessed)return;
        int sway=(int)MathF.Round(MathF.Sin(clock*1.3f));
        for(int j=0;j<25;j++){int half=j<8?4:7;int s=j>14?sway:0;Box(x-half-1+s,y-36+j,half*2+3,1,"191527");Box(x-half+s,y-36+j,half*2+1,1,j%9==8?"cfc3c0":"efe6dc");Box(x-half+s,y-36+j,2,1,"ffffff");}
        Box(x-4,y-22,9,6,"cfc3c0");Box(x-2,y-20,5,1,"8c2f48");
    }
    void Ball(int x,int y)
    {
        frame.Contact(x,y,7,2,.5f);
        Oval(x,y-6,7,7,"191527");Oval(x,y-6,6,6,"b8404a");Oval(x-1,y-7,4,4,"dc6a62");Box(x-6,y-7,13,2,"f0dcb0");Box(x-3,y-10,2,2,"ffd0c0");
    }
    void HandBell(int x,int y)
    {
        frame.Contact(x,y,7,2,.5f);
        Box(x-1,y-16,4,7,"191527");Box(x,y-15,2,6,"8a5a44");
        for(int j=0;j<9;j++){int half=2+j*j/20+(j>6?1:0);Box(x-half,y-10+j,half*2+2,1,"191527");Box(x-half+1,y-10+j,half*2,1,j<7?"c98f42":"f4c47a");Box(x-half+1,y-10+j,1,1,"ffe9ae");}
        Oval(x+1,y,3,1,"d8d2c8");
    }
    void Cards(int x,int y)
    {
        frame.Contact(x,y,9,2,.5f);
        for(int i=0;i<4;i++){Box(x-8+i,y-3-i*2,15,4,"191527");Box(x-7+i,y-3-i*2,13,3,i==3?"ffffff":"d9cfc4");}
        Box(x-1,y-8,7,1,"4a4458");
    }

    /// <summary>What stands in the halls of the cathedral: shoes, plates, and an apron on a nail.</summary>
    void CathedralThings()
    {
        if(visit.Current.Chapter!=4 || visit.Challenge is not (OathTrial or DinnerTrial))return;
        string area=visit.Progress.Area;
        if(area=="gardens/0" && !visit.Progress.Blessed)foreach(int start in new[]{16,300})for(int i=0;i<16;i++){
            int x=start+i*10,y=26+i%2*6,size=2+(i*7+start)%4;
            foreach(int a in new[]{0,4}){Box(x+a-1,y-size,4,size+2,"191527");Box(x+a,y-size+1,2,size,new[]{"6d4e42","8c2f48","4b7480","a87050","5d4d7a"}[(i*3+start)%5]);}
        }
        if(area=="gardens/8")foreach(int x in new[]{330,352,374,430}){
            int n=12+x*7%9;
            frame.Contact(x,34,10,3,.4f);
            Box(x-9,32-n*2,18,n*2+2,"191527");
            for(int j=0;j<n;j++){Box(x-8,32-j*2,16,1,"fbf3e6");Box(x-8,33-j*2,16,1,"9a8f9c");}
            Oval(x,32-n*2,8,3,"fbf3e6");Oval(x,32-n*2,5,2,"d9cfd2");
        }
        if(area=="gardens/9" && visit.CandlesOut){
            const int at=350,top=-26;
            Box(at-1,top-3,3,3,"d6dbe6");
            for(int j=0;j<30;j++){int half=j<9?4:7;Box(at-half-1,top+j,half*2+3,1,"191527");Box(at-half,top+j,half*2+1,1,j%11==10?"8d8496":"c9beb8");}
            Box(at-6,top+13,5,5,"5f86a4");Box(at+2,top+20,4,4,"a4453e");Box(at-4,top+23,3,3,"d9a468");
        }
    }
    const float Each=.85f;
    bool AllDark(string area)=>visit.CandlesOut && Visit.Country(area).Chapter==4 && (candleClock<0 || candleClock>=4*Each);
    /// <summary>How many of the four lights still burn. When Caelan falls they go out one after another, and then the dark breathes in.</summary>
    int Sconce()
    {
        const float Still=2.6f;
        if(visit.Current.Chapter!=4 || visit.Progress.Blessed)return 4;
        bool chamber=visit.Chamber.Guardian=="Caelan";
        if(!visit.CandlesOut){candleClock=chamber?0:-1;cityClock=clock;return 4;}
        int left=0;
        float shade=.42f;
        if(chamber && candleClock>=0){
            float was=candleClock;
            // They wait until the last word is said.
            if(visit.Line=="")candleClock+=Math.Clamp(clock-cityClock,0,.1f);
            left=Math.Max(0,4-(int)(candleClock/Each));
            float end=candleClock-4*Each;
            shade=end<0?.2f*(4-left):end<Still?.9f:Math.Max(.42f,.9f-(end-Still)*.3f);
            const float Gasp=4*Each+.7f;
            if(was<Gasp && candleClock>=Gasp)CityVoice(ref wholeBreath,1.9f,AllBreathe,-3);
        }
        cityClock=clock;
        frame.Wash(Canvas.Ink("05040e"),shade);
        return left;
    }
}
