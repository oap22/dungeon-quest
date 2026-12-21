using Godot;
using System;

public partial class Room
{
    void DrawCredits()
    {
        float t=visit.CreditTime;
        if(t<3){
            DrawEquipped((int)visit.Feet.X-cx,(int)visit.Feet.Y-cy-(int)(22*Math.Abs(Math.Sin(t*Math.PI))));
            return;
        }
        curtain.Fill(new Color(.08f,.055f,.13f,.66f));
        frame.BlendRect(curtain,new(0,0,480,270),Vector2I.Zero);
        string[] words={"DUNGEON QUEST","When the Rain Stops","",
            "The mill turns. Trade returns to the valley.","The old capital is rebuilding.","",
            "The seven are free.",string.Join("   ",visit.Progress.Victories[..3]),
            string.Join("   ",visit.Progress.Victories[3..]),"",
            "A game by Owen Pacetti","","In Willowbrook, Bram sets out a second bucket.","","Thank you for playing."};
        for(int i=0;i<words.Length;i++){
            int y=254+i*26-(int)((t-3)*31);
            if(y>5 && y<253)Label(words[i],240-Width(words[i])/2,y,i==0||i==6?"gold":"type");
        }
    }
}
