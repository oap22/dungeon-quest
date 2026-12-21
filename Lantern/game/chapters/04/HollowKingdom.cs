using Godot;
using System;

public partial class HollowKingdom:CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)=>StoneCity(visit,false);

    internal static Image StoneCity(Visit visit,bool restored)
    {
        var image=Image.CreateEmpty(820,520,false,Image.Format.Rgba8);
        void Tile(int x,int y,int w,int h,string color)
        {
            var rect=new Rect2I(x,y,w,h).Intersection(new Rect2I(0,0,820,520));
            if(rect.HasArea())image.FillRect(rect,new Color(color));
        }
        var rng=new Random(visit.Current.Name.Length*139);
        image.Fill(new Color("191e2e"));
        for(int y=0;y<520;y+=10)for(int x=-(y%20);x<820;x+=20){
            bool open=visit.Current.Open(new(x+10,y+5));
            Tile(x,y,19,9,open?restored?"ac936f":rng.Next(2)==0?"625969":"595363":"343447");
            Tile(x+1,y,16,1,open?"887977":"424356");
            Tile(x+rng.Next(12),y+4,3,1,"3b3746");
        }
        void Tower(int x,int y,int height)
        {
            int top=y-height;
            Tile(x-38,top,76,height,"171828");
            for(int j=0;j<height;j+=8)for(int i=0;i<4;i++){
                int a=x-34+i*17,b=top+j;
                Tile(a,b,16,7,i==3?"39354a":i==0?"60556a":"4a4559");
                Tile(a,b,14,1,"706478");
            }
            for(int i=0;i<=3;i++)Tile(x-39+i*22,top-14,13,17,"686174");
            Tile(x-40,top+2,79,6,"322d41");Tile(x-40,top+2,79,2,"907774");
            for(int i=-1;i<=1;i++){
                Tile(x+i*19-5,top+18,10,26,"232032");
                Tile(x+i*19-3,top+20,5,21,restored?"f0b854":"393349");
                Tile(x+i*19-4,top+26,8,2,"171522");
            }
            Tile(x-12,y-37,24,36,"231d2e");Tile(x-9,y-40,18,36,"231d2e");
            for(int i=0;i<6;i++)Tile(x-9+i*3,y-36,2,32,"503444");
            Tile(x-12,y-24,24,3,"322134");Tile(x-9,y-16,3,4,"c89155");
            for(int i=0;i<12;i++)Tile(x-37+rng.Next(70),y-rng.Next(11),7,4,"68576a");
        }
        for(int x=70;x<820;x+=95){
            if(Math.Abs(x-410)<70)continue;
            Tower(x,174,rng.Next(99,145));
            Tower(x,490,rng.Next(80,131));
        }
        if(visit.Progress.Area=="hollow"){
            for(int i=0;i<7;i++){
                int x=278+i*44;
                Tile(x-15,199,31,10,"302c3e");Tile(x-12,196,25,5,"8d8081");
                Tile(x-8,174,16,22,"766c75");Tile(x-7,174,5,20,"ab9591");
                if(i==6){Tile(x-6,163,12,13,"ae9d89");Tile(x-7,168,13,3,"413544");}
                else for(int j=0;j<9;j++)Tile(x+j%3,173+j*2,2,3,"272435");
            }
        }
        return image;
    }
}

public partial class Room
{
    partial void FourthDetails()
    {
        if(visit.Challenge is not OathTrial t)return;
        var hall=visit.Chamber;
        for(int i=0;i<7;i++){
            int x=90+i*50,y=30;
            Box(x-9,y-17,18,26,"221e34");Oval(x,y-16,9,8,"221e34");
            string c=new[]{"ba7939","417f68","c54339","397b9f","d6a454","80bdbf","998099"}[i];
            for(int j=-1;j<=1;j++)Box(x+j*5-2,y-17,4,23,c);
            Diamond(x,y-12,"fff4b0");
            Stroke(x-7,y-4,x+7,y-4,2,"3e2e42");
        }
        if(t.Lesson){
            for(int i=0;i<6;i++){
                int x=167+i*29;
                Box(x-8,33,23,16,"22192c");
                Label((OathTrial.Sequence[i]+1).ToString(),x,36,i<t.Riddle?"type":"gold");
            }
            for(int i=0;i<3;i++){
                var point=OathTrial.Stones[i];
                int x=(int)point.X,y=(int)point.Y;
                Oval(x,y,22,10,"241e32");Oval(x,y-3,18,8,"74677a");
                Box(x-9,y-24,18,19,"49394a");Box(x-6,y-24,3,17,"9f7f69");
                Diamond(x,y-25,"ffbe58");Label((i+1).ToString(),x-2,y-16);
            }
            return;
        }
        if(t.Echo && t.Arc>0){
            for(int y=56;y<230;y+=8)for(int x=65;x<415;x+=8)
                if(t.InEcho(new(x,y)))Diamond(x,y,"ff7149");
        }
        var party=visit.Hero.Fight.Foes;
        if(hall.Guardian=="Caelan"){
            for(int i=0;i<3;i++)Ring(new(240,144),79+i*3,"896649");
            if(!visit.Progress.Armor && visit.Hero.Fight.Cleared)ItemIcons.Draw(frame,"armor",155,130);
        }
        for(int i=0;i<party.Length;i++){
            var f=party[i];if(f.Life<=0)continue;
            int x=(int)f.Enemy.X,y=(int)f.Enemy.Y;
            bool shield=!t.Shattered && i==0 && t.First<0;
            if(f.Attack>1.65f){
                var end=f.Enemy+t.Intent[i]*58;
                Stroke(x,y,(int)end.X,(int)end.Y,2,"ffc87c");
            }
            Knight(x,y,t.Kneeling,shield,i==1?"88394f":"354b79",f.Flash>0);
        }
        if(hall.Guardian=="Caelan" && party.Length!=0 && party[0].Life>0){
            Box(145,250,190,6,"251923");
            Box(146,251,(int)(188*party[0].Life/12),4,t.Shattered?"e0b669":"ca425a");
        }
    }
    void Knight(int x,int y,bool kneeling,bool shield,string cloth,bool flash)
    {
        Oval(x,y,15,5,"1a1725");
        string steel=flash?"fffacf":"8f9dac";
        int b=y+(kneeling?10:0);
        for(int d=-1;d<=1;d+=2){
            Stroke(x+d*5,b-19,x+d*8,y-3,7,"2c2337");
            Stroke(x+d*5,b-19,x+d*7,y-4,4,steel);
        }
        for(int i=0;i<26;i++)Box(x-9-i/5,b-33+i,18+2*(i/5),1,cloth);
        for(int i=0;i<4;i++){
            Box(x-9+i,b-31+i*4,18-2*i,4,"414458");
            Box(x-8+i,b-31+i*4,13-i,2,steel);
        }
        Oval(x,b-39,11,11,"242437");Oval(x,b-40,9,9,steel);
        Box(x-8,b-40,17,5,"272535");Box(x-1,b-47,3,15,"d5b175");
        for(int d=-1;d<=1;d+=2){
            Box(x+d*4-1,b-39,3,2,"f8dc84");
            Oval(x+d*11,b-28,6,5,"4e5269");Box(x+d*11-4,b-32,8,2,"e7b465");
        }
        Stroke(x-15,b-11,x-25,b-42,4,"42435a");Stroke(x-14,b-12,x-24,b-42,2,"d5dfed");
        Stroke(x-23,b-15,x-10,b-21,3,"cb974f");
        if(shield){
            Oval(x+10,b-18,10,15,"e0aa5a");Oval(x+10,b-18,8,13,"30384f");
            Stroke(x+10,b-27,x+10,b-9,2,"f0c479");Box(x+4,b-22,13,2,"f0c479");
        }
    }
}
