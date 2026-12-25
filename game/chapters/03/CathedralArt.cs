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
                    int x=i<3?16+i*48:368+(i-3)*48,kind=(i*2+i/3)%3;
                    Form("sarcophagus"+kind,26,28,g=>Sleeper(g,kind)).Show(frame,x,266,22);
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
    // A stone lid seen from above with a person lying on it: hood, shoulders, folded hands and a long robe.
    static void Sleeper(ThirdForm g,int kind)
    {
        const int top=-26,low=5;
        // The box under the lid, with its front in shade.
        g.Box(-19,low-2,40,14,"14242e");g.Box(-18,low,38,10,"304f59");g.Box(-18,low,2,10,"4d6e74");g.Box(14,low,6,10,"223a44");
        for(int j=0;j<4;j++){g.Box(-14+j*9,low+3,6,6,"223a44");g.Box(-14+j*9,low+3,6,1,"14242e");g.Box(-13+j*9,low+8,5,1,"4d6e74");}
        g.Box(-18,low+9,38,1,"1b2f39");
        g.Box(-21,top,43,low-top,"14242e");g.Box(-20,top+1,41,low-top-3,"55747a");
        g.Box(-20,top+1,41,1,"b7cdbb");g.Box(-20,top+2,2,low-top-5,"9dbab0");g.Box(18,top+3,3,low-top-5,"3a565e");g.Box(-20,low-2,41,2,"3a565e");
        g.Box(-17,top+4,34,1,"3a565e");g.Box(-17,top+4,1,low-top-9,"3a565e");g.Box(-17,low-5,34,1,"7b9590");g.Box(16,top+4,1,low-top-9,"7b9590");
        bool worn=kind==1;
        string dark=worn?"46656c":"2e4d56",body=worn?"6b8a8a":"6f8f90",lit=worn?"829f9a":"a3bdb2",glint=worn?"94b0a8":"d3e2d2";
        // The body, row by row. It is widest at the shoulders and narrow at the feet.
        for(int y=top+3;y<low-4;y++){
            int j=y-top-3;
            int half=j<8?(int)MathF.Round(4.4f*MathF.Sqrt(Math.Max(0,1-(j-4)*(j-4)/20f))):j<11?5+(j-8)*2:j<14?9:Math.Max(4,9-(j-13)/2);
            g.Box(-half-1,y,half*2+4,1,dark);
            for(int i=-half;i<=half;i++){
                float u=i/(half+1f);
                bool fold=!worn && j>13 && (i+half/2+20)%4==0;
                g.Box(i,y,1,1,fold?dark:u<-.55f?glint:u<-.1f?lit:u<.55f?body:"55747a");
            }
        }
        if(!worn){
            // The hood frames a small face.
            g.Box(-2,top+6,5,4,dark);g.Box(-1,top+6,3,4,lit);g.Box(-1,top+6,1,3,glint);g.Box(-1,top+8,1,1,dark);g.Box(1,top+8,1,1,dark);
            // Folded hands over a narrow blade.
            for(int k=0;k<4;k++)g.Box(-7+k*2,top+13+k,4,2,glint);
            for(int k=0;k<4;k++)g.Box(4-k*2+1,top+13+k,3,2,lit);
            g.Box(-3,top+17,7,2,dark);g.Box(-3,top+16,6,2,glint);
            g.Box(0,top+18,2,8,"8a6a48");g.Box(0,top+18,1,8,"dcb878");g.Box(-2,top+19,6,1,"c49f69");
        }else for(int k=0;k<5;k++)g.Box(-6+k*3,top+14+k%2,2,1,"829f9a");
        if(kind==2){
            // The lid broke across the robe and one corner has slipped.
            int[] line={0,1,1,3,2,4,4,5,6,5,7,8,8};
            for(int k=0;k<line.Length;k++){int x=-20+k*3+(k>6?1:0),y=low-7-line[k];g.Box(x,y,3,2,"14242e");g.Box(x,y+2,3,1,"9dbab0");}
            g.Box(12,top+1,9,5,"14242e");g.Box(14,top+3,7,3,"223a44");
        }
        // Weed and lime along the foot.
        for(int j=0;j<5;j++){g.Box(-18+j*8+kind,low+7+(j+kind)%2*2,4,2,"3f7a68");g.Box(-17+j*8+kind,low+6+(j+kind)%2*2,2,1,"6fa386");}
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
