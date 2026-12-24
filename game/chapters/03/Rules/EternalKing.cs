using System;
using System.Linq;
using System.Numerics;

internal sealed partial class ThirdTrial
{
    internal enum Retainer { Servant, Soldier, Priest }
    internal bool Executioner=>Species=="Golden Executioner";
    internal int Cap=>Executioner?4:4+Tier*2;
    internal int CourtPhase;
    internal int Doubles=>CourtPhase==1 && Light<=0?Tier+1:0;
    internal float Light,Chant;
    internal bool Interrupted;
    internal int Reserve;
    internal float Cadence=>5.6f-Tier*.35f;
    internal Retainer Role(int slot)=>Executioner?slot<=2?Retainer.Servant:Retainer.Soldier:
        slot==Cap && (Tier==2 || CourtPhase>0 || Cycle>=2-Tier)?Retainer.Priest:
        slot%3==0?Retainer.Soldier:Retainer.Servant;
    internal Vector2 Shadow(int index)=>new(106+index*125,196-index%2*45);
    internal Vector2 Tomb(int slot)=>new(slot%2==0?376:104,74+((slot-1)/2)*43);
    float levy;
    bool hands,bolt;
    bool Shielded(int i)=>Role(i)==Retainer.Soldier && Light<=0 && Battle.Foes[i].Attack>.9f;
    void Raise(int i)
    {
        Battle.Foes[i]=new Foe{Life=Role(i)==Retainer.Soldier?2:1,Enemy=Tomb(i),Attack=1.7f+i*.21f};
    }
    void BeginCourt(Foe king)
    {
        Battle.Foes=new Foe[Cap+1];Battle.Foes[0]=king;
        for(int i=1;i<=Cap;i++){
            if(Executioner && i>2)Battle.Foes[i]=new Foe();
            else Raise(i);
        }
        Reserve=Executioner?2:Cap+2;
        Battle.LifeFloor=f=>f!=king?0:Executioner?CourtPhase==0?2:0:
            Window<=0?f.Life:(8+Tier)*(CourtPhase==0?.65f:CourtPhase==1?.30f:0);
    }
    void Illuminate()
    {
        if(Chant>0){Chant=0;Interrupted=true;}
        Light=3.5f;Window=3.25f*Mercy;
        Battle.Shot=null;
        foreach(var f in Battle.Foes.Skip(1))f.Attack=Math.Max(f.Attack,1.2f);
    }
    void Reinforce(bool all)
    {
        for(int i=1;i<=Cap && Reserve>0;i++){
            if(Battle.Foes[i].Life>0)continue;
            Raise(i);Reserve--;
            if(!all)break;
        }
    }
    void CourtStep(Foe king,float dt)
    {
        var feet=World.Hero.Feet;
        Light=Math.Max(0,Light-dt);
        if(Executioner || Window>0)Strike(king);
        if(king.Life<=0){
            foreach(var f in Battle.Foes)f.Life=0;
            return;
        }
        if(Executioner){
            if(king.Life<=2 && CourtPhase==0){CourtPhase=1;Raise(3);Raise(4);Reserve=0;}
            var d=feet-king.Enemy;
            if(king.Attack<=0){
                if(Battle.Unseen){}
                else if(d.Length()>51)king.Enemy+=Unit(d)*dt*33;
                else if(Battle.Starts(king))king.Attack=1.55f;
            }else{
                king.Attack=Math.Max(0,king.Attack-dt);
                if(king.Attack==0){
                    if(d.Length()<78)Hit(king.Enemy);
                    foreach(var guard in Battle.Foes.Skip(1))
                        if(Vector2.Distance(guard.Enemy,king.Enemy)<78)guard.Life=0;
                }
            }
        }else{
            if(CourtPhase<2 && king.Life<=(8+Tier)*(CourtPhase==0?.65f:.30f)){
                CourtPhase++;Window=Light=Clock=0;hands=bolt=false;
                if(CourtPhase==1){
                    king.Enemy=new(322,95);
                    foreach(var servant in Battle.Foes.Skip(1).Where(f=>f.Life>0).Take(2)){
                        servant.Life=0;
                        king.Life+=.25f;
                    }
                }else{
                    king.Enemy=new(240,92);
                    Chant=4.5f;
                }
                Battle.Shot=null;
            }
            if(Chant>0){
                Chant=Math.Max(0,Chant-dt);
                if(Chant==0)Reinforce(true);
            }
            if(Clock>=Cadence){
                Clock=0;Cycle++;bolt=hands=false;
                if(CourtPhase==1)king.Enemy=new(king.Enemy.X>240?158:322,95);
                if(CourtPhase==2)Reinforce(false);
            }
            if(Clock<.75f)Target=feet;
            if(Clock>=1.95f && !hands){
                hands=true;
                if(Light<=0 && Vector2.Distance(feet,Target)<31){
                    World.Hero.PullTo(Target,30);Hit(king.Enemy,.5f);
                }
            }
            if(!bolt && Clock>2.8f && Light<=0){
                Shoot(Doubles>0?Shadow(Cycle%Doubles):king.Enemy,feet);bolt=true;
            }
        }
        bool priest=false;
        for(int i=1;i<=Cap;i++){
            var f=Battle.Foes[i];
            if(f.Life<=0)continue;
            var role=Role(i);
            Vector2 d=feet-f.Enemy;
            bool guard=Shielded(i);
            if(!guard || f.Pierced)Strike(f,1,5);
            if(f.Life<=0 || Light>0 || f.Frozen>0)continue;
            float pace=Battle.Pace(f,dt);
            if(role==Retainer.Priest){priest=true;continue;}
            if(d.Length()>32 && !Battle.Unseen)f.Enemy=Visit.FloorPoint(f.Enemy+Unit(d)*pace*(guard?21:33));
            f.Attack=Math.Max(0,f.Attack-pace);
            if(f.Attack<=0){
                if(d.Length()<38 && Battle.Starts(f))Hit(f.Enemy,.5f);
                f.Attack=2.1f+(i%3)*.35f;
            }
        }
        if(priest && Chant<=0 && (levy+=dt)>4.5f){levy=0;Reinforce(false);}
    }
}
