using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

// The signs of the warrior sword, the needle, the rapier and Dawnbringer. The rules are in Rules/Blades.cs.
public partial class Room
{
    readonly Dictionary<Image,Image> litBodies=new();
    /// <summary>The same shape, made of light.</summary>
    Image Lit(Image body)
    {
        if(litBodies.TryGetValue(body,out var lit))return lit;
        lit=Image.CreateEmpty(body.GetWidth(),body.GetHeight(),false,Image.Format.Rgba8);
        for(int y=0;y<body.GetHeight();y++)for(int x=0;x<body.GetWidth();x++){
            var c=body.GetPixel(x,y);
            if(c.A<.3f)continue;
            lit.SetPixel(x,y,Canvas.Ink("e09b3c").Lerp(Canvas.Ink("fffbe0"),Math.Clamp(c.Luminance*1.5f+.12f,0,1)));
        }
        return litBodies[body]=lit;
    }
    /// <summary>From 1 when the light opens to 0 when it is gone.</summary>
    float DawnLeft=>Math.Clamp(visit.Hero.Dawn/StreetRun.DawnSeconds*1.6f,0,1);

    /// <summary>A hidden foe in the light of Dawnbringer. Its door does not help it.</summary>
    void ShownBody(Fiend one)
    {
        string name=Bestiary.All.ContainsKey(one.Kind)?one.Kind:one.Art;
        var kind=Bestiary.All[name];
        int x=(int)one.Body.Enemy.X-cx,y=(int)one.Body.Enemy.Y-cy;
        float left=Math.Clamp(one.Body.Shown/StreetRun.DawnSeconds*1.8f,0,1);
        frame.Glow(x,y-20,40,38,Canvas.Ink("ffe178"),.55f*left);
        var body=one.Body.Flash>0?Flash(Model(name,HordePose(one),one.Aim.X>=0?1:-1).Body):Lit(Model(name,HordePose(one),one.Aim.X>=0?1:-1).Body);
        for(int j=0;j<kind.Height;j++)for(int i=0;i<kind.Width;i++){
            var ink=body.GetPixel(i,j);
            if(ink.A>0)frame.Tint(x-kind.Width/2+i,y-kind.Foot+j,ink,.92f*left);
        }
    }

    /// <summary>Somebody who was here all the time. The eyes are always on the traveller.</summary>
    /// <param name="sits">Only the upper half stands above the chair.</param>
    void LitGuest(int x,int foot,int tall,float strength,bool sits,int seed)
    {
        if(strength<=0)return;
        int head=Math.Max(3,tall/8),wide=Math.Max(4,tall/5),lean=(int)MathF.Round(MathF.Sin(seed*2.1f)*1.4f);
        frame.Glow(x,foot-tall*2/3,wide*3,tall*2/3,Canvas.Ink("ffe178"),.35f*strength);
        for(int j=0;j<tall;j++){
            int half=j<head*2?(int)MathF.Sqrt(Math.Max(0,head*head-(j-head)*(j-head))):Math.Min(wide,2+(j-head*2)*2);
            // Below the waist the light runs out.
            float fade=sits?1:Math.Clamp((tall-j)/(tall*.45f),.12f,1);
            for(int i=-half;i<=half;i++){
                bool edge=Math.Abs(i)==half || j==0;
                frame.Tint(x+i+(j<head*2?lean:0),foot-tall+j,Canvas.Ink(edge?"fffbe0":i<0?"ffe9a0":"f0c868"),(edge?.95f:.62f)*fade*strength);
            }
        }
        // It looks at you.
        int look=Math.Clamp((int)(visit.Feet.X-cx-x)/40,-1,1),down=visit.Feet.Y-cy>foot-tall/2?1:0;
        foreach(int side in new[]{-1,1}){
            int u=x+lean+look+side*Math.Max(1,head/2),v=foot-tall+head+down;
            frame.Tint(u,v,Canvas.Ink("1a1020"),strength);frame.Tint(u,v+1,Canvas.Ink("1a1020"),strength);
        }
    }
    /// <summary>The empty air was not empty. They stand in a row between the traveller and the wall.</summary>
    void Closer(int seed)
    {
        if(visit.Hero.Dawn<=0)return;
        int x=(int)visit.Hero.DawnAt.X-cx,y=(int)visit.Hero.DawnAt.Y-cy;
        for(int i=0;i<9;i++){
            float a=MathF.PI*(1.04f+i*.115f)+.05f*MathF.Sin(i*3.3f+seed);
            int u=x+(int)(MathF.Cos(a)*(92+i*13%9)),v=y+(int)(MathF.Sin(a)*(40+i*7%8));
            LitGuest(u,v,30+(i*5+seed)%4*4,DawnLeft,false,i+seed);
        }
    }

    /// <summary>The ring of light that runs out from Dawnbringer. It also burns where nobody fights.</summary>
    void DawnLight(int x,int y)
    {
        float left=visit.Hero.Dawn;
        if(left<=0)return;
        float age=1-left/StreetRun.DawnSeconds,far=StreetRun.DawnReach*Math.Min(1,age*5);
        frame.Glow(x,y-10,(int)far+12,(int)((far+12)*WeaponRig.Flat)+20,Canvas.Ink("fff0a8"),.62f*DawnLeft);
        Arc(x,y,far,0,MathF.PI,"fffbd6",.85f*DawnLeft,2);
        for(int i=0;i<26;i++){
            float a=i*2.4f,r=far*(.3f+.7f*((i*37%26)/26f)),rise=age*(14+i%5*4);
            Box(x+(int)(MathF.Cos(a)*r),y-(int)rise+(int)(MathF.Sin(a)*r*WeaponRig.Flat),i%3==0?2:1,2,i%2==0?"fffbd6":"ffe178");
        }
    }

    void BladeLight(Encounter fight,int x,int y)
    {
        var hero=visit.Hero;
        string weapon=visit.Gear.Item(Inventory.WeaponSlot);
        if(weapon=="dawnbringer")
            // One small light for each hit that is still saved.
            for(int i=0;i<hero.Radiance;i++){
                float a=clock*2.2f+i*MathF.Tau/3;
                int u=x+(int)(17*MathF.Cos(a)),v=y-24+(int)(6*MathF.Sin(a));
                frame.Glow(u,v,11,11,Canvas.Ink("ffe178"),.6f);
                Box(u-1,v-2,3,5,"ffe178");Box(u-2,v-1,5,3,"ffe178");Box(u-1,v-1,3,3,"fffbe0");
            }
        if(weapon=="needle" && hero.Shaken>0){
            // The hand shakes. The marks grow quiet together with it.
            float strong=Math.Clamp(hero.Shaken,0,1);
            int d=hero.Facing;
            int u=x+(int)(15*MathF.Cos(d*MathF.PI/4)),v=y-19+(int)(8*MathF.Sin(d*MathF.PI/4)),jump=(int)(clock*24)%2;
            foreach(int side in new[]{-1,1})for(int k=0;k<2;k++)for(int j=0;j<7;j++)
                frame.Tint(u+side*(8+k*4)+((j+jump&2)==0?0:1),v-3+j,Canvas.Ink(k==0?"f2ecff":"b9a8d8"),strong*(k==0?.95f:.65f));
        }
        if(hero.Falter>0)
            // Open to a blow: the guard is down, and the ring closes as it comes back.
            Arc(x,y,17,-MathF.PI/2,MathF.PI*Math.Clamp(hero.Falter/.5f,.08f,1),"ff9a8a",.8f,1,true);
        foreach(var foe in fight.Foes){
            if(foe.Pricked<=0)continue;
            // A clean hit is one thin line of light, with a gold thread behind it.
            var (u,v)=Staged(foe.Enemy);
            float t=1-foe.Pricked/Encounter.PrickSeconds;
            var way=V.Normalize(foe.Enemy-hero.Feet+new V(.01f,0));
            int reach=(int)(10+40*Math.Min(1,t*3));
            for(int k=-reach;k<=reach;k++){
                int a=u+(int)(way.X*k),b=v-26+(int)(way.Y*k*WeaponRig.Flat);
                frame.Tint(a,b,Colors.White,(1-t)*(1-Math.Abs(k)/(reach+1f)*.5f));
                if(k<0)frame.Tint(a,b+2+(int)(2*MathF.Sin(k*.5f)),Canvas.Ink("ffcf6a"),1-t);
            }
            for(int k=0;k<8;k++){float a=k*MathF.PI/4;Stroke(u+(int)(MathF.Cos(a)*(5+12*t)),v-26+(int)(MathF.Sin(a)*(5+12*t)),u+(int)(MathF.Cos(a)*(8+16*t)),v-26+(int)(MathF.Sin(a)*(8+16*t)),1,"fff3c0");}
        }
        if(weapon=="rapier" && fight.AnswerAge<.4f && fight.AnswerAt is {} at){
            // One ring for a small blow. A great blow comes back as three.
            var (u,v)=Staged(at);
            float t=fight.AnswerAge/.4f;
            int rings=(int)MathF.Ceiling(fight.Answer)-1;
            float toward=MathF.Atan2((y-v)/WeaponRig.Flat,x-u);
            // The face and the chest stay clear.
            void Dot(int a,int b,string hex,float glow)
            {
                bool over=Math.Abs(a-x)<13 && b<y-14 && b>y-48;
                frame.Tint(a,b,Canvas.Ink(hex),over?glow*.4f:glow);
            }
            var drawn=new HashSet<(int,int)>();
            for(int k=0;k<rings;k++){
                // Two arcs face each other across the blow. Each one is thickest in the middle.
                float radius=8+k*8+(20+6*rings)*t,strong=(1-.12f*k)*(1-t*t);
                drawn.Clear();
                for(int half=-1;half<2;half+=2)for(float a=-.96f;a<=.96f;a+=.5f/radius)for(int j=0;j<(Math.Abs(a)<.6f?2:1);j++){
                    float turn=toward+half*MathF.PI/2+a;
                    int px=u+(int)MathF.Round(MathF.Cos(turn)*(radius-j)),py=v-20+(int)MathF.Round(MathF.Sin(turn)*(radius-j)*WeaponRig.Flat);
                    if(drawn.Add((px,py)))Dot(px,py,j==0?"fffff2":"ffe08a",strong*(Math.Abs(a)>.75f?.65f:1));
                }
            }
            // The thrust: a thin tail at the hand, a point at the foe.
            float dx=u-x,dy=v-y,span=MathF.Sqrt(dx*dx+dy*dy);
            drawn.Clear();
            for(float r=8;r<span+7 && span>1;r+=.5f){
                float part=r/(span+7),w=(part<.8f?.3f+2*part:(1-part)*9.5f)*(1-t*.7f);
                if(part<t*.9f)continue;
                for(float k=-w;k<=w;k+=.5f){
                    int px=(int)MathF.Round(x+dx/span*r-dy/span*k),py=(int)MathF.Round(y-22+dy/span*r+dx/span*k);
                    if(drawn.Add((px,py)))Dot(px,py,Math.Abs(k)<w*.55f?"ffffff":"ffe9b0",Math.Min(1,1.3f-t));
                }
            }
        }
    }
}
