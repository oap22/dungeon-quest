using System;
using System.Linq;

public partial class Room
{
    const int ChestRows=5,ChestStep=24;
    bool withdrawing;
    int luggageRow;
    // Equal potions and loaves share a row, as they share a cell in the bag.
    int[] Packed()=>Rows(Items.Slots.Take(Inventory.BagSize).ToArray());
    int[] Stored()=>Rows(visit.Progress.Chest.ToArray());
    static int[] Rows(string[] items)=>Enumerable.Range(0,items.Length).Where(i=>!string.IsNullOrEmpty(items[i]) &&
        (!Inventory.Stacks(items[i]) || Array.IndexOf(items,items[i])==i)).ToArray();

    void BrowseChest(int dx,int dy)
    {
        if(dx!=0){withdrawing=dx>0;luggageRow=0;}
        var rows=withdrawing?Stored():Packed();
        int count=rows.Length;
        luggageRow=Math.Clamp(luggageRow+dy,0,Math.Max(0,count-1));
        if(dx!=0 || dy!=0 || count==0)return;
        if(withdrawing){
            if(!visit.Withdraw(rows[luggageRow])){notice="Bag full";return;}
        }else if(!visit.Deposit(rows[luggageRow]))return;
        luggageRow=Math.Clamp(luggageRow,0,Math.Max(0,(withdrawing?Stored():Packed()).Length-1));
    }

    void ClickChest(Godot.Vector2I p)
    {
        if(p.Y<80 || p.Y>=200 || p.X<40 || p.X>=440 || p.X is >=238 and <242)return;
        bool chest=p.X>=242;
        int row=(chest==withdrawing?Math.Max(0,luggageRow-ChestRows+1):0)+(p.Y-80)/ChestStep;
        if(row>=(chest?Stored():Packed()).Length)return;
        withdrawing=chest;
        luggageRow=row;
        notice="";
        BrowseChest(0,0);
    }

    void DrawChest()
    {
        string Row(string id,int many)=>Inventory.Name(id)+(Inventory.Stacks(id) && many>1?"   x"+many:"");
        var bag=Packed().Select(i=>(Items.Item(i),Row(Items.Item(i),Items.Count(Items.Item(i))))).ToArray();
        var chest=Stored().Select(i=>visit.Progress.Chest[i]).Select(id=>(id,Row(id,visit.Progress.Chest.Count(other=>other==id)))).ToArray();
        luggageRow=Math.Min(luggageRow,Math.Max(0,(withdrawing?chest:bag).Length-1));
        Column(40,"Bag",bag,!withdrawing);
        Column(242,"Inn chest",chest,withdrawing);
        if(visit.Mill.Map){
            string keys="Key items    Mill chart"+(visit.Progress.Spring?"    Relic of Spring":"")+(visit.Progress.RegionMap?"    Trade map":"");
            Ink(new(40,201,400,13),"281e23");
            TextAt(46,201,keys,11,"ffdb99");
        }
        TextAt(53,225,notice==""?"Arrows   Browse     A / Enter   Transfer     B   Inventory":notice);

        void Column(int x,string name,(string Id,string Text)[] contents,bool active)
        {
            Rim(new(x,54,198,147),active?"ffd47c":"805036","281e23");
            TextAt(x+9,60,name+"   "+contents.Length,11,"ffdb99");
            int top=active?Math.Max(0,luggageRow-ChestRows+1):0;
            ScrollMark(x+192,81,116,top,contents.Length,ChestRows);
            if(contents.Length==0)TextAt(x+10,89,"Empty");
            for(int i=top;i<Math.Min(contents.Length,top+ChestRows);i++){
                int y=80+ChestStep*(i-top);
                if(active && i==luggageRow)Ink(new(x+5,y,185,ChestStep-1),"78442c");
                ItemIcons.Draw(board,contents[i].Id,x+18,y+12);
                TextAt(x+35,y+5,contents[i].Text);
            }
        }
    }
}
