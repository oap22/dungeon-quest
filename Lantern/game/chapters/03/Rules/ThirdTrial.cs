using System;
using System.Numerics;
using System.Linq;

internal sealed class ThirdTrial(Visit visit):Trial(visit)
{
    internal float Clock,Window,Pressure;
    internal int Cycle;
    internal bool Nerath=>Species=="Nerath";
    internal bool Azhar=>Species=="Azhar";
    internal bool Ylvara=>Species=="Ylvara";
    internal bool Boss=>Nerath||Azhar||Ylvara;
    internal int Tier=>Math.Clamp(Rank-3,0,2);
    internal float Span=>(Nerath?5.1f:Azhar?5.6f:6f)-Tier*.35f;
    internal override bool SignatureAllowed(Foe foe)=>!Boss || Window>0;
    internal override string Prompt
    {
        get{
            if(!Boss || Battle.Cleared)return "";
            if(Azhar&&World.Has("Sunmirror")&&
                Vector2.Distance(World.Feet,new(240,145))<42)return "Sunmirror";
            if(Ylvara&&World.Has("Ember Brazier")&&
                new[]{new Vector2(115,85),new Vector2(365,85),new Vector2(115,205),new Vector2(365,205)}.Any(p=>Vector2.Distance(World.Feet,p)<37))return "Ember Brazier";
            if(Nerath&&World.Has("Tidehook")&&
                new[]{new Vector2(105,92),new Vector2(375,92),new Vector2(105,200),new Vector2(375,200)}.Any(p=>Vector2.Distance(World.Feet,p)<37))return "Anchor";
            return "";
        }
    }
    internal override bool Use()
    {
        if(Prompt=="Sunmirror"){Window=Math.Max(Window,2.4f);foreach(var add in Battle.Foes.Skip(1))add.Life=0;return true;}
        if(Prompt=="Ember Brazier"){Window=Math.Max(Window,2.8f);Clock=Math.Max(0,Clock-.8f);return true;}
        if(Prompt=="Anchor"){Window=Math.Max(Window,3.15f);return true;}
        return false;
    }
    internal override void Start(bool cleared)
    {
        if(cleared||Species=="")return;
        var f=new Foe{Enemy=new(240,105),Life=Boss?8+Tier:Species is "Abyssal Lancer" or "Golden Executioner" or "Commander Eirik" or "Winter Knight"?4:2};
        Battle.Foes=Azhar?new[]{f,new Foe{Enemy=new(130,125),Life=1},new Foe{Enemy=new(350,125),Life=1}}:new[]{f};
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Battle.Cleared)return;
        Clock+=dt;Window=Math.Max(0,Window-dt);
        foreach(var f in Battle.Foes) f.Flash=Math.Max(0,f.Flash-dt);
        var boss=Battle.Foes[0];if(boss.Life<=0){foreach(var echo in Battle.Foes)echo.Life=0;return;}
        var delta=World.Feet-boss.Enemy;var dir=Unit(delta);
        if(Boss){
            float span=Span;
            if(Clock>=span){Clock=0;Cycle++;Window=Nerath?1.4f:Azhar?1.7f:2.1f;}
            if(Clock<.45f)Pressure=World.Feet.X;
            bool endangered=Nerath?Math.Abs(World.Feet.X-Pressure)<85:Azhar?Vector2.Distance(World.Feet,new(240,145))<62:Math.Abs(World.Feet.Y-145)<28;
            if(Clock>span-.55f&&Clock<span-.48f&&endangered)Hit(boss.Enemy);
            if(Window>0)Strike(boss,gear.Item(20)=="rusty-sword"?.5f:gear.Item(20)=="trident"?2:WeaponCombat.For(gear.Item(20)).Damage);
            if(Azhar&&Clock>2.6f&&Cycle%2==0){
                foreach(var add in Battle.Foes.Skip(1))if(add.Life>0)Strike(add,1);
                if(Clock<2.65f && Battle.Shot==null)Shoot(boss.Enemy,World.Feet);
            }
            if(Ylvara&&Clock>span-.8f&&World.Feet.Y>200)Hit(new(240,190));
        }else{
            Strike(boss,WeaponCombat.For(gear.Item(20)).Damage);
            if(boss.Attack<=0&&delta.Length()<120)boss.Attack=1.8f;
            if(boss.Attack>0){boss.Attack=Math.Max(0,boss.Attack-dt);if(delta.Length()<48 && boss.Attack is >.65f and <.72f)Hit(boss.Enemy);}
            if(delta.Length()>54)boss.Enemy=Visit.FloorPoint(boss.Enemy+dir*dt*28);
        }
    }
}
