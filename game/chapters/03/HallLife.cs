using Godot;
using System;
using System.Collections.Generic;

/// <summary>What stirs along the walls of one hall. The floor where people fight stays calm.</summary>
internal sealed class HallMoves
{
    // The last rows of a frond and of a banner are drawn live.
    internal const int Tip=12,Hem=9;
    internal readonly List<(int X,int Y,int Strand)> Weeds=new();
    /// <summary>The drawn ends of the weeds, by weed and pose.</summary>
    internal readonly Dictionary<(int Weed,int Pose),Canvas> Tips=new();
    internal readonly List<Vector2I> Banners=new();
    internal readonly List<int> Shafts=new();
    /// <summary>Where sand runs out of the wall, or -1.</summary>
    internal int Leak=-1;
}

internal sealed partial class ThirdHall
{
    internal readonly HallMoves Moves=new();
    /// <summary>One row of a hanging frond of weed.</summary>
    internal static void Frond(Action<int,int,int,int,string> box,int a,int b,int strand,int k,int push)
    {
        int u=a+(int)(Math.Sin(k*.3+strand)*2.4)+push;
        box(u,b+k,2,1,k%5==0?"5f9a7c":"2e645a");
        if(k%4==0)box(u+(k%8==0?2:-2),b+k,3,2,"6fa386");
    }
    // One ring has given way. The cloth hangs from the other one, folds over itself and is torn along the foot.
    void Torn(int x,int y)
    {
        Box(x-10,y-24,21,3,trim);Box(x-10,y-22,21,1,wall[2]);
        Box(x+6,y-21,2,3,wall[0]);Box(x+6,y-21,1,2,trim);
        Dark(x-4,y-14,17,27,.34f);
        for(int j=0;j<33;j++){
            // The loose corner drags the cloth down to the right.
            float t=j/32f;
            int from=x-9+(int)(6*t*t),wide=j<15?3+j*4/5:15-(j-15)/3;
            int torn=j>25?(j*7+from)%4:0;
            Box(from-1,y-21+j,wide+2-torn,1,wall[0]);
            for(int i=0;i<wide-torn;i++){
                float fold=(i-j*.24f+20)%6;
                Box(from+i,y-21+j,1,1,i==0 || fold<1.6f?"b9546a":fold<3.6f?"9c4256":fold<4.8f?"7b3049":"56243d");
            }
        }
        // The upper edge is rolled over and lies in the light. Half of the old mark still shows.
        for(int j=0;j<13;j++)Box(x-8+j,y-21+j,3,2,"cf7083");
        for(int j=0;j<13;j++)Box(x-7+j,y-19+j,2,1,"56243d");
        for(int j=0;j<7;j++){Box(x-5+j,y-6+j/2,2,2,"d5ecf3");if(j<4)Box(x-5+j,y+j/2,2,2,trim);}
        Box(x-10,y-23,4,4,wall[0]);Box(x-9,y-22,2,2,"effdff");
        Box(x+4,y+12,1,4,"7b3049");Box(x-1,y+11,1,3,"9c4256");
    }
}

public partial class Room
{
    HallMoves hallMoves;
    static readonly Canvas[] hems=new Canvas[3];
    static Canvas Hem(int pose)
    {
        if(hems[pose]!=null)return hems[pose];
        var c=hems[pose]=new Canvas(24,HallMoves.Hem+6,11,0);
        for(int i=-9;i<=9;i++){
            int length=38+(8-Math.Abs(i))/2,start=length-HallMoves.Hem;
            for(int j=start;j<length;j++){
                // The wave runs through the hem from left to right.
                int rise=(j-start)*pose/7,push=(j-start)*pose/6;
                string hue=Math.Abs(i)==9 || j==length-1?"131b31":(i+9+(j-start)*pose/4)%6<2?pose==2?"b9546a":"9c4256":(i+9)%6<4?"7b3049":"56243d";
                c.SetPixel(i+push,j-rise-(38-HallMoves.Hem-1),Canvas.Ink(hue));
            }
        }
        return c;
    }
    void HallLife(bool sea,bool sand)
    {
        if(hallMoves is not {} moves)return;
        // Nothing hangs in an open door.
        var here=visit.Current;
        bool Door(int x,int y)=>y is >=111 and <179 && (x<240?here.West:here.East)!="";
        // Weed sways with the breath below. After the last breath it hangs still.
        for(int n=0;n<moves.Weeds.Count;n++){
            var (a,b,strand)=moves.Weeds[n];
            float sway=visit.SeaStill?0:MathF.Sin(clock*1.3f+n*.8f);
            int pose=sway>.4f?1:sway<-.4f?-1:0;
            const int top=34-HallMoves.Tip;
            if(!moves.Tips.TryGetValue((n,pose),out var tip)){
                tip=moves.Tips[(n,pose)]=new Canvas(25,HallMoves.Tip+4,12-a,-b-top);
                for(int k=top;k<34;k++)ThirdHall.Frond((u,v,w,h,hue)=>tip.FillRect(new(u,v,w,h),Canvas.Ink(hue)),a,b,strand,k,k<34-HallMoves.Tip/2?0:pose);
            }
            int rows=0;
            while(rows<HallMoves.Tip+4 && !Door(a,b+top+rows))rows++;
            if(rows>0)frame.BlendRect(tip,new(a-12,b+top,25,rows),new(a-12,b+top));
        }
        // A draught lifts the hem of a banner in three poses, and then it rests.
        for(int n=0;n<moves.Banners.Count;n++){
            var at=moves.Banners[n];
            int beat=(int)(clock*4+n*5)%14,pose=beat<8?new[]{0,1,2,1,0,1,2,1}[beat]:0;
            var hem=Hem(pose);
            // The hem starts at the shortest thread. A door may hide its lower part.
            int first=at.Y-22+38-HallMoves.Hem-1,rows=0;
            while(rows<hem.Height && !Door(at.X,first+rows))rows++;
            if(rows>0)frame.BlendRect(hem,new(-11,0,hem.Width,rows),new(at.X-11,first));
        }
        // The light of two windows grows by one step and falls back, very slowly.
        var glow=Canvas.Ink(sea?"74ded2":sand?"ffc46a":"b5e2ff");
        for(int n=0;n<moves.Shafts.Count;n++){
            float turn=MathF.Sin(clock*MathF.Tau/6+n*2.4f);
            if(turn<.1f)continue;
            for(int j=0;j<44;j++)for(int k=-9;k<=9;k++){
                if((k+9)%6==0 || j%19==0)continue;
                frame.Tint(moves.Shafts[n]+k+13+j*2/5,Arena.Top+8+j,glow,turn>.7f?.07f:.04f);
            }
        }
        // The glow jumps with the two flames.
        var flame=Canvas.Ink(sea?"5fd8cf":sand?"ff9a48":"9ad4ff");
        foreach(int x in new[]{193,287})if(MathF.Sin(clock*7+x)+MathF.Sin(clock*4.3f+x)*.6f>.1f){
            frame.Glow(x,-14,26,22,flame,.3f);frame.Glow(x+3,Arena.Top+13,34,16,flame,.22f);
        }
        if(sand && moves.Leak>=0)Trickle(moves.Leak);
    }
    // Sand runs out of one wall bay for a moment, and stops again.
    void Trickle(int x)
    {
        int n=(int)(clock/6.3f);
        float since=clock-n*6.3f-Lot(n,x)*2;
        if(since is <0 or >2.1f)return;
        const int from=-28,floor=Arena.Top+7;
        int head=Math.Min(floor,from+(int)(since*since*150)),tail=since<1.5f?from:from+(int)((since-1.5f)*(since-1.5f)*150);
        for(int y=tail;y<head;y++)if((y+(int)(clock*40))%7!=0)Box(x+(y>from+9?1:0),y,1,1,y%3==0?"f0bd69":"c98a48");
        if(head<floor)return;
        // It heaps up a little at the foot of the wall.
        int wide=1+(int)Math.Min(3,since*2);
        Box(x-wide,floor,wide*2+2,1,"b57a4e");Box(x-wide+1,floor-1,wide*2-1,1,"d6a068");
        Box(x-2-(int)(clock*9)%3,floor-2,1,1,"d6a068");Box(x+3+(int)(clock*11)%3,floor-1,1,1,"d6a068");
    }
}
