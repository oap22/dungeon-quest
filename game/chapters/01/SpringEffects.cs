using System;
using Godot;
using V=System.Numerics.Vector2;

public partial class Room
{
    void SpringGem(int x,int y)
    {
        for(int j=-10;j<=10;j++){
            int w=(11-Math.Abs(j))*2/3;
            Box(x-w,y+j,w*2+1,1,"ffcb75");
            if(w>1)Box(x-w+1,y+j,w*2-1,1,j<0?"a9ffcd":"43ad9b");
        }
        Stroke(x,y-7,x-4,y,1,"ffffff");
    }

    void ReturnSpring(int x,int y,float t)
    {
        for(int i=0;i<105;i++){
            float f=Math.Clamp(t*1.7f-i*.005f,0,1);
            double a=i*2.4+f*3;
            int u=(int)(x+(240-x)*f+Math.Sin(a)*Math.Sin(f*Math.PI)*66);
            int v=(int)(y-25+(140-y)*f-Math.Sin(f*Math.PI)*(28+i%65));
            if(f<1)Box(u,v,2,2,i%2==0?"ffc86a":"b2ffe4");
            if(t>.45f){
                double r=(t-.45f)*170+i%4;
                Box(240+(int)(Math.Sin(a)*r),130+(int)(Math.Cos(a)*r*.48),2,1,"9efbd1");
            }
        }
        if(t>.65f)SpringGem(240,115);
    }

    void SpringAttacks(Sanctuary s)
    {
        if(s.Phase==Sanctuary.Move.Scrape){
            for(int i=24;i<400;i+=8){
                var q=s.Stag.Enemy+s.Direction*i;
                if(Encounter.Inside(q)!=q)break;
                Box((int)q.X,(int)q.Y,4,2,"ffbb65");
            }
        }
        if(s.Phase==Sanctuary.Move.Rear){
            Ring(s.Stag.Enemy,61,"ff8959");
            Ring(s.Stag.Enemy,61*Math.Min(1,s.Time),"ffc882");
        }
        if(s.ImpactPoint is V hit && s.Dust>0){
            float t=1-s.Dust/.7f;
            int radius=(int)(61*Math.Min(1,t*2.4));
            for(int i=0;i<135;i++){
                double a=i*2.399963;
                int u=(int)(hit.X+radius*Math.Cos(a)),v=(int)(hit.Y+radius*Math.Sin(a));
                if(t<.45f){
                    Box(u-2,v,5,2,"b65b39");Box(u-1,v-1,3,2,"ffe5a0");
                }
                int h=(int)(Math.Sin(t*Math.PI)*(5+i%21));
                if(i%4==0)Box(u,v-h,3,2,t<.6f?"c79564":"84655a");
                if(i%12==0){
                    int px=(int)hit.X,py=(int)hit.Y;
                    for(int k=1;k<=5;k++){
                        int dx=(int)(hit.X+radius*k/5*Math.Cos(a+k%2*.1)),dy=(int)(hit.Y+radius*k/5*Math.Sin(a+k%2*.1));
                        Stroke(px,py,dx,dy,2,"1b1522");Stroke(px,py+1,dx,dy+1,1,t<.36?"ffa64a":"6e5451");
                        px=dx;py=dy;
                    }
                }
            }
        }
    }

    void SpringRoots(Sanctuary s,bool front)
    {
        if(s.Phase is Sanctuary.Move.Ripple or Sanctuary.Move.Thorns){
            bool warn=s.Phase==Sanctuary.Move.Ripple;
            int u=(int)s.Target.X,v=(int)s.Target.Y;
            if(warn && !front){
                Ring(s.Target,34,"ffd698");Ring(s.Target,s.Time*29,"fd7337");
            }
            float height=warn?0:Math.Min(1,(1.2f-s.Time)*8)*Math.Min(1,s.Time*3);
            for(int i=0;i<8;i++){
                double a=i*Math.PI/4;
                int dx=(int)(Math.Cos(a)*(23+i%3*4)),dy=(int)(Math.Sin(a)*(23+i%3*4));
                int px=u+dx,py=v+dy;
                if((py>=s.Stag.Enemy.Y-6)!=front)continue;
                Stroke(px,py,u+dx/2,v+dy/2,2,"241724");
                Stroke(px,py-1,u+dx/2,v+dy/2-1,1,"e3853c");
                if(height<=0)continue;
                int tip=py-(int)((front?18+i%4*4:27+i%4*7)*height);
                Branch(px,py,px-dx/3,tip,9,"9b4a2b","ffc453",i%2==0?5:-5);
                Branch(px,py-5,px+dx/3,py-(int)(18*height),4,"a86934","ffd77a");
                Stroke(px-dx/3,tip,px-dx/3,tip+4,1,"ffebaa");
            }
        }
    }

    // Pillars keep the damage of every charge until the fight ends.
    void BrokenPillars(Sanctuary s,bool front)
    {
        float t=1-s.CrashTime/Sanctuary.CrashSeconds;
        for(int k=0;k<4;k++){
            int hurt=s.Cracks[k];
            if(hurt==0 || (Sanctuary.Pillars[k].Y>s.Stag.Enemy.Y)!=front)continue;
            int x=(int)Sanctuary.Pillars[k].X,y=(int)Sanctuary.Pillars[k].Y;
            for(int c=0;c<hurt*2;c++){
                int a=x-9+Hash(k,c)%18,b=y-34+Hash(c,k+7)%8;
                for(int j=0;j<5;j++){
                    int u=Math.Clamp(a-5+Hash(k*7+c,j)%11,x-11,x+11),v=b+5+Hash(j,c)%3;
                    Stroke(a,b,u,v,2,"100b14");Box(a+2,b,1,2,"b9a888");
                    (a,b)=(u,v);
                }
            }
            if(hurt>1)for(int j=0;j<9;j++)Box(x+12-j,y-38+j*2,j+1,2,"241d28");
            for(int i=0;i<4+hurt*4;i++){
                int a=x-24+Hash(i,k+3)%48,b=y+3+Hash(k,i)%9,w=2+Hash(i,i)%4;
                Box(a-1,b-w/2-1,w+2,w,"140f18");Box(a,b-w/2,w,w-1,"7b7068");Box(a,b-w/2,w,1,"c0b196");
            }
        }
        if(s.CrashTime<=0 || !front)return;
        var at=Sanctuary.Pillars[s.Struck];
        int px=(int)at.X,py=(int)at.Y-24;
        if(t<.13f){
            // One bright frame of impact.
            for(int i=0;i<14;i++){
                double a=i*Math.PI/7;
                Stroke(px,py,px+(int)(Math.Cos(a)*(i%2==0?40:24)),py+(int)(Math.Sin(a)*(i%2==0?30:18)),3,"fff0b8");
            }
            Oval(px,py,15,13,"ffffff");
        }
        for(int i=0;i<34;i++){
            double a=i*2.4;
            float speed=22+Hash(i,3)%46,v=t*1.25f;
            int u=px+(int)(Math.Cos(a)*speed*Math.Min(1,v*1.4f)),w=2+i%4;
            int h=(int)(py+Math.Sin(a)*8-70*v+118*v*v);
            int floor=(int)at.Y+4+i%13;
            if(h>floor)h=floor;
            Box(u-1,h-1,w+2,w+1,"140f18");Box(u,h,w,w-1,i%3==0?"b8a88c":"7b7068");Box(u,h,w,1,"dccfb0");
        }
        for(int i=0;i<16;i++)Dust(px-30+i*4,(int)at.Y+3+i%3*2,Math.Min(1,t*1.3f+i%4*.05f),i<8?-1:1);
        // Grit shakes loose from the vault.
        for(int i=0;i<40;i++){
            int fall=(int)(t*t*300)-Hash(i,5)%70;
            if(fall is >0 and <190)Box(90+Hash(i,6)%300,20+fall,1+i%2,2+i%3,"a59a8c");
        }
    }
    // A short jolt of the whole room, strongest at the moment of contact.
    void Jolt()
    {
        if(visit.Shrine is not Sanctuary s || visit.Map!=Visit.Place.Mill)return;
        float left=s.CrashTime-(Sanctuary.CrashSeconds-.32f);
        if(left<=0 || shake==0)return;
        int reach=1+(int)(left*13*ShakePart),dx=(int)(clock*60)%2==0?reach:-reach,dy=(int)(clock*37)%2==0?reach/2:-reach/2;
        var still=frame.Duplicate();
        frame.BlitRect(still,Canvas.Window,Canvas.Window.Position+new Vector2I(dx,dy));
    }
}
