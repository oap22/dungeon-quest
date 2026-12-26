using System;
using System.Numerics;

public sealed partial class StreetRun
{
    public Encounter Fight { get; private set; }
    public static StreetRun Dungeon() => new() { Fight = Encounter.Vault(), Feet = Encounter.Entrance };

    public static StreetRun Gallery() => new() { Fight = Encounter.ShootingGallery(), Feet = Encounter.Entrance };

    /// <summary>The blessings of the guardians. Practice fights have none.</summary>
    internal readonly Gifts Gifts;

    internal void EnterEncounter(Encounter encounter, Vector2 feet, int facing)
    {
        specialCharging=specialPending=false;
        SpecialTime=SpecialCooldown=SpecialCharge=0;
        Gifts.Begin();
        Fight = encounter;
        Feet = feet;
        held = Travel = 0;
        Rest(facing);
    }

    internal void ReceiveBlow(Vector2 push, bool blocked, float damage)
    {
        if (push == Vector2.Zero) { }
        else if (Fight.Original)
        {
            Feet = Fight.Constrain(Feet + Vector2.Normalize(push) * (blocked ? 10 : 18));
        }
        else
        {
            Fight.Push = push;
            Fight.PushTime = Encounter.PushSeconds;
        }
        ChangeHealth(-damage);
        if(damage>0){Radiance=0;Shaken=ShakeSeconds;}
        Say(Hearts == 0 ? "Defeated" : !blocked ? "Hit!" : damage > 0 ? "Glancing hit" : "Blocked!");
    }

    public Town Village { get; }
    public StreetRun(Town village = null)
    {
        Village = village;
        Gifts = new(this);
        if (village != null) Feet = new(322, 531);
    }
    // World pixels per second at the default speed slider setting.
    public const float Speed = 105f;
    public const float GuardSpeed = .55f;
    // Live input, like direction. A loaded save uses the current trigger position.
    public bool GuardHeld;
    // Room input sets this while the special button is down. Signatures with a
    // charge phase use it; tap signatures resolve immediately on Special().
    public bool SpecialHeld;
    public int Upgrade { get; internal set; }
    public float SpecialTime { get; private set; }
    public float SpecialCooldown { get; private set; }
    public float SpecialCharge { get; private set; }
    float riposteTime;
    public int SpecialFacing { get; private set; }
    public string SpecialKind { get; private set; } = "";
    bool specialPending;
    bool specialCharging;
    /// <summary>A charged signature is held and has not been released.</summary>
    public bool SpecialCharging => specialCharging;
    float weaponHeat;
    public int Radiance { get; private set; }

    // A slow count that always runs. The hammer listens for a beat, and the trident breathes like the tide.
    float pulse;
    internal const float BeatSeconds = 1, BeatWindow = .16f, BreathSeconds = 4;
    /// <summary>From 0 at one beat to 1 at the next.</summary>
    internal float Beat => pulse % BeatSeconds / BeatSeconds;
    /// <summary>The tide breathes out for four seconds, then in for four.</summary>
    internal static bool Exhales(float time) => time % (2 * BreathSeconds) < BreathSeconds;
    internal bool BreathOut => Exhales(pulse);
    /// <summary>Seconds until the breath turns.</summary>
    internal float BreathLeft => BreathSeconds - pulse % BreathSeconds;
    /// <summary>This swing began on the beat.</summary>
    internal bool OnBeat { get; private set; }
    internal bool HasLanded { get; private set; } = true;
    /// <summary>True once per swing, in the step in which the weapon arrives.</summary>
    internal bool Lands(string weapon)
    {
        if (HasLanded || SwingTime <= 0 || 23 * SwingProgress < (weapon is "axe" or "hammer" ? 10 : 8)) return false;
        return HasLanded = true;
    }
    /// <summary>Seconds without a step.</summary>
    internal float StillTime { get; private set; }
    /// <summary>What waiting did for the current swing of Corsair's Fang.</summary>
    internal float Patience { get; private set; } = 1;
    /// <summary>Kinds that have killed the traveller.</summary>
    internal System.Collections.Generic.HashSet<string> Grudges;
    float answerTime, tangled;
    internal bool Tangled => tangled > 0;
    internal void Tangle() => tangled = .5f;
    internal void OpenAnswer() => answerTime = 1.2f;
    internal float ConsumeAnswer() { float times = answerTime > 0 ? 2 : 1; answerTime = 0; return times; }
    // ---- The warrior sword: cut, cut, thrust ----
    internal const float ComboSeconds = .6f, ThrustReach = 46, ThrustArc = .72f, ThrustStep = 15;
    float combo;
    /// <summary>The place of this swing in the three: 0 and 1 are cuts, 2 is the thrust.</summary>
    internal int Stroke { get; private set; }
    internal bool Thrusts(string weapon) => weapon == "sword" && Stroke == 2 && SwingTime > 0;
    /// <summary>True if the next swing with this weapon is the thrust, which takes a step.</summary>
    internal bool ThrustNext(string weapon) => weapon == "sword" && Stroke == 1 && combo > 0;
    /// <summary>Two cuts are done, and everybody waits for the third.</summary>
    internal bool ThrustComes => Stroke == 1 && HasLanded && combo > ComboSeconds - .15f;
    // ---- The needle and the rapier ----
    internal const float ShakeSeconds = 3, MissSeconds = .4f, IdleSeconds = .5f;
    /// <summary>Seconds after a wound in which the hand shakes. A needle cannot hit cleanly then.</summary>
    internal float Shaken { get; private set; }
    /// <summary>Seconds without a swing and without a guard, after a miss or after a wait for nothing.</summary>
    internal float Falter { get; private set; }
    internal void Stumble(float seconds) => Falter = Math.Max(Falter, seconds);
    /// <summary>This swing has touched something.</summary>
    internal bool Touched;
    /// <summary>The rapier is up and waits for a blow.</summary>
    internal bool Waiting => riposteTime > 0;
    // ---- Dawnbringer ----
    internal const float DawnSeconds = 1, DawnReach = 120;
    /// <summary>Seconds that the light still shows who is here.</summary>
    internal float Dawn { get; private set; }
    internal Vector2 DawnAt { get; private set; }
    internal void OpenDawn() { Dawn = DawnSeconds; DawnAt = Feet; }
    /// <summary>The special of Dawnbringer also works where nobody fights, for whoever still has light.</summary>
    internal bool CanLight(Inventory gear) => Radiance > 0 && gear.Item(Inventory.WeaponSlot) == "dawnbringer";
    internal bool Shows(Vector2 p) => Dawn > 0 && Vector2.Distance(p, DawnAt) < DawnReach;

    /// <summary>The maul gives light, so foes notice its owner from farther away.</summary>
    internal float Sight(Inventory gear) => gear?.Item(Inventory.WeaponSlot) == "maul" ? 1.35f : 1;
    public float SpecialProgress => specialCharging
        ? Math.Clamp(SpecialCharge / Math.Max(.01f,WeaponCombat.For(SpecialKind).ChargeSeconds),0,1)
        : SpecialTime <= 0 ? 0 : 1 - SpecialTime / Math.Max(.01f, WeaponCombat.For(SpecialKind).SpecialSeconds);
    public float WeaponHeat => weaponHeat;
    public float BraceAmount { get; private set; }
    public bool Braced(Inventory gear) => GuardHeld && Hearts > 0 && gear != null &&
        gear.Item(Inventory.ShieldSlot) != "";
    public bool Guarding(Inventory gear) => Braced(gear) && SwingTime == 0 && Falter <= 0;
    public const float StickDeadZoneSquared = .06f;
    const float TapSeconds = .05001f;
    const float DiagonalReduction = .15f;
    const float TurnRadiansPerSecond = 36 * Octant;
    public static readonly Vector2 Chest = new(56, 215), Keeper = new(280, 198), Flag = new(564, 222);
    internal void PullTo(Vector2 point,float distance)
    {
        var delta=point-Feet;
        if(Fight==null || delta.LengthSquared()<.01f)return;
        Feet=Fight.Constrain(Feet+Vector2.Normalize(delta)*Math.Min(distance,delta.Length()));
    }
    public Vector2 Feet { get; private set; } = new(150, 231);
    public int Facing { get; private set; } // clockwise from east
    public bool HasKey { get; private set; }
    public bool Open { get; private set; }
    public bool Won { get; private set; }
    public bool Moving { get; private set; }
    public float Travel { get; private set; }
    public float Clock { get; private set; }
    /// <summary>Seconds since the traveller last tried to walk. A push does not count, and neither does a turn on the spot.</summary>
    internal float Idle { get; private set; }
    public const int StartHearts = 3;
    int maxHearts = StartHearts;
    /// <summary>Full health. The campaign raises it with life blessings.</summary>
    public int MaxHearts
    {
        get => maxHearts;
        internal set { maxHearts = value; Hearts = Math.Min(Hearts, value); }
    }
    public float Hearts { get; private set; } = StartHearts;
    /// <summary>A third of full health or less.</summary>
    public bool Low => Hearts <= MaxHearts / 3f;
    public void ChangeHealth(float delta) => Hearts = Math.Clamp(Hearts + delta, 0, MaxHearts);
    public void Heal(Inventory gear,int hearts=1)
    {
        if (Hearts <= 0) return;
        if (Hearts >= MaxHearts) { Say("Full health"); return; }
        if (!gear.ConsumePotion()) { Say("No potions left"); return; }
        ChangeHealth(hearts);
        Say("Used a healing potion");
    }

    bool keeperSpeaking;
    public string SpeakerName => Village?.Speaker?.Name ??
        (keeperSpeaking && messageTime > 0 && !Won ? "Keykeeper" : "");
    public string Speech => Village?.Speaker?.Line ?? message;
    public const float SwordSeconds = .30f, AxeSeconds = .55f;
    const float BufferSeconds = .10f;
    public float SwingDuration { get; private set; } = .4f; // Original saves
    public float SwingProgress => 1 - SwingTime / SwingDuration;
    bool queued;
    public float SwingTime { get; private set; }
    public int SwingFacing { get; private set; }
    public void Swing(Inventory gear)
    {
        string weapon = gear.Item(Inventory.WeaponSlot);
        if (Hearts == 0 || Won || weapon == "" || Tangled || Falter > 0) return;
        if(weapon=="starfall"){Special(gear);return;}
        if (SwingTime > 0)
        {
            // Accept a single slightly early press without enabling auto-fire.
            if (SwingTime <= BufferSeconds + .00001f) queued = true;
            return;
        }
        queued = false;
        SwingDuration = weapon is "axe" or "hammer" ? AxeSeconds : WeaponCombat.For(weapon).SwingSeconds;
        if (Fight != null) foreach (var crab in Fight.Foes) crab.HitThisSwing = false;
        SwingFacing = Facing;
        SwingTime = SwingDuration;
        HasLanded = false;
        OnBeat = Math.Min(Beat, 1 - Beat) * BeatSeconds <= BeatWindow;
        Patience = StillTime >= 2 ? 3 : StillTime >= 1 ? 2 : 1;
        StillTime = 0;
        Touched = false;
        Stroke = weapon == "sword" && combo > 0 ? (Stroke + 1) % 3 : 0;
        combo = weapon == "sword" ? SwingDuration + ComboSeconds : 0;
        // The Briar Blade throws a thorn with every second swing.
        if (weapon == "briar" && ++slashes % 2 == 0) Fight?.Throw(this);
    }
    int slashes;

    public void CancelSwing()
    {
        SwingTime = 0;
        queued = false;
    }
    /// <summary>Starts the equipped weapon's signature action when it is ready.</summary>
    internal bool Special(Inventory gear)
    {
        if (gear == null || Hearts <= 0 || Won || SpecialCooldown > 0 || specialCharging || Tangled || Falter > 0) return false;
        string weapon = gear.Item(Inventory.WeaponSlot);
        var profile = WeaponCombat.For(weapon);
        if (!WeaponCombat.IsKnown(weapon) || profile.SpecialSeconds <= 0) return false;
        SpecialKind = weapon;
        SpecialFacing = Facing;
        SpecialCharge = 0;
        SpecialTime = profile.Charged ? 0 : profile.SpecialSeconds;
        specialCharging = profile.Charged;
        if(profile.Charged)
        {
            SpecialTime=profile.SpecialSeconds;
            return true;
        }
        SpecialCooldown = profile.SpecialSeconds + .35f;
        specialPending = true;
        return true;
    }
    internal bool ConsumeSpecial(out string weapon, out int facing)
    {
        weapon = SpecialKind; facing = SpecialFacing;
        bool pending = specialPending; specialPending = false;
        return pending;
    }
    internal float ConsumeWeaponHeat()
    {
        float heat=weaponHeat;weaponHeat=0;return heat;
    }
    internal void RegisterWeaponHit(string weapon)
    {
        Touched=true;
        if(weapon=="maul")weaponHeat=Math.Min(5,weaponHeat+1);
        if(weapon=="dawnbringer")Radiance=Math.Min(3,Radiance+1);
    }
    internal int ConsumeRadiance(){int n=Radiance;Radiance=0;return n;}
    internal Vector2 Dash(Vector2 direction,float distance)
    {
        var before=Feet; Feet=Fight?.Constrain(Feet+direction*distance)??Feet+direction*distance; return Feet-before;
    }
    public float Rate = 1;
    float held, messageTime, heading, poseAngle;
    const float Octant = MathF.PI / 4;
    /// <summary>The eight directions, clockwise from east.</summary>
    internal static readonly Vector2[] Eight = Array.ConvertAll(new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, Ray);
    static Vector2 Ray(int facing)
    {
        float angle = facing * MathF.PI / 4;
        return new(MathF.Cos(angle), MathF.Sin(angle));
    }
    internal static Vector2 Way(int facing) => (uint)facing < 8 ? Eight[facing] : Ray(facing);
    /// <summary>The same angle within half a turn. One that lies there already is its own answer, bit for bit.</summary>
    internal static float Wrap(float angle) => MathF.Abs(angle) <= 3 ? angle : MathF.IEEERemainder(angle, MathF.Tau);
    static double WrapEight(double octant) => Math.Abs(octant) <= 3.9 ? octant : Math.IEEERemainder(octant, 8);
    static float Turn(float current, float target, float limit) => Wrap(current + Math.Clamp(Wrap(target - current), -limit, limit));
    string message = "";
    bool Near(Vector2 point) => Vector2.Distance(Feet, point) <= 26;
    bool AtGate => Math.Abs(Feet.X - 482) < 25 && Math.Abs(Feet.Y - 222) < 28;
    public string Hint => Fight != null ?
        Hearts == 0 ? "Defeated  ·  Returning to entrance" :
        Fight.Cleared ? "Room cleared!   Y / R   Fight again" :
        messageTime > 0 ? message : Fight.Gallery ? "Gloam Gallery   ·   Hold guard and face to aim" : "Lantern Vault   ·   Hold guard and face the claw" :
        Village != null ? Village.Prompt(Feet) : Won ? "Flag reached!   Y / R   Retry" :
        messageTime > 0 ? message :
        Near(Chest) && !HasKey && !Open ? "A / E   Take key" :
        AtGate && !Open ? HasKey ? "A / E   Open gate" : "Locked · Find the chest to the left" :
        Near(Keeper) ? "A / E   Talk to the Keykeeper" :
        Open ? "Reach the flag  >" : HasKey ? "Open the gate  >" : "<  Find the chest";

    void Say(string text, bool keeper = false) { keeperSpeaking = keeper; message = text; messageTime = 1.6f; }
    internal bool CanStand(Vector2 p)
    {
        if (Fight != null) return Fight.Constrain(p) == p;
        if (Village != null) return Village.Clear(p);
        if (p.X < 10 || p.X > 590 || p.Y < 185 || p.Y > 258) return false;
        if (Math.Abs(p.X - 482) < 10 && (!Open || Math.Abs(p.Y - 222) > 16)) return false;
        if (Math.Abs(p.X - Chest.X) < 16 && Math.Abs(p.Y - Chest.Y) < 8) return false;
        return Vector2.DistanceSquared(p, Keeper) > 110;
    }
    internal SaveGame.Player Capture() => new(Feet, Facing, HasKey, Open, Won, Moving, Travel, Clock,
        Rate, held, messageTime, heading, poseAngle, message, Hearts, keeperSpeaking, SwingTime, SwingFacing, Fight, SwingDuration, queued);

    internal void RestoreState(SaveGame.Player state)
    {
        Feet = state.Feet;
        Facing = state.Facing;
        HasKey = state.HasKey;
        Open = state.Open;
        Won = state.Won;
        Moving = state.Moving;
        Travel = state.Travel;
        Clock = state.Clock;
        Rate = state.Rate;
        held = state.Held;
        messageTime = state.MessageTime;
        heading = state.Heading;
        poseAngle = state.PoseAngle;
        message = state.Message;
        Hearts = state.Hearts;
        keeperSpeaking = state.KeeperSpeaking;
        SwingTime = state.SwingTime;
        SwingFacing = state.SwingFacing;
        Fight = state.Fight;
        SwingDuration = state.SwingDuration;
        queued = state.Queued;
    }

    public void Step(Vector2 input, bool use, float dt, Inventory gear = null)
    {
        if (Fight != null && Hearts == 0)
        {
            messageTime -= dt;
            if (messageTime <= 0)
            {
                var retry = Fight.Gallery ? Gallery() : Dungeon();
                if (Fight.Foes.Length == 3 && Fight.Foes[0].Life == 0)
                    retry.Fight.Foes[0].Life = 0;
                RestoreState(retry.Capture() with { Rate = Rate });
            }
            return;
        }
        if (!AdvanceImpact(dt)) return;
        AdvancePose(dt, gear);
        StepMovement(input, use, dt, Braced(gear),SpecialHeld&&gear?.Item(Inventory.WeaponSlot)=="starfall");
        if (queued && SwingTime == 0 && gear != null) Swing(gear);
        Fight?.Step(this, gear ?? throw new ArgumentNullException(nameof(gear)), dt);
    }

    internal bool AdvanceImpact(float dt)
    {
        if (Fight != null && Fight.HitStop > 0)
        {
            Fight.HitStop = Math.Max(0, Fight.HitStop - dt);
            return false;
        }
        // A blow from behind still moves a traveller who guards the front.
        if (Fight != null && Gifts.Planted && (Fight.Impact <= 0 || Fight.Blocked)) Fight.PushTime = 0;
        if (Fight != null && Fight.PushTime > 0)
        {
            // Ease out over several frames. The player can turn during recoil.
            float before = Fight.PushTime / Encounter.PushSeconds;
            Fight.PushTime = Math.Max(0, Fight.PushTime - dt);
            float after = Fight.PushTime / Encounter.PushSeconds;
            Feet = Fight.Constrain(Feet + Fight.Push * (before * before - after * after));
        }
        return true;
    }

    void AdvancePose(float dt, Inventory gear)
    {
        BraceAmount = Math.Clamp(BraceAmount + (Guarding(gear) ? 1 : -1) * dt * 10, 0, 1);
        SwingTime = SwingTime <= dt + .00001f ? 0 : SwingTime - dt;
        SpecialCooldown = Math.Max(0, SpecialCooldown - dt);
        if(riposteTime>0 && (riposteTime=Math.Max(0,riposteTime-dt))==0 && Fight is {Cleared:false})Stumble(IdleSeconds);
        else Falter=Math.Max(0,Falter-dt);
        Shaken=Math.Max(0,Shaken-dt);
        Dawn=Math.Max(0,Dawn-dt);
        // A raised shield does not break the three.
        if(!Guarding(gear))combo=Math.Max(0,combo-dt);
        answerTime=Math.Max(0,answerTime-dt);
        tangled=Math.Max(0,tangled-dt);
        pulse=(pulse+dt)%(2*BreathSeconds);
        StillTime=Moving?0:StillTime+dt;
        if(specialCharging)
        {
            if(SpecialHeld)SpecialCharge=Math.Min(WeaponCombat.For(SpecialKind).ChargeSeconds,SpecialCharge+dt);
            else
            {
                specialCharging=false;
                SpecialCooldown=WeaponCombat.For(SpecialKind).SpecialSeconds+.35f;
                SpecialTime=WeaponCombat.For(SpecialKind).SpecialSeconds;
                specialPending=true;
            }
        }
        else SpecialTime = SpecialTime <= dt ? 0 : SpecialTime - dt;
    }
    internal void OpenRiposte(float seconds)=>riposteTime=Math.Max(riposteTime,seconds);
    internal bool ConsumeRiposte(){if(riposteTime<=0)return false;riposteTime=0;return true;}
    /// <summary>The thrust carries the traveller forward.</summary>
    internal void StepIn(float distance)
    {
        float angle=SwingFacing*Octant;
        var next=Feet+new Vector2(MathF.Cos(angle),MathF.Sin(angle))*distance;
        if(Fight==null)return;
        next=Fight.Constrain(next);
        if(Fight.Clear(next,Feet))Feet=next;
    }

    // The chapter owns collision and actual distance. Use the same action clock
    // and aiming rules without stepping the practice courtyard's movement.
    internal void ChapterPose(Vector2 feet, int direction, bool moving, float travel,
        float dt, Inventory gear, bool guard, Vector2 aim, bool attack)
    {
        Feet = feet;
        Moving = moving;
        Travel = travel;
        heading = direction * Octant;
        Hold(guard, aim, gear);
        if (!Braced(gear) && Mark == null) Facing = direction;
        if (attack) Swing(gear);
        AdvancePose(dt, gear);
        if (queued && SwingTime == 0) Swing(gear);
    }

    internal void Rest(int direction)
    {
        CancelSwing();
        DropMark();
        GuardHeld = Moving = false;
        BraceAmount = 0;
        Facing = direction;
    }

    internal bool Blocks(Vector2 towardSource, Inventory gear) =>
        Guarding(gear) && Encounter.InArc(towardSource, Facing, .7071067f);

    internal bool Hits(Vector2 delta, Inventory gear)
    {
        // No weapon reaches anybody outside these frames, and most frames are outside.
        float frame = 23 * SwingProgress;
        if (!(frame >= 8 && frame <= 14)) return false;
        string weapon = gear.Item(Inventory.WeaponSlot);
        var profile = WeaponCombat.For(weapon);
        bool heavy = weapon is "axe" or "hammer";
        return weapon != "" && weapon != "starfall" && frame >= (heavy ? 10 : 8) &&
            delta.Length() <= (Thrusts(weapon) ? ThrustReach : profile.Range) &&
            Encounter.InArc(delta, SwingFacing, Thrusts(weapon) ? ThrustArc : profile.ArcCosine);
    }

    void StepMovement(Vector2 input, bool use, float dt, bool braced,bool drawingBow)
    {
        Moving = false;
        if (Won) return;
        Clock += dt;
        Idle += dt;

        messageTime -= dt;
        Village?.Step(Feet, use, dt);
        if (Village == null && Fight == null && use)
        {
            if (Near(Chest) && !Open && !HasKey) { HasKey = true; Say("Brass key found"); }
            else if (AtGate && HasKey) { Open = true; HasKey = false; Say("Gate open"); }
            else if (Near(Keeper)) Say(Open ? "Follow the pennant east." : HasKey ? "Take the key east." : "Check the chest by the forge.", keeper: true);
        }
        if (input.LengthSquared() < StickDeadZoneSquared) { held = 0; return; }
        UpdateHeading(input, dt, braced);
        held += dt;
        if (held <= TapSeconds) return;
        Idle = 0;
        if (Fight?.PushTime > 0) return;
        Move(braced ? dt * GuardSpeed : drawingBow ? dt * .62f : Mark != null ? dt * FocusSpeed : dt);
    }

    public void AimGuard(Vector2 stick, Inventory gear)
    {
        // Retain the last shield angle at rest and resist jitter between octants.
        if (!Braced(gear) || stick.LengthSquared() < .35f * .35f) return;
        float octant = MathF.Atan2(stick.Y, stick.X) / Octant;
        if (Math.Abs(WrapEight(octant - Facing)) <= .58) return;
        Facing = ((int)MathF.Round(octant) + 8) % 8;
        poseAngle = MathF.IEEERemainder(Facing * Octant, MathF.Tau);
    }

    public int TravelDirection => ((int)MathF.Round(heading / Octant) + 8) % 8;

    Vector2 stick = Vector2.UnitX, headingWay = Vector2.UnitX;
    float stickAngle, headingOf, headingTwice;
    /// <summary>Bit for bit, because west has two angles: one for 0 and one for -0.</summary>
    static bool Same(Vector2 a, Vector2 b) => System.Runtime.CompilerServices.Unsafe.BitCast<Vector2, long>(a) == System.Runtime.CompilerServices.Unsafe.BitCast<Vector2, long>(b);
    void UpdateHeading(Vector2 input, float dt, bool braced)
    {
        // Most players hold the stick still from one frame to the next.
        if (!Same(input, stick)) (stick, stickAngle) = (input, MathF.Atan2(input.Y, input.X));
        float target = stickAngle;
        float arc = MathF.Abs(Wrap(target - heading));
        // Follow stick angles continuously. Reverse immediately to avoid a sideways hop.
        heading = held == 0 || arc > 3.5f * Octant
            ? target : Turn(heading, target, TurnRadiansPerSecond * dt);
        // Keep travel independent of guard, swing and reflection direction.
        if (braced || Mark != null) return;
        poseAngle = held == 0 ? target : Turn(poseAngle, target, TurnRadiansPerSecond * dt);
        float octant = poseAngle / Octant;
        if (held == 0 || Math.Abs(WrapEight(octant - Facing)) > 0.58)
            Facing = ((int)MathF.Round(octant) + 8) % 8;
    }

    void Move(float dt)
    {
        // Ease the pace down between the cardinal axes without snapping stick input.
        if (!heading.Equals(headingOf) || heading == 0)
        {
            headingTwice = MathF.Sin(2 * heading);
            headingWay = new(MathF.Cos(heading), MathF.Sin(heading));
            headingOf = heading;
        }
        float diagonal = headingTwice;
        float pace = Speed * Rate * (1 - DiagonalReduction * diagonal * diagonal);
        var delta = headingWay * pace * dt;
        var old = Feet;
        var x = Feet + new Vector2(delta.X, 0);
        // Straight along one axis the other one does not change, and then nothing has to be asked.
        bool Clear(Vector2 p) => Same(p, Feet) || CanStand(p) &&
            (Fight == null || Fight.Clear(p, Feet));
        if (Clear(x)) Feet = x;
        var y = Feet + new Vector2(0, delta.Y);
        if (Clear(y)) Feet = y;
        float distance = Vector2.Distance(old, Feet);
        Moving = distance > 0.0001f;
        Travel += distance;
        if (Open && Vector2.Distance(Feet, Flag) < 14) { Won = true; Moving = false; }
    }
}
