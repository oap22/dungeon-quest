using Godot;
using System;

public partial class HollowKingdom:CountryLayer
{
    internal override Func<LandFacts,Image,Terrain> Painter=>(facts,tree)=>new(Stonework.City(facts,tree));
}

public partial class Room
{
    partial void FourthFacts(ref LandFacts facts)=>facts=facts with {Dark=visit.CandlesOut};
    partial void Roofed(ref bool roofed)=>roofed=visit.Map==Visit.Place.Country && Stonework.Roofed(visit.Progress.Area);
    partial void FourthDetails()
    {
        if(visit.Challenge is SecretTrial && visit.Temple.Door=="armory")DrawRelief();
        // BoutView draws the two wardens on top of the hall.
        if(visit.Challenge is TwinWardens)DrawRelief();
        if(visit.Challenge is DinnerTrial dinner){DinnerScene(dinner);return;}
        if(visit.Challenge is not OathTrial t)return;
        DrawRelief();
        DrawWindows();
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
        for(int i=0;i<party.Length;i++){
            var f=party[i];if(f.Life<=0)continue;
            int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
            bool heavy=i==0 && hall.Enemy=="Sentinel";
            if(f.Attack>1.65f){
                var end=f.Enemy+t.Intent[i]*(heavy?86:36);
                Stroke(x,y,(int)end.X,(int)end.Y,2,"ffc87c");
            }
            Knight(f,t.Intent[i],heavy,i==1?"88394f":"354b79",hall.Enemy);
        }
    }
}
