using System;
using System.Linq;
using V=System.Numerics.Vector2;

// Draws the fight with Azhar from what its rules hand over.
public partial class Room
{
    void TombScene(TombTrial t)
    {
        var fight=visit.Hero.Fight;
        TombFires(t.Part==3?.4f:1);
        foreach(var (y,draw) in Furniture())Sorted(y,draw);
        for(int i=0;i<t.Wall.Length;i++)if(t.Wall[i]>0)WallName(i,t.Wall[i]==2?NameState.Broken:NameState.Blank,t.Crack is {} c && c.Stone==i?c.Age:1);
        if(!t.Alive){
            // One stone still has a name. It is not one of his.
            WallName(TombTrial.LastStone,NameState.Yours);
            LongFootprints();KingTablet(new(196,206),0);
            if(visit.Has(visit.Chamber.Object) && !visit.Locked)Sorted(106,()=>Crown(240,106));
            return;
        }
        if(t.Part==3)WallName(TombTrial.LastStone,NameState.Lit,.55f);
        foreach(var one in t.Court)if(!one.Free){WallName(one.Stone,NameState.Lit);if(one.Coming)TombLight(one.Door,.4f);}
        if(t.Beam is {} beam){
            Stroke((int)beam.From.X,(int)beam.From.Y,(int)beam.To.X,(int)beam.To.Y,beam.Age<.2f?5:2,"ffcf6c");Stroke((int)beam.From.X,(int)beam.From.Y,(int)beam.To.X,(int)beam.To.Y,beam.Age<.2f?2:1,"fffbe0");
        }
        var cut=t.Cut;
        if(cut!=null && !cut.Down){
            TombLight(cut.In,Math.Min(1,cut.Progress*1.6f));TombLight(cut.Out,Math.Min(1,cut.Progress*1.6f));
            SwingWarning(cut.In,cut.Progress);CutWarning(cut);
        }else if(cut!=null){TombLight(cut.In,.7f);TombLight(cut.Out,Math.Max(0,1+cut.Time*2));}
        if(t.Dark is {} dark){
            for(int i=0;i<TombDoors.Feet.Length;i++)if(i!=dark.Out)TombLight(i,dark.Down?1:Math.Min(1,dark.Progress*1.5f));
            if(!dark.Down)DarkDoorWarning(dark.Out,dark.Progress);
            else if(dark.Time>-.3f)for(int i=0;i<TombDoors.Feet.Length;i++)if(i!=dark.Out){
                // Blades from every door at once.
                var way=TombDoors.Out(i);float a=MathF.Atan2(way.Y,way.X),turn=Math.Min(1,-dark.Time/.14f);
                var door=TombDoors.Feet[i];
                nearer.Add(()=>BladeTrail(door,a-1.4f,a-1.4f+2.8f*turn,210));
            }
        }
        if(t.Stride is {} stride && !stride.Down){
            TombLight(stride.Out,.25f);
            StepWarning(stride);
        }
        foreach(var one in t.Court){
            if(one.Wind>0)ClawWarning(one.At,1-one.Wind/TombTrial.DeadWarning);
            if(!one.Walks)continue;
            var p=one.Body.Enemy;
            float wind=one.Wind>0?1-one.Wind/TombTrial.DeadWarning:0,hit=one.Wind<=0 && one.Rest>1.1f?(one.Rest-1.1f)/.4f:0;
            int side=(one.Wind>0?one.At.X:visit.Feet.X)>=p.X?1:-1;
            Sorted(p.Y,()=>Pedestal("Mummy",Pose.At(clock,wind,hit),side,(int)p.X,(int)p.Y,0,one.Body.Flash>0));
        }
        foreach(var one in t.Court)if(one.Fallen<.7f){
            var p=one.Body.Enemy;
            for(int i=0;i<26;i++){float k=one.Fallen/.7f,a=Speck(i,81)*6.3f,far=(6+22*Speck(i,82))*MathF.Sqrt(k);Box((int)(p.X+MathF.Cos(a)*far),(int)(p.Y-24*(1-k)*Speck(i,83)+MathF.Sin(a)*far*.4f),i%4==0?3:2,1,i%3==0?"efdcb2":"a68a66");}
        }
        if(t.Swing is {} swing)SwingBand(t,swing);
        if(t.Part==1)KingInDoor(t);else KingInRoom(t);
        if(t.Open)nearer.Add(()=>Ring(t.Flesh-new V(0,t.StuckIn>=0?12:18),26+1.5f*MathF.Sin(clock*6),t.Hurt?"ffffff":"ffd25e"));
        if(t.Now==TombTrial.Turn.Look)return;
        BossBar(t.LifeLeft,t.Open?"f6ce60":"d7a2e8",fight.Foes[0].Flash>0);
    }
    /// <summary>In the first part he is still inside the middle door: a head, two arms and the stone in his hand.</summary>
    void KingInDoor(TombTrial t)
    {
        var head=t.Head;
        bool reads=t.Now==TombTrial.Turn.Read;
        int mode=reads?t.Court.Any(d=>d.Coming)?Bestiary.Speaks:Bestiary.Reads:Bestiary.Stares;
        // Whoever fights him stands under the head, so the head is behind them.
        Sorted(TombDoors.WallFoot+2,()=>{
            RoyalLimb(DeepArms.Curve(new V[]{new(262,-90),new(258,-60),new(250,-40),new(243,-18),head-new V(0,20),head-new V(0,8)}),false,19,13,t.Hurt);
            StampKing("Folded King Head",head,1,mode);
            var stone=new V(176,86);
            float glow=reads?.7f:.1f;
            KingArm(new(218,-20),new(150,36),stone+new V(-26,4));
            KingTablet(stone,glow);
            KingHand(stone+new V(-24,4),.1f,.7f);
            if(t.Swing==null){KingArm(new(262,-20),new(318,38),new(312,84));KingBlade(new(312,86),1.2f,64);KingHand(new(312,84),1.3f,1);}
        });
    }
    void KingInRoom(TombTrial t)
    {
        if(t.Hidden)return;
        var foot=t.Foot;var head=t.Head;int side=t.Side;
        bool leaves=t.Now==TombTrial.Turn.Look;
        if(leaves && foot.Y<58)return;
        // Before a door step he folds himself into the nearest door.
        if(t.Stride is {Down:false} stride){
            float gone=Math.Clamp((stride.Length-stride.Time)/TombTrial.HideSeconds,0,1);
            var door=TombDoors.Feet[foot.X<180?1:2];
            head+=(door-foot)*gone;foot+=(door-foot)*gone;
        }
        bool low=t.Now is TombTrial.Turn.Read or TombTrial.Turn.Bow;
        int mode=low?t.Court.Any(d=>d.Coming)?Bestiary.Speaks:Bestiary.Reads:leaves || t.StuckIn>=0?Bestiary.Bows:t.Dark!=null?Bestiary.Speaks:Bestiary.Stares;
        int reach=t.Cut!=null?t.Cut.Down?t.Cut.In:t.Cut.Time<.45f?t.Cut.In:-1:-1;
        void Body()
        {
            FoldedKing(foot,head,mode,t.Hurt && t.StuckIn<0);
            // One hand holds the stone. The head hangs over it when he reads. The other goes for the door.
            int far=reach>=0?-side:side;
            var stone=low?new V(head.X-side*52,foot.Y+20):foot+new V(-far*50,14);
            KingArm(foot+new V(-far*20,-84),foot+new V(-far*46,-34),stone+new V(-far*18,-4));
            KingTablet(stone,low?.7f:.1f);
            KingHand(stone+new V(-far*18,-4),far>0?.3f:2.8f,.6f);
            var shoulder=foot+new V(far*22,-84);
            if(reach>=0){
                float k=t.Cut.Down?1:1-t.Cut.Time/.45f;
                var rest=foot+new V(far*52,-8);
                var hand=rest+(TombDoors.Mouth(reach)+TombDoors.Out(reach)*4+new V(0,14)-rest)*k;
                KingArm(shoulder,(shoulder+hand)*.5f+new V(0,-14),hand,t.Hurt && t.StuckIn>=0);
                if(k<1)KingHand(hand,far>0?.2f:2.9f,.4f);
            }else if(t.Swing==null && !leaves){
                var hand=foot+new V(side*54,-6);
                KingArm(shoulder,foot+new V(side*66,-46),hand);
                KingBlade(hand+new V(0,2),side>0?1:2.1f,70);
                KingHand(hand,side>0?1.2f:1.9f,1);
            }
        }
        // Nobody fights behind his robe unseen.
        var feet=visit.Feet;
        bool covers=MathF.Abs(feet.X-foot.X)<84 || V.Distance(feet,head)<70;
        Sorted(covers?Math.Min(foot.Y,feet.Y-1):foot.Y,Body);
        // The blade comes out of the other door.
        if(t.Cut is {Down:true} cut && cut.Time>-.42f){
            var way=V.Normalize(cut.To-cut.From);float a=MathF.Atan2(way.Y,way.X),k=Math.Min(1,-cut.Time/.13f),back=Math.Clamp((-cut.Time-.22f)/.2f,0,1);
            float far=(40+190*k)*(1-back);
            nearer.Add(()=>{
                var mouth=TombDoors.Mouth(cut.Out)+new V(0,4);
                var hand=cut.From+way*far;
                KingArm(mouth,(mouth+hand)*.5f-new V(0,8),hand);
                if(back<.6f)for(float d=10;d<TombTrial.CutLong*k;d+=1.5f)for(float w=-TombTrial.Wide(d);w<=TombTrial.Wide(d);w+=2.5f){
                    var p=cut.From+way*d+new V(-way.Y,way.X)*w;
                    if(p.Y>TombDoors.WallFoot && ((int)p.X*3+(int)p.Y*5&7)<4*(1-back))frame.Tint((int)p.X,(int)p.Y,Canvas.Ink("fff0b8"),.6f*(1-back));
                }
                KingBlade(hand,a-.45f,86,.4f*(1-back));KingHand(hand,a,1);
            });
        }
    }
    /// <summary>The warning and the path of the long swing: a band around him.</summary>
    void SwingBand(TombTrial t,TombTrial.Mark one)
    {
        // The part of the circle that lies in the room.
        float first=-1,last=-1;
        for(float a=0;a<=MathF.PI;a+=.01f){var p=one.From+new V(MathF.Cos(a),MathF.Sin(a))*one.Size;if(p.Y>TombDoors.WallFoot && p.X>Arena.Left && p.X<Arena.Right && p.Y<Arena.Bottom){if(first<0)first=a;last=a;}}
        if(first<0)return;
        float from=one.Side>0?last:first,to=one.Side>0?first:last;
        V At(float a,float r)=>one.From+new V(MathF.Cos(a),MathF.Sin(a))*r;
        if(!one.Down){
            float inner=one.Size-TombTrial.Band,outer=one.Size+TombTrial.Band,k=one.Progress;
            uint dark=Canvas.Bits("2a0c10");int weight=Canvas.Weight(.20f+.22f*k);
            for(int y=TombDoors.WallFoot+1;y<=Arena.Bottom;y++)for(int x=Arena.Left;x<=Arena.Right;x++){
                float d=V.Distance(new(x,y),one.From);
                if(d<inner || d>outer)continue;
                if(((x&1)*2+(y&1)*3&3)*.25f<.55f)frame.Tint(x,y,dark,weight);
            }
            foreach(float r in new[]{inner,outer})for(float a=0;a<MathF.PI;a+=.9f/r){
                if((int)(a*r)%14>9 && !Late(k))continue;
                var p=At(a,r);
                if(p.Y>TombDoors.WallFoot && p.Y<=Arena.Bottom && p.X>=Arena.Left && p.X<=Arena.Right)Box((int)p.X,(int)p.Y,2,2,Warning(k));
            }
        }
        float moved=one.Down?1:Math.Clamp(1-one.Time/.1f,0,1),creep=one.Down?0:.10f*k0(one);
        float now=from+(to-from)*Math.Max(creep,moved);
        var hand=At(now,one.Size-26);
        var shoulder=t.Part==1?new V(240+(now>MathF.PI/2?-22:22),-14):t.Foot+new V(t.Side*22,-84);
        nearer.Add(()=>{
            if(moved<=0)BladeScrape(At(from,one.Size),At(from+(to-from)*.12f,one.Size),Math.Max(.05f,k0(one)));
            else BladeTrail(one.From,from,now,one.Size+TombTrial.Band);
            KingArm(shoulder,(shoulder+hand)*.5f+new V(0,-34),hand);
            KingBlade(hand,now-.3f,74,moved>0?.4f:.1f);KingHand(hand,now,1);
        });
        static float k0(TombTrial.Mark m)=>Math.Clamp((m.Length-m.Time)/m.Length,0,1);
    }
    /// <summary>The ground that the blade cuts when it comes out of a door.</summary>
    void CutWarning(TombTrial.Mark one)
    {
        var way=V.Normalize(one.To-one.From);var side=new V(-way.Y,way.X);
        uint gold=Canvas.Bits("ffc860");int weight=Canvas.Weight(.14f+.26f*one.Progress);
        for(int y=TombDoors.WallFoot+1;y<=Arena.Bottom;y++)for(int x=Arena.Left;x<=Arena.Right;x++)
            if(((x&1)*2+(y&1)*3&3)*.25f<.55f && TombTrial.Sliced(one,new(x,y)))frame.Tint(x,y,gold,weight);
        for(float d=0;d<TombTrial.CutLong;d++)foreach(int k in new[]{-1,1}){
            if((int)d%14>9 && !Late(one.Progress))continue;
            var p=one.From+way*d+side*TombTrial.Wide(d)*k;
            if(p.Y>TombDoors.WallFoot && p.Y<=Arena.Bottom && p.X>=Arena.Left && p.X<=Arena.Right)Box((int)p.X,(int)p.Y,2,2,Warning(one.Progress));
        }
    }
    /// <summary>His shadow lies on the ground that he will step on.</summary>
    void StepWarning(TombTrial.Mark one)
    {
        var line=one.To-one.From;float far=line.Length();var way=line/far;var side=new V(-way.Y,way.X);
        KingShadow(one.Out,Math.Min(1,one.Progress*1.35f),way,far+TombTrial.StepWide);
        void Dot(V p,int i){if((i%14<=9 || Late(one.Progress)) && p.Y>TombDoors.WallFoot && p.Y<=Arena.Bottom && p.X>=Arena.Left && p.X<=Arena.Right)Box((int)p.X,(int)p.Y,2,2,Warning(one.Progress));}
        for(int d=0;d<far;d++){Dot(one.From+way*d+side*TombTrial.StepWide,d);Dot(one.From+way*d-side*TombTrial.StepWide,d);}
        for(int i=0;i<80;i++){float a=-MathF.PI/2+i*MathF.PI/80;Dot(one.To+(way*MathF.Cos(a)+side*MathF.Sin(a))*TombTrial.StepWide,i);}
    }
    void ClawWarning(V at,float progress)
    {
        const float r=TombTrial.DeadReach;
        frame.Contact((int)at.X,(int)at.Y,(int)(r*progress),(int)(r*progress),.35f);
        for(int i=0;i<80;i++){float a=i*MathF.Tau/80;if(i%10<=6 || Late(progress))Box((int)MathF.Round(at.X+r*MathF.Cos(a)),(int)MathF.Round(at.Y+r*MathF.Sin(a)),2,2,Warning(progress));}
    }
    /// <summary>The crown that he left behind.</summary>
    void Crown(int x,int y)=>Form("crown",16,20,g=>{
        g.Orb(0,0,11,4,ThirdGuardians.Gold);
        for(int j=-1;j<=1;j++){g.Limb(j*8,-2,j*9,-10-(j==0?4:0),2.6f,1.6f,ThirdGuardians.Gold);g.Orb(j*9,-12-(j==0?4:0),2,2,ThirdGuardians.Gold);}
        g.Gem(0,0,"7de1c0");
    }).Show(frame,x,y,11);
}
