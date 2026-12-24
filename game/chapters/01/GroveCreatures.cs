using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    // Aldren's own moments follow the shared idle frames.
    internal const int Gallop=20,Rear=30,Stunned=40,Scrape=50,Bow=60;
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
        Add("Aldren",164,136,30,(c,p)=>Deer(c,p,false));
        Add("Aldren Free",164,136,30,(c,p)=>Deer(c,p,true));
    }
    static void Deer(Clay c,Pose p,bool free)
    {
        string hide=free?"6b5a55 9b8670 c7b48e e9dcb4 fffbe0":"33202b 5a2f34 85452f b06a3e e2a45e",
            horn=free?"6d4a35 9a6d3c cb9a4e f0ca75 fff2b4":"3f1e2b 6b322f 9c5230 cf8542 f7c572",
            mane=free?"5c6f4e 7d9560 a7bd78 d3e09a f8fbd0":Bark,leaf=free?"3c6b45 5c9a4c 8cc557 c1e376 f2fbb0":"4a2030 7c3230 af4f2c dc8438 f9c45f";
        int f=p.Frame;
        float run=f is >=Gallop and <Rear?(f-Gallop)*MathF.Tau/6:-1,rear=f is >=Rear and <Stunned?(f-Rear)/4f:0;
        float bow=f>=Bow?(f-Bow)/5f:0,paw=f is >=Scrape and <Bow?(f-Scrape)/3f:0;
        bool daze=f==Stunned;
        float bob=p.Breath+(run>=0?-3*MathF.Abs(MathF.Sin(run)):0)+(daze?5:0),tilt=-.62f*rear+.22f*bow+(run>=0?.07f*MathF.Cos(run):0);
        float cos=MathF.Cos(tilt),sin=MathF.Sin(tilt);
        // Swing the fore body about the hips, then nod the neck about the withers.
        V Body(float x,float y){x+=19;y+=34;return new(-19+x*cos-y*sin,-34+x*sin+y*cos+bob);}
        float nod=.95f*bow+(daze?.85f:0)+(run>=0?.45f:0)+.35f*paw+rear*.25f,nc=MathF.Cos(nod),ns=MathF.Sin(nod);
        V Neck(float x,float y){x-=13;y+=45;return Body(13+x*nc-y*ns,-45+x*ns+y*nc);}
        void Leg(bool hind,bool far)
        {
            Func<float,float,int> mark=far?Far:Grain;
            float swing=run<0?0:MathF.Sin(run+(hind?2.2f:0)+(far?.7f:0)),up=run<0?0:Math.Max(0,MathF.Cos(run+(hind?2.2f:0)+(far?.7f:0)))*9;
            var hip=Body(hind?-20:14,hind?-33:-34);
            float foot=(hind?-23:15)+(far?6:0)+swing*17,floor=-3-up,kx,ky;
            if(hind){kx=(hip.X+foot)/2-4;ky=-17-up*.5f;}
            else{
                kx=(hip.X+foot)/2+2;ky=-17-up*.6f;
                if(rear>0){foot=hip.X+(far?14:9)+4*rear;floor=hip.Y+16-(far?4:0);kx=hip.X+12;ky=hip.Y+3;if(rear<.4f){foot=(foot+15)/2;floor=(floor-3)/2;}}
                if(paw>0 && !far){foot+=8*MathF.Sin(paw*3);floor-=9*paw;kx+=5;ky-=5*paw;}
                if(bow>0 && !far){kx+=3+5*bow;ky=Math.Min(-4,-17+15*bow);foot-=9*bow;}
                if(bow>0 && far)foot+=7*bow;
            }
            c.Soft=!far;
            c.Tube(hide,mark,hip.X,hip.Y,hind?9:7,(hip.X*2+kx)/3,(hip.Y*2+ky)/3,hind?6.5f:5,kx,ky,3.5f,(kx+foot)/2,(ky+floor)/2,2.3f,foot,floor-1,2.7f);
            c.Soft=false;
            c.Plate("201725 3a2a33 5a4344 846659 b79a7a",2,foot-3,floor-3,foot+2.5f,floor-3,foot+4.5f,floor+3,foot-3.5f,floor+3);
        }
        Leg(true,true);Leg(false,true);
        // A leafy tail, a deep barrel and a heavy shoulder.
        var tail=Body(-31,-38);
        for(int i=0;i<4;i++)c.Leaf(tail.X,tail.Y+i,2.5f-i*.35f+p.Step*.08f,13-i,leaf);
        var a=Body(-20,-36);var b=Body(-2,-36);var d=Body(14,-39);
        c.Tube(hide,Fell,a.X,a.Y,11.5f,b.X,b.Y,11,d.X,d.Y,13.5f);
        for(int i=0;i<5;i++){
            var r=Body(-15+i*5,-45);var q=Body(-17+i*5.5f,-31);
            c.Line(r.X,r.Y,q.X,q.Y,hide.Split(' ')[1]);
        }
        Leg(true,false);Leg(false,false);
        // The far antler stays behind the neck.
        void Antler(float shift,bool far)
        {
            Func<float,float,int> mark=far?Far:null;
            void Beam(float r,float t,params float[] at)
            {
                var full=new float[at.Length/2*3];
                for(int i=0;i<at.Length/2;i++){
                    var v=Neck(at[i*2]+shift,at[i*2+1]);
                    full[i*3]=v.X;full[i*3+1]=v.Y;full[i*3+2]=r+(t-r)*i/(at.Length/2-1);
                }
                c.Tube(horn,mark,full);
            }
            Beam(1.9f,.8f,27,-74,37,-81,43,-91);
            Beam(1.9f,.8f,20,-84,29,-91,31,-101);
            Beam(1.8f,.8f,13,-90,18,-98,15,-107);
            Beam(3,1,25,-70,22,-80,12,-90,2,-96,-6,-106);
            Beam(1.6f,.7f,3,-96,-5,-94,-12,-98);
            if(far)return;
            (float,float)[] buds={(43,-91),(31,-100),(15,-105),(-6,-105),(-12,-97),(8,-93),(22,-82)};
            for(int i=0;i<buds.Length;i++){
                var v=Neck(buds[i].Item1,buds[i].Item2);
                c.Leaf(v.X,v.Y,-2.2f+i*.8f,9,leaf);c.Leaf(v.X,v.Y,-.6f+i*.7f,8,leaf);
            }
        }
        Antler(7,true);
        var e=Neck(14,-46);var g=Neck(20,-58);var h=Neck(25,-66);
        c.Tube(hide,Fell,e.X,e.Y,10,g.X,g.Y,7.5f,h.X,h.Y,6);
        // Shaggy locks hang in uneven rows.
        for(int row=3;row>=0;row--)for(int i=0;i<4;i++){
            var v=Neck(17-row*2.6f+i*4.6f+row%2*2,-62+row*6+i*1.2f);
            float fall=2.05f-i*.26f+nod*.6f+(i*7+row*5)%5*.09f-.18f,longer=15+(i*5+row*3)%4*2.2f;
            c.Spike(mane,v.X,v.Y,fall,longer,7,1+(i*3+row*5)%3);
        }
        var ear=Neck(20,-69);var tip=Neck(7,-73);var lobe=Neck(20,-64);
        c.Plate(hide,2,ear.X,ear.Y,tip.X,tip.Y,lobe.X,lobe.Y);
        var m=Neck(33,-63);var n=Neck(42,-58);
        c.Tube(hide,h.X,h.Y,6.8f,m.X,m.Y,4.8f,n.X,n.Y,3.4f);
        var s=Neck(28,-70);var t=Neck(43,-60);
        c.Line(s.X,s.Y+1,t.X-2,t.Y,hide.Split(' ')[4]);
        c.Dot(n.X+1,n.Y-2,3,2,"1c1220");
        c.Line(n.X-3,n.Y+2,n.X+2,n.Y+2,"2a1720");
        var eye=Neck(29,-66);
        if(daze||bow>.7f)c.Line(eye.X-1,eye.Y,eye.X+3,eye.Y+1,"1c1220");
        else c.Eye(eye.X,eye.Y+1,free?"7dd6a4":"ff8a34");
        Antler(0,false);
        var gem=Neck(24,-72);
        c.Ball(gem.X,gem.Y,2.8f,3.2f,free?"1d5a4c 2f8a69 5fcb91 a6f2bd f2fff0":Ember);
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
    int stagSide=1;
    void Stag(Sanctuary s)
    {
        if(posed is {} scene){scene();return;}
        var phase=s.Phase;
        if(phase==Sanctuary.Move.Quiet){
            if(!visit.Progress.Spring)SpringGem(240,115+(int)(Math.Sin(clock*3)*2));
            return;
        }
        var p=s.Stag.Enemy;
        int x=(int)p.X,y=(int)p.Y;
        BrokenPillars(s,false);
        SpringAttacks(s);
        SpringRoots(s,false);
        bool free=s.Ending;
        // A gold ring marks the time when the sword can hurt.
        if(s.Vulnerable)for(int i=0;i<44;i++){
            float a=i*MathF.Tau/44+clock*.8f;
            bool bright=(i+(int)(clock*8))%4==0;
            Box(x+(int)(46*MathF.Cos(a))-1,y-6+(int)(19*MathF.Sin(a)),3,2,bright?"fffbe0":"ffd25e");
        }
        float release=phase==Sanctuary.Move.Release?1-s.Time/Sanctuary.ReleaseSeconds:0;
        float bow=phase==Sanctuary.Move.Bow?1-s.Time/Sanctuary.BowSeconds:free?1:0;
        if(release>0)ReturnSpring(x,y,release);
        if(release>=.48f)return;
        var backdrop=release>0?frame.Duplicate():null;
        float rear=phase==Sanctuary.Move.Rear?Math.Clamp(s.Time*5,0,1)*Math.Clamp((1.1f-s.Time)*4,0,1):0;
        int pose=phase switch {
            Sanctuary.Move.Charge=>Bestiary.Gallop+(int)(clock*14)%6,
            Sanctuary.Move.Prowl=>Bestiary.Gallop+(int)(clock*9)%6,
            Sanctuary.Move.Rear when rear>.1f=>Bestiary.Rear+(int)Math.Ceiling(rear*4),
            Sanctuary.Move.Stunned=>Bestiary.Stunned,
            Sanctuary.Move.Scrape=>Bestiary.Scrape+(int)(s.Time*9)%4,
            _=>bow>0?Bestiary.Bow+(int)MathF.Round(5*MathF.Sin(Math.Min(1,bow*1.15f)*MathF.PI/2)):(int)(clock*5)%8};
        // Hold one side through a charge so the body cannot flip mid stride.
        if(phase is Sanctuary.Move.Scrape or Sanctuary.Move.Charge or Sanctuary.Move.Prowl){if(Math.Abs(s.Direction.X)>.05f)stagSide=Math.Sign(s.Direction.X);}
        else if(!free && phase!=Sanctuary.Move.Stunned && Math.Abs(visit.Feet.X-p.X)>10)stagSide=visit.Feet.X>p.X?1:-1;
        Beast(free?"Aldren Free":"Aldren",s.Stag,new(pose),stagSide,0,false);
        // A pillar nearer to the viewer covers the stag.
        foreach(var post in Sanctuary.Pillars)if(post.Y>p.Y && post.Y-p.Y<60 && !free)Pillar(post,false,(int)(clock*19));
        BrokenPillars(s,true);
        if(phase==Sanctuary.Move.Charge)for(int i=0;i<3;i++)Dust(x-stagSide*(14+i*11),y+i%2*2,(clock*3+i*.33f)%1,stagSide);
        if(phase==Sanctuary.Move.Stunned)for(int i=0;i<4;i++){
            float turn=clock*4+i*MathF.PI/2;
            int u=x+stagSide*34+(int)(15*Math.Cos(turn)),v=y-62+(int)(5*Math.Sin(turn));
            Box(u-1,v,3,1,"ffe69a");Box(u,v-1,1,3,"fffbe0");
        }
        if(s.Vulnerable)frame.Glow(x,y-30,52,40,Canvas.Ink("ffcf6a"),.22f+.1f*MathF.Sin(clock*9));
        if(s.Glance>0){
            // Cold sparks: the bark turned the blade.
            float age=1-s.Glance/Sanctuary.GlanceSeconds;
            int u=(int)s.GlancePoint.X,v=(int)s.GlancePoint.Y-20;
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9+.3f,far=6+age*(12+i%3*6);
                Box(u+(int)(far*MathF.Cos(a))-1,v+(int)(far*MathF.Sin(a)*.8f)-1,age<.5f?3:2,age<.5f?3:2,age<.4f?"f4ffff":"8fb4c8");
            }
            if(age<.4f)Diamond(u,v,"f4ffff");
        }
        SpringRoots(s,true);
        if(backdrop!=null){
            // Let light pass through the stag from the hooves up to the antlers.
            for(int j=y-118;j<=y+8;j++)
                for(int i=x-82;i<=x+82;i++){
                    float fleck=(i*71+j*13+i*j)%29/29f;
                    if(release*250>y-j+fleck*25)
                        frame.SetPixel(i,j,backdrop.GetPixel(i,j));
                }
        }
        if(!free){
            BossBar(s.Stag.Life/Sanctuary.Life,s.Vulnerable?"ffe69a":"d6553b",s.Stag.Flash>0);
        }
    }
}
