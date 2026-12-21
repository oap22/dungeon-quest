using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void RiverDetails()
    {
        if(visit.Challenge is not RiverTrial t)return;
        string eye=t.Late?"d98eff":"ffd470";
        bool wood=visit.Temple.Door=="grove";
        for(int i=0;i<4;i++){
            int x=i%2==0?83:397,y=i<2?81:217;
            if(wood){
                for(int j=-2;j<=2;j++){
                    Stroke(x,y-25,x+j*10,y+5,6,"231b26");
                    Stroke(x,y-25,x+j*10,y+3,3,"735440");
                    Oval(x+j*8,y-24+j*j,11,7,"23543d");
                    Oval(x+j*8,y-27+j*j,10,5,"41754a");
                }
                for(int j=0;j<4;j++){
                    int a=x+j*4,b=y+j%2*4;
                    Box(a,b-6,2,7,"75b3a0");Oval(a,b-6,4,2,"4be2ba");Box(a-2,b-8,3,1,"cdf9dc");
                }
            }else{
                Oval(x,y,16,9,"271b2b");Oval(x,y-3,12,6,"c04028");
                for(int j=0;j<5;j++)Oval(x+j*4-9,y-7,3,6+(int)(Math.Sin(clock*8+j)*4),"ffa542");
                Box(x-15,y-2,30,4,"58303b");
            }
        }
        if(t.Serpent){
            for(int i=0;i<4;i++){
                var p=RiverTrial.Outlets[i];
                int a=(int)p.X,b=(int)p.Y;
                Oval(a,b,25,17,"261d2b");Oval(a,b,22,14,"735458");
                Oval(a,b,18,10,t.Valve==i?"7bfaff":t.Outlet==i?"ff9139":"382a3c");
                Stroke(a-7,b-6,a+7,b+6,3,"c68a50");Stroke(a-7,b+6,a+7,b-6,3,"c68a50");
            }
        }
        if(t.Alive && (t.Roots || t.Serpent) && t.Clock<t.Warning+.25f){
            var scatter=new Random(83);
            for(int a=66;a<=416;a+=10)for(int b=56;b<=232;b+=11){
                int x=a+scatter.Next(5),y=b+scatter.Next(6);
                int lean=scatter.Next(-5,6),length=scatter.Next(6,15);
                if(!t.Threat(new V(x,y)))continue;
                bool rise=t.Clock>=t.Warning;
                Oval(x,y,5,2,t.Roots?"202323":"371727");
                string core=t.Serpent?t.Late?"ff89ea":"ff8537":"dcbc65";
                if(!rise){
                    Stroke(x-3,y+1,x,y-2,1,core);
                    Stroke(x,y-2,x+4,y,1,core);
                    if(t.Roots)Box(x-1,y-5,2,4,"b2d05a");
                    continue;
                }
                Stroke(x,y,x+lean,y-length,4,t.Roots?"362026":"b63420");
                Stroke(x+1,y-1,x+lean,y-length,2,core);
                Box(x+lean,y-length-2,1,3,"fffac5");
            }
        }
        if(t.Lit)for(int i=0;i<40;i++)
            Box((int)(visit.Feet.X+55*Math.Sin(i*.157+clock)),(int)(visit.Feet.Y+35*Math.Cos(i*.157+clock)),2,2,"ffe482");
        if(t.Roots){
            for(int d=-1;d<=1;d+=2)for(int j=1;j<=5;j++){
                int x=240+d*(35+j*20),y=31+j*7;
                Stroke(240,58,x,y,11,"251e29");Stroke(240,55,x,y,7,"704230");
                Stroke(240,53,x,y-2,2,"a37946");
                Oval(x,y-14,21,14,t.Alive?"2e4e3e":"55884a");
                Oval(x,y-21,16,9,t.Alive?"476340":"91b956");
                for(int i=0;i<28;i++){
                    int a=x-17+(i*19+j*7)%34,b=y-30+(i*11+j)%18;
                    Box(a,b,3+i%3,2,t.Alive?t.Late?i%2==0?"866455":"382836":i%2==0?"648744":"285841":"b8d167");
                    if(!t.Alive && i%6==0)Box(a,b,3,3,"ffeb97");
                }
            }
            Oval(240,49,31,31,"302431");Oval(240,47,26,29,"704531");
            for(int i=-2;i<=2;i++)Stroke(240+i*10,35,240+i*8,67,3,"463039");
            for(int i=-4;i<=4;i++){
                int x=240+i*6;
                Stroke(x,29,x+i,42,1,"996448");
                Stroke(x+i,49,x,59,2,"4c2821");
            }
            if(t.Alive){
                for(int d=-1;d<=1;d+=2)Stroke(240+d*8,45,240+d*17,41,3,eye);
                Oval(240,66,10,11,t.Opening>0?"ff942a":"3a2424");
                if(t.Opening>0)Oval(240,66,6,7,"fff3a1");
            }
        }
        var foes=visit.Hero.Fight.Foes;
        for(int i=foes.Length-1;i>=0;i--){
            var foe=foes[i];
            if(foe.Life<=0 || i==0 && t.Roots)continue;
            int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
            Oval(x,y,16,6,"1d1829");
            if(t.Serpent){
                var tail=RiverTrial.Outlets[(t.Outlet+3)%4];
                if(V.Distance(tail,foe.Enemy)<70)tail=V.Lerp(tail,RiverTrial.Outlets[(t.Outlet+2)%4],.6f);
                for(int j=7;j>=0;j--){
                    var p=V.Lerp(foe.Enemy,tail,j/8f);
                    int a=(int)p.X,b=(int)p.Y-10+(int)(Math.Sin(clock*4+j)*3);
                    Oval(a,b,15,13,"23182a");Oval(a,b-2,13,10,t.Opening>0?"65b9d0":"614255");
                    for(int k=-2;k<=2;k++){
                        Stroke(a+k*5,b-4,a+k*4-2,b+4,4,t.Opening>0?"609fc5":"332c45");
                        Stroke(a+k*5,b-4,a+k*4-2,b+4,1,t.Opening>0?"b1fff6":"8a6579");
                    }
                    Stroke(a-7,b,a,b-12,4,t.Opening>0?"ceffff":t.Late?"de76fa":"ff7735");
                    Stroke(a,b-12,a+5,b-3,2,t.Opening>0?"9ae2ff":"ffc759");
                }
                Oval(x,y-12,17,14,"372537");
                for(int d=-1;d<=1;d+=2){
                    Stroke(x+d*10,y-21,x+d*22,y-34,6,"2b1d38");
                    Stroke(x+d*10,y-22,x+d*22,y-35,2,"ff8735");
                    Stroke(x+d*4,y-17,x+d*14,y-22,4,"a25852");
                    Stroke(x+d*10,y-4,x+d*9,y+3,3,"ffe7b1");
                }
                Oval(x,y-7,12,6,"a54d3b");
                Box(x-6,y-7,3,2,"201421");Box(x+3,y-7,3,2,"201421");
            }else{
                string hide=foe.Flash>0?"fff0ba":wood?"567b53":"b45439";
                for(int d=-1;d<=1;d+=2){
                    Stroke(x+d*6,y-13,x+d*10,y,5,"211628");
                    Stroke(x+d*5,y-18,x+d*12,y-31,5,"302034");
                    Stroke(x+d*5,y-17,x+d*12,y-31,2,hide);
                }
                Oval(x,y-15,14,13,"281e2c");Oval(x,y-17,12,10,hide);
                Oval(x,y-11,8,5,"3a2531");
                if(foe.Attack>1.65f || t.Healing)Stroke(x-9,y-32,x+9,y-32,3,t.Healing?"74ff72":"ffd971");
            }
            for(int d=-1;d<=1;d+=2)Box(x+d*6-2,y-17,4,3,eye);
        }
        if(t.Alive && (t.Roots || t.Serpent)){
            Box(150,248,180,6,"191320");
            Box(151,249,(int)(178*foes[0].Life/(t.Roots?8:6)),4,t.Opening>0?"f6ce60":"c34257");
        }
    }
}
