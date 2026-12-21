using System;

public partial class Room
{
    void RestoredGuardian(ThirdTrial trial)
    {
        bool taken=visit.Has(visit.Chamber.Object);
        if(trial.Nerath){
            for(int y=68;y<215;y+=8){
                int w=42+(int)(12*Math.Sin(visit.Time*2+y*.13));
                Box(66,y,w,3,"51d9c7");Box(414-w,y,w,3,"51d9c7");
            }
            if(taken && !visit.Locked)return;
            int bob=(int)(3*Math.Sin(visit.Time*2));
            for(int j=-1;j<=1;j+=2)for(int i=0;i<66;i++){
                int x=240+(45+i)*j,y=94+bob+(int)(18*Math.Sin(i*.074+visit.Time));
                Oval(x,y,7-i/14,6-i/14,"3fcbbd");
                if(i%8==0)Oval(x,y,2,2,"ffde75");
            }
            Oval(240,88+bob,55,28,"21918e");Oval(240,84+bob,46,21,"45d8bf");
            for(int j=-1;j<=1;j+=2)Oval(240+j*20,88+bob,7,4,"ffeda5");
            Diamond(240,67+bob,"ffe378");
        }else if(trial.Azhar){
            for(int j=-1;j<=1;j++)Box(238+j*6,96-3*Math.Abs(j),4,9+3*Math.Abs(j),"ffcf60");
            Box(231,104,18,3,"ebae53");
            if(taken && !visit.Locked)return;
            for(int j=-1;j<=1;j+=2)for(int i=0;i<5;i++){
                int x=240+j*(64+i*22),y=104+i*12;
                Oval(x,y,11,4,"38787d");Box(x-5,y-15,11,14,"76b8b5");
                Oval(x-j*3,y-17,6,6,"a2edde");Box(x-j*4,y-17,4,1,"486675");
            }
            Oval(240,62,11,11,"c18451");Box(229,72,22,23,"f7dfac");
            Box(230,76,20,4,"4cb3ae");Box(235,64,3,2,"32202a");Box(243,64,3,2,"32202a");
            Box(237,68,7,1,"744235");
        }else{
            for(int j=0;j<3;j++)for(int i=0;i<336;i++){
                int y=51+j*9+(int)(13*Math.Sin(i*.033+visit.Time+j*.52));
                Box(72+i,y,1,6,j==0?"57b9c4":j==1?"72dbb1":"9399d9");
            }
            for(int j=0;j<4;j++){
                int x=92+(int)((visit.Time*26+80*j)%303),y=72+(int)(Math.Sin(visit.Time+j)*14);
                int h=(int)(9*Math.Sin(visit.Time*4+j));
                Stroke(x-10,y-h,x,y,2,"d3fcff");Stroke(x,y,x+10,y-h,2,"d3fcff");
                Oval(x,y,5,2,"fffadd");
            }
        }
    }
}
