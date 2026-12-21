using Godot;
using System;

public partial class Room
{
    Image riverbed;
    readonly System.Collections.Generic.List<Vector2I> bankTrees=new();
    const int RiverMargin=290,RiverWidth=1120;
    static int Bend(int y)=>(int)Visit.RiverCenter(y);

    // The waterline, bridge boards and traveller all sample the same path in world space.
    Image Riverbed()
    {
        bankTrees.Clear();
        int h=Visit.RiverLength+RiverMargin*2;
        var ground=Image.CreateEmpty(RiverWidth,h,false,Image.Format.Rgba8);
        var rng=new Random(137);
        void Paint(int x,int y,int w,int height,string hex){
            var rect=new Rect2I(x+RiverMargin,y+RiverMargin,w,height).Intersection(new(0,0,RiverWidth,h));
            if(rect.HasArea())ground.FillRect(rect,new Color(hex));
        }
        for(int y=-RiverMargin;y<h-RiverMargin;y++){
            int x=Bend(y),shore=x+111+rng.Next(5);
            Paint(-RiverMargin,y,RiverWidth,1,"759246");
            for(int q=-465;q<120;q+=6){
                int edge=615+(int)(41*Math.Sin(q*.08))+rng.Next(-96,97);
                if(y<edge)Paint(x+q,y,6,1,"888046");
            }
            Paint(x-52+rng.Next(10),y,99+rng.Next(7),1,"989050");
            Paint(x-40+rng.Next(7),y,78+rng.Next(10),1,"b28c55");
            Paint(x-28+rng.Next(8),y,48+rng.Next(9),1,"c39c61");
            Paint(shore-3,y,6,1,"ccac65");
            Paint(shore,y,12,1,"5a4738");
            Paint(shore+7,y,520,1,y<1200?"465553":"3f6663");
            Paint(shore+7,y,4+rng.Next(15),1,"668075");
            Paint(shore+8,y,1+rng.Next(5),1,"91a580");
            if(rng.Next(3)==0){
                int ripple=shore+24+rng.Next(400);
                Paint(ripple,y,7+rng.Next(28),1,"527471");
                Paint(ripple+2,y+1,3+rng.Next(11),1,"78958a");
                if(rng.Next(4)==0)Paint(ripple+5,y-1,2,1,"bfd0a4");
            }
            for(int j=0;j<54;j++){
                int a=rng.Next(-470,570);
                bool path=Math.Abs(a)<42,water=a>125;
                string shade=water?(j%2==0?"547574":"364e51"):path?(j%2==0?"947548":"deb471"):
                    j%3==0?"989e47":j%3==1?"597739":"aab854";
                Paint(x+a,y,water?rng.Next(3,17):rng.Next(1,5),1,shade);
                if(!water && !path && j%3==0){
                    Paint(x+a,y-2,1,3,"506833");
                    Paint(x+a+1,y-3,1,2,"c4c85b");
                }
            }
            for(int j=0;j<5;j++){
                int a=x+136+rng.Next(26,410);
                Paint(a,y,1,2,"526b3d");
                Paint(a-2,y-2,2,2,"91a65a");
                Paint(a+1,y-3,2,2,j%3==0?"d8cb75":"c2c46a");
            }
            if(y>2310 || y<500){
                for(int j=0;j<33;j++){
                    int a=x-120-rng.Next(360);
                    if(y>2310){
                        Paint(a,y-10,2,14,"42592f");
                        Paint(a-3,y-6,7,2,"6d8c34");
                        Paint(a-4,y-8,3,2,"82963b");
                        Paint(a+2,y-9,3,2,"a1a744");
                        Paint(a+1,y-8,2,5,"ecac35");
                        Paint(a-1,y-11,3,2,"c6b858");
                        Paint(a-3,y-4,2,1,"b7b950");
                        if(j%3==0)Paint(a+2,y-5,2,1,"f1d06a");
                        continue;
                    }
                    Paint(a,y,2,6,"584628");
                    Paint(a,y-2,1,7,"daa338");
                    Paint(a-1,y-4,3,4,"c28b31");
                    Paint(a,y-5,2,3,y<500?"a58b48":"ffe083");
                }
            }
        }
        for(int y=0;y<Visit.RiverLength+140;y+=26){
            int left=Bend(y)-117;
            if(y>500 && y<2310){
                for(int i=0;i<4;i++){
                    int xx=left-rng.Next(6,270);
                    bankTrees.Add(new(xx,y));
                }
            }else{
                for(int i=0;i<26;i++)Paint(Bend(y+i)-119,y+i-12,4,1,"70442c");
                Paint(left-6,y-20,10,26,"423128");
                Paint(left-4,y-19,6,23,"98562e");
                Paint(left-5,y-21,8,4,"d4994f");
                for(int i=0;i<26;i++){
                    int a=Bend(y+i)-117;
                    Paint(a-3,y+i-14,2,1,"e2a061");
                    Paint(a+4,y+i-14,2,1,"432028");
                    if(i%7==0)Paint(a,y+i-12,2,1,"381f20");
                }
                Paint(left-3,y-16,3,3,"512d24");
                Paint(left-3,y-16,2,1,"ded6b5");
            }
        }
        for(int y=636;y<=752;y++){
            int x=Bend(y);
            int left=x-117-(int)(23*Math.Cos((y-690)*.036))-rng.Next(5);
            Paint(left,y,x+140-left,1,"405d61");
            Paint(left,y,7,1,"779380");
            for(int j=0;j<17;j++)
                Paint(left+rng.Next(7,x+130-left),y,rng.Next(2,12),1,j%3==0?"648482":"314c55");
            if(y<655 || y>733)for(int j=0;j<12;j++){
                int fx=left+8+rng.Next(110);
                Paint(fx,y,2+rng.Next(5),1,j%3==0?"c6d8c1":"8eb3a8");
            }
            if(y<649 || y>739){
                int lip=Math.Min(y-636,752-y);
                for(int j=-112;j<125;j++){
                    if(lip<4+3*Math.Sin(j/10f)+rng.Next(3))Paint(x+j,y,1,1,lip<3?"606834":"91a76d");
                }
            }
            Paint(x-44,y,89,1,"372529");
            Paint(x-42,y,85,1,y%9==0?"432d26":y%9==1?"d29252":y%9<4?"a46739":"915434");
            // Individual boards have split highlights, dark checks and worn
            // end grain. Repeating fasteners and lashings make the crossing
            // read as a built, weathered bridge rather than a brown stripe.
            if(y%9<5){
                int grain=x-34+(y*13%51);
                Paint(grain,y,8+(y*7%17),1,y%3==0?"d59a58":"bd8048");
                if(y%4==0)Paint(grain+3,y,5,1,"e0ad6b");
                if(y%7==1)Paint(x-7,y,3,1,"633b32");
                if(y%9==2){
                    Paint(x-41,y,2,1,"dba56a");
                    Paint(x+39,y,2,1,"dba56a");
                }
            }
            if(y%18==0){
                foreach(int nail in new[]{-34,34}){
                    Paint(x+nail-2,y-1,5,3,"3d2b2d");
                    Paint(x+nail-1,y,3,1,"d8b176");
                    Paint(x+nail-1,y-1,1,1,"f2d297");
                }
            }
            if(y%29<2){
                Paint(x-46,y,3,1,"d1a16a");
                Paint(x+43,y,3,1,"d1a16a");
            }
            foreach(int k in new[]{-40,38}){
                Paint(x+k,y,4,1,"563327");
                if(y%17==0){
                    Paint(x+k-3,y-7,10,14,"36212a");
                    Paint(x+k-2,y-6,7,10,"98522e");
                    Paint(x+k-1,y-6,5,3,"dda25e");
                }
            }
        }
        foreach(int y in new[]{3180,2750,360}){
            int x=Bend(y)-151;
            Paint(x-2,y-48,5,53,"4a2c25");
            Paint(x-24,y-37,49,4,"553125");
            Paint(x-16,y-36,32,6,"512333");
            Paint(x-11,y-33,23,20,"723634");
            for(int i=-10;i<=10;i++){
                Paint(x+i,y-19,1,rng.Next(3,13),i%3==0?"6b2d2e":"98442e");
                if(i%4==0)Paint(x+i,y-15,1,rng.Next(6,12),"eab458");
            }
            Paint(x-8,y-52,17,16,"4b2c28");
            Paint(x-6,y-51,13,14,"d59f54");
            Paint(x-4,y-46,2,3,"33202b");Paint(x+3,y-46,2,3,"33202b");
            Paint(x-10,y-53,22,4,"55312b");Paint(x-6,y-59,13,6,"845038");
            Paint(x-5,y-58,8,2,"dda45d");
            for(int i=0;i<8;i++){
                Paint(x-13+i*4,y-32,1,8,i%2==0?"4d2432":"b55e3c");
                Paint(x-6+i*2,y-41+i%2,2,1,"583228");
                Paint(x-25-i%4,y-37+i,4,1,"f3cc6a");
                Paint(x+21+i%4,y-37+i,4,1,"e6b455");
            }
            Paint(x-2,y-32,4,17,"472839");
            Paint(x-9,y-38,18,3,"bc5938");
            Paint(x-11,y-54,23,2,"cc8033");
            for(int i=0;i<3;i++)Paint(x-1,y-30+i*5,2,2,"fbd687");
        }
        // A landing on the near shore and the old waterfall across the channel.
        int pier=Bend(1190)+103;
        for(int j=0;j<9;j++){
            Paint(pier+j*6,1172,6,35,"492d2b");
            Paint(pier+j*6,1173,5,30,j%3==1?"91573a":"ac7544");
            Paint(pier+j*6,1173,1,28,"e6aa65");
        }
        for(int j=0;j<7;j++){
            int x=Bend(1190)+195+j*9;
            Paint(x,1100+j*3,19,96,"2e353b");
            Paint(x+1,1100+j*3,18,12,"596358");
            Paint(x+1,1100+j*3,18,4,"869542");
        }
        return ground;
    }

    void DrawRiver()
    {
        riverbed??=Riverbed();
        frame.Show(riverbed,cx+RiverMargin,cy+RiverMargin);
        foreach(var tree in bankTrees)
            if(tree.Y<=visit.Feet.Y && tree.Y>=cy+View.Top && tree.Y<cy+View.Bottom+80)Stamp("tree",tree.X-32,tree.Y-75);
        // Anchor the moving surface in world space, independent of camera speed.
        int drift=(int)(clock*17);
        for(int j=-1;j<24;j++){
            int row=(int)Math.Floor((cy+View.Top-drift)/17.0)+j;
            for(int k=0;k<11;k++){
                int seed=(row*271+k*97)&1023;
                int y=row*17+drift+seed%15;
                int a=132+seed%420;
                if(Visit.Footbridge(y) && k<3)a=-79+k*12;
                int x=Bend(y)+a-cx;
                Box(x,y-cy,4+seed%11,1,"83aaa1");
                Box(x+4,y-cy+2,3,1,"608f91");
            }
        }
        for(int i=0;i<11;i++){
            int age=(int)(clock*13+i*23)%78;
            int y=(i*313+(int)(clock*14))%Visit.RiverLength;
            if(y<cy+View.Top || y>cy+View.Bottom)continue;
            int x=Bend(y)+157+(i*53+age*3)%251-cx;
            Box(x,y-cy,4,2,i%3==0?"b4b65c":"80964f");
            Box(x+1,y-cy-1,2,1,"d3c976");
        }
        if(Math.Abs(cy+135-1190)<310){
            int baseX=Bend(1190)+205-cx;
            for(int i=0;i<35;i++){
                int a=baseX-12+i*7%61,b=1198-cy+(int)(3*Math.Sin(clock*5+i));
                Oval(a,b,5,3,i%3==0?"6199a3":"a8cbc4");
                int age=(int)(clock*31+i*9)%23;
                Box(a-age/2,b-age,2,2,"dbfff7");
            }
            for(int i=0;i<37;i++){
                int length=84+(i*7)%12;
                Box(baseX+i,1110-cy,1,length,i%3==0?"82a6a0":"5b838a");
                Box(baseX+i,1110-cy+(int)(clock*64+i*13)%70,1,12,"afccbd");
                Box(baseX+i-3,1110-cy+length,8,3,"d3dbbf");
            }
        }
        int chestX=(int)Visit.RiverChest.X-cx,chestY=(int)Visit.RiverChest.Y-cy;
        if(chestY is >View.Top and <View.Bottom+20){
            Box(chestX-14,chestY-16,28,19,"36212b");
            Box(chestX-12,chestY-14,24,15,"8a4b28");
            Box(chestX-12,chestY-9,24,2,"eab058");
            Box(chestX-11,chestY-15,22,visit.Progress.RiverChest?8:2,visit.Progress.RiverChest?"2d1c24":"ffdb80");
            for(int k=-1;k<=1;k+=2){
                Box(chestX+k*8-1,chestY-14,3,15,"483033");
                Box(chestX+k*8,chestY-14,1,14,"ffc26a");
            }
            Box(chestX-3,chestY-10,6,6,"efc467");
            Box(chestX-1,chestY-9,2,4,"371e24");
        }
        int px=(int)Math.Round(visit.Feet.X-visit.Camera.X),py=(int)Math.Round(visit.Feet.Y-visit.Camera.Y);
        Oval(px,py,11,4,"514029");
        DrawBattle(px,py);
        foreach(var tree in bankTrees){
            if(tree.Y<=visit.Feet.Y || tree.Y>=cy+View.Bottom+80)continue;
            bool near=Math.Abs(visit.Feet.X-tree.X)<43 && tree.Y-visit.Feet.Y<80;
            Stamp(near?"tree6":"tree",tree.X-32,tree.Y-75);
        }
        if(visit.AtFalls)Label(visit.Spray>0?"Cold spring water":"A / E   Catch the spray",171,Foot(245),"gold");
        for(int i=0;i<164;i++){
            int x=View.Left+Mathf.PosMod((int)(i*137-clock*92)-cx,View.Width),y=View.Top+Mathf.PosMod((int)(i*61+clock*293)-cy,View.Height);
            for(int j=0;j<4;j++)frame.Tint(x,y+j,Colors.LightCyan,.23f);
        }
        DrawHealth();
        if(visit.BesideChest)Label("A / E    Open chest",190,Foot(244));
    }
}
