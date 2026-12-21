using Godot;
using System;

public partial class Room
{
    Image thirdMasonry;
    string thirdHall;

    void SanctuaryStone(bool sea,bool sand)
    {
        var room=visit.Chamber;
        if(thirdHall!=room.Name){
            thirdHall=room.Name;
            thirdMasonry??=Image.CreateEmpty(480,270,false,Image.Format.Rgba8);
            var random=new Random(73*room.X+311*room.Y);
            string edge=sea?"101f30":sand?"2c1d2b":"161c32";
            string floor=sea?"28414a":sand?"583939":"324159";
            string alt=sea?"2c4850":sand?"603d3a":"354660";
            string rim=sea?"426265":sand?"805348":"536781";
            string trim=sea?"78948b":sand?"c4874d":"8baec5";
            string glint=sea?"73d6cc":sand?"ffce76":"b4e5ff";
            using var original=frame.Duplicate() as Image;
            frame.Fill(new Color("0d0d19"));
            void Wall(int x,int y,int w,int h){
                Box(x,y,w,h,edge);
                for(int b=0;b<h;b+=10){
                    for(int a=0;a<w;){
                        int width=Math.Min(w-a,random.Next(13,28));
                        Box(x+a+1,y+b,width-1,9,random.Next(3)==0?floor:alt);
                        Box(x+a+1,y+b,width-2,1,rim);
                        Box(x+a+1,y+b+7,width-1,2,edge);
                        a+=width;
                    }
                }
            }
            Wall(25,0,430,270);
            Box(59,49,362,191,edge);
            int row=sand?18:sea?12:15;
            for(int y=56;y<233;y+=row)for(int x=65;x<415;){
                int w=Math.Min(415-x,random.Next(row+5,3*row)),h=Math.Min(row,233-y);
                Box(x,y,w-1,h-1,random.Next(3)==0?alt:floor);
                Box(x+1,y,w-3,1,rim);
                for(int j=0;j<4;j++)Box(x+random.Next(w),y+random.Next(h),2,1,j==1?rim:floor);
                if(random.Next(4)==0)Box(x,y,3,2,edge);
                x+=w;
            }
            // Recessed inlay, low enough contrast to leave the targeting rings distinct.
            int count=sea?8:sand?7:6;
            for(int i=0;i<count;i++){
                double a=i*Math.Tau/count;
                for(int s=-1;s<=1;s+=2){
                    int x=240+(int)(68*Math.Sin(a)),y=145+(int)(52*Math.Cos(a));
                    int u=240+(int)(29*Math.Sin(a+s*.43)),v=145+(int)(21*Math.Cos(a+s*.43));
                    Stroke(x,y,u,v,2,rim);Stroke(u,v,240,145,1,rim);
                }
            }
            for(int side=0;side<2;side++){
                int x=side==0?30:419;
                for(int j=0;j<5;j++){
                    int a=x+4+j*5;
                    Box(a,0,5,270,j%2==0?edge:rim);
                    Box(a,0,1,270,trim);
                }
                for(int b=3;b<270;b+=54){
                    Box(x-3,b,38,14,edge);Box(x,b+1,32,8,rim);
                    Box(x,b+2,32,2,trim);Box(x+4,b+7,23,1,alt);
                }
                for(int i=0;i<3;i++){
                    int a=side==0?85+i*46:395-i*46;
                    Oval(a,28,14,20,edge);
                    Box(a-14,27,29,23,edge);
                    if(sand){
                        Oval(a,27,10,10,trim);Oval(a,27,7,7,floor);
                        for(int j=-1;j<=1;j++)Box(a+j*6-1,38,3,9-Math.Abs(j)*4,trim);
                        Box(a-2,23,5,8,glint);
                    }else if(!sea){
                        // Silver arrow slits in the high, snow-loaded wall.
                        Box(a-14,5,29,40,floor);
                        for(int s=-1;s<=1;s+=2){
                            Stroke(a,5,a+s*15,23,4,edge);
                            Stroke(a,3,a+s*15,21,2,trim);
                            Stroke(a,13,a+s*8,24,2,glint);
                            Stroke(a,39,a+s*8,24,2,glint);
                            Stroke(a+s*8,24,a+s*8,43,2,edge);
                        }
                        Box(a-2,14,5,28,edge);Box(a,15,1,25,trim);
                    }else{
                        for(int j=-9;j<=9;j++){
                            int top=12+Math.Abs(j);
                            Box(a+j,top,1,44-top,Math.Abs(j)%5==0?rim:Math.Abs(j)<5?glint:trim);
                        }
                        for(int j=-1;j<=1;j+=2){
                            Stroke(a,31,a+9*j,21,1,edge);
                            Stroke(a,32,a+9*j,42,1,edge);
                        }
                    }
                    Box(a-17,47,35,5,edge);Box(a-15,47,31,2,trim);
                    if(!sea && !sand)for(int j=-12;j<14;j+=4)Box(a+j,50,2,random.Next(3,13),trim);
                }
                for(int i=0;i<7;i++){
                    int a=side==0?66+i*21:394-i*21;
                    Box(a,235,20,7,edge);Box(a,235,20,2,trim);Box(a+1,237,18,3,rim);
                }
            }
            for(int side=-1;side<=1;side+=2){
                int a=240+side*196;
                if(sand){
                    // Inset faience on the outer faces of the pylons.
                    for(int i=0;i<9;i++){
                        int b=12+i*30;
                        Box(a-7,b-10,15,23,edge);
                        Box(a-6,b-9,13,20,"255059");
                        for(int s=-1;s<=1;s+=2){
                            Stroke(a,b-7,a+s*5,b,1,trim);
                            Stroke(a,b+7,a+s*5,b,1,trim);
                        }
                        Box(a-1,b-2,3,5,glint);
                    }
                }else if(sea){
                    for(int j=0;j<8;j++){
                        int x=a+random.Next(-10,14),y=random.Next(1,70);
                        for(int k=0;k<22;k++){
                            int u=x+(int)(Math.Sin(k*.3)*3);
                            Box(u,y+k,2,1,"2e645a");
                            if(k%4==0)Box(u+(k%8==0?1:-2),y+k,3,2,"54856e");
                        }
                    }
                }else{
                    Box(a-9,35,19,60,edge);Box(a-8,36,17,57,"662c45");
                    Box(a-5,36,2,55,"9a4652");
                    for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)
                        Stroke(a,75-j*7,a+s*7,68-j*7,2,trim);
                }
                if(room.Name is "Broken Causeway" or "Drowned Crypt" or "Storm Stair"){
                    int x=240+side*167;
                    for(int j=0;j<8;j++){
                        int u=x+random.Next(-8,8);
                        Stroke(x,60+j*7,u,67+j*7,2,edge);
                        Stroke(x+1,60+j*7,u+1,67+j*7,1,rim);
                        x=u;
                    }
                }
                if(room.Name is "Caravan Ledger" or "Frozen Guardhouse" or "Pilgrim's Hall"){
                    for(int i=0;i<5;i++){
                        int x=240+side*(109+i*11);
                        Box(x,240,8,22,edge);Box(x+1,242,6,15,i%2==0?rim:floor);
                        Box(x+1,245,6,1,trim);Box(x+1,253,6,1,trim);
                    }
                }
            }
            thirdMasonry.BlitRect(frame,new(0,0,480,270),Vector2I.Zero);
            frame.BlitRect(original,new(0,0,480,270),Vector2I.Zero);
        }
        // Door bars and locks are dynamic and already rendered by DrawHall.
        void Copy(int x,int y,int w,int h)=>frame.BlitRect(thirdMasonry,new(x,y,w,h),new(x,y));
        Copy(0,0,213,56);Copy(267,0,213,56);
        if(visit.Current.North=="")Copy(213,0,54,56);
        Copy(0,56,480,64);Copy(65,120,351,50);Copy(0,170,480,63);
        if(visit.Current.West=="")Copy(0,120,65,50);else Copy(0,120,24,50);
        if(visit.Current.East=="")Copy(416,120,64,50);else Copy(457,120,23,50);
        Copy(0,233,213,37);Copy(267,233,213,37);
        if(visit.Current.South=="")Copy(213,233,54,37);
        LightMasonry();
    }
}
