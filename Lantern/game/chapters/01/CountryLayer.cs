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
        Hero();
        Sprinkle(false);
        DrawHealth();
        int width=Width(district.Name);
        Box(234-width/2,8,width+12,16,"1c1726");
        Label(district.Name,240-width/2,12,"gold");
    }
}
