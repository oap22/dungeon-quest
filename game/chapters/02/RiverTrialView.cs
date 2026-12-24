using System;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    int wyrmSide=1;
    partial void RiverDetails()
    {
        if(visit.Challenge is HollowTrial hollow){RiverMotion(true);HollowScene(hollow);return;}
        if(visit.Challenge is not RiverTrial t)return;
        bool wood=visit.Temple.Door=="grove";
        RiverMotion(wood);
        StoneAnswers(Math.Clamp(clock-lastLife,0,.05f));lastLife=clock;
        SanctumDetails(t);
        LaidThings();
        if(t.Serpent){
            for(int i=0;i<4;i++){
                var p=RiverTrial.Outlets[i];
                int a=(int)p.X,b=(int)p.Y;
                bool wet=t.Valve==i && t.Alive,hot=t.Outlet==i && t.Alive;
                frame.BlendRect(Model("Vent",new(0,wet?1:hot?2:t.Alive?0:3),1).Body,new(0,0,64,52),new(a-32,b-26));
                if(wet || hot)frame.Glow(a,b,46,30,Canvas.Ink(wet?"5fd8ff":"ff7a2c"),.4f);
                if(t.Alive && (wet || t.Opening>0 && hot))
                    for(int j=0;j<14;j++){
                        float rise=(t.Clock*1.8f+j*.37f)%1;
                        int u=a-14+j*5%29,v=b-(int)(rise*30),r=rise<.4f?3:2;
                        Box(u-r,v-r,r*2,r*2-1,rise<.4f?"d9fbff":"8fd3e4");Box(u-r+1,v-r-1,r,1,"ffffff");
                    }
            }
        }
        if(t.Alive && t.Serpent && t.Clock<t.Warning+.25f){
            // Sample the actual hit test along the boundary, including the safe strip.
            for(int x=Arena.Left;x<=Arena.Right;x+=3)for(int y=Arena.Top;y<=Arena.Bottom;y+=3){
                if(!t.Threat(new V(x,y)))continue;
                if(!t.Threat(new V(x-3,y)) || !t.Threat(new V(x+3,y)) ||
                   !t.Threat(new V(x,y-3)) || !t.Threat(new V(x,y+3)))
                    Box(x,y,2,2,t.Clock<t.Warning?"ffb950":"fff2a4");
            }
            var scatter=new Random(83);
            for(int a=Arena.Left+2;a<=Arena.Right;a+=13)for(int b=Arena.Top+2;b<=Arena.Bottom;b+=13){
                int x=a+scatter.Next(5),y=b+scatter.Next(6);
                int lean=scatter.Next(-5,6),length=scatter.Next(6,15);
                if(y>Arena.Bottom || !t.Threat(new V(x,y)))continue;
                bool rise=t.Clock>=t.Warning;
                string core=t.Late?"ff89ea":"ff8537";
                if(!rise){
                    Stroke(x-4,y+1,x,y-2,1,core);
                    Stroke(x,y-2,x+4,y,1,core);
                    continue;
                }
                frame.Contact(x+1,y,6,3,.45f);
                float up=(t.Clock-t.Warning)/.25f;
                frame.BlendRect(Model(t.Late?"Late Flame":"Flame",new(up<.2f?0:up<.7f?2:1,(lean+5)%3),1).Body,new(0,0,28,40),new(x-14,y-30));
            }
        }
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
        foreach(var foe in foes.OrderBy(f=>f.Enemy.Y)){
            int i=Array.IndexOf(foes,foe);
            if(foe.Life<=0 && briar){standing.Add((foe.Enemy.Y,()=>BriarHusk(foe)));continue;}
            if(foe.Life<=0)continue;
            if(briar){standing.Add((foe.Enemy.Y,()=>DrawBriarKnight(foe,t)));continue;}
            if(t.Serpent){
                var tail=RiverTrial.Outlets[(t.Outlet+3)%4];
                // Feed the tail out of the previous vent without snapping between lanes.
                float bend=Math.Clamp(1-V.Distance(tail,foe.Enemy)/84,0,1);
                tail=V.Lerp(tail,RiverTrial.Outlets[(t.Outlet+2)%4],bend*.53f);
                int segments=Math.Max(6,(int)Math.Ceiling(V.Distance(tail,foe.Enemy)/11));
                string kind=t.Opening>0?" Cold":t.Late?" Late":"";
                bool hurt=foe.Flash>.09f;
                if(Math.Abs(visit.Feet.X-foe.Enemy.X)>12)wyrmSide=visit.Feet.X>foe.Enemy.X?1:-1;
                for(int k=0;k<segments;k++){
                    int j=tail.Y>foe.Enemy.Y?k+1:segments-k;
                    var p=V.Lerp(foe.Enemy,tail,j/(float)segments);
                    float wave=t.Opening>0?0:MathF.Sin(t.Clock*4+j*10f/segments);
                    var side=tail-foe.Enemy;
                    side=V.Normalize(new V(-side.Y,side.X)+new V(.01f,0))*wave*7;
                    int size=j>segments-2?2:j>segments-4?1:0;
                    Sorted(p.Y+side.Y,()=>Pedestal("Coil"+kind,new(0,size),wyrmSide,(int)(p.X+side.X),(int)(p.Y+side.Y),0,hurt));
                }
                float hit=t.Clock>=t.Warning && t.Clock<t.Warning+.3f?1:0;
                var pose=t.Opening>0?new Pose(0,1):Pose.At(t.Clock*.7f,hit>0?0:Math.Clamp(t.Clock/t.Warning,0,1)*(t.Clock<t.Warning?1:0),hit);
                Sorted(foe.Enemy.Y+4,()=>{
                    Beast("Varkun"+kind,foe,pose,wyrmSide,0,false);
                    if(t.Opening<=0)frame.Glow((int)foe.Enemy.X+wyrmSide*16,(int)foe.Enemy.Y-28,26,18,Canvas.Ink(t.Late?"d85cff":"ff7a2c"),.3f);
                });
            }else standing.Add((foe.Enemy.Y,()=>RiverCreature(foe,visit.Chamber.Enemy,t)));
        }
        if(wood)Coverings(standing);
        foreach(var (y,draw) in standing.OrderBy(thing=>thing.Y))Sorted(y,draw);
        if(t.Alive && t.Serpent){
            BossBar(foes[0].Life/6,t.Opening>0?"f6ce60":"c34257",foes[0].Flash>0);
        }
    }
}

static partial class Bestiary
{
    static partial void Elders()
    {
        Woodsworn();
        Add("Old Hollow",360,140,40,OldHollow);
        const string slag="1c1626 34283c 57435a 857083 c3aeb4",cold="1c3a5c 336a94 5fa8c8 a4e0ee f2ffff";
        foreach(var (name,hide,glow,eye) in new[]{("",slag,Ember,"ffd35c"),(" Late",slag,"4a1a5c 8a2f9c c94fd0 f28be8 ffdcff","ffd0ff"),(" Cold",cold,Ice,"ffffff")}){
            Add("Varkun"+name,140,112,26,(c,p)=>Wyrm(c,p,hide,glow,eye));
            Add("Coil"+name,64,56,17,(c,p)=>Coil(c,p,hide,glow));
        }
        Add("Vent",64,52,1,Vent);
        Add("Flame",28,40,5,(c,p)=>Flame(c,p,Ember,"ffe28a fff0b0 fff8cc fffbe0 ffffff"));
        Add("Late Flame",28,40,5,(c,p)=>Flame(c,p,"4a1a5c 8a2f9c c94fd0 f28be8 ffdcff","ffc8f4 ffdcf8 ffeafc fff6ff ffffff"));
    }
    static void Flame(Clay c,Pose p,string hot,string core)
    {
        float h=p.Frame==0?8:p.Frame==1?15:23,bend=(p.Rank-1)*3;
        c.Tube(hot,-4,-2,3.2f,-5-bend*.4f,-h*.45f,.8f);c.Tube(hot,4,-2,3,6-bend*.4f,-h*.55f,.8f);
        c.Tube(hot,0,-3,4.5f,bend*.6f,-h*.5f,3.4f,bend,-h,.8f);
        c.Ball(0,-3.5f,2.4f,3,core);
    }
    static void Vent(Clay c,Pose p)
    {
        const float o=-16;
        string glow=p.Rank switch{1=>"1c5a7a 2f93b4 5fd8ee b4f6ff ffffff",2=>"7a1f22 c23c22 ff8a33 ffc662 fff2b0",3=>"16283a 1f4258 2c6274 3f8494 6ab4b8",_=>"140e1a 1d1524 2a1e30 3a2a3e 4c394e"};
        c.Ball(0,o,20,13,glow,0,(u,v)=>p.Rank==0?-2:v<-.45f?-1:0);
        for(int i=-2;i<=2;i++){
            float h=11.5f-Math.Abs(i)*2.2f;
            c.Tube(Brass,Far,i*6.4f,o-h,1.4f,i*6.4f,o+h,1.4f);
        }
        var ring=new float[25*3];
        for(int i=0;i<25;i++){
            float a=i*MathF.Tau/24;
            ring[i*3]=MathF.Cos(a)*22;ring[i*3+1]=o+MathF.Sin(a)*15;ring[i*3+2]=3.2f;
        }
        c.Tube(Rust,Far,ring);
        for(int i=0;i<8;i++){
            float a=(i+.5f)*MathF.Tau/8;
            c.Ball(MathF.Cos(a)*22,o+MathF.Sin(a)*15,1.7f,1.7f,Brass);
        }
    }
    static void Coil(Clay c,Pose p,string hide,string glow)
    {
        float r=17-p.Rank*3.5f;
        c.Ball(0,-r*.8f,r,r*.88f,hide,0,(u,v)=>{
            float ring=MathF.Sqrt(u*u+(v-.9f)*(v-.9f))*3.2f;
            return ring%1<.18f?-2:ring%1>.8f?1:0;
        });
        c.Tube(glow,-r*.75f,-r*.55f,1.1f,-r*.25f,-r*.25f,1.5f,r*.4f,-r*.35f,1.2f,r*.8f,-r*.7f,.8f);
        c.Spike(hide,-1,-r*1.45f,-1.75f,13-p.Rank*2,9-p.Rank,3);
        c.Spike(glow,-r*.5f,-r*1.3f,-2.2f,8-p.Rank,5,3);c.Spike(glow,r*.5f,-r*1.3f,-.95f,8-p.Rank,5,2);
    }
    static void Wyrm(Clay c,Pose p,string hide,string glow,string eye)
    {
        bool cold=p.Rank==1;
        float x=4-5*p.Wind+10*p.Hit,y=-42-7*p.Wind+10*p.Hit+p.Breath*1.5f+(cold?9:0),jaw=cold?4:3+5*p.Wind+10*p.Hit;
        Func<float,float,int> scale=(u,v)=>(int)MathF.Floor(u*5+MathF.Sin(v*6)*.6f+30)%3==0?-1:0;
        // Horns and a burning frill sweep back from the skull.
        for(int d=0;d<2;d++){
            c.Tube(Bone,d==0?Far:null,x-4,y-9+d*3,4.4f,x-18,y-19+d*6,3.6f,x-31,y-20+d*8,2.6f,x-41,y-30+d*10,.9f);
            c.Tube(Bone,d==0?Far:null,x+3,y-11+d*3,3.2f,x-2,y-24+d*2,2.4f,x-10,y-33+d*4,.8f);
        }
        for(int i=0;i<5;i++)c.Spike(glow,x-12,y-3+i*3,3.6f-i*.36f+p.Step*.05f,22-i%2*6,8,1+i%3);
        c.Tube(hide,scale,-2,-10,16,-7+x*.3f,-24,14,x-5,y+3,12);
        for(int i=0;i<3;i++)c.Tube(glow,-1+i*2,-11-i*8,1.1f,7+i*1.5f,-9-i*8,1.6f,13+i,-13-i*8,.8f);
        for(int i=0;i<3;i++)c.Spike(hide,-14+i*1.5f,-16-i*8,-2.7f+i*.1f,11,8,2);
        c.Tube(hide,x+2,y+8,6,x+14,y+8+jaw*.7f,4.6f,x+27,y+5+jaw,2.4f);
        c.Plate(cold?"1c3a5c 2a5a80 3f86a8 68b4cc a4e0ee":"3a0d16 7a1c1c c8401f ff9838 ffe28a",cold?1:2+(int)(p.Wind*2),x+4,y+3,x+30,y+3,x+27,y+4+jaw,x+6,y+6+jaw*.6f);
        for(int i=0;i<4;i++)c.Spike(Bone,x+11+i*5,y+5+jaw*(.62f+i*.12f),-1.45f,5,3);
        c.Ball(x-1,y,14,11.5f,hide,.1f,scale);
        c.Tube(hide,scale,x+5,y-1,9,x+20,y,6.5f,x+31,y+1,4.4f);
        for(int i=0;i<4;i++)c.Spike(Bone,x+13+i*5.5f,y+4,1.5f,i==3?8:6,3.6f);
        c.Tube(hide,null,x-6,y-7,4,x+7,y-9,4,x+17,y-5,2.4f);
        c.Tube(glow,x+17,y-3,1.2f,x+24,y-3,1.5f,x+30,y-1,.8f);c.Tube(glow,x-9,y+3,1,x-3,y+6,1.5f,x+3,y+4,.8f);
        c.Dot(x+32,y-1,2,2,"120c18");
        c.Dot(x+4,y-5,10,5,"150d1c");
        if(cold)c.Line(x+5,y-2,x+12,y-2,"dffbff");
        else{c.Dot(x+5,y-4,7,3,eye);c.Dot(x+9,y-4,2,3,"2a0e1d");c.Dot(x+6,y-4,2,1,"fffbe0");}
        for(int i=0;i<3;i++)c.Spike(hide,x+20-i*8,y-7-i*2,-1.9f-i*.12f,8+i*2,5,3);
        if(cold)for(int i=0;i<5;i++)c.Spike(Ice,x-10+i*9,y+(i%2==0?-9:-6),-1.9f+i*.2f,8+i%3*3,4,3);
    }
}
