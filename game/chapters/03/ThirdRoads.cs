using Godot;
using System;

internal sealed partial class ThirdLandscape
{
    /// <summary>Every pixel of open ice, or null on dry land.</summary>
    internal bool[] Ice;
    bool[] worldPath;
    void Road()
    {
        var path=worldPath=new bool[W*H];
        if(quay)Deck(path);
        else if(paved)Slabs(path);
        else Track(path);
        if(land.Settlement)foreach(int x in new[]{194,541})Terrace(x);
    }
    // Loose ground: packed sand, trodden snow or lake ice with a drifted bank.
    void Track(bool[] path)
    {
        var night=Canvas.Ink(Night);
        string[] hues=(sand?"b36d45 c37d4c cd8852 d6945a e3a768":ice?"4f7f9f 5b8dab 679ab6 77a9c1 9bc8d6":
            "7f9bb7 92adc4 a0bacd adc7d5 c6dde4").Split(' ');
        var ink=Array.ConvertAll(hues,Canvas.Ink);
        float reach=ice?22:15;
        for(int i=0;i<edge.Length;i++)path[i]=edge[i]<2+mid[i]*reach+fine[i]*5;
        var fold=Field(39,15);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(!path[i])continue;
            int k=Math.Min(y+3,H-1)*W+Math.Min(x+4,W-1);
            float tone=1.6f+(fold[k]-fold[i])*2.6f+(broad[i]-.5f)*1.3f;
            tone-=Math.Clamp((edge[i]+fine[i]*8-4)/15,0,.75f);
            canvas.SetPixel(x,y,ink[Math.Clamp((int)(tone+.5f),0,3)]);
        }
        // The bank stands a little higher than the road.
        string crest=sand?"dd9a5d":"cfe3ea",face=sand?"8a4639":"587795";
        for(int x=0;x<W;x++)for(int y=1;y<H;y++){
            int i=y*W+x;
            if(path[i]==path[i-W])continue;
            if(path[i]){
                int h=3+(int)(fine[i]*3);
                B(x,y-2,1,2,crest);B(x,y,1,h,face);
                for(int j=0;j<4;j++)canvas.Tint(x,y+h+j,night,.28f-j*.05f);
            }else{
                B(x,y,1,2+(int)(fine[i]*3),crest);
                canvas.Tint(x,y-1,night,.2f);
            }
        }
        for(int y=0;y<H;y++)for(int x=1;x<W;x++){
            int i=y*W+x;
            if(path[i] && !path[i-1])for(int j=0;j<4;j++)canvas.Tint(x+j,y,night,.32f-j*.06f);
            else if(!path[i] && path[i-1])B(x,y,2,1,crest);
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
                var vein=new System.Collections.Generic.List<Vector2I>();
                for(int j=0;j<7;j++){
                    int u=x+rng.Next(4,15),v=y+rng.Next(-7,8);
                    if(Edge(x,y)>2 || Edge(u,v)>2)break;
                    L(x,y,u,v,"3f6d8e");L(x,y+1,u,v+1,"a9dbe4");
                    for(int k=0;k<u-x;k++)vein.Add(new(x+k,y+(v-y)*k/(u-x)));
                    x=u;y=v;
                }
                if(vein.Count>16)Moves.Veins.Add(vein.ToArray());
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
        var bare=canvas.Duplicate();
        Lay(stones,row,hues);
        if(sea){Weather(path);return;}
        // The open ground creeps over the outer stones.
        string low=sand?"a35c40":cross?"3b5a48":"a9c4d3";
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(!path[i] || Apron(x,y))continue;
            float v=edge[i]*.052f+mid[i]*.72f+broad[i]*.35f+fine[i]*.16f;
            if(v<1)continue;
            if(v<1.06f)B(x,y,1,1,low);
            else{canvas.SetPixel(x,y,bare.GetPixel(x,y));path[i]=false;}
        }
        // A chip that is narrower than a finger is no stone any more.
        for(int y=0;y<H;y++)for(int x=0;x<W;x++){
            if(!path[y*W+x])continue;
            int end=x;
            while(end<W && path[y*W+end])end++;
            if(end-x<6 && x>0 && end<W)for(int u=x;u<end;u++){canvas.SetPixel(u,y,bare.GetPixel(u,y));path[y*W+u]=false;}
            x=end;
        }
        // A slab may be drawn a little wider than it is. What lies on the open ground goes.
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++)if(!path[i] && edge[i]>14 && edge[i]<60 && !Apron(x,y))canvas.SetPixel(x,y,bare.GetPixel(x,y));
        var night=Canvas.Ink(Night);
        for(int y=1;y<H;y++)for(int x=1;x<W;x++){
            int i=y*W+x;
            if(!path[i] && path[i-W]){B(x,y,1,2,hues[0]);canvas.Tint(x,y+2,night,.3f);canvas.Tint(x,y+3,night,.2f);}
            else if(!path[i] && path[i-1])for(int j=0;j<3;j++)canvas.Tint(x+j,y,night,.3f-j*.07f);
        }
        if(cross)for(int n=0;n<900;n++){
            int x=rng.Next(W),y=rng.Next(H);
            float d=Edge(x,y);
            if(d<2 || d>17)continue;
            string blade=n%3==0?"8aa463":n%3==1?"4c6f4e":"2b4a42";
            if(n%3==0){Moves.Tufts.Add(new(x,y));continue;}
            B(x,y-3,1,4,blade);B(x+2,y-4,1,5,blade);B(x-2,y-2,1,3,blade);
        }
    }
    bool Apron(int x,int y)=>land.Settlement && y is >148 and <216 && (x is >186 and <368 || x is >454 and <640);
    // Stand paving or decking above the water with a shadowed front.
    void Lift(bool[] path,int tall,bool open)
    {
        var night=Canvas.Ink(Night);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++){
            if(path[i])continue;
            for(int k=2;k<=18;k+=2)if(x>=k && y>=k/2 && path[(y-k/2)*W+x-k]){canvas.Tint(x,y,night,k>14?.2f:.42f);break;}
        }
        for(int x=0;x<W;x++)for(int y=0;y<H-1;y++){
            if(!path[y*W+x] || path[(y+1)*W+x])continue;
            for(int j=1;j<=tall+(open?3:2) && y+j<H;j++)solid[(y+j)*W+x]=true;
            for(int j=1;j<=tall && y+j<H;j++){
                if(open){canvas.Tint(x,y+j,night,.72f-j*.018f);continue;}
                int course=(j-1)/6,joint=(x+course*11+(int)(broad[y*W+x]*30))%19;
                string hue=(j-1)%6==5 || joint==0?"1b2b3c":(j-1)%6==0?"668089":j>tall-5?"2c4f55":joint<3?"54707b":"405866";
                B(x,y+j,1,1,hue);
            }
            int foot=y+tall+(int)(fine[y*W+x]*3);
            B(x,foot,1,2,open?"0f2a38":"1b2b3c");
            Lap(x,foot+1,0,1);
        }
        // Wet stone goes under on the other sides.
        for(int y=2;y<H;y++)for(int x=2;x<W-2;x++){
            int i=y*W+x;
            if(path[i])continue;
            if(path[i+1]){B(x-1,y,2,1,"1b2b3c");Lap(x-1,y,-1,0);}
            else if(path[i-1]){B(x,y,2,1,"1b2b3c");Lap(x+1,y,1,0);}
            else if(y<H-1 && path[i+W]){B(x,y-1,1,2,"1b2b3c");Lap(x,y-1,0,-1);}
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
    void Deck(bool[] path)
    {
        // Plank ends stop at slightly different lengths.
        var end=new int[H/10+1];
        for(int j=0;j<end.Length;j++)end[j]=rng.Next(3,10);
        for(int y=0,i=0;y<H;y++)for(int x=0;x<W;x++,i++)
            path[i]=Apron(x,y) || !(dry && area=="quarter" && Visit.InStreet(new(x,y))) && edge[i]<=end[y/10] && Edge(x,y/10*10+5)<=end[y/10];
        Lift(path,17,true);
        if(dry && area=="quarter"){Street();decking=(bool[])path.Clone();}
        for(int y=0;y<H;y+=10)for(int x=-rng.Next(60);x<W;){
            int w=rng.Next(51,97);
            int i=Math.Clamp(y+5,0,H-1)*W+Math.Clamp(x+w/2,0,W-1);
            int tone=Math.Clamp((int)(broad[i]*2.2f+rng.NextSingle()*1.4f),0,2);
            string body=tone==0?"6a453f":tone==1?"734c43":"7d5548",lit=tone==2?"a37758":"936851",dark="583a3a";
            for(int v=0;v<10 && y+v<H;v++)for(int u=Math.Max(0,x);u<Math.Min(W,x+w);u++)if(path[(y+v)*W+u])
                B(u,y+v,1,1,v==9 || u==x+w-1?"38282f":v==0?lit:v==8?dark:body);
            void Mark(int u,int v,int length,string hue){
                if(u>=0 && v<H && u+length<W && path[v*W+u] && path[v*W+u+length])B(u,v,length,1,hue);
            }
            for(int j=0;j<5;j++)Mark(x+rng.Next(w-13),y+rng.Next(2,8),rng.Next(4,14),j%2==0?dark:lit);
            Mark(x+2,y+3,2,"35252d");Mark(x+w-5,y+3,2,"35252d");Mark(x+2,y+2,1,"b08a6a");
            x+=w;
        }
        for(int x=6;x<W;x++)for(int y=0;y<H-1;y++){
            if(!path[y*W+x] || path[(y+1)*W+x])continue;
            // The front beam and its pilings.
            B(x,y+1,1,1,"b98360");B(x,y+2,1,3,"6b433c");B(x,y+5,1,1,"2b1f2b");
            if(x%31>5)continue;
            int k=x%31;
            B(x,y+3,1,17,k==0||k==5?"241d2a":k==1?"9a6a50":k<4?"6d463f":"4b323a");
            Lap(x,y+20,0,1,.62f);B(x,y+16,1,3,k==0||k==5?"1c2c33":"3a5c54");
        }
    }
}
