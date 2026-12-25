using Godot;
using System;

// The road east out of Willowbrook, the river and the drawbridge to the trade road.
public partial class Room
{
    const int Plate=800;
    // The river runs from north to south. Both banks are straight where the road meets them.
    static float[] near,far;
    static void Survey()
    {
        near=new float[640];far=new float[640];
        for(int y=0;y<640;y++){
            float free=Math.Clamp((Math.Abs(y-345)-50)/70f,0,1);
            float Shore(int seed)=>free*(44*(Noise(seed,y,74)-.5f)+14*(Noise(seed+4,y,23)-.5f))+5*(Noise(seed+8,y,7)-.5f);
            near[y]=Visit.BridgeWest+4+Shore(3);far[y]=Visit.BridgeEast-4+Shore(17);
        }
    }
    // Depth of the river at a point. Negative values are dry land.
    static float RiverDepth(int x,int y)
    {
        if(near==null)Survey();
        y=Math.Clamp(y,0,639);
        return Math.Min(x-near[y],far[y]-x);
    }
    static int Fold(int value,int size){value=Mathf.PosMod(value,size*2);return value<size?value:size*2-1-value;}
    static float RoadGap(float x,float y)
    {
        (float X,float Y)[] bend={(770,345),(850,345),(1040,345),(1090,344),(1180,341)};
        float best=1e9f;
        for(int i=1;i<bend.Length;i++){
            var (px,py)=bend[i-1];float u=bend[i].X-px,v=bend[i].Y-py;
            float t=Math.Clamp(((x-px)*u+(y-py)*v)/(u*u+v*v),0,1);
            best=Math.Min(best,MathF.Sqrt((x-px-u*t)*(x-px-u*t)+(y-py-v*t)*(y-py-v*t)));
        }
        return best;
    }
    // Grow the painted plate eastward from its own grass, earth and water.
    Canvas Meadow()
    {
        var plate=art["meadow"];
        var g=new Canvas(Visit.GreenWidth,640);
        g.BlitRect(plate,new(0,0,Plate,640),Vector2I.Zero);
        var source=new Canvas(plate);
        var edge=PlateEdge(source);
        for(int y=0;y<640;y++)for(int x=Plate;x<g.Width;x++){
            float depth=RiverDepth(x,y);
            int mirror=2*Plate-1-x,seam=y<174 && x<Plate+40?x-Plate-(int)(Noise(x,y,8)*16):99;
            // The stream runs in from the west. Only its own mouth has no shore line.
            bool mouth=y is >=149 and <=165 && x<near[y]+12;
            Color c;
            if(depth>0 || y is >=150 and <=163 && x<near[y]+3){
                c=source.GetPixel(312+Fold(x-Plate,240),592+Fold(y,40));
                if(depth>0 && !mouth){
                    if(depth<2.2f)c=Canvas.Ink(Noise(x,y,5)>.35f?"a8cfc8":"5c98a4");
                    else if(depth<11 && x<960)c=c.Darkened(.34f*(1-depth/11));
                }
            }else if(y is >140 and <174 && seam<24 && depth<-6 || y<140 && seam<12)c=source.GetPixel(mirror,y);
            else c=Turf(x,y,edge[y]);
            // The pond ends in a point under the last of the painted bank.
            float shore=y<620?-9:y-632-(x-Plate)*.2f-3*(Noise(x,3,9)-.5f);
            if(shore>-3 && depth<=0)c=shore>0?source.GetPixel(312+Fold(x-Plate,240),592+Fold(y,40)):Canvas.Ink(shore>-1?"4c3a35":"5f8a3b");
            if(depth is <=0 and >-7 && (y is <150 or >163 || !mouth)){
                c=Canvas.Ink(depth>-3?"4c3a35":depth>-5?"6e5238":Hash(x,y/2)%3==0?"87a243":"5f8a3b");
            }
            float road=y is <300 or >390?9:RoadGap(x,y)-24-7*(Noise(x,y,15)-.5f)-(Hash(x/3,y/2)&1);
            if(road<0 && depth<=0){
                c=source.GetPixel(668+Fold(x-868,130),328+Fold(y-328,24));
                if(road>-3)c=c.Darkened(.16f);
                // Old and new earth fade into each other across the edge of the plate.
                var old=source.GetPixel(mirror,y);
                if(x<Plate+56 && old.R>old.G*1.1f)c=old.Lerp(c,(x-Plate)/56f);
            }
            g.SetPixel(x,y,c);
        }
        // Tufts stand on a loose grid, so no two of them make a figure.
        for(int row=0;row<72;row++)for(int column=0;column<30;column++){
            int s=Hash(column+3,row*7+1),x=Plate-6+column*13+s%8+row%2*6,y=8+row*9+(s>>4)%6;
            if(s%5<2 || y is >136 and <178 || x<Plate+3 && y<178)continue;
            if(RiverDepth(x,y)>-20 || RiverDepth(x+11,y)>-9 && x<960 || RoadGap(x+5,y)<36 || y-626-(x-Plate)*.2f>-9)continue;
            Clump(g,x,y,s>>8);
        }
        // The meadow stays as thick as on the plate for a while, then thins out in slow patches.
        for(int i=0;i<150;i++){
            bool join=i<46;
            int x=join?Plate-6+Hash(i,91)%14:Plate+4+Hash(i,92)%84,y=join?184+i*10+Hash(i,93)%7:180+Hash(i,94)%448;
            if(!join && Noise(x,y,34)*1.25f<.3f+(x-Plate)/110f)continue;
            if(RiverDepth(x+11,y)>-9 || RoadGap(x+5,y)<37 || y-629-(x-Plate)*.2f>-9)continue;
            Clump(g,x,y,Hash(i,95));
        }
        Fringe(g,source);
        // Banks, stones and flowers. The road and both bridgeheads stay clear.
        for(int i=0;i<430;i++){
            int x=Plate+Hash(i,61)%356,y=176+Hash(i,62)%456;
            if(i%3==0){
                // Every third plant grows on a shore.
                y=20+Hash(i,62)%612;
                x=(int)(i%2==0?near[y]-Hash(i,63)%7:far[y]+Hash(i,63)%7);
                if(y is >144 and <172)continue;
            }
            float depth=RiverDepth(x,y),road=RoadGap(x,y);
            if(road<41 || depth>2)continue;
            if(depth>-9){if(i%2==0)Rock(g,x,y,4+i%4,3+i%2);else Reeds(g,x,y+2,Hash(i,3));}
            else if(i%6==1){
                for(int k=0;k<4;k++){int a=x+Hash(i,k)%13,b=y+Hash(k,i)%7;Dab(g,a,b+1,1,2,"3f6a38");Dab(g,a-1,b,3,1,i%4==0?"f0e6c4":"e6b64c");Dab(g,a,b-1,1,1,"fff2c0");}
            }else if(i%11==1)Rock(g,x,y,3+i%3,2);
            else if(i%5==1)Tuft(g,x,y,Hash(i,7));
        }
        // One group of its own faces the mouth of the stream.
        Reeds(g,(int)far[158]+4,159,Hash(5,3));Rock(g,(int)far[151]+1,152,4,3);
        FarMeadow(g);
        // A wood closes the far bank. Only the trade road goes through it.
        for(int y=30;y<636;y+=22)for(int k=0;k<4;k++){
            int x=1062+k*30+Hash(y,k)%17,b=y+Hash(k,y)%9;
            if(RiverDepth(x-20,b)>-12 || b is >282 and <412)continue;
            g.Contact(x+3,b,17,4,.4f);
            g.BlendRect(art["bush"],new(0,0,40,24),new(x-20,b-22));
        }
        return g;
    }
    // Grass between the far bank and the wood. It thickens towards the trees and leaves the road clear.
    static void FarMeadow(Canvas g)
    {
        const int wood=1052;
        // Some bushes at the edge of the wood stand in a flat pool of shade.
        for(int y=52;y<636;y+=66){
            int x=1045+Hash(y,0)%17,b=y+1+Hash(0,y)%9;
            if(b is >270 and <412)continue;
            for(int j=-3;j<=4;j++){
                int reach=14-Math.Abs(j)*2+Hash(j+9,y)%3;
                for(int i=-reach;i<=reach;i++)if(RiverDepth(x+i,b+j)<-8)g.SetPixel(x+i,b+j,turf[j is -3 or 4 || i<3-reach?1:0]);
            }
        }
        for(int i=0;i<22;i++){
            int s=Hash(i,131),y=8+i*28+s%9,width=wood-(int)far[y]-31;
            if(RoadGap(wood,y)<46)continue;
            // Two groups of three lean on the wood. The third one stands freer.
            int left=wood-22-(width<1?0:i%3==2?width*2/3+s%Math.Max(1,width/3):s%Math.Max(1,width/3));
            for(int k=0;k<2+(s>>4)%3;k++){
                int t=Hash(k+3,i+61),a=left+(k%2==0?t%4:11+t%5),b=y+k/2*7+(t>>5)%5;
                if(RiverDepth(a,b)<-9 && RoadGap(a+5,b)>38 && b<632)Clump(g,a,b,t>>8);
            }
        }
        foreach(var (x,y,petal) in new[]{(1032,86,"f0e6c4"),(1027,186,"b98bc0"),(1036,498,"f0e6c4")})
            for(int k=0;k<4;k++){
                int a=x+k*4-Hash(k,x)%3,b=y+(k*5+Hash(x,k)%3)%8;
                if(RiverDepth(a,b)>-9)continue;
                Dab(g,a,b+1,1,2,"3f6a38");Dab(g,a-1,b,3,1,petal);Dab(g,a,b-1,1,1,"fff2c0");
            }
    }
    // The growth on the pond's shore runs on past the plate and thins out in three groups.
    static void Fringe(Canvas g,Canvas source)
    {
        for(int x=Plate-1;x<Plate+58;x++){
            int far=x-Plate;
            float group=far<17?1:far<22?.3f:far<36?.8f:far<42?.2f:far<52?.55f:.15f;
            int tall=(int)((15+Hash(x/2,33)%5)*group);
            // The same slope, 44 columns further west, where the painter had more room.
            for(int j=-2;j<tall;j++){
                int y=632+(int)(far*.21f)-j;
                if(y>=640)continue;
                var c=source.GetPixel(x-46,y-10);
                bool blade=c.R>.66f && c.G>.66f || c.G<.4f && c.R<.26f && c.B<.26f || c.R>.5f && c.G<.48f || c.G>.62f && c.B<.33f;
                if(j<0 || blade || j<tall/2 && c.G>c.B*1.3f)g.SetPixel(x,y,c);
            }
        }
        foreach(var (x,seed) in new[]{(803,3),(812,14),(829,9),(846,21)})Reeds(g,x,630+(int)((x-Plate)*.21f),Hash(seed,33));
        Rock(g,821,634,4,3);Rock(g,838,638,3,2);
    }
    static readonly Color[] turf=Array.ConvertAll("54793f 5e8340 678b41 709241 789841 7f9e42 88a444".Split(),hex=>new Color(hex));
    // How bright the painted grass is along the last columns of the plate, from 0 to 1.
    static float[] PlateEdge(Canvas source)
    {
        var rows=new float[640];
        for(int y=0;y<640;y++){
            float sum=0;int count=0;
            for(int x=Plate-20;x<Plate;x++)for(int j=-3;j<=3;j++){
                var c=source.GetPixel(x,Math.Clamp(y+j,0,639));
                if(c.G<c.R*1.08f || c.G<c.B*1.5f || c.G<.4f || c.R>.6f)continue;
                sum+=(c.G-.47f)/.175f;count++;
            }
            rows[y]=count>20?Math.Clamp(sum/count,0,1):-1;
        }
        return rows;
    }
    // Flat tones in slow patches with short level strokes, as on the plate.
    static Color Turf(int x,int y,float edge)
    {
        float tone=.12f+.76f*(Noise(x+300,y*2+90,64)*.65f+Noise(x+40,y*2+11,27)*.35f);
        // Dark patches of the plate run on by up to 80 columns and end in ragged clumps.
        if(edge>=0 && x<Plate+94)tone=edge+(tone-edge)*Math.Clamp((x-Plate-46*Noise(x+9,y*2,22)-10*Noise(x,y*2,6))/38f,0,1);
        int s=Hash((x+y*5)/3,y)&15;
        return turf[Math.Clamp((int)(tone*7+(s<2?-.9f:s>13?.9f:(s&3)*.2f-.3f)),0,6)];
    }
    static readonly string[][] clumps={
        new[]{" m  l  m l ","d ml gl mgd"," dlmglmgld ","  ddddddd  "},
        new[]{"  l m   ","d mlgml "," dmlmgld","  dddd  "},
        new[]{"   m  l   m"," l mglm mld","gdmlmgldmd "," ddddddddd "},
        new[]{"m   l  m","dm glm gd"," dmlgmld ","  ddddd "},
        new[]{"  m  ","m lgl","dmlmd"," ddd "}};
    // A tuft in the very pixels of the painted meadow.
    static void Clump(Canvas g,int x,int y,int seed)
    {
        var rows=clumps[seed%clumps.Length];
        for(int j=0;j<rows.Length;j++)for(int i=0;i<rows[j].Length;i++){
            string ink=rows[j][i] switch{'d'=>"335638",'m'=>"93af48",'l'=>"babc55",'g'=>"709639",_=>""};
            if(ink!="")Dab(g,x+i,y+j-3,1,1,ink);
        }
    }
    static void Timber(Canvas g,int x,int y,int w,int h)
    {
        Dab(g,x-1,y-1,w+2,h+2,"2b2028");Dab(g,x,y,w,h,"6d4a3a");
        Dab(g,x,y,Math.Max(1,w/3),h,"96694a");Dab(g,x,y,w,1,"d0a070");Dab(g,x+w-2,y,2,h,"4c3230");
    }
    static void Chain(Canvas g,int x,int y,int u,int v,int sag)
    {
        int steps=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
        for(int pass=0;pass<2;pass++)for(int i=0;i<=steps;i++){
            float t=i/(float)steps;
            int a=(int)(x+(u-x)*t),b=(int)(y+(v-y)*t+4*sag*t*(1-t));
            if(pass==0)Dab(g,a-1,b-1,3,3,"241d28");
            else if(i%4<3)Dab(g,a,b,1,1,i%4==1?"d6cfc8":"968f94");
        }
    }
    const int LeafLong=136,LeafWide=Visit.BridgeBottom-Visit.BridgeTop;
    static Canvas leaf;
    // The walking surface, seen from above. Planks lie across the way over.
    static Canvas Leaf()
    {
        if(leaf!=null)return leaf;
        leaf=new Canvas(LeafLong,LeafWide);
        for(int x=0;x<LeafLong;x+=8){
            int tone=Hash(x,71)%3;
            Dab(leaf,x,0,8,LeafWide,"3f2c2b");
            Dab(leaf,x,0,7,LeafWide,tone==0?"93694a":tone==1?"9d7352":"886043");
            Dab(leaf,x,0,1,LeafWide,"c79668");Dab(leaf,x+6,0,1,LeafWide,"664735");
            for(int i=0;i<5;i++)Dab(leaf,x+2+Hash(i,x)%3,6+Hash(x,i)%(LeafWide-18),1,4+Hash(i,x+3)%8,"74513b");
            foreach(int y in new[]{8,LeafWide-10}){Dab(leaf,x+3,y,2,2,"35313a");Dab(leaf,x+3,y,1,1,"b5b0aa");}
        }
        // Side beams with iron straps keep carts on the deck.
        foreach(int y in new[]{0,LeafWide-6}){
            Dab(leaf,0,y,LeafLong,6,"2b2028");Dab(leaf,0,y+1,LeafLong,4,"7a5240");Dab(leaf,0,y+1,LeafLong,1,"dcab78");
            for(int x=14;x<LeafLong;x+=30){Dab(leaf,x,y,5,6,"3a3542");Dab(leaf,x,y,5,1,"a19ca4");}
        }
        Dab(leaf,LeafLong-4,0,4,LeafWide,"3a3542");Dab(leaf,LeafLong-4,0,1,LeafWide,"a8a3a5");
        return leaf;
    }
    const float Lean=.82f;
    // A point of the leaf on the ground picture: along the deck, then across it.
    static Vector2I LeafPoint(float along,float across,float angle)=>new(
        (int)MathF.Round(Visit.BridgeWest+along*MathF.Cos(angle)),
        (int)MathF.Round(Visit.BridgeTop+across-along*MathF.Sin(angle)*Lean));
    /// <summary>Paint the leaf at any angle, from flat over the water to upright.</summary>
    static void PaintLeaf(Canvas g,int ox,int oy,float angle)
    {
        var deck=Leaf();
        float cos=MathF.Cos(angle),sin=MathF.Sin(angle);
        const int thick=8;
        // Shade on the water below. A raised leaf throws it down and to the right, and the ripples break its rim.
        float reach=cos+.16f*sin,drop=.2f*sin,shear=.34f*sin;
        float scale=1/(reach-drop*shear),full=.3f+.28f*cos,rim=LeafLong+(angle==0?-2/reach:4/reach);
        var dark=Canvas.Ink("0c1628");
        if(near==null)Survey();
        for(int y=0;y<LeafWide+16+(int)(LeafLong*drop);y++){
            int b=Visit.BridgeTop+y,row=Math.Clamp(b,0,639);
            float shift=(angle==0?0:Hash(y/3,29)%7-3)-y*shear;
            int from=Math.Max(6,(int)near[row]+1-Visit.BridgeWest),to=Math.Min((int)MathF.Ceiling(rim/scale-shift),(int)MathF.Ceiling(far[row])-Visit.BridgeWest);
            for(int x=from;x<to;x++){
                float u=(x+shift)*scale,v=y-u*drop;
                if(v<0 || v>=LeafWide+16 || u>=rim)continue;
                float ink=v>LeafWide+11?full*.6f:full;
                // Two flat steps towards the tip, then a paler border.
                if(angle>0)ink*=u>=LeafLong || v<3?.36f:u>LeafLong*.72f?.62f:u>LeafLong*.42f?.8f:1;
                g.Tint(Visit.BridgeWest+x-ox,b-oy,dark,ink);
            }
        }
        // The near side beam shows how thick the leaf is. Every pixel of its outline finds its own place
        // along the beam and down its face, so no water shows through at any angle.
        float step=angle==0?1:.5f,face=Math.Max(cos,.25f),rise=sin*Lean,area=cos*face+sin*rise;
        var hinge=LeafPoint(0,LeafWide,angle);
        int wide=(int)MathF.Ceiling(LeafLong*cos+thick*sin)+1,high=(int)MathF.Ceiling(LeafLong*rise)+1;
        for(int y=-high;y<=thick+1;y++)for(int x=-1;x<=wide;x++){
            float along=(x*face-y*sin)/area,down=(x*rise+y*cos)/area;
            if(along<-.5f || along>=LeafLong || down<-.5f || down>=thick+.5f)continue;
            int i=Math.Max(0,(int)along),t=(int)MathF.Round(down);
            string tone=t==thick?"1c1620":i%30 is >13 and <19?t<2?"8a8590":"3a3542":t<2?"8a5e45":t<5?"60412f":"46302a";
            g.SetPixel(hinge.X+x-ox,hinge.Y+y-oy,Canvas.Ink(tone));
        }
        float light=1-.2f*sin;
        for(float u=0;u<LeafLong;u+=step)for(int v=0;v<LeafWide;v++){
            var p=LeafPoint(u,v,angle);
            var c=deck.GetPixel((int)u,v);
            g.SetPixel(p.X-ox,p.Y-oy,angle==0?c:new Color(c.R*light,c.G*light,c.B*light));
        }
        if(angle==0)return;
        // A pale rim keeps the standing leaf apart from the water.
        for(int v=0;v<LeafWide;v++){var p=LeafPoint(LeafLong,v,angle);Dab(g,p.X-ox,p.Y-oy,2,1,"c9c1b4");}
    }
    void Crossing(Canvas g,bool lowered)
    {
        const int west=Visit.BridgeWest,east=Visit.BridgeEast,top=Visit.BridgeTop,bottom=Visit.BridgeBottom;
        // Stone abutments meet the road on both banks.
        foreach(int from in new[]{west-16,east-4})for(int y=top-8;y<bottom+14;y++)for(int x=from;x<from+20;x++){
            // The road runs on between the stones, so no wall crosses the way.
            if(y>=top+1 && y<bottom-1){
                if(x>=west+4 && x<east)continue;
                var earth=g.GetPixel(from==west-16?west-26-x%9:east+24+x%9,y);
                g.SetPixel(x,y,Hash(x/3,y/2)%9==0?earth.Darkened(.12f):earth);
                continue;
            }
            int row=(y-top+8)/7,block=(x+row%2*5)/10;
            bool joint=(y-top+8)%7==6 || (x+row%2*5)%10==0,face=y>=bottom+6;
            Dab(g,x,y,1,1,joint?"3d3a44":face?"5d5860":(y-top+8)%7==0?"b9ae98":block%3==0?"7d777a":"8d877f");
        }
        for(int y=top-8;y<bottom+14;y++)for(int i=0;i<7;i++)g.Tint(west+4+i,y,Canvas.Ink("0c1628"),.5f-i*.06f);
        if(lowered)PaintLeaf(g,0,0,0);
        // Winch drum beside the north post.
        g.CastBlock(866,304,20,8,14,.4f);
        Timber(g,866,290,4,15);Timber(g,882,290,4,15);
        for(int j=0;j<9;j++)Dab(g,869,291+j,14,1,j%3==2?"3a3542":j<3?"b8b0ab":"7d777a");
        Dab(g,860,295,6,2,"96694a");Dab(g,860,290,2,7,"96694a");
    }
    // Moving parts and tall posts are drawn with the people, so the traveller can pass behind them.
    void BridgeBehind()
    {
        if(cx+View.Right<840)return;
        if(!visit.Progress.BridgeDown)PaintLeaf(frame,cx,cy,visit.BridgeAngle);
        GatePost(false);
    }
    void GatePost(bool south)
    {
        if(cx+View.Right<840)return;
        float angle=visit.BridgeAngle;
        int x=Visit.BridgeWest-9-cx,y=(south?Visit.BridgeBottom+9:Visit.BridgeTop-3)-cy;
        const int tall=54;
        frame.CastBlock(x-3,y,16,8,36,.42f);
        var end=LeafPoint(LeafLong*.56f,south?LeafWide-3:3,angle)-new Vector2I(cx,cy);
        void Hang()=>Chain(frame,x+12,y-tall+10,end.X,end.Y,angle==0?5:angle<1?3:0);
        if(!south)Hang();
        for(int j=0;j<12;j++)Dab(frame,x-4,y-11+j,19,1,j%6==5?"3d3a44":j<6?"9c948f":"79726f");
        Timber(frame,x,y-tall,11,tall-10);
        for(int b=y-tall+16;b<y-14;b+=18){Dab(frame,x-1,b,13,3,"3a3542");Dab(frame,x-1,b,13,1,"8f8a92");}
        Dab(frame,x-4,y-tall-5,19,6,"2b2028");Dab(frame,x-3,y-tall-4,17,3,"b98a60");
        Disc(frame,x+12,y-tall+8,5,5,"2b2028");Disc(frame,x+12,y-tall+8,3,3,"8a8488");
        if(south)Hang();
        // Lantern on the town side.
        Dab(frame,x-8,y-40,8,2,"2f2234");Dab(frame,x-9,y-38,6,8,"2f2234");Dab(frame,x-8,y-37,4,6,"ffc25e");Dab(frame,x-7,y-36,2,3,"fff3b8");
        if(!south || visit.Progress.BridgeDown || visit.Scene==Visit.Beat.Lowering && visit.Time>.35f)return;
        // A striped bar shuts the road while the leaf is up.
        int a=x-7,upper=Visit.BridgeTop-22-cy,lower=y-18;
        for(int b=upper;b<lower;b++){
            bool red=(b-upper)/9%2==0;
            Dab(frame,a-1,b,7,1,"2b2028");Dab(frame,a,b,5,1,red?"b5483c":"e6d6b0");Dab(frame,a,b,1,1,red?"e0705a":"fff3d0");
        }
        Dab(frame,a-1,upper-1,7,1,"2b2028");
        for(int b=upper+2;b<lower+16;b++)frame.Tint(a+7+(b&1),b+6,Canvas.Ink("12142b"),.35f);
    }
    // The far road leads on: a lantern and wheel ruts out of the frame.
    void FarBank()
    {
        if(cx+View.Right<1040)return;
        frame.Contact(1052-cx,388-cy,9,3,.45f);
        Timber(frame,1049-cx,350-cy,5,38);
        Dab(frame,1046-cx,342-cy,11,2,"2f2234");Dab(frame,1047-cx,344-cy,9,9,"2f2234");Dab(frame,1048-cx,345-cy,7,7,"ffc25e");Dab(frame,1050-cx,346-cy,3,4,"fff3b8");
    }
    void EastWater()
    {
        // Slow glints run downstream. The lowered deck hides the water below it.
        for(int i=0;i<230;i++){
            int y=(int)(Hash(i,82)%640+clock*(9+i%4))%640,x=896+Hash(i,81)%140;
            if(y-cy<View.Top || y-cy>=View.Bottom || RiverDepth(x,y)<6)continue;
            if(y is >=Visit.BridgeTop-2 and <Visit.BridgeBottom+12 && (visit.BridgeAngle<1 || x<940))continue;
            x+=(int)(3*MathF.Sin(clock*1.6f+i))-cx;
            for(int j=0;j<4+i%4;j++)frame.Tint(x+j,y-cy,Canvas.Ink("d5edf2"),.24f);
        }
        // The far edge of the leaf throws up spray when it lands.
        float since=visit.Time-2.6f;
        if(visit.Scene!=Visit.Beat.Lowering || since is <0 or >.6f)return;
        for(int i=0;i<34;i++){
            float t=since/.6f;
            int a=1024+Hash(i,5)%14+(int)((Hash(i,6)%21-10)*t),b=Visit.BridgeTop+Hash(i,7)%62-(int)(t*(1-t)*(26+Hash(i,8)%30));
            Box(a-cx,b-cy,2,2,i%3==0?"c9b48c":"cfecfc");
        }
    }
    // Pools of light, laid over the evening tone.
    void BridgeLight()
    {
        if(visit.Progress.Blessed || cx+View.Right<840)return;
        foreach(var (x,y) in new[]{(882,282),(882,348),(1052,352)}){
            frame.Glow(x-cx,y-cy,22,18,new("ffb45a"),.7f);frame.Glow(x-cx,y+34-cy,42,15,new("ffb45a"),.5f);
        }
    }
}
