using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>A practice opponent with habits, delays and mistakes. It reads any fight through IBossFight and moves with the same inputs as a player.</summary>
sealed class BossSpar
{
    internal float React=.25f,Side=1,Habit=.8f,Shield=.5f,Greed=.3f,Slip=.05f,DrinkAt=2,Far=0,West=0,Late=0;
    /// <summary>Some people jump the same way when a blow is near, before they look where it lies: how often, how long before the blow, for how many seconds, and to the south or the north when no side is free.</summary>
    internal float Reflex=0,Early=.5f,Leap=.2f,Down=1;
    /// <summary>How many seconds it can stand still while everything around it is marked.</summary>
    internal float Patience=9;
    /// <summary>How long after it stepped out of marked ground it trusts that ground again, even if the blow has not come yet.</summary>
    internal float Back=9;
    /// <summary>One in six stops at some moment, and stands still until a later one. Half of those strike what comes close.</summary>
    internal float Halt=float.MaxValue,Go=float.MaxValue;
    internal bool Strikes;
    /// <summary>One of those who stop. They fall far more often than people who keep moving, so a score counts them apart.</summary>
    internal bool Stops=>Halt<float.MaxValue;
    /// <summary>How many potions it may still drink in this fight.</summary>
    internal int Potions=int.MaxValue;
    /// <summary>How often it changes its usual side after a hit, because that side did not work.</summary>
    internal float Rethinks=0;
    float hearts;
    readonly Random random;
    /// <summary>What it knows about one attack. Until is how long it stands still in it, and Left is when it last stood in its ground.</summary>
    sealed class Note { internal float Seen,Side,Until=float.NaN,Left=float.NaN;internal bool Guard,Blind,Trusted,Met; }
    readonly Dictionary<object,Note> read=new();
    /// <summary>The notes of the threats of this frame, in the same order.</summary>
    readonly List<Note> notes=new();
    readonly List<Threat> threats=new();
    readonly List<(Threat Threat,bool Guard,float Side)> seen=new();
    float clock,swingAt,leapt;
    Vector2 leap;
    /// <param name="plain">Without reflexes: it always looks first.</param>
    /// <param name="skill">0 is anyone. Up to 1 it looks sooner, misses less, dashes blindly less often and changes its habits after a hit. It also stops for long less often, and never at 1. It keeps some habits, because people do.</param>
    internal BossSpar(int seed,bool plain=false,float skill=0)
    {
        random=new(seed);
        float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        React=R(.14f,.5f);Side=random.Next(2)*2-1;Habit=R(.5f,1);Shield=random.Next(3) switch {0=>0,1=>R(.2f,.8f),_=>1};
        Greed=R(0,.7f);Slip=R(0,.16f);DrinkAt=R(1.4f,3);
        // Some wait close and some far, some in the west and some in the east. Some strike late.
        Far=R(-30,45);West=R(-90,90);Late=random.Next(2)==0?0:R(0,.5f);
        // These come last, so the other traits stay as they were for each seed.
        Reflex=random.Next(2)==0?0:R(.4f,1);Early=R(.35f,.7f);Leap=R(.1f,.35f);Down=random.Next(2)*2-1;
        Patience=random.Next(3)==0?9:R(.7f,3.2f);
        Back=random.Next(2)==0?9:R(.6f,1.5f);
        if(random.Next(6)==0){Halt=R(0,300);Go=Halt+R(20,240);Strikes=random.Next(2)==0;}
        if(skill>0){
            React=MathF.Max(.14f,React*(1-.55f*skill));Slip*=1-.9f*skill;Greed*=1-.8f*skill;Late*=1-skill;Reflex*=1-.6f*skill;
            if(Shield>0)Shield+=(1-Shield)*.8f*skill;
            Patience=MathF.Max(Patience,4*skill);Back=MathF.Max(Back,2.5f*skill);
            // It drinks before one blow can end it.
            DrinkAt=MathF.Max(DrinkAt,2*skill);
            Rethinks=.6f*skill;
            // Nobody good stands still for long. This has its own dice, so those who keep moving are the same players as before.
            if(new Random(seed^0x7a11).NextDouble()<skill)KeepMoving();
        }
        if(plain)(Reflex,Patience,Back,Halt)=(0,9,9,float.MaxValue);
    }
    /// <summary>The same player, but it never stops.</summary>
    internal void KeepMoving()=>Halt=Go=float.MaxValue;
    /// <summary>One frame.</summary>
    internal void Step(Visit v,IBossFight fight)
    {
        const float dt=1f/60;
        if(v.Line!=""){v.Step(dt,default,true);return;}
        clock+=dt;
        if(Rethinks>0){
            if(v.Hero.Hearts<hearts-.01f && random.NextDouble()<Rethinks){Side=-Side;Down=-Down;}
            hearts=v.Hero.Hearts;
        }
        // In training it always has a potion left, so a practice fight shows many attacks.
        if(v.Hero.Hearts<=DrinkAt && Potions>0){Potions--;v.Hero.ChangeHealth(Visit.PotionHearts);hearts=v.Hero.Hearts;}
        var feet=v.Hero.Feet;
        var battle=v.Hero.Fight;
        if(clock>=Halt && clock<Go){
            var toward=(fight.Target ?? fight.Post)-feet;
            bool hit=Strikes && fight.Target!=null && v.Hero.SwingTime<=0 && toward.Length()<Math.Max(24,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).Range-6);
            v.Step(dt,hit?toward*.001f:default,false,attack:hit,aim:toward);
            return;
        }
        // One list of the threats for the whole frame. Nothing here changes the fight before the step.
        threats.Clear();fight.Threats(threats);
        seen.Clear();notes.Clear();
        var marked=System.Runtime.InteropServices.CollectionsMarshal.AsSpan(threats);
        foreach(ref readonly var threat in marked){
            if(!read.TryGetValue(threat.Key,out var note))
                read[threat.Key]=note=new(){Seen=clock+React+(random.NextDouble()<Greed*.4f && fight.Target!=null?.45f:0),Guard=random.NextDouble()<Shield,Blind=random.NextDouble()<Slip,Side=random.NextDouble()<Habit?Side:-Side};
            notes.Add(note);
            if(threat.Covers(feet))note.Left=clock;
            else if(!note.Trusted && clock-note.Left>Back && !Around(threat,feet))note.Trusted=true;
            if(clock>=note.Seen && !note.Blind && !note.Trusted)seen.Add((threat,note.Guard,note.Side));
        }
        // Only the spot under its feet is safe. It waits as long as it can bear, never quite the same time, and then it walks on.
        for(int i=0;i<marked.Length;i++)if(marked[i].In<=0 && !marked[i].Covers(feet) && Around(marked[i],feet)){
            if(float.IsNaN(notes[i].Until))notes[i].Until=clock+Patience*(.85f+.3f*(float)random.NextDouble());
            if(clock<notes[i].Until){v.Step(dt,default,false,aim:Vector2.UnitY);return;}
            var on=(fight.Target ?? fight.Post)-feet;
            v.Step(dt,on.Length()>1?Vector2.Normalize(on):Vector2.UnitX,false,aim:on);
            return;
        }
        // A reflex: one short dash the usual way, whatever the ground says.
        if(Reflex>0)for(int i=0;i<marked.Length;i++)if(marked[i].In<Early && !notes[i].Met && !Around(marked[i],feet) && Near(marked[i],feet)){
            ref readonly var threat=ref marked[i];
            notes[i].Met=true;
            if(random.NextDouble()>=Reflex)continue;
            bool wide=threat.Covers(feet+new Vector2(70,0)) || threat.Covers(feet-new Vector2(70,0));
            int usual=random.NextDouble()<Habit?1:-1;
            leap=wide?new(0,Down*usual):new(Side*usual,0);
            leapt=clock+Leap;
            // Then it has to look again, and that takes as long as the first look.
            foreach(var note in read.Values)if(note.Seen<leapt+React)note.Seen=leapt+React;
        }
        if(clock<leapt){v.Step(dt,leap,false,aim:leap);return;}
        // The first blow that will fall here.
        int first=-1;
        for(int i=0;i<seen.Count;i++)if(seen[i].Threat.Covers(feet) && (first<0 || seen[i].Threat.In<seen[first].Threat.In))first=i;
        bool struck=first>=0;
        var close=struck?seen[first]:default;
        // It lifts the shield only for what falls soon.
        if(struck && close.Threat.Shield && close.Guard && v.Gear.Item(Inventory.ShieldSlot)!=""){
            v.Step(dt,default,false,guard:close.Threat.In<.5f,aim:Vector2.UnitY);
            return;
        }
        float reach=Math.Max(24,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).Range-6);
        var target=fight.Target;
        if(target==null)swingAt=clock+Late*(float)random.NextDouble();
        var goal=target ?? battle.Constrain(fight.Post+new Vector2(West,Far));
        var step=fight.Path(feet,goal);
        var land=new Seen(seen,battle,feet);
        v.HoldFloor();
        var move=Footwork.Way(ref land,feet,step,step!=goal?1:target==null?8:Math.Min(26,reach),struck?close.Side:0,pace:Footwork.Pace(v));
        v.LetFloor();
        var aim=goal-feet;
        if(target!=null && aim.Length()<reach && v.Hero.SwingTime<=0 && clock>=swingAt && !struck)v.Step(dt,aim*.001f,false,attack:true,aim:aim);
        else v.Step(dt,move,false,aim:aim);
    }
    /// <summary>The ground as this player sees it: only what it has read already.</summary>
    readonly struct Seen(List<(Threat Threat,bool Guard,float Side)> seen,Encounter battle,Vector2 feet):Footwork.ILand
    {
        public bool Danger(Vector2 p)
        {
            foreach(ref readonly var one in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(seen))if(one.Threat.Fight.Covers(one.Threat,p))return true;
            return false;
        }
        public bool Lands(Vector2 p,float time)=>false;
        public Vector2 Ground(Vector2 p)=>battle.Clear(p,feet)?battle.Constrain(p):p+Vector2.One*9;
    }
    static bool Around(in Threat threat,Vector2 p)=>threat.Covers(p+new Vector2(12,0)) && threat.Covers(p-new Vector2(12,0)) && threat.Covers(p+new Vector2(0,12)) && threat.Covers(p-new Vector2(0,12));
    /// <summary>The marked ground touches the traveller or lies one step away.</summary>
    static bool Near(in Threat threat,Vector2 p)=>threat.Covers(p) || threat.Covers(p+new Vector2(24,0)) || threat.Covers(p-new Vector2(24,0)) || threat.Covers(p+new Vector2(0,24)) || threat.Covers(p-new Vector2(0,24));
}
