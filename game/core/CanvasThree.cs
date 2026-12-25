using System;
using System.Numerics;

public sealed partial class Canvas
{
    /// <summary>A pixel after a trip through a colour of floats and back.</summary>
    public static uint Trip(uint p)=>trips[p&255]|trips[p>>8&255]<<8|trips[p>>16&255]<<16|trips[p>>24]<<24;
    /// <summary>The weight that Tint gives to this amount.</summary>
    public static int Weight(float amount)=>(int)(Math.Clamp(amount,0,1)*256);
    /// <summary>A finished colour on its way to another one.</summary>
    public static uint Lerp(string from,string to,float part)=>Bits(Ink(from).Lerp(Ink(to),part));
    /// <summary>Blend finished pixels, each with its own weight from 0 to 256.</summary>
    public static Vector<uint> Mix(Vector<uint> a,Vector<uint> b,Vector<uint> w)
    {
        Vector<uint> odd=new(0xff00ff),even=new(0xff00),v=new Vector<uint>(256)-w;
        return ((a&odd)*v+(b&odd)*w>>>8&odd)|((a&even)*v+(b&even)*w>>>8&even)|a&new Vector<uint>(0xff000000);
    }
}
