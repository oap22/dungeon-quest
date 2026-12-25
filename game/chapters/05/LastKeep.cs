using Godot;
using System;

public partial class LastKeep:CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)=>Stonework.SevenCourt(visit);
}

public partial class Room
{
    partial void FifthDetails()
    {
        // BoutView draws the boss on top of the hall.
        if(visit.Challenge is PerfectKnight or Castellan)DrawRelief();
        if(visit.Challenge is MemoryTrial memory){MemoryScene(memory);return;}
        if(visit.Challenge is not RoyalTrial t)return;
        DrawRelief();
        DrawWindows();
        HostThings();
        if(visit.Chamber.Y<=-7){
            for(int i=0;i<28;i++){
                int x=65+i*89%350,y=232-(int)((clock*23+i*37)%170);
                Box(x,y,1,3,i%3==0?"fdcf76":"ab93f4");
            }
        }
        if(t.Active)for(int i=0;i<t.Count;i++){
            var p=t.Stations[i*7/t.Count];
            if(i==t.Index)Ring(p,21,"ffdf85");
            Reliquary((int)p.X,(int)p.Y,visit.Chamber.Enemy,i<t.Index?"72ead6":i==t.Index?"fff5a3":"807188");
        }
        if(t.Horde!=null)DrawPack(t.Horde);
    }
}
