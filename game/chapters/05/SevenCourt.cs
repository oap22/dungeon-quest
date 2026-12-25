using Godot;

internal partial class Stonework
{
    internal static Image SevenCourt(Visit visit)
    {
        var s=new Stonework(new(820,520),917,visit.Progress.Blessed){place="keep",street=true};
        s.Roads(visit.Current,"keep");
        s.Palace();
        return s.Sunrise();
    }

    void Palace()
    {
        const int stone=0x6d6282;
        int glass=dawn?0xffc878:0x7d62a8;
        foreach(var (x,w,foot) in new[]{(0,272,192),(280,74,160),(466,74,160),(548,272,192)}){
            c.CastBlock(x,foot,w,6,22,.3f);
            Rect(x,0,w,foot,Ink);Wall(x,0,w,foot,stone,13);
            Ledge(x,2,w,Tone(stone,18));Ledge(x,foot-22,w,Tone(stone,12));Shade(x,foot-7,w,7,.35);
        }
        foreach(int x in new[]{46,136,226,594,684,774})Lancet(x,158,138,27,glass);
        foreach(int x in new[]{1,91,181,271,549,639,729,819})Column(x,197,196,11,0x857a96);
        foreach(int x in new[]{312,508}){Wall(x-26,6,52,120,Tone(stone,-8),13);Lancet(x,122,104,17,glass);}
        foreach(int x in new[]{342,478}){Column(x,166,164,11,0x857a96);Banner(x,26,96,0x8c2a48,9);}
        // The seven face the causeway from two terraces.
        for(int j=0;j<7;j++){
            int x=j<3?46+j*90:j==3?312:j==4?508:594+(j-5)*90;
            Statue(x,x is >280 and <540?166:200,true,Relics[j]);
        }
        Candles(774,198);
        // Stairs up to the gate of the last keep
        for(int i=0;i<13;i++){
            int y=i*12;
            Rect(363,y,94,8,Tone(stone,22-i));Rect(363,y,94,1,Tone(stone,58));Rect(363,y+8,94,4,Tone(stone,-34));
            Rect(382,y,56,8,Tone(0x82304a,8-i%2*3));Rect(382,y,56,1,Tone(0x82304a,36));Rect(382,y+8,56,4,Tone(0x82304a,-34));
            Rect(384,y,2,12,Brass);Rect(434,y,2,12,Brass);
        }
        for(int k=0;k<6;k++)Shade(363+k*3,0,3,156-k*9,.3-k*.04);
        // Two rows of great columns run south into the dark.
        foreach(int foot in new[]{400,502})foreach(int x in new[]{22,112,202,618,708,798}){
            Column(x,foot,foot==400?74:78,14,0x857a96);
            if(foot==400)Banner(x,338,42,0x8c2a48,8);
        }
        foreach(int foot in new[]{420,508})foreach(int x in new[]{312,508})Candles(x,foot);
        foreach(int x in new[]{67,157,663,753}){Candles(x,408);Candles(x,510);}
        // East and south, the hall is closed by a royal screen.
        Rect(730,216,90,82,Ink);Wall(730,216,90,82,stone,13);Lancet(775,284,62,20,glass);Ledge(730,290,90,Tone(stone,14));
        Rect(364,462,92,58,Ink);Wall(364,462,92,58,stone,13);Wheel(410,492,22,7,glass);Ledge(362,456,96,Tone(stone,20));
        for(int i=0;i<7;i++){
            double a=i*System.Math.Tau/7;
            int x=410+(int)(101*System.Math.Sin(a)),y=262+(int)(58*System.Math.Cos(a));
            Disc(x,y+1,10,6,Ink);Disc(x,y,9,5,Brass);Disc(x-1,y-1,8,4,Tone(Brass,40));Disc(x,y,6,3,Tone(Relics[i],-56));Rect(x-2,y-1,3,1,Relics[i]);
        }
        foreach(int x in new[]{36,126,216,588,678})Shaft(x-14,218,40,72,dawn?0xffc878:0xa78ce0,dawn?.22:.16);
    }
    void Candles(int x,int y)
    {
        c.CastBlock(x-5,y,10,4,20,.32f);
        Disc(x,y-1,7,3,Ink);Disc(x,y-2,6,2,Brass);Rect(x-2,y-34,4,32,Ink);Rect(x-1,y-34,1,31,Gold);Rect(x,y-34,1,31,Brass);
        Rect(x-13,y-36,27,4,Ink);Rect(x-12,y-35,25,2,Brass);Rect(x-12,y-35,12,1,Gold);
        // A short stem carries the middle candle over the bar.
        Rect(x-2,y-41,4,6,Ink);Rect(x-1,y-41,1,6,Gold);Rect(x,y-41,1,6,Brass);
        Rect(x-4,y-42,9,4,Ink);Rect(x-3,y-41,7,2,Brass);Rect(x-3,y-41,3,1,Gold);
        for(int d=-1;d<=1;d++){
            int b=y-36-(d==0?5:0);
            Rect(x+d*10-2,b-9,5,10,Ink);Rect(x+d*10-1,b-8,3,8,0xeadcb8);Rect(x+d*10+1,b-8,1,8,0xb79c84);
            Stirs(Stir.Candle,x+d*10,b-9);
            Rect(x+d*10-1,b-13,3,4,0xf9a549);Rect(x+d*10,b-15,1,5,0xfff0ab);
        }
        Glow(x,y-40,46,34,0xffa548,.75);Glow(x+4,y+2,52,22,0xff9c40,.6);
    }
}
