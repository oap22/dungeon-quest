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
                Wreck(277,170,1);
                for(int j=0;j<6;j++){
                    int a=487+j*18;
                    L(a,415-j*2,a+9,381+j*3,Ink,6);L(a,414-j*2,a+9,382+j*3,Honey,2);
                }
                L(473,423,598,404,Ink,8);L(473,421,598,402,Honey,2);
                L(528,409,583,331,Ink,6);L(527,408,582,330,Oak,3);
                for(int j=0;j<8;j++)L(477+j*11,154-j*2,486+j*10,121+j%4*6,Oak,6);
                L(473,153,565,137,Honey,3);break;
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
                E(309,94,41,41,Ink);E(309,94,38,38,Honey);E(309,94,35,35,"304454");
                for(int i=0;i<7;i++){
                    double a=i*Math.Tau/7;
                    int x=309+(int)(29*Math.Sin(a)),y=94-(int)(29*Math.Cos(a));
                    L(309,94,x,y,Brass,2);E(x,y,5,5,Ink);E(x,y,3,3,"8ad6c5");
                }
                E(309,94,9,9,"a75c38");E(307,92,5,5,"ffe39a");break;
            case "shoals":
                canvas.CastBlock(515,252,32,16,58,.42f);canvas.Contact(532,250,25,7);
                for(int i=0;i<3;i++){
                    int a=204+i*43;
                    Pier(a,164,23);Blocks(a,99+i*12,22,63-i*12,9,"1b3341","48626b","426277","95ac9e");
                    Beam(a-6,92+i*12,35,9);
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
                                for(int k=0;k<6;k++)B(a+3+k*4,b,2,rng.Next(5,32),"3c876e");
                            }
                            E(x,169,47,7,"326976");B(x-36,166,51,1,"7bcdbe");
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
                        Blocks(x-44,54,89,123,10,"192439","305565","264658","5c8582");
                        Gable(x-3,57,44,52,false);
                        Arch(x,169,31,64,"74968f",Ink);
                        for(int i=-1;i<=1;i++){
                            int a=x+12*i;
                            B(a-4,87+10*Math.Abs(i),9,64-10*Math.Abs(i),"427c83");
                            B(a-2,91+10*Math.Abs(i),3,53-10*Math.Abs(i),"89d9c4");
                        }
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
    void Wreck(int x,int y,int side)
    {
        canvas.Contact(x+4,y+3,72,9,.36f);
        L(x,y-20,x+side*24,y-136,Ink,7);L(x,y-20,x+side*24,y-136,Honey,2);L(x+2,y-20,x+side*24+2,y-136,Oak,2);
        L(x-45,y-104,x-68,y-24,Honey);L(x+51,y-104,x+69,y-24,Honey);
        Beam(x-43,y-105,96,5);
        for(int j=0;j<77;j++){
            // Canvas hangs in soft folds, torn along the foot.
            int h=44+rng.Next(8)-j%17,fold=(int)(2*Math.Sin(j*.31)+j*.045);
            if(j%19<2)continue;
            B(x-38+j,y-99,1,h,fold<0?"e6cb99":fold<2?"cda87a":fold<4?"a47a5a":"7c5350");
            B(x-38+j,y-99,1,3,"6b4644");B(x-38+j,y-99+h-3,1,3,"8d6650");
            if(j%26 is >8 and <16)B(x-38+j,y-78+j%5,1,4,"6b4644");
        }
        // A listing hull: bulwark, wale, round planking and a dark foot in the water.
        for(int j=0;j<37;j++){
            int w=73-j,a=x-w;
            string body=j<4?"a96f4d":j%7==0?"3a2430":j<16?"8a5140":j<27?"6f4038":"533138";
            B(a,y-37+j,w*2,1,body);
            B(a,y-37+j,Math.Max(3,w*2/5),1,j%7==0?"4d2f35":j<4?"dca06a":j<16?"a9664a":j<27?"884e40":"633a3b");
            if(j%7==1)B(a+2,y-37+j,w,1,"c98a5b");
            Dim(a+w*3/2,y-37+j,w/2,1,.3f);B(a,y-37+j,2,1,Ink);B(a+w*2-2,y-37+j,2,1,Ink);
            if(j%7>1)B(a+(j/7*23+31)%(w*2-8)+4,y-37+j,1,1,"3a2430");
        }
        B(x-75,y-39,150,2,Ink);B(x-74,y-39,146,1,"f0bc71");
        for(int i=-2;i<=2;i++){E(x+i*20,y-26,6,6,"c98a5b");E(x+i*20,y-26,4,4,Ink);B(x+i*20-2,y-24,5,1,"5d7f86");}
        for(int j=0;j<13;j++){int k=rng.Next(-26,30);B(x+k,y-13+rng.Next(9),rng.Next(3,8),1,"4d7a62");}
        for(int i=0;i<21;i++)B(x+rng.Next(-61,47),y+rng.Next(8),rng.Next(5,15),1,i%2==0?"8fcabf":"4a9694");
    }
}
