using System;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Old Hollow from what its rules hand over.
public partial class Room
{
    void HollowScene(HollowTrial t)
    {
        bool copy=t.Copy is {Wood.Life:>0},inside=copy && t.Now==HollowTrial.Turn.Carve;
        if(t.Band is {} band)HollowStrip(band,t.Sweeping);
        // The dust runs from the tear to the place where the root will come up.
        foreach(var loop in t.Runs)if(loop.State==Stitch.Dust){
            var from=HollowSeam.At(Math.Clamp((loop.At.X-44)/392f,0,1));
            float far=V.Distance(from,loop.At);
            for(float q=0;q<far-10;q+=4){
                var p=V.Lerp(from,loop.At,q/far);
                float bend=MathF.Sin(q*.21f+loop.At.X)*2;
                Box((int)(p.X+bend),(int)p.Y,3,2,"745e48");Box((int)(p.X+bend),(int)p.Y-1,2,1,((int)(q/4)+(int)(clock*12))%5==0?"d8c49a":"a08662");
            }
        }
        if(t.Drawn is {} line)HollowThread(line);
        if(!t.Alive){
            OldHollow(HollowTrial.Trunk,new Pose((int)(clock*2)%8),0,t.Tear,t.Loops,t.Needle,0,HollowTrial.BranchRest,0,beaten:true);
            return;
        }
        var tree=visit.Hero.Fight.Foes[0];
        // It leans in while something is on its way, and it looks up when the last copy falls.
        float wind=t.Now==HollowTrial.Turn.Look?1:t.Swing<0?-t.Swing:0;
        var pose=t.Sweeping?new Pose(11):Pose.At(clock,wind,0,2+(int)(clock*3)%8);
        void Wooden(V at,float shown=1)
        {
            HollowCopy(t.Copy.Body,t.Copy.Gear,at,t.Copy.Mistakes,t.Copy.Wood.Flash>.09f,shown);
            if(t.Copy.Open && shown==1)HollowRing(at,18,9);
            if(t.Copy.Glance>0)for(int i=0;i<6;i++){float a=i*1.05f+.4f,far=13*(1-t.Copy.Glance/WoodenCopy.GlanceSeconds);Box((int)(at.X+MathF.Cos(a)*far),(int)(at.Y-18+MathF.Sin(a)*far),2,1,"fff2c0");}
        }
        float out_=Math.Clamp(t.Shown*2-1,0,1);
        OldHollow(HollowTrial.Trunk,pose,t.Open,t.Tear,t.Loops,t.Needle,t.Height,t.Branch,t.Swing,tree.Flash>.09f,
            inside:inside && out_<=0?()=>Wooden(new(236,80),Math.Clamp(t.Shown*3,0,1)):null);
        // Over the stitches, so that no edge hides behind one.
        foreach(var chip in t.Chips){
            if(chip.Down)HollowSplinters(chip.At,HollowTrial.ChipRadius,-chip.Time);
            else HollowChips(chip.At,HollowTrial.ChipRadius,chip.Progress);
        }
        if(t.Copy?.Threat is {} arc)HollowArc(arc);
        if(t.TrunkOpen){
            // The dark inside is soft. A gold rim says that a blade can reach it.
            for(int i=0;i<26;i++){float a=MathF.PI*(1+i/25f);Box((int)(235+20*MathF.Cos(a)),(int)(44+22*MathF.Sin(a)),2,1,(i+(int)(clock*8))%4==0?"fffbe0":"ffd25e");}
            foreach(int x in new[]{215,254})for(int y=46;y<78;y+=3)Box(x,y,1,2,(y/3+(int)(clock*8))%4==0?"fffbe0":"ffd25e");
        }
        if(copy && (!inside || out_>0)){
            var at=inside?V.Lerp(new(236,84),t.Copy.Body.Feet,out_):t.Copy.Body.Feet;
            Sorted(at.Y,()=>Wooden(at));
        }
        if(t.Now!=HollowTrial.Turn.Look)
            BossBar(t.Life/HollowTrial.TreeLife,t.TrunkOpen || t.Stuck!=null || t.Copy?.Open==true?"f6ce60":"c34257",tree.Flash>0 || t.Copy?.Wood.Flash>0);
    }
    /// <summary>The gold ring means the same everywhere: now it can be hit.</summary>
    void HollowRing(V at,int wide,int deep)
    {
        for(int i=0;i<30;i++){
            float a=i*MathF.Tau/30+clock*.8f;
            Box((int)(at.X+wide*MathF.Cos(a))-1,(int)(at.Y+1+deep*MathF.Sin(a)),2,1,(i+(int)(clock*8))%4==0?"fffbe0":"ffd25e");
        }
    }
    /// <summary>The thread under the floor. The edges are the exact ground, and a ridge of earth runs from the hole to the wall, and another one across it, before the root snaps up.</summary>
    void HollowThread(HollowTrial.Thread line)
    {
        HollowPull(line,line.From,line.To,line.West,line.East);
        HollowPull(line,line.West,line.East,line.From,line.To);
    }
    /// <summary>One of the two lines. No edge is drawn where the other one crosses it.</summary>
    void HollowPull(HollowTrial.Thread line,V from,V to,V otherFrom,V otherTo)
    {
        var way=to-from;
        float far=way.Length();
        if(far<8)return;
        way/=far;
        float heading=MathF.Atan2(way.Y,way.X);
        var side=new V(-way.Y,way.X);
        const float half=HollowTrial.ThreadHalf;
        // The root is up: a taut line of wood that shakes, and then goes slack.
        float age=-line.Time;
        void Dot(V p,int wide,int high,string ink){if(p.Y>84 && p.Y<Arena.Bottom+2 && p.X>Arena.Left-2 && p.X<Arena.Right)Box((int)p.X,(int)p.Y,wide,high,ink);}
        if(line.Up){
            float fall=Math.Clamp(1-age/HollowTrial.ThreadUp,0,1),high=17*Math.Min(1,age*18)*fall;
            for(float q=0;q<far;q+=9){var p=from+way*q;int n=(int)(q/9);float jump=age*(1.6f-age*2)*(18+n%4*7);Dot(p+side*((n%3-1)*8*(.5f+age*2))-new V(0,jump),n%3==0?3:2,2,n%2==0?"7a6650":"4a3c32");}
            for(float q=0;q<far;q+=3)Dot(from+way*q+new V(-2,2),5,2,"16100f");
            V Rope(float q){float bow=Math.Max(0,MathF.Sin(Math.Clamp(q/far,0,1)*MathF.PI));return from+way*q-new V(0,3+high*MathF.Sqrt(bow)+MathF.Sin(q*.09f+age*70)*2.2f*fall*bow);}
            int parts=Math.Max(3,(int)(far/22));
            for(int i=0;i<parts;i++){
                V a=Rope(far*i/parts),b=Rope(far*(i+1)/parts),m=Rope(far*(i+.5f)/parts);
                Bone(3,false,new(a.X,a.Y,3.4f),new(m.X,m.Y,3.6f),new(b.X,b.Y,3.4f));
                if(i>0)Bone(3,false,new(a.X,a.Y,2),new(a.X+side.X*7,a.Y+side.Y*7+3,1.2f),new(a.X+side.X*10,a.Y+side.Y*10+6,.6f));
            }
            return;
        }
        string edge=Warning(line.Progress);
        // Earth lifts over the root from one end, and it has come all the way when the root comes up.
        float run=far*Math.Min(1,.25f+line.Progress);
        V Ridge(float q)=>from+way*q+side*MathF.Sin(q*.11f)*1.5f;
        for(float q=4;q<run;q+=3)Dot(Ridge(q)+new V(-3,1),7,2,"16100f");
        for(float q=4;q<run;q+=3){
            var p=Ridge(q);
            int rise=2+(int)(3*line.Progress);
            Dot(p-new V(3,rise-1),6,rise,"745e48");Dot(p-new V(2,rise),4,1,((int)(q/3)+(int)(clock*14))%5==0?"f2dc98":"a08662");
        }
        // Grains run along it, because it is being pulled.
        for(int i=0;i<14;i++){float q=far-(clock*(60+90*line.Progress)+i*far/14)%far;Dot(from+way*q+side*((i%3-1)*7),3,1,"d8c49a");}
        var over=V.Normalize(otherTo-otherFrom);
        bool Inside(V p){var d=p-otherFrom;float along=V.Dot(d,over);return along>0 && along<V.Distance(otherFrom,otherTo) && (d-over*along).Length()<half-1;}
        for(float q=0;q<far;q+=2)if((int)(q/2)%4!=3)foreach(int d in new[]{-1,1}){var p=from+way*q+side*half*d;if(!Inside(p))Dot(p,2,1,edge);}
        foreach(var (end,turn) in new[]{(from,MathF.PI/2),(to,-MathF.PI/2)})for(int i=0;i<=14;i++){float a=heading+turn+MathF.PI*i/14;Dot(end+half*new V(MathF.Cos(a),MathF.Sin(a)),2,1,edge);}
    }
    /// <summary>The floor that the branch is about to rake. The two lines are its exact edges.</summary>
    void HollowStrip(HollowTrial.Strip band,bool now)
    {
        int top=(int)(band.Y-band.Half),bottom=(int)(band.Y+band.Half);
        string edge=now?"fff2a4":Warning(band.Progress);
        for(int y=top+5;y<bottom-2;y+=8)for(int i=0;i<23;i++){
            // Leaves and shavings are drawn toward the raised branch, before it comes.
            float slide=(clock*(20+50*band.Progress)+i*22+y*7%22)%506;
            int x=Arena.Right-(int)slide,wide=3+(int)(8*band.Progress);
            Box(Math.Clamp(x,Arena.Left,Arena.Right-wide),y+(i*5+y)%6,wide,1,i%3==0?"d8c49a":"8a7458");
        }
        for(int x=Arena.Left;x<Arena.Right;x++)if(x%6<4){Box(x,top,1,1,edge);Box(x,bottom,1,1,edge);}
        for(int k=0;k<3;k++)for(int i=0;i<6;i++){
            int x=227+k*13-i,y=(int)band.Y;
            Box(x,y-i,2,1,edge);Box(x,y+i,2,1,edge);
        }
    }
    /// <summary>The exact ground of the copy's next blow.</summary>
    void HollowArc(WoodenCopy.Arc arc)
    {
        string edge=Warning(arc.Progress);
        float half=MathF.Acos(Math.Clamp(arc.Cosine,-1,1)),heading=MathF.Atan2(arc.Way.Y,arc.Way.X),r=arc.Radius;
        int steps=Math.Max(6,(int)(half*2*r/3));
        void Dash(float a,float far)
        {
            int x=(int)(arc.At.X+MathF.Cos(a)*far),y=(int)(arc.At.Y+MathF.Sin(a)*far);
            Box(x-1,y+1,4,2,"1c1410");Box(x-1,y,3,2,edge);
        }
        for(int i=0;i<=steps;i++)if(i%4!=3)Dash(heading-half+half*2*i/steps,r);
        if(half<3)foreach(int d in new[]{-1,1})for(float q=6;q<r;q+=5)Dash(heading+half*d,q);
        // The arc fills from the copy outward. When it is full, the blow lands.
        float full=r*arc.Progress;
        for(int y=(int)-full;y<=full;y+=3)for(int x=(int)-full+(y/3&1)*2;x<=full;x+=4){
            var p=arc.At+new V(x,y);
            if(x*x+y*y<full*full && arc.Covers(p))Box((int)p.X,(int)p.Y,2,1,"d8a050");
        }
    }
}
