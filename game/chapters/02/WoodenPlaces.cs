using System;

// Places that the forest took or copied: the tree with a door, the lost house, and Willowbrook in wood.
internal sealed partial class RiverPaint
{
    /// <summary>A broad old trunk. The door that stands before it is drawn with the people.</summary>
    void DoorTrunk(int x,int y)
    {
        Ground(x+12,y+3,46,9,.5);
        raised=true;
        for(int j=0;j<96;j++){
            int flare=j<24?(24-j)*(24-j)/22:j>74?(j-74)/2:0,half=25+flare+(j/8)%2;
            for(int i=-half-1;i<=half+1;i++){
                bool bulge=(i*5+(int)(6*MathF.Sin(j*.09f)))%11==0;
                int c=Math.Abs(i)>half?Ink:Shade(0x6b4c3c,(i<-half/2?24:i<half/4?0:-30)+(bulge?-20:0));
                Rect(x+i,y-j,1,1,c);
            }
        }
        Oak(x,y,146,0);
        raised=false;
        Fern(x-36,y+3,12);Fern(x+38,y+3,13);Mushrooms(x+30,y+4);
    }
    /// <summary>The end of the village street: a doorstep, a gap, and the next house.</summary>
    void LostHouse()
    {
        // The next house runs off the edge of the picture.
        Slant(760,214,60,30,20);
        for(int i=0;i<10;i++)Beam(760,126+8*i,64,9,0x5c4a48);
        Masonry(758,200,66,14,0x534646,7);
        Window(778,160,26,22,true);
        Shakes(748,134,96,9,3,0x54443f);
        // The wall that used to be inside is a different color. A row of pegs is still on it.
        for(int j=0;j<62;j++)Rect(754,138+j,6,1,Shade(0xa08a70,j%8==0?-30:0));
        for(int j=0;j<3;j++)Rect(751,150+j*16,4,2,0x4a3630);
        // Bare ground in the shape of a room, a worn step and the end of a path.
        for(int j=0;j<30;j++)for(int i=0;i<44;i++){
            if(((i<3 || i>40 || j<3) && Next(3)!=0))continue;
            int c=Shade(0x5b4b3f,Noise(706+i,176+j,9)>.2f?7:-4);
            Rect(706+i,176+j,1,1,c);
        }
        for(int i=0;i<44;i+=8){Rect(706+i,174,7,3,0x6d6668);Rect(706+i,174,7,1,0x9a9290);}
        for(int j=0;j<30;j+=8)Rect(704,176+j,3,7,0x6d6668);
        Rect(713,205,24,9,Ink);Rect(714,205,22,7,0x8b817c);Rect(714,205,22,2,0xb8ada2);Disc(725,208,7,2,0x9f958c);
        Tuft(710,205,4,0x46624a);Tuft(742,196,5,0x46624a);Tuft(728,190,3,0x46624a);
    }
    /// <summary>The wall of the last stair: the forest's Willowbrook. Every house faces the room.</summary>
    void WoodenVillage()
    {
        const int foot=T+2;
        void House(int x,int wide,int seed)
        {
            int c=Shade(0xb0764a,seed*9%17-8),eave=foot-24,lean=seed%2==0?2:-2;
            Dusk(x-wide/2+4,foot-34,wide+6,34,.4);
            // The gable is one board with the roof cut into it.
            for(int j=0;j<20;j++){int half=(wide/2+5)*(j+2)/21;int a=x+lean*(20-j)/20;Rect(a-half-1,eave-19+j,half*2+2,1,Ink);Rect(a-half,eave-19+j,half*2,1,Shade(c,j%5==4?-46:-22));Rect(a-half,eave-19+j,2,1,Shade(c,34));}
            Rect(x-wide/2-1,eave,wide+2,24,Ink);
            for(int i=0;i<wide;i+=6){int t=Shade(c,Next(18)-9);Rect(x-wide/2+i,eave+1,5,23,t);Rect(x-wide/2+i,eave+1,1,23,Shade(t,26));Rect(x-wide/2+i+2,eave+4+Next(8),1,7,Shade(t,-24));}
            // Windows are dents with a line across. The door is only lines.
            foreach(int d in new[]{-1,1}){int a=x+d*wide/3;Rect(a-4,eave+5,8,8,Shade(c,-58));Rect(a-3,eave+6,6,6,0x2a1a1c);Rect(a-4,eave+8,8,1,c);Rect(a-1,eave+7,2,2,0xf0c98f);}
            Rect(x-5,eave+7,1,17,Shade(c,-60));Rect(x+5,eave+7,1,17,Shade(c,-60));Rect(x-5,eave+7,11,1,Shade(c,-60));Rect(x+2,eave+15,2,2,Shade(c,-60));
            // A bowl on the step. The forest never knew that a bowl is hollow.
            Ground(x+11,foot+5,7,2);
            Rect(x+5,foot+1,13,4,Ink);Rect(x+6,foot+1,11,3,Shade(c,8));Rect(x+7,foot+4,9,1,Shade(c,-40));
            Disc(x+11,foot,6,3,Ink);Disc(x+11,foot,5,2,Shade(c,30));Rect(x+8,foot-1,5,1,Shade(c,54));
        }
        House(28,46,1);House(82,40,2);House(142,44,3);House(338,44,4);House(398,40,5);House(452,46,6);
        // The mill, which it only knew from the turning of the wheel.
        int mx=190,my=foot-18;
        for(int k=0;k<8;k++){double a=k*Math.PI/4+.2;Line(mx,my,mx+(int)(14*Math.Cos(a)),my+(int)(14*Math.Sin(a)),Ink,4);Line(mx,my,mx+(int)(14*Math.Cos(a)),my+(int)(14*Math.Sin(a)),0x8a5a3a,2);}
        for(int k=0;k<40;k++){double a=k*Math.PI/20;Rect(mx+(int)(15*Math.Cos(a)),my+(int)(15*Math.Sin(a)),2,2,k%5==0?0xd29f63:0x85543a);}
        // The inn sign, with nothing written on it.
        Rect(292,foot-33,3,34,Ink);Rect(293,foot-32,1,32,0xb0764a);Rect(294,foot-31,16,12,Ink);Rect(295,foot-30,14,10,0xc08a58);Rect(295,foot-30,14,1,0xf0c98f);
        for(int i=0;i<4;i++)Rect(297+i*3,foot-26,2,1,0x85543a);
        Wash(240,T+6,230,26,0xe0a060,.12);
    }
}
