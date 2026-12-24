using Godot;
using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    static readonly string[] Arms={"sword","briar","rusty-sword","axe","hammer","trident","crescent","winter","saber","rapier",
        "thornlash","maul","fang","sting","starfall","dawnbringer"};

    // QUEST_LOOK="outdir arms" draws every weapon through the live pose code in eight directions.
    // Columns run clockwise from east. Rows: idle, six moments of a swing, two running steps,
    // a swing on the run, then the signature action charging, full and released.
    // QUEST_LOOK="outdir armsfilm" saves every 60 fps frame of each weapon instead, 15 to a row.
    // Name weapons after either word to draw only those.
    void ArmsLook(string folder,bool film,string[] chosen)
    {
        const int wide=136,tall=112,across=15;
        var watch=new System.Diagnostics.Stopwatch();
        int drawn=0;
        cx=cy=0;
        foreach(string weapon in chosen.Length>0?chosen:Arms){
            float swing=WeaponCombat.For(weapon).SwingSeconds;
            bool special=WeaponCombat.For(weapon).SpecialSeconds>0,charged=WeaponCombat.For(weapon).Charged;
            float hold=charged?WeaponCombat.For(weapon).ChargeSeconds+.2f:0;
            // Idle, swing, run, swing on the run, stop, signature.
            const float attack=.4f,run=1.4f,runAttack=2.2f,stop=3.2f,signature=3.5f;
            float end=special?signature+hold+1:stop+.3f;
            float[] moments=film?null:new[]{.2f,attack+.13f*swing,attack+.3f*swing,attack+.42f*swing,
                attack+.52f*swing,attack+.64f*swing,attack+.86f*swing,run+.4f,run+.6f,
                runAttack+.45f*swing,signature+Math.Max(.05f,hold*.4f),signature+Math.Max(.12f,hold-.02f),signature+hold+(charged?.08f:.13f)};
            int count=film?(int)(end*60):moments.Length;
            var page=film?new Canvas(wide*4*across,tall*2*((count+across-1)/across)):new Canvas(wide*8,tall*count);
            for(int d=0;d<8;d++){
                visit=Visit.Posing(weapon,new(200,150));
                var gear=visit.Gear;
                clock=0;
                float travel=0;
                int shot=0;
                bool swung=false,again=false,used=false;
                for(int tick=0;shot<count;tick++){
                    float now=tick/60f;
                    if(film?tick>0:now>=moments[shot]){
                        frame.Fill(new Color("55625a"));
                        watch.Start();
                        DrawEquipped(200,150);
                        watch.Stop();
                        drawn++;
                        DrawSignature();
                        var cell=new Rect2I(200-wide/2,150-74,wide,tall);
                        page.BlitRect(frame,cell,film?new((shot%across*4+d%4)*wide,(shot/across*2+d/4)*tall):new(d*wide,shot*tall));
                        shot++;
                        if(!film)tick--; // Two moments may share one tick.
                        if(!film)continue;
                    }
                    bool moving=now>=run && now<stop;
                    if(moving)travel+=1.75f;
                    bool hit=!swung && now>=attack || !again && now>=runAttack;
                    if(now>=attack)swung=true;
                    if(now>=runAttack)again=true;
                    visit.Hero.SpecialHeld=now>=signature && now<signature+hold;
                    if(special && !used && now>=signature){visit.Hero.Special(gear);used=true;}
                    visit.Hero.ChapterPose(visit.Feet,d,moving,travel,1f/60,gear,false,default,hit && weapon!="starfall");
                    clock+=1f/60;
                }
            }
            page.SavePng(Path.Combine(folder,weapon+".png"));
        }
        GD.Print($"PASS arms review, {watch.Elapsed.TotalMilliseconds/drawn:F2} ms for each traveller");
    }
}

public sealed partial class Visit
{
    /// <summary>A traveller on an empty stage, holding one weapon, for art review.</summary>
    internal static Visit Posing(string weapon,V feet)
    {
        var v=new Visit{Feet=feet,Camera=V.Zero};
        Array.Fill(v.Gear.Slots,"");
        v.Gear.Slots[Inventory.WeaponSlot]=weapon;
        v.Gear.Slots[Inventory.ClothingSlot]="cloak";
        return v;
    }
}
