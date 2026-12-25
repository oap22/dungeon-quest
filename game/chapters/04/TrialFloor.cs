using Godot;
using System;

// Each trial of the Forgotten Armory has its own floor. Only the seal of the room keeps its gold light.
public partial class Room
{
    Canvas trialFloor;
    partial void TrialStone(ref bool painted)
    {
        if(relief==null || relief==trialFloor)return;
        Stonework.TrialFloor(relief,visit);
        trialFloor=relief;
        painted=true;
        // The first picture of this room was on the screen already.
        DrawRelief();
    }
}
internal partial class Stonework
{
    static readonly string[] Seals={"Precision","Defense","Mobility","Endurance","Adaptation"};
    internal static void TrialFloor(Canvas sheet,Visit visit)=>new Stonework(sheet,visit.Chamber.X*13+visit.Chamber.Y*7+400,visit.Progress.Blessed).Trial(visit.Chamber.Name);

    /// <summary>Move floor that is already there by a few tones. Joints and lamp light stay in it.</summary>
    void Wear(int x,int y,float d)
    {
        var p=c.GetPixel(x,y);
        float k=d/255;
        c.SetPixel(x,y,new Color(Math.Clamp(p.R+k,0,1),Math.Clamp(p.G+k,0,1),Math.Clamp(p.B+k*.92f,0,1),1));
    }
    void Worn(int x,int y,int w,int h,float d){for(int j=0;j<h;j++)for(int i=0;i<w;i++)Wear(x+i,y+j,d);}
    /// <summary>Turn brass that was laid into the floor to pale stone, two tones above what lies round it.</summary>
    bool Dull(int x0,int y0,int x1,int y1,Func<int,int,bool> inside,int dx,int dy)
    {
        // Where there is no brass left, there is nothing to mend.
        bool Brass(int x,int y){var p=c.GetPixel(x,y);return p.R-p.B>.09f && p.R-p.G>.03f;}
        bool gold=false;
        // Read first, so that a mended pixel is never the pattern for the next.
        var made=new System.Collections.Generic.List<(int X,int Y,Color Ink)>();
        for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)if(inside(x,y)){gold|=Brass(x,y);made.Add((x,y,c.GetPixel(x+dx,y+dy)));}
        if(!gold)return false;
        foreach(var (x,y,ink) in made)c.SetPixel(x,y,ink);
        foreach(var (x,y,_) in made)Wear(x,y,17);
        return true;
    }
    void Trial(string room)
    {
        // The long lines, their corner studs and the ring were gold on a fight floor.
        foreach(int y in new[]{28,262})foreach(int x in new[]{6,292})Dull(x,y,x+181,y+1,(a,b)=>true,0,4);
        foreach(int x in new[]{6,472})foreach(int y in new[]{28,186})Dull(x,y,x+1,y+75,(a,b)=>true,4,0);
        foreach(int x in new[]{7,473})foreach(int y in new[]{29,263}){
            if(!Dull(x-6,y-6,x+6,y+6,(a,b)=>(a-x)*(a-x)+(b-y)*(b-y)<=42,x<240?14:-14,0))continue;
            Disc(x,y,4,4,Tone(Stone,-30));Disc(x-1,y-1,3,3,Tone(Stone,8));Rect(x-2,y-3,3,1,Tone(Stone,34));Rect(x,y,1,1,Joint);
        }
        // The ring keeps its shape in worn stone. Each pixel borrows from the first plain floor farther out.
        bool Brassy(int x,int y){var p=c.GetPixel(x,y);return p.R-p.B>.11f && p.R-p.G>.045f;}
        var ring=new System.Collections.Generic.List<(int X,int Y,Color Ink)>();
        for(int y=166;y<=246;y++)for(int x=116;x<=364;x++){
            double a=(x-240)/120.0,b=(y-206)/38.0,far=Math.Sqrt(a*a+b*b);
            if(far is <.85 or >1.05 || !Brassy(x,y))continue;
            int k=3,u=x,v=y;
            for(;k<16;k++){u=x+(int)Math.Round(k*a/far);v=y+(int)Math.Round(k*b/far);if(!Brassy(u,v))break;}
            ring.Add((x,y,c.GetPixel(u,v)));
        }
        foreach(var (x,y,ink) in ring){c.SetPixel(x,y,ink);Wear(x,y,17);}
        int own=Array.IndexOf(Seals,room);
        if(room!="Memorial Hall")for(int i=0;i<6;i++){
            int x=82+58*i;
            if(i==own)continue;
            // The paving goes on over the place, then a shallow recess is cut into it.
            var patch=new Color[24*90];
            int from=i==own-1 || room=="Adaptation" && i is 0 or 5?-29:29;
            for(int y=0;y<90;y++)for(int k=0;k<24;k++)patch[y*24+k]=c.GetPixel(x-12+from+k,68+y);
            for(int y=0;y<90;y++)for(int k=0;k<24;k++)c.SetPixel(x-12+k,68+y,patch[y*24+k]);
            Worn(x-11,69,22,88,-6);
            Worn(x-11,69,22,1,-15);Worn(x-11,70,1,87,-12);Worn(x-10,157,22,1,13);Worn(x+11,70,1,87,9);
            // A pewter blade, worn almost flat.
            Worn(x-1,88,3,56,9);Worn(x-1,88,1,56,9);Worn(x-7,96,15,2,10);Worn(x-4,146,9,2,9);
            for(int a=0;a<28;a++){double t=a*Math.Tau/28;Wear(x+(int)Math.Round(5.4*Math.Cos(t)),80+(int)Math.Round(5.4*Math.Sin(t)),11);}
        }
        if(own>=0){
            // The slab of this trial stands a little proud of the rest.
            int x=82+58*own;
            Shade(x+12,72,4,88,.34);Shade(x-9,158,25,3,.34);
            Rect(x-12,68,24,1,Tone(Stone,30));Rect(x-12,68,1,90,Tone(Stone,14));
        }
        void Scar(int x,int y,int u,int v,int w=1)
        {
            int n=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
            for(int i=0;i<=n;i++){int a=x+(u-x)*i/Math.Max(1,n),b=y+(v-y)*i/Math.Max(1,n);Worn(a,b,w,1,-26);Worn(a,b+1,w,1,14);}
        }
        void Foot(int x,int y,bool leftFoot,double way,float d)
        {
            // A sole and a heel, turned the way it went.
            double cos=Math.Cos(way),sin=Math.Sin(way);int side=leftFoot?-3:3;
            for(int k=-3;k<=3;k++)for(int j=-1;j<=1;j++)if(k!=-1)Wear(x+(int)Math.Round(k*cos-(j+side)*sin),y+(int)Math.Round((k*sin+(j+side)*cos)*.75),d);
        }
        switch(room){
            case "Memorial Hall":
                // Many people have stood in front of these.
                for(int i=0;i<6;i++)for(int y=160;y<171;y++)for(int x=68+58*i;x<96+58*i;x++){double e=Math.Pow((x-82-58*i)/14.0,2)+Math.Pow((y-165)/5.5,2);if(e<1)Wear(x,y,e<.45?9:5);}
                break;
            case "Precision":
                // One thrust after another, all of them at the same height.
                for(int k=0;k<3;k++)for(int i=0;i<13;i++){int x=70+i*26+k*5+R(4),y=180+k*22+R(3)-1;Scar(x,y,x+9+R(5),y,1);Worn(x+11,y,2,2,-20);}
                for(int x=60;x<420;x++)for(int k=0;k<3;k++)if((x/7*5+k)%9<6)Wear(x,183+k*22,6);
                break;
            case "Defense":
                // Boots slid back in a half circle, blow after blow.
                for(int y=150;y<250;y++)for(int x=120;x<360;x++){
                    double a=(x-240)/92.0,b=(y-168)/58.0,far=Math.Sqrt(a*a+b*b);
                    if(b<0)continue;
                    if(far is >.8 and <1.02)Wear(x,y,far is >.86 and <.97?15:8);
                    else if(far is >.52 and <.6)Wear(x,y,9);
                }
                for(int i=0;i<11;i++){double t=.25+i*.265;int x=240+(int)(84*Math.Cos(t)),y=168+(int)(52*Math.Sin(t));Scar(x,y,x+(int)(9*Math.Cos(t)),y+(int)(7*Math.Sin(t)),2);}
                break;
            case "Mobility":
                for(int k=0;k<2;k++)for(int i=0;i<15;i++){
                    double t=i/14.0;int x=(int)(k==0?80+320*t:400-320*t),y=(int)(176+70*t+7*Math.Sin(t*7+k*2));
                    Foot(x,y,i%2==0,k==0?.24:Math.PI-.24,i%3==0?-15:-20);
                }
                for(int i=0;i<9;i++)Foot(240+R(26)-13,205+R(20)-10,i%2==0,i*1.3,-14);
                break;
            case "Endurance":
                // Somebody stood here for a very long time.
                for(int y=186;y<230;y++)for(int x=196;x<285;x++){double e=Math.Pow((x-240)/41.0,2)+Math.Pow((y-207)/18.0,2)+.08*Math.Sin(x*.5+y*.3);if(e<1)Wear(x,y,e<.3?15:e<.65?10:5);}
                for(int d=-1;d<=1;d+=2)for(int y=-9;y<=9;y++)for(int x=-5;x<=5;x++)if(x*x/25.0+y*y/81.0<1)Wear(240+d*11+x,207+y,-24+(y<-5?-6:0));
                break;
            case "Adaptation":
                // Marks of every kind, and none of them twice.
                Scar(96,190,130,190);Scar(150,232,170,222,2);Scar(330,186,346,206,2);Scar(310,236,356,236);
                for(int i=0;i<6;i++)Foot(262+i*14,218-i*5,i%2==0,-.35,-18);
                for(int i=0;i<40;i++){double t=2.4+i*.045;Worn(190+(int)(60*Math.Cos(t)),206+(int)(30*Math.Sin(t)),2,2,9);}
                break;
            case "Trial Register":
                for(int y=T+18;y<T+34;y++)for(int x=30;x<450;x++)if(Math.Abs(x-240)>50 && (y-T-26)*(y-T-26)<48+14*Math.Sin(x*.07))Wear(x,y,6);
                break;
        }
    }
}
