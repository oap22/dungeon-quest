using System;
using System.Numerics;

/// <summary>A practice player for the bosses of the hidden dungeons. The checks, the story proof and the look tool share it.</summary>
/// <param name="Reaction">Seconds before it sees a new mark.</param>
/// <param name="Careful">Strikes only while the boss is open.</param>
internal sealed class BoutPlayer(float Reaction=.22f,bool Careful=true)
{
    float seen,round,held;
    Vector2 stood;
    /// <summary>It uses its tools: a hook, a lantern.</summary>
    internal bool Handy {get;init;}=true;
    /// <summary>Press the action button in this step.</summary>
    internal bool Use {get;private set;}
    Vector2 goal;
    /// <summary>Where to walk, where to look and whether to strike.</summary>
    internal (Vector2 Move,Vector2 Aim,bool Attack) Play(Visit v,float dt)
    {
        var bout=(Bout)v.Challenge;
        var feet=v.Feet;
        var gap=bout.At-feet;
        Use=false;
        if(bout.Beaten)return default;
        if(bout.Threat(feet)){
            seen+=dt;
            if(seen<Reaction){stood=feet;held=0;return (default,gap,false);}
            // Keep one way out until it is spoiled.
            if(goal==default || bout.Threat(goal))goal=bout.Refuge(feet);
            var way=goal-feet;
            if(way.Length()<2)return (default,gap,false);
            way=Vector2.Normalize(way);
            // Something solid is in the way: a pillar, or the boss itself. Take the shortest way around it.
            held+=dt;
            if(held>.12f){if(Vector2.Distance(feet,stood)<5)round=.5f;held=0;stood=feet;}
            round-=dt;
            if(round>0 && bout.Escape(feet) is {} next)way=Vector2.Normalize(next-feet);
            return (way,gap,false);
        }
        seen=round=held=0;goal=default;
        if(Handy && bout.Handy is {} tool){
            Use=bout.Prompt!="";
            var step=Use?default:v.Steer(feet,tool);
            return (step!=default && bout.Threat(feet+step*8)?default:step,tool-feet,false);
        }
        float far=gap.Length(),range=WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).Range;
        bool strike=(bout.Open || !Careful) && bout.Hurtable;
        if(!strike && bout.Errand(feet) is {} job){
            var way=job-feet;
            var step=way.Length()>range*.6f?v.Steer(feet,job):default;
            return (step!=default && bout.Threat(feet+step*8)?default:step,way,way.Length()<range*.8f && v.Hero.SwingTime<=0);
        }
        if(strike){
            var step=far>range*.7f?v.Steer(feet,bout.At):default;
            return (step!=default && bout.Threat(feet+step*8)?default:step,gap,far<range*.86f && v.Hero.SwingTime<=0);
        }
        // Wait a few steps away, near the middle of the room.
        if(far<62)return (Vector2.Normalize(-gap/Math.Max(1,far)+(new Vector2(240,150)-feet)/120),gap,false);
        return (far>120?v.Steer(feet,bout.At):default,gap,false);
    }
}
