using System;

// The Castle of the Veil. Every guest wears a mask.
static partial class Bestiary
{
    const string Velvet="1c1236 33225c 533a86 7a5cb0 ab92d8",Bonewhite="7a6a70 b0a29c dcd2c2 f6f0e0 ffffff";
    static partial void Keep()
    {
        Remembered();
        // There is room under the feet for a blade that points down.
        All["King's Guard"]=new(96,98,82,14,VeilGuard);
        Add("Binder",104,92,14,Binder);
        for(int i=0;i<3;i++){
            float size=i==0?1:i==1?.8f:.56f;
            int who=i;
            Add("Unwritten"+(i==0?"":" "+(i+1)),92,92,i==2?6:10,(c,p)=>{c.Scale=size;Unwritten(c,p,who);});
            // Who they were, in the light of Dawnbringer.
            Add("Written"+(i==0?"":" "+(i+1)),92,92,i==2?6:10,(c,p)=>{c.Scale=size;Written(c,p,who);});
        }
        Add("Horror",140,96,22,BehindTheWall);
    }
    // Everyone wears the same face. It has been crying gold.
    static void Mask(Clay c,float x,float y,float size,string eye)
    {
        c.Plate(Bonewhite,3,x-6*size,y-8*size,x+6*size,y-8*size,x+7*size,y-1*size,x+4*size,y+6*size,x+.5f*size,y+9*size,x-3*size,y+6*size,x-7*size,y-1*size);
        for(int d=-1;d<=1;d+=2){c.Dot(x+d*3*size-1,y-2,3,2,"120b1c");c.Dot(x+d*3*size+(d<0?-2:2),y-1,1,1,"120b1c");}
        if(eye!=""){c.Dot(x-3*size,y-2,1,1,eye);c.Dot(x+3*size,y-2,1,1,eye);}
        c.Dot(x-3*size-1,y+1,1,3,"e0a83a");
        c.Dot(x-1,y+4,3,1,"b02a3c");c.Dot(x+2,y+3,1,1,"b02a3c");c.Dot(x-2,y+3,1,1,"b02a3c");
    }
    /// <summary>The way of a blow, as a rank. A creature that strikes at the ground in front of it does not reach to the side.</summary>
    internal const int StrikesDown=2,StrikesUp=3;
    /// <summary>One frame between the blow and the next step.</summary>
    internal const int Recovers=13;
    static void VeilGuard(Clay c,Pose p)
    {
        const string cloth="150e28 251a42 3a2a60 584484 8370b0";
        const float b=1.05f;
        bool strikes=p.Hit>0,first=p.Hit>.9f,down=strikes && p.Rank==StrikesDown,up=strikes && p.Rank==StrikesUp,back=p.Frame==Recovers;
        // After the blow the knees give way under the weight of the sword.
        float w=p.Wind,lean=-3*w+(strikes?down?first?4:2:first?6:5:back?1.5f:0),sink=3*w+(strikes?first?down?3.5f:2:down?6.5f:5:back?3:0)+p.Breath,step=p.Step*3;
        float hip=-16.1f+sink*.6f,chest=-27+sink,neck=-38.35f+sink,wide=strikes?1:back?.4f:0;
        void Leg(float x,float foot,float raise,bool far)
        {
            Func<float,float,int> mark=far?Far:null;
            c.Tube(cloth,mark,x,hip,3.5f*b,x+(foot-x)*.6f+1.5f+(strikes||back?1.5f:0),hip*.5f-raise,2.9f*b,foot,-5-raise,2.3f*b);
            c.Tube(Velvet,far?Far:null,foot-.5f,-7-raise,2.5f*b,foot,-3-raise,2.6f*b,foot+4.2f*b,-1.9f-raise,1.9f);
        }
        Leg(3*b,4*b-step+6*wide+2*w,Math.Max(0,-p.Lift)*2,true);
        float fx=lean+13*b+3*p.Breath-5*w-(strikes?9:0),fy=chest+5+(strikes?2:0);
        // For a deep cut the other hand takes the grip as well.
        if(down)(fx,fy)=(lean+(first?8:3),chest+8);
        c.Tube(cloth,Far,lean+5*b,chest-3,3.2f*b,lean+10*b,chest+2,3*b,fx,fy,2.6f*b);
        Leg(-3*b,-4*b+step-3*wide-3*w,Math.Max(0,p.Lift)*2*(strikes||back?0:1),false);
        c.Ball(lean+6*b,chest-4,3.6f*b,3*b,Velvet,.4f,Far);
        for(int i=2;i>=0;i--){
            float u=lean*.2f+(i-1)*4.6f*b,l=2.8f*b,sway=(p.Step*.8f-lean*.35f)*(i==1?.6f:1);
            c.Plate(cloth,i==1?3:2,u-l,hip-2,u+l,hip-2,u+l*1.15f-sway,hip+6+i%2*2,u-sway,hip+8+i%2*2,u-l*1.15f-sway,hip+6+i%2*2);
        }
        c.Tube(Velvet,(u,v)=>Math.Abs(v)<.12f?1:0,lean*.2f,hip-3,5*b,lean*.4f,chest+4,6.4f*b,lean*.55f,chest-2,7.2f*b);
        c.Tube(Wood,lean*.2f-5*b,hip-2,1.5f,lean*.2f+5.4f*b,hip-2,1.5f);c.Ball(lean*.2f+1.5f,hip-2,1.9f,1.8f,Brass);
        float x=lean+1.5f,y=neck+(strikes&&!first?1:0);
        c.Ball(x-1,y,8,8.6f,cloth,0,Fell);
        // Rank 1 has lost the mask. There is nothing under it.
        if(p.Rank==1)c.Ball(x+1.6f,y+.5f,5.4f,6.6f,Bonewhite);
        else Mask(c,x+1.6f,y+.5f,.84f,w>0?"ff6a4a":"");
        for(int i=0;i<4;i++)c.Dot(x+.5f-i*lean*.12f,y+11+i*5,1,3,"e0b04a");
        float sx=lean-6.5f*b,sy=chest-3,hx,hy,angle,length=30,ex,ey;
        if(down){(hx,hy,angle,length)=first?(lean+7,chest+10,1.05f,25):(lean+1,chest+11,1.72f,21);(ex,ey)=(sx-1,sy+8);}
        else if(up){(hx,hy,angle)=first?(lean+12,chest-6,-.95f):(lean+13,chest-1,-.5f);(ex,ey)=((sx+hx)/2,(sy+hy)/2+4);}
        else if(strikes){(hx,hy,angle)=first?(lean+11*b+2,chest,-.15f):(lean+11*b,chest+7,.78f);(ex,ey)=((sx+hx)/2,(sy+hy)/2+1.5f);}
        // The sword comes home low, on its own side of the body.
        else if(back){(hx,hy,angle)=(sx-3,chest+11,2.35f);(ex,ey)=(sx-4,sy+7);}
        else if(w>0){(hx,hy,angle)=(sx-3*b-2*w,chest+8-17*w,-1.35f-1.3f*w);(ex,ey)=((sx+hx)/2-1.5f,(sy+hy)/2+1.5f);}
        // Without a mask the arms hang close, so that the hands can go up in front of them.
        else if(p.Rank==1){(hx,hy,angle)=(sx-1.5f,chest+9,0);(ex,ey)=(sx-2,sy+7);}
        // At rest the fist is at the hip and the blade leans away from the mask.
        else{(hx,hy,angle)=(sx-7.5f,hip-1.5f-p.Breath*.3f,-1.98f+p.Breath*.05f);(ex,ey)=(sx-4.5f,sy+6.5f);}
        if(p.Rank!=1)Sword(c,hx,hy,angle,length,Steel,4);
        c.Tube(cloth,sx,sy,3.3f*b,ex,ey,3*b,hx,hy,2.6f*b);
        c.Ball(sx-.6f,sy+1.4f,3.7f*b,2.6f*b,Velvet,-.5f);
        c.Ball(sx+.4f,sy-1.4f,4.4f*b,3*b,Velvet,-.45f);
        // A closed fist, and the pommel under it.
        c.Ball(hx,hy,2.5f*b,2.3f*b,Velvet);
        float ca=MathF.Cos(angle),sa=MathF.Sin(angle);
        c.Line(hx-sa*1.4f,hy+ca*1.4f,hx+sa*1.4f,hy-ca*1.4f,"33225c");
        if(p.Rank!=1){c.Dot(hx-ca*4.4f,hy-sa*4.4f,2,2,"7c4831");c.Dot(hx-ca*4.4f,hy-sa*4.4f,1,1,"e0a451");}
    }
    // It sews the masks on.
    static void Binder(Clay c,Pose p)
    {
        const string robe="2a0c1c 4c1630 7a2646 a8405c d87a84",thread="e8d088";
        float lean=-3*p.Wind+6*p.Hit,s=p.Step*1.5f,y=-40+p.Breath-p.Wind;
        // The far hand keeps the next mask ready.
        float mx=lean+18+5*p.Hit,my=-23+s-3*p.Wind;
        c.Tube(robe,Far,lean+6,y+10,3.6f,lean+12,y+17,3.4f,mx-5,my+2,2.8f);
        c.Plate(robe,2,(u,v)=>(int)MathF.Floor((u-lean*(-v)/40)*.36f+90)%3==0?-1:0,
            lean-8,y+7,lean+8,y+7,11-s*.4f,-12,14-s,-1,7-s,1,1,-1,-6-s,1,-14-s,-1,-11-s*.4f,-12);
        c.Ball(lean,y+8,9.4f,5.4f,robe,0,Fell);
        c.Plate(robe,2,lean-8,y+2,lean-3,y-13,lean+3,y-13,lean+10,y+2,lean+6,y+9,lean-5,y+9);
        c.Ball(lean+2,y,6,7.4f,"07040c 07040c 0c0714 120b1c 1a1028");
        if(p.Wind>0){c.Dot(lean+1,y-1,1,1,"ff6a4a");c.Dot(lean+5,y-1,1,1,"ff6a4a");}
        Mask(c,mx,my,.85f,"");
        for(int i=0;i<3;i++){c.Line(mx-6,my-4+i*4,mx-9-i%2*2,my-5+i*5,thread);c.Line(mx+6,my-4+i*4,mx+9+i%2,my-4+i*4,thread);}
        // A needle as long as an arm, and the thread that runs to the mask.
        float a=p.Hit>0?0:p.Wind>0?-1f-.7f*p.Wind:1.9f,hx=lean+(p.Hit>0?14:-13-3*p.Wind),hy=p.Hit>0?y+13:y+13-15*p.Wind,u=MathF.Cos(a),v=MathF.Sin(a);
        float ex=hx-u*6,ey=hy-v*6;
        for(int i=0;i<=24;i++){
            float t=i/24f;
            c.Dot(ex+(mx-ex)*t,ey+(my+4-ey)*t+MathF.Sin(t*MathF.PI)*(p.Hit>0?4:13+s),1,1,thread);
        }
        c.Spike("5a6a80 8a9cb0 c0d0d8 e8f2f2 ffffff",hx-u*6,hy-v*6,a,30,2.8f,4);
        c.Dot(ex,ey,1,1,"120b1c");
        c.Tube(robe,Fell,lean-7,y+10,3.8f,(lean-7+hx)/2-2,(y+10+hy)/2+4,3.6f,hx,hy,2.8f);
        c.Ball(hx,hy,2,2,Bonewhite);
    }
    /// <summary>Gives a mark the side of the screen that a pixel is on. The light stays in the upper left when the body turns round.</summary>
    static Func<float,float,int> Turned(Func<float,float,float,int> mark)
    {
        float u0=float.NaN,v0=0,way=1;
        return (u,v)=>{
            if(v==v0 && u!=u0 && !float.IsNaN(u0))way=u>u0?1:-1;
            u0=u;v0=v;
            return mark(u,v,way);
        };
    }
    // For one second they are people again, dressed for the ball.
    static void Written(Clay c,Pose p,int who)=>Dancer(c,p,who,false);
    /// <param name="empty">Only the shape of the clothes, with nobody's face in it.</param>
    static void Dancer(Clay c,Pose p,int who,bool empty)
    {
        string skin=empty?"33225c 6a4c9c 9c80c8 d0bce8 f4ecff":"6a3a34 a8645a d89a80 f2c4a4 ffe6cc";
        string gown=empty?Velvet:new[]{"3a1420 6a2034 a83248 d85a60 ffa08c","14304a 20507a 3478a8 60a8d0 a8e0f0","4a3410 7a5a18 b88a28 e4bc4c fff0a0"}[who];
        string hair=empty?"150e28 251a42 3a2a60 584484 8370b0":new[]{"2a1810 4a2a18 7a4824 a86c38 d09a5c","3a1c10 6c3418 a0541f cc7c34 f0ac5c","281a28 44304a 6a4c70 94749c c0a4c8"}[who];
        string lace=empty?"33225c 7a5cb0 ab92d8 d8c8f0 ffffff":"8a7060 c0a890 ece0cc ffffff ffffff";
        bool strikes=p.Hit>0,first=p.Hit>.9f,down=strikes && p.Rank==StrikesDown,up=strikes && p.Rank==StrikesUp,back=p.Frame==Recovers;
        float w=p.Wind,h=p.Hit,lean=-3*w+(strikes?down?first?4:3:7*h:back?2:0),s=p.Step*3;
        float y=-42+p.Breath+(strikes?first?1:down?3:2:back?1:0),k=c.Scale,waist=lean*.6f;
        // The first and the last wear a long gown. The second wears a coat and light breeches.
        bool coat=who==1;
        void Hand(float hx,float hy,float a,bool open,bool far)
        {
            c.Ball(hx,hy,1.9f,1.8f,skin,0,far?Far:null);
            float ca=MathF.Cos(a),sa=MathF.Sin(a);
            if(!open){c.Dot(hx+ca*2,hy+sa*2,1,1,Tones(skin,far?1:2));return;}
            for(int i=-1;i<=2;i++){float b=a+i*.38f;float tip=i==2?3.6f:5.4f;c.Line(hx+MathF.Cos(b)*1.6f,hy+MathF.Sin(b)*1.6f,hx+MathF.Cos(b)*tip,hy+MathF.Sin(b)*tip,Tones(skin,i>0?2:3));}
        }
        // The far arm, with a cuff of lace.
        float qx=lean-12+4*w,qy=y+23-24*w+s*.4f;
        c.Tube(gown,Far,lean-5,y+12,3,lean-11+2*w,y+18-8*w,2.6f,qx,qy,2.1f);
        c.Ball(qx,qy+1.2f-2.6f*w,2.4f,1.5f,lace,0,Far);
        Hand(lean-12+5*w,y+26-30*w+s*.4f,w>0?-1.6f:1.7f,w>.9f,true);
        int Folds(float u,float v,float way)
        {
            float t=Math.Clamp((v/k+23)/22,0,1),half=4+8.3f*t,x=(u/k-waist*(1-t)-s*.12f*t)/half*way,tone=0;
            // Three folds run from the sash to the hem, and each one has a lit and a dark side.
            if(t>.1f){
                float q=(x+.06f*MathF.Sin(t*4+who)+1.12f)*1.62f;q-=MathF.Floor(q);
                tone=q<.12f?-2:q<.45f?1:q>.8f?-1:0;
                if(t<.3f && tone<0)tone++;
            }else tone=-1;
            return (int)(tone+(x>.72f?-1:x<-.5f && tone==0?1:0));
        }
        int Bodice(float u,float v,float way)
        {
            float x=(u/k-lean*.85f)*way,t=(v/k-y-8)/13;
            return (x>3.2f?-1:0)+(t>.82f?-1:0)+(Math.Abs(x-1.2f+t)<.6f?-1:0);
        }
        if(coat){
            foreach(int d in new[]{-1,1}){
                float foot=d*3.4f+d*s;
                c.Tube(lace,d<0?Far:null,d*3,-14,3,d*3+d*s*.6f,-8,2.5f,foot,-4,1.9f);
                c.Line(d*3+d*s*.6f-2,-8,d*3+d*s*.6f+2,-8,Tones(lace,0));
                c.Ball(foot+1.6f,-2,3.2f,1.7f,empty?hair:"120a14 2a1c28 463444 6a5668 988496");c.Dot(foot+2,-3,1,1,Tones(lace,3));
            }
            // Long tails behind, a waistcoat, and the coat open over it.
            c.Plate(gown,1,waist-5,-22,waist+1,-22,-1-s*.3f,-7,-5-s*.5f,-5,-10-s*.4f-h,-8);
            c.Plate(gown,3,Turned((u,v,way)=>{float x=u/k-lean*.8f,t=(v/k-y-8)/24;return Bodice(u,v,way)+(t>.55f && Math.Abs(x)<1.1f?-2:t>.55f && x*way is >1.1f and <2.4f?1:0);}),
                lean-5.6f,y+8,lean+5.6f,y+8,lean+6.4f,y+12,waist+4.8f,-21,8,-9,3.4f,-10,.8f,-16,-1.6f,-10,-8,-9,waist-4.8f,-21,lean-6.4f,y+12);
            c.Plate(lace,2,lean-1,y+9,lean+4,y+9,waist+2.6f,-20,waist+.6f,-20);
            c.Line(lean-2,y+9,waist-.4f,-20,Tones(gown,4));c.Line(lean+5,y+9,waist+3.4f,-20,Tones(gown,1));
            for(int i=0;i<3;i++)c.Dot(lean*.8f+1.3f,y+12+i*3,1,1,empty?"7a5cb0":"b88a28");
            c.Ball(lean+1.5f,y+9.4f,2.6f,2.1f,lace);c.Dot(lean+1.5f,y+11,1,2,Tones(lace,2));
        }else{
            // A pale underskirt shows below the hem.
            c.Plate(lace,1,-10-s*.5f,-4,10+s*.5f,-4,11+s*.6f,-.5f,5,.8f,-5,.8f,-11-s*.6f,-.5f);
            c.Plate(gown,3,Turned(Folds),waist-4,-23,waist+4,-23,7.4f+s*.2f,-14,9.6f+s*.3f,-8,12+s*.6f,-2.4f,7,-1,2,-.6f,-3,-.8f,-8,-1.2f,-12-s*.6f,-2.4f,-9.6f-s*.3f,-8,-7.4f-s*.2f,-14);
            for(int i=-10;i<=10;i+=2){float edge=-3.2f+(1-i*i/121f)*1.8f;c.Dot(i*(1+s*.05f),edge,1,1,Tones(lace,i>4?1:3));c.Dot(i*(1+s*.05f)+1,edge+1,1,1,Tones(lace,i>4?0:2));}
            c.Plate(gown,3,Turned(Bodice),lean-5,y+8,lean+5,y+8,lean+6,y+12,waist+3.8f,-22,waist-3.8f,-22,lean-6,y+12);
            c.Ball(lean+1.2f,y+8.6f,3.6f,2,skin);
            for(int i=-3;i<=4;i++)c.Dot(lean+.6f+i,y+10.4f-(i-.5f)*(i-.5f)*.16f,1,1,Tones(lace,i>2?2:3));
            // The sash is tied behind, and its two ends hang down.
            c.Tube(gown,Far,waist-4.4f,-22.4f,1.7f,waist,-21.6f,1.9f,waist+4.4f,-22.4f,1.7f);
            c.Tube(gown,Far,waist-5,-22,1.5f,waist-7-s*.3f-h,-17,1.4f,waist-7.4f-s*.6f-2*h,-12,.9f);c.Ball(waist-5.4f,-22.4f,2.1f,1.7f,gown);
        }
        // The near arm: a puffed sleeve, a cuff and an open hand.
        float ex,ey,hx,hy,a;
        if(down)(ex,ey,hx,hy,a)=first?(lean+11,y+18,lean+12,y+29,1.25f):(lean+8,y+21,lean+4,y+31,1.8f);
        else if(up)(ex,ey,hx,hy,a)=first?(lean+12,y+10,lean+17,y+1,-1.0f):(lean+12,y+12,lean+18,y+6,-.6f);
        else if(back)(ex,ey,hx,hy,a)=(lean+10,y+18,lean+12,y+25,1.3f);
        else(ex,ey,hx,hy,a)=(lean+10+2*h,y+18-3*h,lean+11+12*h,y+25-11*h+s*.4f,strikes?.05f:1.45f);
        c.Tube(gown,lean+6,y+12,3,ex,ey,2.5f,hx-MathF.Cos(a)*2.4f,hy-MathF.Sin(a)*2.4f,2.1f);
        c.Ball(hx-MathF.Cos(a)*2,hy-MathF.Sin(a)*2,1.5f+.9f*MathF.Abs(MathF.Sin(a)),1.5f+.9f*MathF.Abs(MathF.Cos(a)),lace);
        Hand(hx,hy,a,strikes,false);
        c.Ball(lean+6.2f,y+11.4f,3.7f,3.3f,gown,0,(u,v)=>(int)MathF.Floor(u*3+30)%3==0?-1:0);
        c.Ball(lean-5.6f,y+11.6f,3.3f,3,gown,0,Far);
        // Hair: a bun, a tail with a ribbon or a small knot, and one bright band where the light falls.
        if(coat){c.Tube(hair,Far,lean-6,y+1,2.4f,lean-8-s*.2f,y+6,2,lean-8.4f-s*.4f-h,y+11,.9f);c.Line(lean-9,y+5,lean-6,y+5,Tones(gown,1));}
        else c.Ball(lean-3,y-7,3.6f,3.2f,hair,0,Fell);
        c.Ball(lean-1,y-1,6.4f,6.8f,hair,0,(u,v)=>(int)MathF.Floor(u*9+v*5+40)%4==0?-1:0);
        c.Ball(lean+1.6f,y+1.2f,4.6f,5.4f,empty?Velvet:skin,0,empty?Far:null);
        c.Tube(hair,lean-4.6f,y-2,2.2f,lean+.6f,y-4.8f,2.3f,lean+5.6f,y-2.4f,1.2f);
        c.Tube(hair,lean-4.6f,y-1,1.9f,lean-4.4f,y+(coat?2:4.5f),1);
        c.Line(lean-4,y-5,lean,y-6,Tones(hair,4));c.Line(lean+1,y-6,lean+3,y-5,Tones(hair,3));
        if(empty)return;
        c.Dot(lean+2,y+1,1,2,"2a1420");c.Dot(lean+5,y+1,1,2,"2a1420");c.Dot(lean+3,y+4,2,1,"b04a50");
        c.Dot(lean+1,y-1,2,1,Tones(hair,1));c.Dot(lean+5,y-1,1,1,Tones(hair,1));
        c.Dot(lean+1,y+3,1,1,"e88a78");c.Dot(lean+4,y+2,1,1,"d89a80");
        c.Dot(lean+.5f,y+(coat?12:12.4f),2,2,"b88a28");c.Dot(lean+.5f,y+(coat?12:12.4f),1,1,"ffe27a");
    }
    // Only the outline is left, and the outline has gaps.
    static void Unwritten(Clay c,Pose p,int who)
    {
        // It is there only while it strikes.
        bool solid=p.Hit>0;
        string ink=solid?"ffffff":p.Wind>0?"ffe9c0":"e4dcf0",faint=solid?"d8c8f0":p.Wind>0?"d0b49c":"b0a2c6";
        const int wide=92,high=92,foot=82;
        // The line follows the clothes of the person that it was.
        var model=new Clay(wide,high,foot){Scale=c.Scale};
        Dancer(model,p,who,true);
        if(solid)Dancer(c,p,who,true);
        var body=new Canvas(model.Bake());
        bool In(int x,int y)=>x>=0 && y>=0 && x<wide && y<high && body.GetPixel(x,y).A>0;
        void Put(int x,int y,string hue)=>c.Dot((x-wide/2)/c.Scale,(y-foot)/c.Scale,1,1,hue);
        // Inside, only a few seams are remembered.
        if(!solid)for(int y=1;y<high-1;y++)for(int x=1;x<wide-1;x++){
            if(!In(x,y) || !In(x-1,y) || !In(x+1,y) || !In(x,y-1) || !In(x,y+1) || body.GetPixel(x,y).Luminance>.075f)continue;
            if((x+y*2+p.Frame)%7<4)Put(x,y,p.Wind>0?"b09a94":"6e6290");
        }
        // Once round the edge, so that the gaps can walk along it.
        (int X,int Y) start=(-1,-1);
        for(int y=0;y<high && start.X<0;y++)for(int x=0;x<wide;x++)if(In(x,y)){start=(x,y);break;}
        if(start.X<0)return;
        int[] dx={1,1,0,-1,-1,-1,0,1},dy={0,1,1,1,0,-1,-1,-1};
        var at=start;
        int way=0;
        var line=new System.Collections.Generic.List<(int X,int Y)>();
        do{
            line.Add(at);
            int i=0;
            for(way=(way+5)%8;i<8 && !In(at.X+dx[way],at.Y+dy[way]);i++)way=(way+1)%8;
            if(i==8)break;
            at=(at.X+dx[way],at.Y+dy[way]);
        }while(at!=start && line.Count<900);
        for(int pass=0;pass<2;pass++)for(int i=0;i<line.Count;i++){
            if(!solid && (i+p.Frame*1.5f)%12>8)continue;
            var (x,y)=line[i];
            if(pass==1){Put(x,y,ink);continue;}
            if(solid)continue;
            Put(x,y+1,faint);if(c.Scale>.6f)Put(x+1,y,faint);
        }
        if(solid)for(int i=0;i<line.Count;i++){var (x,y)=line[i];if(!In(x+1,y) || !In(x,y+1))Put(x,y,faint);}
        // Pieces of it come away.
        for(int i=0;i<4;i++){
            float t=(p.Frame/8f+i*.25f)%1;
            c.Dot((p.Hit>0?7:0)-12+i*8+t*4,-46-t*14,2,1,i%2==0?ink:faint);
        }
    }
    /// <summary>The Horror while its long arm is out. <see cref="Room"/> draws that arm, from this mouth to the end of the blow.</summary>
    internal const int Reaches=1;
    /// <summary>Where the arm comes through the paper, from the foot of the Horror.</summary>
    internal static (float X,float Y) TornMouth(Pose p)=>(14+4*p.Hit,-14);
    // It is what is behind the wallpaper. You never see all of it.
    static void BehindTheWall(Clay c,Pose p)
    {
        const string paper="2c1238 4a2058 6e347a 964e9c c884c4",arm="6a5878 9c88a8 cbb8d4 ece0f0 ffffff";
        float swell=1+.12f*p.Wind-.06f*p.Hit+p.Lift*.025f,wide=25*swell,tall=48*swell,lean=4*p.Hit,push=p.Wind+p.Hit;
        float fx=1+lean,fy=-tall*.66f;
        // What is behind it pushes the cloth out: a brow, two cheeks, a jaw and one open hand.
        float palm=-15*swell+1.5f*p.Step,low=-18*swell-p.Lift*1.5f;
        (float X,float Y,float Rx,float Ry,float High)[] bumps={
            (fx,fy-7,15,4.6f,3.2f+push),(fx-11,fy+6,6.4f,5.4f,3.2f),(fx+11,fy+6,6,5.2f,3),(fx,fy+19,9,4.6f,2.6f+push),
            (palm,low,4.6f,4.4f,5),(palm-5.6f,low-7,1.5f,4.4f,4.2f),(palm-1.4f,low-9.5f,1.5f,5,4.6f),(palm+2.8f,low-8.6f,1.5f,4.8f,4.4f),(palm+6.8f,low-5,1.5f,3.8f,3.8f)};
        float High(float u,float v)
        {
            float a=u/(wide+4),b=(v+tall*.36f)/(tall*.70f),h=17*MathF.Sqrt(MathF.Max(0,1.02f-a*a-b*b));
            foreach(var (x,y,rx,ry,up) in bumps){float d=(u-x)*(u-x)/(rx*rx)+(v-y)*(v-y)/(ry*ry);if(d<4)h+=up*MathF.Exp(-d*1.3f);}
            // Tight folds run down from the bumps to the foot.
            if(v>-17)h+=(v+17)/17*1.3f*MathF.Sin(u*.62f+MathF.Sin(v*.2f)*.8f);
            return h;
        }
        // Each height is worked out once.
        const int across=80,down=80;
        var heights=new float[across*down];
        Array.Fill(heights,float.NaN);
        float At(float u,float v)
        {
            int i=Math.Clamp((int)u+across/2,0,across-1),j=Math.Clamp((int)v+down-8,0,down-1);
            ref float h=ref heights[j*across+i];
            return float.IsNaN(h)?h=High(i-across/2,j-down+8):h;
        }
        int Print(float u,float v,float way)
        {
            float gx=At(u-1,v)-At(u+1,v),gy=At(u,v-1)-At(u,v+1),l=MathF.Sqrt(gx*gx+gy*gy+3.4f);
            float light=-(gx*way*.52f+gy*.66f)/l+.99f/l;
            int tone=light>.80f?3:light>.46f?2:light>.10f?1:0;
            // The print on the paper stretches over whatever pushes from the other side.
            float a=(u-gx*1.5f)*.16f/swell,b=(v-gy*1.5f)*.12f/swell+(int)MathF.Floor(a+90)%2*.5f;
            float x=(a+90)%1-.5f,y=(b+90)%1-.5f,q=Math.Abs(x)*1.5f+Math.Abs(y);
            return tone+(q is >.30f and <.41f?1:q<.09f?1:0);
        }
        // A round shape that bulges where it presses hardest.
        var edge=new System.Collections.Generic.List<float>();
        for(int i=0;i<=16;i++){
            float a=MathF.PI*(1+i/16f),x=MathF.Cos(a),y=MathF.Max(0,-MathF.Sin(a));
            float bulge=1+.035f*MathF.Sin(a*5+1)+.03f*MathF.Sin(a*3-p.Frame*.2f)+(p.Wind>0?.02f*MathF.Sin(a*9):0);
            x=MathF.Sign(x)*MathF.Pow(MathF.Abs(x),.74f);y=MathF.Pow(y,.86f);
            edge.Add(x*(wide+3-2.5f*y)*bulge+lean*y);edge.Add(-tall*y*bulge-3);
        }
        // The foot is torn off in points.
        for(int i=8;i>=0;i--){edge.Add(-wide-2+(wide*2+4)*i/8f+(i%2==0?0:2));edge.Add(i%2==0?-4:.5f+(i*3%4)*.5f);}
        c.Plate(paper,0,Turned(Print),edge.ToArray());
        // Two of the points have curled up and show the pale back of the paper.
        foreach(var (x,w) in new[]{(-.62f,9f),(.88f,-7f)}){
            float u=x*wide,z=p.Step*.4f;
            c.Plate(paper,3,u,-1,u+w,-2.5f,u+w*.35f+z,-6.5f);c.Line(u+w*.15f,-2,u+w*.4f+z,-5,"c884c4");
        }
        // The face.
        for(int d=-1;d<=1;d+=2){
            c.Ball(fx+d*8,fy,5.4f,2.8f+p.Wind,"1a0a24 2c1238 3c1a4a 4a2058 6e347a",d*.12f);
            if(p.Wind>0)c.Dot(fx+d*8,fy-1,2,2,"ff6a4a");
            c.Line(fx+d*3,fy-4,fx+d*8,fy-6-p.Lift,"c884c4");c.Line(fx+d*8,fy-6-p.Lift,fx+d*13,fy-5-p.Lift*.5f,"964e9c");
        }
        c.Line(fx-1,fy+2,fx-2,fy+7,"964e9c");c.Line(fx-2,fy+8,fx+2,fy+8,"4a2058");
        float grin=3+2*p.Wind+4*p.Hit;
        for(int i=-12;i<=12;i++){float bend=fy+12-i*i*.045f;c.Dot(fx+i,bend,1,1+(int)(grin*(1-i*i/160f)*.8f),"1a0a24");c.Dot(fx+i,bend-1,1,1,"c884c4");}
        // The tear, with its edges curled back.
        float tx=13+lean,ty=-15;
        c.Plate("050308 050308 0a0612 100a1c 1a1028",2,tx-7,ty+4,tx-5,ty-7,tx+2,ty-10,tx+8,ty-5,tx+7,ty+5,tx,ty+9);
        c.Plate(paper,4,tx-5,ty-7,tx-11,ty-10,tx-7,ty);c.Plate(paper,3,tx+8,ty-5,tx+15,ty-9,tx+7,ty+3);c.Plate(paper,4,tx,ty+9,tx-5,ty+13,tx+5,ty+7);
        if(p.Rank==Reaches)return;
        // One pale arm feels its way out.
        float ex=tx+7-4*p.Wind+7*p.Hit,ey=ty-2-13*p.Wind,hx=tx+11-6*p.Wind+22*p.Hit,hy=ty+13-30*p.Wind-9*p.Hit+p.Step*1.5f;
        c.Tube(arm,(u,v)=>(u*9)%1<.16f?-1:0,tx,ty,2.8f,ex,ey,2.4f,hx,hy,2);
        c.Ball(ex,ey,2.9f,2.7f,arm);
        for(int i=-2;i<=2;i++){
            float a=(p.Hit>0?.2f:p.Wind>0?-1.2f:1.3f)+i*.36f+.08f*p.Lift*i;
            c.Tube(arm,hx,hy,1.2f,hx+MathF.Cos(a)*5,hy+MathF.Sin(a)*5,1,hx+MathF.Cos(a-.25f)*10,hy+MathF.Sin(a-.25f)*10,.7f);
        }
    }
}
