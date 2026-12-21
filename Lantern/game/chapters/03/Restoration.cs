using System;

public partial class Room
{
    void RestoredGuardian(ThirdTrial trial)
    {
        bool taken=visit.Has(visit.Chamber.Object);
        if(trial.Nerath){
            for(int y=68;y<215;y+=8){
                int w=42+(int)(12*Math.Sin(clock*2+y*.13));
                for(int side=0;side<2;side++){
                    int x=side==0?66:414-w;
                    Box(x,y,w,7,"225469");Box(x+1,y,w-2,2,"337b85");
                    Box(x+4,y,w/2,1,"51b6a7");
                    Box(x+3+(int)(clock*12+y)%24,y+4,7,1,"95e6cd");
                }
            }
            if(taken && !visit.Locked)return;
            int bob=(int)(3*Math.Sin(clock*2));
            for(int j=-1;j<=1;j+=2)for(int i=0;i<66;i++){
                int x=240+(45+i)*j,y=94+bob+(int)(18*Math.Sin(i*.074+clock));
                Oval(x,y,7-i/14,6-i/14,"3fcbbd");
                if(i%8==0)Oval(x,y,2,2,"ffde75");
            }
            Oval(240,88+bob,55,28,"21918e");Oval(240,84+bob,46,21,"45d8bf");
            for(int j=-1;j<=1;j+=2)Oval(240+j*20,88+bob,7,4,"ffeda5");
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<4;j++){
                    Stroke(240,82+bob-j*4,240+s*(30-j*4),74+bob-j*4,2,"84efd1");
                    Stroke(240+s*(30+j*4),100+bob,240+s*(41+j*4),93+bob,2,"aaf3cc");
                }
                Oval(240+s*20,88+bob,2,4,"266472");
            }
            Diamond(240,67+bob,"ffe378");
        }else if(trial.Azhar){
            for(int j=-1;j<=1;j++)Box(238+j*6,96-3*Math.Abs(j),4,9+3*Math.Abs(j),"ffcf60");
            Box(231,104,18,3,"ebae53");
            if(taken && !visit.Locked)return;
            for(int j=-1;j<=1;j+=2)for(int i=0;i<5;i++){
                int x=240+j*(64+i*22),y=104+i*12;
                Oval(x,y,11,4,"38787d");Box(x-5,y-15,11,14,"76b8b5");
                Box(x-4,y-14,2,11,"bcffda");
                Stroke(x-6,y-13,x+4,y-5,2,"458388");
                Oval(x-j*3,y-17,6,6,"a2edde");Box(x-j*4,y-17,4,1,"486675");
            }
            Oval(240,62,11,11,"c18451");Box(229,72,22,23,"f7dfac");
            Box(230,76,20,4,"4cb3ae");Box(235,64,3,2,"32202a");Box(243,64,3,2,"32202a");
            for(int s=-1;s<=1;s+=2){
                Stroke(240,83,240+s*12,73,3,"b67b45");
                Stroke(240,81,240+s*11,72,1,"ffdc7b");
                Stroke(240+s*11,77,240+s*22,86,5,"cea062");
                Oval(240+s*23,86,3,3,"f4cd85");
            }
            for(int j=0;j<4;j++)Box(230+j*5,89,2,6,"c29157");
            Box(237,68,7,1,"744235");
        }else{
            for(int j=0;j<3;j++)for(int i=0;i<336;i++){
                int y=51+j*9+(int)(13*Math.Sin(i*.033+clock+j*.52));
                Box(72+i,y-9,1,11,j==0?"345770":j==1?"427e81":"536496");
                Box(72+i,y,1,6,j==0?"57b9c4":j==1?"72dbb1":"9399d9");
            }
            for(int j=0;j<4;j++){
                int x=92+(int)((clock*26+80*j)%303),y=72+(int)(Math.Sin(clock+j)*14);
                int h=(int)(9*Math.Sin(clock*4+j));
                Stroke(x-10,y-h,x,y,2,"d3fcff");Stroke(x,y,x+10,y-h,2,"d3fcff");
                Oval(x,y,5,2,"fffadd");
                Stroke(x-6,y+2,x+2,y+1,1,"a6e6ed");
                for(int s=-1;s<=1;s+=2)Stroke(x+4*s,y-h*s/2,x+8*s,y-h*s+4,1,"aef1ef");
            }
        }
    }
}
