using Godot;
using System;
using V=System.Numerics.Vector2;

// The fight before the game: black water-smooth stone, rain, seven far lights and something that is never seen whole.
public partial class Room
{
    const int DarkX=240,DarkY=150;
    /// <summary>The traveller has seen the first fight to its end once, so a later new game may skip it.</summary>
    bool seenFight;
    readonly float[] embers=new float[FirstFight.LightCount],hints=new float[4];
    float darkRain,lanternGlow,grasp;
    int lastFacing;
    void OpenDark()
    {
        Array.Clear(embers);Array.Clear(hints);
        darkRain=lanternGlow=grasp=0;
    }
    static float Toward(float value,float target,float step)=>value<target?Math.Min(target,value+step):Math.Max(target,value-step);
    void AgeDark(float dt)
    {
        if(visit.Vision is not {} v)return;
        if(v.Phase>=FirstFight.Move.Word && !seenFight){seenFight=true;SaveSettings();}
        if(v.Raining)darkRain+=dt;
        for(int i=0;i<embers.Length;i++)embers[i]=Toward(embers[i],v.Lit(i)?1:0,dt*9);
        lanternGlow=Toward(lanternGlow,v.Lantern?1:0,dt*(v.Lantern?2.2f:5));
        float reach=v.Phase switch{
            FirstFight.Move.Shadow=>.86f*Math.Clamp(v.Time/(v.WarningSeconds*.72f),0,1),
            FirstFight.Move.Strike=>1,
            FirstFight.Move.Linger=>v.Strikes==0?.8f:1,_=>0};
        grasp=reach<grasp?Toward(grasp,reach,dt*3.4f):reach;
        // Each hint waits its turn and leaves when its button has been used.
        bool[] want={!v.Moved,!v.Struck,!v.Guarded && v.Strikes>0,!v.Dodged && v.Warning};
        for(int i=0;i<4;i++)hints[i]=Toward(hints[i],want[i] && v.Fighting && v.Fought>.7f?1:0,dt*4);
    }
    void DrawDark()
    {
        frame.Fill(Colors.Black);
        var v=visit.Vision;
        if(v==null || v.Phase is FirstFight.Move.Black or FirstFight.Move.Word)
        {
            if(v?.Phase==FirstFight.Move.Word && v.Time is >.3f and <1.7f){
                const string again="Again.";
                Label(again,DarkX-Width(again)/2,130,"type");
            }
            return;
        }
        if(v.Phase>=FirstFight.Move.Rain){TitleCard(v);return;}
        int px=(int)MathF.Round(visit.Feet.X-visit.Camera.X),py=(int)MathF.Round(visit.Feet.Y-visit.Camera.Y);
        if(v.Phase!=FirstFight.Move.Stopped || lanternGlow>0){
            WetStone(px,py);
            for(int i=0;i<embers.Length;i++)Ember(i);
            Reflection(v,px,py);
            Fingers(v,px,py);
            Rings(px,py);
            if(lanternGlow>.02f){
                var hero=visit.Hero;
                DrawEquipped(px,py);
                // The lantern hangs from the belt, on the side of the shield.
                if(hero.Facing is not (5 or 6 or 7)){
                    int x=px+(hero.Facing is 0 or 1?-3:hero.Facing==4?3:5),y=py-17;
                    Box(x-1,y-3,3,1,"6b4a34");Box(x-2,y-2,5,7,"20140f");Box(x-1,y-1,3,5,"ffb648");Box(x,y,1,3,"fff3c4");
                }
                if(v.Battle.Impact>0)Clash(px,py,v.Battle);
            }
            if(lanternGlow<1){
                // Everything the lantern showed goes with it.
                frame.Wash(Colors.Black,1-lanternGlow);
                for(int i=0;i<embers.Length;i++)Ember(i);
            }
        }
        DarkRain(px,py);
        float health=visit.Hero.Hearts/visit.Hero.MaxHearts;
        if(v.Fighting && health<1)frame.Vignette((1-health)*.8f);
        if(v.Phase==FirstFight.Move.Linger && v.Strikes==0)frame.Wash(Colors.Black,Math.Clamp(1-v.Time/.35f,0,1));
        DarkHints(v);
        if(seenFight && v.Fighting && v.Fought<6){
            string skip=ActKey+"   Skip";
            Label(skip,View.Right-14-Width(skip),Foot(253),"faint");
        }
    }
    // The grain of the stone by place, kept in a tile that wraps. Walking only adds the new edge.
    const int GrainWide=512,GrainHigh=256;
    readonly float[] grains=new float[GrainWide*GrainHigh];
    readonly long[] grainAt=new long[GrainWide*GrainHigh];
    // Large still slabs. They shine only where the lantern reaches.
    void WetStone(int px,int py)
    {
        const int rx=132,ry=92;
        float breath=1+.03f*MathF.Sin(clock*7)+.02f*MathF.Sin(clock*17);
        var far=Canvas.Ink("05060b");
        frame.FillRect(Canvas.Window,far);
        for(int y=Math.Max(View.Top,py-ry);y<=Math.Min(View.Bottom-1,py+ry);y++)for(int x=px-rx;x<=px+rx;x+=2){
            float u=(x-px)/(float)rx,w=(y-py)/(float)ry,d=(u*u+w*w)/breath;
            if(d>=1)continue;
            float light=(1-d)*(1-d)*lanternGlow;
            int a=x+cx,b=y+cy;
            int cell=(b&GrainHigh-1)*GrainWide+(a&GrainWide-1);
            // Zero is an empty cell, so every real place has its lowest bit set.
            long place=((long)a<<32|(uint)b)<<1|1;
            if(grainAt[cell]!=place){grainAt[cell]=place;grains[cell]=Noise(a,b*2,37)*.6f+Noise(a,b*3,11)*.4f;}
            float grain=grains[cell];
            // A long soft shine lies across the stone below the lantern.
            float shine=Math.Max(0,grain-.62f)*1.5f;
            float r=.02f+light*(.25f+shine),g=.024f+light*(.19f+shine*.72f),blue=.043f+light*(.15f+shine*.42f);
            frame.FillRect(x,y,2,1,Canvas.Bits(new Color(r,g,blue)));
        }
        // A few seams tell the traveller that the floor moves under them.
        uint seam=Canvas.Bits("b98a5c");
        for(int k=-4;k<=4;k++){
            int row=(int)Math.Floor(cy/74f)+k,y=row*74-cy+py/74;
            for(int x=px-rx;x<px+rx;x++){
                int yy=y+(int)(Noise(x+cx,row*91,60)*16);
                float u=(x-px)/(float)rx,w=(yy-py)/(float)ry,d=u*u+w*w;
                if(d<1){frame.Tint(x,yy,0xff000000,Canvas.Weight(.4f*(1-d)*lanternGlow));frame.Tint(x,yy+1,seam,Canvas.Weight(.16f*(1-d)*lanternGlow));}
            }
        }
        for(int k=-3;k<=3;k++){
            int column=(int)Math.Floor(cx/118f)+k+2,x=column*118-cx;
            for(int y=py-ry;y<py+ry;y++){
                int xx=x+(int)(Noise(column*77,y+cy,48)*18);
                float u=(xx-px)/(float)rx,w=(y-py)/(float)ry,d=u*u+w*w;
                if(d<1)frame.Tint(xx,y,0xff000000,Canvas.Weight(.5f*(1-d)*lanternGlow));
            }
        }
    }
    void Ember(int i)
    {
        float glow=embers[i];
        if(glow<.02f)return;
        var at=FirstFight.Light(i);
        int x=DarkX+(int)at.X,y=135+(int)at.Y;
        float flicker=glow*(.85f+.15f*MathF.Sin(clock*(2.1f+i*.3f)+i*2));
        frame.Glow(x,y,26,20,Canvas.Ink("ff9a3c"),.8f*flicker);
        for(int j=-2;j<=2;j++)for(int k=-2;k<=2;k++)if(k*k+j*j<=5)frame.Tint(x+k,y+j,Canvas.Bits("f08a30"),Canvas.Weight(.8f*flicker));
        frame.Tint(x-1,y,Canvas.Bits("ffb648"),Canvas.Weight(flicker));frame.Tint(x+1,y,Canvas.Bits("ffb648"),Canvas.Weight(flicker));
        frame.Tint(x,y-1,Canvas.Bits("ffb648"),Canvas.Weight(flicker));frame.Tint(x,y+1,Canvas.Bits("ff8a30"),Canvas.Weight(flicker));
        frame.Tint(x,y,Canvas.Bits("fff0c0"),Canvas.Weight(flicker));
        // Its own small mark on the wet stone.
        for(int j=0;j<11;j++){
            int sway=(int)MathF.Round(1.4f*MathF.Sin(j*1.9f+darkRain*5+i));
            for(int k=-1;k<=1;k++)frame.Tint(x+sway+k,y+9+j*2,Canvas.Bits("e08a3c"),Canvas.Weight((k==0?.6f:.25f)*flicker*(1-j/11f)));
        }
    }
    void Reflection(FirstFight v,int px,int py)
    {
        var hero=visit.Hero;
        bool still=v.Phase>=FirstFight.Move.Still;
        var strip=outfit.Pose(hero,visit.Gear,idle,jog,clock);int pose=0;
        int x=px,y=py;
        float slide=v.Ahead;
        if(still){
            // It has stopped copying the traveller. The sword goes down.
            x=(int)MathF.Round(v.StillAt.X-visit.Camera.X);y=(int)MathF.Round(v.StillAt.Y-visit.Camera.Y);
            bool down=v.Phase>FirstFight.Move.Still || v.Time>.8f;
            if(v.Phase==FirstFight.Move.Still && v.Time<.05f)lastFacing=hero.Facing;
            int d=down?2:lastFacing;
            strip=outfit.Strip(idle[d],visit.Gear,d,false);
        }else if(slide>0){
            var way=v.Across*v.Side;
            x+=(int)MathF.Round(way.X*30*slide);y+=(int)MathF.Round(way.Y*20*slide);
            if(slide<1){
                int d=Mathf.PosMod(Mathf.RoundToInt(MathF.Atan2(way.Y,way.X)*4/MathF.PI),8);
                strip=outfit.Strip(jog[d],visit.Gear,d,true);pose=(int)(clock*24)%24;
            }
        }
        float strength=still?.78f:.5f;
        var plate=Flat(strip);
        var (cool,blue)=(mirrorCool,mirrorBlue);
        for(int j=0;j<Outfit.Foot;j++){
            int row=Outfit.Foot-1-j,sway=still?0:(int)MathF.Round(1.1f*MathF.Sin(j*.55f+darkRain*6)*j/22f);
            float fade=strength*Math.Max(0,1-j/64f)*lanternGlow;
            int part=Canvas.Weight(fade);
            for(int i=0;i<Outfit.Width;i++){
                uint c=plate.Pixels[row*plate.Width+pose*Outfit.Width+i];
                // 102 of 255 is .4.
                if(c>>24<102)continue;
                frame.Tint(x-Outfit.Width/2+i+sway,y+1+j,cool[c&255]|cool[c>>8&255]<<8|blue[c>>16&255]<<16|0xff000000,part);
            }
        }
    }
    static Canvas.Sheet Flat(Image picture)=>Canvas.Read(picture);
    static Canvas.Sheet Flat(Canvas picture)=>new(picture.Pixels,picture.Width,picture.Height);
    static Canvas.Sheet Flat(Canvas.Sheet picture)=>picture;
    // Every byte as the wet stone gives it back.
    static readonly uint[] mirrorCool=Dimmed(.72f),mirrorBlue=Dimmed(.86f);
    static uint[] Dimmed(float amount)
    {
        var all=new uint[256];
        for(int i=0;i<256;i++)all[i]=Canvas.Bits(new Color(i/255f*amount,0,0))&255;
        return all;
    }
    // Only the hand of it, and only as a hole in the light.
    void Fingers(FirstFight v,int px,int py)
    {
        if(grasp<=0)return;
        V toward=v.Toward,across=v.Across;
        var (from,to)=v.Lane;
        if(v.Strikes==0 && v.Phase==FirstFight.Move.Linger){from=-FirstFight.Even;to=FirstFight.Even;}
        float back=v.Side==0?FirstFight.Behind:FirstFight.FarBehind;
        int count=v.Side==0?4:6;
        var root=v.Origin-new V(cx,cy);
        bool hurt=v.Battle.Foes[0].Flash>0;
        uint black=Canvas.Bits("020206"),rimInk=Canvas.Bits(hurt?"fff3c8":v.Phase==FirstFight.Move.Strike?"d8c8f0":"57486e");
        for(int f=0;f<count;f++){
            float lane=from+(to-from)*(f+.5f)/count,half=(to-from)/count*.52f;
            // The middle fingers reach a little further than the outer ones.
            float bow=1-MathF.Abs((f+.5f)/count*2-1)*.22f;
            float tip=150-(150+back*bow)*grasp;
            // While it lingers the fingers curl up beside the traveller, within reach of the sword.
            for(float s=150;s>tip;s-=.5f){
                int fade=Canvas.Weight(.62f*Math.Clamp((150-s)/60,0,1));
                float near=(s-tip)/18,wide=half*Math.Min(1,near<1?MathF.Sqrt(Math.Max(0,near)):1);
                float joint=1+.16f*MathF.Sin(s*.21f+f*1.7f),bend=lane+3*MathF.Sin(s*.045f+f)*(s/90);
                int w=Math.Max(1,(int)(wide*joint));
                var spine=root+toward*s;
                for(float k=-w;k<=w;k+=.5f){
                    var at=spine+across*(bend+k);
                    frame.Tint((int)MathF.Round(at.X),(int)MathF.Round(at.Y),black,fade);
                }
                foreach(int side in new[]{-1,1}){
                    var rim=root+toward*s+across*(bend+side*(w+1));
                    int x=(int)MathF.Round(rim.X),y=(int)MathF.Round(rim.Y);
                    float u=(x-px)/132f,q=(y-py)/92f,light=Math.Max(0,1-u*u-q*q);
                    frame.Tint(x,y,rimInk,Canvas.Weight((hurt?.9f:.75f)*light));
                }
            }
        }
        if(v.Phase==FirstFight.Move.Strike)
            for(int f=0;f<count;f++){
                float lane=from+(to-from)*(f+.5f)/count;
                for(float s=46;s>-back;s-=1){
                    var at=root+toward*s+across*lane;
                    frame.Tint((int)at.X,(int)at.Y,Canvas.Bits("f2ecff"),Canvas.Weight(.75f*(1-v.Time/.14f)));
                }
            }
        if(hurt){
            var hit=root+toward*24;
            Burst((int)hit.X,(int)hit.Y-14,v.Battle.Foes[0].Flash/.16f,false);
        }
    }
    static readonly (float Cos,float Sin)[] rippleTurns=Turns(16);
    static (float,float)[] Turns(int count)
    {
        var all=new (float,float)[count];
        for(int a=0;a<count;a++){float angle=a*MathF.Tau/count;all[a]=(MathF.Cos(angle),MathF.Sin(angle));}
        return all;
    }
    void Rings(int px,int py)
    {
        uint gold=Canvas.Bits("ffd9a0");
        for(int i=0;i<26;i++){
            float t=darkRain*1.5f+i*.37f;
            int turn=(int)t;
            float age=t-turn;
            int x=px-116+Hash(i,turn)%232,y=py-78+Hash(turn,i)%156;
            float u=(x-px)/132f,w=(y-py)/92f,light=Math.Max(0,1-u*u-w*w)*lanternGlow*(1-age);
            int r=1+(int)(age*7);
            int part=Canvas.Weight(light*.42f);
            for(int a=0;a<16;a++){
                var (cos,sin)=rippleTurns[a];
                frame.Tint(x+(int)MathF.Round(r*cos),y+(int)MathF.Round(r*.5f*sin),gold,part);
            }
        }
    }
    // Rain without a sky. It falls straight down and shines near the lantern.
    void DarkRain(int px,int py)
    {
        var v=visit.Vision;
        uint warmDrop=Canvas.Bits("ffe2b4"),coldDrop=Canvas.Bits("7f93b0");
        float all=v.Phase==FirstFight.Move.Stopped?Math.Clamp(1.4f-v.Time,0,1):1;
        for(int i=0;i<300;i++){
            int near=i%3,x=View.Left+Hash(i,17)%View.Width;
            int y=View.Top-9+Mathf.PosMod(Hash(i,18)+(int)(darkRain*(210+near*70)),View.Height+10);
            float u=(x-px)/150f,w=(y-py)/120f,light=Math.Max(0,1-u*u-w*w)*lanternGlow;
            for(int j=0;j<4+near*2;j++)
                frame.Tint(x,y+j,light>.05f?warmDrop:coldDrop,Canvas.Weight((.13f+light*.42f)*all*(.4f+j*.1f)));
        }
    }
    void DarkHints(FirstFight v)
    {
        (string Button,string Text)[] rows={
            (WalkName,"Move"),(ButtonFor(Deed.Sword),"Strike"),
            ((guardPress?"":"Hold ")+ButtonFor(Deed.Guard),"Block"),("","Step out of the shadow")};
        int total=0;
        for(int i=0;i<4;i++)if(hints[i]>.5f)total+=Size(i)+14;
        int x=DarkX-(total-14)/2,y=Foot(250);
        for(int i=0;i<4;i++){
            if(hints[i]<=.5f)continue;
            if(rows[i].Button!=""){
                int wide=Width(rows[i].Button)+8;
                Box(x,y-4,wide,15,"8a5a35");Box(x+1,y-3,wide-2,13,"17111d");
                Label(rows[i].Button,x+4,y,"gold");
                Label(rows[i].Text,x+wide+5,y,"type");
            }else Label(rows[i].Text,x,y,"type");
            x+=Size(i)+14;
        }
        int Size(int i)=>Width(rows[i].Text)+(rows[i].Button==""?0:Width(rows[i].Button)+13);
    }
    Canvas card;
    // The lantern on the leaning post and the sword in the mud, cut close from the title picture.
    void TitleCard(FirstFight v)
    {
        float show=v.Phase==FirstFight.Move.Title?Math.Min(Math.Clamp((v.Time-.1f)/1.2f,0,1),Math.Clamp((FirstFight.TitleSeconds-.1f-v.Time)/.9f,0,1)):0;
        if(show>0){
            if(card==null){
                card=new Canvas();
                var plate=art["willowbrook"];
                for(int y=0;y<View.Height;y++)for(int x=0;x<View.Width;x++){
                    // Twice the size, so the post and the sword fill the right side.
                    int u=226+x/2,w=88+y/2;
                    var c=plate.GetPixel(u,w);
                    float dx=(u-419)/76f,dy=(w-178)/92f,far=dx*dx+dy*dy;
                    float dim=Mathf.SmoothStep(1.25f,.2f,far);dim*=dim;
                    card.SetPixel(View.Left+x,View.Top+y,new Color(c.R*dim,c.G*dim,c.B*dim*.95f));
                }
                Word(card,"DUNGEON",96,3,76);
                Word(card,"QUEST",134,4,76);
            }
            frame.Blit(card);
            // Lantern light breathes. World pixel (427,148) sits at stage (322,75).
            frame.Glow(322,75,74,66,Colors.Gold,.16f+.05f*MathF.Sin(clock*6)+.03f*MathF.Sin(clock*13));
            frame.Wash(Colors.Black,1-show);
        }
        uint drop=Canvas.Bits("b9dcf0");
        for(int i=0;i<240;i++){
            int near=i%3,x=View.Left+Hash(i,17)%View.Width;
            int y=View.Top-9+Mathf.PosMod(Hash(i,18)+(int)(darkRain*(210+near*70)),View.Height+10);
            for(int j=0;j<4+near*2;j++)frame.Tint(x,y+j,drop,Canvas.Weight(.1f+near*.04f));
        }
    }
}
