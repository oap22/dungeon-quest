using System;
using System.Threading.Tasks;

// Plants, stones, cliffs and water of the river lands.
internal sealed partial class RiverPaint
{
    int Leaf(bool fir)=>dawn?fir?0x3f6b45:0x5b8a45:relieved?fir?0x34604a:0x4b7a48:blight?fir?0x2f4f4a:0x41604a:fir?0x30584a:0x44704c;

    // One crown is built from many leaf masses that share an outline and a light side.
    void Oak(int x,int y,int h,int far,bool bough=false)
    {
        // Three greens, so neighbours differ: yellow, middle and blue.
        int hue=bough?1:((x*5+y*11)/7%3+3)%3,leaf=Leaf(false);
        leaf=hue==0?leaf+0x0c0600-0x000008:hue==2?leaf-0x090400+0x000005:leaf;
        int c=Shade(leaf,far+Next(9)-5),rx=h/2+2,ry=h*3/8,top=y-h*3/5;
        if(!bough)Trunk(x,y,h/2,Math.Max(5,h/10),far);
        var mass=new System.Collections.Generic.List<(int X,int Y,int R,int Kind)>();
        // Small masses break the rim, middle ones fill it and two large ones carry the light.
        int rim=9+h/14;
        double turn=Next(628)/100.0;
        for(int i=0;i<rim;i++){
            double a=turn+i*Math.Tau/rim+(Next(30)-15)/100.0;
            int r=h/12+2+Next(3);
            mass.Add((x+(int)(Math.Cos(a)*(rx-r)),top+(int)(Math.Sin(a)*(ry-r*3/4)),r,0));
        }
        for(int i=0,n=6+Math.Max(0,(h-80)/7);i<n;i++){
            double a=turn+.4+i*(n==6?Math.Tau/6:2.4),wide=n==6?.54:.34+.42*i/n;
            mass.Add((x+(int)(Math.Cos(a)*rx*wide),top+(int)(Math.Sin(a)*ry*wide),Math.Min(h/7,12+h/20)+Next(3),1));
        }
        mass.Add((x+rx*22/100,top+ry/8,h/6+1,2));mass.Add((x-rx*24/100,top-ry*30/100,h/6+2,2));
        // The crown darkens what stands behind it on the lower right.
        shade++;
        foreach(var (u,v,r,_) in mass)Shadow(u+6,v+4,r,r*4/5);
        foreach(var (u,v,r,_) in mass){Disc(u,v,r+1,r*4/5+1,Shade(c,-86));}
        foreach(var (u,v,r,_) in mass)Disc(u,v,r,r*4/5,Shade(c,-46));
        // Leaves push the rim out here and there, so the edge is not a row of balls.
        for(int i=0;i<rim*2;i++){
            var (u,v,r,_)=mass[i%rim];
            double a=Math.Atan2(v-top,u-x)+(Next(200)-100)/80.0;
            int s=u+(int)(Math.Cos(a)*(r-1)),t=v+(int)(Math.Sin(a)*(r*4/5-.5)),wide=3+Next(3);
            Rect(s-wide/2-1,t-2,wide+2,4,Shade(c,-86));Rect(s-wide/2,t-1,wide,2,Shade(c,Math.Cos(a)+Math.Sin(a)<-.2?6:-40));
        }
        // The lowest masses come first. Each one above throws its own dark edge.
        mass.Sort((p,q)=>p.Kind!=q.Kind?p.Kind-q.Kind:q.Y-p.Y);
        foreach(var (u,v,r,kind) in mass){
            // One light step on the upper left third, one shade step on the lower right third.
            double side=(x-u)/(double)rx+(top-v)*1.25/ry;
            int tone=side>.34?20:side<-.42?-33:side<-.08?-13:3,q=r*4/5;
            Disc(u+1,v+2,r,q,Shade(c,tone-27));
            Disc(u,v,r-1,q-1,Shade(c,tone));
            if(side>-.42)Disc(u-r/4,v-q/3,r*3/5,q/2,Shade(c,tone+(side>.34?15:10)));
            // Leaf clusters sit on the light and hang over the lower edge.
            for(int i=0;i<2+r/5;i++){
                double a=.5+Next(200)/100.0;
                int s=u+(int)(Math.Cos(a)*(r-1)),t=v+(int)(Math.Sin(a)*(q-1));
                Rect(s-2,t-1,4,2,Shade(c,tone));Rect(s-1,t+1,2,1,Shade(c,tone));
            }
            // Small leaf marks follow the curve: bright above, dark below.
            for(int i=0;i<1+r*q/22;i++){
                double a=Next(628)/100.0,far2=Math.Sqrt(Next(100)/100.0)*.86;
                int s=u+(int)(Math.Cos(a)*far2*r),t=v+(int)(Math.Sin(a)*far2*q),d=s<u?-1:1;
                bool up=Math.Sin(a)*far2<.12-.3*Math.Cos(a);
                int mark=Shade(c,tone+(up?side>.34?33:20:-20));
                Rect(s-1,t,3,1,mark);Rect(s+d*2,t+1,2,1,mark);
            }
        }
        foreach(var (u,v,r,kind) in mass)if(kind==0 && v<top+ry/2)Note(u-r-1,v-r*4/5-1,r*2+2,r+2,u,v,1);
        if(blight && x%3==0)for(int i=0;i<mass.Count;i+=3)Rect(mass[i].X,mass[i].Y,3,2,0x9a4f78);
        if(dawn && x%4==0)for(int i=0;i<mass.Count;i+=2)Rect(mass[i].X-3,mass[i].Y-2,2,2,0xf2d690);
    }
    void Shadow(int x,int y,int w,int h)
    {
        for(int i=-h;i<=h;i++){int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));for(int a=x-r;a<=x+r;a++)Dusk1(a,y+i);}
    }
    // Overlapping masses must not darken one pixel twice, so each tree marks what it has shaded.
    void Dusk1(int x,int y)
    {
        int a=x+left,b=y+top;
        if((uint)a>=(uint)width || (uint)b>=(uint)height || shaded[b*width+a]==shade)return;
        shaded[b*width+a]=shade;Dim(x,y,.46);
    }
    readonly int[] shaded=new int[width*height];
    int shade;
    void Trunk(int x,int y,int h,int w,int far)
    {
        int c=Shade(0x6a4a3a,far);
        for(int j=0;j<h;j++){
            int flare=j<7?(7-j)*(7-j)/9:0,half=w/2+flare;
            if(Edge(x,y-j)>-3)continue;
            Rect(x-half-1,y-j,2*half+2,1,Ink);
            Rect(x-half,y-j,half,1,Shade(c,20));Rect(x,y-j,half,1,Shade(c,-22));
            if(j%5<2)Rect(x-half/2,y-j,1,1,Shade(c,-30));
        }
    }
    void Fir(int x,int y,int h,int far)
    {
        int hue=((x*3+y*7)/5%3+3)%3,leaf=Leaf(true);
        leaf=hue==0?leaf+0x080600:hue==2?leaf-0x040300+0x000004:leaf;
        int c=Shade(leaf,far+Next(9)-5),tiers=Math.Max(3,3+h/24),skirt=h/7;
        shade++;
        for(int j=0;j<h*4/5;j++){int half=h*(h*4/5-j)/(h*5/2);for(int i=-half;i<=half;i++)Dusk1(x+i+6,y-skirt-j+4);}
        Trunk(x,y,h/4,Math.Max(4,h/16),far);
        // Lower skirts are wider and lie behind the ones above. The last one always ends in a tip.
        double step=(h-skirt)/(tiers+.9);
        for(int t=0;t<tiers;t++){
            int low=y-skirt-(int)(t*step),wide=Math.Max(4,(int)(h*.36*(tiers-t+.35)/(tiers+.35))),tall=t==tiers-1?low-(y-h):(int)(step*1.75);
            for(int j=0;j<tall;j++){
                int half=Math.Max(0,(int)(wide*Math.Pow((tall-j)/(double)tall,.86))),b=low-j,wave=(j*2+t*5)%7<3?1:0;
                half=Math.Max(0,half-wave*(half>5?1:0));
                Rect(x-half-1,b,2*half+3,1,Shade(c,-86));
                if(half<1){Rect(x,b,1,1,Shade(c,14));continue;}
                // Lit left third, middle, and a dark right side. The foot of a skirt lies in shade.
                int mid=x-half/4+(j*3+t)%3-1,dark=x+half*2/5+(j*5+t)%3-1;
                Rect(x-half,b,2*half+1,1,Shade(c,-4));
                Rect(x-half,b,Math.Max(1,mid-x+half),1,Shade(c,j<3?4:18));
                Rect(dark,b,Math.Max(0,x+half-dark+1),1,Shade(c,-36));
            }
            // The next skirt up shades the top of this one.
            // The hem bows towards the eye and ends in pointed twigs.
            int Hem(int i)=>low+(int)((1-i*i/(double)(wide*wide))*(2+wide/9.0))+((i+t*2)%4+4)%4 switch{0=>0,1=>2,2=>1,_=>-1}+((i+60)/4*5+t)%3;
            for(int i=-wide;i<=wide;i++){
                int tone=i<-wide/4?6:i<wide*2/5?-12:-42,b=Hem(i);
                Rect(x+i,low-1,1,Math.Max(0,b-low+2),Shade(c,((i+t*2)%4+4)%4==3?tone-22:tone));
                Rect(x+i,b,1,2,Shade(c,-86));
            }
            for(int i=0;i<2+wide/7;i++){
                int v=low-3-Next(Math.Max(1,tall/3)),u=x-wide*2/3+Next(Math.Max(1,wide));
                Rect(u,v,3,1,Shade(c,34));Rect(u+1,v+1,2,1,Shade(c,20));
            }
        }
    }
    void Bush(int x,int y,int r)
    {
        int c=Shade(Leaf(false),Next(13)-3);
        for(int i=-1;i<=1;i++)Disc(x+i*r*2/3,y-r/2-(i==0?2:0),r*3/4+1,r/2+2,Shade(c,-76));
        for(int i=-1;i<=1;i++){int a=x+i*r*2/3,b=y-r/2-(i==0?2:0);Disc(a,b,r*3/4,r/2+1,Shade(c,i*-10-20));Disc(a-1,b-1,r/2,r/3+1,Shade(c,5-i*9));}
        for(int i=0;i<5;i++)Rect(x-r+Next(r*2-2),y-r+Next(r-1),3,1,Shade(c,28));
        Rect(x-r,y,2*r,1,Shade(c,-84));
        Note(x-r-1,y-r-1,r*2+2,r-1,x,y-r/2,0);
        if(Next(3)==0)for(int i=0;i<4;i++)Rect(x-r+2+Next(2*r-4),y-r/2-Next(r/2+1),2,2,blight?0xa04c78:relieved?0xf0c872:0xb0524c);
    }
    void Stump(int x,int y)
    {
        Rect(x-7,y-8,15,9,Ink);Rect(x-6,y-8,7,8,0x7c5843);Rect(x+1,y-8,6,8,0x553a33);
        Disc(x,y-8,7,3,Ink);Disc(x,y-8,6,2,0xb98c5e);Disc(x,y-8,3,1,0x8c6345);Rect(x-9,y-1,3,2,0x553a33);Rect(x+7,y-1,4,2,0x453030);
    }
    void Mushrooms(int x,int y)
    {
        for(int i=0;i<3;i++){
            int a=x+i*6-6+Next(3),b=y-Next(4),h=4+Next(4);
            Rect(a,b-h,2,h,0xa8b8a0);Rect(a+1,b-h,1,h,0x6f8a80);
            Disc(a,b-h,4,2,0x1c4a4c);Disc(a,b-h-1,3,1,0x3f9c90);Rect(a-2,b-h-2,3,1,0xa6f2cf);
        }
        if(!raised)Wash(x,y-3,19,12,0x4becc5,.2);
        Note(x,y-5,1,1,x,y-5,2);
    }
    void Fallen(int x,int y,int w)
    {
        // A mossy log with a cut face on the left.
        Slant(x,y,w,7,10);
        for(int j=0;j<13;j++){int c=j<3?26:j<8?0:-34;Rect(x-1,y-13+j,w+2,1,Ink);Rect(x,y-13+j,w,1,Shade(0x66493a,c));}
        for(int i=0;i<w/6;i++){Rect(x+9+Next(w-16),y-11+Next(9),6,1,0x453129);}
        for(int i=0;i<w/8;i++){int a=x+8+Next(w-14);Disc(a,y-12,5,2,0x3f6245);Rect(a-3,y-14,5,1,0x7c9c5a);}
        Disc(x,y-7,4,6,Ink);Disc(x,y-7,3,5,0xb18858);Disc(x,y-7,1,3,0x86603f);
    }

    // South of the pass the mountain falls away into mist.
    void Chasm()
    {
        int far=dawn?0x9db4c4:0x3d4662;
        var face=Crags(4)[2];
        for(int i=0;i<face.Length;i++)face[i]=face[i] with{Lip=i*37%23-9};
        Parallel.For(0,width,x=>{
            int up=0,fall=52+(int)(18*Noise(x,3,39)+3*Lattice(x/5,8)),c;
            var crests=new int[3];
            int at=Array.FindIndex(face,b=>x<b.X+b.Wide),u=x-face[at].X;
            var block=face[at];
            bool shut=at>0 && face[at-1].Out>block.Out;
            for(int r=0;r<3;r++)crests[r]=386+r*42-(int)(26*Noise(x+r*300,r*50,64)+9*Noise(x,r*70,17));
            for(int y=300;y<height;y++){
                if(Edge(x,y)>-6+5*Noise(x,y,13)){up=0;continue;}
                up++;
                if(up<fall+block.Lip){
                    // Broken blocks, with the same light as the cliffs above the road.
                    int jag=(int)(Lattice(block.X,up/9)*2.4f),side=u<block.Left+jag+up*block.Lean/11?12:u<block.Wide-block.Right+jag?-8:-32;
                    if(u>=block.Wide-2)side=-60;else if(shut && u<6+up/12)side=-44;
                    if(!block.Plain && u>=block.Left && Lattice((u-block.Left)/11+block.X,up/13)>.62f)side+=8;
                    c=Shade(0x695e6c,(up<2?48:up<5?20:up<7?-34:side)-up/9*5);
                }else{
                    // Three ridges stand in flat bands of mist.
                    c=Shade(far,-34+(y-340)/22*3);
                    for(int r=0;r<3;r++){
                        if(y<crests[r])continue;
                        int deep=y-crests[r];
                        c=Shade(far,-26-r*15+(deep<2?24:deep<16?6:deep<30?14:26));
                    }
                }
                pixels[y*width+x]=c;
            }
        });
    }
    void River()
    {
        int deep=dawn?0x3d7590:0x2b4a62;
        Array.Clear(Shore);RiverStones.Clear();
        for(int y=426;y<height;y++)for(int x=0;x<width;x++){
            float bank=y-441-6*Noise(x,2,37)-3*Noise(x,9,9);
            if(bank>=2 && Shore[x]==0)Shore[x]=y;
            if(bank<-9)continue;
            int c;
            if(bank<0)c=Shade(0x5b4c42,bank<-7?26:bank<-4?4:-24);
            else if(bank<2)c=Shade(deep,-34);
            else if(bank<5)c=Noise(x,y,11)>-.1f?0xa9c8cc:Shade(deep,14);
            else{float wave=Noise(x*.35f,y*2.1f,9);c=Shade(deep,(wave>.45f?25:wave>.1f?8:wave<-.5f?-15:0)-(bank<14?12:0));}
            pixels[y*width+x]=c;solid[y*width+x]=false;
        }
        for(int i=0;i<34;i++){
            int x=Next(width),y=437+Next(9);
            if(x>330 && x<492)continue;
            if(i%3==0){RiverStones.Add((x,y+6));Stand(y,()=>Boulder(x,y+6,5+Next(6)));}
            else for(int j=0;j<6;j++){int a=x+Next(11)-5,h=9+Next(9);Rect(a,y+4-h,1,h,Shade(0x5f7a4a,Next(20)-12));if(j%3==0)Rect(a,y+3-h,2,5,0x7a5238);if(j==5)Note(x-7,y-15,17,13,a,y,0);}
        }
    }
    void Bridge()
    {
        // Shadow of the deck lies on the water to its right.
        Dusk(462,446,17,74,.5);Dusk(479,449,4,71,.25);
        for(int y=429;y<height;y+=8){
            int c=Shade(0x86604a,Next(15)-8);
            Rect(355,y,110,8,Shade(c,-60));Rect(356,y,108,7,c);Rect(356,y,108,1,Shade(c,28));Rect(356,y+6,108,1,Shade(c,-26));
            for(int i=0;i<4;i++)Rect(364+Next(84),y+2+Next(3),7+Next(9),1,Shade(c,-17));
            foreach(int x in new[]{367,451}){Rect(x,y+3,2,2,0x35313a);Rect(x,y+3,1,1,0xa9a4a0);}
        }
        Dusk(359,429,7,91,.4);
        foreach(int x in new[]{344,460}){
            Slant(x+2,522,10,90,9,.3);
            Beam(x+3,430,9,90,0x6d4a3a);
            for(int y=438;y<560;y+=37){Beam(x,y-22,15,34,0x7b5442);Rect(x-1,y-25,17,5,Ink);Rect(x,y-24,15,3,0xab7c56);Rect(x,y-24,15,1,0xdcae7c);}
            Lamp(x+7,412);
        }
        Wash(410,440,80,34,0xffb45a,.2);
    }
}
