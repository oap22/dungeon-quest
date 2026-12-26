using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Auren from what its rules hand over.
public partial class Room
{
    AudioStreamPlayer redVoice,brightVoice;
    readonly HashSet<MemoryTrial.Mark> heard=new();
    // Everything that stands on the floor. What is farther away is drawn first.
    readonly List<(float Y,Action Draw)> company=new();

    void MemoryScene(MemoryTrial t)
    {
        if(t.Now==MemoryTrial.Turn.Meadow){
            Stamp("meadow",-180,-175);
            Actor("02",187,137);Actor("08",(int)MemoryTrial.Drawing.X,(int)MemoryTrial.Drawing.Y);Actor("05",336,149);
            return;
        }
        bool turning=t.Now==MemoryTrial.Turn.Turning,tips=t.Now==MemoryTrial.Turn.Tip;
        float ease=t.Progress*t.Progress*(3-2*t.Progress),angle=turning?ease*MathF.PI/2:tips?.07f*ease:0;
        MemoryFloor(t.Floor,angle);
        LightMasonry();
        DrawWindows();
        if(!turning){
            MemoryWall(t);
            // His throne hangs in the gap between the pictures, as long as this wall is a wall.
            if(t.Floor==0){DrawSpoils();HostThings();}
        }
        float lean=turning?1-ease*1.4f:tips?1.05f*ease:.05f*MathF.Sin(clock*.9f)-(t.Floor==1?.12f:0);
        if(t.Floor==2 && !turning)company.Add((170,()=>MemoryLamp(MathF.PI-.62f+lean*.5f,new(240,170))));
        else MemoryLamp(lean,new(196,View.Top-6));
        if(t.Floor!=0 && !turning)company.Add((136,()=>Figure("Old Throne",new(256,136),1,new(0))));
        MemoryMarks(t);
        foreach(var a in t.Ages)DrawAge(t,a);
        if(t.ChildStep>=1)company.Add((MemoryTrial.ChildAt.Y,()=>Figure("Auren Child",MemoryTrial.ChildAt,-1,new((int)(clock*2)&1,t.Ended?2:visit.Line!=""?1:0))));
        bool waits=t.Now==MemoryTrial.Turn.Stranger;
        if(waits)Actor("hood",(int)t.At.X,(int)t.At.Y);
        // After his last words he sits on the throne, and the throne tips.
        else if(t.Alive || t.Ended && fallClock<0)company.Add((t.At.Y,()=>DrawAuren(t)));
        company.Sort((a,b)=>a.Y.CompareTo(b.Y));
        foreach(var (y,draw) in company)Sorted(y,draw);
        company.Clear();
        if(waits)return;
        if(t.Open)nearer.Add(()=>Ring(t.At-new V(0,48),42+1.5f*MathF.Sin(clock*6),t.Hurt?"ffffff":"ffd25e"));
        if(t.Alive)BossBar(t.LifeLeft,t.Open?"f6ce60":"e3a048",t.Hurt);
    }

    void MemoryWall(MemoryTrial t)
    {
        for(int i=0;i<MemoryTrial.Wall.Length;i++){
            var at=MemoryRoom.Picture(i);
            var what=MemoryTrial.Wall[i];
            // When he is gone, the youngest one's picture shows somebody else.
            if(i==7 && !t.Alive){MemoryPicture(at,Memory.You,0);continue;}
            var age=Array.Find(t.Ages,a=>a.Picture==i && a.Step is >0 and <1);
            if(age!=null){MemoryPicture(at,what,0);StepsOut(age.Name,at,age.Out,age.Side,age.Step);continue;}
            if(i==7 && t.ChildStep is >0 and <1){MemoryPicture(at,what,0);StepsOut("Auren Child",at,MemoryTrial.ChildAt,-1,t.ChildStep);continue;}
            MemoryPicture(at,what,i==7 && t.ChildStep>=1?1:t.Burn[i],t.Floor==2);
        }
    }

    // ---- The ground of each blow
    void MemoryMarks(MemoryTrial t)
    {
        if(t.Marks.Count==0)heard.Clear();
        foreach(var one in t.Marks){
            if(!one.Shown)continue;
            if(one.By>=0 && heard.Add(one))AgeSound(one.By);
            float after=1+Math.Clamp(-one.Time/(one.Kind==MemoryTrial.What.Chair?.8f:.5f),0,1);
            switch(one.Kind){
                case MemoryTrial.What.Blow:
                    if(one.Down)nearer.Add(()=>GreatBlow(one.At,after));else GreatBlow(one.At,one.Progress);
                    break;
                case MemoryTrial.What.Beam:
                    if(one.Down)nearer.Add(()=>HandOfLight(one.At,one.Way,after));else HandOfLight(one.At,one.Way,one.Progress);
                    break;
                case MemoryTrial.What.Chair:
                    company.Add((one.At.Y,()=>FallingChair(one.At,one.Down?after:one.Progress)));
                    break;
                case MemoryTrial.What.Crash:
                    if(!one.Down)TurnWarning(1,one.Progress);
                    break;
                case MemoryTrial.What.Fall:
                    if(one.Down)PressBurst(one.At,(after-1)*2);else FallGround(one);
                    break;
                default:
                    if(one.Down)nearer.Add(()=>RedCut(one,after-1));else StepGround(one);
                    break;
            }
        }
    }
    void FallGround(MemoryTrial.Mark one)
    {
        const float r=MemoryTrial.FallWide,flat=MemoryTrial.Flat;
        string edge=Warning(one.Progress);
        bool late=Late(one.Progress);
        uint warm=Canvas.Bits(edge);
        for(int y=(int)(-r*flat);y<=r*flat;y++)for(int x=(int)-r;x<=r;x++)
            if(new V(x,y/flat).Length()<r*one.Progress)frame.Tint((int)one.At.X+x,(int)one.At.Y+y,warm,(int)(.2f*256));
        for(int i=0;i<180;i++){
            float a=i*MathF.Tau/180;
            if(i%10<7 || late)Box((int)(one.At.X+r*MathF.Cos(a)),(int)(one.At.Y+r*flat*MathF.Sin(a)),late?2:1,late?2:1,edge);
        }
    }
    void StepGround(MemoryTrial.Mark one)
    {
        const int wide=(int)MemoryTrial.StepWide;
        string edge=Warning(one.Progress);
        bool late=Late(one.Progress);
        uint warm=Canvas.Bits(edge);
        var side=new V(-one.Way.Y,one.Way.X);
        float end=one.Long+10,run=-8+(end+8)*one.Progress;
        for(float d=-8;d<=end;d+=.7f)for(float k=-wide;k<=wide;k+=.7f){
            var p=one.At+one.Way*d+side*k;
            bool rim=MathF.Abs(k)>wide-1 || d<-7 || d>end-1;
            if(rim){if(late || (int)(d+k+90)%9<6)Box((int)p.X,(int)p.Y,late?2:1,late?2:1,edge);}
            else if(d<run && ((int)p.X+(int)p.Y&1)==0)frame.Tint((int)p.X,(int)p.Y,warm,(int)(.2f*256));
        }
    }
    /// <summary>The line that the needle went.</summary>
    void RedCut(MemoryTrial.Mark one,float age)
    {
        var side=new V(-one.Way.Y,one.Way.X);
        uint core=Canvas.Bits("ffffff"),edge=Canvas.Bits("f0967a");
        int strong=Part((1-age)*.95f),weak=Part((1-age)*.5f);
        for(float d=one.Long*age;d<one.Long+8;d+=.7f)for(int k=-2;k<=2;k++){
            var p=one.At+one.Way*d+side*k*(d/one.Long)-new V(0,20);
            frame.Tint((int)p.X,(int)p.Y,k==0?core:edge,k==0?strong:weak);
        }
    }
    /// <summary>Red rings like a glass, and gold like a heavy door. A traveller can hear who comes next.</summary>
    void AgeSound(int who)
    {
        if(titleActive)return;
        if(redVoice==null){
            redVoice=new AudioStreamPlayer{Bus="Effects",VolumeDb=-6,Stream=OneShot(.6f,s=>{Ring(s,.0f,784,.2f,9);Ring(s,.11f,1047,.15f,10);})};
            brightVoice=new AudioStreamPlayer{Bus="Effects",VolumeDb=-4,Stream=OneShot(.7f,s=>{Thump(s,0,.6f);Ring(s,.02f,220,.22f,7);})};
            AddChild(redVoice);AddChild(brightVoice);
        }
        (who==MemoryTrial.Red?redVoice:brightVoice).Play();
    }

    // ---- The younger kings
    void DrawAge(MemoryTrial t,MemoryTrial.Age a)
    {
        if(a.Step<1)return;
        if(!a.Alive){if(a.Fallen<1.4f && t.Alive)company.Add((a.At.Y,()=>BackToPaint(a)));return;}
        var one=t.Marks.Find(m=>m.By>=0 && t.Ages[m.By]==a && m.Shown);
        var at=a.At;
        float lift=0;
        var pose=new Pose(a.Moving?(int)(clock*8)&7:(int)(clock*2)&1);
        if(one!=null){
            pose=new(one.Down?one.Time>-.25f?11:12:one.Progress<.35f?8:one.Progress<.7f?9:10);
            if(!one.Down && one.Kind==MemoryTrial.What.Fall && one.Time<.32f){
                // He jumps, and he comes down where the ground is marked.
                float u=1-one.Time/.32f;
                at=V.Lerp(a.At,one.At+new V(-14*a.Side,-3),u);
                lift=46*4*u*(1-u);
            }
        }
        company.Add((at.Y,()=>Figure(a.Name,at-new V(0,lift),a.Side,pose,a.Body.Flash>0)));
    }
    /// <summary>He was only paint. It runs down and dries on the boards.</summary>
    void BackToPaint(MemoryTrial.Age a)
    {
        var kind=Bestiary.All[a.Name];
        var body=Canvas.Read(Model(a.Name,new(12),a.Side).Body);
        var paint=Canvas.Ink("b48ec4");
        float age=a.Fallen/1.4f;
        int left=(int)a.At.X-kind.Width/2,top=(int)a.At.Y-kind.Foot;
        for(int y=0;y<kind.Height;y++)for(int x=0;x<kind.Width;x++){
            uint c=body.Pixels[y*body.Width+x];
            if(c>>24==0 || Speck(x>>1,y>>1)<age*1.1f)continue;
            int low=(int)(age*age*(60+90*Speck(x>>1,5)));
            frame.SetPixel(left+x,Math.Min(top+y+low,(int)a.At.Y+(int)(Speck(x,y)*6)),Canvas.Unpack(c).Lerp(paint,age*.6f));
        }
    }

    // ---- The king
    void DrawAuren(MemoryTrial t)
    {
        var at=t.At;
        int step=(int)(clock*2)&1;
        float sway=3*MathF.Sin(clock*1.7f),fire=0,spread=.3f;
        bool fireLeft=true;
        var pose=new Pose(t.Moving?(int)(clock*8)&7:step);
        V left=at+new V(-44,-24+sway),right=at+new V(46,-28-sway);
        void Forgets(){pose=new(step,Bestiary.Forgets);left=at+new V(-20,-72+sway*.4f);right=at+new V(20,-72-sway*.4f);spread=.2f;}
        var beam=t.Marks.FindLast(m=>m.Kind==MemoryTrial.What.Beam && m.Shown);
        var blow=t.Marks.Find(m=>m.Kind==MemoryTrial.What.Blow);
        if(!t.Alive || t.Calm>0)Forgets();
        else switch(t.Now){
            case MemoryTrial.Turn.Pay or MemoryTrial.Turn.Seek when t.Picture>=0:
                var frameAt=MemoryRoom.Picture(t.Picture);
                pose=new(step,Bestiary.Remembers);
                fireLeft=frameAt.X<at.X;
                var hand=new V(frameAt.X+(fireLeft?14:-14),42+sway*.5f);
                if(fireLeft)left=hand;else right=hand;
                fire=t.Now==MemoryTrial.Turn.Pay?.4f+.6f*t.Progress:0;
                break;
            case MemoryTrial.Turn.Tip:
                pose=new(9,Bestiary.Remembers);left=at+new V(-38,-104);right=at+new V(46,-30);fire=1;
                break;
            case MemoryTrial.Turn.Turning:
                pose=new(2,Bestiary.Clings);left=at+new V(-30,-88+sway);right=at+new V(34,-84-sway);
                break;
            case MemoryTrial.Turn.Cling:
                pose=new(step,Bestiary.Clings);left=at+new V(-10,-52);right=at+new V(44,-54);
                break;
            case MemoryTrial.Turn.Forget:Forgets();break;
            case MemoryTrial.Turn.Child:left=at+new V(-30,-44);right=at+new V(52,-34);break;
            case MemoryTrial.Turn.Strike when beam==null && blow==null:
                // The furniture obeys his open hands.
                pose=new(9);left=at+new V(-40,-96+sway);right=at+new V(40,-96-sway);spread=.4f;
                break;
        }
        if(blow!=null){
            bool lands=blow.Down;
            pose=new(lands?11:10);fire=lands?.5f:1;spread=.4f;fireLeft=true;
            left=at+(lands?new V(-54,-6):new V(-28,-112));
            right=at+(lands?new V(40,-10):new V(32,-110));
        }
        if(beam!=null){
            // The light comes from this hand, so it does not leave its place.
            bool toLeft=beam.At.X<at.X;
            if(toLeft)left=beam.At;else right=beam.At;
            if(blow==null || blow.Down){pose=new(beam.Down?11:10);fireLeft=toLeft;fire=1;spread=.06f;}
        }
        float bow=pose.Rank==Bestiary.Forgets?9:pose.Rank==Bestiary.Clings?6:0;
        V a=at+new V(-20,-68+bow),b=at+new V(20,-68+bow);
        static V Elbow(V s,V h,int d)=>(s+h)*.5f+new V(d*8,11);
        AurenArm(b,Elbow(b,right,1),right,spread,fireLeft?0:fire);
        Figure("Auren",at,1,pose,t.Hurt);
        AurenArm(a,Elbow(a,left,-1),left,spread,fireLeft?fire:0);
    }
}
