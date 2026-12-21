using System;
using System.Collections.Generic;
using System.Linq;

// Things that stand on a hall floor. They are drawn live, so a visitor can pass behind them.
public partial class Room
{
    /// <summary>Everything upright in the hall, with the line on the floor that sorts it.</summary>
    List<(float Y,Action Draw)> Furniture()
    {
        var things=new List<(float,Action)>();
        if(visit.HoardAt is System.Numerics.Vector2 chest)things.Add((chest.Y+8,()=>GoldChest((int)chest.X,(int)chest.Y+9,visit.HoardOpen,visit.Hero.Fight.Cleared)));
        if(visit.Chamber.Object=="Thorns")things.Add((visit.Brambles?172:0,ThornWall));
        else if(visit.Furnished)things.Add((135,()=>Mechanism(visit.Chamber.Object,visit.Has(visit.Chamber.Object))));
        else if(visit.Available)things.Add((133,Offering));
        return things;
    }

    // Low plinth: a lit slab on a shaded drum, with a pool of light around it.
    void Offering()
    {
        bool wood=visit.Temple.Door=="grove";
        var find=visit.Here;
        bool great=find.Kind!=Visit.FindKind.Act;
        frame.Glow(240,130,58,30,Canvas.Ink(wood?"9be8a8":"ffcf8a"),great?.3f:.2f);
        frame.Contact(243,132,25,8,.5f);
        Oval(240,129,20,7,"241c2b");Box(222,117,37,12,"5a4a50");Box(222,117,9,12,"7a6664");Box(249,117,10,12,"40343f");
        Oval(240,128,18,5,"4a3d47");Box(222,127,37,2,"3a2f3a");
        Oval(240,117,20,7,"2f2430");Oval(240,116,19,6,"a98a66");Oval(239,115,16,4,"c9aa7c");
        int y=100+(int)(Math.Sin(clock*3)*2);
        if(great)for(int i=0;i<8;i++){
            // Slow sparks mark an item or a boon.
            float turn=clock*.9f+i*MathF.Tau/8;
            Box(240+(int)(21*MathF.Cos(turn)),y+(int)(9*MathF.Sin(turn)),i%2==0?2:1,i%2==0?2:1,i%2==0?"fff3b8":"ffd25e");
        }
        frame.Glow(240,y,24,22,Canvas.Ink("ffe2a0"),.3f);
        string icon=visit.Chamber.Gear!="" && find.Kind!=Visit.FindKind.Boon?visit.Chamber.Gear:find.Icon;
        ItemIcons.Draw(frame,icon,240,y);
    }

    void Flames(int x,int y,int width,int height)
    {
        frame.Glow(x,y-height/2,width*3,height*2,Canvas.Ink("ff9a3c"),.42f);
        for(int i=-width;i<=width;i+=2){
            float reach=1-Math.Abs(i)/(width+1f);
            int tall=(int)(height*reach*(.75f+.25f*MathF.Sin(clock*11+i*1.9f)))+2;
            Box(x+i,y-tall,2,tall,"d8482a");
            Box(x+i,y-tall*2/3,2,tall*2/3,"ff9a3c");
            if(Math.Abs(i)<width*2/3)Box(x+i,y-tall/3,2,tall/3,"fff0a8");
        }
        for(int i=0;i<4;i++){
            float rise=(clock*.8f+i*.27f)%1;
            Box(x+(int)(MathF.Sin(clock*3+i*2)*width*.7f),y-height-(int)(rise*14),1,2,rise<.5f?"ffd27a":"d8693a");
        }
    }
    void Cog(int x,int y,int radius,float turn,bool lit)
    {
        for(int i=0;i<10;i++){
            float a=turn+i*MathF.Tau/10;
            int u=x+(int)MathF.Round(MathF.Cos(a)*radius),v=y+(int)MathF.Round(MathF.Sin(a)*radius);
            Box(u-2,v-2,5,5,"1b131b");Box(u-1,v-1,3,3,"b57a48");
        }
        Oval(x,y,radius,radius,"1b131b");Oval(x,y,radius-1,radius-1,"8f5a3a");Oval(x-1,y-1,radius-3,radius-3,"b57a48");Oval(x,y,radius-5,radius-5,"2a1d26");
        for(int i=0;i<3;i++){
            float a=turn+i*MathF.PI/3;
            int u=(int)(MathF.Cos(a)*(radius-4)),v=(int)(MathF.Sin(a)*(radius-4));
            Stroke(x-u,y-v,x+u,y+v,2,"d39a5c");
        }
        Oval(x,y,3,3,"1b131b");Oval(x,y,2,2,lit?"8be4d0":"ffd48a");
    }

    void Mechanism(string kind,bool done)
    {
        const int x=240;
        switch(kind){
            case "Fountain":
                frame.Contact(x+3,134,36,9,.5f);
                Oval(x,130,33,10,"1b1a26");Oval(x,129,32,9,"4d5a56");Box(x-32,120,65,9,"4d5a56");Box(x-32,120,16,9,"7d8a78");Box(x+17,120,16,9,"36423f");
                for(int i=-28;i<=28;i+=8)Box(x+i,121,1,9,"323d3b");
                Oval(x,120,33,10,"1b1a26");Oval(x,119,32,9,"93a08a");Oval(x,120,28,7,"1f4652");Oval(x,120,27,6,"3f8f9c");Oval(x-3,119,20,4,"63bcbc");
                for(int i=0;i<3;i++){float r=(clock*.6f+i/3f)%1;int w=(int)(8+16*r);Box(x-w,120-(int)(3*r),3,1,"c4f2ea");Box(x+w-3,120+(int)(3*r),3,1,"c4f2ea");}
                Box(x-5,98,11,22,"1b1a26");Box(x-4,99,9,20,"6f7d70");Box(x-4,99,3,20,"a3b096");Box(x+3,99,2,20,"4a5650");
                Oval(x,98,12,4,"1b1a26");Oval(x,97,11,3,"93a08a");Oval(x,97,8,2,"63bcbc");
                for(int i=0;i<16;i++){
                    float p=(clock*1.3f+i/16f)%1;
                    int way=i%2==0?-1:1;
                    Box(x+way*(int)(5+17*p),(int)(95-14*p*(1-p)*2+24*p*p),2,2,p<.5f?"e4fff6":"97d9d2");
                }
                break;
            case "Inscription":
                frame.Contact(x+4,134,28,8,.55f);frame.CastBlock(x-22,133,44,8,13);
                Oval(x,133,26,6,"241f2b");Oval(x,131,25,5,"5f6257");
                for(int j=0;j<42;j++){
                    int half=j<7?15+j:22,b=90+j;
                    Box(x-half-1,b,half*2+3,1,"17141f");Box(x-half,b,half*2+1,1,j<2?"b6b49a":"7b7b6d");
                    Box(x-half,b,3,1,"a9a88e");Box(x+half-4,b,5,1,"55564f");
                }
                // The cut letters hold a little light. A small flame stands at each end.
                string cut=done?"ffd98a":"f0e2a8";
                for(int row=0;row<4;row++)for(int i=0;i<6;i++){
                    int w=2+(row*5+i*3)%4,a=x-17+i*6;
                    Box(a,102+row*6,w,2,"34332f");Box(a,102+row*6,w,1,cut);
                }
                foreach(int side in new[]{-10,10}){Box(x+side-1,95,3,3,"ffb24a");Box(x+side,93,1,3,"fff0a8");}
                foreach(var (a,b) in new[]{(-22,126),(-19,129),(-23,122),(18,130),(21,128)}){Box(x+a,b,5,3,"2f5038");Box(x+a,b,4,1,"6f9a50");}
                frame.Glow(x,112,26,24,Canvas.Ink("ffe6a0"),.16f+.05f*MathF.Sin(clock*2));
                break;
            case "West brazier":case "East brazier":
                frame.Contact(x+2,135,19,6,.55f);
                foreach(int side in new[]{-1,1})Stroke(x+side*7,118,x+side*13,134,4,"1b131b");
                Stroke(x,118,x,136,4,"1b131b");
                foreach(int side in new[]{-1,1})Stroke(x+side*7,118,x+side*13,134,2,side<0?"9a8578":"5a4a4c");
                Stroke(x,118,x,136,2,"7a6860");
                for(int j=0;j<13;j++){
                    int half=17-j*j/16;
                    Box(x-half-1,107+j,half*2+3,1,"1b131b");Box(x-half,107+j,half,1,"8f7566");Box(x,107+j,half+1,1,"57464a");Box(x-half,107+j,4,1,"c2a383");
                }
                Oval(x,107,18,5,"1b131b");Oval(x,106,17,4,"c2a383");Oval(x,107,14,3,done?"b8431f":"2a2228");
                for(int i=0;i<7;i++)Box(x-12+i*4,105+i%3,3,2,done?i%2==0?"ffd27a":"ff8a3c":i%2==0?"4a3a38":"35292d");
                if(done)Flames(x,107,12,22);
                break;
            case "Water release":
                frame.Contact(x+3,134,42,8,.5f);
                Box(x-37,126,75,9,"1b131b");Box(x-36,127,73,7,done?"3f7f88":"6a4a48");Box(x-36,127,73,2,done?"8fd8d6":"a57a68");
                foreach(int side in new[]{-25,25}){
                    Box(x+side-4,117,9,12,"1b131b");Box(x+side-3,118,7,10,"7a5a50");
                    Cog(x+side,110,14,done?clock*.5f:0,done);
                }
                Box(x-5,112,11,16,"1b131b");Box(x-4,113,9,14,"b7a184");Oval(x,117,4,4,"2a1d26");
                Stroke(x,117,x+(done?3:-3),114,1,done?"8be4d0":"ff7a4a");
                if(done)for(int i=0;i<10;i++){float p=(clock*1.4f+i*.1f)%1;Box(x-34+i*7,134+(int)(p*4),2,3,"b9f0ea");}
                break;
            case "Heavy switch":
                frame.Contact(x+3,134,38,8,.5f);
                Box(x-34,121,69,14,"1b131b");Box(x-33,122,67,12,"5c464a");Box(x-33,122,67,2,"8f7270");
                for(int i=-28;i<=28;i+=14){Box(x+i-1,127,3,3,"2a1d26");Box(x+i-1,127,2,1,"d9b98a");}
                // The plate stands proud until a hammer drives it home.
                int press=done?0:10;
                Box(x-25,113-press,51,10+press,"1b131b");Box(x-24,114-press,49,8+press,done?"4a8878":"8a5230");
                Box(x-24,114-press,49,6,done?"8fd8bc":"d08a4c");Box(x-24,114-press,49,1,done?"c8f5de":"ffc98a");
                if(!done){
                    Box(x-4,107,9,2,"5a2c22");Box(x-1,103,3,8,"5a2c22");
                    for(int i=0;i<4;i++)Box(x-20+i*13,118,2,2,"ffd48a");
                }
                break;
            case "Chain":
                frame.Contact(x+3,134,38,8,.5f);
                Box(x-34,128,69,7,"1b131b");Box(x-33,129,67,5,"6a4a48");Box(x-33,129,67,1,"a57a68");
                foreach(int side in new[]{-29,24}){Box(x+side-1,101,8,30,"1b131b");Box(x+side,102,6,28,"7a5a50");Box(x+side,102,2,28,"b08a70");}
                Box(x-24,108,49,14,"1b131b");Box(x-23,109,47,12,"744a34");Box(x-23,109,47,3,"b0764c");
                for(int i=0;i<(done?9:5);i++){
                    int a=x-21+i*5;
                    Oval(a,115,3,7,"1b131b");Oval(a,115,2,6,"9a96a0");Box(a,111,1,8,"2a2530");
                }
                Cog(x+34,115,9,done?clock*.3f:0,done);
                break;
        }
    }

    // Brambles fill the west doorway. The lantern burns them down to ash.
    void ThornWall()
    {
        const int left=Arena.Left;
        var grain=new Random(41);
        if(!visit.Brambles){
            for(int i=0;i<46;i++){int a=left+grain.Next(40),b=113+grain.Next(64);Box(a,b,2+grain.Next(5),1,i%3==0?"6b5a50":"231d26");}
            // It is still burning while the find is on show.
            if(visit.Rewards.Exists(r=>r.Title=="Brambles burned"))
                for(int i=0;i<4;i++)Flames(left+7+i%2*13,124+i*15,7,18);
            return;
        }
        frame.Contact(left+16,150,30,36,.45f);
        // A heap of leaves, deepest at the door, with woody canes arching out of it.
        for(int i=0;i<70;i++){
            float a=grain.NextSingle()*MathF.PI-MathF.PI/2,r=MathF.Sqrt(grain.NextSingle());
            int u=left+(int)(MathF.Cos(a)*r*27),v=147+(int)(MathF.Sin(a)*r*33);
            bool high=v<140 || u<left+9;
            Oval(u+1,v+1,6,5,"13202a");Oval(u,v,5,4,high?"4d7f4c":i%2==0?"3a6646":"2c4f40");Box(u-3,v-3,4,2,high?"8fbf62":"5f8f52");
        }
        for(int i=0;i<7;i++){
            float from=118+i*10,swell=17+i*5%9;
            int px=left-2,py=(int)from;
            for(int k=1;k<=10;k++){
                float t=k/10f;
                int u=left-2+(int)(MathF.Sin(t*2.6f)*(swell+12)),v=(int)(from-MathF.Sin(t*MathF.PI)*swell*.8f+t*20);
                Stroke(px,py+1,u,v+1,4,"1d1420");Stroke(px,py,u,v,2,k<6?"b07a52":"84523f");
                if(k%2==0){Box(u-1,v-5,2,4,"1d1420");Box(u,v-5,1,4,"f2e2b4");Box(u+3,v+1,3,1,"d6c090");}
                (px,py)=(u,v);
            }
        }
        foreach(var (u,v) in new[]{(12,124),(22,143),(9,162),(17,171)}){Oval(left+u,v,4,4,"3f1430");Oval(left+u,v,3,3,"a8324e");Oval(left+u-1,v-1,1,1,"ff9aa0");}
    }

    void GoldChest(int x,int y,bool open,bool ready)
    {
        frame.Glow(x,y-14,44,28,Canvas.Ink("ffcf6a"),open?.12f:.3f);
        frame.CastBlock(x-21,y,43,16,15);
        ChestBody(x-21,y-38,open);
        if(!open && ready)for(int i=0;i<7;i++){
            float g=(clock*.6f+i/7f)%1;
            Box(x-17+i*37%36,y-20-(int)(g*30),1,2,g<.5f?"fff0a3":"c98a2c");
        }
    }
    void DrawSpoils()
    {
        foreach(var drop in visit.Progress.Spoils.Values){
            if(drop.Hall!=visit.Progress.Area)continue;
            int x=(int)drop.X,y=(int)drop.Y,bob=(int)(2*Math.Sin(clock*4+x));
            Sorted(y,()=>{
                frame.Contact(x,y,7,2,.45f);
                frame.Glow(x,y-9,16,12,Canvas.Ink(drop.Gold?"ffd25e":"ff6a5e"),.3f);
                if(drop.Gold)ItemIcons.Draw(frame,"coin",x,y-9+bob);else Heart(x-5,y-13+bob,1);
            });
        }
    }

    /// <summary>The lantern's light returns from the bottom of its glass.</summary>
    void LanternCharge()
    {
        if(visit.Challenge is not RiverTrial {Lantern:true,Alive:true} trial || trial.Serpent)return;
        int x=View.Left+20,y=Head(39);
        bool ready=trial.Recharge<=0;
        Box(x-12,y-12,25,25,"140e1a");Box(x-11,y-11,23,23,ready?"e2ae68":"5b4a4c");Box(x-10,y-10,21,21,"241a28");
        ItemIcons.Draw(frame,"lantern",x,y);
        if(ready){if(clock%1.2f<.6f)frame.Glow(x,y,14,14,Canvas.Ink("ffd27a"),.35f);return;}
        int dark=(int)MathF.Ceiling(21*trial.RechargePart);
        for(int b=0;b<dark;b++)for(int a=0;a<21;a++)frame.Tint(x-10+a,y-10+b,Canvas.Ink("0d0a14"),.72f);
        Label(((int)MathF.Ceiling(trial.Recharge)).ToString(),x-2,y-4,"gold");
    }

    // An arrow lies along its flight. A shield sends it back point first.
    void DrawArrow(Bolt shot)
    {
        var way=shot.Direction;
        int x=(int)shot.Position.X,y=(int)shot.Position.Y;
        frame.Contact(x,y,8,2,.4f);
        y-=22;
        (int,int) At(float along,float across)=>(x+(int)MathF.Round(way.X*along-way.Y*across),y+(int)MathF.Round(way.Y*along+way.X*across));
        void Part(float a,float b,float c,float d,int size,string ink){var (u,v)=At(a,b);var (p,q)=At(c,d);Stroke(u,v,p,q,size,ink);}
        if(shot.Reflected)frame.Glow(x,y,20,14,Canvas.Ink("74dcff"),.45f);
        // Dark edge first, so it reads on wood and stone.
        Part(-14,0,14,0,4,"17111d");
        foreach(int side in new[]{-1,1})Part(-10,side,-15,side*4,3,"17111d");
        for(int i=0;i<=6;i++)Part(7+i,-(6-i)*.75f,7+i,(6-i)*.75f,3,"17111d");
        Part(-12,0,9,0,2,shot.Reflected?"bfeaff":"e2ab68");
        foreach(int side in new[]{-1,1})for(int i=0;i<3;i++)Part(-7-i*3,side,-10-i*3,side*4,1,shot.Reflected?"74dcff":i==1?"fff0d8":"d8483a");
        for(int i=0;i<=5;i++)Part(8+i,-(5-i)*.7f,8+i,(5-i)*.7f,1,"dfeaf0");
        var (tipX,tipY)=At(13,0);
        Box(tipX,tipY,1,1,"ffffff");
    }
}
