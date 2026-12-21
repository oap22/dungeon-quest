using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void RiverDetails();
    partial void ThirdDetails();
    partial void FourthDetails();
    partial void FifthDetails();
    partial void SecretDetails();
    Canvas hallLight;
    string lightSource;
    void LightMasonry()
    {
        string door=visit.Temple.Door;
        if(lightSource!=door){
            lightSource=door;
            hallLight??=new();
            var tint=new Color(door switch{
                "grove" or "thorncourt"=>"97d68a",
                "undertow" or "blackwake"=>"6cd1cc",
                "tomb" or "khepra"=>"f1c27a",
                "reach" or "crystalabyss"=>"92cfff",
                _=>"f58950"
            });
            var shade=new Color("0f1020");
            var grain=new Random(172);
            for(int y=View.Top;y<View.Bottom;y++)for(int x=View.Left;x<View.Right;x++){
                float edge=Math.Min(Math.Min(x-View.Left,View.Right-1-x),Math.Min(y-View.Top,View.Bottom-1-y));
                float recess=Math.Max(0,1-Math.Abs(edge-52)/23);
                float beam=(x-y*.29f-104)/40;
                float strength=Math.Max(0,1-beam*beam)*Math.Max(0,1-y/230f);
                var pixel=strength>0?tint:shade;
                pixel.A=(float)grain.NextDouble()*.042f+(strength>0?.17f*strength:.34f*recess);
                hallLight.SetPixel(x,y,pixel);
            }
        }
        frame.Blend(hallLight);
        for(int i=0;i<18;i++){
            int y=48+(i*37+(int)(clock*4))%103;
            if(Math.Sin(clock+i)>.2)Box(117+y*3/10+(i*17)%27,y,1,1,"b39b76");
        }
    }

    void DrawHall()
    {
        var hall=visit.Chamber;
        bool wood=visit.Temple.Door=="grove";
        frame.Fill(new Color(wood?"101826":"190f1e"));
        var random=new Random(hall.X*73+hall.Y*971);
        for(int y=Arena.Top-20;y<Arena.Bottom+24;y+=15)for(int x=Arena.Left-22+(y%2)*12;x<Arena.Right+10;x+=25){
            Box(x,y,25,15,wood?"203338":"291e30");
            Box(x+1,y+1,24,12,wood?random.Next(2)==0?"405451":"425953":random.Next(2)==0?"564048":"483440");
            Box(x+1,y+1,23,1,wood?"647564":"785450");
            for(int j=0;j<4;j++)Box(x+random.Next(21),y+random.Next(3,12),3,1,wood?"364743":"3b2b37");
        }
        for(int side=0;side<2;side++){
            int x=side==0?Arena.Left-36:Arena.Right+1;
            for(int y=View.Top;y<View.Bottom;y+=18){
                Box(x,y,36,17,"201e2b");
                Box(x+3,y,29,14,wood?"3b4745":"563844");
                Box(x+4,y,25,2,wood?"798266":"99614b");
                Box(x+5,y+5,3,8,wood?"596456":"835241");
                if(wood)Oval(x+15+(int)(Math.Sin(y)*12),y,11,9,"245044");
                else Box(x+16,y,4,18,"ce6939");
            }
            for(int a=Arena.Left-32;a<Arena.Right+32;a+=36){
                int b=side==0?Arena.Top-44:Arena.Bottom+2;
                Box(a,b,36,34,"171a27");
                Box(a+1,b+2,33,26,wood?"3b4642":"533944");
                Box(a+2,b+2,32,3,wood?"7d8661":"a26951");
                Box(a+4,b+7,27,16,wood?"2c3739":"392936");
                if(wood)for(int j=0;j<6;j++)
                    Oval(a+random.Next(35),b+random.Next(28),6,4,j%2==0?"2b5846":"366d4d");
            }
        }
        LightMasonry();
        void Passage(string id,int x,int y,int w,int h){
            if(id=="")return;
            Box(x,y,w,h,"161425");
            bool open=visit.PassageOpen(id);
            for(int j=0;j<5;j++){
                int a=x+(w>h?j*11:0),b=y+(w>h?0:j*10);
                Box(a,b,w>h?9:w,w>h?h:8,open?"5a4c47":"723b36");
                Box(a,b,w>h?2:w,w>h?h:2,open?"96836b":"eda557");
            }
            if(!open){Box(x+w/2-6,y+h/2-8,12,15,"2c1f26");Box(x+w/2-4,y+h/2-3,8,8,"d8aa5e");}
        }
        Passage(visit.Current.West,Arena.Left-40,120,41,50);
        Passage(visit.Current.East,Arena.Right,120,41,50);
        Passage(visit.Current.North,213,Arena.Top-52,54,52);
        Passage(visit.Current.South,213,Arena.Bottom,54,36);
        RiverDetails();
        ThirdDetails();
        FourthDetails();
        FifthDetails();
        SecretDetails();
        if(visit.Available){
            Oval(240,131,19,8,"282332");
            Box(225,116,30,15,"564241");Box(223,114,34,5,"ae8754");
            int y=100+(int)(Math.Sin(clock*3)*2);
            if(hall.Gear!="")ItemIcons.Draw(frame,hall.Gear,240,y);
            else if(hall.Object=="Map")ItemIcons.Draw(frame,"map",240,y);
            else{
                Oval(240,y,8,11,"7d4b39");
                Oval(240,y-2,6,9,wood?"54efbc":"ffa32e");
                Oval(239,y-4,3,5,"fffedf");
            }
        }
        if(visit.heart is V h){
            int x=(int)h.X,y=(int)h.Y-10;
            Oval(x-3,y,4,4,"fa4c52");Oval(x+3,y,4,4,"fa4c52");
            for(int j=0;j<7;j++)Box(x-6+j,y+j,13-2*j,1,"ee4349");
        }
        Hero();
        if(visit.Hero.Fight.Shot is Bolt bolt){
            int a=(int)bolt.Position.X,b=(int)bolt.Position.Y-19;
            Oval(a,b,9,9,"47253c");Oval(a,b,7,7,bolt.Reflected?"63efff":"ff9c43");Oval(a,b,4,4,"fff9cd");
        }
        DrawHealth();
        int width=Width(hall.Name);
        Box(234-width/2,Head(6),width+12,15,"191423");
        Label(hall.Name,240-width/2,Head(10),"gold");
    }
}
