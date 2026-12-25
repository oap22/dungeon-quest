using Godot;
using System;
using V=System.Numerics.Vector2;

// Short moments of the Chapter III creatures that are more than one pose.
public partial class Room
{
    /// <summary>A door that nobody saw before, and what unfolds out of it.</summary>
    void TallDoor(global::Doorway tall,int x,int y,int way)
    {
        // It is too tall and too thin. At the end the stone closes behind the one who came out.
        int high=(int)(96*Math.Clamp(tall.Awake*4+.3f,0,1)),step=Math.Clamp((int)((tall.Awake-(global::Doorway.Unfolds-.3f))*10+1),0,3),half=13-step*3;
        if(high>8)frame.CastBlock(x-half,y,half*2,2,high/8,.30f);
        Box(x-half,y-high,half*2,high,"0b070d");
        // One tone of depth: the side and the ceiling of the passage, and a little floor.
        Box(x-half+3,y-high,Math.Min(3,half),high,"1a0f16");Box(x-half+3,y-high,half*2-6,Math.Min(high,4),"1a0f16");
        for(int j=0;j<Math.Min(high,5);j++)Box(x-half+3+j/2,y-1-j,Math.Max(0,half*2-6-j),1,"2c1a1e");
        // Narrow jambs, lit on the left and in shade on the right. The joints do not meet.
        string[] lit={"c0896a","94604a","5e3832"},dark={"7c4c3e","5e3832","3a2026"};
        for(int k=0;k<3;k++){Box(x-half+k,y-high,1,high,lit[k]);Box(x+half-3+k,y-high,1,high,dark[k]);}
        for(int j=17;j<high-4;j+=19){Box(x-half,y-j,3,1,"3a2026");Box(x-half,y-j+1,2,1,"d8a884");Box(x+half-3,y-j-7,3,1,"2a161c");Box(x+half-3,y-j-6,2,1,"94604a");}
        // The lintel lies over both, and its shadow falls into the opening.
        Box(x-half-2,y-high-4,half*2+4,1,"d8a884");Box(x-half-2,y-high-3,half*2+4,2,"94604a");Box(x+half,y-high-3,2,2,"5e3832");Box(x-half-2,y-high-1,half*2+4,1,"3a2026");
        if(high>12)Box(x-half+3,y-high,half*2-6,1,"050308");
        Box(x-half-1,y-1,half*2+2,1,"b07a5e");Box(x-half-1,y,half*2+2,1,"4a2a2c");
        if(tall.Awake<0)return;
        var kind=Bestiary.All[tall.Art];
        // First only a hand. Then it stands up in three moves.
        if(step>0)Pedestal(tall.Art,new(0,5-step),way,x,y);
        else frame.BlendRect(Model(tall.Art,HordePose(tall),way).Body,new(0,0,kind.Width,kind.Height),new(x-kind.Width/2+way*9,y-kind.Foot));
    }
    /// <summary>The Ice Mender lets go of its block. The block turns in the air, and its shadow runs ahead on the ground.</summary>
    void ThrowIce(Mender troll,int way)
    {
        float fly=troll.Striking?1:troll.Warning?Math.Max(0,(troll.Ready-.6f)/.4f):0;
        var pose=HordePose(troll);
        if(fly>0)pose=new(fly<.5f?11:12);
        // From here on the hands are empty.
        Beast(troll.Art,troll.Body,pose.Hit>0?pose with {Rank=Bestiary.Threw}:pose,way);
        if(fly<=0)return;
        V ground=V.Lerp(troll.Body.Enemy,troll.Target,fly);
        float lift=MathF.Sin(fly*MathF.PI)*34+62*(1-fly)+8*fly;
        int x=(int)ground.X-cx,y=(int)ground.Y-cy,size=Math.Max(6,13-(int)(lift/9));
        frame.Contact(x+(int)(lift*.25f),y+(int)(lift*.1f),size,size/3,Math.Max(.2f,.46f-lift*.003f));
        // The middle of the drawing is 14 above its foot.
        var kind=Bestiary.All["Thrown Ice"];
        int turn=troll.Striking?0:(int)(fly*9)%3;
        frame.BlendRect(Model("Thrown Ice",new(turn),1).Body,new(0,0,kind.Width,kind.Height),new(x-kind.Width/2,(int)(y-lift+14)-kind.Foot));
    }
}
