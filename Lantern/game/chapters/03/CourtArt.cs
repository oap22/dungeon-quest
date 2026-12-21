using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawCourt(ThirdTrial t,Foe[] foes)
    {
        var king=foes[0];
        if(t.Azhar){
            Ring(new(240,145),40,t.Light>0?"fff8b0":"cc8952");
            Oval(240,145,10,5,"fbd37e");Oval(240,144,6,3,"fffbc3");
            if(t.Light>0)Stroke(240,145,(int)king.Enemy.X,(int)king.Enemy.Y,2,"fff8b0");
            if(t.Chant>0){
                Box(167,Foot(235),146,7,"371d3e");Box(169,Foot(237),(int)(142*t.Chant/4.5f),3,"d285ea");
                for(int j=0;j<8;j++)Diamond(175+j*18,228,"ffb777");
            }
            if(t.Clock<1.95f && t.Light<=0){
                Ring(t.Target,31,"e28e62");
                for(int j=-2;j<=2;j++)Box((int)t.Target.X+7*j,(int)t.Target.Y-6,4,10,"885479");
            }
        }
        for(int i=1;i<=t.Cap;i++){
            var f=foes[i];
            if(t.Azhar){
                int a=(int)t.Tomb(i).X,b=(int)t.Tomb(i).Y;
                Oval(a,b,14,6,"322135");Box(a-9,b-27,18,26,"765234");Box(a-7,b-25,14,21,"b98743");
                for(int j=-1;j<=1;j+=2){
                    Box(a+j*7,b-24,1,23,"ecb75e");
                    Box(a+j*5,b-10,2,6,"624238");
                }
                Box(a-5,b-22,10,8,"50364a");Box(a-6,b-12,12,3,t.Light>0?"fff6b4":t.Chant>0?"e588ff":"372343");
            }
            if(f.Life<=0)continue;
            int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
            string wrap=f.Flash>0?"fffdf1":t.Light>0?"a78264":"e4c393";
            Oval(x,y,11,4,"241c29");
            for(int j=0;j<6;j++)Box(x-7+(j%2),y-26+j*4,14,3,wrap);
            Box(x-6,y-21,12,4,"251f35");Box(x-4,y-20,2,2,"ffc468");Box(x+3,y-20,2,2,"ffc468");
            if(t.Role(i)==ThirdTrial.Retainer.Priest){
                Box(x-8,y-31,16,6,"863a80");Box(x+10,y-25,2,25,"d58349");Diamond(x+11,y-26,"db96ff");
            }else if(t.Role(i)==ThirdTrial.Retainer.Soldier){
                Oval(x+7,y-9,8,9,"80522b");Oval(x+7,y-9,6,7,"d5a34b");
            }
            Stroke(x-6,y-17,x+6,y-10,2,"89563d");
            Box(x-4,y-6,3,5,"b27848");Box(x+2,y-6,3,5,"b27848");
            if(f.Attack<.5f && t.Light<=0)Ring(f.Enemy,38,"ea8156");
        }
        if(t.Executioner){
            int x=(int)king.Enemy.X,y=(int)king.Enemy.Y;
            if(king.Attack>0)Ring(king.Enemy,78,"ff9f6a");
            Sentinel(x,y,"cf8732",king.Flash>0,true,king.Attack>0);
            Stroke(x+8,y-12,x+25,y-43,3,"dda15b");Oval(x+25,y-40,12,7,"ffd674");
            Oval(x+26,y-43,9,6,"4e3840");Stroke(x+16,y-40,x+32,y-43,2,"ffdb7c");
            for(int i=-2;i<=2;i++)Box(x+i*4-1,y-40,2,11,"ad703f");
            return;
        }
        void Pharaoh(V p,bool shadow)
        {
            int x=(int)p.X,y=(int)p.Y;
            Oval(x,y,28,7,"281b2b");
            if(t.CourtPhase==1)y-=12+(int)(4*Math.Sin(clock*3));
            string gold=shadow?"9b678d":king.Flash>0?"fffde0":"efb857";
            for(int j=0;j<25;j++)Box(x-13-j/3,y-28+j,26+2*(j/3),1,j%6==0?gold:"435468");
            for(int j=-2;j<=2;j++)Box(x+j*9-4,y-52+Math.Abs(j)*3,8,24,j%2==0?gold:"357487");
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<6;i++){
                    int a=x+s*(20-i);
                    Stroke(a,y-49+i*4,a+s*4,y-46+i*4,2,"59354a");
                }
                Stroke(x+s*19,y-23,x+s*9,y-10,6,"282339");
                Stroke(x+s*19,y-23,x+s*9,y-10,4,gold);
                Stroke(x+s*12,y-23,x,y-16,3,"2f958f");
                Stroke(x+s*12,y-25,x,y-18,1,"ffe189");
                Stroke(x+s*7,y-51,x+s*16,y-60,3,gold);
            }
            Oval(x,y-54,7,7,"512b3d");Oval(x,y-54,5,5,gold);Oval(x-1,y-55,2,2,"fff6bf");
            Box(x-12,y-43,24,16,t.CourtPhase==2?"824d40":gold);
            Box(x-10,y-39,20,5,"382338");Box(x-7,y-38,3,2,"fb97a3");Box(x+5,y-38,3,2,"fb97a3");
            Box(x-4,y-30,9,11,"342640");Box(x-2,y-29,5,10,gold);
            for(int j=0;j<3;j++)Box(x-2,y-28+j*3,5,1,"866040");
            Diamond(x,y-14,shadow?"bf8bc2":"7de1c0");
            if(t.CourtPhase==2)Stroke(x-2,y-49,x+6,y-29,2,"382338");
            Box(x+23,y-40,3,40,gold);Ring(new(x+24,y-42),5,gold);
            if(t.Window==0)Ring(new(x,y-23),32,"b76cab");
        }
        for(int i=0;i<t.Doubles;i++)Pharaoh(t.Shadow(i),true);
        Pharaoh(king.Enemy,false);
    }
}
