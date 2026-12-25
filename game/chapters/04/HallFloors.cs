using System;
using Godot;

// What lies flat in the halls of the cathedral and the castle. All of it can be walked on,
// so nothing here has a side that faces the traveller, and nothing here is gold.
internal partial class Stonework
{
    /// <summary>Colour of the hall's floor. Cuts, rosettes and slabs are tones of it.</summary>
    int ground=0x5a556a;

    /// <summary>The castle paved each of its rooms for one use. False leaves the plain slabs.</summary>
    bool Paved(string hall)
    {
        const int w=Rt-L,h=B-T;
        switch(hall){
            case "Gilded Vestibule":
                Lozenges(L,T,w,h,44,28,ground);Border(16,Tone(ground,-9));
                return true;
            case "Gallery of Eyes":
                Parquet(L,T,w,h,ground=dawn?0x8d7062:0x664a47);
                // The boards kept their colour under the frames that once stood here.
                foreach(int x in new[]{20,90,160,320,390,460})Worn(x,T+25,17,7,.10);
                return true;
            case "Armory":
                Slabs(L,T,w,h,ground=dawn?0x7f7370:0x59505d,22);
                foreach(var (x,y,r) in new[]{(92,96,46),(104,214,38),(388,110,42),(372,220,48)}){Worn(x,y,r,r/2,.08);Scrape(x,y,r);}
                return true;
            case "Fountain Garden":
                Slabs(L,T,w,h,ground=dawn?0x867f6c:0x5c5a56,20);
                foreach(int x in new[]{90,390}){Damp(x,T+10,72,30,.17);Damp(x+4,T+8,46,18,.16);}
                Mossed(20);Drifts();
                return true;
            case "Treasury":
                Tiles(L,T,w,h,14,ground);
                foreach(var (x,y,u,v) in new[]{(20,30,58,92),(102,26,120,78),(172,30,148,120),(318,28,342,104),(392,26,372,84),(452,34,428,128)})Dragged(x,y,u,v);
                return true;
            case "Ballroom":
                Slabs(L,T,w,h,ground,24,true);
                foreach(int x in new[]{100,380})Dance(x,146);
                return true;
        }
        return false;
    }
    /// <summary>A band of plain stone along the walls, so that the field has an end.</summary>
    void Border(int wide,int color)
    {
        Slabs(L,T,Rt-L,wide,color,wide);Slabs(L,B-wide,Rt-L,wide,color,wide);
        foreach(int x in new[]{L,Rt-wide})for(int y=T+wide;y<B-wide;y+=wide*2){
            int n=Math.Min(wide*2,B-wide-y),face=Tone(color,Patch(x,y,58,5)+R(3)*3-3);
            Rect(x,y,wide,n,Tone(color,-20));Rect(x,y,wide-1,n-1,face);Rect(x,y,wide-1,1,Tone(face,8));
        }
        Rect(L+wide,T+wide,Rt-L-2*wide,1,Tone(color,-22));Rect(L+wide,T+wide,1,B-T-2*wide,Tone(color,-22));
        Rect(L+wide,B-wide-1,Rt-L-2*wide,1,Tone(color,14));Rect(Rt-wide-1,T+wide,1,B-T-2*wide,Tone(color,14));
    }
    /// <summary>Marble in two tones, set as lying diamonds.</summary>
    void Lozenges(int x,int y,int w,int h,int wide,int high,int color)
    {
        for(int j=y;j<y+h;j++){
            for(int i=x;i<x+w;i+=22)Rect(i,j,Math.Min(22,x+w-i),1,Tone(color,Patch(i/22*22,(j-y)/14*14,60,4)-5));
            int row=(j-y)%high,half=wide*(high/2-Math.Abs(row-high/2))/high;
            if(half<1)continue;
            for(int k=0;k*wide<w+wide;k++){
                int mid=x+k*wide,a=Math.Max(x,mid-half),b=Math.Min(x+w,mid+half),tone=Patch(mid,j/high*high,60,4)+5;
                if(b<=a)continue;
                Rect(a,j,b-a,1,Tone(color,tone));
                Rect(a,j,1,1,Tone(color,row<high/2?tone+9:-17));Rect(b-1,j,1,1,Tone(color,-17));
            }
        }
    }
    /// <summary>Narrow boards that turn a quarter from square to square.</summary>
    void Parquet(int x,int y,int w,int h,int color)
    {
        Rect(x,y,w,h,Tone(color,-20));
        for(int j=0;j*24<h;j++)for(int i=0;i*24<w;i++)for(int k=0;k<4;k++){
            bool flat=((i+j)&1)==0;
            int a=x+i*24+(flat?0:k*6),b=y+j*24+(flat?k*6:0),face=Tone(color,Patch(a,b,70,4)+R(3)*3-3-(flat?0:4));
            int n=Math.Min(flat?23:5,x+w-a),m=Math.Min(flat?5:23,y+h-b);
            if(n<1 || m<1)continue;
            Rect(a,b,n,m,face);Rect(a,b,flat?n:1,flat?1:m,Tone(face,7));
            if(R(7)==0)Rect(a+(flat?4+R(10):2),b+(flat?2:4+R(10)),flat?6:1,flat?1:6,Tone(face,-9));
        }
    }
    void Tiles(int x,int y,int w,int h,int size,int color)
    {
        Rect(x,y,w,h,Tone(color,-17));
        for(int j=y;j<y+h;j+=size)for(int i=x;i<x+w;i+=size){
            int n=Math.Min(size-1,x+w-i),m=Math.Min(size-1,y+h-j),face=Tone(color,Patch(i,j,62,4)+((i-x+j-y)/size%2)*6-4+(R(11)==0?-6:0));
            Rect(i,j,n,m,face);Rect(i,j,n,1,Tone(face,7));Rect(i,j,1,m,Tone(face,4));
            if(R(17)==0)Rect(i+n-3,j+m-2,3,2,Tone(color,-19));
        }
    }
    /// <summary>Stone that many feet have made paler. The joints stay where they are.</summary>
    void Worn(int x,int y,int rx,int ry,double amount)=>Stain(x,y,rx,ry,0xd8c8b4,amount);
    void Damp(int x,int y,int rx,int ry,double amount)=>Stain(x,y,rx,ry,0x10243a,amount);
    void Stain(int x,int y,int rx,int ry,int color,double amount)
    {
        var hue=Hue(color);
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            double d=Math.Sqrt(i*i/(double)(rx*rx)+j*j/(double)(ry*ry))+Cloud(x+i,(y+j)*2,15)*.34;
            if(d<1 && y+j>=T && y+j<B)c.Tint(x+i,y+j,hue,(float)(d<.72?amount:amount*.5));
        }
    }
    /// <summary>Arcs that boots and blades have cut around one spot.</summary>
    void Scrape(int x,int y,int r)
    {
        for(int k=0;k<4;k++){
            double from=R(628)/100.0,far=.6+R(70)/100.0;
            int rx=r*(5+R(5))/10,ry=rx/2;
            for(int i=0;i<rx;i++){
                double a=from+far*i/rx;
                int u=x+(int)(rx*Math.Cos(a)),v=y+(int)(ry*Math.Sin(a));
                Rect(u,v,1,1,Tone(ground,-20));Rect(u,v+1,1,1,Tone(ground,13));
            }
        }
    }
    /// <summary>Two scratches side by side: somebody pulled a chest over the floor.</summary>
    void Dragged(int x,int y,int u,int v)
    {
        foreach(int d in new[]{-8,8}){
            int n=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
            for(int i=0;i<n;i++){
                if((i+d*3+x)%23>17)continue;
                int a=x+d+(u-x)*i/n,b=y+(v-y)*i/n;
                Rect(a,b,1,1,Tone(ground,-19));Rect(a+1,b,1,1,Tone(ground,12));
            }
        }
    }
    // Moss lives in the joints, and more of it where nobody walks.
    void Mossed(int course)
    {
        int moss=dawn?0x6d7a4c:0x47573f;
        for(int i=0;i<150;i++){
            int x=L+R(Rt-L-12),row=1+R((B-T)/course-1),y=T+row*course-1;
            int edge=Math.Min(Math.Min(x-L,Rt-x),Math.Min(y-T,B-y)*2);
            if(edge>46+R(60))continue;
            int n=3+R(9);
            Rect(x,y,n,1,Tone(moss,-14));Rect(x+1,y-1,Math.Max(1,n-3),1,moss);
            if(R(3)==0)Rect(x+n/2,y-2,2,1,Tone(moss,16));
        }
    }
    /// <summary>Leaves that the draught has swept to the foot of the walls.</summary>
    void Drifts()
    {
        int[] leaves={Tone(Leaf,16),Tone(Leaf,-6),0x8a6a4c,0xa8686c};
        foreach(var (x,y,w) in new[]{(-6,264,70),(120,270,52),(352,270,58),(430,266,60),(-10,100,18),(476,206,18),(24,24,30),(428,24,34)})
            for(int i=0;i<w*2/3;i++){
                int u=x+(R(w)+R(w))/2,v=y+R(9)-4;
                if(u<L || u>Rt-4 || v>B-3)continue;
                int hue=leaves[R(4)];
                Rect(u,v+1,3,1,Tone(ground,-30));Rect(u,v,3,1,hue);if(R(2)==0)Rect(u+1,v-1,1,1,Tone(hue,18));
            }
    }
    /// <summary>A round dancing floor: rings of two stones, worn where the pairs turn.</summary>
    void Dance(int x,int y)
    {
        int[] tones={-15,8,-3,10,-8,5};
        int[] size={76,73,58,55,34,31};
        for(int k=0;k<6;k++)for(int j=-size[k]*62/76;j<=size[k]*62/76;j++){
            int ry=size[k]*62/76,r=(int)(size[k]*Math.Sqrt(1-j*j/(double)(ry*ry)));
            // The next ring covers the middle.
            int next=k<5?size[k+1]:0,high=next*62/76,hidden=Math.Abs(j)<high?(int)(next*Math.Sqrt(1-j*j/(double)(high*high))):0;
            for(int i=-r;i<=r;i+=6)if(i<-hidden || i+5>hidden)Rect(x+i,y+j,Math.Min(6,r-i+1),1,Tone(ground,tones[k]+Patch(x+i,y+j,60,3)));
        }
        // The slabs of each ring run out from the middle.
        for(int i=0;i<24;i++){
            double a=i*Math.Tau/24;
            Line(x+(int)(57*Math.Cos(a)),y+(int)(46*Math.Sin(a)),x+(int)(71*Math.Cos(a)),y+(int)(58*Math.Sin(a)),Tone(ground,-12));
            if(i%2==0)Line(x+(int)(35*Math.Cos(a)),y+(int)(28*Math.Sin(a)),x+(int)(53*Math.Cos(a)),y+(int)(43*Math.Sin(a)),Tone(ground,-9));
        }
        Worn(x-4,y+6,48,30,.06);
    }

    // A line cut into the stone. Every door approach stays clear.
    void Inlay(Visit.District d,string style,bool ruined)
    {
        int dark=Tone(ground,-27),lit=Tone(ground,15);
        void Cut(int x,int y,int long_,bool flat)
        {
            for(int i=0;i<long_;){
                int n=Math.Min(ruined?9+R(22):26+R(40),long_-i);
                bool gone=ruined?R(3)==0:R(9)==0;
                if(!gone && flat){Rect(x+i,y,n-1,1,dark);Rect(x+i,y+1,n-1,1,lit);}
                else if(!gone){Rect(x,y+i,1,n-1,dark);Rect(x+1,y+i,1,n-1,lit);}
                // Where the line is worn away, a few chips are left.
                else if(flat)Rect(x+i+n/3,y,3,1,Tone(ground,-14));else Rect(x,y+i+n/3,1,3,Tone(ground,-14));
                i+=n;
            }
        }
        foreach(int y in new[]{28,262}){Cut(16,y,172,true);Cut(292,y,172,true);}
        foreach(int x in new[]{6,472}){Cut(x,38,66,false);Cut(x,186,66,false);}
        foreach(int x in new[]{7,473})foreach(int y in new[]{29,263}){
            switch(style){
                case "keep":
                    for(int k=-7;k<=7;k++){int w=7-Math.Abs(k);Rect(x-w-1,y+k,2*w+3,1,dark);if(w>0){Rect(x-w,y+k,2*w+1,1,Tone(ground,k<0?12:-6));if(w>3)Rect(x-w+3,y+k,2*w-5,1,Tone(ground,-14));}}
                    break;
                case "crypt":
                    for(int i=0;i<44;i++){
                        double a=i*Math.Tau/44;
                        if((i+x)%44 is >7 and <13 || (i+y)%44 is >26 and <30)continue;
                        int u=x+(int)Math.Round(8*Math.Cos(a)),v=y+(int)Math.Round(6*Math.Sin(a));
                        Rect(u,v,1,1,dark);Rect(u,v+1,1,1,lit);
                    }
                    Rect(x-1,y,3,1,dark);
                    break;
                case "abyss":
                    Rect(x-6,y-1,13,1,dark);Rect(x-1,y-5,1,11,dark);Rect(x-6,y,5,1,lit);Rect(x,y-5,1,4,lit);
                    Rect(x+4,y+2,3,2,Tone(ground,-20));Rect(x-7,y+3,2,2,Tone(ground,-20));
                    break;
                case "arms":
                    foreach(int a in new[]{-4,1})foreach(int b in new[]{-4,1}){Rect(x+a,y+b,4,4,dark);Rect(x+a,y+b,3,3,Tone(ground,a+b<-4?12:2));}
                    break;
                default:
                    Rect(x-7,y-2,15,5,dark);Rect(x-2,y-6,5,13,dark);
                    Rect(x-6,y-1,13,3,Tone(ground,6));Rect(x-1,y-5,3,11,Tone(ground,6));Rect(x-6,y-1,13,1,lit);Rect(x-1,y-5,3,1,lit);
                    Rect(x-1,y-1,3,3,Tone(ground,-10));
                    break;
            }
        }
        // Worn sills
        if(d.West!="")for(int i=0;i<9;i++)Rect(L+4+R(40),124+R(42),8+R(9),1,Tone(ground,20));
        if(d.East!="")for(int i=0;i<9;i++)Rect(Rt-54+R(40),124+R(42),8+R(9),1,Tone(ground,20));
    }

    // Old tomb slabs lie flush in the aisles. No two neighbours were cut by the same hand.
    void Ledgers(Visit.Hall h)
    {
        bool seal=h.Guardian!="" || h.Name=="Central Nave",trial=h.Name.StartsWith("Trial");
        int last=-1,shift=Math.Abs(h.X*5+h.Y*3);
        foreach(int x in new[]{52,116,364,428})for(int k=0;k<2;k++){
            if(seal && x is 116 or 364)continue;
            if((x/4+k+h.X+h.Y*3&3)==0)continue;
            // People train here. Only the oldest graves were left in the floor.
            if(trial && (x is 116 or 364 || k==1))continue;
            int kind=(x/64*3+k*2+shift)%5;
            if(kind==last)kind=(kind+1)%5;
            last=kind;
            Tomb(x,k==0?96:178,kind);
        }
    }
    void Tomb(int x,int y,int kind)
    {
        int face=Tone(ground,-7),deep=Tone(ground,-24),lit=Tone(ground,11),line=Tone(ground,-36);
        Rect(x-15,y-1,31,57,line);Rect(x-14,y,29,55,face);Rect(x-14,y,29,1,lit);Rect(x-14,y,1,55,Tone(ground,4));Rect(x+14,y+1,1,54,deep);
        switch(kind){
            case 0:
                // Somebody lies here with folded hands. Feet have taken the face away.
                Rect(x-9,y+4,19,48,deep);Rect(x-8,y+5,17,46,Tone(ground,-13));
                Rect(x-6,y+6,13,5,Tone(ground,-2));Disc(x,y+12,5,6,deep);Disc(x,y+11,4,5,lit);Disc(x+1,y+12,3,3,Tone(ground,2));
                for(int j=0;j<30;j++){int w=j<4?4+j:7-j/9;Rect(x-w-1,y+18+j,2*w+3,1,deep);Rect(x-w,y+18+j,2*w+1,1,Tone(ground,j%7==6?-10:-1));Rect(x-w,y+18+j,2,1,lit);Rect(x+w-1,y+18+j,2,1,Tone(ground,-17));}
                Rect(x-3,y+26,7,3,deep);Rect(x-3,y+25,6,3,lit);
                break;
            case 1:
                // Nobody can read this one any more.
                Rect(x-11,y+3,23,49,Tone(ground,-13));Rect(x-10,y+4,21,47,Tone(ground,-3));
                for(int j=0;j<24;j++){int w=(int)(8*Math.Sqrt(1-(j-12)*(j-12)/145.0));Rect(x-w-1,y+14+j,2*w,1,Tone(ground,4));}
                Rect(x-5,y+46,9,1,Tone(ground,-12));Rect(x-2,y+9,4,1,Tone(ground,-12));
                break;
            case 2:
                // Broken in two. The lower half has sunk a little.
                Rect(x-11,y+3,23,49,Tone(ground,-14));Rect(x-10,y+4,21,47,Tone(ground,-8));
                Rect(x-14,y+30,29,25,Tone(ground,-15));Rect(x-10,y+30,21,21,Tone(ground,-19));
                for(int i=-14,v=y+25;i<=14;i++){v+=R(5)<3?R(3):R(3)-1;v=Math.Clamp(v,y+22,y+35);Rect(x+i,v,1,3,line);Rect(x+i,v-1,1,1,lit);Rect(x+i,v+3,1,y+36-v>3?y+33-v:1,Tone(ground,-17));}
                Rect(x+4,y+34,6,4,line);Rect(x+4,y+34,5,3,Tone(ground,-4));
                break;
            case 3:
                // A border cut like a rope, and one flower.
                for(int j=2;j<53;j+=4){foreach(int a in new[]{-12,10}){Rect(x+a,y+j,3,3,deep);Rect(x+a,y+j,2,2,Tone(ground,3));}}
                for(int i=-8;i<9;i+=4)foreach(int b in new[]{2,50}){Rect(x+i,y+b,3,3,deep);Rect(x+i,y+b,2,2,Tone(ground,3));}
                for(int i=0;i<6;i++){double a=i*Math.Tau/6;Disc(x+(int)Math.Round(5*Math.Sin(a)),y+27-(int)Math.Round(6*Math.Cos(a)),2,2,deep);Rect(x+(int)Math.Round(5*Math.Sin(a))-1,y+26-(int)Math.Round(6*Math.Cos(a)),2,2,lit);}
                Disc(x,y+27,2,2,lit);
                break;
            default:
                // A soldier's grave: his sword, point down.
                Rect(x-11,y+3,23,49,Tone(ground,-14));Rect(x-10,y+4,21,47,Tone(ground,-6));
                Rect(x-1,y+9,4,35,deep);Rect(x-1,y+9,1,34,lit);Rect(x,y+9,1,33,Tone(ground,5));
                Rect(x-7,y+17,15,4,deep);Rect(x-7,y+16,14,2,lit);Rect(x-2,y+6,5,4,deep);Rect(x-2,y+6,3,2,lit);
                break;
        }
    }
    /// <summary>Lids of small vaults, flush with the floor, in rows.</summary>
    void Lids()
    {
        for(int j=0;j<5;j++)for(int i=0;i<8;i++){
            int x=108+i*34,y=82+j*28,tone=Patch(x,y,60,3);
            Rect(x-1,y-1,27,19,Tone(ground,-26));Rect(x,y,25,17,Tone(ground,tone+4));Rect(x,y,25,1,Tone(ground,16));Rect(x,y+16,25,1,Tone(ground,-12));
            Rect(x+2,y+3,21,11,Tone(ground,tone-5));Rect(x+2,y+13,21,1,Tone(ground,12));
            // Each has one worn ring to lift it by.
            Ellipse(x+12,y+8,3,2,Tone(ground,-28));Rect(x+11,y+5,3,1,Tone(ground,14));
            if((i*5+j*3)%11==0)Line(x+17,y+1,x+22,y+15,Tone(ground,-24));
        }
    }
    void Workshop()
    {
        // Old runs of metal in the floor, from one shallow basin to the next. They went dull and cold long ago,
        // so that nothing here looks like the ground of a blow.
        int dull=dawn?0x6b7d80:0x4a5a63,run=Blend(ground,dull,.55),edge=Tone(ground,-14);
        void Channel(int x,int y,int u,int v){Line(x,y,u,v,edge,4);Line(x,y,u,v,run,2);Line(x,y-1,u,v-1,Tone(run,-9));}
        Ellipse(240,146,93,57,Tone(ground,-15),2);Ellipse(240,147,93,57,Tone(ground,8));
        for(int i=0;i<3;i++){
            double a=i*Math.Tau/3,b=a+Math.Tau/3;
            Channel(240+(int)(86*Math.Sin(a)),146-(int)(51*Math.Cos(a)),240+(int)(86*Math.Sin(b)),146-(int)(51*Math.Cos(b)));
        }
        for(int i=0;i<3;i++){
            double a=i*Math.Tau/3;
            int x=240+(int)(86*Math.Sin(a)),y=146-(int)(51*Math.Cos(a));
            Disc(x,y,11,7,Blend(ground,dull,.4));Ellipse(x,y,11,7,edge);
        }
        // Rings where something hot stood, and spills that did not come out.
        foreach(var (x,y,r) in new[]{(76,96,11),(92,104,8),(396,214,12),(420,92,9),(118,222,9)}){Ellipse(x,y,r,r*2/3,Tone(ground,-27),2);Ellipse(x+1,y+1,r-3,r*2/3-2,Tone(ground,-13));Damp(x,y,r+7,r*2/3+5,.13);}
        foreach(var (x,y,hue) in new[]{(58,206,0x4a7a70),(436,150,0x6a4a7a),(330,232,0x4a7a70),(150,70,0x7a5040)}){Stain(x,y,22,11,hue,.24);Stain(x+15,y+6,9,5,hue,.2);}
    }
    /// <summary>A shaft under bars. One course of its wall shows below the rim.</summary>
    void Grate(int x,int y)
    {
        Rect(x-28,y-3,56,44,Tone(ground,-40));Rect(x-27,y-2,54,42,Tone(ground,3));Rect(x-27,y-2,54,1,Tone(ground,18));Rect(x-27,y-2,1,42,Tone(ground,14));
        for(int i=-27+18;i<27;i+=18){Rect(x+i,y-2,1,3,Tone(ground,-28));Rect(x+i,y+37,1,3,Tone(ground,-28));}
        Rect(x-24,y+1,48,36,0x07080f);
        for(int i=0;i<48;i+=12){Rect(x-24+i,y+2,11,6,0x262d3c);Rect(x-24+i,y+2,11,1,0x3f495c);Rect(x-24+i+(i%24==0?5:0),y+9,10,5,0x151a26);Rect(x-24+i,y+15,11,4,0x0d1019);}
        Rect(x-24,y+36,48,1,Tone(ground,26));
        foreach(int v in new[]{y+11,y+25}){Rect(x-24,v,48,4,0x171926);Rect(x-24,v,48,3,Slate);Rect(x-24,v,48,1,0x8b8f98);}
        for(int i=-20;i<22;i+=8){Rect(x+i,y+1,4,36,0x171926);Rect(x+i,y+1,3,36,Slate);Rect(x+i,y+1,1,36,0xa0a4ac);Rect(x+i+2,y+1,1,36,0x3c3c4e);}
        foreach(int a in new[]{-26,23})foreach(int b in new[]{-1,36}){Rect(x+a,y+b,3,3,0x171926);Rect(x+a,y+b,2,2,0x9298a0);}
    }
    /// <summary>The weave of the dinner hall, in the blue of the archive.</summary>
    void Woven(int x,int y,int right,int bottom,int hue)
    {
        Rect(x-1,y-1,right-x+3,bottom-y+3,Tone(hue,-62));
        // Only a few threads of colour, so each is mixed once.
        var threads=new Color?[128];
        for(int j=y;j<bottom;j++)for(int i=x;i<right;i++){
            int e=Math.Min(Math.Min(i-x,right-1-i),Math.Min(j-y,bottom-1-j)),tone;
            if(e<2)tone=-44;else if(e<4)tone=30;else if(e<7)tone=-30;else if(e<8)tone=16;
            else{
                int u=((i-(x+right)/2)%34+51)%34-17,v=((j-(y+bottom)/2)%34+51)%34-17,leaf=Math.Abs(u)+Math.Abs(v);
                tone=leaf is 16 or 17?20:leaf is >7 and <10?13:leaf<3?26:leaf<8?-9:0;
                tone+=Cloud(i,j,90)>.6?7:0;
            }
            tone-=j%3==0?4:0;
            c.SetPixel(i,j,threads[tone+64]??=Hue(Tone(hue,tone)));
        }
        for(int j=y;j<bottom;j+=2){Rect(x-4,j,4,1,Tone(hue,34));Rect(right,j,4,1,Tone(hue,10));}
    }
}
