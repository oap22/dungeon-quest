using Godot;

public partial class Street
{
    Label speaker, speech;
    static readonly string[] Heart =
    {
        "  ###   ###  ",
        " #hhh# #rrr# ",
        "#hwwhh#rrrrd#",
        "#hwhhrrrrrrd#",
        "#hhrrrrrrrdd#",
        "#rrrrrrrrddd#",
        " #rrrrrrddd# ",
        "  #rrrrddd#  ",
        "   #rrddd#   ",
        "    #ddd#    ",
        "     #d#     ",
        "      #      "
    };

    void DrawHud()
    {
        // The practice town keeps its small stage. Frame it so nothing is left over at the sides.
        foreach (var edge in new Rect2I[] { new(View.Left, View.Top, View.Width, -View.Top), new(View.Left, 270, View.Width, View.Bottom - 270),
            new(View.Left, 0, -View.Left, 270), new(480, 0, View.Right - 480, 270) })
            frame.FillRect(edge, Canvas.Ink("0d1024"));
        bool talking = !paused && run.SpeakerName.Length > 0;
        status.Visible = help.Visible = !paused && !talking;
        speaker.Visible = speech.Visible = talking;
        if (paused) return;
        for (int i = 0; i < StreetRun.StartHearts; i++)
            for (int y = 0; y < Heart.Length; y++)
                for (int x = 0; x < Heart[y].Length; x++)
                {
                    char mark = Heart[y][x];
                    if (mark == ' ') continue;
                    // Drain the eleven interior columns from right to left.
                    bool empty = x - .5f >= (run.Hearts - i) * 11;
                    string color = mark == '#' ? "201321" : empty ? "473848" : mark switch
                    {
                        'w' => "fff2cd",
                        'h' => "ff8e77",
                        'r' => "e63a45",
                        _ => "92203c"
                    };
                    frame.SetPixel(9 + i * 17 + x, 8 + y, Color.FromHtml(color));
                }
        if (!talking) return;

        // At the southern map boundary there's no more room to pan.
        int top = run.Feet.Y - cameraY > 222 ? 155 : 224;
        void Band(int x, int y, int w, int h, string color) =>
            frame.FillRect(new Rect2I(x, top + y, w, h), Color.FromHtml(color));
        Band(69, 0, 342, 42, "171221");
        Band(71, 2, 338, 38, "915334");
        Band(72, 2, 336, 1, "dfaa63");
        Band(73, 4, 334, 34, "37222a");
        Band(74, 5, 332, 32, "241c27");
        foreach (int x in new[] { 76, 401 })
        {
            Band(x, 8, 3, 25, "704033");
            Band(x, 7, 3, 3, "ffc876");
            Band(x, 31, 3, 3, "c28848");
        }
        speaker.Position = new Vector2(86, top + 4);
        speech.Position = new Vector2(86, top + 18);
        speaker.Text = run.SpeakerName;
        speech.Text = run.Speech;
    }
}
