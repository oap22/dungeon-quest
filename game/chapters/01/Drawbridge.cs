using Godot;
using System;

// The road east out of Willowbrook, the river and the drawbridge to the trade road.
public partial class Room
{
    const int Plate=800;
    // The river runs from north to south. Both banks are straight where the road meets them.
    static readonly float[] near=new float[640],far=Survey();
    static float[] Survey()
    {
        var far=new float[640];
        for(int y=0;y<640;y++){
            float free=Math.Clamp((Math.Abs(y-345)-50)/70f,0,1);
            float Shore(int seed)=>free*(44*(Noise(seed,y,74)-.5f)+14*(Noise(seed+4,y,23)-.5f))+5*(Noise(seed+8,y,7)-.5f);
            near[y]=Visit.BridgeWest+4+Shore(3);far[y]=Visit.BridgeEast-4+Shore(17);
        }
        return far;
    }
    // Depth of the river at a point. Negative values are dry land.
    static float RiverDepth(int x,int y)
    {
        y=Math.Clamp(y,0,639);
        return Math.Min(x-near[y],far[y]-x);
    }
    static int Fold(int value,int size){value=Mathf.PosMod(value,size*2);return value<size?value:size*2-1-value;}
    static readonly (float X,float Y)[] bend={(770,345),(850,345),(1040,345),(1090,344),(1180,341)};
    static float RoadGap(float x,float y)
    {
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
        var source=Canvas.Read(plate);
        int wide=g.Width-Plate;
        // Where each column looks in the water, the grass and the road of the plate.
        var wet=new int[wide];var turf=new int[wide];var trod=new int[wide];var shores=new float[wide];
        for(int i=0;i<wide;i++){
            int x=Plate+i;
            wet[i]=312+Fold(i,240);turf[i]=627+Fold(x-830,170);trod[i]=668+Fold(x-868,130);shores[i]=3*(Noise(x,3,9)-.5f);
        }
        uint foam=Canvas.Bits("a8cfc8"),shoal=Canvas.Bits("5c98a4"),soil=Canvas.Bits("4c3a35"),weed=Canvas.Bits("5f8a3b"),clay=Canvas.Bits("6e5238"),moss=Canvas.Bits("87a243");
        Spread(0,640,[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)] (y)=>{
            var row=g.Pixels.AsSpan(y*g.Width,g.Width);
            ReadOnlySpan<uint> Line(int at)=>source.Pixels.AsSpan(at*source.Width,source.Width);
            ReadOnlySpan<uint> old=Line(y),water=Line(592+Fold(y,40)),grass=Line(172+Fold(y-172,140)),earth=Line(328+Fold(y-328,24));
            bool ford=y is >=150 and <=163,path=y is >140 and <174;
            for(int x=Plate;x<g.Width;x++){
                int i=x-Plate;
                float depth=Math.Min(x-near[y],far[y]-x);
                uint p;
                if(depth>0 || ford && x<near[y]+3){
                    uint c=water[wet[i]];
                    p=depth is <=0 or >=2.2f?Canvas.Trip(c):Noise(x,y,5)>.35f?foam:shoal;
                    if(depth>=2.2f && depth<11 && x<960)p=Canvas.Bits(Canvas.Unpack(c).Darkened(.34f*(1-depth/11)));
                }else{
                    // The seam reaches less than 40 columns in.
                    int seam=i<40?i-(int)(Noise(x,y,8)*16):i;
                    p=Canvas.Trip(path && seam<24 && depth<-6 || seam<(y<140?12:18)?old[2*Plate-1-x]:grass[turf[i]]);
                }
                if(depth<=0){
                    // The pond ends in a point under the last of the painted bank.
                    if(y>620){
                        float shore=y-632-(x-Plate)*.2f-shores[i];
                        if(shore>-3)p=shore>0?Canvas.Trip(water[wet[i]]):shore>-1?soil:weed;
                    }
                    if(depth>-7 && !ford)p=depth>-3?soil:depth>-5?clay:Hash(x,y/2)%3==0?moss:weed;
                    // The road lies between rows 341 and 345 and is less than 30 wide on each side.
                    if(y is >=310 and <=376){
                        float gap=RoadGap(x,y);
                        if(gap<30 && gap-24-7*(Noise(x,y,15)-.5f)-(Hash(x/3,y/2)&1) is <0 and var road){
                            uint sand=earth[trod[i]];
                            p=Canvas.Trip(sand);
                            bool rim=road>-3;
                            // Old and new earth fade into each other across the edge of the plate.
                            if(rim || x<Plate+56){
                                var c=Canvas.Unpack(sand);
                                if(rim)c=c.Darkened(.16f);
                                if(x<Plate+56 && Canvas.Unpack(old[2*Plate-1-x]) is var worn && worn.R>worn.G*1.1f)c=worn.Lerp(c,(x-Plate)/56f);
                                p=Canvas.Bits(c);
                            }
                        }
                    }
                }
                row[x]=p;
            }
        });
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
        // A wood closes the far bank. Only the trade road goes through it.
        for(int y=30;y<636;y+=22)for(int k=0;k<4;k++){
            int x=1062+k*30+Hash(y,k)%17,b=y+Hash(k,y)%9;
            if(RiverDepth(x-20,b)>-12 || b is >282 and <412)continue;
            g.Contact(x+3,b,17,4,.4f);
            g.BlendRect(art["bush"],new(0,0,40,24),new(x-20,b-22));
        }
        return g;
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
        if(Room.leaf is {} done)return done;
        var leaf=new Canvas(LeafLong,LeafWide);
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
        return Room.leaf=leaf;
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
        // Shade on the water below.
        int reach=(int)(LeafLong*cos);
        uint shade=Canvas.Bits("0c1628");int near=Canvas.Weight(.3f+.28f*cos),last=Canvas.Weight((.3f+.28f*cos)*.6f);
        for(int x=6;x<reach-2;x++)for(int y=0;y<LeafWide+16;y++){
            int a=Visit.BridgeWest+x,b=Visit.BridgeTop+y;
            if(RiverDepth(a,Math.Clamp(b,0,639))>0)g.Tint(a-ox,b-oy,shade,y>LeafWide+11?last:near);
        }
        // The near side beam shows how thick the leaf is.
        float step=angle==0?1:.5f;
        for(float u=0;u<LeafLong;u+=step)for(int t=thick;t>=0;t--){
            var p=LeafPoint(u,LeafWide,angle);
            int i=(int)u;
            string tone=t==thick?"1c1620":i%30 is >13 and <19?"3a3542":t<2?"8a5e45":t<5?"60412f":"46302a";
            g.FillRect(p.X+(int)(t*sin)-ox,p.Y+(int)(t*Math.Max(cos,.25f))-oy,1,1,Canvas.Bits(tone));
        }
        float light=1-.2f*sin;
        // The turned colour of every byte, with the rounding of a colour in fractions.
        Span<uint> lit=stackalloc uint[256];
        for(int i=0;i<256;i++)lit[i]=Canvas.Bits(new Color(angle==0?i/255f:i/255f*light,0,0))&255;
        int wide=g.Width,high=g.Height;
        for(float u=0;u<LeafLong;u+=step){
            int px=(int)MathF.Round(Visit.BridgeWest+u*cos)-ox+g.OffsetX;
            if((uint)px>=(uint)wide)continue;
            for(int v=0;v<LeafWide;v++){
                int py=(int)MathF.Round(Visit.BridgeTop+v-u*sin*Lean)-oy+g.OffsetY;
                if((uint)py>=(uint)high)continue;
                uint c=deck.Pixels[v*LeafLong+(int)u];
                g.Pixels[py*wide+px]=lit[(int)(c&255)]|lit[(int)(c>>8&255)]<<8|lit[(int)(c>>16&255)]<<16|0xff000000;
            }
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
        for(int y=top-8;y<bottom+14;y++)for(int i=0;i<7;i++)g.Tint(west+4+i,y,Canvas.Bits("0c1628"),Canvas.Weight(.5f-i*.06f));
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
        for(int b=upper+2;b<lower+16;b++)frame.Tint(a+7+(b&1),b+6,Canvas.Bits("12142b"),Canvas.Weight(.35f));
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
            for(int j=0;j<4+i%4;j++)frame.Tint(x+j,y-cy,0xffffffff,Canvas.Weight(.15f));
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
