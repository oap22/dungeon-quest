using Godot;
using System;

public partial class Room
{
    // Small warm accents sit on top of the existing pixel-painted town plates.
    // Keep them inside the scene's native 480 x 270 frame and out of the walk lane.
    void VillageWeatherDetails(bool bridge)
    {
        if (!bridge) return;

        // The willow-side lamp is already painted into the scene plate. Only add
        // its broken paving reflection here, so the post and lantern are not doubled.
        float pulse = .55f + .22f * MathF.Sin(clock * 2.4f);
        for (int i=0; i<5; i++)
        {
            int x = 104 + i*7 + (int)(MathF.Sin(clock*1.3f+i)*2) - cx;
            int y = 77 + i%2*3 - cy;
            Box(x, y, 2 + i%2, 1, i%2==0 ? "b37c4c" : "d49a58");
            if (pulse > .68f && i%2==0) Box(x+1, y+1, 1, 1, "f0c47a");
        }
        // Eave runoff reads as a drip line with intermittent beads, not a solid seam.
        for (int i=0; i<7; i++)
        {
            int x = 318 + i*8 - cx;
            int y = 112 - cy;
            Box(x, y, 4, 1, "687477");
            float phase = (clock*1.5f + i*.23f) % 1f;
            if (phase < .22f) Box(x+1, y+2+(int)(phase*14), 1, 2, "b7d7dc");
        }
    }

    void GreenLifeDetails()
    {
        // Fireflies stay on the grassy margins; their slow drift gives the green
        // life without adding clutter to the paths or the shop fronts.
        for (int i=0; i<7; i++)
        {
            float phase = (clock*.28f + i*.143f) % 1f;
            int x = 25 + (i*67)%425 + (int)(MathF.Sin(clock*.7f+i)*3) - cx;
            int y = (i%2==0 ? 34 : 224) + (int)(MathF.Sin(clock*1.1f+i*2)*4) - cy;
            if (phase < .32f) Box(x, y, 1, 1, "f5d985");
            else if (phase < .52f) Box(x, y, 2, 1, "bb9f59");
        }
        // Tiny leaf flashes at the market edge suggest the breeze passing through
        // the stall baskets, away from the readable interaction area.
        int flutter = (int)(MathF.Sin(clock*2.2f)*2f);
        for (int i=0; i<4; i++)
        {
            int x=405+i*5-cx, y=219+(i%2)*3-flutter-cy;
            Box(x,y,3,1,i%2==0?"91a956":"c5ad63");
        }
    }

    void ShopLifeDetails()
    {
        if (visit.Map == Visit.Place.Bakery)
        {
            // Slow oven heat shimmer above the bread shelf, kept clear of Nella.
            for (int i=0; i<4; i++)
            {
                float phase=(clock*.48f+i*.24f)%1f;
                int x=93+i*11+(int)(MathF.Sin(clock*1.4f+i)*2);
                int y=91-(int)(phase*10);
                Box(x,y,2,1,phase<.5f?"e7a35d":"b87a4a");
            }
            for (int i=0; i<3; i++)
            {
                int x=168+i*8, y=142+(int)(MathF.Sin(clock*1.3f+i)*1.5f);
                Box(x,y,3,1,"d7a653");
            }
        }
        else if (visit.Map == Visit.Place.Apothecary)
        {
            // A slow colored pulse travels through the cauldron surface.
            int beat=(int)(clock*3f)%7;
            Box(365+beat*3,94+beat%2,2,1,beat%2==0?"d6ffb1":"83d48b");
            Box(381-beat*2,99-beat%3,1,1,"f1ffd1");
        }
        else if (visit.Map == Visit.Place.Store)
        {
            // Oswin's brass scale and coin tray catch brief points of lantern light.
            int glint=(int)(clock*1.8f)%5;
            Box(312+glint*2,132,1,1,"eacb78");
            Box(164-glint,127,1,1,"c9a75e");
        }
    }

    void TavernMaterialDetails()
    {
        // Firelight pools on the floorboards and catches the brass without washing
        // out the silhouettes around the bar.
        int flicker = (int)(MathF.Sin(clock*8f) * 2f);
        for (int i=0; i<8; i++)
        {
            int x = 52 + i*8;
            int y = 91 + i%3*2;
            Box(x, y, 5, 1, i%2==0 ? "9b5935" : "754438");
        }
        Oval(72, 84, 37+flicker, 7, "4a302d");
        Oval(72, 83, 24+flicker, 3, "a9653c");
        Box(63, 48, 2, 17, "bd8b55");
        Box(414, 47, 2, 16, "bd8b55");
        // A few damp boot marks by the entrance make the rain feel carried inside.
        for (int i=0; i<4; i++)
        {
            int x = 208 + i*14;
            int y = 247 - i%2*4;
            Oval(x, y, 4, 2, i%2==0 ? "49505a" : "596068");
            Box(x-1, y-1, 2, 1, "89909a");
        }
    }
}
