using Godot;

/// <summary>Authored hand paths in the original 48x54 body cell. Angles run clockwise from east.</summary>
readonly record struct SwordPose(Vector2 Fist, float Angle, Vector2 Guard, Vector2 Shift, float Turn)
{
    // The first and final samples blend into the live idle or running grip.
    // Each row has a windup, extension, contact, follow-through and return.
    readonly record struct Key(int X, int Y, int Degrees, int ShieldX, int ShieldY, int LeanX, int Drop);
    static readonly int[] times = { 0, 5, 8, 11, 14, 20, 23 };
    static readonly Key[][] Keys ={
        // East
        new Key[]{new(14,18,-132,34,22,-3,2),new(30,16,-58,32,25,0,1),new(38,21,-5,25,26,4,2),new(32,31,53,21,24,3,3),new(31,27,22,29,25,1,1)},
        // Southeast
        new Key[]{new(12,20,190,33,22,-3,2),new(14,27,125,34,21,-1,1),new(31,30,45,33,19,3,3),new(37,23,-9,27,18,3,2),new(25,28,30,32,23,1,1)},
        // South
        new Key[]{new(12,17,218,29,24,-2,1),new(10,24,162,35,21,-2,2),new(22,32,94,36,18,0,3),new(35,26,27,32,17,3,3),new(24,29,75,34,22,1,1)},
        // Southwest
        new Key[]{new(16,15,242,28,26,2,1),new(11,21,189,33,23,0,1),new(13,30,139,32,21,-3,3),new(23,32,72,30,17,-3,3),new(17,28,111,28,23,-1,1)},
        // West
        new Key[]{new(34,18,308,13,22,3,2),new(19,13,242,16,25,0,1),new(10,21,185,23,26,-4,2),new(16,31,127,28,23,-3,3),new(17,27,158,19,24,-1,1)},
        // Northwest
        new Key[]{new(33,17,340,14,22,3,2),new(27,13,291,14,24,1,1),new(14,16,225,20,27,-4,1),new(11,24,164,24,26,-3,3),new(15,24,196,17,26,-1,1)},
        // North
        new Key[]{new(36,21,362,17,20,2,2),new(36,16,321,13,21,2,1),new(26,14,272,12,25,0,0),new(13,19,201,18,26,-3,2),new(21,18,245,15,22,-1,1)},
        // Northeast
        new Key[]{new(35,27,39,20,18,-3,2),new(39,22,0,16,20,-1,1),new(35,16,-45,14,24,4,1),new(25,14,-105,21,26,3,2),new(31,19,-76,18,23,1,1)}
    };

    public static SwordPose Sample(int direction, float progress, Vector2 fist, Vector2 shield, float angle)
    {
        var keys = Keys[direction];
        SwordPose At(int i)
        {
            if (i is 0 or 6) return new(fist, angle, shield, Vector2.Zero, 0);
            var k = keys[i - 1];
            float turn = i switch { 1 => 1, 2 => .6f, 3 => 0, 4 => -1, _ => -.4f };
            if (direction == 0) turn = -turn;
            return new(new(k.X, k.Y), Mathf.DegToRad(k.Degrees), new(k.ShieldX, k.ShieldY), new(k.LeanX, k.Drop), turn);
        }
        float frame = progress * 23;
        int i = frame switch { < 5 => 0, < 8 => 1, < 11 => 2, < 14 => 3, < 20 => 4, _ => 5 };

        float f = Mathf.SmoothStep(times[i], times[i + 1], frame);
        if (i == 4) f = Mathf.SmoothStep(17, 20, frame);
        var a = At(i); var b = At(i + 1);
        return new(a.Fist.Lerp(b.Fist, f), Mathf.LerpAngle(a.Angle, b.Angle, f),
            a.Guard.Lerp(b.Guard, f), a.Shift.Lerp(b.Shift, f), Mathf.Lerp(a.Turn, b.Turn, f));
    }
}
