using System;

public partial class Room
{
    void RiverCreature(Foe foe,string species,RiverTrial t)
    {
        int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
        bool ready=foe.Attack>1.65f,hit=foe.Attack is >1.15f and <=1.65f;
        int bob=(int)(2*Math.Sin(t.Clock*6+x));
        int h=y-17+(ready?4:hit?-4:bob);
        const string dark="191322";
        string eye=ready?"fffbd2":t.Late?"f795ff":"ffd35c";
        string high=foe.Flash>0?"fffbd4":t.Late?"d795cf":"e59d56";
        void Eyes(int b){
            for(int d=-1;d<=1;d+=2){
                Stroke(x+d*3,b,x+d*8,b-2,4,dark);
                Stroke(x+d*3,b,x+d*7,b-1,2,eye);
            }
        }
        void Plate(int a,int b,int w,int r,string c){
            Oval(a,b,w,r,dark);Oval(a,b-1,w-1,r-2,c);
            Stroke(a-w/2,b-r+2,a+w/3,b-r+2,1,high);
        }
        Oval(x,y,17,5,dark);
        switch(species){
            case "Briarwolf":
                for(int d=-1;d<=1;d+=2){
                    int toe=x+d*(hit?16:11);
                    Branch(x+7*d,h-2,toe,y,8,"533540",high,d*4);
                    for(int i=-1;i<=1;i++)Box(toe+i*2,y-2,1,3,"fbd496");
                    Branch(x+7*d,h-6,x+14*d,h-21,9,"7e4236",high);
                    for(int i=0;i<3;i++)Branch(x+d*7,h+i*4,x+d*(18-i),h-6+i*7,7,"723c39",high);
                    Bud(x+d*12,h-9,d,true);
                }
                Plate(x,h,13,11,"844539");Eyes(h);
                Oval(x,h+6,7,5,"cd8859");Oval(x,h+4,4,3,dark);
                Box(x-4,h+8,2,4,"fff4c7");Box(x+3,h+8,2,4,"fff4c7");
                break;
            case "Sporecap":case "Rootling":case "Spitter":
                for(int d=-1;d<=1;d+=2){
                    for(int i=0;i<3;i++)Branch(x+d*4,h+3,x+d*(5+i*6),y-i,6,"844529",high,4*d);
                    Branch(x+d*5,h,x+19*d,h+(ready?-12:5),5,"a15932",high,d*4);
                    Bud(x+14*d,h-4,d,true);
                }
                Plate(x,h,12,12,"8c5035");
                for(int i=-2;i<=2;i++)Branch(x+i*4,h-6,x+i*3,h+10,3,"613028",high);
                Eyes(h);
                if(species=="Sporecap"){
                    Plate(x,h-10,19,10,"a33a3c");
                    for(int i=-2;i<=2;i++)Oval(x+i*6,h-15+i*i,2,2,"ffc378");
                    Stroke(x-14,h-6,x+14,h-6,2,"f4ad71");
                }else{
                    for(int i=-2;i<=2;i++)Bud(x+i*4,h-12+i*i,i<0?-1:1,true);
                    Oval(x,h-14,4,4,"a23938");Box(x-2,h-16,3,2,eye);
                    if(species=="Spitter")Plate(x,h+6,6,5,"391c37");
                }
                break;
            case "Bat":
                h-=7;
                for(int d=-1;d<=1;d+=2){
                    int tip=h+(ready?-17:(int)(14*Math.Sin(t.Clock*13)));
                    for(int i=0;i<22;i++){
                        int b=h-5+(tip-h)*i/22;
                        Box(x+d*(6+i),b,2,15-i/2+(i%7)/2,"673454");
                        Box(x+d*(6+i),b,2,2,high);
                        if(i%7==0)Box(x+d*(6+i),b+2,1,12-i/2,"ae5661");
                    }
                    Branch(x+4*d,h,x+9*d,h-15,6,"733b50",high);
                }
                Plate(x,h,10,10,"453047");Eyes(h);
                break;
            case "Slime":
                int r=ready?10:hit?18:13+bob;
                Plate(x,y-r,19,r,"a7432e");
                Oval(x-3,y-r-3,12,r-6,"ea692c");
                Oval(x-8,y-2*r+6,4,2,"ffe5a1");
                for(int i=-2;i<=2;i++)Oval(x+i*7,y-4,4,3,"d55b21");
                Eyes(y-r+2);break;
            case "Beetle":
                for(int d=-1;d<=1;d+=2){
                    for(int i=0;i<3;i++)Branch(x+7*d,h-6+i*6,x+20*d,h+i*7,4,"80402b",high,4*d);
                    Plate(x+d*(hit?11:7),h-4,10,14,"396074");
                    Branch(x+6*d,h+8,x+10*d,y+1,6,"aa6132",high,-d*4);
                }
                Plate(x,h+5,11,8,"442839");Eyes(h+5);break;
            default: // Armoured humanoids, each identified by its equipment.
                bool stone=species=="Stonebound",miner=species=="Miner",archer=species=="Archer";
                string metal=stone?"605262":archer?"366053":miner?"975736":"56717a";
                for(int d=-1;d<=1;d+=2){
                    Plate(x+d*7,y-4,6,5,"58343a");
                    Plate(x+d*(stone?16:11),h,stone?10:7,stone?13:8,metal);
                }
                for(int j=0;j<3;j++)Plate(x,h+6-j*5,11,6,metal);
                Plate(x,h-11,13,12,metal);
                Box(x-10,h-13,21,6,dark);Eyes(h-10);
                if(archer){
                    Branch(x+22,h,x+12,h-20,4,"915831",high,5);
                    Branch(x+22,h,x+12,h+15,4,"915831",high,5);
                    Stroke(x+12,h-19,x+12,h+14,1,"dbc88b");
                    Bud(x-5,h-21,-1,true);
                }else if(miner){
                    Box(x-15,h-17,31,4,"e49643");Oval(x,h-19,4,4,dark);Oval(x,h-19,2,2,eye);
                    Stroke(x+15,h+9,x+20,h-15,3,"ad6836");
                    Branch(x+11,h-17,x+29,h-10,5,"697586","e0ddd0");
                }else if(stone){
                    for(int i=-1;i<=1;i++)Branch(x+6*i,h-16,x+9*i,h-28+i*i*4,7,"933b35",high);
                    Stroke(x,h,x-3,h+6,2,"ff9345");
                }else{
                    Box(x-2,h-21,5,17,"c2914c");
                    Plate(x-12,h+2,10,12,"485365");Diamond(x-12,h+2,eye);
                    Stroke(x+17,h+7,x+(ready?14:23),h-24,4,"b9c9cd");Box(x+10,h-1,16,3,high);
                }
                break;
        }
        if(ready || t.Healing){
            string cue=t.Healing?"83ff91":"ffb754";
            for(int d=-1;d<=1;d+=2)Stroke(x+d*12,y-45,x+d*5,y-42,2,cue);
            Diamond(x,y-43,cue);
        }
    }
}
