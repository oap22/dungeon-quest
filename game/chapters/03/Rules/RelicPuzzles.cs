using System;
using System.Numerics;

internal sealed partial class ThirdTrial
{
    internal bool Puzzle=>HallName is "Hall of Mirrors" or "Royal Passage" or "Warm Watch" or "Storm Stair";
    internal static readonly Vector2[] Lenses={new(139,98),new(337,98)};
    internal static readonly Vector2[] Furnaces={new(104,100),new(376,100)};
    internal static readonly Vector2 Basin=new(316,87), Barrier=new(240,85);
    internal Vector2 Block=new(164,193);
    internal Vector2 EndBlock=new(164,193);
    internal readonly bool[] Turned=new bool[2];
    internal bool Focused=>Turned[0] && Turned[1];
    internal bool Reflecting=>Nearby(Wheel,23) && World.Gear.Item(21)=="sunmirror" &&
        World.Hero.Guarding(World.Gear) && World.Hero.Facing==0;
    internal float Energy;
    string PuzzlePrompt {
        get {
            if(!Puzzle || Released)return "";
            if(HallName=="Hall of Mirrors"){
                foreach(var lens in Lenses)if(Nearby(lens))return "Turn mirror";
            }
            if(HallName=="Royal Passage" && Nearby(Wheel))
                return World.Gear.Item(21)=="sunmirror"?"Sunmirror":"A shield-shaped recess";
            if(HallName=="Warm Watch"){
                for(int i=0;i<2;i++)if(!Turned[i] && Nearby(Furnaces[i]))return "Ember Lantern";
                if(Focused && Nearby(Block,36) && EndBlock==Block)return "Push ice";
            }
            if(HallName=="Storm Stair" && Nearby(Barrier,44))return "Cracked glacier";
            return "";
        }
    }
    bool UsePuzzle()
    {
        if(!Puzzle || Released || PuzzlePrompt=="")return false;
        if(PuzzlePrompt=="Turn mirror"){
            int index=Nearby(Lenses[0])?0:1;
            Turned[index]=!Turned[index];
        }else if(PuzzlePrompt=="Ember Lantern" && World.Progress.Taken.Contains("grove:Ember Lantern")){
            Turned[Nearby(Furnaces[0])?0:1]=true;
        }else if(PuzzlePrompt=="Push ice"){
            var push=Block-World.Hero.Feet;
            if(Math.Abs(push.X)>Math.Abs(push.Y))EndBlock.X=push.X>0?316:164;
            else EndBlock.Y=push.Y>0?193:87;
        }
        return true;
    }
    void StepPuzzle(float dt)
    {
        if(Released)return;
        switch(HallName){
            case "Hall of Mirrors":
                Energy=Focused?Energy+dt:0;Released=Energy>=.55f;break;
            case "Royal Passage":
                Energy=Reflecting?Energy+dt:0;Released=Energy>=.55f;break;
            case "Warm Watch":
                var d=EndBlock-Block;
                if(d.Length()<=dt*158)Block=EndBlock;
                else Block+=Vector2.Normalize(d)*dt*158;
                Released=Block==Basin;break;
            case "Storm Stair":
                Released=World.Gear.Item(20)=="hammer" && World.Hero.Hits(Barrier-World.Hero.Feet,World.Gear);
                break;
        }
    }
}
