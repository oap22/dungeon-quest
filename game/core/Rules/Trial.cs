using System;
using System.Numerics;

internal abstract class Trial(Visit visit)
{
    protected readonly Visit World=visit;
    protected readonly Encounter Battle=visit.Hero.Fight;
    protected readonly string Species=visit.Chamber.Enemy;
    internal readonly int Rank=visit.Rank;
    readonly float weight=visit.MajorFight?Visit.BlowCost(visit.Rank):1;
    internal virtual string Prompt=>"";
    internal virtual bool Sealed=>false;
    /// <summary>A puzzle, or a foe who still only talks. The traveller may leave.</summary>
    internal virtual bool Peaceful=>false;
    /// <summary>The king's needle came out of the wall.</summary>
    internal virtual void Hears(){}
    /// <summary>They stand aside. Every door and every find in the room is free, and nobody has won.</summary>
    internal virtual bool Yields=>false;
    /// <summary>The trial draws the furniture itself, sorted among its creatures.</summary>
    internal virtual bool SortsFurniture=>false;
    internal virtual bool Allows(Visit.Hall next)=>true;
    internal virtual bool SignatureAllowed(Foe foe)=>foe.Enemy.X>=0 && Species!=World.Chamber.Guardian;
    /// <summary>A shield or the dark protects this foe from everything but a lunge.</summary>
    internal virtual bool LungeOnly(Foe foe)=>false;
    /// <summary>Ordinary foes can be thrown, pulled and sent away. Guardians can't.</summary>
    internal virtual bool Movable(Foe foe)=>false;
    internal virtual bool Floats(Foe foe)=>false;
    internal virtual bool Armoured(Foe foe)=>LungeOnly(foe);
    internal virtual string Kind(Foe foe)=>Species;
    internal virtual void Collected(){}
    // For the practice room.
    /// <summary>The foes are a group, and fewer of them still make a fight.</summary>
    internal virtual bool Crowd=>false;
    /// <summary>The weapon that this fight cannot do without.</summary>
    internal virtual string Needs=>"sword";
    /// <summary>Moments at which the fight can start, for a foe that leads the room.</summary>
    internal virtual string[] Parts=>PracticeRoom.Thirds;
    /// <summary>Starts at one of the Parts. The first is 0.</summary>
    internal virtual void SkipTo(int part){foreach(var foe in Battle.Foes)foe.Life*=1-part/3f;}
    /// <summary>Skips what is said before the fight.</summary>
    internal virtual void Begin(){}
    /// <summary>The traveller has fallen. A shot can do that after the last tick of the trial.</summary>
    internal virtual void Defeated(){}
    internal virtual bool Use()=>false;
    internal abstract void Start(bool cleared);
    internal abstract void Tick(StreetRun hero,Inventory gear,float dt);
    /// <summary>A swing is landing now. A guardian falls only to a swing, so its last scene always plays.</summary>
    protected bool Swinging {get;private set;}
    protected static Vector2 Unit(Vector2 delta)=>delta.LengthSquared()<.01f?Vector2.UnitY:Vector2.Normalize(delta);
    /// <summary>A damage of 1 is a big blow. A major boss makes every blow of the fight heavier.</summary>
    /// <param name="grab">A hand that closes. The rapier cannot turn it aside.</param>
    protected void Hit(Vector2 source,float damage=1,bool grab=false)=>Battle.ResolveHit(World.Hero,World.Gear,
        Unit(source-World.Hero.Feet),Encounter.AttackKind.Melee,damage*weight,grab);
    protected void Shoot(Vector2 source,Vector2 target)
    {
        if(Battle.Shot==null)Battle.Shot=new Bolt{Position=source,Direction=Unit(target-source)};
    }
    /// <param name="scale">1 is the full damage of the weapon in hand.</param>
    protected bool Strike(Foe foe,float scale=1,float push=0)
    {
        var d=foe.Enemy-World.Hero.Feet;
        if(foe.Life<=0 || foe.HitThisSwing || !World.Hero.Hits(d,World.Gear))return false;
        foe.HitThisSwing=true;
        string weapon=World.Gear.Item(20);
        bool thrown=weapon=="axe" && Movable(foe);
        Swinging=true;
        Battle.Damage(foe,Unit(d),Battle.Blow(World.Hero,weapon,foe)*scale,thrown?0:push,false);
        Battle.Landed(foe,World.Hero,weapon,Unit(d),thrown);
        Swinging=false;
        return true;
    }
}
