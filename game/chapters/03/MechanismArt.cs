using System;

public partial class Room
{
    void MechanismDetails(ThirdTrial t)
    {
        string light=t.Released?"fff5b4":"f6bd57";
        void Ray(int x,int y,int a,int b){
            // A lit beam warms the floor on both sides.
            var glow=Canvas.Ink("ffb85a");
            for(int j=Math.Min(y,b)-7;j<=Math.Max(y,b)+7;j++)for(int i=Math.Min(x,a)-7;i<=Math.Max(x,a)+7;i++)frame.Tint(i,j,glow,.13f);
            for(int j=Math.Min(y,b)-4;j<=Math.Max(y,b)+4;j++)for(int i=Math.Min(x,a)-4;i<=Math.Max(x,a)+4;i++)frame.Tint(i,j,glow,.22f);
            Stroke(x,y,a,b,4,"bc7940");
            Stroke(x,y,a,b,2,light);
        }
        void Lens(int x,int y,bool turn)=>Form("lens"+turn,26,36,g=>{
            g.Oval(0,7,19,8,"24161f");g.Orb(0,4,18,8,ThirdGuardians.Bronze);g.Oval(0,2,13,5,"3a2030");
            g.Orb(0,0,15,15,ThirdGuardians.Gold);g.Oval(0,0,11,11,"24161f");
            int s=turn?1:-1;
            g.Limb(-9,-9*s,9,9*s,4,4,"17323d 3f8f96 78cfc8 b8f0dd ffffff");
            g.Line(-7,-7*s-1,3,3*s-1,1,"ffffff");
            for(int k=-1;k<=1;k+=2)g.Orb(k*16,0,4,5,ThirdGuardians.Bronze);
            g.Gem(0,0,"fff5c2");
        }).Show(frame,x,y,17);
        switch(t.HallName){
            case "Hall of Mirrors":
                Form("well",20,20,g=>{g.Orb(0,2,15,9,ThirdGuardians.Bronze);g.Oval(0,0,10,5,"ffe28a");g.Oval(-1,-1,6,3,"ffffff");}).Show(frame,139,222,15);
                Ray(139,221,139,98);
                if(t.Turned[0] || t.Released){
                    Ray(139,98,337,98);
                    Ray(337,98,337,t.Turned[1] || t.Released?202:53);
                }else Ray(139,98,72,98);
                Lens(139,98,t.Turned[0] || t.Released);
                Lens(337,98,!t.Turned[1] && !t.Released);
                Form("eye",26,30,g=>{
                    g.Plate(-20,-14,41,32,"2f1a2a 6d4430 a6743e d8a063 ffe3a6");
                    g.Plate(-16,-18,33,26,ThirdGuardians.Bronze);
                    for(int k=-1;k<=1;k+=2){g.Orb(k*12,-14,2,2,ThirdGuardians.Gold);g.Orb(k*12,3,2,2,ThirdGuardians.Gold);}
                    g.Oval(0,-5,11,10,"24161f");
                }).Show(frame,337,207,22);
                Ring(new(337,202),10,t.Focused || t.Released?light:"9a6a4c");
                if(t.Focused || t.Released){Oval(337,202,7,6,"f6bd57");Oval(336,201,4,3,"fffbd8");frame.Glow(337,202,46,36,Canvas.Ink("ffc46a"),.6f);}
                else Oval(337,202,4,3,"603a38");
                break;
            case "Royal Passage":
                Ray(240,60,240,145);
                if(t.Reflecting || t.Released)Ray(240,145,373,145);
                Form("turntable",28,26,g=>{
                    g.Oval(0,4,25,16,"24161f");g.Orb(0,0,24,16,ThirdGuardians.Bronze);g.Oval(0,-1,17,11,"4b2c2c");g.Oval(0,-1,15,9,"6d4430");
                    for(int k=0;k<8;k++){double a=k*Math.PI/4;g.Orb((int)(20*Math.Cos(a)),-1+(int)(13*Math.Sin(a)),2,2,ThirdGuardians.Gold);}
                }).Show(frame,240,145,23);
                Stroke(233,152,247,136,5,"17323d");Stroke(233,151,247,135,3,"78cfc8");Stroke(233,150,247,134,1,"ffffff");
                Ring(ThirdTrial.Wheel,23,"dfb66c");
                Form("receiver",24,40,g=>{
                    g.Plate(-15,-26,33,36,ThirdGuardians.Bronze);g.Plate(-18,-32,39,9,ThirdGuardians.Gold);g.Plate(-18,6,39,7,ThirdGuardians.Bronze);
                    g.Orb(0,-8,11,13,ThirdGuardians.Gold);g.Oval(0,-8,7,9,"24161f");
                }).Show(frame,375,153,19);
                Ring(new(375,145),8,light);
                if(t.Reflecting || t.Released){Oval(375,145,5,6,"f6bd57");Oval(374,144,3,3,"fffbd8");frame.Glow(375,145,44,36,Canvas.Ink("ffc46a"),.6f);}
                if(!t.Released)for(int j=0;j<3;j++)Diamond(207+32*j,177,j<3*t.Energy/.55f?light:"784737");
                break;
            case "Warm Watch":
                thirdIce??=Ice();
                frame.BlendRect(thirdIce,new(140,66,200,150),new(140,66));
                Oval(316,87,15,8,"24405f");Ring(ThirdTrial.Basin,14,"ffe9aa");
                for(int i=0;i<2;i++){
                    int a=(int)ThirdTrial.Furnaces[i].X;
                    bool lit=t.Turned[i] || t.Released;
                    Form("furnace",26,60,g=>{
                        g.Plate(-11,-50,23,20,"1e2033 47405a 6b5f73 8f8490 b8b0b4");
                        g.Plate(-21,-34,43,36,"1e2033 47405a 6b5f73 8f8490 b8b0b4");
                        for(int y=-28;y<0;y+=7)for(int x=-19+(y&7);x<19;x+=11)g.Box(x,y,Math.Min(9,19-x),1,"8f8490");
                        g.Plate(-23,-37,47,7,ThirdGuardians.Bronze);
                        for(int y=-24;y<0;y++){int w=y<-18?13-(-18-y)*2:13;g.Box(-w,y,2*w+1,1,"140f1e");}
                        for(int k=-2;k<=2;k++)g.Orb(k*4,-2,3,2,"24141f 3a2430 4b2c2c 6d4430 8c5936");
                    }).Show(frame,a,101,21);
                    if(!lit)continue;
                    for(int k=-2;k<=2;k++){
                        int h=13+(int)(Math.Sin(k+clock*7)*4)-Math.Abs(k)*2;
                        Box(a+4*k-2,99-h,4,h,"d8502f");Box(a+4*k-1,99-h*2/3,3,h*2/3,"f8943d");Box(a+4*k,99-h/3,2,h/3,"ffe88a");
                    }
                    frame.Glow(a,104,62,40,Canvas.Ink("ff9a48"),.55f);
                }
                int x=t.Released?316:(int)t.Block.X,y=t.Released?87:(int)t.Block.Y;
                Form("block",20,34,g=>{
                    g.Plate(-14,-12,29,21,"16243f 3a769c 5eb4d0 7fcfe0 a8e6ee");
                    g.Plate(-14,-22,29,12,"16243f 8fdcea b4ecf4 d0fcff ffffff");
                    g.Line(-9,3,-1,-7,2,"b4ecf4");g.Line(-3,4,2,-3,1,"d0fcff");g.Line(6,-10,9,0,1,"2f6488");g.Line(9,0,6,6,1,"2f6488");
                }).Show(frame,x,y,15);
                break;
            case "Storm Stair":
                Oval(240,86,54,12,"1c2c48");Oval(240,85,50,10,"2b4568");
                for(int i=-5;i<=5;i++){
                    int h=t.Released?6+i*i%3*2:62-Math.Abs(i)*7+i*i%4*3,u=240+i*9,v=88-Math.Abs(i)/2;
                    for(int j=0;j<h;j++){
                        int w=Math.Min(5,j/3);
                        Box(u-w-1,v-h+j,2*w+3,1,"1f4668");Box(u-w,v-h+j,2*w+1,1,"5c9abb");
                        Box(u-w,v-h+j,w+1,1,"a8def2");if(w>2)Box(u-w,v-h+j,2,1,"f2ffff");
                    }
                }
                for(int i=-52;i<=52;i++)Box(240+i,88+(int)(1.5*Math.Sin(i*.4)),1,4-Math.Abs(i)/20,"d5ecf3");
                if(!t.Released){
                    Stroke(236,44,247,60,3,"1f3f66");Stroke(247,60,237,76,3,"1f3f66");
                    if(clock%2.6<.16)Stroke(236,44,247,60,1,"ffffff");
                }
                break;
        }
    }
    Canvas thirdIce;
    static Canvas Ice()
    {
        // A frozen pool with a broken, snowy rim.
        var ice=new Canvas();
        for(int y=66;y<216;y++)for(int x=140;x<340;x++){
            double u=(x-240)/93.0,v=(y-140)/68.0;
            double edge=Math.Pow(u,4)+Math.Pow(v,4)+.07*Math.Sin(x*.15)+.06*Math.Sin(y*.19+x*.05);
            if(edge>1.12)continue;
            bool shine=(x+y*2)%74 is >4 and <13 || (x+y*2)%74 is >17 and <20;
            double depth=Math.Sin(x*.05+Math.Sin(y*.07)*2)+Math.Sin(y*.08);
            string hue=edge>1.02?"24405f":edge>.94?"e4f4f8":edge>.88?"a9cbdd":shine?"86b7cf":depth>.9?"6da2bf":depth<-.8?"517fa3":"5f90b1";
            ice.SetPixel(x,y,Canvas.Ink(hue));
        }
        var random=new Random(12);
        for(int i=0;i<9;i++){
            int x=random.Next(170,305),y=random.Next(95,185);
            for(int k=0;k<14;k++){
                ice.SetPixel(x,y,Canvas.Ink("c4e4ee"));ice.SetPixel(x,y+1,Canvas.Ink("41698d"));
                x+=random.Next(1,3);y+=random.Next(-1,2);
            }
        }
        return ice;
    }
}
