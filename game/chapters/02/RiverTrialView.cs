using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void RiverDetails()
    {
        if(visit.Challenge is HollowTrial hollow){RiverMotion(true);HollowScene(hollow);return;}
        if(visit.Challenge is HeartTrial heart){HeartScene(heart);return;}
        if(visit.Challenge is not RiverTrial t)return;
        bool wood=visit.Temple.Door=="grove";
        RiverMotion(wood);
        StoneAnswers(Math.Clamp(clock-lastLife,0,.05f));lastLife=clock;
        SanctumDetails(t);
        LaidThings();
        if(t.Lit){
            // A flash runs out from the lantern, then the ring stays while the light holds.
            float reach=Math.Min(1,(visit.Chamber.Enemy=="Knight"?2.8f-t.Light:RiverTrial.StaggerSeconds-t.Light)*5);
            frame.Glow((int)visit.Feet.X,(int)visit.Feet.Y-14,70,46,Canvas.Ink("ffd27a"),.45f*(1.2f-reach));
            for(int i=0;i<40;i++)
                Box((int)(visit.Feet.X+(20+35*reach)*Math.Sin(i*.157+clock)),(int)(visit.Feet.Y+(13+22*reach)*Math.Cos(i*.157+clock)),2,2,"ffe482");
        }
        var foes=visit.Hero.Fight.Foes;
        var standing=Furniture();
        bool briar=wood && visit.Chamber.Enemy=="Knight";
        if(t.Horde!=null)DrawHorde(t.Horde,(y,draw)=>standing.Add((y,draw)));
        else if(t.Pack!=null){
            foreach(var cloud in t.Pack.Clouds)DustCloud(cloud);
            foreach(var one in t.Pack.Pack)SpringLine(one);
            foreach(var one in t.Pack.Pack)if(one.Body.Life>0)standing.Add((one.Body.Enemy.Y,()=>WildCreature(one)));
        }else
        // From the back of the room to the front.
        foreach(int i in ByDepth(foes)){
            var foe=foes[i];
            if(foe.Life<=0 && briar){standing.Add((foe.Enemy.Y,()=>BriarHusk(foe)));continue;}
            if(foe.Life<=0)continue;
            if(briar){standing.Add((foe.Enemy.Y,()=>DrawBriarKnight(foe,t)));continue;}
            standing.Add((foe.Enemy.Y,()=>RiverCreature(foe,visit.Chamber.Enemy,t)));
        }
        if(wood)Coverings(standing);
        // Things at the same depth keep their order.
        for(int i=1;i<standing.Count;i++){
            var one=standing[i];int k=i;
            for(;k>0 && standing[k-1].Y>one.Y;k--)standing[k]=standing[k-1];
            standing[k]=one;
        }
        foreach(var (y,draw) in standing)Sorted(y,draw);
    }
    readonly List<int> depths=new();
    List<int> ByDepth(Foe[] foes)
    {
        depths.Clear();
        for(int i=0;i<foes.Length;i++){
            int k=depths.Count;
            while(k>0 && foes[depths[k-1]].Enemy.Y>foes[i].Enemy.Y)k--;
            depths.Insert(k,i);
        }
        return depths;
    }
}

static partial class Bestiary
{
    static partial void Elders()
    {
        Woodsworn();
        Add("Old Hollow",360,180,40,OldHollow);
        StarSwallower();
    }
}
