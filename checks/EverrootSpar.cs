using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>A practice opponent with habits, delays and mistakes. It moves with the same inputs as a player.</summary>
sealed class Sparring
{
    internal float React=.25f,Side=1,Habit=.8f,Shield=.5f,Greed=.3f,Slip=.05f,DrinkAt=2;
    readonly Random random;
    /// <summary>A stranger has habits that the profile has no word for, and that training never shows.</summary>
    readonly bool stranger;
    readonly bool fromCentre,fromWall,leaves;
    float lag,sway,greedy,leap,leapSide;
    bool shotSeen,guardNow,graspSeen,jumpSeen;
    int lane=-1;
    float safe;
    Vector2 dodge;
    internal Sparring(int seed,bool plain=false,bool stranger=false)
    {
        this.stranger=stranger;
        random=new(seed);
        if(plain)return;
        float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        React=R(.12f,.5f);Side=random.Next(2)*2-1;Habit=R(.5f,1);Shield=random.Next(3) switch {0=>0,1=>R(.2f,.8f),_=>1};
        Greed=R(0,.8f);Slip=R(0,.15f);DrinkAt=R(1.4f,3);
        if(!stranger)return;
        fromCentre=random.Next(2)==0;fromWall=random.Next(2)==0;leaves=random.Next(2)==0;
    }
    float Pick()=>random.NextDouble()<Habit?Side:-Side;
    // The side depends on the place: toward the middle of the room, or away from it.
    float Where(Vector2 feet,bool outward)=>random.NextDouble()<Habit?(feet.X>=240)==outward?1:-1:Pick();
    /// <summary>One frame.</summary>
    internal void Step(Visit v,RiverTrial t)
    {
        const float dt=1f/60;
        var battle=v.Hero.Fight;
        var tree=battle.Foes[0];
        var feet=v.Feet;
        // It always has a potion left, so a practice fight shows many attacks.
        if(v.Hero.Hearts<=DrinkAt)v.Hero.ChangeHealth(9);
        // The quiet ground is on screen from the start of a round. It takes a moment to read, and sometimes it is misread.
        if(lane!=t.Cycle){lane=t.Cycle;lag=React+(random.NextDouble()<Slip?.6f:0);}
        lag-=dt;
        if(lag<=0)safe=t.SafeX;
        if(safe==0)safe=t.SafeX;
        Vector2 goal=new(safe,112),aim=tree.Enemy-feet;
        bool strike=false,guard=false;
        if(battle.Shot is {Reflected:false} shot){
            if(!shotSeen){shotSeen=true;sway=React;guardNow=random.NextDouble()<Shield;
                var way=shot.Direction;
                dodge=new Vector2(-way.Y,way.X);
                if(dodge.X*(stranger?Where(feet,fromCentre):Pick())<0)dodge=-dodge;
            }
            sway-=dt;
        }else shotSeen=false;
        if(t.Grab>RiverTrial.GraspRise){
            if(!graspSeen){graspSeen=true;greedy=React+(random.NextDouble()<Greed?.35f:0);dodgeStep=stranger?Where(feet,fromWall):Pick();}
            greedy-=dt;
        }else graspSeen=false;
        // A rootling draws back before it jumps in a straight line.
        var root=battle.Foes[1];
        var from=feet-root.Enemy;
        var line=t.Aim(1);
        float across=line.X*from.Y-line.Y*from.X;
        bool jump=root.Life>0 && root.Attack>1.15f && from.Length()<115 && Vector2.Dot(from,line)>-10 && Math.Abs(across)<30;
        if(jump && !jumpSeen){
            leap=React+(random.NextDouble()<Slip+Greed*.3f?.4f:0);
            // Usually the near side of the line, sometimes the favourite side.
            // Some strangers always leave the line on the wrong side when the rootling comes from the west.
            leapSide=stranger?(leaves==(root.Enemy.X<240)?-1:1)*(across<0?-1:1):random.NextDouble()<Habit*.5f?(-line.Y*Side>0?1:-1):across<0?-1:1;
        }
        jumpSeen=jump;
        if(jump)leap-=dt;
        bool inside=Vector2.Distance(feet,t.Grasp)<RiverTrial.GraspReach+6;
        if(t.Clock<t.Warning+.03f){}
        else if(graspSeen && greedy<=0 && inside)goal=v.Ground(feet+new Vector2(dodgeStep*40,6));
        else if(jump && leap<=0)goal=v.Ground(feet+new Vector2(-line.Y,line.X)*30*leapSide);
        else if(shotSeen && sway<=0 && !battle.Shot.Reflected && Vector2.Dot(feet-battle.Shot.Position,battle.Shot.Direction)>0){
            if(guardNow){guard=true;aim=-battle.Shot.Direction;}
            else goal=v.Ground(feet+dodge*30);
        }else{
            var add=battle.Foes.Skip(1).Where(f=>f.Life>0).OrderBy(f=>Vector2.Distance(f.Enemy,feet)).FirstOrDefault();
            var foe=t.Opening>0 && (add==null || Vector2.Distance(add.Enemy,feet)>34)?tree:add;
            if(foe!=null){goal=foe.Enemy;strike=Vector2.Distance(goal,feet)<34;}
        }
        if(!strike && feet.Y<92 && Math.Abs(feet.X-240)<27 && ((goal.X-240)*(feet.X-240)<=0 || goal.Y>feet.Y+8))
            goal=feet+new Vector2(goal.X<240?-40:40,feet.Y<77?-4:12);
        var step=goal-feet;
        if(guard)v.Step(dt,default,false,guard:true,aim:aim);
        else if(strike && v.Hero.SwingTime<=0)v.Step(dt,step*.001f,false,attack:true,aim:step);
        else v.Step(dt,step.Length()>(strike?25:3)?Vector2.Normalize(step):default,false,aim:aim);
    }
    float dodgeStep;
}
