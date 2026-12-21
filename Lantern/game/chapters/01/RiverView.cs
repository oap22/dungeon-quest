using Godot;
using System;

public partial class Room
{
    Image riverbed;
    const int RiverMargin=190;
    static int Bend(int y)=>(int)Visit.RiverCenter(y);

    // The waterline, bridge boards and traveller all sample the same path in world space.
    Image Riverbed()
    {
        int h=Visit.RiverLength+RiverMargin*2;
        var ground=Image.CreateEmpty(920,h,false,Image.Format.Rgba8);
        var rng=new Random(137);
        void Paint(int x,int y,int w,int height,string hex){
            var rect=new Rect2I(x+RiverMargin,y+RiverMargin,w,height).Intersection(new(0,0,920,h));
            if(rect.HasArea())ground.FillRect(rect,new Color(hex));
        }
        for(int y=-RiverMargin;y<h-RiverMargin;y++){
            int x=Bend(y),shore=x+111+rng.Next(5);
            Paint(-RiverMargin,y,920,1,y<615?"888046":"759246");
            Paint(x-52+rng.Next(10),y,99+rng.Next(7),1,"989050");
            Paint(x-40+rng.Next(7),y,78+rng.Next(10),1,"b28c55");
            Paint(x-28+rng.Next(8),y,48+rng.Next(9),1,"c39c61");
            Paint(shore-3,y,6,1,"ccac65");
            Paint(shore,y,12,1,"5a4738");
            Paint(shore+7,y,320,1,y<1200?"465553":"3f6663");
            Paint(shore+7,y,4+rng.Next(15),1,"668075");
            Paint(shore+8,y,1+rng.Next(5),1,"91a580");
            for(int j=0;j<38;j++){
                int a=rng.Next(-260,288);
                bool path=Math.Abs(a)<42,water=a>125;
                string shade=water?(j%2==0?"547574":"364e51"):path?(j%2==0?"947548":"deb471"):
                    j%3==0?"989e47":j%3==1?"597739":"aab854";
                Paint(x+a,y,water?rng.Next(3,17):rng.Next(1,5),1,shade);
                if(!water && !path && j%3==0){
                    Paint(x+a,y-2,1,3,"506833");
                    Paint(x+a+1,y-3,1,2,"c4c85b");
                }
            }
            if(y>2310 || y<500){
                for(int j=0;j<16;j++){
                    int a=x-128-rng.Next(180);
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
                for(int i=0;i<3;i++){
                    int xx=left-rng.Next(6,165);
                    ground.BlendRect(art["tree"],new(0,0,64,80),new(xx+RiverMargin-32,y+RiverMargin-75));
                }
            }else{
                for(int i=0;i<26;i++)Paint(Bend(y+i)-119,y+i-12,4,1,"70442c");
                Paint(left-6,y-20,10,26,"423128");
                Paint(left-4,y-19,6,23,"98562e");
                Paint(left-5,y-21,8,4,"d4994f");
            }
        }
        for(int y=636;y<=752;y++){
            int x=Bend(y);
            int left=x-112-rng.Next(5);
            Paint(left,y,256,1,"405d61");
            Paint(left,y,7,1,"779380");
            for(int j=0;j<17;j++)
                Paint(left+rng.Next(7,252),y,rng.Next(2,12),1,j%3==0?"648482":"314c55");
            if(y<649 || y>739){
                int lip=Math.Min(y-636,752-y);
                for(int j=-112;j<125;j++){
                    if(lip<4+3*Math.Sin(j/10f)+rng.Next(3))Paint(x+j,y,1,1,lip<3?"606834":"91a76d");
                }
            }
            Paint(x-44,y,89,1,"372529");
            Paint(x-42,y,85,1,y%9==0?"432d26":y%9==1?"d29252":y%9<4?"a46739":"915434");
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
        frame.BlitRect(riverbed,new(cx+RiverMargin,cy+RiverMargin,480,270),Vector2I.Zero);
        for(int i=0;i<34;i++){
            int y=(int)(clock*17+i*79)%270;
            int x=Bend(y+cy)+134+(i*67)%123-cx;
            if(x<470)Box(x,y,3+i%8,1,"87a299");
        }
        if(Math.Abs(cy+135-1190)<260){
            int baseX=Bend(1190)+205-cx;
            for(int i=0;i<37;i++){
                int length=84+(i*7)%12;
                Box(baseX+i,1110-cy,1,length,i%3==0?"82a6a0":"5b838a");
                Box(baseX+i,1110-cy+(int)(clock*64+i*13)%70,1,12,"afccbd");
                Box(baseX+i-3,1110-cy+length,8,3,"d3dbbf");
            }
        }
        int chestX=(int)Visit.RiverChest.X-cx,chestY=(int)Visit.RiverChest.Y-cy;
        if(chestY is >0 and <290){
            Box(chestX-14,chestY-16,28,19,"36212b");
            Box(chestX-12,chestY-14,24,15,"8a4b28");
            Box(chestX-12,chestY-9,24,2,"eab058");
            Box(chestX-11,chestY-15,22,visit.Progress.RiverChest?8:2,visit.Progress.RiverChest?"2d1c24":"ffdb80");
            Box(chestX-2,chestY-10,4,6,"efc467");
        }
        int px=(int)Math.Round(visit.Feet.X-visit.Camera.X),py=(int)Math.Round(visit.Feet.Y-visit.Camera.Y);
        Box(px-10,py-2,21,5,"514029");
        if(visit.heart is System.Numerics.Vector2 drop && Math.Abs(drop.Y-visit.Feet.Y)<130){
            int x=(int)drop.X-cx,y=(int)drop.Y-cy;
            Box(x-5,y-8,4,5,"fd5a55");Box(x+1,y-8,4,5,"fd5a55");
            for(int j=0;j<5;j++)Box(x-5+j,y-5+j,10-j*2,1,"ca2351");
        }
        DrawBattle(px,py);
        for(int i=0;i<92;i++){
            int x=(int)(i*137+480-clock*92%480)%480,y=(int)(i*61+clock*293)%270;
            for(int j=0;j<4 && y+j<270;j++)
                frame.SetPixel(x,y+j,frame.GetPixel(x,y+j).Lerp(Colors.LightCyan,.23f));
        }
        DrawHealth();
        if(visit.BesideChest)Label("A / E    Open chest",190,244);
    }
}
