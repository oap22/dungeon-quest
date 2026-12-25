using Godot;
using System;

public partial class Room
{
    Canvas riverbed;
    bool riverHungry;
    readonly System.Collections.Generic.List<(int X,int Y,string Key)> bankTrees=new();
    const int RiverMargin=290,RiverWidth=1120,Falls=1190;
    static int Bend(int y)=>(int)Visit.RiverCenter(y);
    // The near waterline stays clear of the walking lane, which ends at 105.
    static int Shore(int y)=>Bend(y)+111+(int)(Noise(y,7,23)*7+Noise(y,8,7)*3-Visit.StreamMouth(y));
    // The far bank comes close at the old waterfall.
    static int FarShore(int y)
    {
        float near=Math.Clamp(1-Math.Max(960-y,y-Falls-10)/70f,0,1);
        near=near*near*(3-2*near);
        float open=322+30*MathF.Sin(y/113f)+Noise(y,9,31)*26,close=184+Noise(y,9,17)*9;
        int far=Bend(y)+(int)(open+(close-open)*near);
        // The falls have worn a pool into the bank. The cliff hides its upper rim.
        float dip=(y-1213)/31f;
        int pool=Bend(Falls)+216+(int)(58*MathF.Sqrt(Math.Max(0,1-dip*dip))+Noise(y,17,7)*5);
        if(y is >1150 and <1196)return Math.Max(far,(int)Mathf.Lerp(far,pool,Mathf.SmoothStep(1150,1196,y)));
        return y>=1196 && dip<1?Math.Max(far,pool):far;
    }
    // A side stream runs under the footbridge.
    static (int Top,int Bottom) Stream(int across)
    {
        float t=Math.Clamp((-across-60)/300f,0,1);
        int middle=694+(int)(34*t+9*MathF.Sin(across/37f)*t),half=(int)(58-30*t+Noise(across,3,19)*5);
        return (middle-half,middle+half);
    }

    // The waterline, bridge boards and traveller all sample the same path in world space.
    Canvas Riverbed()
    {
        PlantArt();
        bankTrees.Clear();growing.Clear();
        int h=Visit.RiverLength+RiverMargin*2,left=-RiverMargin,right=RiverWidth-RiverMargin,end=h-RiverMargin;
        var g=new Canvas(RiverWidth,h,RiverMargin,RiverMargin);
        string[] green={"4d7638","597f3b","66903e","7d9f45"},dry={"66643a","757040","857d44","9a8f4e"},
            floor={"33553a","3d623b","476e3b","557c3e"},earth={"8f7250","a28259","b19264","c1a275"},
            deep={"28546a","2d5c70","336779"},shallow={"3b7480","46838a","5a9896"},murk={"2f5557","37605f","426d68"};
        var streams=new (int Top,int Bottom)[RiverWidth];
        for(int i=0;i<RiverWidth;i++)streams[i]=Stream(i-520);
        for(int y=-RiverMargin;y<end;y++){
            int bend=Bend(y),shore=Shore(y),far=FarShore(y);
            // Flat four by two pixel cells keep the ground calm. Rows shift so no grid shows.
            int row=y>>1,slip=Hash(row,2)&3;
            if((y&1)==0)for(int x=left-slip;x<right;x+=4){
                int a=x-bend;
                float n=Noise(x+row,row*3-x/2,41)*.75f+Noise(x-row,row*2+x/3,10)*.25f+(Hash(x>>2,row)&7)*.016f-.05f;
                int tone=Math.Clamp((int)(n*5.4f)-1,0,3);
                bool stream=a<-46 && a>-520 && y>streams[a+520].Top && y<streams[a+520].Bottom;
                if(stream || Visit.Footbridge(y) && a>=-46 && x<shore || x>=shore-3 && x<far+3){
                    int edge=stream?Math.Min(y-streams[a+520].Top,streams[a+520].Bottom-y):
                        Math.Min(x-shore,far-x);
                    if(Visit.Footbridge(y) && a>-60 && x<shore+40)edge=Math.Max(edge,40);
                    float depth=edge+n*26;
                    var set=depth<27?shallow:y<1000+n*400+(Hash(x>>2,row)&31)?murk:deep;
                    Dab(g,x,y,4,2,set[Math.Min(2,depth<27?2-(int)(depth/14):tone)]);
                    continue;
                }
                float drought=(600-y)/220f+(n-.5f)*1.6f;
                bool wood=a<-104-n*48 && y is >520 and <2320 || a>200;
                Dab(g,x,y,4,2,(drought>0?dry:wood?floor:green)[tone]);
            }
            // Trodden earth with two worn ruts.
            int west=bend-38+(int)(Noise(y,1,17)*9-Noise(y,2,5)*4),east=bend+38+(int)(Noise(y,3,19)*9-Noise(y,4,5)*4);
            for(int x=west;x<east;x+=3){
                int side=Math.Min(x-west,east-x),a=x-bend;
                float n=Noise(x,y,27)*.7f+(Hash(x/3,y>>1)&7)*.05f;
                int tone=side<4?0:Math.Clamp((int)(n*4.6f)-(a is >-21 and <-11 or >10 and <20?1:0),0,3);
                Dab(g,x,y,Math.Min(3,east-x),1,side<2?"7a6440":earth[tone]);
            }
        }
        // Calm bands on the water: short strokes in loose groups, never single dots.
        for(int i=0;i<5200;i++){
            int y=left+Hash(i,61)%(h-20),x=Shore(y)+12+Hash(i,62)%430;
            int far=FarShore(y),w=5+Hash(i,63)%15;
            if(x+w>far-6 || Noise(x,y*2,52)<.46f)continue;
            Dab(g,x,y,w,1,i%5==0?"7fb0ac":y<Falls?"4d7a74":"437a8a");
            if(i%3==0)Dab(g,x+3,y+2,w/2,1,y<Falls?"28494f":"234a62");
        }
        Scatter(g,left,right,end);
        Shores(g,end);
        Waterfall(g);
        Crossing(g);
        Landing(g);
        Roadside(g,left,end);
        bankTrees.Sort((p,q)=>p.Y.CompareTo(q.Y));
        foreach(var (x,y,key) in bankTrees)if(!InRim(x,y))TreeShade(g,x,y,key);
        growing.Sort((p,q)=>p.Y.CompareTo(q.Y));
        return g;
    }
    // Grass, flowers and stones in the painted strokes of the town meadow.
    static void Scatter(Canvas g,int left,int right,int end)
    {
        for(int i=0;i<15500;i++){
            int y=left+Hash(i,71)%(end-left),a=-500+Hash(i,72)%1010,s=Hash(i,73),x=Bend(y)+a;
            if(x<left || x>right)continue;
            bool water=x>Shore(y)-6 && x<FarShore(y)+8;
            var (top,bottom)=Stream(a);
            if(water || a<-40 && y>top-4 && y<bottom+4 || Visit.Footbridge(y) && a>-60)continue;
            bool path=Math.Abs(a)<34;
            if(path){
                if(i%5==0){Dab(g,x,y+1,3,1,"7d5d40");Dab(g,x,y,3,1,"d3b080");}
                continue;
            }
            // Leave quiet patches between the clumps.
            if(Noise(x,y,44)<.42f && Math.Abs(a)>46)continue;
            bool dry=y<600+(Noise(x,y/2*3,38)-.5f)*350;
            if(dry)Tuft(g,x,y,s,"cdb765","a49648","5a5632");
            else if(a<-128 && y is >520 and <2320 || a>200)Tuft(g,x,y,s,"8dab4c","5f8a40","28463a");
            else Tuft(g,x,y,s);
            if(i%19==0 && !dry){
                string petal=i%4==0?"f0e6c4":i%4==1?"e6b64c":i%4==2?"b98bc0":"d8705a";
                for(int k=0;k<3;k++){
                    int u=x+k*5-3,v=y+3+Hash(k,i)%5;
                    Dab(g,u,v+1,1,2,"3f6a38");Dab(g,u-1,v,3,1,petal);Dab(g,u,v-1,1,1,"fff2c0");
                }
            }
            else if(i%31==0)Rock(g,x,y,3+s%3,2+s%2);
        }
    }
    // An undercut bank, wet stones and reeds along both waterlines.
    void Shores(Canvas g,int end)
    {
        for(int y=-RiverMargin;y<end;y++){
            if(Visit.Footbridge(y))continue;
            int x=Shore(y),far=FarShore(y);
            bool dry=y<600+(Noise(y,12,29)-.5f)*220;
            Dab(g,x-5,y,3,1,Hash(y>>1,3)%3==0?dry?"b5a558":"9db04f":dry?"8a8048":"6f913f");
            Dab(g,x-2,y,2,1,dry?"5f5838":"4a6638");
            Dab(g,x,y,3,1,Hash(y>>2,4)%3==0?"80603f":"6a4c39");
            Dab(g,x+3,y,2,1,"3c2f33");
            // The bank stands above the river and shades it to the right.
            for(int i=0;i<11;i++)g.Tint(x+5+i,y,Canvas.Ink("12203a"),i<7?.5f:.28f);
            if(Hash(y/7,5)%3!=0)Dab(g,x+15+Hash(y/7,6)%4+(y%7<4?0:1),y,1+(y%7==3?2:0),1,"9cc8bf");
            Dab(g,far-2,y,2,1,"8fbcb0");
            Dab(g,far,y,3,1,"5a4438");Dab(g,far+3,y,3,1,Hash(y>>1,8)%3==0?"9db04f":"55793a");
        }
        (int,int) near=(0,-999),beyond=(0,-999);
        for(int y=-RiverMargin;y<end;y+=5){
            int s=Hash(y,14),x=Shore(y);
            if(Visit.Footbridge(y) || y is >1150 and <1216)continue;
            if(Noise(y,15,40)>.44f){
                if(s%3==0)Rock(g,x+3+s%4,y,5+s%4,3+s%2);
                else if(s%3==1)Rock(g,x+9+s%5,y+2,3+s%2,2);
            }else if(s%3==0)Clump(x+5+s%5,y,s%12,ref near);
            int far=FarShore(y);
            if(s%4==0)Rock(g,far-1,y,4+s%4,3);
            else if(s%4==1 && y is <1096 or >1200)Clump(far-4,y,s/4%12,ref beyond);
            // Lilies rest in the slack water near the bends.
            if(s%11==0 && Noise(y,16,60)>.5f){
                for(int k=0;k<3;k++)g.Contact(x+28+s%22+k*9-(k%2)*3,y+k*4%7+2,6,2,.35f);
                Grow(x+26+s%22,y,"lily",s/11%2,x,y);
            }
        }
    }
    // A mossy cliff on the far bank. The moving water is drawn each frame.
    static void Waterfall(Canvas g)
    {
        int bend=Bend(Falls);
        string[] rock={"252e3b","33404b","44525b","59686b","76837a","99a18c"};
        // The bank's own edge carries on down the rock as one line, then spreads at the foot.
        int corner=FarShore(1106);
        int Face(int y)=>corner-(int)(7*MathF.Pow(Math.Clamp((y-1106)/96f,0,1),2)+Noise(y,25,11)*3*Math.Clamp((y-1112)/20f,0,1));
        for(int x=corner-14;x<RiverWidth-RiverMargin;x++){
            int top=1104+(int)(Noise(x,21,29)*9),foot=1200+(int)(Noise(x,22,13)*7);
            for(int y=top;y<foot;y++){
                int skin=x-Face(y);
                if(skin<0){
                    if(skin>-3 && y<1112 || skin==-1 && Noise(y,30,6)>.52f)Dab(g,x,y,1,1,"8fbcb0");
                    else if(skin>-9)g.Tint(x,y,Canvas.Ink("12203a"),skin>-5?.45f:.25f);
                    continue;
                }
                // Broken pillars of rock between three staggered ledges. Each has a lit cap and left face, a flat front and a dark right face.
                int tier=0,roof=top,floor,left,right,block;
                while(true){
                    // The edges of a pillar step sideways now and then, so no line runs straight.
                    (left,right,block)=CliffBlock(x-corner+14+Hash(y/7,tier)%3,tier);
                    int chip=left<1 || right<1?1:0;
                    floor=tier==3?foot+9:1104+26*(tier+1)+block%17-8+tier+chip-(block%2==0?left:right)/(3+block/2%4);
                    if(y<floor)break;
                    roof=floor;tier++;
                }
                int deep=y-roof,low=floor-y,lit=1+block%3,dark=3+block/3%5;
                int tone=(block/11%3==0?1:2)+(tier<2 && block%2==0?1:0);
                if(deep<2+block/7%2 && right>1)tone=Math.Min(5,tone+3-(deep>0?1:0));
                else if(left<lit+(deep/6+block)%2)tone+=deep<16?2:1;
                else if(right<dark-(deep/5+block)%2)tone-=right<2 || low<5?2:1;
                else if(low<3+(left/3+block)%3)tone--;
                // One slanting break runs over the larger fronts, lit below and dark above.
                else if(left+right>12 && block%5<3 && (deep-left/2-block%9)is 7 or 8)tone+=(deep-left/2-block%9)==7?-1:1;
                tone=Math.Clamp(tone,0,5);
                if(skin<8)tone=Math.Clamp(tone,1,4);
                Dab(g,x,y,1,1,skin<3-(y-top)/9?"5a4438":skin<2?"33404b":rock[tone]);
            }
            // Turf hangs over the rim. Foam marks the foot.
            int hang=3+(int)(Noise(x,23,5)*7);
            if(x<corner)continue;
            hang=Math.Min(hang,2+(x-corner)/2);
            Dab(g,x,top-2,1,hang,"5f8a3b");Dab(g,x,top-2,1,2,"9db04f");
            Dab(g,x,top+hang-2,1,1,"2f4a35");
            for(int j=0;j<5;j++)g.Tint(x,top+hang-1+j,Canvas.Ink("111c2f"),.4f-j*.07f);
            for(int j=0;j<14;j++)g.Tint(x,foot+j,Canvas.Ink("12203a"),.5f-j*.034f);
        }
        // Moss sits on the ledges and a few fallen stones lie at the foot.
        for(int i=0;i<26;i++){
            int x=corner+12+Hash(i,96)%(RiverWidth-RiverMargin-corner-12),w=4+Hash(i,97)%9,tier=i%3;
            for(int k=0;k<w;k++){
                int y=1104+26*(tier+1)+CliffBlock(x+k-corner+14,tier).Seed%17-8+tier;
                Dab(g,x+k,y-1,1,2,k<w/2?"7f9a45":"55793a");
                if(Hash(k,i)%3==0)Dab(g,x+k,y+1,1,2+Hash(i,k)%3,"3f6a45");
            }
        }
        for(int i=0;i<13;i++){
            int s=Hash(i,98),x=corner+24+i*31+s%17;
            if(x<FarShore(1211)+12)continue;
            Rock(g,x,1207+s%7,5+s%5,3+s%3);
            if(s%2==0)Rock(g,x+9,1211+s%5,3,2);
        }
        // A creek narrows into a notch in the rim and quickens before the drop.
        for(int y=930;y<1109;y++){
            int x=bend+199+Creek(1108-y);
            // It wells up between stones, so its head is round.
            float open=Math.Min(1,(y-929)/20f);int cut=(int)(19*(1-MathF.Sqrt(1-(1-open)*(1-open))));
            if(y>1084)cut+=(int)(5*Mathf.SmoothStep(1084,1107,y));
            Dab(g,x-4+cut,y,46-2*cut,1,"4f6b3a");Dab(g,x-2+cut,y,42-2*cut,1,"5a4438");Dab(g,x+cut,y,38-2*cut,1,"3b7480");
            if(cut>4 && y<960)continue;
            Dab(g,x+3+cut,y,7,1,"2b5466");
            if(Hash(y,24)%3==0 && y<1066+Hash(y,26)%24)Dab(g,x+8+Hash(y,25)%14,y,9,1,"8fbcb0");
            if(y%13==0 && y<1096){Rock(g,x-3+cut,y,4,3);Rock(g,x+40-cut,y+4,4,3);}
        }
        int spring=bend+199+Creek(178);
        foreach(var (x,y,w,h) in new[]{(4,933,7,5),(17,928,9,7),(31,932,8,5),(-1,942,5,4),(40,941,6,4)})Rock(g,spring+x,y,w,h);
        // Wet rock darkens on both sides of the water, with moss where the spray lands.
        for(int side=-1;side<=1;side+=2)for(int j=0;j<98;j++){
            int edge=bend+218+side*(19+j/20),reach=5+(int)(Noise(j,61+side,9)*9);
            for(int i=0;i<reach;i++)g.Tint(edge+side*i,1106+j,Canvas.Ink("111c2f"),i<reach/2?.62f:.34f);
            if(Noise(j,64+side,7)>.6f)Dab(g,edge+side*(4+Hash(j>>2,65)%4),1106+j,3,1,j%5<2?"6f913f":"3f6a45");
        }
        // Shoulders of stone frame the notch and the pool.
        foreach(var (x,y,w,h) in new[]{(-1,1104,6,4),(39,1105,6,4),(-23,1201,8,6),(-10,1204,9,6),(-18,1211,6,4),(52,1202,10,7),(63,1208,7,5)})
            Rock(g,bend+199+x,y,w,h);
    }
    // The rock column at one place of a tier: distance to its left and right edges, and its own seed.
    static (int Left,int Right,int Seed) CliffBlock(int x,int tier)
    {
        int at=-Hash(tier,99)%9;
        for(int i=0;;i++){
            int wide=10+Hash(i,100+tier)%13;
            if(x<at+wide)return (x-at,at+wide-1-x,Hash(i,110+tier));
            at+=wide;
        }
    }
    void Crossing(Canvas g)
    {
        // Lips of turf and earth where the lane meets the stream.
        for(int a=-520;a<88;a++){
            var (top,bottom)=Stream(a);
            int x=Bend(top)+a,z=Bend(bottom)+a;
            // Before the corner the turf sinks and the bank thins out into the curve of the river bank.
            int thin=a<69?0:Math.Min(3,(a-65)/5+(a%7==0?1:0)),deep=a<72?9:Math.Max(0,9-(a-69)/2-Hash(a/4,29)%3);
            for(int j=0;j<thin;j++)Dab(g,x,top-3+j,1,1,"597f3b");
            Dab(g,x,top-3+thin,1,3,(a&3)==0?"9db04f":"5f8a3b");
            Dab(g,x,top+thin,1,4-thin,"6a4c39");if(a<84)Dab(g,x,top+4,1,a<76?2:1,"3c2f33");
            for(int j=a<76?6:a<84?5:4;j<6+deep;j++)g.Tint(x,top+j,Canvas.Ink("12203a"),j<11-(9-deep)/2?.5f:.28f);
            Dab(g,z,bottom-1,1,1,"8fbcb0");Dab(g,z,bottom,1,2,"5a4438");Dab(g,z,bottom+2,1,2,(a&3)==1?"9db04f":"5f8a3b");
            if(a%11==0 && Math.Abs(a)>52){
                int s=Hash(a,27);
                if(s%2==0)Rock(g,x,top+5,4+s%3,3);else Reeds(g,z,bottom,s);
            }
        }
        for(int i=0;i<230;i++){
            int a=-500+Hash(i,28)%470,x=Bend(694)+a;
            var (top,bottom)=Stream(a);
            int y=top+16+Hash(i,29)%Math.Max(1,bottom-top-26);
            Dab(g,x,y,5+i%11,1,i%4==0?"8fbcb0":"5a9896");
        }
        // Boulders and reeds round off the corners where stream and river meet.
        foreach(var (y,down) in new[]{(634,-1),(755,1)}){
            for(int i=0;i<9;i++){
                int s=Hash(i,y),b=y+down*i*4,a=Shore(b)+s%5;
                if(s%3!=0)Rock(g,a,b,4+s%4,3+s%2);
                if(i%3==1)Reeds(g,a+5,b+2,s);
            }
        }
        // Bridge shadow on the water, then beams, boards, rails and posts.
        for(int y=640;y<=762;y++)for(int i=0;i<14;i++)g.Tint(Bend(y)+44+i,y,Canvas.Ink("0f1a33"),i<10?.55f:.3f);
        for(int y=634;y<=754;y++){
            int x=Bend(y),v=(y-634)%9,board=(y-634)/9;
            Dab(g,x-44,y,89,1,"33222a");
            string[] wood=board%3==0?new[]{"d19a5c","a96f41","9b633b","7b4b32"}:board%3==1?new[]{"c48b51","9c653c","905a37","6f432f"}:new[]{"dba76a","b27947","a26a40","80503a"};
            if(v<8)Dab(g,x-41,y,83,1,v==0?wood[0]:v<4?wood[1]:v<7?wood[2]:wood[3]);
            if(v==3)Dab(g,x-30+Hash(board,31)%40,y,9+board%7,1,wood[3]);
            if(v==5)Dab(g,x-22+Hash(board,32)%40,y,6,1,wood[0]);
            if(v==2){Dab(g,x-33,y,2,2,"4a3030");Dab(g,x+32,y,2,2,"4a3030");Dab(g,x-33,y,1,1,"e6c08c");Dab(g,x+32,y,1,1,"e6c08c");}
            for(int i=0;i<6;i++)g.Tint(x-37+i,y,Canvas.Ink("1b1830"),.42f-i*.05f);
            foreach(int k in new[]{-44,39}){
                Dab(g,x+k,y,6,1,"3c2529");Dab(g,x+k+1,y,3,1,"8a5a38");Dab(g,x+k+1,y,1,1,"c89058");
            }
        }
        for(int y=636;y<=756;y+=24){
            int x=Bend(y);
            foreach(int k in new[]{-46,38}){
                g.Contact(x+k+7,y+1,8,2,.4f);
                Dab(g,x+k,y-15,9,17,"2c1d27");Dab(g,x+k+1,y-14,7,15,"8a5534");
                Dab(g,x+k+1,y-14,2,15,"b87a48");Dab(g,x+k+1,y-15,7,3,"e0aa6a");Dab(g,x+k+1,y-6,7,2,"cbb58a");
            }
        }
    }
    static void Landing(Canvas g)
    {
        // The landing reaches from the near shore towards the spray.
        int pier=Bend(Falls)+100;
        for(int x=pier;x<pier+62;x++)for(int j=0;j<9;j++)g.Tint(x+3,1210+j,Canvas.Ink("0f1a33"),.55f-j*.04f);
        for(int j=0;j<10;j++){
            int x=pier+j*6;
            Dab(g,x,1170,6,39,"33222a");
            Dab(g,x,1171,5,33,j%3==1?"9b633b":j%3==2?"b27947":"a96f41");
            Dab(g,x,1171,1,33,"dba76a");
            Dab(g,x+1+j%3,1178+Hash(j,33)%15,1,6,"7b4b32");
            Dab(g,x,1204,6,4,"6f432f");
        }
        foreach(int x in new[]{pier+16,pier+54})foreach(int y in new[]{1172,1211}){
            Dab(g,x,y-9,6,13,"2c1d27");Dab(g,x+1,y-8,4,11,"8a5534");Dab(g,x+1,y-8,1,11,"b87a48");Dab(g,x+1,y-9,4,2,"e0aa6a");
        }
    }
    // Trees, fences, crops and scarecrows on the land side.
    void Roadside(Canvas g,int left,int end)
    {
        for(int y=left+20;y<end+60;y+=19){
            int bend=Bend(y);
            var (top,bottom)=Stream(-170);
            for(int i=0;i<4;i++){
                int s=Hash(y*5+i,81),a=i<3?-140-s%120-i*85:FarShore(y)-bend+26+s%60,x=bend+a;
                if(i<3 && y is <520 or >2300)continue;
                if(i<3 && y>top-12 && y<bottom+70)continue;
                if(i==3 && (s%3==0 || y is >1085 and <1230 || y is >900 and <1086 && a<350))continue;
                if(s%7==0){
                    // A gap for a mossy stump, stones or low brush.
                    if(s%2==0){g.Contact(x+3,y,17,4,.4f);g.BlendRect(art["bush"],new(0,0,40,24),new(x-20,y-22));}
                    else{
                        g.Contact(x+3,y+1,11,4,.4f);
                        Dab(g,x-8,y-9,16,10,"3a2a2c");Dab(g,x-7,y-8,14,9,"6d4a35");Dab(g,x-7,y-8,4,9,"8f6444");
                        Disc(g,x,y-9,8,3,"3a2a2c");Disc(g,x,y-9,7,2,"c29a68");Disc(g,x,y-9,3,1,"94704a");Dab(g,x-8,y-4,4,3,"7f9a45");
                    }
                    continue;
                }
                bankTrees.Add((x,y+s%11,s%5<2?"elm":"tree"));
            }
            if(y is >520 and <2300 && !(y>top-14 && y<bottom+20)){
                int s=Hash(y,82),x=bend-126-s%9;
                if(s%3==0){g.Contact(x+3,y,17,4,.4f);g.BlendRect(art["bush"],new(0,0,40,24),new(x-20,y-22));}
            }
        }
        if(riverHungry)TallShade(g,end);
        RailFence(g,left,end);
        // Tilled rows run beside the fence. Each plant shades the next furrow.
        // In the famine the tall wheat beside the river leans over the fence, up the river.
        if(riverHungry)TallField(g,left,end);
        Wheat(g,left);
        // Each row steps aside from the last one, and no head may cover another.
        var heads=new System.Collections.Generic.List<(int X,int Y)>();
        for(int y=left+8;y<end;y+=y<500?9:11){
            if(y<2320 || riverHungry)continue;
            int bend=Bend(y),row=y/11;
            for(int x=bend-136-(row&1)*8-Hash(y,84)%7;x>left-8;x-=17){
                int s=Hash(x,y),a=x+s%5,b=y+s/16%7;
                if(Noise(x,y,60)<.2f || s%9==0)continue;
                // The first two plants of a row stand at the fence and move with the wind.
                bool moves=x>bend-136-17-17 && !Array.Exists(strawmen,v=>b>v-62 && b<v+6 && Math.Abs(a-Bend(v)+151)<34);
                float patch=Noise(x,y+300,70);
                int seed=s%16+16*Math.Min(4,(int)(patch*5));
                if(moves){patch=FieldPatch(seed/16);s=seed%16*17+seed%7;}
                var head=(X:a,Y:b-FlowerTall(s,patch));
                if(heads.Exists(h=>Math.Abs(h.X-head.X)<8 && Math.Abs(h.Y-head.Y)<9))continue;
                if(heads.Count>120)heads.RemoveRange(0,40);
                heads.Add(head);
                if(moves){FlowerShade(g,a,b);Grow(a,b,"flower",seed,x,y);}
                else Sunflower(g,a,b,s,patch);
            }
        }
        if(!riverHungry)foreach(int y in strawmen)PlaceScarecrow(g,Bend(y)-151,y);
    }
    static void FlowerShade(Canvas g,int a,int b)
    {
        for(int i=0;i<9;i++)for(int j=0;j<2;j++)g.Tint(a-1+i+j,b+j,Canvas.Ink("1a2a35"),.45f);
        g.Contact(a+2,b+1,6,2,.36f);
    }
    static int FlowerTall(int s,float patch)=>9+(int)(patch*13)+s%5;
    static void Sunflower(Canvas g,int a,int b,int s,float patch)
    {
        FlowerShade(g,a,b);
        // Taller plants grow in patches. Some heads are young, some hang in shade.
        int tall=FlowerTall(s,patch),face=b-tall,size=s%7<2?3:s%5==0?4:5;
        bool shade=patch<.42f || s%6==0;
        string rim=shade?"8a5426":"a8652a",petal=shade?"b9812a":s%7==0?"d08c2c":"e3a630",lit=shade?"dba53a":"f8d058";
        Dab(g,a,face,2,tall,"3d6334");Dab(g,a,face,1,tall,"6f9643");
        Dab(g,a-6,b-6,6,3,"4c7a38");Dab(g,a-6,b-7,4,2,"9db04f");Dab(g,a+2,b-9,6,3,"3a6234");Dab(g,a+2,b-10,4,1,"7d9f45");
        int deep=size==3?3:4;
        Disc(g,a,face,size,deep,rim);Disc(g,a,face-1,size,deep,petal);Disc(g,a-1,face-2,size-2,2,lit);
        if(size==3){Dab(g,a-1,face-1,2,2,"7a4a2a");return;}
        // Petal tips, and a seed disc that follows the light.
        foreach(var (u,v) in new[]{(-size-1,-1),(size+1,0),(-2,-6),(2,-6),(-3,4),(3,4)})Dab(g,a+u,face+v,1,1,petal);
        int turn=s/16%3-1;
        Disc(g,a+turn,face-1,2,2,"5e3526");Dab(g,a+turn-1,face-2,2,1,"8b5636");
    }
    void PlaceScarecrow(Canvas g,int x,int y)
    {
        Scarecrow(g,x,y,riverHungry);
        Grow(x,y,"straw",0,x,y);
    }
    // The one beside the road stands in front of the wheat that moves.
    void RoadScarecrow()
    {
        float gust=MathF.Sin(clock*1.1f)+.35f*MathF.Sin(clock*2.7f);
        int lean=gust>.55f?1:gust<-.55f?-1:0;
        string key=(visit.Starving?"straw-away":"straw")+lean;
        if(!art.ContainsKey(key)){
            var g=new Canvas(100,80,40,66);
            Scarecrow(g,0,0,visit.Starving);Loose(g,0,0,lean);
            art[key]=g.Image;
        }
        Stamp(key,874-40,198-66);
    }
    // While the wheat is empty they stand with their backs to the road and look at the mill.
    static void Scarecrow(Canvas g,int x,int y,bool away,bool ground=true)
    {
        if(ground)StrawShade(g,x,y);
        Dab(g,x-2,y-48,5,53,"4a2c25");Dab(g,x-1,y-48,1,53,"8a5a3c");
        Dab(g,x-24,y-37,49,4,"553125");Dab(g,x-24,y-37,49,1,"9a6842");
        // The coat that the strawmen wear, with a lit shoulder and ragged hem.
        Dab(g,x-17,y-37,34,9,"2a1f36");Dab(g,x-16,y-36,32,6,"5f4a6e");Dab(g,x-16,y-36,18,2,"a48bb0");
        for(int i=-11;i<=11;i++){
            int hem=16+Hash(i,91)%7;
            Dab(g,x+i,y-32,1,hem-6,i is -11 or 11?"2a1f36":i<-4?"7b628c":i<5?"5f4a6e":"43334f");
        }
        Dab(g,x-1,y-31,1,17,"2a1f36");
        Dab(g,x-8,y-25,6,6,"4d6034");Dab(g,x-8,y-25,6,1,"93a862");
        if(!away)for(int i=0;i<3;i++)Dab(g,x+1,y-29+i*5,2,2,"fbd687");
        Dab(g,x-8,y-52,17,16,"4b2c28");Dab(g,x-7,y-51,15,14,"b57f45");Dab(g,x-7,y-51,10,13,"d9a65b");
        if(away)for(int i=0;i<5;i++)Dab(g,x-6+i*3,y-49+i%2,1,9,"b57f45");
        else{
            Dab(g,x-4,y-46,2,3,"33202b");Dab(g,x+3,y-46,2,3,"33202b");
            for(int i=0;i<4;i++)Dab(g,x-4+i*2,y-41+i%2,2,1,"583228");
        }
        Dab(g,x-9,y-38,18,3,"d3a044");
        Dab(g,x-8,y-54,17,4,"3a2329");Dab(g,x-8,y-54,17,2,"9a6440");Dab(g,x-6,y-60,13,7,"6b4231");Dab(g,x-5,y-60,7,3,"b27b4c");
        Dab(g,x-6,y-55,13,1,"3a2329");
    }

    // A short shadow of post, coat and arms. It ends in two uneven steps before the fence.
    static void StrawShade(Canvas g,int x,int y)
    {
        var night=Canvas.Ink("12182f");
        for(int k=0;k<29;k++){
            int half=k<7?1:k<20?3:k<25?2:1,middle=y+5+k*2/5,tail=k>24?2:0;
            for(int j=-half+(k%7==3?1:0);j<=half-tail/2;j++)g.Tint(x+k,middle+j,night,k>23 || j==half?.24f:.42f);
        }
        // The arms lie across it.
        for(int k=-9;k<=9;k++)for(int j=0;j<2;j++)g.Tint(x+19+k,y+13+k/4+(k<0?-1:0)+j,night,Math.Abs(k)<5?0:.28f);
        g.Contact(x+1,y+5,7,2,.45f);
    }

    void DrawRiver()
    {
        if(riverbed==null || riverHungry!=visit.Starving){riverHungry=visit.Starving;riverbed=Riverbed();}
        frame.BlitRect(riverbed,new(cx+View.Left,cy+View.Top,View.Width,View.Height),Canvas.Window.Position);
        WaterLight();
        // The wood on the land side ends north of the field, so its trunks stand behind the crops. The far wood stands before the reeds.
        BankTrees(false);
        Swaying();
        BankTrees(true);
        DrawRiverChest();
        // Tone the scenery only. Foes, warnings and the traveller keep full contrast.
        Evening();
        int px=(int)Math.Round(visit.Feet.X-visit.Camera.X),py=(int)Math.Round(visit.Feet.Y-visit.Camera.Y);
        DrawBattle(px,py);
        foreach(var tree in bankTrees){
            if(tree.Y<=visit.Feet.Y || tree.Y>=cy+View.Bottom+80)continue;
            bool near=Math.Abs(visit.Feet.X-tree.X)<43 && tree.Y-visit.Feet.Y<80;
            // The ears before these trunks are drawn already. Only the crown can hide a traveller.
            int tall=InRim(tree.X,tree.Y)?60:80;
            frame.BlendRect(Dusk(near?tree.Key+"6":tree.Key),new(0,0,64,tall),new(tree.X-32-cx,tree.Y-75-cy));
        }
        Corners();
        Sprinkle(false);
        if(visit.AtFalls)Prompt(visit.Spray>0?"Cold spring water":"Catch the spray",Foot(249),visit.Spray<=0);
        DrawHealth();
        if(visit.BesideChest)Prompt("Open chest",Foot(249));
    }
    void BankTrees(bool far)
    {
        foreach(var tree in bankTrees){
            bool rim=InRim(tree.X,tree.Y);
            if(tree.X>Bend(tree.Y)==far && (rim || tree.Y<=visit.Feet.Y) && tree.Y>=cy+View.Top-5 && tree.Y<cy+View.Bottom+80)Stamp(tree.Key,tree.X-32,tree.Y-75);
        }
    }
    // Crowns in front of the traveller take the evening tone before they are drawn.
    readonly System.Collections.Generic.Dictionary<string,Image> dusk=new();
    (float,float,float) duskSky;
    Image Dusk(string key)
    {
        var sky=Sky();
        if(duskSky!=sky){dusk.Clear();duskSky=sky;}
        if(dusk.TryGetValue(key,out var image))return image;
        var crown=new Canvas(art[key]);
        crown.Grade(sky.Red,sky.Green,sky.Blue);
        return dusk[key]=crown.Image;
    }
    // Slow strokes ride the current. All of them stay on open water.
    void WaterLight()
    {
        int drift=(int)(clock*17);
        for(int j=-1;j<24;j++){
            int row=(int)Math.Floor((cy+View.Top-drift)/17.0)+j;
            for(int k=0;k<5;k++){
                int seed=Hash(row,k),y=row*17+drift+seed%15,w=5+seed%13;
                if(Visit.Footbridge(y) && k<2){
                    int b=Bend(y)-62-seed/16%180;
                    var (top,bottom)=Stream(b-Bend(y));
                    if(y>top+14 && y<bottom-4)for(int i=0;i<w;i++)frame.Tint(b+i-cx,y-cy,Canvas.Ink("b8dcd6"),.45f);
                    continue;
                }
                int from=Shore(y)+20,x=from+seed/16%400;
                if(x+w>FarShore(y)-6 || x-from<48 && y is >1160 and <1222)continue;
                for(int i=0;i<w;i++)frame.Tint(x+i-cx,y-cy,Canvas.Ink("b8dcd6"),i is 0 || i==w-1?.2f:.42f);
            }
        }
        for(int i=0;i<11;i++){
            int y=(i*313+(int)(clock*14))%Visit.RiverLength;
            if(y<cy+View.Top || y>cy+View.Bottom)continue;
            int x=Shore(y)+34+(i*53)%120+(int)(5*MathF.Sin(clock+i));
            if(x>FarShore(y)-10)continue;
            x-=cx;
            frame.Contact(x+2,y-cy+2,3,1,.3f);
            Box(x,y-cy,4,2,i%3==0?"b4b65c":"80964f");Box(x+1,y-cy-1,2,1,"d3c976");
        }
        if(cy+View.Top>1290 || cy+View.Bottom<1090)return;
        FallingWater(Bend(Falls)+218-cx,1105-cy);
    }
    // The creek bends straight before the rim, so its current runs into the drop.
    static int Creek(int up)=>(int)(.75f*up*up/(up+45f)+6*MathF.Sin(up/19f)*Math.Clamp((up-20)/50f,0,1));
    // One set of strands runs down the creek, over a rounded rim and into the pool.
    void FallingWater(int middle,int head)
    {
        string[] water={"2b5466","3b7480","4f8a97","6ba5ae","93c4c5","c4e2dc","eef9f3"};
        for(int j=-34;j<101;j++){
            // The sides pinch in the notch, then roll outward and down.
            float turn=Math.Clamp(j/15f,0,1),half=j<0?13+5*Math.Clamp(-j/24f,0,1):13+5.5f*MathF.Sqrt(turn*(2-turn))+j*.045f;
            int bend=j<0?Creek(-j):(int)((Noise(j,71,17)*3-1.5f)*Math.Clamp(j/40f,0,1));
            for(int i=-(int)half;i<=half;i++){
                float across=i/half;
                int rim=(int)(9*MathF.Pow(Math.Abs(across),3))+Hash(i+40,76)%2,length=94+Hash((i+40)/3,72)%7-(int)(5*across*across);
                if(j>length)continue;
                int x=middle+i+bend,lane=(int)(across*18)+44+(int)(Noise(Math.Max(0,j),73,23)*3),strand=lane/3,s=Hash(strand,74);
                // Water speeds up at the rim, so its streaks grow longer below it.
                float speed=j<rim?.45f:1;
                int period=27+s%19,flow=Mathf.PosMod((int)((j-rim)/speed)-(int)(clock*(62+s%31))+s%97,period);
                int tone=1+(j>rim+9+s%9?1:0)+(j>rim+3 && s/7%3==0?1:0);
                if(flow<8+s%9 && (j>rim || s%2==0)){tone++;if(lane%3==1 && flow>1)tone+=j>rim+5?2:1;}
                if(j>rim && Math.Abs(across)>.84f)tone--;
                // The curl shades the water just under it.
                if(j>rim+3 && j<rim+8+s%4)tone--;
                if(j==rim && s%4!=0 || j==rim+1 && s%4==1)tone=s%3==0?5:4;
                if(j>84)tone+=Hash(lane,(j-(int)(clock*50))>>1)%3==0?2:0;
                if(j<0 && tone<2)continue;
                Box(x,head+j,1,1,water[Math.Clamp(tone,0,6)]);
            }
        }
        // Rings push out across the pool.
        for(int k=0;k<3;k++){
            float t=(clock*.34f+k/3f)%1;
            float rx=20+27*t,ry=5+13*t;
            for(int a=0;a<90;a++){
                float angle=a*MathF.Tau/90;
                if(MathF.Sin(angle)<-.15f || (a/5+k)%4==0)continue;
                frame.Tint(middle+(int)(rx*MathF.Cos(angle)),head+101+(int)(ry*MathF.Sin(angle)),Canvas.Ink("cfeae2"),.7f*(1-t));
            }
        }
        // Foam boils at the foot, then thin mist climbs the rock.
        int boil=(int)(clock*9);
        for(int i=-25;i<=25;i++){
            float across=i/25f,edge=1-across*across;
            int top=head+99-(int)(edge*3+Noise(i+boil+60,81,5)*6*edge),foot=head+101+(int)(edge*4+Noise(i-boil+900,82,6)*4*edge);
            for(int y=top;y<=foot;y++){
                float puff=Noise(i+60,y-head+boil/2,4);
                Box(middle+i,y,1,1,y==foot?"6ba5ae":puff>.62f?"ffffff":puff>.36f?"dff2ea":"a9d3d0");
            }
        }
        for(int i=0;i<14;i++){
            float t=(clock*(.55f+i%3*.12f)+i*.271f)%1;
            int x=middle-19+i*11%39+(int)((i%2==0?-1:1)*t*13),y=head+96-(int)(t*(1.25f-t)*46);
            int r=2+(int)(4*t);
            for(int b=-r/2;b<=r/2;b++)for(int a=-r;a<=r;a++)
                if(a*a+b*b*4<=r*r)frame.Tint(x+a,y+b,Canvas.Ink("dff2ea"),.26f*(1-t));
            frame.Tint(x+3,y-5,Colors.White,.8f*(1-t));
        }
    }
    void DrawRiverChest()
    {
        int x=(int)Visit.RiverChest.X-cx,y=(int)Visit.RiverChest.Y-cy;
        if(y is <=View.Top or >=View.Bottom+20)return;
        bool open=visit.Progress.RiverChest;
        frame.CastBlock(x-14,y+2,28,10,12,.4f);
        Box(x-14,y-16,28,19,"2c1d27");
        Box(x-13,y-8,26,10,"7a4429");Box(x-13,y-8,26,3,"9c5f38");Box(x-13,y,26,2,"54301f");
        if(open){
            Box(x-13,y-22,26,8,"2c1d27");Box(x-12,y-21,24,5,"8a5534");Box(x-12,y-21,24,1,"c89058");
            Box(x-12,y-14,24,6,"1d1420");
        }else{
            Box(x-13,y-15,26,7,"98592f");Box(x-13,y-15,26,2,"d29452");Box(x-13,y-9,26,1,"4a2a22");
        }
        for(int k=-1;k<=1;k+=2){
            Box(x+k*9-2,y-(open?8:15),4,open?10:17,"6b4a2f");Box(x+k*9-2,y-(open?8:15),1,open?10:17,"f0c06a");
        }
        Box(x-3,y-10,6,7,"5a3c28");Box(x-2,y-10,4,6,"efc467");Box(x-1,y-8,2,3,"371e24");
    }
}
