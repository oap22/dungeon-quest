using Godot;
using System;

// The forest has only felt living things walk above its roots. It copies them in wood and gets one thing wrong each.
static partial class Bestiary
{
    // A wolf that the forest only ever felt running. Every leg has three knees.
    const string Shin="33201f 6b4230 9c6a45 c08d58 ecc78c",Shaded="2a1a1c 3a2322 40282a 46292a 543330";
    static void Briarwolf(Clay c,Pose p)
    {
        float low=6*p.Wind,push=-5*p.Wind+8*p.Hit,rise=5*p.Hit,step=p.Reach*8,bob=p.Breath-rise;
        float back=-29+bob+low*.4f,front=-30+bob+low;
        void Leg(float x,float y,float foot,float up,int bend,bool far)
        {
            float ground=-2-up-rise,fold=4.6f+up*.5f+low*.4f;
            float X(float t,float k)=>x+(foot-x)*t+bend*k*fold;
            float Y(float t)=>y+(ground-y)*t;
            float[] at={x,y,X(.24f,-1),Y(.24f),X(.5f,1),Y(.5f),X(.75f,-1),Y(.75f),foot,ground};
            if(far){
                // One dark shape, so that the near legs stay clear in front of it.
                for(int i=0;i+3<at.Length;i+=2)c.Tube(Shaded,at[i],at[i+1],1.3f,at[i+2],at[i+3],1.2f);
                c.Tube(Shaded,foot-1,ground+.6f,1.1f,foot+2.5f,ground+1,1);
                return;
            }
            for(int i=0;i+3<at.Length;i+=2)c.Tube(Shin,Rings,at[i],at[i+1],2,at[i+2],at[i+3],1.7f);
            for(int i=2;i+3<at.Length;i+=2){c.Ball(at[i],at[i+1],2.4f,2.4f,Carved);c.Dot(at[i],at[i+1],1,1,"241419");}
            // Three toes, spread like chips.
            c.Spike(Shin,foot-1,ground,2.5f,4,2.2f,1);c.Spike(Shin,foot,ground+.4f,.75f,3.6f,2.2f,2);c.Spike(Shin,foot,ground,.2f,6,2.4f,3);
        }
        Leg(-6,back+4,-5+step-11*p.Hit,p.Foot(1)*4+3*p.Hit,-1,true);
        Leg(16+push*.6f,front+4,17-step+11*p.Hit,p.Foot(-1)*4+3*p.Hit,-1,true);
        // The tail is one long chip.
        float tx=-17,ty=back-2;
        c.Plate(Carved,2,(u,v)=>(int)MathF.Floor((u-v)*.3f+90)%3==0?-1:0,tx+3,ty-2,tx-5,ty-10-p.Trail,tx-15,ty-15-p.Trail*2.4f+low,tx-12,ty-6-p.Trail,tx-3,ty+5);
        // Two blocks make the trunk. They do not quite line up.
        c.Tube(Carved,Rings,-15,back-1,6.4f,-1,back,6.8f);
        c.Tube(Limb,DarkRings,-15,back+3,3.4f,-6,back+4,3); // Bark left on the belly.
        c.Tube(Carved,Rings,2+push*.2f,back-2,7.2f,13+push*.6f,front-2,7.8f);
        c.Tube(Limb,push*.1f,back-9,1.3f,1+push*.1f,back,1.6f,push*.1f,back+7,1.3f);
        for(int i=0;i<3;i++)Splinter(c,-11+i*10+push*.2f*i,back-7-i,-1.95f+i*.2f,8-i%2*2);
        Leg(-16,back+3,-18-step-7*p.Hit,p.Foot(-1)*4+3*p.Hit,1,false);
        Leg(6+push*.6f,front+5,9+step+12*p.Hit,p.Foot(1)*4+3*p.Hit,1,false);
        // A wedge of a head with a hinged jaw.
        float hx=20+push,hy=-39+bob+low*1.9f,jaw=1.5f+3*p.Wind+7*p.Hit;
        c.Tube(Carved,Rings,11+push*.7f,front-4,6.5f,hx-1,hy+2,5.6f);
        c.Plate(Carved,1,hx-4,hy-3,hx-6,hy-15,hx+1,hy-5);
        c.Plate(Hollow,1,hx+3,hy+2,hx+17,hy+2,hx+14,hy+4+jaw,hx+3,hy+5);
        c.Plate(Limb,2,hx+1,hy+4,hx+15,hy+2+jaw,hx+14,hy+5+jaw,hx,hy+8);
        c.Plate(Carved,2,(u,v)=>(int)MathF.Floor((v-hy)*.45f+(u-hx)*.12f+90)%3==0?-1:0,hx-6,hy-3,hx+1,hy-7,hx+8,hy-5,hx+18,hy-1,hx+18,hy+3,hx+2,hy+4,hx-5,hy+4);
        c.Plate(Carved,3,hx,hy-5,hx+2,hy-16,hx+6,hy-4);
        for(int i=0;i<4;i++)c.Dot(hx+6+i*3,hy+3,1,2+i%2,"fff0cc");
        for(int i=0;i<3;i++)c.Dot(hx+6+i*3,hy+1+jaw*(.6f+i*.12f),1,2,"fff0cc");
        // Three eyes, because it was not sure how many.
        string eye=p.Wind>0?"fffbd2":"ffd35c";
        (float,float,int)[] eyes={(1,-3,2),(5,-2,3),(10,-1,2)};
        foreach(var (u,v,s) in eyes){c.Dot(hx+u-1,hy+v-1,s+2,s+1,"1c0f16");c.Dot(hx+u,hy+v,s,s==3?2:1,eye);}
        c.Dot(hx+17,hy-1,2,2,"1c0f16");
    }

    const string LidBoards="1a0f1a 33202a 4f3038 6b4544 8a5f52";
    // Someone asleep on a bed of moss. The moss does the walking. The chest only breathes out.
    static void Sleeper(Clay c,Pose p)
    {
        // The lid is heavy. It falls through a half open drawing (12) and presses the body down when it shuts (13).
        bool falls=p.Frame==12,shuts=p.Frame==13,blows=p.Frame==11;
        float open=blows?1:falls?.4f:shuts?0:p.Wind>0?.2f+.5f*p.Wind:.022f*(1+p.Lift),shake=p.Wind>.9f?1:0,creep=p.Step*1.5f,sink=shuts?1:p.Breath*.5f;
        c.Ball(0,-3,34,6,Leafy,0,Far);
        for(int i=0;i<9;i++)c.Ball(-30+i*7.5f+creep*(i%2*2-1),-1.5f-i%3,5,2.6f,Leafy,0,i%2==0?null:Far);
        // Legs. One is shorter than the other.
        Pegged(c,3,true,-10,-11,-21,-12,-28,-9);
        Pegged(c,3.3f,false,-10,-8,-22,-9,-32,-7);
        c.Ball(-33,-9,2.6f,4.4f,Carved,.1f,Rings);
        c.Ball(-28,-11,2.3f,3.8f,Limb,.1f,Rings);
        // An open box of a chest.
        c.Plate(Carved,2,(u,v)=>(int)MathF.Floor(v*.5f+MathF.Sin(u*.25f)*.7f+90)%2==0?-1:0,-13,-17+sink,13,-18+sink,15,-5,-14,-4);
        c.Plate(Limb,1,-14,-9,-6,-7,-7,-4,-14,-4);
        // The lid turns on pegs along the back edge. It begins flat, and ends leaning away with its inner side in view.
        float back=-21+sink,swing=1.8f*open,edge=back+19*(.3f*MathF.Cos(swing)-.93f*MathF.Sin(swing)),spread=1.5f*open;
        bool inner=edge<back-3,glows=p.Wind>.5f || blows || falls;
        c.Plate(Hollow,1,-12,back,12,back-1,12,-14,-12,-13);
        if(inner){
            c.Plate(LidBoards,blows?2:1,(u,v)=>(int)MathF.Floor((u+80)/6)%2==0?0:-1,
                -12+shake,back+1,-13-spread+shake,edge+2,13+spread-shake,edge+1,12-shake,back);
            // The light in the chest falls on the lower boards.
            if(glows)for(int i=0;i<(blows?5:3);i++)for(int j=-11+i;j<=11-i;j++)
                if((j+60)%6!=0)c.Dot(j,back-i-1,1,1,i<2?"bb78a4":"8a4f74");
            c.Plate(Carved,3,-14-spread+shake,edge+1,-13-spread+shake,edge-2,-3,edge-3,7,edge-2.4f,13+spread-shake,edge-2.6f,14+spread-shake,edge+.6f);
            c.Tube(Carved,-12.5f+shake,back,1.1f,-13.3f-spread+shake,edge+1,1.1f);
            c.Tube(Limb,12.5f-shake,back-1,1.1f,13.3f+spread-shake,edge,1.1f);
        }else c.Plate(Carved,3,(u,v)=>(int)MathF.Floor(v*.42f+MathF.Sin(u*.22f)*.8f+90)%2==0?-1:0,
            -12,back,-4,back-1.5f,6,back-1,12,back-1,13,edge,-13,edge+1);
        for(int d=-1;d<=1;d+=2)c.Ball(d*10,back+.6f,inner?2:1.5f,inner?1.7f:1.2f,Limb);
        if(glows)c.Ball(0,-16.5f+sink,9,2.6f,"54344a 8a4f74 bb78a4 dda5cf f8d8f0");
        Splinter(c,12+spread,inner?edge+3:edge-1,-.35f,6);
        float mouth=blows?-39+sink:inner?edge-1:-23.5f+sink;
        // The near arm lies on the moss.
        Pegged(c,3,false,11,-11,3,-5,-7+creep*.5f,-4);
        // The head is turned toward the visitor, with the eyes carved shut.
        c.Ball(24,-12+sink,9.5f,8.5f,Carved,.05f,Turned);
        for(int i=0;i<2;i++){float u=21+i*7;c.Dot(u-1,-13+sink,1,1,"2a161a");c.Dot(u,-12+sink,3,1,"2a161a");c.Dot(u+3,-13+sink,1,1,"2a161a");}
        c.Dot(25,-8+sink,p.Hit>0||p.Wind>0?3:2,p.Hit>0||p.Wind>0?2:1,"2a161a");
        (float,float)[] caps={(33,-3),(-21,-1.5f),(-16,-2)};
        foreach(var (u,v) in caps){c.Dot(u,v-2,1,3,"f0dcb8");c.Ball(u,v-3,3,2,Blood,0,null,.3f);}
        // Dust. It never goes back in.
        int puffs=blows?16:p.Wind>0 || falls?5:3;
        for(int i=0;i<puffs;i++){
            float up=blows?3+(i*13+i*i*5)%21:3+(i*5+p.Frame)%8;
            c.Dot(-12+(i*37+i*i*11)%25,mouth-up,i%3==0?3:2,i%3==0?3:2,i%2==0?"e8b8ec":"a86fc0");
        }
        // What was still inside goes out at the rim.
        if(shuts)foreach(var (u,v,r) in new[]{(-17,-19,3),(-20,-21,2),(16,-20,3),(19,-23,2)})c.Dot(u,v+sink,r,2,r==3?"a86fc0":"e8b8ec");
    }

    // A hollow stump that copies a voice. It beckons first.
    static void Stump(Clay c,Pose p)
    {
        // It spits with its whole trunk, and then rocks back past upright.
        bool spits=p.Frame==11,rocks=p.Frame==12;
        float lean=-3*p.Wind+(spits?8:rocks?-3:0),sink=2*p.Wind+(spits?-3:rocks?1:0)+p.Breath*.6f,top=-39+sink;
        for(int i=-2;i<=2;i++)c.Tube(Limb,i%2==0?Rings:DarkRings,i*4,-8,4,i*8+p.Step*(i%2==0?1:-1),-2.5f,2.4f,i*10+p.Step*(i%2==0?1:-1),-1,1.2f);
        // A long arm with one joint. It waves the visitor closer.
        float wave=p.Hit>0?0:p.Wind>0?-6*p.Wind:3*p.Lift,ax=lean*.6f-12,ay=-20+sink,ex=ax-9,ey=ay-3,hx=ex-3+wave*.6f,hy=ey-13+Math.Abs(wave)*.4f+6*p.Hit;
        Pegged(c,2.6f,false,ax+3,ay,ex,ey,hx,hy);
        for(int i=-1;i<=1;i++)Splinter(c,hx,hy,-1.57f+i*.55f+wave*.08f,6);
        int Round(float u,float v)
        {
            // Light from the left rolls around the trunk. The grain runs up and down.
            float side=(u-lean*Math.Clamp(-v/38,0,1))/13;
            int shade=side<-.75f?0:side<-.1f?1:side<.45f?0:side<.8f?-1:-2;
            return shade+((side*3.4f+MathF.Sin(v*.21f)*.16f+20)%1<.2f?-1:0);
        }
        c.Plate(Limb,2,Round,lean-12.5f,top+2,lean+12.5f,top+2,lean*.6f+12,-20,lean*.2f+13,-9,18,-2,10,-3,5,0,-2,-3,-8,0,-12,-3,-18,-1,lean*.2f-13,-9,lean*.6f-12,-20);
        // Bark still covers the back.
        c.Plate("241619 38221f 4f3029 6b4334 875a42",2,(u,v)=>(int)MathF.Floor(u*.6f+MathF.Sin(v*.3f)+90)%2==0?-1:0,lean-13,top+3,lean-7,top+5,lean*.7f-8,-27,lean*.5f-10,-18,-9,-6,-15,-3,lean*.3f-13,-14);
        c.Ball(lean,top+2,13.5f,5,Carved);
        c.Ball(lean,top+2,9.5f,3,Hollow);
        c.Ball(lean+1,top+3,7,1.4f,Hollow);
        Splinter(c,lean+11,-29+sink,-.4f,7);
        // A mouth cut by someone who had only heard one.
        float mx=lean*.7f+3,my=-20+sink,wide=spits?11:9.5f,tall=3.4f+.6f*p.Breath+4.2f*p.Wind+(spits?6:rocks?1.8f:0);
        c.Ball(mx,my,wide,tall,Hollow);
        if(p.Wind>.5f)c.Ball(mx+1,my,4,tall*.5f,Ember);
        for(int i=0;i<5;i++){
            float u=-6.4f+i*3.2f,edge=tall*MathF.Sqrt(Math.Max(0,1-u*u/(wide*wide)));
            if(p.Hit>0 && i%2==1)continue; // These are in the air.
            if(spits)edge+=.6f;
            c.Dot(mx+u,my-edge,2,2,"fff0cc");c.Dot(mx+u,my-edge+2,1,1+(int)(p.Wind+p.Hit),"fff0cc");
            if(i%2==0)c.Dot(mx+u+1,my+edge-2,1,2,"e9cf9e");
        }
        // The lips are pushed out while it spits. One chip comes loose.
        if(spits)c.Tube(Limb,mx-9,my+5,1.2f,mx-2,my+tall+.6f,1.6f,mx+6,my+tall-.6f,1.6f,mx+11,my+4,1.1f);
        if(rocks){c.Spike(Carved,mx+14,-9,.9f,5,2.6f,3);c.Dot(mx+11,-3,2,1,"d29f63");}
    }

    // A hunter who stood still for hours. Nobody ever put a face on the ground.
    static void Hunter(Clay c,Pose p,float aim)
    {
        float cos=MathF.Cos(aim),sin=MathF.Sin(aim),lean=-2*p.Wind*cos-1.5f*p.Hit*cos,step=p.Reach*4.6f;
        const float hip=-17;
        // One leg is shorter, so the hips tilt.
        Pegged(c,2.8f,true,3,hip+1,7-step*.4f,-9-p.Foot(-1)*1.5f,5-step,-2-p.Foot(-1)*3);
        Pegged(c,3,false,-3,hip,-7+step*.4f,-8-p.Foot(1)*1.5f,-5+step,-2-p.Foot(1)*3);
        c.Tube(Limb,-6+step,-1.5f-p.Foot(1)*3,1.8f,-2+step,-1.4f-p.Foot(1)*2.4f,1.4f);c.Tube(Limb,4-step,-1.5f-p.Foot(-1)*3,1.8f,8-step,-1.4f-p.Foot(-1)*2.4f,1.4f);
        // The bow kicks as the string goes. Then it sinks, and the other hand looks for the next arrow.
        bool looses=p.Frame==11,rests=p.Frame==12;
        float sx=lean+5,sy=-31,fx=lean+3+cos*(looses?17:rests?12:14),fy=-31+sin*(looses?16:13)+(rests?5:0),pull=looses?-3.5f:rests?1:2+p.Wind*8;
        // Along the shot, then across it.
        float X(float a,float b)=>fx+a*cos-b*sin;
        float Y(float a,float b)=>fy+a*sin+b*cos;
        void Bow()
        {
            float bend=p.Wind*2.5f-(looses?2.5f:0);
            c.Tube(Carved,null,X(-bend,-17),Y(-bend,-17),1.1f,X(4,-10),Y(4,-10),1.8f,X(5,0),Y(5,0),2.1f,X(4,10),Y(4,10),1.8f,X(-bend,17),Y(-bend,17),1.1f);
            c.Line(X(-bend,-17),Y(-bend,-17),X(-pull,0),Y(-pull,0),"f1e3c0");c.Line(X(-pull,0),Y(-pull,0),X(-bend,17),Y(-bend,17),"f1e3c0");
            if(p.Hit>0)return;
            c.Line(X(-pull,0),Y(-pull,0),X(14-pull*.4f,0),Y(14-pull*.4f,0),"e9c58a");
            c.Spike(Steel,X(12-pull*.4f,0),Y(12-pull*.4f,0),aim,7,4.5f);
        }
        // The near hand draws the string.
        void Draw()
        {
            float back=looses?20:pull,nx=X(-back-1,0),ny=Y(-back-1,0),ax=lean-6,ay=-32;
            if(looses){nx-=3;ny-=3;}
            if(rests)(nx,ny)=(lean-9,hip+1);
            Pegged(c,2.8f,false,ax,ay,rests?ax-6:(ax+nx)/2-5*cos-2,rests?ay+9:(ay+ny)/2+3+3*p.Wind,nx,ny);
            Peg(c,ax,ay,3.2f);
            c.Ball(nx,ny,2.2f,2.2f,Carved);
        }
        bool away=sin<-.6f;
        if(away)Bow();
        Pegged(c,2.7f,true,sx,sy,(sx+fx)/2+sin*2,(sy+fy)/2+2,fx,fy);
        // One plank of a chest, wider at the shoulders.
        c.Plate(Carved,2,(u,v)=>(int)MathF.Floor(v*.38f+MathF.Sin(u*.35f)*.7f+90)%2==0?-1:0,
            lean-8,-34,lean+1,-36,lean+9,-34,lean*.6f+6,hip-2,1,hip+2,-6,hip);
        c.Plate(Limb,1,lean-8,-33,lean-5,-33,-4,hip,-6,hip-1);
        Splinter(c,lean+6,-23,-.35f,7);
        // A smooth, blank head on a peg. It nods along the shot.
        float hx=lean+2+cos*(looses?-1.5f:1.5f),hy=-45+sin*(looses?-1:2.5f)+(rests?1.5f:0);
        c.Tube(Limb,null,lean+1,-36,2,hx,hy+6,2);
        if(away)Draw();
        c.Ball(hx,hy,6.8f,8.6f,Carved,cos*.1f,Turned);
        if(!away){Bow();Draw();}
    }
}

public partial class Room
{
    partial void WealdShot(Bolt shot,ref bool drawn)
    {
        if(visit.Challenge is not RiverTrial {Pack:{} wilds} || !Array.Exists(wilds.Pack,w=>w.Kind=="Spitter"))return;
        DrawTooth(shot);drawn=true;
    }
    /// <summary>A wooden tooth from a Spitter. It tumbles, and a shield sends it back in blue light.</summary>
    void DrawTooth(Bolt shot)
    {
        int x=(int)shot.Position.X,y=(int)shot.Position.Y;
        float turn=MathF.Atan2(shot.Direction.Y,shot.Direction.X)+.35f*MathF.Sin(clock*18),c=MathF.Cos(turn),s=MathF.Sin(turn);
        string glow=shot.Reflected?"74dcff":"ffa23c";
        frame.Contact(x,y,7,2,.4f);
        y-=20;
        frame.Glow(x,y,24,15,Canvas.Ink(glow),.5f);
        for(int i=1;i<5;i++)Box(x-(int)(shot.Direction.X*(9+i*4)),y-(int)(shot.Direction.Y*(9+i*4))+(int)(2*MathF.Sin(clock*20+i*2)),i<3?2:1,i<3?2:1,shot.Reflected?"74dcff":i%2==0?"d29f63":"ffc862");
        // A blunt root behind, the point in front.
        void Wedge(float grow,string ink)
        {
            for(float a=-7-grow;a<=9+grow;a+=.5f){
                float half=(9+grow-a)/16*4.5f+(a<-5?-1:0)+grow*.5f;
                for(float b=-half;b<=half;b+=.5f)Box(x+(int)MathF.Round(c*a-s*b),y+(int)MathF.Round(s*a+c*b),1,1,ink);
            }
        }
        Wedge(1.6f,"17111d");
        Wedge(0,shot.Reflected?"bfeaff":"f3dcae");
        for(float a=-6;a<3;a+=.5f)Box(x+(int)MathF.Round(c*a-s*1.5f),y+(int)MathF.Round(s*a+c*1.5f),1,1,shot.Reflected?"5aa1c8":"b0764a");
    }
}
