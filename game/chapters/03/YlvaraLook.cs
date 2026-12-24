using System;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir ylvara" draws Ylvara's three parts without the fight.
public partial class Room
{
    partial void YlvaraLook(string folder,string save)
    {
        void Scene(string name,V hero,Action draw,Action over=null)
        {
            visit=Visit.Peek(save,"glacier/5",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            staged=()=>{draw();if(over!=null)nearer.Add(over);};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        Scene("0-hall",new(240,220),()=>{},()=>Snowstorm(.5f));
        var calm=new WinterShape();
        Scene("1-storm",new(206,238),()=>{WinterBelow(calm);WinterAbove(calm,1);},()=>Snowstorm(.8f));
        V spot=new(132,204);
        var first=new WinterShape{Hands=new V[]{spot,new(362,176),new(176,232),new(318,230)},Lift=new[]{1f,.5f,.4f,.4f}};
        Scene("1-below",spot+new V(4,6),()=>{WinterBelow(first);ReachMark(spot,.7f);WinterAbove(first,1);},()=>Snowstorm(.6f));
        var second=new WinterShape{Hands=first.Hands,Lift=new[]{0f,.5f,.4f,.4f}};
        Scene("1-reach",new(196,214),()=>{WinterBelow(second);WinterAbove(second,1);BrokenIce(spot,18);Ring(spot+new V(0,-4),24,"ffd25e");PressBurst(spot,.35f);},()=>Snowstorm(.6f));
        V[] line={new(250,132),new(290,158),new(322,190),new(372,206),new(420,240)};
        Scene("1-spikes",new(338,232),()=>{WinterBelow(calm);IceSpikes(line,.85f);WinterAbove(calm,1);},()=>Snowstorm(.6f));
        Scene("1-spikes-up",new(290,232),()=>{WinterBelow(calm);WinterAbove(calm,1);IceSpikes(line,1.4f);},()=>Snowstorm(.6f));
        void Holes(){BrokenIce(new(150,196),46);BrokenIce(new(352,226),40);BrokenIce(new(420,150),30);}
        Scene("2-broken",new(230,230),()=>{WinterBelow(first);Holes();WinterAbove(first,.8f);},()=>Snowstorm(.5f));
        var away=new WinterShape{Stand=new(300,96),Hands=new V[]{new(206,150),new(404,176),new(250,196),new(366,214)}};
        Scene("2-still",new(130,226),()=>{Holes();WinterAbove(away,0);StillSnow(1);WhiteWind(away.Stand,.8f);});
        Scene("2-wind",new(91,238),()=>{Holes();WinterAbove(away,.5f);},()=>WhiteWind(away.Stand,1.4f));
        var bent=new WinterShape{Bend=1,Hands=new V[]{new(150,190),new(196,196),new(176,232),new(300,222)},Lift=new[]{0f,0,.2f,.3f}};
        Scene("2-mends",new(176,112),()=>{WinterBelow(bent);BrokenIce(new(150,196),46,.5f);BrokenIce(new(352,226),40);WinterAbove(bent,.9f);Ring(new(192,56),28,"ffd25e");},()=>Snowstorm(.3f));
        var two=new WinterShape{Hands=new V[]{new(120,200),new(356,206),new(190,240),new(300,240)}};
        Scene("3-two",new(236,206),()=>{WinterBelow(two);ReachMark(two.Hands[0],.9f);ReachMark(two.Hands[1],.35f);BrokenIce(new(420,150),30);});
        Scene("3-hurt",new(206,102),()=>{WinterBelow(new WinterShape{Hands=two.Hands,Flinch=1});BrokenIce(new(420,150),30);Ring(new(240,66),26,"ffd25e");frame.Glow(240,66,40,40,Canvas.Ink("ffffff"),.8f);});
        Scene("4-gone",new(206,226),()=>WinterBelow(calm,.35f));
        staged=null;
    }
}
