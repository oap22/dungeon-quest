using Godot;
using System;

// The road east out of Willowbrook, the river and the drawbridge to the trade road.
public partial class Room
{
    const int Plate=800;
    // Depth of the river at a point. Negative values are dry land.
    static float RiverDepth(int x,int y)
    {
        float a=x-838-12*(Noise(3,y,41)-.5f)-5*(Noise(9,y,9)-.5f),b=238-y-10*(Noise(x,5,37)-.5f)-4*(Noise(x,8,9)-.5f);
        const float corner=58;
        if(a>corner || b>corner || a<-30 || b<-30)return Math.Min(a,b);
        float u=Math.Max(0,corner-a),v=Math.Max(0,corner-b);
        return corner-MathF.Sqrt(u*u+v*v);
    }
    static int Fold(int value,int size){value=Mathf.PosMod(value,size*2);return value<size?value:size*2-1-value;}
    static float RoadGap(float x,float y)
    {
        (float X,float Y)[] bend={(770,345),(840,344),(890,326),(916,300),(930,266),(930,232)};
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
        var g=new Canvas((int)Visit.GreenWidth,640);
        g.BlitRect(plate,new(0,0,Plate,640),Vector2I.Zero);
        var source=new Canvas(plate);
        for(int y=0;y<640;y++)for(int x=Plate;x<g.Width;x++){
            float depth=RiverDepth(x,y);
            int mirror=2*Plate-1-x,seam=x-Plate-(int)(Noise(x,y,8)*16);
            Color c;
            if(depth>0 || y is >=150 and <=163 && x<856){
                c=source.GetPixel(312+Fold(x-Plate,240),592+Fold(y,40));
                if(depth>0){
                    if(depth<2.2f)c=Canvas.Ink(Noise(x,y,5)>.35f?"a8cfc8":"5c98a4");
                    else if(depth<11 && x<880 && y<200)c=c.Darkened(.34f*(1-depth/11));
                }
            }else if(y is >140 and <174 && seam<24 && depth<-6 || seam<(y<140?12:18))c=source.GetPixel(mirror,y);
            else c=source.GetPixel(627+Fold(x-830,170),172+Fold(y-172,140));
            if(depth is <=0 and >-7){
                c=Canvas.Ink(depth>-3?"4c3a35":depth>-5?"6e5238":Hash(x,y/2)%3==0?"87a243":"5f8a3b");
            }
            float road=RoadGap(x,y)-24-7*(Noise(x,y,15)-.5f)-(Hash(x/3,y/2)&1);
            if(road<0 && depth<=0){
                c=source.GetPixel(668+Fold(x-868,130),328+Fold(y-328,24));
                if(road>-3)c=c.Darkened(.16f);
                // Old and new earth fade into each other across the edge of the plate.
                var old=source.GetPixel(mirror,y);
                if(x<Plate+56 && old.R>old.G*1.1f)c=old.Lerp(c,(x-Plate)/56f);
            }
            g.SetPixel(x,y,c);
        }
        // Banks, stones and flowers. The road and bridgehead stay clear.
        for(int i=0;i<230;i++){
            int x=Plate+Hash(i,61)%236,y=176+Hash(i,62)%452;
            float depth=RiverDepth(x,y),road=RoadGap(x,y);
            if(road<37 || depth>2)continue;
            if(depth>-9){if(i%3==0)Rock(g,x,y,4+i%4,3+i%2);else Reeds(g,x,y+2,Hash(i,3));}
            else if(i%6==0){
                for(int k=0;k<4;k++){int a=x+Hash(i,k)%13,b=y+Hash(k,i)%7;Dab(g,a,b+1,1,2,"3f6a38");Dab(g,a-1,b,3,1,i%4==0?"f0e6c4":"e6b64c");Dab(g,a,b-1,1,1,"fff2c0");}
            }else if(i%11==0)Rock(g,x,y,3+i%3,2);
            else if(i%5==0)Tuft(g,x,y,Hash(i,7));
        }
        for(int y=176;y<560;y+=26)foreach(int x in new[]{1008+Hash(y,1)%14,1027}){
            if(RiverDepth(x,y)>-14)continue;
            g.Contact(x+3,y,17,4,.4f);
            g.BlendRect(art["bush"],new(0,0,40,24),new(x-20,y-22));
        }
        return g;
    }
    static void Timber(Canvas g,int x,int y,int w,int h)
    {
        Dab(g,x-1,y-1,w+2,h+2,"2b2028");Dab(g,x,y,w,h,"6d4a3a");
        Dab(g,x,y,Math.Max(1,w/3),h,"96694a");Dab(g,x,y,w,1,"d0a070");Dab(g,x+w-2,y,2,h,"4c3230");
    }
    static void Boards(Canvas g,int left,int right,int top,int bottom)
    {
        for(int y=top;y<bottom;y+=8){
            int tone=Hash(y,71)%3;
            Dab(g,left,y,right-left,8,"3f2c2b");
            Dab(g,left,y,right-left,7,tone==0?"80593f":tone==1?"8a6248":"775240");
            Dab(g,left,y,right-left,1,"ad8059");Dab(g,left,y+6,right-left,1,"5e4133");
            for(int i=0;i<5;i++)Dab(g,left+6+Hash(y,i)%(right-left-20),y+2+Hash(i,y)%3,6+Hash(i,y)%9,1,"654633");
            foreach(int x in new[]{left+9,right-11}){Dab(g,x,y+3,2,2,"35313a");Dab(g,x,y+3,1,1,"a9a4a0");}
        }
    }
    static void Chain(Canvas g,int x,int y,int u,int v,int sag)
    {
        int steps=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
        for(int i=0;i<=steps;i++){
            float t=i/(float)steps;
            int a=(int)(x+(u-x)*t),b=(int)(y+(v-y)*t+4*sag*t*(1-t));
            Dab(g,a-1,b-1,3,3,"241d28");
            if(i%4<3)Dab(g,a,b,i%4==1?2:1,1,"b8b0ab");
        }
    }
    void Crossing(Canvas g,bool lowered)
    {
        const int left=882,right=978,hinge=234,end=98;
        void Rails(int top,int bottom)
        {
            foreach(int x in new[]{left-9,right+1}){
                for(int y=top;y<bottom;y++)for(int i=0;i<9;i++)g.Tint(x+9+i,y+5,Canvas.Ink("101a2c"),.3f-i*.03f);
                Timber(g,x,top,8,bottom-top);
                for(int y=bottom-6;y>top+18;y-=36){Timber(g,x-2,y-26,12,28);Dab(g,x-3,y-28,14,3,"d0a070");}
            }
        }
        // The far span stands on piles whatever the leaf does.
        for(int x=left-8;x<right+22;x++)for(int j=0;j<14;j++)g.Tint(x,end+j,Canvas.Ink("0c1628"),.6f-j*.04f);
        foreach(int x in new[]{left+4,(left+right)/2-5,right-14}){Timber(g,x,end,10,15);Dab(g,x-2,end+15,14,1,"a8cfc8");}
        Boards(g,left,right,0,end);
        Rails(0,end);
        // Stone landing.
        for(int y=hinge-6;y<hinge+14;y++)for(int x=left-26;x<right+26;x++){
            int row=(y-hinge+6)/7,block=(x+row%2*9)/18;
            bool joint=(y-hinge+6)%7==6 || (x+row%2*9)%18==0;
            Dab(g,x,y,1,1,joint?"3d3a44":(y-hinge+6)%7==0?"b9ae98":block%3==0?"7d777a":"8d877f");
        }
        if(lowered){
            for(int y=end;y<hinge;y++)for(int i=0;i<16;i++)g.Tint(right+i,y+6,Canvas.Ink("0c1628"),.5f-i*.03f);
            Boards(g,left,right,end-2,hinge);
            Dab(g,left,end-3,right-left,3,"4b4852");Dab(g,left,end-3,right-left,1,"a8a3a5");
            Rails(end,hinge-6);
        }else{
            // The raised leaf shows its framed underside. Water fills the gap beyond it.
            const int top=142;
            for(int x=left;x<right;x++)for(int y=top;y<hinge;y++){
                int board=(x-left)/8,seam=(x-left)%8;
                Dab(g,x,y,1,1,seam==7?"2f2027":seam==0?"85604a":board%3==0?"5f4236":"694a3b");
            }
            Dab(g,left-2,top-3,right-left+4,5,"2b2028");Dab(g,left-1,top-2,right-left+2,3,"b98a60");
            for(int k=0;k<2;k++)for(int i=0;i<=78;i++){
                int x=k==0?left+4+i*(right-left-12)/78:right-8-i*(right-left-12)/78;
                Dab(g,x-1,top+8+i,7,3,"2f2027");Dab(g,x,top+8+i,5,2,"96694a");
            }
            foreach(int y in new[]{top+6,hinge-14}){Timber(g,left+1,y,right-left-2,7);for(int x=left+8;x<right-4;x+=20)Dab(g,x,y+3,2,2,"b8b0ab");}
        }
        // Winch towers carry the chains on both sides of the road.
        foreach(int side in new[]{-1,1}){
            int x=side<0?left-26:right+14;
            g.CastBlock(x,hinge+12,12,8,60,.42f);
            for(int j=0;j<14;j++)Dab(g,x-4,hinge-1+j,20,1,j%7==6?"3d3a44":j<7?"9c948f":"79726f");
            Timber(g,x,hinge-84,12,84);
            for(int y=hinge-70;y<hinge-8;y+=24){Dab(g,x-1,y,14,3,"3a3542");Dab(g,x-1,y,14,1,"8f8a92");}
            Dab(g,x-4,hinge-90,20,6,"2b2028");Dab(g,x-3,hinge-89,18,3,"b98a60");
            int pulley=side<0?x+13:x-2;
            Disc(g,pulley,hinge-76,6,6,"2b2028");Disc(g,pulley,hinge-76,4,4,"8a8488");Disc(g,pulley,hinge-76,1,1,"2b2028");
            if(lowered)Chain(g,pulley,hinge-73,side<0?left-4:right+4,end+12,7);
            else Chain(g,pulley,hinge-80,side<0?left+3:right-4,144,0);
        }
        if(!lowered){
            // A bar and a red pennant close the empty landing.
            foreach(int x in new[]{left+4,right-10})Timber(g,x,hinge-9,6,24);
            Timber(g,left+2,hinge-5,right-left-4,5);
            for(int i=0;i<9;i++)Dab(g,(left+right)/2-9+i,hinge+i/2,19-i*2,1,i<2?"d8604a":"9c3a38");
        }
    }
    void EastWater()
    {
        // Slow glints run downstream, out of the way of the deck.
        for(int i=0;i<150;i++){
            int x=842+Hash(i,81)%196,y=(int)(Hash(i,82)%232+clock*9)%232;
            if(RiverDepth(x,y)<5 || x is >868 and <1000 && (y<100 || visit.Progress.FirstDream || y>138))continue;
            x+=(int)(3*MathF.Sin(clock*1.6f+i))-cx;
            for(int j=0;j<4+i%4;j++)frame.Tint(x+j,y-cy,Colors.White,.15f);
        }
        foreach(int x in new[]{862,998}){
            int a=x-cx,b=242-cy;
            Box(a-3,b-17,7,2,"2f2234");Box(a-2,b-15,5,7,"ffc25e");Box(a-1,b-14,3,4,"fff3b8");
            if(!visit.Progress.Blessed)frame.Glow(a,b-6,34,20,new("ffb45a"),.6f);
        }
    }
}
