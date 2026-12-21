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

    public static string Pixel(int along, int cross)
    {
        int row = 18 - along, col = cross + 4;
        if ((uint)row >= Rows.Length || (uint)col >= Rows[row].Length) return null;
        return Rows[row][col] switch
        {
            '#' => "171320",
            'd' => "303449",
            'm' => "526581",
            's' => "87a8ba",
            'h' => "afcfda",
            'w' => "efffff",
            'a' => "985129",
            'g' => "ffd074",
            _ => null
        };
    }
}
