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
            // Every second pair rises from the tatter that leaves at that moment, low ones first. The rest start at his chest.
            bool low=i%4<2;
            int from=low?y+38-i:y-25,aside=low?Hash(i,7)%53-26:0;
            // Each spark keeps its own distance, so the cloud is full in the middle and thin at the edge.
            int reach=18+Hash(i,3)%52,rise=28+i%65+Hash(i,5)%19-9;
            int u=(int)(x+aside*(1-f)+(240-x)*f+Math.Sin(a)*Math.Sin(f*Math.PI)*reach);
            int v=(int)(from+(140-from)*f-Math.Sin(f*Math.PI)*rise);
            if(f<1)Box(u,v,2,2,i%2==0?"ffc86a":"b2ffe4");
            if(t>.45f){
                double r=(t-.45f)*170+i%4;
                Box(240+(int)(Math.Sin(a)*r),130+(int)(Math.Cos(a)*r*.48),2,1,"9efbd1");
            }
        }
        if(t>.65f)SpringGem(240,115);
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
