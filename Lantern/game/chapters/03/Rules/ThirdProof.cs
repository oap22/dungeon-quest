using System;
using System.Linq;
using System.Numerics;

// Engine-check driver: real Visit.Step input from an Inn save through each peer order.
internal sealed class ThirdProof(Visit initial)
{
    const float Dt=1f/60;
    internal Visit Game=initial;
    Visit.Journey P=>Game.Progress;
    void Need(bool ok,string message){if(!ok)throw new Exception($"Chapter III {message}: {P.Area} {Game.Feet} {Game.Target}");}
    void Tick(Vector2 move=default,bool use=false,bool attack=false,bool guard=false,Vector2 aim=default)=>Game.Step(Dt,move,use,attack:attack,guard:guard,aim:aim);
    void Finish(){for(int i=0;i<1800&&Game.Locked;i++)Tick(use:Game.Line.Length>0);Need(!Game.Locked,"transition timeout");try{Game=Visit.Resume(Game.Save());}catch(Exception e){throw new Exception($"reload failed at {Game.Map}/{P.Area} {Game.Feet}, door {Game.Current?.Name}, chamber {Game.Chamber?.Name}: {e.Message}",e);}}
    void Walk(float x,float y){for(int i=0;i<900;i++){var d=new Vector2(x,y)-Game.Feet;if(d.Length()<1.4f)return;Tick(Vector2.Normalize(d));if(Game.Locked){Finish();return;}}Need(false,$"walk {x},{y}");}
    void Door(char d){bool hall=Game.Chamber!=null;var from=P.Area;if(hall)Walk(240,145);else Walk(410,260);switch(d){case 'N':Walk(hall?240:410,hall?0:0);break;case 'S':Walk(hall?240:410,hall?260:520);break;case 'E':Walk(hall?460:820,hall?145:260);break;case 'W':Walk(hall?20:0,hall?145:260);break;}Need(P.Area!=from,"blocked "+d);}
    void Claim(){Walk(240,131);Need(Game.Chamber!=null,"left dungeon");string reward=Game.Chamber.Gear;Tick(use:true);Need(Game.Has(Game.Chamber.Object),"pickup "+Game.Chamber.Object);if(reward!="")Equip(reward);Game=Visit.Resume(Game.Save());}
    void Equip(string item){int slot=Array.IndexOf(Game.Gear.Slots,item);if(slot<0||slot>=Inventory.BagSize)return;if(Inventory.TwoHanded(item)&&Game.Gear.Item(21)!="")Game.Gear.Equip(21);Game.Gear.Equip(slot);}
    void Rest(){Walk(346,219);Need(Game.Target=="Inn","inn");Tick(use:true);Finish();}
    void Fight()
    {
        var battle=Game.Hero.Fight;string area=P.Area;
        for(int i=0;i<180000&&!battle.Cleared;i++){
            if(Game.Hero.Hearts<=1.1f&&Game.Gear.Slots.Take(20).Contains("potion"))Game.Drink();
            var foe=battle.Foes.Where(f=>f.Life>0).OrderBy(f=>Vector2.Distance(f.Enemy,Game.Feet)).FirstOrDefault();
            if(foe==null)break;
            var d=foe.Enemy-Game.Feet;var move=d.Length()>25?Vector2.Normalize(d):Vector2.Zero;
            bool boss=Game.Challenge is ThirdTrial t && t.Boss;
            bool exposed=Game.Challenge is ThirdTrial trial && trial.Window>0;
            if(boss&&!exposed){
                Vector2 target=P.Area.StartsWith("tomb/")?new(240,145):P.Area.StartsWith("undertow/")?new(105,92):new(115,85);
                var toward=target-Game.Feet;
                Tick(toward.Length()>25?Vector2.Normalize(toward):Vector2.Zero,use:Game.Target!="",guard:Game.Gear.Item(21)!="",aim:toward);
            }else if(d.Length()<45&&Game.Hero.SwingTime==0){Tick(guard:true,aim:d);if(Game.Gear.Item(21)=="")Tick(Vector2.Normalize(d));Tick(attack:true);}
            else Tick(move,guard:Game.Gear.Item(21)!="",aim:d);
        }
        Need(battle.Cleared,$"fight timeout hp={string.Join(',',battle.Foes.Select(f=>f.Life))} win={(Game.Challenge as ThirdTrial)?.Window} weapon={Game.Gear.Item(20)} prompt={Game.Target}");Finish();
    }
    void ClearSite(string door)
    {
        Door('N');Need(P.Area==door+"/0","dungeon entry");
        Fight();
        Door('N');Fight();if(Game.Chamber.Object!="")Claim(); // chart
        Door('W');Fight();if(Game.Chamber.Object!="")Claim();
        Door('E');Door('E');Fight();if(Game.Chamber.Object!="")Claim();
        Door('W');Door('N');Fight();if(Game.Chamber.Object!="")Claim();
        Door('N');Fight();Claim();
        for(int i=0;i<5&&Game.Chamber!=null;i++)Door('S');
        Need(Game.Chamber==null,"dungeon exit");
    }
    char Hub(string id)=>id switch{"salthaven"=>'W',"sunhaven"=>'E',_=>'N'};
    void VisitPeer(string hub,string dungeon)
    {
        char road=Hub(hub);Door(road);
        if(hub=="salthaven"){Door('W');Rest();Door('N');Door('N');ClearSite(dungeon);Door('S');Door('E');Door('E');Door('E');}
        else if(hub=="sunhaven"){Door('E');Rest();Door('N');Door('N');ClearSite(dungeon);Door('S');Door('S');Door('W');Door('W');}
        else{Door('N');Door('N');Rest();Door('W');Door('N');ClearSite(dungeon);Door('S');Door('E');Door('E');Door('S');Door('S');}
    }
    internal void Play(string[] order)
    {
        Need(order.Length==3&&order.Distinct().Count()==3,"bad order");
        // Leave the inn through the real bridge and enter the common junction.
        Walk(240,350);Tick(use:true);Finish();Walk(25,230);Walk(410,260);Walk(410,0);Need(P.Area=="junction","junction entry");
        foreach(string peer in order){var(h,d)=peer switch{"coast"=>("salthaven","undertow"),"expanse"=>("sunhaven","tomb"),"reach"=>("greyhold","glacier"),_=>throw new Exception(peer)};VisitPeer(h,d);}
        Need(P.Victories.TakeLast(3).Order().SequenceEqual(order.Select(p=>p switch{"coast"=>"Nerath","expanse"=>"Azhar",_=>"Ylvara"}).Order()),"three guardians cleared");
    }
}
