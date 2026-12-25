using Godot;
using System;
using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class BeyondTheRiver : CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        int seed=0;
        foreach(char c in visit.Current.Name)seed=unchecked(seed*31+c);
        return new RiverPaint(Visit.District.Width,Visit.District.Height,seed).Landscape(visit);
    }
}

internal sealed partial class RiverPaint
{
    bool relieved,blight,dawn;
    // Distance to the edge of the walkable shape, positive inside and softly rounded.
    float[] edge;
    readonly List<(int Y,Action Draw)> standing=new();
    void Stand(int y,Action draw)=>standing.Add((y,draw));
    float Edge(int x,int y)=>edge[Math.Clamp(y,0,height-1)*width+Math.Clamp(x,0,width-1)];

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    float Lattice(int x,int y)
    {
        uint h=(uint)(x*374761393+y*668265263+seed*69069);
        h=(h^h>>13)*1274126177;
        return ((h^h>>16)&1023)/511.5f-1;
    }
    /// <summary>Smooth value noise from -1 to 1.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    float Noise(float x,float y,float size)
    {
        x/=size;y/=size;
        int a=(int)MathF.Floor(x),b=(int)MathF.Floor(y);
        float u=x-a,v=y-b;
        u*=u*(3-2*u);v*=v*(3-2*v);
        float top=Lattice(a,b)*(1-u)+Lattice(a+1,b)*u,low=Lattice(a,b+1)*(1-u)+Lattice(a+1,b+1)*u;
        return top*(1-v)+low*v;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Survey(Visit visit)
    {
        solid=new bool[pixels.Length];
        var open=ArrayPool<bool>.Shared.Rent(pixels.Length);
        // Roads run on past the map border. They are straight, so a row changes only where one of them starts or ends.
        var here=visit.Current;
        for(int y=0;y<height;y++){
            var row=open.AsSpan(y*width,width);
            if(y>0 && RoadRows(y)==RoadRows(y-1)){open.AsSpan((y-1)*width,width).CopyTo(row);continue;}
            for(int x=0;x<row.Length;x++)row[x]=here.Road(new(Math.Clamp(x,8,width-8),Math.Clamp(y,8,height-8)));
        }
        // One side writes the ground inside the roads and the other the ground outside.
        edge=ArrayPool<float>.Shared.Rent(pixels.Length);
        var gap=ArrayPool<float>.Shared.Rent(pixels.Length);var spare=ArrayPool<float>.Shared.Rent(pixels.Length);
        var far=edge;
        Parallel.For(0,2,[MethodImpl(MethodImplOptions.AggressiveOptimization)](side)=>Gaps(open,side==0,side==0?gap:spare,far));
        ArrayPool<float>.Shared.Return(spare);ArrayPool<bool>.Shared.Return(open);
        // Two box blurs round off the square corners.
        for(int pass=0;pass<4;pass++){
            float[] from=edge,to=gap;
            const int r=8;
            if(pass%2==0)Parallel.For(0,(height+3)/4,[MethodImpl(MethodImplOptions.AggressiveOptimization)](four)=>{
                // Four rows go side by side. Each has room beside it, so that its ends need no test.
                int room=width+2*r+1,most=Math.Min(4,height-four*4);
                Span<float> rows=stackalloc float[4*room];
                for(int i=0;i<most;i++){
                    var row=rows.Slice(i*room,room);
                    from.AsSpan((four*4+i)*width,width).CopyTo(row[r..]);
                    row[..r].Fill(row[r]);row[(r+width)..].Fill(row[r+width-1]);
                }
                Span<float> sums=stackalloc float[4];
                sums.Clear();
                for(int k=0;k<most;k++)for(int i=0;i<=2*r;i++)sums[k]+=rows[k*room+i];
                if(most==4){
                    ReadOnlySpan<float> a=rows[..room],b=rows.Slice(room,room),c=rows.Slice(2*room,room),d=rows.Slice(3*room,room);
                    Span<float> ta=to.AsSpan(four*4*width,width),tb=to.AsSpan((four*4+1)*width,width),tc=to.AsSpan((four*4+2)*width,width),td=to.AsSpan((four*4+3)*width,width);
                    float sa=sums[0],sb=sums[1],sc=sums[2],sd=sums[3];
                    for(int i=0;i<ta.Length;i++){
                        ta[i]=sa/(2*r+1);tb[i]=sb/(2*r+1);tc[i]=sc/(2*r+1);td[i]=sd/(2*r+1);
                        sa+=a[i+2*r+1]-a[i];sb+=b[i+2*r+1]-b[i];sc+=c[i+2*r+1]-c[i];sd+=d[i+2*r+1]-d[i];
                    }
                    return;
                }
                for(int k=0;k<most;k++){
                    ReadOnlySpan<float> row=rows.Slice(k*room,room);
                    var into=to.AsSpan((four*4+k)*width,width);
                    float sum=sums[k];
                    for(int i=0;i<into.Length;i++){into[i]=sum/(2*r+1);sum+=row[i+2*r+1]-row[i];}
                }
            });
            else{
                // Columns are summed side by side, a strip of them at a time.
                const int strip=128;
                Parallel.For(0,(width+strip-1)/strip,[MethodImpl(MethodImplOptions.AggressiveOptimization)](part)=>{
                    int x0=part*strip,n=Math.Min(width,x0+strip)-x0;
                    Span<float> sum=stackalloc float[n];
                    sum.Clear();
                    int Row(int i)=>Math.Clamp(i,0,height-1)*width+x0;
                    for(int i=-r;i<=r;i++){var add=from.AsSpan(Row(i),n);for(int x=0;x<n;x++)sum[x]+=add[x];}
                    for(int i=0;i<height;i++){
                        var line=to.AsSpan(i*width+x0,n);
                        ReadOnlySpan<float> next=from.AsSpan(Row(i+r+1),n),last=from.AsSpan(Row(i-r),n);
                        int x=0,lanes=Vector<float>.Count;
                        for(;x+lanes<=n;x+=lanes){
                            var total=new Vector<float>(sum[x..]);
                            (total/new Vector<float>(2*r+1)).CopyTo(line[x..]);
                            (total+(new Vector<float>(next[x..])-new Vector<float>(last[x..]))).CopyTo(sum[x..]);
                        }
                        for(;x<n;x++){line[x]=sum[x]/(2*r+1);sum[x]+=next[x]-last[x];}
                    }
                });
            }
            (edge,gap)=(gap,edge);
        }
        ArrayPool<float>.Shared.Return(gap);
    }
    // Which of the heights in District.Road a row lies between. Two rows with the same answer have the same roads.
    static int RoadRows(int y)
    {
        y=Math.Clamp(y,8,Visit.District.Height-8);
        return (y<80?1:0)|(y>440?2:0)|(Math.Abs(y-260)<44?4:0)|(y<183?8:0)|(y>340?16:0);
    }
    /// <summary>Steps to the nearest ground of the other kind, for one kind of ground. They go to far, below zero outside the roads.</summary>
    /// <remarks>Ground of the other kind has none, so only the runs of this kind in each row need work.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Gaps(bool[] open,bool inside,float[] gap,float[] far)
    {
        gap.AsSpan(0,pixels.Length).Clear();
        for(int y=0;y<height;y++)for(int from=0,end;Run(open,y,inside,ref from,out end);from=end){
            var row=gap.AsSpan(y*width,width);
            row[from..end].Fill(999);
            if(y>0)Relax(gap,y*width,(y-1)*width,from,end);
            Along(row,Math.Max(1,from),end);
        }
        var one=new Vector<float>(1f);
        for(int y=height-1;y>=0;y--)for(int from=0,end;Run(open,y,inside,ref from,out end);from=end){
            if(y<height-1)Relax(gap,y*width,(y+1)*width,from,end);
            var row=gap.AsSpan(y*width,width);
            for(int x=Math.Min(end-1,width-2);x>=from;){
                // Most rows are right already.
                int low=x-Vector<float>.Count+1;
                if(low>=from && Vector.GreaterThanOrEqualAll(new Vector<float>(row[(low+1)..])+one,new Vector<float>(row[low..]))){x=low-1;continue;}
                for(int stop=Math.Max(from,low);x>=stop;x--){float next=row[x+1]+1;if(next<row[x])row[x]=next;}
            }
            var into=far.AsSpan(y*width,width)[from..end];
            if(inside)row[from..end].CopyTo(into);
            else{
                ReadOnlySpan<float> mine=row[from..end];
                int x=0;
                for(;x+Vector<float>.Count<=into.Length;x+=Vector<float>.Count)(-new Vector<float>(mine[x..])).CopyTo(into[x..]);
                for(;x<into.Length;x++)into[x]=-mine[x];
            }
        }
        static void Along(Span<float> row,int x,int end)
        {
            var one=new Vector<float>(1f);
            while(x<end){
                int stop=x+Vector<float>.Count;
                if(stop<=end && Vector.GreaterThanOrEqualAll(new Vector<float>(row[(x-1)..])+one,new Vector<float>(row[x..]))){x=stop;continue;}
                for(stop=Math.Min(stop,end);x<stop;x++){float next=row[x-1]+1;if(next<row[x])row[x]=next;}
            }
        }
    }
    // The next run of one kind of ground in a row, from a place on.
    bool Run(bool[] open,int y,bool kind,ref int from,out int end)
    {
        end=width;
        if(from>=width)return false;
        ReadOnlySpan<bool> row=open.AsSpan(y*width,width);
        int start=row[from..].IndexOf(kind);
        if(start<0)return false;
        from+=start;
        int stop=row[from..].IndexOf(!kind);
        if(stop>=0)end=from+stop;
        return true;
    }
    // The three neighbours in the row that is done. The smallest sum wins, whatever the order.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Relax(float[] gap,int row,int done,int from,int end)
    {
        int lanes=Vector<float>.Count,x=from;
        Vector<float> one=new(1f),slant=new(1.4f);
        if(x==0)One(x++);
        for(int last=Math.Min(end,width-1);x+lanes<=last;x+=lanes){
            var best=Vector.Min(new Vector<float>(gap,row+x),new Vector<float>(gap,done+x)+one);
            best=Vector.Min(best,Vector.Min(new Vector<float>(gap,done+x-1),new Vector<float>(gap,done+x+1))+slant);
            best.CopyTo(gap,row+x);
        }
        for(;x<end;x++)One(x);
        void One(int x)
        {
            float best=Math.Min(gap[row+x],gap[done+x]+1);
            if(x>0)best=Math.Min(best,gap[done+x-1]+1.4f);
            if(x<width-1)best=Math.Min(best,gap[done+x+1]+1.4f);
            gap[row+x]=best;
        }
    }

    /// <summary>Where the cliffs stand: off the road, down to a row, and not on a plot.</summary>
    bool[] Mesa(string area,bool[] stones,int last)
    {
        var mask=new bool[pixels.Length];
        var kept=plots.TryGetValue(area,out var list)?list:Array.Empty<(int X,int Y,int W,int H)>();
        var front=new float[width];
        new Weave(this,width,0,1,19,3,3).Row(front,3);
        var waves=new Weave(this,width,0,1,15,0,height);
        Parallel.For(0,Math.Min(height,last+1),[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> wave=stackalloc float[width];
            waves.Row(wave,y);
            var far=edge.AsSpan(y*width,width);var stone=stones.AsSpan(y*width,width);var row=mask.AsSpan(y*width,width);
            for(int x=0;x<row.Length;x++)row[x]=stone[x] && far[x]<=-1.9f && far[x]<-7+5*wave[x];
            if(y<=118)return;
            // Noise moves the border of a plot by 7 pixels at most.
            foreach(var r in kept)if(y>r.Y-3 && y<r.Y+r.H+3)
                for(int x=Math.Max(0,r.X-3);x<Math.Min(width,r.X+r.W+3);x++){
                    if(!row[x] || y<=126+7*front[x])continue;
                    int a=x+(int)(7*wave[x]);
                    if(a<=r.X+4 || a>=r.X+r.W-4)continue;
                    int b=y+(int)(6*Noise(y,x,13));
                    if(b>r.Y+4 && b<r.Y+r.H-4)row[x]=false;
                }
        });
        return mask;
    }

    internal Image Landscape(Visit visit)
    {
        string area=visit.Progress.Area;
        bool rock=area is "pass" or "ironhaven" or "mines" or "crucible",town=visit.Current.Settlement;
        bool paved=town || area is "grove" or "mines" or "thorncourt",mixed=area=="crossroads";
        dawn=visit.Progress.Blessed;
        relieved=dawn || Array.Exists(visit.Progress.Victories,v=>v==(rock?"Varkun":"Sylvaran"));
        blight=!dawn && visit.Progress.Victories.Length>=2;
        Survey(visit);
        int grass=dawn?0x587a42:relieved?0x4a6b44:blight?0x3f5546:0x46624a,scree=dawn?0x6e6466:0x574f5b;
        int earth=mixed?0x7f6a52:rock?0x6b5d60:area=="deepwood"?0x5d5344:0x6c5d4a;
        var stones=new bool[pixels.Length];
        if(rock)Array.Fill(stones,true);
        else if(mixed){
            var border=new Weave(this,width,0,1,46,0,height);
            var wave=new float[width];
            for(int y=0;y<height;y++){
                border.Row(wave,y);
                for(int x=0;x<width;x++)stones[y*width+x]=x>478+34*wave[x];
            }
        }
        bool Stony(int x,int y)=>stones[Math.Clamp(y,0,height-1)*width+Math.Clamp(x,0,width-1)];
        Ground(grass,scree,earth,paved,stones);
        if(paved)Paving(rock?0x6e626a:area=="grove"?0x6a7064:0x6d6a62,town?3:9);
        else Ruts(earth,grass,Stony);
        for(int i=0;i<(paved?8:15);i++){
            int x=30+Next(width-60),y=30+Next(height-60);
            if(Edge(x,y)>24)Puddle(x,y,10+Next(17),4+Next(4));
        }
        if(area=="crossroads")River();
        if(area=="pass")Chasm();
        if(rock || mixed)Cliffs(Mesa(area,stones,area=="pass"?270:mixed?418:height),area);
        if(area is "pass" or "ironhaven")Snow(area);
        Verge(area,Stony);
        if(!rock)Woods(area,Stony);
        Overgrowth(area);
        // Trees and rocks lay their shade towards the lower right.
        standing.Sort((a,b)=>a.Y.CompareTo(b.Y));
        raised=true;
        foreach(var (_,draw) in standing)draw();
        raised=false;
        Shade();
        switch(area){
            case "elderhollow":Elderhollow();break;
            case "ironhaven":Ironhaven();break;
            case "crossroads":Bridge();break;
            case "grove":Gate(false);TempleFront();break;
            case "mines":Gate(true);break;
        }
        Landmarks(area);
        if(area is "pass" or "ironhaven" or "mines")PeaksMarks(area);
        if(visit.ClosedPass)Rockslide();
        if(blight)Wash(400,230,610,420,0x4e204e,.12);
        ArrayPool<float>.Shared.Return(edge);
        edge=null;
        return BakeOnce();
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Ground(int grass,int scree,int earth,bool paved,bool[] stones)
    {
        // The ground has only a few hundred tones: 8 of the road, then 7 for each kind of soil at each depth.
        const int depths=34,treads=8;
        var tones=new int[treads+2*depths*7];
        tones[0]=Shade(earth,-34);tones[1]=Shade(earth,-15);
        for(int i=0;i<3;i++){tones[2+i]=Shade(earth,i*8-8);tones[5+i]=Shade(tones[2+i],6);}
        ReadOnlySpan<int> hues=stackalloc int[]{0,7,-8,6,13,-2,17};
        for(int stone=0;stone<2;stone++)for(int deep=0;deep<depths;deep++){
            int soil=stone==1?scree:grass;
            if(deep>0)soil=Shade(soil,Math.Max(stone==1?-24:-54,-21-deep));
            for(int i=0;i<7;i++)tones[treads+(stone*depths+deep)*7+i]=Shade(soil,hues[i]);
        }
        Weave thread=new(this,width,0,1,7,0,height),broad=new(this,width,0,.7f,27,0,height),bend=new(this,width,0,1,31,0,height),wear=new(this,width,0,.5f,19,0,height);
        Parallel.For(0,height,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            // Room for a whole last step.
            int lanes=Vector<float>.Count,room=(width+lanes-1)/lanes*lanes;
            Span<float> fines=stackalloc float[room],broads=stackalloc float[room],bends=stackalloc float[room],wears=stackalloc float[room],gaps=stackalloc float[room];
            thread.Row(fines[..width],y);broad.Row(broads[..width],y);bend.Row(bends[..width],y);wear.Row(wears[..width],y);
            edge.AsSpan(y*width,width).CopyTo(gaps);
            Span<int> pick=stackalloc int[room];
            Vector<int> one=Vector<int>.One,two=new(2),three=new(3),six=new(6);
            for(int x=0;x<room;x+=lanes){
                Vector<float> d=new(gaps[x..]),fine=new(fines[x..]),worn=new(wears[x..]),wide=new(broads[x..]);
                var t=d-new Vector<float>(paved?2f:9f)-new Vector<float>(paved?8f:11f)*new Vector<float>(bends[x..])-new Vector<float>(3f)*fine;
                // Mown and trodden bands follow the road.
                var tread=two+Vector.ConditionalSelect(Vector.GreaterThan(worn,new(.35f)),two,Vector.ConditionalSelect(Vector.LessThan(worn,new(-.35f)),Vector<int>.Zero,one));
                tread=Vector.ConditionalSelect(Vector.GreaterThan(t,new(13f)),tread+three,tread);
                tread=Vector.ConditionalSelect(Vector.LessThan(t,new(2f)),Vector<int>.Zero,Vector.ConditionalSelect(Vector.LessThan(t,new(4f)),one,tread));
                // From 9 pixels off the road on, the ground gets darker.
                var deep=Vector.Min(new Vector<int>(depths-1),one-Vector.ConvertToInt32(d*new Vector<float>(.55f)));
                deep=Vector.ConditionalSelect(Vector.LessThan(d,new Vector<float>(-9f)+new Vector<float>(5f)*fine),deep,Vector<int>.Zero);
                var hue=Vector.ConditionalSelect(Vector.GreaterThan(wide,new(.3f)),one,Vector.ConditionalSelect(Vector.LessThan(wide,new(-.32f)),two,Vector<int>.Zero));
                hue=Vector.ConditionalSelect(Vector.GreaterThan(fine,new(.62f)),hue+three,hue);
                hue=Vector.ConditionalSelect(Vector.GreaterThan(t,new(-1.4f)),six,hue);
                Vector.ConditionalSelect(Vector.GreaterThan(t,Vector<float>.Zero),tread,new Vector<int>(treads)+deep*7+hue).CopyTo(pick[x..]);
            }
            var row=pixels.AsSpan(y*width,width);
            var stony=stones.AsSpan(y*width,width);
            var table=tones.AsSpan();
            for(int x=0;x<row.Length;x++){
                int i=pick[x];
                if(i>=treads && stony[x])i+=depths*7;
                row[x]=table[i];
            }
        });
        for(int i=0;i<1500;i++){
            int x=Next(width),y=Next(height);
            float d=Edge(x,y);
            if(d<-34)continue;
            bool road=d>17,stone=stones[y*width+x];
            if(road && paved)continue;
            if(road && i%3==0)Rect(x,y,2+Next(6),1,Shade(earth,Next(2)==0?-17:15));
            else if(road && i%11==0){Rect(x,y,4,3,Shade(earth,-40));Rect(x,y-1,3,2,0x8b8178);Rect(x,y-1,2,1,0xb8aa98);}
            else if(!road && !stone)Tuft(x,y,2+Next(4),grass);
            else if(!road && i%3==0){Rect(x,y,4,2,Shade(scree,-32));Rect(x,y-1,3,2,Shade(scree,14));Rect(x,y-1,2,1,Shade(scree,40));}
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Tuft(int x,int y,int h,int c)
    {
        for(int i=-2;i<=2;i++){
            int tall=h-Math.Abs(i)+Next(2);
            for(int j=0;j<tall;j++)Rect(x+i+(j>h/2?Math.Sign(i):0),y-j,1,1,Shade(c,j==0?-22:j*7-4+(i<0?9:0)));
        }
        if((relieved||dawn) && Next(6)==0)Rect(x,y-h,2,2,new[]{0xf0d072,0xe59aa8,0xe8e6d8,0x9fb2ec}[Next(4)]);
    }
    // Whole stones are laid or left out, so the street has a broken edge.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Paving(int stone,int wear)
    {
        for(int y=-4,n=0;y<height;n++){
            int h=11+Next(4);
            for(int x=-Next(20);x<width;){
                int w=15+Next(14),cx=x+w/2,cy=y+h/2;
                float d=Edge(cx,cy)-wear-10*Noise(cx,cy,24);
                bool laid=d>5 || d>0 && Next(4)!=0;
                if(laid && Next(wear>5?22:70)!=0){
                    int c=Shade(stone,Next(15)-8+(d>18?5:0)-(d<6?9:0));
                    Rect(x,y,w,h,Shade(stone,-42));
                    Rect(x,y,w-1,h-1,c);Rect(x+1,y,w-3,1,Shade(c,17));Rect(x,y+1,1,h-3,Shade(c,9));Rect(x+1,y+h-2,w-3,1,Shade(c,-14));
                    Rect(x,y,1,1,Shade(stone,-42));Rect(x+w-2,y+h-2,1,1,Shade(stone,-42));
                    if(Next(11)==0){int a=x+3+Next(w-8);for(int j=1;j<h-2;j++)Rect(a+j/3,y+j,1,1,Shade(c,-30));}
                    if(d<9 && Next(3)==0)Tuft(x+Next(w),y+h,2,dawn?0x587a42:0x48624a);
                }
                x+=w;
            }
            y+=h;
        }
    }
    // Cart wheels wore two grooves along each road.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Ruts(int earth,int grass,Func<int,int,bool> stony)
    {
        void Groove(int x,int y,bool across){
            if(Edge(x,y)<17 || Noise(x,y,13)>.5f || Math.Abs(x-410)<58 && Math.Abs(y-260)<50 && Noise(x,y,21)>-.35f)return;
            Rect(x,y,across?1:3,across?2:1,Shade(earth,-24));
            Rect(across?x:x+3,across?y+2:y,1,1,Shade(earth,20));
        }
        for(int d=-1;d<=1;d+=2){
            for(int x=0;x<width;x++)Groove(x,259+d*10+(int)(5*Noise(x,9,60)),true);
            for(int y=0;y<height;y++)Groove(409+d*10+(int)(5*Noise(7,y,52)),y,false);
        }
        // Grass survives between the wheels, and leaves drift onto the forest roads.
        for(int i=0;i<520;i++){
            int x=Next(width),y=253+Next(15);
            if(i%2==0){x=403+Next(15);y=Next(height);}
            if(Edge(x,y)<18 || stony(x,y) || Noise(x,y,23)<.18f || Math.Abs(x-410)<64 && Math.Abs(y-260)<56)continue;
            Tuft(x,y,2+Next(3),Shade(grass,-4));
        }
        for(int i=0;i<330;i++){
            int x=Next(width),y=Next(height);
            if(Edge(x,y)<8 || Edge(x,y)>38 || stony(x,y) || Noise(x,y,31)<.1f)continue;
            int c=dawn?new[]{0xe8c4cc,0xd9d6a0,0x86a85a}[Next(3)]:new[]{0x9a6a3e,0x7c4a38,0x69713f}[Next(3)];
            Rect(x,y+1,3,1,Shade(earth,-28));Rect(x,y,3,1,c);Rect(x+1,y-1,1,1,Shade(c,24));
        }
        for(int i=0;i<90;i++){
            // Footprints wander between the grooves.
            int x=Next(width),y=250+Next(20);
            if(i%3==0){x=400+Next(20);y=Next(height);}
            if(Edge(x,y)>20){Rect(x,y,3,2,Shade(earth,-18));Rect(x+4,y+3,3,2,Shade(earth,-18));}
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Shade()
    {
        int[] close=Night(.42),off=Night(.22);
        Parallel.For(0,height,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            // How far the nearest solid place to the upper left is, in steps of 3 by 2.
            Span<byte> near=stackalloc byte[width];
            near.Clear();
            for(int k=4;k>=1;k--){
                int b=y-k*2,x=k*3,lanes=Vector<byte>.Count;
                if(b<0)continue;
                var from=System.Runtime.InteropServices.MemoryMarshal.AsBytes(solid.AsSpan(b*width,width-x));
                var to=near[x..];
                var mark=new Vector<byte>((byte)k);
                int i=0;
                for(;i+lanes<=from.Length;i+=lanes)
                    Vector.ConditionalSelect(Vector.Equals(new Vector<byte>(from[i..]),Vector<byte>.Zero),new Vector<byte>(to[i..]),mark).CopyTo(to[i..]);
                for(;i<from.Length;i++)if(from[i]!=0)to[i]=(byte)k;
            }
            for(int x=0;x<near.Length;x++){
                if(near[x]==0){
                    int next=near[x..].IndexOfAnyExcept((byte)0);
                    if(next<0)break;
                    x+=next;
                }
                if(!solid[y*width+x])Dim(x,y,near[x]<4?close:off);
            }
        });
    }

    // Parts of the map that belong to a building or landmark.
    static readonly Dictionary<string,(int X,int Y,int W,int H)[]> plots=new(){
        ["elderhollow"]=new[]{(98,0,262,216),(446,0,258,218),(222,330,142,96),(14,196,86,130),(700,60,120,156),(592,296,94,44)},
        ["ironhaven"]=new[]{(104,34,256,186),(458,16,254,204),(222,336,142,96),(560,336,150,74)},
        ["grove"]=new[]{(296,0,66,186),(458,0,66,186),(236,196,40,140),(546,196,40,140),(214,336,148,172),(458,336,148,172)},
        ["mines"]=new[]{(272,0,90,186),(458,0,92,186),(24,196,72,110),(724,196,74,110)},
        ["crossroads"]=new[]{(330,404,160,120),(0,436,820,84)},
        ["mossroad"]=new[]{(338,86,146,96),(356,446,108,74),(120,150,120,60),(664,70,92,146),(738,170,64,46),(196,300,82,40)},
        ["deepwood"]=new[]{(0,176,104,156),(708,176,108,152),(552,112,136,100),(150,124,130,88),(312,8,48,160),(460,8,52,168),(112,300,166,34),(572,300,170,38)},
        ["pass"]=new[]{(362,8,98,74)},
        ["thorncourt"]=new[]{(362,440,96,80)},
        ["crucible"]=new[]{(560,120,130,96)}
    };
    static bool Kept(string area,int x,int y,int pad=0)
    {
        if(plots.TryGetValue(area,out var list))foreach(var r in list)if(x>r.X-pad && x<r.X+r.W+pad && y>r.Y-pad && y<r.Y+r.H+pad)return true;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Woods(string area,Func<int,int,bool> stony)
    {
        bool deep=area=="deepwood";
        for(int y=14;y<height+90;y+=deep?25:21)for(int x=-14;x<width+30;x+=deep?39:32){
            int a=x+Next(26)-13,b=y+Next(14)-7,h=(deep?74:54)+Next(deep?44:34);
            bool behind=b<116 && area is "elderhollow" or "grove";
            if(Edge(a,b)>-14 || stony(a,b) || area=="crossroads" && b>424)continue;
            if(!behind && (Kept(area,a,b,13) || Kept(area,a,b-h/2,12)))continue;
            // Nothing grows in front of the hollow giant.
            if(deep && a<150 && b>200 && b-h-14<326)continue;
            // A few glades keep the forest from becoming a wall.
            if(Noise(a,b,70)<-.62f && Edge(a,b)<-34){Glade(a,b);continue;}
            bool fir=Noise(a+300,b,58)>(deep?.35f:.12f);
            Ground(a+h/5,b+2,h/3,h/9,.5);
            int far=(int)Math.Clamp((Edge(a,b)+46)*.28f,-17,0);
            Stand(b,()=>{if(fir)Fir(a,b,h+12,far);else Oak(a,b,h,far);});
        }
    }
    void Glade(int x,int y)
    {
        for(int i=0;i<4;i++){
            int a=x+Next(30)-15,b=y+Next(18)-9;
            switch(Next(4)){
                case 0:Stand(b,()=>Mushrooms(a,b));break;
                case 1:Stand(b,()=>Stump(a,b));break;
                case 2:Stand(b,()=>Fern(a,b,9+Next(8)));break;
                default:Stand(b,()=>Boulder(a,b,6+Next(6)));break;
            }
        }
    }
    // Bushes, stones and ferns mark where the walkable ground ends.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Verge(string area,Func<int,int,bool> stony)
    {
        // The ground around each plant is marked, so that no two stand too close.
        var used=new bool[pixels.Length];
        for(int i=0;i<5200;i++){
            int x=Next(width),y=Next(height);
            float d=Edge(x,y);
            if(d>-5 || d<-24 || Kept(area,x,y,3) || area=="pass" && y>262)continue;
            bool stone=stony(x,y);
            int size=5+Next(6);
            if(Edge(x,y-size)>-1 || Edge(x-size,y)>0 || Edge(x+size,y)>0)continue;
            if(used[y*width+x])continue;
            for(int b=Math.Max(0,y-7);b<=Math.Min(height-1,y+7);b++)used.AsSpan(b*width+Math.Max(0,x-12),Math.Min(width-1,x+12)-Math.Max(0,x-12)+1).Fill(true);
            int pick=Next(10);
            if(stone && pick<8 || pick==0)Stand(y,()=>Boulder(x,y,size+2));
            else if(pick<5)Stand(y,()=>Bush(x,y,size+1));
            else if(pick<8)Stand(y,()=>Fern(x,y,size+6));
            else if(area is "deepwood" or "mossroad" or "grove")Stand(y,()=>Mushrooms(x,y));
            else Stand(y,()=>Bush(x,y,size));
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Puddle(int x,int y,int w,int h)
    {
        for(int j=-h;j<=h;j++)for(int i=-w;i<=w;i++){
            float d=i*i/(float)(w*w)+j*j/(float)(h*h)+.34f*Noise(x+i,y+j,8);
            if(d>1)continue;
            Rect(x+i,y+j,1,1,d>.82f?j<0?0x37454f:0x8795a0:d>.62f?0x4a6370:j<-h/3?0x7693a4:0x587687);
        }
        Rect(x-w/2,y-h/3,w/2,1,0xb5c9d2);Rect(x+w/6,y+h/4,w/3,1,0x9ab2bf);
    }
    void Gate(bool iron)
    {
        for(int d=-1;d<=1;d+=2){
            int x=410+76*d;
            if(iron){
                // Dressed stone in iron straps, with timber props driven into the rock.
                Pillar(x-19,172,38,150,0x6c5a64);
                foreach(int y in new[]{50,92,148}){Beam(x-22,y,44,8,0x474b5e);foreach(int a in new[]{x-17,x-1,x+14}){Rect(a,y+3,3,3,Ink);Rect(a,y+3,2,2,0xa4aab8);}}
                Boulder(x+d*34,174,10);Boulder(x+d*50,176,7);
            }else{
                Pillar(x-17,172,34,124,0x63766c);
                foreach(int y in new[]{70,146}){Rect(x-19,y,38,7,Ink);Rect(x-18,y+1,36,5,0x7f8f80);Rect(x-18,y+1,36,1,0xb7c2a8);}
                Ivy(x-14,46,40+Next(20));Ivy(x+8,52,24+Next(24));
                Mushrooms(x-d*26,176);
            }
            Lamp(x,119);
        }
        Wash(410,0,77,96,Ink,.8);
    }
}
