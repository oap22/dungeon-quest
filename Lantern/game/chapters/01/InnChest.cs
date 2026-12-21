using System;
using System.Linq;

public partial class Room
{
    bool withdrawing;
    int luggageRow;
    int[] Packed()=>Enumerable.Range(0,Inventory.BagSize).Where(i=>Items.Item(i)!="").ToArray();

    void BrowseChest(int dx,int dy)
    {
        if(dx!=0){withdrawing=dx>0;luggageRow=0;}
        var packed=Packed();
        int count=withdrawing?visit.Progress.Chest.Count:packed.Length;
        luggageRow=Math.Clamp(luggageRow+dy,0,Math.Max(0,count-1));
        if(dx!=0 || dy!=0 || count==0)return;
        if(withdrawing){
            if(!visit.Withdraw(luggageRow)){notice="Bag full";return;}
        }else if(!visit.Deposit(packed[luggageRow]))return;
        luggageRow=Math.Max(0,Math.Min(luggageRow,count-2));
    }

    void DrawChest()
    {
        var bag=Packed().Select(Items.Item).ToArray();
        var chest=visit.Progress.Chest.ToArray();
        luggageRow=Math.Min(luggageRow,Math.Max(0,(withdrawing?chest:bag).Length-1));
        Column(40,"Bag",bag,!withdrawing);
        Column(242,"Inn chest",chest,withdrawing);
        if(visit.Mill.Map){
            string keys="Key items    Mill chart"+(visit.Progress.Spring?"    Relic of Spring":"")+(visit.Progress.RegionMap?"    Trade map":"");
            Ink(new(40,212,400,13),"281e23");
            TextAt(42,211,keys,11,"ffdb99");
        }
        TextAt(40,225,notice==""?"Arrows   Browse     A / Enter   Transfer     B   Inventory":notice);

        void Column(int x,string name,string[] contents,bool active)
        {
            Rim(new(x,54,198,158),active?"ffd47c":"805036","281e23");
            TextAt(x+9,60,name+"   "+contents.Length,11,"ffdb99");
            int top=active?Math.Max(0,luggageRow-5):0;
            if(contents.Length==0)TextAt(x+10,89,"Empty");
            for(int i=top;i<Math.Min(contents.Length,top+6);i++){
                int y=81+20*(i-top);
                if(active && i==luggageRow)Ink(new(x+5,y,188,19),"78442c");
                ItemIcons.Draw(board,contents[i],x+18,y+9);
                TextAt(x+35,y+3,Inventory.Name(contents[i]));
            }
        }
    }
}
