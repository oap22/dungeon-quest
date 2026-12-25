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
        uint ink=Canvas.Bits(color);
        int weight=Canvas.Weight(glow);
        for(float a=-half;a<=half;a+=.7f/radius){
            if(broken && ((int)(a*14+40)&3)==0)continue;
            float c=MathF.Cos(middle+a),s=MathF.Sin(middle+a);
            for(int j=0;j<width;j++)
                frame.Tint(x+(int)(c*(radius-j)),y+(int)(s*(radius-j)*WeaponRig.Flat),ink,weight);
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
            // Three crests, the first one with foam.
            for(int i=0;i<3;i++){
                int s=u-(int)(wave.Way.X*(18+i*9)),t=v-(int)(wave.Way.Y*(18+i*9)*WeaponRig.Flat);
                Arc(s,t-4,30-i*3,head,.85f,i==0?"f4ffff":i==1?"62dcec":"2c7cb0",(.95f-i*.15f)*fade,i==0?3:5);
            }
            for(int i=0;i<6;i++){
                float a=head+(i-2.5f)*.32f,lift=3+3*MathF.Sin(clock*22+i*2);
                Box(u-(int)(wave.Way.X*18)+(int)(MathF.Cos(a)*30),v-(int)(wave.Way.Y*18*WeaponRig.Flat)+(int)(MathF.Sin(a)*30*WeaponRig.Flat)-3-(int)lift,2,2,i%2==0?"f4ffff":"9deef6");
            }
        }
        foreach(var echo in fight.Echoes){
            float age=(echo.Age-Encounter.EchoWait)/.22f;
            if(echo.Wait>0 || age is <0 or >1)continue;
            // The cut runs round from behind.
            var (u,v)=Staged(echo.At);
            float front=echo.Facing*MathF.PI/4+MathF.PI+MathF.Tau*Math.Min(1,age*1.4f);
            for(int i=0;i<14;i++)Arc(u,v-12,Encounter.EchoReach-2,front-i*.17f,.09f,i<3?"fffbe0":"ffc65c",(1-i/14f)*(1.1f-age),Math.Max(1,7-i/2));
        }
        foreach(var foe in fight.Foes.Where(f=>f.Life>0 && f.Letters>0)){
            var (u,v)=Staged(foe.Enemy);
            int n=Math.Min(foe.Letters,Encounter.Word),left=u-n*4;
            float glow=foe.Walked?.6f+.4f*MathF.Sin(clock*9):.9f;
            v-=56;
            for(int i=-1;i<n*8+1;i++)for(int row=-2;row<7;row++)frame.Tint(left+i,v+row,Canvas.Bits("0c1208"),Canvas.Weight(.8f));
            if(foe.Walked)frame.Glow(u,v+3,26,11,Canvas.Ink("eaff9c"),.4f*glow);
            int bright=Canvas.Weight(glow);
            for(int i=0;i<n;i++)for(int row=0;row<5;row++)for(int j=0;j<5;j++)
                if(Letters[i][row][j]=='#')frame.Tint(left+i*8+j+1,v+row,Canvas.Bits(row<3?"fcffe0":"e0ff8a"),bright);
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
