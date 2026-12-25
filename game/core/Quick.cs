using System;
using System.Runtime.CompilerServices;

// The engine's own math library comes without optimization, so each small sum there is a slow call.
// These types do exactly the same sums, and the compiler can build them into the loops that use them.

/// <summary>The engine's math under its own name. A file that asks for Mathf gets this one.</summary>
static class Mathf
{
    const MethodImplOptions Fast=MethodImplOptions.AggressiveInlining;
    public const float Pi=Godot.Mathf.Pi,Tau=Godot.Mathf.Tau;
    [MethodImpl(Fast)] public static float Sin(float v)=>MathF.Sin(v);
    [MethodImpl(Fast)] public static float Cos(float v)=>MathF.Cos(v);
    [MethodImpl(Fast)] public static float Sqrt(float v)=>MathF.Sqrt(v);
    [MethodImpl(Fast)] public static float DegToRad(float v)=>v*0.0174532925199432957692369077f;
    [MethodImpl(Fast)] public static int RoundToInt(float v)=>(int)MathF.Round(v);
    [MethodImpl(Fast)] public static int RoundToInt(double v)=>(int)Math.Round(v);
    [MethodImpl(Fast)] public static int CeilToInt(float v)=>(int)MathF.Ceiling(v);
    [MethodImpl(Fast)] public static int CeilToInt(double v)=>(int)Math.Ceiling(v);
    [MethodImpl(Fast)] public static int FloorToInt(float v)=>(int)MathF.Floor(v);
    [MethodImpl(Fast)] public static int FloorToInt(double v)=>(int)Math.Floor(v);
    [MethodImpl(Fast)] public static float Min(float a,float b)=>Math.Min(a,b);
    [MethodImpl(Fast)] public static int Min(int a,int b)=>Math.Min(a,b);
    [MethodImpl(Fast)] public static float Max(float a,float b)=>Math.Max(a,b);
    [MethodImpl(Fast)] public static int Max(int a,int b)=>Math.Max(a,b);
    [MethodImpl(Fast)] public static float Clamp(float v,float low,float high)=>Math.Clamp(v,low,high);
    [MethodImpl(Fast)] public static int Clamp(int v,int low,int high)=>Math.Clamp(v,low,high);
    [MethodImpl(Fast)] public static float Lerp(float from,float to,float part)=>from+(to-from)*part;
    [MethodImpl(Fast)] public static double Lerp(double from,double to,double part)=>from+(to-from)*part;
    public static float MoveToward(float from,float to,float step)=>Math.Abs(to-from)<=step?to:from+Math.Sign(to-from)*step;
    [MethodImpl(Fast)]
    public static int PosMod(int a,int b)
    {
        int c=a%b;
        return c<0 && b>0 || c>0 && b<0?c+b:c;
    }
    [MethodImpl(Fast)]
    public static float PosMod(float a,float b)
    {
        float c=a%b;
        return c<0 && b>0 || c>0 && b<0?c+b:c;
    }
    [MethodImpl(Fast)]
    public static float SmoothStep(float from,float to,float v)
    {
        // Two ends that lie almost on each other are one.
        const float hair=1e-06f;
        if(from==to || Math.Abs(from-to)<Math.Max(hair,hair*Math.Abs(from)))return from;
        float x=Math.Clamp((v-from)/(to-from),0,1);
        return x*x*(3-2*x);
    }
    public static float LinearToDb(float v)=>Godot.Mathf.LinearToDb(v);
}

/// <summary>The engine's Vector2. Files with many small sums call this one Vector2.</summary>
struct Point2(float x,float y)
{
    const MethodImplOptions Fast=MethodImplOptions.AggressiveInlining;
    public float X=x,Y=y;
    public static Point2 Zero=>default;
    public static Point2 Up=>new(0,-1);
    public static Point2 Down=>new(0,1);
    public static Point2 Right=>new(1,0);
    [MethodImpl(Fast)] public static implicit operator Point2(Godot.Vector2 v)=>new(v.X,v.Y);
    [MethodImpl(Fast)] public static implicit operator Godot.Vector2(Point2 v)=>new(v.X,v.Y);
    [MethodImpl(Fast)] public static implicit operator Point2(Godot.Vector2I v)=>new(v.X,v.Y);
    [MethodImpl(Fast)] public static Point2 operator +(Point2 a,Point2 b)=>new(a.X+b.X,a.Y+b.Y);
    [MethodImpl(Fast)] public static Point2 operator -(Point2 a,Point2 b)=>new(a.X-b.X,a.Y-b.Y);
    [MethodImpl(Fast)] public static Point2 operator -(Point2 a)=>new(-a.X,-a.Y);
    [MethodImpl(Fast)] public static Point2 operator *(Point2 a,float s)=>new(a.X*s,a.Y*s);
    [MethodImpl(Fast)] public static Point2 operator *(float s,Point2 a)=>new(a.X*s,a.Y*s);
    [MethodImpl(Fast)] public static Point2 operator /(Point2 a,float s)=>new(a.X/s,a.Y/s);
    [MethodImpl(Fast)] public readonly float Dot(Point2 to)=>X*to.X+Y*to.Y;
    [MethodImpl(Fast)] public readonly float Cross(Point2 to)=>X*to.Y-Y*to.X;
    [MethodImpl(Fast)] public readonly float LengthSquared()=>X*X+Y*Y;
    [MethodImpl(Fast)] public readonly float Length()=>MathF.Sqrt(X*X+Y*Y);
    [MethodImpl(Fast)] public readonly float DistanceSquaredTo(Point2 to)=>(X-to.X)*(X-to.X)+(Y-to.Y)*(Y-to.Y);
    [MethodImpl(Fast)] public readonly float DistanceTo(Point2 to)=>MathF.Sqrt(DistanceSquaredTo(to));
    [MethodImpl(Fast)] public readonly Point2 Lerp(Point2 to,float part)=>new(X+(to.X-X)*part,Y+(to.Y-Y)*part);
    [MethodImpl(Fast)]
    public readonly Point2 Normalized()
    {
        float square=LengthSquared();
        return square==0?default:this/MathF.Sqrt(square);
    }
    public readonly Point2 Rotated(float angle)
    {
        var (sin,cos)=MathF.SinCos(angle);
        return new(X*cos-Y*sin,X*sin+Y*cos);
    }
}

/// <summary>The engine's Vector3. Files with many small sums call this one Vector3.</summary>
struct Point3(float x,float y,float z):System.IEquatable<Point3>
{
    const MethodImplOptions Fast=MethodImplOptions.AggressiveInlining;
    public float X=x,Y=y,Z=z;
    public static Point3 Zero=>default;
    public readonly bool Equals(Point3 to)=>X.Equals(to.X)&&Y.Equals(to.Y)&&Z.Equals(to.Z);
    public override readonly bool Equals(object to)=>to is Point3 other&&Equals(other);
    public override readonly int GetHashCode()=>System.HashCode.Combine(X,Y,Z);
    [MethodImpl(Fast)] public static Point3 operator +(Point3 a,Point3 b)=>new(a.X+b.X,a.Y+b.Y,a.Z+b.Z);
    [MethodImpl(Fast)] public static Point3 operator -(Point3 a,Point3 b)=>new(a.X-b.X,a.Y-b.Y,a.Z-b.Z);
    [MethodImpl(Fast)] public static Point3 operator -(Point3 a)=>new(-a.X,-a.Y,-a.Z);
    [MethodImpl(Fast)] public static Point3 operator *(Point3 a,float s)=>new(a.X*s,a.Y*s,a.Z*s);
    [MethodImpl(Fast)] public static Point3 operator *(float s,Point3 a)=>new(a.X*s,a.Y*s,a.Z*s);
    [MethodImpl(Fast)] public static Point3 operator /(Point3 a,float s)=>new(a.X/s,a.Y/s,a.Z/s);
    [MethodImpl(Fast)] public readonly float LengthSquared()=>X*X+Y*Y+Z*Z;
    [MethodImpl(Fast)] public readonly float Length()=>MathF.Sqrt(X*X+Y*Y+Z*Z);
    [MethodImpl(Fast)] public readonly float DistanceTo(Point3 to)=>(to-this).Length();
    [MethodImpl(Fast)] public readonly Point3 Lerp(Point3 to,float part)=>new(X+(to.X-X)*part,Y+(to.Y-Y)*part,Z+(to.Z-Z)*part);
    [MethodImpl(Fast)]
    public readonly Point3 Normalized()
    {
        float square=LengthSquared();
        return square==0?default:this/MathF.Sqrt(square);
    }
}
