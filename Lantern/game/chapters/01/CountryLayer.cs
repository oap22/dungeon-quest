using Godot;

public abstract partial class CountryLayer : Node2D
{
    internal abstract Image Terrain(Visit visit,Image tree,Image meadow);
}

public partial class Room
{
    partial void DrawPassage();
    CountryLayer section;
    int sectionNumber;
    (string Area, string[] Victories, bool Blessed, bool CastleOpen) landscapeState;
    Image landscape;
    void DrawCountry()
    {
        if(visit.Chamber!=null){DrawHall();return;}
        var district=visit.Current;
        if(sectionNumber!=district.Chapter){
            section?.QueueFree();
            var scene=Campaign.Scene(district.Chapter);
            section=GD.Load<PackedScene>(scene).Instantiate<CountryLayer>();
            AddChild(section);
            sectionNumber=district.Chapter;
            landscapeState=default;
        }
        // A victory replaces the array. The scenery can change even while the camera stays in town.
        var progress=visit.Progress;
        var state=(progress.Area,progress.Victories,progress.Blessed,progress.CastleOpen);
        if(landscapeState!=state){
            landscape?.Dispose();
            landscape=section.Terrain(visit,art["tree"],art["meadow"]);
            landscapeState=state;
        }
        frame.BlitRect(landscape,new(cx,cy,480,270),Vector2I.Zero);
        if(visit.Progress.Area=="crossroads"){
            if(visit.ClosedPass){
                for(int i=0;i<12;i++){
                    int a=356+i*9-cx;
                    Box(a,21-cy,8,32,"312430");Box(a+2,22-cy,4,28,"966242");
                }
                Box(356-cx,37-cy,108,6,"543434");
            }
            int x=318-cx,y=201-cy;
            Box(x+41,y-34,7,47,"3e2730");
            Box(x+42,y-33,3,44,"bd8356");
            void Board(string name,int a,int b){
                Box(a,b,Width(name)+12,16,"2a1b24");
                Box(a+1,b+1,Width(name)+10,13,"75432b");
                Box(a+1,b+1,Width(name)+9,1,"c08b55");
                Label(name,a+5,b+3);
            }
            Board("Weald",x,y-32);
            Board("Peaks",x+38,y-14);
        }
        if(visit.Progress.Area=="elderhollow"){
            int a=497-cx,b=225-cy;
            Box(a-29,b-58,58,31,"3f2630");
            Box(a-27,b-56,54,24,"6d4436");
            for(int j=-1;j<=1;j++)ItemIcons.Draw(frame,"potion",a+j*17,b-46);
            Person("Elowen","12",497,225);
            Box(a-31,b-11,62,13,"452532");Box(a-30,b-10,60,6,"bb8251");
        }
        if(district.Settlement){
            int x=346-cx,y=213-cy;
            Box(x-20,y-31,7,34,"462a28");
            Box(x-18,y-31,3,32,"b77a47");
            Box(x-21,y-39,43,23,"39212c");
            Box(x-20,y-38,41,20,"bc7948");
            Box(x-18,y-36,37,16,"613c39");
            Label("INN",x-9,y-32,"gold");
            Oval(x+13,y-9,5,6,"ffac47");Oval(x+13,y-10,3,4,"fff6ae");
        }
        if(visit.Progress.Area=="greyhold"){
            Person("Hilda","15",312,286);
            Person("Oren","03",454,211);
            if(visit.Progress.InsigniaReturned)
                for(int i=0;i<5;i++)Diamond(294+i*8-cx,298-cy,"c1e3fa");
        }
        if(visit.Local!=""){
            if(visit.Local=="Iris"){
                int x=531-cx,y=250-cy;
                for(int i=0;i<70;i++){
                    int half=10+i/11;
                    Box(x-half,y-70+i,half*2,1,(i/15)%2==0?"c9af90":"97483b");
                    Box(x-half,y-70+i,4,1,"534153");
                }
                Box(x-15,y-88,30,18,"342d40");Box(x-10,y-86,20,12,visit.Progress.Lighthouse?"ffed93":"4d5965");
                for(int j=0;j<15;j++)Box(x-j,y-103+j,j*2+1,1,"ac4d3d");
            }
            if(visit.Local=="Zahra"){
                int x=526-cx,y=245-cy;
                Oval(x,y,22,8,"685446");Box(x-17,y-12,34,13,"c7995f");
                Box(x-10,y-43,14,30,"c5a776");Oval(x-4,y-50,8,10,"deb875");
                if(visit.Progress.Taken.Contains("tomb:Relic of Memory")){
                    Oval(x,y+4,30,7,"216680");Oval(x,y+3,25,4,"46a7ae");
                    for(int i=0;i<5;i++)Box(x+7,y-29+(int)(visit.Time*20+i*7)%31,2,3,"bdffff");
                }
                Stroke(x,y-40,x+14,y-31,5,"e6c590");Oval(x+15,y-25,5,6,"cead77");Box(x+10,y-21,10,10,"bd935c");
            }
            Person(visit.Local,visit.Local switch{"Maren"=>"03","Zahra"=>"05","Iris"=>"12","Freya"=>"06",_=>"07"},498,285);
        }
        DrawPassage();
        Hero();
        Sprinkle(false);
        DrawHealth();
        int width=Width(district.Name);
        Box(234-width/2,8,width+12,16,"1c1726");
        Label(district.Name,240-width/2,12,"gold");
    }
}
