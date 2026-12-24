using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    static void Grove()
    {
        Add("Doorkeeper",112,116,30,Doorkeeper);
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
    void Rootling(Foe foe)
    {
        bool windup=foe.Attack>1.86f;
        float ready=windup?Math.Clamp((2.5f-foe.Attack)*1.6f,.05f,1):0,hit=foe.Attack is >1.42f and <=1.86f?(foe.Attack-1.42f)/.44f:0;
        if(windup)Furrow(foe.Enemy,visit.Lunge(foe),ready);
        Beast("Rootling",foe,Pose.At(clock+foe.Enemy.X*.01f,ready,hit),foe.Enemy.X<=visit.Feet.X?1:-1);
    }

    // The floor splits along the exact line of the coming lunge.
    void Furrow(V from,V way,float ready)
    {
        var side=new V(-way.Y,way.X);
        int reach=(int)(Visit.LungeReach*Math.Min(1,ready*1.5f));
        for(int layer=0;layer<3;layer++)for(int i=12;i<reach;i++){
            float jag=((i/7)%2==0?1:-1)*(3-Math.Abs(i%7-3))*1.1f;
            var p=from+way*i+side*jag;
            if(Encounter.Inside(p)!=p)break;
            int w=layer==0?6:layer==1?4:2;
            Box((int)p.X-w/2,(int)p.Y-w/4,w,Math.Max(1,w*2/3),layer==0?"120d16":layer==1?"6b2f22":ready>.75f && (int)(clock*16)%2==0?"fff0b0":"f08a35");
        }
        for(int i=24;i<reach;i+=13){
            // Root tips push up beside the crack.
            var p=from+way*i+side*(i%2==0?7:-7);
            if(Encounter.Inside(p)!=p)break;
            int h=(int)(3+6*ready);
            for(int k=0;k<h;k++)Box((int)p.X-(h-k)/4,(int)p.Y-k,1+(h-k)/3,1,k>h-3?"e2a45e":"5a2f34");
        }
        var end=from+way*reach;
        if(ready>=.66f && Encounter.Inside(end)==end)for(int k=0;k<9;k++){
            var a=end-way*k+side*k*.8f;var b=end-way*k-side*k*.8f;
            Box((int)a.X,(int)a.Y,2,2,"ffc453");Box((int)b.X,(int)b.Y,2,2,"ffc453");
        }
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
