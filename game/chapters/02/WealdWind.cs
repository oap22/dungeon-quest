using System;
using System.Collections.Generic;
using Godot;

// Wind in the leaves, smoke, moving water and small flames in the Weald.
internal sealed partial class RiverPaint
{
    /// <summary>A small piece of the painted land that may lean in the wind. Kind 0 is a fern or reed, 1 a crown edge, 2 a mushroom.</summary>
    internal readonly record struct Sprig(int X,int Y,int W,int H,int At,int Seen,int Kind);
    internal static readonly List<Sprig> Sprigs=new();
    /// <summary>Small lights of the last painted hall. Kind 0 is a lantern, 1 a candle.</summary>
    internal static readonly List<(int X,int Y,int Kind)> Lights=new();
    internal static readonly int[] Shore=new int[Visit.District.Width];
    internal static readonly List<(int West,int East,int Y)> RiverStones=new();
    static bool[] firm=new bool[1];
    /// <summary>True where water, not stone, shows at this place of the last painted land.</summary>
    internal static bool Open(int x,int y)=>!firm[y*Visit.District.Width+x];
    void Note(int x,int y,int w,int h,int a,int b,int kind)
    {
        // Halls have no wind. Only the land has an edge map.
        if(edge==null || a<0 || b<0 || a>=width || b>=height || h<1)return;
        int k=b*width+a;
        Sprigs.Add(new(x,y,w,h,k,pixels[k],kind));
    }
    // Whatever was painted over later does not move. The rest is thinned out.
    void Settle()
    {
        SettleMist();
        firm=solid;
        // The width of each stone at its water line.
        for(int i=0;i<RiverStones.Count;i++){
            var (x,_,y)=RiverStones[i];int west=x,east=x;
            while(west>2 && x-west<16 && (solid[(y-2)*width+west-1] || solid[(y-2)*width+west-2]))west--;
            while(east<width-3 && east-x<16 && (solid[(y-2)*width+east+1] || solid[(y-2)*width+east+2]))east++;
            RiverStones[i]=(west,east,y);
        }
        var kept=new List<Sprig>();
        foreach(var one in Sprigs){
            if(pixels[one.At]!=one.Seen)continue;
            int far=one.Kind==1?34:one.Kind==0?26:30;
            if(kept.Exists(o=>o.Kind==one.Kind && Math.Abs(o.X-one.X)<far && Math.Abs(o.Y-one.Y)<far*2/3))continue;
            kept.Add(one);
        }
        Sprigs.Clear();Sprigs.AddRange(kept);
    }
}

public partial class Room
{
    void WealdWind(string area)
    {
        // A gust crosses the view from left to right every six seconds.
        float gust=clock%6.2f/6.2f*(View.Width+520)-110;
        for(int i=0;i<RiverPaint.Sprigs.Count;i++){
            var one=RiverPaint.Sprigs[i];
            int x=one.X-cx,y=one.Y-cy;
            if(x+one.W<View.Left || x>View.Right || y+one.H<View.Top || y>View.Bottom)continue;
            if(one.Kind==2){
                // The teal light breathes slowly.
                float breath=.5f+.5f*MathF.Sin(clock*1.1f+one.X*.05f);
                frame.Glow(x,y,11,7,Canvas.Ink("4becc5"),.03f+.15f*breath);
                continue;
            }
            float behind=gust-(x-View.Left)-(one.Y*7%23);
            bool lean=behind is >0 and <78 || (clock*.31f+i*.173f)%1<.07f;
            if(lean)frame.BlitRect(landscape,new(one.X,one.Y,one.W,one.H),new(x+1,y));
        }
        if(area is "pass" or "ironhaven" or "mines")return;
        bool dawn=visit.Progress.Blessed;
        for(int i=0;i<4;i++){
            // A leaf falls, slides to one side and turns over.
            float fall=clock*(17+i*3)+i*131,sway=clock*1.7f+i*2;
            int x=View.Left+Mathf.PosMod(i*197-cx+(int)(clock*11+13*MathF.Sin(sway)),View.Width),y=View.Top+Mathf.PosMod((int)fall-cy,View.Height);
            bool flat=MathF.Cos(sway)>0;string ink=dawn?"f0c4d0":i%2==0?"8fa058":"8a5c40";
            Box(x,y,flat?3:1,flat?1:2,ink);if(flat)Box(x+1,y-1,1,1,dawn?"fff0f0":"b0b878");
        }
    }
    /// <summary>The puffs of the village green. These chimneys stand near the top of the view, so the wind lays their smoke flat.</summary>
    void ChimneySmoke(int x,int y)
    {
        for(int i=0;i<8;i++){
            float t=(clock*.11f+i/8f)%1;
            int r=3+(int)(t*7),a=x-cx+(int)(t*t*62+MathF.Sin(clock*.8f+i*2)*3*t),b=y-cy-(int)(30*MathF.Pow(t,.8f));
            for(int j=-r;j<=r;j++)for(int k=-r;k<=r;k++)
                if(k*k+j*j*2<=r*r)frame.Tint(a+k,b+j,Canvas.Ink(j<0 && k<1?"c4c1cb":"868398"),.8f*(1-t)*Math.Min(1,t*25));
        }
    }
    /// <summary>The river under the bridge of the trade road. It runs from left to right at the pace of the river at Riverside.</summary>
    void BridgeWater()
    {
        bool dawn=visit.Progress.Blessed;
        string pale=dawn?"6fa8c0":"486c86",dark=dawn?"336780":"223c52",foam=dawn?"e6f6f4":"c6dee0";
        int left=View.Left+cx,right=View.Right+cx;
        for(int i=0;i<62;i++){
            int row=454+i*37%66,length=6+i*5%9;
            if(row-cy>View.Bottom || row-cy<View.Top)continue;
            int x=left+Mathf.PosMod(i*137+(int)(clock*(13+i%3*3))-left,View.Width+20)-10;
            // Nothing is drawn across the deck or on the bank.
            if(x+length>342 && x<488 || (uint)x>=(uint)RiverPaint.Shore.Length || row<RiverPaint.Shore[x]+8)continue;
            Box(x-cx,row-cy,length,1,i%3==0?dark:pale);
            if(i%3!=0)Box(x+2-cx,row+1-cy,length-3,1,i%2==0?pale:dark);
        }
        int step=(int)(clock*1.6f);
        for(int x=Math.Max(0,left);x<Math.Min(RiverPaint.Shore.Length,right);x++){
            if(x is >340 and <480)continue;
            int y=RiverPaint.Shore[x]-cy;
            // Pale caps creep along the bank and lap one pixel up and down.
            int part=Mathf.PosMod(x-step*3,31);
            if(part<11)Box(x-cx,y+(step+x/31)%3-1,1,1,foam);
            else if(part is >16 and <24)Box(x-cx,y+4,1,1,pale);
        }
        // Three slow pictures a second. Foam near the thing, the pale water tone further out.
        int beat=(int)(clock*3)%3;
        void Wet(int x,int y,string ink){
            if((uint)x<(uint)Visit.District.Width && (uint)y<(uint)Visit.District.Height && RiverPaint.Open(x,y))Box(x-cx,y-cy,1,1,ink);
        }
        void Line(int x,int y,int long_,int lean){for(int k=0;k<long_;k++)Wet(x+k,y+k/5*lean,k<long_/3?foam:pale);}
        foreach(var (west,east,y) in RiverPaint.RiverStones){
            if(east-cx<View.Left-20 || west-cx>View.Right+20 || west<346 && east>338)continue;
            // The water parts on the left side of the stone and closes behind it.
            for(int k=0;k<4;k++)Wet(west-1-(k is 1 or 2?1:0),y-2+k,foam);
            Line(west+2+beat,y+1,east-west-4,0);
            Line(east+1,y-1,7+beat,-1);Line(east-1+beat,y+1,9,1);
        }
        foreach(int y in new[]{469,505}){
            // A curved cap on the upstream side of the post. Two lines run off along the beam.
            for(int k=-2;k<=2;k++)Wet(k is -2 or 2?342:341-(beat==1 && k==0?1:0),y+k,foam);
            Wet(342,y-1,pale);Wet(342,y,pale);Wet(342,y+1,pale);
            for(int k=0;k<6;k++){Wet(342,y-4-k-beat,k<2?foam:pale);Wet(342,y+4+k+beat,k<2?foam:pale);}
            // Behind the bridge the water closes again.
            Line(479,y-3,8+beat*2,-1);Line(481+beat,y+1,10,1);
        }
    }
    /// <summary>Lanterns and candles of the grove halls, and the water of the cloister.</summary>
    partial void SanctumLife()
    {
        for(int i=0;i<RiverPaint.Lights.Count;i++){
            var (x,y,kind)=RiverPaint.Lights[i];
            // Each flame has its own time. It rests more often than it jumps.
            int step=(int)(clock*7+i*2.7f),look=(step*7+step/3*5+i)%5;
            if(kind==0){
                Box(x-2,y-3,4,6,look==1?"ffe49a":"ffedac");
                Box(x-1,y-(look==2?3:2),2,look==2?5:4,"fffbe0");
                if(look==3)Box(x-3,y+2,1,1,"ffedac");
                frame.Glow(x,y+2,14,14,Canvas.Ink("ff922b"),.05f+(look==1?0:look==2?.1f:.05f));
                continue;
            }
            Box(x,y+1,1,2,"fff6c8");
            if(look==1)Box(x+1,y+1,1,1,"ffb45a");else if(look==2)Box(x,y-1,1,1,"ffb45a");else if(look==3)Box(x-1,y+1,1,1,"ffb45a");
            frame.Glow(x,y+1,11,9,Canvas.Ink("ffc26a"),look==1?.08f:look==2?.2f:.14f);
        }
        foreach(var f in visit.Fittings)if(f.Kind=="pool")PoolLife((int)f.Body.At.X,(int)(f.Body.At.Y+f.Body.Deep),(int)f.Body.Wide,(int)f.Body.Deep*2);
    }
    void PoolLife(int x,int y,int w,int h)
    {
        var random=new Random(x*31+y);
        // Few grouped lights slide to and fro on the surface.
        for(int i=0;i<4+w/40;i++){
            int a=x-w+11+random.Next(w*2-34),b=y-h+14+random.Next(h-20),drift=(int)MathF.Round(1.6f*MathF.Sin(clock*.7f+i*1.9f));
            Box(a+drift,b,8+i%3*3,1,"63aeb0");Box(a+3-drift,b+2,6+i%2*4,1,"468c98");if(i%2==0)Box(a+5+drift,b-1,4,1,"a6dcd4");
        }
        for(int i=0;i<w/20;i++){
            int a=x-w+12+random.Next(w*2-24),b=y-h+15+random.Next(h-19)+(MathF.Sin(clock*.9f+i*2.3f)>.3f?1:0);
            Oval(a+1,b+1,5,2,"15333c");Oval(a,b,4,1,"4f8a50");Box(a-3,b-1,5,1,"86b868");Box(a+2,b,2,1,"24525e");
            if(i%2==0){Box(a-1,b-3,3,2,"d890b0");Box(a,b-4,1,1,"fff0d8");}
        }
        // One drop falls every few seconds.
        float every=2.4f+x%5*.17f;int drop=(int)((clock+x)/every);float age=(clock+x)%every;
        var spot=new Random(drop*77+x);
        int u=x-w+18+spot.Next(w*2-36),v=y-h+18+spot.Next(Math.Max(1,h-24));
        if(age<.12f)Box(u,v-6+(int)(age*50),1,3,"d8f6f0");
        else if(age<1.3f){
            float r=(age-.12f)*11;
            for(int i=0;i<20;i++){float a=i*MathF.Tau/20;int p=u+(int)(r*MathF.Cos(a)),q=v+(int)(r*.42f*MathF.Sin(a));if(p>x-w+1 && p<x+w-2 && q>y-h+7 && q<y-1)Box(p,q,1,1,age<.7f?"a6dcd4":"4f97a0");}
        }
    }
}
