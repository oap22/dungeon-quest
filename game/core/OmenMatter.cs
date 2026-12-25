using System;
using System.Runtime.CompilerServices;
using V=System.Numerics.Vector2;

// The materials of the warnings on the ground. See Omen for the signal that they share.
public partial class Room
{
    // Old Hollow sews the ground. Thread runs through the cloth of the floor and pulls it together.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void ThreadFill(Omen mark,float ready)
    {
        var on=Study(mark);
        bool band=mark.Shape==Omen.Form.Band;
        OmenShade(on,"150c0a",.16f,.42f,ready,on.Along);
        if(band){
            uint gap=Canvas.Bits("0d0708"),fold=Canvas.Bits("9a7a58"),dark=Canvas.Bits("0a0506"),gold=Canvas.Bits("ffcf7a"),bark=Canvas.Bits("8a6644");
            int deepest=Canvas.Weight(.85f),bright=Canvas.Weight(.9f),dim=Canvas.Weight(.55f);
            // Folds in the floor, where the seams pull at it.
            for(int i=0;i*13<mark.Far;i++)foreach(int d in new[]{-1,1}){
                float at=(i*13+6+Grain(i,d)*4)/mark.Far,deep=(5+Grain(i,d+5)*9)*(.35f+.65f*ready);
                for(float k=0;k<deep;k++){
                    var p=mark.Place(at,d*(mark.Wide-2-k))+new V(MathF.Sin(k*.35f+i)*1.4f,0);
                    OmenIn(on,p,gap,Canvas.Weight(.75f*(1-k/deep)));OmenIn(on,p+new V(1,0),fold,Canvas.Weight(.45f*(1-k/deep)));
                }
            }
            // The five twigs of the branch: their furrows open along the way that it will go.
            for(int f=-2;f<=2;f++)for(float i=0;i<mark.Far*ready;i++){
                float bend=MathF.Sin(i*.045f+f*1.7f)*1.6f;
                var p=mark.Place(i/mark.Far,f*mark.Wide*.34f+bend);
                if(Grain((int)(i/9),f+9)<.18f)continue;
                bool tip=i>mark.Far*ready-26;
                OmenIn(on,p,dark,deepest);OmenIn(on,p+new V(0,1),tip?gold:bark,tip?bright:dim);
            }
        }else{
            // A drawstring: the threads run to the middle and tighten.
            int threads=mark.Far<20?8:12;
            for(int i=0;i<threads;i++){
                float a=i*MathF.Tau/threads+.2f;
                if(mark.Shape==Omen.Form.Arc)a=mark.Wide*(-.86f+1.72f*i/(threads-1));
                float bow=(1-ready)*.32f*(i%2==0?1:-1);
                V? before=null;
                for(float t=1;t>=1-ready*.86f;t-=.06f){
                    var p=mark.Place(t,a+bow*MathF.Sin((1-t)*3));
                    if(before is {} q){OmenStroke(on,q+new V(0,1),p+new V(0,1),"0d0708",.7f);OmenStroke(on,q,p,(int)(t*50)%4==0?"f2dc98":"b98a4c");}
                    before=p;
                }
            }
        }
        // Whip stitches over the edge: a hole, and a short thread that leans.
        int n=0;
        foreach(var (at,inward) in mark.Edge(band?15:mark.Far<20?9:11)){
            var lean=new V(-inward.Y,inward.X)*(band?4:1.5f);
            float pull=band?7:3.5f;
            var end=at+inward*pull+lean;
            OmenIn(on,end+inward,"060304");OmenIn(on,end+inward+new V(1,0),"060304");
            OmenStroke(on,at+inward*1.5f+new V(0,1),end+new V(0,1),"2a1712");
            OmenStroke(on,at+inward,end,n++%2==0?"ffe0a0":"e8b45e");
            if(band)OmenStroke(on,at+inward+new V(1,0),end+new V(1,0),"c08a44");
        }
    }

    /// <summary>One cup of an arm of Nerath, as it presses into the wet stone.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Sucker(OmenGround on,V at,float size,bool wet)
    {
        int r=(int)MathF.Ceiling(size);
        for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++){
            float d=MathF.Sqrt(x*x+y*y*1.4f);
            if(d>size)continue;
            // A small cup is only a pale dot. A large one has a dark foot and a hole.
            bool foot=size>2.6f && d>size-1,hole=d<(size>2.6f?size*.36f:.6f);
            OmenIn(on,at+new V(x,y),foot?"061c1e":hole?"16302e":x+y<0?wet?"fffbe0":"e6dab4":wet?"d2d2ac":"a8a584",1);
        }
    }
    /// <summary>The shadow of an arm along a line, with two rows of cups. Each point has its half width.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void ArmPrint(OmenGround on,V[] line,float[] half,int shown)
    {
        Godot.Color edge=Canvas.Ink("010608"),rim=Canvas.Ink("1d5450"),flesh=Canvas.Ink("0e3336");
        // Each pixel gets its tone once, so that the coil does not turn black where it lies close.
        var body=new float[on.Size];
        bool straight=on.Mark.Shape==Omen.Form.Band;
        for(int i=0;i<shown;i++){
            int r=(int)MathF.Ceiling(half[i]),x0=(int)MathF.Round(line[i].X)-on.Left,y0=(int)MathF.Round(line[i].Y)-on.Top;
            // In a straight arm the next point is near, so only the tip needs its whole circle.
            int reach=straight && i<shown-1?Math.Min(r,3):r;
            for(int y=Math.Max(-r,-y0);y<=Math.Min(r,on.High-1-y0);y++)for(int x=Math.Max(-reach,-x0);x<=Math.Min(reach,on.Wide-1-x0);x++){
                float d=MathF.Sqrt(x*x+y*y)-half[i];
                int at=(y0+y)*on.Wide+x0+x;
                if(d<body[at])body[at]=d;
            }
        }
        for(int i=0;i<body.Length;i++){
            float d=body[i];
            if(d<0 && on.Depth[i]>1.5f)frame.Tint(on.Left+i%on.Wide-cx,on.Top+i/on.Wide-cy,d>-1.2f?edge:d>-2.4f?rim:flesh,d>-1.2f?.75f:.82f);
        }
        float walked=0;
        int n=0;
        for(int i=1;i<shown;i++){
            walked+=V.Distance(line[i-1],line[i]);
            if(walked<half[i]*.82f)continue;
            walked=0;
            var way=V.Normalize(line[i]-line[i-1]);
            int d=n++%2==0?1:-1;
            Sucker(on,line[i]+new V(-way.Y,way.X)*(d*half[i]*.44f),Math.Max(1.5f,half[i]*.46f),i>shown-14);
        }
    }
    // Nerath: the print of an arm that has not come yet.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void SuckerFill(Omen mark,float ready)
    {
        var on=Study(mark);
        OmenShade(on,"03101a",.18f,.4f,ready,on.Along);
        bool band=mark.Shape==Omen.Form.Band;
        // Across the hall it lies straight. In a circle it lies coiled, and the tip is in the middle.
        int points=band?240:190;
        var line=new V[points];var half=new float[points];
        for(int i=0;i<points;i++){
            float t=i/(points-1f);
            line[i]=band?mark.Place(t*1.02f,4*MathF.Sin(t*9+clock*.7f)):mark.Place(.74f-.7f*MathF.Pow(t,1.1f),1.9f+9.2f*MathF.Pow(t,.95f));
            half[i]=band?(mark.Wide-5)*(1-.62f*t):mark.Far*(.225f-.155f*t);
        }
        ArmPrint(on,line,half,(int)(points*Math.Min(1,ready*1.08f)));
        if(!band)return;
        // Water runs ahead of it.
        for(int i=0;i<26;i++){
            float t=ready+Grain(i,3)*.1f,side=(Grain(i,4)*2-1)*(mark.Wide-4);
            for(int k=0;k<5;k++)OmenIn(on,mark.Place(t,side)+mark.Way*k,"bfe3dc",.6f*(1-Grain(i,3)));
        }
    }
    // Ink seeps up through the floor before it bursts.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void InkFill(Omen mark,float ready)
    {
        var on=Study(mark);
        // The ragged edge, for each angle.
        var lobes=new float[256];
        for(int i=0;i<256;i++){
            float a=i*MathF.Tau/256;
            lobes[i]=ready*(.9f+.12f*MathF.Sin(a*5+mark.At.X)+.08f*MathF.Sin(a*9+clock*1.6f)+.05f*MathF.Sin(a*14-clock));
        }
        Godot.Color wet=Canvas.Ink("0a0818"),rim=Canvas.Ink("5a4a8a"),bright=Canvas.Ink("4a3c78"),dim=Canvas.Ink("261e4a"),deep=Canvas.Ink("0a0816");
        var turn=on.Turn;
        for(int i=0;i<turn.Length;i++){
            if(on.Depth[i]<=1)continue;
            int x=on.Left+i%on.Wide,y=on.Top+i/on.Wide;
            float r=on.Along[i],lobe=lobes[(int)MathF.Round(turn[i]*256/MathF.Tau)&255];
            if(r>lobe){frame.Tint(x-cx,y-cy,wet,.2f);continue;}
            float shine=r>lobe-.07f?0:MathF.Sin(x*.23f+MathF.Sin(y*.31f+clock)*1.6f)+MathF.Sin(y*.41f-x*.1f+clock*.7f);
            frame.Tint(x-cx,y-cy,r>lobe-.07f?rim:shine>1.5f?bright:shine>1.1f?dim:deep,.92f);
        }
        // Bubbles rise and open.
        for(int i=0;i<7;i++){
            float life=(clock*.9f+Grain(i,8))%1,size=1+3*life;
            var at=mark.Place(ready*.75f*MathF.Sqrt(Grain(i,2)),Grain(i,6)*MathF.Tau);
            for(float a=0;a<MathF.Tau;a+=.5f)OmenIn(on,at+new V(MathF.Cos(a)*size,MathF.Sin(a)*size*.8f),a is >3.2f and <5?"c8b8f0":"6a589c",1-life*.6f);
        }
    }
    // The beak opens under the floor. Its two halves close as the bite comes.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void BeakFill(Omen mark,float ready)
    {
        var on=Study(mark);
        OmenShade(on,"03101a",.3f,.62f,ready,on.Along,back:true);
        float gap=mark.Far*mark.Flat*.62f*(1-ready);
        for(int x=(int)-mark.Far;x<=mark.Far;x++)foreach(int d in new[]{-1,1}){
            float u=x/mark.Far,hook=MathF.Pow(1-MathF.Abs(u),2.3f),edge=mark.Far*mark.Flat*MathF.Sqrt(Math.Max(0,1-u*u));
            // The upper half has the longer point.
            float tip=Math.Max(edge*(1-hook*(d<0?1.02f:.9f)),0)+gap*hook;
            for(float y=edge;y>tip;y--){
                float near=y-tip;
                OmenIn(on,mark.At+new V(x,d*y),near<1.5f?"f0e6c0":near<4?"b8a878":near<9?"6a6048":(x+(int)y)%5==0?"3c4440":"26302f",.95f);
            }
        }
    }

    // The Mower: wheat that nobody planted stands up in the ground that he will cut, and leans the way of the blade.
    /// <param name="side">1 if the blade goes to the larger angles, -1 if it goes back.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void WheatFill(Omen mark,float ready,int side)
    {
        var on=Study(mark);
        var turn=on.Turn;
        OmenShade(on,"2a1a0c",.1f,.44f,ready,turn,side);
        // Far rows first, so that each ear stands in front of the row behind it.
        var ears=new System.Collections.Generic.List<(V At,float T,int Id)>();
        for(int row=0;row<4;row++){
            float r=.2f+row*.21f;
            int count=(int)(mark.Wide*2*(mark.Near+(mark.Far-mark.Near)*r)/8.5f);
            for(int i=0;i<count;i++){
                float t=(i+.3f+Grain(i,row)*.5f)/count;
                ears.Add((mark.Place(r+Grain(i,row+7)*.08f,side*mark.Wide*(t*2-1)),t,i*7+row));
            }
        }
        ears.Sort((a,b)=>a.At.Y.CompareTo(b.At.Y));
        foreach(var (at,t,id) in ears){
            float up=Math.Clamp((ready-t*.86f)*9,0,1);
            if(up<=0)continue;
            float high=(11+Grain(id,2)*4)*up;
            // It bows to the blade, more and more.
            float a=mark.Heading+mark.Turn(at)+side*MathF.PI/2,bow=(1.5f+3.5f*ready)*up+MathF.Sin(clock*3+id)*.7f;
            var lean=new V(MathF.Cos(a)*bow,MathF.Sin(a)*bow*.5f);
            OmenIn(on,at+new V(1,0),"120b08",.6f);OmenIn(on,at+new V(2,0),"120b08",.4f);
            for(float k=0;k<=high;k+=.8f){
                float s=k/15;
                var p=at+lean*(s*s*1.6f)-new V(0,k);
                bool ear=k>high-6;
                if(!ear){OmenIn(on,p,k<2?"5a3c1a":"c09040");OmenIn(on,p+new V(1,0),"3a2410",.55f);continue;}
                // Grains sit left and right of the stem, light on the side of the light.
                bool grain=(int)k%3!=2;
                OmenIn(on,p+new V(2,0),"3a2410",.6f);
                OmenIn(on,p,"e8b048");
                if(k<high-1){OmenIn(on,p-new V(1,0),grain?"fff0b0":"b87c30");OmenIn(on,p+new V(1,0),grain?"c8862e":"7a4c1c");}
            }
        }
    }
    /// <summary>What the scythe leaves: stubble behind the blade and cut ears in the air.</summary>
    /// <param name="swept">0 to 1 over the swing.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void WheatCut(Omen mark,float swept,int side)
    {
        var on=Study(mark);
        var turn=on.Turn;
        OmenShade(on,"2a1a0c",.44f,.3f,swept,turn,side);
        for(int i=0;i<90;i++){
            float t=Grain(i,1);
            var at=mark.Place(.08f+.84f*Grain(i,2),side*mark.Wide*(t*2-1));
            float age=swept-t;
            for(int k=0;k<4;k++){OmenIn(on,at-new V(0,k),k==3?"f2dc98":"9a7034");OmenIn(on,at+new V(1,-k),"2e1c0c",.6f);}
            if(age is <0 or >.5f || i%2==0)continue;
            // A cut ear turns through the air.
            float a=mark.Heading+side*(mark.Wide*(t*2-1)+MathF.PI/2);
            var fly=at+new V(MathF.Cos(a),MathF.Sin(a))*age*50-new V(0,8+50*age*(1-age*1.4f));
            var spin=new V(MathF.Cos(i+age*14),MathF.Sin(i+age*14));
            for(int k=0;k<8;k++){OmenDot(fly+spin*k+new V(0,1),"2e1c0c",.7f);OmenDot(fly+spin*k,k>4?"ffe9a0":"c89040");}
        }
        // The blade: a bright crescent with a thin tail.
        float blade=side*mark.Wide*(swept*2-1);
        for(int i=0;i<turn.Length;i++){
            if(on.Depth[i]<=1.5f)continue;
            float r=on.Along[i],back=(blade-turn[i])*side-(1-r)*.16f,fade=1-back/.75f;
            if(back<0 || fade<=0 || MathF.Abs(r-.6f)>.4f*fade)continue;
            Ink(new V(on.Left+i%on.Wide,on.Top+i/on.Wide),Canvas.Ink(back<.07f?"ffffff":back<.2f?"eef6f2":"c4dcd6"),back<.2f?1:MathF.Floor(fade*4)/4*.8f+.08f);
        }
    }

    // The Frost Guard: frost grows from its feet like ferns on a window.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void FrostFill(Omen mark,float ready)
    {
        var on=Study(mark);
        OmenShade(on,"0a1c34",.14f,.5f,ready,on.Along);
        const int ferns=5;
        for(int i=0;i<ferns;i++){
            float a=mark.Wide*(-.86f+1.72f*i/(ferns-1)),long_=.9f+Grain(i,3)*.08f;
            for(float t=.16f;t<Math.Min(ready*1.04f,long_);t+=.016f){
                var p=mark.Place(t,a+.05f*MathF.Sin(t*9+i*2));
                bool fresh=t>ready-.12f;
                OmenIn(on,p+new V(0,1),"16324e",.8f);
                OmenIn(on,p,fresh?"ffffff":"cfeeff");
                // Two barbs at each knot. They grow after the stem.
                int knot=(int)(t/.016f);
                if(knot%7!=3)continue;
                float grow=Math.Clamp((ready-t)*3.2f,0,1)*(4+t*9);
                foreach(int d in new[]{-1,1}){
                    float way=mark.Heading+a+d*.95f;
                    var arm=new V(MathF.Cos(way),MathF.Sin(way));
                    for(float k=1;k<grow;k+=.8f){
                        OmenIn(on,p+arm*k,k<grow*.5f?"a4d8f4":"74b0dc",.95f);
                        if((int)k==4)foreach(int e in new[]{-1,1})OmenIn(on,p+arm*(k+1)+new V(-arm.Y,arm.X)*e*1.5f,"d8f4ff",.8f);
                    }
                }
            }
        }
        // Needles stand along the inside of the rim, longer as the blow comes.
        int n=0;
        foreach(var (at,inward) in mark.Edge(4.5f)){
            if(V.Distance(at,mark.At)<mark.Far*.45f)continue;
            float high=(2+Grain(n++,6)*6)*Math.Max(0,ready-.25f)*1.33f;
            if(high<.6f)continue;
            for(float k=1.6f;k<high+1.6f;k+=.8f)OmenIn(on,at+inward*k,k>high?"ffffff":"9ed4f2",.95f);
        }
    }
    /// <summary>The blow of the Frost Guard: ice stands up out of all of that ground.</summary>
    /// <param name="swept">0 to 1 over the blow.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void FrostBurst(Omen mark,float swept)
    {
        var on=Study(mark);
        OmenShade(on,"cfeeff",.35f,.35f,1,on.Along);
        float rise=MathF.Min(1,swept*3);
        for(int row=0;row<4;row++){
            int count=2+row*2;
            for(int i=0;i<count;i++){
                var at=mark.Place(.3f+row*.21f,mark.Wide*(-.84f+1.68f*i/(count-1)));
                float high=(11+Grain(i,row)*10)*rise;
                for(float k=0;k<high;k++){
                    int half=(int)(3.4f*(1-k/high));
                    OmenDot(at+new V(-half-1+k*.12f*(i%2==0?1:-1),-k),"1c4468",.8f);OmenDot(at+new V(half+1+k*.12f*(i%2==0?1:-1),-k),"1c4468",.8f);
                    for(int x=-half;x<=half;x++)OmenDot(at+new V(x+k*.12f*(i%2==0?1:-1),-k),x<0?"f4fdff":x==half?"3f7eae":"94cdee");
                }
            }
        }
    }
}
