using Godot;
using System;
using System.Collections.Generic;

// What grows beside the river and moves with the wind: reeds, lilies and the first plants of each field. Fences and wheat stand here too.
public partial class Room
{
    readonly List<(int X,int Y,string Kind,int Seed,float Wind)> growing=new();
    readonly Dictionary<(string,int),Canvas[]> sways=new();
    void Grow(int x,int y,string kind,int seed,int u,int v)=>growing.Add((x,y,kind,seed,u*.02f+v*.01f));

    // Three poses. The tip travels one pixel and the foot stays where it is.
    static Canvas[] BakeSway(string kind,int seed)
    {
        const int wide=44,high=48,foot=40,middle=22;
        var still=new Canvas(wide,high,middle,foot);
        switch(kind){
            case "reed":Reeds(still,0,0,seed*5+seed/3);break;
            case "wheat":
                RipeEar(still,-4,-2,21+seed%4,seed%3-1,1);
                RipeEar(still,2,0,21+seed*3%5,1-seed%3,0);
                RipeEar(still,-1,2,19+seed%5,-1,0);break;
            case "flower":Sunflower(still,0,0,seed*17+seed%7,seed/16f);break;
            default:
                for(int k=0;k<3;k++){
                    int u=k*9-(k%2)*3,v=k*4%7;
                    Disc(still,u,v,5,2,"2f5f45");Disc(still,u-1,v-1,4,1,"6f9a4b");Dab(still,u+1,v,4,1,"28545c");
                }
                if(seed==0){Dab(still,-2,-3,4,2,"e8b8c8");Dab(still,-1,-4,2,1,"fff0e0");}
                break;
        }
        if(kind=="lily"){
            // The current lifts the group by one pixel.
            var low=new Canvas(wide,high,middle,foot);
            low.BlitRect(still,new(-middle,-foot,wide,high-1),new(-middle,-foot+1));
            return new[]{still,still,low};
        }
        int tip=0;
        for(int y=-foot;y<0 && tip==0;y++)for(int x=-middle;x<wide-middle;x++)if(still.GetPixel(x,y).A>0){tip=-y;break;}
        var poses=new Canvas[3];
        for(int k=0;k<3;k++){
            var g=poses[k]=new Canvas(wide,high,middle,foot);
            for(int y=-foot;y<high-foot;y++)
                g.BlendRect(still,new(-middle,y,wide,1),new(-middle+(-y>tip*.45f?k-1:0),y));
        }
        return poses;
    }
    // A gust crosses the bank as a slow wave.
    void Swaying()
    {
        int top=cy+View.Top-8,bottom=cy+View.Bottom+40;
        foreach(var (x,y,kind,seed,wind) in growing){
            if(y<top)continue;
            if(y>bottom)break;
            if(x<cx+View.Left-22 || x>cx+View.Right+22)continue;
            if(!sways.TryGetValue((kind,seed),out var set))set=sways[(kind,seed)]=BakeSway(kind,seed);
            float gust=MathF.Sin(clock*1.1f-wind)+.35f*MathF.Sin(clock*2.7f-wind*2+seed);
            int pose=gust>.55f?2:gust<-.55f?0:1;
            frame.BlendRect(set[pose],new(-22,-40,44,48),new(x-22-cx,y-40-cy));
        }
    }

    static readonly string[][] ripe={
        new[]{"6b4a2a","9a7434","f3d078","d9a244","a87434"},
        new[]{"5c4028","876430","d9b05c","b98636","8a5f30"},
        new[]{"4c3526","70522c","ae8a48","936a32","6b4a2c"}};
    /// <summary>One ear on its stem in flat tones: lit on the left, dark on the right. Shade runs from 0 to 2.</summary>
    static void RipeEar(Canvas g,int x,int y,int tall,int lean,int shade)
    {
        var ink=ripe[shade];
        int head=8+tall%3,neck=tall-head;
        Dab(g,x,y-neck/2,1,neck/2+1,ink[0]);Dab(g,x,y-neck,1,neck-neck/2,ink[1]);
        for(int k=0;k<head;k++){
            int a=x+lean*(k+3)/5,b=y-neck-k;
            if(k==0 || k==head-1){Dab(g,a,b,1,1,ink[k==0?4:2]);continue;}
            Dab(g,a-1,b,1,1,ink[k<head/2?3:2]);Dab(g,a,b,1,1,ink[3]);Dab(g,a+1,b,1,1,ink[4]);
        }
        Dab(g,x+lean*(head+3)/5+(lean<0?-1:0),y-tall-1,1,2,ink[2]);
    }
    // Ripe wheat from the back of the field to the fence. Gaps show the furrows, and stems stand dark at each open front.
    void Wheat(Canvas g,int left)
    {
        bool Bare(int x,int y)=>y>=500 || Noise(x,y,46)<.3f;
        int guard=Bend(360)-151;
        for(int y=left+8;y<500;y+=7){
            int bend=Bend(y);
            for(int x=bend-134-Hash(y,84)%5;x>left-8;x-=5+Hash(x&1023,y)%3){
                int s=Hash(x,y),a=x-s%3,b=y+s/16%5;
                bool near=Math.Abs(a-guard)<27;
                if(Bare(x,y) || near && b is >360 and <376)continue;
                bool front=Bare(x,y+9);
                if(front){
                    // The open front of a patch shades the ground down and to the right.
                    for(int j=0;j<4;j++)for(int i=0;i<8;i++)g.Tint(a+i+j,b+j,Canvas.Ink("1d1c33"),j<2?.42f:.24f);
                }
                // Dark stems fill the space below the ears.
                Dab(g,a-3,b-10,6,front?9+s%3:10,"6f5030");Dab(g,a-2,b-10,1,front?9:10,"5a4029");Dab(g,a+1,b-9,1,front?9:9,"8a6636");
                if(x>bend-148 && !(near && b is >290 and <368)){Grow(a,b,"wheat",s%8,x,y);continue;}
                // Broad swells lie in shade, so the field is a mass and not a pattern.
                float swell=Noise(x+y/2,y*2-x/3,58);
                RipeEar(g,a,b,19+s%6+(int)(swell*5),s/8%3-1,Bare(x,y-12)?2:Bare(x,y-21) || swell<.42f?1:0);
            }
            if(y+7>360 && y<=360)Scarecrow(g,guard,360,riverHungry);
        }
    }

    // Cleft posts with two rails let into them. Each panel is straight, also where the lane bends.
    static void RailFence(Canvas g,int left,int end)
    {
        static bool Open(int y)=>y is >500 and <2310;
        for(int y=left+13;y<end;y+=26){
            if(Open(y))continue;
            int x=Bend(y)-119,next=Bend(y+26)-119;
            if(!Open(y+26)){
                int At(int j)=>x+(int)MathF.Round((next-x)*j/26f);
                for(int j=-8;j<18;j++)for(int i=0;i<3;i++)g.Tint(At(j)+10+i,y+j+9,Canvas.Ink("12182f"),i==2?.22f:.4f);
                for(int rail=1;rail>=0;rail--){
                    // The far rail hangs lower. Its ends lap over those of the next panel.
                    int drop=rail*4+(y/26&1),u=rail==0?0:4;
                    for(int j=0;j<=26;j++){
                        int a=At(j)+u,b=y-13+j+drop;
                        Dab(g,a-1,b,5,1,"2c1d27");
                        Dab(g,a,b,1,1,rail==0?"d9a468":"a9723f");Dab(g,a+1,b,1,1,rail==0?"a96f41":"85553a");Dab(g,a+2,b,1,1,rail==0?"7b4b32":"5f3b2c");
                        if((j+y)%11==4)Dab(g,a+1,b,1,2,"6f432f");
                    }
                }
            }
        }
        for(int y=left+13;y<end;y+=26){
            if(Open(y))continue;
            int x=Bend(y)-119,s=Hash(y,83),top=y-16-s%3;
            g.Contact(x+5,y+3,6,2,.45f);
            Dab(g,x-1,top,8,y+3-top,"2c1d27");
            Dab(g,x,top+1,6,y+1-top,"85553a");Dab(g,x,top+1,2,y+1-top,"b07748");Dab(g,x+5,top+1,1,y+1-top,"5f3b2c");
            // A slanting cut on the top sheds the rain.
            Dab(g,x,top,6,3,"dcab72");Dab(g,x+4,top,2,1,"2c1d27");Dab(g,x,top+3,6,1,"6f432f");
            Dab(g,x+2,top+7,1,5,"6f432f");
            foreach(int k in new[]{5,10}){Dab(g,x+(k==5?0:3),top+k,3,2,"33222a");Dab(g,x+(k==5?0:3),top+k+2,3,1,"d9a468");}
            Tuft(g,x-3,y+3,s);
        }
    }
}
