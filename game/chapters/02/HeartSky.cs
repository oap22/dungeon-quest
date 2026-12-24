using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

// The live parts of the hall at the bottom of the mine: the stars, the heart, the forges and what moves in the air.
public partial class Room
{
    readonly record struct Star(short X,short Y,byte Size,bool Below,string Bright,string Dim,float Phase);
    Star[] skyStars;
    static readonly float[] openRing=new float[4];
    /// <summary>Every star in the hall. Some shine up from the floor, because the stone is worn smooth.</summary>
    /// <param name="lit">How bright each place in the sky is. Null leaves all of them on.</param>
    /// <param name="shut">1 closes every star, as an eye closes.</param>
    void StarSky(Func<V,float> lit=null,float shut=0)
    {
        if(skyStars==null){
            var pick=new Random(4711);
            var all=new Star[620];
            for(int i=0;i<all.Length;i++){
                int x=pick.Next(View.Left,View.Right),y=pick.Next(View.Top,View.Bottom),roll=pick.Next(100);
                bool below=HeartRing.Edge(new(x,y))>1;
                var (bright,dim)=(roll%5) switch{0=>("ffd8a0","8a6a50"),1=>("ffb080","7a4a3c"),2=>("ffffff","8890b8"),_=>("b4ccff","54669c")};
                all[i]=new((short)x,(short)y,(byte)(roll<4?3:roll<16?2:1),below,bright,dim,(float)pick.NextDouble()*6.28f);
            }
            skyStars=all;
        }
        foreach(var s in skyStars){
            float power=lit?.Invoke(new(s.X,s.Y))??1;
            if(power<.08f)continue;
            bool high=power>.45f && MathF.Sin(clock*(1.2f+s.Phase*.3f)+s.Phase*7)>-.55f;
            var ink=Canvas.Ink(high?s.Bright:s.Dim);
            if(shut>0){
                // The lid comes down over the light, and only a line is left.
                if(shut<.85f && s.Size>1){for(int i=-s.Size;i<=s.Size;i++)frame.SetPixel(s.X+i,s.Y,ink);}
                continue;
            }
            if(s.Below){
                // A reflection is long and weak.
                frame.Tint(s.X,s.Y,ink,high?.5f:.28f);
                if(s.Size>1){frame.Tint(s.X,s.Y+1,ink,.26f);frame.Tint(s.X,s.Y-1,ink,.26f);frame.Tint(s.X,s.Y+2,ink,.12f);}
                continue;
            }
            frame.SetPixel(s.X,s.Y,ink);
            if(s.Size>1){var c=Canvas.Ink(s.Dim);frame.SetPixel(s.X-1,s.Y,c);frame.SetPixel(s.X+1,s.Y,c);frame.SetPixel(s.X,s.Y-1,c);frame.SetPixel(s.X,s.Y+1,c);}
            if(s.Size>2 && high){var c=Canvas.Ink(s.Dim);frame.SetPixel(s.X-2,s.Y,c);frame.SetPixel(s.X+2,s.Y,c);frame.SetPixel(s.X,s.Y-2,c);frame.SetPixel(s.X,s.Y+2,c);frame.SetPixel(s.X,s.Y-3,c);}
        }
    }
    /// <summary>The heart. It is a star that beats, and it hangs from its own vessels.</summary>
    /// <param name="beat">0 at rest, 1 at the top of a beat.</param>
    /// <param name="power">How much heat is left in it.</param>
    void StarHeart(float beat,float power=1)
    {
        int cx=(int)HeartRing.Heart.X,cy=(int)HeartRing.Heart.Y;
        float r=25+2.2f*beat;
        // Vessels run up out of sight. The beat climbs them.
        foreach(var (u,bend,thick) in new[]{(-13,-46,4.2f),(12,52,4.6f),(-3,-14,5.4f),(7,20,3.2f),(-19,-84,2.6f),(20,92,2.8f)})
            for(int j=0;j<110;j++){
                float t=j/109f,x=cx+u*(1-t*.4f)+bend*t*t+3*MathF.Sin(t*7+u),y=cy-13-t*92,w=thick*(1-t*.35f)+(MathF.Sin(t*9-clock*5+u)>.8f?1:0);
                bool pulse=((t*2-clock*.9f+u*.01f)%1+1)%1<.13f;
                for(float k=-w;k<=w;k++){
                    float q=k/w;
                    frame.SetPixel((int)(x+k),(int)y,Canvas.Ink(pulse&&MathF.Abs(q)<.5f?"ffb060":q<-.55f?"8a3c48":q<.2f?"642a40":q<.65f?"431c34":"2a1228"));
                }
            }
        // Light first, so that the ball sits inside it.
        frame.Glow(cx,cy,118,92,Canvas.Ink("ff9a50"),(.30f+.16f*beat)*power);
        frame.Glow(cx,cy,62,56,Canvas.Ink("ffd090"),(.5f+.25f*beat)*power);
        for(int i=0;i<26;i++){
            // Thin flames stand on the surface.
            float a=i*MathF.Tau/26+.1f*MathF.Sin(clock+i),h=(4+5*(.5f+.5f*MathF.Sin(clock*3+i*2.1f)))*power;
            for(float k=0;k<h;k+=.7f){float x=cx+(r+k)*MathF.Cos(a+k*.02f),y=cy+(r+k)*MathF.Sin(a+k*.02f);frame.Tint((int)x,(int)y,Canvas.Ink(k<h*.5f?"ffd080":"ff7a34"),.8f-.6f*k/h);}
        }
        int reach=(int)r+1;
        for(int j=-reach;j<=reach;j++)for(int i=-reach;i<=reach;i++){
            float d=(i*i+j*j)/(r*r);
            if(d>1)continue;
            float z=MathF.Sqrt(1-d),nx=i/r,ny=j/r;
            // Slow currents roll across the ball.
            float a=nx/(z+.55f)*3.1f+clock*.13f,b=ny/(z+.55f)*3.1f;
            float w=MathF.Sin(a*1.7f+MathF.Sin(b*2.1f+clock*.4f)*1.3f)+MathF.Sin(b*2.6f-a+MathF.Sin(a*3.1f)*.9f+clock*.23f);
            float vein=MathF.Abs(MathF.Sin(a*2.3f+1.4f*MathF.Sin(b*1.9f+1)))+.35f*MathF.Abs(MathF.Sin(b*4+a));
            float grain=((cx+i&1)*2+(cy+j&1)*3&3)*.06f;
            float heat=.34f+z*.42f+w*.12f-(nx+ny)*.13f+beat*.12f+grain-(1-power)*.45f;
            if(vein<.13f+.08f*beat)heat-=.3f;
            frame.SetPixel(cx+i,cy+j,Canvas.Ink(heat>.95f?"fffaea":heat>.8f?"ffecc4":heat>.64f?"ffd796":heat>.5f?"fbb562":heat>.36f?"ea8638":heat>.22f?"c25628":heat>.08f?"86301f":"4c1a1c"));
        }
        // Sparks fall upward, like the ash in the rest of the mine.
        for(int i=0;i<34;i++){
            float t=(clock*(.10f+i%5*.02f)+i*.137f)%1,a=i*2.39f;
            int x=cx+(int)((r+4+i%7*7)*MathF.Cos(a)+5*MathF.Sin(clock+i)),y=cy+(int)((r*.7f)*MathF.Sin(a))+34-(int)(t*104);
            Box(x,y,1,i%4==0?2:1,t>.8f?"7a3a30":i%3==0?"ffd9a0":"ff8a48");
        }
    }
    /// <summary>Warm light on the floor that swells with the beat.</summary>
    void HeartLight(float beat,float power=1)=>frame.Glow(240,120,210,120,Canvas.Ink("e8803c"),(.26f+.14f*beat)*power);
    /// <summary>Fire in the four forges. Heat runs from 1 down to 0, when they are dead.</summary>
    void StarForges(float heat)
    {
        foreach(var p in HeartRing.Anvils){
            int x=(int)p.X,y=(int)p.Y-27-HeartRing.ForgeBack;
            for(int i=0;i<34;i++){
                int u=x-11+i*7%23,v=y-2+i*5%5;
                float glow=heat-.25f+.4f*MathF.Sin(clock*3+i*1.9f);
                Box(u,v,2,1,heat<=.02f?"2a2634":glow>.7f?"ffd27a":glow>.3f?"f0803a":glow>0?"a83c24":"4a2028");
            }
            if(heat<=.02f){for(int i=0;i<3;i++){float t=(clock*.3f+i*.33f)%1;frame.Tint(x-4+i*4+(int)(3*MathF.Sin(t*5+i)),y-4-(int)(t*20),Canvas.Ink("8a90a8"),.4f*(1-t));}continue;}
            for(int i=-9;i<=9;i++){
                float h=heat*(10-MathF.Abs(i)*.75f)*(.75f+.4f*MathF.Sin(clock*9+i*1.7f)+.2f*MathF.Sin(clock*14+i*3.1f));
                for(int j=0;j<h;j++)Box(x+i,y-1-j,1,1,j<h*.3f?"fff0b8":j<h*.6f?"ffb648":j<h*.85f?"f0702c":"b03a24");
            }
            frame.Glow(x,y+4,54,38,Canvas.Ink("ff8a3c"),.5f*heat);
            for(int i=0;i<4;i++){float t=(clock*.7f+i*.25f+x*.01f)%1;Box(x-6+i*4+(int)(3*MathF.Sin(t*6+i)),y-6-(int)(t*26),1,1,t<.5f?"ffd27a":"e0602c");}
        }
    }
    /// <summary>The path of a dive. The stars on it go out, and an amber line shows its edge.</summary>
    /// <param name="progress">0 when the first star goes out, 1 when he comes through.</param>
    void DiveWarning(V from,V to,float progress)
    {
        var way=V.Normalize(to-from);var side=new V(-way.Y,way.X);
        float length=V.Distance(from,to),half=HeartRing.Body+3,seen=length*MathF.Min(1,progress*1.8f);
        for(int y=Arena.Top;y<=Arena.Bottom;y++)for(int x=Arena.Left;x<=Arena.Right;x++){
            var d=new V(x,y)-from;
            float t=V.Dot(d,way),k=V.Dot(d,side);
            if(t<0||t>seen||MathF.Abs(k)>half || HeartRing.Edge(new(x,y))<0)continue;
            // The floor under him loses its light as well.
            float deep=.34f+.34f*progress-(MathF.Abs(k)>half-5?.15f:0);
            if(((x&1)*2+(y&1)*3&3)*.25f<deep*1.5f)frame.Tint(x,y,Canvas.Ink("03030a"),deep);
        }
        for(float t=0;t<seen;t+=1){
            if((int)(t/7)%3==2 && !Late(progress))continue;
            foreach(int d in new[]{-1,1}){
                var p=from+way*t+side*(d*half);
                if(HeartRing.Edge(p)>0)Box((int)p.X,(int)p.Y,Late(progress)?2:1,Late(progress)?2:1,Warning(progress));
            }
        }
    }
    static float DiveDark(V p,V from,V to,float progress)
    {
        var way=to-from;
        float length=way.Length(),t=V.Dot(p-from,way)/length;
        way/=length;
        float off=MathF.Abs((p.X-from.X)*way.Y-(p.Y-from.Y)*way.X);
        return t<length*progress*1.8f && off<HeartRing.Body+7?0:1;
    }
    // The ground that each closing side takes, worked out once.
    Dictionary<(float,float,float,float),bool[]> frost;
    /// <summary>Frost on the side that closes next. The amber line is the exact edge of the ground he will take.</summary>
    void SqueezeWarning(float[] shut,float progress)
    {
        const int step=3;
        frost??=new();
        int wide=(Arena.Right-Arena.Left)/step+1,high=(Arena.Bottom-Arena.Top)/step+1;
        var side=(shut[0],shut[1],shut[2],shut[3]);
        if(!frost.TryGetValue(side,out var taken)){
        frost[side]=taken=new bool[wide*high];
        // He sweeps the ground between his resting place and his closed place.
        for(int k=0;k<=5;k++){
            var part=Array.ConvertAll(shut,v=>v*k/5f);
            for(int i=0;i<420;i++){
                var p=HeartRing.At(i/420f,part);
                int a0=(int)((p.X-HeartRing.Body-Arena.Left)/step),a1=(int)((p.X+HeartRing.Body-Arena.Left)/step),b0=(int)((p.Y-HeartRing.Body-Arena.Top)/step),b1=(int)((p.Y+HeartRing.Body-Arena.Top)/step);
                for(int b=Math.Max(0,b0);b<=Math.Min(high-1,b1);b++)for(int a=Math.Max(0,a0);a<=Math.Min(wide-1,a1);a++)
                    if(V.DistanceSquared(new(Arena.Left+a*step,Arena.Top+b*step),p)<HeartRing.Body*HeartRing.Body)taken[b*wide+a]=true;
            }
        }
        }
        bool At(int a,int b)=>a<0||b<0||a>=wide||b>=high||taken[b*wide+a];
        for(int b=0;b<high;b++)for(int a=0;a<wide;a++){
            if(!taken[b*wide+a])continue;
            int x=Arena.Left+a*step,y=Arena.Top+b*step;
            if(HeartRing.Edge(new(x,y))<0)continue;
            bool rim=!At(a-1,b)||!At(a+1,b)||!At(a,b-1)||!At(a,b+1);
            if(rim){Box(x,y,Late(progress)?3:2,2,Warning(progress));continue;}
            float h=Speck(a,b+300);
            for(int j=0;j<step;j++)for(int i=0;i<step;i++)frame.Tint(x+i,y+j,Canvas.Ink("9ed4f0"),.10f+.22f*progress);
            if(h>progress*.13f)continue;
            // Frost flowers open on the stone.
            int arm=2+(int)(h*37%3);
            for(int k=0;k<6;k++){float t=k*MathF.Tau/6+h*9;for(int j=0;j<=arm;j++)Box(x+(int)MathF.Round(j*MathF.Cos(t)),y+(int)MathF.Round(j*.75f*MathF.Sin(t)),1,1,j==0?"ffffff":j==arm?"7fb8dc":"d4f0fc");}
        }
    }
    /// <summary>Fire, sparks and dust on their way to his mouth.</summary>
    void DrinkSparks(V mouth,float strength)
    {
        foreach(var p in HeartRing.Anvils)for(int i=0;i<22;i++){
            float t=(clock*.55f+i/22f)%1,ease=t*t;
            var from=p+new V(-10+i*7%21,-30-HeartRing.ForgeBack);
            var mid=(from+mouth)*.5f+new V(0,-26+i%5*12);
            var at=from*(1-ease)*(1-ease)+mid*2*ease*(1-ease)+mouth*ease*ease;
            var next=from*(1-ease-.05f)*(1-ease-.05f)+mid*2*(ease+.05f)*(1-ease-.05f)+mouth*(ease+.05f)*(ease+.05f);
            if(i%4<4*strength)Stroke((int)at.X,(int)at.Y,(int)next.X,(int)next.Y,1,i%3==0?"ffe6a0":i%3==1?"ff9a3c":"c8502c");
        }
        for(int i=0;i<60;i++){
            // Air bends in from every side.
            float t=1-(clock*.8f+i*.0371f)%1,a=i*2.4f+t*1.6f,far=24+t*150;
            var at=mouth+new V(MathF.Cos(a)*far,MathF.Sin(a)*far*.62f);
            var to=mouth+new V(MathF.Cos(a-.10f)*(far-9),MathF.Sin(a-.10f)*(far-9)*.62f);
            for(float k=0;k<1;k+=.12f){var p=at+(to-at)*k;frame.Tint((int)p.X,(int)p.Y,Canvas.Ink("a8c8e8"),.35f*strength*(1-t*.6f));}
        }
        frame.Glow((int)mouth.X,(int)mouth.Y,34,28,Canvas.Ink("b080ff"),.5f*strength);
    }
    /// <summary>The cold breath: first the edge of the ground it will cover, then the cold itself.</summary>
    /// <param name="progress">0 to 1 while it is a warning. Above 1 it hurts.</param>
    void ColdBreath(V mouth,V aim,float progress)
    {
        bool now=progress>1;
        Color line=Canvas.Ink(now?"ffffff":Warning(progress)),pale=Canvas.Ink("cfeeff"),white=Canvas.Ink("ffffff"),light=Canvas.Ink("d4f2ff"),blue=Canvas.Ink("8cc8ec"),deep=Canvas.Ink("5a9ccc");
        System.Threading.Tasks.Parallel.For(Arena.Top,Arena.Bottom+1,y=>{
            bool left=false,here=HeartRing.Cold(new(Arena.Left,y),mouth,aim);
            for(int x=Arena.Left;x<=Arena.Right;x++){
                var p=new V(x,y);
                bool right=HeartRing.Cold(new(x+1,y),mouth,aim),cold=here,edge=!left||!right;
                left=here;here=right;
                if(!cold)continue;
                edge|=!HeartRing.Cold(new(x,y+1),mouth,aim)||!HeartRing.Cold(new(x,y-1),mouth,aim);
                bool stone=HeartRing.Edge(p)>=0;
                if(!now){
                    if(edge && stone)frame.SetPixel(x,y,line);
                    else if(stone && (x+y*2)%5==0)frame.Tint(x,y,pale,.12f+.2f*progress);
                    continue;
                }
                if(edge && (x+y)%3<2){frame.SetPixel(x,y,line);continue;}
                var d=p-mouth;
                float far=d.Length(),a=MathF.Atan2(d.Y,d.X);
                float flow=MathF.Sin(a*23+MathF.Sin(far*.05f-clock*9)*1.4f)+MathF.Sin(a*41-far*.02f+clock*3);
                // Four flat tones, broken by an ordered pattern.
                float tone=.66f+flow*.2f+((x&1)*2+(y&1)*3&3)*.09f-far*.0013f;
                if(tone>.95f)frame.SetPixel(x,y,white);
                else if(tone>.7f)frame.Tint(x,y,light,.9f);
                else if(tone>.45f)frame.Tint(x,y,blue,.8f);
                else frame.Tint(x,y,deep,.55f);
            }
        });
        if(!now)return;
        for(int i=0;i<70;i++){
            var way=V.Normalize(aim-mouth);
            float t=(clock*1.9f+i*.0713f)%1,off=(Speck(i,3)-.5f)*2;
            var p=mouth+way*(t*330)+new V(-way.Y,way.X)*off*(14+t*330*.42f);
            if(HeartRing.Cold(p,mouth,aim))Shard(p,way*(4+i%4*2),2.6f);
        }
        frame.Glow((int)mouth.X,(int)mouth.Y,60,48,Canvas.Ink("e0f8ff"),.8f);
    }
    /// <summary>Snow that falls from the tail before it lands.</summary>
    void TailFrost(V at,float progress)
    {
        const float reach=30;
        for(int i=0;i<90;i++){
            float a=i*2.4f,r=reach*MathF.Sqrt(Speck(i,8)),t=(clock*1.1f+Speck(i,21))%1;
            int x=(int)(at.X+MathF.Cos(a)*r),y=(int)(at.Y+MathF.Sin(a)*r*.62f);
            if(i<90*progress)Box(x,y,i%4==0?2:1,1,i%3==0?"ffffff":"a8d8f0");
            if(i%2==0)Box(x+(int)(3*MathF.Sin(t*6+i)),y-(int)((1-t)*120),1,i%5==0?2:1,i%3==0?"ffffff":"bfe4f6");
        }
        for(int i=0;i<100;i++){float a=i*MathF.Tau/100;Box((int)(at.X+MathF.Cos(a)*reach),(int)(at.Y+MathF.Sin(a)*reach*.62f),Late(progress)?2:1,1,Warning(progress));}
    }
}
