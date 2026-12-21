using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void CathedralDetails(ThirdTrial t)
    {
        void Pool(int x,int y,int w,int h){
            Box(x,y,w,h,"123646");
            for(int j=1;j<h;j+=6){
                Box(x,y+j,w,3,"19505c");
                int a=(int)(clock*18+j*31)%(w-22);
                Box(x+1,y+j-2,w-2,1,"1d4458");
                Box(x+a,y+j,21,1,"57a8a7");Box(x+a+7,y+j+2,7,1,"92c9bf");
            }
        }
        void Stair(int x){
            for(int i=0;i<10;i++){
                Box(x+i*10,120,10,50,"2d464a");
                Box(x+i*10,120,9,47,"658087");
                Box(x+i*10,120,2,47,"94b4ad");
            }
        }
        switch(t.HallName){
            case "Grand Nave":
                Pool(65,58,103,174);Pool(312,58,103,174);
                Stair(t.High?312:68);
                for(int side=-1;side<=1;side+=2){
                    int x=240+side*79;
                    foreach(int y in new[]{95,215}){
                        Oval(x,y,18,6,"14242e");Box(x-12,y-39,24,39,"2e4d56");
                        Box(x-9,y-38,5,36,"7b9590");Box(x-16,y-44,32,6,"bea16b");
                    }
                    for(int i=0;i<7;i++)Box(214+i*8,145+side*26,6,2,"e7bd72");
                }
                Oval(240,145,21,15,"3c2c2a");Ring(ThirdTrial.Wheel,16,"eca863");
                for(int i=0;i<6;i++){
                    float a=i*MathF.PI/3+(t.High?.5f:0);
                    Stroke(240,145,240+(int)(19*Math.Cos(a)),145+(int)(19*Math.Sin(a)),2,"da9f5c");
                }
                Diamond(240,145,"fcdf9c");break;
            case "Drowned Crypt":
                for(int i=0;i<4;i++){
                    int x=91+i*94;
                    Box(x,185,31,31,"192d36");Box(x+2,182,27,29,"436066");Box(x+5,185,21,23,"2a404a");
                    Box(x+3,183,22,1,"789890");Box(x+3,187,2,21,"618082");
                    Box(x+7,207,17,1,"577175");
                    Box(x+13,189,4,15,"c49f69");Box(x+9,192,12,3,"c49f69");
                }
                for(int i=0;i<(t.Released?3:9);i++)Ring(new(174,49+i*5),3,"c79e62");
                Ring(new(174,t.Released?66:96),8,"ffdc83");break;
            case "Choir Balcony":
                Pool(176,57,140,174);
                int left=176+(int)(111*(1-t.Platform));
                for(int a=left;a<316;a+=10){
                    Box(a,121,10,48,"684737");Box(a+1,121,8,44,"bc8251");Box(a+2,122,2,41,"dcaa75");
                }
                Stroke(163,144,left,144,1,"f2d49d");Ring(ThirdTrial.Cleat,9,"ffce78");break;
            case "Starwell":
                Pool(297,66,97,58);
                if(!t.Released){
                    int x=(int)t.ChartPoint.X,y=(int)t.ChartPoint.Y;
                    Oval(x,y+5,17,5,"184258");Box(x-11,y-7,22,13,"e6c98d");
                    Box(x-9,y-5,17,9,"b58851");Diamond(x,y-1,"fff4bf");
                }
                break;
        }
    }
    void DrawBronze(ThirdTrial t,Foe f)
    {
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        Sentinel(x,y,"c5904e",f.Flash>0,!t.ShieldGone,t.Clock>1.3f);
        if(!t.ShieldGone){Oval(x,y-10,15,14,"735237");Oval(x,y-10,12,11,"b77b42");Ring(new(x,y-10),6,"fff1a2");}
        if(!t.ShieldGone)for(int j=0;j<8;j++){
            double angle=j*Math.PI/4;
            Box(x+(int)(10*Math.Sin(angle))-1,y-11+(int)(10*Math.Cos(angle)),2,2,"ffe198");
        }
        if(t.Clock<1.35f)Ring(t.Target,15,"ff955c");
        int a=(int)t.AnchorTip.X,b=(int)t.AnchorTip.Y;
        Stroke(x,y-12,a,b-5,1,"bb9b78");Ring(new(a,b-9),4,"ffe391");
        Stroke(a,b-6,a,b+5,2,"be9162");Stroke(a-7,b,a,b+5,2,"be9162");Stroke(a,b+5,a+7,b,2,"be9162");
    }
}
