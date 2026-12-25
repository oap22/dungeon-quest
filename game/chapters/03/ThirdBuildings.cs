using System;

internal sealed partial class ThirdLandscape
{
    void Beam(int x,int y,int w,int h)
    {
        B(x,y,w,h,Ink);B(x+1,y+1,w-2,h-2,Oak);
        B(x+1,y+1,w>h?w-2:1,w>h?1:h-2,Honey);
        for(int i=0;i<Math.Max(w,h)/5;i++)
            B(x+rng.Next(1,w-1),y+rng.Next(1,h-1),w>h?4:1,w>h?1:4,"875044");
        B(x+2,y+2,1,1,Brass);B(x+w-3,y+h-3,1,1,Brass);
    }
    void Casement(int x,int y,int width=17,bool lit=true)
    {
        int a=x-width/2;
        B(a-3,y-4,width+6,27,Ink);B(a-2,y-3,width+4,24,"945842");
        B(a-1,y-2,width+2,22,Ink);
        for(int i=0;i<width-3;i+=5){
            B(a+i,y,4,18,lit?"db773f":"405065");
            B(a+i,y+1,4,12,lit?"ffc261":"6c8390");
            B(a+i,y+2,3,5,lit?"fff2ae":"8ca6a8");
        }
        B(a,y+8,width,2,Oak);Beam(a-5,y+19,width+10,5);
        Dim(a-1,y-2,width+2,2,.4f);Dim(a-4,y+24,width+9,3,.38f);
        if(lit)lights.Add((x,y+12,31));
    }
    void Arch(int x,int y,int r,int h,string rim,string shade,bool door=false)
    {
        for(int j=0;j<3;j++){
            int w=r-j*3;
            E(x,y-h,w,w,j==0?shade:j==1?rim:Ink);
            B(x-w,y-h,w*2+1,h,j==0?shade:j==1?rim:Ink);
        }
        for(int j=-4;j<=4;j++){
            double angle=j*.35;
            L(x+(int)(Math.Sin(angle)*(r-6)),y-h-(int)(Math.Cos(angle)*(r-6)),
                x+(int)(Math.Sin(angle)*r),y-h-(int)(Math.Cos(angle)*r),shade);
        }
        B(x-3,y-h-r-1,7,9,rim);B(x-2,y-h-r,4,2,Brass);
        if(!door)return;
        for(int i=7-r;i<=r-7;i++){
            int height=h+(int)Math.Sqrt((r-7)*(r-7)-i*i);
            B(x+i,y-height,1,height,i%5==0?"402736":i<0?"995136":"743935");
        }
        for(int j=8;j<h;j+=16){
            B(x-r+7,y-j,2*r-13,3,Ink);
            B(x-r+8,y-j,2*r-16,1,"91664b");
        }
        E(x+6,y-16,2,2,Brass);
        Dim(x-r+7,y-h-r+9,2*r-13,h/3+3,.34f);
    }
    void Timber(int x,int y,int w,int h)
    {
        Blocks(x,y,w,h,6,"392936","89503d","76433b","b36b46");
        Dim(x+w*3/4,y,w/4,h,.24f);Dim(x,y+h-9,w,4,.22f);
        for(int i=0;i<w-6;i+=29)Beam(x+i,y,6,h);
        Beam(x+w-6,y,6,h);Beam(x-2,y+h-6,w+4,7);Beam(x-2,y,w+4,7);
    }
    // Roof planes are laid in offset courses. Narrow the ridge for a hipped roof.
    void Tiles(int x,int y,int w,int height,int inset,bool blue=false,bool icy=false)
    {
        Beam(x-2,y,w+4,7);
        for(int j=0;j<height;j++){
            int left=x+inset*j/height,width=w-2*inset*j/height;
            int row=j%7;
            B(left,y-j,width,1,row==0?Ink:blue?row==1?"617788":"344158":row==1?"da7850":"903f3d");
            for(int i=(j/7%2)*6;i<width-9;i+=12){
                B(left+i,y-j,1,1,blue?"252b42":"592c36");
                if(row>1)B(left+i+1,y-j,8,1,blue?"445671":"ac5144");
                if(row==2)B(left+i+1,y-j,rng.Next(2,9),1,blue?"7a95a3":"e68b56");
            }
            if(icy){
                B(left,y-j,width,1,j%12<2?"93b3cb":"bcd7e6");
                B(left+2,y-j,width/2,1,Snow);
                if(j%12==1)B(left+rng.Next(width/3),y-j,width/4,1,"a4c6d9");
            }
        }
        for(int i=0;i<2;i++){
            int a=x+i*(w-1),b=a+(1-2*i)*inset;
            L(a,y,b,y-height,Ink,4);L(a,y-1,b,y-height,icy?Snow:Honey,2);
        }
        if(icy)for(int j=0;j<height-5;j+=3){
            int a=x+inset*j/height+4;
            int len=w-2*inset*j/height-9;
            for(int i=0;i<len/12;i++){
                int offset=rng.Next(len);
                B(a+offset,y-j,rng.Next(1,6),1,offset<len/2?"bdd6e6":"a3c3db");
            }
        }
        // The far slope turns away from the light. The eaves shade the wall.
        for(int j=1;j<height;j++){
            int from=x+w*5/8+(j%14<7?2:0),to=x+w-inset*j/height;
            Dim(from,y-j,to-from,1,.24f);
        }
        Dim(x+inset/2,y+7,w-inset,5,.5f);Dim(x+inset/2,y+12,w-inset,3,.26f);
        Beam(x+inset-2,y-height-3,w-2*inset+6,5);
        if(icy)for(int i=0;i<w;i+=4)B(x+i,y-1,4,rng.Next(3,8),Snow);
    }
    void Gable(int x,int y,int r,int h,bool icy)
    {
        for(int i=0;i<h;i++){
            int w=r*i/h;
            B(x-w,y-h+i,2*w+1,1,i%6==0?Oak:i%6==1?Honey:"93533e");
        }
        Beam(x-3,y-h,6,h);
        for(int s=-1;s<=1;s+=2){
            L(x,y-h,x+s*r,y,Ink,8);L(x+1,y-h,x+s*r+1,y,Oak,5);
            L(x,y-h-1,x+s*r,y-1,icy?Snow:Brass,icy?4:2);
            L(x,y-2,x+s*r/2,y-h/3,Ink,3);
        }
        Beam(x-r,y,r*2+6,6);
        Dim(x-r+4,y+6,r*2-4,4,.46f);
    }
    void Ground(int x,int y,int w,int depth=34,int reach=30)
    {
        canvas.CastBlock(x,y,w,depth,reach,.44f);
        Dim(x-2,y,w+5,3,.45f);
    }
    void Pier(int x,int y,int w)
    {
        Dim(x-4,y+2,w+9,14,.42f);Stands(x-4,y,w+9,17);
        for(int i=0;i<w;i+=23){
            Beam(x+i,y,8,17);B(x+i,y+10,8,4,"33535a");
            for(int u=-5;u<14;u++)Lap(x+i+u,y+16,0,1,.6f);
        }
        Beam(x-4,y-5,w+8,8);
    }
    void SailLoft()
    {
        Ground(201,164,151);
        Timber(201,103,150,57);
        Tiles(194,104,164,54,16,true);
        Gable(251,104,46,62,false);Casement(254,75,21);
        Casement(224,122);Casement(278,122);
        Arch(324,160,20,29,"c58453",Oak,true);
        // Loft hoist and belayed line
        Beam(244,98,37,6);
        L(249,88,270,99,Ink,3);B(269,103,1,36,Brass);
        E(269,137,4,4,Ink);E(269,136,2,2,Honey);
        for(int i=0;i<4;i++)Beam(299-i*2,160+i*5,49+i*4,5);
        Ground(473,157,142);Timber(473,92,142,65);
        Tiles(466,96,156,41,43);
        for(int i=0;i<3;i++)Casement(493+i*49,116,21,i!=1);
        for(int i=0;i<3;i++){
            int x=507+i*27;
            L(x,96,x+26,115,Ink,3);L(x+26,96,x,115,Ink,3);
        }
        for(int i=0;i<14;i++){
            int x=468+i*11;
            B(x,101,11,12,i%2==0?"517f84":"d5bc92");
        }
        Hems(14,new(466,106,160,14),(i,push,lift)=>{
            int x=473+i*11;
            string hue=i%2==0?"325866":"ad805c";
            E(x,112,5,4,hue);
            if(push==0)return;
            // The free edge swings out: it shows its lit side and leaves the wall.
            canvas.FillRect(new(x-5,114,11,3),Godot.Colors.Transparent);
            B(x-3+push,114,7,1,hue);B(x-2+push,115-lift,5,1,i%2==0?"517f84":"d5bc92");
        });
        for(int i=0;i<3;i++){
            int x=484+24*i;
            E(x,152,10,5,Ink);B(x-9,136,18,17,Oak);
            E(x,136,9,4,Honey);E(x,136,6,2,Oak);
            B(x-9,141,18,2,"9d8e70");B(x-9,149,18,2,"9d8e70");
        }
    }
    void Quarter()
    {
        // Net shed, steep drying loft, tide bell and breached boathouse.
        Pier(239,162,111);Timber(239,112,111,47);Tiles(232,112,124,31,29);
        Casement(262,126,16,false);
        for(int i=0;i<7;i++){
            L(285+i*8,123,297+i*8,153,"c79b6c");
            L(297+i*8,123,285+i*8,153,"bc895d");
        }
        Beam(279,118,68,5);
        Pier(470,154,83);Timber(470,74,83,77);Gable(509,77,46,54,false);
        Casement(511,86,21,false);Beam(463,112,97,7);
        for(int i=0;i<4;i++)Brace(474+i*18,119,488+i*18,147);
        Pier(275,451,72);Timber(275,401,72,49);
        for(int x=279;x<350;x+=56)Beam(x,360,7,45);
        Tiles(263,364,93,34,37,true);
        TideBell(310,371);Beam(293,394,35,5);Casement(311,413,16,false);
        Pier(473,450,131);Timber(473,397,131,52);Tiles(469,396,138,34,4,true);
        
        // The deck runs through in front of the arch.
        var deck=canvas.GetRegion(new(486,445,67,40));
        Arch(519,448,32,19,Honey,Oak);Slipway(519,446);
        canvas.BlitRect(deck,new(0,0,67,40),new(486,445));deck.Dispose();
        Casement(577,412,16,false);
        BrokenRoof(541,362);
    }
    void Plaster(int x,int y,int w,int h)
    {
        B(x-2,y-1,w+4,h+2,"6c3635");B(x,y,w,h,"d4945d");
        B(x+w-16,y,16,h,"ad5c42");B(x,y,w,8,"975039");
        B(x,y+8,3,h-8,"efb67b");Dim(x,y+8,w-16,4,.2f);
        for(int i=0;i<w*h/65;i++)B(x+rng.Next(w-12),y+rng.Next(h),rng.Next(2,10),1,i%3==0?"bd754b":"e1a56b");
        Blocks(x-2,y+h-9,w+4,10,5,"914637","ad5d40","bb6c42","e5a55d");
        Blocks(x-4,y-5,w+8,9,9,"875143","ebae66","dc9552","f5cd86");
        for(int j=2;j<w;j+=13)B(x+j,y+4,5,7,"754035");
    }
    void SunCourt()
    {
        Ground(190,178,163);
        Plaster(218,76,83,82);Plaster(190,114,163,63);
        for(int x=233;x<300;x+=24)Arch(x,111,10,10,"faaf67","8f4937");
        for(int x=213;x<350;x+=54)Arch(x,176,21,26,"ffcb7b","964938",x==321);
        for(int i=0;i<16;i++){
            int x=184+i*11;
            string c=i%4==0?"f2c985":i%2==0?"346978":"285262";
            for(int j=0;j<21;j++)B(x-j/5,110+j,11,1,j%8==0?"b98050":c);
        }
        Hems(16,new(178,124,184,18),(i,push,lift)=>{
            int x=184+i*11;
            string c=i%4==0?"f2c985":i%2==0?"346978":"285262";
            E(x+1,131,5,5,c);
            if(push>0){
                canvas.FillRect(new(x-4,134,11,3),Godot.Colors.Transparent);
                B(x-1+push,134,7-2*lift,1,c);B(x+push,135-lift,4,1,i%4==0?"ffe3ab":"4b8792");
            }
            B(x+push,135-lift,2,4,Brass);
        });
        E(557,90,49,42,"244759");
        for(int j=-46;j<47;j++){
            int h=(int)Math.Sqrt(47*47-j*j);
            B(557+j,91-h,1,h,j%11==0?"b69455":j<-16?"51aaa0":j<17?"367f80":"275269");
        }
        B(556,24,3,26,Oak);E(557,37,5,6,Brass);
        Ground(467,178,162);
        Plaster(471,97,158,80);Plaster(467,68,48,108);
        for(int i=0;i<3;i++)Casement(537+i*34,122,16,false);
        Arch(491,119,15,23,Brass,"7b3831");
        for(int i=0;i<12;i++){
            int a=525+i*8;
            B(a,151,7,17,i%3==0?"904439":"35747a");B(a,154,7,2,Brass);
            B(a+2,159,3,4,Brass);
        }
    }
    void Hold()
    {
        Ground(198,178,155);Ground(472,177,139);
        Stone(198,99,155,78);
        Tiles(189,105,171,68,23,true,true);
        Stone(217,20,22,38);B(214,15,28,6,Ink);B(213,13,29,4,Snow);
        Casement(227,132,21);Casement(272,132,16);
        Arch(321,177,21,27,"937966",Ink,true);
        Gable(319,130,36,54,true);
        for(int s=-1;s<=1;s+=2)Beam(318+s*29,133,7,46);
        Stone(472,86,139,90);Tiles(469,97,149,57,47,true,true);
        Gable(559,119,50,86,true);Casement(561,83,16);
        for(int i=0;i<3;i++)Casement(529+i*32,136);
        for(int i=0;i<15;i++)B(514+6*i,124,2,rng.Next(2,12),Snow);
        Banner(490,103,11,57,()=>{for(int j=0;j<3;j++)for(int s=-1;s<=1;s+=2)L(490,143-j*6,490+s*(7+j),136-j*7,Brass,2);});
    }
    void Stone(int x,int y,int w,int h)
    {
        if(cross){
            // Old field stone under a worn cap. Moss holds on where the rain stays.
            Blocks(x,y,w,h,10,"232c36","606a68","515b5c","8a9286");
            B(x-2,y-4,w+4,5,"2a343a");B(x-2,y-4,w+4,3,"a2a98f");B(x-2,y-1,w+4,1,"74817a");
            for(int i=0;i<w;){
                int length=4+(int)(Mixed(x+i,y,41)%9);
                B(x+i,y-4,length,2,"7f965e");B(x+i+1,y-2,length-2,1+(int)(Mixed(x+i,y,43)%3),"587c4d");B(x+i+1,y-4,length/2,1,"a4b46a");
                i+=length+9+(int)(Mixed(x+i,y,42)%14);
            }
            B(x,y+2,w,2,"2f3a40");Dim(x+w*4/5,y+3,w/5,h-3,.28f);B(x,y+3,1,h-4,"9aa391");
            return;
        }
        Blocks(x,y,w,h,10,Ink,"515971","424964","768296");
        B(x-2,y-4,w+4,5,Snow);B(x,y+2,w,3,"303247");
        Dim(x+w*4/5,y+3,w/5,h-3,.26f);B(x,y+4,1,h-5,"93a3b9");
        if(!sea && h>30)for(int i=0;i<w;i+=3)B(x+i,y+h-1-rng.Next(4),3,4,Snow);
    }
}
