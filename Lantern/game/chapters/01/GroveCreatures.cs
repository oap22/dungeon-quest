using System;

public partial class Room
{
    // Bent, tapering branches share a dark bark edge and a sunlit ridge.
    void Branch(int x,int y,int u,int v,int width,string bark,string rim,int bend=0)
    {
        int steps=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int layer=0;layer<3;layer++)for(int i=0;i<=steps;i++){
            float t=i/(float)steps;
            int a=x+(int)((u-x)*t+4*bend*t*(1-t)),b=y+(int)((v-y)*t);
            int w=1+(int)((width-1)*(1-t));
            if(layer==0)Box(a-w/2-1,b-w/2-1,w+2,w+2,"1b1321");
            if(layer==1)Box(a-w/2,b-w/2,w,w,bark);
            if(layer==2 && i%7!=0)Box(a-w/3,b-w/3,1,1,rim);
        }
    }
    void Bud(int x,int y,int d,bool fresh)
    {
        for(int k=0;k<7;k++){
            int w=k<4?k:6-k;
            Box(x+k*d,y-k/2-w,1,2*w+2,"182524");
            Box(x+k*d,y-k/2-w,1,w+1,fresh?"a7ca55":"b47932");
            Box(x+k*d,y-k/2,1,w,fresh?"427253":"85412d");
        }
        Stroke(x,y,x+d*5,y-3,1,fresh?"d6df73":"f0b348");
    }
    void Rootling(Foe foe)
    {
        int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
        bool windup=foe.Attack>1.86f,lunge=foe.Attack is >1.42f and <=1.86f;
        int h=y-17+(windup?5:lunge?-8:(int)(Math.Sin(clock*4+x)*2));
        Oval(x,y,18,5,"171525");
        for(int d=-1;d<=1;d+=2){
            for(int j=0;j<3;j++){
                int toe=x+d*(6+5*j),end=y+2-j*2-(lunge?5:0);
                Branch(x+d*4,h+5,toe,end,6,"79412b","df9550",d*3);
                Stroke(toe,end,toe+d*3,end-1,1,"ab6936");
            }
            int hand=x+d*(windup?19:16),knuckle=h+(lunge?-7:windup?-4:7);
            Branch(x+d*7,h,hand,knuckle,6,"814325","da8a45",4*d);
            for(int j=-1;j<=1;j++)Branch(hand,knuckle,hand+d*(4+j*2),knuckle+6,2,"965436","f9be62");
            Branch(x+5*d,h-7,x+15*d,h-22,4,"85422c","e8a24a",3*d);
            Bud(x+12*d,h-17,d,true);
        }
        for(int j=-11;j<=11;j++){
            int w=11-Math.Abs(j)/3;
            Box(x-w-1,h+j,2*w+3,1,"211620");
            for(int k=-w;k<=w;k++){
                int r=(k+13+(int)(Math.Sin(j*.4+k*.2)*2))%6;
                Box(x+k,h+j,1,1,foe.Flash>0?"ffebaf":r==0?"462330":r==1?"c2783c":k>4?"60312a":"914d2b");
            }
        }
        Oval(x,h,10,6,"351a23");
        for(int d=-1;d<=1;d+=2){
            Stroke(x+2*d,h,x+7*d,h-2,3,"cb5229");
            Stroke(x+3*d,h,x+6*d,h-1,2,windup?"ffffff":"ffd864");
            Branch(x+d*8,h+3,x+d*3,h+8,3,"9f5232","f5af57");
        }
        for(int i=-3;i<=3;i++){
            int u=x+i*3,v=h-11+i*i/3;
            Oval(u,v,4,3,"263d32");Oval(u-1,v-2,3,2,i%2==0?"668333":"96a746");
        }
        Bud(x,h-13,-1,true);Bud(x+1,h-13,1,true);
        Oval(x,h-16,3,3,"ad412c");Box(x-1,h-18,2,2,"ffd85d");
        Box(x-15,h-32,31,5,"1c101b");
        Box(x-14,h-31,(int)Math.Ceiling(29*foe.Life/3),3,"e86852");
        if(windup)Ring(foe.Enemy,18,"faac48");
    }

    void AldrenPortrait(int x,int y)
    {
        Oval(x,y,23,23,"241a28");Oval(x,y,21,21,"c0995c");Oval(x,y,20,20,"20393b");
        for(int d=-1;d<=1;d+=2){
            Branch(x+d*4,y,x+d*14,y-17,4,"ba7a3b","ffe492",d*3);
            Branch(x+d*10,y-7,x+d*7,y-17,2,"d8a858","ffef92");
            Bud(x+12*d,y-7,d,true);
        }
        StagMask(x,y+1,true,false);
    }
    void StagMask(int x,int h,bool free,bool flash)
    {
        for(int j=-11;j<=14;j++){
            int w=j<0?12-j*j/16:12-j/2;
            Box(x-w-1,h+j,w*2+3,1,"241829");
            Box(x-w,h+j,w*2+1,1,flash?"ffffff":free?"d9c99f":"9a543a");
            Box(x-w,h+j,3,1,free?"fefbda":"dc8953");
            Box(x+w-3,h+j,4,1,free?"afa581":"5b2d31");
            Box(x-2,h+j,5,1,free?"fffde0":"f5cb86");
        }
        for(int d=-1;d<=1;d+=2){
            Stroke(x+d*10,h-5,x+d*4,h+9,4,free?"876548":"48202c");
            Stroke(x+d*10,h-2,x+d*4,h+1,3,"2c1c29");
            Stroke(x+d*9,h-2,x+d*5,h,1,free?"ffda78":"ff642f");
            Box(x+d*7,h-2,1,2,"fffdb7");
        }
        Diamond(x,h-7,free?"76ebae":"ff8f39");
        Oval(x,h+13,6,5,"e6ba81");Oval(x,h+15,5,3,"281929");
        Box(x-3,h+13,5,1,"926051");
    }
    void Stag(Sanctuary s)
    {
        var phase=s.Phase;
        if(phase==Sanctuary.Move.Quiet){
            if(!visit.Progress.Spring)SpringGem(240,115+(int)(Math.Sin(clock*3)*2));
            return;
        }
        var p=s.Stag.Enemy;
        int x=(int)p.X,y=(int)p.Y;
        SpringAttacks(s);
        SpringRoots(s,false);
        bool free=s.Ending;
        float release=phase==Sanctuary.Move.Release?1-s.Time/Sanctuary.ReleaseSeconds:0;
        float bow=phase==Sanctuary.Move.Bow?1-s.Time/Sanctuary.BowSeconds:free?1:0;
        if(release>0)ReturnSpring(x,y,release);
        if(release>=.48f)return;
        using var backdrop=release>0?frame.GetRegion(new(0,0,480,270)):null;
        float rear=phase==Sanctuary.Move.Rear?Math.Clamp(s.Time*5,0,1)*Math.Clamp((1.1f-s.Time)*4,0,1):0;
        int bob=(int)(2*Math.Sin(clock*4)-rear*12+9*s.Dust/.7f);
        int h=y-47+bob+(int)(17*Math.Sin(bow*1.8f))+(phase==Sanctuary.Move.Stunned?15:0);
        string hide=free?"c1b797":"723933",edge=free?"fff3bd":"c06c3b";
        Oval(x,y,30,7,"171421");
        for(int d=-1;d<=1;d+=2){
            for(int j=1;j>=0;j--){
                int stride=phase==Sanctuary.Move.Charge?(int)(9*Math.Sin(clock*25+j*3))*d:0;
                int toe=x+d*(10+9*j)+stride,heel=y-j*9-(j==0?(int)(rear*20):0);
                if(phase==Sanctuary.Move.Scrape && j==0 && d==1)heel-=(int)(9*Math.Abs(Math.Sin(s.Time*6)));
                int knee=x+d*(14+j*6),mid=(y-30+bob+heel)/2;
                Stroke(x+d*12,y-31+bob,knee,mid,8,"211522");
                Stroke(x+d*12,y-31+bob,knee,mid,5,hide);
                Stroke(knee,mid,toe,heel,6,"211522");Stroke(knee,mid,toe,heel-3,3,edge);
                Box(toe-3,heel-5,6,2,"db9e50");Box(toe-4,heel-2,8,3,"181221");
            }
        }
        Oval(x,y-34+bob,23,21,"241727");Oval(x,y-35+bob,21,19,hide);
        for(int d=-1;d<=1;d+=2){
            for(int j=0;j<8;j++){
                int u=x+d*(18-j),v=y-42+bob+j*3;
                Branch(u,v,u-8*d,v+9,6,hide,edge,2*d);
                Box(u-2,v,2,1,"f2be77");
            }
            Branch(x+6*d,h-3,x+26*d,h-11,9,hide,edge);
            Stroke(x+11*d,h-5,x+21*d,h-10,2,"4a202b");
            string horn=free?"dfae58":"a95831";
            int tip=h-37+(int)(bow*9);
            Branch(x+6*d,h-7,x+41*d,tip,7,horn,"ffd789",8*d);
            Branch(x+16*d,h-12,x+13*d,h-29,4,horn,"ffd789",-3*d);
            Branch(x+25*d,h-15,x+27*d,tip-3,4,horn,"ffd789",-3*d);
            Branch(x+34*d,h-22,x+49*d,tip+6,3,horn,"ffcb6e",4*d);
            for(int i=0;i<3;i++){
                int u=x+d*(15+i*10),v=h-21-i*3;
                Bud(u,v,d,free);Bud(u,v-4,-d,free);
            }
        }
        StagMask(x,h,free,s.Stag.Flash>0);
        SpringRoots(s,true);
        if(backdrop!=null){
            // Let light pass through the stag from the hooves up to the antlers.
            for(int j=Math.Max(0,y-93);j<=Math.Min(y+7,269);j++)
                for(int i=Math.Max(0,x-53);i<=Math.Min(479,x+53);i++){
                    float fleck=(i*71+j*13+i*j)%29/29f;
                    if(release*250>y-j+fleck*25)
                        frame.SetPixel(i,j,backdrop.GetPixel(i,j));
                }
        }
        if(!free){
            Box(166,11,148,9,"18111e");Box(168,13,144,5,"79453a");
            Box(169,14,(int)(142*s.Stag.Life/Sanctuary.Life),3,s.Vulnerable?"ffe69a":"d6553b");
            Diamond(166,15,"eab568");Diamond(314,15,"eab568");
        }
    }
}
