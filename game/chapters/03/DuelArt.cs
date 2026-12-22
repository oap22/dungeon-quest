using System;
using Stance=ThirdTrial.Stance;

public partial class Room
{
    void DrawDuel(ThirdTrial t,Foe f)
    {
        int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
        if(t.Lancer){
            for(int i=0;i<2;i++)Channel(-6+i*456,36,Arena.Top,Arena.Bottom);
            for(int i=0;i<2;i++)foreach(int b in new[]{72,226})Column(12+i*456,b);
        }
        for(int a=Arena.Left+1;a<Arena.Right-3;a+=6)for(int b=Arena.Top+1;b<Arena.Bottom-2;b+=6)
            if(t.DuelDanger(new(a,b)))Box(a,b,4,3,t.Clock<t.Duration-.24f?"f28c62":"ffe1ad");
        bool hurt=f.Flash>0;
        if(t.Lancer){
            if(t.Pose==Stance.Embedded)Form("trident",14,84,g=>ThirdGuardians.Trident(g,0)).Show(frame,(int)t.Spear.X,(int)t.Spear.Y,7);
            if(t.Pose==Stance.Dive){Ring(t.Target,42,"f1ce74");return;}
            bool armed=t.Pose is not (Stance.Embedded or Stance.Frenzy);
            Form($"lancer{hurt}{armed}",46,94,g=>ThirdGuardians.Lancer(g,hurt,armed)).Show(frame,x,y,24);
        }else{
            bool parry=t.Pose==Stance.Parry;
            Form($"eirik{hurt}{parry}",50,96,g=>ThirdGuardians.Eirik(g,hurt,parry)).Show(frame,x,y,24);
            if(t.Pose==Stance.Ice){
                // The commander stands behind the front of the ice, not inside a wall.
                for(int i=-4;i<=4;i++){
                    int h=62-Math.Abs(i)*9+i*i%3*4,u=x+i*7,v=y+7-Math.Abs(i);
                    for(int j=0;j<h;j++){
                        int w=Math.Min(4,j/3);
                        frame.Tint(u-w-1,v-h+j,Canvas.Ink("1f4668"),.8f);frame.Tint(u+w+1,v-h+j,Canvas.Ink("1f4668"),.8f);
                        for(int k=-w;k<=w;k++)frame.Tint(u+k,v-h+j,Canvas.Ink(k<-1?"dff8ff":k<1?"8fcfe6":"5c9abb"),k<-1?.7f:.55f);
                    }
                }
            }
        }
        if(t.Open)Ring(f.Enemy,29,"fff6a8");
    }
    void Channel(int x,int w,int from,int to)
    {
        // Water runs between two worn kerbs, a hand below the floor.
        Box(x-5,from,w+10,to-from,"14242e");Box(x-4,from,3,to-from,"6b8b8d");Box(x+w+1,from,3,to-from,"55747a");
        Box(x-4,from,1,to-from,"9dbab0");Box(x,from,w,to-from,"163b4e");Box(x,from,4,to-from,"0e2636");
        for(int y=from;y<to;y++){
            int a=(int)(5*Math.Sin(y*.09+clock)+3*Math.Sin(y*.21));
            Box(x+w/2-w/5+a,y,w/3,1,"1c495b");
            if((y+w)%11==0){
                int u=x+6+(int)((y*37+clock*14)%Math.Max(1,w-18));
                Box(u,y,10,1,"57a8a7");Box(u+3,y+2,5,1,"2f7780");
            }
        }
        for(int y=from+12;y<to;y+=22){Box(x-5,y,5,1,"14242e");Box(x+w,y+9,5,1,"14242e");}
        if(from>Arena.Top)Box(x-5,from-3,w+10,3,"9dbab0");
        if(to<Arena.Bottom){Box(x-5,to,w+10,4,"6b8b8d");Box(x-5,to,w+10,1,"9dbab0");}
    }
    void Column(int x,int y)=>Form("column",20,60,g=>{
        g.Oval(0,1,18,7,"14242e");g.Oval(0,-1,17,6,"55747a");g.Oval(-1,-2,14,4,"7b9590");
        const string stone="14242e 2e4d56 4d6e74 7b9590 b7cdbb";
        for(int k=-10;k<=10;k++)g.Box(k,-46,1,44,stone.Split(' ')[Math.Abs(k)==10?0:k%5==0?1:k<-5?4:k<1?3:k<6?2:1]);
        g.Plate(-15,-54,31,9,"2f1a2a 7a5a3a bea16b dcc48c f6e6b4");g.Plate(-12,-46,25,4,stone);
        for(int j=0;j<9;j++)g.Box(-9+j*7%17,-12+j%4*2,4,2,"3f7a68");
    }).Show(frame,x,y,17);
}
