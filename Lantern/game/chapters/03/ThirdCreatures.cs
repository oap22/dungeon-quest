using System;

public partial class Room
{
    void ThirdCreature(Foe f,int tier)
    {
        const string edge="171729",gold="e09a4e";
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        bool hit=f.Flash>0,wind=f.Attack is >.72f and <1.3f,strike=f.Attack is >.54f and <=.72f;
        int lift=wind?7:strike?-4:0;
        string eyes=tier==0?"fff59e":tier==1?"ff9069":"ff6090";
        Oval(x,y,16,5,edge);
        void Face(int a,int b,string rim){
            Oval(a,b,11,10,edge);Oval(a,b-1,9,8,hit?"ffffff":rim);
            Box(a-9,b-2,19,6,edge);
            for(int s=-1;s<=1;s+=2){
                Box(a+s*5-2,b,4,2,eyes);
                Stroke(a+s*2,b-2,a+s*8,b-4,1,gold);
                for(int i=0;i<tier;i++)Stroke(a+s*(6+i*3),b-5,a+s*(9+i*4),b-11-i*3,2,"b44675");
            }
        }
        switch(visit.Chamber.Enemy){
            case "Eel":
                for(int i=28;i>=0;i--){
                    int a=x+(int)((10+i/3)*Math.Sin(i*.25+clock*4)),b=y-31+i-lift*(28-i)/28;
                    int r=7-i/5;
                    Oval(a,b,r+1,r+1,edge);Oval(a,b,r,r,hit?"ffffff":"287580");
                    Oval(a-2,b,2,1,i%3==0?"8cf4cd":"56a8a5");
                    if(i==0){Face(a,b,"55adac");Box(a-5,b+5,11,strike?6:2,edge);}
                }
                break;
            case "Sand Wraith":
                int bob=(int)(Math.Sin(clock*4)*3);
                for(int i=0;i<25;i++){
                    int a=x+(int)(Math.Sin(i*.28+clock*5)*i*.4),b=y-30+i+bob;
                    int r=14-i/2;
                    Box(a-r,b,r*2,1,edge);Box(a-r+2,b,r*2-4,1,hit?"ffffff":i%5==0?gold:"803d45");
                    Box(a-r+3,b,3,1,"e37d47");
                }
                Face(x,y-34+bob-lift/2,"ba5540");
                for(int i=0;i<12;i++){
                    int a=x+(int)(Math.Sin(clock*5+i)* (strike?36:18));
                    Box(a,y-i*2,4,1,"f0b463");
                }
                break;
            case "Frostling":
                for(int s=-1;s<=1;s+=2){
                    Stroke(x+s*5,y-16,x+s*15,y-2,6,edge);
                    Stroke(x+s*5,y-16,x+s*15,y-4,3,"84aebe");
                }
                for(int i=-3;i<=3;i++){
                    int h=36-Math.Abs(i)*5+lift;
                    Stroke(x+i*3,y-10,x+i*6,y-h,5,"254263");
                    Stroke(x+i*3,y-10,x+i*6,y-h,2,"b8f8ff");
                }
                Face(x,y-15-lift/2,"6eaebf");break;
            case "Winter Knight":
                Sentinel(x,y,"5c7093",hit,false,wind);
                for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)
                    Stroke(x+s*8,y-37+j*4,x+s*(17-j*2),y-50+j*6,3,"cfeff3");
                Stroke(x+13,y-14,x+(strike?34:20),y-38-lift,4,"81c5d7");
                Stroke(x+12,y-14,x+(strike?33:19),y-38-lift,1,"efffff");break;
            default:
                bool drowned=visit.Chamber.Enemy=="Tidebound";
                string cloth=hit?"ffffff":drowned?"438287":"d6b781";
                for(int s=-1;s<=1;s+=2){
                    Box(x+s*6-4,y-12,8,12,edge);Box(x+s*6-2,y-10,4,8,cloth);
                    int a=x+s*(strike?29:17),b=y-17-lift;
                    Stroke(x+s*8,y-22,a,b,7,edge);Stroke(x+s*8,y-22,a,b,4,cloth);
                    Oval(a,b,3,3,gold);
                }
                for(int j=0;j<5;j++){
                    Stroke(x-9,y-26+j*4,x+9,y-23+j*4,5,edge);
                    Stroke(x-8,y-26+j*4,x+8,y-23+j*4,3,cloth);
                }
                Face(x,y-35,cloth);
                if(drowned){
                    Ring(new(x,y-36),13,"af7843");
                    for(int j=-1;j<=1;j++)Box(x+j*5-1,y-43,2,15,"bc874b");
                    for(int j=0;j<5;j++)Ring(new(x+13,y-17+j*4),3,"96bcb2");
                }else{
                    Stroke(x-11,y-39,x+9,y-42,3,"ffdd99");
                    Stroke(x-8,y-25,x+7,y-11,3,gold);
                }
                break;
        }
    }
}
