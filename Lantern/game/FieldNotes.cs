using System.Linq;

public partial class Room
{
    int journalRow, journalRows=1;

    void Book(string title,string help)
    {
        Panel(20,230);
        Label(title,47,39,"gold");
        Box(46,55,388,1,"945f40");
        Box(46,210,388,1,"945f40");
        Label(help,47,220,"gold");
    }

    void DrawJournal()
    {
        const int chapter=1;
        var speakers=visit.Heard.Select(Visit.Source).Where(q=>q.Chapter==chapter)
            .GroupBy(q=>q.Speaker).ToArray();
        journalRows=1+speakers.Length;
        Book($"JOURNAL    /    CHAPTER {chapter}    /    THE FAILING HARVEST",
            "D-pad   Browse                         B   Close");
        Box(153,66,1,132,"71513f");
        for(int i=0;i<journalRows;i++){
            int y=72+i*20;
            string name=i==0?"Quest notes":speakers[i-1].Key;
            if(name=="Stranger")name="???";
            if(i==journalRow){
                Box(46,y-4,98,16,"f5c779");
                Diamond(54,y+3,"763d29");
            }
            Label(name,63,y,i==journalRow?"dark":"type");
        }
        var entries=journalRow==0?visit.Notes:speakers[journalRow-1].Select(q=>q.Text);
        int top=70;
        if(journalRow>0){
            var who=speakers[journalRow-1].Key;
            Portrait(who,190,86);
            Label(who=="Stranger"?"???":who.ToUpperInvariant(),224,81,"gold");
            Box(224,96,205,1,"71513f");
            top=117;
        }
        foreach(string entry in entries){
            Diamond(169,top+3,"d9a15b");
            foreach(string line in Wrap(entry,250)){
                Label(line,180,top);
                top+=11;
            }
            top+=6;
        }
    }

    void DrawPack()
    {
        Book("INVENTORY    /    TRAVELLER","Menu   Inventory                         B   Close");
        Box(240,66,1,132,"71513f");
        Label("PROVISIONS",50,72,"gold");
        Label("EQUIPPED",260,72,"gold");
        void Row(int x,int y,string name,string value){
            Diamond(x,y+3,"d9a15b");
            Label(name,x+11,y);
            Label(value,x+94,y,"gold");
            Box(x+10,y+15,148,1,"594035");
        }
        string Gear(int slot)=>visit.Gear.Item(slot)==""?"Empty":Inventory.Name(visit.Gear.Item(slot));
        Row(50,100,"Coins",visit.Coins.ToString());
        Row(50,134,"Bread",$"{visit.Bread} / 2");
        Row(50,168,"Bottle",visit.Potion?"Healing potion":"Empty");
        Row(260,100,"Weapon",Gear(Inventory.WeaponSlot));
        Row(260,134,"Shield",Gear(Inventory.ShieldSlot));
        Row(260,168,"Clothing",Gear(Inventory.ClothingSlot));
    }
}
