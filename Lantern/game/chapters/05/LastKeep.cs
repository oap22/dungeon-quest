using Godot;
using System;

public partial class LastKeep:CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)=>HollowKingdom.StoneCity(visit,true);
}

public partial class Room
{
    partial void FifthDetails()
    {
        if(visit.Challenge is not RoyalTrial t)return;
        bool depths=visit.Chamber.Y<=-7;
        if(t.Phase==2 && !t.Broken){
            Stamp("meadow",-180,-175);
            Actor("02",187,137);Actor("08",286,166);Actor("05",336,149);
            return;
        }
        for(int i=0;i<7;i++){
            int x=89+i*50;
            string trim=depths?"7a679e":"d8a559";
            Box(x-17,28,34,24,"251e3b");Oval(x,28,17,16,"251e3b");
            Box(x-14,28,28,20,trim);Oval(x,28,14,13,trim);
            for(int j=-1;j<=1;j++){
                int a=x+9*j;
                Box(a-4,22+Math.Abs(j)*4,8,23-Math.Abs(j)*4,depths?"41316a":"9ab5cc");
                Box(a-3,24+Math.Abs(j)*4,3,13,depths?"897fc6":"fef6dc");
            }
            if(i!=3)Diamond(x,39,"fff8be");
        }
        if(depths){
            for(int i=0;i<66;i++){
                int x=65+i*89%350,y=232-(int)((clock*23+i*37)%170);
                Box(x,y,1,3,i%3==0?"fdcf76":"ab93f4");
            }
        }else{
            for(int y=57;y<230;y+=15){
                Box(192,y,96,15,"852d46");Box(197,y,86,14,"993449");
                Box(194,y,2,15,"e0b778");Box(284,y,2,15,"e0b778");
                Diamond(203,y+6,"ce865b");Diamond(275,y+6,"ce865b");
            }
        }
        if(t.Active)for(int i=0;i<t.Count;i++){
            var p=t.Stations[i*7/t.Count];
            int x=(int)p.X,y=(int)p.Y;
            Oval(x,y,14,6,"201932");Box(x-10,y-24,20,24,"59446b");
            Box(x-8,y-22,3,20,"b69c7e");Box(x-13,y-27,26,6,"987459");
            if(i==t.Index)Ring(p,21,"ffdf85");
            Diamond(x,y-29,i<t.Index?"72ead6":i==t.Index?"fff5a3":"807188");
        }
        if(t.Warning>0){
            for(int x=68;x<416;x+=8)for(int y=60;y<233;y+=8)
                if(t.Threat(new(x,y)))Box(x,y,5,3,t.Warning>.45f?"ffb370":"ff5149");
        }
        var foes=visit.Hero.Fight.Foes;
        if(t.King && foes.Length>0 && foes[0].Life>0){
            int x=(int)foes[0].Enemy.X,y=(int)foes[0].Enemy.Y;
            if(t.Phase>=3){
                for(int i=-1;i<=1;i+=2)for(int j=0;j<4;j++){
                    int u=x+i*(19+13*j),v=y-24-(int)(22*Math.Sin(clock+j));
                    Stroke(x,y-19,u,v,9,"281731");Stroke(x,y-20,u,v,2,"e9ad49");
                    Diamond(u,v,"ffdd99");
                }
            }
            Actor("hood",x,y);
            if(t.Phase>0){
                Oval(x,y-35,9,10,"d8d8d8");Box(x-6,y-38,12,10,"cb9f7e");
                Box(x-5,y-36,3,2,"3f2337");Box(x+2,y-36,3,2,"3f2337");
                for(int j=-2;j<=2;j++)Box(x+j*4-1,y-51+Math.Abs(j),3,9,"f7c365");
                Box(135,249,210,9,"221420");Box(138,251,(int)(204*foes[0].Life/20),5,"e3a048");
            }
            return;
        }
        for(int i=0;i<foes.Length;i++){
            var f=foes[i];if(f.Life<=0 || f.Enemy.X<0)continue;
            int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
            if(f.Attack>1.65f)Stroke(x,y,x+(int)(t.Aim[i].X*61),y+(int)(t.Aim[i].Y*61),3,"ffb85e");
            if(visit.Chamber.Enemy=="Unwritten")Actor(i==0?"02":i==1?"08":"05",x,y);
            else Knight(x,y,false,t.Copy!="" || i==3,t.Copy!=""?"241733":"933d54",f.Flash>0);
        }
    }
}
