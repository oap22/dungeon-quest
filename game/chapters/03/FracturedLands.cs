using Godot;
using System;
using System.Collections.Generic;

public partial class FracturedLands : BeyondTheRiver
{
    /// <summary>Open water where the sea may sparkle. Empty inland.</summary>
    internal Vector2I[] Glints=Array.Empty<Vector2I>();
    /// <summary>The Flooded Quarter with the sea in its street.</summary>
    internal Image Risen;
    internal bool[] Ice;
    /// <summary>What moves on this land. It is found once and drawn from elapsed time.</summary>
    internal ThirdLandscape.Stir Moves=new();
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        var land=new ThirdLandscape(visit.Progress.Area,visit.Current,!visit.SeaStill,visit.DoorOpen);
        var image=land.Paint();
        Glints=land.Glints.ToArray();
        Ice=land.Ice;
        Moves=land.Moves;
        Risen?.Dispose();Risen=land.Risen;
        return image;
    }
}

// Static pixels are baked on district entry. The district owns the entire walk mask.
internal sealed partial class ThirdLandscape
{
    internal const int W=820,H=520;
    Canvas canvas=new(W,H);
    readonly Random rng;
    readonly string area;
    readonly Visit.District land;
    readonly bool sea,dry,open,sand,cross,quay,ice,paved;
    readonly string[] soil,rock;
    readonly float[] broad,mid,fine,edge=new float[W*H];
    readonly byte[] level=new byte[W*H];
    readonly List<(int Y,Action Draw)> props=new();
    readonly List<(int X,int Y,int R)> lights=new();
    internal readonly List<Vector2I> Glints=new();
    const string Ink="201e30", Oak="603837", Honey="cd8852", Brass="f0bc71", Snow="d5ecf3", Night="12142b";

    // The ground above a secret hall belongs to the region around it.
    internal static string Region(string area)=>area switch{
        "blackwake"=>"graveyard","khepra"=>"glassdunes","crystalabyss"=>"caverns",_=>area};
    internal ThirdLandscape(string area,Visit.District land,bool away,bool open)
    {
        int seed=17;
        foreach(char c in area)seed=unchecked(seed*31+c);
        this.area=area=Region(area);this.land=land;
        sea=area is "saltroad" or "shoals" or "quarter" or "graveyard" or "salthaven" or "undertow";
        dry=sea && away;this.open=open;
        sand=area is "caravan" or "glassdunes" or "sunhaven" or "tomb";
        cross=area=="junction";
        quay=area is "salthaven" or "quarter" or "graveyard";
        ice=area is "watch" or "caverns";
        paved=land.Settlement || sea || cross || area is "glacier" or "tomb";
        // Dark to light. The light comes from the upper left.
        soil=(dry?"2d2d37 403f44 565250 6c665d 857c6c a0947d":sea?"0c2740 0f2e47 13374f 184459 215a68 3a8086":
            sand?"74383a 88433a 9c513c b06140 c47748 dc985c":
            cross?"1d3639 27443f 325247 41644c 577955 7f965e":
            "2d4362 385173 446183 557596 7291ad 9dbacd").Split(' ');
        rock=(sea?"14233a 26394f 3a5264 587482 86a39f":
            sand?"4b2433 6e3337 934738 b8663f e09a58":
            cross?"1c2a35 34434a 505f5f 74817a a2a98f":
            area=="caverns"?"1c3a5c 2b5a7c 4384a0 6bb4c2 b2ebeb":
            "1d2942 2f4159 465c74 667f94 9ab4c2").Split(' ');
        rng=new(seed);
        broad=Field(74,58);mid=Field(23,17);fine=Field(7,6);
    }

    // Value noise over the whole district. One lattice row is mixed at a time.
    float[] Field(int cw,int ch)
    {
        int columns=W/cw+3,rows=H/ch+3;
        var knots=new float[columns*rows];
        for(int i=0;i<knots.Length;i++)knots[i]=rng.NextSingle();
        static float Ease(float t)=>t*t*(3-2*t);
        var blend=new float[W];
        for(int x=0;x<W;x++)blend[x]=Ease(x%cw/(float)cw);
        var line=new float[columns];
        var field=new float[W*H];
        for(int y=0,i=0;y<H;y++){
            int top=y/ch*columns;
            float t=Ease(y%ch/(float)ch);
            for(int k=0;k<columns;k++)line[k]=knots[top+k]+(knots[top+columns+k]-knots[top+k])*t;
            for(int x=0;x<W;x++,i++){
                int k=x/cw;
                field[i]=line[k]+(line[k+1]-line[k])*blend[x];
            }
        }
        return field;
    }
    // Distance to the walk mask. Live exits run past the picture.
    void Measure()
    {
        var parts=new List<Rect2I>{new(280,183,261,158)};
        int left=land.West!=""?-60:100,right=land.East!=""?W+60:720;
        int top=land.North!=""?-60:80,bottom=land.South!=""?H+60:440;
        parts.Add(new(left,216,right-left+1,89));parts.Add(new(362,top,97,bottom-top+1));
        Array.Fill(edge,9999);
        foreach(var r in parts)for(int y=0,i=0;y<H;y++){
            float v=Math.Max(0,Math.Max(r.Position.Y-y,y-r.End.Y+1));
            for(int x=0;x<W;x++,i++){
                float u=Math.Max(0,Math.Max(r.Position.X-x,x-r.End.X+1));
                float d=u==0?v:v==0?u:MathF.Sqrt(u*u+v*v);
                if(d<edge[i])edge[i]=d;
            }
        }
    }
    float Edge(int x,int y)=>edge[Math.Clamp(y,0,H-1)*W+Math.Clamp(x,0,W-1)];
    int Level(int x,int y)=>level[Math.Clamp(y,0,H-1)*W+Math.Clamp(x,0,W-1)];

    void B(int x,int y,int w,int h,string color)=>canvas.FillRect(new(x,y,w,h),Canvas.Ink(dry?Dried(color):color));
    void E(int x,int y,int w,int h,string color)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            B(x-r,y+i,2*r+1,1,color);
        }
    }
    void L(int x,int y,int u,int v,string color,int n=1)
    {
        int len=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=len;i++)B(x+(u-x)*i/len,y+(v-y)*i/len,n,n,color);
    }
    void Dim(int x,int y,int w,int h,float amount)
    {
        var night=Canvas.Ink(Night);
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)canvas.Tint(x+i,y+j,night,amount);
    }
    void Blocks(int x,int y,int w,int h,int row,string joint,string body,string alt,string rim)
    {
        B(x,y,w,h,joint);
        for(int j=0;j<h;j+=row){
            for(int i=0;i<w;){
                int width=Math.Min(w-i,rng.Next(row,3*row)),height=Math.Min(row,h-j);
                int a=x+i,b=y+j;
                B(a+1,b,width-1,height-1,rng.Next(3)==0?alt:body);
                B(a+2,b,width-3,1,rim);
                B(a+2,b+2,rng.Next(1,width+1)/2,1,alt);
                if(width>7 && height>4){
                    B(a+width-4,b+height-2,3,1,joint);
                    B(a+3,b+3,1,1,rim);
                }
                i+=width;
            }
        }
    }

    internal Image Paint()
    {
        Measure();
        bool pale=!sea && !sand && !cross;
        Terraces();
        Ground();
        Raise(1);Raise(2);
        Road();
        Moves.Road=(bool[])worldPath.Clone();
        var shore=sea && !dry?canvas.Duplicate():null;
        var bare=dry && area=="quarter"?(Image)canvas.Image.Duplicate():null;
        if(dry)Seabed();
        Scatter();
        Landmarks();
        if(sand)Older();
        if(area=="sunhaven")Bricked();
        if(area=="greyhold")NoDoor();
        if(area=="frostroad")Put(300,206,30,60,Signpost,9);
        if(area=="whitewood")Put(560,206,30,46,Fox,24);
        if(dry && area=="undertow")Arms();
        props.Sort((a,b)=>a.Y.CompareTo(b.Y));
        foreach(var prop in props)prop.Draw();
        if(shore!=null){
            Moves.Foam.RemoveAll(p=>!Clear(shore,p.X,p.Y) || !Clear(shore,p.X+p.U,p.Y+p.V));
            Glints.RemoveAll(p=>!Clear(shore,p.X,p.Y) || !Clear(shore,p.X+7,p.Y));
        }
        Moves.Lamps.RemoveAll(p=>canvas.GetPixel(p.X,p.Y) is not {R:>.97f,G:>.8f});
        if(bare!=null)Built=(Image)canvas.Image.Duplicate();
        foreach(var (x,y,r) in lights)canvas.Glow(x,y,r,r*3/4,Canvas.Ink(pale?"ff8b3c":"ffb060"),pale?.27f:.42f);
        if(bare!=null){Flood(bare);bare.Dispose();}
        return canvas.Image;
    }

    // Two steps of high ground keep clear of the road, the houses and their fronts.
    int Drop=>sea?area=="saltroad"?34:22:cross?13:area=="caverns"?36:29;
    void Terraces()
    {
        if(quay && area!="graveyard")return;
        float need=area switch{"saltroad"=>.50f,"shoals" or "undertow" or "graveyard"=>.80f,"junction"=>.66f,
            "whitewood" or "frostroad"=>.66f,"frostpass" or "tower" or "caverns"=>.49f,_=>.56f};
        bool built=area is not ("saltroad" or "frostpass" or "whitewood" or "watch" or "caverns" or "frostroad" or "glassdunes");
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            float d=Math.Min(edge[i],Edge(x,y+Drop+9));
            if(built)d=Math.Min(d,20+Math.Max(Math.Abs(x-408)-262,y-176));
            if(d<20)continue;
            float v=broad[i]*.74f+mid[i]*.22f+Math.Min(0,(d-52)/75)+Math.Clamp((d-52)/260,0,.3f);
            if(!sea && y>330)v-=.07f;
            if(v>need)level[i]=(byte)(v>need+.21f?2:1);
        }
        // Round the outline until no sliver or narrow cleft is left.
        for(int step=2;step>0;step--)for(int pass=0;pass<2;pass++){
            var next=new byte[W*H];
            for(int way=0;way<2;way++){
                var from=way==0?level:next;
                int lines=way==0?H:W,length=way==0?W:H,stride=way==0?1:W,jump=way==0?W:1;
                var smooth=new byte[W*H];
                for(int n=0;n<lines;n++){
                    int sum=0,start=n*jump;
                    for(int k=-7;k<length+7;k++){
                        if(k+7<length && (way==0?from[start+(k+7)*stride]>=step:from[start+(k+7)*stride]>0))sum++;
                        if(k-8>=0 && (way==0?from[start+(k-8)*stride]>=step:from[start+(k-8)*stride]>0))sum--;
                        if(k>=0 && k<length && sum>(k<7 || k>length-8?4:7))smooth[start+k*stride]=1;
                    }
                }
                next=smooth;
            }
            for(int i=0;i<level.Length;i++)if(next[i]>0)level[i]=Math.Max(level[i],(byte)step);else if(level[i]>=step)level[i]=(byte)(step-1);
        }
        rough=(byte[])level.Clone();
        for(int step=2;step>0;step--){Widen(step);Sweep(step,true);Sweep(step,false);}
    }
    // The outline before the last cleaning. It keeps the shared random row, and so every tree, in its place.
    byte[] rough=new byte[W*H];
    // Cut off arms of high ground that are thinner than the brush. A quarter of the pixels is enough for that.
    void Widen(int step)
    {
        const int w=W/4,h=H/4,r=3;
        var high=new bool[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)high[y*w+x]=level[(y*4+2)*W+x*4+2]>=step;
        bool[] Spread(bool[] from,int reach,bool grow)
        {
            var to=new bool[w*h];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                bool hit=false;
                for(int b=-reach;b<=reach && !hit;b++)for(int a=-reach;a<=reach && !hit;a++)
                    hit=a*a+b*b<=reach*reach+1 && (uint)(x+a)<w && (uint)(y+b)<h && from[(y+b)*w+x+a]==grow;
                to[y*w+x]=hit==grow;
            }
            return to;
        }
        var back=Spread(Spread(high,r,false),r+1,true);
        for(int i=0;i<level.Length;i++)if(level[i]>=step && !back[Math.Min(i/W/4,h-1)*w+i%W/4])level[i]=(byte)(step-1);
    }
    // Take away small islands of high ground and fill small holes in it.
    void Sweep(int step,bool raised)
    {
        var seen=new bool[W*H];
        var pile=new int[W*H];
        for(int n=0;n<level.Length;n++){
            if(seen[n] || level[n]>=step!=raised)continue;
            int count=1;
            pile[0]=n;seen[n]=true;
            for(int k=0;k<count;k++){
                int i=pile[k],x=i%W;
                void Go(int j){if(!seen[j] && level[j]>=step==raised){seen[j]=true;pile[count++]=j;}}
                if(x>0)Go(i-1);
                if(x<W-1)Go(i+1);
                if(i>=W)Go(i-W);
                if(i<W*(H-1))Go(i+W);
            }
            if(count<1900)for(int k=0;k<count;k++)level[pile[k]]=(byte)(raised?step-1:step);
        }
    }
    void Ground()
    {
        // Long folds of ground, lit where they face the upper left.
        var fold=sea?Field(41,8):Field(58,19);
        var ink=Array.ConvertAll(soil,Canvas.Ink);
        var turf=Array.ConvertAll("384f4b 435b4f 516a55 648060".Split(' '),Canvas.Ink);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            int k=Math.Min(y+(sea?2:4),H-1)*W+Math.Min(x+(sea?2:5),W-1);
            float slope=(fold[k]-fold[i])*(sea?1.5f:2.1f)+(mid[k]-mid[i])*(sea?.3f:.55f);
            float tone=(sea?1.7f:2.05f)+(broad[i]-.5f)*(sea?1.5f:1.1f)+slope*(sea?1.5f:1.8f)+level[i]*.75f;
            if(sea && edge[i]<34+mid[i]*20)tone+=1-edge[i]/(34+mid[i]*20)+.4f;
            canvas.SetPixel(x,y,sea && level[i]>0?turf[Math.Clamp((int)(tone-.4f),0,3)]:ink[Math.Clamp((int)(tone+.5f),0,4)]);
        }
        // Short marks follow the folds: ripples, wind lines, grass or swell.
        for(int n=0;n<(sea?1500:cross?2600:1500);n++){
            int x=rng.Next(W),y=rng.Next(H),i=y*W+x,w=rng.Next(3,sea?17:13);
            bool lit=fold[Math.Min(y+3,H-1)*W+x]>fold[i];
            if(cross){
                string blade=lit?"6b8a58":"24403d";
                B(x,y-2,1,3,blade);B(x+2,y-3,1,4,blade);B(x+4,y-1,1,2,blade);
            }else if(sea){
                if(!lit || level[i]>0)continue;
                B(x,y,w,1,soil[4]);B(x+w/3,y-1,w/3,1,n%4==0?"64a7a5":soil[4]);
                if(!dry && edge[i]>30 && level[i]==0 && n%3==0)Glints.Add(new(x,y));
            }else if(lit){
                B(x,y,w,1,soil[4]);
                if(n%3==0)B(x+2,y-1,w/2,1,soil[5]);
            }else B(x,y,w,1,soil[1]);
        }
    }
    void Raise(int step)
    {
        var drop=new byte[W*H];
        bool Stands(int x,int y){for(int k=-28;k<=28;k+=4)if(Level(x,y+k)>=step)return true;return false;}
        // A front that runs almost straight up the picture shows its side, not its face.
        float Faces(int x,int y)
        {
            int Off(int u){for(int k=0;k<17;k++){if(Level(u,y-k)>=step && Level(u,y-k+1)<step)return -k;if(Level(u,y+k)>=step && Level(u,y+k+1)<step)return k;}return 99;}
            int a=Off(x-6),b=Off(x+6);
            float steep=a==99 || b==99?Math.Min(Math.Abs(a),Math.Abs(b))/6f+.5f:Math.Max(Math.Abs(a-b)/12f,Math.Max(Math.Abs(a),Math.Abs(b))/9f);
            return Math.Clamp(2.1f-steep*1.15f,0,1);
        }
        // How far a front goes on to one side, up to 24 columns.
        int Reach(int x,int y,int way)
        {
            for(int n=1;n<24;n++){
                int found=-99;
                for(int k=0;k<4 && found<-9;k++){
                    if(x+way*n is <0 or >=W)return 24;
                    if(y+k<H && drop[(y+k)*W+x+way*n]>7)found=k;else if(y>=k && drop[(y-k)*W+x+way*n]>7)found=-k;
                }
                if(found<-9)return n;
                y+=found;
            }
            return 24;
        }
        // A step throws its shadow down and to the right, then shows its front.
        var night=Canvas.Ink(Night);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(level[i]>=step)continue;
            for(int k=2;k<=10;k+=2)if(Level(x-k,y-k/2-3)>=step){
                canvas.Tint(x,y,night,k>6?(x+y)%2==0?.08f:.2f:.3f);break;
            }
        }
        var ink=Array.ConvertAll(rock,Canvas.Ink);
        var crease=Field(13,90);
        for(int x=0;x<W;x++)for(int y=0;y<H-1;y++){
            int i=y*W+x;
            if(level[i]<step || level[i+W]>=step)continue;
            // The front gets lower toward each end, so it curves into the ground.
            int side=0;
            while(side<26 && Stands(x-side,y) && Stands(x+side,y))side++;
            float bend=side/26f;
            int tall=(int)(Drop*(.72f+mid[i]*.5f)*Mathf.Sqrt(bend*(2-bend))*Faces(x,y));
            drop[i]=(byte)tall;
        }
        for(int x=0;x<W;x++)for(int y=0;y<H-1;y++){
            int i=y*W+x,tall=drop[i];
            // A step lower than a boot, or narrower than a cart, is only a drift.
            if(tall<8)continue;
            if(Reach(x,y,-1)+Reach(x,y,1)<22){drop[i]=1;continue;}
            if(sand && tall>13 && Mixed(x,y,23)%90==0)Moves.Crests.Add(new(x,y));
            for(int j=1;j<=tall && y+j<H;j++){
                int k=(y+j)*W+x;
                float face=(crease[Math.Min(x+3,W-1)+(y+j)*W]-crease[k])*4.6f+(fine[k]-.5f)*.9f;
                int layer=(j+(int)(mid[k]*9))%11;
                int tone=face>.42f?3:face<-.62f?1:2;
                if(layer==0)tone=Math.Max(0,tone-1);
                if(layer==1 && tone==3)tone=4;
                if(j>tall*3/4)tone=Math.Max(tone-1,0);
                if(j==1)tone=1;
                canvas.SetPixel(x,y+j,ink[tone]);
            }
            for(int j=1;j<5;j++)canvas.Tint(x,y+tall+j,night,sea?.2f:.5f-j*.08f);
            if(sea)Lap(x,y+tall+(int)(fine[Math.Min(y+tall,H-1)*W+x]*3),0,1,dry?0:.5f);
        }
        string cap=sea?"87a077":sand?"e9ac68":cross?"8fa765":Snow;
        for(int y=1,i=W;y<H-1;y++)for(int x=0;x<W;x++,i++){
            if(!sand && rough[i]>=step && rough[i+W]<step)rng.Next(2);
            if(level[i]<step)continue;
            bool front=level[i+W]<step,back=level[i-W]<step || x>0 && level[i-1]<step;
            if(front){
                int lip=1+(int)(fine[i]*(sand?2:4)),tall=drop[i];
                if(tall<8){
                    // Blown snow, sand or turf runs out over the ground.
                    int run=2+(int)(fine[i]*5);
                    for(int j=-run/2;j<run;j++)if(j<run-2 || (x+y+j)%2==0)B(x,y+j,1,1,j<0?soil[4]:soil[3]);
                }else B(x,y-lip+1,1,lip+(sand?0:(int)(Mixed(x,y,3)&1)),cap);
            }else if(back && Drift(x,y,19,71)>.5f){
                // The far rim shows only where it stands against darker ground.
                var here=canvas.GetPixel(x,y+2);var there=canvas.GetPixel(x-2,y-2);
                if(here.G>there.G+.02f)B(x,y,1,1,sea?"7d9868":Drift(x,y,19,71)>.62f?soil[5]:soil[4]);
            }
        }
        Ends(step,drop);
        if(sea && area=="saltroad")for(int n=0;n<900;n++){
            int x=rng.Next(W),y=rng.Next(H);
            if(Level(x,y)>=step && Level(x+4,y+3)>=step){
                string blade=n%3==0?"98ad70":n%3==1?"405f4c":"2f4b45";
                B(x,y-1,1,3,blade);B(x+2,y-2,1,4,blade);B(x+4,y,1,2,blade);
            }
        }
    }
    // Each end of a front dies into a drift, some rubble or a tuft.
    void Ends(int step,byte[] drop)
    {
        var last=new Vector2I(-99,-99);
        for(int x=2;x<W-3;x++)for(int y=2;y<H-4;y++){
            int tall=drop[y*W+x];
            if(tall is <8 or >13)continue;
            // Follow the outline one step to each side.
            bool stops=false;
            foreach(int d in new[]{-1,1}){
                int next=0;
                for(int k=-3;k<=3;k++)if((uint)(y+k)<H)next=Math.Max(next,drop[(y+k)*W+x+d*2]);
                stops|=next<8;
            }
            if(!stops || Math.Abs(last.X-x)+Math.Abs(last.Y-y)<16)continue;
            last=new(x,y);
            if(tall>0 && (sea || Edge(x,y+tall)<8))continue;
            int b=y+tall,kind=(int)(Mixed(x,y,11)%3);
            for(int k=0;k<3;k++){
                int u=x-6+k*6,v=b-1+(k*3+kind)%4,r=2+(k+kind)%2;
                E(u+1,v+1,r+1,Math.Max(1,r/2),rock[0]);E(u,v,r,Math.Max(1,r/2),rock[2]);B(u-r/2,v-r/2,r,1,rock[4]);
            }
        }
    }
}
