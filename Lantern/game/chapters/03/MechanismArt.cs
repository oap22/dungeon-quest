using System;

public partial class Room
{
    void MechanismDetails(ThirdTrial t)
    {
        string light=t.Released?"fff5b4":"f6bd57";
        void Ray(int x,int y,int a,int b){
            Stroke(x,y,a,b,4,"bc7940");
            Stroke(x,y,a,b,2,light);
        }
        void Lens(int x,int y,bool turn){
            Oval(x,y,17,8,"2b1f31");Ring(new(x,y),13,"b57744");
            Stroke(x-9,y+(turn?9:-9),x+9,y+(turn?-9:9),4,"a8e9df");
            for(int s=-1;s<=1;s+=2){
                Box(x+s*13-2,y-2,5,5,"744133");Box(x+s*13-1,y-1,3,2,"fcce78");
            }
            Diamond(x,y,"fff5c2");
        }
        switch(t.HallName){
            case "Hall of Mirrors":
                Ray(139,221,139,98);
                if(t.Turned[0] || t.Released){
                    Ray(139,98,337,98);
                    Ray(337,98,337,t.Turned[1] || t.Released?202:53);
                }else Ray(139,98,72,98);
                Lens(139,98,t.Turned[0] || t.Released);
                Lens(337,98,!t.Turned[1] && !t.Released);
                Box(319,186,36,32,"432733");Box(322,189,30,26,"a6743e");
                Ring(new(337,202),10,t.Focused || t.Released?light:"603a38");
                break;
            case "Royal Passage":
                Ray(240,60,240,145);
                Ring(ThirdTrial.Wheel,23,"dfb66c");
                if(t.Reflecting || t.Released)Ray(240,145,373,145);
                Box(363,123,25,44,"634430");
                Oval(375,145,10,12,"b38845");Ring(new(375,145),8,light);
                if(!t.Released)for(int j=0;j<3;j++)Diamond(207+32*j,177,j<3*t.Energy/.55f?light:"784737");
                break;
            case "Warm Watch":
                Box(149,74,182,132,"395b84");Box(151,76,178,128,"6996ba");
                for(int i=0;i<10;i++)Stroke(152+i*16,199,166+i*16,178,1,"9dc9db");
                for(int j=0;j<45;j++){
                    int a=154+j*37%153,b=87+j*41%112;
                    Box(a,b,7,1,"88b4ca");Box(a+4,b-2,5,1,"5684ab");
                }
                Ring(ThirdTrial.Basin,14,"ffe9aa");
                for(int i=0;i<2;i++){
                    int a=(int)ThirdTrial.Furnaces[i].X;
                    Box(a-19,67,38,34,"433041");Box(a-15,70,30,27,"8f6661");
                    Box(a-12,77,24,20,"321f2c");
                    for(int j=-1;j<=1;j++){
                        Box(a+j*10-4,69,9,6,"ac7853");Box(a+j*10-4,69,9,1,"d5ae74");
                        Box(a+j*8,90,2,7,"624246");
                    }
                    if(t.Turned[i] || t.Released)for(int k=-2;k<=2;k++){
                        int h=12+(int)(Math.Sin(k+clock*7)*5);
                        Box(a+4*k-2,96-h,4,h,"f68a44");Box(a+4*k-1,96-h/2,3,h/2,"ffe082");
                    }
                }
                int x=t.Released?316:(int)t.Block.X,y=t.Released?87:(int)t.Block.Y;
                Box(x-13,y-20,26,28,"235578");Box(x-11,y-18,22,22,"72d9e8");
                Box(x-11,y-18,22,5,"d0fcff");Box(x+6,y-12,5,16,"4896b4");
                Stroke(x-8,y-4,x,y-12,2,"c7ffff");break;
            case "Storm Stair":
                for(int i=-4;i<=4;i++){
                    int h=t.Released?5:45-Math.Abs(i)*5;
                    Box(236+i*10,86-h,9,h,"6c9fd5");Box(236+i*10,86-h,4,h,"cef5fd");
                }
                if(!t.Released){Stroke(235,52,245,68,3,"274471");Stroke(245,68,236,83,3,"274471");}
                break;
        }
    }
}
