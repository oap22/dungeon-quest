using System;

static partial class Bestiary
{
    static int Far(float u,float v)=>-1;
    static int Grain(float u,float v)=>(int)MathF.Floor(u*5+MathF.Sin(v*5)*.7f+20)%3==0?-1:0;
    static int Fell(float u,float v)=>(int)MathF.Floor(u*17+v*4+90)%4==0?-1:0;
    static int Bands(float u,float v)=>(int)MathF.Floor((v+u*.3f)*4+20)%2==0?-1:0;
    const string Horn="4b1c3d 7a2a50 aa4470 d6759a f7b7c9";

    /// <summary>Colours and size of an upright fighter.</summary>
    readonly record struct Suit(string Cloth,string Plate,float Bulk=1,float Rise=0,Func<float,float,int> Weave=null);
    // The near hand carries the weapon from a high guard, back, then across the body.
    static void Guard(Clay c,Pose p,Suit s,Action<float,float> head,Action<float,float> far,Action<float,float,float> near,float? aim=null)
    {
        float b=s.Bulk,lean=-3*p.Wind+6*p.Hit,sink=3*p.Wind+2*p.Hit+p.Breath,step=p.Step*3;
        float hip=-15-s.Rise*.55f+sink*.6f,chest=-25-s.Rise+sink,neck=-36-s.Rise-(b-1)*7+sink;
        void Leg(float x,float foot,float raise,bool back)
        {
            Func<float,float,int> mark=back?Far:s.Weave;
            c.Tube(s.Cloth,mark,x,hip,3.5f*b,x+(foot-x)*.6f+1.5f,hip*.5f-raise,2.9f*b,foot,-5-raise,2.3f*b);
            c.Tube(s.Plate,back?Far:null,foot-.5f,-7-raise,2.5f*b,foot,-3-raise,2.6f*b,foot+4.2f*b,-1.9f-raise,1.9f);
        }
        Leg(3*b,4*b-step+6*p.Hit+2*p.Wind,Math.Max(0,-p.Lift)*2,true);
        float fx=lean+13*b+3*p.Breath-5*p.Wind-9*p.Hit,fy=chest+5+2*p.Hit;
        if(aim is float up){
            // Both hands work along the line of the shot.
            fx=lean+3+MathF.Cos(up)*12;fy=chest-3+MathF.Sin(up)*12;
            c.Tube(s.Cloth,Far,lean+3*b,chest-3,3.2f*b,(lean+3*b+fx)/2,(chest-3+fy)/2+1,3*b,fx,fy,2.6f*b);
        }else c.Tube(s.Cloth,Far,lean+5*b,chest-3,3.2f*b,lean+10*b,chest+2,3*b,fx,fy,2.6f*b);
        Leg(-3*b,-4*b+step-3*p.Hit-3*p.Wind,Math.Max(0,p.Lift)*2,false);
        c.Ball(lean+6*b,chest-4,3.6f*b,3*b,s.Plate,.4f,Far);
        // Coat tails, a narrow waist and a breastplate that widens to the shoulders.
        for(int i=2;i>=0;i--){
            float u=lean*.2f+(i-1)*4.6f*b,w=2.8f*b,sway=(p.Step*.8f-lean*.35f)*(i==1?.6f:1);
            c.Plate(s.Cloth,i==1?3:2,u-w,hip-2,u+w,hip-2,u+w*1.15f-sway,hip+6+i%2*2,u-sway,hip+8+i%2*2,u-w*1.15f-sway,hip+6+i%2*2);
        }
        c.Tube(s.Plate,s.Weave??((u,v)=>Math.Abs(v)<.12f?1:0),lean*.2f,hip-3,5*b,lean*.4f,chest+4,6.4f*b,lean*.55f,chest-2,7.2f*b);
        c.Tube(Wood,lean*.2f-5*b,hip-2,1.5f,lean*.2f+5.4f*b,hip-2,1.5f);c.Ball(lean*.2f+1.5f,hip-2,1.9f,1.8f,Brass);
        far?.Invoke(fx,fy);
        head(lean+1.5f,neck);
        float sx=lean-6.5f*b,sy=chest-3,hx,hy,angle;
        if(p.Hit>0){hx=lean+11*b+2*p.Hit;hy=chest+(p.Hit>.9f?0:5);angle=p.Hit>.9f?-.15f:.6f;}
        else{
            hx=sx-3*b-2*p.Wind;hy=chest+8-17*p.Wind;
            angle=-1.35f-1.3f*p.Wind+p.Breath*.06f;
        }
        if(aim is float pull){
            float back=p.Hit>0?-3:3+8*p.Wind;
            hx=fx-MathF.Cos(pull)*back;hy=fy-MathF.Sin(pull)*back;
        }
        near(hx,hy,angle);
        c.Tube(s.Cloth,s.Weave,sx,sy,3.3f*b,(sx+hx)/2-1.5f*(1-p.Hit),(sy+hy)/2+1.5f,3*b,hx,hy,2.6f*b);
        c.Ball(sx-.6f,sy+1.4f,3.7f*b,2.6f*b,s.Plate,-.5f);
        c.Ball(sx+.4f,sy-1.4f,4.4f*b,3*b,s.Plate,-.45f);
        c.Ball(hx,hy,2.1f*b,2*b,s.Plate);
    }
    static void Horns(Clay c,Pose p,float x,float y)
    {
        for(int i=0;i<p.Rank;i++)for(int d=-1;d<=1;d+=2)
            c.Spike(Horn,x+d*(3+i*2),y+i*2,-1.57f+d*(.45f+i*.45f),9-i*2,3.6f);
    }
    static void Slit(Clay c,float x,float y,string glow)
    {
        c.Dot(x-3,y-1,10,3,"150d1c");
        c.Dot(x-1,y,2,1,glow);c.Dot(x+4,y,2,1,glow);
    }
    static void Sword(Clay c,float x,float y,float angle,float length,string metal,float broad=4.4f)
    {
        float u=MathF.Cos(angle),v=MathF.Sin(angle);
        c.Spike(metal,x+u*3,y+v*3,angle,length,broad);
        c.Line(x+u*5,y+v*5,x+u*(length-4),y+v*(length-4),metal.Split(' ')[2]);
        c.Tube(Brass,x+u*3-v*4,y+v*3+u*4,1.4f,x+u*3+v*4,y+v*3-u*4,1.4f);
    }

    static void River()
    {
        Add("Briarwolf",92,64,17,(c,p)=>Wolf(c,p,Fur,Leafy,"ffd35c",true));
        Add("Rat",92,64,16,Rat);
        Add("Spider",92,60,16,Spider);
        Add("Snake",92,84,14,(c,p)=>Serpent(c,p,"3d2440 6b3a4c 9a5a4e cf9355 f6d58a",Brass,"d6ff7a",false));
        Add("Rootling",84,76,14,(c,p)=>Root(c,p,false));
        Add("Spitter",84,76,14,(c,p)=>Root(c,p,true));
        Add("Sporecap",80,76,15,Cap);
        Add("Slime",80,64,19,Slime);
        Add("Bat",96,76,12,(c,p)=>Bat(c,p,"2b1932 4b2745 754058 a95f6c e29a8d","341c33 5b2c4a 8c4358 bd6864 eda184","ffd35c"));
        Add("Beetle",92,72,18,Beetle);
        Add("Knight",92,84,14,(c,p)=>Guard(c,p,new(Leafy,Steel,1.12f,1),(x,y)=>{
            c.Ball(x,y,7.5f,8,Steel);
            c.Plate(Brass,2,x-1,y-9,x+3,y-9,x+4,y+7,x,y+7);
            Slit(c,x,y,p.Wind>0?"fffbd2":"ffd35c");
            for(int i=0;i<4;i++)c.Leaf(x-3-i*2,y-7+i*2,-2.3f-i*.35f,8,Leafy);
        },(x,y)=>{
            c.Plate(Wood,2,Grain,x-7,y-9,x,y-11,x+7,y-9,x+6,y+5,x,y+12,x-6,y+5);
            c.Plate(Steel,2,x-4,y-6,x,y-7,x+4,y-6,x+3,y+3,x,y+7,x-3,y+3);
            c.Dot(x-1,y-3,2,5,"ffd98a");c.Dot(x-2,y-1,4,1,"ffd98a");
        },(x,y,a)=>Sword(c,x,y,a,26,Steel,5)));
        // Five drawings cover every direction once they are mirrored.
        foreach(var (name,aim) in new[]{("",0f),(" Up",-1.57f),(" High",-.79f),(" Low",.79f),(" Down",1.57f)})
            Add("Archer"+name,88,88,12,(c,p)=>Archer(c,p,aim));
        Add("Miner",92,84,13,(c,p)=>Guard(c,p,new("2d2536 4a3b4b 6f5a60 9c8178 cbb196",Rust,1.08f),(x,y)=>{
            c.Ball(x,y+1,7,7,Skin);
            c.Ball(x+1,y+6,6.5f,5,"4a2d2f 74463a a56d49 cf9c63 f2d08c",0,Fell);
            c.Ball(x,y-3,8.5f,6.5f,Brass,0,null,.45f);
            c.Tube(Brass,x-8,y,1.2f,x+10,y,1.2f);
            c.Dot(x+1,y+2,3,1,"150d1c");c.Dot(x+5,y+2,2,1,"150d1c");c.Dot(x+2,y+2,1,1,"ffd35c");c.Dot(x+6,y+2,1,1,"ffd35c");
            c.Ball(x+6,y-4,3.4f,3.4f,Bone);c.Dot(x+5,y-5,3,2,"fffbe0");
        },null,(x,y,a)=>{
            float u=MathF.Cos(a),v=MathF.Sin(a);
            c.Tube(Wood,x-u*6,y-v*6,1.6f,x+u*23,y+v*23,1.6f);
            float tx=x+u*21,ty=y+v*21;
            c.Tube(Steel,null,tx+v*13-u*5,ty-u*13-v*5,.8f,tx+v*5,ty-u*5,2.6f,tx-v*5,ty+u*5,2.6f,tx-v*13-u*5,ty+u*13-v*5,.8f);
        }));
        Add("Stonebound",100,92,19,Golem);
    }

    static void Archer(Clay c,Pose p,float aim)
    {
        bool away=aim<-1.2f,front=aim>1.2f;
        Guard(c,p with {Frame=p.Hit>0?12:p.Frame},new("30222c 523735 7a5440 a97a50 d9ad74",Leafy,.92f),(x,y)=>{
            c.Ball(x-1,y,7,7.5f,Leafy);
            if(away){c.Plate(Leafy,2,x-6,y,x+4,y,x-1,y+9);return;}
            if(!front)c.Plate(Leafy,2,x-7,y-2,x-13,y-3+p.Step,x-7,y+6);
            float turn=front?-2.5f:0,nod=aim*1.4f;
            c.Ball(x+2+turn,y+1.5f+nod,4.5f,5,Night);
            string eye=p.Wind>0?"fffbd2":"ffd35c";
            c.Dot(x+1+turn,y+1+nod,2,1,eye);c.Dot(x+5+turn-(front?1:0),y+1+nod,2,1,eye);
        },(x,y)=>{
            float u=MathF.Cos(aim),v=MathF.Sin(aim),pull=p.Hit>0?-1:2+p.Wind*8;
            // Along the shot, then across it.
            float X(float a,float b)=>x+a*u-b*v;
            float Y(float a,float b)=>y+a*v+b*u;
            float bend=p.Wind*2.5f;
            c.Tube(Wood,null,X(0-bend,-16),Y(0-bend,-16),1,X(4,-9),Y(4,-9),1.7f,X(5,0),Y(5,0),2,X(4,9),Y(4,9),1.7f,X(0-bend,16),Y(0-bend,16),1);
            c.Line(X(-bend,-16),Y(-bend,-16),X(-pull,0),Y(-pull,0),"f1e3c0");c.Line(X(-pull,0),Y(-pull,0),X(-bend,16),Y(-bend,16),"f1e3c0");
            if(p.Hit>0)return;
            c.Line(X(-pull,0),Y(-pull,0),X(14-pull*.4f,0),Y(14-pull*.4f,0),"e9c58a");
            c.Spike(Steel,X(12-pull*.4f,0),Y(12-pull*.4f,0),aim,7,4.5f);
        },(x,y,a)=>{},aim);
    }

    static void Wolf(Clay c,Pose p,string fur,string briar,string eye,bool thorn)
    {
        float low=5*p.Wind,push=-5*p.Wind+7*p.Hit,rise=4*p.Hit,step=p.Step*4,bob=p.Breath-rise;
        void Leg(float x,float y,float foot,float up,bool hind,bool far)
        {
            Func<float,float,int> mark=far?Far:Fell;
            float bend=hind?-3.5f:1.5f;
            c.Soft=!far;
            c.Tube(fur,mark,x,y,hind?5.2f:4.2f,(x+foot)/2+bend,y*.45f-up,2.8f,foot,-2-up,2);
            c.Soft=false;
            c.Ball(foot+1.5f,-1.8f-up,3.4f,2,fur,0,far?Far:null);
            for(int i=0;i<2;i++)c.Dot(foot+2+i*2,-1-up,1,1,"fff0cc");
        }
        float back=-15+bob+low*.2f,front=-16+bob+low;
        float hx=17+push,hy=-23+bob+low*1.5f;
        Leg(-9,back,-11+step-9*p.Hit,Math.Max(0,p.Lift)*2+rise,true,true);
        Leg(9+push*.6f,front,13-step+10*p.Hit,Math.Max(0,-p.Lift)*2+rise,false,true);
        // Tail, trunk and a heavy ruff.
        c.Tube(fur,Fell,-13,back-3,3,-21,back-7-p.Step*2,4,-28,back-14-p.Step*3+low,1.4f);
        c.Tube(fur,Fell,-10,back-2-low*.4f,7,0,back-2,6.5f,9+push*.6f,front-1,8.5f);
        c.Tube(fur,Fell,9+push*.7f,front-3,8,hx-2,hy+1,6);
        Leg(-11,back,-15-step-8*p.Hit,Math.Max(0,-p.Lift)*2+rise,true,false);
        Leg(7+push*.6f,front,8+step+13*p.Hit,Math.Max(0,p.Lift)*2+rise,false,false);
        for(int i=0;i<5;i++){
            float x=-11+i*5+push*.13f*i,y=back-8-(i>2?i-1:0)+(i>2?low*.6f:0);
            c.Spike(thorn?Bark:briar,x,y,-1.9f-(i%2)*.25f,i%2==0?10:7,4);
            if(thorn && i%2==1)c.Leaf(x-1,y,-2.5f,7,briar);
        }
        c.Plate(fur,1,hx-3,hy-3,hx-6,hy-14,hx+1,hy-6);
        // Open the jaw on the leap.
        float jaw=2+5*p.Hit+2*p.Wind;
        c.Tube(fur,null,hx+2,hy+3,3,hx+11,hy+2+jaw,1.6f);
        c.Ball(hx,hy,7,6,fur,.2f,Fell);
        c.Tube(fur,null,hx+3,hy,4.2f,hx+13,hy+1,2.4f);
        c.Plate(fur,3,hx,hy-4,hx+1,hy-15,hx+6,hy-4);
        c.Dot(hx+14,hy-1,2,2,"170f1c");
        c.Dot(hx+10,hy+3,1,3,"fff5d3");c.Dot(hx+7,hy+3,1,2,"fff5d3");
        c.Dot(hx+2,hy-2,5,1,"170f1c");c.Dot(hx+3,hy-1,3,2,eye);c.Dot(hx+5,hy-1,1,1,"fffbe0");
        Horns(c,p,hx-1,hy-5);
    }

    static void Rat(Clay c,Pose p)
    {
        const string fur="2c2230 51404a 7c6463 ab8d7a dac3a0",pink="6b3a44 a35f5f d08d7d f0bda0 ffe6cc";
        float push=-5*p.Wind+8*p.Hit,rise=4*p.Hit,step=p.Step*3,bob=p.Breath-rise,rear=7*p.Wind;
        float hx=15+push,hy=-14+bob-rear;
        c.Tube(pink,(u,v)=>(int)(u*22)%2==0?-1:0,-15,-8+bob,2.6f,-25,-3-rise,2,-32,-5-p.Step*2,1.5f,-40,-13-p.Step*3-4*p.Wind,.9f);
        void Paw(float x,float y,float foot,float up,bool hind,bool far)
        {
            Func<float,float,int> mark=far?Far:Fell;
            c.Soft=!far;
            c.Tube(fur,mark,x,y,hind?6:3.4f,(x+foot)/2+(hind?3:-1),y*.45f-up,hind?4:2.4f,foot,-2-up,1.8f);
            c.Soft=false;
            c.Ball(foot+2,-1.5f-up,hind?4.4f:3,1.6f,pink,0,far?Far:null);
        }
        Paw(-7,-9+bob,-7+step-8*p.Hit,Math.Max(0,p.Lift)*2+rise,true,true);
        Paw(9+push*.6f,-10+bob-rear*.8f,13-step+9*p.Hit,Math.Max(0,-p.Lift)*2+rise+rear,false,true);
        // The back arches high over the haunches and falls to a long snout.
        c.Tube(fur,Fell,-11,-10+bob,9,-4,-14+bob-rear*.2f,10,6+push*.5f,-13+bob-rear*.7f,8.5f,hx-2,hy,6);
        for(int i=0;i<6;i++)c.Spike(fur,-15+i*4+push*.1f*i,-18+bob-(i is 2 or 3?3:i==0?-2:1)-rear*.12f*i,-2.5f+i*.05f,7,3.5f,1+i%2);
        Paw(-10,-9+bob,-12-step-7*p.Hit,Math.Max(0,-p.Lift)*2+rise,true,false);
        Paw(7+push*.6f,-9+bob-rear*.8f,9+step+12*p.Hit,Math.Max(0,p.Lift)*2+rise+rear*1.2f,false,false);
        c.Ball(hx-1,hy-7,4,4.6f,fur,0,Far);
        c.Tube(fur,null,hx+2,hy+3,3,hx+10,hy+5+3*p.Hit+p.Wind,1.4f);
        c.Ball(hx,hy,7,6,fur,.2f,Fell);
        c.Tube(fur,null,hx+3,hy+1,4.4f,hx+14,hy+3,1.8f);
        c.Ball(hx-3,hy-6,5,5.4f,fur);c.Ball(hx-2.4f,hy-5.4f,3,3.6f,pink);
        c.Ball(hx+15,hy+2.5f,1.8f,1.6f,pink);
        c.Dot(hx+12,hy+5,2,3,"fff5d3");
        for(int i=-1;i<=1;i++)c.Line(hx+11,hy+3,hx+5+i,hy+7+i*2,"dac3a0");
        c.Eye(hx+3,hy-1,"ff5a4a");
        Horns(c,p,hx,hy-6);
    }

    static void Root(Clay c,Pose p,bool spit)
    {
        float lean=-2*p.Wind+6*p.Hit,sink=5*p.Wind-4*p.Hit+p.Breath,y=-18+sink;
        for(int d=1;d>=-1;d-=2)for(int j=2;j>=0;j--){
            float toe=d*(7+5*j)+p.Step*d*(j-1)*1.5f;
            c.Tube(Bark,j>0?Far:Grain,d*4+lean*.4f,y+6,3.2f,d*(6+4.5f*j),-7+j,2.4f,toe+d,-1-j*1.4f,1.1f);
        }
        void Arm(int d)
        {
            float reach=spit?-4:10,sx=lean+d*8,sy=y-3,hx=sx+d*(9+3*p.Wind)+reach*p.Hit,hy=sy+7-(spit?-3:19)*p.Wind-(spit?-2:7)*p.Hit+p.Step*d;
            c.Tube(Bark,Grain,sx,sy,2.8f,(sx+hx)/2+d*3,(sy+hy)/2+2,2.4f,hx,hy,2);
            float way=spit?1.57f:p.Hit>0?.3f:p.Wind>0?-1.57f:1.4f;
            for(int j=-1;j<=1;j++)c.Spike(Bark,hx,hy,way+j*.55f*d,8,2.6f);
            if(!spit)c.Leaf(sx+d*3,sy-1,-1.57f+d*.9f,8,Leafy);
        }
        Arm(1);
        if(spit){
            // A pitcher flower swells, then snaps forward.
            c.Tube(Bark,Grain,lean*.4f,y+8,7,lean,y,6);
            float swell=1+.25f*p.Wind-.15f*p.Hit,hy=y-10,hx=lean+1;
            for(int i=-3;i<=3;i++)c.Leaf(hx-3,hy+1,-1.9f+i*.5f,17,Leafy);
            c.Ball(hx,hy,10*swell,9*swell,"47203a 7a2f4b ad4757 dc7864 f8b98a",0,(u,v)=>(int)MathF.Floor(u*4+20)%2==0?-1:0);
            // Two toothed lips make the snout.
            float mx=hx+6*swell,my=hy+2,gape=1.5f+3.5f*p.Wind+4.5f*p.Hit;
            c.Ball(mx+3,my,7,gape+2.5f,"1a0d1c 2b1226 43192f 5d233a 7c3345");
            if(p.Wind>.5f)c.Ball(mx+4,my,3.4f,3.2f,Ember);
            c.Tube("47203a 7a2f4b ad4757 dc7864 f8b98a",null,mx-4,my+gape,3,mx+4,my+gape+2,3,mx+12,my+gape,1.8f);
            c.Tube("47203a 7a2f4b ad4757 dc7864 f8b98a",null,mx-4,my-gape,3.6f,mx+4,my-gape-1,3.4f,mx+13,my-gape-1,1.9f);
            for(int i=0;i<4;i++){c.Dot(mx-1+i*4,my-gape+2,1,2,"fff5d3");c.Dot(mx+1+i*4,my+gape-2,1,2,"fff5d3");}
            c.Eye(hx-1,hy-4,p.Wind>0?"fffbd2":"ffd35c");c.Eye(hx+5,hy-5,p.Wind>0?"fffbd2":"ffd35c");
            Horns(c,p,hx-2,hy-8);
        }else{
            c.Spike(Bark,lean-5,y-9,-2.1f,15,4.5f,2);c.Spike(Bark,lean+6,y-9,-1.05f,16,4.5f,2);
            c.Ball(lean,y,10.5f,12,Bark,0,Grain);
            c.Ball(lean+2.5f,y-1,7.5f,6,"1a0f18 26141d 361b24 4a252b 623332");
            float open=2+3*p.Hit;
            for(int i=0;i<4;i++)c.Dot(lean-2+i*3,y+2+open*.4f,1,2,"e6bd83");
            c.Eye(lean-1,y-2,p.Wind>0?"fffbd2":"ffb23e");c.Eye(lean+5,y-2,p.Wind>0?"fffbd2":"ffb23e");
            c.Tube(Bark,null,lean-6,y-7,2,lean+2,y-5,2.4f,lean+10,y-8,1.6f);
            for(int i=0;i<7;i++){
                float a=-2.75f+i*.4f;
                c.Leaf(lean+(i-3)*2.2f,y-9,a+p.Step*.05f,10+i%2*4,i%3==1?"3c3324 5f5429 8a8036 bdb04b e9dd82":Leafy);
            }
            c.Ball(lean,y-12,3,2.6f,Blood);
        }
        Arm(-1);
    }

    static void Cap(Clay c,Pose p)
    {
        float lean=-2*p.Wind+7*p.Hit,sink=5*p.Wind-3*p.Hit+p.Breath,y=-12+sink*.6f,top=-25+sink;
        for(int d=1;d>=-1;d-=2){
            c.Ball(d*5+p.Step*2*d+lean*.2f,-2.5f-Math.Max(0,p.Lift*d)*2,5,3,Bone);
        }
        c.Tube(Bone,(u,v)=>(int)MathF.Floor(v*4+20)%3==0?-1:0,0,-7,8,lean*.5f,y,8,lean,top+4,6.5f);
        for(int d=-1;d<=1;d+=2)c.Tube(Bone,lean*.5f+d*7,y-2,2.2f,lean+d*(12-3*p.Wind)+5*p.Hit,y+4-7*p.Wind-4*p.Hit,2.6f);
        c.Eye(lean*.6f-1,y,p.Wind>0?"fffbd2":"ff9a3c");c.Eye(lean*.6f+5,y,p.Wind>0?"fffbd2":"ff9a3c");
        c.Dot(lean*.6f+1,y+4,4,1,"4b3040");
        c.Ball(lean,top+3,18,4.5f,"3a2030 5e3340 8d5650 bd8568 e8b98a",.12f*p.Hit,(u,v)=>(int)MathF.Floor(u*9+20)%2==0?-1:0);
        float wide=20+2*p.Wind,tall=15-3*p.Wind+2*p.Hit;
        c.Ball(lean,top+3,wide,tall,Blood,.12f*p.Hit,null,.12f);
        (float,float,float)[] spots={(-11,-4,2.6f),(-3,-9,3.4f),(7,-7,2.8f),(13,-1,2),(1,-2,2.2f),(-16,0,1.6f)};
        foreach(var (u,v,r) in spots)c.Ball(lean+u*wide/20,top+3+v*tall/15,r*1.2f,r*.85f,Bone);
        Horns(c,p,lean,top-10);
        if(p.Hit>0)for(int i=0;i<12;i++)c.Dot(lean+4+i*7%25,top-6-i*5%17,2,2,i%2==0?"f7c98a":"c8705c");
    }

    static void Slime(Clay c,Pose p)
    {
        float squash=p.Wind>0?.72f-.1f*p.Wind:p.Hit>0?1.18f:1+p.Step*.06f,wide=17/MathF.Sqrt(squash),tall=17*squash,lean=6*p.Hit;
        c.Ball(0,-3,wide+4,4.5f,Ember,0,Far);
        c.Ball(-wide+2,-3,5,3,Ember);c.Ball(wide-1+lean*.5f,-3,5.5f,3,Ember);
        c.Ball(lean,-tall*.62f-2,wide,tall,Ember,.12f*p.Hit,(u,v)=>{
            // Cooling crust floats over the glow.
            float f=MathF.Sin(u*7+2)+MathF.Sin(v*8+u*3);
            return v>.05f && f>.9f?-2:v<-.2f && f>1.4f?-1:0;
        },.62f);
        string crust="211826 36242f 51343a 744b48 9c6b58";
        c.Plate(crust,2,lean-11,-tall-4,lean-3,-tall*1.4f-4,lean+3,-tall*1.4f-2,lean-1,-tall-2,lean-8,-tall+1);
        c.Plate(crust,2,lean+6,-tall*1.25f-2,lean+12,-tall-1,lean+13,-tall+4,lean+8,-tall+1);
        float y=-tall*.72f;
        c.Dot(lean-7,-tall*1.15f-1,4,2,"fff4c4");c.Dot(lean-9,-tall*1.15f+2,2,2,"ffe19a");
        c.Eye(lean+1,y,"fff6b8",4);c.Eye(lean+9,y,"fff6b8",4);
        int gape=p.Hit>0?5:p.Wind>0?1:2;
        c.Dot(lean+2,y+5,9,gape,"3a0f20");c.Dot(lean+3,y+5,2,1,"ffd98a");c.Dot(lean+8,y+5,2,1,"ffd98a");
        Horns(c,p,lean+4,-tall*1.4f);
    }

    static void Wing(Clay c,int d,float x,float y,float flap,float span,string skin,string bone,bool far)
    {
        // Three fingers hold a scalloped sail.
        float ex=x+d*span*.38f,ey=y-span*(.18f+.42f*flap),tx=x+d*span,ty=y-span*(.05f+.75f*flap);
        float ax=x+d*span*.86f,ay=y+span*(.42f-.3f*flap),bx=x+d*span*.52f,by=y+span*(.52f-.12f*flap),gx=x+d*span*.2f,gy=y+span*.42f;
        c.Plate(skin,far?1:2,(u,v)=>(int)MathF.Floor((u-ex)*.32f+(v-ey)*.12f+40)%3==0?-1:0,
            x,y-2,ex,ey,tx,ty,(tx+ax)/2-d*span*.12f,(ty+ay)/2,ax,ay,(ax+bx)/2,(ay+by)/2-span*.13f,bx,by,(bx+gx)/2,(by+gy)/2-span*.12f,gx,gy,x,y+4);
        c.Tube(bone,x,y,2.2f,ex,ey,1.8f,tx,ty,.8f);
        c.Line(ex,ey,ax,ay,bone.Split(' ')[3]);c.Line(ex,ey,bx,by,bone.Split(' ')[3]);
        c.Spike(Bone,ex,ey,-1.57f+d*.4f,5,2.4f);
    }
    static void Bat(Clay c,Pose p,string skin,string fur,string eye)
    {
        // The feet of the body hang above the ground. Beast adds the height.
        float flap=p.Wind>0?.75f+.25f*p.Wind:p.Hit>0?-.75f:p.Lift,y=-20-p.Step*1.5f+2*p.Wind,lean=5*p.Hit;
        Wing(c,1,lean+5,y-3,flap,30,skin,fur,true);
        Wing(c,-1,lean-5,y-3,flap,30,skin,fur,false);
        for(int d=-1;d<=1;d+=2)c.Spike(Bone,lean+d*3,y+8,1.57f-.3f*d+(p.Hit>0?-.7f:0),6,2.4f);
        c.Ball(lean,y+2,7,8.5f,fur,0,Fell);
        for(int d=1;d>=-1;d-=2){
            c.Plate(fur,2,lean+d*2,y-8,lean+d*8,y-20,lean+d*8,y-6);
            c.Plate(skin,1,lean+d*4,y-9,lean+d*7,y-16,lean+d*7,y-7);
        }
        c.Ball(lean+1,y-5,7.5f,6.5f,fur,0,Fell);
        c.Ball(lean+3,y-2,4,2.8f,fur);
        c.Eye(lean-2,y-6,eye);c.Eye(lean+5,y-6,eye);
        c.Dot(lean+1,y,6,p.Hit>0?4:1,"2a0e1d");
        c.Dot(lean+1,y,1,3,"fff5d3");c.Dot(lean+6,y,1,3,"fff5d3");
        Horns(c,p,lean,y-9);
    }

    static void Beetle(Clay c,Pose p)
    {
        const string shell="1c2f3d 2b5257 3d7d72 6cad86 c0e0a0";
        float lean=-4*p.Wind+7*p.Hit,y=-15+2*p.Wind+p.Breath;
        for(int k=0;k<2;k++)for(int i=0;i<3;i++){
            bool far=k==0;
            float x=-10+i*9+lean*.6f,foot=x+(i-1)*6+(far?4:0)+p.Step*((i+k)%2*2-1)*3,up=Math.Max(0,p.Lift*((i+k)%2*2-1))*2;
            c.Tube(Rust,far?Far:null,x,y+5,2.6f,(x+foot)/2+(i-1)*4,y+2-up,2,foot,-1-up,1.1f);
        }
        float hx=14+lean,hy=y+2+3*p.Wind-2*p.Hit;
        // The great horn dips before it tosses.
        float a=-.55f+.6f*p.Wind-.5f*p.Hit;
        c.Ball(hx,hy,7,6,Rust);
        c.Spike(Brass,hx+3,hy-2,a,21,7);
        c.Spike(Brass,hx+4+9*MathF.Cos(a),hy-3+9*MathF.Sin(a),a-1.1f,8,4);
        c.Tube(Rust,hx+5,hy+3,1.6f,hx+11,hy+5-2*p.Hit,1.2f);
        c.Eye(hx+2,hy,"ffb23e");
        Func<float,float,int> ribs=(u,v)=>Math.Abs(u*.25f+v+.12f)<.07f?-2:(int)MathF.Floor(u*6+v*2+30)%4==0?-1:0;
        if(p.Wind>.5f)c.Ball(-7+lean*.6f,y-8,14,6,"5a4a53 8d7a71 bfab8e e5d5a9 fff5d3",-.45f);
        c.Ball(-4+lean*.6f,y-2,16.5f,12.5f,shell,-.08f,ribs,.72f);
        c.Ball(7+lean*.8f,y-1,8,10,shell,.1f);
        c.Tube(Brass,-19+lean*.6f,y+6,1.3f,-4+lean*.6f,y+8,1.5f,11+lean*.7f,y+6.5f,1.3f);
        for(int i=0;i<3;i++)c.Ball(-13+i*8+lean*.6f,y+3.5f,1.5f,1.5f,Brass);
        Horns(c,p,hx-2,hy-6);
    }

    static void Golem(Clay c,Pose p)
    {
        Func<float,float,int> crack=(u,v)=>(int)MathF.Floor(u*3+v*1.5f+MathF.Sin(v*6)*.5f+20)%3==0?-1:0;
        float lean=-3*p.Wind+7*p.Hit,sink=3*p.Wind+2*p.Hit+p.Breath,y=-26+sink;
        for(int d=1;d>=-1;d-=2){
            float foot=d*8+p.Step*2*d+(d>0?5:-3)*p.Hit;
            c.Tube(Stone,d>0?Far:crack,d*6,y+11,6,foot,-6,6.5f);
            c.Ball(foot+1,-4,7.5f,4.5f,Stone,0,d>0?Far:null);
        }
        void Arm(int d)
        {
            float sx=lean+d*14,sy=y-7,hx=sx+d*5+p.Hit*(d>0?8:24),hy=sy+18-26*p.Wind-4*p.Hit;
            c.Tube(Stone,d>0?Far:crack,sx,sy,6,(sx+hx)/2+d*3,(sy+hy)/2,5,hx,hy,6);
            c.Ball(hx,hy+1,7.5f,7,Stone,.4f,d>0?Far:crack);
            c.Line(hx-3,hy-1,hx+2,hy+2,"ff9a45");
        }
        Arm(1);
        c.Ball(lean*.6f,y,15.5f,14,Stone,0,crack);
        c.Tube("7b2030 c0392c f1702e ffb04a ffe79a",lean*.6f-1,y-8,1.4f,lean*.6f+3,y-1,2.2f,lean*.6f,y+7,1);
        c.Tube("7b2030 c0392c f1702e ffb04a ffe79a",lean*.6f+3,y-1,1.3f,lean*.6f+9,y+2,.8f);
        c.Ball(lean+3,y-16,8,7,Stone,.1f,crack);
        c.Plate(Stone,3,lean-6,y-19,lean+1,y-23,lean+12,y-19,lean+11,y-16,lean-5,y-16);
        c.Eye(lean+2,y-14,p.Wind>0?"fffbd2":"ffab3f");c.Eye(lean+8,y-14,p.Wind>0?"fffbd2":"ffab3f");
        for(int i=0;i<3;i++)c.Spike(Ember,lean-12+i*8,y-12-(i==1?5:0),-1.9f+i*.3f,12-Math.Abs(i-1)*3,7);
        Horns(c,p,lean+3,y-22);
        Arm(-1);
        c.Ball(lean-14,y-9,7.5f,6.5f,Stone,-.3f,crack);
    }
}

public partial class Room
{
    void RiverCreature(Foe foe,string species,RiverTrial t)
    {
        bool ranged=species is "Archer" or "Spitter" or "Miner";
        float ready=foe.Attack>1.65f?(2.4f-foe.Attack)/.75f+.01f:0;
        float hit=foe.Attack is >1.15f and <=1.65f?ranged?(foe.Attack-1.15f)*2:1:0;
        int side=foe.Enemy.X<=visit.Feet.X?1:-1;
        int lift=species=="Bat"?ready>0?14:hit>0?4:10:0;
        int me=Array.IndexOf(visit.Hero.Fight.Foes,foe);
        string body=species;
        if(species=="Archer"){
            // Nine parts of a half turn, folded onto five drawings.
            var aim=t.Aim(me);
            float slope=MathF.Atan2(aim.Y,Math.Abs(aim.X));
            body+=slope switch{<-1.18f=>" Up",<-.39f=>" High",<.39f=>"",<1.18f=>" Low",_=>" Down"};
            side=Math.Abs(slope)>1.18f || aim.X>=0?1:-1;
        }
        Beast(body,foe,Pose.At(t.Clock+foe.Enemy.X*.01f,ready,hit,Math.Clamp(t.Rank-2,0,2)),side,lift);
        if(t.Staggered(me)){
            // Dazed by the lantern: three sparks circle the head.
            int head=(int)foe.Enemy.Y-Model(body,new(0),side).Crown-lift-4;
            for(int i=0;i<3;i++){
                float turn=clock*6+i*MathF.Tau/3;
                int a=(int)(foe.Enemy.X+11*MathF.Cos(turn)),b=head+(int)(4*MathF.Sin(turn));
                Box(a-2,b-1,5,3,"5a3428");Box(a-1,b-2,3,5,"5a3428");Box(a-1,b,3,1,"ffe482");Box(a,b-1,1,3,"fffbe0");
            }
            return;
        }
        if(ready<=0 && !t.Healing)return;
        int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y-Model(body,new(0),side).Crown-lift-14;
        string cue=t.Healing?"83ff91":"ffb754";
        for(int d=-1;d<=1;d+=2){Stroke(x+d*12,y-1,x+d*5,y+2,4,"1b1322");Stroke(x+d*12,y-1,x+d*5,y+2,2,cue);}
        Diamond(x,y,"1b1322");Diamond(x,y+1,cue);
    }
}
