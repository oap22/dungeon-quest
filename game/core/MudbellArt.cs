using Godot;
using System;
using System.IO;
using System.Linq;
using V=System.Numerics.Vector2;

// Mudbell. It has sat in the mud below the mill for so long that the village set its clocks by it.
static partial class Bestiary
{
    internal const string ToadSkin="15161a 303626 5f6340 948f5c c9be88",ToadBelly="2c2420 5a4a38 94805c c8b284 ece0b8",ToadThroat="4a2430 94505a d4887c f4c09c fff0cc",
        ToadBell="4a2c1c 94602c dca04a ffd880 fffbe0",ToadEye="7a3c14 d08a30 ffd070 fff2c0 ffffff",MudRamp="0e0c10 1e1a1a 332a24 4e4032 6c5a44";
    // Warts, wet light and old mud lines.
    static int Warty(float u,float v)
    {
        float a=MathF.Sin(u*19+MathF.Sin(v*13)*1.7f)*MathF.Sin(v*17+MathF.Sin(u*11)*1.4f);
        return a>.72f?1:a<-.78f?-1:0;
    }
    /// <param name="full">0 to 5: how far the throat is filled. At 5 it is a bell.</param>
    /// <param name="mouth">0 shut, 3 wide open.</param>
    /// <param name="eyes">0 shut, 1 sunk into the head, 2 open, 3 wide with pain.</param>
    /// <param name="stars">False when the stars in the mouth have gone out.</param>
    internal static void Toad(Clay c,int full,int mouth,int eyes,int look,int beat,bool leap,int stars)
    {
        float b=MathF.Sin(beat*MathF.Tau/6)*1.2f,d0=leap?-6:0;
        // Back legs, folded like great knees.
        for(int d=-1;d<=1;d+=2){
            if(leap){
                c.Tube(ToadSkin,Warty,d*44,-34,17,d*62,-14,11,d*54,12,7);
                for(int i=-1;i<=1;i++)c.Tube(ToadSkin,d*54,12,4,d*54+i*8,25-Math.Abs(i)*3,1.8f);
            }else{
                c.Ball(d*56,-20+b*.4f,23,21,ToadSkin,d*.35f,Warty);
                c.Ball(d*58,-31+b*.4f,14,8,ToadSkin,d*.3f,Warty);
                c.Tube(ToadSkin,d*66,-6,8,d*78,-2,4,d*86,0,2);c.Tube(ToadSkin,d*66,-5,7,d*76,3,3.6f,d*82,5,1.8f);
            }
        }
        // The back is a hill. Duckweed grows on it.
        c.Ball(0,-46+b+d0,61,38,ToadSkin,0,Warty);
        c.Ball(0,-60+b+d0,54,25,ToadSkin,0,Warty);
        foreach(var (x,y,r) in new[]{(-20f,-79f,4.2f),(-8f,-84f,3f),(15f,-81f,4.6f),(27f,-75f,3.2f),(-50f,-60f,4f),(-55f,-48f,3f),(52f,-58f,4.4f),(57f,-46f,3f),(-42f,-70f,2.8f),(44f,-70f,2.6f),(3f,-76f,2.6f)})c.Ball(x,y+b+d0,r,r*.8f,"303626 5f6340 948f5c c9be88 fff8d0");
        foreach(var (x,y) in new[]{(-14,-86),(-10,-82),(8,-86),(21,-82),(33,-78),(-31,-79),(-26,-75),(36,-72),(-46,-66),(48,-64)}){c.Dot(x,y+b+d0,3,2,"3c6a34");c.Dot(x,y+b+d0,2,1,"8cc060");}
        // Jaw and mouth. Inside there is no tongue at first, only a clear night.
        float jaw=mouth*3.4f,top=-57+b+d0-mouth*1.2f;
        c.Ball(0,-41+b+d0+jaw,49,17+mouth,ToadSkin,0,(u,v)=>v<-.2f?0:Warty(u,v));
        c.Ball(0,-38+b+d0+jaw,44,14+mouth,ToadBelly);
        if(mouth>0){
            float h=2.5f+mouth*3.6f,y=top+4+h*.75f;
            c.Ball(0,y,46,h+2.4f,"15161a 15161a 303626 5f6340 948f5c");
            c.Ball(0,y+.6f,43,h,"05050e 07071a 0b0c26 131440 1c1c58");
            var random=new Random(9);
            for(int i=0;i<74;i++){
                float a=random.NextSingle()*MathF.Tau,r=MathF.Sqrt(random.NextSingle())*.92f;
                int u=(int)(MathF.Cos(a)*r*42),v=(int)(y+MathF.Sin(a)*r*h);
                bool big=random.Next(9)==0;string ink=random.Next(5)==0?"ffd890":random.Next(3)==0?"a8c0ff":"ffffff";
                // One after the other they go out.
                if(i%4>=stars)continue;
                c.Dot(u,v,1,1,ink);if(big && h>6){c.Dot(u-1,v,3,1,ink);c.Dot(u,v-1,1,3,ink);}
            }
        }else{
            for(int i=-46;i<=46;i++){float y=-52+b+d0+MathF.Cos(i*.034f)*4.4f-(Math.Abs(i)>40?(Math.Abs(i)-40)*.7f:0);c.Dot(i,y,1,2,"15161a");c.Dot(i,y+2,1,1,"948f5c");if(i%23==0)c.Dot(i,y,1,1,"ffffff");}
        }
        // The throat. When it is full it has the shape and the shine of a bell.
        float t=full/5f,w=30+t*17,hh=9+t*18,ty=-31+b+d0+jaw+t*6;
        string ramp=full>=4?ToadBell:ToadThroat;
        c.Ball(0,ty,w,hh,ramp,0,(u,v)=>full<2?MathF.Abs(MathF.IEEERemainder(u*7,1))<.1f?-1:0:
            v is >.5f and <.62f || full>=4 && v is >-.36f and <-.28f?-1:v is >.62f and <.8f?1:MathF.Abs(MathF.IEEERemainder(u*5+v*.6f,1))<.045f && v<.4f?-1:0);
        if(full>=3){for(int i=0;i<5+full;i++)c.Dot(-w*.55f+i*1.6f,ty-hh*.62f+(i>6?i-6:0),2,1,"ffffff");c.Dot(-w*.62f,ty-hh*.4f,2,4,"ffffff");}
        // Front legs hold up the weight.
        for(int d=-1;d<=1;d+=2){
            if(leap){c.Tube(ToadSkin,Warty,d*46,-36,12,d*66,-40,8,d*78,-54,5);for(int i=-1;i<=1;i++)c.Tube(ToadSkin,d*78,-54,3.4f,d*(86-Math.Abs(i)*2),-60+i*8,1.6f);continue;}
            c.Tube(ToadSkin,Warty,d*47,-34+b,13,d*61,-17,10,d*46,-4,7.4f);
            for(int i=0;i<4;i++){float x=d*(33+i*7.5f),y=3.5f-Math.Abs(i-1.4f)*1.7f;c.Tube(ToadSkin,d*46,-4,4,(x+d*46)/2,-3,3,x,y,2.2f);c.Dot(x-1,y-2,1,1,"fff8d0");}
        }
        // Eyes on two hills. They see you before you see them.
        float ey=eyes==1?9:eyes==0?4:0;
        for(int d=-1;d<=1;d+=2){
            float x=d*35,y=-83+b+d0+ey;
            c.Ball(x,y+3,15.5f,14.5f-ey*.4f,ToadSkin,0,Warty);
            if(eyes<=1){c.Ball(x,y-1,12,9-eyes*2,ToadSkin);for(int i=-9;i<=9;i++)c.Dot(x+i,y+2+(81-i*i)*.03f,1,2,"15161a");if(eyes==1)for(int i=-5;i<=5;i++)c.Dot(x+i,y+3+(25-i*i)*.05f,1,1,"ffd070");continue;}
            c.Ball(x,y,12.4f,11.6f,"0c0a10 15161a 1e1a1a 303626 5f6340");
            c.Ball(x+look,y,10.4f,9.8f,ToadEye,0,(u,v)=>MathF.Abs(MathF.IEEERemainder(MathF.Atan2(v,u)*2.2f,1))<.13f && u*u+v*v>.2f?-1:0);
            float p=eyes==3?1:2;
            for(int i=-7;i<=7;i++){float wide=p*(1-i*i/52f)+.6f;c.Dot(x+look*2.4f-wide,y+i,(int)MathF.Ceiling(wide*2),1,"0c0a10");}
            // A star where the light should be.
            c.Dot(x+look*2.4f-.5f,y-1,1,1,"a8c0ff");c.Dot(x-5+look,y-6,3,2,"ffffff");c.Dot(x-6+look,y-4,1,2,"ffffff");
            c.Tube(ToadSkin,x-12,y-3,3,x,y-12,3.6f,x+12,y-3,3);
        }
        c.Dot(-7,-72+b+d0,3,2,"15161a");c.Dot(5,-72+b+d0,3,2,"15161a");
        // Mud runs off it.
        if(!leap)foreach(var (x,h) in new[]{(-63,9),(-52,5),(-24,4),(-9,6),(17,5),(29,4),(55,6),(67,9)}){c.Dot(x,-h+2,2,h,"1e1a1a");c.Dot(x,-h+2,1,h-2,"4e4032");}
    }
    internal static void Toadlet(Clay c,int full,bool leap,int eyes)
    {
        float t=full/3f;
        for(int d=-1;d<=1;d+=2){
            if(leap){c.Tube(ToadSkin,d*12,-9,6,d*18,-2,4,d*15,7,2);c.Tube(ToadSkin,d*11,-12,4,d*18,-15,3,d*22,-20,1.4f);}
            else{c.Ball(d*15,-6,7,6.4f,ToadSkin,d*.3f);c.Tube(ToadSkin,d*11,-8,4,d*16,-3,3,d*11,0,2);for(int i=0;i<3;i++)c.Dot(d*(8+i*3)-1,0,2,2,"948f5c");}
        }
        c.Ball(0,-13,18,12,ToadSkin,0,Warty);
        c.Ball(0,-10,14,6,ToadBelly);
        c.Ball(0,-7+t*1.5f,9+t*5,3.6f+t*5,full>=3?ToadBell:ToadThroat,0,(u,v)=>full>1&&v is >.4f and <.62f?-1:0);
        for(int i=-13;i<=13;i++)c.Dot(i,-15.5f+MathF.Cos(i*.1f)*1.8f,1,1,"15161a");
        for(int d=-1;d<=1;d+=2){
            c.Ball(d*10,-23,6,5.6f,ToadSkin);
            if(eyes==0){c.Dot(d*10-3,-23,7,1,"15161a");continue;}
            c.Ball(d*10,-23.5f,4.2f,4,ToadEye);c.Dot(d*10-1,-26,2,5,"0c0a10");c.Dot(d*10-2,-26,1,1,"ffffff");
        }
        c.Dot(-3,-24,2,1,"8cc060");c.Dot(3,-22,2,1,"8cc060");
    }
}

public partial class Room
{
    Canvas mudFloor;
    /// <summary>Wet mud over the old stone, with the marks of the last two hundred years.</summary>
    static void MudPool(Brush b)
    {
        string[] mud={"0e0c10","1a1618","2a2220","3e322a","564636","75624a"};
        for(int y=84;y<=236;y++)for(int x=-16;x<=496;x++){
            float dx=(x-250)/214f,dy=(y-158)/66f,edge=dx*dx+dy*dy+MathF.Sin(x*.11f+y*.07f)*.05f+MathF.Sin(x*.037f-y*.19f)*.07f;
            if(edge>1)continue;
            float wave=MathF.Sin(x*.05f+MathF.Sin(y*.09f)*2.2f)+MathF.Sin(y*.21f+x*.03f)*.8f;
            float light=2.1f+wave*.42f+(((x&1)*2+(y&1)*3)&3)*.24f-.36f-(edge>.93f?1.2f:edge>.87f?-.9f:0);
            // Still water in the hollows shows a sky that is not above.
            if(wave<-1.35f && edge<.8f){b.Box(x,y,1,1,(x*31+y*17)%97==0?"c8d8ff":(x+y)%5==0?"141838":"0c0e22");continue;}
            b.Box(x,y,1,1,mud[Math.Clamp((int)light,0,5)]);
        }
        var random=new Random(4);
        for(int i=0;i<120;i++){int x=random.Next(50,450),y=random.Next(98,220);float dx=(x-250)/200f,dy=(y-158)/58f;if(dx*dx+dy*dy>1)continue;b.Box(x,y+1,random.Next(2,6),1,"0e0c10");b.Box(x,y,random.Next(1,5),1,i%4==0?"94805c":"564636");}
        // Duckweed, reeds, and things that people dropped when the bell rang.
        for(int i=0;i<90;i++){float a=random.NextSingle()*MathF.Tau,r=.8f+random.NextSingle()*.16f;int x=(int)(250+MathF.Cos(a)*r*212),y=(int)(158+MathF.Sin(a)*r*64);b.Box(x,y,3,2,"2a4a28");b.Box(x,y,2,1,i%3==0?"b0d878":"5c9048");}
        foreach(var (x,y,h) in new[]{(58,120,26),(64,124,34),(71,119,22),(438,196,30),(445,200,36),(431,201,20),(66,204,24),(73,208,30),(430,112,20)}){
            // Each stem stands in a little mud and throws a thin shadow, so the floor beside it reads as floor.
            for(int k=0;k<10;k++)b.Sheet.SetPixel(x+1+k,y+1+k/2,new Color(.05f,.05f,.13f,.5f));
            b.Oval(x,y,5+h%3,2,"1a1618");b.Box(x-4+h%3,y-1,5,1,"3e322a");
            b.Set(x,y,20,48,c=>{c.Tube("1a2a18 2e4a28 5c8040 a0b868 e0e8a8",0,0,1.6f,(x%3-1)*2,-h*.6f,1.4f,(x%3-1)*4,-h,1);c.Tube("2a1812 4a2c1c 7e4e2c b07c48 e0b078",(x%3-1)*4,-h-4,2.4f,(x%3-1)*3,-h+4,2.6f);});
        }
        b.Set(150,212,40,24,c=>{c.Ball(0,-4,9,5,"2a1812 5e3820 94602c dca04a ffd880",.4f);c.Ball(-5,-2,3,4,"0e0c10 0e0c10 15161a 1e1a1a 2a2220");},20);
        b.Set(368,102,30,20,c=>{c.Tube("2a1812 4a2c1c 7e4e2c b07c48 e0b078",-9,0,2.4f,10,-5,2);c.Tube("2e3448 5a6480 98a4c0 d2dcec ffffff",9,-8,1.6f,13,-1,1.6f);},16);
    }
    void DrawToad(BellToad toad)
    {
        if(sculptRoom!="vault"){sculpts.Clear();sculptRoom="vault";}
        if(mudFloor==null){mudFloor=new Canvas();MudPool(new(mudFloor));}
        frame.Blend(mudFloor);
        // Bubbles rise and break, slowly.
        for(int i=0;i<7;i++){
            float t=(clock*.35f+i*.143f)%1;int bx=96+i*53,by=112+i*37%84;
            if(t<.7f){int r=1+(int)(t*4);Oval(bx,by,r+1,r,"0e0c10");Oval(bx,by-1,r,Math.Max(1,r-1),"564636");Box(bx-1,by-2,1,1,"e0d0a8");}
            else for(int k=0;k<10;k++){float a=k*MathF.Tau/10,r=4+(t-.7f)*24;frame.Tint(bx+(int)(MathF.Cos(a)*r),by+(int)(MathF.Sin(a)*r*.45f),Canvas.Ink("94805c"),1.2f-(t-.7f)*4);}
        }
        foreach(var blow in toad.Blows){MarkGround(blow,"ffa53c",84);Rung(blow);}
        var foes=visit.Hero.Fight.Foes;
        bool over=toad.Body.Life<=0;
        float after=toad.Past?99:toad.After;
        var all=new System.Collections.Generic.List<(float Y,Action Draw)>();
        if(!over || after<4.2f)all.Add((toad.State==BellToad.Do.Air?toad.Goal.Y+1:toad.Body.Enemy.Y,Great));
        for(int i=1;i<foes.Length;i++){int k=i;if(foes[i].Life>0 || over && after<1.6f && !toad.Past)all.Add((foes[i].Enemy.Y,()=>Little(k)));}
        foreach(var (y,draw) in all.OrderBy(a=>a.Y))Sorted(y,draw);
        if(!over)BossBar(toad.Body.Life/Encounter.BossLife,toad.Open || toad.Full?"f6ce60":"c34257",toad.Body.Flash>0);
        if(toad.State==BellToad.Do.Lick && !over)Sorted(toad.Body.Enemy.Y+1,Tongue);

        void Great()
        {
            float p=toad.Part,t=toad.T;
            int full=0,mouth=0,eyes=2,stars=4,beat=(int)(clock*4)%6;
            int look=Math.Clamp((int)MathF.Round((visit.Feet.X-toad.Body.Enemy.X)/60),-1,1);
            float lift=0,shake=0;bool leap=false;
            switch(toad.State){
                case BellToad.Do.Swell:full=Math.Min(5,1+(int)(p*6));shake=p>.75f?MathF.Sin(clock*40):0;break;
                case BellToad.Do.Ring:full=t<.12f?5:t<.24f?3:t<.4f?1:0;mouth=t<.5f?3:t<.7f?1:0;break;
                case BellToad.Do.Crouch:eyes=1;break;
                case BellToad.Do.Air:leap=true;eyes=1;lift=p<.3f?p/.3f*230:p>.78f?(1-p)/.22f*230:400;break;
                case BellToad.Do.Land:eyes=t<.4f?0:2;break;
                case BellToad.Do.Gape:mouth=Math.Min(3,1+(int)(p*7));stars=p<.35f?4:p<.55f?3:p<.72f?2:p<.86f?1:0;break;
                case BellToad.Do.Lick:mouth=t<.66f?3:1;stars=0;break;
                case BellToad.Do.Choke:eyes=3;mouth=t<1.9f?2:1;full=t<.1f?3:0;shake=t<.5f?MathF.Sin(clock*50)*2:0;break;
            }
            float sink=0;
            if(over){
                // It lets out one last breath and goes down where it sat.
                full=0;leap=false;lift=0;mouth=after<2.6f?2:0;eyes=after<.7f?3:after<1.6f?1:0;stars=after<1?4:after<1.6f?2:0;sink=Math.Max(0,after-1.4f)*38;shake=0;beat=0;
            }
            var foe=toad.Body;
            int x=(int)(foe.Enemy.X+shake),y=(int)foe.Enemy.Y;
            if(lift>0){
                // The shadow shows the place.
                int r=(int)(16+30*toad.Part),gx=(int)toad.Goal.X,gy=(int)toad.Goal.Y;
                frame.Contact(gx,gy,r,r/2,.35f+.35f*toad.Part);
                if(lift>=399)return;
            }
            int squash=toad.State==BellToad.Do.Crouch?(int)(p*7):toad.State==BellToad.Do.Land && toad.T<.18f?6:0;
            var model=Sculpt($"toad{full}{mouth}{eyes}{look}{beat}{leap}{stars}",210,150,120,1,c=>Bestiary.Toad(c,full,mouth,eyes,look,beat,leap,stars));
            bool hurt=foe.Flash>.09f && !over;
            var body=hurt?Flash(model.Body):model.Body;
            if(lift==0){frame.Contact(x,y-4,74,17,.6f);if(sink<60)Wallow(x,y,82-sink*.4f);}
            int cut=(int)sink+squash;
            frame.BlendRect(body,new(0,0,210,150-Math.Max(0,cut>0?cut+24:0)),new(x-105,y-120-(int)lift+cut));
            if(full>=4 && !over)frame.Glow(x,y-26,58,34,Canvas.Ink("ffd070"),.42f);
            if(mouth>0 && stars>0 && !over)frame.Glow(x,y-44,52,22,Canvas.Ink("8090ff"),.25f);
            if(toad.Open && !over)Stars(x,y-104,30);
            if(hurt)Burst(x,y-34,foe.Flash/.16f,foe.HeavyHit);
            if(over)for(int i=0;i<34;i++){
                // The night that was in it goes back up.
                float s=after-.5f-i*.055f;if(s is <0 or >2.4f)continue;
                float gx=x+(i*37%80-40)*(1+s*.5f)+MathF.Sin(s*3+i)*5,gy=y-44-s*62-s*s*9;
                if(gy<View.Top)continue;
                Box((int)gx,(int)gy,1,1,i%4==0?"ffd890":"ffffff");if(i%5==0){Box((int)gx-1,(int)gy,3,1,"a8c0ff");Box((int)gx,(int)gy-1,1,3,"a8c0ff");}
            }
        }
        void Wallow(int x,int y,float wide)
        {
            for(int i=0;i<70;i++){
                float a=i*MathF.Tau/70,r=1+.035f*MathF.Sin(i*3+clock*2);
                int u=x+(int)(MathF.Cos(a)*wide*r),v=y-6+(int)(MathF.Sin(a)*wide*.24f*r);
                if(v<86)continue;Box(u,v,3,1,i%4==0?"94805c":"564636");
            }
        }
        void Little(int i)
        {
            var foe=foes[i];
            var hop=toad.Hops[i-1];
            var echo=toad.Blows.Find(b=>b.Kind=="echo"+i && !b.Landed);
            int full=echo==null?0:Math.Min(3,(int)(echo.Progress*4));
            float lift=over?0:4*hop.T*(1-hop.T)*15;
            bool gone=over;
            var model=Sculpt($"toadlet{full}{lift>2}{gone}",60,56,42,1,c=>Bestiary.Toadlet(c,full,lift>2,gone?0:2));
            int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y,cut=over?(int)(after*16):0;
            frame.Contact(x,y,18,5,.5f);
            bool hurt=foe.Flash>.09f && !over;
            frame.BlendRect(hurt?Flash(model.Body):model.Body,new(0,0,60,Math.Max(1,56-(cut>0?cut+13:0))),new(x-30,y-42-(int)lift+cut));
            if(full>=3)frame.Glow(x,y-9,18,12,Canvas.Ink("ffd070"),.45f);
            if(hurt)Burst(x,y-14,foe.Flash/.16f,foe.HeavyHit);
            if(!over && foe.Life<Encounter.SmallLife)LifeBar(x,y-36,foe.Life/Encounter.SmallLife,foe.Flash>0);
        }
        void Tongue()
        {
            float t=toad.T,far=t<.12f?t/.12f:t<.45f?1:Math.Max(0,1-(t-.45f)/.25f);
            var from=toad.Body.Enemy+new V(0,-38);var tip=V.Lerp(from,toad.Goal+new V(0,-5),far);
            if(far<=0)return;
            float dip=far<1?0:4;
            for(int pass=0;pass<3;pass++){
                V old=from;
                for(int k=1;k<=16;k++){
                    float s=k/16f;var at=V.Lerp(from,tip,s)+new V(MathF.Sin(s*9+clock*24)*(1-far+.15f)*3,4*s*(1-s)*dip);
                    Streak(old.X,old.Y,at.X,at.Y,pass==0?11:pass==1?8:3,pass==0?"3a1424":pass==1?"b84a64":"f0909c");old=at;
                }
            }
            Oval((int)tip.X,(int)tip.Y,9,7,"3a1424");Oval((int)tip.X,(int)tip.Y,8,6,"c8566e");Oval((int)tip.X-2,(int)tip.Y-2,4,3,"ffb0b0");
            for(int i=0;i<5;i++)Box((int)tip.X-5+i*3,(int)tip.Y+(i%2)*2,1,1,"ffffff");
        }
        void Rung(Danger blow)
        {
            if(!blow.Landed)return;
            float t=blow.Age;int cxx=(int)blow.At.X,cyy=(int)blow.At.Y;
            bool bell=toad.Moves>0 && blow.Kind!="jump" && blow.Kind!="tongue";
            if(blow.Kind=="tongue")return;
            for(int ring=0;ring<3;ring++){
                float r=(t*3.4f-ring*.22f)*blow.Size;if(r<4 || r>blow.Size+ring)continue;
                float fade=1-t/.8f;int n=(int)(r*4);
                for(int i=0;i<n;i++){
                    float a=i*MathF.Tau/n;int u=cxx+(int)(MathF.Cos(a)*r),v=cyy+(int)(MathF.Sin(a)*r);
                    if(v<85 || v>236)continue;
                    float high=ring==0?3:1;
                    for(int h=0;h<=high;h++)frame.Tint(u,v-h,Canvas.Ink(bell?h==high?"fff6d0":"ffc860":h==high?"c8b284":"564636"),fade*(ring==0?.95f:.6f));
                }
            }
            if(blow.Kind=="jump" && t<.55f)nearer.Add(()=>{for(int i=0;i<46;i++){float a=i*2.399f,s=t/.55f,r=(24+i%7*9)*(.4f+s);Box((int)(cxx+MathF.Cos(a)*r*1.4f),(int)(cyy+MathF.Sin(a)*r*.5f-MathF.Sin(s*MathF.PI)*(14+i%5*9)),i%3+1,i%2+2,i%3==0?"94805c":i%3==1?"564636":"2a2220");}});
        }
    }

    void ToadLook(string folder,string save,string[] wanted)
    {
        mill=null;titleActive=false;
        var film=Array.Find(wanted,w=>w.StartsWith("film:"))?.Split(':');
        var sheet=new Canvas(View.Width*2,View.Height*((wanted.Length+1)/2));
        for(int k=0;k<wanted.Length;k++){
            var v=PracticeRoom.Start(PracticeRoom.Against(new(),PracticeRoom.Find("Mill:2")));
            v.Practice=null;visit=v;
            bool idle=wanted[k].EndsWith('!');
            string[] ask=wanted[k].TrimEnd('!').Split(':');
            float part=film==null && ask.Length>1?float.Parse(ask[1]):0;
            clock=7;
            var toad=visit.Toad;
            for(int i=0;i<60*120;i++){
                visit.Hero.ChangeHealth(9);
                if(film==null && ask[0]!="After")toad.Body.Life=Math.Max(toad.Body.Life,3);
                var (move,swing,aim)=visit.Hero.Fight.Cleared?default:MillProof.Answer(toad,visit);
                visit.Step(1f/60,idle?default:move,false,0,swing && !idle,true,aim);
                clock+=1f/60;
                if(film!=null){
                    float now=i/60f;if(now>=float.Parse(film[2]))break;
                    if(now>=float.Parse(film[1]) && i%(int)(60/float.Parse(film[3]))==0){Render();frame.SavePng(Path.Combine(folder,$"film-{i:00000}.png"));}
                    continue;
                }
                if(ask[0]=="After"?toad.After>=part && toad.Body.Life<=0:toad.State.ToString()==ask[0] && toad.Part>=part){
                    Render();frame.SavePng(Path.Combine(folder,wanted[k].Replace(':','-')+".png"));
                    sheet.BlitRect(frame,Canvas.Window,new(k%2*View.Width,k/2*View.Height));break;
                }
            }
        }
        if(film==null)sheet.SavePng(Path.Combine(folder,"sheet.png"));
    }
}
