using Godot;
using System;

public partial class Room
{
    Canvas curtain,creditLogo;
    void DrawCredits()
    {
        float t=visit.CreditTime;
        if(t<3){
            DrawEquipped((int)visit.Feet.X-cx,(int)visit.Feet.Y-cy-(int)(22*Math.Abs(Math.Sin(t*Math.PI))));
            return;
        }
        if(curtain==null){
            // Dusk over the valley, deepest behind the words.
            curtain=new Canvas();
            for(int x=View.Left;x<View.Right;x++){
                int away=Math.Abs(x-240);
                float ink=away<156?.84f:away<164?.76f:away<174?.66f:.5f;
                curtain.FillRect(new(x,View.Top,1,View.Height),new Color(.06f,.045f,.115f,ink));
            }
            creditLogo=new Canvas(300,84);
            Word(creditLogo,"DUNGEON",4,2,150);Word(creditLogo,"QUEST",31,3,150);
        }
        frame.Blend(curtain);
        string[] words={"When the Rain Stops","",
            "The mill turns. Trade returns to the valley.","The old capital is rebuilding.","",
            "By the fire, people tell stories about the seven.",string.Join("   ",visit.Progress.Victories[..3]),
            string.Join("   ",visit.Progress.Victories[3..]),"",
            "A game by Owen Pacetti","","In Willowbrook, Bram sets out a second bucket.","","Thank you for playing."};
        int top=View.Bottom-(int)((t-3)*31);
        frame.BlendRect(creditLogo,new(0,0,300,84),new(90,top));
        for(int i=0;i<words.Length;i++){
            int y=top+92+i*24;
            if(y<View.Top-10 || y>View.Bottom)continue;
            if(words[i]!=""){Label(words[i],240-Width(words[i])/2,y,i is 0 or 5 or 9?"gold":"type");continue;}
            Box(208,y+4,64,1,"8a5a35");Diamond(240,y+4,"edb864");
        }
    }
}
