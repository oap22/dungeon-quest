using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class FracturedLands : BeyondTheRiver
{
    /// <summary>Open water where the sea may sparkle. Empty inland.</summary>
    internal Vector2I[] Glints=Array.Empty<Vector2I>();
    /// <summary>The Flooded Quarter with the sea in its street.</summary>
    internal Image Risen;
    internal bool[] Ice;
    /// <summary>What moves on this land. It is found once and drawn from elapsed time.</summary>
    internal ThirdLandscape.Stir Moves=new();
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        var land=new ThirdLandscape(visit.Progress.Area,visit.Current,!visit.SeaStill,visit.DoorOpen);
        var image=land.Paint();
        Glints=land.Glints.ToArray();
        Ice=land.Ice;
        Moves=land.Moves;
        Risen?.Dispose();Risen=land.Risen;
        return image;
    }
}

// Static pixels are baked on district entry. The district owns the entire walk mask.
internal sealed partial class ThirdLandscape
{
    internal const int W=820,H=520;
    Canvas canvas=new(W,H);
    Random rng;
    readonly string area;
    readonly Visit.District land;
    readonly bool sea,dry,open,sand,cross,quay,ice,paved;
    readonly string[] soil,rock;
    readonly float[] broad,mid,fine,edge=new float[W*H];
    readonly byte[] level=new byte[W*H];
    readonly List<(int Y,Action Draw)> props=new();
    readonly List<(int X,int Y,int R)> lights=new();
    internal readonly List<Vector2I> Glints=new();
    const string Ink="201e30", Oak="603837", Honey="cd8852", Brass="f0bc71", Snow="d5ecf3", Night="12142b";

    // The ground above a secret hall belongs to the region around it.
    internal static string Region(string area)=>area switch{
        "blackwake"=>"graveyard","khepra"=>"glassdunes","crystalabyss"=>"caverns",_=>area};
    internal ThirdLandscape(string area,Visit.District land,bool away,bool open)
    {
        int seed=17;
        foreach(char c in area)seed=unchecked(seed*31+c);
        this.area=area=Region(area);this.land=land;
        sea=area is "saltroad" or "shoals" or "quarter" or "graveyard" or "salthaven" or "undertow";
        dry=sea && away;this.open=open;
        sand=area is "caravan" or "glassdunes" or "sunhaven" or "tomb";
        cross=area=="junction";
        quay=area is "salthaven" or "quarter" or "graveyard";
        ice=area is "watch" or "caverns";
        paved=land.Settlement || sea || cross || area is "glacier" or "tomb";
        // Dark to light. The light comes from the upper left.
        soil=(dry?"2d2d37 403f44 565250 6c665d 857c6c a0947d":sea?"0c2740 0f2e47 13374f 184459 215a68 3a8086":
            sand?"74383a 88433a 9c513c b06140 c47748 dc985c":
            cross?"1d3639 27443f 325247 41644c 577955 7f965e":
            "2d4362 385173 446183 557596 7291ad 9dbacd").Split(' ');
        rock=(sea?"14233a 26394f 3a5264 587482 86a39f":
            sand?"4b2433 6e3337 934738 b8663f e09a58":
            cross?"1c2a35 34434a 505f5f 74817a a2a98f":
            area=="caverns"?"1c3a5c 2b5a7c 4384a0 6bb4c2 b2ebeb":
            "1d2942 2f4159 465c74 667f94 9ab4c2").Split(' ');
        rng=new(seed);
        broad=Field(74,58);mid=Field(23,17);fine=Field(7,6);
    }

    // All cores call these for every pixel. The library's own versions count their first calls in one shared place,
    // and the cores then wait for each other. That made the first picture of a road up to twice as slow.
    static int Most(int a,int b)=>a>b?a:b;
    static int Least(int a,int b)=>a<b?a:b;
    static int Size(int a)=>a<0?-a:a;
    static int Within(int v,int low,int high)=>v<low?low:v>high?high:v;
    static float Most(float a,float b)=>a>b?a:b;
    static float Least(float a,float b)=>a<b?a:b;
    static float Size(float a)=>a<0?-a:a;
    static float Within(float v,float low,float high)=>v<low?low:v>high?high:v;
    // Value noise over the whole district. One lattice row is mixed at a time.
    float[] Field(int cw,int ch)
    {
        int columns=W/cw+3,rows=H/ch+3;
        var knots=new float[columns*rows];
        for(int i=0;i<knots.Length;i++)knots[i]=rng.NextSingle();
        static float Ease(float t)=>t*t*(3-2*t);
        var blend=new float[W];
        for(int x=0;x<W;x++)blend[x]=Ease(x%cw/(float)cw);
        var field=new float[W*H];
        // The random row is used up by now, so all cores can help.
        Parallel.For(0,(H+31)/32,band=>{
            var line=new float[columns];
            for(int y=band*32,i=y*W;y<Least(H,band*32+32);y++){
                int top=y/ch*columns;
                float t=Ease(y%ch/(float)ch);
                for(int k=0;k<columns;k++)line[k]=knots[top+k]+(knots[top+columns+k]-knots[top+k])*t;
                for(int x=0;x<W;x++,i++){
                    int k=x/cw;
                    field[i]=line[k]+(line[k+1]-line[k])*blend[x];
                }
            }
        });
        return field;
    }
    // Distance to the walk mask. Live exits run past the picture.
    void Measure()
    {
        var parts=new List<Rect2I>{new(280,183,261,158)};
        int left=land.West!=""?-60:100,right=land.East!=""?W+60:720;
        int top=land.North!=""?-60:80,bottom=land.South!=""?H+60:440;
        parts.Add(new(left,216,right-left+1,89));parts.Add(new(362,top,97,bottom-top+1));
        Array.Fill(edge,9999);
        // The rows do not depend on each other, so all cores can help.
        Parallel.For(0,H,y=>{
            foreach(var r in parts){
                float v=Most(0,Most(r.Position.Y-y,y-r.End.Y+1));
                for(int x=0,i=y*W;x<W;x++,i++){
                    float u=Most(0,Most(r.Position.X-x,x-r.End.X+1));
                    float d=u==0?v:v==0?u:MathF.Sqrt(u*u+v*v);
                    if(d<edge[i])edge[i]=d;
                }
            }
        });
    }
    float Edge(int x,int y)=>edge[Within(y,0,H-1)*W+Within(x,0,W-1)];
    int Level(int x,int y)=>level[Within(y,0,H-1)*W+Within(x,0,W-1)];
    // The land before the sea has worn its coast. What stands on it or beside it was placed by this one.
    byte[] firm;
    int Firm(int x,int y)=>firm[Math.Clamp(y,0,H-1)*W+Math.Clamp(x,0,W-1)];

    void B(int x,int y,int w,int h,string color)=>canvas.FillRect(new(x,y,w,h),Canvas.Ink(dry?Dried(color):color));
    void E(int x,int y,int w,int h,string color)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            B(x-r,y+i,2*r+1,1,color);
        }
    }
    void L(int x,int y,int u,int v,string color,int n=1)
    {
        int len=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=len;i++)B(x+(u-x)*i/len,y+(v-y)*i/len,n,n,color);
    }
    void Dim(int x,int y,int w,int h,float amount)
    {
        var night=Canvas.Ink(Night);
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)canvas.Tint(x+i,y+j,night,amount);
    }
    void Blocks(int x,int y,int w,int h,int row,string joint,string body,string alt,string rim)
    {
        B(x,y,w,h,joint);
        for(int j=0;j<h;j+=row){
            for(int i=0;i<w;){
                int width=Math.Min(w-i,rng.Next(row,3*row)),height=Math.Min(row,h-j);
                int a=x+i,b=y+j;
                B(a+1,b,width-1,height-1,rng.Next(3)==0?alt:body);
                B(a+2,b,width-3,1,rim);
                B(a+2,b+2,rng.Next(1,width+1)/2,1,alt);
                if(width>7 && height>4){
                    B(a+width-4,b+height-2,3,1,joint);
                    B(a+3,b+3,1,1,rim);
                }
                i+=width;
            }
        }
    }

    internal Image Paint()
    {
        Measure();
        bool pale=!sea && !sand && !cross;
        Terraces();
        Settle();
        Ground();
        Raise(1);Raise(2);
        Road();
        Moves.Road=(bool[])worldPath.Clone();
        var shore=sea && !dry?canvas.Duplicate():null;
        var bare=dry && area=="quarter"?(Image)canvas.Image.Duplicate():null;
        if(dry)Seabed();
        Scatter();
        Landmarks();
        if(sand)Older();
        if(area=="sunhaven")Bricked();
        if(area=="greyhold")NoDoor();
        if(area=="frostroad")Put(300,206,30,60,Signpost,9);
        if(area=="whitewood")Put(560,206,30,46,Fox,24);
        if(dry && area=="undertow")Arms();
        props.Sort((a,b)=>a.Y.CompareTo(b.Y));
        foreach(var prop in props)prop.Draw();
        if(shore!=null){
            Mirror(shore);
        }
        Moves.Lamps.RemoveAll(p=>canvas.GetPixel(p.X,p.Y) is not {R:>.97f,G:>.8f});
        if(bare!=null)Built=(Image)canvas.Image.Duplicate();
        foreach(var (x,y,r) in lights){
            canvas.Glow(x,y,r,r*3/4,Canvas.Ink(pale?"ff8b3c":"ffb060"),pale?.27f:.42f,true);
            foreach(var flag in Moves.Flags)foreach(var hem in flag.Poses)hem.Glow(x,y,r,r*3/4,Canvas.Ink(pale?"ff8b3c":"ffb060"),pale?.27f:.42f,true);
            foreach(var sway in Moves.Sways){
                var at=new Vector2I(x,y)-sway.At+sway.From.Position;
                if(sway.From.Grow(r).HasPoint(at))foreach(var pose in sway.Poses)pose.Glow(at.X,at.Y,r,r*3/4,Canvas.Ink(pale?"ff8b3c":"ffb060"),pale?.27f:.42f,true);
            }
        }
        if(bare!=null){Flood(bare);bare.Dispose();}
        return canvas.Image;
    }

    // Two steps of high ground keep clear of the road, the houses and their fronts.
    int Drop=>sea?area=="saltroad"?34:22:cross?13:area=="caverns"?36:29;
    void Terraces()
    {
        firm=level;
        if(quay && area!="graveyard")return;
        float need=area switch{"saltroad"=>.50f,"shoals" or "undertow" or "graveyard"=>.80f,"junction"=>.66f,
            "whitewood" or "frostroad"=>.66f,"frostpass" or "tower" or "caverns"=>.49f,_=>.56f};
        bool built=area is not ("saltroad" or "frostpass" or "whitewood" or "watch" or "caverns" or "frostroad" or "glassdunes");
        int fall=Drop+9;
        Parallel.For(0,H,y=>{for(int x=0,i=y*W,low=Least(y+fall,H-1)*W;x<W;x++,i++){
            float d=Least(edge[i],edge[low+x]);
            if(built)d=Least(d,20+Most(Size(x-408)-262,y-176));
            if(d<20)continue;
            float v=broad[i]*.74f+mid[i]*.22f+Least(0,(d-52)/75)+Within((d-52)/260,0,.3f);
            if(!sea && y>330)v-=.07f;
            if(v>need)level[i]=(byte)(v>need+.21f?2:1);
        }});
        // Round the outline until no sliver or narrow cleft is left.
        for(int step=2;step>0;step--)for(int pass=0;pass<2;pass++)Round(step,7);
        rough=(byte[])level.Clone();
        for(int step=2;step>0;step--){if(sea)Heal(step);Widen(step);Sweep(step,true);Sweep(step,false);Pockets(step);Round(step,7);Sweep(step,false);}
        firm=level;
        if(sea){firm=(byte[])level.Clone();Coast();}
    }
    // Each pixel follows most of its neighbours in the row, and then in the column.
    void Round(int step,int reach)
    {
        const int strips=10,strip=W/strips;
        var row=new byte[W*H];
        // Most strips hold no high ground. Those cost nothing.
        var before=new bool[strips*H];
        var after=new bool[strips*H];
        Parallel.For(0,H,y=>{
            var line=level.AsSpan(y*W,W);
            int first=line.IndexOfAnyInRange((byte)step,byte.MaxValue);
            if(first<0)return;
            int last=Least(W,line.LastIndexOfAnyInRange((byte)step,byte.MaxValue)+reach+1);
            first=Most(0,first-reach);
            var to=row.AsSpan(y*W,W);
            int sum=0;
            for(int x=Most(0,first-reach);x<Least(W,first+reach);x++)if(line[x]>=step)sum++;
            for(int x=first;x<last;x++){
                if(x+reach<W && line[x+reach]>=step)sum++;
                if(x>first && x>reach && line[x-reach-1]>=step)sum--;
                if(sum>(x<reach || x>W-reach-1?reach/2+1:reach))to[x]=1;
            }
            for(int n=0;n<strips;n++){
                before[y*strips+n]=line.Slice(n*strip,strip).IndexOfAnyInRange((byte)step,byte.MaxValue)>=0;
                after[y*strips+n]=to.Slice(n*strip,strip).IndexOf((byte)1)>=0;
            }
        });
        // The columns of a strip move down together, one row at a time.
        Parallel.For(0,strips,n=>{
            var sums=new int[strip];
            int full=0;
            void Count(int y,int sign)
            {
                if(y<0 || y>=H || !after[y*strips+n])return;
                full+=sign;
                var add=row.AsSpan(y*W+n*strip,strip);
                for(int x=0;x<add.Length;x++)sums[x]+=sign*add[x];
            }
            for(int y=0;y<reach;y++)Count(y,1);
            for(int y=0;y<H;y++){
                Count(y+reach,1);Count(y-reach-1,-1);
                if(full==0 && !before[y*strips+n])continue;
                int least=y<reach || y>H-reach-1?reach/2+1:reach;
                var to=level.AsSpan(y*W+n*strip,strip);
                for(int x=0;x<to.Length;x++)if(sums[x]>least){if(to[x]<step)to[x]=(byte)step;}else if(to[x]>=step)to[x]=(byte)(step-1);
            }
        });
    }
    // The outline before the last cleaning. It keeps the shared random row, and so every tree, in its place.
    byte[] rough=new byte[W*H];
    // Cut off arms of high ground that are thinner than the brush. A quarter of the pixels is enough for that.
    void Widen(int step)
    {
        const int w=W/4,h=H/4,r=3;
        var high=new bool[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)high[y*w+x]=level[(y*4+2)*W+x*4+2]>=step;
        var back=Spread(Spread(high,w,r,false),w,r+1,true);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++)if(level[i]>=step && !back[Math.Min(y/4,h-1)*w+x/4])level[i]=(byte)(step-1);
    }
    // Move the outline of a small mask by a round brush. It grows the true part or the false part.
    static bool[] Spread(bool[] from,int w,int reach,bool grow)
    {
        int h=from.Length/w;
        var to=new bool[from.Length];
        Array.Fill(to,!grow);
        for(int b=-reach;b<=reach;b++){
            int a=0;
            while((a+1)*(a+1)+b*b<=reach*reach+1)a++;
            a=Math.Min(a,reach);
            for(int y=Math.Max(0,-b);y<Math.Min(h,h-b);y++){
                // The last found pixel of this row covers its neighbours on both sides.
                int covered=0,line=(y+b)*w;
                for(int x=0;x<w;x++){
                    if(from[line+x]!=grow)continue;
                    int end=Math.Min(w,x+a+1);
                    for(int u=Math.Max(covered,x-a);u<end;u++)to[y*w+u]=grow;
                    covered=end;
                }
            }
        }
        return to;
    }
    // Take away small islands of high ground and fill small holes in it.
    void Sweep(int step,bool raised,int crumb=0)
    {
        // Every row is cut into runs. Runs that touch belong to one piece.
        var runs=new List<(int From,int To)>();
        var piece=new List<int>();
        var size=new List<int>();
        int Root(int n){while(piece[n]!=n)n=piece[n]=piece[piece[n]];return n;}
        // How far it is to the next pixel that is high enough, or to the next one that is not.
        int Next(int from,int to,bool high)
        {
            var span=level.AsSpan(from,to-from);
            return high?span.IndexOfAnyInRange((byte)step,byte.MaxValue):span.IndexOfAnyInRange((byte)0,(byte)(step-1));
        }
        int above=0,row=0;
        for(int y=0;y<H;y++){
            int end=(y+1)*W,first=runs.Count,look=above;
            for(int i=y*W;i<end;i++){
                int skip=Next(i,end,raised);
                if(skip<0)break;
                int from=i+skip,length=Next(from,end,!raised);
                i=length<0?end:from+length;
                int n=runs.Count;
                runs.Add((from,i));piece.Add(n);size.Add(i-from);
                while(look<row && runs[look].To+W<=from)look++;
                for(int k=look;k<row && runs[k].From+W<i;k++){
                    int a=Root(k),b=Root(n);
                    if(a!=b){piece[b]=a;size[a]+=size[b];}
                }
            }
            above=first;row=runs.Count;
        }
        int least=crumb>0?crumb:sea && step==2?700:1900;
        for(int n=0;n<runs.Count;n++)if(size[Root(n)]<least)
            Array.Fill(level,(byte)(raised?step-1:step),runs[n].From,runs[n].To-runs[n].From);
    }
    void Ground()
    {
        // Long folds of ground, lit where they face the upper left.
        var fold=sea?Field(41,8):Field(58,19);
        var ink=Array.ConvertAll(soil,Canvas.Ink);
        var turf=Array.ConvertAll("384f4b 435b4f 516a55 648060".Split(' '),Canvas.Ink);
        Parallel.For(0,H,y=>{for(int x=0,i=y*W;x<W;x++,i++){
            int k=Least(y+(sea?2:4),H-1)*W+Least(x+(sea?2:5),W-1);
            float slope=(fold[k]-fold[i])*(sea?1.5f:2.1f)+(mid[k]-mid[i])*(sea?.3f:.55f);
            float tone=(sea?1.7f:2.05f)+(broad[i]-.5f)*(sea?1.5f:1.1f)+slope*(sea?1.5f:1.8f)+(sea?0:Lift(x,y,i));
            if(sea && edge[i]<34+mid[i]*20)tone+=1-edge[i]/(34+mid[i]*20)+.4f;
            // Grass on an island grows in patches of three tones.
            if(sea && level[i]>0){float patch=Drift(x,y*2,34,29);tone=2.75f+(patch>.66f?.8f:patch<.36f?-.9f:0)+slope*.6f+(Lift(x,y,i)-.75f)*.55f;}
            canvas.SetPixel(x,y,sea && level[i]>0?turf[Within((int)(tone-.4f),0,3)]:ink[Within((int)(tone+.5f),0,4)]);
        }});
        // Short marks follow the folds: ripples, wind lines, grass or swell.
        for(int n=0;n<(sea?1500:cross?2600:1500);n++){
            int x=rng.Next(W),y=rng.Next(H),i=y*W+x,w=rng.Next(3,sea?17:13);
            bool lit=fold[Math.Min(y+3,H-1)*W+x]>fold[i];
            if(cross){
                string blade=lit?"6b8a58":"24403d";
                B(x,y-2,1,3,blade);B(x+2,y-3,1,4,blade);B(x+4,y-1,1,2,blade);
            }else if(sea){
                if(!lit || level[i]>0 || Level(x+w-1,y)>0)continue;
                B(x,y,w,1,soil[4]);B(x+w/3,y-1,w/3,1,n%4==0?"64a7a5":soil[4]);
                if(!dry && edge[i]>30 && level[i]==0 && n%3==0)Glints.Add(new(x,y));
            }else if(lit){
                B(x,y,w,1,soil[4]);
                if(n%3==0)B(x+2,y-1,w/2,1,soil[5]);
            }else B(x,y,w,1,soil[1]);
        }
    }
}
