using Godot;
using System;

public partial class HollowKingdom:CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)=>Stonework.City(visit,tree);
}

public partial class Room
{
    partial void Roofed(ref bool roofed)=>roofed=visit.Map==Visit.Place.Country && Stonework.Roofed(visit.Progress.Area);
    partial void FourthDetails()
    {
        if(visit.Challenge is SecretTrial && visit.Temple.Door=="armory")DrawRelief();
        // BoutView draws the two wardens on top of the hall.
        if(visit.Challenge is TwinWardens)DrawRelief();
        if(visit.Challenge is not OathTrial t)return;
        DrawRelief();
        CathedralThings();
        var hall=visit.Chamber;
        if(t.Lesson){
            if(hall.Enemy=="Wind" && t.Clock%3>2.1f)
                for(int i=0;i<16;i++)Box(66+(i*97+(int)(t.Clock*208))%326,67+i*37%160,13,1,"9fbccc");
            for(int i=0;i<6;i++){
                int x=167+i*29;
                Box(x-8,33,23,16,"22192c");
                Label((OathTrial.Sequence[i]+1).ToString(),x,36,i<t.Riddle?"type":"gold");
            }
            for(int i=0;i<3;i++){
                var point=OathTrial.Stones[i];
                int x=(int)point.X,y=(int)point.Y;
                Reliquary(x,y,hall.Enemy,"ffefb4");
                Box(x-5,y-18,11,13,"241932");Label((i+1).ToString(),x-2,y-16);
            }
            return;
        }
        if(t.Horde!=null){DrawPack(t.Horde);return;}
        var party=visit.Hero.Fight.Foes;
        // Caelan leaves no foe behind once the chamber is cleared.
        if(party.Length>0 && t.Echo && t.Arc>0){
            for(int y=Arena.Top+5;y<Arena.Bottom;y+=8)for(int x=Arena.Left+1;x<Arena.Right;x+=8)
                if(t.InEcho(new(x,y)))Diamond(x,y,"ff7149");
        }
        if(hall.Guardian=="Caelan"){
            if(!visit.Progress.Armor && visit.Hero.Fight.Cleared)ItemIcons.Draw(frame,"armor",155,130);
        }
        for(int i=0;i<party.Length;i++){
            var f=party[i];if(f.Life<=0)continue;
            int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
            bool heavy=i==0 && !t.Shattered && hall.Enemy=="Sentinel";
            if(f.Attack>1.65f){
                var end=f.Enemy+t.Intent[i]*(heavy?86:36);
                Stroke(x,y,(int)end.X,(int)end.Y,2,"ffc87c");
            }
            Knight(f,t.Intent[i],t.Kneeling,heavy || hall.Guardian=="Caelan" && !t.Shattered,i==1?"88394f":"354b79",hall.Enemy);
        }
        if(hall.Guardian=="Caelan" && party.Length!=0 && party[0].Life>0){
            BossBar(party[0].Life/12,t.Shattered?"e0b669":"ca425a",party[0].Flash>0);
        }
    }
}
