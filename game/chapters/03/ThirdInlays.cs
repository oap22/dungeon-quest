using Godot;
using System;

// What makes one hall different from the next: the floor inlay, the windows and what lies in the corners.
internal sealed partial class ThirdHall
{
    readonly uint mark;
    Visit.District ways;
    enum Window {Whole,Broken,Bricked}
    bool Gate=>room.Name is "Tide Gate" or "Tomb Gate" or "Ice Gate";
    Window Bay(int place)
    {
        // A gate still shows all its windows. Deeper in, two or three are lost.
        if(Gate)return Window.Whole;
        uint n=mark*5+3;
        return place==n%8?Window.Bricked:place==(n/3+5)%8 || place==(n/7+2)%8 && !sand?Window.Broken:Window.Whole;
    }
    int LostCap=>Gate?-1:new[]{0,1,2,4,5,6}[mark*3%6];
    int FallenBanner=>Gate?-1:Top+48+(int)(mark%3)*66+(mark%3==1?66:0);
    static bool Missing(int j,int y)=>j>-3 && y<-12+j || j<-2 && y is >-16 and <-9 || j>3 && y>-9;
    void Fill(int a)
    {
        for(int j=-8;j<=8;j++){
            int rise=sand?0:sea?(int)(Math.Pow(Math.Abs(j)/13.0,1.6)*13):Math.Abs(j);
            for(int y=-31+rise;y<-3;y++){
                int row=(y+40)/5,joint=(j+20+row%2*4)%8;
                string hue=(y+40)%5==0 || joint==0?wall[0]:(y+40)%5==1?wall[4]:(row*3+(j+20+row%2*4)/8)%4==0?wall[1]:wall[2];
                Box(a+j,y,1,1,hue);
            }
        }
        // One stone has worked loose.
        Box(a-3,-14,6,4,"080b19");Box(a-3,-10,6,1,wall[4]);
    }
    bool Trodden(int x,int y)
    {
        float bend=9*MathF.Sin(x*.021f+mark)+7*MathF.Sin(y*.037f+mark*.7f);
        bool middle=Math.Abs(x-240+bend)<25,across=Math.Abs(y-145+bend*.7f)<17;
        return (ways.North!="" && y<160 || ways.South!="" && y>130) && middle || (ways.West!="" && x<255 || ways.East!="" && x>225) && across;
    }
    // One groove: a dark cut with a lit lower lip.
    void Groove(int x,int y,int u,int v,int size=1)
    {
        Line(x,y+1,u,v+1,size,stone[4]);Line(x,y,u,v,size,stone[0]);
    }
    void Bow(int x,int y,int rx,int ry,double from,double to,bool broken=true)
    {
        int steps=Math.Max(8,(int)((to-from)*rx));
        for(int layer=1;layer>=0;layer--)for(int i=0;i<=steps;i++){
            if(broken && i%23<2)continue;
            double a=from+(to-from)*i/steps;
            Box(x+(int)Math.Round(rx*Math.Cos(a)),y+layer+(int)Math.Round(ry*Math.Sin(a)),2,1,layer==1?stone[4]:stone[0]);
        }
    }
    // A stone set into the floor in another tone. It lies flush, so it has no shadow.
    void Set(int x,int y,int w,int h,int tone)
    {
        Box(x,y,w,h,stone[1]);Box(x+1,y+1,w-2,h-2,stone[tone]);Box(x+1,y+h-2,w-2,1,stone[tone-1]);Box(x+1,y+1,w-3,1,stone[tone+1]);
    }
    // Every inlay is low enough in contrast to leave the targeting rings distinct.
    void Inlay()
    {
        switch(room.Name){
            case "Tide Gate":case "Tomb Gate":case "Ice Gate":Star();break;
            case "Pilgrim's Hall":
                // A worn aisle from door to door.
                for(int y=Top+22,n=0;y<Bottom-18;n++){
                    int h=Math.Min(17+(int)(ThirdLandscape.Mixed(n,1,5)%3)*5,Bottom-18-y);
                    if(h<6)break;
                    int cut=n%2==0?24:29;
                    Set(213,y,cut,h,n%3==1?2:3);Set(213+cut,y,54-cut,h,n%3==2?2:3);
                    Box(230+n%3*4,y+h/2,12,2,stone[4]);
                    if(n%4==2)Groove(216,y+3,223,y+h-4);
                    y+=h;
                }
                foreach(int x in new[]{209,268}){Box(x,Top+22,4,Bottom-Top-40,stone[1]);Box(x+1,Top+22,1,Bottom-Top-40,stone[4]);for(int y=Top+30;y<Bottom-22;y+=26)Box(x,y,4,2,stone[0]);}
                break;
            case "Beneath the Altar":
                // Three steps of paving open to the north.
                for(int k=0;k<3;k++){int r=64+k*34;Bow(240,Top+22,r,r*4/5,.05,Math.PI-.05,k>0);Bow(240,Top+22,r+4,r*4/5+3,.05,Math.PI-.05);}
                for(int i=1;i<10;i++){double a=i*Math.PI/10;Groove(240+(int)(68*Math.Cos(a)),Top+23+(int)(54*Math.Sin(a)),240+(int)((i%2==0?131:98)*Math.Cos(a)),Top+23+(int)((i%2==0?105:78)*Math.Sin(a)));}
                break;
            case "Starwell":
                // Studs joined by thin lines, set around the well.
                var studs=new[]{(62,92),(104,70),(150,96),(140,146),(196,176),(262,164),(238,214),(330,206),(392,178)};
                foreach(var (i,j) in new[]{(0,1),(1,2),(2,3),(3,0),(3,4),(4,5),(4,6),(6,7),(7,8),(5,7)})Groove(studs[i].Item1,studs[i].Item2,studs[j].Item1,studs[j].Item2);
                foreach(var (x,y) in studs){Oval(x,y+1,5,4,stone[4]);Oval(x,y,5,4,stone[0]);Oval(x,y,3,2,stone[3]);Box(x-1,y-1,2,1,stone[5]);}
                break;
            case "Grand Nave":
                Bow(240,145,44,33,0,Math.Tau,false);Bow(240,145,58,46,0,Math.Tau);
                for(int i=0;i<16;i++){double a=i*Math.PI/8;Groove(240+(int)(45*Math.Cos(a)),145+(int)(34*Math.Sin(a)),240+(int)(57*Math.Cos(a)),145+(int)(45*Math.Sin(a)));}
                break;
            case "Drowned Crypt":
                // Long stones lie over the older graves.
                for(int row=0;row<2;row++)for(int i=0;i<5;i++){
                    int x=101+i*60,y=62+row*92,tone=(i*3+row)%4==0?2:3;
                    Set(x,y,38,70,tone);
                    Box(x+4,y+5,30,1,stone[1]);Box(x+4,y+64,30,1,stone[1]);Box(x+4,y+5,1,60,stone[1]);Box(x+33,y+5,1,60,stone[1]);
                    Oval(x+19,y+19,7,6,stone[1]);Oval(x+19,y+19,5,4,stone[tone]);
                    if((i+row)%3==1)Groove(x+6,y+36,x+31,y+45);
                }
                break;
            case "Choir Balcony":
                foreach(int side in new[]{-1,1})for(int k=0;k<3;k++){
                    int x=240+side*(103+k*36);
                    Box(x-2,Top+36+k*8,5,Bottom-Top-70-k*16,stone[1]);Box(x-1,Top+36+k*8,1,Bottom-Top-70-k*16,stone[4]);
                    for(int y=Top+46+k*8;y<Bottom-40-k*8;y+=21)Box(x-3,y,7,2,stone[0]);
                }
                break;
            case "Caravan Ledger":
                // The first count was kept in the floor.
                for(int row=0;row<4;row++)for(int i=0;i<6;i++){
                    int x=93+i*50,y=61+row*43;
                    uint n=ThirdLandscape.Mixed(i,row,77);
                    Set(x,y,44,37,n%4==0?2:3);
                    int count=(int)(n/7%6);
                    for(int k=0;k<count;k++){int a=x+8+k*5;Box(a,y+12+(int)(n>>k&1),1,11,stone[1]);Box(a+1,y+13,1,10,stone[4]);}
                    if(count==5)Line(x+6,y+21,x+31,y+13,1,stone[1]);
                }
                break;
            case "Royal Passage":
                Bow(240,145,66,49,0,Math.Tau,false);Bow(240,145,70,52,0,Math.Tau);
                for(int i=0;i<24;i++){
                    double a=i*Math.PI/12;int far=i%2==0?104:88;
                    if(Math.Abs(Math.Cos(a))>.96 || Math.Abs(Math.Sin(a))>.96)continue;
                    Groove(240+(int)(74*Math.Cos(a)),145+(int)(55*Math.Sin(a)),240+(int)(far*Math.Cos(a)),145+(int)(far*.75*Math.Sin(a)));
                }
                break;
            case "Frozen Guardhouse":
                // Two rows of stones, hollowed by boots that stood here for years.
                foreach(int side in new[]{-1,1})for(int row=0;row<2;row++)for(int i=0;i<6;i++){
                    int x=240+side*(118+row*32)-12,y=66+i*28;
                    Set(x,y,24,22,(i+row)%4==0?2:3);
                    foreach(int d in new[]{6,14}){Oval(x+d+1,y+11,2,5,stone[4]);Oval(x+d,y+10,2,5,stone[1]);Box(x+d-1,y+14,3,1,stone[2]);}
                }
                break;
            case "Storm Stair":
                // A ring for the four fires, with a round stone where each one stood.
                Bow(240,145,112,82,0,Math.Tau);
                for(int i=0;i<4;i++){
                    double a=(i+.5)*Math.PI/2;
                    int x=240+(int)(112*Math.Cos(a)),y=145+(int)(82*Math.Sin(a));
                    Oval(x,y+1,14,10,stone[4]);Oval(x,y,14,10,stone[1]);Oval(x,y,12,8,stone[3]);Oval(x,y,7,5,stone[1]);Oval(x,y,6,4,stone[2]);
                }
                break;
        }
    }
    void Star()
    {
        int count=sea?8:sand?7:6;
        for(int layer=1;layer>=0;layer--){
            string hue=layer==1?stone[0]:stone[4];
            for(int i=0;i<count;i++){
                double a=i*Math.Tau/count;
                for(int s=-1;s<=1;s+=2){
                    int x=240+(int)(82*Math.Sin(a)),y=145+layer+(int)(60*Math.Cos(a));
                    int u=240+(int)(35*Math.Sin(a+s*.43)),v=145+layer+(int)(25*Math.Cos(a+s*.43));
                    Line(x,y,u,v,2,hue);Line(u,v,240,145+layer,1,hue);
                }
            }
            for(int i=0;i<220;i++){
                double a=i*Math.Tau/220;
                if(i%11>1)Box(240+(int)(96*Math.Cos(a)),145+layer+(int)(71*Math.Sin(a)),2,1,hue);
            }
        }
    }
    // Four groups for each land. A hall never shows the same one twice.
    void Corner(int x,int y,int kind)
    {
        sheet.Contact(x+3,y+1,17,5,.5f);
        const string drum="101f2b 28444d 47707a 7ea39c c3dccb",clay="331b24 7a4334 a9653f d69355 f6cd88",wood="241a24 4b303a 734c43 9a6a50 c98f62",ice="1c3a5c 3a7096 6fb0cc a9dcec effdff";
        if(sea)switch(kind){
            case 0:
                // A fallen drum of a column and a few shells.
                Limb(x-9,y-6,x+9,y-4,7,7,drum);
                Orb(x+10,y-4,5,7,drum);Oval(x+10,y-4,2,3,"28444d");
                Box(x-14,y+1,4,3,"e7cfa6");Box(x-13,y,2,1,"fff3d2");Box(x+17,y+3,3,2,"d98f7c");
                break;
            case 1:
                // The foot of a pillar, still standing, with weed in the break.
                Plate(x-11,y-6,24,9,drum);
                for(int i=-8;i<=8;i++){int h=15+(i*i+i*5+40)%6;Box(x+i,y-6-h,1,h,i is -8 or 8?"101f2b":i<-4?"9dbab0":i<1?"7ea39c":i%3==0?"28444d":"47707a");Box(x+i,y-6-h,1,1,i<3?"c3dccb":"7ea39c");}
                for(int j=0;j<4;j++)for(int k=0;k<11-j*2;k++)Box(x-7+j*4+(int)(MathF.Sin(k*.6f+j)*1.4f),y-20+j%2*3+k,2,1,k%4==0?"6fa386":"2e645a");
                break;
            case 2:
                // Old net, floats and a jar that the sea carried in.
                for(int j=0;j<10;j++){int w=15-Math.Abs(j-6)*2+j%2;Box(x-w,y-9+j,w*2,1,"16282f");for(int i=-w+1;i<w-1;i+=3)Box(x+i+j%3,y-9+j,1,1,"8f8b6c");}
                Orb(x-8,y-7,3,3,wood);Orb(x+2,y-10,3,3,wood);Orb(x+9,y-7,7,6,"16282f 355a60 5a8586 8fb8a6 d6efdc");Oval(x+13,y-8,2,3,"16282f");
                break;
            default:
                // Coral has taken a broken bench.
                Limb(x-14,y-3,x+13,y-6,3,3,wood);Limb(x+3,y-3,x+10,y+1,2,2,wood);
                foreach(var (u,h) in new[]{(-9,13),(-4,18),(1,11),(6,15)}){Limb(x+u,y-3,x+u+(u&1)*2-1,y-h,2.6f,1.6f,"3a2633 6d4450 a5686a cf9488 efc8b0");Box(x+u-3,y-h+4,2,3,"a5686a");Box(x+u+2,y-h+6,2,2,"6d4450");}
                break;
        }else if(sand)switch(kind){
            case 0:
                // Clay jars left for the king.
                Orb(x-7,y-8,7,9,clay);Box(x-10,y-19,7,4,"331b24");Box(x-9,y-18,5,2,"d69355");
                Box(x-12,y-9,11,2,"2c6b72");
                Orb(x+8,y-5,6,6,"331b24 6d3a36 96563d bd7c4b e9b878");Box(x+5,y-13,7,4,"331b24");Box(x+6,y-12,5,2,"bd7c4b");
                break;
            case 1:
                // One jar has broken, and its sand has run out.
                Oval(x+7,y-1,12,4,"8a5540");Oval(x+6,y-2,10,3,"b57a4e");Box(x+1,y-4,8,1,"d6a068");
                Orb(x-6,y-7,8,8,clay);for(int j=0;j<9;j++)Box(x-3+j/2+j%2,y-14+j,7-j/2,1,"331b24");
                Box(x+12,y-4,5,3,"331b24");Box(x+13,y-4,3,2,"d69355");Box(x+4,y+1,4,2,"a9653f");
                break;
            case 2:
                // Tablets, stacked and counted.
                for(int j=0;j<4;j++){int a=x-13+j*2%3;Plate(a,y-4-j*5,22-j%2*2,6,"24161f 5d3a38 a86c46 c98a5a e8b880");for(int k=3;k<16;k+=4)Box(a+k,y-2-j*5,2,1,"5d3a38");}
                Plate(x+10,y-9,6,12,"24161f 5d3a38 96603f b97c50 dca670");Box(x+12,y-6,2,1,"5d3a38");Box(x+12,y-3,2,1,"5d3a38");
                break;
            default:
                // A rolled mat and a basket.
                Limb(x-13,y-3,x+4,y-7,4,4,"331b24 6e3b34 9a4a3c c06d4c e09a68");Oval(x+5,y-7,2,3,"331b24");Box(x-9,y-8,2,7,"e8cfa4");Box(x-1,y-10,2,7,"e8cfa4");
                Orb(x+11,y-4,6,6,"331b24 6b4a34 94704a bb9560 e2c488");for(int j=0;j<3;j++)Box(x+6,y-7+j*3,11,1,"6b4a34");Oval(x+11,y-9,4,1,"331b24");
                break;
        }else{
            switch(kind){
                case 0:
                    for(int i=-2;i<=2;i++){
                        int h=27-Math.Abs(i)*6;
                        for(int j=0;j<h;j++){
                            int w=Math.Min(4,j/2),a=x+i*6+i*(h-j)/7;
                            Box(a-w-1,y-h+j,2*w+2,1,"1c3a5c");Box(a-w,y-h+j,w,1,"9fdcec");Box(a,y-h+j,w,1,"4684a8");
                            if(w>2)Box(a-w,y-h+j,1,1,"effdff");
                        }
                    }
                    break;
                case 1:
                    // Spears that nobody came back for.
                    foreach(var (u,v) in new[]{(-10,-29),(-4,-33),(4,-27)}){Line(x-3+u/3,y,x+u,y+v,3,"16203a");Line(x-3+u/3,y,x+u,y+v,1,"9a6a50");Box(x+u-1,y+v-5,3,6,"16203a");Box(x+u,y+v-5,1,5,"d3e6ef");}
                    Orb(x+9,y-7,7,8,"16203a 3a4a66 5b7391 8fa9bf d3e6ef");Oval(x+9,y-7,2,2,"16203a");Box(x+5,y-11,4,1,"effdff");
                    break;
                case 2:
                    // A crate and a keg, frozen to the floor.
                    Plate(x-14,y-15,17,17,wood);Box(x-13,y-9,15,1,"4b303a");Line(x-11,y-2,x,y-13,1,"4b303a");
                    Orb(x+10,y-6,6,8,wood);Box(x+5,y-10,11,1,"8fa9bf");Box(x+5,y-3,11,1,"8fa9bf");
                    Box(x-14,y-17,18,3,"d5ecf3");Box(x+5,y-15,10,2,"d5ecf3");for(int i=0;i<16;i+=3)Box(x-13+i,y-14,1,2+i%4,"b9dcec");
                    break;
                default:
                    // Cut blocks from the ice store.
                    Plate(x-15,y-10,17,12,ice);Plate(x-15,y-14,17,5,"1c3a5c 8fcfe2 b9e8f2 e2f9fd ffffff");
                    Plate(x+3,y-7,13,9,ice);Plate(x+3,y-10,13,4,"1c3a5c 8fcfe2 b9e8f2 e2f9fd ffffff");
                    Plate(x-9,y-22,14,9,ice);Plate(x-9,y-25,14,4,"1c3a5c 8fcfe2 b9e8f2 e2f9fd ffffff");
                    break;
            }
            for(int i=-15;i<16;i+=3)Box(x+i,y-1-random.Next(2),4,3,"d5ecf3");
        }
    }
}
