using System;
using System.Numerics;

public sealed class MillRoute
{
    internal record State(int Room,int X,int Y,int Weight,int Drain,bool Map);
    internal State Capture()=>new(Room,X,Y,Weight,Drain,Map);
    internal void Restore(State s)
    {
        if(s==null || s.Room is <-1 or >6 || s.X is <24 or >448 || s.Y is <78 or >260 ||
            s.Weight is <111 or >180 || s.Drain is <0 or >LiftTicks || s.Weight!=111 && s.Drain!=0 ||
            s.Map && s.Drain!=LiftTicks || s.Room>=2 && !s.Map)
            throw new System.IO.InvalidDataException("Invalid mill save");
        if(!OnFloor(s.Room,s.X,s.Y,s.Drain==LiftTicks))
            throw new System.IO.InvalidDataException("Mill position outside room");
        (Room,X,Y)=(s.Room,s.X,s.Y);
        if(Room==1 && OnPedestal(X,Y))Y=PedestalFront;
        (Weight,Drain,Map)=(s.Weight,s.Drain,s.Map);
    }
    public bool Leaving { get; private set; }
    public void ReturnToRoad(){Leaving=false;(Room,X,Y)=(-1,297,227);}
    public int Frame { get; private set; }
    public string Facing { get; private set; }="n";
    public bool Moving { get; private set; }
    public double Distance { get; private set; }
    double time, remainder;
    public event Action<Vector2, string, double, double, int> Footstep;
    public event Action ChangedRoom;
    public void Update(float dt,Vector2 stick,float pace=1)
    {
        time+=dt;
        if(stick.LengthSquared()<.06f)stick=Vector2.Zero;
        // Give an established direction a small margin at the edge of a diagonal.
        float thresholdX=!Moving ? .414f : Facing is "n" or "s" ? .48f : .34f;
        float thresholdY=!Moving ? .414f : Facing is "e" or "w" ? .48f : .34f;
        int x=Math.Abs(stick.X)>thresholdX*Math.Abs(stick.Y)?Math.Sign(stick.X):0;
        int y=Math.Abs(stick.Y)>thresholdY*Math.Abs(stick.X)?Math.Sign(stick.Y):0;
        bool pushing=y<0 && AtBar;
        while(Frame<(int)(time*24)){
            Tick();PushTick(pushing);Frame++;
        }
        if(pushing || PushPose>=Settle){Facing="n";Moving=false;return;}
        if(x==0 && y==0){Moving=false;remainder=0;return;}
        Facing=(y<0?"n":y>0?"s":"")+(x<0?"w":x>0?"e":"");
        double stride=x*y==0?1:Math.Sqrt(2);
        remainder+=StreetRun.Speed*pace*dt;
        // A render frame can be shorter than one pixel of travel. Keep
        // the previous gait until collision or a real step resolves it.
        if(remainder<stride)return;
        Moving=false;
        while(remainder>=stride){
            remainder-=stride;
            var before=(X,Y);

            if(x!=0)Step(x,0);
            if(y!=0 && !ChangingRoom)Step(0,y);
            if(ChangingRoom){Moving=false;return;}
            if(before==(X,Y))continue;
            double travel=Math.Sqrt((X-before.X)*(X-before.X)+(Y-before.Y)*(Y-before.Y));
            if(Room==0)Footstep?.Invoke(new(X,Y),Facing,Distance,Distance+travel,Frame);
            Distance+=travel;
            Moving=true;
        }
    }
    public int Room { get; private set; } = -1;
    public int X { get; private set; } = 297;
    public int Y { get; private set; } = 227;
    public int Weight { get; private set; } = 180;
    public int Drain { get; private set; }
    public bool Map { get; private set; }

    public const int LiftTicks = 72;
    public bool Docked => Drain == LiftTicks;

    public int PushPose { get; private set; } = -1;
    public bool AtBar => Room==1 && X==130 && Y==Weight+38 && Weight>111;

    public const int Settle = 56;
    // Six grip ticks, 24 under load, then a brief surge and catch.
    // Regripping a partly moved sled skips the initial breakaway.
    public void PushTick(bool held)
    {
        if (PushPose>=Settle)
        {
            PushPose=PushPose==Settle+3 ? -1 : PushPose+1;
            return;
        }
        if (!held || !AtBar) { PushPose=-1; return; }
        if (PushPose<5 || (Weight==180 && PushPose<29)) { PushPose++; return; }
        int step=1;
        if (PushPose>=29 && PushPose<35)
        {
            PushPose++;
            step=PushPose switch { 30 or 32=>2, 31=>3, 34=>0, _=>1 };
        }
        else PushPose=36+(181-Weight)%20;
        Weight-=step;
        Y-=step;
        if (Weight==111) PushPose=Settle;
    }

    public void Tick()
    {
        if (Weight == 111 && !Docked) Drain++;
    }

    (int Room,int X,int Y)? pending;
    internal bool ChangingRoom=>pending.HasValue;
    void Enter(int room,int x,int y)=>pending=(room,x,y);
    internal void Arrive(){
        (Room,X,Y)=pending.Value;
        pending=null;
        remainder=Distance=0;
        ChangedRoom?.Invoke();
    }

    // Cellar art occupies x=345..390, y=125..157. Allow for boot width.
    const int PedestalLeft=338, PedestalRight=397, PedestalBack=120, PedestalFront=163;
    static bool OnPedestal(int x,int y)=>x>PedestalLeft && x<PedestalRight &&
        y>PedestalBack && y<PedestalFront;

    internal static bool OnFloor(int room,int x,int y,bool docked) => room switch {
        -1 => x>=250 && x<=383 && y<=260 && (y>=176 || y>168 && Math.Abs(x-286)<17),
        0 => x>=152 && (x<=328 || x<=380 && y>=204 && y<=227) && y>=78 && y<=237,
        1 => y>=88 && y<=237 && x>=50 && x<=425 && !(x<95 && y<122 || x>390 && y>183)
            && (x<=171 || x>=308 || docked && y>=137 && y<=173),
        2 or 3 or 4 or 5 or 6 => Encounter.Inside(new(x,y))==new Vector2(x,y),
        _ => false
    };

    internal void TrackFight(Vector2 feet,Vector2 input,bool cleared)
    {
        X=(int)MathF.Round(feet.X);
        Y=(int)MathF.Round(feet.Y);
        if(Room==6){
            if(X<=36 && Math.Abs(Y-151)<28 && input.X<-.3f)Enter(1,403,151);
            return;
        }
        if(!cleared && Room is 3 or 5)return;
        if(Math.Abs(X-240)>=23)return;
        if(Y<=85 && input.Y<-.3f && (cleared || Room==2) && Room<5)Enter(Room+1,240,208);
        if(Y>=221 && input.Y>.3f){
            if(Room>=3)Enter(Room-1,240,99);
            else Enter(1,358,106);
        }
    }

    internal void Lift()=>Enter(-1,286,198);
    internal void Respawn()=>Enter(0,240,220);

    public void Step(int dx, int dy)
    {
        int x = X + dx, y = Y + dy;
        if (Room == -1)
        {
            if(y>260){Leaving=true;return;}
            if (y <= 168 && Math.Abs(x-286)<17) { Enter(0,240,220); return; }
        }
        else if (Room == 0)
        {
            if (Math.Abs(x-240)<18)
            {
                if (y<=78) { Enter(1,111,220); return; }
                if (y>=237) { Enter(-1,286,184); return; }
            }
        }
        else if(Room>=2)return; // Encounter owns movement and exits.
        else
        {
            if(x>425 && Map && Math.Abs(y-151)<25){Enter(6,60,151);return;}
            if(y<88 && Map && Math.Abs(x-358)<20){Enter(2,240,208);return;}
            if (y>=237 && Math.Abs(x-111)<18) { Enter(0,240,94); return; }
            if(!OnFloor(Room,x,y,Docked))return;
            if (Math.Abs(x-130)<28 && y>Weight-16 && y<Weight+38)
            {
                if (Math.Abs(x-130)>19 || dy>=0 || Y<=Weight || Weight==111) return;
                // Slide along the bar to centre both hands before taking the load.
                X+=Math.Sign(130-X);
                return;
            }

            // Collect from any edge. The plinth stays solid after pickup.
            if(!Map && Docked && x>=PedestalLeft && x<=PedestalRight &&
               y>=PedestalBack && y<=PedestalFront){
                Map=true;
            }
            if(OnPedestal(x,y))return;
        }
        if(!OnFloor(Room,x,y,Docked))return;
        X=x;
        Y=y;
    }
}
