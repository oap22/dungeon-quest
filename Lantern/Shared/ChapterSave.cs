using System;
using System.Numerics;
using System.Text.Json;
using System.IO;
using System.Linq;

public sealed partial class Visit
{
    // Save only at rest between story beats. The dialogue queue contains callbacks.
    public bool CanSave => !Locked && (Map!=Place.Mill || Mill.PushPose<0);
    record State(int Version,Place Place,float X,float Y,string Facing,bool Entered,
        Clue Known,bool Quest,bool Armed,int Coins,int Bread,bool Potion,MillRoute.State Mill,Lead[] Heard=null,bool MetPip=false,string[] Items=null);

    public string Save()
    {
        if(!CanSave)throw new InvalidOperationException("Wait for the scene to finish");
        // Keep version 1 loan IDs readable by the earlier playtest.
        var items=Array.ConvertAll(Gear.Slots,id=>id switch {
            "rusty-sword"=>"sword","rusty-shield"=>"shield",_=>id
        });
        return JsonSerializer.Serialize(new State(1,Map,Feet.X,Feet.Y,Facing,entered,
            Known,Quest,Armed,Coins,Bread,Potion,Mill.Capture(),heard.ToArray(),MetPip,items));
    }
    public static Visit Resume(string json)
    {
        var s=JsonSerializer.Deserialize<State>(json);
        // Version 1 allowed standing partway inside the shop furniture.
        if(s!=null){
            float y=s.Place switch {
                Place.Store when s.Y>=158=>Math.Max(s.Y,StoreFront),
                Place.Bakery when s.Y>=164=>Math.Max(s.Y,BakeryFront),
                Place.Apothecary when s.Y>=156=>Math.Max(s.Y,MariFront),
                _=>s.Y
            };
            s=s with {Y=y};
        }
        if(s is not {Version:1} || !Enum.IsDefined(s.Place) ||
           s.Facing is not ("n" or "s" or "w" or "e") || s.Armed && !s.Quest ||
           s.Place==Place.Mill && !s.Armed || s.Coins<0 || s.Bread is <0 or >2 ||
           s.Coins+s.Bread+(s.Potion?1:0)!=3 ||
           s.Place!=Place.Mill && !Walkable(s.Place,new(s.X,s.Y)))
            throw new InvalidDataException("Invalid chapter save");
        var v=new Visit {Map=s.Place,Feet=new Vector2(s.X,s.Y),Facing=s.Facing,entered=s.Entered,MetPip=s.MetPip,
            Known=s.Known,Quest=s.Quest,Coins=s.Coins,Bread=s.Bread,Potion=s.Potion,Scene=Beat.Free};
        // Earlier saves have no transcript. Keep their quest flags without guessing dialogue.
        if(s.Heard!=null)foreach(var lead in s.Heard){
            if(!Enum.IsDefined(lead) || v.heard.Contains(lead))throw new InvalidDataException("Invalid journal");
            v.heard.Add(lead);
        }
        if(s.Armed)v.EquipLoan();
        v.Mill.Restore(s.Mill);
        for(int i=0;i<s.Bread;i++)v.Pack("bread");
        if(s.Potion)v.Pack("potion");
        if(v.Mill.Map)v.Pack("map");
        // Old saves use the placements above. New ones must contain exactly those items.
        if(s.Items!=null){
            // Before the loan had its own art, saves used the practice IDs.
            for(int i=0;i<s.Items.Length;i++)
                if(s.Items[i] is "sword" or "shield")s.Items[i]="rusty-"+s.Items[i];
            var saved=new Inventory { Slots=s.Items };
            if(!saved.Valid() || !saved.Slots.Order().SequenceEqual(v.Gear.Slots.Order()))
                throw new InvalidDataException("Invalid chapter inventory");
            v.Gear.Slots=s.Items;
        }
        v.RestHero();
        v.Follow(1);
        return v;
    }

    void EquipLoan()
    {
        Gear.Slots[Inventory.WeaponSlot]="rusty-sword";
        Gear.Slots[Inventory.ShieldSlot]="rusty-shield";
        Gear.Slots[Inventory.ClothingSlot]="cloak";
    }
}
