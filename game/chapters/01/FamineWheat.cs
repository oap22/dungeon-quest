using Godot;
using System;
using System.Collections.Generic;

// The field beside the river in the famine: tall and ripe, it leans over the fence and up the river.
public partial class Room
{
    const int TallFrom=2330,TallStep=8,TallStrip=19;
    static readonly int[] strawmen={3180,2750};
    /// <summary>One plant of the tall field. Edge counts the plants from the fence.</summary>
    readonly record struct TallPlant(int X,int Y,int Tall,int Lean,int Shade,int Seed,int Edge);
    static int TallEdge(int y)=>Bend(y)-126-Hash(y,84)%5;
    // The first rows grow under the trees. They stay low, so the trunks behind them stand free of the ears.
    const int FieldRim=2362,RimTop=2262,RimFoot=2322;
    /// <summary>Whether the crown of a tree at the north edge shades this ear.</summary>
    bool UnderCrown(int x,int y,int seed)
    {
        if(y>RimFoot+14)return false;
        foreach(var tree in bankTrees){
            if(tree.Y<RimTop || tree.X>Bend(tree.Y))continue;
            float a=(x-tree.X-13)/42f,b=(y-tree.Y-6)/22f;
            if(a*a+b*b<.78f+(seed&7)*.05f)return true;
        }
        return false;
    }
    IEnumerable<TallPlant> TallRow(int y,int left)
    {
        int edge=TallEdge(y),row=y/TallStep,n=0;
        for(int x=edge;x>left-20;x-=5+Hash(x&1023,y)%2){
            int s=Hash((x+500)*3,y);
            float swell=Noise(x+y/2,y*2-x/3,58);
            // Some rows are lower, so the stems of the row behind it show as a dark line. The line breaks where the field swells.
            int tall=45+s%4+(int)(swell*7)-(row*5%7 is 0 or 3 && Noise(x,y*5,31)>.42f?5:0),lean=14+s/8%5;
            if(y<FieldRim){int low=(FieldRim-y)/TallStep;tall-=low*3-s/32%4;lean-=low;}
            int shade=swell<.25f?2:swell<.42f?1:0;
            foreach(int v in strawmen){
                // The coat shades the ears down and to the right of it. The edge of the patch is loose.
                float a=(x+lean-(Bend(v)-151)-15)/17f,b=(y-tall-v-5)/9f;
                if(a*a+b*b<.8f+(s&3)*.12f)shade=Math.Min(2,shade+1);
            }
            if(UnderCrown(x+lean,y-tall+5,s))shade=Math.Min(2,shade+1);
            yield return new(x,y+s/4%4,tall,lean,shade,s,n++);
        }
    }
    /// <summary>A bent stem with a heavy ear in flat tones: lit on the left, dark on the right. From cuts off everything below that height.</summary>
    static void TallEar(Canvas g,TallPlant p,int push=0,int from=0)
    {
        var ink=ripe[p.Shade];
        int head=9+p.Seed%3,neck=p.Tall-head,lean=p.Lean;
        // The tip gives way to the wind and the foot stands.
        int At(int k)=>(int)MathF.Round(lean*MathF.Pow(k/(float)p.Tall,1.8f)+push*MathF.Pow(Math.Clamp((k-10)/(float)(p.Tall-10),0,1.2f),2));
        for(int k=from;k<neck;k++){
            int a=p.X+At(k),b=p.Y-k;
            // Dark stems close the space below the ears. Only the open edge shows them one by one.
            if(p.Edge>0 && k>neck-16){Dab(g,a-2,b,5,1,"5a4029");if(k<neck-3)Dab(g,a+(p.Seed&3)-1,b,1,1,"6f5030");}
            Dab(g,a,b,1,1,ink[k<p.Tall/2?0:1]);
            if(p.Edge<3 && k<p.Tall/2)Dab(g,a+1,b,1,1,"3c2a26");
        }
        for(int k=0;k<head;k++){
            int a=p.X+At(neck+k),b=p.Y-neck-k;
            if(k==0){Dab(g,a,b,2,1,ink[4]);continue;}
            if(k==head-1){Dab(g,a,b,2,1,ink[2]);continue;}
            // Grains sit in pairs. A dark notch parts them.
            bool notch=(k+p.Seed/4)%3==0;
            Dab(g,a-1,b,1,1,ink[notch?3:2]);
            Dab(g,a,b,1,1,ink[k>head/2 && !notch?2:3]);
            Dab(g,a+1,b,1,1,ink[notch?4:3]);
            Dab(g,a+2,b,1,1,ink[4]);
        }
        int tip=p.X+At(p.Tall);
        Dab(g,tip+1,p.Y-p.Tall-1,1,2,ink[2]);
        if(p.Seed%2==0)Dab(g,tip+2,p.Y-p.Tall-2,1,1,ink[2]);
    }
    // The mass shades the fence foot and the grass to the lower right. The rim is uneven.
    static void TallShade(Canvas g,int end)
    {
        for(int y=TallFrom+4;y<end;y++){
            int x=Bend(y)-124,wide=19+(int)(Noise(y,89,9)*7)+Hash(y>>1,90)%3;
            for(int i=0;i<wide;i++)g.Tint(x+i,y,Canvas.Ink("12182f"),i<wide-5?.42f:.24f);
        }
    }
    void TallField(Canvas g,int left,int end)
    {
        // The trees shade the ground before the plants stand on it. The ears take their own darker tone.
        foreach(var tree in bankTrees)if(InRim(tree.X,tree.Y))TreeShade(g,tree.X,tree.Y,tree.Key);
        // Bare earth lies under the plants, so no grass shows between them.
        for(int y=TallFrom;y<end;y++)Dab(g,left,y,TallEdge(y/TallStep*TallStep)-4-left,1,"4c3526");
        for(int y=TallFrom;y<end;y+=TallStep){
            foreach(var p in TallRow(y,left))if(p.X<TallEdge(y)-TallStrip)TallEar(g,p);
            Grow(TallEdge(y),y,"tall",y,TallEdge(y),y);
        }
        // The same ears once more, for the trunks that are drawn after the ground.
        Grow(left,TallFrom-1,"rim",left,left,TallFrom);
        // What stands in the field is sorted behind the rows that cover its foot.
        foreach(int y in strawmen)Grow(Bend(y)-151,y+TallHide,"strawman",0,Bend(y)-151,y);
        // Only the tall field reaches its fence. The short wheat upstream ends before it.
        for(int y=-RiverMargin+13;y<end;y+=FenceStep)
            if(y>=TallFrom && !FenceOpen(y) && !FenceOpen(y+FenceStep) && Bend(y+52)+13>Bend(y))Grow(Bend(y)-119,y+TallOver,"panel",y,Bend(y)-119,y+52);
    }
    // How far below its foot a thing is sorted, because the plants there are this much taller.
    const int TallHide=44,TallOver=60;
    bool InRim(int x,int y)=>riverHungry && y>=RimTop && x<Bend(y);
    void TreeShade(Canvas g,int x,int y,string key)=>g.Cast(art[key],new(0,0,64,63),new(x-32,y-63),63,.38f,.5f);
    // The north edge of the field as it looks on the ground, down to where the last roots end.
    Canvas FieldEdge(int left)
    {
        var g=new Canvas(Bend(TallFrom)-left,RimFoot-RimTop,-left,-RimTop);
        for(int y=TallFrom;y<RimFoot+68;y+=TallStep)
            foreach(var p in TallRow(y,left))if(p.X<TallEdge(y)-TallStrip)TallEar(g,p);
        return g;
    }
    Canvas[] TallPoses(string kind,int seed)
    {
        var poses=new Canvas[5];
        List<(int X,int Y)> hidden=null;
        for(int k=0;k<5;k++){
            int push=k-2;
            if(kind=="tall"){
                // Seen from the root of the last plant.
                int x=TallEdge(seed);
                var g=poses[k]=new Canvas(48,66,22-x,60-seed);
                foreach(var p in TallRow(seed,x-TallStrip))if(p.X>=x-TallStrip)TallEar(g,p,push);
                // The still plants of the nearer rows stand before these.
                if(hidden==null){
                    var still=new Canvas(48,66,22-x,60-seed);
                    for(int y=seed+TallStep;y<seed+68;y+=TallStep)foreach(var p in TallRow(y,x-25))if(p.X<TallEdge(y)-TallStrip)TallEar(still,p);
                    hidden=new();
                    for(int v=seed-60;v<seed+6;v++)for(int u=x-22;u<x+26;u++)if(still.GetPixel(u,v).A>0)hidden.Add((u,v));
                }
                foreach(var (u,v) in hidden)g.SetPixel(u,v,Colors.Transparent);
            }else if(kind=="strawman"){
                var g=poses[k]=new Canvas(100,80,40,66);
                Scarecrow(g,0,0,true,false);Loose(g,0,0,Math.Clamp(push,-1,1));
                // The wheat in front hides the post from a little below the coat.
                for(int y=0;y<14;y++)for(int x=-40;x<60;x++)if(y>-2)g.FillRect(new Rect2I(x,y,1,1),Colors.Transparent);
                for(int i=0;i<5;i++)TallEar(g,new(i*5-27,44+i*3%5,46,16,i>2?1:0,i*5+2,9),push/2,34);
            }else{
                // The top of the post and the upper rail stay in sight. A few single ears lean across them.
                int x=Bend(seed)-119,next=Bend(seed+FenceStep)-119;
                var g=poses[k]=new Canvas(64,66,24-x,30-seed);
                FenceRail(g,x,next,seed,next>x?1:0,true);
                FencePost(g,x,seed,5);
                for(int i=0;i<3;i++){
                    int j=5+i*8+Hash(seed,i+91)%3,s=Hash(seed,i+95);
                    int a=x+(int)MathF.Round((next-x)*j/(float)FenceStep);
                    TallEar(g,new(a-13,seed+j+27+s%3,46,16,s%5==0?1:0,s,1),push,31);
                }
            }
        }
        return poses;
    }
}
