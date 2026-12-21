using System;
using Tide=ThirdTrial.Tide;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawTides(ThirdTrial t,Foe head)
    {
        bool flood=t.Sea is Tide.Rising or Tide.Flood;
        thirdSea??=new[]{Sea(false),Sea(true)};
        const int left=Arena.Left,top=Arena.Top,wide=Arena.Right-Arena.Left,tall=Arena.Bottom-Arena.Top;
        frame.BlitRect(thirdSea[0],new(left,top,wide,tall),new(left,top));
        int line=t.Sea==Tide.Flood?top:t.Sea==Tide.Rising?Arena.Bottom-(int)(tall*Math.Clamp(t.Clock/t.Duration,0,1)):Arena.Bottom;
        if(line<Arena.Bottom){
            frame.BlitRect(thirdSea[1],new(left,line,wide,Arena.Bottom-line),new(left,line));
            if(line>top)for(int x=left;x<left+wide;x+=4){
                int y=line+(int)(2*Math.Sin(x*.07+clock*5));
                Box(x,y,4,3,"9fe6c9");Box(x,y,4,1,"f0fff2");
            }
        }
        for(int i=0;i<70;i++){
            int y=top+6+i*61%(tall-12),x=left+4+(int)((i*97+clock*(i%2==0?17:-13))%(wide-24)+wide-24)%(wide-24);
            if(Math.Sin(clock*1.7+i)<-.2 || y<line && Dais(x+6,y,-6))continue;
            Box(x,y,9,1,y>=line?"8fdccb":"6dbec2");Box(x+3,y+2,5,1,"3f8e96");
        }
        for(int i=0;i<4;i++){
            int a=(int)ThirdTrial.Posts[i].X,b=(int)ThirdTrial.Posts[i].Y;
            for(int k=0;k<44;k++){
                double turn=k*Math.PI/22,swell=1+.03*Math.Sin(clock*3+k);
                Box(a+(int)(41*swell*Math.Cos(turn)),b+4+(int)(32*swell*Math.Sin(turn)),4,1,"9fe6c9");
            }
            Form("post",44,46,Post).Show(frame,a,b,30);
            if(flood)Ring(ThirdTrial.Posts[i],39,"ffe19b");
        }
        for(int x=Arena.Left+1;x<Arena.Right-2;x+=6)for(int y=Arena.Top+1;y<Arena.Bottom-1;y+=6)
            if(t.Sea!=Tide.Flood && t.UnderArm(new(x,y)))Box(x,y,3,2,t.Clock>t.Duration-.3f?"fff2a1":"ff8664");
        var h=head.Enemy;
        for(int j=0;j<t.Arms;j++){
            var tip=t.Tip(j);
            if(j==t.OpenArm && t.Sea is Tide.Grip or Tide.Slam)tip=V.Lerp(tip,t.Target,Math.Clamp(t.Clock/t.Duration,0,1));
            // Each tone runs the whole length before the next, so the arm reads as one tube.
            for(int layer=0;layer<5;layer++)for(int k=0;k<=44;k++){
                float u=k/44f;
                var p=V.Lerp(h,tip,u);
                int a=(int)(p.X+Math.Sin(u*Math.PI)*Math.Sin(clock*2+j)*18),b=(int)p.Y-3,r=(int)(13-9*u);
                if(layer==0)Oval(a+3,b+8,r+1,Math.Max(2,r-2),"0d2433");
                else if(layer==1)Oval(a,b,r+1,r,"0d2433");
                else if(layer==2)Oval(a,b,r,Math.Max(1,r-1),"17495a");
                else if(layer==3)Oval(a-1,b-2,Math.Max(1,r-2),Math.Max(1,r-3),"26808b");
                else{
                    if(r>3)Oval(a-2,b-r/2-1,Math.Max(1,r/3),Math.Max(1,r/4),"48b3a8");
                    if(k%5==2){Oval(a+r/2,b+r/3,2,2,"17495a");Oval(a+r/2,b+r/3,1,1,"d8f0c4");}
                }
            }
            if(j==t.OpenArm && t.Sea==Tide.Exposed){
                Oval((int)tip.X,(int)tip.Y,8,6,"f6ae55");Ring(tip,14,"fff6ac");
            }
        }
        int bob=(int)(2*Math.Sin(clock*2)),thorns=t.Tier+1;
        bool hurt=head.Flash>0;
        Form($"kraken{thorns}{hurt}",74,92,g=>ThirdGuardians.Kraken(g,hurt,thorns,false)).Show(frame,(int)h.X,(int)h.Y+12+bob,44);
        for(int k=-9;k<=9;k++){
            int x=(int)h.X+k*5,y=(int)h.Y+13+(int)(9*Math.Sqrt(1-k*k/90.0)+Math.Sin(clock*4+k)*1.5);
            Box(x-2,y,5,3,"48b3a8");Box(x-2,y,5,1,"d8fff0");
        }
        if(t.Sea==Tide.Hook)Ring(h,32,"ffe383");
        if(t.Sea==Tide.Grapple || flood && t.OnPost && t.Prompt==""){
            var end=flood?ThirdTrial.Posts[t.Post]:h;
            Stroke((int)visit.Feet.X,(int)visit.Feet.Y-12,(int)end.X,(int)end.Y-12,1,"ffda86");
        }
    }
    Canvas[] thirdSea;
    static bool Dais(int x,int y,int grow)
    {
        double u=(x-240)/(150.0+grow),v=(y-145)/(108.0+grow);
        return u*u+v*v<1;
    }
    /// <summary>The flooded floor of Nerath's hall, shallow around a paved dais or deep over everything.</summary>
    static Canvas Sea(bool deep)
    {
        var sea=new Canvas();
        var random=new Random(41);
        string[] water=deep?new[]{"154b63","1b5b70","236c7e","2f8290"}:new[]{"112f42","163b4e","1c495b","275f6c"};
        for(int y=Arena.Top;y<Arena.Bottom;y++)for(int x=Arena.Left;x<Arena.Right;x++){
            double swell=Math.Sin(x*.045+Math.Sin(y*.09)*1.4)+Math.Sin(y*.16+Math.Sin(x*.03)*2);
            int edge=Math.Min(Math.Min(x-Arena.Left,Arena.Right-1-x),y-Arena.Top);
            string hue=water[swell>1.55?3:swell>.75?2:swell>-.7?1:0];
            if(edge<9)hue=water[0];
            if(!deep){
                if(Dais(x,y,0)){
                    int row=(y-28)/16,shift=row%2*17;
                    bool joint=(y-28)%16==0 || (x+shift)%34==0;
                    int stone=(row*7+(x+shift)/34*5)%4;
                    bool lit=(y-28)%16==1 || (x+shift)%34==1;
                    hue=joint?"2d4552":lit?"648087":stone==0?"48626c":stone==1?"4f6b74":"4c6770";
                    if(!Dais(x,y,-3))hue="d8cfa0";else if(!Dais(x,y,-7))hue="93825d";else if(!Dais(x,y,-9))hue="2d4552";
                }else if(Dais(x,y-7,0))hue="2f4049";
                else if(Dais(x,y-10,3))hue="8fd0c4";
                else if(Dais(x,y-6,16))hue=water[3];
            }
            sea.SetPixel(x,y,Canvas.Ink(hue));
        }
        if(!deep)for(int i=0;i<46;i++){
            // Weed and shells wash up along the paved edge.
            double a=random.NextDouble()*Math.Tau;
            int x=240+(int)(138*Math.Cos(a)),y=145+(int)(97*Math.Sin(a));
            for(int k=0;k<5;k++)sea.FillRect(new(x+random.Next(-6,7),y+random.Next(-3,4),3,1),Canvas.Ink(k%2==0?"3f7a68":"5f9a7c"));
        }
        return sea;
    }
    static void Post(ThirdForm g)
    {
        // A round mooring stone, tall enough to stand above the flood.
        g.Oval(0,9,39,30,"12222d");g.Oval(0,5,39,30,"2d4552");
        for(int k=0;k<14;k++){double a=k*Math.PI/13;g.Box((int)(38*Math.Cos(a)),5+(int)(29*Math.Sin(a)),1,6,"1a2f3a");}
        g.Oval(0,0,39,30,"8a7650");g.Oval(0,-1,37,28,"d8bd84");g.Oval(0,0,36,27,"475765");
        g.Oval(0,0,30,22,"33485a");g.Oval(0,-1,29,21,"566d7c");g.Oval(0,0,28,20,"4e6474");
        for(int i=0;i<12;i++){
            double a=i*Math.PI/6;
            g.Box((int)(33*Math.Cos(a))-1,(int)(24*Math.Sin(a)),3,2,"efbf75");
        }
        g.Box(-8,2,22,4,"2c3f4e");g.Limb(0,2,0,-15,6,5,ThirdGuardians.Bronze);g.Orb(0,-17,8,5,ThirdGuardians.Gold);
        g.Limb(-10,-10,10,-10,2.4f,2.4f,ThirdGuardians.Bronze);
    }
}
