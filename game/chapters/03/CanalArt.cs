using Godot;
using System;

public partial class Room
{
    readonly System.Collections.Generic.Dictionary<(int,int,int,int),Canvas> channels=new();
    // Water runs between two worn kerbs, a hand below the floor. The stone is painted once.
    static Canvas ChannelStone(int x,int w,int from,int to)
    {
        var c=new Canvas(w+10,to-from+8,5-x,4-from);
        void Box(int a,int b,int wide,int high,string hue)=>c.FillRect(new(a,b,wide,high),Canvas.Ink(hue));
        Box(x-5,from,w+10,to-from,"14242e");Box(x-4,from,3,to-from,"6b8b8d");Box(x+w+1,from,3,to-from,"55747a");
        Box(x-4,from,1,to-from,"9dbab0");
        // Two depths of water, cut in broad soft shapes. They are found on a coarse grid, and the rest lies on a line between.
        Color[] depths={Canvas.Ink("1a4356"),Canvas.Ink("163b4e"),Canvas.Ink("113146")};
        const int across=8,down=4;
        int columns=(w-1)/across+2;
        float[] Row(int y){
            var row=new float[columns];
            for(int i=0;i<columns;i++)row[i]=ThirdLandscape.Drift(x+i*across,y*2,58,13)*.7f+ThirdLandscape.Drift(x+i*across,y*2,23,29)*.3f;
            return row;
        }
        var upper=Row(from);
        for(int y=from;y<to;y+=down){
            var under=Row(y+down);
            for(int j=0;j<down && y+j<to;j++){
                float t=j/(float)down;
                for(int i=0;i<columns-1;i++){
                    float left=upper[i]+(under[i]-upper[i])*t,right=upper[i+1]+(under[i+1]-upper[i+1])*t;
                    for(int k=0;k<across && i*across+k<w;k++){
                        float deep=left+(right-left)*k/across;
                        c.SetPixel(x+i*across+k,y+j,depths[deep>.56f?2:deep>.36f?1:0]);
                    }
                }
            }
            upper=under;
        }
        // The north wall of the channel goes down in two courses, with weed where the tide stops.
        const int wall=11;
        for(int row=0;row<2;row++)for(int i=0;i<w;){
            int wide=Math.Min(w-i,11+(int)(ThirdLandscape.Mixed(i+x,row,61)%9));
            Box(x+i,from+row*5,wide,5,"14242e");Box(x+i+1,from+row*5,wide-1,4,row==0?"3a5e67":"2c4c57");Box(x+i+1,from+row*5,wide-2,1,row==0?"55747a":"3a5e67");
            i+=wide;
        }
        Box(x,from+wall-2,w,2,"2e645a");
        for(int i=2;i<w-3;i++){uint n=ThirdLandscape.Mixed(i,x+from,63);if(n%4==0){int h=2+(int)(n/5%5);Box(x+i,from+wall-1,1,h,"3f7a68");if(n%3==0)Box(x+i-1,from+wall+h/2,1,h/2,"2e645a");}}
        // Night lies along the north and the west kerb.
        var night=Canvas.Ink("0b1d2c");
        for(int j=wall;j<wall+9 && from+j<to;j++)for(int i=0;i<w;i++)c.Tint(x+i,from+j,night,j<wall+5?.62f:.34f);
        for(int y=from+wall;y<to;y++)for(int i=0;i<8;i++)c.Tint(x+i,y,night,i<4?.68f:.36f);
        for(int y=from+12;y<to;y+=22){Box(x-5,y,5,1,"14242e");Box(x+w,y+9,5,1,"14242e");Box(x-3,y-3-y%5,2,1,"9dbab0");}
        if(from>Arena.Top){Box(x-5,from-4,w+10,4,"6b8b8d");Box(x-5,from-4,w+10,1,"b7cdbb");for(int i=9;i<w;i+=23)Box(x+i,from-4,1,4,"2e4d56");}
        if(to<Arena.Bottom){Box(x-5,to,w+10,4,"6b8b8d");Box(x-5,to,w+10,1,"9dbab0");for(int i=16;i<w;i+=21)Box(x+i,to,1,4,"2e4d56");}
        return c;
    }
    static readonly Canvas[] patchesOfLight=new Canvas[12];
    // A broken patch of window light on the bed, in three sizes of four poses. The channel cuts off what does not fit.
    static Canvas Patch(int n)
    {
        if(patchesOfLight[n]!=null)return patchesOfLight[n];
        int wide=n/4==0?18:n/4==1?27:36,half=n/4==0?11:n/4==1?15:18;
        float pose=n%4*MathF.Tau/4;
        var c=patchesOfLight[n]=new Canvas(wide*2+31,half*2+1,wide+15,half);
        for(int j=-half;j<=half;j++){
            if((j+n/4*3+40)%7==0)continue;
            float t=j/(half+.5f);
            int reach=(int)(wide*MathF.Sqrt(1-t*t)*(1+.32f*MathF.Sin(j*.8f+pose)))*3/4,shift=(int)(4*MathF.Sin(j*.33f+pose));
            c.FillRect(new(shift-reach,j,reach*2,1),Canvas.Ink("1c495b"));
            if((j+n+40)%3==0)c.FillRect(new(shift-reach/2+(j&3),j,Math.Max(3,reach*3/4),1),Canvas.Ink("245a6b"));
        }
        return c;
    }
    void Channel(int x,int w,int from,int to)
    {
        const int wall=13;
        int high=to-from-wall,left=x+5,right=x+w;
        bool still=visit.SeaStill;
        // The last breath has stopped the water in here too. Then the light on it is part of the picture.
        var key=(x,w,from,still?-to:to);
        if(!channels.TryGetValue(key,out var stone)){
            channels[key]=stone=ChannelStone(x,w,from,to);
            if(still)Water(stone,2.6f);
        }
        int upper=from>Arena.Top?from-4:from,lower=to<Arena.Bottom?to+4:to;
        frame.BlitRect(stone,new(x-5,upper,w+10,lower-upper),new(x-5,upper));
        if(!still){Water(frame,clock);return;}
        // Only the glints come and go.
        for(int i=0;i<w*high/1500;i++){
            uint seed=ThirdLandscape.Mixed(i,x,113);
            int length=(int)(7*MathF.Sin(clock*1.6f+i*.7f));
            if(length>0)Box(left+2+(int)(seed%(uint)Math.Max(1,w-16)),from+wall+3+(int)(seed/512%(uint)Math.Max(1,high-6)),length,1,length>5?"a5e2d3":"57a8a7");
        }
        void Water(Canvas onto,float time)
        {
            int patches=Math.Max(2,w*high/5200),size=w<90?0:w<140?1:2;
            for(int i=0;i<patches;i++){
                var patch=Patch(size*4+((int)(time*1.4f)+i)%4);
                int wide=patch.Width/2,half=patch.Height/2;
                float run=time*(5+i%3*2.5f)+i*high/(float)patches;
                int middle=x+w*(2+i*5%9)/12+(int)(7*MathF.Sin(time*.35f+i*2)),y=from+wall+(int)(run%(high+2*half)-half);
                int a=Math.Max(left,middle-wide),b=Math.Max(from+wall,y-half),c=Math.Min(right,middle+wide+1),d=Math.Min(to,y+half+1);
                if(c>a && d>b)onto.BlendRect(patch,new(a-middle,b-y,c-a,d-b),new(a,b));
            }
            int count=w*high/760;
            for(int i=0;i<count;i++){
                // Each ripple has its own length and pace, and rests between two runs.
                uint seed=ThirdLandscape.Mixed(i,x,97);
                float live=MathF.Sin(time*(.8f+seed%5*.12f)+i*2.3f);
                if(live<-.1f)continue;
                int length=(int)((4+seed/7%11)*Math.Min(1,live+.45f));
                int u=x+6+(int)((seed/64%997+time*(4+seed%7))%Math.Max(1,w-10)),y=from+wall+3+(int)(seed/16%(uint)Math.Max(1,high-6));
                Wet(u,y,length,"57a8a7");Wet(u+length/3,y+2,length/2+1,"2f7780");
            }
            void Wet(int a,int b,int wide,string hue)
            {
                int end=Math.Min(a+wide,right);
                if(end>a && b<to)onto.FillRect(new(a,b,end-a,1),Canvas.Ink(hue));
            }
        }
    }
    // Where a pillar stands in the water, a ring goes out from its foot and its image hangs below.
    static Canvas stillPillar;
    void Reflect(int x,int y)
    {
        if(!visit.SeaStill){Image(Box,x,y,clock);return;}
        // After the last breath the picture stands. One drawing is enough.
        if(stillPillar==null){
            var once=stillPillar=new Canvas(61,30,30,0);
            Image((a,b,w,h,hue)=>once.FillRect(new(a,b,w,h),Canvas.Ink(hue)),0,0,-1);
        }
        frame.BlendRect(stillPillar,new(-30,0,61,30),new(x-30,y));
        static void Image(Action<int,int,int,int,string> draw,int x,int y,float time)
        {
            bool still=time<0;
            for(int j=0;j<15;j++){
                int shift=still?0:(int)MathF.Round(1.7f*MathF.Sin(j*.9f+time*2.2f)),half=9-j/6;
                if(j%4==3)continue;
                draw(x-half+shift,y+7+j,half,1,j<8?"4a6f76":"335864");draw(x+shift,y+7+j,half,1,j<8?"2e4d56":"234552");
            }
            for(int ring=0;ring<(still?1:2);ring++){
                float part=still?.2f:(time*.45f+ring*.5f)%1;
                int rx=19+(int)(part*10),ry=8+(int)(part*4);
                for(int i=-rx;i<=rx;i++){
                    if((i+rx+ring*3)%9>5-(int)(part*4))continue;
                    int down=(int)(ry*MathF.Sqrt(1-i*i/(float)(rx*rx)));
                    draw(x+i,y+1+down,1,1,still?"4d9699":part<.5f?"8fd0c4":"3f8a8d");
                }
            }
        }
    }
    Canvas bridge;
    int bridgeFrom=-999;
    // The bronze walk of the nave: uneven treads on two bearers, with a front edge and a shadow on the water.
    void Walk(int from,int to)
    {
        for(int j=0;j<13;j++)for(int x=from+3;x<to;x++)frame.Tint(x,175+j,Canvas.Ink("0b1d2c"),j<8?.6f:.3f);
        if(bridgeFrom!=from){
            bridgeFrom=from;bridge=new Canvas();
            void Lay(int a,int b,int w,int h,string hue)=>bridge.FillRect(new(a,b,w,h),Canvas.Ink(hue));
            Lay(from,120,to-from,50,"14242e");
            foreach(int b in new[]{127,158})Lay(from,b,to-from,4,"22343c");
            for(int x=from,n=0;x<to;n++){
                uint seed=ThirdLandscape.Mixed(n,from,33);
                int w=Math.Min(10+(int)(seed%4),to-x),top=118+(int)(seed/8%3),low=169+(int)(seed/32%3);
                string body=seed%5==0?"44636a":seed%5==1?"587c80":"4d6e74";
                Lay(x,top,w-1,low-top,body);Lay(x,top,w-1,1,"b7cdbb");Lay(x,top+1,1,low-top-1,"94b4ad");Lay(x+w-2,top+2,1,low-top-2,"2e4d56");
                // Feet have polished the middle. Green rust stays near both ends.
                Lay(x+2,136+(int)(seed/64%5),w-5,2,"7b9b99");Lay(x+2,147+(int)(seed/64%4),w-6,1,"6f8f90");
                if(seed%3==0){Lay(x+2,top+3,3,2,"3f8074");Lay(x+3,low-5,4,2,"3f8074");}
                Lay(x+w/2-1,129,2,2,"22343c");Lay(x+w/2-1,129,1,1,"b7cdbb");Lay(x+w/2-1,160,2,2,"22343c");Lay(x+w/2-1,160,1,1,"b7cdbb");
                if(seed%11==4)for(int j=0;j<9;j++)Lay(x+w/2+j%3-1,low-10+j,1,1,"22343c");
                x+=w;
            }
            // The front bearer.
            Lay(from,171,to-from,5,"14242e");Lay(from,171,to-from,3,"3a5a60");Lay(from,171,to-from,1,"6f8f90");
            for(int x=from+9;x<to-4;x+=34){Lay(x,171,5,6,"14242e");Lay(x+1,171,3,5,"55747a");Lay(x+1,171,1,4,"94b4ad");}
        }
        frame.BlendRect(bridge,new(from,112,to-from,68),new(from,112));
    }
    // The pontoon of the choir. It moves as one piece.
    void Pontoon(int near,int far)
    {
        for(int j=0;j<13;j++)for(int x=near+4;x<far;x++)frame.Tint(x,174+j,Canvas.Ink("0b1d2c"),j<8?.6f:.3f);
        Box(near,124,far-near,45,"2b1c24");
        for(int a=far,n=0;a>near;n++){
            uint seed=ThirdLandscape.Mixed(n,5,35);
            int w=Math.Min(8+(int)(seed%4),a-near),top=119+(int)(seed/8%4),low=168+(int)(seed/32%4);
            a-=w;
            if(w<3){Box(a,top,w,low-top,"8f5a42");continue;}
            Box(a,top,w-1,low-top,seed%4==0?"a06a47":seed%4==1?"b57b52":"aa724c");
            Box(a,top,w-1,1,"e4b47d");Box(a,top+1,1,low-top-2,"cf9767");Box(a+w-2,top+2,1,low-top-2,"744838");
            Box(a+2,top+7+(int)(seed/64%9),1,9+(int)(seed/128%8),"85553e");if(w>8)Box(a+5,142+(int)(seed/16%7),1,14,"85553e");
            Box(a+w/2-1,128,2,2,"4b303a");Box(a+w/2-1,159,2,2,"4b303a");Box(a+w/2-1,128,1,1,"ffe3a6");Box(a+w/2-1,159,1,1,"ffe3a6");
            if(seed%7==3)Box(a+1,low-4,w-3,4,"85553e");
        }
        Box(near,171,far-near,5,"2b1c24");Box(near,171,far-near,3,"6d4438");Box(near,171,far-near,1,"a87452");
        for(int x=near+8;x<far-6;x+=31){Box(x,170,9,8,"2b1c24");Box(x+1,171,7,5,"7a4a3a");Box(x+1,171,7,1,"c98f62");}
        // Two strakes at the free end take the rope.
        if(far-near>20){Box(near-1,117,4,56,"2b1c24");Box(near,118,2,54,"8f5a42");Box(near,118,1,54,"dcaa75");}
    }
    void Column(int x,int y)=>Form("column",20,60,g=>{
        g.Oval(0,1,18,7,"14242e");g.Oval(0,-1,17,6,"55747a");g.Oval(-1,-2,14,4,"7b9590");
        const string stone="14242e 2e4d56 4d6e74 7b9590 b7cdbb";
        for(int k=-10;k<=10;k++)g.Box(k,-46,1,44,stone.Split(' ')[Math.Abs(k)==10?0:k%5==0?1:k<-5?4:k<1?3:k<6?2:1]);
        g.Plate(-15,-54,31,9,"2f1a2a 7a5a3a bea16b dcc48c f6e6b4");g.Plate(-12,-46,25,4,stone);
        for(int j=0;j<9;j++)g.Box(-9+j*7%17,-12+j%4*2,4,2,"3f7a68");
    }).Show(frame,x,y,17);
}
