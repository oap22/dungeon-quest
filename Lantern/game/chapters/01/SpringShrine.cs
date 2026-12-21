using Godot;
using System;

public partial class Room
{
    // Bake masonry and the wheel once. Moving water and pollen stay on separate layers.
    Image springStone;
    void CarveSpring()
    {
        var rng=new Random(515);
        frame.Fill(new Color("100f1c"));
        for(int j=0;j<15;j++){
            int y=68+j*12;
            for(int x=18-j%2*18;x<460;x+=36){
                Box(x,y,35,11,rng.Next(3)==0?"35303b":"302b35");
                Box(x+1,y,32,1,"4c4043");
                Box(x+2,y+1,1,8,"413942");
                Box(x+1,y+9,33,2,"242131");
                for(int i=0;i<10;i++)Box(x+rng.Next(28),y+1+rng.Next(9),rng.Next(1,7),1,i%3==0?"493c40":"282535");
            }
        }
        for(int j=0;j<7;j++)for(int x=12+j%2*13;x<449;x+=26){
            int y=j*10;
            Box(x,y,25,9,"29263a");Box(x+1,y,23,1,"514557");
            Box(x+2,y+1,21,2,"393448");Box(x+2,y+2,1,6,"474054");
            for(int i=0;i<6;i++)Box(x+rng.Next(21),y+rng.Next(8),3,1,"343044");
        }
        // A low, worn brass lip surrounds the spring.
        Oval(240,131,33,13,"1b1822");Oval(240,130,32,12,"826247");
        Oval(240,130,30,11,"43363a");Oval(240,130,26,9,"1b2733");
        for(int side=-1;side<=1;side+=2){
            int edge=240+side*219;
            Box(edge-22,0,44,270,"100f1c");
            for(int i=0;i<15;i++){
                int y=i*17;
                Box(edge-11,y,23,15,"342e3d");Box(edge-9,y,20,2,"5c4d4e");
                Box(edge-side*9,y,2,14,"695456");
            }
            for(int i=0;i<2;i++){
                int x=240+side*(106+81*i);
                Stroke(x,64,x+side*54,1,9,"161425");
                Stroke(x,64,x+side*54,1,5,"634337");
                Stroke(x-1,62,x+side*54,0,1,"aa7350");
                Box(x-5,0,11,76,"191724");Box(x-3,0,6,72,"694435");Box(x-2,0,1,68,"a57146");
                for(int k=0;k<3;k++){Box(x-5,7+24*k,11,4,"322837");Box(x-4,7+24*k,9,1,"8c7965");}
                int u=x-side*30;
                Oval(u,25,11,15,"121422");Box(u-11,25,23,25,"121422");
                for(int j=-8;j<=8;j++){
                    int top=14+j*j/7;
                    Box(u+j,top,1,47-top,j%4==0?"536583":"99c8cc");
                    for(int t=top;t<47;t++)
                        if((t+j+8)%12==0 || (t-j+8)%12==0)Box(u+j,t,1,1,"415067");
                }
                Box(u-12,48,25,4,"6b5860");Box(u-12,48,25,1,"c1aa86");
            }
            // Side troughs and clumps of maidenhair fern.
            for(int i=0;i<13;i++){
                int x=240+side*(190+rng.Next(16)),y=rng.Next(58,235);
                Oval(x,y,7,4,"151a27");Oval(x,y-2,6,3,"364249");
                for(int k=0;k<6;k++){
                    int a=x+rng.Next(-10,11),b=y-rng.Next(6,21);
                    Stroke(x,y,a,b,1,"536037");
                    for(int m=1;m<=4;m++)Box(x+(a-x)*m/4+(m%2==0?-3:0),y+(b-y)*m/4,4,2,m==4?"97a45c":"47704e");
                }
            }
        }
        // A bronze mill wheel in a bed of spring water, no arch or implied north exit.
        foreach(var (r,c) in new[]{(47,"121221"),(44,"493438"),(42,"a37444"),(40,"513332"),(36,"181929"),(33,"284458")})
            Oval(240,31,r,r,c);
        for(int i=0;i<16;i++){
            double a=i*Math.PI/8;
            int x=240+(int)(36*Math.Cos(a)),y=31+(int)(36*Math.Sin(a));
            Stroke(240,31,x,y,5,"211a28");Stroke(240,31,x,y,3,"99643a");Stroke(240,30,x,y-1,1,"e2ac63");
            Box(x-1,y-1,3,3,"fdd287");
        }
        Oval(240,31,12,12,"261e29");Oval(240,31,10,10,"9c683c");Oval(240,31,7,7,"203145");
        Diamond(240,31,"9aeed5");
        Oval(240,72,67,10,"151625");Oval(240,70,63,8,"756057");Oval(240,69,61,6,"284751");
        for(int i=0;i<2;i++){
            int y=i==0?236:250;
            Box(24,y,432,13,"1b1827");
            for(int x=24;x<450;x+=36){
                Box(x,y,35,10,"47383b");Box(x+1,y,33,2,"715344");Box(x+4,y+4,24,1,"5b4541");
            }
        }
        for(int i=0;i<7;i++){
            int x=219-i*2,y=226+i*6;
            Box(x,y,42+i*4,6,"251c29");Box(x,y,42+i*4,4,"694737");Box(x,y,42+i*4,1,"c09262");
        }
        // Window light falls diagonally across the flagstones.
        var light=new Color("b0e3fe");
        for(int i=0;i<4;i++){
            int x0=240+(i<2?-1:1)*(76+81*(i%2));
            for(int y=46;y<206;y++){
                int w=9+(y-46)/10;
                for(int k=-w;k<=w;k++){
                    int x=x0+k-(y-46)/4;
                    if(x<0 || x>=480)continue;
                    float alpha=.26f*(206-y)/160f*(1-Math.Abs(k)/(float)w);
                    if(k%6==0)alpha*=.65f;
                    frame.SetPixel(x,y,frame.GetPixel(x,y).Lerp(light,alpha));
                }
            }
        }
        springStone=frame.GetRegion(new(0,0,480,270));
    }

    void SanctuaryFloor()
    {
        if(visit.Mill.Room!=5)return;
        if(springStone==null)CarveSpring();
        else frame.BlitRect(springStone,new(0,0,480,270),Vector2I.Zero);
        var shrine=visit.Shrine;
        bool clear=shrine.Phase is Sanctuary.Move.Release or Sanctuary.Move.Quiet;
        int tick=(int)(clock*19);
        for(int i=-8;i<=8;i++){
            int x=240+i*2,y=48+Math.Abs(i)/2;
            Box(x,y,2,71-y,i%3==0?"417887":"305462");
            Box(x,y+(tick+i*i)%15,1,5,clear?"d4ffe5":"6ca6ba");
            Box(x+i,69+(tick+i*i)%4,4,1,"91c6cd");
        }
        for(int i=0;i<46;i++){
            int x=240+(i%2==0?-1:1)*(76+81*(i/2%2))+(i*13%23)-11;
            int y=(i*31+tick/2)%143;
            Box(x-y/4,46+y,1,1,i%3==0?"dbd6bb":"739098");
        }
        for(int i=0;i<26;i++){
            int x=218+(i*23+tick/3)%40,y=127+i%6;
            Box(x,y,3,1,clear?"7bccc3":"3b5561");
        }
        foreach(var p in Sanctuary.Pillars){
            int x=(int)p.X,y=(int)p.Y;
            Oval(x,y,21,8,"131323");
            for(int j=0;j<5;j++){
                int top=y-8-j*9,w=j is 0 or 4?16:12;
                Box(x-w,top,w*2,10,"211e2a");
                Box(x-w+1,top,w*2-2,8,"49404a");Box(x-w+2,top,w+3,7,"786456");
                Box(x-w+3,top,3,7,"aa906c");Box(x-w+1,top,w*2-3,1,"c2ad86");
                Box(x+7,top,2,8,"353040");
            }
            Oval(x,y-45,16,5,"bc9964");Oval(x,y-45,14,4,"473738");
            for(int k=-1;k<=1;k++){
                int h=3+(tick+x+k*3)%4;
                Oval(x+3*k,y-48,4,h,clear?"4cbe9e":"de702c");
                Oval(x+3*k,y-48,2,h/2,clear?"daffdf":"ffdc7a");
            }
            Box(x-4,y-34,9,17,"332538");Diamond(x,y-26,clear?"95ffe5":"ffc669");
        }
    }
}
