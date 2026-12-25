using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

/// <summary>A small picture in plain memory. The traveller is dressed here pixel by pixel, and only the finished pose goes back to the engine.</summary>
sealed class Figure
{
    public readonly int Width, Height;
    readonly uint[] pixels;
    public Figure(int width, int height) { Width = width; Height = height; pixels = new uint[width * height]; }

    static readonly float[] Part = Array.ConvertAll(new int[256], _ => 0f);
    static Figure() { for (int i = 0; i < 256; i++) Part[i] = (float)(i / 255.0); }
    static uint Byte(float v) => (uint)Math.Clamp(v * 255.0, 0, 255);

    /// <summary>Outside the picture there is nothing.</summary>
    public Color GetPixel(int x, int y)
    {
        if ((uint)x >= Width || (uint)y >= Height) return Colors.Transparent;
        uint c = pixels[y * Width + x];
        return c == 0 ? default : new Color(Part[c & 255], Part[c >> 8 & 255], Part[c >> 16 & 255], Part[c >> 24]);
    }
    public void SetPixel(int x, int y, Color c)
    {
        if ((uint)x < Width && (uint)y < Height) pixels[y * Width + x] = c.A == 0 ? 0 : Byte(c.R) | Byte(c.G) << 8 | Byte(c.B) << 16 | Byte(c.A) << 24;
    }
    public bool Solid(int x, int y) => (uint)x < Width && (uint)y < Height && pixels[y * Width + x] >> 24 != 0;
    /// <summary>The eight neighbours and the place itself that hold colour.</summary>
    public int Crowd(int x, int y)
    {
        int near = 0;
        for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (Solid(x + a, y + b)) near++;
        return near;
    }
    public void Clear() => Array.Clear(pixels);
    public Figure Copy()
    {
        var copy = new Figure(Width, Height);
        pixels.CopyTo(copy.pixels, 0);
        return copy;
    }
    /// <summary>Lay one row of another picture here, empty pixels too.</summary>
    public void Row(Figure from, int fromX, int fromY, int count, int x, int y)
    {
        if ((uint)y >= Height || (uint)fromY >= from.Height) return;
        int cut = Math.Max(0, -x);
        count = Math.Min(count, Width - x) - cut;
        if (count > 0) Array.Copy(from.pixels, fromY * from.Width + fromX + cut, pixels, y * Width + x + cut, count);
    }
    public void Block(Figure from, int fromX, int fromY, int wide, int high, int x, int y)
    {
        for (int j = 0; j < high; j++) Row(from, fromX, fromY + j, wide, x, y + j);
    }
    /// <summary>Lay the whole figure over this one. The traveller has no half clear pixels.</summary>
    public void Over(Figure top, int x, int y)
    {
        for (int j = 0; j < top.Height; j++) for (int i = 0; i < top.Width; i++)
                if (top.pixels[j * top.Width + i] is var c and not 0) pixels[(y + j) * Width + x + i] = c;
    }
    byte[] bytes;
    public void Show(Image image)
    {
        bytes ??= new byte[pixels.Length * 4];
        Buffer.BlockCopy(pixels, 0, bytes, 0, bytes.Length);
        image.SetData(Width, Height, false, Image.Format.Rgba8, bytes);
    }

    // The drawn strips never change, so each is read from the engine once.
    static readonly ConditionalWeakTable<Image, Figure> read = new();
    public static Figure Of(Image image)
    {
        if (read.TryGetValue(image, out var figure)) return figure;
        figure = new Figure(image.GetWidth(), image.GetHeight());
        MemoryMarshal.Cast<byte, uint>(image.GetData()).CopyTo(figure.pixels);
        read.Add(image, figure);
        return figure;
    }
}
