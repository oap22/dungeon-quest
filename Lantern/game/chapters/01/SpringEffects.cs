using System;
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
}
