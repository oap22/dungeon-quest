using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Plants, stones, cliffs and water of the river lands.
internal sealed partial class RiverPaint
{
    int Leaf(bool fir)=>dawn?fir?0x3f6b45:0x5b8a45:relieved?fir?0x34604a:0x4b7a48:blight?fir?0x2f4f4a:0x41604a:fir?0x30584a:0x44704c;

    // One crown is built from many leaf masses that share an outline and a light side.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Oak(int x,int y,int h,int far)
    {
        int c=Shade(Leaf(false),far+Next(15)-7),n=7+h/7;
        int rx=h*4/9,ry=h*3/10,top=y-h*3/5;
        Trunk(x,y,h/2,Math.Max(5,h/10),far);
        var leaf=new (int X,int Y,int R)[n];
        int count=0;
        for(int i=0;i<n;i++){
            double a=i*2.4,r=Math.Sqrt((i+.5)/n);
            int u=x+(int)(Math.Cos(a)*rx*r),v=top+(int)(Math.Sin(a)*ry*r),size=h/8+3+Next(4);
            // Leave out masses that would hang over the road.
            if(Edge(u,v)<-size*.55f)leaf[count++]=(u,v,size);
        }
        Array.Sort(leaf,0,count,System.Collections.Generic.Comparer<(int X,int Y,int R)>.Create((p,q)=>p.Y.CompareTo(q.Y)));
        for(int i=0;i<count;i++){var (u,v,r)=leaf[i];Disc(u,v,r+1,r*4/5+1,Shade(c,-74));}
        for(int i=0;i<count;i++){var (u,v,r)=leaf[i];Disc(u+1,v+1,r-1,r*4/5-1,Shade(c,-30));}
        for(int i=0;i<count;i++){
            var (u,v,r)=leaf[i];
            // The upper left of the crown catches the sky.
            int lit=(x-u)*10/rx+(top-v)*12/ry;
            int tone=Shade(c,Math.Clamp(lit*2-2,-24,20));
            Disc(u-1,v-1,r-2,r*4/5-2,tone);
            Disc(u-r/4,v-r/3,r/2,r/3,Shade(tone,lit>-4?15:7));
            for(int j=0;j<4;j++)Rect(u-r/2+Next(r),v-r/2+Next(r/2+1),3,1,Shade(tone,lit>0?34:19));
            for(int j=0;j<3;j++)Rect(u-r/4+Next(r),v+Next(Math.Max(1,r/2)),3,1,Shade(tone,-26));
            // Notches turn the round mass into foliage.
            for(int j=0;j<5;j++){double a=Next(628)/100.0;Rect(u+(int)(Math.Cos(a)*r),v+(int)(Math.Sin(a)*r*.8),3,2,Shade(c,j<2?-8:-46));}
        }
        if(blight && x%3==0)for(int i=0;i<count;i+=3)Rect(leaf[i].X,leaf[i].Y,3,2,0x9a4f78);
        if(dawn && x%4==0)for(int i=0;i<count;i+=2)Rect(leaf[i].X-3,leaf[i].Y-2,2,2,0xf2d690);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Fir(int x,int y,int h,int far)
    {
        int c=Shade(Leaf(true),far+Next(13)-6),tiers=4+h/26;
        Trunk(x,y,h/4,Math.Max(4,h/16),far);
        for(int t=0;t<tiers;t++){
            // Lower skirts are wider and lie behind the ones above.
            int low=y-h/7-t*(h*6/7)/(tiers+1),wide=h*(tiers-t+1)/(tiers*3+1)-t/2,tall=h*2/(tiers+2);
            for(int j=0;j<tall;j++){
                int half=Math.Max(1,wide*(tall-j)/tall),b=low-j;
                if(Edge(x,b)>-half*.5f)continue;
                if(j<4)half-=(x+j*3+t)%3;
                Rect(x-half-1,b,2*half+3,1,Shade(c,-74));
                Rect(x-half,b,2*half+1,1,Shade(c,j<4?-34:-14));
                Rect(x-half+1,b,Math.Max(1,half*3/4),1,Shade(c,j<4?-10:j>tall*2/3?24:9));
            }
            for(int i=-wide+2;i<wide;i+=4){
                int drop=2+(i*5+t*3&3),a=x+i,b=low+1;
                if(Edge(a,b)>-3)continue;
                Rect(a,b,3,drop,Shade(c,i<0?-12:-40));Rect(a,b,1,drop,Shade(c,i<0?20:-24));
                int u=x+i*2/3,v=low-tall/3-(i*7&3);
                Rect(u,v,3,1,Shade(c,i<0?32:-34));
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Bush(int x,int y,int r)
    {
        int c=Shade(Leaf(false),Next(13)-3);
        for(int i=-1;i<=1;i++)Disc(x+i*r*2/3,y-r/2-(i==0?2:0),r*3/4+1,r/2+2,Shade(c,-76));
        for(int i=-1;i<=1;i++){int a=x+i*r*2/3,b=y-r/2-(i==0?2:0);Disc(a,b,r*3/4,r/2+1,Shade(c,i*-10-20));Disc(a-1,b-1,r/2,r/3+1,Shade(c,5-i*9));}
        for(int i=0;i<5;i++)Rect(x-r+Next(r*2-2),y-r+Next(r-1),3,1,Shade(c,28));
        Rect(x-r,y,2*r,1,Shade(c,-84));
        if(Next(3)==0)for(int i=0;i<4;i++)Rect(x-r+2+Next(2*r-4),y-r/2-Next(r/2+1),2,2,blight?0xa04c78:relieved?0xf0c872:0xb0524c);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Boulder(int x,int y,int r)
    {
        int c=Shade(dawn?0x8a8080:0x756b78,Next(17)-9),tall=r+Next(r/2+1),lean=Next(5)-2;
        for(int j=0;j<=tall;j++){
            double t=j/(double)tall;
            int half=(int)(r*Math.Sqrt(1-t*t*.82))-(j*3+x)%2,a=x+lean*j/tall,b=y-j;
            if(Edge(a,b)>-1)continue;
            Rect(a-half-1,b,2*half+3,1,Shade(c,-82));
            int split=a-half/4+(j*2+x)%3;
            Rect(a-half,b,split-a+half,1,Shade(c,j>tall*2/3?34:8));
            Rect(split,b,a+half-split+1,1,Shade(c,j>tall*2/3?17:-30));
        }
        Rect(x-r/2,y-tall/3,r/2,1,Shade(c,-20));
        if(r>7 && Next(2)==0){Rect(x-r/2,y-tall+1,r/2+2,2,Leaf(false));Rect(x-r/2,y-tall+1,r/3,1,Shade(Leaf(false),32));}
        Rect(x-r,y+1,2*r,1,Shade(c,-88));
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

    // How the noise runs up a face. It is the same for every column: the square of the lattice, and how far into it.
    const int climb=128,tiers=24;
    readonly struct Face(int cell,float up,float down)
    {
        internal readonly int Cell=cell;
        internal readonly float Up=up,Down=down;
    }
    static readonly Face[] faces=Faces();
    static Face[] Faces()
    {
        var all=new Face[tiers*climb];
        for(int i=0;i<all.Length;i++){
            float y=(i/climb*71+i%climb*.3f)/29;
            int b=(int)MathF.Floor(y);
            float v=y-b;
            v*=v*(3-2*v);
            all[i]=new(b,1-v,v);
        }
        return all;
    }
    // Each column climbs in steps. A face turned left is lit, a face turned right is not.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Cliff(int x,ReadOnlySpan<bool> stone,Span<int> tones,int c,bool red,bool high,ReadOnlySpan<int> shades,ReadOnlySpan<int> snows)
    {
        int rise=0,tier=0,tall=0,known=-1,ledge=0,lift=0,cell=int.MinValue,ninth=-1,speck=0;
        float rightTop=0,rightLow=0,leftTop=0,leftLow=0;
        Upright grain=new(this,x,9);
        for(int y=height+36;y>=0;y--){
            if(y<height && !stone[y]){rise=0;tier=0;continue;}
            if(rise==0){
                tall=(int)(46+20*Noise(x,tier*61+(y<260?0:900),70)+6*Noise(x,tier*37,17));
                if(y>=height)tall+=20;
                ninth=-1;
            }
            if(known!=tier){known=tier;ledge=12+(int)(6*Noise(x,tier*53,29));lift=(int)(5*Noise(x,tier*19,31));}
            if(y<height){
                int far=-Math.Min(26,tier*7),tone;
                bool rim=y>0 && !stone[y-1];
                if(rise>=tall-ledge && rise<tall || y>8 && !stone[y-7]){
                    tone=rim || rise==tall-1?52:grain.At(y)>.2f?27:20;
                }else{
                    ref readonly Face at=ref faces[tier*climb+rise];
                    if(at.Cell!=cell){
                        cell=at.Cell;
                        (rightTop,rightLow)=Across(x+3,cell);(leftTop,leftLow)=Across(x-3,cell);
                    }
                    float turn=rightTop*at.Up+rightLow*at.Down-(leftTop*at.Up+leftLow*at.Down);
                    int face=turn>.07f?-22:turn<-.07f?11:-5,strata=(rise+lift)%12;
                    tone=face-(rise<4?34:rise<9?16:0)+(rise>tall-ledge-3?-20:0)+(strata==0?-22:strata==1?9:0);
                    if(rise/9!=ninth){ninth=rise/9;speck=Lattice(x/3,tier*7+ninth)>.93f?16:0;}
                    tone+=speck;
                }
                tones[y]=tone>=20 && high?snows[Math.Max(0,118+(tone>40?30:tone>22?6:-12)+far-(blight?22:0))]:
                    red?Shade(Cliff(x,y,c),tone+far):shades[Math.Max(0,118+tone+far)];
            }
            if(++rise>=tall){rise=0;tier++;}
        }
    }
    // One row of the lattice at a column, mixed for noise of size 29.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    (float Top,float Low) Across(float x,int b)
    {
        float along=x/29;
        int a=(int)MathF.Floor(along);
        float u=along-a;
        u*=u*(3-2*u);
        return (Lattice(a,b)*(1-u)+Lattice(a+1,b)*u,Lattice(a,b+1)*(1-u)+Lattice(a+1,b+1)*u);
    }
    // One colour in every tone from black up.
    static int[] Shades(int c)
    {
        var all=new int[256];
        for(int i=0;i<all.Length;i++)all[i]=Shade(c,i-118);
        return all;
    }
    void Cliffs(bool[] mask,string area)
    {
        bool inside(int x,int y)=>x>=0 && y>=0 && x<width && y<height && mask[y*width+x];
        int c=dawn?0x857a80:blight?0x62566a:0x6c6170;
        bool red=area=="mines",high=area=="pass";
        const int strip=32;
        int[] shades=Shades(c),snows=Shades(0xbccada);
        Parallel.For(0,(width+strip-1)/strip,[MethodImpl(MethodImplOptions.AggressiveOptimization)](part)=>{
            // Down a column, each pixel is far from the next in memory. A strip is turned on its side first.
            int start=part*strip,many=Math.Min(strip,width-start);
            var stone=ArrayPool<bool>.Shared.Rent(many*height);
            var tones=ArrayPool<int>.Shared.Rent(many*height);
            for(int y=0;y<height;y++){var row=mask.AsSpan(y*width+start,many);for(int i=0;i<row.Length;i++)stone[i*height+y]=row[i];}
            for(int i=0;i<many;i++){
                var up=stone.AsSpan(i*height,height);
                if(up.IndexOf(true)>=0)Cliff(start+i,up,tones.AsSpan(i*height,height),c,red,high,shades,snows);
            }
            for(int y=0;y<height;y++)for(int i=0;i<many;i++){
                if(!stone[i*height+y])continue;
                int k=y*width+start+i;
                pixels[k]=tones[i*height+y];solid[k]=true;
            }
            ArrayPool<bool>.Shared.Return(stone);ArrayPool<int>.Shared.Return(tones);
        });
        // Pines hold on in small groups.
        for(int i=0;i<34;i++){
            int x=20+Next(width-40),y=40+Next(height);
            if(area=="mines" && y<250 || !inside(x,y) || !inside(x,y-20) || !inside(x-14,y) || !inside(x+14,y) || Edge(x,y-46)>-18 || Noise(x,y,60)<-.1f)continue;
            for(int j=0;j<3;j++){int a=x+j*13-13,b=y+j%2*7,h=30+Next(26);Stand(b,()=>Fir(a,b,h,-8));}
        }
        // Ore, dead scrub and loose blocks sit on the ledges.
        for(int i=0;i<210;i++){
            int x=Next(width),y=Next(height);
            if(!inside(x,y) || !inside(x+9,y) || !inside(x-9,y-16) || !inside(x,y-18))continue;
            if(i%3==0)Stand(y,()=>Boulder(x,y,4+Next(6)));
            else if(i%3==1 && relieved)Stand(y,()=>Bush(x,y,5+Next(3)));
            else if(i%7==0){int ore=blight?0xb16298:0xc88452;for(int j=0;j<5;j++){int a=x+Next(12)-6,b=y-Next(10);Rect(a,b,3,2,Shade(ore,-40));Rect(a,b,2,1,Shade(ore,28));}}
        }
    }
    // South of the pass the mountain falls away into mist.
    void Chasm()
    {
        int far=dawn?0x9db4c4:0x3d4662;
        Parallel.For(0,width,[MethodImpl(MethodImplOptions.AggressiveOptimization)](x)=>{
            int up=0,fall=52+(int)(18*Noise(x,3,39)+7*Noise(x,8,9)),c;
            Span<int> crests=stackalloc int[3];
            Upright shore=new(this,x,13),right=new(this,x+2,14),left=new(this,x-2,14);
            float seam=4*Noise(x,5,30);
            for(int r=0;r<3;r++)crests[r]=386+r*42-(int)(26*Noise(x+r*300,r*50,64)+9*Noise(x,r*70,17));
            for(int y=300;y<height;y++){
                if(edge[y*width+x]>-6+5*shore.At(y)){up=0;continue;}
                up++;
                if(up<fall){
                    float turn=right.At(up*.2f)-left.At(up*.2f);
                    c=Shade(0x695e6c,(up<2?48:up<5?20:0)+(turn>.05f?-26:turn<-.05f?10:-7)-up*2/3-((up+(int)seam)%13==0?15:0));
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
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void River()
    {
        int deep=dawn?0x3d7590:0x2b4a62;
        for(int y=426;y<height;y++)for(int x=0;x<width;x++){
            float bank=y-441-6*Noise(x,2,37)-3*Noise(x,9,9);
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
            if(i%3==0)Stand(y,()=>Boulder(x,y+6,5+Next(6)));
            else for(int j=0;j<6;j++){int a=x+Next(11)-5,h=9+Next(9);Rect(a,y+4-h,1,h,Shade(0x5f7a4a,Next(20)-12));if(j%3==0)Rect(a,y+3-h,2,5,0x7a5238);}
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
