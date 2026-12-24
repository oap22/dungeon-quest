using Godot;
using System;

public partial class LastKeep:CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)=>Stonework.SevenCourt(visit);
}

public partial class Room
{
    partial void FifthDetails()
    {
        if(visit.Challenge is not RoyalTrial t)return;
        if(staged!=null){staged();return;}
        bool depths=visit.Chamber.Y<=-7;
        if(t.Phase==2 && !t.Broken){
            Stamp("meadow",-180,-175);
            Actor("02",187,137);Actor("08",286,166);Actor("05",336,149);
            return;
        }
        DrawRelief();
        if(depths){
            for(int i=0;i<28;i++){
                int x=65+i*89%350,y=232-(int)((clock*23+i*37)%170);
                Box(x,y,1,3,i%3==0?"fdcf76":"ab93f4");
            }
        }
        if(t.Active)for(int i=0;i<t.Count;i++){
            var p=t.Stations[i*7/t.Count];
            int x=(int)p.X,y=(int)p.Y;
            if(t.King && i==0)continue;
            if(i==t.Index)Ring(p,21,"ffdf85");
            Reliquary(x,y,t.Phase==2?"Mirror":t.Phase==3?"Hammer":visit.Chamber.Enemy,
                i<t.Index?"72ead6":i==t.Index?"fff5a3":"807188");
        }
        bool eruption=t.King && t.Mark!=default && t.Time is >=RoyalTrial.Lead and <RoyalTrial.Lead+.16f && t.Warning==0 && (t.Phase!=4 || t.Active);
        if(t.Warning>0 || eruption){
            for(int x=Arena.Left+4;x<Arena.Right;x+=8)for(int y=Arena.Top+1;y<Arena.Bottom;y+=8)
                if(t.Threat(new(x,y))){
                    if(eruption){
                        int h=2+(x*7+y*11)%13;
                        Box(x,y-h,2,h,"f17743");Box(x,y-h,2,3,"fff1aa");
                    }else Box(x,y,4,2,t.Warning>.45f?"ffb370":"ff5149");
                }
        }
        var foes=visit.Hero.Fight.Foes;
        if(t.King && foes.Length>0 && foes[0].Life>0){
            int x=(int)foes[0].Enemy.X,y=(int)foes[0].Enemy.Y;
            if(t.Phase==0)Actor("hood",x,y);
            else{
                CrownedKing(x,y,t,foes[0].Flash>0);
                if(t.Active){
                    // First station lies directly behind the king.
                    var p=t.Stations[0];
                    if(t.Index==0)Ring(p,25,"ffdf85");
                    // Suspend its crystal above the crown so both silhouettes survive.
                    int u=(int)p.X,v=(int)p.Y-50;
                    Oval(u,v,8,8,"201630");
                    Ring(new(u,v),7,"ba8550");
                    Diamond(u,v,t.Index==0?"fff6ad":"72ead6");
                }
                BossBar(foes[0].Life/20,"e3a048",foes[0].Flash>0);
            }
            return;
        }
        for(int i=0;i<foes.Length;i++){
            var f=foes[i];if(f.Life<=0 || f.Enemy.X<0)continue;
            int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
            if(f.Attack>1.65f){
                var target=Visit.FloorPoint(f.Enemy+t.Aim[i]*24);
                if(visit.Chamber.Enemy=="Binder" || t.Copy=="starfall")target=visit.Feet;
                else Ring(target,t.Copy!=""?Math.Max(36,WeaponCombat.For(t.Copy).Range):i==1?72:i==2?55:41,"d88959");
                Stroke(x,y,(int)target.X,(int)target.Y,2,"ffb85e");
            }
            if(t.Copy=="" && Bestiary.All.ContainsKey(visit.Chamber.Enemy))VeilCreature(f,i,t);
            else Knight(f,t.Aim[i],false,t.Copy!="" || i==3,t.Copy!=""?"241733":"933d54",i==0?visit.Chamber.Enemy:"Guard");
        }
    }

    void CrownedKing(int x,int y,RoyalTrial trial,bool flash)
    {
        int b=y+(int)(Math.Sin(clock*3)*2);
        const string ink="180f25",gold="e4a249";
        string light=flash?"fffdf0":trial.Warning>0?"ff7854":"ffdc89";
        Loom(x,y,19,58);
        if(trial.Phase>=3){
            // Seven fragments of the seal, released as the last circuit turns.
            for(int j=trial.Phase==4?trial.Index:0;j<7;j++){
                double a=(j-3)*.51;
                int u=x+(int)(65*Math.Sin(a)),v=b-23-(int)(46*Math.Cos(a)+4*Math.Sin(clock*3+j));
                int m=(x+u)/2,n=(v+b)/2-4;
                Stroke(x,b-22,m,n,6,ink);Stroke(m,n,u,v,4,ink);
                Stroke(x,b-23,m,n,2,"9b5686");Stroke(m,n,u,v,1,light);
                Oval(u,v,5,6,ink);Diamond(u,v,light);
            }
        }
        // The hem of the robe drags on the seal and keeps his weight on it.
        for(int j=0;j<7;j++){
            int w=17+j-(j==6?3:0);
            Box(x-w,y-5+j,2*w+1,1,ink);
            if(j<5){Box(x-w+2,y-5+j,2*w-4,1,"512442");Box(x-w+2,y-5+j,w,1,"793047");Box(x-w+3,y-5+j,4,1,"9c4a5e");}
            if(j==4)Box(x-w+2,y-1,2*w-4,1,gold);
        }
        for(int i=-18;i<=18;i++){
            int h=35-Math.Abs(i)/2,n=y-8-b+h;
            Box(x+i,b-h,1,n+3,ink);
            Box(x+i,b-h+3,1,n,Math.Abs(i)==18?ink:i%6==0?"34213f":Math.Abs(i)<8?"793047":"512442");
            if(Math.Abs(i)==8 || Math.Abs(i)==16)Box(x+i,b-h+3,1,n,gold);
        }
        for(int d=-1;d<=1;d+=2){
            int u=x+d*23,v=b-(trial.Warning>0?39:19);
            Stroke(x+d*10,b-29,u,v,10,ink);Stroke(x+d*10,b-30,u,v,6,"69334c");
            Oval(u,v,4,4,light);
            if(trial.Warning>0)Ring(new(u,v),8,light);
            Stroke(x+d*15,b-33,x,b-21,3,gold);
            Stroke(x+d*14,b-35,x,b-23,1,light);
            Stroke(x+d*8,b-44,x+d*13,b-30,5,"8e8097");
        }
        Oval(x,b-42,10,11,ink);Oval(x,b-43,9,10,"c7bcc1");
        Box(x-6,b-46,13,12,"ab6656");Box(x-5,b-46,9,10,"dc9b70");
        Box(x-6,b-43,13,3,"4e2637");Box(x-4,b-42,3,1,light);Box(x+2,b-42,3,1,light);
        for(int i=-5;i<=5;i++)Box(x+i,b-36,1,7-Math.Abs(i),"dad0c3");
        for(int j=-2;j<=2;j++){
            int u=x+j*4,v=b-60+Math.Abs(j)*2;
            Box(u-2,v,5,b-47-v,ink);Box(u-1,v+1,3,b-49-v,gold);
            Box(u-1,v+1,1,4,light);
        }
        Box(x-9,b-50,19,2,gold);Diamond(x,b-51,"cf4952");Diamond(x,b-22,light);
    }
}
