using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void RiverDetails()
    {
        if(visit.Challenge is not RiverTrial t)return;
        string eye=t.Late?"d98eff":"ffd470";
        bool wood=visit.Temple.Door=="grove";
        RiverMotion(wood);
        if(t.Serpent){
            for(int i=0;i<4;i++){
                var p=RiverTrial.Outlets[i];
                int a=(int)p.X,b=(int)p.Y;
                Oval(a,b,25,17,"261d2b");Oval(a,b,22,14,"735458");
                Oval(a,b,18,10,!t.Alive?"396071":t.Valve==i?"7bfaff":t.Outlet==i?"ff9139":"382a3c");
                for(int j=-2;j<=2;j++){
                    int h=10-Math.Abs(j)*2;
                    Stroke(a+j*6,b-h,a+j*6,b+h,3,"342531");
                    Stroke(a+j*6-1,b-h,a+j*6-1,b+h,1,"dd9955");
                    Box(a+j*6-1,b-h-3,2,2,"ffe6a7");
                }
                if(t.Alive && (t.Valve==i || t.Opening>0 && t.Outlet==i))
                    for(int j=0;j<12;j++)Box(a-13+j*5%27,b-(int)(t.Clock*46+j*7)%26,2,4,"a6f6ff");
            }
        }
        if(t.Alive && (t.Roots || t.Serpent) && t.Clock<t.Warning+.25f){
            // Sample the actual hit test along the boundary, including the safe strip.
            for(int x=Arena.Left;x<=Arena.Right;x+=3)for(int y=Arena.Top;y<=Arena.Bottom;y+=3){
                if(!t.Threat(new V(x,y)))continue;
                if(!t.Threat(new V(x-3,y)) || !t.Threat(new V(x+3,y)) ||
                   !t.Threat(new V(x,y-3)) || !t.Threat(new V(x,y+3)))
                    Box(x,y,2,2,t.Clock<t.Warning?"ffb950":"fff2a4");
            }
            var scatter=new Random(83);
            for(int a=Arena.Left+2;a<=Arena.Right;a+=13)for(int b=Arena.Top+2;b<=Arena.Bottom;b+=13){
                int x=a+scatter.Next(5),y=b+scatter.Next(6);
                int lean=scatter.Next(-5,6),length=scatter.Next(6,15);
                if(y>Arena.Bottom || !t.Threat(new V(x,y)))continue;
                bool rise=t.Clock>=t.Warning;
                Oval(x,y,5,2,t.Roots?"202323":"371727");
                string core=t.Serpent?t.Late?"ff89ea":"ff8537":"dcbc65";
                if(!rise){
                    Stroke(x-4,y+1,x,y-2,1,core);
                    Stroke(x,y-2,x+4,y,1,core);
                    if(t.Roots)Box(x-1,y-5,2,4,"b2d05a");
                    continue;
                }
                Branch(x,y,x+lean,y-length,5,t.Roots?"743324":"bf3422",core,lean);
                Stroke(x+1,y-1,x+lean,y-length,2,core);
                Box(x+lean,y-length-2,1,3,"fffac5");
            }
        }
        if(t.Lit)for(int i=0;i<40;i++)
            Box((int)(visit.Feet.X+55*Math.Sin(i*.157+clock)),(int)(visit.Feet.Y+35*Math.Cos(i*.157+clock)),2,2,"ffe482");
        if(t.Roots){
            for(int d=-1;d<=1;d+=2)for(int j=1;j<=5;j++){
                int x=240+d*(35+j*20),y=31+j*7;
                Branch(240,56,x,y,15,"704230","d18b53",7*d);
                Branch(x,y,x+d*14,y+11,6,"774130","d99955",d*4);
                Bud(x+d*8,y+4,d,!t.Alive);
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
            for(int d=-1;d<=1;d+=2){
                for(int j=0;j<4;j++){
                    int a=240+d*(11+j*5);
                    Branch(a,35,a+d*(12+j*4),12+j*3,7,"7b432c","ecaa57",d*3);
                    Branch(a,52,a+d*12,74-j*2,8,"60312b","cc803c",d*5);
                    Bud(a+d*10,22+j*3,d,!t.Alive);
                }
                Branch(240+d*4,45,240+d*25,33,8,"9e572e","ffc77a",4*d);
                Branch(240+d*19,48,240+d*6,61,6,"66312d","c9783c",d*4);
            }
            Diamond(240,33,t.Alive?eye:"98f791");
            if(t.Alive){
                for(int d=-1;d<=1;d+=2)Stroke(240+d*8,45,240+d*17,41,3,eye);
                Oval(240,66,10,11,t.Opening>0?"ff942a":"3a2424");
                if(t.Opening>0){
                    Oval(240,66,6,7,"fff3a1");
                    for(int i=0;i<12;i++)Box(227+i*7%26,69-(int)(t.Clock*24+i*5)%19,2,2,"ffd768");
                }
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
                // Feed the tail out of the previous vent without snapping between lanes.
                float bend=Math.Clamp(1-V.Distance(tail,foe.Enemy)/84,0,1);
                tail=V.Lerp(tail,RiverTrial.Outlets[(t.Outlet+2)%4],bend*.53f);
                int segments=Math.Max(5,(int)Math.Ceiling(V.Distance(tail,foe.Enemy)/15));
                for(int j=segments;j>=0;j--){
                    var p=V.Lerp(foe.Enemy,tail,j/(float)segments);
                    int a=(int)p.X,b=(int)p.Y-10+(int)(Math.Sin(t.Clock*4+j*10f/segments)*3);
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
                    for(int j=0;j<3;j++)Branch(x+d*12,y-19+j*6,x+d*(26-j*2),y-27+j*9,7,"7d3845","f69f53",d*4);
                    Stroke(x+d*10,y-21,x+d*22,y-34,6,"2b1d38");
                    Stroke(x+d*10,y-22,x+d*22,y-35,2,"ff8735");
                    Stroke(x+d*4,y-17,x+d*14,y-22,4,"a25852");
                    Stroke(x+d*10,y-4,x+d*9,y+3,3,"ffe7b1");
                }
                Oval(x,y-7,12,6,"a54d3b");
                Box(x-6,y-7,3,2,"201421");Box(x+3,y-7,3,2,"201421");
                for(int d=-1;d<=1;d+=2){
                    Stroke(x+d*4,y-17,x+d*11,y-20,3,t.Opening>0?"90fbff":eye);
                    Branch(x+d*7,y-5,x+d*9,y+4,4,"fff5ce","f7c67a");
                }
                Diamond(x,y-23,t.Opening>0?"aaffff":"ffad54");
            }else RiverCreature(foe,t.Roots?i==1?"Rootling":"Spitter":visit.Chamber.Enemy,t);
        }
        if(t.Alive && (t.Roots || t.Serpent)){
            // The prompt uses the rows below, so the bar sits just above it.
            int top=Foot(238),life=(int)(178*foes[0].Life/(t.Roots?8:6));
            string tone=t.Opening>0?"f6ce60":"c34257";
            Box(149,top,182,9,"191320");Box(150,top+1,180,7,"6d5242");Box(151,top+2,178,5,"2a1c28");
            Box(151,top+2,life,5,tone);Box(151,top+2,life,1,t.Opening>0?"fff0a8":"f0808a");
            for(int d=0;d<2;d++){Diamond(149+d*181,top+4,"191320");Box(148+d*181,top+3,3,3,"e0b56a");}
        }
    }
}
