using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void CathedralDetails(ThirdTrial t)
    {
        const int left=Arena.Left,right=Arena.Right,top=Arena.Top,bottom=Arena.Bottom;
        void Stair(int from,int to){
            Box(from,117,to-from,56,"14242e");
            for(int x=from;x<to;x+=12){
                int w=Math.Min(12,to-x);
                Box(x,119,w,50,"4d6e74");Box(x,119,w,2,"b7cdbb");Box(x,119,2,50,"94b4ad");Box(x+w-2,121,2,48,"2e4d56");
                Box(x,169,w,3,"2e4d56");Box(x+5,128+x%3*9,4,1,"6f8f90");
            }
        }
        switch(t.HallName){
            case "Grand Nave":
                Channel(left,168-left-5,top,bottom);Channel(317,right-317,top,bottom);
                if(t.High)Stair(312,right);else Stair(left,168);
                for(int side=-1;side<=1;side+=2)for(int i=0;i<7;i++)Box(214+i*8,145+side*26,6,2,"e7bd72");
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
                foreach(int x in new[]{16,64,112,368,416,464})Form("sarcophagus",24,24,g=>{
                    g.Plate(-18,-17,37,30,"14242e 223a44 3a565e 55747a 7b9590");
                    g.Plate(-20,-22,41,24,"14242e 3a565e 55747a 7b9590 c0d4c4");
                    g.Orb(0,-15,5,5,"223a44 4d6e74 6f8f90 94b4ad c0d4c4");g.Orb(0,-5,8,6,"223a44 4d6e74 6f8f90 94b4ad c0d4c4");
                    g.Box(-1,-13,2,12,"c49f69");g.Box(-4,-9,8,2,"c49f69");g.Box(-1,-13,1,12,"ffe3a6");
                    for(int j=0;j<5;j++)g.Box(-17+j*8,5+j%2*3,4,2,"3f7a68");
                }).Show(frame,x,266,22);
                for(int i=0;i<(t.Released?3:9);i++)Ring(new(174,49+i*5),3,"c79e62");
                Ring(new(174,t.Released?66:96),8,"ffdc83");break;
            case "Choir Balcony":
                Channel(181,130,top,bottom);
                int near=176+(int)(111*(1-t.Platform));
                Box(near+3,172,316-near,6,"0e2636");
                for(int a=near;a<316;a+=10){
                    Box(a,121,10,48,"684737");Box(a+1,121,8,44,"bc8251");Box(a+2,122,2,41,"dcaa75");
                }
                Stroke(163,144,near,144,1,"f2d49d");Ring(ThirdTrial.Cleat,9,"ffce78");break;
            case "Starwell":
                Channel(297,97,62,126);
                if(!t.Released){
                    int x=(int)t.ChartPoint.X,y=(int)t.ChartPoint.Y;
                    int bob=(int)(2*Math.Sin(clock*2));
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
    void DrawBronze(ThirdTrial t,Foe f)
    {
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        bool hurt=f.Flash>0,shield=!t.ShieldGone,raised=t.Clock>1.3f;
        Form($"bronze{hurt}{shield}{raised}",44,96,g=>ThirdGuardians.Sentry(g,hurt,shield,raised)).Show(frame,x,y,24);
        if(t.Clock<1.35f)Foretell(Walled(Omen.Spot(t.Target,16)),Matter.Sea,t.Clock/1.35f,.55f/1.35f);
        int a=(int)t.AnchorTip.X,b=(int)t.AnchorTip.Y;
        Stroke(x+(raised?27:22),y-(raised?65:28),a,b-5,3,"2a1c26");Stroke(x+(raised?27:22),y-(raised?65:28),a,b-5,1,"d8a063");Ring(new(a,b-9),4,"ffe391");
        
        for(int k=1;k>=0;k--){
            string hue=k==1?"2a1c26":"d8a063";
            Stroke(a,b-6,a,b+7,2+2*k,hue);Stroke(a-10,b-1,a,b+7,2+2*k,hue);Stroke(a,b+7,a+10,b-1,2+2*k,hue);Stroke(a-5,b-3,a+5,b-3,2+2*k,hue);
        }
    }
}
