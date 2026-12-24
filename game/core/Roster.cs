using Godot;
using System;
using System.Linq;

public partial class Room
{
    // QUEST_LOOK="outdir roster" draws every species beside the traveller:
    // two idle frames, windup, strike and hurt.
    void Roster(string folder)
    {
        Warden("d76430",true);
        var kinds=Bestiary.All.Keys.Where(k=>k!="Vent" && !k.EndsWith("Spike") && !k.EndsWith("Flame")).ToArray();
        const int wide=760,tall=190;
        var page=new Canvas(wide*2,tall*((kinds.Length+1)/2));
        for(int i=0;i<kinds.Length;i++){
            string name=kinds[i];
            var watch=System.Diagnostics.Stopwatch.StartNew();
            frame.Fill(new Color(i/2%2==0?"4d5a5c":"6b5a55"));
            for(int j=0;j<48;j++)Box(View.Left+j%6*110+(j/6%2)*50,View.Top+j/6*26,70,1,"404a50");
            DrawEquipped(-60,126);
            int[] frames=name.StartsWith("Aldren")?new[]{0,22,34,Bestiary.Stunned,65}:new[]{0,2,10,11,4};
            int lift=name.EndsWith("Bat") || name is "Gull" or "Drake" or "Pale Wing"?16:name=="Lantern Wisp"?6:0;
            if(name.StartsWith("Sylvaran"))for(int j=0;j<2;j++)Pedestal(name,new(j*10,name.EndsWith("Free")?0:j),1,120+j*330,126);
            else for(int j=0;j<5;j++)Pedestal(name,new(frames[j]),j==1 && lift==0?-1:1,34+j*116,126,j==3?0:lift,j==4);
            page.BlitRect(frame,new(View.Left,View.Top,Math.Min(View.Width,wide),tall),new(i%2*wide,i/2*tall));
            GD.Print($"{name} {watch.Elapsed.TotalMilliseconds:F1} ms");
        }
        page.SavePng(System.IO.Path.Combine(folder,"roster.png"));
    }
    // QUEST_LOOK="outdir wardrobe" draws each outfit in eight directions: standing, then mid swing.
    void Wardrobe(string folder)
    {
        string[] clothes={"cloak","tunic","armor","adventurer"};
        var page=new Canvas(16*Outfit.Width,clothes.Length*Outfit.Height);
        page.Fill(new Color("55625a"));
        var gear=new Inventory();
        gear.Slots[Inventory.WeaponSlot]="sword";
        for(int j=0;j<clothes.Length;j++){
            gear.Slots[Inventory.ClothingSlot]=clothes[j];
            for(int d=0;d<8;d++){
                var cell=new Rect2I(0,0,Outfit.Width,Outfit.Height);
                page.BlendRect(outfit.Strip(idle[d],gear,d,false),cell,new(d*Outfit.Width,j*Outfit.Height));
                page.BlendRect(outfit.Strike(idle,jog,d,false,8,.5f),cell,new((d+8)*Outfit.Width,j*Outfit.Height));
            }
        }
        page.SavePng(System.IO.Path.Combine(folder,"wardrobe.png"));
    }
}
