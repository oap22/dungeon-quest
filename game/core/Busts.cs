using Godot;
using System;

/// <summary>Head and shoulders of everybody who speaks, drawn for the round frame of a dialogue box.</summary>
/// <remarks>
/// (0,0) is the middle of the frame and 18 pixels in every direction are visible. The eyes lie on row -2.
/// Hair, hats and clothes follow the walking sprite of the same number.
/// Ramps run from dark to light, and the light comes from the upper left.
/// </remarks>
static class Busts
{
    const string Fair="6b3034 a85a44 d98a5a f4b57c ffdcaa",Tan="54262c 8c4634 bd6c40 e29457 ffc48a",
        Brown="3d1e26 66382f 8f5638 b67a4a dca468",Dark="29151f 482829 6a3e30 8c5a3c b8825a",
        Grey="3a3444 665c6a 94868c bcaaa6 e2d2c4";
    const string Copper="541c20 8a2f20 c04c22 e97530 ffa552",Umber="28141c 482420 6c3a2a 925238 bd7a50",
        Plum="140c1c 261a30 3c2a46 58405e 80628a",Straw="4a3626 72562e 9c7a3c c8a254 ecca7c",
        Snow="5c5468 8c8492 b8b0b4 dcd6d2 fffaf0";
    const string Cream="6a4a38 9c7650 cfa870 efd49a fff4cc",Leather="24121a 42221f 63352a 864c34 ac6e46",
        Navy="141a34 202c50 304474 46629a 7090c4",Blue="18284a 284674 3c6a9c 5a92c0 94c4e0",
        Steel="2c3448 4c5a72 74869c a2b2c0 dce6ea",
        Lilac="2e1e3a 4e3459 765080 a276a4 d0a4c8",Gold="5a3018 8c5424 c08434 ecb84c ffe490",
        Rose="3c1428 64233c 943a54 c45c70 ec90a0",Sage="22322e 3c544c 5c7a6c 84a08c b4c8ac",
        Wool="2a0c20 581426 8c1a2c c02c38 e8584e",Night="0c0a16 161222 221c32 342b48 4e4264";

    /// <summary>A picture of 48 x 48 pixels with the middle of the frame at (24,20), or null for an unknown number.</summary>
    public static Image Paint(string id)
    {
        var c=new Clay(48,48,20);
        switch(id){
            case "keeper": Keeper(c);break;
            case "01": Smith(c);break;
            case "02": Innkeeper(c);break;
            case "03": Herbalist(c);break;
            case "04": Guard(c);break;
            case "05": Baker(c);break;
            case "06": Carpenter(c);break;
            case "07": Scribe(c);break;
            case "08": Pigtails(c);break;
            case "09": Satchel(c);break;
            case "10": Bob(c);break;
            case "11": Cap(c);break;
            case "12": Tailor(c);break;
            case "13": Fisherman(c);break;
            case "14": Elder(c);break;
            case "15": Courier(c);break;
            case "16": Watchwoman(c);break;
            case "17": Watcher(c);break;
            case "hood": Hooded(c);break;
            case "idle-s": Traveller(c);break;
            default: return null;
        }
        return c.Bake();
    }

    // Locks of hair. The lit side is the upper left, and dark partings follow the slant.
    static Func<float,float,int> Locks(float slant,int gap=4)=>(x,y)=>{
        int strand=(int)MathF.Floor(x+y*slant+80)%gap;
        return (strand==0?-1:0)+(x<-4 && y<-8?1:0)+(x>5?-1:0);
    };
    static int Folds(float x,float y)=>(x<-7?1:x>5?-1:0)+((int)MathF.Abs(x+(x<0?-y:y)*.5f+60)%6==0?-1:0);

    static void Neck(Clay c,string skin,float half=3.5f)=>
        // The chin throws a shadow on it.
        c.Plate(skin,1,(x,y)=>y<11.5f?-2:x>1?-1:1,-half,5,half,5,half+1,15,-half-1,15);
    static void Shoulders(Clay c,string cloth,float half=17,float top=11)=>
        // The slope runs from the neck out to the frame, which cuts both arms. One fold falls from each side.
        c.Plate(cloth,2,(x,y)=>x>7 || (int)x==-7 && y>top+1?-1:x<-9 && y<top+4?1:0,
            -4,top-3,4,top-3,half-8,top-1,half-2,top+1,half,top+4,half,22,-half,22,-half,top+4,2-half,top+1,8-half,top-1);
    static void Ears(Clay c,string skin,float x=8.5f)
    {
        c.Ball(-x,0,2,2.8f,skin);c.Ball(x,0,2,2.8f,skin,0,(_,_)=>-1);
    }
    /// <summary>A flat face with planes: lit brow and cheek, shaded right side and jaw.</summary>
    static void Face(Clay c,string skin,float half=8.4f,float chin=9.5f,float jaw=5)
    {
        c.Plate(skin,3,(x,y)=>
            (x>=5-Math.Max(0,y)*.25f?-1:0)+(x>=half-1.5f?-1:0)+(y>chin-2.5f?-1:0)
            +(y is >= -5 and <= -4 && Math.Abs(x-1) is >1 and <6?-1:0)
            +(x is >= -6 and <= -4 && y is >=1 and <=3?1:0)+(x is >= -5 and <= -1 && y is >= -9 and <= -7?1:0),
            -jaw,-13,jaw,-13,half,-9,half,1,jaw+1.5f,chin-3,jaw-2,chin,2-jaw,chin,-jaw-1.5f,chin-3,-half,1,-half,-9);
    }
    /// <summary>Eyes, nose and mouth look a little to the right, towards the words.</summary>
    static void Look(Clay c,string skin,string hair,string iris,int mood=0,bool lashes=false,bool young=false)
    {
        var s=skin.Split(' ');
        string dark=hair.Split(' ')[0],ink="22131c";
        foreach(int side in new[]{-1,1}){
            int x=side<0?-4:3;
            c.Dot(x,-3,3,1,ink);
            c.Dot(x,-2,3,2,"f3e6d6");c.Dot(x+1,-2,2,2,iris);c.Dot(x+1,-2,1,1,ink);
            if(side>0)c.Dot(x+2,-2,1,2,s[1]);
            if(lashes)c.Dot(side<0?x-1:x+3,-3,1,1,ink);
            if(young){c.Dot(x,-1,3,2,"f3e6d6");c.Dot(x+1,-2,2,3,iris);c.Dot(x+1,-2,1,1,"ffffff");c.Dot(x+1,-1,1,2,ink);}
            // Brows: level, raised or drawn together.
            int lift=mood==1?-1:0;
            c.Dot(x-(side<0?1:0),-6+lift,4,1,dark);
            if(mood==2)c.Dot(side<0?x+2:x,-5,1,1,dark);
            else if(mood==3)c.Dot(side<0?x-1:x+3,-5,1,1,dark);
        }
        if(young){c.Dot(1,2,2,1,s[1]);c.Dot(1,1,1,1,s[4]);}
        else{c.Dot(0,-2,1,4,s[4]);c.Dot(2,-1,1,3,s[2]);c.Dot(0,2,3,1,s[1]);c.Dot(2,2,1,1,s[0]);}
        Mouth(c,skin,mood);
    }
    static void Mouth(Clay c,string skin,int mood)
    {
        var s=skin.Split(' ');
        c.Dot(-1,5,5,1,s[0]);
        if(mood is 1 or 3){c.Dot(-2,4,1,1,s[0]);c.Dot(4,4,1,1,s[0]);}
        c.Dot(0,6,3,1,s[2]);c.Dot(0,7,2,1,s[4]);
    }
    static void Collar(Clay c,string cloth,float drop=5)
    {
        c.Plate(cloth,3,-6,9,-1,10+drop,-4,13+drop,-8,12);
        c.Plate(cloth,2,6,9,1,10+drop,4,13+drop,8,12);
    }

    static void Keeper(Clay c)
    {
        Neck(c,Tan);Shoulders(c,Sage);
        c.Plate(Leather,2,Folds,-7,13,7,13,8,22,-8,22);
        c.Line(-9,11,-7,14,"864c34");c.Line(-8,11,-6,14,"42221f");c.Line(9,11,7,14,"63352a");c.Line(8,11,6,14,"42221f");
        c.Plate(Tan,2,-3,10,4,10,0,15);
        Ears(c,Tan);Face(c,Tan,8.4f,10,5.5f);
        Look(c,Tan,Straw,"3c5a4a",1);
        // Grey-gold sideburns run into a short moustache.
        c.Tube(Straw,-8,-8,1.8f,-8,1,1.4f);c.Tube(Straw,8,-8,1.8f,8,1,1.2f);
        c.Plate(Straw,3,Locks(-1,3),-4,3,0,2,1,3,2,2,6,3,7,6,4,5,1,5,-2,5,-5,6);
        // A flat cap of dark green felt with its peak to the left.
        c.Plate("16211f 26352f 3c4f45 5a6e58 8c9468",2,(x,y)=>(x<-3 && y<-11?1:x>5?-1:0),-9,-9,-8,-13,-3,-16,4,-16,9,-13,10,-8,4,-9,-3,-8);
        c.Plate("16211f 26352f 3c4f45 5a6e58 8c9468",3,-12,-7,-9,-10,1,-10,2,-7,-6,-6);
    }
    static void Smith(Clay c)
    {
        Neck(c,Brown);Shoulders(c,Blue);
        c.Plate(Leather,3,Folds,-8,12,8,12,9,22,-9,22);
        c.Plate(Gold,3,-6,10,7,10,5,13,-4,13);
        c.Ball(1,-15,5,4.5f,Plum,0,(x,y)=>Locks(1)(x,y));
        c.Ball(-8,-2,2.6f,5,Plum);c.Ball(8,-2,2.6f,5,Plum);
        Face(c,Brown,8,9.5f);Look(c,Brown,Plum,"3a2430",0,true);
        c.Plate(Plum,2,Locks(.6f),-9,-4,-9,-11,-4,-15,4,-15,9,-11,9,-4,7,-8,2,-10,-4,-9,-7,-7);
        c.Dot(4,3,2,1,"2a1c24");
    }
    static void Innkeeper(Clay c)
    {
        Neck(c,Tan,4.5f);Shoulders(c,Sage,19,10);
        c.Plate(Cream,2,Folds,-8,13,8,13,10,22,-10,22);
        c.Plate(Cream,3,-8,10,0,13,-3,17,-9,13);c.Plate(Cream,2,8,10,1,13,3,17,9,13);
        c.Tube("4a1420 7c2028 ac3430 d05840 f08c60",-7,9,1.6f,0,12,2,7,9,1.6f);
        Ears(c,Tan,9);Face(c,Tan,9,10.5f,6.5f);
        Look(c,Tan,Umber,"4a3020",1);
        // A round moustache, brushed out.
        c.Plate(Umber,2,Locks(0,3),-6,6,-4,3,0,2,1,3,2,2,6,3,8,6,5,6,1,5,-3,6);
        c.Dot(0,7,3,1,"7c3430");
        c.Tube(Umber,-9,-9,2,-9,1,1.6f);c.Tube(Umber,9,-9,2,9,1,1.4f);
        // Thick hair, combed up and over.
        c.Plate(Umber,2,Locks(.9f),-10,-6,-10,-12,-6,-17,1,-18,8,-16,10,-11,10,-6,8,-9,3,-10,-3,-9,-7,-9);
        c.Plate(Umber,3,Locks(.9f),-8,-11,-5,-16,2,-17,6,-14,0,-12);
    }
    static void Herbalist(Clay c)
    {
        c.Plate(Copper,1,Locks(0),-8,-10,8,-10,10,0,9,8,-10,8,-11,-2);
        Neck(c,Fair,3);Shoulders(c,Teal2,16,12);
        c.Plate(Lilac,3,-7,11,0,14,7,11,8,14,0,18,-8,14);
        Face(c,Fair,7.8f,9.5f,4.5f);Look(c,Fair,Copper,"3c7a5c",1,true);
        // The braid lies over the near shoulder.
        for(int i=0;i<5;i++)c.Ball(-10-(i==1||i==2?1:0),-1+i*4.4f,3.4f-i*.2f,3,Copper,.5f,(x,y)=>x>.2f?-1:0);
        c.Ball(9,-3,2.6f,5.5f,Copper,0,(x,_)=>x>0?-1:0);
        c.Plate(Copper,2,Locks(.9f),-10,-2,-10,-11,-5,-16,3,-16,9,-12,9,-6,6,-9,1,-11,-3,-8,-7,-6);
        c.Plate(Copper,3,Locks(.9f),-8,-9,-5,-14,3,-15,0,-11,-4,-8);
    }
    const string Teal2="0c2830 184648 2a6a66 429084 7cc8a8";
    static void Guard(Clay c)
    {
        Neck(c,Brown,4);Shoulders(c,Navy,18,11);
        c.Ball(-13,16,6,5,Steel);c.Ball(13,16,6,5,Steel,0,(_,_)=>-1);
        c.Plate(Navy,3,-6,9,6,9,5,14,-5,14);c.Plate(Gold,3,-6,13,6,13,5,15,-5,15);
        Ears(c,Brown);Face(c,Brown,8.6f,10.5f,6);Look(c,Brown,Umber,"3a2a2a",2);
        // A shadow of a beard on the jaw.
        foreach(var (x,y) in new[]{(-5,7),(-3,8),(4,8),(-1,9),(2,9),(5,6)})c.Dot(x,y,1,1,"66382f");
        c.Tube(Umber,-8.5f,-7,1.4f,-8.5f,-1,1);c.Tube(Umber,8.5f,-7,1.4f,8.5f,-1,1);
        // A tall cap with a gold band.
        c.Plate("1e2844 34426a 566a94 8094b8 b4c4dc",2,(x,y)=>x<-4?1:x>4?-1:0,-9,-9,-10,-15,-5,-18,4,-18,10,-15,9,-9);
        c.Plate("1e2844 34426a 566a94 8094b8 b4c4dc",3,-9,-15,-4,-18,4,-18,8,-15,0,-14);
        c.Plate(Gold,3,(x,y)=>x>3?-1:0,-10,-10,10,-10,10,-7,-10,-7);
        c.Dot(-1,-10,3,2,"fff4c0");
    }
    static void Baker(Clay c)
    {
        Neck(c,Fair,3.4f);Shoulders(c,Rose,17,12);
        c.Plate(Cream,3,Folds,-7,14,7,14,8,22,-8,22);
        c.Plate(Gold,3,-7,10,0,13,7,10,8,13,0,17,-8,13);
        c.Ball(-8,-1,2.4f,4.5f,Straw);c.Ball(8,-1,2.4f,4.5f,Straw,0,(_,_)=>-1);
        Face(c,Fair,8.2f,9.8f,5.5f);Look(c,Fair,Straw,"5a7a4a",1,true);
        c.Dot(-6,3,2,1,"ee8a68");c.Dot(5,3,2,1,"c8684c");
        // The bonnet: a full crown over a gathered band.
        c.Ball(0,-12,10.5f,7,Cream,0,(x,y)=>(int)MathF.Abs(x*10+20)%5==0 && y>-.3f?-1:0);
        c.Tube(Cream,-9,-7,2,0,-9.5f,2,9,-7,2);
        for(int i=-8;i<=8;i+=4)c.Dot(i,-8-(i==0?1:0),1,2,"9c7650");
    }
    static void Carpenter(Clay c)
    {
        Neck(c,Tan,4.5f);Shoulders(c,Blue,18,10);
        c.Plate(Leather,3,Folds,-7,13,8,13,9,22,-9,22);
        c.Line(-11,11,-8,15,"ac6e46");c.Line(-10,11,-7,15,"63352a");c.Line(11,11,8,15,"864c34");c.Line(10,11,7,15,"42221f");
        Ears(c,Tan,9);Face(c,Tan,8.8f,9,6.5f);
        // The beard covers the jaw and the collar.
        c.Plate(Copper,2,Locks(.35f,3),-10,-3,-7,1,-4,3,1,2,6,3,8,1,10,-3,10,6,6,13,1,15,-5,13,-9,6);
        Look(c,Tan,Copper,"3a5a78",0);
        c.Dot(-3,4,9,1,"c04c22");c.Dot(-2,3,3,1,"ffa552");c.Dot(2,3,3,1,"e97530");c.Dot(-1,5,4,1,"4a1c1c");c.Dot(-1,6,4,2,"c04c22");
        c.Plate(Copper,2,Locks(.7f),-10,-4,-10,-11,-6,-16,0,-15,3,-18,9,-14,10,-4,8,-8,3,-10,-2,-9,-7,-7);
        c.Plate(Copper,3,Locks(.7f),-8,-10,-4,-15,2,-16,5,-13,-1,-11);
    }
    static void Scribe(Clay c)
    {
        foreach(var (x,y,r) in new[]{(-9f,-7f,4.5f),(9f,-7f,4.5f),(-10f,0f,4.5f),(10f,0f,4.5f),(-8f,5f,3.6f),(8f,5f,3.6f)})c.Ball(x,y,r,r,Plum,0,(a,_)=>x>0?-1:0);
        Neck(c,Dark,3);Shoulders(c,"1e1430 35224a 503664 70508a 987ab0",16,12);
        c.Plate(Lilac,3,Folds,-8,11,0,14,8,11,15,16,14,22,0,17,-14,22,-15,16);
        c.Plate(Gold,3,-6,10,0,13,6,10,6,12,0,15,-6,12);
        Face(c,Dark,7.8f,9.5f,4.8f);Look(c,Dark,Plum,"2a1a20",0,true);
        c.Ball(-5,-11,5,4.5f,Plum);c.Ball(5,-11,5,4.5f,Plum,0,(_,_)=>-1);c.Ball(0,-14,6,4.5f,Plum);
        c.Ball(-2,-9.5f,3,2.2f,Plum);c.Ball(3,-9.5f,3,2.2f,Plum);
        // Her pen waits behind the ear.
        c.Line(8,-4,14,-11,"efd49a");c.Line(12,-10,14,-13,"fffaf0");c.Dot(13,-11,2,1,"dcd6d2");
    }
    static void Child(Clay c,string skin,string cloth,string scarf)
    {
        Neck(c,skin,2.6f);Shoulders(c,cloth,14,12);
        c.Plate(scarf,3,Folds,-6,10,0,12,6,10,10,15,9,23,0,21,-9,23,-10,15);
    }
    static void Pigtails(Clay c)
    {
        Child(c,Fair,Teal2,Gold);
        foreach(int d in new[]{-1,1}){
            c.Tube(Copper,(t,s)=>(int)(t*12)%4==0?-1:d>0?-1:0,d*9,-8,3.4f,d*13,0,4,d*12,8,3,d*11,13,1.4f);
            c.Dot(d*9-1,-7,3,2,d<0?"74c4a4":"3c9080");
        }
        Face(c,Fair,8.2f,8.8f,5);Look(c,Fair,Copper,"3a7a6a",1,true,true);
        foreach(var (x,y) in new[]{(-5,2),(-3,3),(-6,4),(5,3),(6,2)})c.Dot(x,y,1,1,"d98a5a");
        c.Plate(Copper,2,Locks(.2f),-9,-2,-9,-10,-5,-15,0,-16,5,-15,9,-10,9,-2,7,-6,4,-7,1,-6,-3,-7,-7,-5);
        c.Plate(Copper,3,Locks(.2f),-7,-9,-4,-14,0,-14,-1,-9);
        c.Line(1,-15,1,-9,"8a2f20");
    }
    static void Satchel(Clay c)
    {
        Child(c,Dark,"5a2a18 84431e b0662a d68f40 f4bc6a",Teal2);
        c.Dot(-1,13,3,2,"ecb84c");c.Dot(-1,13,1,1,"ffe490");
        Ears(c,Dark,8.2f);Face(c,Dark,8,8.8f,5);Look(c,Dark,Plum,"3a2024",0,false,true);
        c.Plate(Plum,2,Locks(.5f,3),-9,-3,-9,-10,-5,-14,-1,-15,2,-17,6,-14,9,-10,9,-3,8,-7,4,-9,-3,-9,-7,-7);
    }
    static void Bob(Clay c)
    {
        c.Plate(Plum,1,Locks(0),-11,-8,11,-8,11,7,8,8,-8,8,-11,7);
        Child(c,Brown,Rose,Cream);
        Face(c,Brown,7.6f,8.8f,4.6f);Look(c,Brown,Plum,"3a2024",1,true,true);
        c.Plate(Plum,2,Locks(0),-11,6,-11,-9,-6,-15,4,-16,10,-10,11,6,8,6,7,-4,4,-6,-2,-6,-7,-5,-7,6);
        c.Ball(-5,-12,3,1.6f,Rose,.4f);
    }
    static void Cap(Clay c)
    {
        Child(c,Fair,Blue,Gold);
        Ears(c,Fair,8.2f);Face(c,Fair,8,8.8f,5);Look(c,Fair,Straw,"3a5a8a",1,false,true);
        c.Tube(Straw,-8,-8,2,-8,-2,1.6f);c.Tube(Straw,-6,-8,1.4f,-3,-6.5f,1.2f);c.Tube(Straw,8,-8,1.6f,8,-3,1.2f);
        c.Ball(0,-11,10,6.5f,Blue,0,(x,y)=>MathF.Abs(x-y*.2f)<.06f?-1:0,.55f);
        c.Plate(Blue,2,(x,y)=>x>10?-1:0,-9,-9,8,-9,15,-6,14,-4,7,-6,-9,-6);
        c.Dot(-1,-18,3,2,"94c4e0");
    }
    static void Tailor(Clay c)
    {
        Neck(c,Fair,3);Shoulders(c,Rose,16,12);
        c.Plate(Teal2,3,Folds,-6,12,6,12,8,22,-8,22);
        c.Plate(Cream,3,-7,10,0,13,7,10,8,13,0,16,-8,13);
        foreach(int d in new[]{-1,1})for(int i=0;i<3;i++)c.Ball(d*(9-i*.4f),-4+i*4,3.2f,3,Umber,0,(x,_)=>d>0?-1:0);
        Face(c,Fair,7.8f,9.5f,4.6f);Look(c,Fair,Umber,"5a3a24",0,true);
        // A high roll of hair, held by two pins.
        c.Plate(Umber,2,Locks(.5f),-9,-4,-9,-11,-4,-14,4,-14,9,-11,9,-4,6,-8,1,-10,-5,-8);
        c.Ball(0,-15,6.5f,4.5f,Umber,0,(x,y)=>MathF.Abs(x+y*.4f)<.12f?-1:0);
        c.Line(5,-17,10,-14,"dce6ea");c.Dot(10,-14,2,2,"ec90a0");c.Line(6,-13,11,-11,"a2b2c0");c.Dot(11,-11,1,2,"ffe490");
    }
    static void Fisherman(Clay c)
    {
        Neck(c,Brown,4);Shoulders(c,Blue,17,11);
        c.Plate(Gold,2,-7,9,0,12,7,9,8,12,0,16,-8,12);
        c.Tube(Leather,-12,13,1.5f,4,22,1.5f);
        Ears(c,Brown);Face(c,Brown,8.4f,9.5f,5.5f);
        c.Plate(Straw,2,Locks(.2f,3),-9,-2,-7,2,-3,4,1,3,5,4,8,2,9,-2,9,5,5,10,1,12,-4,10,-8,5);
        Look(c,Brown,Straw,"4a7a8c",3);
        c.Dot(-2,4,7,1,"c8a254");c.Dot(-1,5,4,1,"3d1e26");c.Dot(-1,6,4,1,"9c7a3c");
        // Ochre oilskin. The brim shades the brow and droops on the right.
        c.Plate(Gold,2,(x,y)=>x<-3?1:x>4?-1:0,-8,-8,-7,-14,-2,-17,4,-16,8,-12,9,-8);
        c.Plate(Gold,3,(x,y)=>x>5?-1:y>-7?-1:0,-15,-9,-9,-10,8,-10,15,-6,16,-4,8,-6,-2,-7,-10,-6);
        c.Tube(Leather,-8,-10,1,0,-10.5f,1,8,-10,1);
    }
    static void Elder(Clay c)
    {
        Neck(c,Fair,3);Shoulders(c,"2a1a34 442c4e 664470 8c6494 b890b8",15,12);
        c.Plate(Lilac,2,Folds,-8,11,0,14,8,11,15,16,14,22,0,18,-14,22,-15,16);
        c.Ball(0,15,2,2,Gold);
        c.Ball(-9,1,3.4f,4,Snow);c.Ball(9,1,3.4f,4,Snow,0,(_,_)=>-1);
        Face(c,Fair,7.8f,9.5f,5);Look(c,Fair,Snow,"5a6a8a",3,true);
        // Lines beside the eyes and round the smile.
        foreach(var (x,y) in new[]{(-6,-1),(-6,1),(-5,2),(6,1),(-3,4),(5,4),(-2,-8),(-1,-8),(2,-8),(3,-8)})c.Dot(x,y,1,1,"d98a5a");
        c.Plate(Snow,2,Locks(.7f),-9,-3,-9,-10,-4,-14,3,-14,9,-10,9,-3,6,-8,0,-10,-5,-8);
        c.Ball(1,-15,5.5f,4,Snow,0,(x,y)=>MathF.Abs(x*.8f+y)<.14f?-1:0);
        c.Line(5,-13,9,-17,"ecb84c");
    }
    static void Courier(Clay c)
    {
        Neck(c,Tan,3.6f);Shoulders(c,"5a2a18 84431e b0662a d68f40 f4bc6a",17,12);
        c.Plate(Blue,2,Folds,-8,12,8,12,9,22,-9,22);
        Collar(c,Blue,3);
        Ears(c,Tan);Face(c,Tan,8.2f,10,5);Look(c,Tan,Umber,"3a5a5a",1);
        c.Tube(Umber,-8,-8,2,-8,0,1.4f);c.Tube(Umber,8,-8,1.8f,8,0,1.2f);
        c.Plate(Umber,2,-7,-6,-7,-9,3,-9,-2,-7,-4,-5);
        // A soft teal cap pulled to one side.
        c.Ball(1,-12,10,5.5f,Teal2,.14f,(x,y)=>(int)MathF.Abs(x*8+y*3+20)%5==0?-1:0);
        c.Tube(Teal2,(_,_)=>1,-9,-8,1.8f,0,-9.5f,1.8f,9,-8,1.8f);
        c.Ball(-3,-17,2,1.8f,Teal2,0,(_,_)=>1);
    }
    static void Watchwoman(Clay c)
    {
        c.Tube(Umber,8,-6,3,10,3,2.8f,8,10,1.6f);
        Neck(c,Tan,3);Shoulders(c,"142c3a 22485a 35697c 4e8ca0 80b8c4",17,12);
        c.Ball(-13,16,6,5,Steel);c.Ball(13,16,6,5,Steel,0,(_,_)=>-1);
        c.Plate(Teal2,3,-6,10,6,10,5,14,-5,14);c.Dot(-5,13,10,1,"7cc8a8");
        Face(c,Tan,8,9.6f,4.8f);Look(c,Tan,Umber,"3c6a5c",2,true);
        c.Tube(Umber,-8,-8,2,-8.5f,1,1.4f);
        c.Plate("1e2c44 34486a 547094 7c98b4 b0c8d4",2,(x,y)=>x<-3?1:x>4?-1:0,-9,-9,-9,-14,-3,-17,5,-17,10,-13,9,-8);
        c.Plate(Teal2,3,(x,_)=>x>3?-1:0,-10,-10,10,-9,10,-6,-10,-7);
        // The plume bends back over the crown.
        c.Tube("14484a 1e7470 34a898 62d8bc b4fce0",(t,s)=>(int)(t*14)%3==0?-1:0,-8,-9,1.4f,-9,-14,2.8f,-5,-18,2.4f,1,-18,1.2f);
    }
    static void Watcher(Clay c)
    {
        const string oil="0c1216 18221f 28362f 3c4d42 5e705c",Skin="4e3234 7a5648 a88068 cda084 e6c4a4";
        // The cowl stands wide of the head and hangs to the shoulders.
        Shoulders(c,oil,18,10);
        c.Plate(oil,1,Folds,-13,10,-13,-9,-9,-15,-3,-18,4,-18,10,-14,13,-8,13,10,8,14,-8,14);
        c.Plate("08070e 0d0b14 120f1b 1a1624 241f30",1,-9,8,-9,-8,-5,-12,5,-12,9,-8,9,8,4,11,-4,11);
        Neck(c,Skin,3);
        Face(c,Skin,7.2f,9.5f,4);
        Look(c,Skin,Plum,"3a3444",3);
        // One green eye.
        c.Dot(2,-4,5,4,"3a3444");c.Dot(3,-3,3,2,"62d060");c.Dot(4,-3,1,2,"d8ffa8");
        c.Dot(6,0,1,4,"a07a66");c.Dot(3,1,1,1,"6a4a42");
        c.Tube(oil,(_,_)=>1,-9,9,2,-10,-7,2.2f,-6,-13,2.2f,0,-14.5f,2,6,-13,2,10,-7,2,9,9,2);
        for(int i=0;i<5;i++)c.Dot(-9+i*4,-12-(2-Math.Abs(i-2))*2,1,3,"5e705c");
        c.Plate(Wool,3,Folds,-8,10,0,12,8,10,9,13,1,16,-9,13);
        c.Dot(3,14,2,4,"c02c38");c.Dot(4,15,1,4,"8c1a2c");
    }
    static void Hooded(Clay c)
    {
        Shoulders(c,"140d20 241832 3a2848 564064 7c6488",19,9);
        c.Plate(Gold,2,(x,y)=>x>2?-1:0,-9,10,0,15,9,10,10,13,0,19,-10,13);
        c.Plate("140d20 241832 3a2848 564064 7c6488",2,(x,y)=>(x<-6?1:x>5?-1:0)+((int)MathF.Abs(x*.7f+y*.4f+40)%6==0?-1:0),
            -12,11,-12,-6,-8,-13,-2,-17,3,-18,8,-13,12,-6,12,11,5,14,-5,14);
        // Nothing can be seen inside.
        c.Plate("040308 06050c 090712 0e0b1a 171228",2,(x,y)=>y>4?-1:x>2?-1:0,-8,7,-8,-5,-4,-11,1,-13,5,-11,8,-5,8,7,3,11,-3,11);
        c.Line(-9,7,-9,-5,"a08aa8");c.Line(-9,-5,-5,-12,"a08aa8");c.Line(-5,-12,1,-14,"7c6488");
    }
    static void Traveller(Clay c)
    {
        Neck(c,Fair,3.4f);Shoulders(c,Leather,16,12);
        // The red cloak is thrown over both shoulders.
        c.Plate(Wool,2,Folds,-6,9,0,13,6,9,14,13,18,22,9,22,3,16,-3,16,-9,22,-18,22,-14,13);
        c.Plate(Gold,3,-2,13,2,13,2,17,-2,17);c.Dot(-1,14,1,1,"fffbe0");
        Ears(c,Fair);Face(c,Fair,8,9.6f,4.8f);Look(c,Fair,Umber,"3a5a6a",0);
        const string hair="2e161c 54291f 82462a b8703a f0ae5c";
        c.Tube(hair,-8.4f,-9,2,-8.6f,-2,1.3f);c.Tube(hair,8.4f,-9,2,8.6f,-2,1.2f);
        c.Plate(hair,2,Locks(.6f),-10,-5,-11,-10,-9,-14,-6,-15,-5,-18,-1,-16,2,-18,5,-16,9,-15,10,-11,11,-8,9,-5,7,-9,4,-7,2,-10,-1,-7,-4,-10,-7,-6);
        foreach(var (x,y) in new[]{(-7,-12),(-3,-14),(1,-15),(5,-13),(-5,-10),(0,-11)}){c.Line(x,y,x+1,y+2,"f0ae5c");}
    }

    /// <summary>Things that speak have no walking sprite. Each gets a small carving, or null for a stranger.</summary>
    public static Image Thing(string name)
    {
        var c=new Clay(48,48,20);
        const string stone="25233a 403e58 66627c 8a8499 b6b0c2",timber="2a1814 4a2f25 6b4530 8f5f3e b98456",iron="1c1a26 34333f 545462 7c7c8a b4b4bc";
        switch(name){
            case "Letter":
                // A folded sheet, closed with red wax.
                const string sheet="7a5238 b88850 dcb676 efd49a fff0c4";
                c.Plate(sheet,2,(x,y)=>x>12?-1:0,-15,-9,15,-9,15,11,-15,11);
                c.Plate(sheet,1,-14,10,-2,0,2,0,14,10);
                c.Plate(sheet,3,(x,y)=>y>0?-1:0,-15,-9,15,-9,2,4,-2,4);
                c.Line(-14,9,-4,1,"efd49a");c.Line(14,9,4,1,"b88850");
                c.Ball(0,4,4.6f,4.4f,"4a1220 7d2430 a83040 c4414a f08a78");
                c.Dot(-2,2,2,1,"f08a78");c.Dot(3,8,2,2,"7d2430");
                break;
            case "Voice inside":
                // A shut door with one line of light under it.
                c.Plate(stone,2,(x,y)=>((int)(y+60)%6==0?-1:0)+(x>0?-1:0),-20,-20,20,-20,20,20,-20,20);
                c.Plate(timber,2,(x,y)=>(int)(x+61)%6==0?-2:(int)(x*5+y+99)%13==0?-1:x<-6?1:x>7?-1:0,-11,16,-11,-10,-7,-15,0,-17,7,-15,11,-10,11,16);
                foreach(int y in new[]{-9,7}){
                    c.Plate(iron,2,-11,y,6,y,9,y+1.5f,6,y+3,-11,y+3);
                    foreach(int x in new[]{-8,-2,4})c.Dot(x,y+1,1,1,"b4b4bc");
                }
                c.Ball(7,1,2.4f,2.4f,iron);c.Dot(7,1,1,1,"1c1a26");
                c.Dot(-11,15,23,1,"ffe9a0");c.Dot(-12,16,25,2,"e8a24c");c.Dot(-9,18,19,1,"8f5a30");
                break;
            case "Inscription" or "Memory":
                // A worn stone, chipped at one corner.
                string cut=name=="Memory"?"9fe0ea":"25233a",below=name=="Memory"?"4a8a9c":"9a94ac";
                c.Plate("1a2a26 2a4434 3f6444 5c8450 86a864",2,Folds,-18,13,-9,11,2,12,12,11,18,14,18,22,-18,22);
                c.Plate(stone,1,-9,-12,-4,-16,7,-16,13,-10,13,14,-9,14);
                c.Plate(stone,2,(x,y)=>x<-9?1:x>6?-1:(int)MathF.Abs(x*3+y*7)%41==0?-1:0,-12,-11,-7,-15,3,-15,6,-12,9,-11,10,14,-12,14);
                for(int i=0;i<5;i++)for(int x=0;x<(i%2==0?13:10);x++){
                    if((x+i*2)%5==4)continue;
                    c.Dot(x-8,-8+i*4+(x+i)%5/3,1,2,cut);c.Dot(x-7,-6+i*4+(x+i)%5/3,1,1,below);
                }
                c.Line(6,-12,3,-6,"403e58");c.Line(3,-6,5,-2,"403e58");
                c.Ball(-9,12,4,2.4f,"1a2a26 2a4434 3f6444 5c8450 86a864");c.Ball(8,13,3,2,"1a2a26 2a4434 3f6444 5c8450 86a864");
                break;
            case "Forge":
                // An anvil with a hot bar across it.
                c.Plate(timber,1,(x,y)=>(int)(x+40)%5==0?-1:0,-9,11,9,11,11,22,-11,22);
                c.Plate(iron,1,-4,2,5,2,5,7,9,11,-8,11,-4,7);
                c.Plate(iron,2,(x,y)=>y<-1?1:0,-17,-3,-9,-5,14,-5,14,0,8,3,-6,3,-11,0);
                c.Line(-9,-4,13,-4,"dcdce0");
                c.Plate("7c2018 c23c1c ff7a24 ffb048 fff0a8",3,-5,-8,11,-10,12,-7,-4,-5);
                c.Line(-3,-7,8,-8,"fff6c8");
                foreach(var (x,y,hot) in new[]{(-8,-12,1),(-3,-15,0),(3,-13,1),(8,-16,0),(13,-13,1),(-11,-8,0),(6,-18,0)}){c.Dot(x,y,1,1,hot==1?"ffe9a0":"ff9d3c");if(hot==1)c.Dot(x-1,y+1,1,1,"c85a24");}
                c.Dot(-6,1,3,1,"c85a24");c.Dot(4,1,5,1,"8a4a30");
                break;
            case "Hollow tree":
                // The hole in the trunk looks back.
                const string bark="1e1416 3a2824 53392f 6b4c3c 8f6a50";
                c.Plate(bark,2,(x,y)=>{float lane=x+2*MathF.Sin(y*.3f+x*.2f);int k=(int)(lane+60)%5;return (k==0?-2:k==1?1:0)+(x>9?-1:0);},-21,-21,21,-21,21,21,-21,21);
                c.Tube(bark,(t,s)=>s>.2f?-1:0,-10,18,2.6f,-12,4,2.8f,-10,-8,2.6f,-3,-14,2.4f,5,-14,2.2f,11,-7,2.4f,12,5,2.6f,10,18,2.4f);
                c.Plate("08070f 0c0a15 12101c 1a1626 241e32",1,-9,18,-10,4,-8,-7,-3,-12,4,-12,9,-6,10,5,8,18);
                foreach(int x in new[]{-5,5}){
                    c.Ball(x,-1,4.2f,3.6f,"0e4a44 1f8a74 48c8a4 8affd8 dcfff2",0,(_,_)=>1);
                    c.Dot(x,-3,1,5,"0c0a16");c.Dot(x-2,-3,1,1,"ffffff");c.Dot(x-1,3,3,1,"14463f");
                }
                break;
            case "Willowbrook":
                // The first house of the village, with its lamps lit.
                c.Plate("1a3a30 28583c 3f7a48 62984e 90ba62",2,Folds,-22,11,-8,9,8,10,22,12,22,22,-22,22);
                c.Plate(stone,2,6,-15,10,-15,10,-6,6,-6);
                c.Plate(Cream,2,(x,y)=>x>1?-1:0,-10,-3,10,-3,10,12,-10,12);
                foreach(int x in new[]{-10,-1,9})c.Dot(x,-1,2,13,"6b4530");c.Dot(-10,4,20,1,"6b4530");
                c.Plate("541c20 7c2a26 a43c2e c4553a e88858",2,(x,y)=>((int)(y+60)%4==0?-1:0)+((int)(x+y/4*3+60)%5==0?-1:0)+(x>2?-1:0),-15,0,-4,-14,4,-14,15,0);
                c.Dot(-7,0,5,4,"4a2f25");c.Dot(-6,0,3,3,"ffe9a0");c.Dot(-6,2,3,1,"f0b04c");c.Dot(4,0,5,4,"4a2f25");c.Dot(5,0,3,3,"ffe9a0");c.Dot(5,2,3,1,"f0b04c");
                c.Plate(timber,2,-3,5,3,5,3,12,-3,12);c.Dot(1,8,1,1,"ecb84c");
                c.Plate("7a5238 a87a4c cfa870 e6c890 f4e0b4",2,-3,12,3,12,6,20,-5,20);
                c.Dot(8,-18,2,2,"8a8499");c.Dot(9,-20,3,2,"66627c");
                break;
            default: return null;
        }
        return c.Bake();
    }
}
