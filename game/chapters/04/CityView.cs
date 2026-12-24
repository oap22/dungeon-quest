using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void FourthGround(Fiend one,Horde horde)
    {
        switch(one){
            case UnseenHound hound:
                foreach(var (at,way,age) in hound.Prints){
                    var side=new V(-way.Y,way.X);
                    float strength=.85f*(1-age/1.6f);
                    // One pad and four claws, turned the way it walked.
                    for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++)Ink(at+way*i+side*j,hordeDark,strength);
                    for(int i=-2;i<=1;i++)for(int k=0;k<2;k++)Ink(at+way*(4+k-Math.Abs(i+.5f))+side*(i*1.7f+.8f),hordeDark,strength);
                }
                break;
            case BellRinger {Striking:true} ringer:
                Rung(ringer.Body.Enemy,ringer.Swept,ringer.Rings);
                break;
            case BellRinger {Open:true} ringer:
                Rung(ringer.Body.Enemy,1+(1-ringer.Body.Attack/ringer.Blow.After)*1.5f,ringer.Rings);
                break;
            case Butler butler:
                // He has heard you: small rings run out from the sound.
                if(butler.Noise>.12f && butler.Seated<=0)for(int ring=0;ring<2;ring++){
                    float t=(clock*1.3f+ring*.5f)%1,r=8+26*t;
                    for(int i=0;i<90;i++){float a=i*MathF.Tau/90;Ink(butler.Heard+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*.6f),Canvas.Ink("e8e2f4"),(1-t)*butler.Noise*.7f);}
                }
                if(butler.Seated>0)Pedestal("Butler Chair",new(0),1,(int)butler.Chair.X-cx,(int)butler.Chair.Y-cy-2);
                break;
        }
    }
    void Rung(V at,float t,int count)
    {
        for(int ring=0;ring<count;ring++){
            float r=(18+70*t)*(1-ring*.18f);
            for(int i=0;i<300;i++){float a=i*MathF.Tau/300;Ink(at+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*.7f-6),Canvas.Ink(count>2?"ff8a5a":"ffd27a"),.8f*Math.Max(0,1-t*.4f));}
        }
    }
    partial void FourthBody(Fiend one,Horde horde,ref bool drawn)
    {
        int x=(int)one.Body.Enemy.X-cx,y=(int)one.Body.Enemy.Y-cy,way=one.Aim.X>=0?1:-1;
        if(one is UnseenHound hound){
            drawn=true;
            if(hound.Under){Beast("Hound Table",hound.Body,HordePose(hound),way,0,false);return;}
            Pedestal("Hound Table",new(0),1,(int)hound.Table.X-cx,(int)hound.Table.Y-cy);
            // Between two blows there are only prints. The eyes open for the growl.
            if(hound.Body.Attack<=0 && hound.Body.Flash<=0)return;
            if(hound.Bare)Beast(hound.Art,hound.Body,HordePose(hound),way);
            else frame.BlendRect(Model("Hound",HordePose(hound),way).Body,new(0,0,Bestiary.All["Hound"].Width,Bestiary.All["Hound"].Height),new(x-Bestiary.All["Hound"].Width/2,y-Bestiary.All["Hound"].Foot));
        }
        if(one is BellRinger ringer){
            drawn=true;
            Beast(ringer.Art,ringer.Body,HordePose(ringer),way);
            // Three small lights count the rings.
            for(int i=0;i<3;i++)Box(x-8+i*7,y+7,4,3,i<ringer.Rings?"ff8a5a":"3a2c38");
        }
    }
}
