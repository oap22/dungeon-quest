using Godot;
using System;

/// <summary>Leather fingers wrap over the shaft. Place the thumb toward the blade.</summary>
static class GripArt
{
    static readonly string[] Horizontal = {
        "  ###  ",
        " #hhl# ",
        "#hlmll#",
        "#lhmlm#",
        "#mmlmd#",
        " #ddd# ",
        "  ###  "
    };
    static readonly string[] Vertical = {
        "       ",
        " #hlm# ",
        "#lmmhl#",
        "#hlmlm#",
        "#mdmm# ",
        " #dd#  ",
        "       "
    };
    static readonly string[] Diagonal = {
        "   ##  ",
        "  #hl# ",
        " #lmml#",
        "#hlmlm#",
        " #lmm# ",
        "  #d#  ",
        "   #   "
    };

    // Keep the light on the upper knuckles when the blade dips.
    static readonly string[] DiagonalDown = {
        "   #   ",
        "  #h#  ",
        " #lhl# ",
        "#hlmlm#",
        " #mlmd#",
        "  #md# ",
        "   ##  "
    };

    public static void Paint(Vector2I grip, Vector2 axis, Action<int, int, string> dot)
    {
        var pixels = Math.Abs(axis.Y) < .38f ? Horizontal : Math.Abs(axis.X) < .38f ? Vertical : axis.Y > 0 ? DiagonalDown : Diagonal;
        int dx = axis.X > 0 ? -1 : 1;

        for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++)
            {
                char mark = pixels[y][x];
                if (mark == ' ') continue;
                int u = pixels == Vertical ? x - 3 : (x - 3) * dx;
                int v = y - 3;
                dot(grip.X + u, grip.Y + v, mark switch
                {
                    'h' => "ffcd83",
                    'l' => "d88a4a",
                    'm' => "994628",
                    'd' => "5d2c23",
                    _ => "221622"
                });
            }
    }
}
