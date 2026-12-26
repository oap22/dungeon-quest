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
        // A flash that leaves the tip and runs out to the given distance.
        void Bolt(float turn,int length,int width)
        {
            float a=angle+turn,c=MathF.Cos(a),s=MathF.Sin(a),flight=Math.Clamp(p*2.6f,0,1);
            if(flight>=1)return;
            float from=22+(length-22)*flight*flight,to=22+(length-22)*Math.Min(1,flight*2.2f+.15f);
            // Match the slope of the weapon but keep the full distance up and down the screen.
            float slope=WeaponRig.Flat+(1-WeaponRig.Flat)*Math.Abs(ay)*Math.Abs(ay);
            Stroke(x+(int)(c*from),y-21+(int)(s*from*slope),x+(int)(c*to),y-21+(int)(s*to*slope),width+2,light);
            Stroke(x+(int)(c*from),y-21+(int)(s*from*slope),x+(int)(c*to),y-21+(int)(s*to*slope),width,edge);
        }
        // A broken line of light on the ground. It fades as the move ends unless given a strength.
        void Wave(float radius,float half,string color,int width,float? strength=null)
        {
            float glow=strength??Math.Clamp((1-p)*1.8f,0,.95f);
            uint ink=Canvas.Bits(color);
            int weight=Canvas.Weight(glow);
            for(float a=-half;a<=half;a+=.7f/radius){
                if(((int)(a*14+40)&3)==0)continue;
                float c=MathF.Cos(angle+a),s=MathF.Sin(angle+a);
                for(int j=0;j<width;j++)frame.Tint(x+(int)(c*(radius-j)),y+(int)(s*(radius-j)*WeaponRig.Flat),ink,weight);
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
