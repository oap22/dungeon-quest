using Godot;
using System;
using System.Linq;

public partial class Room
{
    void DrawBattle(int x,int y)
    {
        var fight=visit.Hero.Fight;
        int ox=cx,oy=cy;
        cx=cy=0;
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==1)MillDetails();
        if(fight==null){DrawEquipped(x,y);cx=ox;cy=oy;return;}
        bool drawn=false;
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room>=4){
            SanctuaryFloor();
            if(visit.Shrine is Sanctuary shrine){
                if(shrine.Phase!=Sanctuary.Move.Quiet && Sanctuary.Body.Y>y){
                    DrawEquipped(x,y);
                    drawn=true;
                }
                Aldren(shrine);
            }
            if(visit.NearSpring)Prompt("Take the Relic of Spring",Foot(249));
        }
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room is 3 or 4 && fight.Cleared)
            Box(224,35,33,32,"141225");
        if(visit.Map==Visit.Place.Mill)MillDetails();
        if(visit.Folk!=null){(cx,cy)=(ox,oy);MillRoadGround(visit.Folk);cx=cy=0;}
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==2 && visit.Toad is {} toad){
            DrawToad(toad);
            DrawFirstLoot(ox,oy);
            DrawEquipped(x,y);
            DrawNearer();
            if(fight.Shot is Bolt flying)DrawShot(flying,ox,oy);
            if(fight.Impact>0)Clash(x,y,fight);
            cx=ox;cy=oy;
            return;
        }
        foreach(var foe in fight.Foes.Where(f=>f.Life>0).OrderBy(f=>f.Enemy.Y)){
            if(!drawn && foe.Enemy.Y-oy>y){DrawEquipped(x,y);drawn=true;}
            if(visit.Map==Visit.Place.Mill && visit.Mill.Room>=4){
                if(visit.Mill.Room==4)Rootling(foe);
                continue;
            }
            bool wing=fight.Gallery, boss=fight.IsBoss(foe);
            bool small=visit.Map==Visit.Place.Riverside;
            if(wing || small){
                (cx,cy)=(ox,oy);
                if(wing)WindowMoth(foe,fight,small);else MillRoadFoe(foe);
                cx=cy=0;
                continue;
            }
            string id=small?"riverwing":wing?"gloamwing":boss?"mudbell":"crab";
            int size=small?48:wing||boss?80:52;
            if(!art.ContainsKey(id)){
                Load(id,ProjectSettings.GlobalizePath(wing?"res://art/gloamwing.png":"res://art/mudbell.png"));
                var sheet=art[id];
                sheet.Resize(sheet.GetWidth()/128*size,sheet.GetHeight()/128*size,Image.Interpolation.Nearest);
                art[id+"-hurt"]=Struck(sheet);
            }
            float recoil=Math.Clamp((foe.Flash-.06f)/.1f,0,1);
            var feet=foe.Enemy-foe.Recoil*recoil*recoil;
            int px=(int)feet.X-ox,py=(int)feet.Y-oy;
            if(px<View.Left-40 || px>=View.Right+40 || py<View.Top || py>=View.Bottom+60)continue;
            int pose=(int)(clock*16)%8;
            if(wing){
                if(foe.Attack<Encounter.PauseSeconds)
                    pose=16+Math.Min(15,(int)(16*(1-foe.Attack/Encounter.PauseSeconds)));
            }else if(foe.Attack>Encounter.Recovery)
                pose=8+(int)(11*(1-(foe.Attack-Encounter.Recovery)/Encounter.Windup));
            else if(foe.Attack>0)pose=19+(int)(9*(1-foe.Attack/Encounter.Recovery));
            int bob=wing?(int)(2*Math.Sin(clock*8)):0,rise=size*4/5+bob;
            var cell=new Rect2I(pose*size,(foe.Facing+2)%8*size,size,size);
            if(wing)frame.Contact(px+3,py,size/6-bob/2,size/18,.4f);
            else{
                frame.Cast(art[id],cell,new(px-size/2,py-size*4/5),size*4/5+2,.32f,.45f);
                frame.Contact(px,py,boss?22:14,boss?6:4,.5f);
            }
            Stamp(foe.Flash>.09f?id+"-hurt":id,px-size/2,py-rise,cell);
            if(foe.Flash>0){
                if(!wing)Dust(px,py,1-foe.Flash/.16f,0);
                Burst(px,py-size*3/10,foe.Flash/.16f,foe.HeavyHit);
            }
            float part=foe.Life/(small?3:fight.Stats(foe).Health);
            if(boss)BossBar(part,"efa549",foe.Flash>0);
            else if(part<1)LifeBar(px,py-(wing?size*4/5-2:size/2+6),part,foe.Flash>0);
        }
        DrawFirstLoot(ox,oy);
        if(!drawn)DrawEquipped(x,y);
        if(fight.Shot is Bolt shot)DrawShot(shot,ox,oy);
        if(fight.Impact>0)Clash(x,y,fight);
        cx=ox;cy=oy;
    }

    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    static Image Struck(Image sheet)
    {
        var from=Canvas.Read(sheet);
        var copy=new uint[from.Pixels.Length];
        uint white=Canvas.Bits("fff3c8");
        int weight=Canvas.Weight(.66f);
        for(int i=0;i<copy.Length;i++){
            uint p=from.Pixels[i];
            copy[i]=p>>24!=0?Canvas.Mix(p,white,weight):p;
        }
        return Canvas.Finish(new(copy,from.Width,from.Height));
    }
    /// <summary>Green thorns from the Briar Blade, with a trail of leaves.</summary>
    void ThornFlight(int x,int y)
    {
        if(visit.Hero.Fight is not {} fight)return;
        foreach(var thorn in fight.Thorns){
            int a=x+(int)(thorn.At.X-visit.Hero.Feet.X),b=y+(int)(thorn.At.Y-visit.Hero.Feet.Y)-13;
            float u=thorn.Way.X,v=thorn.Way.Y;
            frame.Contact(a,b+13,6,2,.35f);
            frame.Glow(a,b,16,12,Canvas.Ink("9be070"),.4f);
            Stroke(a-(int)(u*13),b-(int)(v*13),a+(int)(u*12),b+(int)(v*12),6,"16291f");
            Stroke(a-(int)(u*12),b-(int)(v*12),a+(int)(u*9),b+(int)(v*9),4,"4c9a68");
            Stroke(a-(int)(u*4),b-(int)(v*4),a+(int)(u*11),b+(int)(v*11),2,"f0ffd8");
            for(int i=1;i<4;i++){
                float t=i*7+clock*40%7;
                Box(a-(int)(u*(t+10)+v*4*MathF.Sin(t+clock*20)),b-(int)(v*(t+10)-u*4*MathF.Sin(t+clock*20)),2,2,i==1?"a8dc8c":i==2?"4c9a68":"2a5a4a");
            }
        }
    }
    /// <summary>Dust where a heavy weapon lands. The blade draws its own trail in Outfit.</summary>
    void Landing(int x,int y)
    {
        var hero=visit.Hero;
        string weapon=visit.Gear.Item(Inventory.WeaponSlot);
        if(hero.SwingTime<=0 || weapon is "" or "starfall")return;
        var blade=WeaponCombat.For(weapon);
        float t=(hero.SwingProgress-.5f)/.4f;
        if(!WeaponRig.Slams(weapon) || t is <0 or >=1)return;
        float head=hero.SwingFacing*MathF.PI/4,reach=Math.Clamp(blade.Range*.8f,24,46);
        int u=x+(int)(MathF.Cos(head)*reach),v=y+(int)(MathF.Sin(head)*reach*.6f);
        Dust(u,v,t,0);
        // The ground cracks outward across the width that the blow covers.
        float half=MathF.Acos(blade.ArcCosine),r=reach*(.75f+.3f*t);
        uint ink=Canvas.Bits(weapon=="maul"?"ffb04a":"fff3c8");
        int weight=Canvas.Weight(.8f*(1-t));
        for(float a=-half;a<=half;a+=.02f){
            if(((int)(a*18)&3)==0)continue;
            frame.Tint(x+(int)(MathF.Cos(head+a)*r),y+(int)(MathF.Sin(head+a)*r*.6f),ink,weight);
        }
    }
    void DrawShot(Bolt shot,int ox=0,int oy=0)
    {
        int x=(int)shot.Position.X-ox,y=(int)shot.Position.Y-oy;
        var way=shot.Direction;
        string[] ink=shot.Reflected?new[]{"1c3f7a","2f86d8","74dcff","f2ffff"}:new[]{"7a1e2c","e04a28","ffa23c","fff6c4"};
        frame.Contact(x,y,5,2,.4f);
        frame.Glow(x,y-6,24,14,Canvas.Ink(ink[2]),.5f);
        y-=20;
        for(int i=7;i>0;i--){
            int r=Math.Max(1,(8-i)/2),sway=(int)(1.6f*MathF.Sin(clock*30+i*1.7f));
            int u=x-(int)(way.X*i*3.2f)-(int)(way.Y*sway),v=y-(int)(way.Y*i*3.2f)+(int)(way.X*sway);
            Oval(u,v,r,r,ink[i>4?0:i>2?1:2]);
        }
        Oval(x,y,6,6,ink[0]);Oval(x,y,5,5,ink[1]);Oval(x-1,y-1,4,4,ink[2]);Oval(x-1,y-1,2,2,ink[3]);
    }
    // A guard throws a bright curved edge. A wound throws red sparks.
    void Clash(int x,int y,Encounter fight)
    {
        float left=Math.Clamp(fight.Impact/Encounter.ProtectionSeconds,0,1),age=1-left;
        float way=fight.GuardFacing*MathF.PI/4;
        if(fight.Blocked){
            for(int i=-14;i<=14;i++){
                float a=way+i*.065f,r=19+7*age;
                int thick=(int)((3-Math.Abs(i)/5)*left+.6f);
                for(int j=0;j<=thick;j++)
                    Box(x+(int)((r-j)*MathF.Cos(a)),y-20+(int)((r-j)*MathF.Sin(a)*.9f),2,1,j==0?"f4ffff":left>.5f?"96e8ff":"4a9ed0");
            }
        }
        for(int i=0;i<9;i++){
            float a=fight.Blocked?way+(i-4)*.3f:i*.7f,far=(fight.Blocked?22:9)+age*(12+i%3*5);
            int u=x+(int)(far*MathF.Cos(a)),v=y-20+(int)(far*MathF.Sin(a)*.85f+age*age*9);
            int size=age<.55f?2:1;
            Box(u,v,size,size,fight.Blocked?age<.4f?"f4ffff":"8fdcff":age<.4f?"ffd9a0":"e8453c");
        }
    }
}
