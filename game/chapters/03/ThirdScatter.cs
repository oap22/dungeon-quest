using Godot;
using System;
using System.Collections.Generic;

internal sealed partial class ThirdLandscape
{
    // Paint a prop around (0,0), then lay its shadow on the ground before the prop itself.
    void Put(int x,int y,int half,int tall,Action paint,int foot=0,bool afloat=false)
    {
        if(afloat && !dry)rings.Add((x,y,foot));
        props.Add((y,()=>{
        var world=canvas;
        var part=canvas=new Canvas(2*half+1,tall+9,half,tall);
        paint();
        canvas=world;
        var image=part.Image;
        var all=new Rect2I(0,0,part.Width,part.Height);
        var at=new Vector2I(x-half,y-tall);
        if(foot>0)canvas.Contact(x+1,y,foot,Math.Max(2,foot/3),afloat?.3f:.46f);
        if(!afloat)canvas.Cast(image,all,at,tall+1,.36f,.46f);
        canvas.BlendRect(image,all,at);
        }));
    }
    // Keep tall shapes off the road, the terrace fronts and the house plots.
    bool Free(int x,int y,int half,int tall)
    {
        int here=Firm(x,y);
        for(int j=y+3;j>y-tall;j-=8)for(int i=x-half;i<=x+half;i+=Math.Max(4,half/2))
            if(Edge(i,j)<(sea?17:12) || Plot(i,j))return false;
        for(int j=1;j<Drop+6;j+=4)if(Firm(x,y-j)>here || Firm(x-9,y-j)>here || Firm(x+9,y-j)>here)return false;
        return Firm(x,y+7)>=here && Firm(x-8,y+3)>=here && Firm(x+8,y+3)>=here;
    }
    bool Plot(int x,int y)=>area switch{
        "salthaven" or "sunhaven" or "greyhold"=>y<224 && x is >172 and <656,
        "quarter"=>y<192 && x is >222 and <372 || y<192 && x is >446 and <575 || y>322 && x is >252 and <368 || y>352 && x is >456 and <626,
        "graveyard"=>y<196 && x is >196 and <358 || x is >462 and <612 && (y is >108 and <166 || y>318),
        "tower"=>y<184 && x is >460 and <606,
        "frostpass"=>x is >322 and <364 && Array.Exists(Visit.Shelters,b=>Math.Abs(b-y)<42),
        "caravan"=>y<186 && x is >186 and <362,
        "junction"=>y<178 && x is >252 and <362,
        "shoals"=>y<190 && x is >186 and <330 || x is >500 and <562 && y is >134 and <262,
        "undertow" or "tomb" or "glacier"=>y<184 && x is >248 and <366 || y<184 && x is >450 and <580,
        _=>false};
    // What already stands here, with its place in the list of props. A wood of firs may close up, everything else keeps its own ground.
    readonly List<(Rect2I Box,char Kind,int Prop)> taken=new();
    /// <summary>Ask for ground right before the prop is put there. A tree takes it from a stone or a tuft, but not from another tree.</summary>
    bool Clear(char kind,params Rect2I[] parts)
    {
        static bool Low(char k)=>k is 'c' or 'o' or 'g' or 'b';
        var gone=new List<int>();
        if(kind!='f')foreach(var part in parts)foreach(var (box,other,prop) in taken){
            if(kind=='s' && other=='s' || kind is 'o' or 'g' && other=='f')continue;
            var both=part.Intersection(box);
            if(both.Size.X<=0 || both.Size.Y<=0 || both.Area*4<=Math.Min(part.Area,box.Area))continue;
            if(Low(kind) || !Low(other) || prop<0)return false;
            gone.Add(prop);
        }
        foreach(int prop in gone){props[prop]=(0,()=>{});taken.RemoveAll(t=>t.Prop==prop);}
        foreach(var part in parts)taken.Add((part,kind,props.Count));
        return true;
    }
    static Rect2I Trunk(int x,int y,int half,int tall)=>new(x-half,y-tall,half*2+1,tall+2);
    // A crown on a thin stem counts as two parts.
    static Rect2I[] Tree(int x,int y,int crown,int high,int low)=>new[]{new Rect2I(x-crown,y-high,crown*2+1,high-low),Trunk(x,y,4,low)};
    void Scatter()
    {
        if(!sea && !land.Settlement)foreach(var (x,y) in new[]{(268,206),(552,322)})taken.Add((Trunk(x,y,11,14),'o',-1));
        bool wood=area is "whitewood" or "frostroad" || cross;
        int across=area=="whitewood"?35:wood?44:52,down=area=="whitewood"?29:wood?35:39;
        for(int b=14;b<H+70;b+=down)for(int a=0;a<W+20;a+=across){
            int x=a+rng.Next(across-6)-6,y=b+rng.Next(down-6),kind=rng.Next(100);
            if(sea){Afloat(x,y,kind);continue;}
            if(wood && kind<(area=="whitewood"?88:64)){
                if(!Free(x,y,24,cross?88:97))continue;
                bool leafy=cross && kind%3==0;
                if(!Clear('f',Tree(x,y,20,cross?74:90,16)))continue;
                if(leafy)Put(x,y,32,76,Oakling,9);else Put(x,y,34,104,()=>Fir(cross),9);
            }else if(area=="caverns" && kind<62){
                if(Free(x,y,24,50) && Clear('s',Trunk(x,y,18,44)))Put(x,y,34,70,()=>Shard(0,0,x,y),20);
            }else if(area=="glassdunes" && kind<36){
                if(Free(x,y,24,50) && Clear('s',Trunk(x,y,18,44)))Put(x,y,34,70,()=>Shard(0,0,x,y),20);
            }else if(sand && kind<52){
                if(area is "sunhaven" or "glassdunes" && kind<24){if(Free(x,y,17,62) && Clear('p',Tree(x,y,22,66,38)))Put(x,y,38,78,()=>Palm(x,y),7);}
                else if(area=="tomb" && kind<22){if(Free(x,y,12,40) && Clear('r',Trunk(x,y,9,32)))Put(x,y,18,54,Ruin,11);}
                else if(kind<38){if(Free(x,y,9,34) && Clear('c',Trunk(x,y,12,33)))Put(x,y,20,44,Cactus,8);}
                else if(kind<40 && Free(x,y,16,16) && Clear('b',Trunk(x,y,18,16)))Put(x,y,34,26,Bones,18);
            }else if(!sand && !cross && kind<22){if(Free(x,y,20,76) && Clear('f',Tree(x,y,20,90,16)))Put(x,y,34,104,()=>Fir(false),9);}
            else if(!sand && !cross && kind<32){if(Free(x,y,11,46) && Clear('n',Tree(x,y,14,48,26)))Put(x,y,27,58,Snag,6);}
            else if(kind<82){
                int w=rng.Next(9,25),h=rng.Next(9,14+w*2/3);
                if(Free(x,y,w,h) && Clear('o',Trunk(x,y,w,h)))Put(x,y,w+5,h+7,()=>Boulder(w,h),w);
            }else if(Free(x,y,9,12) && Clear('g',Trunk(x,y,8,10)))Put(x,y,14,17,Bush,9);
        }
        // Three rocks lie together on the eastern islet. They have their own dice, so nothing else moves.
        if(area=="saltroad")foreach(var (x,y,w,h,seed) in new[]{(670,389,14,17,5),(690,394,7,8,9),(653,397,6,6,12)})
            Put(x,y,w+5,h+7,()=>{var dice=rng;rng=new(seed);Boulder(w,h);rng=dice;},w);
        // Small stones and tufts soften the way from the road into the open.
        for(int n=0;n<(sea?0:260);n++){
            int x=rng.Next(W),y=rng.Next(H);
            float d=Edge(x,y);
            if(d<10 || d>70 || Plot(x,y) || Level(x,y)!=Level(x,y-Drop) || Level(x,y)!=Level(x,y+4))continue;
            if(n%4==0){if(Clear('g',Trunk(x,y,8,10)))Put(x,y,14,17,Bush,0);}
            else{
                int w=rng.Next(2,6);
                canvas.Contact(x+1,y+1,w+2,2);
                E(x,y-1,w,Math.Max(1,w/2),rock[1]);E(x-1,y-2,w-1,Math.Max(1,w/2),rock[3]);
                B(x-w/2,y-2-w/3,w/2+1,1,sand?rock[4]:cross?rock[4]:Snow);
            }
        }
        Roadside();
    }
    void Afloat(int x,int y,int kind)
    {
        if(Firm(x,y)>0){
            int s=rng.Next(5,12);
            // A stone that the sea has reached stands in the water.
            if(kind<34 && Free(x,y,s,9))Put(x,y,s+5,s+8,()=>Boulder(s,s),s,Level(x,y)==0);
            return;
        }
        if(kind<(quay?15:27)){
            int w=rng.Next(8,24),h=rng.Next(8,12+w);
            if(!Free(x,y,w+5,h))return;
            Put(x,y,w+9,h+8,()=>{
                Boulder(w,h);
                if(dry){B(-w-3,2,2*w+7,1,"8fcabf");B(-w+4,4,w,1,"4a9694");B(w/3,3,w,1,"4a9694");}
            },w+5,true);
        }else if(kind<(area=="graveyard"?38:quay?24:29)){
            if(!Free(x,y,16,14))return;
            // Broken timber turns in the swell.
            Put(x,y,24,14,()=>{
                int t=rng.Next(-5,6);
                L(-15,t,14,-t,Ink,5);L(-15,t-1,14,-t-1,"6e453d",3);L(-15,t-1,14,-t-1,"b0795a");
                if(dry)B(-17,t+4,26,1,"5aa5a0");
            },15,true);
        }else if(kind<(quay?31:0) && Free(x,y,22,18))Put(x,y,28,22,Rowboat,22,true);
    }
    void Roadside()
    {
        void Lamp(int x,int y){Moves.Lamps.Add(new(x,y-33));Put(x,y,11,44,()=>{
            B(-2,-37,5,38,Ink);B(-1,-36,2,36,sea?"8a5a49":"77503f");B(-4,-1,9,3,Ink);
            B(-6,-39,13,3,Ink);B(-5,-39,10,1,Honey);
            B(-4,-36,9,11,Ink);B(-3,-35,7,8,"f0923f");B(-2,-34,4,6,"ffd77c");B(-1,-33,2,3,"fff8cd");
            lights.Add((x,y-24,34));lights.Add((x+3,y+2,38));
        },5);}
        if(land.Settlement){Lamp(358,181);Lamp(462,181);Lamp(272,314);Lamp(549,314);}
        else if(cross || quay || area is "frostroad" or "caravan"){Lamp(350,176);Lamp(470,352);}
        if(land.Settlement || sea)return;
        // Worn stones in two corners of the crossing.
        foreach(var (x,y) in new[]{(268,206),(552,322)})if(!Plot(x,y))Put(x,y,17,22,()=>Boulder(11,14),11);
    }

    // The unused corner beside each house carries goods, so it does not look like road.
    void Terrace(int x)
    {
        const int top=184,front=207;
        int w=85;
        canvas.CastBlock(x,front+8,w,26,13,.4f);
        if(quay){
            Blocks(x,front,w,8,8,"2c2230","6b433c","5d3a38","a8745a");
            for(int j=top;j<front;j+=8){B(x,j,w,7,"85594a");B(x,j,w,1,"ac7c5e");B(x,j+7,w,1,"4b303a");}
        }else{
            string[] c=sand?new[]{"6c3635","b8764c","a96742","efbd7c"}:new[]{"2e3b55","5d7189","50637c","a9c4d2"};
            Blocks(x,front-1,w,10,9,c[0],c[1],c[2],c[3]);
            Blocks(x,top,w,front-top,11,c[2],sand?"d09a62":"8299ad",sand?"c98f59":"778fa6",c[3]);
            B(x-1,front-3,w+2,3,c[3]);B(x-1,front,w+2,1,c[0]);
        }
        bool east=x>400;
        if(sand){
            for(int i=0;i<3;i++){
                int a=x+15+i*28;
                Put(a,front-6,15,30,Planter,9);
            }
        }else if(quay){
            Put(x+12,front-7,14,24,()=>Crate(19,17),10);Put(x+17,front-5,10,16,()=>Crate(13,12),0);
            Put(x+37,front-8,12,24,Barrel,8);Put(x+53,front-5,12,24,Barrel,8);
            Put(x+72,front-6,14,14,Coil,9);
        }else{
            if(east)Put(x+20,front-7,20,26,Logs,17);else{Put(x+13,front-7,14,24,()=>Crate(18,17),9);Put(x+33,front-6,12,24,Barrel,8);}
            Put(x+53,front-8,12,24,Barrel,8);Put(x+72,front-6,14,20,()=>Boulder(10,9),10);
        }
    }
    void Crate(int w,int h)
    {
        int x=-w/2,y=1-h;
        B(x,y,w,h,Ink);B(x+1,y+1,w-2,h-2,"8a5640");
        B(x+1,y+1,w-2,4,"c08a5b");B(x+1,y+1,w-3,1,"e0b077");
        for(int j=8;j<h-1;j+=4)B(x+2,y+j,w-4,1,"633c37");
        B(x+1,y+5,2,h-6,"b07a52");B(x+w-4,y+5,3,h-6,"5d3937");
        L(x+3,y+h-3,x+w-5,y+6,"a06b4a",2);
    }
    void Barrel()
    {
        for(int j=0;j<19;j++){
            int w=6+(j is >4 and <15?1:0);
            B(-w-1,-17+j,2*w+3,1,Ink);
            bool hoop=j is 4 or 13;
            B(-w,-17+j,3,1,hoop?"d3d0bb":"bf8455");B(-w+3,-17+j,w,1,hoop?"8d9a9d":"915b43");
            B(3,-17+j,w-2,1,hoop?"58656f":"623b38");
        }
        E(0,-17,6,3,Ink);E(0,-18,5,2,"c99262");B(-4,-19,5,1,"eab981");
    }
    void Coil()
    {
        for(int j=0;j<3;j++){E(0,-j*2,9-j,4,Ink);E(0,-1-j*2,8-j,3,"b98f62");B(-6+j,-3-j*2,6,1,"e6c48e");}
        E(0,-5,3,1,"4d3636");
    }
    void Logs()
    {
        for(int j=0;j<3;j++)for(int i=0;i<4-j;i++){
            int x=-14+j*5+i*9,y=-4-j*7;
            E(x,y,5,4,Ink);E(x,y,4,3,"ac7650");E(x-1,y-1,2,1,"dfae78");
        }
        for(int i=-9;i<12;i+=3)B(i,-22,3,rng.Next(2,5),Snow);
    }
    void Planter()
    {
        B(-9,-8,19,9,"6c3635");B(-8,-7,17,7,"bd6d49");B(-8,-7,16,2,"ea9e66");B(4,-5,5,5,"8d493b");
        for(int n=0;n<26;n++){
            int x=rng.Next(-10,10),y=-9-rng.Next(12-Math.Abs(x)/2);
            B(x,y,3,2,n%3==0?"8da24f":n%3==1?"4d7a4d":"2c5147");
        }
        for(int n=0;n<5;n++)B(rng.Next(-8,8),-12-rng.Next(7),2,2,n%2==0?"f0768a":"ffd37a");
    }
    void Rowboat()
    {
        for(int j=0;j<10;j++){
            int w=(int)(21*Math.Sqrt(1-(j-3)*(j-3)/52.0));
            B(-w,-9+j,2*w,1,Ink);B(-w+1,-9+j,2*w-2,1,j<5?"5c3a3a":j==5?"d79a65":j<8?"97604a":"6d4340");
        }
        B(-17,-9,34,1,"d79a65");
        foreach(int x in new[]{-9,4}){B(x,-8,5,5,"a9714e");B(x,-8,5,1,"e4b47d");}
        L(-14,-10,15,-3,Ink,3);L(-14,-11,15,-4,"c98f62");
        if(dry){B(-22,1,46,1,"8fcabf");B(-12,3,27,1,"4a9694");}
    }
    void Boulder(int w,int h)
    {
        // Three slanted facets under a worn cap.
        int left=rng.Next(w/3+1),right=rng.Next(w/4,w*2/3+1),lean=rng.Next(-2,3);
        float bend=1.7f+rng.NextSingle()*1.6f;
        int notch=rng.Next(-w/2,w/2+1);
        string cap=sand?"f0b878":cross?"8fa765":sea?"9db7a4":Snow;
        for(int i=-w;i<=w;i++){
            double t=Math.Pow(Math.Abs(i)/(double)(w+1),bend);
            int tall=(int)(h*(1-t))+(i>notch?-h/6:0)+(i*5+w)%3/2,low=(int)(2.4*Math.Sqrt(1-i*i/(double)(w*w+1)));
            tall=Math.Max(tall,2);
            for(int y=-tall;y<=low;y++){
                int slant=i+(y+h/2)/3+lean;
                int tone=slant<-left?3:slant<right?2:1;
                if(y>-3 && tone>0)tone--;
                if((y+i/3+90)%9==0 && tone>0 && (i+w)%7<5)tone--;
                if(y==-tall || i==-w)tone=tone==1?1:4;
                if(y==low || i==w)tone=0;
                B(i,y,1,1,rock[tone]);
            }
            if(tall>5 && i<right+3){int c=1+(tall*7+i*3)%3+(sand?0:1);B(i,-tall,1,c,cap);}
        }
    }
    void Bush()
    {
        // Dark, middle and light. Snow or bleached straw lies only on the tips that look at the light.
        string[] c=(sand?"5b4038 8a7049 b59a5b e0c67c":cross?"24423d 426345 6d8a51 a4b46a":"2c4259 4b6a80 7f9fb2 dcecf0").Split(' ');
        int kind=rng.Next(4);
        // Where each blade ends: to the side, up, and how much it bends over.
        var blades=(kind switch{
            0=>new[]{(8,-5,2),(5,-9,1),(-9,-5,2),(-5,-9,1),(2,-11,0),(-2,-12,0)},
            1=>new[]{(9,-3,3),(6,-8,2),(-7,-6,2),(0,-10,1),(-4,-11,0)},
            2=>new[]{(7,-7,1),(-10,-4,3),(3,-10,1),(-7,-8,2),(-2,-11,1),(-1,-7,0)},
            _=>new[]{(8,-4,3),(-8,-7,1),(4,-9,1),(-3,-10,1),(1,-12,0)}});
        Dim(-3,1,11,1,.4f);Dim(0,2,8,1,.24f);
        for(int n=0;n<blades.Length;n++){
            var (u,v,bend)=blades[n];
            string tone=u>4?c[0]:u>0?c[1]:n%2==0?c[1]:c[2];
            int len=-v,foot=Math.Sign(u)*Math.Min(2,Math.Abs(u)/3);
            for(int j=0;j<=len;j++){
                float t=j/(float)len;
                // It leans out more and more, and the last part hangs.
                int x=foot+(int)MathF.Round((u-foot)*t*t),y=-j+(j>len-2?bend/2:0);
                B(x,y,j<len*3/4?3:j<len-1?2:1,1,c[0]);B(x,y,j<len*3/4 && u<4?2:1,1,tone);
            }
            if(u<0 && n%2==1)B(u,v+bend/2,1,2,c[3]);
            else if(u<=0)B(u,v+bend/2,1,1,c[3]);
        }
        B(-3,0,8,1,c[0]);B(-3,-1,3,1,c[1]);
    }
    void Fir(bool green)
    {
        B(-4,-27,8,28,Ink);B(-3,-22,3,21,Oak);B(-3,-22,1,20,"8a5a49");B(-6,-1,12,2,Ink);
        for(int k=0;k<4;k++)for(int i=-5+k;i<=5-k;i++){
            int a=i*5,b=-22-k*13+Math.Abs(i)*2+rng.Next(4);
            bool dark=i>1;
            L(0,-46-k*12,a,b,"142c3d",6);
            L(0,-47-k*12,a,b-3,green?dark?"264d44":"386d50":dark?"35566d":"4b7b8c",5);
            L(0,-48-k*12,a,b-7,green?dark?"416d4b":"648d54":dark?"7fa6bf":"afd0de",4);
            if(i<1)L(0,-49-k*12,a,b-9,green?"96a95a":Snow,2);
            if(k<3 && rng.Next(3)>0)B(a-1,b+4,2,2,"142c3d");
        }
        for(int k=1;k<4;k++)Dim(-9+k,-19-k*13,19-k*2,3,.3f);
    }
    void Oakling()
    {
        B(-4,-31,9,32,Ink);B(-3,-30,3,30,"9a6248");B(0,-30,4,30,"63403d");L(-3,-1,-8,1,Ink,3);L(4,-1,8,1,Ink,3);
        for(int n=0;n<9;n++)E(rng.Next(-15,16),-47+rng.Next(-13,14),11,9,"1d3b39");
        for(int n=0;n<9;n++)E(rng.Next(-15,14),-49+rng.Next(-13,11),9,7,"355c47");
        for(int n=0;n<8;n++)E(rng.Next(-16,7),-53+rng.Next(-11,9),7,5,"587c4d");
        for(int n=0;n<30;n++){int x=rng.Next(-19,9),y=-58+rng.Next(-9,15);B(x,y,rng.Next(2,5),2,n%3==0?"b0ba6a":"7d9954");}
        for(int n=0;n<14;n++)B(rng.Next(-13,20),-42+rng.Next(-5,8),3,2,"284d41");
    }
    void Snag()
    {
        void Limb(int x,int y,int u,int v,int n){L(x,y,u,v,Ink,n+2);L(x,y,u,v,"57536a",n);L(x-1,y-1,u-1,v-1,"c4dbe3");}
        // Two roots grip the ground beside the trunk.
        L(1,0,-6,5,Ink,3);L(1,0,-5,5,"57536a",2);L(5,1,12,5,Ink,3);L(5,1,11,5,"3d3a50",2);
        Limb(0,0,-1,-27,5);Limb(-1,-25,7,-49,3);
        Limb(-1,-20,-14,-36,2);Limb(-10,-31,-19,-33,1);Limb(3,-33,17,-43,2);Limb(12,-40,15,-50,1);Limb(-1,-27,-9,-46,2);
        // The wind has laid a small drift around the foot.
        int more=rng.Next(3);
        // It climbs the bark on the left and runs out low on the right. One root still shows.
        int[] top={6,4,3,2,2,1,1,0,-1,-1,0,2,3,3,3,4,4,4,5,5,5,6,7};
        for(int k=0;k<top.Length+more;k++){
            int x=k-10,from=k<top.Length?top[k]:7,low=k<3?6:k<13?8:k<18?7:7;
            if(x is 6 or 7 or 8)from=x==7?6:5;
            for(int y=from;y<=low;y++){
                int deep=y-from;
                B(x,y,1,1,y==low?"6f8dab":deep==0?x<2?"dcecf0":"c4dbe3":x<-1 && deep<3?"c4dbe3":"9dbacd");
            }
        }
        B(-5,1,3,1,"f4fbff");B(-7,2,2,1,"f4fbff");B(-3,0,2,1,"f4fbff");B(-2,-1,1,1,"f4fbff");
        B(6,2,3,3,Ink);B(6,2,2,2,"57536a");B(8,4,1,2,Ink);
    }
    // The tips of four fronds are kept apart from the baked tree, so that the wind can move them.
    void Palm(int px,int py)
    {
        const int free=21;
        var poses=new[]{new Canvas(77,54,38,78),new Canvas(77,54,38,78),new Canvas(77,54,38,78)};
        int lean=rng.Next(-9,10);
        for(int j=0;j<52;j++){
            int x=lean*j*j/2700;
            int w=j<4?5:3;
            B(x-w,-j,2*w+1,1,Ink);B(x-w+1,-j,w,1,j%6<2?"7e4c3c":"bd7f50");B(x+1,-j,w-1,1,j%6<2?"57343a":"875240");
        }
        for(int k=0;k<9;k++){
            double a=k*Math.Tau/9+.2;
            for(int j=0;j<27;j++){
                int x=lean+(int)(Math.Cos(a)*j),y=-52+(int)(Math.Sin(a)*j*.42-Math.Sin(j*.115)*11+j*j*.022);
                int w=j<4?1:Math.Max(1,(28-j)/4);
                bool lit=Math.Cos(a)<.2 || Math.Sin(a)<-.3;
                void Leaf(int u,int v){B(u,v,2,w+1,"1f3f41");B(u,v,1,w,j%3==0?"2c5a4d":lit?"6d9a52":"3f704e");if(lit)B(u,v,1,1,"b4c56c");}
                if(j<free || k is not (0 or 3 or 4 or 8)){Leaf(x,y);continue;}
                var world=canvas;
                for(int pose=0;pose<3;pose++){
                    // The two fronds on the side of the wind go first.
                    int push=k is 3 or 4?Math.Min(pose,1):pose/2,lift=pose==2 && j>free+2?1:0;
                    canvas=poses[pose];Leaf(x+push,y-lift);
                }
                canvas=world;
            }
        }
        Moves.Sways.Add((poses,new[]{1,2,2,1},new(-38,-78,77,54),new(px-38,py-78)));
        for(int j=0;j<3;j++){E(lean-3+j*3,-48,2,2,"6d3f34");B(lean-4+j*3,-49,1,1,"e19a56");}
    }
    void Cactus()
    {
        void Stem(int x,int y,int h,int w){
            for(int j=0;j<h;j++){
                int r=j<2?w-1:w;
                B(x-r-1,y-h+j,2*r+3,1,"203739");
                B(x-r,y-h+j,r,1,"8aa862");B(x,y-h+j,r+1,1,"4a7350");
                if(j%5==2){B(x-1,y-h+j,1,1,"e4dc9c");B(x+r-1,y-h+j,1,1,"2c5147");}
            }
        }
        int tall=rng.Next(26,38),a=rng.Next(9,14),b=rng.Next(13,19);
        Stem(-10,-a-4,9,2);L(-10,-a-3,0,-a-3,"203739",5);L(-10,-a-3,0,-a-3,"6b9058",3);
        Stem(10,-b-3,11,2);L(1,-b-3,10,-b-3,"203739",5);L(1,-b-3,10,-b-3,"4a7350",3);
        Stem(0,1,tall,4);
        if(rng.Next(2)==0){B(-2,-tall-1,4,3,"f0768a");B(-2,-tall-1,2,1,"ffd0a4");}
    }
    void Bones()
    {
        // A long picked rib cage half under the sand.
        for(int k=0;k<5;k++){
            int x=-15+k*7,h=17-Math.Abs(k-2)*3;
            for(int j=0;j<h;j++){
                int u=x+(int)(Math.Sin(j*Math.PI/h)*6);
                B(u-1,-j,4,1,Ink);B(u,-j,2,1,j>h/2?"f6e2b4":"c9a47c");
            }
        }
        L(-20,1,17,1,"d98f58",2);
        E(23,-3,6,5,Ink);E(22,-4,5,4,"ecd2a1");B(19,-5,3,3,"4a2f38");B(24,-4,2,2,"4a2f38");
    }
    void Ruin()
    {
        int h=rng.Next(19,42);
        B(-10,-5,21,7,Ink);B(-9,-4,19,5,"b8764c");B(-9,-4,18,1,"f0b878");
        for(int i=-7;i<=7;i++){
            int top=h-(i*i*7+h)%6;
            B(i,-top,1,top-4,i==-7||i==7?"5d3036":i<-3?"eeb377":i<2?"c9844f":i%3==0?"7a3f39":"9d5a40");
            if(i<4)B(i,-top,1,1,"ffd495");
        }
        for(int j=12;j<h-6;j+=11)B(-6,-j,12,1,"7a3f39");
    }
    void Shard(int x=0,int y=0,int worldX=-1,int worldY=0)
    {
        int tilt=rng.Next(-2,3);
        var lit=new List<Vector2I>();
        foreach(int i in new[]{-2,2,-1,1,0}){
            int h=rng.Next(36,62)-Math.Abs(i)*11;
            for(int j=0;j<h;j++){
                int a=x+8*i+(i+tilt)*(h-j)/8,b=y+j-h+Math.Abs(i)%2*2,w=Math.Min(6,j*2/3);
                B(a-w-1,b,w*2+2,1,"1c4366");
                B(a-w,b,w,1,"63b8c6");B(a,b,w,1,"33749a");
                if(w>2)B(a-w,b,2,1,sand?"fdf0c4":"dcfbf4");
                if(i==0 && w>1)lit.Add(new(worldX+a-w,worldY+b));
                if((j+i*4+80)%15<2)B(a-w+2,b,w-1,1,"a5e6e2");
                if(j>h-9)B(a-w,b,w*2,1,"2a6288");
            }
        }
        if(worldX>=0 && lit.Count>0)Moves.Veins.Add(lit.ToArray());
        for(int i=-17;i<18;i+=3)B(x+i,y-1-rng.Next(3),4,3,sand?"d6945a":"9dbacd");
    }
}
