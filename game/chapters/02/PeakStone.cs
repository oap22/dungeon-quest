using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Cliffs and loose stones. Every stone has a lit top, a mid left face and a dark right face.
internal sealed partial class RiverPaint
{
    // One block of a cliff step. Out tells how far it stands in front of its neighbours.
    // Kind 1 is a buttress two steps high, 2 its flat top on the step above, 3 a recess.
    readonly record struct Crag(int X,int Wide,int Lip,int Out,int Tone,int Lean,int Left,int Right,int Slope,int Cut,bool Plain,int Kind=0)
    {
        // The front edge leans, and one corner has broken away.
        internal int Brow(int u)=>Lip+(2*u-Wide)*Slope/(2*Wide)+(Cut>0?Math.Max(0,u-Wide+Cut)*2/3:Math.Max(0,-Cut-u)*2/3)+(Kind is 1 or 2?u<Wide*27/100?6:u>Wide*3/4?3:0:0);
    }
    // The steps lie at fixed heights on the map, so a bend in the road cannot tear them apart.
    Crag[][] Crags(int steps,bool masses=true)
    {
        var random=new Random(seed*7+31);
        var all=new Crag[steps][];
        for(int k=0;k<steps;k++){
            var row=new List<Crag>();
            int last=1,off=7,level=height+34-k*49-random.Next(13);
            for(int x=-random.Next(50);x<width+40;){
                int wide=random.Next(4) switch{0=>20+random.Next(10),3=>58+random.Next(18),_=>32+random.Next(20)},mid=x+wide/2;
                int stand;do stand=random.Next(3);while(stand==last);
                last=stand;
                int next;do next=random.Next(23)-(random.Next(7)==0?9:0);while(Math.Abs(next-off)<5);
                off=next;
                // The whole hill rises and sinks a little. The blocks do the rest.
                int lip=level-off-(int)(17*Noise(mid,40,150)),cut=random.Next(3)==0?0:(6+random.Next(9))*(random.Next(3)==0?-1:1);
                row.Add(new(x,wide,lip,stand,random.Next(3)*5-5,random.Next(5)-2,wide*(16+random.Next(18))/100,wide*(20+random.Next(18))/100,random.Next(11)-5,Math.Abs(cut)>wide/3?0:cut,random.Next(3)==0));
                x+=wide;
            }
            all[k]=row.ToArray();
        }
        if(masses)Masses(all);
        return all;
    }
    // Few marks, all of them large: one fissure, a slab that has come away under it and a shelf on the dark side.
    int Buttress(Crag b,int u,int down,int tone)
    {
        int ridge=b.Wide*74/100-down/9*2+down/23%2*3,crack=b.Wide*43/100+down/7%3-down/13,slab=34+(u-b.Left)*2/5+u/6%2*2,shelf=52+(b.Wide-u)/7;
        if(tone>0 && down>slab+6)tone=2;
        if(tone==-9 && u>=ridge)tone=-32;else if(tone==-32 && u<ridge)tone=-9;
        if(u>=ridge && down>=shelf){
            int d=down-shelf;
            return d<1?-46:d<3?26:d<5?10:u<ridge+5?-9:-36;
        }
        if(down<62 && down>3){if(u==crack)return-58;if(u==crack+1)return 8;if(u==crack-1 && down<26)return-44;}
        if(u<crack && down>=slab)return down<slab+2?-54:down<slab+5?-30:tone-13;
        return u<crack && down>slab-2 && tone<13?8:tone;
    }
    // A few large forms give the wall a rhythm: a plain buttress and a dark recess beside it.
    void Masses(Crag[][] all)
    {
        var random=new Random(seed*5+17);
        for(int k=0;k+1<all.Length;k+=2){
            for(int x=(k/2%2)*150+random.Next(90)-70;x<width;x+=265+random.Next(90)){
                int wide=92+random.Next(38),recess=54+random.Next(36);
                var old=Array.Find(all[k+1],b=>x+wide/2<b.X+b.Wide);
                int lip=old.Lip+6+random.Next(9);
                var big=new Crag(x,wide,lip,2,4,1,20+random.Next(14),24+random.Next(12),random.Next(7)-3,random.Next(2)==0?14+random.Next(10):-14-random.Next(10),true,1);
                all[k]=Insert(all[k],big);all[k+1]=Insert(all[k+1],big with{Kind=2});
                for(int row=k;row<k+2;row++)for(int i=0;i<all[row].Length;i++){
                    var b=all[row][i];
                    if(b.Kind==0 && b.X>=x+wide-2 && b.X<x+wide+recess)all[row][i]=b with{Out=0,Tone=-17,Kind=3,Plain=true};
                }
            }
        }
    }
    static Crag[] Insert(Crag[] row,Crag one)
    {
        var list=new List<Crag>();
        int end=one.X+one.Wide;
        bool placed=false;
        foreach(var b in row){
            int last=b.X+b.Wide;
            void Part(int from,int to){
                int wide=to-from;
                if(wide<1)return;
                list.Add(b with{X=from,Wide=wide,Left=Math.Min(b.Left,wide/3),Right=Math.Min(b.Right,wide/3),Cut=Math.Abs(b.Cut)>wide/3?0:b.Cut});
            }
            Part(b.X,Math.Min(last,one.X));
            if(!placed && last>=one.X){list.Add(one);placed=true;}
            Part(Math.Max(b.X,end),last);
        }
        // A sliver joins its neighbour.
        for(int i=0;i+1<list.Count;i++)if(list[i].Kind==0 && list[i+1].Kind==0 && list[i].Wide<14){list[i+1]=list[i+1] with{X=list[i].X,Wide=list[i+1].Wide+list[i].Wide};list.RemoveAt(i--);}
        return list.ToArray();
    }
    void Cliffs(bool[] mask,string area)
    {
        bool inside(int x,int y)=>x>=0 && y>=0 && x<width && y<height && mask[y*width+x];
        int c=dawn?0x857a80:blight?0x62566a:0x6c6170,steps=height/49+3;
        var crags=Crags(steps);
        var top=new bool[pixels.Length];var front=new bool[pixels.Length];
        Parallel.For(0,width,x=>{
            var lip=new int[steps];var foot=new int[steps];var at=new int[steps];
            for(int k=0;k<steps;k++){
                int i=Array.FindIndex(crags[k],b=>x<b.X+b.Wide);
                var b=crags[k][i];
                int u=x-b.X,chip=u<2 || u>=b.Wide-2?2:0;
                // The front edge is broken in short straight pieces.
                at[k]=i;lip[k]=b.Brow(u)+chip+(int)(Lattice(x/7,k*9+3)*1.6f);
                foot[k]=k==0?height+99:lip[k-1]-9-(2-b.Out)*4+(int)(Lattice(x/5,k*9+5)*1.4f);
                if(foot[k]<lip[k]+16)foot[k]=lip[k]+16;
                // The top of a buttress takes the place of the step.
                if(b.Kind==2)foot[k]=lip[k]=lip[k-1];
            }
            int ground=-1;
            for(int y=height-1;y>=0;y--){
                if(!inside(x,y)){ground=-1;continue;}
                if(ground<0)ground=y==height-1?height+60:y;
                int k=0;while(k<steps-1 && y<foot[k+1])k++;
                bool rim=!inside(x,y-1),brow=!inside(x,Math.Max(0,y-7)) && y>8;
                // A step that would lie almost on the road belongs to the wall above it.
                bool ledge=y<lip[k] && ground-lip[k]>17;
                if(y<lip[k] && !ledge && k<steps-1)k++;
                var b=crags[k][at[k]];
                int u=x-b.X,down=Math.Max(0,y-lip[k]),deep=-Edge(b.X+b.Wide/2,Math.Clamp(b.Lip,0,height-1)) switch{<44=>0,<92=>11,_=>21};
                int tone;
                if(ledge || brow){
                    int far=foot[Math.Min(k+1,steps-1)];
                    tone=rim || y==lip[k]-1?47:y<far+3 && !brow?6:Lattice(x/6,y/3)>.55f?26:18;
                    // The wall above throws its shade on the step.
                    if(!brow && k<steps-1){var up=crags[k+1][at[k+1]];if(up.Out==0 && y<far+7 && x-up.X>up.Wide/3)tone=-6;}
                    top[y*width+x]=tone>10;
                }else{
                    int jag=(int)(Lattice(k*5+at[k],down/9)*2.4f),left=b.Left+jag+down*b.Lean/11,right=b.Wide-b.Right+jag+down*b.Lean/14;
                    tone=u<left?13:u<right?-9:-32;
                    front[y*width+x]=y-lip[k]>3 && Math.Min(ground,foot[k])-y>4;
                    if(b.Kind==1)tone=Buttress(b,u,down,tone);
                    // A few broad flakes, and faces that stay plain.
                    if(!b.Plain && u>=left && u<right && Lattice((u-left)/11+at[k]*7,down/13+k*5)>.62f)tone+=8;
                    var prev=at[k]>0?crags[k][at[k]-1]:b;
                    if(prev.Out>b.Out && u<5+(prev.Out-b.Out)*2+down/12)tone=-44;
                    if(u>=b.Wide-2)tone=-62;
                    else if(u==0 && prev.Out<=b.Out)tone=34;
                    if(y-lip[k]<2)tone-=16;
                    // Dark foot, against the step below or the road.
                    int stand=Math.Min(ground,foot[k])-y;
                    if(stand<3)tone=Math.Min(tone,0)-30;else if(stand<8)tone-=9;
                }
                int far2=b.Tone-deep;
                bool snow=tone>=18 && (ledge || brow) && area=="pass";
                pixels[y*width+x]=snow?Shade(0xbccada,(tone>40?30:tone>22?6:-4)-deep/2-(blight?22:0)):Shade(Cliff(area,x,y,c),tone+far2);
                solid[y*width+x]=true;
            }
        });
        // Short cracks and one or two old strata per block. The plain ones rest the eye.
        var random=new Random(seed*3+5);
        for(int k=0;k<steps;k++)foreach(var b in crags[k]){
            int tone=random.Next(3)-1;
            for(int i=0;i<(b.Plain?1:3);i++){
                int x=b.X+5+random.Next(Math.Max(1,b.Wide-14)),y=b.Lip+9+random.Next(16),length=7+random.Next(12);
                bool flat=i==2;
                for(int j=0;j<length;j++){
                    if(inside(x,y) && inside(x,y+3) && !top[y*width+x] && y<height-1){
                        int face=pixels[y*width+x];
                        Rect(x,y,1,1,Shade(face,-30));
                        if(flat?j%4!=3:j%3==0){int n=flat?y+1:y,m=flat?x:x+1;if(inside(m,n))Rect(m,n,1,1,Shade(face,13));}
                    }
                    if(flat){x++;if(j%5==4)y++;}else{y++;if(j%4==3)x+=tone;}
                }
            }
        }
        // The wind finds loose snow on some of the ledges.
        if(area=="pass")for(int k=1;k<steps;k++)foreach(var b in crags[k]){
            int x=b.X+b.Wide-6,y=b.Brow(b.Wide-6)+4;
            if((b.X+k)%2!=0 || !inside(x,y-12) || !inside(x,y))continue;
            for(int j=0;j<9;j++)if(top[(y-j)*width+x]){SnowLips.Add((x,y-j));break;}
        }
        // Whatever stands up here stands on a step.
        int Step(int x,int y,int half){
            for(int j=0;j<46 && y+j<height;j++)if(inside(x,y+j) && top[(y+j)*width+x] && inside(x-half,y+j) && inside(x+half,y+j))return y+j+4;
            return -1;
        }
        // Pines hold on in small groups.
        for(int i=0;i<34;i++){
            int x=20+Next(width-40),y=40+Next(height);
            if(area=="mines" && y<250 || !inside(x,y) || !inside(x,y-20) || !inside(x-14,y) || !inside(x+14,y) || Edge(x,y-46)>-18 || Noise(x,y,60)<-.1f)continue;
            for(int j=0;j<3;j++){
                int a=x+j*13-13,h=30+Next(26),b=Step(a,y+j%2*7-12,3);
                if(b>0 && Fits(a,b,h,h/3))Stand(b,()=>Fir(a,b,h,-8));
            }
        }
        // Ore, dead scrub and loose blocks sit on the ledges.
        for(int i=0;i<210;i++){
            int x=Next(width),y=Next(height);
            if(!inside(x,y) || !inside(x+9,y) || !inside(x-9,y-16) || !inside(x,y-18))continue;
            if(i%3==0){int r=4+Next(6),b=Step(x,y-8,r);if(b>0 && (r>5 || i%2==0))Stand(b,()=>Boulder(x,b,r));}
            else if(i%3==1 && relieved){
                // Green grows in small groups with bare stone between them.
                if(i%4!=1)continue;
                for(int j=0;j<2+i%8/4;j++){int a=x+j*13-13+Next(3),r=j==0?7:4+Next(3),b=Step(a,y-8,r);bool dry=j==1;if(b>0)Stand(b,()=>{if(dry)Scrub(a,b,r+3);else Bush(a,b,r);});}
            }
            else if(i%7==0){
                // The draws keep their number, so nothing else on the hill moves.
                int sum=0;for(int j=0;j<10;j++)sum+=Next(j%2==0?12:10);
                if(i%2==0)OreSeam(x,y,sum,(a,b)=>inside(a,b) && front[b*width+a]);
            }
        }
    }

    /// <summary>A dark crack in a front face with a few dull chips of ore in it.</summary>
    void OreSeam(int x,int y,int pick,Func<int,int,bool> face)
    {
        int length=11+pick%5,way=pick%2==0?1:-1;
        // Along the crack: three down, one to the side.
        (int X,int Y) At(int j)=>(way*((j+1)/3),j);
        for(int n=0;n<240;n++){
            int a=x+(n%2==0?1:-1)*(n%15)*3,b=y+n/15*4-28;
            bool fits=true;
            for(int j=-1;j<=length && fits;j++){var (u,v)=At(j);fits=face(a+u-2,b+v) && face(a+u+3,b+v);}
            if(!fits)continue;
            for(int j=0;j<length;j++){
                var (u,v)=At(j);
                int k=(b+v)*width+a+u,wide=j==0 || j==length-1?1:2;
                Rect(a+u+wide,b+v,1,1,Shade(pixels[k+wide],12));Rect(a+u,b+v,wide,1,Shade(pixels[k],-62));
            }
            int ore=Shade(blight?0xb16298:0xc88452,-42);
            for(int i=0;i<2+pick%2;i++){
                var (u,v)=At(2+i*(length-4)/(1+pick%2));
                Rect(a+u,b+v,2,2,ore);Rect(a+u+1,b+v+1,1,1,Shade(ore,-28));Rect(a+u,b+v,1,1,Shade(ore,44));
            }
            return;
        }
    }
    /// <summary>A broken stone with a flat top. The top is seen from above.</summary>
    void Stone(int x,int y,int half,int tall,int deep,int lean,int c)
    {
        // Contact and a short shade towards the lower right.
        for(int j=-1;j<=2;j++)Dusk(x-half+2+j,y+j,half*2+4-Math.Abs(j)*2,1,.5);
        int line=Shade(c,-84),ridge=half*(lean<0?-1:1)/4;
        for(int j=0;j<tall+deep;j++){
            bool crown=j>=tall;
            int bite=j==0?1:0,west=half-bite-(crown?(j-tall)*3/4+1:j*2/Math.Max(3,tall)),east=half-bite-(crown?(j-tall)/2+2:j/Math.Max(2,tall/2));
            int a=x+lean*j/(tall+deep),b=y-j;
            if(crown && j==tall+deep-1){west-=2;east-=2;}
            if(west+east<2)continue;
            Rect(a-west-1,b,west+east+3,1,line);
            if(crown){Rect(a-west,b,west+east+1,1,Shade(c,26));Rect(a-west,b,(west+east)/2-(j-tall),1,Shade(c,40));if(j==tall)Rect(a-west,b,west+east+1,1,Shade(c,50));continue;}
            int split=Math.Clamp(a+ridge+(j/3)%2,a-west+2,a+east-1);
            Rect(a-west,b,split-a+west,1,Shade(c,j<2?-14:6));
            Rect(split,b,a+east-split+1,1,Shade(c,j<2?-46:-30));
        }
        if(half>5)Rect(x-half+lean/2+3,y-tall-deep,Math.Max(1,half*2-6),1,line);
    }
    void Boulder(int x,int y,int r)
    {
        if(r<5){Chips(x,y,Shade(dawn?0x8a8080:0x756b78,Next(13)-7));return;}
        int c=Shade(dawn?0x8a8080:0x756b78,Next(17)-9),kind=((x*7+y*13)%5+5)%5,lean=Next(3)-1;
        // Two stones together need some size, or they look like a paw.
        if(kind==2 && r<8)kind=0;
        // Shrink rather than hang over the road.
        while(r>3 && (Edge(x-r-1,y)>1 || Edge(x+r+1,y)>1 || Edge(x,y-r)>1))r--;
        int tall=Math.Max(3,r*4/5),deep=Math.Max(2,r/2);
        switch(kind){
            case 0:Stone(x,y,r+2,Math.Max(3,r/2),deep+1,lean,c);break;
            case 1:Stone(x+r/3,y,Math.Max(3,r-2),tall+r/2,deep,-2,c);break;
            case 2:
                Stone(x+r*2/3,y-2,Math.Max(3,r*2/3),tall,deep,1,Shade(c,-7));
                Stone(x-r/3,y,Math.Max(3,r*2/3),Math.Max(3,r/2),deep,-1,c);
                break;
            default:Stone(x,y,r,tall,deep,lean*2,c);break;
        }
        if(r>5){
            // One crack from the edge down.
            int a=x-r/3+Next(3),b=y-(kind==0?r/2:tall)+1;
            for(int j=0;j<r/2+1 && b+j<y-1;j++){Rect(a,b+j,1,1,Shade(c,-52));if(j%2==1)a++;}
        }
        if(r>7 && Next(2)==0){int b=y-(kind==0?r/2:kind==1?tall+r/2:tall)-deep+1;Rect(x-r/2,b,r/2+2,2,Leaf(false));Rect(x-r/2,b,r/3,1,Shade(Leaf(false),32));}
        for(int i=0;i<(r<8?1:3);i++){int a=x-r-1+Next(r*2+6),b=y+1+Next(2);if(Edge(a,b)>3)continue;Rect(a,b,3,2,Shade(c,-60));Rect(a,b-1,2,2,Shade(c,8));}
    }
    /// <summary>The smallest stones: one low group with one outline.</summary>
    void Chips(int x,int y,int c)
    {
        int kind=((x*3+y)%3+3)%3,w=kind==1?11:9,line=Shade(c,-80),d=kind==2?-1:1;
        Dusk(x-w/2+1,y+1,w+3,2,.45);
        // Two pieces look out from behind a flat one.
        void Piece(int a,int b,int wide,int high,int tone){
            Rect(a-1,b-high,wide+2,high+1,line);Rect(a,b-high-1,wide,1,line);
            Rect(a,b-high,wide,high,Shade(c,tone));Rect(a,b-high,wide,Math.Max(1,high/2),Shade(c,tone+30));Rect(a+wide*2/3,b-high/2,wide-wide*2/3,high/2,Shade(c,tone-24));
        }
        Piece(x+d*(w/2-2)-1,y-1,4,kind==0?5:4,-6);
        if(kind!=1)Piece(x+d*(w/2-6)-1,y-2,3,4,-12);
        Piece(x-w/2-d,y,w-2,kind==1?3:4,2);
    }
    /// <summary>Dry grey green twigs in a crack.</summary>
    void Scrub(int x,int y,int h)
    {
        int c=blight?0x67605e:dawn?0x9a9a68:0x7f8060,line=Shade(c,-82);
        Dusk(x-3,y,11,2,.4);
        // A few stiff twigs fan out from a dark root, with air between them.
        for(int i=-3;i<=3;i++){
            int tall=h+2-Math.Abs(i)*3/2+(i&1)*2,reach=i*3;
            for(int j=0;j<tall;j++){
                int a=x+reach*j/tall,b=y-j;
                Rect(a+1,b,1,1,line);Rect(a,b,1,1,Shade(c,j<3?-50:i<1?18:-14));
                if(j==tall*2/3 && i!=0)Rect(a-Math.Sign(i),b-1,1,2,Shade(c,i<1?30:0));
            }
            Rect(x+reach-1,y-tall,2,1,Shade(c,i<1?44:14));
        }
        Rect(x-4,y-2,9,3,line);Rect(x-3,y-2,6,1,Shade(c,-34));
    }
    /// <summary>True when a whole tree keeps off the road.</summary>
    bool Fits(int x,int y,int h,int wide)=>Edge(x,y-h)<0 && Edge(x-wide,y-h/2)<0 && Edge(x+wide,y-h/2)<0 && Edge(x-wide*3/4,y-h*4/5)<0 && Edge(x+wide*3/4,y-h*4/5)<0 && Edge(x-wide,y-h/5)<0 && Edge(x+wide,y-h/5)<0;
}
