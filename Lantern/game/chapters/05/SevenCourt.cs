using Godot;

internal partial class Stonework
{
    internal static Image SevenCourt(Visit visit)
    {
        var s=new Stonework(820,520,917,visit.Progress.Blessed);
        s.Roads(visit.Current,"keep");
        s.Palace();
        return s.Bake();
    }

    void Palace()
    {
        // The seven facing the broken causeway stand on two different terraces.
        Blocks(0,0,350,152,0x383042,13);
        Blocks(468,0,352,152,0x383042,13);
        for(int j=0;j<7;j++){
            int x=j<4?91+j*69:527+(j-4)*85;
            int y=x<280 || x>540?194:164;
            Lancet(x,y-68,92,29,dawn?0xde995c:0x604877);
            Pillar(x-33,0,y-34,9);
            Effigy(x,y,true);
            int tint=new[]{0xe0ac54,0x71ba89,0xe67244,0x4faedb,0xffd47a,0xbde5ee,0xca9ae6}[j];
            Disc(x,y-42,4,4,Ink);Disc(x,y-42,2,3,tint);Glow(x,y-42,29,tint);
        }
        foreach(int x in new[]{332,488}){
            Pillar(x,0,170,24);Banner(x,47,113,0x692138);Wheel(x,39,22,7,0x854454);
            Lamp(x,170);
        }
        for(int y=0;y<169;y+=11){
            Rect(364,y,93,3,Joint);Rect(365,y,91,1,Silver);
        }
        for(int i=0;i<2;i++){
            int x=i==0?123:582;
            Roof(x,339,138,150,65,0x352941);
            Wheel(x+69,421,32,7,0x9e6046);
        }
        for(int i=0;i<7;i++){
            int x=410+(int)(101*System.Math.Sin(i*System.Math.Tau/7));
            int y=260+(int)(56*System.Math.Cos(i*System.Math.Tau/7));
            Disc(x,y,10,5,Joint);Disc(x,y,8,4,Brass);Disc(x,y,6,3,Slate);
        }
    }
}
