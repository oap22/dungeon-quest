using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void ThirdGround(Fiend one,Horde horde)
    {
        int x=(int)one.Body.Enemy.X-cx,y=(int)one.Body.Enemy.Y-cy;
        // The first creature that listens to the sea draws the sea for all of them.
        if(one is MadSailor or Tidewalker && horde.Pack.Find(f=>f.Body.Life>0 && f is MadSailor or Tidewalker)==one)SeaBreath(horde.Clock);
        switch(one){
            case MadSailor {Held:>0} s:
                Net(s.Net,27,.9f);
                break;
            case MadSailor {Role:MadSailor.Part.Hook,Striking:true} s:
                Rope(s.Body.Enemy-new V(0,18),s.Body.Enemy+s.Aim*s.Cover.Far*Math.Min(1,s.Swept*1.6f)-new V(0,8));
                break;
            case MadSailor {Role:MadSailor.Part.Net,Warning:true} s when s.Ready>.55f:
                // The net is in the air. Its shadow lands where it will.
                Net(V.Lerp(s.Body.Enemy-new V(0,40),s.Target,(s.Ready-.55f)/.45f),8+42*(s.Ready-.55f),.8f);
                break;
            case FogSwimmer eel when eel.Warning:
                // The fog opens in front of it.
                var side=new V(-eel.Aim.Y,eel.Aim.X);
                for(float i=0;i<eel.Cover.Far*eel.Ready;i+=2)foreach(int d in new[]{-1,1}){
                    float w=(eel.Cover.Wide+3+3*MathF.Sin(i*.2f+clock*4))*d;
                    for(int k=0;k<5;k++)Ink(eel.Body.Enemy+eel.Aim*i+side*(w+k*d),Canvas.Ink("dcebea"),.5f-.09f*k);
                }
                break;
            case Songstress siren when siren.Warning || siren.Striking:
                float pull=siren.Striking?1-(siren.Swept*3%1):1;
                for(int ring=0;ring<4;ring++){
                    float r=(ring+pull)/4*Songstress.Hears;
                    for(int i=0;i<540;i++)if(i%30<20){
                        float a=i*MathF.Tau/540;
                        for(int k=0;k<2;k++)Ink(siren.Body.Enemy+new V(MathF.Cos(a)*(r-k),MathF.Sin(a)*(r-k)),Canvas.Ink(siren.Shielded?"8ea7b8":"b9a3f2"),(siren.Striking?.85f:.7f*siren.Ready)*(1-r/Songstress.Hears*.5f));
                    }
                }
                break;
            case GreatScraper {Striking:true} big:
                for(float i=30;i<V.Distance(big.Rolls,big.Body.Enemy);i+=3)Ink(big.Body.Enemy+big.Aim*i+new V(MathF.Sin(i)*7,MathF.Cos(i*1.7f)*5),Canvas.Ink("7a4a2a"),.6f);
                break;
            case Doorway door when door.Warning && door.Ready>.4f:
                for(int i=0;i<5;i++){float a=-2.6f+i*.52f;var p=door.Target+new V(MathF.Cos(a)*12,MathF.Sin(a)*8);for(int k=0;k<4;k++)Ink(p+new V(0,k),Canvas.Ink("120d16"),.5f);}
                break;
            case Statue ice when !ice.Watched && ice.Awake>=0 && ice.Body.Attack<=0:
                // The ice creaks where it walks.
                for(int i=0;i<5;i++){
                    float a=i*1.256f+(int)(clock*4)*.7f;
                    for(int k=5;k<13+i%2*4;k++)Ink(ice.Body.Enemy+new V(MathF.Cos(a+k*.03f)*k,MathF.Sin(a+k*.03f)*k*.5f),Canvas.Ink("e8fbff"),.8f);
                }
                break;
            case Tunneler deep when deep.Hidden:
                for(int i=0;i<9;i++){
                    var p=deep.Body.Enemy-deep.Aim*i*4+new V(MathF.Sin(i*2.1f)*3,0);
                    Oval((int)p.X-cx,(int)p.Y-cy,7-i/2,4-i/3,i%2==0?"c8dcea":"f2faff");
                }
                if(deep.Warning)for(float i=8;i<deep.Cover.Far*deep.Ready;i++)Ink(deep.Body.Enemy+deep.Aim*i+new V(MathF.Sin(i*.5f)*3,MathF.Cos(i*.37f)*2),Canvas.Ink("3d5f7e"),.85f);
                break;
            case UnderIce light when light.Hidden:
                // Only a light, down there. It is not a small one.
                float swell=light.Warning?1+.5f*light.Ready:1+.12f*MathF.Sin(clock*3);
                frame.Glow(x,y,(int)(34*swell),(int)(22*swell),Canvas.Ink(light.Warning?"fff2a8":"7fe4ff"),light.Warning?.4f+.4f*light.Ready:.42f);
                Oval(x,y,(int)(5*swell),(int)(3*swell),light.Warning?"fff8d0":"c8f6ff");
                if(light.Warning)for(int i=0;i<7;i++){
                    float a=i*.9f;
                    for(int k=4;k<4+22*light.Ready;k++)Ink(light.Body.Enemy+new V(MathF.Cos(a+k*.04f)*k,MathF.Sin(a+k*.04f)*k*.8f),Canvas.Ink("f4feff"),.85f);
                }
                break;
        }
    }
    partial void ThirdBody(Fiend one,Horde horde,ref bool drawn)
    {
        int x=(int)one.Body.Enemy.X-cx,y=(int)one.Body.Enemy.Y-cy;
        int way=one.Aim.X>=0?1:-1;
        switch(one){
            case FogSwimmer {Hidden:true}:Ripple(x,y,true);drawn=true;break;
            case Tunneler {Hidden:true} or UnderIce {Hidden:true}:drawn=true;break;
            case Doorway {Unfolding:true} tall:
                // A door that nobody saw before. It is too tall and too thin.
                drawn=true;
                int high=(int)(96*Math.Clamp(tall.Awake*4+.3f,0,1));
                Box(x-13,y-high-3,26,high+3,"3a2026");Box(x-11,y-high,22,high,"0b070d");Box(x-13,y-high-3,26,1,"8f5a4a");
                if(tall.Awake>=0)frame.BlendRect(Model(tall.Art,HordePose(tall),way).Body,new(0,0,Bestiary.All[tall.Art].Width,Bestiary.All[tall.Art].Height),new(x-Bestiary.All[tall.Art].Width/2+way*9,y-Bestiary.All[tall.Art].Foot));
                break;
            case GreatScraper big:
                drawn=true;
                var ball=big.Striking?big.Rolls:big.Body.Enemy+big.Aim*32;
                bool gone=big.Open && big.Body.Attack>big.Blow.After*.45f;
                void Ball(){if(!gone)Pedestal("Name Ball",new((int)(clock*(big.Striking?16:big.Body.Attack>0?2:5))%8),way,(int)ball.X-cx,(int)ball.Y-cy);}
                if(ball.Y<big.Body.Enemy.Y)Ball();
                Beast(big.Art,big.Body,HordePose(big),way);
                if(ball.Y>=big.Body.Enemy.Y)Ball();
                break;
            case Mender {Throws:true} troll when troll.Warning || troll.Striking:
                drawn=true;
                Beast(troll.Art,troll.Body,HordePose(troll),way);
                float fly=troll.Striking?1:Math.Max(0,(troll.Ready-.6f)/.4f);
                if(fly<=0)break;
                var at=V.Lerp(troll.Body.Enemy-new V(0,62),troll.Target-new V(0,8),fly)-new V(0,MathF.Sin(fly*MathF.PI)*34);
                int u=(int)at.X-cx,v=(int)at.Y-cy;
                Box(u-9,v-9,18,17,"24507e");Box(u-8,v-8,16,15,"6fa8cf");Box(u-8,v-8,16,4,"dff7ff");Box(u-6,v-3,3,8,"a9d8ec");
                break;
        }
    }
    // The height of the foam in each column.
    static float[] seaRows;
    /// <summary>The sea comes in and goes out with something's breath. The foam shows which way it goes.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void SeaBreath(float time)
    {
        float turn=time%ThirdFolk.Breath/ThirdFolk.Breath;
        bool comes=ThirdFolk.SeaComesIn(time);
        float full=.5f-.5f*MathF.Cos(turn*MathF.Tau);
        if(seaRows==null){
            var rows=new float[7*(View.Width+100)];
            for(int row=0;row<7;row++)for(int i=0;i<View.Width+100;i++)rows[row*(View.Width+100)+i]=View.Top+row*44+20+4*MathF.Sin((i+View.Left-50)*.09f+row);
            seaRows=rows;
        }
        uint foam=Canvas.Bits("e6fff8"),under=Canvas.Bits("6fb7b0");int bright=Canvas.Weight(.18f+.42f*full),soft=Canvas.Weight(.12f+.36f*full);
        for(int row=0;row<7;row++){
            float shift=(comes?1:-1)*(turn*2%1)*44+row*17;
            for(int i=View.Left-50;i<View.Right+50;i++){
                if((i+row*31)%58>34)continue;
                float v=seaRows[row*(View.Width+100)+i-View.Left+50];
                var p=new V(i+shift+cx,v+cy);
                int x=(int)MathF.Round(p.X)-cx;
                frame.Tint(x,(int)MathF.Round(p.Y)-cy,foam,bright);frame.Tint(x,(int)MathF.Round(p.Y+1)-cy,under,soft);
            }
        }
    }
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Net(V at,float r,float strength)
    {
        for(int j=-(int)r;j<=r;j++)for(int i=-(int)r;i<=r;i++)
            if(i*i+j*j<=r*r && ((i+j+400)%7==0 || (i-j+400)%7==0 || i*i+j*j>(r-1.5f)*(r-1.5f)))Ink(at+new V(i,j),Canvas.Ink("d9c79a"),strength);
    }
    void Rope(V from,V to)
    {
        float far=V.Distance(from,to);
        for(float i=0;i<far;i++){var p=V.Lerp(from,to,i/far);Ink(p,Canvas.Ink((int)i%4<2?"e3cf9c":"8a6a44"),1);Ink(p+new V(0,1),Canvas.Ink("4a3626"),.8f);}
        for(int k=-4;k<=4;k++)Ink(to+new V(k,Math.Abs(k)-3),Canvas.Ink("eaf2f4"),1);
    }
}
