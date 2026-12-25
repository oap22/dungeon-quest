using System;
using System.Linq;
using System.Numerics;

// A controller for isolated verification. Only submits ordinary player actions.
internal static class MillProof
{
    /// <summary>Beats Aldren with ordinary steps and swings. Every danger is read from the warnings that the player sees.</summary>
    internal static void Aldren(Visit visit,Action<string> capture=null)
    {
        var hero=visit.Hero;
        var shrine=visit.Shrine;
        var seen=new System.Collections.Generic.HashSet<string>();
        void Once(string name){if(seen.Add(name))capture?.Invoke(name);}
        int lines=0;
        for(int i=0;i<60*240 && !visit.Transitioning;i++){
            var phase=shrine.Phase;
            string moment=phase+"-"+shrine.Part;
            if(shrine.Line is {Progress:>.6f} line)Once("aldren-"+(line.Open?"false-line":"line")+"-"+shrine.Part);
            else if(shrine.Dust is {Progress:>.6f})Once("aldren-sweep-warning-"+shrine.Part);
            else if(shrine.Shadow is {Progress:>.6f})Once("aldren-shadow");
            else if(phase is not (Sanctuary.Move.Reach or Sanctuary.Move.Sweep or Sanctuary.Move.Pull))Once("aldren-"+moment);
            if(shrine.Ending && visit.CanSave)throw new Exception("Save during farewell");
            if(phase==Sanctuary.Move.Farewell){
                if(visit.Speaker!="Aldren" || visit.Line=="" || lines>=Sanctuary.Lines)throw new Exception($"Farewell dialogue {lines}: {visit.Speaker} / {visit.Line} ({visit.Map})");
                capture?.Invoke("farewell-"+lines);
                lines++;
                visit.Step(1f/60,Vector2.Zero,true);
                continue;
            }
            if(phase==Sanctuary.Move.Quiet){
                if(lines!=Sanctuary.Lines || !seen.Contains("aldren-Release-3"))throw new Exception("Skipped farewell");
                return;
            }
            var (move,swing,aim)=Answer(shrine,hero);
            visit.Step(1f/60,move,false,0,swing,false,aim);
        }
        throw new Exception($"Aldren failed {shrine.Phase} part {shrine.Part} hero {hero.Feet} deaths {visit.Progress.Deaths}");
    }
    /// <summary>What a careful player does now. It uses only what is drawn.</summary>
    internal static (Vector2 Move,bool Swing,Vector2 Aim) Answer(Sanctuary shrine,StreetRun hero)
    {
        var feet=hero.Feet;
        if(shrine.Line is {} line){
            // A line with open fingers is a lie: wait.
            if(line.Open)return default;
            var along=Vector2.Normalize(line.To-line.From);
            var side=new Vector2(-along.Y,along.X);
            float off=Vector2.Dot(feet-line.From,side);
            if(line.Progress<.7f || Math.Abs(off)>line.HalfWidth+8)return default;
            float way=Math.Abs(off)>.5f?Math.Sign(off):Vector2.Dot(side,new Vector2(240,170)-feet)<0?-1:1;
            if(Math.Abs(off)<=.5f && Sanctuary.Floor(feet+side*way*24)!=feet+side*way*24)way=-way;
            return (side*way,false,default);
        }
        if(shrine.Dust is {} dust){
            float back=(feet.X-dust.X0)*dust.Way,on=(dust.X1-feet.X)*dust.Way;
            return back<-8 || on<-8?default:(Aside(feet,back<on?-dust.Way:dust.Way),false,default);
        }
        if(shrine.Shadow is {} shade){
            var away=feet-shade.Center;
            return new Vector2(away.X,away.Y/Sanctuary.Shade.Flat).Length()>shade.Radius+6?default:
                (Vector2.Normalize(new Vector2(240,170)-feet+(away.LengthSquared()>1?away:Vector2.UnitY)),false,default);
        }
        if(shrine.Ward is {} ward){
            // One quick blow is safe. Then leave the floor that the hand will wipe, and wait beside it.
            if(!ward.Covers(feet,8))return default;
            // Walk to the nearer edge that has floor behind it.
            bool Free(float x)=>x is >42 and <438;
            float west=Math.Min(ward.X0,ward.X1),east=Math.Max(ward.X0,ward.X1);
            if(ward.Progress>.15f)return (Aside(feet,!Free(east) || Free(west) && feet.X-west<east-feet.X?-1:1),false,default);
        }
        if(!shrine.Vulnerable)return Vector2.Distance(feet,new(240,178))>12 && shrine.Phase is Sanctuary.Move.Rest or Sanctuary.Move.Break or Sanctuary.Move.Crack
            ?(Vector2.Normalize(new Vector2(240,178)-feet),false,default):default;
        var target=hero.Fight.Foes.Where(f=>f.Life>0 && !f.Below).MinBy(f=>Vector2.DistanceSquared(f.Enemy,feet));
        if(target==null)return default;
        var d=target.Enemy-feet;
        var aim=d.Length()>0?Vector2.Normalize(d):Vector2.UnitY;
        // Without a shield the hero faces the way of the last step.
        var go=d.Length()>32 || !Encounter.InArc(d,hero.Facing,.8f)?aim:Vector2.Zero;
        // The other forearm is on the far side of the body: walk round the front.
        if(shrine.Phase==Sanctuary.Move.Hold && Math.Abs(d.X)>24)go=feet.Y<124?Vector2.UnitY:new(Math.Sign(d.X),0);
        // Walk round a pillar that stands between.
        for(int i=0;i<4;i++)if(!shrine.Fallen[i] && go!=Vector2.Zero){
            var post=Sanctuary.Pillars[i]-feet;
            if(post.Length()<24 && Vector2.Dot(post,go)>0){
                var round=Vector2.Normalize(new Vector2(-post.Y,post.X));
                go=Vector2.Dot(round,go)<0?-round:round;
            }
        }
        return (go,d.Length()<44 && hero.SwingTime==0,aim);
    }

    /// <summary>One step west or east. With a pillar in the way: past it, below or above.</summary>
    static Vector2 Aside(Vector2 feet,int way)
    {
        var step=new Vector2(way,0);
        foreach(var post in Sanctuary.Pillars)if(Math.Abs(post.Y-feet.Y)<20 && (post.X-feet.X)*way is >0 and <30)step.Y=feet.Y>=post.Y?1:-1;
        return Vector2.Normalize(step);
    }

    /// <summary>What a careful player does against Mudbell: strike a full throat, and leave marked ground.</summary>
    internal static (Vector2 Move,bool Swing,Vector2 Aim) Answer(BellToad toad,Visit visit,bool brave=true)
    {
        var hero=visit.Hero;
        var feet=hero.Feet;
        bool bell=brave && toad.State==BellToad.Do.Swell && toad.Part<.72f;
        if(!bell && toad.Threat(feet)){
            for(int far=8;far<=136;far+=8)for(int i=0;i<16;i++){
                float a=i*MathF.PI/8;
                var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
                var to=feet+way*far;
                if(Encounter.Inside(to)==to && !toad.Threat(to) && !toad.Covers(to) && hero.Fight.Clear(feet+way*4,feet) && hero.Fight.Clear(feet+way*far*.5f,feet))return (way,false,way);
            }
        }
        if(toad.State==BellToad.Do.Air)return default;
        var goal=toad.Near(feet);
        if(!bell)foreach(var foe in hero.Fight.Foes[1..])if(foe.Life>0 && Vector2.Distance(foe.Enemy,feet)<Vector2.Distance(goal,feet))goal=foe.Enemy;
        var d=goal-feet;
        var aim=Encounter.Unit(d);
        var next=feet+aim*6;
        bool walk=d.Length()>24 && (bell || !toad.Threat(next));
        // Walk around a small one that stands in the way.
        if(walk && !hero.Fight.Clear(feet+aim*3,feet))aim=new(-aim.Y,aim.X);
        return (walk?aim:default,d.Length()<38 && hero.SwingTime==0,Encounter.Unit(d));
    }

    /// <summary>Whether a blow that is on its way could land on this spot.</summary>
    static bool Threatened(Visit visit,Vector2 spot)
    {
        if(visit.Folk?.Threatens(spot)==true)return true;
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==4 && visit.Copy is {} copy && copy.Body.Life>0)return copy.Threatens(spot);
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
            if(room==2 && visit.Map==Visit.Place.Mill && visit.Toad is {} toad){
                var (step,hit,look)=Answer(toad,visit);
                visit.Step(1f/60,step,false,0,hit,true,look);
                continue;
            }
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
