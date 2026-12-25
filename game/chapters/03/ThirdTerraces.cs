using Godot;
using System;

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
    void Raise(int step)
    {
        bool Top(int x,int y)=>Level(x,y)>=step;
        // The rim is swept down the wall, and the foot of the wall stands further out than the rim.
        var fall=new byte[W*H];
        var high=new byte[W*H];
        int right=sea?7:6,left=sea?3:3;
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(level[i]<step || Top(x,y+1) && Top(x-1,y) && Top(x+1,y))continue;
            int tall=(int)(Drop*(.74f+mid[i]*.44f));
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
        for(int i=0;i<block.Length;i++)block[i]=level[i]>=step || fall[i]>0;
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(block[i])continue;
            for(int k=1;k<=11 && k<=x && k/2<=y;k+=2)if(block[i-k-k/2*W]){
                canvas.Tint(x,y,night,(k<4?.46f:k<8?.36f:(x+y)%2==0?.3f:.12f)*(sea?.8f:1));break;
            }
        }
        var ink=Array.ConvertAll(rock,Canvas.Ink);
        var crease=Field(13,90);
        var rim=new int[W];
        Array.Fill(rim,-999);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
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
            if(sea && j>=tall-3)B(x,y,1,1,j>=tall-1?"101d30":fine[i]>.45f?"2c4f55":"26394f");
        }
        string cap=sea?"87a077":sand?"e9ac68":cross?"8fa765":Snow,shade=sea?"6d8a62":sand?"d28a50":cross?"6b8a58":"a9c4d6";
        for(int y=1,i=W;y<H-1;y++)for(int x=0;x<W;x++,i++){
            if(!sand && rough[i]>=step && rough[i+W]<step)rng.Next(2);
            if(level[i]<step)continue;
            if(level[i+W]<step){
                int lip=1+(int)(fine[i]*(sand?2:4));
                B(x,y-lip+1,1,lip+(sand?0:(int)(Mixed(x,y,3)&1)),cap);
                if(sand && Mixed(x,y,23)%90==0)Moves.Crests.Add(new(x,y));
            }else if(x<W-1 && level[i+1]<step)B(x-(int)(fine[i]*2),y,1+(int)(fine[i]*2),1,shade);
            else if(x>0 && level[i-1]<step)B(x,y,1+(int)(fine[i]*2.4f),1,cap);
            else if(level[i-W]<step && Drift(x,y,19,71)>.5f)B(x,y,1,1,sea?"7d9868":Drift(x,y,19,71)>.62f?soil[5]:soil[4]);
        }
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
    // A few stones have come down and lie at the foot of the wall, alone or two together.
    void Rubble(int step,byte[] fall,byte[] high)
    {
        if(sea)return;
        var placed=new System.Collections.Generic.List<Vector2I>();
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
