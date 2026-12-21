using System;

internal sealed partial class ThirdLandscape
{
    void Landmarks()
    {
        switch(area){
            case "salthaven":SailLoft();break;
            case "sunhaven":SunCourt();break;
            case "greyhold":Hold();break;
            case "quarter":Quarter();break;
            case "tower":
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
                E(309,155,43,16,"1b3135");
                for(int i=0;i<3;i++)Stone(272+i*6,151-i*9,75-i*12,10);
                E(309,94,41,41,Ink);E(309,94,38,38,Honey);E(309,94,35,35,"304454");
                for(int i=0;i<7;i++){
                    double a=i*Math.Tau/7;
                    int x=309+(int)(29*Math.Sin(a)),y=94-(int)(29*Math.Cos(a));
                    L(309,94,x,y,Brass,2);E(x,y,5,5,Ink);E(x,y,3,3,"8ad6c5");
                }
                E(309,94,9,9,"a75c38");E(307,92,5,5,"ffe39a");break;
            case "shoals":
                for(int i=0;i<3;i++){
                    int a=241+i*44;
                    Pier(a,164,23);Blocks(a,99+i*12,22,63-i*12,9,"1b3341","48626b","426277","95ac9e");
                    Beam(a-6,92+i*12,35,9);
                }
                break;
            case "undertow":case "tomb":case "glacier":
                for(int s=-1;s<=1;s+=2){
                    int x=410+s*98;
                    if(s==1){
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
                        Stone(x-43,75,86,103);Tiles(x-46,75,92,65,42,true,true);
                        Arch(x,173,23,54,"97afbc",Ink);Shard(x+s*23,175);
                    }
                }
                break;
        }
    }
    void Wreck(int x,int y,int side)
    {
        L(x,y-20,x+side*24,y-136,Ink,7);L(x,y-20,x+side*24,y-136,Honey,2);
        Beam(x-43,y-105,96,5);
        for(int j=0;j<77;j++){
            int h=44+rng.Next(8)-j%17;
            if(j%19<2)continue;
            B(x-38+j,y-99,1,h,j%13==0?"aa7855":j<45?"d0ae7d":"966046");
        }
        L(x-45,y-104,x-68,y-24,Honey);L(x+51,y-104,x+69,y-24,Honey);
        for(int j=0;j<37;j++){
            int w=73-j;
            B(x-w,y-37+j,w*2,1,j%7==0?Ink:j%7==1?Honey:Oak);
            B(x-w+9,y-35+j,3,1,Honey);
        }
        for(int i=-2;i<=2;i++){E(x+i*20,y-26,6,6,Honey);E(x+i*20,y-26,4,4,Ink);}
        for(int i=0;i<13;i++)B(x+rng.Next(-61,47),y+rng.Next(6),13,1,"72b4ae");
    }
}
