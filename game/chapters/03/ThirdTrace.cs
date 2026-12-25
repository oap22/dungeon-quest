using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using V=System.Numerics.Vector2;

/// <summary>Every pixel of one long body, side by side in rows of numbers, so that whole groups are shaded at once.</summary>
/// <remarks>Pixels run from the top row down and from left to right. The rows keep room for one more group behind Count.</remarks>
[Ready]
sealed class BodyTrace
{
    const int Wide=View.Width,High=View.Height;
    /// <summary>Along the middle line: the way that S counts, half of the thickness and direction.</summary>
    public float[] Run=new float[256],Size=new float[256];
    public V[] Line=new V[256],Way=new V[256];
    public int Joints,Count;
    /// <summary>For each pixel: its place in the picture, its joint on the line, and room for the paint that a look picks.</summary>
    public int[] At=[],Joint=[],Pick=[];
    /// <summary>Way along the body, way from the middle line, that way as a part of the thickness, depth inside the edge, and the slope of the skin.</summary>
    public float[] S=[],Off=[],Q=[],R=[],Edge=[],Nx=[],Ny=[],Z=[],Grain=[];
    /// <summary>Room for what a look works out itself.</summary>
    public float[] A=[],B=[],C=[];
    /// <summary>The direction of the joint, up and down.</summary>
    public float[] Steep=[];
    V[] broad=new V[256];
    // What the joints of one row of pixels know.
    readonly ulong[] middle=new ulong[Wide+16],turn=new ulong[Wide+16],girth=new ulong[Wide+16];
    readonly float[] near=new float[Wide*High+64];
    readonly int[] owner=new int[Wide*High+64],low=new int[High],top=new int[High];
    static readonly Vector<int> steps=Vector.ConvertToInt32(Wave.Steps);

    public BodyTrace()=>Array.Fill(near,1e9f);

    /// <summary>Find the nearest joint for every pixel that the body covers.</summary>
    /// <param name="thick">Half of the thickness, from the distance to the end of the line.</param>
    /// <param name="side">1, or -1 to swap the two sides.</param>
    /// <param name="back">S counts from the end of the line instead of from its start.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Trace(IReadOnlyList<V> line,Func<float,float> thick,int side=1,bool back=false)
    {
        int n=Joints=line.Count;Count=0;
        if(n>Run.Length){int more=n*2;Run=new float[more];Size=new float[more];Line=new V[more];Way=new V[more];broad=new V[more];}
        for(int i=0;i<n;i++)Line[i]=line[i];
        for(int i=0;i<n;i++){
            Run[i]=i==0?0:Run[i-1]+V.Distance(Line[i],Line[i-1]);
            var d=Line[Math.Min(n-1,i+1)]-Line[Math.Max(0,i-1)];
            Way[i]=d.LengthSquared()>.0001f?V.Normalize(d):V.UnitX;
        }
        for(int i=0;i<n;i++)Size[i]=thick(Run[n-1]-Run[i]);
        int first=High,last=-1,lanes=Vector<float>.Count;
        Array.Fill(low,Wide);Array.Fill(top,-1);
        ref float nearest=ref MemoryMarshal.GetArrayDataReference(near);
        ref int owners=ref MemoryMarshal.GetArrayDataReference(owner);
        for(int i=0;i<n;i++){
            float r=Size[i],cx=Line[i].X-View.Left,cy=Line[i].Y-View.Top;
            int x0=Math.Max(0,(int)(cx-r)),x1=Math.Min(Wide-1,(int)(cx+r+1)),y0=Math.Max(0,(int)(cy-r)),y1=Math.Min(High-1,(int)(cy+r+1));
            if(x0>x1||y0>y1)continue;
            float per=1/(r*r);
            // A thinner joint cannot win a pixel that lies nearer to the one before it. Most of the time that is half of the circle.
            // The spare part is much more than these sums can be wrong.
            var step=i>0?Line[i]-Line[i-1]:default;
            bool half0=i>0 && r<=Size[i-1];
            float behind=-(step.LengthSquared()+.05f)/2;
            var name=new Vector<int>(i);
            for(int y=y0;y<=y1;y++){
                float dy=(y-cy)*(y-cy),half=r*r-dy;
                if(half<=0)continue;
                half=MathF.Sqrt(half);
                int from=Math.Max(x0,(int)MathF.Ceiling(cx-half)),to=Math.Min(x1,(int)MathF.Ceiling(cx+half)-1);
                if(half0){
                    float bound=behind-(y-cy)*step.Y;
                    if(step.X>.01f)from=Math.Max(from,(int)MathF.Floor(cx+Math.Max(-9999,bound/step.X)));
                    else if(step.X<-.01f)to=Math.Min(to,(int)MathF.Ceiling(cx+Math.Min(9999,bound/step.X)));
                }
                if(from>to)continue;
                first=Math.Min(first,y);last=Math.Max(last,y);
                low[y]=Math.Min(low[y],from);top[y]=Math.Max(top[y],to);
                // The last group may reach past the circle. Its spare lanes stay as they are.
                var end=new Vector<int>(to);
                for(int x=from;x<=to;x+=lanes){
                    nuint at=(nuint)(y*Wide+x);
                    var xs=steps+new Vector<int>(x);
                    var gap=Vector.ConvertToSingle(xs)-new Vector<float>(cx);
                    var far=(gap*gap+new Vector<float>(dy))*per;
                    var old=Vector.LoadUnsafe(ref nearest,at);
                    var closer=Vector.LessThan(far,old)&Vector.LessThanOrEqual(xs,end);
                    Vector.ConditionalSelect(closer,far,old).StoreUnsafe(ref nearest,at);
                    Vector.ConditionalSelect(closer,name,Vector.LoadUnsafe(ref owners,at)).StoreUnsafe(ref owners,at);
                }
            }
        }
        int room=0;
        for(int y=first;y<=last;y++)room+=Math.Max(0,top[y]-low[y]+1);
        if(room+16>At.Length)Grow(room+room/2+64);
        float total=Run[n-1];int count=0;
        if(back)for(int i=0;i<n;i++)Run[i]=total-Run[i];
        for(int i=0;i<n;i++)broad[i]=new(Size[i],Run[i]);
        ref int places=ref MemoryMarshal.GetArrayDataReference(At);
        ref int joints=ref MemoryMarshal.GetArrayDataReference(Joint);
        // Two numbers of a joint travel as one, and the vectors take them apart again.
        ref var lines=ref Unsafe.As<V,ulong>(ref MemoryMarshal.GetArrayDataReference(Line));
        ref var ways=ref Unsafe.As<V,ulong>(ref MemoryMarshal.GetArrayDataReference(Way));
        ref var girths=ref Unsafe.As<V,ulong>(ref MemoryMarshal.GetArrayDataReference(broad));
        ref ulong middles=ref MemoryMarshal.GetArrayDataReference(middle);
        ref ulong turns=ref MemoryMarshal.GetArrayDataReference(turn);
        ref ulong wides=ref MemoryMarshal.GetArrayDataReference(girth);
        var way=new Vector<float>(side);
        for(int y=first;y<=last;y++){
            // First which pixels of the row. There is room for all of them.
            int from=low[y],width=top[y]-from+1,row=y*Wide+from,begun=count;
            if(width<=0)continue;
            for(int x=0;x<width;x++){
                Unsafe.Add(ref places,count)=row+x;
                Unsafe.Add(ref joints,count)=Unsafe.Add(ref owners,row+x);
                count+=Unsafe.Add(ref nearest,row+x)<=1?1:0;
            }
            near.AsSpan(row,width).Fill(1e9f);
            // Then what their joints know.
            for(int k=begun;k<count;k++){
                int i=Unsafe.Add(ref joints,k);
                Unsafe.Add(ref middles,k-begun)=Unsafe.Add(ref lines,i);
                Unsafe.Add(ref turns,k-begun)=Unsafe.Add(ref ways,i);
                Unsafe.Add(ref wides,k-begun)=Unsafe.Add(ref girths,i);
            }
            var level=new Vector<float>(y+View.Top);
            Vector<int> edge=new(y*Wide),odd=new((y&1)*3),mask=new(3),view=new(View.Left);
            for(int k=begun;k<count;k+=lanes){
                Split(ref middles,k-begun,out var lx,out var ly);Split(ref turns,k-begun,out var u,out var v);Split(ref wides,k-begun,out var r,out var s);
                var column=Vector.LoadUnsafe(ref places,(nuint)k)-edge;
                Vector<float> x=Vector.ConvertToSingle(column+view)-lx,y0=level-ly;
                var along=x*u+y0*v;
                var off=(x*-v+y0*u)*way;
                var q=off/r;
                (back?s-along:s+along).StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(S),(nuint)k);
                off.StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Off),(nuint)k);q.StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Q),(nuint)k);r.StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(R),(nuint)k);v.StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Steep),(nuint)k);
                (r-Vector.SquareRoot(x*x+y0*y0)).StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Edge),(nuint)k);
                (-v*q*way).StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Nx),(nuint)k);(u*q*way).StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Ny),(nuint)k);
                Vector.SquareRoot(Vector.Max(Vector<float>.Zero,Vector<float>.One-q*q)).StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Z),(nuint)k);
                (Vector.ConvertToSingle((column&Vector<int>.One)*2+odd&mask)*.25f).StoreUnsafe(ref MemoryMarshal.GetArrayDataReference(Grain),(nuint)k);
            }
        }
        Count=count;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void Split(ref ulong pairs,int k,out Vector<float> x,out Vector<float> y)
    {
        Vector<ulong> a=Vector.LoadUnsafe(ref pairs,(nuint)k),b=Vector.LoadUnsafe(ref pairs,(nuint)(k+Vector<ulong>.Count));
        x=Vector.AsVectorSingle(Vector.Narrow(a,b));y=Vector.AsVectorSingle(Vector.Narrow(a>>>32,b>>>32));
    }
    void Grow(int size)
    {
        At=new int[size];Joint=new int[size];Pick=new int[size];
        S=new float[size];Off=new float[size];Q=new float[size];R=new float[size];Edge=new float[size];
        Nx=new float[size];Ny=new float[size];Z=new float[size];Grain=new float[size];
        A=new float[size];B=new float[size];C=new float[size];
        Steep=new float[size];
    }
    /// <summary>What is left after whole steps, the same as s%step for numbers from 0 up.</summary>
    public static Vector<float> Rest(Vector<float> s,float step)
    {
        var rest=s-Vector.ConvertToSingle(Vector.ConvertToInt32(s/step))*step;
        // The division may have rounded up to the next whole number.
        return Vector.ConditionalSelect(Vector.LessThan(rest,Vector<float>.Zero),rest+new Vector<float>(step),rest);
    }
    /// <summary>The first pixel on this row of the stage or below it.</summary>
    public int From(int row)
    {
        int at=(row-View.Top)*Wide,low=0,high=Count;
        while(low<high){int mid=(low+high)/2;if(At[mid]<at)low=mid+1;else high=mid;}
        return low;
    }
    /// <summary>How much light falls on each pixel, from the slope of the skin. It goes to A.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Light(float x,float y,float z)
    {
        for(int k=0;k<Count;k+=Vector<float>.Count)
            (new Vector<float>(Nx,k)*x+new Vector<float>(Ny,k)*y+new Vector<float>(Z,k)*z).CopyTo(A,k);
    }
}
