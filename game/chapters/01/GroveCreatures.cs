using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    static void Grove()
    {
        Add("Doorkeeper",120,140,30,Doorkeeper);
        Add("Rootling",84,76,11,Visitor);
        Add("Gloamwing",92,92,12,HuskWing);
        Add("Riverwing",92,92,8,(c,p)=>{c.Scale=.62f;HuskWing(c,p);});
        Add("Strawman",100,92,13,Strawman);
        Add("Mower",152,96,13,Mower);
        Add("Corn Doll",68,68,10,CornDoll);
        Add("Plough Horse",176,100,30,PloughHorse);
        Add("Neighbour",108,112,12,Neighbour);
        Add("Neighbour Hand",48,34,8,NeighbourHand);
    }
}

public partial class Room
{
    // Bent, tapering branches share a dark bark edge and a sunlit ridge.
    void Branch(int x,int y,int u,int v,int width,string bark,string rim,int bend=0)
    {
        int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int layer=0;layer<3;layer++)for(int i=0;i<=steps;i++){
            float t=i/(float)steps;
            int a=x+(int)((u-x)*t+4*bend*t*(1-t)),b=y+(int)((v-y)*t);
            int w=1+(int)((width-1)*(1-t));
            if(layer==0)Box(a-w/2-1,b-w/2-1,w+2,w+2,"1b1321");
            if(layer==1)Box(a-w/2,b-w/2,w,w,bark);
            if(layer==2 && i%7!=0)Box(a-w/3,b-w/3,1,1,rim);
        }
    }
    void Bud(int x,int y,int d,bool fresh)
    {
        for(int k=0;k<7;k++){
            int w=k<4?k:6-k;
            Box(x+k*d,y-k/2-w,1,2*w+2,"182524");
            Box(x+k*d,y-k/2-w,1,w+1,fresh?"a7ca55":"b47932");
            Box(x+k*d,y-k/2,1,w,fresh?"427253":"85412d");
        }
        Stroke(x,y,x+d*5,y-3,1,fresh?"d6df73":"f0b348");
    }
    /// <summary>The late copy in the mill. Its sword goes up half a second after the traveller's.</summary>
    void Rootling(Foe foe)
    {
        if(visit.Copy is not {} copy)return;
        float hit=copy.Striking?1:foe.Attack>Mimic.After*.45f && !copy.Warning?.4f:0;
        int side=copy.Lean!=0?copy.Lean:foe.Enemy.X<=visit.Feet.X?1:-1;
        // It stands quite still until it copies the first step.
        Beast("Rootling",foe,copy.Awake?Pose.At(clock,copy.Raised,hit):new(0),side);
    }

    void AldrenPortrait(int x,int y)
    {
        Oval(x,y,23,23,"241a28");Oval(x,y,22,22,"c0995c");Oval(x-1,y-1,21,21,"f0cf86");Oval(x,y,20,20,"20393b");
        // Seen from behind, as he always was.
        var kind=Bestiary.All["Doorkeeper"];
        var figure=new Canvas(Model("Doorkeeper",new(0),1).Body);
        for(int v=-19;v<=19;v++)for(int u=-19;u<=19;u++){
            if(u*u+v*v>390)continue;
            var ink=figure.GetPixel(kind.Width/2+u,kind.Foot-68+v);
            if(ink.A>0)frame.SetPixel(x+u,y+v,ink);
        }
    }
}
