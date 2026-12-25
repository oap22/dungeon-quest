using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    static readonly Color earth=Canvas.Ink("120d16");
    /// <summary>One creature of the mill road. The warnings on the ground come from <see cref="MillRoadGround"/>.</summary>
    void MillRoadFoe(Foe foe)
    {
        var one=visit.Folk?.Band.FirstOrDefault(r=>r.Body==foe);
        if(one==null)return;
        float hit=one.Striking?1:one.Open && foe.Attack>one.Blow.After*.55f?.5f:0;
        var aim=foe.Attack>0?one.Aim:visit.Feet-foe.Enemy;
        int side=aim.X>=0?1:-1;
        var pose=Pose.At(clock*.8f+foe.Enemy.X*.01f,one.Ready,hit);
        switch(one.Kind){
            case "Strawman":
                // It hangs like every other scarecrow. Then the head turns.
                if(one.Awake<0)pose=new(2);
                else if(one.Awake<.8f)pose=new(0);
                if(one.Awake<.25f)side=-side;
                break;
            case "Neighbour":
                // From far away it waves.
                if(one.Awake<.9f)pose=new(8+(int)(clock*4)%3);
                else if(one.Open)pose=new(12);
                break;
            case "Mower":
                // The scythe waits on the side from which it will come.
                if(foe.Attack>0 && Math.Abs(one.Aim.Y)>.4f)side=one.Side*(one.Aim.Y<0?1:-1);
                break;
            case "Plough Horse":
                if(one.Striking)pose=new((int)(clock*16)%2==0?11:12);
                else if(one.Open)pose=new(0);
                break;
        }
        Beast(one.Kind,foe,pose,side);
    }

    void MillRoadGround(MillFolk folk)
    {
        foreach(var one in folk.Band){
            if(one.Body.Life<=0)continue;
            if(one.Kind=="Mower")Cut(one);
            if(one.Kind=="Plough Horse")Trench(one);
            if(one.Kind=="Neighbour")Arm(one);
        }
        if(folk.Joined)Hands(folk);
    }
    void Mark(V p,Color ink,float strength)=>frame.Tint((int)MathF.Round(p.X)-cx,(int)MathF.Round(p.Y)-cy,ink,strength);

    // Wheat stands up in the ground that the scythe will cross. The gap at the feet stays clear.
    void Cut(Reaper one)
    {
        if(!one.Warning && !one.Striking)return;
        var mark=Omen.Arc(one.Body.Enemy,one.Aim,MillFolk.ScytheFar,MillFolk.ScytheHalf,MillFolk.ScytheNear);
        if(one.Striking)WheatCut(mark,one.Swept,one.Side);else WheatFill(mark,one.Ready,one.Side);
        // The aim is fixed at half of the warning, and then the rim is closed.
        OmenRim(mark,one.Striking?1:one.Ready/.5f);
    }

    // The furrow opens along the line of the charge. Behind the horse, the earth stays turned.
    void Trench(Reaper one)
    {
        if(one.Body.Attack<=0)return;
        if(one.Warning || one.Striking)Foretell(Charge(one),Matter.Earth,one.Striking?1:one.Ready,.5f);
        if(one.Warning)return;
        var side=new V(-one.Aim.Y,one.Aim.X);
        for(float i=0;i<V.Distance(one.From,one.Body.Enemy);i++){
            var p=one.From+one.Aim*i;
            float jag=((int)(i/7)%2==0?1:-1)*(3-Math.Abs(i%7-3))*.9f;
            for(int k=-4;k<=4;k++)Mark(p+side*(k+jag*.4f),earth,.62f-.08f*Math.Abs(k));
            if((int)i%6==0){Mark(p+side*7,Canvas.Ink("8a5a35"),.9f);Mark(p-side*7,Canvas.Ink("6b4229"),.9f);}
        }
    }
    /// <summary>All places that the horse comes through, up to the edge of the road.</summary>
    OmenGround Charge(Reaper one)
    {
        var from=one.Warning?one.Body.Enemy:one.From;
        var aim=one.Aim;
        return Study(("charge",from,aim),()=>{
            float length=0;
            while(length<MillFolk.ChargeSpeed*one.Blow.Strike && Visit.RiverBounds(from+aim*(length+1))==from+aim*(length+1))length++;
            var like=Omen.Line(from-aim*8,aim,length+8+MillFolk.ChargeBody,MillFolk.ChargeWidth);
            return new(("charge",from,aim),like,like.Box,p=>{
                float along=V.Dot(p-from,aim);
                return like.Depth(p)>0 && V.Distance(p,from+aim*Math.Clamp(along,0,length))<MillFolk.ChargeBody;
            });
        });
    }

    // A long shadow shows where the arm will fall. Then the arm lies there, and the neighbour cannot move.
    void Arm(Reaper one)
    {
        if(one.Body.Attack<=0)return;
        var side=new V(-one.Aim.Y,one.Aim.X);
        float reach=MillFolk.LongArm;
        if(one.Warning){Foretell(Omen.Line(one.Body.Enemy-one.Aim*6,one.Aim,reach+6,MillFolk.ArmWidth),Matter.Shadow,one.Ready,.6f);return;}
        float back=one.Striking?1:Math.Clamp(one.Body.Attack/(one.Blow.After*.35f),0,1);
        // It grows out of the drawn hand and bends into the line of the blow.
        var from=one.Body.Enemy+new V(one.Aim.X>=0?36:-36,-4);
        var hand=one.Body.Enemy+one.Aim*reach;
        float length=V.Distance(from,hand);
        for(float i=0;i<length*back;i+=.5f){
            float t=i/length;
            var p=from+(hand-from)*t+side*(3*MathF.Sin(t*6));
            int thick=t>.88f?5:4;
            for(int k=-thick;k<=thick;k++)
                Mark(p+side*k,Canvas.Ink(Math.Abs(k)==thick?"2a1a24":(int)i%28<3?"947c78":k<-1?"ead9c0":k<2?"c9b3a0":"947c78"),1);
        }
        if(back<1)return;
        for(int f=-2;f<=2;f++)for(float i=0;i<13-Math.Abs(f)*2;i+=.5f){
            var p=hand+one.Aim*i+side*(f*3.2f+f*i*.16f);
            Mark(p-side,Canvas.Ink("2a1a24"),1);Mark(p+side*1.5f,Canvas.Ink("2a1a24"),1);
            Mark(p,Canvas.Ink("ead9c0"),1);Mark(p+side*.7f,Canvas.Ink("c9b3a0"),1);
        }
    }

    // Plaited straw between the hands, and loose straw where the ring will close.
    void Hands(MillFolk folk)
    {
        var up=folk.Band.Where(r=>r.Body.Life>0).ToArray();
        float near=1-(folk.RingSize-MillFolk.RingTight)/(MillFolk.RingWide-MillFolk.RingTight);
        if(up.Length>1)for(int i=0;i<up.Length;i++){
            if(up.Length==2 && i==1)break;
            var a=up[i].Body.Enemy;var b=up[(i+1)%up.Length].Body.Enemy;
            float length=V.Distance(a,b);
            for(float t=0;t<length;t+=.5f){
                float s=t/length,sag=5*4*s*(1-s);
                var p=a+(b-a)*s+new V(0,sag-13);
                Mark(p+new V(0,1),Canvas.Ink("4b2c18"),1);
                Mark(p,Canvas.Ink((int)(t/3)%2==0?"f3cc6a":"b98635"),1);
            }
        }
        if(near<.35f)return;
        Foretell(Omen.Spot(folk.Ring,MillFolk.RingCatch),Matter.Straw,(near-.35f)/.65f);
    }
}
