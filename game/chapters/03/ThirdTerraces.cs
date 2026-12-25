using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// High ground. Every step is a block with a top, a front, a lit left side and a right side in shade.
internal sealed partial class ThirdLandscape
{
    // Walls of islands and quays. Water never lies on them.
    readonly bool[] solid=new bool[W*H],cliff=new bool[W*H];
    // Close clefts that are narrower than a boat, so that no water stands in the grass.
    void Heal(int step)
    {
        const int w=W/4,h=H/4,r=3;
        var high=new bool[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)high[y*w+x]=level[(y*4+2)*W+x*4+2]>=step;
        var closed=Spread(Spread(high,w,r,true),w,r,false);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++)
            if(level[i]<step && closed[Math.Min(y/4,h-1)*w+x/4] && Math.Min(edge[i],Edge(x,y+Drop+9))>=20)level[i]=(byte)step;
    }
    // Fill the bays of a hill that are smaller than its wall is high. A wall in such a bay would stand alone.
    void Pockets(int step)
    {
        int deepest=Drop*2+12;
        var open=new List<(int From,int To,int Chain)>();
        var gaps=new List<(int X,int From,int To,int Chain)>();
        var width=new List<int>();var depth=new List<int>();
        for(int x=0;x<W;x++){
            var here=new List<(int From,int To,int Chain)>();
            int last=-1;
            for(int y=0,i=x;y<H;y++,i+=W){
                if(level[i]<step)continue;
                if(last>=0 && y-last>1 && y-last<=deepest){
                    int chain=-1;
                    foreach(var o in open)if(o.From<y && o.To>last){chain=o.Chain;break;}
                    if(chain<0){chain=width.Count;width.Add(0);depth.Add(0);}
                    width[chain]++;depth[chain]+=y-last;
                    here.Add((last+1,y,chain));gaps.Add((x,last+1,y,chain));
                }
                last=y;
            }
            open=here;
        }
        foreach(var (x,from,to,chain) in gaps){
            // A long bay is a real cliff when there is ground to stand on before it.
            if(width[chain]>(depth[chain]/width[chain]<Drop*8/5?96:44))continue;
            bool room=true;
            for(int y=from;y<to && room;y+=4)room=edge[y*W+x]>=20;
            if(room)for(int y=from;y<to;y++)level[y*W+x]=(byte)Math.Max(level[y*W+x],(byte)step);
        }
    }
    // The sea wears the coast: it runs in slow bends, and every corner is round. This only takes land away.
    void Coast()
    {
        const int reach=15,row=W+1;
        var sum=new int[row*(H+1)];
        for(int y=0;y<H;y++)for(int x=0,n=0;x<W;x++){
            if(level[y*W+x]>0)n++;
            sum[(y+1)*row+x+1]=sum[y*row+x+1]+n;
        }
        // The great cliffs in the north of the salt road keep their line.
        int from=area=="saltroad"?325:0;
        Parallel.For(from,H,y=>{
            float worn=from==0?1:Math.Min(1,(y-from)/12f);
            int top=Math.Max(0,y-reach),low=Math.Min(H,y+reach+1);
            for(int x=0,i=y*W;x<W;x++,i++){
                if(level[i]==0)continue;
                int left=Math.Max(0,x-reach),right=Math.Min(W,x+reach+1),room=(right-left)*(low-top);
                int land=sum[low*row+right]-sum[top*row+right]-sum[low*row+left]+sum[top*row+left];
                if(land==room)continue;
                float bay=Math.Clamp((Drift(x,y,31,67)-.22f)*1.5f,0,1)*.44f+(fine[i]-.5f)*.07f;
                if(land<room*(.5f+bay*worn))level[i]=0;
            }
        });
        // One bay goes deep into the eastern islet, and the rock stands bare over it.
        if(area=="saltroad")for(int y=380;y<470;y++)for(int x=540;x<640;x++){
            float u=(x-558)/57f,v=(y-424+4*MathF.Sin(x*.11f))/(y<424?29f:26f);
            u*=u;
            if(u*u+v*v<1)level[y*W+x]=0;
        }
        Sweep(1,true,500);
    }
    // How much of its full height the wall has below each pixel of the rim. A long front starts at nothing and grows.
    float[] Heights(int step)
    {
        var rise=new float[W*H];
        // The sea has cut the coast of an island on all sides.
        if(sea && step==1){Array.Fill(rise,1);return rise;}
        const int least=40,ramp=17;
        var fronts=new List<(int X,int Y,int Chain)>();
        var before=new List<(int Y,int Chain)>();
        var ends=new List<(int From,int To)>();
        for(int x=0;x<W;x++){
            var here=new List<(int Y,int Chain)>();
            for(int y=0,i=x;y<H-1;y++,i+=W){
                if(level[i]<step || level[i+W]>=step)continue;
                int chain=-1,near=Drop+1;
                foreach(var b in before)if(Math.Abs(b.Y-y)<near){near=Math.Abs(b.Y-y);chain=b.Chain;}
                if(chain<0){chain=ends.Count;ends.Add((x,x));}
                ends[chain]=(ends[chain].From,x);
                here.Add((y,chain));fronts.Add((x,y,chain));
            }
            before=here;
        }
        foreach(var (x,y,chain) in fronts){
            var (from,to)=ends[chain];
            if(to-from<least)continue;
            float t=Math.Min(1,Math.Min(from<2?ramp:x-from,to>W-3?ramp:to-x)/(float)ramp);
            t=t*t*(3-2*t);
            for(int j=0;j<Drop*5/4 && y>=j && level[(y-j)*W+x]>=step;j++)rise[(y-j)*W+x]=t;
        }
        return rise;
    }
    // Where a hill has no wall it runs out softly. Its outline bends there, and near a wall it stays with the rim.
    void Settle()
    {
        const int cell=8,w=W/cell+1,h=H/cell+1;
        for(int step=1;step<=2;step++)walls[step]=Heights(step);
        var near=new bool[w*h];
        for(int y=0;y<H-1;y++)for(int x=0,i=y*W;x<W;x++,i++)
            if(level[i]>level[i+W] && walls[level[i]][i]>.3f)near[y/cell*w+x/cell]=true;
        near=Spread(near,w,2,true);
        // The way that a pixel looks aside grows over some cells, so nothing jumps.
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int free=0;
            for(int b=-1;b<=1;b++)for(int a=-1;a<=1;a++)if(!near[Math.Clamp(y+b,0,h-1)*w+Math.Clamp(x+a,0,w-1)])free++;
            bend[y*w+x]=free/9f;
        }
    }
    readonly float[][] walls=new float[3][];
    readonly float[] bend=new float[(W/8+1)*(H/8+1)];
    // How high the ground looks: its level, lighter where it goes up from the light and darker where it goes down.
    float Lift(int x,int y,int i)
    {
        float free=bend[y/8*(W/8+1)+x/8];
        if(free==0)return level[i]*.75f;
        int u=x+(int)((mid[i]-.5f)*42*free+(fine[i]-.5f)*5*free),v=y+(int)((mid[Math.Max(0,i-W*9)]-.5f)*34*free);
        return Level(u,v)*.75f+free*.5f*(Level(u+3,v+4)-Level(u-3,v-4));
    }
    void Raise(int step)
    {
        bool Top(int x,int y)=>Level(x,y)>=step;
        var rise=walls[step];
        // The rim is swept down the wall, and the foot of the wall stands further out than the rim.
        var fall=new byte[W*H];
        var high=new byte[W*H];
        int right=sea?7:6,left=sea && step==1?6:3;
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(level[i]<step || Top(x,y+1) && Top(x-1,y) && Top(x+1,y))continue;
            int tall=(int)(Drop*(.74f+mid[i]*.44f)*rise[i]);
            for(int j=1;j<=tall && y+j<H;j++){
                float t=j/(float)tall,rough=(fine[(y+j)*W+x]-.5f)*2.4f*t;
                int from=Math.Max(0,x-(Top(x-1,y)?0:(int)(left*t+.5f))),to=Math.Min(W-1,x+(Top(x+1,y)?0:(int)(right*t+.6f+rough)));
                for(int u=from;u<=to;u++){
                    int k=(y+j)*W+u;
                    if(level[k]>=step || fall[k]>0 && fall[k]<=j)continue;
                    fall[k]=(byte)j;high[k]=(byte)tall;
                }
            }
        }
        // The block throws its shadow down and to the right, longest from the foot of the wall.
        var night=Canvas.Ink(Night);
        var block=new bool[W*H];
        // Most of the land is far from any wall. Each row is only looked at from its first to its last pixel of high ground.
        var first=new int[H];
        var last=new int[H];
        for(int y=0,i=0;y<H;y++){
            first[y]=W;last[y]=-1;
            for(int x=0;x<W;x++,i++){
                if(level[i]<step && fall[i]==0)continue;
                block[i]=level[i]>=step?rise[i]>.5f:high[i]>Drop/3;
                if(first[y]==W)first[y]=x;
                last[y]=x;
            }
        }
        var shade=new byte[W*H];
        for(int y=0;y<H;y++){
            int from=W,to=-1;
            for(int j=Math.Max(0,y-5);j<=y;j++){from=Math.Min(from,first[j]);to=Math.Max(to,last[j]);}
            for(int x=Math.Max(1,from),i=y*W+x;x<=Math.Min(W-1,to+12);x++,i++){
                if(block[i] || level[i]>=step || fall[i]>0)continue;
                // It has to begin at the block itself. Its outer edge runs in and out a little.
                if(!block[i-1] && shade[i-1]==0 && (y==0 || !block[i-W-1] && shade[i-W-1]==0))continue;
                int far=8+(int)(fine[i]*5);
                for(int k=1;k<=far && k<=x && k/2<=y;k+=2)if(block[i-k-k/2*W]){shade[i]=(byte)k;break;}
            }
        }
        // A rim, a wall and a shadow belong together. What is left over from a front that has run out goes away.
        var trim=new byte[W*H];
        for(int y=1;y<H-1;y++)for(int x=Math.Max(3,first[y]),i=y*W+x;x<=Math.Min(W-4,last[y]);x++,i++){
            if(level[i]<step || rise[i]*Drop<4)continue;
            byte kind=(byte)(level[i+W]<step?1:level[i+1]<step?2:level[i-1]<step?3:0);
            if(kind==0)continue;
            for(int b=0;b<=3 && trim[i]==0;b++)for(int a=-3;a<=3;a++)if(y+b<H && fall[i+b*W+a]>0){trim[i]=kind;break;}
        }
        Scraps(fall,shade,trim);
        for(int y=0;y<H;y++)for(int x=0,i=y*W;x<W;x++,i++)if(shade[i]>0){
            int k=shade[i];
            canvas.Tint(x,y,night,(k<4?.46f:k<8?.36f:(x+y)%2==0?.3f:.12f)*(sea?.8f:1));
        }
        var ink=Array.ConvertAll(rock,Canvas.Ink);
        var crease=Field(13,90);
        var rim=new int[W];
        Array.Fill(rim,-999);
        for(int y=0;y<H;y++)for(int x=first[y],i=y*W+x;x<=last[y];x++,i++){
            if(level[i]>=step){rim[x]=y;continue;}
            int j=fall[i];
            if(j==0)continue;
            int tall=high[i],below=y-rim[x],tone;
            bool foot=j>tall*4/5;
            if(below<=tall+1){
                float face=(crease[y*W+Math.Min(x+3,W-1)]-crease[i])*4.6f+(fine[i]-.5f)*.9f;
                int layer=(below+(int)(mid[i]*9))%11;
                tone=face>.42f?3:face<-.62f?1:2;
                if(layer==0)tone=Math.Max(0,tone-1);
                if(layer==1 && tone==3)tone=4;
                if(foot)tone=Math.Max(tone-1,0);
                if(below==1)tone=1;
            }else{
                // A side. The left one faces the light, the right one turns away from it.
                bool east=false;
                for(int k=1;k<=right+3 && !east;k++)east=x>=k && (level[i-k]>=step || rim[x-k]>y-tall-2 && rim[x-k]>0);
                int layer=(j+(int)(mid[i]*9))%6;
                tone=east?1:3;
                if(layer==0)tone--;
                if(layer==1 && !east)tone=4;
                if(foot)tone=Math.Max(0,tone-1);
                if(j<3)tone=east?2:4;
            }
            canvas.SetPixel(x,y,ink[tone]);
            solid[i]=cliff[i]=true;
            // The sea leaves a dark line, and weed grows above it.
            if(sea && step==1 && j>=tall-3)B(x,y,1,1,j>=tall-1?"101d30":fine[i]>.45f?"2c4f55":"26394f");
        }
        string cap=sea?"87a077":sand?"e9ac68":cross?"8fa765":Snow,dusk=sea?"6d8a62":sand?"d28a50":cross?"6b8a58":"a9c4d6";
        if(!sand)for(int i=W;i<W*(H-1);i++)if(rough[i]>=step && rough[i+W]<step)rng.Next(2);
        for(int y=1;y<H-1;y++)for(int x=first[y],i=y*W+x;x<=last[y];x++,i++){
            if(trim[i]==1){
                int lip=1+(int)(fine[i]*(sand?2:4));
                B(x,y-lip+1,1,lip+(sand?0:(int)(Mixed(x,y,3)&1)),cap);
                if(sand && Mixed(x,y,23)%90==0)Moves.Crests.Add(new(x,y));
            }else if(trim[i]==2)B(x-(int)(fine[i]*2),y,1+(int)(fine[i]*2),1,dusk);
            else if(trim[i]==3)B(x,y,1+(int)(fine[i]*2.4f),1,cap);
        }
        if(sea && step==1)Bank();
        Rubble(step,fall,high);
        if(sea)for(int n=0;n<(area=="saltroad"?900:2400);n++){
            int x=area=="saltroad"?rng.Next(W):(int)(Mixed(n,step,81)%W),y=area=="saltroad"?rng.Next(H):(int)(Mixed(n,step,83)%H);
            if(area!="saltroad" && n%4!=0)continue;
            if(Top(x,y) && Top(x+4,y+3)){
                string blade=n%3==0?"98ad70":n%3==1?"405f4c":"2f4b45";
                B(x,y-1,1,3,blade);B(x+2,y-2,1,4,blade);B(x+4,y,1,2,blade);
            }
        }
    }
    // Drop connected pieces that are too small, or that have no wall.
    void Scraps(byte[] fall,byte[] shade,byte[] trim)
    {
        const int small=24;
        var seen=new bool[W*H];
        var piece=new List<int>();
        for(int n=0;n<seen.Length;n++){
            if(seen[n] || fall[n]==0 && shade[n]==0 && trim[n]==0)continue;
            piece.Clear();piece.Add(n);seen[n]=true;
            int wall=0;
            for(int k=0;k<piece.Count;k++){
                int i=piece[k],x=i%W,y=i/W;
                if(fall[i]>0)wall++;
                for(int b=-1;b<=1;b++)for(int a=-1;a<=1;a++){
                    if((uint)(x+a)>=W || (uint)(y+b)>=H)continue;
                    int m=i+b*W+a;
                    if(seen[m] || fall[m]==0 && shade[m]==0 && trim[m]==0)continue;
                    seen[m]=true;piece.Add(m);
                }
            }
            if(wall<small)foreach(int i in piece)fall[i]=shade[i]=trim[i]=0;
        }
    }
    // The far coast of an island shows no wall. A line of dark earth ends the grass there, with a stone here and there.
    void Bank()
    {
        for(int x=3;x<W-3;x++)for(int y=3,i=y*W+x;y<H-3;y++,i+=W){
            if(level[i]==0 || level[i-W]>0)continue;
            float worn=Drift(x,y,9,71);
            B(x,y,1,worn>.35f?2:1,worn>.6f?rock[0]:"2a3a3a");
            if(worn<.75f)B(x,y+(worn>.35f?2:1),1,1,"87a077");
            uint n=Mixed(x,y/2,73);
            if(n%19!=0)continue;
            int w=2+(int)(n/19%3);
            for(int j=0;j<=w;j++)B(x-w+(j==0?1:0),y-1+j,2*w-(j==0?2:0),1,rock[j==0?4:j==w?0:2]);
            B(x-w,y,w,1,rock[3]);
        }
    }
    // A few stones have come down and lie at the foot of the wall, alone or two together.
    void Rubble(int step,byte[] fall,byte[] high)
    {
        if(sea)return;
        var placed=new List<Vector2I>();
        for(int x=8;x<W-8;x++)for(int y=8;y<H-8;y++){
            int i=y*W+x;
            if(fall[i]==0 || fall[i+W]>0 || level[i+W]>=step || fall[i]<high[i]-2)continue;
            uint n=Mixed(x,y,11);
            if(n%23!=0 || Edge(x+8,y+6)<9 || placed.Exists(p=>Math.Abs(p.X-x)+Math.Abs(p.Y-y)<58))continue;
            placed.Add(new(x,y));
            Pebble(x,y+3,3+(int)(n/23%2),n);
            if(n/64%2==0)Pebble(x+8+(int)(n/128%3),y+5,2,n/7);
        }
    }
    void Pebble(int x,int y,int w,uint kind)
    {
        // A flat lit top, a front in shade and a short shadow to the lower right.
        int tall=w+1;
        Dim(x-w+2,y+1,w*2+2,1,.44f);Dim(x+w+1,y-1,2,2,.34f);
        for(int j=0;j<tall;j++){
            int l=j==0?w-1:w,r=j==0?w-2-(int)(kind%2):j==tall-1?w-1:w;
            B(x-l,y-tall+1+j,l+r+1,1,rock[0]);
            if(j==tall-1)continue;
            B(x-l+(j==0?0:1),y-tall+1+j,l+r-(j==0?0:1),1,rock[j<tall/2?3:1]);
            B(x-l+(j==0?0:1),y-tall+1+j,Math.Max(1,l-(j>1?1:0)),1,j<2?sand || cross || w<3?rock[4]:Snow:rock[2]);
        }
    }
}
