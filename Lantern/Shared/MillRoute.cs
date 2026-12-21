using System;

using System.Numerics;
public sealed class MillRoute
{
    internal record State(int Room,int X,int Y,int Weight,int Drain,bool Map);
    internal State Capture()=>new(Room,X,Y,Weight,Drain,Map);
    internal void Restore(State s)
    {
        if(s==null || s.Room is <-1 or >3 || s.X is <24 or >448 || s.Y is <78 or >260 ||
            s.Weight is <111 or >180 || s.Drain is <0 or >LiftTicks || s.Weight!=111 && s.Drain!=0 ||
            s.Map && s.Drain!=LiftTicks || s.Room>=2 && !s.Map)
            throw new System.IO.InvalidDataException("Invalid mill save");
        Enter(s.Room,s.X,s.Y);
        (Weight,Drain,Map)=(s.Weight,s.Drain,s.Map);
    }
    public bool Leaving { get; private set; }
    public void ReturnToRoad(){Leaving=false;Enter(-1,297,227);}
    public int Frame { get; private set; }
    public string Facing { get; private set; }="n";
    public bool Moving { get; private set; }
    public double Distance { get; private set; }
    double time, remainder;
    public event Action<Vector2, string, double, double, int> Footstep;
    public event Action ChangedRoom;
    public void Update(float dt,Vector2 stick)
    {
        time+=dt;
        if(stick.LengthSquared()<.06f)stick=Vector2.Zero;
        int x=Math.Abs(stick.X)>.38f*Math.Abs(stick.Y)?Math.Sign(stick.X):0;
        int y=Math.Abs(stick.Y)>.38f*Math.Abs(stick.X)?Math.Sign(stick.Y):0;
        Moving=false;
        bool pushing=y<0 && AtBar;
        while(Frame<(int)(time*24)){
            Tick();PushTick(pushing);Frame++;
        }
        if(pushing || PushPose>=Settle){Facing="n";return;}
        if(x==0 && y==0)return;
        Facing=(y<0?"n":y>0?"s":"")+(x<0?"w":x>0?"e":"");
        double stride=x*y==0?1:Math.Sqrt(2);
        remainder+=105*dt;
        while(remainder>=stride){
            remainder-=stride;
            var before=(X,Y);
            int room=Room;
            if(x!=0)Step(x,0);
            if(y!=0 && room==Room)Step(0,y);
            if(room!=Room){Distance=0;Moving=false;ChangedRoom?.Invoke();return;}
            if(before==(X,Y))continue;
            if(Room==0)Footstep?.Invoke(new(X,Y),Facing,Distance,Distance+stride,Frame);
            Distance+=stride;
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

    void Enter(int room, int x, int y) => (Room,X,Y) = (room,x,y);

    public void Step(int dx, int dy)
    {
        int x = X + dx, y = Y + dy;
        if (Room == -1)
        {
            if(y>260){Leaving=true;return;}
            if (y <= 168 && Math.Abs(x-286)<17) { Enter(0,240,220); return; }
            if (x<250 || x>383 || y>260 || y<176 && Math.Abs(x-286)>=17) return;
        }
        else if (Room == 0)
        {
            if (Math.Abs(x-240)<18)
            {
                if (y<=78) { Enter(1,111,220); return; }
                if (y>=237) { Enter(-1,286,184); return; }
            }
            bool besideSacks=x<=380 && y>=204 && y<=227;
            if (x<152 || (x>328 && !besideSacks) || y<78 || y>237) return;
        }
        else if(Room>=2)
        {
            if(Math.Abs(x-240)<23){
                if(y<83 && Room==2){Enter(3,240,208);return;}
                if(y>223){
                    if(Room==3)Enter(2,240,99);
                    else Enter(1,358,106);
                    return;
                }
            }
            if(Encounter.Inside(new(x,y))!=new Vector2(x,y))return;
        }
        else
        {
            if(y<88 && Map && Math.Abs(x-358)<20){Enter(2,240,208);return;}
            if (y>=237 && Math.Abs(x-111)<18) { Enter(0,240,94); return; }
            if (y<88 || y>237 || x<50 || x>425 || x<95 && y<122 || x>390 && y>183) return;
            if (x>171 && x<308 && (!Docked || y<137 || y>173)) return;
            if (Math.Abs(x-130)<28 && y>Weight-16 && y<Weight+38)
            {
                if (Math.Abs(x-130)>19 || dy>=0 || Y<=Weight || Weight==111) return;
                // Slide along the bar to centre both hands before taking the load.
                X+=Math.Sign(130-X);
                return;
            }
            if (Docked && Math.Abs(x-368)<25 && Math.Abs(y-152)<14) Map=true;
        }
        X=x;
        Y=y;
    }
}
