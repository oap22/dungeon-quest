using System;
using K=Patrol.Kind;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawPatrol(Patrol patrol)
    {
        foreach(var m in patrol.Pack){
            if(m.Body.Life<=0 || m.Warning<=0)continue;
            var target=m.Target-new V(cx,cy);
            string glow=m.Warning<.22f?"fffca0":"ff744e";
            if(m.Type==K.Eel){
                foreach(int y in new[]{96,350}){
                    for(int i=0;i<10;i++){
                        int a=363-cx,b=y-cy+i*7;
                        for(int j=0;j<9;j++){
                            int v=b+(int)(3*Math.Sin(clock*33+i+j*2));
                            Stroke(a+j*10,b,a+j*10+5,v,1,glow);
                            Stroke(a+j*10+5,v,a+j*10+10,b,1,glow);
                        }
                    }
                }
                continue;
            }
            Ring(target,m.Radius+1,"481833");Ring(target,m.Radius,glow);
            Ring(target,m.Radius*Math.Min(1,m.Warning*1.5f),glow);
            if(m.Plunge || m.Magic){
                for(int i=1;i<12;i++){
                    V p=V.Lerp(m.Origin,m.Target,i/12f);
                    Box((int)p.X-cx,(int)p.Y-cy,2,2,glow);
                }
            }
        }
        foreach(var m in patrol.Pack){
            if(m.Body.Life<=0)continue;
            int x=(int)m.Body.Enemy.X-cx,y=(int)m.Body.Enemy.Y-cy;
            if(x< -55 || x>535 || y< -5 || y>335)continue;
            int d=m.Body.Enemy.X<visit.Feet.X?1:-1;
            int bob=(int)(Math.Sin(clock*7+x)*2);
            string ink="211e39",ice="a2eafa",light="ecffff",steel="4a7595";
            string eye=m.Warning>0?"fff757":visit.Fallen>=5?"ff5699":"ff9951";
            if(m.Hidden || m.Type==K.Burrower && m.Warning>.18f){
                for(int j=0;j<3;j++)Oval(x,y,15-4*j,6-j*2,j==1?ice:"245977");
                continue;
            }
            Oval(x,y,13,4,"38405b");
            int h=y-12-bob;
            if(m.Airborne){
                h-=m.Warning is >0 and <.2f?5:17;
                int span=m.Type==K.Drake?31:20;
                int flap=(int)(Math.Sin(clock*10)*10);
                string wing=m.Type==K.Gull?light:m.Type==K.Drake?"4093b6":"775895";
                for(int side=-1;side<=1;side+=2)for(int i=0;i<span;i++){
                    int rise=(int)(Math.Sin(i*3.14/span)*10)+flap*i/span;
                    int length=4+(span-i)/3+(i%6)/2;
                    Box(x+side*i,h-rise,1,length,ink);
                    Box(x+side*i,h-rise+1,1,length-3,wing);
                    Box(x+side*i,h-rise+1,1,1,ice);
                }
                if(m.Type==K.Drake){
                    Stroke(x,h,x-17*d,h+10,6,ink);Stroke(x,h,x-17*d,h+10,3,steel);
                    Stroke(x-16*d,h+10,x-26*d,h+5,2,ice);
                    for(int i=0;i<4;i++)Stroke(x-i*d*4,h+i*2,x-i*d*4-3*d,h+i*2-6,2,light);
                }
                Oval(x,h,8,7,ink);Oval(x,h-1,6,5,wing);
                if(m.Type==K.Gull)Stroke(x+5*d,h,x+13*d,h+2,3,"e8973b");
                else for(int side=-1;side<=1;side+=2)Stroke(x+side*4,h-4,x+side*8,h-11,3,ink);
                Box(x+3*d-1,h-3,3,3,eye);
            }else if(m.Type==K.Brineclaw){
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<3;j++)Stroke(x+s*6,h+j*2,x+s*(10+j*3),y-2,2,ink);
                    Stroke(x+s*9,h,x+s*15,h-5,4,"973949");
                    Oval(x+s*15,h-7,6,6,ink);Oval(x+s*15,h-7,5,4,"ea7245");
                    Box(x+s*15-1,h-13,3,5,ink);
                }
                Oval(x,h,11,8,ink);Oval(x,h-1,9,6,"b94442");Box(x-6,h-6,11,2,"ffad69");
                Box(x-5,h-2,11,4,ink);Box(x-4,h-1,2,2,eye);Box(x+2,h-1,2,2,eye);
            }else if(m.Type is K.Eel or K.Burrower){
                for(int i=18;i>=0;i--){
                    int a=x+(9-i)*d,b=h+(int)(Math.Sin(clock*7+.26*i)*4)+i/3;
                    Oval(a,b,6-i/5,6-i/5,ink);
                    Oval(a,b-1,5-i/5,4-i/5,m.Type==K.Eel?"337e88":"7197be");
                    if(i%4==0)Box(a,b-6,2,3,ice);
                }
                Box(x+9*d,h-2+bob,2,2,eye);
                if(m.Type==K.Eel){
                    Stroke(x+8*d,h-4,x+11*d,h-14,1,ink);
                    Oval(x+11*d,h-15,4,4,"f59c32");Oval(x+11*d,h-16,3,2,"fffda0");
                }
            }else if(m.Type==K.Fang){
                Stroke(x-9*d,h,x-19*d,h-10,5,steel);
                for(int j=-1;j<=1;j+=2){
                    Stroke(x+7*j,h,x+7*j+bob*j,y,4,ink);
                    Stroke(x+8*d+4*j,h-7,x+8*d+6*j,h-16,4,ink);
                }
                Oval(x,h,12,7,ink);Oval(x,h-2,11,5,steel);
                Oval(x+9*d,h-5,8,7,ink);Oval(x+9*d,h-6,6,5,ice);
                Stroke(x+10*d,h-2,x+17*d,h,4,ink);
                Box(x+11*d-1,h-7,3,2,"d62956");Box(x+14*d,h,2,4,light);
            }else if(m.Type==K.Wisp){
                h-=12;
                for(int i=0;i<19;i++)Oval(x+(int)(3*Math.Sin(clock*5+i*.5)),h-17+i,1+i/2,3,steel);
                Oval(x,h,8,9,ice);Oval(x,h,5,6,light);Box(x-4,h,9,2,ink);
            }else{
                bool troll=m.Type==K.Troll,knight=m.Type==K.Knight,siren=m.Type==K.Siren;
                int w=troll?16:9;
                h-=troll?10:5;
                string coat=troll?"51819c":knight?"556491":siren?"208c89":"376364";
                for(int j=-1;j<=1;j+=2){
                    Stroke(x+5*j,h,x+7*j,y-2,6,ink);
                    Stroke(x+w*j,h-5,x+(w+3)*j,h+8,6,ink);
                    Stroke(x+w*j,h-5,x+(w+3)*j,h+6,4,coat);
                }
                Oval(x,h,w+1,w+1,ink);Oval(x,h-1,w-1,w-1,coat);
                Box(x-w+2,h,w*2-4,3,"bb8150");
                int b=h-w-4;
                Oval(x,b,9,9,ink);Oval(x,b,7,7,siren?"bc8065":steel);
                Box(x-7,b-2,14,4,ink);Box(x-4,b-1,3,2,eye);Box(x+2,b-1,3,2,eye);
                if(siren){
                    for(int j=-1;j<=1;j+=2)for(int i=0;i<25;i++)
                        Box(x+j*9-2+(int)(3*Math.Sin(clock*5+i*.3)),b-6+i,4,2,"285064");
                    Box(x-7,b-7,14,2,"f7ce73");
                }else if(troll){
                    for(int s=-1;s<=1;s+=2)Stroke(x+s*7,b-2,x+s*15,b-12,4,ice);
                    Stroke(x-6,b+2,x-7,b-2,2,light);
                }else{
                    Box(x-10,b-7,21,3,knight?ice:"ab4644");
                    if(knight)Box(x-1,b-12,3,14,ice);
                    int a=x+14*d;
                    Stroke(a,h+6,a,b-5,4,ink);Stroke(a,h+3,a,b-4,2,knight?ice:"ab7952");
                    Box(a-5,h-3,10,2,"d8a753");
                }
            }
            if(m.Body.Flash>0)Ring(new(x,h),12,light);
            if(m.Body.Life<m.MaxLife){
                Box(x-11,y+4,22,4,ink);
                Box(x-10,y+5,(int)Math.Ceiling(20*m.Body.Life/m.MaxLife),2,"ff8164");
            }
        }
    }
}
