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
