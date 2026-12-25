using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Numerics;

internal sealed partial class ThirdLandscape
{
    /// <summary>Every pixel of open ice, or null on dry land.</summary>
    internal bool[] Ice;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Road()
    {
        var path=new bool[W*H];
        if(quay)Deck(path);
        else if(paved)Slabs(path);
        else Track(path);
        if(land.Settlement)foreach(int x in new[]{194,541})Terrace(x);
    }
    // Loose ground: packed sand, trodden snow or lake ice with a drifted bank.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Track(bool[] path)
    {
        uint night=Canvas.Bits(Night);
        string[] hues=(sand?"b36d45 c37d4c cd8852 d6945a e3a768":ice?"4f7f9f 5b8dab 679ab6 77a9c1 9bc8d6":
            "7f9bb7 92adc4 a0bacd adc7d5 c6dde4").Split(' ');
        var ink=Array.ConvertAll(hues,Canvas.Bits);
        float reach=ice?22:15;
        var fold=Field(39,15);
        int size=Vector<float>.Count;
        var tones=new int[W];
        var to=canvas.Pixels;
        Span<float> last=stackalloc float[size];
        for(int y=0;y<H;y++){
            int row=y*W,ahead=Math.Min(y+3,H-1)*W+4;
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size);
                Vector<float> d=new(edge,row+at),f=new(fold,row+at),small=new(fine,row+at);
                var on=Vector.LessThan(d,F(2)+new Vector<float>(mid,row+at)*reach+small*5);
                if(on==Vector<int>.Zero){new Vector<int>(-1).CopyTo(tones,at);continue;}
                Vector<float> next;
                if(at+4+size<=W)next=new(fold,ahead+at);
                else{
                    for(int n=0;n<size;n++)last[n]=fold[ahead-4+Math.Min(at+n+4,W-1)];
                    next=new(last);
                }
                var tone=F(1.6f)+(next-f)*2.6f+(new Vector<float>(broad,row+at)-F(.5f))*1.3f;
                tone-=Vector.Min(Vector.Max((d+small*8-F(4))/F(15),F(0)),F(.75f));
                var pick=Vector.Min(Vector.Max(Vector.ConvertToInt32(tone+F(.5f)),Vector<int>.Zero),new Vector<int>(3));
                Vector.ConditionalSelect(on,pick,new Vector<int>(-1)).CopyTo(tones,at);
            }
            for(int x=0;x<W;x++)if(tones[x]>=0){path[row+x]=true;to[row+x]=ink[tones[x]];}
        }
        // The bank stands a little higher than the road.
        uint crest=Hue(sand?"dd9a5d":"cfe3ea"),face=Hue(sand?"8a4639":"587795");
        var deep=new int[4];
        for(int j=0;j<4;j++)deep[j]=Canvas.Weight(.28f-j*.05f);
        int above=Canvas.Weight(.2f);
        for(int y=1;y<H;y++)for(int x=0;x<W;x++){
            int i=y*W+x;
            if(path[i]==path[i-W])continue;
            if(path[i]){
                int h=3+(int)(fine[i]*3);
                canvas.FillRect(x,y-2,1,2,crest);canvas.FillRect(x,y,1,h,face);
                for(int j=0;j<4;j++)canvas.Tint(x,y+h+j,night,deep[j]);
            }else{
                canvas.FillRect(x,y,1,2+(int)(fine[i]*3),crest);
                canvas.Tint(x,y-1,night,above);
            }
        }
        for(int j=0;j<4;j++)deep[j]=Canvas.Weight(.32f-j*.06f);
        for(int y=0;y<H;y++)for(int x=1;x<W;x++){
            int i=y*W+x;
            if(path[i]==path[i-1])continue;
            if(path[i])for(int j=0;j<4;j++)canvas.Tint(x+j,y,night,deep[j]);
            else canvas.FillRect(x,y,2,1,crest);
        }
        if(ice){
            Ice=path;
            for(int n=0;n<230;n++){
                int x=rng.Next(W),y=rng.Next(H),w=rng.Next(6,25);
                if(Edge(x,y)>0 || Edge(x+w,y-w/2)>0)continue;
                L(x,y,x+w,y-w/2,n%3==0?"9fd0dc":"7db3c9");
            }
            for(int n=0;n<19;n++){
                int x=rng.Next(W),y=rng.Next(H);
                for(int j=0;j<7;j++){
                    int u=x+rng.Next(4,15),v=y+rng.Next(-7,8);
                    if(Edge(x,y)>2 || Edge(u,v)>2)break;
                    L(x,y,u,v,"3f6d8e");L(x,y+1,u,v+1,"a9dbe4");
                    x=u;y=v;
                }
            }
            return;
        }
        // Wheels and boots have worn two lines towards every live exit.
        string rut=sand?"b06a44":"829fba",lip=sand?"e2a566":"c3dae2";
        void Rut(int x,int y){
            if(x<0||y<0||x>=W||y>=H||fine[y*W+x]<.3f)return;
            B(x,y,3,2,rut);B(x+2,y+2,2,1,lip);
        }
        foreach(int side in new[]{-11,11}){
            for(int x=land.West!=""?0:300;x<(land.East!=""?W:520);x+=2)Rut(x,260+side+(int)(6*Math.Sin(x*.021)));
            for(int y=land.North!=""?0:260;y<(land.South!=""?H:260);y+=2)
                if(Math.Abs(y-260)>22)Rut(410+side+(int)(5*Math.Sin(y*.027)),y);
        }
        for(int n=0;n<260;n++){
            int x=rng.Next(W),y=rng.Next(H);
            float d=Edge(x,y);
            if(d>9 || d<1 && rng.Next(5)>0)continue;
            B(x,y,3,2,rock[2]);B(x,y,2,1,rock[4]);B(x+1,y+2,3,1,rut);
        }
    }
    // Whole stones end the paving, so sand, snow, grass or sea closes in between them.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Slabs(bool[] path)
    {
        string[] hues=(sea?"2b3b4d 485e6b 506772 566d78 5f7780 7b9594":sand?"9a5a42 bf7f50 c58755 cb8f5b d39a64 ebb878":
            cross?"454d4b 635e55 6e675b 776f60 847a66 a69877":"4a6783 6a8ba5 7293ab 7b9bb1 86a5b8 b3ced9").Split(' ');
        int row=sand?18:sea?13:cross?13:15;
        var stones=new System.Collections.Generic.List<Rect2I>();
        for(int y=-4;y<H;y+=row)for(int x=-rng.Next(30);x<W;){
            int w=rng.Next(row+3,row*5/2);
            float near=99;
            for(int k=2;k<w;k+=5)near=Math.Min(near,Edge(x+k,y+row/2));
            int middle=Math.Clamp(y+row/2,0,H-1)*W+Math.Clamp(x+w/2,0,W-1);
            if(near<(sea?2+broad[middle]*9:2+mid[middle]*11)+rng.Next(sea?1:3) || Apron(x+w/2,y+row/2))stones.Add(new(x,y,w,row));
            x+=w;
        }
        foreach(var s in stones)for(int y=Math.Max(0,s.Position.Y);y<Math.Min(H,s.End.Y);y++)
            for(int x=Math.Max(0,s.Position.X);x<Math.Min(W,s.End.X);x++)path[y*W+x]=true;
        if(sea)Lift(path,17,false);
        var bare=(uint[])canvas.Pixels.Clone();
        foreach(var s in stones){
            int x=s.Position.X,y=s.Position.Y,w=s.Size.X;
            int i=Math.Clamp(y+row/2,0,H-1)*W+Math.Clamp(x+w/2,0,W-1);
            string body=hues[Math.Clamp(1+(int)(broad[i]*2.4f+rng.NextSingle()*1.5f),1,4)];
            B(x,y,w,row,hues[0]);
            B(x+1,y+1,w-2,row-2,body);
            B(x+1,y+1,w-3,1,hues[4]);B(x+1,y+1,1,row-3,hues[4]);
            if(rng.Next(3)==0)B(x+2,y+1,rng.Next(3,w-2),1,hues[5]);
            B(x+3,y+row-2,w-4,1,hues[1]);
            for(int n=rng.Next(3);n>0;n--)B(x+rng.Next(3,w-5),y+rng.Next(4,row-3),rng.Next(2,6),1,n==1?hues[1]:hues[4]);
            if(rng.Next(37)==0){
                int a=x+rng.Next(6,w-6);
                L(a,y+1,a-3,y+row/2,hues[0]);L(a-3,y+row/2,a+2,y+row-2,hues[0]);
            }
        }
        if(sea){Weather(path);return;}
        // The open ground creeps over the outer stones.
        uint low=Hue(sand?"a35c40":cross?"3b5a48":"a9c4d3"),joint=Hue(hues[0]);
        var to=canvas.Pixels;
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(!path[i] || Apron(x,y))continue;
            float v=edge[i]*.052f+mid[i]*.72f+broad[i]*.35f+fine[i]*.16f;
            if(v<1)continue;
            if(v<1.06f)to[i]=low;
            else{to[i]=Canvas.Trip(bare[i]);path[i]=false;}
        }
        uint night=Canvas.Bits(Night);
        var deep=new[]{Canvas.Weight(.3f),Canvas.Weight(.3f-1*.07f),Canvas.Weight(.3f-2*.07f)};
        int soft=Canvas.Weight(.2f);
        for(int y=1;y<H;y++)for(int x=1;x<W;x++){
            int i=y*W+x;
            if(path[i])continue;
            if(path[i-W]){canvas.FillRect(x,y,1,2,joint);canvas.Tint(x,y+2,night,deep[0]);canvas.Tint(x,y+3,night,soft);}
            else if(path[i-1])for(int j=0;j<3;j++)canvas.Tint(x+j,y,night,deep[j]);
        }
        if(cross)for(int n=0;n<900;n++){
            int x=rng.Next(W),y=rng.Next(H);
            float d=Edge(x,y);
            if(d<2 || d>17)continue;
            string blade=n%3==0?"8aa463":n%3==1?"4c6f4e":"2b4a42";
            B(x,y-3,1,4,blade);B(x+2,y-4,1,5,blade);B(x-2,y-2,1,3,blade);
        }
    }
    bool Apron(int x,int y)=>land.Settlement && y is >148 and <216 && (x is >186 and <368 || x is >454 and <640);
    // Stand paving or decking above the water with a shadowed front.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Lift(bool[] path,int tall,bool open)
    {
        uint night=Canvas.Bits(Night);
        var plane=new byte[Wide*H];
        for(int y=0;y<H;y++)Bytes(path).Slice(y*W,W).CopyTo(plane.AsSpan(y*Wide+Side));
        var marks=new byte[W];
        var to=canvas.Pixels;
        int soft=Canvas.Weight(.2f),deep=Canvas.Weight(.42f);
        for(int y=0;y<H;y++){
            Shade(plane,y,18,0,false,marks);
            for(int x=Next(marks,0);x<W;x=Next(marks,x+1))to[y*W+x]=Canvas.Mix(to[y*W+x],night,marks[x]>14?soft:deep);
        }
        var fade=new int[tall+1];
        for(int j=1;j<=tall;j++)fade[j]=Canvas.Weight(.72f-j*.018f);
        uint gap=Hue("1b2b3c"),lip=Hue("668089"),wet=Hue("2c4f55"),lit=Hue("54707b"),stone=Hue("405866"),foam=Hue(open?"3f8a8d":"8fcabf"),line=Hue("3f8a8d");
        for(int y=0;y<H-1;y++)for(int x=Front(plane,y,0,marks);x<W;x=Next(marks,x+1)){
            int shift=(int)(broad[y*W+x]*30);
            for(int j=1;j<=tall && y+j<H;j++){
                int at=(y+j)*W+x;
                if(open){to[at]=Canvas.Mix(to[at],night,fade[j]);continue;}
                int course=(j-1)/6,joint=(x+course*11+shift)%19;
                to[at]=(j-1)%6==5 || joint==0?gap:(j-1)%6==0?lip:j>tall-5?wet:joint<3?lit:stone;
            }
            int foot=y+tall+(int)(fine[y*W+x]*3);
            canvas.FillRect(x,foot,1,1,foam);
            if(x%9<5)canvas.FillRect(x,foot+3,1,1,line);
        }
        uint crest=Hue("6fb3ae"),slack=Hue("2f7079"),high=Hue("4d9698");
        // Low swell breaks on the other sides too.
        for(int y=1;y<H;y++)for(int x=1;x<W-1;x++){
            int i=y*W+x;
            if(path[i])continue;
            if(path[i+1] || path[i-1])canvas.FillRect(x+(path[i+1]?-1:0),y,2,1,(y+x)%5<3?crest:slack);
            else if(y<H-1 && path[i+W])canvas.FillRect(x,y-1,1,2,x%11<7?high:slack);
        }
    }
    void Weather(bool[] path)
    {
        // Tide stains, weed and puddles gather along the outer courses.
        for(int n=0;n<520;n++){
            int x=rng.Next(4,W-9),y=rng.Next(3,H-3);
            if(!path[y*W+x] || Edge(x,y)<1 && Edge(x+12,y+9)<1 && Edge(x-12,y-9)<1)continue;
            if(n%3==0){E(x,y,rng.Next(2,5),1,"3b6a61");B(x-1,y-1,3,1,"5c8d74");}
            else B(x,y,rng.Next(2,7),1,"3d5461");
        }
        for(int n=0;n<16;n++){
            int x=rng.Next(30,W-30),y=rng.Next(30,H-20),w=rng.Next(7,18);
            if(Edge(x-w,y)>0 || Edge(x+w,y)>0)continue;
            E(x,y,w,w/4+1,"3b5768");E(x-1,y,w-3,w/4,"456a7a");B(x-w/2,y-1,w/2,1,"86aeb1");
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Deck(bool[] path)
    {
        // Plank ends stop at slightly different lengths.
        var end=new int[H/10+1];
        for(int j=0;j<end.Length;j++)end[j]=rng.Next(3,10);
        bool street=dry && area=="quarter";
        for(int y=0,i=0;y<H;y++){
            int most=end[y/10],middle=Math.Min(y/10*10+5,H-1)*W;
            for(int x=0;x<W;x++,i++)path[i]=edge[i]<=most && edge[middle+x]<=most && !(street && Visit.InStreet(new(x,y))) || Apron(x,y);
        }
        Lift(path,17,true);
        if(dry && area=="quarter"){Street();decking=(bool[])path.Clone();}
        var to=canvas.Pixels;
        for(int y=0;y<H;y+=10)for(int x=-rng.Next(60);x<W;){
            int w=rng.Next(51,97);
            int i=Math.Clamp(y+5,0,H-1)*W+Math.Clamp(x+w/2,0,W-1);
            int tone=Math.Clamp((int)(broad[i]*2.2f+rng.NextSingle()*1.4f),0,2);
            string body=tone==0?"6a453f":tone==1?"734c43":"7d5548",lit=tone==2?"a37758":"936851",dark="583a3a";
            for(int v=0;v<10 && y+v<H;v++){
                uint seam=Hue("38282f"),hue=v==9?seam:Hue(v==0?lit:v==8?dark:body);
                int row=(y+v)*W;
                for(int u=Math.Max(0,x),stop=Math.Min(W,x+w);u<stop;u++)if(path[row+u])to[row+u]=u==x+w-1?seam:hue;
            }
            void Mark(int u,int v,int length,string hue){
                if(u>=0 && v<H && u+length<W && path[v*W+u] && path[v*W+u+length])B(u,v,length,1,hue);
            }
            for(int j=0;j<5;j++)Mark(x+rng.Next(w-13),y+rng.Next(2,8),rng.Next(4,14),j%2==0?dark:lit);
            Mark(x+2,y+3,2,"35252d");Mark(x+w-5,y+3,2,"35252d");Mark(x+2,y+2,1,"b08a6a");
            x+=w;
        }
        for(int y=0;y<H-1;y++)for(int x=6;x<W;x++){
            if(!path[y*W+x] || path[(y+1)*W+x])continue;
            // The front beam and its pilings.
            B(x,y+1,1,1,"b98360");B(x,y+2,1,3,"6b433c");B(x,y+5,1,1,"2b1f2b");
            if(x%31>5)continue;
            int k=x%31;
            B(x,y+3,1,17,k==0||k==5?"241d2a":k==1?"9a6a50":k<4?"6d463f":"4b323a");
            B(x,y+20,1,1,"79bfb6");B(x,y+16,1,3,k==0||k==5?"1c2c33":"3a5c54");
        }
    }
}
