using System;
using System.Numerics;

/// <summary>Filter stick noise before the movement code handles turn rate and speed.</summary>
public sealed class StickFilter
{
    const float Start = .27f, Stop = .20f, AxisSlack = .085f;
    Vector2 previous;

    public Vector2 Read(Vector2 raw)
    {
        float threshold = previous == Vector2.Zero ? Start : Stop;
        if (raw.LengthSquared() < threshold * threshold) return previous = Vector2.Zero;
        static float Trim(float value) => MathF.CopySign(MathF.Max(0, MathF.Abs(value) - AxisSlack), value);
        var direction = Vector2.Normalize(new Vector2(Trim(raw.X), Trim(raw.Y)));
        // Preserve deliberate turns and immediate stops.
        if (Vector2.Dot(previous, direction) > .94f)
            direction = Vector2.Normalize(Vector2.Lerp(previous, direction, .38f));
        return previous = direction;
    }
}
