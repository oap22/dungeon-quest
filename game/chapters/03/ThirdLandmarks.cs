using System;

internal sealed partial class ThirdLandscape
{
    void Landmarks()
    {
        switch(area){
            case "salthaven":SailLoft();break;
            case "sunhaven":SunCourt();canvas.CastBlock(506,247,40,12,34,.36f);canvas.Contact(526,246,28,8);break;
            case "frostpass":foreach(int b in Visit.Shelters)Windbreak(b);break;
            case "greyhold":Hold();break;
            case "quarter":Quarter();break;
            case "tower":
                Ground(481,177,93,40,46);
                Stone(481,59,93,117);
                for(int i=0;i<4;i++)Stone(474+i*29,43+i*i,20,22);
                for(int i=0;i<3;i++)Arch(499+i*28,109,10,21,"858392",Ink);
                Arch(523,175,22,32,"90847c",Ink,true);
                L(536,65,524,86,Ink,3);L(524,86,532,114,Ink,2);
                break;
            case "graveyard":
                Wreck(277,170);
                Ribs(473,423,598,404,6,18,36,-9);
                Spar(528,409,583,331,4);
                Ribs(471,154,566,137,8,11,31,-5);break;
            case "caravan":
                for(int i=1;i>=0;i--){
                    int x=203+i*54,y=159-i*62;
                    Ground(x,y+16,86,20,18);
                    Timber(x,y-22,86,23);
                    for(int j=0;j<38;j++){
                        int w=Math.Min(46,19+j*2);
                        B(x+42-w,y-60+j,2*w,1,j%11<2?"804333":j<21?"e0af74":"b4784d");
                    }
                    for(int j=0;j<2;j++){
                        int a=x+16+54*j;
                        E(a,y,16,16,Ink);E(a,y,13,13,Oak);
                        for(int k=-1;k<=1;k++)L(a-10*k,y-10,a+10*k,y+10,Honey,2);
                        E(a,y,4,4,Brass);
                    }
                }
                break;
            case "junction":
                Ground(272,162,78,20,24);
                for(int i=0;i<3;i++)Stone(272+i*6,151-i*9,75-i*12,10);
                SevenWheel(309,94);break;
            case "shoals":
                canvas.CastBlock(515,252,32,16,58,.42f);canvas.Contact(532,250,25,7);
                for(int i=0;i<3;i++){
                    int a=204+i*43;
                    Mural(a,99+i*12,i);
                }
                break;
            case "undertow":case "tomb":case "glacier":
                for(int s=-1;s<=1;s+=2){
                    int x=410+s*98;
                    if(s==1){
                        if(!sea)Ground(x-40,176,83,30,24);
                        if(sand){
                            // The line of the old aqueduct ends at a sun dial.
                            for(int i=0;i<3;i++)Plaster(x-40+i*9,158-i*13,83-i*18,17);
                            for(int j=0;j<104;j++){
                                int r=j<18?j:18+j/18;
                                B(x-r,28+j,2*r,1,"814139");B(x-r+1,28+j,r,1,"e5a358");
                                B(x-3,28+j,3,1,"ffca73");
                            }
                            for(int j=0;j<5;j++){
                                int b=60+j*13;
                                L(x-12,b,x-7,b+5,Oak,2);L(x-7,b+5,x-3,b,Oak,2);
                            }
                        }else if(sea){
                            for(int j=0;j<3;j++){
                                int a=x-36+j*30,b=73+j*24;
                                Blocks(a,b,28,175-b,8,"142738","355966","345364","568588");
                                Beam(a-2,b-5,32,6);
                                Dim(a+22,b,6,175-b,.34f);B(a,b+2,1,170-b,"7ca39a");
                                foreach(var (at,length) in new[]{(5,30-j*7),(14,17+j*5),(22,24-j*4)})Weed(a+at,b+2,length,j*3+at);
                            }
                            canvas.Contact(x+4,176,50,6,.4f);
                            for(int u=x-40;u<x+54;u++)Lap(u,176+(u>x+30?-1:0),0,1,.5f);
                        }else{
                            Stone(x-38,121,76,56);
                            Shard(x-12,125);Shard(x+18,118);
                            for(int j=0;j<3;j++)Stone(x-43+j*32,93+j*7,18,46);
                            B(x-14,133,29,37,"752f46");
                            for(int k=-1;k<=1;k++)for(int d=-1;d<=1;d+=2)
                                L(x,143+k*6,x+10*d,151+k*6,Snow,2);
                        }
                    }else if(sand){
                        Ground(x-46,180,91,40,30);
                        for(int j=0;j<5;j++)Plaster(x-46+j*6,155-j*23,91-j*12,24);
                        Arch(x,176,28,41,Brass,"714037");
                        E(x,72,15,15,"854135");E(x,72,11,11,"ffca69");
                    }else if(sea){
                        Nave(x);
                    }else{
                        Ground(x-43,178,86,40,30);
                        Stone(x-43,75,86,103);Tiles(x-46,75,92,65,42,true,true);
                        Arch(x,173,23,54,"97afbc",Ink);Shard(x+s*23,175);
                    }
                }
                break;
        }
    }
    // A dry stone wall that stops the gale. Its flag is drawn live.
    void Windbreak(int b)
    {
        canvas.CastBlock(338,b+24,15,50,16,.42f);
        B(337,b-29,17,54,Ink);
        for(int j=0;j<41;j+=7){
            int k=j/7%2*4;
            B(338,b-28+j,15,6,"5d7189");B(338,b-28+j,4+k,6,"8fa6b8");B(339+k+5,b-28+j,6-k/2,6,"6f879c");
            B(338,b-28+j,14,1,"b9d0da");B(338,b-22+j,15,1,"33435d");
        }
        B(337,b-29,12,34,Snow);B(337,b-29,15,3,"f4fdff");B(349,b-27,2,29+rng.Next(4),"a9c4d3");
        for(int j=0;j<12;j++)B(337,b+5+j/3,13-j,1,"c3d9e2");
        B(338,b+13,15,11,"40526c");
        for(int j=0;j<2;j++)for(int i=0;i<2;i++){B(339+i*8-j*2,b+14+j*5,6,4,i==0?"8197aa":"5f748c");B(339+i*8-j*2,b+14+j*5,5,1,"b3c9d3");}
        for(int i=0;i<18;i+=3)B(336+i,b+23-rng.Next(3),3,4,Snow);
    }
    // The wheel with seven places. It leans on its steps, and light catches the upper left of the rim.
    void SevenWheel(int x,int y)
    {
        // Its shadow lies on the steps and on the grass to the right.
        for(int j=-6;j<=26;j++)for(int i=-30;i<=46;i++)if(i*i/2000f+(j-10)*(j-10)/250f<1 && y+36+j>130 && x+i+8<350)canvas.Tint(x+i+8,y+36+j,Canvas.Ink(Night),.34f);
        for(int k=4;k>0;k--)E(x+k,y+k,41,41,k==4?Ink:k==1?"7a4a38":"5c3436");
        E(x,y,41,41,Ink);
        for(int j=-40;j<=40;j++)for(int i=-40;i<=40;i++){
            float r=MathF.Sqrt(i*i+j*j),facing=r<1?0:-(i*.62f+j*.78f)/r;
            if(r>39.3f)continue;
            string hue;
            if(r>38)hue=facing>.35f?"ffe0a0":facing>-.2f?"e0a463":"8a5440";
            else if(r>34.5f)hue=facing>.55f?"f0bc71":facing>-.25f?Honey:facing>-.75f?"a9683f":"85503c";
            else if(r>33.3f)hue=Ink;
            else if(r>30.5f && facing>-.05f)hue="1b2836";
            else if(r>31.5f && facing<-.45f)hue="4f6c78";
            else hue=(i+j)>19?"293a49":(i+j)<-26?"3a5262":"304454";
            B(x+i,y+j,1,1,hue);
        }
        // Nails hold the rim.
        for(int i=0;i<14;i++){double a=(i+.5)*Math.Tau/14;B(x+(int)Math.Round(36*Math.Sin(a)),y-(int)Math.Round(36*Math.Cos(a)),2,2,"6d4038");B(x+(int)Math.Round(36*Math.Sin(a)),y-(int)Math.Round(36*Math.Cos(a)),1,1,"ffe0a0");}
        for(int i=0;i<7;i++){
            double a=i*Math.Tau/7;
            int u=x+(int)(29*Math.Sin(a)),v=y-(int)(29*Math.Cos(a));
            L(x+2,y+2,u+2,v+2,"1b2836",3);
            L(x-1,y-1,u-1,v-1,Ink,5);L(x,y,u,v,"9a5f3f",3);L(x,y,u,v,Brass,2);
            E(u+1,v+1,7,7,"1b2836");E(u,v,6,6,Ink);E(u,v,5,5,"b5774a");E(u-1,v-1,3,3,Brass);E(u,v,4,4,"2a2432");
            E(u,v,3,3,"3f8f8a");E(u-1,v-1,2,2,"8ad6c5");B(u-2,v-2,2,1,"e6fff4");
        }
        E(x+2,y+2,11,11,"1b2836");E(x,y,10,10,Ink);E(x,y,9,9,"7d4334");E(x-1,y-1,7,7,"b5683f");E(x-1,y-1,5,5,"e59a55");E(x-2,y-2,3,3,"ffe39a");B(x-3,y-4,2,1,"fff8dc");
    }
    // One of the three painted walls that still stand in the sea, on a broad foot of its own.
    void Mural(int x,int top,int n)
    {
        const int foot=164;
        for(int k=2;k<17;k++)for(int i=-3;i<27;i++)canvas.Tint(x+i+k,foot+13+k/3,Canvas.Ink(Night),.1f);
        Dim(x-4,foot+13,32,5,.4f);
        foreach(int a in new[]{x-3,x+16}){
            Beam(a,foot-4,8,21);B(a,foot+10,8,5,"33535a");B(a+1,foot+9,3,3,"4d7a62");
            Dim(a+5,foot,3,16,.3f);
            for(int u=-4;u<13;u++)Lap(a+u,foot+17,0,1,.58f);
        }
        Beam(x-7,foot-5,36,8);Dim(x-5,foot+3,32,3,.5f);
        int tall=foot-5-top;
        Blocks(x,top,22,tall,9,"1b3341","48626b","426277","95ac9e");
        // The right side turns away. The left edge is lit and chipped.
        Dim(x+16,top,6,tall,.42f);B(x+16,top,1,tall,"24404c");B(x,top,1,tall,"a9bfae");
        for(int j=4;j<tall-6;j+=11+n*2)B(x,top+j,2+(j+n)%3,3,"1b3341");
        for(int j=0;j<12;j++)B(x+j%2,foot-6-j,3+(j*5+n)%7-j/3,1,j%3==0?"5c8d74":"3b6a61");
        Beam(x-6,top-7,35,9);Dim(x,top+2,22,3,.5f);
        Weed(x+18,top+2,9+n*4,n);
    }
    // A bunch of weed that hangs from a ledge. It is thick at the root and curls at the tip.
    void Weed(int x,int y,int length,int seed)
    {
        for(int strand=-1;strand<=1;strand++){
            int tall=length*(strand==0?10:7+seed%2)/10;
            for(int k=0;k<tall;k++){
                float t=k/(float)tall;
                int u=x+(int)(strand*2.4f*MathF.Sqrt(t)*(1+t*.4f)+MathF.Sin(k*.21f+seed)*2.2f*t),w=t<.35f?3:t<.75f?2:1;
                B(u,y+k,w+1,1,"1b4440");B(u,y+k,w,1,strand>0?"2c6a5b":"3c876e");
                if(strand<=0 && k%5<3)B(u,y+k,1,1,"72b58c");
                if(k>3 && (k+seed+strand)%5==0){int side=(k+strand)%2==0?-2:w;B(u+side,y+k,2,1,"5a9d78");B(u+side,y+k+1,1,1,"2c6a5b");}
            }
        }
    }
    // The front of the drowned church. Its foot stands in the water.
    void Nave(int x)
    {
        canvas.CastBlock(x-44,178,90,40,32,.46f);
        Blocks(x-44,54,89,123,10,"192439","305565","264658","5c8582");
        // The lit left corner, the turned right one and the eaves give the wall its thickness.
        B(x-44,60,2,112,"7ca39a");Dim(x+37,60,8,112,.36f);B(x+36,60,1,112,"1d3646");
        for(int s=-1;s<=1;s+=2){
            int a=x+s*38;
            for(int j=66;j<168;j+=20){B(a-3,j,7,8,s<0?"6f968f":"3f6470");B(a-3,j,7,1,s<0?"a9c4b4":"5c8582");B(a-3,j+8,7,1,"192439");}
        }
        Gable(x-3,57,44,52,false);
        Dim(x-42,64,84,4,.4f);
        // A course of larger stones carries the wall, dark where the sea reaches it.
        foreach(var (a,w) in new[]{(x-47,16),(x+32,16)}){
            Blocks(a,165,w,12,12,"192439","3f6470","355966","8fb0a6");
            B(a,174,w,4,"16283a");B(a+1,173,w-5,1,"3b6a61");B(a+3,171,4,2,"4d7a62");
            Dim(a,177,w+4,3,.45f);
        }
        Arch(x,169,31,64,"74968f",Ink);
        // Inside the arch: a deep reveal. Light from the left falls on the right jamb.
        const int r=25;
        for(int i=-r;i<=r;i++){
            int high=64+(int)Math.Sqrt(r*r-i*i);
            int inner=Math.Abs(i)>r-5?0:64+(int)Math.Sqrt((r-5)*(r-5)-i*i);
            string hue=i<-r+5?"1a2f3e":i>r-5?"5c8582":"23404e";
            B(x+i,169-high,1,high-inner,hue);
            if(i>r-5)for(int j=0;j<high;j+=10)B(x+i,169-j,1,1,"2c4d58");
            if(i>r-5 && i<r-2)B(x+i,169-high,1,high,"43696f");
            if(inner>0)B(x+i,169-inner,1,inner,"101a28");
        }
        B(x-r+5,169,2*r-9,2,"3f6470");
        for(int i=-1;i<=1;i++){
            // Three lancets of old glass in lead.
            int a=x+12*i,top=87+10*Math.Abs(i);
            for(int k=-5;k<=5;k++){
                int cut=Math.Abs(k)*Math.Abs(k)/4;
                B(a+k,top-2+cut,1,152-top+2-cut,Math.Abs(k)==5?"355966":"0c1622");
                if(Math.Abs(k)>4)continue;
                for(int y=top+cut;y<150;y++){
                    int pane=(y-86)/9+(k>0?1:0)+i*2;
                    bool lead=k==0 || (y-86)%9==0;
                    string glass=(pane+9)%5==0?"b6ecd6":(pane+9)%2==0?"5fb5ab":"3f8489";
                    if(k<-2 && !lead)glass=(pane+9)%5==0?"e4fff0":"89d9c4";
                    if(k>2 && !lead)glass="2c5f6c";
                    B(a+k,y,1,1,lead?"17323d":glass);
                }
            }
            B(a-6,150,13,3,"355966");B(a-6,150,12,1,"74968f");
        }
        for(int u=x-48;u<x+52;u++)if(Math.Abs(u-x)>24)Lap(u,179,0,1,.5f);
    }
    // One bent timber: thick at the keel and split at the tip.
    void Timbers(int x,int y,int u,int v,int bow,int thick)
    {
        const int steps=44;
        for(int pass=0;pass<2;pass++)for(int k=0;k<=steps;k++){
            float t=k/(float)steps,s=1-t;
            int a=(int)(s*s*x+2*s*t*((x+u)/2+bow)+t*t*u),b=(int)(y+(v-y)*t),w=Math.Max(2,(int)(thick*(1-.55f*t)));
            if(pass==0){B(a-1,b-1,w+3,3,"1b1a28");continue;}
            B(a,b,w,1,"6b433c");B(a,b,Math.Max(1,w/3),1,t>.8f?"c98f62":"9a6a50");B(a+w-1,b,1,1,"40282f");
            if(k%9==4)B(a+1,b,w-2,1,"4b303a");
        }
        // The end has split along the grain.
        L(u,v,u+1,v-3,"9a6a50");B(u+2,v-2,1,3,"40282f");
    }
    // The keel of a lost boat. Most of it lies under the surface.
    void Ribs(int x,int y,int u,int v,int count,int apart,int tall,int bow)
    {
        for(int k=0;k<=60;k++){
            float t=k/60f;
            int a=(int)(x+(u-x)*t),b=(int)(y+(v-y)*t),r=(int)(13*MathF.Sqrt(1-(2*t-1)*(2*t-1)*.96f));
            for(int j=-2;j<=r;j++)if(Level(a,b+j)==0 && Level(a,b+j-Drop)==0)canvas.Tint(a,b+j,Canvas.Ink(dry?"26272f":"0a2131"),j<r-3?.62f:.36f);
            canvas.Tint(a+1,b+r/2,Canvas.Ink(dry?"5b5048":"235060"),.6f);
        }
        for(int j=0;j<count;j++){
            int a=x+14+j*apart,b=y+1+(v-y)*(a-x)/(u-x),high=tall-(j*7+count)%5*3-(j==count-1?9:0);
            Timbers(a,b,a+apart/2-1,b-high-4,bow,5);
        }
        L(x,y-3,u,v-3,"1b1a28",8);L(x,y-2,u,v-2,"5d3a38",5);L(x,y-2,u,v-2,"b9805a",1);L(x+4,y+2,u-2,v+2,"3a2430",1);
        for(int k=-4;k<u-x+6;k++)Lap(x+k,y+7+(v-y)*k/(u-x),0,1,.42f);
    }
    void Spar(int x,int y,int u,int v,int thick)
    {
        L(x-1,y-1,u-1,v-1,"1b1a28",thick+3);L(x,y,u,v,"5d3a38",thick);L(x,y,u,v,"a8745a",1);
        for(int k=1;k<4;k++){int a=x+(u-x)*k/4,b=y+(v-y)*k/4;B(a-1,b,thick+2,2,"9d8e70");}
        L(u,v,u+3,v-5,"6b433c",2);
    }
    void Wreck(int x,int y)
    {
        canvas.Contact(x+5,y+2,70,9,.4f);
        L(x,y-34,x+24,y-136,Ink,7);L(x,y-34,x+24,y-136,"8a5a49",4);L(x,y-34,x+24,y-136,Honey,1);L(x+3,y-34,x+27,y-136,Oak,2);
        L(x-45,y-104,x-68,y-40,"8d8670");L(x+51,y-104,x+69,y-44,"8d8670");
        Beam(x-43,y-105,96,5);
        // The hull is found column by column, so the rail and every plank bend with it.
        const int half=75;
        int Rail(int u){float t=u/(float)half;return y-33-(int)((t>0?13:8)*t*t);}
        int Keel(int u){float t=Math.Abs(u/(float)half);return y+1-(int)((u>0?21:27)*MathF.Pow(t,3));}
        for(int u=-half;u<=half;u++){
            int top=Rail(u),low=Keel(u),far=Math.Max(0,7-Math.Abs(u)*Math.Abs(u)/900);
            // A strip of the deck behind the rail, and the far rail.
            if(far>0){
                B(x+u,top-far-3,1,3,"4b303a");B(x+u,top-far-3,1,1,"a8745a");
                B(x+u,top-far,1,far,(u+80)%9==0?"4b303a":"7d5548");B(x+u,top-far,1,2,"5d3a38");
            }
            for(int b=top;b<=low;b++){
                float v=(b-top)/(float)Math.Max(1,low-top);
                float plank=v*7;
                int tone=v<.42f?3:v<.72f?2:1;
                if(u<-20)tone++;
                if(u>25 && v>.2f)tone--;
                if(u>half/3 && v>.55f)tone--;
                bool joint=plank-(int)plank<.17f,butt=(u+200+(int)plank*31)%47==0;
                string[] wood={"3a2430","533138","6f4038","8a5140","a9664a"};
                tone=Math.Clamp(tone,0,4);
                B(x+u,b,1,1,joint || butt?wood[Math.Max(0,tone-2)]:plank-(int)plank<.34f?wood[Math.Min(4,tone+1)]:wood[tone]);
            }
            // Wale and rail.
            int wale=top+(low-top)*3/10;
            B(x+u,wale,1,3,"3a2430");B(x+u,wale,1,1,u<30?"c98a5b":"8a5140");
            B(x+u,top-2,1,4,Ink);B(x+u,top-2,1,2,u<40?"dca06a":"a9664a");B(x+u,top-2,1,1,u<10?"f0bc71":"c98a5b");
        }
        foreach(int u in new[]{-half-1,half+1})L(x+u,Rail(u)-3,x+u*9/10,y-14,Ink,2);
        // Portholes sit under the wale. The sea has broken one, and one is shut.
        foreach(var (u,kind) in new[]{(-42,0),(-21,0),(0,1),(22,0),(43,2)}){
            int b=(Rail(u)*12+Keel(u)*8)/20+2;
            E(x+u+1,b+1,6,6,"3a2430");E(x+u,b,6,6,kind==2?"8a5140":"c98a5b");E(x+u,b,4,4,Ink);
            if(kind==0){B(x+u-2,b+1,5,2,"3f6470");B(x+u-2,b-2,2,1,"9cc0b8");}
            else if(kind==2){E(x+u,b,4,4,"6f4038");B(x+u-3,b,7,1,"3a2430");}
            else{B(x+u-6,b+2,3,4,Ink);B(x+u+3,b-6,4,3,Ink);}
        }
        // Two planks are gone. The ribs of the ship show in the dark behind them.
        foreach(var (u,b,w,h) in new[]{(-36,y-9,21,6),(26,y-14,17,7)}){
            for(int j=0;j<h;j++)B(x+u+(j*5)%4,b+j,w-(j*7)%5,1,"150f1c");
            for(int i=4;i<w-2;i+=7){B(x+u+i,b,2,h,"5d3a38");B(x+u+i,b,1,h,"8a5140");}
            B(x+u-1,b,3,1,"c98a5b");B(x+u+w-2,b+h-1,4,1,"8a5140");
        }
        for(int k=0;k<9;k++){int u=-58+k*14,low=Keel(u);B(x+u,low-4-k%3,3+k%4*2,2,"4d7a62");B(x+u+1,low-5-k%3,3,1,"6fa386");}
        for(int u=-52;u<53;u++)Lap(x+u,Keel(u)+1,0,1,.52f);
        // Canvas hangs in soft folds, torn along the foot. It is painted in three poses.
        var world=canvas;
        var poses=new Canvas[3];
        var tears=new int[77];
        for(int j=0;j<77;j++)tears[j]=44+rng.Next(8)-j%17;
        for(int pose=0;pose<3;pose++){
            canvas=poses[pose]=new Canvas(90,64);
            for(int j=0;j<77;j++){
                if(j%19<2)continue;
                int h=tears[j]-(pose==1 && j%19>11?1:0),fold=(int)(2*Math.Sin(j*.31+pose*.55)+j*.045);
                string body=fold<0?"e6cb99":fold<2?"cda87a":fold<4?"a47a5a":"7c5350";
                for(int b=0;b<h;b++){
                    // The foot of each strip swings, the head is tied.
                    int push=(int)MathF.Round((pose-1)*b*b/1500f*(1+j/19%2*.6f));
                    string hue=b<3?"6b4644":b>=h-3?"8d6650":j%26 is >8 and <16 && b>=21+j%5 && b<25+j%5?"6b4644":body;
                    B(5+j+push,b,1,1,hue);
                }
            }
        }
        canvas=world;
        Moves.Cloth.Add((poses,new(x-43,y-99),3));
    }
}
