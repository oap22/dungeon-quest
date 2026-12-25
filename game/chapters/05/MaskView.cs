using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void FifthGround(Fiend one,Horde horde)
    {
        if(one is MaskSewer sewer){
            if(sewer.Patient!=null && sewer.Sewn>0){
                var at=sewer.Patient.Body.Enemy-new V(0,30);
                // The thread goes from the needle to the mask, stitch by stitch.
                for(int i=0;i<24*sewer.Sewn;i++){float a=i*.7f;Ink(at+new V(MathF.Cos(a)*10,MathF.Sin(a)*11),Canvas.Ink("e8d088"),1);}
            }
            if(sewer.Striking || sewer.Warning)for(float i=10;i<sewer.Cover.Far*(sewer.Striking?1:sewer.Ready);i++)
                Ink(sewer.Body.Enemy-new V(0,14)+sewer.Aim*i+new V(0,MathF.Sin(i*.12f+clock*9)*2+14*i/sewer.Cover.Far),Canvas.Ink("e8d088"),.9f);
        }
        if(one is BehindPaper wall && (wall.Striking || wall.Open))LongArm(wall,false);
    }
    /// <summary>One long arm, with more joints than an arm should have. It comes out of the tear and then keeps to the line of the blow.</summary>
    /// <param name="front">Only the part that passes in front of the Horror.</param>
    void LongArm(BehindPaper wall,bool front)
    {
        var way=wall.Aim;
        var side=new V(-way.Y,way.X);
        var (mx,my)=Bestiary.TornMouth(LongPose(wall));
        // From the foot of the Horror to the tear.
        var tear=new V(mx*(way.X>=0?1:-1),my+10);
        float far=V.Distance(wall.Home,wall.Body.Enemy),bend=Math.Min(34,far),lit=side.X*.62f+side.Y*.78f;
        V At(float i)
        {
            float t=i<bend?1-i/bend:0;
            return wall.Home+way*i*(1-t*t)+side*MathF.Sin(i*.09f)*5*(1-t)+tear*t*t-new V(0,4);
        }
        float end=front?Math.Min(far,way.Y<-.3f?80:bend):far;
        for(int pass=0;pass<2;pass++)for(float i=0;i<end;i+=.5f){
            // Every bone is thick at its two ends.
            float bone=i%26;
            int r=bone<4.5f?4:bone is <7 or >23?3:2;
            var p=At(i);
            if(pass==0){for(int k=-r-1;k<=r+1;k++)Ink(p+side*k,longArmEdge,1);continue;}
            for(int k=-r;k<=r;k++){
                float v=-k*lit/r;
                Ink(p+side*k,longArm[v>.55f?3:v>-.2f?2:v>-.75f?1:0],1);
            }
            if(bone is >1 and <3 && lit!=0)Ink(p-side*MathF.Sign(lit)*2,longArm[4],1);
        }
    }
    static readonly Godot.Color longArmEdge=Canvas.Ink("3a2a40");
    static readonly Godot.Color[] longArm={Canvas.Ink("6a5878"),Canvas.Ink("9c88a8"),Canvas.Ink("cbb8d4"),Canvas.Ink("ece0f0"),Canvas.Ink("ffffff")};
    Pose LongPose(BehindPaper wall)
    {
        var pose=HordePose(wall);
        return wall.Striking || wall.Open?pose with {Rank=Bestiary.Reaches}:pose;
    }
    partial void FifthBody(Fiend one,Horde horde,ref bool drawn)
    {
        if(one is HalfForgotten && visit.Hero.Shows(one.Body.Enemy)){
            // The light remembers their colors.
            drawn=true;
            frame.Glow((int)one.Body.Enemy.X-cx,(int)one.Body.Enemy.Y-cy-20,34,34,Canvas.Ink("ffe178"),.35f*DawnLeft);
            Beast(one.Art.Replace("Unwritten","Written"),one.Body,HordePose(one),one.Aim.X>=0?1:-1,one.Lift);
            return;
        }
        if(one is Butler && one.Still && one.Body.Attack<=0){
            // While he listens he breathes, and the tails of his coat move.
            drawn=true;
            Beast(one.Art,one.Body,new(Bestiary.RestFrame(clock),one.Rank),one.Aim.X>=0?1:-1,one.Lift);
            return;
        }
        if(one is MaskedGuard or HalfForgotten){
            // The body follows the way of its blow, and it takes a moment to stand up again.
            var pose=HordePose(one);
            if(one.Open && pose.Hit<=0 && one.Body.Attack>one.Blow.After*.3f)pose=new(Bestiary.Recovers);
            if(pose.Hit>0)pose=pose with {Rank=one.Aim.Y>.6f?Bestiary.StrikesDown:one.Aim.Y<-.6f?Bestiary.StrikesUp:0};
            drawn=true;
            Beast(one.Art,one.Body,pose,one.Aim.X>=0?1:-1,one.Lift);
            return;
        }
        if(one is not BehindPaper wall)return;
        drawn=true;
        int side=wall.Aim.X>=0?1:-1;
        // The paper stretches where it pushes.
        Pedestal("Horror",LongPose(wall),side,(int)wall.Home.X-cx,(int)wall.Home.Y-cy+6);
        if(wall.Striking || wall.Open)LongArm(wall,true);
        if(!wall.Bare)return;
        int x=(int)wall.Body.Enemy.X-cx,y=(int)wall.Body.Enemy.Y-cy-4;
        string skin=wall.Body.Flash>.09f?"ffffff":"ece0f0";
        frame.Contact(x,y+5,9,3,.5f);
        bool hurt=wall.Body.Flash>.09f;
        string low=hurt?"ffffff":"9c88a8";
        var tips=new (int X,int Y)[5];
        for(int i=0;i<5;i++){
            // The middle finger is the longest.
            float a=MathF.Atan2(wall.Aim.Y,wall.Aim.X)+(i-2)*.42f,l=13-Math.Abs(i-2);
            tips[i]=(x+(int)(l*MathF.Cos(a)),y+(int)(l*MathF.Sin(a)));
        }
        foreach(var (u,v) in tips)Stroke(x,y,u,v,4,"3a2a40");
        Oval(x,y,7,6,"3a2a40");
        foreach(var (u,v) in tips){
            Stroke(x,y,u,v,2,low);Stroke(x-1,y-1,u-1,v-1,1,skin);
            Box((x+u*2)/3-1,(y+v*2)/3-1,1,1,"ffffff");
        }
        Oval(x,y,6,5,low);Oval(x-1,y-1,5,4,hurt?skin:"cbb8d4");Oval(x-2,y-2,3,2,skin);
        if(!hurt){Box(x,y+2,3,1,"6a5878");Box(x+2,y+1,2,1,"6a5878");}
        if(wall.Body.Life<wall.MaxLife){Box(x-13,y-20,26,4,"201420");Box(x-12,y-19,(int)(24*wall.Body.Life/wall.MaxLife),2,"d85a5a");}
    }
    /// <summary>A guard without its mask sits down and waits. Nobody is in there.</summary>
    partial void FifthRest(Fiend one)
    {
        if(one is not MaskedGuard guard)return;
        var kind=Bestiary.All["King's Guard"];
        int x=(int)one.Body.Enemy.X-cx,y=(int)one.Body.Enemy.Y-cy,sunk=(int)(15*Math.Clamp((guard.Sits-MaskedGuard.TouchSeconds)*3,0,1));
        if(!one.Body.Sat)sunk=15;
        frame.Contact(x,y,15,5,.5f);
        frame.BlendRect(Model("King's Guard",new(0,1),one.Aim.X>=0?1:-1).Body,new(0,0,kind.Width,kind.Foot-sunk),new(x-kind.Width/2,y-kind.Foot+sunk));
        if(sunk<15){
            // Both hands go up to the place where the mask was.
            float up=Math.Clamp(guard.Sits*3,0,1);
            foreach(int way in new[]{-1,1}){
                int hx=x+way*(int)(11-7*up),hy=y-22-(int)(17*up);
                Stroke(x+way*9,y-26,hx,hy,4,"150e28");Stroke(x+way*9,y-26,hx,hy,2,"533a86");Oval(hx,hy,3,3,"150e28");Oval(hx,hy,2,2,"dcd2c2");
            }
        }
        if(one.Body.Sat && sunk>7){Stroke(x-24,y+7,x-3,y+9,3,"140f1e");Stroke(x-24,y+7,x-3,y+9,1,"d6e6e2");Box(x-8,y+6,2,6,"e0a451");}
        if(guard.Broken){
            foreach(var (a,b,w) in new[]{(8,6,4),(15,3,5),(20,8,3),(13,9,3)}){Box(x+a-1,y+b-1,w+2,4,"5a4a55");Box(x+a,y+b-1,w,2,"f6f0e0");}
            return;
        }
        // The mask lies in front of it.
        Oval(x+14,y+5,5,3,"7a6a70");Oval(x+14,y+4,5,3,"f6f0e0");Box(x+11,y+3,2,1,"120b1c");Box(x+16,y+3,2,1,"120b1c");
    }
    /// <summary>With a mask on, you see through two holes.</summary>
    partial void FifthVeil(Fiend one)
    {
        if(one is not MaskSewer {Mask:>0} sewer)return;
        float strength=.93f*Math.Min(1,Math.Min(sewer.Mask*2,(MaskSewer.Wears-sewer.Mask)*4));
        int x=(int)visit.Feet.X-cx,y=(int)visit.Feet.Y-cy-22;
        var dark=Canvas.Ink("0b0710");
        for(int j=View.Top;j<View.Bottom;j++)for(int i=View.Left;i<View.Right;i++){
            float a=(i-x+58)/62f,b=(i-x-58)/62f,v=(j-y)/70f;
            float open=Math.Min(a*a+v*v,b*b+v*v);
            if(open>1)frame.Tint(i,j,dark,strength*Math.Min(1,(open-1)*4));
        }
    }
}
