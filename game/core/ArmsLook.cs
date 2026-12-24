using Godot;
using System;
using System.IO;
using V=System.Numerics.Vector2;

public partial class Room
{
    static readonly string[] Arms={"sword","briar","rusty-sword","axe","hammer","trident","crescent","winter","saber","rapier",
        "thornlash","maul","fang","sting","starfall","dawnbringer","needle"};

    // QUEST_LOOK="outdir arms" draws every weapon through the live pose code in eight directions.
    // Columns run clockwise from east. Rows: idle, six moments of a swing, two running steps,
    // a swing on the run, then the signature action charging, full and released.
    // QUEST_LOOK="outdir armsfilm" saves every 60 fps frame of each weapon instead, 15 to a row.
    // Name weapons after either word to draw only those.
    void ArmsLook(string folder,bool film,string[] chosen)
    {
        const int wide=Outfit.Width,tall=144,across=15;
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
                        var cell=new Rect2I(200-wide/2,150-90,wide,tall);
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

    // QUEST_LOOK="outdir armsfight grove/1" shows the special work of each weapon against that hall's foes.
    // Each picture is one weapon: four moments, two to a row.
    void ArmsFight(string folder,string save,string hall)
    {
        // Seconds to wait first, whether to use the signature, number of blows, then the four moments after the last one began.
        (string Weapon,float Wait,bool Signature,int Blows,float Far,float[] At)[] scenes={
            ("rusty-sword",.2f,false,1,28,new[]{0,.12f,.16f,.3f}),("saber",.2f,true,1,60,new[]{0,.05f,.12f,.25f}),
            ("thornlash",.2f,true,1,80,new[]{0,.05f,.12f,.3f}),("axe",.2f,false,1,30,new[]{0,.26f,.32f,.42f}),
            ("hammer",.98f,false,1,70,new[]{0,.12f,.22f,.34f}),("maul",.2f,true,5,34,new[]{0,.1f,.5f,1.6f}),
            ("trident",.2f,false,1,70,new[]{.12f,.22f,.34f,.5f}),("fang",2.04f,false,1,28,new[]{0,.05f,.14f,.2f}),
            ("crescent",.2f,false,1,34,new[]{.3f,.66f,.78f,.85f}),("sting",.2f,false,6,18,new[]{0,.1f,.7f,1.4f}),
            ("winter",.2f,false,4,28,new[]{0,.02f,.04f,.5f}),("dawnbringer",.2f,true,4,30,new[]{0,.1f,.3f,.8f}),
            ("needle",.2f,false,1,44,new[]{0,.05f,.12f,.25f}),("sword",.2f,false,3,40,new[]{0,.1f,.18f,.3f}),("rapier",.2f,false,1,30,new[]{0,.06f,.12f,.25f}),("starfall",.2f,true,1,110,new[]{1.04f,1.12f,4f,6.9f})};
        foreach(var scene in scenes){
            visit=Visit.Peek(save,hall,new(210,150),true);
            mill=null;titleActive=paused=false;clock=7;
            Array.Fill(visit.Gear.Slots,"");
            visit.Gear.Slots[Inventory.WeaponSlot]=scene.Weapon;
            visit.Gear.Slots[Inventory.ClothingSlot]="cloak";
            visit.Progress.Deaths=3;visit.Progress.Traded=true;
            var foes=visit.Hero.Fight.Foes;
            for(int i=0;i<foes.Length;i++)foes[i].Life=20;
            // Foes hold still, so the picture shows the weapon and not a chase.
            visit.Hero.Fight.Pattern=(hero,gear,_)=>{foreach(var foe in foes)if(foe.Life>0){
                foe.Flash=Math.Max(0,foe.Flash-1f/60);
                visit.Hero.Fight.Strike(foe,hero,gear,V.Normalize(foe.Enemy-hero.Feet));
            }};
            visit.Hero.Fight.Movable=_=>true;
            void Place(){for(int i=0;i<foes.Length;i++)foes[i].Enemy=visit.Hero.Feet+new V(MathF.Cos(i*1.1f),MathF.Sin(i*1.1f))*(scene.Far+i*12);}
            void Run(float seconds){for(float t=0;t<seconds-.001f;t+=1f/60)StepPlayer(1f/60,V.Zero,V.Zero);}
            Place();
            StepPlayer(1f/60,V.UnitX,V.Zero);
            for(int blow=1;blow<=scene.Blows;blow++){
                if(blow>1 || scene.Wait<.9f)Place();
                Run(blow==1?scene.Wait:WeaponCombat.For(scene.Weapon).SwingSeconds+.1f);
                if(scene.Weapon=="winter" && blow==scene.Blows)Place();
                if(scene.Signature && blow==scene.Blows){
                    visit.Hero.SpecialHeld=scene.Weapon=="starfall";
                    visit.Hero.Special(visit.Gear);
                }else if(blow<scene.Blows || scene.Weapon!="sting")attack=true;
                StepPlayer(1f/60,V.Zero,V.Zero);
            }
            if(scene.Weapon=="starfall")foes[0].Pierced=true;
            var sheet=new Canvas(View.Width*2,View.Height*2);
            float now=0;
            for(int i=0;i<4;i++){
                Run(scene.At[i]-now);now=scene.At[i];
                if(now>1f)visit.Hero.SpecialHeld=false;
                // Winter's Edge: one hit, two hits, the ice, and the blow that breaks it.
                if(scene.Weapon=="winter" && i<3){foes[0].Frost=i+1;foes[0].Frozen=i==2?2:0;foes[0].SlowTime=2;}
                // The rapier gives a great blow back.
                if(scene.Weapon=="rapier" && i==1)(visit.Hero.Fight.Answer,visit.Hero.Fight.AnswerAge,visit.Hero.Fight.AnswerAt)=(4,.08f,foes[0].Enemy);
                // The last two pictures of Starfall: stars that go out, then a creature that falls in.
                if(scene.Weapon=="starfall" && i>1 && visit.Hero.Fight.Holes is [var hole,..]){
                    hole.Near=3.4f;
                    if(i==3){foes[0].Life=0;hole.Broken=true;hole.Splash=.45f;}
                }
                Render();
                sheet.BlitRect(frame,Canvas.Window,new(i%2*View.Width,i/2*View.Height));
            }
            sheet.SavePng(Path.Combine(folder,"fight-"+scene.Weapon+".png"));
        }
        GD.Print("PASS weapon fights drawn");
    }

    // QUEST_LOOK="outdir blades" shows where the last four weapons touch the story: tables, masks, rats and people.
    void BladesLook(string folder,string save)
    {
        void Shot(string name,Visit from,float before,Action<Visit> act,float after)
        {
            visit=from;mill=null;titleActive=paused=false;clock=7;
            Run(before);act?.Invoke(from);Run(after);
            Render();
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        void Run(float seconds){for(float t=0;t<seconds;t+=1f/60){visit.Hero.ChangeHealth(9);StepPlayer(1f/60,V.Zero,V.Zero);clock+=1f/60;}}
        Visit Still(string area,string weapon,V at)
        {
            var v=Visit.Trialled(area,weapon);
            v.Progress.Traded=true;v.PoseAt(at);
            return v;
        }
        Visit Story(string place,V at,string weapon)
        {
            var v=Visit.Peek(save,place,at,false);
            v.Gear.Slots[Inventory.WeaponSlot]=weapon;
            v.Progress.Needle=v.Progress.Traded=true;v.PoseAt(at);
            return v;
        }
        void Light(Visit v)=>v.Hero.OpenDawn();
        void Over(Visit v){foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;v.Progress.Clears.Add(v.Progress.Area);}
        foreach(var (hall,at) in new (string,V)[]{("market",new(245,270)),("homes",new(330,230)),("keep/5",new(240,190))}){
            Shot("dawn-"+hall.Replace('/','-')+"-before",Still(hall,"dawnbringer",at),.1f,null,0);
            Shot("dawn-"+hall.Replace('/','-'),Still(hall,"dawnbringer",at),.1f,Light,.25f);
        }
        Shot("needle-wall",Still("keep/5","sword",new(130,90)),.1f,Over,.4f);
        foreach(string hall in new[]{"keep/1","keep/2"})
            Shot("needle-mask-"+hall[^1],Still(hall,"needle",new(240,190)),.1f,v=>{
                var guard=(MaskedGuard)((RoyalTrial)v.Challenge).Horde.Pack.Find(f=>f is MaskedGuard);
                guard.Body.Enemy=v.Feet-new V(0,46);
                v.Hero.ChapterPose(v.Feet,6,false,0,0,v.Gear,false,default,true);
            },1.2f);
        Shot("rats-bow",Still("burrow/1","rapier",new(240,190)),2.5f,null,0);
        Shot("old-woman",Story("Inn",new(372,306),"rapier"),.1f,v=>v.Step(1f/60,V.Zero,true),0);
        Shot("empty-hook",Story("Store",new(300,205),"sword"),.1f,null,0);
        GD.Print("PASS moments of the last four weapons drawn");
    }
}

public sealed partial class Visit
{
    /// <summary>Puts the traveller here, with the back to the viewer, for art review.</summary>
    internal void PoseAt(V at){Feet=at;Hero.ChapterPose(at,6,false,0,0,Gear,false,default,false);Follow(1);}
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
