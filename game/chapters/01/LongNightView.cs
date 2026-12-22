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
        if(away && p.Area=="gardens" && p.SevenDream)WhiteStag(320-cx,210-cy);
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==5 && p.SevenDream)WhiteStag(240,130);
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
    string dreamKey="";
    // One dark round chamber serves the four dreams. Ratio flattens its paving.
    void DreamHall(int fallen,int middle,float ratio,Func<int,V> place)
    {
        var names=visit.Progress.Victories.Concat(Wardens.Except(visit.Progress.Victories)).ToArray();
        string key=$"{fallen} {middle} "+string.Join(",",names);
        if(dreamKey==key){frame.Blit(dreamHall);return;}
        dreamKey=key;
        dreamHall=new Canvas();
        string[][] slabs={
            new[]{"100e20","2b2943","36334f","403c5a"},new[]{"0e0c1c","232139","2b2944","34304d"},
            new[]{"0b0a18","1a182c","201e35","27243e"},new[]{"090815","121123","161529","1b192f"}};
        for(int y=View.Top;y<View.Bottom;y++)for(int x=View.Left;x<View.Right;x++){
            float dx=x-240,dy=(y-middle)/ratio,r=MathF.Sqrt(dx*dx+dy*dy);
            int ring=(int)(r/21),count=5+ring*4;
            float turn=(MathF.Atan2(dy,dx)/MathF.Tau+1+ring*.137f)%1*count;
            int slab=(int)turn,seed=slab*37+ring*61;
            var tone=slabs[Math.Clamp((ring*2+seed%3)/5,0,3)];
            float inner=r-ring*21,side=(turn-slab)*MathF.Tau*(r+1)/count;
            string hex=inner<1.4f/Math.Max(ratio,.6f) || side<1.3f?tone[0]:inner<3 && dy>0 || inner>19 && dy<0?tone[3]:tone[1+seed%2];
            dreamHall.SetPixel(x,y,Canvas.Ink(hex));
        }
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

    Canvas stag;
    static readonly string[] Pale={"5b6472","a9b5b4","ccd6cb","e8eedd","fbfbee","ffffff"};
    void WhiteStag(int x,int y)
    {
        if(stag==null){
            stag=new Canvas(76,80,34,70);
            void Leg(int a,int b,int u,int v,bool far)=>Carve(stag,a,b,u,v,2,1,far?new[]{"5b6472","7f8d92","96a3a4","a9b5b4"}:Pale);
            Leg(-9,-20,-12,-2,true);Leg(12,-20,14,-2,true);
            foreach(var (grow,tone) in new[]{(2,"6d5236"),(0,"ffe7a0")})for(int d=-1;d<=1;d+=2){
                int far=d<0?-1:1;
                Limb(stag,20,-42,20+d*9,-51,2+grow,tone);Limb(stag,20+d*9,-51,20+d*8+far,-62,1+grow,tone);
                Limb(stag,20+d*6,-48,20+d*14,-57,1+grow,tone);Limb(stag,20+d*4,-47,20+d*2,-58,1+grow,tone);
            }
            Carve(stag,-17,-26,-21,-22,3,2,Pale);
            Carve(stag,-11,-22,11,-23,8,9,Pale);
            Carve(stag,11,-25,18,-38,6,4,Pale);
            Leg(-13,-18,-14,-9,false);Leg(-14,-9,-13,-1,false);Leg(8,-17,8,-9,false);Leg(8,-9,9,-1,false);
            Carve(stag,19,-39,27,-35,5,3,Pale);
            Carve(stag,14,-42,10,-44,2,1,Pale);
            stag.FillRect(new(21,-40,2,2),Canvas.Ink("51371f"));stag.FillRect(new(29,-36,2,2),Canvas.Ink("6b5560"));
        }
        frame.Glow(x,y-20,54,40,Canvas.Ink("fff0c0"),.4f);
        frame.Contact(x,y,20,5,.45f);
        frame.BlendRect(stag,new(-34,-70,76,80),new(x-34,y-70));
    }

    Canvas pinned;
    void Drawing()
    {
        // Pip's crayon drawing, pinned over the room.
        if(pinned!=null){frame.Blend(pinned);return;}
        pinned=Sheet(new(112,Head(20),256,170));
        void Stroke(int x,int y,int u,int v,int size,string hex)=>Limb(pinned,x,y,u,v,size,hex);
        void Box(int x,int y,int w,int h,string hex)=>pinned.FillRect(new(x,y,w,h),Canvas.Ink(hex));
        int o=Head(20)-10;
        for(int j=0;j<7;j++)Stroke(132,146+o+j*2,348,143+o+j*2,1,j%2==0?"5f9fae":"4f82a0");
        Stroke(150,131+o,149,73+o,2,"9c5330");Stroke(149,73+o,179,44+o,2,"8f4328");
        Stroke(179,44+o,211,72+o,3,"8f4328");Stroke(210,72+o,211,135+o,2,"8f4328");
        for(int j=0;j<12;j++){
            int x=207+(int)(24*Math.Cos(j*.524)),y=115+o+(int)(24*Math.Sin(j*.524));
            Stroke(207,115+o,x,y,1,"6a3c2c");Box(x-4,y-4,9,8,"8b5638");
        }
        // The white stag, in the same hand.
        const string chalk="fffaf0",gold="b9762c";
        for(int k=0;k<2;k++){
            string tone=k==0?"8d6a4c":chalk;int g=k==0?4:0;
            Stroke(243,120+o,262,119+o,9+g,tone);Stroke(262,117+o,268,105+o,5+g,tone);Stroke(267,104+o,274,105+o,4+g,tone);
            foreach(int leg in new[]{242,248,259,264})Stroke(leg,122+o,leg,136+o,2+g/2,tone);
        }
        Stroke(268,101+o,261,90+o,2,gold);Stroke(268,101+o,277,90+o,2,gold);Stroke(264,95+o,258,95+o,1,gold);Stroke(273,95+o,281,96+o,1,gold);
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

    void DrawWalk()
    {
        bool whole=visit.Scene!=Visit.Beat.Seven;
        DreamHall(whole?6:7,137,.82f,i=>new(Visit.Effigy(i).X,Visit.Effigy(i).Y));
        int pulse=(int)(MathF.Sin(visit.Time*2)*3);
        frame.Glow(240,137,96+pulse*3,78+pulse*2,Canvas.Ink("8f8cd6"),.5f);
        int hx=(int)visit.DreamFeet.X,hy=(int)visit.DreamFeet.Y;
        frame.Glow(hx,hy,44,30,Canvas.Ink("ffd9a0"),.55f);
        // Pale motes rise around the dreamer.
        for(int i=0;i<22;i++){
            float rise=(visit.Time*9+i*47)%200;
            int x=70+i*83%340+(int)(4*MathF.Sin(visit.Time+i)),y=250-(int)rise;
            frame.Tint(x,y,Canvas.Ink("c9d2ff"),.75f*(1-rise/200));
            if(i%3==0)frame.Tint(x,y-1,Canvas.Ink("c9d2ff"),.4f*(1-rise/200));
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
