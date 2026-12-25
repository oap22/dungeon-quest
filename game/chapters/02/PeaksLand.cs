using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using V=System.Numerics.Vector2;

// The Mountain Pass, Ironhaven and the Old Mines: snow that does not touch the rock, and a hill that turns into something else.
internal sealed partial class RiverPaint
{
    /// <summary>The colour of the cliffs. Close to the mine gate the stone goes red.</summary>
    int Cliff(string area,int x,int y,int c)
    {
        if(area!="mines")return c;
        double near=1-Math.Sqrt(Math.Pow((x-410)/300.0,2)+Math.Pow((y-30)/250.0,2))+.2*Noise(x,y,31);
        if(near<=.08)return c;
        return near>.52?0x7a3540:near>.38?0x70404a:near>.22?0x6e4a55:0x6d5561;
    }
    /// <summary>Snow on the ground beside the road. It lies flat, has a thickness, and keeps off the warm rock and the fires.</summary>
    void Snow(string area)
    {
        bool pass=area=="pass";
        float much=pass?.02f:.24f;
        var lies=new bool[pixels.Length];
        Parallel.For(0,height,y=>{for(int x=0;x<width;x++){
            int k=y*width+x;
            float d=edge[k];
            if(solid[k] || pass && y>=300 && d<-4+5*Noise(x,y,13) || Melted(pass,x,y))continue;
            // Wider than high, because the view looks down on it at a slant.
            float drift=Noise(x*.62f,y*1.55f,34)+.4f*Noise(x*.7f,y*1.6f,12)-(d>14?(d-14)*.1f:0);
            lies[k]=drift>much;
        }});
        Round(lies);
        // Snow goes on past the border of the map, so no edge shows there.
        bool Lies(int x,int y)=>lies[Math.Clamp(y,0,height-1)*width+Math.Clamp(x,0,width-1)];
        // Small spots melt and small holes close.
        for(int y=1;y<height-10;y++)for(int x=1;x<width-1;x++){
            int i=y*width+x;
            if(!lies[i] && lies[i-width] && !solid[i]){
                // Count the hole row by row. A real gap in a patch is larger than this.
                int wide=0;while(wide<16 && x+wide<width && !lies[i+wide])wide++;
                int deep=0;while(deep<9 && !lies[Math.Min(width-1,x+wide/2)+(y+deep)*width])deep++;
                if(wide<16 && deep<9 && lies[i-1])for(int j=0;j<wide;j++)if(!solid[i+j])lies[i+j]=true;
            }
        }
        // In the street the large patches end in broad curves.
        var broad=(bool[])lies.Clone();if(!pass)Round(broad,8,5);
        var seen=new bool[pixels.Length];var queue=new List<int>();
        // Large patches get a second tone and one line where the wind has laid the snow over.
        var large=new bool[pixels.Length];var folds=new List<int>();
        for(int i=0;i<lies.Length;i++){
            if(!lies[i] || seen[i])continue;
            queue.Clear();queue.Add(i);seen[i]=true;
            void Visit(int n){if(lies[n] && !seen[n]){seen[n]=true;queue.Add(n);}}
            for(int q=0;q<queue.Count;q++){
                int k=queue[q],x=k%width,y=k/width;
                if(x>0)Visit(k-1);if(x<width-1)Visit(k+1);if(y>0)Visit(k-width);if(y<height-1)Visit(k+width);
            }
            if(queue.Count<70){foreach(int n in queue)lies[n]=false;continue;}
            if(queue.Count<1500)continue;
            var seenNow=queue.ToArray();
            queue.RemoveAll(n=>!broad[n]);
            if(!pass)foreach(int n in seenNow)if(!broad[n])lies[n]=false;
            foreach(int n in queue)large[n]=true;
            Fold(queue,lies,folds);
        }
        // Paving stones part the upper border of a patch at their upright joints.
        int joint=Shade(0x6e626a,-42);
        if(!pass)for(int x=1;x<width-1;x++)for(int y=height-9;y>1;y--){
            int k=y*width+x;
            if(!lies[k] || lies[k-width] || solid[k-width])continue;
            // The stone may begin a little below the border.
            int skip=0;while(skip<6 && (pixels[k+skip*width]!=joint || pixels[k+(skip+2)*width]!=joint))skip++;
            if(skip>5 || pixels[k+skip*width+1]==joint && pixels[k+(skip+1)*width+1]==joint)continue;
            for(int j=0;j<Math.Clamp(skip+2+(int)(Lattice(x,y/9)+1),3,6) && lies[k+j*width];j++)lies[k+j*width]=false;
        }
        int dim=blight?-34:-18;
        // How far the patch goes on from here, down to the right or up to the left.
        int Reach(int x,int y,int way,int most){int n=0;while(n<most && Lies(x+n*way,y+n*way*2/3))n++;return n;}
        Parallel.For(0,height,y=>{for(int x=0;x<width;x++){
            int k=y*width+x;
            if(!lies[k]){
                // The patch stands a little above the ground: a thin line of night blue on the lower right.
                if(!solid[k] && (Lies(x,y-1) || Lies(x-1,y) || Lies(x-1,y-1)))Dim(x,y,.62);
                else if(!solid[k] && Lies(x-2,y-2))Dim(x,y,.3);
                continue;
            }
            bool low=!Lies(x,y+1) || !Lies(x,y+2) || !Lies(x+1,y) || !Lies(x+1,y+1),rim=!Lies(x,y-1) || !Lies(x-1,y);
            int body=0xcdd8e4;
            if(large[k] && !low && !rim){
                // The far side falls away from the light. The border goes in short steps along the edge of the patch.
                // Nothing beyond twice the way down can change the answer.
                int down=Reach(x,y,1,32);
                if(down<32 && down*2<Reach(x,y,-1,Math.Min(60,down*2+4))+Lattice(x/7,y/3)*3)body=0xb9c7d7;
            }else if(!large[k] && Noise(x*.5f+90,y*1.7f,13)>.5f && Lies(x,y-3) && Lies(x,y+4) && Lies(x+4,y) && Lies(x-4,y))body=0xb9c7d7;
            pixels[k]=Shade(low?0x8d9fb8:rim?0xeef4f8:body,dim);
        }});
        foreach(int k in folds)pixels[k]=Shade(0xeef4f8,dim);
    }
    // Notches fill up, then hooks and spikes thinner than ten pixels go. What touches a wall may stay thin.
    void Round(bool[] lies,int across=5,int deep=3)
    {
        var half=new int[deep+1];
        for(int v=0;v<=deep;v++)half[v]=(int)Math.Sqrt((across*across+2)*(1-v*v/(deep*deep+1.0)));
        // A row is a few long runs of marked pixels. The brush makes each run longer, so a large brush costs little.
        bool[] Grow(bool[] of)
        {
            var runs=new List<(int From,int To)>[height];
            Parallel.For(0,height,y=>{
                var row=of.AsSpan(y*width,width);
                var found=runs[y]=new();
                for(int x=0;x<width;){
                    int skip=row[x..].IndexOf(true);
                    if(skip<0)break;
                    int from=x+skip,length=row[from..].IndexOf(false);
                    x=length<0?width:from+length;
                    found.Add((from,x));
                }
            });
            var made=new bool[of.Length];
            Parallel.For(0,height,y=>{
                var row=made.AsSpan(y*width,width);
                for(int v=-deep;v<=deep;v++){
                    int near=half[Math.Abs(v)];
                    foreach(var (from,to) in runs[Math.Clamp(y+v,0,height-1)]){
                        int left=Math.Max(0,from-near);
                        row[left..Math.Min(width,to+near)].Fill(true);
                    }
                }
            });
            return made;
        }
        bool[] Shrink(bool[] of,bool walls)
        {
            var bare=new bool[of.Length];
            for(int k=0;k<of.Length;k++)bare[k]=!of[k] && !(walls && solid[k]);
            bare=Grow(bare);
            for(int k=0;k<of.Length;k++)bare[k]=!bare[k];
            return bare;
        }
        var full=Shrink(Grow(lies),false);
        for(int k=0;k<full.Length;k++)full[k]&=!solid[k];
        var whole=Grow(Shrink(full,true));
        for(int k=0;k<full.Length;k++)lies[k]=full[k] && whole[k];
    }
    // One thin line of drifted snow, 20 to 40 pixels long, that bends with the upper border of its patch.
    void Fold(List<int> patch,bool[] lies,List<int> folds)
    {
        // Over the widest row, a little left of its middle.
        var rows=new Dictionary<int,int>();
        foreach(int k in patch)rows[k/width]=rows.GetValueOrDefault(k/width)+1;
        int best=-1,wide=0;
        foreach(var (row,n) in rows)if(n>wide || n==wide && row<best){best=row;wide=n;}
        int first=width,last=0;
        foreach(int k in patch)if(k/width==best){first=Math.Min(first,k%width);last=Math.Max(last,k%width);}
        int long_=Math.Clamp(wide/3,20,40),from=first+(last-first)*2/5-long_/2,sag=0;
        for(int i=0;i<long_;i++){
            int x=from+i;
            if((uint)x>=(uint)width || !lies[best*width+x])continue;
            sag=(int)MathF.Round(3*MathF.Sin(MathF.PI*i/long_)+1.5f*i/long_);
            int y=best-sag-1;
            if(y>3 && y<height-4 && lies[y*width+x] && lies[(y-3)*width+x] && lies[(y+3)*width+x])folds.Add(y*width+x);
        }
    }
    // Rings of bare ground around the warm stone, the forge with its anvil and the pit of the smithy.
    bool Melted(bool pass,int x,int y)
    {
        float wave=4*Noise(x,y,9);
        if(pass)return V.Distance(new(x,y),new(612,214))<34+wave;
        // Along the inn, under the smithy wall and in the roofed bay it stays dry.
        if(x is >84 and <382 && y is >112 and <232 || x is >520 and <700 && y is >190 and <236 || x is >548 and <722 && y is >336 and <418)return true;
        float gx=Math.Max(0,Math.Abs(x-500)-22),gy=Math.Max(0,Math.Max(160-y,y-216));
        float px=Math.Max(0,Math.Max(222-x,x-364)),py=Math.Max(0,Math.Max(336-y,y-432));
        return MathF.Sqrt(gx*gx+gy*gy)<45+wave || MathF.Sqrt(px*px+py*py)<20+wave;
    }
    void PeaksMarks(string area)
    {
        if(area=="pass"){
            // Bare warm rock breaks through the snow beside the road.
            foreach(var (x,y,r) in new[]{(214,208,15),(236,205,11),(612,210,6),(598,206,5)}){Boulder(x,y,r);Wash(x,y-4,r+12,r+6,0xff7a4a,.2);}
            return;
        }
        if(area=="ironhaven"){
            // A house with a door, a step, a lit window and a clean square where its number was.
            const int x=333,y=181;
            Beam(x-3,y-37,24,38,0x453239);
            for(int j=0;j<3;j++)Beam(x+j*6,y-33,7,33,0x5f3f3c);
            Beam(x,y-24,18,4,0x3f3a46);Beam(x,y-9,18,4,0x3f3a46);Rect(x+14,y-16,2,2,Gold);
            Beam(x-5,y-1,28,5,0x736368);
            Rect(x-13,y-30,8,8,0x8f7d80);Rect(x-13,y-30,8,1,0xb5a2a2);Rect(x-12,y-23,2,1,0x3a3038);
            // The inn door shows what a number looks like here.
            Rect(196,146,9,9,Ink);Rect(197,147,7,7,0xd8cfae);Rect(200,148,1,5,0x4a2a2a);Rect(199,149,1,1,0x4a2a2a);
            return;
        }
        // The mine road: veins in the red rock, and a warm shine under the gate.
        for(int i=0;i<26;i++){
            int x=200+Next(420),y=16+Next(150);
            if(Edge(x,y)>-14 || !solid[y*width+x])continue;
            Vein(x,y,1.1+Next(9)*.12,18+Next(20),i%3==0?0x6b355c:0x94404a);
        }
        Wash(410,20,90,60,0xff5a4a,.2);
    }
}

static partial class Bestiary
{
    const string Marrow="3a2430 6e5358 a48c80 d2bfa4 f4e8cc";
    static partial void Bones()
    {
        // One rib of a pair. It stands beside the road, bends over it and almost meets the other one.
        Add("Rib",76,84,9,(c,p)=>{
            c.Ball(-13,-2,9,5,Marrow,0,Bands);
            c.Tube(Marrow,(u,v)=>((int)(u*7)%5==0?-1:0),-13,-2,6.2f,-22,-20,5.6f,-23,-38,5,-14,-54,4.4f,4,-64,3.5f,27,-67,1.7f);
        });
        // A tunnel mouth, held open by four small ribs. The wall is wet.
        Add("Red Tunnel",92,84,30,(c,p)=>{
            bool shut=p.Rank==1;
            float breath=shut?0:p.Breath*1.4f;
            c.Ball(0,-30,38,34,"2c1220 5a2430 7d3540 9c4a50 c4706c",0,(u,v)=>MathF.Sin(MathF.Atan2(v,u)*13)>.72f?-1:0);
            c.Plate("2c1220 5a2430 7d3540 9c4a50 c4706c",2,-38,-26,38,-26,36,0,-36,0);
            if(shut){
                // Healed: folds run together to one seam.
                for(int i=0;i<9;i++){float a=(i-4)*.33f;c.Tube("1c0c18 42192a 6b2c3a 8d404a b0605e",MathF.Sin(a)*30,-28-MathF.Cos(a)*24,3.4f,MathF.Sin(a)*5,-23-MathF.Cos(a)*6,1.4f);}
                c.Tube("120810 2a101c 42192a 5a2430 7d3540",0,-46,1.4f,-2,-24,2.2f,1,-3,1.2f);
                return;
            }
            c.Ball(0,-24,24+breath,25+breath,"0a0510 12081a 1a0c1e 2a1220 42192a");
            c.Plate("0a0510 12081a 1a0c1e 2a1220 42192a",1,-24-breath,-24,24+breath,-24,23+breath,0,-23-breath,0);
            foreach(int d in new[]{-1,1}){c.Tube(Marrow,d*25,-1,3.4f,d*27,-26,3,d*17,-46,2.4f,d*3,-52,1.4f);c.Tube(Marrow,d*17,-4,2.2f,d*18,-24,2,d*11,-38,1.6f,d*2,-42,1);}
        });
    }
}

public partial class Room
{
    void PeaksStands(string area,Action<int,Action> stand)
    {
        foreach(var one in Visit.Sights)if(one.Area==area && one.Art!="" && one.Stands(visit)){
            int x=(int)one.At.X,y=(int)one.At.Y;
            stand(y,()=>Person(one.Name,one.Art,x,y));
        }
        foreach(var thing in Visit.Oddments)if(thing.Area==area && !visit.Holds(thing.Name))
            stand((int)thing.At.Y,()=>Oddity(thing.Name,(int)thing.At.X-cx,(int)thing.At.Y-cy));
        FarStands(area,stand);
        if(area=="ironhaven"){stand(214,()=>LampHooks(748-cx,214-cy));stand(180,()=>ForgeFire(500-cx,175-cy));}
        if(area!="mines")return;
        for(int i=0;i<4;i++){
            int y=44+i*44;
            foreach(int side in new[]{-1,1})stand(y,()=>Pedestal("Rib",default,side<0?1:-1,410+side*42-cx,y-cy));
        }
        stand(205,()=>{
            int x=640-cx,y=205-cy;
            if(x<View.Left-60 || x>View.Right+60)return;
            bool shut=visit.TunnelClosed;
            Pedestal("Red Tunnel",new(shut?0:(int)(clock/visit.BeatSeconds*4)&7,shut?1:0),1,x,y);
            for(int j=0;j<(shut?14:22);j+=6){Box(x-9,y+4+j,18,3,"3a2b2c");Box(x-9,y+4+j,18,2,"6d4e3e");}
            foreach(int a in new[]{x-6,x+5}){Box(a,y,2,shut?16:24,"2f323d");Box(a,y,1,shut?16:24,"a4aab2");}
            if(shut)return;
            for(int i=0;i<3;i++){int a=x-8+i*8,b=y-34+i%2*3;Box(a,b-4,1,4,"241c22");Box(a-1,b,3,4,"ffce6a");}
            frame.Glow(x,y-22,34,26,Canvas.Ink("ff9a4a"),.22f+.22f*Beat());
        });
    }
    /// <summary>The open forge of Ironhaven. Its fire is as wide as three hearths.</summary>
    void ForgeFire(int x,int y)
    {
        if(x<View.Left-60 || x>View.Right+60)return;
        int step=(int)(clock*8);
        Box(x-22,y-24,44,24,"241019");
        for(int i=0;i<6;i++){
            int beat=(step*3+i*5)%4,high=9+i*7%5+(i is 2 or 3?5:0)+beat switch{0=>0,1=>3,2=>5,_=>1},lean=beat switch{0=>-2,1=>0,2=>2,_=>1},middle=x-18+i*7;
            for(int layer=0;layer<3;layer++){
                int h=high*(layer==0?100:layer==1?70:38)/100,wide=5-layer*3/2;
                for(int j=0;j<h;j++){float t=j/(float)h;int w=(int)MathF.Round(wide*(1-t*t)),a=Math.Clamp(middle+(int)(lean*t*t),x-21+w,x+21-w);if(w>0)Box(a-w,y-1-j,w*2,1,layer==0?"a8321e":layer==1?"ef6a2c":"ffc870");}
            }
        }
        for(int i=0;i<9;i++)Box(x-21+i*5,y-3-(i+step)%2,4,3,(i*3+step)%4==0?"ff9a4a":"5a1f1c");
        for(int i=0;i<4;i++){float t=(clock*.7f+i*.27f)%1;Box(x-15+i*9+(int)(3*MathF.Sin(clock*3+i*2)),y-14-(int)(t*20),1,t<.4f?2:1,t<.5f?"ffd27a":"d8693a");}
        frame.Glow(x,y+2,52,30,Canvas.Ink("ff6423"),.06f+.06f*(step*7%4)/3f);
    }
    /// <summary>Thirteen hooks. Twelve of them have a name.</summary>
    void LampHooks(int x,int y)
    {
        if(x<View.Left-60 || x>View.Right+60)return;
        frame.CastBlock(x-40,y,80,4,20);
        foreach(int a in new[]{x-42,x+39}){Box(a-1,y-42,5,43,"241c22");Box(a,y-41,3,41,"6d4e42");Box(a,y-41,1,41,"a07a60");}
        Box(x-44,y-42,90,7,"241c22");Box(x-43,y-41,88,5,"7a5748");Box(x-43,y-41,88,1,"b58c6c");
        Box(x-41,y-14,84,8,"241c22");Box(x-40,y-13,82,6,"5f463e");Box(x-40,y-13,82,1,"8f6d58");
        bool all=visit.MinesQuiet;
        float beat=Beat();
        for(int i=0;i<13;i++){
            int a=x-36+i*6;
            bool lit=all || i==12;
            Box(a,y-35,1,4,"c9b8a0");Box(a-2,y-31,5,8,"241c22");Box(a-1,y-30,3,6,lit?"ffb347":"4a4450");
            if(lit){Box(a,y-29,1,3,"fff2b8");frame.Glow(a,y-27,14,14,Canvas.Ink("ff9a3c"),.2f+.35f*beat);}
            if(i<12)Box(a-1,y-11,3,1,"d8c8a4");
        }
    }
    partial void FarStands(string area,Action<int,Action> stand);
    partial void FarOddity(string name,int x,int y);
    partial void CordAnswers();
    void Oddity(string name,int x,int y)
    {
        float beat=Beat();
        switch(name){
            default:FarOddity(name,x,y);break;
            case Visit.WarmStone:
                frame.Contact(x,y,7,3,.5f);
                Oval(x,y-3,7,5,"241820");Oval(x,y-4,6,4,"6e4a48");Oval(x-1,y-5,4,2,beat>.35f?"ff8a5a":"a0605a");Box(x-3,y-6,3,1,"ffd0a8");
                frame.Glow(x,y-4,26,18,Canvas.Ink("ff6a3c"),.12f+.45f*beat);
                break;
            case Visit.DarkGlass:
                frame.Contact(x,y,7,2,.5f);
                Box(x-6,y-13,13,13,"241c22");Box(x-5,y-12,11,11,"8f6a4c");Box(x-3,y-10,7,7,"0b0714");Box(x-2,y-9,2,3,"5a4a86");
                if(clock%3.1f<2.8f)Box(x+1,y-7,1,1,"ffffff");
                break;
            case Visit.StarIron:
                // It hangs in the air at the end of its rope.
                int up=y-30-(int)(3*beat),sway=(int)(2*MathF.Sin(clock*.8f));
                frame.Contact(x,y,8,3,.35f);
                Box(x-2,y-7,5,8,"241c22");Box(x-1,y-6,3,6,"7a5748");
                Stroke(x,y-5,x+sway,up+5,1,"c9ab7c");
                Oval(x+sway,up,8,7,"140e22");Oval(x+sway,up,7,6,"3f3a5c");Oval(x+sway-2,up-2,4,3,"7f7ab0");Box(x+sway-3,up-4,2,1,"e8e2ff");
                foreach(var (a,b) in new[]{(3,1),(-1,3),(4,-3)})Box(x+sway+a,up+b,1,1,(int)(clock*4+a)%5==0?"6f6a94":"ffffff");
                for(int i=0;i<4;i++){float t=(clock*.6f+i*.25f)%1;Box(x+sway-5+i*3,up-7-(int)(t*18),1,2,t<.6f?"b9b0f0":"5f5890");}
                break;
        }
    }
    /// <summary>What moves on the three roads: the beat in the ground, snow, and ash that falls up.</summary>
    void PeaksLife(string area)
    {
        if(area is not ("pass" or "ironhaven" or "mines"))return;
        HearBeat(area);
        float beat=Beat();
        if(area=="pass"){ChasmMist();SnowDust();RopeLoad();}
        if(area=="pass")foreach(var (x,y) in new[]{(226,206),(612,212)}){
            // Warm air stands over the bare rock.
            for(int i=0;i<7;i++){float t=(clock*.22f+i/7f)%1;int a=x-14+i*5-cx+(int)(3*MathF.Sin(clock+i)),b=y-10-(int)(t*30)-cy;frame.Tint(a,b,Canvas.Ink("e8eef6"),.35f*(1-t));frame.Tint(a+1,b,Canvas.Ink("e8eef6"),.35f*(1-t));frame.Tint(a,b-1,Canvas.Ink("e8eef6"),.25f*(1-t));}
            frame.Glow(x-cx,y-cy,34,18,Canvas.Ink("ff6a3c"),.22f*beat);
        }
        if(area=="mines"){
            frame.Glow(410-cx,24-cy,110,80,Canvas.Ink("ff4a3c"),.1f+.3f*beat);
            foreach(int x in new[]{334,486})frame.Glow(x-cx,119-cy,36,34,Canvas.Ink("ffb060"),.25f*beat);
        }
        if(area=="ironhaven"){
            foreach(var (x,y) in new[]{(500,172),(158,164),(239,166),(314,139)})frame.Glow(x-cx,y-cy,44,28,Canvas.Ink("ff9a3c"),.26f*beat);
        }
        int flakes=area=="pass"?0:area=="mines"?90:36;
        for(int i=0;i<flakes;i++){
            // Ash rises out of the ground and goes up.
            float t=(clock*(.05f+i%5*.012f)+i*.618f)%1;
            int x=View.Left+Mathf.PosMod(i*97-cx+(int)(9*MathF.Sin(clock*.7f+i)),View.Width),y=View.Top+Mathf.PosMod((int)(i*53-t*View.Height*2)-cy,View.Height);
            frame.Tint(x,y,Canvas.Ink(i%6==0?"ff9a5a":"b9aeb4"),i%6==0?.8f:.55f);
            if(i%3==0)frame.Tint(x+1,y,Canvas.Ink("b9aeb4"),.4f);
        }
    }
    /// <summary>The warm stone in the pack. Its light beats faster near something hidden.</summary>
    float stoneTime;
    void StoneAnswers(float dt)
    {
        CordAnswers();
        float pull=visit.StonePull;
        stoneTime+=dt/(visit.BeatSeconds*(1-.72f*pull));
        if(pull<=0 || visit.Hero.Fight is {Cleared:false})return;
        bool hall=visit.Chamber!=null;
        int x=(int)visit.Feet.X-(hall?0:cx),y=(int)visit.Feet.Y-(hall?0:cy)-16;
        float t=stoneTime%1,hit=MathF.Exp(-t*5);
        frame.Glow(x+5,y,10+(int)(22*pull),9+(int)(16*pull),Canvas.Ink("ff6a3c"),(.25f+.5f*pull)*hit);
        if(t<.45f){int r=6+(int)(t*46*(.4f+pull));for(int i=0;i<24;i++){float a=i*MathF.Tau/24;Box(x+5+(int)(r*MathF.Cos(a)),y+(int)(r*.6f*MathF.Sin(a)),1,1,"ff9a6a");}}
    }
}
