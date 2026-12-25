using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void CathedralDetails(ThirdTrial t)
    {
        const int left=Arena.Left,right=Arena.Right,top=Arena.Top,bottom=Arena.Bottom;
        switch(t.HallName){
            case "Grand Nave":
                Channel(left,168-left-5,top,bottom);Channel(317,right-317,top,bottom);
                foreach(int x in new[]{60,420})foreach(int y in new[]{72,236})Reflect(x,y);
                if(t.High)Walk(312,right);else Walk(left,168);
                for(int side=-1;side<=1;side+=2)for(int i=0;i<7;i++)Box(214+i*8,145+side*26,6,2,"94b4ad");
                foreach(int x in new[]{60,161,319,420})foreach(int y in new[]{72,236})Column(x,y);
                Form("wheel",26,24,g=>{
                    g.Oval(0,3,23,16,"14242e");g.Oval(0,0,22,15,"6d4430");g.Oval(0,-1,20,13,"a86f42");g.Oval(0,0,15,10,"2a1c26");g.Oval(0,1,14,8,"3c2c2a");
                    for(int k=0;k<9;k++)g.Box(-19+k,-6-k/2,2,1,"ffe3a6");
                }).Show(frame,240,145,20);
                for(int i=0;i<6;i++){
                    float a=i*MathF.PI/3+(t.High?.5f:0);
                    int u=240+(int)(23*Math.Cos(a)),v=144+(int)(17*Math.Sin(a));
                    Stroke(240,145,u,v,4,"2a1c26");Stroke(240,144,u,v,2,"da9f5c");Oval(u,v,3,3,"6d4430");Oval(u,v-1,2,2,"ffe3a6");
                }
                Ring(ThirdTrial.Wheel,16,"eca863");Diamond(240,144,"fcdf9c");break;
            case "Drowned Crypt":
                for(int i=0;i<6;i++){
                    int x=i<3?16+i*48:368+(i-3)*48,kind=new[]{0,2,1,0,1,2}[i];
                    bool turned=i>2;
                    Form("sarcophagus"+kind+turned,26,28,g=>Sleeper(g,kind,turned)).Show(frame,x,266,22);
                }
                for(int i=0;i<(t.Released?3:9);i++)Ring(new(174,49+i*5),3,"c79e62");
                Ring(new(174,t.Released?66:96),8,"ffdc83");break;
            case "Choir Balcony":
                Channel(181,130,top,bottom);
                int near=176+(int)(111*(1-t.Platform));
                Pontoon(near,316);
                Stroke(163,144,near,144,1,"f2d49d");Ring(ThirdTrial.Cleat,9,"ffce78");break;
            case "Starwell":
                Channel(297,97,62,126);
                if(!t.Released){
                    int x=(int)t.ChartPoint.X,y=(int)t.ChartPoint.Y;
                    int bob=visit.SeaStill?0:(int)(2*Math.Sin(clock*2));
                    Oval(x+2,y+7,20,6,"0e2636");
                    Form("chart",22,20,g=>{
                        g.Plate(-16,-10,33,18,"2f1a2a 7a4a34 b58851 dcb878 f6e6b4");
                        g.Limb(-16,-9,-16,6,3,3,ThirdGuardians.Linen);g.Limb(16,-9,16,6,3,3,ThirdGuardians.Linen);
                        g.Line(-9,3,-2,-4,1,"6d4430");g.Line(-2,-4,8,2,1,"6d4430");g.Gem(2,-2,"fff4bf");
                    }).Show(frame,x,y+bob,14);
                }
                break;
        }
    }
    // A stone chest seen from above. A person lies along the lid: hood, folded hands on a small sword, a long robe and feet.
    static readonly string[] sleeper={
            "............oooooo..................",
            "..........oohhhhhhoooooo............",
            ".........ohhllllllhhhhhhooooooo.....",
            ".........ohllllllllllllhhhhhhhhoo...",
            "..oooooooohllmmllllllllllllllllhhoo.",
            ".ohhhhhhhhhllhhmmlllsssssssllllohho.",
            "ohlllllllmhlllhhhmmlllllllssllloolo.",
            "ohllfffllmslllllhhhmmllllllllllo....",
            "ohlfkfffllsmmlllmmhhhobbbbbbblloo...",
            "olsffffflmsmmmmmhhhhhobbbbbbbbmmo...",
            "olsfkfffmmsmmmmmsshhhoBBBBBBBmmoo...",
            "olssfffsmmsmmmmmhhhssmmmmmmmmmmo....",
            "olmssssmmmsmmmhhhssmmmmmmmssmmmoolo.",
            ".ommmmmmmmomsmhhssmmmsssssssmmmommo.",
            "..oooooooomssoosssmmmmmmmmmmmmssoo..",
            ".........osssssssssssssssmmmmmsoo...",
            "..........oosssssssoooooossssoo.....",
            "............ooooooo......oooo......."};
    static void Sleeper(ThirdForm g,int kind,bool turned)
    {
        const int top=-26,low=5,middle=-11;
        const string joint="14242e",dark="2e4d56",shade="3a565e",stone="55747a",light="9dbab0",rim="b7cdbb";
        // The chest: two courses, one panel line, and the right end in shade.
        g.Box(-19,low-2,40,14,joint);
        for(int row=0;row<2;row++)for(int i=0,x=-18;x<20;i++){
            int w=Math.Min(row==0?i==0?9:14:i==0?15:12,20-x);
            string face=x>8?"26404a":(i+row)%2==0?"3a5a63":"34525b";
            g.Box(x,low+1+row*5,w-1,4,face);g.Box(x,low+1+row*5,w-1,1,x>8?"34525b":"55747a");
            x+=w;
        }
        g.Box(-18,low,38,1,joint);g.Box(-18,low+5,38,1,joint);g.Box(-18,low+1,1,9,"6b8b8d");
        // The lid with a lit upper left edge, a thickness below and a sunk field.
        g.Box(-21,top,43,low-top,joint);g.Box(-20,top+1,41,low-top-4,stone);
        g.Box(-20,top+1,41,1,rim);g.Box(-20,top+2,1,low-top-6,light);g.Box(20,top+2,1,low-top-5,shade);
        g.Box(-20,low-3,41,2,shade);g.Box(-20,low-3,30,1,"6b8b8d");
        g.Box(-18,top+3,37,low-top-9,"40616a");g.Box(-18,top+3,37,1,dark);g.Box(-18,top+3,1,low-top-9,dark);g.Box(-18,low-7,37,1,"7b9590");
        bool worn=kind==1;
        void Lay(int x,int y,int w,int h,string hue)=>g.Box(turned?1-x-w:x,y,w,h,hue);
        // The shadow of the body lies on the field below it.
        for(int x=0;x<36;x++)for(int j=17;j>0;j--)if(sleeper[j][x]!='.'){Lay(x-17,middle-7+j,1,1,dark);break;}
        for(int j=0;j<sleeper.Length;j++)for(int x=0;x<36;x++){
            char c=sleeper[j][x];
            if(c=='.')continue;
            // Water has taken the face, the hands and the folds of a worn one.
            bool rimmed=x==0 || x==35 || j==0 || j==17 || sleeper[j][x-1]=='.' || sleeper[j][x+1]=='.' || sleeper[j-1][x]=='.' || sleeper[j+1][x]=='.';
            string hue=worn?rimmed || c=='o' && x==10?"40616a":j<4?"94b0a8":j<9?"7f9d99":j<14?"6b8a8a":stone:
                c switch{'o'=>dark,'s'=>"587880",'m'=>"7b9793",'l'=>"a3bdb2",'h'=>"d3e2d2",'f'=>"c3d4c6",'k'=>"2e4d56",'b'=>j==8?"e4c488":"c49f69",_=>"8a6a48"};
            Lay(x-17,middle-9+j,1,1,hue);
        }
        if(kind==2){
            // The lid broke across the robe, and one corner has come away in steps.
            int[] line={0,1,1,3,2,4,4,5,6,5,7,8};
            for(int k=0;k<line.Length;k++){int y=top+3+k*2;if(y>low-5)break;Lay(5+line[k]-k%2,y,1,2,joint);Lay(4+line[k]-k%2,y,1,2,"7b9590");}
            for(int row=0;row<3;row++){Lay(14+row*3,top+row*2,8-row*3,2,joint);Lay(14+row*3,top+2+row*2,3,1,light);}
            Lay(18,top+2,3,1,"0b1720");
        }
        // Weed and lime along the foot.
        for(int j=0;j<4;j++){g.Box(-17+j*10+kind*2,low+9,4,1,"3f7a68");g.Box(-16+j*10+kind*2,low+8,2,1,"6fa386");}
    }
    void DrawBronze(ThirdTrial t,Foe f)
    {
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        bool hurt=f.Flash>0,shield=!t.ShieldGone,raised=t.Clock>1.3f;
        Form($"bronze{hurt}{shield}{raised}",44,96,g=>ThirdGuardians.Sentry(g,hurt,shield,raised)).Show(frame,x,y,24);
        if(t.Clock<1.35f)Ring(t.Target,15,"ff955c");
        int a=(int)t.AnchorTip.X,b=(int)t.AnchorTip.Y;
        Stroke(x+(raised?27:22),y-(raised?65:28),a,b-5,3,"2a1c26");Stroke(x+(raised?27:22),y-(raised?65:28),a,b-5,1,"d8a063");Ring(new(a,b-9),4,"ffe391");
        
        for(int k=1;k>=0;k--){
            string hue=k==1?"2a1c26":"d8a063";
            Stroke(a,b-6,a,b+7,2+2*k,hue);Stroke(a-10,b-1,a,b+7,2+2*k,hue);Stroke(a,b+7,a+10,b-1,2+2*k,hue);Stroke(a-5,b-3,a+5,b-3,2+2*k,hue);
        }
    }
}
