// Coordinates along the haft and across it. The eye sits at column 4.
// The beard curves back under the toe, leaving air between steel and haft.
static class AxeHead
{
    static readonly string[] Rows =
    {
        "   ###     ##",
        "  #aga#  ##w#",
        "#######wwwws#",
        "#sshgahhhsmsw#",
        "#mmdgdmmmsmsw#",
        "#dddadmmdmmsw#",
        "#######ddmmsw#",
        "       #dmmsw#",
        "       #dmsw#",
        "      #dmsw#",
        "     #dmww#",
        "    #sw###",
        "    ###"
    };

    // Foreshortened rear view. The silver bevel is the leading edge.
    static readonly string[] Crown = {
        "     ######  ",
        "  ###wwwwww##",
        " #wwwhhhsssww#",
        "#wssmmmmdd###",
        " #dmgagd##   ",
        "  #dagad#    ",
        "   #aaa#     ",
        "    #g#      "
    };
    static readonly string[] LowerEdge = {
        "     ######",
        "   ##wwwwww##",
        "  #wwiiiiihww#",
        " #whhhssssssh#",
        "#whssmmmmmmd#",
        "#wsmmddggmd#",
        "#smmd#agad#",
        "#md# #aaa#",
        "##    #g#"
    };
    public static string Southeast(int along, int cross) => Sample(LowerEdge, 18 - along, cross + 7);
    public static string Rear(int along, int cross) => Sample(Crown, 17 - along, cross + 5);
    public static string Pixel(int along, int cross)
    {
        return Sample(Rows, 18 - along, cross + 4);
    }
    static string Sample(string[] rows, int row, int col)
    {
        if ((uint)row >= rows.Length || (uint)col >= rows[row].Length) return null;
        return rows[row][col] switch
        {
            '#' => "171320",
            'd' => "303449",
            'm' => "526581",
            's' => "87a8ba",
            'i' => "cef2ff",
            'h' => "afcfda",
            'w' => "efffff",
            'a' => "985129",
            'g' => "ffd074",
            _ => null
        };
    }
}
