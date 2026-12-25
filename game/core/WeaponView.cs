using Godot;
using System;

public partial class Room
{
    // Call after the traveller and room are drawn. Outfit moves the weapon and its trail.
    // This adds the light that leaves the weapon and crosses the ground.
    void DrawSignature()
    {
        var hero=visit.Hero;
        if(hero.SpecialTime<=0)return;
        int x=(int)Math.Round(visit.Feet.X-visit.Camera.X)+cx;
        int y=(int)Math.Round(visit.Feet.Y-visit.Camera.Y)+cy;
        float p=Math.Clamp(hero.SpecialProgress,0,1);
        float angle=hero.SpecialFacing*MathF.PI/4,ax=MathF.Cos(angle),ay=MathF.Sin(angle);
        var (edge,light)=HeldArt.Trail(hero.SpecialKind);
        if(hero.SpecialCharging){
            // Light gathers while a charge builds. A ring on the ground pulses when it is ready.
            if(p>=1){Wave(20,MathF.PI,light,2,.7f+.25f*MathF.Sin(clock*12));return;}
            for(int i=0;i<8;i++){
                float a=i*MathF.PI/4+p*3,far=30-22*((p*3+i*.37f)%1);
                Box(x+(int)(MathF.Cos(a)*far),y-19+(int)(MathF.Sin(a)*far*.7f),2,2,light);
            }
            return;
        }
        // A lance of light that leaves the tip of the drawn weapon and runs out to the given distance.
        // It thickens from a thin tail, closes in a point, and breaks into dashes on the way out.
        void Bolt(float turn,int length,int width)
        {
            string deep=hero.SpecialKind=="trident"?"2c93b3":"7e68c8";
            float a=angle+turn,c=MathF.Cos(a),s=MathF.Sin(a),flight=Math.Clamp(p*2.6f,0,1);
            if(flight>=1)return;
            var held=WeaponRig.Sample(hero.SpecialKind,hero.SpecialFacing,new(Act.Kind.Release,p),false,0,Vector2.Zero);
            var tip=WeaponRig.Bow(hero.SpecialKind)?held.Left:held.Along(HeldArt.Span(hero.SpecialKind).Tip-1);
            // Match the slope of the weapon but keep the full distance up and down the screen.
            float slope=WeaponRig.Flat+(1-WeaponRig.Flat)*Math.Abs(ay)*Math.Abs(ay);
            Vector2 start=new(x-24+tip.X,y-47+tip.Y),end=new(x+c*length,y-21+s*length*slope),way=end-start;
            float full=way.Length(),from=full*flight*flight,to=full*Math.Min(1,flight*2.2f+.15f),run=to-from,broken=Math.Max(0,flight-.45f);
            if(run<2)return;
            way/=full;
            var across=new Vector2(-way.Y,way.X);
            float half=width*.5f+1;
            for(int pass=0;pass<2;pass++)for(float r=0;r<=run;r+=.5f){
                float part=r/run,w=Math.Min(part<.66f?.5f+(half-.5f)*part/.66f:half,(run-r)*half/5+.3f);
                // Gaps open from the tail forward.
                if((r+from*.4f)%10<broken*(13-7*part))continue;
                w*=1-broken*.7f;
                // A slim bolt keeps the colour of its weapon. Only one line in the front third burns white.
                if(pass==1)w=width>2?w>1.2f?w*.42f:part>.4f?.4f:-1:part>.66f?.2f:-1;
                for(float k=-w;k<=w;k+=.5f){
                    var at=start+way*(from+r)+across*k;
                    Box((int)MathF.Round(at.X),(int)MathF.Round(at.Y),1,1,pass==1?"ffffff":width<3?part<.5f?deep:Math.Abs(k)>w-.8f && part>.8f?edge:light:part<.45f?light:edge);
                }
            }
        }
        // A broken line of light on the ground. It fades as the move ends unless given a strength.
        void Wave(float radius,float half,string color,int width,float? strength=null)
        {
            float glow=strength??Math.Clamp((1-p)*1.8f,0,.95f);
            for(float a=-half;a<=half;a+=.7f/radius)for(int j=0;j<width;j++){
                if(((int)(a*14+40)&3)==0)continue;
                int u=(int)(MathF.Cos(angle+a)*(radius-j)),v=(int)(MathF.Sin(angle+a)*(radius-j)*WeaponRig.Flat);
                // The far half of the ring runs behind the traveller.
                if(v<0 && outfit.Covers(u,v))continue;
                frame.Tint(x+u,y+v,Canvas.Ink(color),glow);
            }
        }
        switch(hero.SpecialKind)
        {
            case "crescent": Wave(22+42*p,MathF.PI,light,2);break;
            case "trident": Bolt(0,58,2);Bolt(-.16f,48,1);Bolt(.16f,48,1);break;
            case "winter": Wave(20+40*p,1.25f,light,4);Wave(14+34*p,1.1f,edge,2);break;
            case "saber": case "fang": Wave(8+18*p,MathF.PI,light,1);break;
            case "rapier": if(p<.8f)Wave(16,MathF.PI,edge,1);break;
            case "maul": Wave(16+42*p,MathF.PI,light,3);Wave(10+30*p,MathF.PI,edge,1);break;
            case "sting":
                for(int i=0;i<5 && p<.6f;i++){
                    float far=30+i*3+p*14;
                    Box(x+(int)(ax*far)+(i%2*4-2),y-22+(int)(ay*far*WeaponRig.Flat)-(int)(12*p)+i,2,2,i%2==0?edge:light);
                }
                break;
            case "starfall":
                Bolt(0,120,1);
                if(hero.SpecialCharge>=WeaponCombat.For("starfall").ChargeSeconds){Bolt(-.3f,105,1);Bolt(.3f,105,1);}
                break;
            case "dawnbringer": Bolt(0,66,4);Wave(14+20*p,.9f,light,2);break;
        }
    }
}
