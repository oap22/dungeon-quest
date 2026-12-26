using Godot;
using System;

// How the eight blessings look in a fight. The rules are in Rules/Gifts.cs.
public partial class Room
{
    /// <summary>The traveller, changed by the blessing at work.</summary>
    void Traveller(Outfit.Look figure,int x,int y)
    {
        var gifts=visit.Hero.Gifts;
        var fight=visit.Hero.Fight;
        bool braced=fight?.Impact>0 && fight.Blocked && gifts.Planted,grown=gifts.Grace>0;
        if(fight==null || gifts.Unseen<=0 && !gifts.Ice && !braced && !grown){
            Figure(figure,x,y);
            return;
        }
        var body=figure.Sheet.Pixels;
        int line=figure.Sheet.Width,start=figure.Crop.Position.Y*line+figure.Crop.Position.X,wide=figure.Crop.Size.X,high=figure.Crop.Size.Y;
        int left=x-Outfit.Width/2+figure.At.X,top=y-Outfit.Foot+figure.At.Y;
        // More than half solid.
        bool Solid(int i,int j)=>i>=0 && j>=0 && i<wide && j<high && body[start+j*line+i]>=0x80000000;
        bool Edge(int i,int j)=>!Solid(i-1,j) || !Solid(i+1,j) || !Solid(i,j-1) || !Solid(i,j+1);
        void Shape(int dx,int dy,string ink,float amount,bool rim=false)
        {
            uint color=Canvas.Bits(ink);
            int weight=(int)(Math.Clamp(amount,0,1)*256);
            for(int j=0;j<high;j++)for(int i=0;i<wide;i++)
                if(body[start+j*line+i]>=0x80000000 && (!rim || Edge(i,j)))frame.Tint(left+i+dx,top+j+dy,color,weight);
        }
        if(gifts.Unseen>0){
            // Only the edge stays, and it comes back in the last second.
            float back=1-Math.Clamp(gifts.Unseen,0,1);
            Shape(0,0,"1a2038",.22f+.5f*back);
            Shape(0,0,"c4d4ea",.42f+.06f*MathF.Sin(clock*3),true);
            return;
        }
        if(braced){
            // Somebody stands behind the traveller, a little taller.
            float way=fight.GuardFacing*MathF.PI/4,left1=Math.Clamp(fight.Impact/Encounter.ProtectionSeconds,0,1);
            int dx=-(int)(9*MathF.Cos(way)),dy=-(int)(5*MathF.Sin(way))-4;
            Shape(dx,dy,"d8e6c0",.5f*left1);
            Shape(dx,dy,"f6ffdf",.7f*left1,true);
        }
        Figure(figure,x,y);
        if(grown){
            float amount=Math.Clamp(gifts.Grace/Gifts.GraceSeconds,0,1);
            Shape(0,0,"6b4a2a",.55f*amount);
            Shape(0,0,"a8dc8c",.8f*amount,true);
        }
        if(gifts.Ice){
            Shape(0,0,"8fd4f4",.34f);
            Shape(0,0,"eafcff",.75f,true);
            for(int i=0;i<5;i++){
                float a=i*1.26f+.4f;
                int u=x+(int)(13*MathF.Cos(a)),v=y-20+(int)(17*MathF.Sin(a));
                Box(u,v-2,1,5,"eafcff");Box(u-1,v-1,3,2,"8fd4f4");
            }
        }
    }

    /// <summary>What the blessings do to the enemies.</summary>
    void DrawGifts()
    {
        var fight=visit.Hero.Fight;
        foreach(var foe in fight.Foes){
            if(foe.Life<=0 || foe.Below)continue;
            int x=(int)foe.Enemy.X-cx,y=(int)foe.Enemy.Y-cy;
            if(fight.Stopped){
                // A breath that nobody lets out: still bubbles and a cold ring.
                for(int i=0;i<24;i++){
                    float a=i*MathF.Tau/24;
                    frame.Tint(x+(int)(17*MathF.Cos(a)),y+(int)(7*MathF.Sin(a)),Canvas.Ink("9fe8f4"),.8f);
                }
                foreach(var (u,v,r) in new[]{(-8,-34,2),(1,-42,3),(9,-36,2)}){
                    Oval(x+u,y+v,r+1,r+1,"17384f");Oval(x+u,y+v,r,r,"6fc3dc");Box(x+u-1,y+v-1,1,1,"f2ffff");
                }
            }
            if(foe.CutTime>0){
                // Three signs of a name, struck through. The stroke shortens as the name comes back.
                int top=y-50,wide=(int)MathF.Ceiling(25*foe.CutTime/Gifts.CutSeconds);
                Box(x-14,top-5,29,11,"1a1420");
                foreach(var (u,v,w,h) in new[]{(-10,-3,1,6),(-10,-3,4,1),(-7,0,1,3),(-2,-3,1,6),(-4,0,5,1),(5,-3,4,1),(5,-3,1,6),(5,2,4,1)})
                    Box(x+u,top+v,w,h,"e8c987");
                Box(x-12,top,wide,2,"d8485a");
            }
            if(foe.BeatTime>0){
                // The second beat opens just after the first.
                float t=1-foe.BeatTime/Encounter.BeatSeconds;
                if(t<.3f)continue;
                t=(t-.3f)/.7f;
                for(int i=0;i<40;i++){
                    float a=i*MathF.Tau/40,r=6+17*t;
                    int u=x+(int)(r*MathF.Cos(a)),v=y-16+(int)(r*.8f*MathF.Sin(a));
                    Box(u,v,t<.5f?2:1,t<.5f?2:1,i%2==0?"ff8f5a":"c02c3c");
                }
            }
        }
    }
}
