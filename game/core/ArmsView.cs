using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

// What the weapons leave in the world: fire, waves, the late cut, letters. The rules are in Rules/Arms.cs.
public partial class Room
{
    // Where the traveller stood in this frame. Everything here is placed from that point.
    (int X,int Y) stage;
    (int X,int Y) Staged(V at)=>(stage.X+(int)MathF.Round(at.X-visit.Hero.Feet.X),stage.Y+(int)MathF.Round(at.Y-visit.Hero.Feet.Y));

    /// <summary>State that shows on the weapon itself. Call this before the pose.</summary>
    void WakeWeapon()
    {
        bool held=visit.Hero.Fight!=null;
        HeldArt.Notches=visit.Progress.Deaths;
        HeldArt.Tide=held && visit.Hero.BreathOut;
        HeldArt.Heat=visit.Hero.WeaponHeat;
        HeldArt.Light=visit.Hero.Radiance;
    }

    /// <summary>Part of an oval on the ground, drawn as light.</summary>
    void Arc(int x,int y,float radius,float middle,float half,string color,float glow,int width=1,bool broken=false)
    {
        var ink=Canvas.Ink(color);
        for(float a=-half;a<=half;a+=.7f/radius){
            if(broken && ((int)(a*14+40)&3)==0)continue;
            for(int j=0;j<width;j++)
                frame.Tint(x+(int)(MathF.Cos(middle+a)*(radius-j)),y+(int)(MathF.Sin(middle+a)*(radius-j)*WeaponRig.Flat),ink,glow);
        }
    }

    /// <summary>Under the traveller: burning ground, and the line of the cut that is still coming.</summary>
    void ArmsGround()
    {
        if(visit.Hero.Fight is not {} fight)return;
        foreach(var ember in fight.Embers){
            var (x,y)=Staged(ember.At);
            float strong=Math.Clamp(ember.Left*1.6f,0,1);
            frame.Glow(x,y,(int)Encounter.EmberReach,(int)(Encounter.EmberReach*WeaponRig.Flat),Canvas.Ink("ff7a2c"),.55f*strong);
            Arc(x,y,Encounter.EmberReach,0,MathF.PI,"ffb04a",.7f*strong,2,true);
            for(int i=0;i<52;i++){
                float turn=i*2.4f,far=(Encounter.EmberReach-3)*MathF.Sqrt((i+.5f)/52),beat=(clock*2.2f+i*.37f)%1;
                int u=x+(int)(MathF.Cos(turn)*far),v=y+(int)(MathF.Sin(turn)*far*WeaponRig.Flat),tall=(int)((8+i%5)*(1-beat*.8f)*strong);
                if(tall<1)continue;
                Box(u-1,v-tall,3,tall,"d8401c");Box(u,v-tall-2,1,tall+1,"ffb04a");Box(u,v-tall/2,1,Math.Max(1,tall/2),"fff3a8");
            }
        }
        foreach(var echo in fight.Echoes){
            if(echo.Wait is <=0 or >.32f)continue;
            // The thin gold line. It closes from the far side.
            var (x,y)=Staged(echo.At);
            float near=1-echo.Wait/.32f,back=echo.Facing*MathF.PI/4+MathF.PI;
            Arc(x,y,Encounter.EchoReach,back,MathF.PI*(.25f+.75f*near),"ffd977",.45f+.5f*near);
        }
    }

    readonly System.Collections.Generic.Dictionary<Vector2I,int> strokes=new();
    /// <summary>Over everybody: waves, the second cut, letters and the small signs of each weapon.</summary>
    void ArmsLight()
    {
        var hero=visit.Hero;
        if(hero.Fight is not {} fight)return;
        var (x,y)=stage;
        IceLight(fight);
        BladeLight(fight,x,y);
        string weapon=visit.Gear.Item(Inventory.WeaponSlot);
        foreach(var wave in fight.Surges){
            var (u,v)=Staged(wave.At);
            float head=MathF.Atan2(wave.Way.Y,wave.Way.X),fade=Math.Clamp((Encounter.SurgeReach-wave.Flown)/40,.25f,1);
            int s=u-(int)(wave.Way.X*18),t=v-(int)(wave.Way.Y*18*WeaponRig.Flat);
            Color night=Canvas.Ink("0f1630"),deep=Canvas.Ink("1f5f96"),face=Canvas.Ink("46c4de"),bright=Canvas.Ink("9df2f6"),foam=Canvas.Ink("f4ffff");
            // One crest: a broken lip of foam, a face that is thickest in the middle, and a dark back that stands on the floor.
            strokes.Clear();
            for(float a=-.92f;a<=.92f;a+=.011f){
                float full=1-a*a/.85f,thick=8.4f*MathF.Pow(Math.Max(0,full),.7f),turn=head+a,lift=4+2.6f*full;
                float swell=.8f*MathF.Sin(clock*17+a*9);
                if(full<=0)continue;
                for(float j=0;j<=thick;j+=.6f){
                    float far=30-j+swell*(1-j/8.4f);
                    int px=s+(int)MathF.Round(MathF.Cos(turn)*far),py=t+(int)MathF.Round(MathF.Sin(turn)*far*WeaponRig.Flat);
                    // The foam runs along the lip, so its gaps move with the water.
                    float gap=MathF.Sin(a*13-clock*13)+.5f*MathF.Sin(a*29+clock*9);
                    int band=j<1.2f+Math.Max(0,gap)*1.6f?gap<-1.1f?3:4:j<3.2f?3:j<thick-2.2f?2:1;
                    int high=(int)MathF.Round(lift*(1-j/(thick+3)));
                    var at=new Vector2I(px,py-high);
                    if(!strokes.TryGetValue(at,out int old) || old<band)strokes[at]=band;
                }
            }
            foreach(var (at,band) in strokes){
                // The water touches the floor in one dark line.
                if(!strokes.ContainsKey(new(at.X,at.Y+1)))frame.Tint(at.X,at.Y+1,night,.6f*fade);
                frame.Tint(at.X,at.Y,band switch{1=>deep,2=>face,3=>bright,_=>foam},(band==1?.88f:.96f)*fade);
            }
            // Two thin ripples stay behind it.
            for(int i=1;i<3;i++){
                int back=18+6+i*8;
                Arc(u-(int)(wave.Way.X*back),v-(int)(wave.Way.Y*back*WeaponRig.Flat),30-i*4,head,.62f-i*.16f,i==1?"62dcec":"2c7cb0",(.75f-i*.2f)*fade,1,true);
            }
            // Drops leave the lip and fall back.
            for(int i=0;i<7;i++){
                float beat=(clock*2.6f+i*.41f)%1,a=head+(i-3)*.24f,far=30+beat*5,up=5+16*beat*(1-beat)*(1.2f-Math.Abs(i-3)*.2f);
                Box(s+(int)(MathF.Cos(a)*far),t+(int)(MathF.Sin(a)*far*WeaponRig.Flat-up),beat<.5f?2:1,beat<.5f?2:1,i%2==0?"f4ffff":"9deef6");
            }
        }
        foreach(var echo in fight.Echoes){
            float age=(echo.Age-Encounter.EchoWait)/.22f;
            if(echo.Wait>0 || age is <0 or >1)continue;
            // The cut runs round from behind.
            var (u,v)=Staged(echo.At);
            float front=echo.Facing*MathF.PI/4+MathF.PI+MathF.Tau*Math.Min(1,age*1.4f);
            // One band: it opens from a point within ten degrees and thins out to a hair at the tail.
            Color edge=Canvas.Ink("fffbe0"),bone=Canvas.Ink("f3dcae"),root=Canvas.Ink("c98a58");
            const float whole=2.4f;
            float reach=Encounter.EchoReach-2,ending=Math.Clamp((age-.35f)/.65f,0,1);
            strokes.Clear();
            for(float a=0;a<whole;a+=.009f){
                float part=a/whole,wide=a<.17f?1+5*a/.17f:1+5*MathF.Pow(1-part,1.15f);
                wide=Math.Max(1,wide*(1-.45f*ending));
                // As the light goes the tail parts into dashes.
                if(part>1-ending*.75f && (a*3.1f)%1<.2f+.5f*ending)continue;
                for(float j=0;j<wide;j+=.6f){
                    var at=new Vector2I(u+(int)MathF.Round(MathF.Cos(front-a)*(reach-j)),v-12+(int)MathF.Round(MathF.Sin(front-a)*(reach-j)*WeaponRig.Flat));
                    int tone=j<1.3f && part<.8f?2:j>wide*.62f?0:1;
                    if(strokes.TryAdd(at,tone))frame.Tint(at.X,at.Y,tone==2?edge:tone==1?bone:root,Math.Min(1,1.5f-part*.7f-ending*.9f));
                }
            }
        }
        foreach(var foe in fight.Foes.Where(f=>f.Life>0 && f.Letters>0)){
            var (u,v)=Staged(foe.Enemy);
            int n=Math.Min(foe.Letters,Encounter.Word),left=u-n*4;
            float glow=foe.Walked?.6f+.4f*MathF.Sin(clock*9):.9f;
            v-=56;
            for(int i=-1;i<n*8+1;i++)for(int row=-2;row<7;row++)frame.Tint(left+i,v+row,Canvas.Ink("0c1208"),.8f);
            if(foe.Walked)frame.Glow(u,v+3,26,11,Canvas.Ink("eaff9c"),.4f*glow);
            for(int i=0;i<n;i++)for(int row=0;row<5;row++)for(int j=0;j<5;j++)
                if(Letters[i][row][j]=='#')frame.Tint(left+i*8+j+1,v+row,Canvas.Ink(row<3?"fcffe0":"e0ff8a"),glow);
        }
        if(weapon=="maul" && hero.WeaponHeat>0){
            float hot=hero.WeaponHeat/5;
            frame.Glow(x,y-18,(int)(24+26*hot),(int)(16+18*hot),Canvas.Ink("ff9951"),.16f+.2f*hot);
            for(int i=0;i<hero.WeaponHeat*2;i++){
                float rise=(clock*.9f+i*.31f)%1;
                Box(x+(int)(MathF.Sin(i*2.3f+clock*2)*13),y-8-(int)(rise*34),rise<.6f?2:1,rise<.6f?2:1,rise<.35f?"fff3a8":rise<.7f?"ffa23c":"c44a24");
            }
        }
        if(weapon=="saber" && fight.Lurks(hero.Feet))
            // It hums for somebody that you can't see.
            for(int i=0;i<3;i++){
                float ring=(clock*1.1f+i/3f)%1;
                Arc(x,y-18,10+26*ring,0,MathF.PI,"9deee6",.7f*(1-ring),1,true);
            }
        if(weapon=="fang")
            // One glint for each second of waiting.
            foreach(float second in new[]{1f,2f}){
                float age=(hero.StillTime-second)/.3f;
                if(age is <0 or >1)continue;
                int far=(int)((second+2)*3*(1-age))+1;
                Box(x-far,y-30,far*2+1,1,"f2fffa");Box(x,y-30-far,1,far*2+1,"f2fffa");Box(x-1,y-31,3,3,"ffffff");
            }
        if(weapon=="hammer" && hero.SwingTime>0 && hero.OnBeat && hero.SwingProgress<.45f)
            // The air runs in to the dead star.
            for(int i=0;i<16;i++){
                float turn=i*MathF.Tau/16,far=76*(1-hero.SwingProgress/.45f)+10;
                int u=x+(int)(MathF.Cos(turn)*far),v=y-8+(int)(MathF.Sin(turn)*far*WeaponRig.Flat);
                Stroke(u,v,x+(int)(MathF.Cos(turn)*(far+9)),y-8+(int)(MathF.Sin(turn)*(far+9)*WeaponRig.Flat),1,i%2==0?"cfd9e4":"8f7fc4");
            }
    }
    // Five signs. They are not in any alphabet.
    static readonly string[][] Letters={
        new[]{".###.","#...#","..#..","..#..",".###."},
        new[]{"#.#.#",".###.","..#..",".#.#.","#...#"},
        new[]{"#...#","#.#.#","#####","..#..","..#.."},
        new[]{".###.","#.#.#",".###.","#...#",".#.#."},
        new[]{"..#..",".#.#.","#.#.#",".#.#.","..#.."}};

    /// <summary>With the hammer in hand, the hearts beat with it.</summary>
    int HeartBeat()=>visit.Gear.Item(Inventory.WeaponSlot)=="hammer" && visit.Hero.Fight is {Cleared:false} &&
        Math.Min(visit.Hero.Beat,1-visit.Hero.Beat)*StreetRun.BeatSeconds<=StreetRun.BeatWindow?1:0;
}
