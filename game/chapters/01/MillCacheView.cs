using System;

public partial class Room
{
    void MillDetails()
    {
        var m=visit.Mill;
        if(m.Room is 1 or 2 or 3 or 4) MillInteriorDetails();
        if(m.Room==1 && m.Map){
            // The wall opens on a short stair down to the wheel room.
            Box(432,116,44,64,"14111a");
            for(int i=0;i<5;i++){
                // Each step down stands lower and shorter in the dark.
                int x=434+i*8,y=124+i*4,h=50-i*7;
                Box(x,y,8,h,i switch{0=>"615a5c",1=>"4c454a",2=>"3b353b",3=>"2c272d",_=>"211d26"});
                Box(x,y,1,h,i switch{0=>"a0958f",1=>"7a6f70",2=>"5a5256",_=>"3b353b"});
                Box(x+5,y,3,h,i switch{0=>"443e44",1=>"353037",2=>"28232b",_=>"1c1820"});
            }
            Box(432,116,44,8,"3a2526");Box(432,117,44,5,"875433");Box(432,117,44,1,"b98148");
            Box(432,174,44,6,"3a2526");Box(432,175,44,3,"875433");Box(432,175,44,1,"b98148");
        }
        if(m.Room<2)return;
        if(m.Room==6){
            MillLamps();
            for(int j=0;j<3;j++)Sluice(j);
            Coffer();
            string hint=visit.AtCache?"Open coffer":visit.UnderCoffer?"The chest hangs out of reach. Three wheels feed its winch.":
                visit.AtWheel>=0 && visit.Progress.Sluices!=7?"Turn wheel":"";
            if(hint!="")Prompt(hint,Foot(249),!hint.StartsWith("The"));
        }
        if(m.Room==4 && !visit.Progress.RootsClear)
            for(int i=0;i<8;i++){
                int x=220+i*5;
                Branch(x,36,x+3,64+i%3*4,3,"4d442e","88724b",i%2==0?4:-3);
                Bud(x+3,51+i%4*4,i%2==0?1:-1,true);
            }
        if(m.Room is >=2 and <=5 && (!visit.Hero.Fight.Cleared || visit.Shrine?.Ending==true))
            Portcullis(m.Room==3);
        // The far arch of the vault stays barred until Mudbell falls.
        if(m.Room==2 && !visit.Hero.Fight.Cleared){
            for(int x=226;x<256;x+=6){
                int top=26+(int)(Math.Abs(x+1.5f-240.5f)*Math.Abs(x+1.5f-240.5f)/28);
                Box(x-1,top,5,66-top,"100c16");Box(x,top,3,66-top,"5f5c6c");Box(x,top,1,66-top,"b5b2be");
            }
            foreach(int y in new[]{39,54}){Box(224,y-1,33,5,"100c16");Box(224,y,33,3,"5f5c6c");Box(224,y,33,1,"c5c2cc");}
        }
        if(visit.AtLift && visit.Target=="")Prompt("Ride lift outside",Foot(249));
    }

    // One race with its board, its wheel and the basin below. Each keeps its own time.
    void Sluice(int j)
    {
        int x=(int)Visit.Wheels[j].X;
        bool on=(visit.Progress.Sluices&(1<<j))!=0;
        float own=clock+j*2.37f;
        for(int i=0;i<7;i++){
            Box(x-13,66+i*8,27,7,on?"1c2c38":"5e3a2b");
            Box(x-13,66+i*8,27,1,on?"3a565b":"a0724e");
            Box(x-13,72+i*8,27,1,on?"121d28":"3a2526");
        }
        if(on){
            for(int k=-11;k<=11;k++){
                int strand=Hash(k+40,j),foot=140+(Math.Abs(k)<8?3:0)+strand%2,at=(int)(own*(34+strand%9))+strand%60;
                Box(x+k,76,1,foot-76,strand%3==0?"427588":strand%3==1?"4f8496":"5c92a1");
                int y=77+at%60,low=Math.Min(foot,y+5+strand%4);
                Box(x+k,y,1,low-y,"97d2ce");
                if(strand%4==0)Box(x+k,77+(at+31)%58,1,3,"c4ece4");
            }
            // The water breaks on the basin: rings, uneven foam and a few thrown drops.
            for(int k=0;k<2;k++){
                float t=(own*.55f+k*.5f)%1,rx=12+20*t,ry=3+4.5f*t;
                for(int a=0;a<72;a++){
                    if((a/5+k)%4==0)continue;
                    float angle=a*MathF.Tau/72;
                    int u=(int)MathF.Round(rx*MathF.Cos(angle)),v=(int)MathF.Round(ry*MathF.Sin(angle));
                    if(u*u/1050f+v*v/52f<1)frame.Tint(x+u,144+v,Canvas.Ink("b9e6df"),.6f*(1-t));
                }
            }
            int boil=(int)(own*9);
            for(int k=-13;k<=13;k++){
                float edge=1-k*k/196f;
                int up=1+(int)(edge*3*Noise(k+boil+60,83+j,4)),down=1+(int)(edge*3*Noise(k-boil+900,84+j,4));
                Box(x+k,143-up,1,up+down,"9fd2cd");Box(x+k,143-up,1,Math.Max(1,up-1),Hash(k,boil)%3==0?"ffffff":"dcf5ec");
            }
            for(int k=0;k<4;k++){
                float t=(own*1.25f+k*.27f)%1;
                int side=k%2==0?1:-1;
                Box(x+side*(7+(int)(t*(9+k*2))),141-(int)(t*(1-t)*(26+k*7))+(int)(t*3),t<.5f?2:1,t<.5f?2:1,t<.6f?"dff5ee":"8fc4c4");
            }
        }
        Oval(x,108,20,20,"1d1824");Oval(x,108,18,18,"af7543");
        Oval(x,108,16,16,"60402f");Oval(x,108,14,14,"231e28");
        for(int k=0;k<8;k++){
            double a=k*Math.PI/4+(on?own*.36:j*.21);
            int tx=x+(int)(17*Math.Cos(a)),ty=108+(int)(17*Math.Sin(a));
            Stroke(x,108,tx,ty,3,"995631");Stroke(x,107,tx,ty-1,1,"d6a259");
            Box(tx,ty,2,2,"e7b56b");
        }
        Oval(x,108,6,6,"33242a");Oval(x,108,4,4,on?"8be4d0":"bd7b40");
    }

    // The coffer hangs from the winch until all three wheels run, then rides down to its plate.
    void Coffer()
    {
        bool ready=visit.Progress.Sluices==7;
        float t=ready?visit.Lowering/Visit.LowerSeconds:1;
        int lift=(int)(66*(t*t*(3-2*t))),sway=ready && t>0?(int)(2*Math.Sin(clock*9)*t):0;
        int u=401+sway,y=132-lift;
        // Floor plate: its three lamps repeat the wheels.
        frame.Contact(402,171,30,8,.3f+.25f*(1-t));
        Box(376,166,50,7,"1b131b");Box(377,167,48,5,"5b5660");Box(377,167,48,1,"96909a");
        for(int j=0;j<3;j++){
            bool on=(visit.Progress.Sluices&(1<<j))!=0;
            Box(387+j*12,169,4,3,on?"8be4d0":"2a2530");
        }
        if(t>0 || lift>0){
            foreach(int x in new[]{u-16,u+16})for(int j=30;j<y+2;j++){
                Box(x-1,j,3,1,"17121b");Box(x,j,1,1,j%4<2?"b8b0ab":"6d6870");
            }
            Box(376,26,50,7,"1b131b");Box(377,27,48,5,"7a5038");Box(377,27,48,1,"c08a55");
            foreach(int x in new[]{385,417}){Oval(x,33,5,5,"1b131b");Oval(x,33,3,3,"8a8488");}
        }
        int l=u-21;
        if(lift==0)frame.CastBlock(380,170,43,16,15);
        ChestBody(l,y,visit.Progress.Cache);
        if(ready && t is >0 and <.12f)for(int i=0;i<3;i++){Dust(382-i*4,172,1-t*8,-1);Dust(420+i*4,172,1-t*8,1);}
        if(ready && !visit.Progress.Cache && t==0)for(int i=0;i<7;i++){
            float g=(clock*.6f+i/7f)%1;
            Box(384+i*37%36,150-(int)(g*30),1,2,g<.5f?"fff0a3":"c98a2c");
        }
    }

    /// <summary>The gold chest that every dungeon shares. (l,y) is its upper left corner.</summary>
    void ChestBody(int l,int y,bool open)
    {
        Box(l,y,43,38,"1b131b");
        Box(l+2,y+2,39,31,"70432e");Box(l+5,y+5,33,23,"a45e36");
        Box(l+6,y+7,31,8,"d18a48");Box(l+6,y+17,31,10,"633b31");
        Box(l+2,y+13,39,3,"e0a65c");Box(l+17,y+13,9,12,"291e29");
        Box(l+19,y+15,5,8,"f1c273");
        foreach(int x in new[]{l+4,l+36}){Box(x,y+1,3,34,"d5a45d");Box(x,y+5,3,3,"33232b");}
        if(!open)Box(l+21,y+16,2,7,"fff0a3");
        else{
            Box(l+3,y-3,37,20,"321e26");Box(l+5,y-2,33,12,"74462d");
            Box(l+5,y+13,33,8,"191628");Box(l+5,y+20,33,2,"9f6d42");
        }
    }

    // Wrought iron drops across the way out. The wardens' emblem glows while the fight lasts.
    void Portcullis(bool moth)
    {
        const int left=210,right=270,top=212,bottom=256;
        string glow=moth?"9fc8ff":"ffb45a",deep=moth?"4a6fb8":"a8562c";
        for(int x=left;x<right;x++)for(int j=0;j<10;j++)frame.Tint(x+4,bottom-2+j,Canvas.Ink("0d0a14"),.55f-j*.05f);
        for(int x=left+4;x<right-3;x+=8){
            Box(x-1,top+2,6,bottom-top+1,"100c16");
            Box(x,top+3,4,bottom-top-1,"4c4a58");Box(x,top+3,1,bottom-top-1,"a5a3b0");Box(x+3,top+3,1,bottom-top-1,"2d2a38");
            // Leaf shaped points above and spikes below.
            for(int k=0;k<6;k++){int w=k<3?k:5-k;Box(x+2-w,top-4+k,2*w+1,1,k<2?"d5d2da":"77748a");}
            for(int k=0;k<4;k++)Box(x+k/2,bottom+k,4-k,1,"77748a");
        }
        foreach(int y in new[]{top+7,bottom-11}){
            Box(left,y-1,right-left,7,"100c16");Box(left+1,y,right-left-2,5,"5f5c6c");Box(left+1,y,right-left-2,1,"c5c2cc");Box(left+1,y+4,right-left-2,1,"33303e");
            for(int x=left+6;x<right-3;x+=8){Box(x-1,y+1,3,3,"24212c");Box(x-1,y+1,1,1,"e8e4ea");}
        }
        foreach(int x in new[]{left-6,right-1}){
            Box(x,top-8,8,bottom-top+12,"100c16");Box(x+1,top-7,6,bottom-top+10,"5f5964");Box(x+1,top-7,2,bottom-top+10,"948d96");
            for(int y=top;y<bottom;y+=9)Box(x+1,y,6,1,"38333f");
            Box(x-1,top-11,10,4,"100c16");Box(x,top-10,8,2,"b0a8ac");
        }
        float pulse=.6f+.4f*MathF.Sin(clock*3);
        int cx0=240,cy0=(top+bottom)/2-1;
        frame.Glow(cx0,cy0,34,22,new(glow),.45f*pulse);
        Oval(cx0,cy0,12,11,"100c16");Oval(cx0,cy0,11,10,"8a6a3c");Oval(cx0,cy0,9,8,"1d1826");
        if(moth)for(int side=-1;side<=1;side+=2){
            for(int k=0;k<7;k++)Box(cx0+side*k-(side<0?0:0),cy0-5+k/2,1,6-k/2,k<4?glow:deep);
            Box(cx0+side*2,cy0+2,2,3,deep);
        }else for(int side=-1;side<=1;side+=2){
            Stroke(cx0,cy0+5,cx0+side*5,cy0-3,1,glow);Stroke(cx0+side*3,cy0,cx0+side*7,cy0-1,1,deep);Stroke(cx0+side*5,cy0-3,cx0+side*3,cy0-6,1,glow);
        }
        Box(cx0,cy0-4,1,9,"fff3c8");
    }
}
