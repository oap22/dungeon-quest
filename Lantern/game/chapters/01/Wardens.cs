using Godot;
using System;

public partial class Room
{
    // A secret site borrows the closest species of the region. Its keeper stays an armoured warden.
    static string Kin(string enemy)=>enemy switch{
        "Rat" or "Badger"=>"Rat","Beetle" or "Scarab"=>"Beetle","Mushroom"=>"Sporecap","Thorn" or "Vine"=>"Rootling",
        "Bloom"=>"Spitter","Slime"=>"Slime","Spider"=>"Spider","Skeleton"=>"Sailor","Ghost"=>"Sand Wraith","Crab"=>"Brineclaw",
        "Snake" or "Centipede"=>"Snake","Shard" or "Elemental"=>"Frostling","Wisp"=>"Wisp","Drowned Sailor"=>"Tidebound","Butterfly"=>"Pale Wing",
        "Rat King" or "Scorpion" or "Khepra" or "Astraea"=>enemy,_=>""};
    /// <summary>Draw an armoured warden, or the regional creature of a secret chamber.</summary>
    /// <remarks>Coordinates are ground contact points.</remarks>
    void Sentinel(int x,int y,string hue,bool flash,bool crown,bool thrust)
    {
        string name=visit.Challenge is SecretTrial?Kin(visit.Chamber.Enemy):"";
        if(name=="")name=Warden(hue,crown);
        int side=x<=visit.Feet.X-cx?1:-1;
        var foe=Array.Find(visit.Hero.Fight.Foes,f=>f.Life>0 && (int)f.Enemy.X==x && (int)f.Enemy.Y==y);
        var pose=Pose.At(clock+x*.01f,0,thrust?1:0);
        // The lesser members of a guardian's brood keep their common size.
        if(foe!=null && foe!=visit.Hero.Fight.Foes[0])name=name switch{"Rat King"=>"Rat","Khepra"=>"Scorpion","Astraea"=>"Spider",_=>name};
        if(foe==null){Pedestal(name,pose,side,x,y,0,flash);return;}
        if(visit.Challenge is SecretTrial && !thrust)pose=Pose.At(clock+x*.01f,Math.Clamp((.95f-foe.Attack)/.4f,0,1),0);
        Beast(name,foe,pose,side,name=="Wisp"?6:name=="Pale Wing"?14:0,visit.Challenge is SecretTrial);
    }
    static string Warden(string hue,bool crown)
    {
        string name="Warden "+hue+crown;
        if(!Bestiary.All.ContainsKey(name)){
            var c=new Color(hue);
            var night=new Color("1b1830");
            string ramp=string.Join(' ',c.Lerp(night,.72f).ToHtml(false),c.Lerp(night,.42f).ToHtml(false),
                hue,c.Lerp(new Color("ffe9c0"),.36f).ToHtml(false),c.Lerp(new Color("fffbea"),.74f).ToHtml(false));
            Bestiary.Warden(name,ramp,crown);
        }
        return name;
    }
}

static partial class Bestiary
{
    static void Secrets()
    {
        void Grand(string name,string of,float scale,Action<Clay,Pose> crown)
        {
            var kind=All[of];
            Add(name,(int)(kind.Width*scale),(int)(kind.Height*scale),(int)(kind.Girth*scale),(c,p)=>{c.Scale=scale;kind.Build(c,p);crown(c,p);});
        }
        Add("Scorpion",112,76,17,Scorpion);
        Add("Pale Wing",96,76,10,(c,p)=>Bat(c,p,"4a2f52 85557a c98aa4 f0c0c4 fff0e4","3a2a40 6a5066 a08a98 d6c8c4 fffaf0","ffd35c"));
        Grand("Rat King","Rat",1.7f,(c,p)=>{
            float x=11-5*p.Wind+8*p.Hit,y=-26+p.Breath-4*p.Hit-7*p.Wind;
            for(int i=-1;i<=1;i++)c.Spike(Brass,x+3+i*3,y+4,-1.57f+i*.25f,8,3.2f,3);
            c.Tube(Brass,x-1,y+4,1.4f,x+7,y+4,1.4f);c.Ball(x+3,y+3,1.2f,1.4f,Blood);
        });
        Grand("Khepra","Scorpion",1.55f,(c,p)=>{});
        Grand("Astraea","Spider",1.7f,(c,p)=>{
            float x=8+6*p.Hit-3*p.Wind,y=-21+p.Breath+3*p.Wind-3*p.Hit;
            for(int i=-2;i<=2;i++)c.Spike(Ice,x+i*2.4f,y,-1.57f+i*.24f,i==0?11:8,3.2f,3);
        });
    }
    static void Scorpion(Clay c,Pose p)
    {
        const string shell="2c1b3a 573058 8f4f6e c98a72 f3cf94";
        float lean=5*p.Hit-3*p.Wind,y=-12+p.Breath+2*p.Wind;
        for(int far=1;far>=0;far--){
            for(int i=0;i<4;i++){
                float foot=-15+i*9+far*3+p.Step*((i+far)%2*2-1)*2,up=Math.Max(0,p.Lift*((i+far)%2*2-1))*2;
                c.Tube(shell,far>0?Far:null,-6+i*4,y+3,2.2f,(foot-6+i*4)/2+(i-1.5f)*3,y-4-far*2-up,1.8f,foot+(i-1.5f)*3,-1-far*3-up,.9f);
            }
            if(far==0)continue;
            Pincer(far);
        }
        // The tail arches over the back and whips down with the strike.
        (float,float) Tail(float t)
        {
            float a=1-t,k0=a*a*a,k1=3*a*a*t,k2=3*a*t*t,k3=t*t*t;
            return (-15*k0-(32-10*p.Hit)*k1+(-14+30*p.Hit-8*p.Wind)*k2+(6+23*p.Hit-8*p.Wind)*k3,
                y+(-2*k0-24*k1-(48-8*p.Hit+4*p.Wind)*k2-(29-25*p.Hit+4*p.Wind)*k3)+p.Step*t);
        }
        for(int i=0;i<12;i++){
            var (tx,ty)=Tail(i/11f);
            c.Ball(tx,ty,5.2f-i*.18f,4.6f-i*.14f,shell,0,(u,v)=>v>.5f?-1:0);
        }
        var (sx,sy)=Tail(1);
        c.Ball(sx+2,sy+1,4.4f,4,Ember);c.Spike(Bone,sx+4,sy+2,.9f-.4f*p.Hit,10,3.6f);
        c.Ball(-7+lean*.4f,y-1,11,7,shell,-.1f,(u,v)=>(int)MathF.Floor(u*5+20)%2==0?-1:0);
        c.Ball(6+lean,y,9,6.5f,shell);
        c.Dot(7+lean,y-3,7,3,"170f22");c.Dot(8+lean,y-2,2,1,p.Wind>0?"fffbd2":"b9f06a");c.Dot(12+lean,y-2,2,1,p.Wind>0?"fffbd2":"b9f06a");
        Pincer(0);
        void Pincer(int far)
        {
            float x=22+lean+far*3+5*p.Hit-2*p.Wind,h=y+(far>0?-3:3)-5*p.Wind,gape=p.Hit>0?.1f:.35f+.25f*p.Wind;
            Func<float,float,int> mark=far>0?Far:null;
            c.Tube(shell,mark,8+lean,y+2,2.6f,16+lean,h+3,2.4f,x,h,2.8f);
            c.Ball(x+1,h,5.4f,4.4f,shell,0,mark);
            c.Spike(shell,x+3,h-2,-gape,12,4.6f,3-far);c.Spike(shell,x+3,h+2,gape,11,4,2-far);
        }
    }
    internal static void Warden(string name,string ramp,bool crown)=>Add(name,104,96,16,(c,p)=>Guard(c,p,new(Night,ramp,1.25f,3),(x,y)=>{
        c.Ball(x,y,8.5f,9,ramp);
        c.Plate(Brass,2,x-8,y-4,x+1,y-6,x+10,y-4,x+10,y-1,x-8,y-1);
        Slit(c,x+1,y+1,p.Hit>0?"fffbd2":"ffd97a");
        for(int i=0;i<3;i++)c.Line(x+i*3,y+5,x+i*3,y+7,"150d1c");
        if(crown)for(int i=-2;i<=2;i++)c.Spike(Brass,x+1+i*3.6f,y-6+Math.Abs(i)*.6f,-1.57f+i*.16f,i==0?12:9,4.5f);
        else c.Plate(Blood,2,x-2,y-8,x-12,y-15-p.Step,x-15,y-7-p.Step,x-7,y-4);
    },(x,y)=>{
        c.Plate(ramp,2,x-8,y-11,x+7,y-11,x+7,y+4,x,y+13,x-8,y+4);
        c.Plate(Brass,2,x-2,y-7,x+1,y-7,x+1,y+7,x-2,y+7);c.Plate(Brass,2,x-5,y-3,x+4,y-3,x+4,y,x-5,y);
    },(x,y,a)=>{
        float u=MathF.Cos(a),v=MathF.Sin(a);
        c.Tube(Wood,x-u*16,y-v*16,1.5f,x+u*22,y+v*22,1.5f);
        c.Spike(Steel,x+u*20,y+v*20,a,17,7);
        for(int d=-1;d<=1;d+=2)c.Spike(Steel,x+u*20-v*d*3,y+v*20+u*d*3,a+d*.5f,11,3.6f);
        c.Tube(Brass,x+u*20-v*5,y+v*20+u*5,1.6f,x+u*20+v*5,y+v*20-u*5,1.6f);
    }));
    static void Spider(Clay c,Pose p)
    {
        const string skin="2a1c3a 4b3257 7a5170 b1808c e6c2b2",limb="1e1630 38284a 5b3e60 8a6078 c49a9a";
        float lean=6*p.Hit-3*p.Wind,y=-14+p.Breath+3*p.Wind-3*p.Hit;
        // The knees arch wide of the body, so the face stays clear.
        void Legs(bool far,bool front=false)
        {
            for(int i=0;i<4;i++){
                if(!far && i==3!=front)continue;
                float way=i-1.5f,up=Math.Max(0,p.Lift*(i%2*2-1)*(far?1:-1))*3+(i==3?(far?12:16)*p.Wind:0);
                float knee=lean*.6f+way*(far?13:14)+(way<0?-3:3),foot=lean*.4f+way*(far?17:19)+(i==3?7*p.Hit:0)+p.Step*(i%2*2-1);
                c.Tube(limb,far?Far:null,2+way*3+lean*.7f,y+(far?-1:3),2,knee,y-(far?13:7)+Math.Abs(way)*2-up*.7f,1.7f,foot,(far?-5:-1)-up,.8f);
            }
        }
        Legs(true);
        c.Ball(-11+lean*.6f,y-5,13,10.5f,skin,-.25f,(u,v)=>(int)MathF.Floor(u*3.4f+20)%2==0?-1:0);
        c.Plate(Ember,3,-16+lean*.6f,y-12,-9+lean*.6f,y-11,-12+lean*.6f,y-6,-8+lean*.6f,y,-16+lean*.6f,y-1,-13+lean*.6f,y-6);
        Legs(false,true);
        c.Ball(8+lean,y-1,8.5f,7.5f,skin);
        for(int i=0;i<2;i++)c.Spike(Bone,10+lean+i*4,y+4,1.4f-.8f*p.Hit,8,3.4f);
        string glow=p.Wind>0?"fffbd2":"ff7a3c";
        c.Dot(7+lean,y-4,10,5,"170f22");
        c.Dot(8+lean,y-3,2,3,glow);c.Dot(13+lean,y-3,3,3,glow);c.Dot(11+lean,y-5,1,1,glow);c.Dot(15+lean,y-5,1,1,glow);
        c.Dot(8+lean,y-3,1,1,"fffbe0");c.Dot(13+lean,y-3,1,1,"fffbe0");
        Legs(false);
        Horns(c,p,5+lean,y-7);
    }
}
