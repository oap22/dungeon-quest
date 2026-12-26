using Godot;
using System;
using System.Runtime.CompilerServices;
using V=System.Numerics.Vector2;

/// <summary>Everything that the walls and the floor of a hall depend on. The masks go north, south, west, east.</summary>
/// <param name="Taken">The find of this hall is in the pack.</param>
/// <param name="Cut">One bit for each fitting that has burned away.</param>
readonly record struct HallFacts(string Area,int Open,int Hidden,bool Taken,bool West,bool East,bool Cleared,bool Blessed,bool Furnished,bool Secret,ulong Cut);
/// <summary>A hall as its painters see it. It never changes, so another thread can paint from it.</summary>
internal sealed class HallLook(HallFacts facts)
{
    internal readonly string Area=facts.Area;
    internal readonly Visit.Hall Chamber=Visit.Indoor(facts.Area).Hall;
    internal readonly Visit.Site Temple=Visit.Indoor(facts.Area).Site;
    internal readonly Visit.District Current=Visit.Country(facts.Area);
    internal readonly bool Blessed=facts.Blessed,Cleared=facts.Cleared,Furnished=facts.Furnished;
    int Way(string id)=>id==Current.North?1:id==Current.South?2:id==Current.West?4:id==Current.East?8:0;
    internal bool PassageOpen(string id)=>(facts.Open&Way(id))!=0;
    internal bool Hidden(string id)=>(facts.Hidden&Way(id))!=0;
    internal bool Marked(string id)=>Visit.Marked(id);
    internal bool Has(string item)=>item==Chamber.Object?facts.Taken:item switch{"West brazier"=>facts.West,"East brazier"=>facts.East,_=>throw new ArgumentException(item)};
    internal System.Collections.Generic.IEnumerable<Visit.Fitting> Fittings
    {
        get {
            if(Visit.Layouts.TryGetValue(Area,out var all))
                for(int i=0;i<all.Length;i++)if((facts.Cut>>i&1)==0)yield return all[i];
        }
    }
}

public partial class Room
{
    static partial void PaintHall(RiverPaint paint,HallLook visit);
    // Bakes of the other chapters for a hall that somebody is about to enter.
    partial void ThirdAhead(string area);
    partial void FourthAhead(string area);
    partial void IceAhead(string area);
    partial void RiverDetails();
    partial void ThirdDetails();
    partial void WealdShot(Bolt shot,ref bool drawn);
    partial void FourthDetails();
    partial void FifthDetails();
    partial void SecretDetails();
    // The painted hall, and the same hall with its light on it. The second one is what the player sees.
    Canvas hallShell,hallLit;
    Several<HallFacts,(Canvas Shell,Canvas Lit)> hallBaked;
    void Drop((Canvas Shell,Canvas Lit) hall)
    {
        if(hall.Lit==hallLit)return;
        Canvas.Retire(hall.Lit);
        if(hall.Shell!=hall.Lit)Canvas.Retire(hall.Shell);
    }
    HallFacts HallNow()
    {
        var hall=visit.Chamber;
        var here=visit.Current;
        bool Open(string id)=>id!="" && visit.PassageOpen(id);
        int open=(Open(here.North)?1:0)|(Open(here.South)?2:0)|(Open(here.West)?4:0)|(Open(here.East)?8:0);
        int hidden=(visit.Hidden(here.North)?1:0)|(visit.Hidden(here.South)?2:0)|(visit.Hidden(here.West)?4:0)|(visit.Hidden(here.East)?8:0);
        return new(visit.Progress.Area,open,hidden,visit.Has(hall.Object),visit.Has("West brazier"),visit.Has("East brazier"),
            visit.Hero.Fight.Cleared,visit.Progress.Blessed,visit.Furnished,visit.Challenge is SecretTrial,visit.BurnedAway);
    }
    static (Canvas,Canvas) BakeHall(HallFacts facts)
    {
        var look=new HallLook(facts);
        var hall=look.Chamber;
        // Shell covers the whole window first.
        var paint=RiverPaint.On(Canvas.Raw(),107+hall.X*37+hall.Y*179).Shell(look);
        if(facts.Secret)paint.Secret(look);
        PaintHall(paint,look);
        Canvas lit=paint.Finish(),shell=lit;
        // Only the furniture of the sanctum is drawn a second time, without the light.
        if(look.Temple.Door=="grove"){shell=Canvas.Raw();shell.Blit(lit);}
        Shaft(lit,look.Temple.Door);
        return (shell,lit);
    }
    /// <summary>A picture of a hall. While the fade hides everything, another thread paints it, and the old one stays in its place.</summary>
    TMade Veiled<TFacts,TMade>(Several<TFacts,TMade> halls,TFacts now,TMade old) where TFacts:struct,IEquatable<TFacts>
    {
        if(!art.Eager || visit.Darkness<1 || halls.Shows(now))return halls.For(now);
        halls.Promise(now,art);
        return old;
    }
    /// <summary>What stands in for the first hall. It is solid, or the black of the fade would let something through.</summary>
    static Canvas Night()
    {
        var night=new Canvas();
        Array.Fill(night.Pixels,0xff000000u);
        return night;
    }
    void LightMasonry()
    {
        Shaft(frame,visit.Temple.Door);
        Motes();
    }
    // The step of light on every pixel of the beam, from View.Top down. The beam lies the same in every hall.
    static readonly (int From,byte[] Steps)[] beam=Beam();
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static (int,byte[])[] Beam()
    {
        // Below 250 rows the light is gone.
        var rows=new (int,byte[])[Math.Min(View.Height,250)];
        for(int i=0;i<rows.Length;i++){
            int y=View.Top+i,from=Math.Max(View.Left,(int)(y*.55f+38)),to=Math.Min(View.Right,(int)(y*.55f+134));
            float fade=Math.Max(0,1-i/250f);
            // Two grains take turns along a row.
            float even=(y&1)*3*.25f,odd=(2+(y&1)*3&3)*.25f;
            var steps=new byte[to-from];
            for(int x=from;x<to;x++){
                float across=(x-y*.55f-86)/46,strength=Math.Max(0,1-across*across)*fade;
                // The sum is never below zero, so the whole part is the floor.
                steps[x-from]=(byte)(strength*5+((x&1)==0?even:odd));
            }
            rows[i]=(from,steps);
        }
        return rows;
    }
    /// <summary>One shaft falls from the upper left in three flat steps. The ground under it is solid.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Shaft(Canvas hall,string door)
    {
        var tint=new Color((uint)HallStone.For(door).Light<<8);
        // The strength is always one of a few steps. The first one is no light at all.
        Span<uint> inks=stackalloc uint[8];
        for(int i=1;i<inks.Length;i++)inks[i]=Canvas.Bits(new Color(tint,.15f*Math.Min(1,i/5f)));
        inks[0]=0;
        for(int i=0;i<beam.Length;i++){
            var (from,steps)=beam[i];
            var row=hall.Pixels.AsSpan(i*View.Width+from-View.Left,steps.Length);
            for(int x=0;x<row.Length;x++){
                uint ink=inks[steps[x]&7],a=ink>>24;
                row[x]=Canvas.Mix(row[x],ink,(int)(a+(a>>7)));
            }
        }
    }
    void Motes()
    {
        for(int i=0;i<18;i++){
            int y=48+(i*37+(int)(clock*4))%103;
            if(Math.Sin(clock+i)>.2)Box(78+y*11/20+(i*17)%43,y,1,1,"b39b76");
        }
    }

    void DrawHall()
    {
        var hall=visit.Chamber;
        var now=HallNow();
        hallBaked??=new(2,BakeHall,Drop);
        // Nobody painted this hall ahead. Its other layers start on other threads, next to this one.
        if(!hallBaked.Shows(now)){ThirdAhead(now.Area);FourthAhead(now.Area);}
        (hallShell,hallLit)=Veiled(hallBaked,now,(hallShell??Night(),hallLit??Night()));
        frame.Blit(hallLit);
        Motes();
        DrawSpoils();
        DrawWindows();
        if(!visit.Challenge.SortsFurniture)foreach(var (y,draw) in Furniture())Sorted(y,draw);
        RiverDetails();
        ThirdDetails();
        FourthDetails();
        FifthDetails();
        SecretDetails();
        if(visit.Leaves)WayOut();
        if(visit.heart is V h){
            int x=(int)h.X,y=(int)h.Y;
            frame.Contact(x,y,7,2,.45f);
            Heart(x-5,y-13+(int)(2*Math.Sin(clock*4)),1);
        }
        Hero();
        if(visit.Hero.Fight.Shot is Bolt bolt){
            bool drawn=false;
            WealdShot(bolt,ref drawn);
            if(drawn){}else if(hall.Enemy=="Archer")DrawArrow(bolt);else DrawShot(bolt);
        }
        DrawHealth();
        NamePlate(hall.Name);
    }
    /// <summary>Seconds until the lantern is ready, or -1 where it has no use.</summary>
    float LanternWait()
    {
        // The last hall's challenge stays in memory on the road.
        if(visit.Map!=Visit.Place.Country || visit.Chamber==null)return -1;
        if(visit.Challenge is SecretTrial {Lantern:true} secret && !visit.Hero.Fight.Cleared)return secret.Recharge;
        float wait=-1;
        RiverLantern(ref wait);
        return wait;
    }
    partial void RiverLantern(ref float wait);
    // A pool of light where the relic lay. It leads back to the road.
    void WayOut()
    {
        frame.Glow(240,126,44,26,Canvas.Ink("bff5ff"),.4f+.08f*MathF.Sin(clock*3));
        for(int i=0;i<26;i++){
            float p=(clock*.5f+i/26f)%1,a=i*2.4f;
            int x=240+(int)(20*MathF.Cos(a+clock)),y=132+(int)(8*MathF.Sin(a+clock))-(int)(p*46);
            Box(x,y,p<.5f?2:1,3,p<.35f?"ffffff":p<.7f?"bff5ff":"6fb8d8");
        }
        Ring(new(240,130),24,"e6fdff");Ring(new(240,130),19,"8fd8ee");
    }
}
