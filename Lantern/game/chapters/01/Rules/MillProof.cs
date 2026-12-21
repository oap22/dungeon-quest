using System;
using System.Linq;
using System.Numerics;

// A controller for isolated verification. Only submits ordinary player actions.
internal static class MillProof
{
    internal static void Fight(Visit visit)
    {
        int room=visit.Mill.Room;
        var hero=visit.Hero;
        for(int i=0;i<7200;i++){
            if(visit.Transitioning || visit.Mill.Room!=room)break;
            var battle=hero.Fight;
            if(battle.Cleared)return;
            var target=battle.Foes.Where(f=>f.Life>0).MinBy(f=>Vector2.DistanceSquared(hero.Feet,f.Enemy));
            var delta=target.Enemy-hero.Feet;
            var aim=delta.LengthSquared()>0?Vector2.Normalize(delta):Vector2.UnitX;
            bool danger=!battle.Gallery && battle.Foes.Any(f=>f.Life>0 && f.Attack>Encounter.Recovery &&
                f.Attack<Encounter.Recovery+.29f && Vector2.Distance(f.Enemy,hero.Feet)<50);
            bool block=battle.Shot is {Reflected:false} b && Vector2.Distance(b.Position,hero.Feet)<42;
            if(block)aim=-battle.Shot.Direction;
            var move=danger?-aim:delta.Length()>30?aim:Vector2.Zero;
            bool swing=!danger && !block && delta.Length()<39 && hero.SwingTime==0;
            visit.Step(1f/60,move,false,0,swing,true,aim);
        }
        throw new Exception($"Area {visit.Map} room {room} combat failed at {hero.Feet}, hp {hero.Hearts}, deaths {visit.Progress.Deaths}, foes {string.Join(",",hero.Fight.Foes.Select(f=>f.Life))}");
    }
}
