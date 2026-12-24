using System;
using System.Linq;
using System.Numerics;

// A controller for isolated verification. Only submits ordinary player actions.
internal static class MillProof
{
    internal static void Stag(Visit visit,Action<string> capture=null)
    {
        var hero=visit.Hero;
        var shrine=visit.Shrine;
        Vector2 side=default;
        var seen=new System.Collections.Generic.HashSet<Sanctuary.Move>();
        int lines=0;
        for(int i=0;i<9000 && !visit.Transitioning;i++){
            var phase=shrine.Phase;
            if(seen.Add(phase))capture?.Invoke("stag-"+phase);
            if(shrine.Ending && visit.CanSave)throw new Exception("Save during farewell");
            if(phase==Sanctuary.Move.Farewell){
                string speaker=lines==1?"Traveller":"Aldren";
                if(visit.Speaker!=speaker || visit.Line=="" || lines>=3)throw new Exception($"Farewell dialogue {lines}: {visit.Speaker} / {visit.Line} ({visit.Map})");
                capture?.Invoke("farewell-"+lines);
                lines++;
                visit.Step(1f/60,Vector2.Zero,true);
                continue;
            }
            if(phase==Sanctuary.Move.Quiet){
                if(lines!=3 || !seen.Contains(Sanctuary.Move.Release))throw new Exception("Skipped farewell");
                return;
            }
            if(phase==Sanctuary.Move.Bow && shrine.Time is >1.49f and <=1.507f)capture?.Invoke("kneel");
            if(phase==Sanctuary.Move.Release && shrine.Time is >2.39f and <=2.407f)capture?.Invoke("spring-dissolve");
            if(phase==Sanctuary.Move.Release && shrine.Time is >1.59f and <=1.607f)capture?.Invoke("spring-light");
            if(phase==Sanctuary.Move.Thorns && shrine.Time is >.89f and <=.907f)capture?.Invoke("root-spikes");
            if(shrine.Dust is >.49f and <=.507f)capture?.Invoke("shockwave");
            var d=shrine.Stag.Enemy-hero.Feet;
            var aim=d.Length()>0?Vector2.Normalize(d):Vector2.UnitY;
            bool block=hero.Fight.Shot is {Reflected:false} b && Vector2.Distance(b.Position,hero.Feet)<48;
            bool swing=shrine.Vulnerable && d.Length()<39 && hero.SwingTime==0 && !block;
            if(phase==Sanctuary.Move.Scrape && shrine.Time>.45f){
                side=new Vector2(-shrine.Direction.Y,shrine.Direction.X);
                if(Vector2.Dot(side,new Vector2(240,153)-hero.Feet)<0)side=-side;
            }
            var move=phase switch{
                Sanctuary.Move.Scrape when shrine.Time<.45f => side,
                Sanctuary.Move.Charge when Math.Abs(Vector2.Dot(d,side))<42 => side,
                Sanctuary.Move.Rear when d.Length()<72 => Vector2.Normalize(new Vector2(240,153)-hero.Feet),
                Sanctuary.Move.Ripple when Vector2.Distance(hero.Feet,shrine.Target)<43 =>
                    Vector2.Normalize(new Vector2(241,152)-hero.Feet),
                _ when shrine.Vulnerable && d.Length()>30 => aim,
                _ => Vector2.Zero
            };
            if(block)aim=-hero.Fight.Shot.Direction;
            if(hero.Feet.Y>215 && move.Y>0)move.Y=0;
            visit.Step(1f/60,move,false,0,swing,swing||block,aim);
        }
        throw new Exception($"Aldren failed {shrine.Phase} {shrine.Stag.Life} {shrine.Stag.Enemy} hero {hero.Feet} deaths {visit.Progress.Deaths}");
    }

    /// <summary>Whether a blow that is on its way could land on this spot.</summary>
    static bool Threatened(Visit visit,Vector2 spot)
    {
        if(visit.Folk is {} folk)foreach(var one in folk.Band){
            if(one.Body.Life<=0)continue;
            if(one.Kind=="Corn Doll"){
                if(folk.Joined && folk.RingSize<48 && Vector2.Distance(spot,folk.Ring)<34)return true;
                continue;
            }
            if(!one.Warning && !one.Striking || one.Warning && one.Ready<.45f)continue;
            var gap=spot-one.Body.Enemy;
            float far=gap.Length(),along=Vector2.Dot(gap,one.Aim),off=Math.Abs(gap.X*one.Aim.Y-gap.Y*one.Aim.X);
            if(one.Kind switch{
                "Strawman"=>far<MillFolk.ArmReach+5 && along>far*.45f,
                "Neighbour"=>along>-14 && along<MillFolk.LongArm+8 && off<MillFolk.ArmWidth+7,
                "Plough Horse"=>along>-20 && off<34,
                _=>far>MillFolk.ScytheNear-3 && far<MillFolk.ScytheFar+7
            })return true;
        }
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==4 && visit.Copy is {} copy && copy.Body.Life>0 && (copy.Warning || copy.Striking)){
            var gap=spot-copy.Body.Enemy;
            return gap.Length()<Mimic.Reach+5 && Vector2.Dot(gap,copy.Aim)>gap.Length()*.45f;
        }
        return false;
    }
    static Vector2 Escape(Visit visit,Vector2 aim)
    {
        var from=visit.Hero.Feet;
        for(int far=12;far<=72;far+=12)for(int i=0;i<16;i++){
            float a=MathF.Atan2(-aim.Y,-aim.X)+(i%2==0?1:-1)*((i+1)/2)*MathF.PI/8;
            var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
            var to=from+way*far;
            if(!Threatened(visit,to) && visit.Hero.CanStand(to) && visit.Hero.Fight.Clear(from+way*4,from))return way;
        }
        return -aim;
    }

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
            bool road=visit.Folk!=null || room==4 && visit.Map==Visit.Place.Mill;
            if(road && Threatened(visit,hero.Feet)){
                visit.Step(1f/60,Escape(visit,aim),false);
                continue;
            }
            bool danger=!road && !battle.Gallery && battle.Foes.Any(f=>f.Life>0 && f.Attack>Encounter.Recovery &&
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
