using System;

// Quiet copies: doors, chairs, sleepers and a guest. Each one has a single mistake.
static partial class Bestiary
{
    // Wood that the forest has stained red, because a cloak was red.
    const string Stained="3a171d 642a2b 8e4236 b4614a d98c69";
    static partial void Carvings()
    {
        for(int i=0;i<3;i++){int kind=i;Add("Door "+i,56,76,16,(c,p)=>LooseDoor(c,kind));}
        Add("Chair",40,56,10,(c,p)=>Chair(c,false));
        Add("Odd Chair",44,58,11,(c,p)=>Chair(c,true));
        Add("Perfect Chair",40,56,10,(c,p)=>FineChair(c));
        for(int i=0;i<5;i++){int skill=i;Add("Bed "+i,84,44,26,(c,p)=>Resting(c,p,skill));}
        Add("Empty Bed",84,44,26,(c,p)=>Hollowed(c));
        Add("Guest",76,72,16,Seated);
    }
    static int Upright(float u,float v)=>((u*.32f+MathF.Sin(v*.13f+u*.4f)*.22f)%1+1)%1<.24f?-1:0;

    /// <summary>A door in its frame, with nothing behind it.</summary>
    static void LooseDoor(Clay c,int kind)
    {
        float lean=kind switch{0=>2,1=>-2,_=>1},top=-51;
        c.Ball(0,-1,20,3.4f,Leafy);
        // Roots, where a door would have a step.
        c.Tube(Limb,DarkRings,-13,-4,3,-20,-1.5f,1.4f);c.Tube(Limb,Rings,13,-4,3,21,-1,1.4f);
        c.Plate(Hollow,1,-11,-1,-11+lean,top+4,11+lean,top+4,11,-1);
        // Four planks. The third one was put in lower than the others.
        for(int i=0;i<4;i++){
            float a=-11+i*5.6f,drop=i==2?4:i==1&&kind==1?-1:0;
            c.Plate(i%2==0?Carved:"44251f 744430 a26c42 c6925a e7bf87",2,Upright,a,-2+drop*.4f,a+lean,top+5+drop,a+5.1f+lean,top+5+drop+(i%2),a+5.1f,-2+drop*.4f);
        }
        foreach(float b in new[]{-41f,-14f})c.Plate(Limb,2,-10.5f+lean*-b/50,b,10.5f+lean*-b/50,b-1.5f,10.5f+lean*-b/50,b+2.5f,-10.5f+lean*-b/50,b+4);
        c.Tube(Limb,Rings,-13,-2,2.8f,-13+lean,top+4,2.5f);
        c.Tube(Limb,DarkRings,13,-2,2.8f,13+lean,top+4,2.5f);
        c.Tube(Carved,Rings,-16+lean,top+3,2.6f,16+lean,top+(kind==1?0:5),2.8f);
        Splinter(c,16+lean,top+4,-.7f,6);
        switch(kind){
            case 0: // Hinges on both sides.
                foreach(float b in new[]{-40f,-13f}){c.Dot(-12+lean*.6f,b,4,2,"241419");c.Dot(9+lean*.6f,b,4,2,"241419");}
                c.Ball(4,-25,1.8f,1.8f,Carved);break;
            case 1: // Two knobs.
                c.Ball(6,-26,2,2,Carved);c.Ball(-7,-23,2,2,Carved);break;
            default: // The knob is far too high.
                c.Ball(7+lean*.6f,-39,2,2,Carved);
                c.Ball(0,-31,3.6f,4.6f,Limb);c.Ball(0,-31,2,2.8f,Hollow);break;
        }
    }
    static void Chair(Clay c,bool odd)
    {
        string wood=odd?Carved:"3a2a2c 5e4840 8a6d55 b3957a d9c2a4";
        // Legs at the back, then the back rest, the seat and the front legs.
        c.Tube(wood,-6,-14,1.8f,odd?-8:-6,-4,1.6f);c.Tube(wood,8,-14,1.8f,odd?11:8,-4,1.6f);
        c.Tube(wood,-7,-15,1.7f,odd?-10:-7,-36,1.5f);c.Tube(wood,8,-15,1.7f,odd?7:8,odd?-32:-36,1.5f);
        c.Plate(wood,2,Rings,odd?-10:-7,-35,odd?8:8,odd?-31:-35,odd?8:8,odd?-27:-31,odd?-9:-7,-31);
        c.Plate(wood,2,Rings,odd?-9:-7,-27,8,odd?-23:-27,8,odd?-20:-23,odd?-9:-7,-23);
        if(odd)c.Tube(Limb,Rings,1,-13,2,3,0,1.7f); // One leg too many.
        c.Plate(wood,3,Rings,-9,-17,9,odd?-15:-17,12,odd?-10:-12,-11,-12);
        c.Plate(wood,1,-11,-12,12,odd?-10:-12,12,odd?-8:-10,-11,-10);
        c.Tube(wood,-10,-10,1.9f,odd?-12:-10,-.5f,1.7f);c.Tube(wood,11,-10,1.9f,odd?9:11,odd?-3:-.5f,1.7f);
        if(!odd)return;
        Splinter(c,8,-31,-.9f,6);Splinter(c,-10,-35,-2.1f,5);
        c.Plate(Limb,1,-9,-17,-5,-17,-7,-12,-11,-12); // Bark left on.
    }
    // Four legs of one length, one smooth piece, no joints and no nails.
    static void FineChair(Clay c)
    {
        const string pale="5a3826 8c5d3c bf8a58 e4b980 fbe6bd";
        c.Tube(pale,-6,-14,1.7f,-6,-4,1.5f);c.Tube(pale,8,-14,1.7f,8,-4,1.5f);
        c.Tube(pale,-7,-15,1.7f,-7,-37,1.7f);c.Tube(pale,8,-15,1.7f,8,-37,1.7f);
        c.Ball(.5f,-36,8.5f,3.4f,pale,0,Turned);
        for(int i=-1;i<=1;i++)c.Tube(pale,.5f+i*4,-33,1,.5f+i*4,-17,1);
        c.Plate(pale,3,Turned,-8,-17,9,-17,12,-12,-11,-12);c.Plate(pale,1,-11,-12,12,-12,12,-10,-11,-10);
        c.Tube(pale,-10,-10,1.8f,-10,-.5f,1.6f);c.Tube(pale,11,-10,1.8f,11,-.5f,1.6f);
    }

    static void Moss(Clay c)
    {
        c.Ball(0,-3,34,5,Leafy,0,Far);
        for(int i=0;i<10;i++)c.Ball(-31+i*7,-1.5f-i%3,4.6f,2.3f,Leafy,0,i%2==0?null:Far);
    }
    /// <summary>Somebody asleep, from a plain log to a copy that is almost right.</summary>
    static void Resting(Clay c,Pose p,int skill)
    {
        Moss(c);
        float rise=skill>=3 && p.Frame<8?p.Lift*.8f+.8f:0; // The chest goes down, and never up on its own.
        if(skill==0){
            c.Tube(Limb,Rings,-25,-9,7,27,-9,6.4f);
            c.Ball(27,-9,3,6.2f,Carved,0,Turned);
            c.Tube(Limb,-8,-14,1.6f,-13,-20,.8f);
            c.Line(15,-11,15,-7,"1c0f16");c.Line(16,-11,16,-7,"1c0f16");
            return;
        }
        string body=skill==4?Stained:Carved;
        float fine=skill*.4f;
        // Legs.
        Pegged(c,3.4f-fine*.4f,true,-8,-10,-19,-12,-29,-9);
        Pegged(c,3.7f-fine*.4f,false,-8,-8,-20,-8,skill==1?-25:-31,-6);
        if(skill>=2){c.Ball(-32,-8,2.2f,3.8f,Limb);c.Ball(-30,-11,2,3.4f,Limb);}
        // Trunk.
        if(skill<3)c.Tube(Carved,Rings,-9,-10,6.5f,12,-10,7);
        else c.Ball(2,-11-rise*.4f,14,7+rise*.4f,body,0,Turned);
        if(skill==4){
            // The cloak lies over it. A piece is missing from the hem.
            c.Plate(Stained,2,(u,v)=>((u*.2f+v*.35f)%1+1)%1<.22f?-1:0,13,-18-rise*.5f,-12,-17-rise*.5f,-27,-13,-29,-5,-23,-3,-22,-7,-18,-7,-17,-2,12,-3,16,-9);
            c.Tube(Carved,10,-17-rise*.5f,1.6f,15,-10,1.6f);
        }
        // The near arm.
        float reach=skill==1?-13:-3;
        Pegged(c,2.7f,false,11,-11,4,-6,reach,skill>=3?-12-rise*.5f:-5);
        if(skill==1)Pegged(c,2.4f,true,9,-15,14,-19,12,-22);
        if(skill>=2){
            float hx=reach-2,hy=skill>=3?-12.5f-rise*.5f:-5;
            c.Ball(hx,hy,2.6f,2,Carved);
            for(int i=0;i<(skill==2?6:5);i++)c.Dot(hx-4-(i%2),hy-3+i,2,1,"d29f63");
        }
        // Head on its side.
        c.Ball(23,-11,skill==1?6.5f:8,skill==1?6:7.4f,Carved,.05f,skill>1?Turned:Rings);
        if(skill==1){c.Dot(22,-10,3,1,"2a161a");return;}
        for(int i=0;i<2;i++){
            float u=20+i*6;
            c.Dot(u,-11,3,1,"2a161a");
            if(skill>=3){c.Dot(u-1,-12,1,1,"2a161a");c.Dot(u+3,-12,1,1,"2a161a");c.Dot(u,-10,3,1,"7d4b34");}
        }
        c.Dot(23,-7,skill==2?4:2,1,"2a161a");
        if(skill<3)return;
        // Hair, cut one lock at a time.
        for(int i=0;i<6;i++)c.Spike(skill==4?"3a2218 5c3522 80502f a87042 cc9660":Limb,29-i*.4f,-16+i*2.2f,-.9f+i*.5f,6,3.4f);
        for(int i=0;i<4;i++)c.Spike(skill==4?"3a2218 5c3522 80502f a87042 cc9660":Limb,27-i*4,-17,-1.3f-i*.3f,5,3.6f);
    }
    // A bed of planks with the shape of a person cut out of it.
    static void Hollowed(Clay c)
    {
        Moss(c);
        c.Plate(Carved,3,(u,v)=>((v*.3f+MathF.Sin(u*.1f)*.2f)%1+1)%1<.2f?-1:0,-34,-16,33,-17,36,-5,-36,-4);
        c.Plate(Limb,1,-36,-4,36,-5,36,-1,-36,0);
        c.Ball(23,-11,6,4,Hollow);
        c.Ball(5,-11,12,4.2f,Hollow);
        c.Tube(Hollow,-6,-12,2.6f,-29,-13,2);c.Tube(Hollow,-6,-9,2.6f,-29,-7.5f,2);
        c.Tube(Hollow,12,-14,1.6f,-1,-15.5f,1.4f);
        for(int i=0;i<5;i++)Splinter(c,-20+i*13,-3-i%2,1.2f+i*.3f,5);
    }

    /// <summary>The Guest sits and holds one hand to the fire. It moves when the traveller moves, a little late.</summary>
    static void Seated(Clay c,Pose p)
    {
        float up=p.Wind*13+p.Hit*13,nod=p.Breath*.5f;
        // The log it sits on.
        c.Tube(Limb,DarkRings,-17,-6,5.5f,15,-6,5.5f);c.Ball(-17,-6,3,5.4f,Carved,0,Turned);
        // Far leg and near leg, bent at the knee.
        Pegged(c,3,true,2,-13,12,-15,13,-2);
        // The cloak is one carved piece, and it stands out stiff at the hem.
        c.Plate(Stained,2,(u,v)=>((u*.24f+MathF.Sin(v*.1f)*.5f)%1+1)%1<.24f?-1:0,-3,-38+nod,7,-37+nod,9,-22,7,-11,2,-9,-4,-2,-10,-4,-14,-1,-19,-4,-14,-18,-9,-32+nod);
        c.Plate(Carved,2,Upright,3,-34+nod,9,-33+nod,10,-16,2,-14);
        Pegged(c,3.2f,false,3,-12,15,-13,17,-1);
        c.Tube(Limb,17,-1.5f,2,21,-1.4f,1.4f);
        // The arm goes to the fire, or up when the traveller lifts an arm.
        Pegged(c,2.4f,false,5,-31+nod,13,-25-up*.4f,22,-24-up);
        c.Ball(23,-24-up,2.4f,2.2f,Carved);
        for(int i=0;i<4;i++)c.Dot(25,-26-up+i*1.4f,3,1,"d29f63");
        // Collar and head. The face has eyes and nothing else.
        c.Tube(Stained,-5,-37+nod,3,7,-36+nod,3);
        c.Ball(3,-45+nod,7,8,Carved,.05f,Turned);
        for(int i=0;i<5;i++)c.Spike("3a2218 5c3522 80502f a87042 cc9660",-1-i*.9f,-52+i*3.2f+nod,-2f-i*.35f,7,4.4f);
        for(int i=0;i<4;i++)c.Spike("3a2218 5c3522 80502f a87042 cc9660",i*2.6f,-52+nod,-1.7f+i*.35f,6,4);
        foreach(float u in new[]{3f,8f}){c.Dot(u,-46+nod,2,3,"1c0f16");c.Dot(u,-46+nod,1,1,"ffd98a");}
    }
}
