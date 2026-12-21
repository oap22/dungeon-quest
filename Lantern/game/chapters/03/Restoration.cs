using System;

public partial class Room
{
    void RestoredGuardian(ThirdTrial trial)
    {
        bool taken=visit.Has(visit.Chamber.Object);
        if(trial.Nerath){
            thirdSea??=new[]{Sea(false),Sea(true)};
            frame.BlitRect(thirdSea[0],new(Arena.Left,Arena.Top,Arena.Right-Arena.Left,Arena.Bottom-Arena.Top),new(Arena.Left,Arena.Top));
            for(int i=0;i<60;i++){
                int y=Arena.Top+6+i*61%255,x=Arena.Left+4+(int)((i*97+clock*12)%488);
                if(Dais(x+6,y,-6))continue;
                Box(x,y,9,1,"6dbec2");Box(x+3,y+2,5,1,"3f8e96");
            }
            if(taken && !visit.Locked)return;
            int bob=(int)(3*Math.Sin(clock*2));
            for(int side=-1;side<=1;side+=2)for(int layer=0;layer<4;layer++)for(int i=0;i<70;i++){
                int x=240+(40+i)*side,y=100+bob+(int)(16*Math.Sin(i*.074+clock)),r=11-i/9;
                if(layer==0)Oval(x,y,r+1,r,"0f4650");
                else if(layer==1)Oval(x,y,r,Math.Max(1,r-1),"21918e");
                else if(layer==2)Oval(x-1,y-2,Math.Max(1,r-2),Math.Max(1,r-3),"3fc3b4");
                else if(i%9==4)Oval(x,y+r/3,2,2,"ffde75");
            }
            Form("calm",74,92,g=>ThirdGuardians.Kraken(g,false,0,true)).Show(frame,240,112+bob,40);
        }else if(trial.Azhar){
            if(taken && !visit.Locked){
                Form("crown",16,20,g=>{
                    g.Orb(0,0,11,4,ThirdGuardians.Gold);
                    for(int j=-1;j<=1;j++){g.Limb(j*8,-2,j*9,-10-(j==0?4:0),2.6f,1.6f,ThirdGuardians.Gold);g.Orb(j*9,-12-(j==0?4:0),2,2,ThirdGuardians.Gold);}
                    g.Gem(0,0,"7de1c0");
                }).Show(frame,240,106,11);
                return;
            }
            // The freed court kneels in two files and the king has a face again.
            for(int i=0;i<5;i++)for(int j=-1;j<=1;j+=2){
                bool left=j<0;
                Form("spirit"+left,20,44,g=>{
                    const string soul="2c5f66 458388 76b8b5 a2edde e6fff4";
                    int s=left?1:-1;
                    g.Robe(0,-24,0,7,12,soul,-3*s,3);g.Orb(0,-20,8,8,soul);
                    g.Limb(-6*s,-22,5*s,-13,3,2.6f,soul);g.Limb(5*s,-22,8*s,-13,3,2.6f,soul);
                    g.Orb(3*s,-32,7,8,soul);g.Box(3*s-3,-32,3,1,"2c5f66");g.Box(3*s+2,-32,3,1,"2c5f66");
                }).Show(frame,240+j*(74+i*22),108+i*13,11);
            }
            frame.Glow(240,70,80,60,Canvas.Ink("ffe0a0"),.4f);
            Form("free",42,100,g=>ThirdGuardians.Pharaoh(g,ThirdGuardians.Gold,ThirdGuardians.Lapis,false,true)).Show(frame,240,112,30);
        }else{
            int beat=(int)(clock*6)%thirdAurora.Length;
            thirdAurora[beat]??=Aurora(beat*MathF.Tau/thirdAurora.Length);
            frame.BlendRect(thirdAurora[beat],new(Arena.Left,0,Arena.Right-Arena.Left,96),new(Arena.Left,0));
            for(int j=0;j<4;j++){
                int x=40+(int)((clock*26+110*j)%400),y=66+j*9+(int)(Math.Sin(clock+j)*12),h=(int)(9*Math.Sin(clock*4+j));
                frame.Contact(x+10,y+46,9,3,.25f);
                Stroke(x-12,y-h,x,y,4,"2f5878");Stroke(x,y,x+12,y-h,4,"2f5878");
                Stroke(x-12,y-h-1,x,y-1,2,"f2ffff");Stroke(x,y-1,x+12,y-h-1,2,"b9dbea");
                Oval(x,y,6,3,"2f5878");Oval(x-1,y-1,5,2,"fffadd");Box(x+5,y-1,3,1,"f0b04c");
                Stroke(x-9,y+2,x-4,y+1,1,"a6e6ed");
            }
        }
    }
    readonly Canvas[] thirdAurora=new Canvas[48];
    static Canvas Aurora(float turn)
    {
        // One frame of a loop. The light thins out toward both walls.
        var sky=new Canvas(Arena.Right-Arena.Left,96,-Arena.Left,0);
        for(int j=0;j<3;j++)for(int i=0;i<Arena.Right-Arena.Left;i++){
            float thin=Math.Min(1,Math.Min(i,Arena.Right-Arena.Left-1-i)/90f);
            int y=48+j*11+(int)(13*Math.Sin(i*.022+turn+j*.6)),h=(int)((26+7*Math.Sin(i*.11+2*turn+j))*thin);
            var hue=Canvas.Ink(j==0?"57b9c4":j==1?"72dbb1":"9399d9");
            for(int k=0;k<h;k++){
                hue.A=k<4?.6f:k<h/3?.38f:k<h*2/3?.22f:.1f;
                if(sky.GetPixel(Arena.Left+i,y-k).A<hue.A)sky.SetPixel(Arena.Left+i,y-k,hue);
            }
        }
        return sky;
    }
}
