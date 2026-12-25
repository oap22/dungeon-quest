using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;

public partial class FracturedLands : BeyondTheRiver
{
    /// <summary>Open water where the sea may sparkle. Empty inland.</summary>
    internal Vector2I[] Glints=Array.Empty<Vector2I>();
    /// <summary>The Flooded Quarter with the sea in its street.</summary>
    internal Image Risen;
    internal bool[] Ice;
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        // Everything that a land is made of. Its district never changes in anything that shows.
        var (area,away,open)=(visit.Progress.Area,!visit.SeaStill,visit.DoorOpen);
        string kept=Room.SharedFile($"land-{area}-{away}-{open}");
        if(kept!=null && File.Exists(kept))return Take(kept);
        var land=new ThirdLandscape(area,visit.Current,away,open);
        var image=land.Paint();
        Glints=land.Glints.ToArray();
        Ice=land.Ice;
        Risen?.Dispose();Risen=land.Risen;
        if(kept!=null)Keep(kept,image);
        return image;
    }
    // The six orders of a shared story proof visit the same lands again and again, so the first one paints a land for all of them.
    void Keep(string path,Image image)
    {
        // Another process may look for the file now, so it gets its name when it is whole.
        string part=path+"-"+System.Environment.ProcessId;
        using(var file=File.Create(part)){
            void Add<T>(T[] all) where T:unmanaged
            {
                int count=all?.Length??-1;
                file.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<int>(in count)));
                file.Write(MemoryMarshal.AsBytes<T>(all));
            }
            Add(Canvas.Read(image).Pixels);
            Add(Risen==null?null:Canvas.Read(Risen).Pixels);
            Add(Glints);Add(Ice);
        }
        File.Move(part,path,true);
    }
    Image Take(string path)
    {
        using var file=File.OpenRead(path);
        T[] Next<T>() where T:unmanaged
        {
            int count=0;
            file.ReadExactly(MemoryMarshal.AsBytes(new Span<int>(ref count)));
            if(count<0)return null;
            var all=GC.AllocateUninitializedArray<T>(count);
            file.ReadExactly(MemoryMarshal.AsBytes<T>(all));
            return all;
        }
        static Image Picture(uint[] pixels)=>pixels==null?null:Canvas.Made(new(pixels,Visit.District.Width,Visit.District.Height));
        var image=Picture(Next<uint>());
        Risen?.Dispose();Risen=Picture(Next<uint>());
        Glints=Next<Vector2I>();Ice=Next<bool>();
        return image;
    }
}

// Static pixels are baked on district entry. The district owns the entire walk mask.
internal sealed partial class ThirdLandscape
{
    const int W=820,H=520;
    Canvas canvas=new(W,H);
    readonly Random rng;
    readonly string area;
    readonly Visit.District land;
    readonly bool sea,dry,open,sand,cross,quay,ice,paved;
    readonly string[] soil,rock;
    readonly float[] broad,mid,fine,fold,edge;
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
        // Nothing else asks for a random number before the folds of the ground, so all four fields and the edge grow at once.
        Cloth wide=new(rng,74,58),middle=new(rng,23,17),small=new(rng,7,6),long_=sea?new(rng,41,8):new(rng,58,19);
        broad=Borrow();mid=Borrow();fine=Borrow();fold=Borrow();edge=Borrow();
        var beside=Beside(out var parts);
        Rows((from,to)=>{
            wide.Fill(broad,from,to);middle.Fill(mid,from,to);small.Fill(fine,from,to);long_.Fill(fold,from,to);
            Measure(beside,parts,from,to);
        });
    }

    // Value noise over the whole district.
    float[] Field(int cw,int ch)
    {
        var cloth=new Cloth(rng,cw,ch);
        var field=Borrow();
        Rows((from,to)=>cloth.Fill(field,from,to));
        return field;
    }
    // Distance to the walk mask. Live exits run past the picture.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    float[][] Beside(out List<Rect2I> parts)
    {
        parts=new List<Rect2I>{new(280,183,261,158)};
        int left=land.West!=""?-60:100,right=land.East!=""?W+60:720;
        int top=land.North!=""?-60:80,bottom=land.South!=""?H+60:440;
        parts.Add(new(left,216,right-left+1,89));parts.Add(new(362,top,97,bottom-top+1));
        // The squares are whole numbers, so the nearest part can be picked before the root.
        var beside=new float[parts.Count][];
        for(int n=0;n<beside.Length;n++){
            var r=parts[n];
            int from=r.Position.X,past=r.End.X;
            var line=beside[n]=new float[W];
            for(int x=0;x<W;x++){float u=Math.Max(0,Math.Max(from-x,x-past+1));line[x]=u*u;}
        }
        return beside;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Measure(float[][] beside,List<Rect2I> parts,int y0,int y1)
    {
        var up=new float[parts.Count];
        for(int y=y0;y<y1;y++){
            for(int n=0;n<up.Length;n++){float v=Math.Max(0,Math.Max(parts[n].Position.Y-y,y-parts[n].End.Y+1));up[n]=v*v;}
            for(int x=0;x<W;x+=Vector<float>.Count){
                int at=Math.Min(x,W-Vector<float>.Count);
                var near=F(9999f*9999);
                for(int n=0;n<beside.Length;n++)near=Vector.Min(near,new Vector<float>(beside[n],at)+F(up[n]));
                Vector.SquareRoot(near).CopyTo(edge,y*W+at);
            }
        }
    }
    float Edge(int x,int y)=>edge[Math.Clamp(y,0,H-1)*W+Math.Clamp(x,0,W-1)];
    int Level(int x,int y)=>level[Math.Clamp(y,0,H-1)*W+Math.Clamp(x,0,W-1)];

    void B(int x,int y,int w,int h,string color)=>canvas.FillRect(x,y,w,h,Hue(color));
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void E(int x,int y,int w,int h,string color)
    {
        uint hue=Hue(color);
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            canvas.FillRect(x-r,y+i,2*r+1,1,hue);
        }
    }
    /// <summary>A line of squares. Each row of the picture gets one run of pixels.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void L(int x,int y,int u,int v,string color,int n=1)
    {
        int len=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        uint hue=Hue(color);
        // Go down the picture. The squares that touch a row lie next to each other.
        bool turned=v<y;
        Span<int> across=len<256?stackalloc int[len+1]:new int[len+1],down=len<256?stackalloc int[len+1]:new int[len+1];
        Walk(across,x,u-x,len,turned);Walk(down,y,v-y,len,turned);
        int first=0,last=0,wide=canvas.Width,left=canvas.OffsetX,top=canvas.OffsetY;
        var pixels=canvas.Pixels;
        int end=Math.Min(Math.Max(y,v)+n,canvas.Height-top);
        for(int row=Math.Min(y,v);row<end;row++){
            while(last<len && down[last+1]<=row)last++;
            while(down[first]<=row-n)first++;
            int a=across[first],b=across[last];
            if(a>b)(a,b)=(b,a);
            if(row+top<0)continue;
            a=Math.Max(0,a+left);b=Math.Min(wide,b+n+left);
            for(int at=(row+top)*wide+a,to=at+b-a;at<to;at++)pixels[at]=hue;
        }
    }
    // All the places on the way from one number to another in equal steps, rounded towards the start.
    static void Walk(Span<int> to,int from,int way,int len,bool turned)
    {
        int step=way<0?-1:1,part=0;
        way=Math.Abs(way);
        for(int i=0;i<=len;i++){
            to[turned?len-i:i]=from;
            part+=way;
            if(part>=len){part-=len;from+=step;}
        }
    }
    void Dim(int x,int y,int w,int h,float amount)=>canvas.TintRect(x,y,w,h,Canvas.Bits(Night),Canvas.Weight(amount));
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
        bool pale=!sea && !sand && !cross;
        Terraces();
        Ground();
        Raise(1);Raise(2);
        Road();
        var bare=dry && area=="quarter"?(uint[])canvas.Pixels.Clone():null;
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
        if(bare!=null)built=(uint[])canvas.Pixels.Clone();
        foreach(var (x,y,r) in lights)canvas.Glow(x,y,r,r*3/4,Canvas.Ink(pale?"ff8b3c":"ffb060"),pale?.27f:.42f);
        if(bare!=null)Flood(bare);
        GiveBack();
        return canvas.Finished();
    }

    // Two steps of high ground keep clear of the road, the houses and their fronts.
    int Drop=>sea?area=="saltroad"?34:22:cross?13:area=="caverns"?36:29;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Terraces()
    {
        if(quay && area!="graveyard")return;
        float need=area switch{"saltroad"=>.50f,"shoals" or "undertow" or "graveyard"=>.80f,"junction"=>.66f,
            "whitewood" or "frostroad"=>.66f,"frostpass" or "tower" or "caverns"=>.49f,_=>.56f};
        bool built=area is not ("saltroad" or "frostpass" or "whitewood" or "watch" or "caverns" or "frostroad" or "glassdunes");
        Rows((from,to)=>Steps(from,to,need,built));
        // Round the outline until no sliver or narrow cleft is left.
        byte[] wide=BorrowBytes(),next=BorrowBytes();
        for(int step=2;step>0;step--)for(int pass=0;pass<2;pass++){
            var least=(byte)step;
            Rows((from,to)=>Across(level,wide,least,from,to));
            Columns((from,to)=>Down(wide,next,from,to));
            Rows((from,to)=>Settle(next,least,from,to));
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Settle(byte[] next,byte step,int y0,int y1)
    {
        Vector<byte> here=new(step),under=new((byte)(step-1));
        for(int i=y0*W,end=y1*W;i<end;i+=Vector<byte>.Count){
            int at=Math.Min(i,end-Vector<byte>.Count);
            var old=new Vector<byte>(level,at);
            Vector.ConditionalSelect(Vector.Equals(new Vector<byte>(next,at),Vector<byte>.Zero),Vector.Min(old,under),Vector.Max(old,here)).CopyTo(level,at);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Steps(int y0,int y1,float need,bool built)
    {
        int drop=Drop,size=Vector<float>.Count;
        var picks=new int[W];
        for(int y=y0;y<y1;y++){
            int row=y*W,below=Math.Min(y+drop+9,H-1)*W;
            bool any=false;
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size);
                var d=Vector.Min(new Vector<float>(edge,row+at),new Vector<float>(edge,below+at));
                if(built)d=Vector.Min(d,F(20)+Vector.Max(Vector.Abs(F(at-408)+Wave.Steps)-F(262),F(y-176)));
                var far=Vector.GreaterThanOrEqual(d,F(20));
                if(far==Vector<int>.Zero){Vector<int>.Zero.CopyTo(picks,at);continue;}
                var v=new Vector<float>(broad,row+at)*.74f+new Vector<float>(mid,row+at)*.22f+Vector.Min(F(0),(d-F(52))/F(75))+Vector.Min(Vector.Max((d-F(52))/F(260),F(0)),F(.3f));
                if(!sea && y>330)v-=F(.07f);
                var pick=far&(-Vector.GreaterThan(v,F(need))-Vector.GreaterThan(v,F(need+.21f)));
                pick.CopyTo(picks,at);
                any|=pick!=Vector<int>.Zero;
            }
            if(any)for(int x=0;x<W;x++)level[row+x]=(byte)picks[x];
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Ground()
    {
        // Long folds of ground, lit where they face the upper left.
        var ink=Array.ConvertAll(soil,Canvas.Bits);
        var turf=Array.ConvertAll("384f4b 435b4f 516a55 648060".Split(' '),Canvas.Bits);
        Rows((from,to)=>Folds(ink,turf,from,to));
        // Short marks follow the folds: ripples, wind lines, grass or swell.
        for(int n=0;n<(sea?1500:cross?2600:1500);n++){
            int x=rng.Next(W),y=rng.Next(H),i=y*W+x,w=rng.Next(3,sea?17:13);
            bool lit=fold[Math.Min(y+3,H-1)*W+x]>fold[i];
            if(cross){
                string blade=lit?"6b8a58":"24403d";
                B(x,y-2,1,3,blade);B(x+2,y-3,1,4,blade);B(x+4,y-1,1,2,blade);
            }else if(sea){
                if(!lit || level[i]>0)continue;
                B(x,y,w,1,soil[4]);B(x+w/3,y-1,w/3,1,n%4==0?"64a7a5":soil[4]);
                if(!dry && edge[i]>30 && level[i]==0 && n%3==0)Glints.Add(new(x,y));
            }else if(lit){
                B(x,y,w,1,soil[4]);
                if(n%3==0)B(x+2,y-1,w/2,1,soil[5]);
            }else B(x,y,w,1,soil[1]);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Folds(uint[] ink,uint[] turf,int y0,int y1)
    {
        var tones=new int[W];
        var high=new float[W];
        var to=canvas.Pixels;
        int side=sea?2:5,size=Vector<float>.Count;
        float steep=sea?1.5f:2.1f,rough=sea?.3f:.55f,start=sea?1.7f:2.05f,wide=sea?1.5f:1.1f,lit1=sea?1.5f:1.8f;
        for(int y=y0;y<y1;y++){
            int row=y*W,ahead=Math.Min(y+(sea?2:4),H-1)*W;
            for(int x=0;x<W;x++)high[x]=level[row+x]*.75f;
            int n=0;
            for(;n<=W-side-size;n+=size){
                Vector<float> f=new(fold,row+n),m=new(mid,row+n);
                var slope=(new Vector<float>(fold,ahead+n+side)-f)*steep+(new Vector<float>(mid,ahead+n+side)-m)*rough;
                var tone=F(start)+(new Vector<float>(broad,row+n)-F(.5f))*wide+slope*lit1+new Vector<float>(high,n);
                if(sea){
                    Vector<float> near=new(edge,row+n),reach=F(34)+m*20;
                    tone+=Vector.ConditionalSelect(Vector.LessThan(near,reach),F(1)-near/reach+F(.4f),F(0));
                    tone=Vector.ConditionalSelect(Vector.GreaterThan(new Vector<float>(high,n),F(0)),tone-F(.4f),tone+F(.5f));
                }else tone+=F(.5f);
                Vector.ConvertToInt32(tone).CopyTo(tones,n);
            }
            for(;n<W;n++){
                int i=row+n,k=ahead+Math.Min(n+side,W-1);
                float slope=(fold[k]-fold[i])*steep+(mid[k]-mid[i])*rough;
                float tone=start+(broad[i]-.5f)*wide+slope*lit1+high[n];
                if(sea && edge[i]<34+mid[i]*20)tone+=1-edge[i]/(34+mid[i]*20)+.4f;
                tones[n]=(int)(sea && level[i]>0?tone-.4f:tone+.5f);
            }
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size);
                var tone=new Vector<int>(tones,at);
                var hue=Pick(ink,5,tone);
                if(sea)hue=Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(new Vector<float>(high,at),F(0))),Pick(turf,4,tone),hue);
                hue.CopyTo(to,row+at);
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Raise(int step)
    {
        var crack=new Cloth(rng,13,90);
        if(level.AsSpan().IndexOfAnyInRange((byte)step,(byte)9)<0 && !(sea && area=="saltroad"))return;
        var to=canvas.Pixels;
        var plane=High(step);
        var crease=Borrow();
        var fronts=BorrowBytes();
        Rows((from,past)=>Overcast(plane,from,past));
        Rows((from,past)=>{crack.Fill(crease,from,past);Fronts(plane,fronts,from,past);});
        Columns((from,past)=>Faces(crease,fronts,from,past));
        var marks=new byte[W];
        string cap=sea?"87a077":sand?"e9ac68":cross?"8fa765":Snow;
        uint top=Hue(cap),rim=Hue(sea?"7d9868":soil[5]),dull=Hue(sea?"7d9868":soil[4]);
        for(int y=1;y<H-1;y++)for(int x=Rim(plane,y,marks);x<W;x=Next(marks,x+1)){
            int i=y*W+x;
            if(level[i+W]<step){
                int lip=1+(int)(fine[i]*(sand?2:4));
                canvas.FillRect(x,y-lip+1,1,lip+(sand?0:rng.Next(2)),top);
            }else to[i]=(x+y/2)%9<6?rim:dull;
        }
        if(sea && area=="saltroad")for(int n=0;n<900;n++){
            int x=rng.Next(W),y=rng.Next(H);
            if(Level(x,y)>=step && Level(x+4,y+3)>=step){
                string blade=n%3==0?"98ad70":n%3==1?"405f4c":"2f4b45";
                B(x,y-1,1,3,blade);B(x+2,y-2,1,4,blade);B(x+4,y,1,2,blade);
            }
        }
    }
    // A step throws its shadow down and to the right.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Overcast(byte[] plane,int y0,int y1)
    {
        uint night=Canvas.Bits(Night);
        int faint=Canvas.Weight(.08f),soft=Canvas.Weight(.2f),deep=Canvas.Weight(.3f);
        var to=canvas.Pixels;
        var marks=new byte[W];
        for(int y=y0;y<y1;y++){
            Shade(plane,y,10,3,true,marks);
            for(int x=Next(marks,0);x<W;x=Next(marks,x+1))
                to[y*W+x]=Canvas.Mix(to[y*W+x],night,marks[x]>6?(x+y)%2==0?faint:soft:deep);
        }
    }
    /// <summary>How tall the front is below each pixel, and 1 more. 0 where there is no front.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Fronts(byte[] plane,byte[] fronts,int y0,int y1)
    {
        var marks=new byte[W];
        // Where the step stands at all, in any row close by.
        var stands=new byte[Wide];
        for(int y=y0;y<y1;y++){
            var into=fronts.AsSpan(y*W,W);
            into.Clear();
            if(y==H-1)return;
            int x=Front(plane,y,0,marks);
            if(x==W)continue;
            stands.AsSpan().Clear();
            for(int k=-28;k<=28;k+=4){
                int row=Math.Clamp(y+k,0,H-1)*Wide;
                for(int n=0;n<Wide;n+=Vector<byte>.Count){
                    int at=Math.Min(n,Wide-Vector<byte>.Count);
                    (new Vector<byte>(stands,at)|new Vector<byte>(plane,row+at)).CopyTo(stands,at);
                }
            }
            for(;x<W;x=Next(marks,x+1)){
                // The front gets lower toward each end, so it curves into the ground.
                int side=0,at=Side+x;
                while(side<26 && (stands[at-side]&stands[at+side])!=0)side++;
                float bend=side/26f;
                into[x]=(byte)(1+(int)(Drop*(.72f+mid[y*W+x]*.5f)*Mathf.Sqrt(bend*(2-bend))));
            }
        }
    }
    // A front only paints straight down, so strips of columns can be painted side by side.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Faces(float[] crease,byte[] fronts,int x0,int x1)
    {
        uint night=Canvas.Bits(Night);
        var ink=Array.ConvertAll(rock,Canvas.Bits);
        var to=canvas.Pixels;
        uint foam=Hue("8fcabf"),under=Hue("4a908f");
        var feet=new int[4];
        for(int j=1;j<5;j++)feet[j-1]=Canvas.Weight(sea?.2f:.5f-j*.08f);
        for(int y=0;y<H-1;y++){
            ReadOnlySpan<byte> row=fronts.AsSpan(y*W+x0,x1-x0);
            for(int n=Next(row,0);n<row.Length;n=Next(row,n+1)){
                int x=x0+n,tall=row[n]-1;
                for(int j=1;j<=tall && y+j<H;j++){
                    int k=(y+j)*W+x;
                    float face=(crease[Math.Min(x+3,W-1)+(y+j)*W]-crease[k])*4.6f+(fine[k]-.5f)*.9f;
                    int layer=(j+(int)(mid[k]*9))%11;
                    int tone=face>.42f?3:face<-.62f?1:2;
                    if(layer==0)tone=Math.Max(0,tone-1);
                    if(layer==1 && tone==3)tone=4;
                    if(j>tall*3/4)tone=Math.Max(tone-1,0);
                    if(j==1)tone=1;
                    to[k]=ink[tone];
                }
                for(int j=1;j<5;j++)canvas.Tint(x,y+tall+j,night,feet[j-1]);
                if(sea){
                    int line=y+tall+(int)(fine[Math.Min(y+tall,H-1)*W+x]*4);
                    canvas.FillRect(x,line,1,1,foam);if(x%7<4)canvas.FillRect(x,line+2,1,1,under);
                }
            }
        }
    }
    // Mark the high pixels of a row that have low ground just below them, and find the first.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static int Front(byte[] plane,int y,int x,byte[] marks,int end=W)
    {
        int row=y*Wide+Side;
        int first=x;
        for(;x<end;x+=Vector<byte>.Count){
            int at=Math.Min(x,W-Vector<byte>.Count);
            Vector.AndNot(new Vector<byte>(plane,row+at),new Vector<byte>(plane,row+Wide+at)).CopyTo(marks,at);
        }
        return Next(marks,first);
    }
    // The same for low ground below, above or to the left. The left edge of the picture is no rim.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static int Rim(byte[] plane,int y,byte[] marks)
    {
        int row=y*Wide+Side;
        for(int x=0;x<W;x+=Vector<byte>.Count){
            int at=Math.Min(x,W-Vector<byte>.Count);
            var around=new Vector<byte>(plane,row+Wide+at)&new Vector<byte>(plane,row-Wide+at)&new Vector<byte>(plane,row-1+at);
            Vector.AndNot(new Vector<byte>(plane,row+at),around).CopyTo(marks,at);
        }
        return Next(marks,0);
    }
}
