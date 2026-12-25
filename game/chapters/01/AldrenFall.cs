using System;
using Godot;
using V=System.Numerics.Vector2;

// The moment when one of Aldren's arms breaks: it jerks away from the blow, drops elbow first and comes to rest.
public partial class Room
{
    /// <summary>The last pose of a living arm, and when it broke.</summary>
    sealed class ArmFall
    {
        internal Vector3[] Pose;
        internal V Way,Palm;
        internal Grip Grip;
        internal float Broke;
        internal V Blow;
        internal bool Down;
    }
    readonly ArmFall[] armFalls=new ArmFall[6];
    Sanctuary fallsIn;
    const float Jerk=.06f,Lands=.28f,FallSeconds=.75f;
    // A new fight starts with six whole arms, or with arms that broke long ago.
    void WatchArms(Sanctuary s)
    {
        if(fallsIn==s)return;
        fallsIn=s;
        Array.Clear(armFalls);sinkFrom=-1;
    }
    float sinkFrom=-1;
    /// <summary>The elbows give way within a fifth of a second, not from one picture to the next.</summary>
    float Sinking(float strain)
    {
        if(strain<=0){sinkFrom=-1;return 0;}
        if(sinkFrom<0 || clock<sinkFrom)sinkFrom=clock;
        return strain*Mathf.SmoothStep(0,.2f,clock-sinkFrom+1/60f);
    }
    void AldrenAlive(AldrenHand hand,int kind,Vector3[] pose,V palm,V way)
    {
        var fall=armFalls[hand.Arm]??=new();
        fall.Pose=pose.Length==5?pose:new[]{pose[0],pose[1],pose[2],(-pose[1]+9*pose[2]+8*pose[3])/16,pose[3]};fall.Palm=palm;fall.Way=way;fall.Grip=hand.Grip;fall.Down=false;
        AldrenLimb(kind,hand.Arm,2,pose);
        AldrenFingers(hand,palm,way,kind);
    }
    /// <summary>Seconds since this arm broke, or -1 when nobody saw it alive.</summary>
    float FallAge(AldrenHand hand)
    {
        if(hand.Grip!=Grip.Broken || armFalls[hand.Arm] is not {} fall)return -1;
        if(!fall.Down){
            fall.Down=true;fall.Broke=clock;
            var from=new V(fall.Pose[^1].X-visit.Hero.Feet.X,fall.Pose[^1].Y-visit.Hero.Feet.Y);
            fall.Blow=(from.LengthSquared()<1?new(0,-1):V.Normalize(from))*2.5f+new V(0,-3.5f);
        }
        float age=clock-fall.Broke;
        return age>=0 && age<FallSeconds?age:-1;
    }
    /// <summary>Whether a breaking arm still swings in front of the coat.</summary>
    bool FallsInFront(AldrenHand hand)=>FallAge(hand) is >=0 and <.2f && armFalls[hand.Arm].Grip!=Grip.Hold;
    /// <param name="rest">The hanging arm: shoulder, elbow, middle of the forearm and palm.</param>
    /// <returns>False when the arm is at rest.</returns>
    bool AldrenFalling(AldrenHand hand,Vector3[] rest,V restWay)
    {
        float age=FallAge(hand);
        if(age<0)return false;
        var fall=armFalls[hand.Arm];
        // The hanging arm has one joint less. A point on its own curve stands for it.
        var end=new[]{rest[0],rest[1],rest[2],(-rest[1]+9*rest[2]+8*rest[3])/16,rest[3]};
        var pose=new Vector3[5];
        float jerk=Math.Min(1,age/Jerk);
        jerk*=2-jerk;
        for(int i=0;i<5;i++){
            var from=fall.Pose[i]+new Vector3(fall.Blow.X,fall.Blow.Y,0)*(jerk*new[]{0,.45f,.7f,.9f,1}[i]);
            // The elbow goes first. The hand follows it by a twentieth of a second.
            float q=Math.Clamp((age-Jerk-i*.0125f)/(Lands-.05f-Jerk),0,1),drop=q*q;
            // A hand that was deep in the room is flung up on its way back.
            float fling=end[i].Y<from.Y?MathF.Sin(q*MathF.PI)*(6+(from.Y-end[i].Y)*.25f):0;
            // An arm that held the door is long. Its forearm swings out over the elbow, so it falls at full length.
            float swing=fall.Grip==Grip.Hold && i>2?(hand.Arm%2==0?-1:1)*MathF.Sin(q*MathF.PI)*(i==4?40:27):0;
            pose[i]=new(from.X+(end[i].X-from.X)*(q+drop)/2+swing,from.Y+(end[i].Y-from.Y)*(fling>0?q:drop)-fling,from.Z+(end[i].Z-from.Z)*q);
        }
        float sink=age>Lands?MathF.Sin(Math.Min(1,(age-Lands)/.11f)*MathF.PI):0;
        pose[4].Y+=2*sink;pose[3].Y+=1.4f*sink;pose[2].Y+=.6f*sink;
        // The blood leaves the skin in two steps.
        int kind=age<.05f?2:age<.13f?0:age<.22f?9:1;
        // The small horn breaks off with the blow.
        if(age>=Lands)AldrenLimb(kind,hand.Arm,1,rest[0],pose[1],pose[2],pose[4]);
        else AldrenLimb(kind,hand.Arm,age<Jerk?2:1,pose);
        float turn=Math.Clamp((age-Jerk)/.2f,0,1);
        var way=V.Normalize(fall.Way+(restWay-fall.Way)*turn+new V(.001f,0));
        var grip=age>=.16f?Grip.Broken:fall.Grip is Grip.Closed or Grip.Open?fall.Grip:Grip.Hold;
        AldrenFingers(hand with{Grip=grip},new V(pose[4].X,pose[4].Y)+(fall.Palm-new V(fall.Pose[4].X,fall.Pose[4].Y))*(1-turn),age>=Lands?restWay:way,kind);
        int d=hand.Arm%2==0?-1:1;
        if(age>=Jerk && age<Jerk+.36f)for(int i=0;i<3;i++){
            float t=age-Jerk;
            var horn=fall.Pose[2];
            Box((int)(horn.X+d*(30+i*22)*t),(int)(horn.Y-(70+i*24)*t+640*t*t),2-i/2,2,i==0?"e2cca0":"b89a78");
        }
        if(age>=Lands)for(int i=0;i<6;i++){
            // Dust rolls away from the hand along the floor.
            float t=(age-Lands)/(FallSeconds-Lands),far=6+(1-(1-t)*(1-t))*(9+i*5%7);
            if(t>.55f+i*.08f)continue;
            Box((int)(rest[3].X+(i%2==0?-1:1)*far),(int)(rest[3].Y+8+i%3-MathF.Sin(t*2.6f)*(2+i%3)),t<.35f?2:1,1,i%3==0?"b4aaa6":"857c86");
        }
        return true;
    }
}
