using Godot;

public abstract partial class CountryLayer : Node2D
{
    internal abstract Image Terrain(Visit visit,Image tree,Image meadow);
}

public partial class Room
{
    CountryLayer section;
    int sectionNumber;
    string landscapeName;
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
            landscapeName=null;
        }
        if(landscapeName!=visit.Progress.Area){
            landscape?.Dispose();
            landscape=section.Terrain(visit,art["tree"],art["meadow"]);
            landscapeName=visit.Progress.Area;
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
        Hero();
        Sprinkle(false);
        DrawHealth();
        int width=Width(district.Name);
        Box(234-width/2,8,width+12,16,"1c1726");
        Label(district.Name,240-width/2,12,"gold");
    }
}
