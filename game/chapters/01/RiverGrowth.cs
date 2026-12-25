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
            case "reed":return new[]{ReedPose(seed,-1),ReedPose(seed,0),ReedPose(seed,1)};
            // The seed holds the height, the lean and the shade of the field at that place.
            case "wheat":RipeEar(still,0,0,20+seed%7,seed/7%3-1,seed/21);break;
            case "flower":Sunflower(still,0,0,seed%16*17+seed%7,FieldPatch(seed/16));break;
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
    // Blade by blade: the foot stands and the top third bends with its head, so heads never run together.
    internal static Canvas ReedPose(int seed,int lean)
    {
        var g=new Canvas(44,48,22,40);
        seed=seed*5+seed/3;
        for(int i=0;i<4+seed%3;i++){
            int a=i*2-4,h=7+(seed>>i)%7,bent=h/3+1;
            string ink=i%2==0?"6f9040":"486c3c";
            Dab(g,a,-h+bent,1,h-bent,ink);Dab(g,a+lean,-h,1,bent,ink);
            if((seed>>i&1)==0)Dab(g,a+lean,-h-1,1,4,"8a5a34");
            else Dab(g,a+1+(bent>3?lean:0),-h+2,1,2,"a9b957");
        }
        // A wet foot joins the blades and shades the water below them.
        Dab(g,-5,0,11,1,"2b4d45");Dab(g,-3,1,10,1,"1d3440");
        return g;
    }
    static float FieldPatch(int step)=>(step+.5f)/5;
    // Two clumps never share a place, so their heads stay apart in every pose.
    void Clump(int x,int y,int seed,ref (int X,int Y) last)
    {
        if(Math.Abs(x-last.X)<13 && y-last.Y<14)return;
        last=(x,y);
        Grow(x,y,"reed",seed,x,y);
    }
    // A gust crosses the bank as a slow wave.
    void Swaying()
    {
        int top=cy+View.Top-8,bottom=cy+View.Bottom+40;
        foreach(var (x,y,kind,seed,wind) in growing){
            if(y<top)continue;
            if(y>bottom+30)break;
            bool straw=kind=="straw";
            if(kind=="rim"){
                if(!sways.TryGetValue((kind,seed),out var rim))rim=sways[(kind,seed)]=new[]{FieldEdge(x)};
                frame.BlendRect(rim[0],new(new(x,RimTop),rim[0].GetSize()),new(x-cx,RimTop-cy));
                continue;
            }
            if(kind is "tall" or "strawman" or "panel"){
                // The place of the picture around the thing, and its size.
                var (ox,oy,w,h)=kind=="tall"?(22,60,48,66):kind=="panel"?(24,30+TallOver,64,66):(40,66+TallHide,100,80);
                if(x-ox+w<cx+View.Left || x-ox>cx+View.Right || y-oy>cy+View.Bottom)continue;
                if(!sways.TryGetValue((kind,seed),out var leaning))leaning=sways[(kind,seed)]=TallPoses(kind,seed);
                float wave=MathF.Sin(clock*1.1f-wind)+.35f*MathF.Sin(clock*2.7f-wind*2);
                frame.BlendRect(leaning[2+Math.Clamp((int)MathF.Round(wave*1.7f),-2,2)],kind=="strawman"?new(-40,-66,w,h):new(x-ox,y-oy,w,h),new(x-ox-cx,y-oy-cy));
                continue;
            }
            if(y>bottom && !straw || x<cx+View.Left-36 || x>cx+View.Right+36)continue;
            if(!sways.TryGetValue((kind,seed),out var set))set=sways[(kind,seed)]=straw?StrawPoses():BakeSway(kind,seed);
            float gust=MathF.Sin(clock*1.1f-wind)+.35f*MathF.Sin(clock*2.7f-wind*2+seed);
            int pose=gust>.55f?2:gust<-.55f?0:1;
            if(straw){frame.BlendRect(set[pose],new(-36,-64,72,64),new(x-36-cx,y-64-cy));continue;}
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
                // Broad swells lie in shade, so the field is a mass and not a pattern.
                float swell=Noise(x+y/2,y*2-x/3,58);
                int shade=Bare(x,y-12)?2:Bare(x,y-21) || swell<.42f?1:0,tall=19+s%6+(int)(swell*5);
                // The ears next to the fence move. The strip begins at another place in each row, so no seam shows.
                if(x>bend-141-Hash(y,87)%16 && !(near && b is >290 and <368))
                    Grow(a,b,"wheat",Math.Clamp(tall-20,0,6)+s/8%3*7+shade*21,x,y);
                else RipeEar(g,a,b,tall,s/8%3-1,shade);
            }
            if(y+7>360 && y<=360)PlaceScarecrow(g,guard,360);
        }
    }

    const int FenceStep=26;
    static bool FenceOpen(int y)=>y is >500 and <2310;
    // Cleft posts with two rails let into them. Each panel is straight, also where the lane bends.
    static void RailFence(Canvas g,int left,int end)
    {
        const int step=FenceStep;
        // Shadows first. They start at each foot, and the two rails join their ends with a thin broken line.
        for(int y=left+13;y<end;y+=step){
            if(FenceOpen(y))continue;
            int x=Bend(y)-119,next=Bend(y+step)-119;
            for(int k=0;k<10;k++)for(int j=0;j<3;j++)
                g.Tint(x+5+k,y+k/2+j,Canvas.Ink("12182f"),k>7 || j==2?.26f:.46f);
            if(FenceOpen(y+step))continue;
            for(int j=3;j<step;j++)for(int rail=0;rail<2;rail++){
                if((j+rail*4+(Hash(y,88)&3))%9>5)continue;
                g.Tint(x+(int)MathF.Round((next-x)*j/(float)step)+(rail==0?14:10),y+j+(rail==0?6:4),Canvas.Ink("12182f"),.18f);
            }
        }
        for(int y=left+13;y<end;y+=step)
            if(!FenceOpen(y) && !FenceOpen(y+step))for(int side=0;side<2;side++)FenceRail(g,Bend(y)-119,Bend(y+step)-119,y,side);
        for(int y=left+13;y<end;y+=step)
            if(!FenceOpen(y)){int x=Bend(y)-119;FencePost(g,x,y);Tuft(g,x-3,y+3,Hash(y,83));}
    }
    // The far rail hangs lower. Grass shows between the two, also where the lane runs straight down.
    static void FenceRail(Canvas g,int x,int next,int y,int side,bool thin=false)
    {
        bool low=side==0==next>x;
        int u=side==0?-1:5,drop=(low?4:0)+(y/FenceStep&1);
        for(int j=0;j<=FenceStep;j++){
            int a=x+u+(int)MathF.Round((next-x)*j/(float)FenceStep),b=y-10+j+drop;
            Dab(g,a,b,1,1,low?"a9723f":"d9a468");Dab(g,a+1,b,1,1,low?"85553a":"a96f41");Dab(g,a+2,b,1,1,"3c2529");
            if((j+y)%11==4)Dab(g,a+1,b,1,2,"6f432f");
        }
    }
    // Rows counts from the top, so that a post can stand in wheat.
    static void FencePost(Canvas g,int x,int y,int rows=99)
    {
        int s=Hash(y,83),top=y-13-s%3;
        void Cut(int u,int v,int w,int h,string ink){h=Math.Min(h,top+rows-v);if(h>0)Dab(g,u,v,w,h,ink);}
        Cut(x-1,top,8,y+3-top,"2c1d27");
        Cut(x,top+1,6,y+1-top,"85553a");Cut(x,top+1,2,y+1-top,"b07748");Cut(x+5,top+1,1,y+1-top,"5f3b2c");
        // A slanting cut on the top sheds the rain.
        Cut(x,top,6,3,"dcab72");Cut(x+4,top,2,1,"2c1d27");Cut(x,top+3,6,1,"6f432f");
        Cut(x+2,top+6,1,4,"6f432f");
        Cut(x+3,top+7,3,2,"33222a");Cut(x+3,top+9,3,1,"d9a468");
    }

    // The coat hem, the straw at both hands and the hat brim hang loose. Post, coat and head never move.
    static void Loose(Canvas g,int x,int y,int lean)
    {
        for(int i=-11;i<=11;i++){
            int hem=16+Hash(i,91)%7;
            string ink=i is -11 or 11?"2a1f36":i<-4?"7b628c":i<5?"5f4a6e":"43334f";
            // The cloth bends in whole rows, by one pixel and then by two, so the folds stay whole.
            for(int j=hem-6;j<hem+(i%4==0?4:0);j++)Dab(g,x+i+(j<13?0:j<17?lean:lean*2),y-32+j,1,1,j<hem?ink:"eab458");
        }
        for(int i=0;i<4;i++){
            // The tips lift on one side while they drop on the other.
            Dab(g,x-28-i%2*2,y-38+i*2,3+i%2,1,i%2==0?"f3cc6a":"b98635",(i&1)==0?lean:0);
            Dab(g,x-25,y-38+i*2,3,1,i%2==0?"f3cc6a":"b98635");
            Dab(g,x+24,y-38+i*2,3,1,i%2==0?"e6b455":"a5742f");
            Dab(g,x+27,y-38+i*2,3+i%2*2,1,i%2==0?"e6b455":"a5742f",(i&1)==0?-lean:0);
        }
        // The brim lifts at the side that the wind takes.
        foreach(int side in new[]{-1,1}){
            int up=side==-lean?1:0,a=side<0?x-12:x+9;
            Dab(g,a,y-54-up,4,4,"3a2329");Dab(g,side<0?a+1:a,y-54-up,3,2,"9a6440");
        }
    }
    static void Dab(Canvas g,int x,int y,int w,int h,string hex,int lift)=>Dab(g,x,y-lift,w,h,hex);
    static Canvas[] StrawPoses()
    {
        var poses=new Canvas[3];
        for(int k=0;k<3;k++)Loose(poses[k]=new Canvas(72,64,36,64),0,0,k-1);
        return poses;
    }
}
