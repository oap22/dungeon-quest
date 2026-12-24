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
                case MemoryTrial.What.Back:
                    if(one.Down)nearer.Add(()=>LightSwings(one,after-1));else BackGround(one);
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
        var warm=Canvas.Ink(edge);
        for(int y=(int)(-r*flat);y<=r*flat;y++)for(int x=(int)-r;x<=r;x++)
            if(new V(x,y/flat).Length()<r*one.Progress)frame.Tint((int)one.At.X+x,(int)one.At.Y+y,warm,.2f);
        for(int i=0;i<180;i++){
            float a=i*MathF.Tau/180;
            if(i%10<7 || late)Box((int)(one.At.X+r*MathF.Cos(a)),(int)(one.At.Y+r*flat*MathF.Sin(a)),late?2:1,late?2:1,edge);
        }
    }
    static V Turned(V way,float angle)=>new(way.X*MathF.Cos(angle)-way.Y*MathF.Sin(angle),way.X*MathF.Sin(angle)+way.Y*MathF.Cos(angle));
    /// <summary>The line that has burned still glows. From there the ground fills up to the side where the light will swing.</summary>
    void BackGround(MemoryTrial.Mark one)
    {
        string edge=Warning(one.Progress);
        bool late=Late(one.Progress);
        var warm=Canvas.Ink(edge);
        for(int y=Math.Max(View.Top,MemoryRoom.WallFoot);y<View.Bottom;y++)for(int x=View.Left;x<View.Right;x++){
            if((x+y&1)!=0)continue;
            var p=new V(x,y);
            if(!one.Covers(p))continue;
            float far=MathF.Abs(MemoryTrial.Bearing(one.Way,p-one.At)/one.Swing);
            // The way back stays dark until the light has swung there. So it is clear which one comes first.
            if(far<one.Progress)frame.Tint(x,y,warm,one.Before is {Down:false}?.07f:.24f);
        }
        void Edge(float angle,bool burned)
        {
            var way=Turned(one.Way,angle);
            for(float d=10;d<620;d+=burned?.7f:1){
                var p=one.At+way*d;
                if(p.X<View.Left||p.X>View.Right||p.Y>View.Bottom)break;
                if(p.Y<MemoryRoom.WallFoot)continue;
                if(burned){
                    // Hot ash. It shivers, because the light wants to come back.
                    float k=1.6f*MathF.Sin(d*.21f+clock*17);
                    var q=p+new V(-way.Y,way.X)*k;
                    Box((int)q.X,(int)q.Y,2,2,((int)(d*.3f+clock*22)&3)==0?"ffffff":"ffc860");
                }else if((int)(d/6)%3!=2 || late)Box((int)p.X,(int)p.Y,late?2:1,late?2:1,edge);
            }
        }
        if(one.Before is not {Down:false})Edge(0,true);Edge(one.Swing,false);
        frame.Glow((int)one.At.X,(int)one.At.Y,56,50,Canvas.Ink("ffe0a0"),.4f+.5f*one.Progress);
    }
    /// <summary>The light goes over all of the marked ground.</summary>
    void LightSwings(MemoryTrial.Mark one,float age)
    {
        float t=Math.Clamp(age*1.7f,0,1),now=one.Swing*(1-(1-t)*(1-t)),fade=Math.Clamp((1-age)*2.4f,0,1);
        for(int k=5;k>0;k--){
            // What the eye still sees of the way it came.
            float old=now-one.Swing*k*.07f*(1-t*.6f);
            if(old/one.Swing<0)continue;
            var way=Turned(one.Way,old);var side=new V(-way.Y,way.X);
            for(float d=10;d<620;d+=1)for(int j=-6;j<=6;j+=2){var p=one.At+way*d+side*j;if(p.X>=View.Left&&p.X<View.Right&&p.Y>=View.Top&&p.Y<View.Bottom)frame.Tint((int)p.X,(int)p.Y,Canvas.Ink("ffb648"),(.42f-k*.06f)*fade);}
        }
        HandOfLight(one.At,Turned(one.Way,now),1+Math.Clamp(age*1.15f-.15f,0.01f,1));
    }
    void StepGround(MemoryTrial.Mark one)
    {
        const int wide=(int)MemoryTrial.StepWide;
        string edge=Warning(one.Progress);
        bool late=Late(one.Progress);
        var warm=Canvas.Ink(edge);
        var side=new V(-one.Way.Y,one.Way.X);
        float end=one.Long+10,run=-8+(end+8)*one.Progress;
        for(float d=-8;d<=end;d+=.7f)for(float k=-wide;k<=wide;k+=.7f){
            var p=one.At+one.Way*d+side*k;
            bool rim=MathF.Abs(k)>wide-1 || d<-7 || d>end-1;
            if(rim){if(late || (int)(d+k+90)%9<6)Box((int)p.X,(int)p.Y,late?2:1,late?2:1,edge);}
            else if(d<run && ((int)p.X+(int)p.Y&1)==0)frame.Tint((int)p.X,(int)p.Y,warm,.2f);
        }
    }
    /// <summary>The line that the needle went.</summary>
    void RedCut(MemoryTrial.Mark one,float age)
    {
        var side=new V(-one.Way.Y,one.Way.X);
        for(float d=one.Long*age;d<one.Long+8;d+=.7f)for(int k=-2;k<=2;k++){
            var p=one.At+one.Way*d+side*k*(d/one.Long)-new V(0,20);
            frame.Tint((int)p.X,(int)p.Y,Canvas.Ink(k==0?"ffffff":"f0967a"),(1-age)*(k==0?.95f:.5f));
        }
    }
    /// <summary>Red rings like a glass, and gold like a heavy door. A traveller can hear who comes next.</summary>
    void AgeSound(int who)
    {
        if(titleActive)return;
        if(redVoice==null){
            redVoice=new AudioStreamPlayer{Bus="Effects",VolumeDb=-6,Stream=OneShot(.6f,s=>{Ring(s,.0f,1560,.1f,9);Ring(s,.11f,2080,.08f,10);})};
            brightVoice=new AudioStreamPlayer{Bus="Effects",VolumeDb=-4,Stream=OneShot(.7f,s=>{Thump(s,0,.6f);Ring(s,.02f,220,.12f,7);})};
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
        var body=Model(a.Name,new(12),a.Side).Body;
        float age=a.Fallen/1.4f;
        int left=(int)a.At.X-kind.Width/2,top=(int)a.At.Y-kind.Foot;
        for(int y=0;y<kind.Height;y++)for(int x=0;x<kind.Width;x++){
            var c=body.GetPixel(x,y);
            if(c.A<=0 || Speck(x>>1,y>>1)<age*1.1f)continue;
            int low=(int)(age*age*(60+90*Speck(x>>1,5)));
            frame.SetPixel(left+x,Math.Min(top+y+low,(int)a.At.Y+(int)(Speck(x,y)*6)),c.Lerp(Canvas.Ink("b48ec4"),age*.6f));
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
        var beam=t.Marks.FindLast(m=>m.Kind is MemoryTrial.What.Beam or MemoryTrial.What.Back && m.Shown);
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
