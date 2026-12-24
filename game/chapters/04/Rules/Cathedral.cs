using System;
using System.Numerics;

public sealed partial class Visit
{
    static partial void RegisterFourth()
    {
        PracticeRoom.Teach("Watchman","Hound","Butler");
        CityFolk.Register();
        CitySights();
        country.Add("walls",new(4,"Outer Walls",North:"market",South:"junction"));
        country.Add("market",new(4,"Abandoned Market","homes","sewers","hollow","walls"));
        country.Add("homes",new(4,"Shuttered Homes",East:"market"));
        country.Add("sewers",new(4,"Old Sewers",West:"market"));
        country.Add("hollow",new(4,"King's Square","barracks","library","royal","market"));
        country.Add("barracks",new(4,"Knight's Barracks",East:"hollow"));
        country.Add("library",new(4,"Grand Library",West:"hollow"));
        country.Add("royal",new(4,"Royal District",North:"gardens",South:"hollow"));
        country.Add("gardens",new(4,"Royal Gardens",South:"royal"));
        RegisterSite(4,"Cathedral of the Oath","gardens",v=>new OathTrial(v),
            new(0,0,"Cathedral Gates"),
            new(0,-1,"Hall of Records","Map","Watchmen"),
            new(0,-2,"Central Nave",Requires:"Map"),
            new(-1,-2,"Trial of Force","Force","Sentinel"),
            new(1,-2,"Trial of Wisdom","Wisdom","Glass"),
            new(0,-3,"Trial of Resolve","Resolve","Wind"),
            new(0,-4,"Grand Cathedral","Wardens' arms","Twins","Force|Wisdom|Resolve","saber"),
            new(0,-5,"Knight's Chapel","Vigil",Requires:"Wardens' arms"),
            new(0,-6,"Hall of Heroes","Rest",Requires:"Vigil"),
            new(0,-7,"Chamber of the Oath","Relic of Valor","Caelan","Rest",Guardian:"Caelan"));
    }

    internal void KnightSpeaks()
    {
        Say("Caelan","Six. For centuries I could feel their presence. And now there is only silence.");
        pages.Enqueue(()=>{
            Speaker="Caelan";Line="What did you hope to find here?";
            Options=new[]{
                new Reply("Who is the mage?","A man who will give you every reason to believe him."),
                new Reply("What happened here?","We kept our oath. The city paid for it."),
                new Reply("I saw you in a dream.","Then you heard me. I hoped you would listen."),
                new Reply("I don't want to fight you.","Neither did I, when I stood where you stand.")
            };
        });
        Advance();
    }

    internal void OathEnd()
    {
        Say("Caelan","You remind me of someone I knew long ago.");
        Say("Traveller","Who?");
        Say("Caelan","Myself. Remember that you still have a choice.");
        Advance();
    }
}

internal sealed class OathTrial(Visit visit):Trial(visit)
{
    internal static readonly Vector2[] Stones={new(130,130),new(240,86),new(350,130)};
    internal static readonly int[] Sequence={1,0,2,1,2,0};
    /// <summary>The regular enemies of this hall.</summary>
    internal Horde Horde {get;private set;}
    internal float Clock,Arc;
    internal int Riddle,Round;
    internal bool Kneeling,Shattered;
    internal bool Echo=>Species=="Caelan" && !Shattered && Battle.Foes.Length>0 && Battle.Foes[0].Life is >0 and <=7.8f;
    internal bool Twins=>Species=="Twins";
    internal bool Lesson=>Species is "Glass" or "Wind";
    internal Vector2 Mark;
    internal readonly Vector2[] Intent=new Vector2[3];
    internal int First=-1;
    int Stone=>Array.FindIndex(Stones,p=>Vector2.Distance(World.Feet,p)<33);
    internal override string Prompt{
        get{
            if(Kneeling)return "Caelan";
            if(Lesson && Riddle<6 && !Battle.Cleared && Stone>=0)return Species=="Glass"?"Turn glass":"Light brazier";
            if(Species=="Caelan" && Battle.Cleared && !World.Progress.Armor && Vector2.Distance(World.Feet,new(155,140))<34)return "Caelan's armor";
            return "";
        }
    }

    internal override bool Use()
    {
        if(Kneeling){Kneeling=false;World.KnightSpeaks();return true;}
        if(Prompt=="Caelan's armor"){
            World.Award("armor");World.Progress.Armor=true;return true;
        }
        if(Lesson && !Battle.Cleared && Stone>=0){
            Riddle=Sequence[Riddle]==Stone?Riddle+1:0;
            if(Riddle==6)Battle.Foes[0].Life=0;
            return true;
        }
        return false;
    }
    internal override bool Peaceful=>Kneeling || Lesson;
    internal override void Begin()=>Kneeling=false;
    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):!Kneeling && !Lesson && (!Twins || First>=0);
    bool Heavy(Foe foe)=>foe==Battle.Foes[0] && (Twins || Species=="Sentinel");
    internal override bool LungeOnly(Foe foe)=>Horde!=null?Horde.Lunged(foe):Twins && First<0 && Heavy(foe);
    internal override bool Movable(Foe foe)=>Horde!=null?Horde.Movable(foe):Species!="Caelan" && !Lesson && !Heavy(foe);
    internal override void Start(bool cleared)
    {
        if(cleared || Species=="")return;
        if(CityFolk.Hall(World.Chamber.Name) is {} folk){Horde=Horde.InHall(World,1,folk);return;}
        if(Lesson){Battle.Foes=new[]{new Foe{Enemy=new(-200,-200),Life=1}};return;}
        Kneeling=Species=="Caelan";
        // His oath ends with a swing, never with a flame or a wave.
        if(Kneeling)Battle.LifeFloor=_=>Swinging?0:.1f;
        int count=Kneeling?1:Species=="Sentinel"?3:2;
        Battle.Foes=new Foe[count];
        for(int i=0;i<count;i++)Battle.Foes[i]=new Foe{
            Enemy=new(count==1?240:i==0?176:i==1?304:240,i==2?78:109),
            Life=Kneeling?12:Twins?4:Species=="Sentinel" && i==0?4:1.5f};
    }

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Battle.Cleared || Kneeling)return;
        Clock+=dt;
        if(Horde!=null){
            Horde.Tick(hero,gear,dt);
            if(Battle.Cleared)World.DropHeart(Battle.Foes[0].Enemy);
            return;
        }
        if(Lesson){
            if(Species=="Wind" && Clock%3>2.1f)
                {Battle.Push=new Vector2(26,0);Battle.PushTime=.08f;}
            return;
        }
        var lead=Battle.Foes[0];
        if(Species=="Caelan" && !Shattered && lead.Life<=3){
            Shattered=true;
            Arc=0;Battle.Shot=null;lead.Attack=0;
        }
        if(Echo && Arc>0){
            Arc=Math.Max(0,Arc-dt);
            if(Arc==0 && InEcho(hero.Feet))Hit(Mark);
        }
        for(int i=0;i<Battle.Foes.Length;i++){
            var f=Battle.Foes[i];
            if(f.Life<=0)continue;
            f.Flash=Math.Max(0,f.Flash-dt);
            var d=hero.Feet-f.Enemy;
            bool heavy=i==0 && !Shattered && (Twins || Species=="Sentinel");
            bool guard=heavy && First<0 && f.Attack<=0 && gear.Item(20)!="hammer";
            if(!guard && Strike(f,1,heavy?0:3) && f.Life==0){
                if(Battle.Cleared && Species!="Caelan")World.DropHeart(f.Enemy);
                if(Twins && First<0){First=i;Battle.Foes[1-i].Attack=1.1f;}
                continue;
            }
            if(f.Attack<=0){
                if(Battle.Unseen)continue;
                if(d.Length()<(heavy?116:66) && Battle.Starts(f,"charge")){
                    Intent[i]=Unit(d);
                    f.Attack=Shattered?2.05f:Species=="Caelan"?2.4f:2.5f;
                    if(Species=="Caelan"){
                        Round++;
                        if(Echo){Mark=hero.Feet;Arc=1;}
                    }
                }else if(Echo && Battle.Banned(f,"charge") && Battle.Starts(f,"echo")){
                    Round++;Mark=hero.Feet;Arc=1;f.Attack=1.25f;
                }else if(d.Length()>30)f.Enemy=Visit.FloorPoint(f.Enemy+Unit(d)*dt*(First>=0?70:42));
                continue;
            }
            f.Attack=Math.Max(0,f.Attack-dt);
            if(f.Attack is <=1.65f and >1.28f){
                f.Enemy=Visit.FloorPoint(f.Enemy+Intent[i]*dt*(heavy?232:96));
                if(Twins && i==0 && First==-1 && Vector2.Distance(f.Enemy,Battle.Foes[1].Enemy)<25){
                    Battle.Damage(Battle.Foes[1],Intent[i],1,16,true,mine:false);
                    if(Battle.Foes[1].Life==0)First=1;
                    f.Attack=1;
                }else if(d.Length()<(heavy?30:40)){
                    Hit(f.Enemy);f.Attack=1.25f;
                }
            }
        }
        if(Species=="Caelan" && Battle.Cleared){Arc=0;Battle.Shot=null;World.OathEnd();}
    }
    internal bool InEcho(Vector2 p)
    {
        var d=p-Mark;
        return (Round%6) switch{
            0=>Math.Abs(d.X)<14,
            1=>Math.Abs(d.Y)<12,
            2=>d.Length()<34,
            3=>d.Length() is >22 and <52,
            4=>Math.Abs(d.X+d.Y)<22,
            _=>Math.Abs(d.X)<32 && Math.Abs(d.Y)<26
        };
    }
}
