using System;
using System.Runtime.CompilerServices;

/// <summary>Walls, floor and doors that every hall of one site shares.</summary>
/// <param name="Face">Upper wall: log, brick, block, plank, earth or ice.</param>
/// <param name="Ground">Floor: flag, slab, plate, plank or earth.</param>
/// <param name="Edge">What gathers along the walls.</param>
internal sealed record HallStone(int Wall,int Floor,int Trim,int Light,string Face,string Ground,string Edge)
{
    // Below the first rooms the Foundry stops being a building.
    internal static HallStone For(Visit visit)=>visit.Temple.Door!="mines"?For(visit.Temple.Door):For(visit.Progress.Area switch{
        "mines/2" or "mines/3" or "mines/4"=>"flesh","mines/5" or "mines/6" or "mines/7"=>"night",_=>"mines"});
    internal static HallStone For(string door)=>door switch{
        "grove"=>new(0x5c4a38,0x3c4d43,0x7a7850,0x97d68a,"log","flag","root"),
        "thorncourt"=>new(0x47503f,0x45414d,0x85505f,0xb7d98a,"block","slab","thorn"),
        "mines"=>new(0x5e444a,0x493d45,0x8f6044,0xf58950,"brick","slab","rubble"),
        "flesh"=>new(0x6e2f38,0x3a222b,0x8f6044,0xff7a58,"brick","slab",""),
        "night"=>new(0x2a2140,0x2a2438,0x7a6078,0xa88cff,"brick","slab",""),
        "crucible"=>new(0x6b4038,0x453a41,0xa5603e,0xff8a48,"brick","plate","ember"),
        "undertow"=>new(0x365860,0x2c474e,0x6f9088,0x6cd1cc,"block","flag","weed"),
        "blackwake"=>new(0x57453d,0x55443b,0x8d8262,0x6cd1cc,"plank","plank","weed"),
        "tomb"=>new(0x8a6a4a,0x6c5143,0xb48e5a,0xf1c27a,"block","slab","sand"),
        "khepra"=>new(0x574460,0x5c4742,0xb8934e,0xf1c27a,"block","slab","sand"),
        "glacier"=>new(0x56789a,0x3e5672,0x93b6cc,0xa9d8ff,"ice","slab","snow"),
        "crystalabyss"=>new(0x3c4a78,0x303d5c,0x6a9dbb,0x92cfff,"ice","flag","crystal"),
        "gardens"=>new(0x69637a,0x4b475a,0xa69674,0xb9c4ff,"block","slab","ivy"),
        "keep"=>new(0x5a566c,0x494357,0xb8934f,0xc79bff,"block","slab","banner"),
        "armory"=>new(0x4f5b68,0x3c454f,0xa5966a,0xa9c4e0,"block","slab",""),
        _=>new(0x5e4636,0x574337,0x8f6d4a,0xf0b070,"earth","earth","root")
    };
}

internal sealed partial class RiverPaint
{
    // Floor corners follow Arena. The outer rows of the window are the wall tops.
    const int L=Arena.Left,T=Arena.Top,R=Arena.Right,B=Arena.Bottom,Crown=T-41;

    internal RiverPaint Shell(Visit visit)
    {
        var s=HallStone.For(visit);
        var d=visit.Current;
        int dark=Shade(s.Wall,-62),cap=Shade(s.Wall,-44);
        Rect(View.Left,View.Top,View.Width,View.Height,dark);
        Floor(s);
        // Tops of the four walls, seen from above.
        Cap(View.Left,View.Top,View.Width,Crown-View.Top,cap,false);
        for(int i=0;i<2;i++){
            Cap(View.Left+21*i,Crown,21,View.Bottom-Crown,cap,true);
            Cap(R+22+21*i,Crown,21,View.Bottom-Crown,cap,true);
        }
        Cap(L-22,B+5,R-L+44,20,cap,false);
        Rect(View.Left,B+25,View.Width,View.Bottom-B-25,dark);
        for(int x=View.Left;x<View.Right;x+=19+Next(12)){
            Rect(x,B+26,11+Next(12),4,Shade(dark,9));Rect(x+6,B+33,9+Next(9),3,Shade(dark,5));
        }
        Rect(View.Left,B+25,View.Width,1,Shade(dark,-14));
        UpperWall(s);
        // The left wall turns its face from the light. The right wall catches it.
        for(int y=T-41;y<B+5;y++){
            int block=(y+400)/17%2*4;
            Rect(L-22,y,1,1,Shade(s.Wall,34));Rect(L-21,y,21,1,Shade(s.Wall,-48+block));
            Rect(R+1,y,21,1,Shade(s.Wall,-10+block));Rect(R+21,y,1,1,Shade(s.Wall,38));
            if((y+400)%17==0){Rect(L-21,y,21,1,Shade(s.Wall,-62));Rect(R+1,y,20,1,Shade(s.Wall,-34));}
        }
        Rect(L-6,T,6,B-T+5,Shade(s.Trim,-88));Rect(L-1,T,1,B-T+5,Shade(s.Trim,-60));
        Rect(R+1,T,6,B-T+5,Shade(s.Trim,-46));Rect(R+1,T,1,B-T+5,Shade(s.Trim,-14));
        // Near wall: only its lit lip and top are in view.
        Rect(L-22,B+1,R-L+44,1,Shade(s.Wall,-66));
        Rect(L-22,B+2,R-L+44,3,Shade(s.Trim,-22));Rect(L-22,B+2,R-L+44,1,Shade(s.Trim,24));
        PaintBody(s,visit);
        // Shadow of the upper and left walls. A broken far edge keeps it soft.
        for(int x=L;x<=R;x++){
            int reach=13+(x/9*5+x/23*3)%4;
            for(int y=T;y<T+reach+6;y++)Dim(x,y,y<T+3?.62:y<T+reach?.42:.2);
        }
        for(int y=T+13;y<=B;y++){
            int reach=11+(y/8*5+y/21*3)%4;
            for(int x=L;x<L+reach+5;x++)if(y>T+19 || x>L+reach)Dim(x,y,x<L+2?.55:x<L+reach?.36:.16);
        }
        Borders(s);
        Door(s,visit,d.North,0);Door(s,visit,d.South,1);Door(s,visit,d.West,2);Door(s,visit,d.East,3);
        return this;
    }

    partial void PaintBody(HallStone s,Visit visit);

    // Coping stones. A long wall is split across its length.
    void Cap(int x,int y,int w,int h,int c,bool upright)
    {
        Rect(x,y,w,h,Shade(c,-30));
        for(int a=0;a<(upright?h:w);){
            int len=23+Next(17);
            int u=upright?x:x+a,v=upright?y+a:y,p=upright?w:Math.Min(len,w-a),q=upright?Math.Min(len,h-a):h;
            int tone=Shade(c,Next(9)-4);
            Rect(u,v,p-1,q-1,tone);
            Rect(u,v,p-1,1,Shade(tone,17));Rect(u,v,1,q-1,Shade(tone,9));
            Rect(u,v+q-3,p-1,2,Shade(tone,-11));
            if(Next(3)==0){int k=u+3+Next(Math.Max(1,p-12));Rect(k,v+4,6,1,Shade(tone,-16));Rect(k+4,v+5,5,1,Shade(tone,-16));}
            a+=len;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Floor(HallStone s)
    {
        int c=s.Floor,x0=L-2,w=R-L+4;
        if(s.Ground=="earth"){
            Rect(x0,T,w,B-T+4,c);
            for(int i=0;i<150;i++)Disc(L+Next(R-L),T+Next(B-T),9+Next(22),3+Next(6),Shade(c,Next(11)-6));
            for(int i=0;i<150;i++){int x=L+Next(R-L),y=T+Next(B-T);Rect(x,y,3+Next(3),2,Shade(c,-17));Rect(x,y-1,3,1,Shade(c,19));}
            return;
        }
        Rect(x0,T,w,B-T+4,Shade(c,-20));
        if(s.Ground=="plank"){
            for(int y=T;y<B+4;y+=11)for(int x=x0-Next(70);x<x0+w;){
                int len=70+Next(80),tone=Shade(c,Next(13)-6),from=Math.Max(x,x0),to=Math.Min(x+len,x0+w)-1;
                if(to>from){
                    Rect(from,y,to-from,10,tone);Rect(from,y,to-from,1,Shade(tone,13));Rect(from,y+9,to-from,1,Shade(tone,-12));
                    for(int j=0;j<3;j++){int a=from+4+Next(Math.Max(1,to-from-26));Rect(a,y+3+j*2,8+Next(14),1,Shade(tone,-8));}
                    Rect(from+2,y+4,2,2,Shade(tone,-28));Rect(to-4,y+4,2,2,Shade(tone,-28));
                }
                x+=len;
            }
            return;
        }
        int row=s.Ground=="plate"?33:s.Ground=="slab"?27:18;
        for(int y=T,n=0;y<B+4;n++){
            int h=Math.Min(B+4-y,s.Ground=="flag"?row-3+Next(7):row);
            for(int x=x0-(s.Ground=="flag"?Next(20):n%2*row*3/4);x<x0+w;){
                int len=s.Ground=="flag"?21+Next(25):s.Ground=="plate"?66:row*3/2;
                int a=Math.Max(x,x0),q=Math.Min(x+len,x0+w)-a-1,tone=Shade(c,Next(11)-5);
                x+=len;
                if(q<2)continue;
                Rect(a,y,q,h-1,tone);
                Rect(a,y,q,1,Shade(tone,11));Rect(a,y,1,h-1,Shade(tone,6));
                Rect(a,y+h-2,q,1,Shade(tone,-8));
                if(s.Ground=="plate"){
                    foreach(int u in new[]{a+3,a+q-5})foreach(int v in new[]{y+3,y+h-6}){Rect(u,v,2,2,Shade(tone,-20));Rect(u,v,1,1,Shade(tone,26));}
                    continue;
                }
                // Worn corners and a few old cracks.
                if(Next(3)==0)Rect(a,y,2,2,Shade(c,-20));
                if(Next(4)==0)Rect(a+q-2,y+h-3,2,2,Shade(c,-20));
                if(Next(15)==0 && q>16)for(int j=0,u=a+5+Next(q-12);j<h-3;j++){
                    Rect(u,y+j,1,1,Shade(tone,-20));Rect(u+1,y+j,1,1,Shade(tone,8));
                    if(Next(2)==0)u+=Next(3)-1;
                }
            }
            y+=h;
        }
        // An inset course frames the calm middle.
        void Strip(int x,int y,int w,int h){Rect(x,y,w,h,Shade(c,-27));Rect(x+1,y+1,w-2,h-2,Shade(c,-7));Rect(x+1,y+1,w-2,1,Shade(c,15));}
        int a0=L+27,b0=T+31,a1=R-27,b1=B-23;
        Strip(a0,b0,a1-a0,6);Strip(a0,b1-6,a1-a0,6);Strip(a0,b0+5,6,b1-b0-10);Strip(a1-6,b0+5,6,b1-b0-10);
        foreach(int x in new[]{a0,a1-6})foreach(int y in new[]{b0,b1-6}){
            Rect(x-4,y-4,14,14,Shade(c,-30));Rect(x-3,y-3,12,12,Shade(s.Trim,-52));Rect(x-3,y-3,12,1,Shade(s.Trim,-20));Rect(x,y,6,6,Shade(s.Trim,-34));Rect(x,y,6,1,Shade(s.Trim,-8));
        }
    }

    void UpperWall(HallStone s)
    {
        int y0=Crown,h=T-Crown,c=s.Wall;
        Rect(L-22,y0,R-L+44,h,Shade(c,-40));
        int left=L-1,right=R+1;
        // Tone falls from the lit crown to the dark foot.
        int Tone(int y)=>y<y0+13?9:y<y0+27?0:-13;
        if(s.Face=="log"){
            for(int x=left;x<right;){
                int w=9+Next(6);
                for(int y=y0;y<T;y++){
                    int t=Shade(c,Tone(y));
                    Rect(x,y,w,1,t);Rect(x,y,1,1,Shade(t,-34));Rect(x+1,y,2,1,Shade(t,20));Rect(x+w-3,y,3,1,Shade(t,-17));
                }
                for(int j=0;j<4;j++)Rect(x+3+Next(w-6),y0+4+Next(h-16),1,5+Next(7),Shade(c,-24));
                if(Next(5)==0){int b=y0+11+Next(14);Disc(x+w/2,b,3,4,Shade(c,-34));Disc(x+w/2,b,1,2,Shade(c,8));}
                x+=w;
            }
        }else if(s.Face=="earth"){
            for(int y=y0;y<T;y++)Rect(left,y,right-left,1,Shade(c,Tone(y)));
            for(int i=0;i<95;i++){
                int x=left+Next(right-left),y=y0+4+Next(h-10),r=3+Next(6);
                Disc(x,y,r,2+r/3,Shade(c,Tone(y)-15));Disc(x-1,y-1,r-1,1+r/3,Shade(c,Tone(y)+Next(14)));Rect(x-r/2,y-1-r/3,r,1,Shade(c,Tone(y)+25));
            }
        }else if(s.Face=="ice"){
            for(int x=left;x<right;){
                int w=17+Next(19),lean=Next(9)-4;
                for(int y=y0;y<T;y++){
                    int t=Shade(c,Tone(y)),k=(y-y0)*lean/h;
                    Rect(x,y,w,1,Shade(t,-7));Rect(x,y,w/2+k,1,Shade(t,10));Rect(x,y,1,1,Shade(t,-30));Rect(x+w/2+k,y,1,1,Shade(t,40));
                }
                Line(x+4,y0+7+Next(9),x+w/3,y0+3,Shade(c,58));
                x+=w;
            }
        }else{
            int row=s.Face=="brick"?7:s.Face=="plank"?8:13;
            for(int y=y0,n=0;y<T;y+=row,n++)for(int x=left-(s.Face=="plank"?Next(60):n%2*row);x<right;){
                int len=s.Face=="brick"?15+Next(4):s.Face=="plank"?55+Next(60):23+Next(15);
                int a=Math.Max(x,left),q=Math.Min(x+len,right)-a-1,v=Math.Min(row,T-y),t=Shade(c,Tone(y)+Next(13)-6);
                x+=len;
                if(q<1)continue;
                Rect(a,y,q,v-1,t);Rect(a,y,q,1,Shade(t,18));Rect(a,y,1,v-1,Shade(t,9));Rect(a,y+v-2,q,1,Shade(t,-13));
                if(s.Face=="block" && Next(4)==0)Rect(a+q-3,y+v-4,3,2,Shade(t,-24));
                if(s.Face=="plank")for(int j=0;j<2;j++)Rect(a+Next(Math.Max(1,q)),y+3+j*2,4,1,Shade(t,-10));
            }
        }
        // Crown moulding and a projecting foot course.
        Rect(left,y0-2,right-left,1,Shade(s.Trim,34));Rect(left,y0-1,right-left,3,Shade(s.Trim,-4));
        Rect(left,y0+2,right-left,1,Shade(s.Trim,-52));Rect(left,y0+3,right-left,2,Shade(c,-34));
        Rect(left,T-6,right-left,1,Shade(s.Trim,8));Rect(left,T-5,right-left,4,Shade(s.Trim,-42));Rect(left,T-1,right-left,1,Shade(s.Trim,-84));
        // Piers divide the wall. Each throws a short shadow to its right.
        foreach(int x in new[]{L+5,79,157,309,387,R-19}){
            Dusk(x+14,y0+3,8,h-9,.38);
            for(int y=y0-3;y<T;y++){
                int t=Shade(s.Wall,Tone(y)+9);
                Rect(x,y,14,1,t);Rect(x,y,2,1,Shade(t,27));Rect(x+10,y,4,1,Shade(t,-22));
            }
            Rect(x-2,y0-4,18,1,Shade(s.Trim,46));Rect(x-2,y0-3,18,5,s.Trim);Rect(x-2,y0+2,18,1,Shade(s.Trim,-60));
            Rect(x-2,T-9,18,1,Shade(s.Trim,28));Rect(x-2,T-8,18,8,Shade(s.Trim,-24));Rect(x-2,T,18,2,Shade(s.Trim,-72));
        }
    }

    // Growth, dust and rubble stay near the walls and leave the doors free.
    void Borders(HallStone s)
    {
        bool Free(int x,int y)=>Math.Abs(x-240)>42 && Math.Abs(y-145)>36;
        (int,int) Spot(int depth){
            for(;;){
                int x=L+4+Next(R-L-8),y=T+4+Next(B-T-6);
                int edge=Math.Min(Math.Min(x-L,R-x),Math.Min(y-T,B-y));
                if(edge<depth && Free(x,y))return(x,y);
            }
        }
        if(s.Edge is "sand" or "snow"){
            int c=s.Edge=="sand"?0xb58a58:0x9fc0d8;
            int High(int i,int middle,int reach){
                double wave=3+3*Math.Sin(i*.061+seed)+2*Math.Sin(i*.17);
                double corner=Math.Max(0,Math.Abs(i-middle)-reach)*.2;
                return Math.Abs(i-middle)<44?0:(int)(wave+corner);
            }
            for(int x=L;x<=R;x++){
                int h=High(x,240,170);
                if(h<=0)continue;
                Rect(x,T,1,h,Shade(c,-40));Rect(x,T+h-2,1,2,Shade(c,-22));
                h=High(x+91,331,180);
                Rect(x,B-h,1,h+1,c);Rect(x,B-h,1,1,Shade(c,24));
            }
            for(int y=T;y<=B;y++){
                int w=High(y+31,176,60);
                if(w<=0)continue;
                Rect(L,y,w,1,Shade(c,-32));Rect(L+w,y,1,1,Shade(c,-8));
                Rect(R-w,y,w+1,1,Shade(c,-6));Rect(R-w,y,1,1,Shade(c,26));
            }
        }
        for(int i=0;i<34;i++){
            var (x,y)=Spot(26);
            switch(s.Edge){
                case "root":
                    if(i<13)Root(x<240?L:R,y,x<240?1:-1,22+Next(34),s.Wall);
                    else Moss(x,y,s.Ground=="earth"?0x6b5a38:0x4f6a44);
                    break;
                case "ivy":if(i%2==0)Moss(x,y,0x4d6350);break;
                case "thorn":
                    if(i<14)Root(x<240?L:R,y,x<240?1:-1,20+Next(26),0x5a4250);
                    else if(i<24)Moss(x,y,0x4c6146);
                    else{Ground(x+1,y+1,4,2);Disc(x,y-2,3,3,0x8d3c59);Rect(x-2,y-4,3,2,0xd57f94);Rect(x,y-2,1,1,0xf5cf7e);}
                    break;
                case "weed":
                    if(i<9 && y>T+18 && y<B-6)Puddle(Math.Clamp(x,L+27,R-27),y,13+Next(11));
                    else Moss(x,y,0x3f6f5c);
                    break;
                case "crystal":
                    if(i%2==0 && y>T+22)Crystal(x,y,9+Next(13),i%4==0?0x6cc6dc:0x7f86d8);
                    break;
                case "ember":case "rubble":
                    Rubble(x,y,i%6==0?s.Trim:s.Wall);
                    if(s.Edge=="ember" && i%3==0)Rect(x+3,y,2,1,0xffa04c);
                    break;
                case "banner":case "":if(i<9)Rubble(x,y,s.Wall);break;
            }
        }
        if(s.Edge is "root" or "ivy" or "thorn")
            for(int x=L+9;x<R;x+=19+Next(31))if(Math.Abs(x-240)>38)Ivy(x,Crown-Next(6),14+Next(25));
        if(s.Edge=="weed")
            for(int x=L;x<R;x++)if((x/3*7+x/11)%5<3)Rect(x,T-9-(x/7*3)%5,1,3+(x/7*3)%5,Shade(0x3f6f5c,x%3*6-6));
        if(s.Edge is "snow" or "crystal")
            for(int x=L+3;x<R;x+=5+Next(8)){int h=3+Next(9);for(int j=0;j<h;j++)Rect(x+j/4,Crown+3+j,Math.Max(1,(h-j)/3),1,j<2?0xd8f2ff:0x9fd0ea);}
        if(s.Edge=="banner")foreach(int x in new[]{37,118,348,428})Pennant(x,Crown+4,0x5a3a78,s.Trim);
    }
    void Root(int x,int y,int d,int length,int color)
    {
        double lift=(Next(9)-4)*.05;
        for(int layer=0;layer<3;layer++)for(int i=0;i<length;i++){
            int a=x+d*i,b=y+(int)(Math.Sin(i*.19+y)*3+i*lift),w=1+(length-i)*5/length;
            if(layer==0)Dusk(a+1,b+w,2,2,.4);
            else if(layer==1)Rect(a,b,1,w,Shade(color,-34));
            else{Rect(a,b,1,Math.Max(1,w-2),Shade(color,6));Rect(a,b,1,1,Shade(color,30));}
        }
    }
    void Moss(int x,int y,int c)
    {
        for(int j=0;j<5;j++){
            int a=x+Next(15)-7,b=y+Next(7)-3;
            Disc(a,b,3+Next(3),2,Shade(c,-20));Disc(a,b-1,2+Next(2),1,c);Rect(a-1,b-2,2,1,Shade(c,28));
        }
    }
    void Puddle(int x,int y,int w)
    {
        Disc(x,y,w,5,Shade(0x3a5f6a,-34));Disc(x+1,y+1,w-2,4,0x3f6672);Disc(x+w/3,y+1,w/2,2,0x4f7c86);
        Rect(x-w/2,y-2,w/2,1,0x9cc6c6);Rect(x+2,y+3,w/3,1,0x77a5aa);
    }
    void Rubble(int x,int y,int c)
    {
        for(int j=0;j<2+Next(3);j++){
            int a=x+Next(13)-6,b=y+Next(6)-3,w=3+Next(5);
            Dusk(a+1,b+w/2,w+2,2,.42);
            Rect(a,b-w/3,w,w/2+2,Shade(c,-30));Rect(a,b-w/3,w-1,w/2+1,Shade(c,-4));Rect(a,b-w/3,w-2,1,Shade(c,30));
        }
    }
    void Crystal(int x,int y,int h,int c)
    {
        Ground(x+2,y,8,3);
        for(int d=-1;d<=1;d++){
            int tall=d==0?h:h*2/3,w=d==0?3:2;
            for(int j=0;j<tall;j++){
                int a=x+d*4+d*j/4,half=Math.Min(w,(tall-j+1)/2);
                Rect(a-half,y-j,half,1,Shade(c,28));Rect(a,y-j,half+1,1,Shade(c,-32));
                if(j>2 && j<tall-3)Rect(a-1,y-j,1,1,0xe4fbff);
            }
        }
        Wash(x,y-h/3,17,12,c,.2);
    }
    void Pennant(int x,int y,int c,int trim)
    {
        Dusk(x+3,y+3,15,29,.4);
        Rect(x-2,y-1,19,3,Shade(trim,-10));Rect(x-2,y-1,19,1,Shade(trim,36));
        for(int j=0;j<30;j++){
            int cut=Math.Max(0,j-23);
            for(int i=0;i<15;i++)if(j<24 || Math.Abs(i-7)>=cut)
                Rect(x+i,y+2+j,1,1,i is 0 or 14?Shade(trim,-12):Shade(c,i%5==1?18:i%5==4?-16:0));
        }
        for(int j=0;j<4;j++){Rect(x+7-j,y+9+j,1+2*j,1,trim);Rect(x+4+j,y+13+j,7-2*j,1,Shade(trim,-26));}
    }

    // Side 0 is north, 1 south, 2 west and 3 east.
    // Three short cuts from a hunter's knife, low on the wall. Nothing else gives the room away.
    void OldMarks(int side)
    {
        int d=side==2?1:-1,x=side==2?L-13:R+13;
        for(int i=0;i<3;i++){
            int y=137+i*6;
            Line(x,y+2,x+d*8,y,0x241a1c,2);Line(x,y+1,x+d*8,y-1,0xb59a78);
        }
    }
    // Pale dry roots over a wall. The colour is the same as the brambles that burn.
    void DryRoots(int side)
    {
        int x=side==2?L+3:side==3?R-3:240,y=side==0?T-12:side==1?B-1:145;
        bool across=side<2;
        for(int i=0;i<34;i++){
            int a=x+(across?Next(56)-28:Next(9)-4),b=y+(across?Next(12)-7:Next(56)-28);
            Disc(a,b,4,3,0x2c1c22);Disc(a,b-1,3,2,Shade(0x7a5a3c,Next(26)-12));
        }
        for(int i=0;i<7;i++){
            int a=x+(across?i*9-28:Next(7)-6),b=y+(across?Next(7)-4:i*9-28),u=a+(across?14:7),v=b+(across?5:12);
            Line(a,b,u,v,Ink,4);Line(a,b,u,v,0xb07a52,2);Rect(u,v-3,1,3,0xead8b0);
        }
        for(int i=0;i<3;i++){int a=x+(across?i*17-17:0),b=y+(across?-1:i*17-17);Disc(a,b,2,2,0x4a1230);Rect(a-1,b-1,2,2,0xc0344e);}
    }
    void Door(HallStone s,Visit visit,string id,int side)
    {
        if(id=="")return;
        if(visit.Hidden(id)){if(visit.Temple.Door is "mines" or "tomb")return;if(visit.Marked(id))OldMarks(side);else DryRoots(side);return;}
        bool open=visit.PassageOpen(id),outside=id==visit.Temple.Door;
        int sill=Shade(s.Floor,20),frame=Shade(s.Trim,2),night=0x0d0d1a;
        int sun=outside?visit.Progress.Blessed?0xffe9b0:0x9fb6c4:s.Light;
        void Stone(int x,int y,int w,int h,int c){
            Rect(x,y,w,h,Shade(c,-58));Rect(x,y,w-1,h-1,c);Rect(x,y,w-1,1,Shade(c,34));Rect(x,y,1,h-1,Shade(c,20));
            Rect(x+w-3,y+1,2,h-2,Shade(c,-24));
        }
        void Lock(int x,int y){
            Rect(x-7,y-7,15,16,Ink);Rect(x-6,y-6,13,14,0x8f4a2c);Rect(x-6,y-6,13,2,0xffc870);Rect(x-6,y-6,2,14,0xd98a48);
            Disc(x,y,2,2,Ink);Rect(x,y,1,5,Ink);
        }
        if(side<2){
            int y=side==0?Crown+5:B+1,h=side==0?T-y:View.Bottom-y;
            Rect(213,y,54,h,night);
            // Steps lead out of the light.
            for(int i=0;i<5;i++){
                int b=side==0?T-6-i*7:B+2+i*7,fade=outside?-8-i*4:-34-i*13;
                if(!open)fade-=22;
                Rect(217+i*(side==0?2:0),b,46-i*(side==0?4:0),6,Shade(s.Floor,fade));
                Rect(217+i*(side==0?2:0),b,46-i*(side==0?4:0),1,Shade(s.Floor,fade+22));
            }
            if(outside)Wash(240,side==0?y+8:View.Bottom-4,44,30,sun,.5);
            if(!open){
                // Oak leaves, iron straps and a bright lock read at a glance.
                for(int i=0;i<8;i++){
                    int x=214+i*7-(i>3?1:0)+1,t=Shade(0x7a4030,i%2*7);
                    Rect(x,y,6,h,t);Rect(x,y,1,h,Shade(t,28));Rect(x+5,y,1,h,Shade(t,-34));
                }
                foreach(int b in new[]{y+5,y+Math.Min(h,34)-9}){Rect(214,b,52,4,0x38333f);Rect(214,b,52,1,0x8d8791);for(int i=0;i<6;i++)Rect(218+i*9,b+1,2,2,0xd9a45c);}
                Lock(240,y+Math.Min(h,34)/2+1);
            }
            Stone(205,y-(side==0?6:3),10,h+(side==0?6:3),frame);Stone(265,y-(side==0?6:3),10,h+(side==0?6:3),frame);
            if(side==0){
                Stone(203,y-10,74,8,frame);Stone(233,y-12,14,12,Shade(s.Trim,18));
                Rect(215,y-2,50,2,night);Dusk(215,y,50,open?6:3,.5);
                Rect(209,T,62,4,sill);Rect(209,T,62,1,Shade(sill,20));Rect(209,T+4,62,1,Shade(s.Floor,-34));
                if(open)Wash(240,T+8,38,17,sun,outside?.4:.16);
            }else{
                Rect(213,B-2,54,4,sill);Rect(213,B-2,54,1,Shade(sill,20));
                if(open)Wash(240,B-3,38,17,sun,outside?.4:.16);
            }
            return;
        }
        int d=side==2?-1:1,edge=side==2?L-1:R+1,outer=side==2?View.Left:edge;
        int span=side==2?edge-View.Left+1:View.Right-edge;
        // A cut through the side wall. Its far end wall shows a lit front face.
        Rect(outer,97,span,79,night);
        for(int i=0;i<6;i++){
            int w=11,x=side==2?edge-10-i*w:edge+i*w,fade=-24-i*13-(open?0:20);
            Rect(x,122,w-1,51,Shade(s.Floor,fade));Rect(x,122,w-1,1,Shade(s.Floor,fade+16));Rect(x,122,1,51,Shade(s.Floor,fade+12));
        }
        for(int j=0;j<24;j+=8)for(int x=outer-j;x<outer+span;x+=21){
            int a=Math.Max(outer,x),q=Math.Min(x+20,outer+span)-a;
            int t=Shade(s.Wall,(j==0?10:j==8?0:-14)-Math.Abs(a-edge)/2);
            Rect(a,97+j,q,7,t);Rect(a,97+j,q,1,Shade(t,18));
        }
        Dusk(outer,121,span,8,.5);
        if(!open){
            int x=side==2?edge-17:edge+5;
            Dusk(x+(side==2?12:-4),124,5,49,.5);
            Rect(x-1,100,14,76,Ink);
            for(int i=0;i<3;i++){int t=Shade(0x7a4030,i*7-7);Rect(x+i*4,101,4,74,t);Rect(x+i*4,101,1,74,Shade(t,30));}
            foreach(int b in new[]{108,164}){Rect(x-1,b,14,4,0x38333f);Rect(x-1,b,14,1,0x8d8791);Rect(x+5,b+1,2,2,0xd9a45c);}
            Lock(x+5,139);
        }else Wash(edge-d*6,148,20,32,s.Light,.14);
        int post=side==2?edge-9:edge;
        Stone(post,89,10,33,frame);Stone(post-1,87,12,5,Shade(s.Trim,18));
        Stone(post,173,10,14,frame);Stone(post-1,171,12,5,Shade(s.Trim,18));
        Rect(outer,175,span,2,Shade(s.Wall,16));Rect(outer,176,span,1,Shade(s.Wall,-10));
        Rect(side==2?edge-1:edge-2,122,4,50,sill);Rect(side==2?edge-1:edge-2,122,1,50,Shade(sill,18));
    }
    void Ivy(int x,int y,int h)
    {
        for(int i=0;i<h;i++){
            int a=x+(int)(4*Math.Sin(i*.17)),b=y+i;
            Rect(a,b,2,1,0x666443);
            if(i%3!=0)continue;
            int u=a+Next(9)-5;
            Rect(u,b,4,4,0x192930);Rect(u,b,3,3,Next(2)==0?0x52703e:0x375540);
            Rect(u,b,2,1,0x91a451);
        }
    }
}
