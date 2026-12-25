using System;
using System.Collections.Generic;
using Godot;

// Banners on the walls of the north, and the old boathouse things of the Flooded Quarter.
internal sealed partial class ThirdLandscape
{
    const int Hanging=9;
    /// <summary>A red banner on a rod with two rings. The hem hangs from the baked cloth and is drawn live in three poses.</summary>
    /// <param name="x">Middle of the cloth.</param>
    /// <param name="y">Lower side of the rod.</param>
    void Banner(int x,int y,int half,int tall,Action marks)
    {
        const string edge="3a1a2c";
        string[] red={"5e2438","7b3049","9c4256","b9546a"};
        // The hem comes to a shallow point in the middle.
        int Length(int i)=>tall-Math.Abs(i)*4/half;
        int Fold(int i,int shift)=>((i+half)*4/(2*half+1),((i+half+shift)*8/(2*half+1))%2) switch{(0,0)=>3,(0,_)=>2,(1,0)=>2,(1,_)=>1,(2,0)=>2,(2,_)=>1,(_,0)=>1,_=>0};
        Dim(x-half+2,y+2,2*half+1,tall-3,.5f);Dim(x+half+1,y+4,2,tall-9,.24f);
        for(int i=-half;i<=half;i++)for(int j=0;j<Length(i)-Hanging;j++)
            B(x+i,y+j,1,1,Math.Abs(i)==half?edge:red[j<2?0:Fold(i,j/14)]);
        marks();
        B(x-half-4,y-4,2*half+9,4,Ink);B(x-half-3,y-3,2*half+7,2,"85503d");B(x-half-3,y-3,2*half+6,1,"d79a65");
        foreach(int side in new[]{-1,1}){int a=x+side*(half-3);B(a-1,y-5,3,7,Ink);B(a,y-4,1,5,"d3d0bb");B(a-1,y-4,1,2,"f0bc71");}
        var poses=new Canvas[3];
        var world=canvas;
        for(int pose=0;pose<3;pose++){
            canvas=poses[pose]=new Canvas(2*half+7,Hanging+8,3+half-x,8+Hanging-tall-y);
            for(int i=-half;i<=half;i++){
                // The draught lifts the free end. The left half goes higher.
                int first=Length(i)-Hanging,rows=Hanging-(int)(pose*(3.3f-1.3f*i/half)/2);
                for(int k=0;k<rows;k++){
                    int push=(k+1)*pose/7;
                    string hue=Math.Abs(i)==half || k==rows-1?edge:k==rows-3?"d08a4c":red[Fold(i,(first+k)/14+(pose>0 && k>2?pose:0))];
                    B(x+i+push,y+first+k,1,1,hue);
                }
            }
        }
        canvas=world;
        Moves.Flags.Add((poses,new(x-half-3,y+tall-Hanging-8,2*half+7,Hanging+8)));
    }
    /// <summary>The lower edge of an awning. A wave runs over the scallops from left to right, and then the cloth hangs still.</summary>
    /// <param name="scallop">Paints one scallop: its number, how far it swings to the side and how far it lifts.</param>
    void Hems(int count,Rect2I area,Action<int,int,int> scallop)
    {
        const int wide=4;
        var world=canvas;
        var poses=new Canvas[(count+wide)/2+1];
        var steps=new int[poses.Length-1];
        for(int pose=0;pose<poses.Length;pose++){
            canvas=poses[pose]=new Canvas(area.Size.X,area.Size.Y,-area.Position.X,-area.Position.Y);
            for(int i=0;i<count;i++){
                int behind=pose*2-1-i;
                bool moves=pose>0 && behind is >=0 and <wide;
                scallop(i,moves?1:0,moves && behind is 1 or 2?1:0);
            }
            if(pose>0)steps[pose-1]=pose;
        }
        canvas=world;
        Moves.Sways.Add((poses,steps,area,area.Position));
    }
    // The tide bell: bronze, cast in one piece, on a wooden yoke.
    void TideBell(int x,int y)
    {
        B(x-9,y-6,19,6,Ink);B(x-8,y-5,17,4,"85503d");B(x-8,y-5,16,1,"dc9f64");B(x-8,y-2,17,1,"57312f");
        foreach(int side in new[]{-1,1}){B(x+side*6-1,y-6,3,7,Ink);B(x+side*6,y-5,1,4,"b98050");}
        B(x-2,y-1,5,4,Ink);B(x-1,y-1,3,3,"b5774a");B(x-1,y-1,1,2,Brass);
        string[] bronze="4b2f35 7d4a34 b5773f e0a552 ffe0a0".Split(' ');
        int[] shape={3,5,6,7,7,8,8,8,8,8,8,8,9,9,9,10,11,12,12};
        for(int j=0;j<shape.Length;j++){
            int half=shape[j];
            for(int i=-half-1;i<=half+1;i++){
                if(Math.Abs(i)>half){B(x+i,y+2+j,1,1,Ink);continue;}
                float across=i/(float)half+j*.012f;
                int tone=across<-.72f?2:across<-.3f?3:across<.18f?2:1;
                if(across>.8f)tone=0;
                // Two raised bands run around it, and the lip turns out to the light.
                if(j is 4 or 13)tone=Math.Min(4,tone+1);
                if(j is 5 or 14)tone=Math.Max(0,tone-1);
                if(j>15 && i<half/2)tone=Math.Min(3,tone+1);
                B(x+i,y+2+j,1,1,bronze[tone]);
            }
        }
        B(x-3,y+1,7,1,Ink);B(x-6,y+5,1,8,bronze[4]);B(x-5,y+4,2,1,bronze[4]);
        // Dark inside the mouth, and the clapper in it.
        int lip=y+2+shape.Length;
        B(x-12,lip,25,1,Ink);B(x-10,lip,21,2,"170f1c");B(x-13,lip-1,1,1,Ink);
        B(x-1,lip,4,4,Ink);B(x,lip,2,3,"8f5a40");B(x,lip,1,2,"dca06a");
    }
    // Inside the boathouse: posts, a boat pulled in for good and a coil of rope. All of it lies in the dark.
    void Slipway(int x,int foot)
    {
        const int r=26,high=19;
        for(int i=-r;i<=r;i++){
            int top=high+(int)Math.Sqrt(r*r-i*i),inner=Math.Abs(i)>r-4?0:high+(int)Math.Sqrt((r-4)*(r-4)-i*i);
            // The reveal is four pixels deep. Light from the upper left reaches the right jamb.
            B(x+i,foot-top,1,top-inner,i<-r+4?"2c1b29":i>r-4?"8a5140":i>5?"5d3a38":"3a2430");
            if(i>r-4)B(x+i,foot-top,1,1,"c98a5b");
            if(inner>0)B(x+i,foot-inner,1,inner,"150f1c");
        }
        for(int j=7;j<high+4;j+=8){B(x-r,foot-j,4,1,"1a1220");B(x+r-3,foot-j,4,1,"5d3a38");}
        // The back wall and its two posts.
        foreach(int a in new[]{-13,11}){B(x+a,foot-38,4,36,"241826");B(x+a,foot-38,1,36,"38253a");}
        B(x-17,foot-34,34,3,"241826");B(x-17,foot-34,34,1,"38253a");
        // The bow looks out at the water. Planks close at the stem.
        for(int j=0;j<20;j++){
            int half=(int)(15*Math.Sqrt(1-(j/20f)*(j/20f)*.86f));
            for(int i=-half;i<=half;i++){
                bool seam=j is 5 or 10 or 15;
                B(x-2+i,foot-21+j+Math.Abs(i)/6,1,1,Math.Abs(i)==half?"150f1c":i is 0 or 1?"6d4438":seam?"241826":i<0?"533138":"3a2430");
            }
        }
        for(int i=-15;i<=15;i++)B(x-2+i,foot-22+Math.Abs(i)/6-(Math.Abs(i)<2?3:0),1,2,i<4?"8a5140":"5d3a38");
        // Rope hangs from the right post.
        for(int k=0;k<14;k++){double a=k*Math.Tau/14;B(x+16+(int)Math.Round(3*Math.Cos(a)),foot-21+(int)Math.Round(5*Math.Sin(a)),2,2,k is >5 and <12?"7a6248":"4b3b38");}
        B(x-r+4,foot-2,2*r-7,2,"33222c");B(x-r+4,foot-2,2*r-7,1,"4b303a");
    }
    // The storm has torn whole slates away. Three rafters and a batten cross the hole.
    void BrokenRoof(int x,int y)
    {
        // One row for each course: where the hole begins and ends, at the joints of the slates.
        (int From,int To)[] courses={(6,30),(0,36),(6,42),(12,30)};
        for(int k=0;k<courses.Length;k++){
            var (from,to)=courses[k];
            for(int j=0;j<7;j++){
                // Some slates have broken off short.
                int a=x+from+(j*3+k)%4/2,b=x+to-(j*5+k*2)%5/2;
                B(a,y+k*7+j,b-a,1,"130e1a");
                B(a-1,y+k*7+j,1,1,"9db4bb");B(b,y+k*7+j,1,1,"252b42");
            }
            int above=k==0?to:courses[k-1].From;
            if(above>from)B(x+from,y+k*7,above-from,1,"9db4bb");
        }
        for(int n=0;n<3;n++){
            int a=x+9+n*9,top=n==1?0:n==0?2:7,low=n==2?21:27;
            B(a,y+top,4,low-top,"2b1c24");B(a,y+top,3,low-top,"6d463f");B(a,y+top,1,low-top,"a06a4c");
            // The slates above shade the wood.
            B(a,y+top,3,3,"3a2430");
        }
        B(x+2,y+16,33,3,"2b1c24");B(x+2,y+16,32,2,"7d5548");B(x+2,y+16,30,1,"a8745a");
        // A slate hangs by its last nail, and another one has slid down to the gutter.
        foreach(var (a,b,w) in new[]{(4,21,9),(33,24,8)}){
            Dim(x+a+1,y+b+2,w+1,5,.45f);
            for(int j=0;j<6;j++)B(x+a+(a<9?j/3:-j/4),y+b+j,w,1,j==0?"9db4bb":j==5?"252b42":"617788");
        }
    }
    // Four braces lean against the brick wall of the loft.
    void Brace(int x,int y,int u,int v)
    {
        for(int b=y;b<=v;b++){
            int a=x+(u-x)*(b-y)/(v-y);
            Dim(a+6,b+1,2,1,.45f);
            B(a,b,6,1,Ink);B(a+1,b,4,1,"85503d");B(a+1,b,1,1,"dc9f64");B(a+4,b,1,1,"57312f");
            if((b-y)%9==4)B(a+2,b,2,1,"6d3d35");
        }
        B(x+2,y+2,1,1,Brass);B(u+3,v-2,1,1,Brass);
    }
}
