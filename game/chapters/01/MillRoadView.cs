using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    static readonly Color warm=Canvas.Ink("f08a35"),bright=Canvas.Ink("ffe08a"),earth=Canvas.Ink("120d16");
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
    static readonly uint warmBits=Canvas.Bits(warm),brightBits=Canvas.Bits(bright);
    void Mark(V p,uint ink,float strength)=>frame.Tint((int)MathF.Round(p.X)-cx,(int)MathF.Round(p.Y)-cy,ink,Canvas.Weight(strength));
    void Mark(V p,Color ink,float strength)=>frame.Tint((int)MathF.Round(p.X)-cx,(int)MathF.Round(p.Y)-cy,ink,strength);

    // The wheat colour fills the ground that the scythe will cross. The gap at the feet stays clear.
    void Cut(Reaper one)
    {
        if(!one.Warning && !one.Striking)return;
        float head=MathF.Atan2(one.Aim.Y,one.Aim.X),blade=MillFolk.Blade(one);
        bool set=one.Ready>=.5f || one.Striking;
        scythe??=Sweep();
        foreach(var (i,j,angle,edge) in scythe){
            float turn=MathF.IEEERemainder(angle-head,MathF.Tau)*one.Side;
            if(Math.Abs(turn)>MillFolk.ScytheHalf)continue;
            var p=one.Body.Enemy+new V(i,j);
            if(one.Striking){
                float behind=blade-turn;
                if(behind is >=0 and <.9f)Mark(p,brightBits,.75f*(1-behind/.9f));
                else if(edge)Mark(p,warmBits,.5f);
                continue;
            }
            // It fills from the side where the blade starts.
            bool filled=(turn+MillFolk.ScytheHalf)/(2*MillFolk.ScytheHalf)<one.Ready;
            if(edge)Mark(p,set?brightBits:warmBits,set?.95f:.7f);
            else if(filled)Mark(p,warmBits,(i+j&1)==0?.5f:.2f);
        }
    }
    // Every place the scythe can reach, with its angle from the feet.
    static (int X,int Y,float Angle,bool Edge)[] scythe;
    static (int,int,float,bool)[] Sweep()
    {
        var all=new System.Collections.Generic.List<(int,int,float,bool)>();
        for(int j=-(int)MillFolk.ScytheFar;j<=MillFolk.ScytheFar;j++)for(int i=-(int)MillFolk.ScytheFar;i<=MillFolk.ScytheFar;i++){
            float far=MathF.Sqrt(i*i+j*j);
            if(far<MillFolk.ScytheNear || far>MillFolk.ScytheFar)continue;
            all.Add((i,j,MathF.Atan2(j,i),far<MillFolk.ScytheNear+1.5f || far>MillFolk.ScytheFar-1.5f));
        }
        return all.ToArray();
    }

    // The furrow opens along the line of the charge. Behind the horse, the earth stays turned.
    void Trench(Reaper one)
    {
        if(one.Body.Attack<=0)return;
        var side=new V(-one.Aim.Y,one.Aim.X);
        float length=MillFolk.ChargeSpeed*one.Blow.Strike;
        float shown=one.Warning?length*Math.Min(1,one.Ready*1.6f):V.Distance(one.From,one.Body.Enemy);
        for(float i=one.Warning?16:0;i<shown;i++){
            var p=one.From+one.Aim*i;
            if(Visit.RiverBounds(p)!=p)break;
            float jag=((int)(i/7)%2==0?1:-1)*(3-Math.Abs(i%7-3))*.9f;
            if(!one.Warning){
                for(int k=-4;k<=4;k++)Mark(p+side*(k+jag*.4f),earth,.62f-.08f*Math.Abs(k));
                if((int)i%6==0){Mark(p+side*7,Canvas.Ink("8a5a35"),.9f);Mark(p-side*7,Canvas.Ink("6b4229"),.9f);}
                continue;
            }
            for(int k=-2;k<=2;k++)Mark(p+side*(jag+k),earth,.7f);
            Mark(p+side*jag,one.Ready>.75f && (int)(clock*16)%2==0?bright:warm,1);
            foreach(int d in new[]{-1,1})if((int)i%8<4)Mark(p+side*d*MillFolk.ChargeWidth,one.Ready>=.5f?bright:warm,.6f);
        }
    }

    // A long shadow shows where the arm will fall. Then the arm lies there, and the neighbour cannot move.
    void Arm(Reaper one)
    {
        if(one.Body.Attack<=0)return;
        var side=new V(-one.Aim.Y,one.Aim.X);
        float reach=MillFolk.LongArm;
        if(one.Warning){
            bool set=one.Ready>=.6f;
            float shown=reach*Math.Min(1,one.Ready*1.7f);
            for(float i=12;i<shown;i++){
                var p=one.Body.Enemy+one.Aim*i;
                for(int k=-6;k<=6;k++)if(((int)i+k&1)==0)Mark(p+side*k,earth,.55f);
                foreach(int d in new[]{-1,1})if((int)i%7<4)Mark(p+side*d*MillFolk.ArmWidth*.8f,set?bright:warm,set?.85f:.55f);
            }
            return;
        }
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
                Mark(p+side*k,Canvas.Bits(Math.Abs(k)==thick?"2a1a24":(int)i%28<3?"947c78":k<-1?"ead9c0":k<2?"c9b3a0":"947c78"),1);
        }
        if(back<1)return;
        for(int f=-2;f<=2;f++)for(float i=0;i<13-Math.Abs(f)*2;i+=.5f){
            var p=hand+one.Aim*i+side*(f*3.2f+f*i*.16f);
            Mark(p-side,Canvas.Ink("2a1a24"),1);Mark(p+side*1.5f,Canvas.Ink("2a1a24"),1);
            Mark(p,Canvas.Ink("ead9c0"),1);Mark(p+side*.7f,Canvas.Ink("c9b3a0"),1);
        }
    }

    // Plaited straw between the hands, and a mark on the ground that shrinks with the ring.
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
        for(int i=0;i<120;i++){
            if(i%4==0)continue;
            float a=i*MathF.Tau/120;
            Mark(visit.Feet+new V(MathF.Cos(a),MathF.Sin(a)*.8f)*22,near>.8f && (int)(clock*14)%2==0?bright:warm,.75f);
        }
    }
}
