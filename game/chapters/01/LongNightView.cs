using Godot;
using System;
using System.Linq;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawNight()
    {
        var p=visit.Progress;
        bool away=visit.Map==Visit.Place.Country;
        if(away && p.Area=="junction"){
            int x=(int)Visit.PassageGate.X-cx,y=(int)Visit.PassageGate.Y-cy;
            for(int i=0;i<8;i++){
                int span=32-i*i/3;
                Box(x-span,y-i*7-7,span*2,7,"241d2d");
                for(int d=-1;d<=1;d+=2){
                    Box(x+d*span-6,y-i*7-7,13,6,"696270");
                    Box(x+d*span-5,y-i*7-7,11,1,"c7b592");
                }
            }
            for(int i=0;i<6;i++)Diamond(x-20+i*8,y-14,p.Passage?"ffda7b":"514e62");
        }
        if(visit.BridgeGuest && visit.Map==Visit.Place.Green)Person("Stranger","hood",(int)Visit.Crossing.X,(int)Visit.Crossing.Y);
        if(visit.Map==Visit.Place.Riverside && p.Searching && visit.Missing){
            for(int i=0;i<10;i++){
                int y=cy+30*i;
                int x=(int)Visit.RiverCenter(y)-cx+10*(i%2);
                Oval(x,y-cy,3,5,"58402d");Box(x-2,y-cy-5,4,2,"795035");
            }
            int toy=1770-cy,a=(int)Visit.RiverCenter(1770)-cx-21;
            Stroke(a,toy,a+13,toy-5,4,"d78b48");Stroke(a+5,toy-8,a+9,toy+4,3,"a34f39");
            if(Math.Abs(Visit.LostChild.Y-visit.Feet.Y)<190){
                var child=Visit.LostChild;
                Person("Pip","08",(int)child.X,(int)child.Y);
                if(visit.Line.StartsWith("The man from"))Box((int)child.X-cx-5,(int)child.Y-cy-29,11,3,"15101f");
            }
        }
        if(p.Escort && visit.Map is Visit.Place.Riverside or Visit.Place.Green or Visit.Place.Bridge or Visit.Place.Inn)
            Actor("08",(int)visit.Feet.X-23,(int)visit.Feet.Y+4,visit.Moving?4:3);
        if(p.Reunited && visit.Map==Visit.Place.Inn)Person("Pip","08",(int)Visit.FireSeat.X,(int)Visit.FireSeat.Y);
        if(visit.ShowDrawing)Drawing();
    }

    // A rounded stone or body part, lit from the upper left. Tones run from outline to highlight.
    static void Carve(Canvas target,float x0,float y0,float x1,float y1,float r0,float r1,string[] tones)
    {
        float u=x1-x0,v=y1-y0,length=Math.Max(.01f,u*u+v*v),reach=Math.Max(r0,r1)+2;
        for(int y=(int)(Math.Min(y0,y1)-reach);y<=Math.Max(y0,y1)+reach;y++)
        for(int x=(int)(Math.Min(x0,x1)-reach);x<=Math.Max(x0,x1)+reach;x++){
            float t=Math.Clamp(((x-x0)*u+(y-y0)*v)/length,0,1),r=r0+(r1-r0)*t;
            float dx=x-x0-u*t,dy=y-y0-v*t,d=MathF.Sqrt(dx*dx+dy*dy);
            if(d>r+.9f)continue;
            float lit=.5f-(dx*.62f+dy*.5f)/(r+.1f)*.6f;
            target.SetPixel(x,y,Canvas.Ink(tones[d>r?0:1+Math.Clamp((int)(lit*(tones.Length-1)),0,tones.Length-2)]));
        }
    }
    static void Limb(Canvas target,int x,int y,int u,int v,int size,string hex)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=n;i++)target.FillRect(new(x+(u-x)*i/n-size/2,y+(v-y)*i/n-size/2,size,size),Canvas.Ink(hex));
    }

    static readonly string[] Wardens={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    static readonly string[] Stone={"0b0918","25233a","36344d","4b4863","66627c","8a8499"};
    static string Accent(string name)=>name switch {
        "Aldren"=>"e8b45a","Sylvaran"=>"8fc06a","Varkun"=>"e8743f","Nerath"=>"57b9c4","Azhar"=>"d7a2e8","Ylvara"=>"a9dcf5",_=>"c9d2ff"};
    // Each warden keeps its own crest, standing or broken.
    static void Horns(Canvas c,string name,int x,int y,bool lying)
    {
        for(int d=-1;d<=1;d+=2)foreach(var (grow,tone) in new[]{(2,"0b0918"),(0,"7f7467")}){
            void Horn(int a,int b,int u,int v)
            {
                if(lying)Limb(c,x+b,y+d*a*2/3,x+v,y+d*u*2/3,2+grow,tone);
                else Limb(c,x+d*a,y-b,x+d*u,y-v,2+grow,tone);
            }
            switch(name){
                case "Aldren":Horn(6,7,13,15);Horn(13,15,12,24);Horn(12,16,19,21);break;
                case "Sylvaran":Horn(5,8,9,16);Horn(1,10,3,20);break;
                case "Varkun":Horn(8,5,15,9);Horn(15,9,16,19);break;
                case "Nerath":Horn(7,7,13,13);Horn(13,13,8,21);break;
                case "Azhar":Horn(9,4,12,13);Horn(12,13,6,21);Horn(6,21,0,23);break;
                case "Ylvara":Horn(8,7,11,19);Horn(3,10,4,24);break;
                default:Horn(7,9,8,16);Horn(1,10,0,17);break;
            }
        }
    }
    static void Warden(Canvas c,string name,int x,int y,bool fallen)
    {
        c.CastBlock(x-20,y+4,40,12,20,.5f);
        void Fill(int a,int b,int w,int h,string hex)=>c.FillRect(new(x+a,y+b,w,h),Canvas.Ink(hex));
        Fill(-21,-11,42,17,Stone[0]);Fill(-20,-10,40,8,Stone[4]);Fill(-20,-10,40,1,Stone[5]);
        void Front()
        {
            Fill(-21,-3,42,9,Stone[0]);Fill(-20,-3,40,8,Stone[2]);Fill(-20,-3,40,1,Stone[4]);Fill(-20,3,40,2,Stone[1]);
            Fill(-4,-1,9,4,Stone[0]);Fill(-3,0,7,2,fallen?Stone[3]:Accent(name));
        }
        Front();
        if(fallen){
            // Only the hem still stands. The body lies across the foot of the plinth.
            Carve(c,x-1,y-13,x-1,y-9,10,11,Stone);
            for(int i=0;i<20;i++)Fill(i-11,-24,1,5+i*7%6,Stone[i*7%6>3?3:4]);
            c.Contact(x+2,y+10,30,6,.5f);
            Carve(c,x-21,y+5,x+6,y+3,8,7,Stone);
            Carve(c,x+2,y-1,x+13,y+8,3,2,Stone);
            Limb(c,x-18,y+3,x-3,y+2,1,Stone[2]);Limb(c,x-16,y+8,x-4,y+7,1,Stone[1]);
            Horns(c,name,x+22,y+5,true);
            Carve(c,x+22,y+4,x+24,y+6,7,7,Stone);
            Fill(20,5,9,2,Stone[0]);
            foreach(var (a,b,r) in new[]{(-31,9,2),(14,13,2),(33,12,1),(-12,15,1)})Carve(c,x+a,y+b,x+a,y+b,r,r,Stone);
            return;
        }
        Carve(c,x,y-39,x,y-11,9,13,Stone);
        Front();
        foreach(int fold in new[]{-7,-2,4,8})Limb(c,x+fold*2/3,y-33,x+fold,y-5,1,fold<0?Stone[2]:Stone[1]);
        foreach(int d in new[]{-1,1})Carve(c,x+d*9,y-41,x+d*10,y-34,5,4,Stone);
        Limb(c,x,y-36,x,y-7,5,Stone[0]);Limb(c,x,y-36,x,y-8,3,Stone[4]);Limb(c,x-1,y-36,x-1,y-8,1,Stone[5]);
        Fill(-7,-37,15,4,Stone[0]);Fill(-6,-36,13,2,Stone[4]);
        Horns(c,name,x,y-50,false);
        Carve(c,x,y-54,x,y-50,9,8,Stone);
        Fill(-6,-54,12,7,Stone[0]);Fill(-5,-53,3,1,Accent(name));Fill(2,-53,3,1,Accent(name));
    }

    Canvas dreamHall;
    int dreamFallen,dreamMiddle;
    string[] dreamWon;
    // One dark round chamber serves the four dreams. Ratio flattens its paving.
    void DreamHall(int fallen,int middle,float ratio,Func<int,V> place)
    {
        // The ratio and the places follow from the middle.
        var won=visit.Progress.Victories;
        if(dreamHall!=null && dreamFallen==fallen && dreamMiddle==middle && won.AsSpan().SequenceEqual(dreamWon)){frame.Blit(dreamHall);return;}
        (dreamFallen,dreamMiddle,dreamWon)=(fallen,middle,won.ToArray());
        var names=won.Concat(Wardens.Except(won)).ToArray();
        dreamHall=new Canvas();
        Array.Clear(dreamPulses);
        uint[][] slabs=new[]{
            new[]{"100e20","2b2943","36334f","403c5a"},new[]{"0e0c1c","232139","2b2944","34304d"},
            new[]{"0b0a18","1a182c","201e35","27243e"},new[]{"090815","121123","161529","1b192f"}}.Select(row=>row.Select(Canvas.Bits).ToArray()).ToArray();
        var paving=dreamHall.Pixels;
        System.Threading.Tasks.Parallel.For(View.Top,View.Bottom,y=>{
            for(int x=View.Left;x<View.Right;x++){
                float dx=x-240,dy=(y-middle)/ratio,r=MathF.Sqrt(dx*dx+dy*dy);
                int ring=(int)(r/21),count=5+ring*4;
                float turn=(MathF.Atan2(dy,dx)/MathF.Tau+1+ring*.137f)%1*count;
                int slab=(int)turn,seed=slab*37+ring*61;
                var tone=slabs[Math.Clamp((ring*2+seed%3)/5,0,3)];
                float inner=r-ring*21,side=(turn-slab)*MathF.Tau*(r+1)/count;
                paving[(y-View.Top)*View.Width+x-View.Left]=inner<1.4f/Math.Max(ratio,.6f) || side<1.3f?tone[0]:inner<3 && dy>0 || inner>19 && dy<0?tone[3]:tone[1+seed%2];
            }
        });
        // Chips and worn corners, in small horizontal clusters.
        for(int i=0;i<150;i++){
            int x=View.Left+i*211%View.Width,y=View.Top+i*97%View.Height;
            dreamHall.FillRect(new(x,y,2+i%3,1),dreamHall.GetPixel(x,y).Darkened(.28f));
            dreamHall.FillRect(new(x,y+1,1+i%3,1),dreamHall.GetPixel(x,y+1).Lightened(.09f));
        }
        for(int i=0;i<7;i++){
            var p=place(i);
            if(i>=fallen)dreamHall.Glow((int)p.X,(int)p.Y,58,(int)(58*ratio),Canvas.Ink(Accent(names[i])),.75f);
        }
        foreach(int i in Enumerable.Range(0,7).OrderBy(i=>place(i).Y))
            Warden(dreamHall,names[i],(int)place(i).X,(int)place(i).Y,i<fallen);
        frame.Blit(dreamHall);
    }

    // What the open door shows: the mill at dusk from the gardens, and the gardens in the storm from the mill.
    readonly Canvas[] beyond=new Canvas[2];
    Canvas Beyond(bool home)
    {
        const int wide=DoorRight-DoorLeft,high=DoorFoot-10-DoorTop;
        ref var made=ref beyond[home?1:0];
        if(made!=null)return made;
        var g=made=new Canvas(wide,high,0,0);
        string[] sky=(home?"5a2f3a 8a4638 bd6a3a e39a4c f7c76e ffe6a4":"0f1322 151b2e 1c253b 263149 334059 42516a").Split(' ');
        for(int y=0;y<high;y++)for(int x=0;x<wide;x++){
            float t=y/(float)high*5.2f+((x+y*2)%4)*.18f;
            g.FillRect(new(x,y,1,1),Canvas.Ink(sky[Math.Clamp((int)t,0,5)]));
        }
        void Fill(int x,int y,int w,int h,string ink)=>g.FillRect(new Rect2I(x,y,w,h),Canvas.Ink(ink));
        if(home){
            // The mill on its hill, with a light in the window, and wheat in front.
            for(int i=0;i<16;i++)Fill(58-i,34+i,i*2+1,1,"3a1f28");
            Fill(46,50,25,30,"4a2830");Fill(46,50,2,30,"7a4238");Fill(55,58,7,8,"2a161e");Fill(56,59,5,6,"ffe9a0");
            for(int i=0;i<48;i++){
                float a=i*MathF.Tau/48;
                Fill(42+(int)(11*MathF.Cos(a)),66+(int)(11*MathF.Sin(a)),2,2,"2f1a22");
                if(i%8==0)for(int j=0;j<11;j++)Fill(42+(int)(j*MathF.Cos(a)),66+(int)(j*MathF.Sin(a)),1,1,"2f1a22");
            }
            for(int i=0;i<wide;i++){
                int tall=14+(i*7)%9;
                Fill(i,high-tall,1,tall,i%3==0?"8a4f2a":i%3==1?"c98238":"e8ab52");
                if(i%4==1)Fill(i-1,high-tall-3,2,4,"f8d27c");
            }
        }else{
            // Cut hedges and one far window.
            foreach(var (x,r,tall) in new[]{(12,17,30),(104,16,34),(46,12,20),(78,11,18)}){
                for(int j=0;j<tall;j++){
                    float round=j<r?MathF.Sqrt(1-(1-j/(float)r)*(1-j/(float)r)):1;
                    int half=(int)(r*round);
                    Fill(x-half,high-tall+j,half*2,1,"0f1a22");Fill(x-half,high-tall+j,Math.Max(1,half/2),1,"1d3038");
                }
                for(int j=0;j<14;j++)Fill(x-r+3+j*7%(r*2-6),high-tall+6+j*5%(tall-8),2,1,"2c4648");
            }
            Fill(84,38,3,5,"d9b765");
            for(int i=0;i<wide;i+=3)Fill(i,high-6+(i%2),3,6,"181f2c");
        }
        return made;
    }
    /// <summary>Aldren's door stands wide open, and his long hands hold it so. Nobody sees the rest of him.</summary>
    /// <param name="y">The line where the frame meets the floor.</param>
    /// <param name="home">True where the way leads to the mill.</param>
    void LongDoor(int x,int y,bool home)
    {
        BuildDoorway();
        int dx=x-240,dy=y-DoorFoot;
        const int wide=DoorRight-DoorLeft,high=DoorFoot-10-DoorTop,leaf=22;
        string light=home?"ffc978":"8fa4e0";
        // The upper arms come from behind the frame. With their elbows out they look like a crown of antlers.
        (float Ex,float Ey,float Fx,float Fy,float Hx,float Hy)[] bend={(46,-66,80,-48,70,-20),(84,-32,104,-2,71,14),(92,14,96,46,70,46)};
        float breath=MathF.Sin(clock*1.3f)*1.4f;
        for(int pair=2;pair>=0;pair--)for(int d=-1;d<=1;d+=2){
            var b=bend[pair];float sway=breath+MathF.Sin(clock*.9f+pair*2+d);
            AldrenLimb(0,pair*2+(d>0?1:0),2,new(x+d*(18+pair*8),dy-24+pair*8,5.8f),new(x+d*b.Ex,dy+b.Ey+sway,5.2f),new(x+d*b.Fx,dy+b.Fy+sway,4.4f));
        }
        frame.BlendRect(doorway,new Rect2I(0,0,180,130),new(150+dx,-40+dy));
        frame.BlitRect(Beyond(home),new Rect2I(0,0,wide,high),new(DoorLeft+dx,DoorTop+dy));
        if(!home)for(int i=0;i<16;i++){
            int rx=(i*37+(int)(clock*30))%wide,ry=(i*53+(int)(clock*230))%(high-9);
            for(int j=0;j<8;j++)frame.Tint(DoorLeft+dx+Math.Max(0,rx-j/3),DoorTop+dy+ry+j,Canvas.Ink("a9bbdc"),.35f);
        }
        // Each leaf swings away from the traveller, so its far edge is lower at the top and higher at the foot.
        for(int d=-1;d<=1;d+=2)for(int i=0;i<leaf;i++){
            int px=d<0?DoorLeft+dx+i:DoorRight+dx-1-i,up=DoorTop+dy+i/2,down=DoorFoot-10+dy-i*2/3;
            string ink=i==leaf-1?light:i%6==5?"15131f":(i/6)%2==0?"332e3d":"2a2634";
            Box(px,up,1,down-up,ink);
            foreach(int band in new[]{-24,14,48}){int by=band+dy+(band<14?i/4:band>14?-i/3:0);Box(px,by,1,4,"3d4456");Box(px,by,1,1,"68738a");}
        }
        frame.Glow(x,dy+20,64,62,Canvas.Ink(light),home?.4f:.24f);
        frame.Glow(x,y+16,74,24,Canvas.Ink(light),home?.42f:.24f);
        for(int pair=2;pair>=0;pair--)for(int d=-1;d<=1;d+=2){
            var b=bend[pair];float sway=breath+MathF.Sin(clock*.9f+pair*2+d);
            AldrenLimb(0,pair*2+(d>0?1:0),0,new(x+d*b.Fx,dy+b.Fy+sway,4.4f),new(x+d*((b.Fx+b.Hx)/2+3),dy+(b.Fy+b.Hy)/2+sway*.5f,3.9f),new(x+d*(b.Hx+4),dy+b.Hy,3.2f));
            AldrenFingers(new(pair*2+(d>0?1:0),default,0,Grip.Hold),new(x+d*b.Hx,dy+b.Hy),new(-d,.1f),0);
        }
    }

    // A pinned sheet of paper and the shade around it.
    static readonly Rect2I SheetPart=new(112-46,Head(20)-46,256+92,170+92);
    Canvas pinned;
    void Drawing()
    {
        // Pip's crayon drawing, pinned over the room.
        if(pinned!=null){frame.BlendRect(pinned,SheetPart,SheetPart.Position);return;}
        pinned=Sheet(new(112,Head(20),256,170));
        void Stroke(int x,int y,int u,int v,int size,string hex)=>Limb(pinned,x,y,u,v,size,hex);
        void Box(int x,int y,int w,int h,string hex)=>pinned.FillRect(x,y,w,h,Canvas.Bits(hex));
        int o=Head(20)-10;
        for(int j=0;j<7;j++)Stroke(132,146+o+j*2,348,143+o+j*2,1,j%2==0?"5f9fae":"4f82a0");
        Stroke(150,131+o,149,73+o,2,"9c5330");Stroke(149,73+o,179,44+o,2,"8f4328");
        Stroke(179,44+o,211,72+o,3,"8f4328");Stroke(210,72+o,211,135+o,2,"8f4328");
        for(int j=0;j<12;j++){
            int x=207+(int)(24*Math.Cos(j*.524)),y=115+o+(int)(24*Math.Sin(j*.524));
            Stroke(207,115+o,x,y,1,"6a3c2c");Box(x-4,y-4,9,8,"8b5638");
        }
        // A door, with all the hands that Pip could count.
        const string chalk="fffaf0",shade="8d6a4c";
        Stroke(252,134+o,252,104+o,3,"6a3c2c");Stroke(270,134+o,270,104+o,3,"6a3c2c");Stroke(252,104+o,270,104+o,3,"6a3c2c");
        Box(255,107+o,13,28,"ffd97a");
        for(int k=0;k<2;k++)for(int d=-1;d<=1;d+=2)for(int i=0;i<3;i++){
            string tone=k==0?shade:chalk;int g=k==0?2:0,m=261+d*6,ex=261+d*(14+i*3),ey=92+o+i*11,hx=261+d*10,hy=108+o+i*9;
            Stroke(m,102+o,ex,ey,2+g,tone);Stroke(ex,ey,hx,hy,2+g,tone);
            for(int f=-1;f<=1;f++)Stroke(hx,hy,hx-d*4,hy+f*3,1+g/2,tone);
        }
        for(int j=0;j<3;j++){
            int x=296+j*19,y=o+8;
            for(int k=-7;k<=7;k++){int w=(int)Math.Sqrt(56-k*k);Box(x-w,102+y+k,2*w+1,1,"b9683c");}Box(x-3,101+y,2,2,"4a2d32");Box(x+2,101+y,2,2,"4a2d32");
            Stroke(x,109+y,x,124+y,4,j==1?"a53c36":"555b98");
            Stroke(x-8,111+y,x+8,115+y,2,"70402b");
            for(int d=-1;d<=1;d+=2)Stroke(x,124+y,x+d*5,133+y,2,"75422e");
        }
        Stroke(313,119+o,285,60+o,5,"6f8f9c");Stroke(297,116+o,319,103+o,3,"8f5920");
        PrintOn(pinned,"PIP",318,47+o,"dark");
        frame.Blend(pinned);
    }

    readonly Canvas[] dreamPulses=new Canvas[7];
    void DrawWalk()
    {
        bool whole=visit.Scene!=Visit.Beat.Seven;
        DreamHall(whole?6:7,137,.82f,i=>new(Visit.Effigy(i).X,Visit.Effigy(i).Y));
        // The light in the middle has seven sizes. Each one is kept with the floor under it.
        int pulse=(int)(MathF.Sin(visit.Time*2)*3);
        ref var lit=ref dreamPulses[pulse+3];
        if(lit==null){
            lit=new Canvas(211,169,105-240,84-137);
            lit.BlitRect(dreamHall,lit.Bounds,lit.Bounds.Position);
            lit.Glow(240,137,96+pulse*3,78+pulse*2,Canvas.Ink("8f8cd6"),.5f);
        }
        frame.Blit(lit);
        int hx=(int)visit.DreamFeet.X,hy=(int)visit.DreamFeet.Y;
        frame.Glow(hx,hy,44,30,Canvas.Ink("ffd9a0"),.55f);
        // Pale motes rise around the dreamer.
        uint mote=Canvas.Bits("c9d2ff");
        for(int i=0;i<22;i++){
            float rise=(visit.Time*9+i*47)%200;
            int x=70+i*83%340+(int)(4*MathF.Sin(visit.Time+i)),y=250-(int)rise;
            frame.Tint(x,y,mote,Canvas.Weight(.75f*(1-rise/200)));
            if(i%3==0)frame.Tint(x,y-1,mote,Canvas.Weight(.4f*(1-rise/200)));
        }
        DrawEquipped(hx,hy);
        for(int i=0;i<7;i++){
            var point=Visit.Effigy(i);
            if(V.Distance(point,visit.DreamFeet)>35)continue;
            Prompt("Inspect",Foot(251));
            break;
        }
        if(visit.DreamWords!="")Prompt(visit.DreamWords,Foot(229),false);
    }
}
