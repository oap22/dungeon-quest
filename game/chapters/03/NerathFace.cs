using System;

static partial class Bestiary
{
    /// <summary>What Nerath's face is doing. Where his eyes look is the warning, so each state has its own eyes.</summary>
    internal const int OnChest=0,OnYou=1,OnLeft=2,OnRight=3,Blind=4,Spread=5,Bite=6,Lost=7;
    internal const int FaceWide=330,FaceHigh=300,FaceFoot=182;
    const string Depth="0b1f26 143e42 22645f 3f8f7c 86c4a2",DepthFar="08161c 0f2c31 184a4a 2a6a60 548f7e",
        Beaked="2a1a14 5e3f24 a07038 d8a858 f8e0a0",Limpet="4a4a46 7a786c a8a490 d0ccb0 f0ecd4",Socket="030709 060d11 0a151a 101f25 182c32";
    static void Leaning()=>All["Nerath Face"]=new(FaceWide,FaceHigh,FaceFoot,60,LeaningFace);
    /// <summary>An old, tired and cruel face on the front of something much larger. (0,0) is between the eyes.</summary>
    static void LeaningFace(Clay c,Pose p)
    {
        int mode=p.Rank;
        bool you=mode is OnYou or OnLeft or OnRight,lost=mode==Lost;
        float step=lost?0:p.Step,rise=lost?0:p.Lift,open=mode==Bite?1:mode==Spread?.35f:lost?.2f:0,fan=mode==Spread?1:mode==Bite?.8f:0;
        if(you){step=0;rise=0;} // He holds still when the chest does.
        int Skin(float u,float v)
        {
            // Blotches with a darker ring, like skin that can change its colour.
            float n=MathF.Sin(u*13+MathF.Sin(v*9)*1.6f)+MathF.Sin(v*15+MathF.Sin(u*11)*1.4f)+.6f*MathF.Sin(u*29+v*23);
            return n>1.75f?1:n<-1.7f?-1:0;
        }
        int Dark(float u,float v)=>Skin(u,v)-1;

        // A tube along a smooth line through its joints.
        void Bent(string ramp,Func<float,float,int> mark,params float[] t)
        {
            int joints=t.Length/3;
            var made=new float[((joints-1)*6+1)*3];
            for(int k=0,at=0;k<joints-1;k++)for(int i=0;i<(k==joints-2?7:6);i++){
                float a=i/6f;
                for(int j=0;j<3;j++){
                    float P(int m)=>t[Math.Clamp(m,0,joints-1)*3+j];
                    float q=.5f*(2*P(k)+(P(k+1)-P(k-1))*a+(2*P(k-1)-5*P(k)+4*P(k+1)-P(k+2))*a*a+(3*P(k)-P(k-1)-3*P(k+1)+P(k+2))*a*a*a);
                    made[at++]=j==2?MathF.Max(.6f,q):q;
                }
            }
            c.Tube(ramp,mark,made);
        }
        // The mantle goes up into the dark. Two torn fins hang from its sides.
        foreach(int d in new[]{-1,1}){
            for(int i=0;i<5;i++){
                float y=-78+i*15,x=d*(96-i*3),drop=9+3*MathF.Sin(i*2+step*.5f);
                c.Plate(DepthFar,2,(u,v)=>(int)(v*1.7f+u*.5f+900)%9==0?-1:0,x-d*22,y-10,x+d*(26-i*3),y-4+drop,x+d*(33-i*4+step),y+16+drop,x+d*(12-i),y+15,x-d*16,y+16);
            }
        }
        c.Ball(0,-72,112,98,Depth,0,Skin);
        c.Soft=true;
        c.Ball(-46,-120,56,46,Depth,.2f,Skin);c.Ball(44,-124,58,44,Depth,-.2f,Skin);
        // Heavy folds where the mantle rests on the face.
        for(int i=0;i<4;i++){float y=-46-i*15;c.Tube(Depth,Dark,-84+i*5,y+10,2,-44,y-3-i,4.4f-i*.6f,-6,y+4-i*2,2.6f);c.Tube(Depth,Dark,84-i*5,y+9,2,46,y-4-i,4.4f-i*.6f,7,y+3-i*2,2.6f);}
        // Swollen vessels climb from the brow.
        foreach(var (x,bend,h) in new[]{(-52f,-16f,64f),(-24f,8f,78f),(20f,-9f,82f),(55f,14f,60f),(-78f,-9f,44f),(80f,9f,46f)})
            Bent(Depth,(u,v)=>v<0?1:0,x,-34,3.4f,x+bend*.7f,-34-h*.3f,3,x-bend*.2f,-34-h*.62f,2.2f,x+bend,-34-h,.9f);
        c.Soft=false;
        // Old scars. Something has held on to him as well.
        foreach(var (x,y,u,v) in new[]{(-88f,-86f,-58f,-104f),(-84f,-80f,-52f,-97f),(60f,-108f,90f,-84f),(28f,-92f,36f,-118f)}){c.Line(x,y,u,v,"0b1f26");c.Line(x,y+1,u,v+1,"3f8f7c");}
        // Barnacles grow in the folds.
        foreach(var (x,y,r) in new[]{(-96f,-52f,5f),(-88f,-44f,3.6f),(-99f,-42f,3f),(74f,-68f,4.6f),(82f,-61f,3.4f),(72f,-59f,3f),(6f,-126f,4f),(-3f,-121f,3f),(-66f,-128f,4.4f),(-74f,-122f,3.2f)}){
            c.Ball(x,y,r,r*.86f,Limpet,0,(a,b)=>(int)(MathF.Atan2(b,a)*2.6f+9)%2==0?-1:0);c.Ball(x-.4f,y-.6f,r*.38f,r*.32f,Socket);
        }
        // Harpoons, long forgotten, with the rope still on one.
        c.Tube("3a2c26 5c4636 86684c b0906a d8bc92",70,-104,1.7f,104,-140,1.5f);c.Tube(Limpet,66,-100,2.6f,74,-108,1.8f);
        c.Tube("3a2c26 5c4636 86684c b0906a d8bc92",-44,-100,1.6f,-60,-142,1.4f);c.Tube(Limpet,-43,-96,2.4f,-46,-105,1.7f);
        for(int i=0;i<26;i++)c.Dot(88+i*.9f,-122+i*1.9f+4*MathF.Sin(i*.3f+step*.4f),2,1,i%3==0?"d8bc92":"86684c");

        // The face hangs below the mantle: sunken cheeks and a long upper lip.
        c.Soft=true;
        c.Ball(0,6,84,37,Depth,0,Skin);
        c.Ball(-52,22,34,25,Depth,.4f,Skin);c.Ball(52,22,34,25,Depth,-.4f,Skin);
        c.Tube(Depth,Skin,-12,-34,11,-5,-6,8,0,22,13);c.Tube(Depth,Skin,12,-34,11,5,-6,8,0,22,13);
        c.Soft=false;
        // Hollows under the cheekbones.
        foreach(int d in new[]{-1,1}){
            c.Soft=true;c.Ball(d*63,29,13,7,DepthFar,d*-.7f,(u,v)=>-1);c.Soft=false;
            c.Line(d*5,24,d*8,28,"030709");c.Line(d*6,24,d*9,28,"0a151a");c.Line(d*4,26,d*7,29,"86c4a2");
        }

        // Sockets, each with its rings of loose skin.
        foreach(int d in new[]{-1,1}){
            c.Soft=true;
            c.Ball(d*41,3,34,21,DepthFar,d*.14f,(u,v)=>{float r=u*u+v*v;return r>.86f?1:r>.72f?-1:r>.6f?0:-1;});
            c.Soft=false;
            c.Ball(d*41,4,27,14.5f,Socket,d*.14f);
            float ex=d*41,ey=5;
            if(lost){
                // Shut. The light has gone behind the lids.
                c.Ball(ex,ey,21,9.5f,DepthFar,d*.1f,(u,v)=>(int)(v*4+9)%2==0?-1:0);
                c.Tube(Socket,ex-19,ey+1-d*1,.9f,ex,ey+4,1.4f,ex+19,ey+1+d*1,.9f);
            }else if(mode==Blind){
                c.Ball(ex,ey,21,9.5f,DepthFar,d*.1f,(u,v)=>(int)(v*4+9)%2==0?-1:0);
                c.Tube("4a2c14 8a5c24 d09a3c f4d878 ffffff",ex-15,ey+2,.8f,ex,ey+3.5f,1.3f,ex+15,ey+2,.8f);
            }else if(you){
                // Wide and pale. The pupil has turned to a slit that stands up.
                float look=mode==OnLeft?-7.5f:mode==OnRight?7.5f:0;
                c.Ball(ex,ey-1,22,12.8f,"b0762c f0c050 fff0a8 ffffe8 ffffff",0,(u,v)=>{float r=u*u+v*v;return r>.84f?-2:r>.66f?-1:0;});
                c.Ball(ex+look,ey+1,8.6f,10.6f,"8a3c14 c86420 f09a34 ffd060 fff4b0",0,(u,v)=>(int)(MathF.Atan2(v,u)*5+30)%2==0?-1:0);
                c.Ball(ex+look,ey+1,2,10,"010204 020408 04080c 060c12 0a141c");
                c.Dot(ex+look-5,ey-6,3,2,"ffffff");
            }else{
                // Half shut, dull, and turned down to the chest. The pupil lies flat.
                float slide=mode==Bite?0:step*2.2f;
                c.Ball(ex,ey+1,21,8.6f,"3a2814 6c4c24 b08a44 dcc07c f6eab8",0,(u,v)=>u*u+v*v>.74f?-1:0);
                c.Ball(ex+slide,ey+5,11,2.7f,"010204 020408 04080c 060c12 0a141c");
                c.Dot(ex+slide-7,ey+1,3,1,"fff6d0");
                // The upper lid covers the top of the eye.
                c.Plate(Depth,1,(u,v)=>(int)(v+90)%4==0?-1:0,ex-23,ey-1,ex-17,ey-9,ex,ey-12,ex+17,ey-9,ex+23,ey-1,ex+12,ey-2.5f,ex-12,ey-2.5f);
            }
            // Bags and folds below.
            for(int i=0;i<3;i++)c.Tube(i==0?Depth:DepthFar,d*(14+i*2),12+i*5,1.2f,d*(30+i*2),20+i*5.5f,2.6f-i*.5f,d*(52+i),20+i*5.5f,2.4f-i*.5f,d*(69+i),9+i*6,1);
            for(int i=0;i<4;i++)c.Line(d*(66+i*3),2+i*4,d*(77+i*2),-3+i*6,"0b1f26");
            // A brow like a ledge. It drops to the middle.
            float frown=you?3:0;
            c.Tube(Depth,Skin,d*7,1+frown,7,d*20,-9+frown,9.4f,d*41,-18-(you?3:0),8.8f,d*63,-18,6.4f,d*80,-7,3.4f,d*87,3,1.2f);
            for(int i=0;i<5;i++)c.Line(d*(20+i*11),-15-MathF.Min(i,3)*3+frown,d*(24+i*11),-22-MathF.Min(i,3)*2.4f+frown,"143e42");
        }
        // Two deep lines between the brows.
        foreach(int d in new[]{-1,1}){c.Line(d*3,-20,d*2,-2,"030709");c.Line(d*3+1,-20,d*2+1,-2,"3f8f7c");}

        // Seven small eyes higher up. They do not always look the same way.
        (float X,float Y,float R)[] small={(-64,-40,5),(-39,-53,6),(-16,-43,4.6f),(4,-61,6.4f),(23,-45,4.4f),(43,-55,6),(66,-41,5)};
        for(int i=0;i<small.Length;i++){
            var (x,y,r)=small[i];
            c.Ball(x,y,r+3,r+2,DepthFar,0,(u,v)=>v>.4f?1:-1);
            if(mode is Blind or Lost){c.Ball(x,y,r,r*.8f,Depth,0,(u,v)=>-1);c.Line(x-r+1,y+1,x+r-1,y+1,"030709");c.Line(x-r+2,y+2,x+r-2,y+2,"030709");continue;}
            float look=mode==OnLeft?-1.6f:mode==OnRight?1.6f:you?0:MathF.Sin(i*2.4f+step)*1.6f,down=you?0:1.4f+(i%3==0?-2.4f:0);
            c.Ball(x,y,r,you?r*.95f:r*.72f,you?"b0762c f0c050 fff0a8 ffffe8 ffffff":"3a2814 7c5828 c49a4c ecd08c fff6d0");
            if(you)c.Ball(x+look,y,1,r*.8f,"010204 020408 04080c 060c12 0a141c");else c.Ball(x+look,y+down,r*.55f,1.2f,"010204 020408 04080c 060c12 0a141c");
        }

        // The mouth: a ring of flesh, small hooked teeth, and the beak.
        float my=44+open*4;
        c.Ball(0,my,24+open*9,13+open*19,DepthFar,0,(u,v)=>(int)(MathF.Atan2(v,u)*6+40)%2==0?-1:0);
        c.Ball(0,my,18+open*9,9+open*18,"0c0406 1c080c 34101a 501c28 7a3440",0,(u,v)=>u*u+v*v<.3f?-2:0);
        for(int i=0;i<20 && open>.2f;i++){float a=i*MathF.Tau/20;c.Spike(Limpet,MathF.Cos(a)*(17+open*9),my+MathF.Sin(a)*(9+open*17),a+MathF.PI,4+open*4,3,3);}
        int Grown(float u,float v)=>(int)(v*.8f+MathF.Abs(u)*.7f+90)%5==0?-1:MathF.Abs(u)<1.6f?1:0;
        float gap=open*11;
        if(open>0)c.Plate(Beaked,1,Grown,-15,my+13+gap,-10,my+3+gap*.8f,-4,my+8+gap*.7f,0,my+3+gap*.6f,4,my+8+gap*.7f,10,my+3+gap*.8f,15,my+13+gap,8,my+20+gap,-8,my+20+gap);
        c.Plate(Beaked,2,Grown,-21,my-9-gap,-13,my-18-gap,0,my-21-gap,13,my-18-gap,21,my-9-gap,17,my+1-gap,9,my+7-gap*.8f,4,my+17-gap*.7f,0,my+22-gap*.6f,-4,my+17-gap*.7f,-9,my+7-gap*.8f,-17,my+1-gap);
        // Feelers hang over it. They spread before he bites.
        for(int pass=0;pass<2;pass++)for(int i=-6;i<=6;i++){
            if((Math.Abs(i)%2==1)==(pass==1))continue;
            float side=i/6f,x=i*8.6f,sway=MathF.Sin(step*1.4f+i*1.3f)*3+rise*MathF.Cos(i*2.1f)*2,length=(48+13*MathF.Abs(side)+(i*7+42)%5*4)*(1-.12f*fan);
            if(i==0 && fan>0)continue;
            float away=side*(16+56*fan)+MathF.Sign(i)*fan*12,lift=fan*(20+16*MathF.Abs(side));
            float top=33-3*side*side;
            Bent(pass==0?DepthFar:Depth,pass==0?Dark:Skin,x,top,7.6f,x+away*.35f+sway*.3f,top+length*.34f-lift*.2f,6.6f,x+away*.75f+sway,top+length*.68f-lift*.55f,4.8f,x+away*1.02f+sway*1.6f+side*3,top+length*.92f-lift*.95f,2.9f,x+away*1.05f+sway*2-side*3,top+length-lift*1.15f,1.3f);
            // Small pale suckers on the inside of each.
            for(int k=0;k<6;k++){
                float t=.16f+k*.13f,u=x+away*t*1.05f+sway*t*1.3f-MathF.Sign(i)*(4.2f-3*t),v=top+length*t-lift*t*t*1.1f;
                if(pass==1 || fan>0){c.Dot(u,v,k<3?3:2,k<3?2:1,"d8c69a");c.Dot(u,v,1,1,"fff4d0");}
            }
        }
        // Heavy folds of lip hide the place where they grow. The corners hang down.
        c.Soft=true;
        for(int i=-6;i<=6;i++){
            float side=MathF.Abs(i)/6f;
            c.Ball(i*9.2f,27+9*side*side-fan*(1-side)*4+(i&1)*1.6f,8-side*2,7.6f-side*1.6f,Depth,i*.08f,Skin);
        }
        c.Soft=false;
        for(int i=-6;i<6;i++){float side=MathF.Abs(i+.5f)/6f,y=28+9*side*side-fan*(1-side)*4;c.Line(i*9.2f+4.6f,y+4,i*9.2f+4.2f,y-3,"143e42");c.Line(i*9.2f+5.6f,y+2,i*9.2f+5.2f,y-2,"3f8f7c");}
        // Two slits above the lip draw the air in.
        foreach(int d in new[]{-1,1}){c.Tube(Socket,d*5,13,1.6f,d*8,18,1.9f,d*7,22,1);c.Line(d*3,13,d*4,20,"3f8f7c");}
        // From the corners, folds run down past the jaw.
        foreach(int d in new[]{-1,1})Bent(DepthFar,null,d*56,30,1.4f,d*64,37,2.8f,d*66,47,2.2f,d*60,55,.8f);
    }
}
