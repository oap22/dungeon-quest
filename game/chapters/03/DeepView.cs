using System;
using System.Linq;
using ArmPose=DeepTrial.Pose;
using V=System.Numerics.Vector2;

// Draws the fight with Nerath from what its rules hand over.
public partial class Room
{
    void DeepScene(DeepTrial t)
    {
        var fight=visit.Hero.Fight;
        // What the held breath stops, the drawing stops too.
        GreyChest(t.Breath,t.Holding || t.Reeling);
        ChestAir(t.Flow);
        DrawWindows();
        foreach(var (y,draw) in Furniture())Sorted(y,draw);
        if(!t.Alive){
            // Nobody holds it down now.
            nearer.Add(()=>DeepFog(.2f,-60));
            return;
        }
        foreach(var one in t.Pools)if(!one.Down)DeepInk(one.At,one.Size,one.Progress);else DeepInk(one.At,one.Size,1+Math.Clamp(-one.Time/DeepTrial.InkSeconds,0,1));
        foreach(var one in t.Presses)if(!one.Down)PressWarning(one.At,one.Progress);
        foreach(var one in t.Sweeps)if(!one.Down)SweepWarning(one.At.Y,one.Progress,one.Arm.Left?1:-1);
        if(t.Bite is {Down:false} bite)BeakWarning(bite.At,bite.Progress);
        if(t.Part>1)NerathFace(t.Face,t.Reeling?Bestiary.Lost:t.Holding?visit.Feet.X<170?Bestiary.OnLeft:visit.Feet.X>310?Bestiary.OnRight:Bestiary.OnYou:
            t.Blind?Bestiary.Blind:t.Bite is {Down:false} b?b.Time<.14f?Bestiary.Bite:Bestiary.Spread:t.Bite is {Time:>-.5f}?Bestiary.Bite:Bestiary.OnChest);
        foreach(var arm in t.All){
            if(arm.Pose is ArmPose.Gone or ArmPose.Across)continue;
            var tip=arm.Tip;
            if(arm.Pose==ArmPose.Rest || arm.Pose==ArmPose.Down && t.Now==DeepTrial.Turn.Out)tip-=new V(0,3+6*t.Breath);
            var look=t.Reeling?ArmLook.Pale:arm.Body.Flash>0?ArmLook.Hurt:arm.Open?ArmLook.Spent:ArmLook.Whole;
            Sorted(arm.Tip.Y,()=>PressArm(arm.Index,tip,arm.Lift,look));
        }
        foreach(var one in t.Sweeps){
            float reach=one.Down?1-Math.Clamp((-one.Time-.22f)/(DeepTrial.SweptSeconds-.22f),0,1):Math.Clamp(1-one.Time/.16f,0,1);
            if(reach>0){int side=one.Arm.Left?-1:1;Sorted(one.At.Y,()=>DeepArm(DeepArms.Across(side,one.At.Y,reach,clock),side<0?1:-1));}
        }
        foreach(var one in t.Presses)if(one.Down)PressBurst(one.At,-one.Time/.7f);
        if(t.Bite is {Down:true} bit)PressBurst(bit.At,-bit.Time/.7f);
        if(t.Slam is {} slam){
            // An arm comes down on whatever moved.
            if(slam.Age<.5f){var at=slam.At;nearer.Insert(0,()=>PressArm(at.X<240?4:5,at,slam.Age>.3f?(slam.Age-.3f)/.2f:0));}
            PressBurst(slam.At,slam.Age/.8f);
        }
        if(t.FaceOpen)Ring(t.Face+new V(0,DeepTrial.FaceReach-14),30+1.5f*MathF.Sin(clock*6),t.FaceFlash>0?"ffffff":"ffd25e");
        if(t.Rope is {} hook)Stroke((int)visit.Feet.X,(int)visit.Feet.Y-12,(int)hook.X,(int)hook.Y-8,1,"ffda86");
        float level=t.Part==1?.42f:t.Part==2?.2f:.16f,bank=t.Part==1?72:-60;
        Func<int,float[],bool> clear=t.Sweeps.Count+t.Presses.Count==0?null:(y,row)=>{
            float band=0;
            foreach(var one in t.Sweeps)band=Math.Max(band,SweepClear(y,one.At.Y,one.Down?1:one.Progress));
            bool any=band>0;
            if(any)Array.Fill(row,band);
            // An arm that comes down pushes the fog away from its place.
            foreach(var one in t.Presses){
                const float far=DeepArms.Press+12;
                if(MathF.Abs(y-one.At.Y)>far+1)continue;
                if(!any){Array.Clear(row);any=true;}
                float part=one.Down?1:Math.Min(1,one.Progress*2);
                for(int x=Math.Max(View.Left,(int)(one.At.X-far)-1);x<=Math.Min(View.Right-1,(int)(one.At.X+far)+1);x++)
                    row[x-View.Left]=Math.Max(row[x-View.Left],Math.Clamp((far-V.Distance(new(x,y),one.At))/12,0,1)*part);
            }
            return any;
        };
        nearer.Add(()=>{
            DeepFog(level,bank,clear,t.Holding);
            if(t.Silence>0)HeldBreath(t.Face,t.Counting?t.Anchor:visit.Feet,t.Silence);
        });
        if(t.Reeling)return;
        BossBar(t.LifeLeft,t.Target!=null?"f6ce60":"38c9bc",fight.Foes.Any(f=>f.Flash>0));
    }
}
