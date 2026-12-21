using Godot;
using System;

public partial class Room
{
    // Coordinates are ground contact points. Keep weapon arcs clear of the body.
    void Sentinel(int x,int y,string hue,bool flash,bool crown,bool thrust)
    {
        string edge="1d1929",gold=flash?"ffffff":"dda859";
        if(flash)hue="fff9d9";
        Oval(x,y,16,5,edge);
        for(int s=-1;s<=1;s+=2){
            int a=x+s*6;
            Box(a-4,y-11,8,10,edge);Box(a-3,y-10,5,8,hue);Box(a-4,y-4,7,2,gold);
            Stroke(x+s*8,y-21,x+s*15,y-14,7,edge);
            Stroke(x+s*8,y-21,x+s*15,y-14,4,gold);
        }
        Oval(x,y-17,12,12,edge);Oval(x,y-17,10,10,hue);
        for(int i=0;i<3;i++){Box(x-8,y-21+i*4,15,3,edge);Box(x-7,y-21+i*4,13,1,gold);}
        Oval(x,y-32,12,10,edge);Oval(x,y-32,10,9,hue);
        Box(x-9,y-33,18,6,edge);Box(x-8,y-35,16,2,gold);
        for(int s=-1;s<=1;s+=2){
            Box(x+4*s-2,y-32,4,2,"fff5aa");
            Oval(x+11*s,y-23,6,5,edge);Oval(x+11*s,y-24,5,3,hue);
        }
        if(crown){
            Box(x-11,y-41,22,4,gold);
            for(int j=-2;j<=2;j++)Diamond(x+j*5,y-43-Math.Abs(j),gold);
        }
        int u=x+17,v=thrust?y-3:y-39;
        Stroke(x+14,y-9,u,v,3,"774632");Stroke(x+14,y-9,u,v,1,gold);
        for(int j=-1;j<=1;j++)Stroke(u+j*4,v,u+j*5,v-8,2,"d4e1df");
        Box(u-5,v,11,2,gold);
    }
}
