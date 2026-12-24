using Godot;
using System;

// The famine: gold wheat with nothing in it, shut doors and an empty bowl on every step.
public partial class Room
{
    // One stalk taller than the traveller. It bends towards the mill, and no wind moves it.
    static void Stalk(Canvas g,int x,int y,int tall,float lean,int seed,float shade=0)
    {
        void Dot(int a,int b,string hex){g.SetPixel(a,b,Canvas.Ink(hex).Lerp(Canvas.Ink("2a2030"),shade));}
        int At(int k)=>x+(int)MathF.Round(lean*MathF.Pow(k/(float)tall,1.8f));
        for(int k=0;k<tall;k++)
            Dot(At(k),y-k,k<tall/4?"5b4128":k<tall/2?"80602f":seed%3==0?"b98d3f":"a67c36");
        if(seed%4==0)for(int k=0;k<9;k++)Dot(At(tall/2)-k/2-1,y-tall/2-k,"93713a");
        int head=10+seed%4;
        for(int k=0;k<head;k++){
            int a=At(tall-head+k+2)+(lean>0?1:-1)*k/5,b=y-tall-k/2+head/2-(k-head/2);
            int half=k==0 || k==head-1?0:1;
            for(int i=-half;i<=half;i++)Dot(a+i,b,i<0?"ffe697":i==0?k%2==0?"eebb50":"d79d3b":"9d6b2b");
            if(k%3==1){Dot(a+(lean>0?2:-2),b-1,"f3cd6c");}
        }
        int tip=At(tall)+(lean>0?2:-2);
        for(int k=0;k<4;k++)Dot(tip+(lean>0?k/2:-k/2),y-tall-head/2-k,"f8dc8c");
    }
    void Bowl(Canvas g,int x,int y)
    {
        g.Contact(x+1,y+1,6,2,.45f);
        Dab(g,x-5,y-4,11,1,"2b1b20");Dab(g,x-5,y-3,11,2,"a9774a");Dab(g,x-4,y-1,9,1,"7a4f33");Dab(g,x-3,y,7,1,"4c2f25");
        Dab(g,x-4,y-4,9,1,"2a1c20");Dab(g,x-5,y-3,4,1,"d8a870");
    }
    const int HouseTop=342,HouseFoot=507,HouseLeft=131,HouseWide=158;
    // The general store without its sign and lamp, for people who sell nothing.
    static bool LitGlass(Color c)=>c.R>.72f && c.G>.58f && c.B<.72f && c.R>c.B+.18f;
    void Cottage(Canvas g,int x,int foot,bool blue)
    {
        var plate=new Canvas(art["meadow"]);
        g.CastBlock(x,foot,HouseWide,58,42,.4f);
        for(int j=HouseTop;j<HouseFoot;j++)for(int i=-4;i<HouseWide+4;i++){
            int eave=421;
            if((i<0 || i>=HouseWide) && j>=eave)continue;
            int u=HouseLeft+Math.Clamp(i,0,HouseWide-1),y=foot-HouseFoot+j;
            if(j>=eave && u>=226)u=420-u;
            var c=plate.GetPixel(u,j);
            bool door=u is >=197 and <=224 && j is >=469 and <=499;
            if(LitGlass(c))c=j>eave && u<180 && !blue?Canvas.Ink("7a6048"):Canvas.Ink("343a52");
            else if(door && blue && c.R>c.B*1.12f)c=new Color(c.B*.75f,c.G*1.15f,Math.Min(1,c.R*1.55f));
            else if(!blue && j<eave){float grey=(c.R+c.G+c.B)/3;c=c.Lerp(new Color(grey*.92f,grey,grey*1.12f),.75f);}
            g.SetPixel(x+i,y,c);
        }
        for(int i=x-4;i<x+HouseWide+4;i++){
            Dab(g,i,foot-HouseFoot+HouseTop-1,1,1,"2a2438");
            if(i>=x && i<x+HouseWide)for(int j=0;j<5;j++)g.Tint(i,foot-HouseFoot+421+j,Canvas.Ink("14152c"),.5f-j*.09f);
        }
        Footing(g,x,foot,HouseWide,x+79);
        Bowl(g,x+79+16,foot+3);
    }
    Canvas road,roadFront;
    const int Woods=430,Village1=1104;
    void PaintRoad()
    {
        PlantArt();
        const int w=Visit.RoadWidth;
        var g=road=new Canvas(w,360);
        roadFront=new Canvas(w,360);
        string[] green={"4d7638","597f3b","66903e","7d9f45"},floor={"22382c","2a4431","335238","3d5f3c"},earth={"8f7250","a28259","b19264","c1a275"};
        for(int y=0;y<360;y+=2)for(int x=-(Hash(y,2)&3);x<w;x+=4){
            float n=Noise(x,y*2,41)*.75f+Noise(x,y*3,10)*.25f+(Hash(x>>2,y)&7)*.016f-.05f;
            int tone=Math.Clamp((int)(n*5.4f)-1,0,3);
            Dab(g,x,y,4,2,(x+(n-.5f)*160<Woods?floor:green)[tone]);
        }
        for(int x=0;x<w;x++){
            int top=199+(int)(Noise(x,1,17)*8-Noise(x,2,5)*3),bottom=269+(int)(Noise(x,3,19)*8);
            for(int y=top;y<bottom;y++){
                int side=Math.Min(y-top,bottom-y);
                float n=Noise(x,y*2,27)*.7f+(Hash(x/3,y>>1)&7)*.05f;
                int tone=side<4?0:Math.Clamp((int)(n*4.6f)-(y is >219 and <227 or >245 and <253?1:0),0,3);
                Dab(g,x,y,1,1,side<2?"7a6440":earth[tone]);
            }
        }
        for(int i=0;i<520;i++){
            int x=Hash(i,71)%w,y=i%2==0?188+Hash(i,72)%14:268+Hash(i,72)%60;
            if(x<Woods)Tuft(g,x,y,Hash(i,73),"6d8f49","466f3a","20372c");else Tuft(g,x,y,Hash(i,73));
            if(i%17==0)Rock(g,x+5,y+2,3+i%3,2);
        }
        Puddle(g,612,244,24,6);Puddle(g,930,226,18,5);Puddle(g,1310,240,25,6);Puddle(g,266,250,16,4);
        // The back field. Every row bends the same way: up the river.
        for(int y=52;y<=196;y+=6)for(int x=Woods+6+Hash(y,5)%9;x<w;x+=3+Hash(x,y)%2){
            if(x<Woods+60 && Hash(x,y+3)%60>x-Woods)continue;
            if(y>184 && (x is >722 and <756 || x>Village1-24))continue;
            if(y>150 && x>Village1-10)continue;
            int s=Hash(x*3,y);
            Stalk(g,x,y+s%4,54+s%13,17+s%8,s,Math.Clamp((150-y)/420f,0,.25f));
        }
        for(int x=Woods+30;x<Village1-20;x+=2)if(x is <720 or >758)for(int j=0;j<5;j++)g.Tint(x+j%2,197+j,Canvas.Ink("2a1c20"),.45f-j*.08f);
        for(int y=334;y<424;y+=7)for(int x=Woods+40+Hash(y,6)%7;x<Village1-34;x+=3+Hash(x,y)%2){
            int s=Hash(x*3,y);
            Stalk(roadFront,x,y+s%4,50+s%13,17+s%8,s,.1f);
        }
        // Forest on both sides of the road.
        void Plant(Canvas target,int x,int y,float shade)
        {
            string key=Hash(x,y)%3==0?"elm":"tree";
            if(target==g)g.Cast(art[key],new(0,0,64,63),new(x-32,y-63),63,.38f,.5f);
            using var crown=(Image)art[key].Duplicate();
            var dark=new Canvas(crown);
            dark.Grade(1-shade,1-shade*.86f,1-shade*.7f);
            target.BlendRect(dark,new(0,0,64,80),new(x-32,y-75));
        }
        for(int y=34;y<=194;y+=20)for(int x=-10+Hash(y,9)%30;x<Woods+40;x+=31+Hash(x,y)%12){
            if(x>Woods-30 && Hash(y,x)%3!=0 || y>186 && Hash(x,7)%3==0)continue;
            Plant(g,x,y+Hash(x,y)%8,.62f-.25f*Math.Clamp(x/(float)Woods,0,1));
        }
        for(int y=348;y<430;y+=22)for(int x=Hash(y,9)%30;x<Woods+34;x+=33+Hash(x,y)%14)
            Plant(roadFront,x,y+Hash(x,y)%8,.6f-.22f*Math.Clamp(x/(float)Woods,0,1));
        Cottage(g,(int)Visit.NextDoor.X-79,203,false);
        Cottage(g,(int)Visit.BlueDoor.X-79,203,true);
        Washing(g);
        // The board at the edge of the village.
        int sx=1074,sy=196,wide=Width("WILLOWBROOK")+14;
        g.Contact(sx+3,sy+1,9,3,.45f);
        Dab(g,sx-3,sy-46,7,48,"2b1b20");Dab(g,sx-2,sy-45,5,46,"7a4c34");Dab(g,sx-2,sy-45,1,46,"b07a4a");
        Dab(g,sx-wide/2,sy-41,wide,17,"2b1b20");Dab(g,sx-wide/2+1,sy-40,wide-2,15,"96694a");Dab(g,sx-wide/2+1,sy-40,wide-2,1,"d9a268");Dab(g,sx-wide/2+1,sy-27,wide-2,2,"6b4430");
        PrintOn(g,"WILLOWBROOK",sx-wide/2+7,sy-37,"dark");
        for(int i=0;i<9;i++)Tuft(g,sx-22+i*5,sy+2+i%3,Hash(i,3));
    }
    const int LineFrom=1290,LineTo=1358;
    static int LineAt(int x){float t=(x-LineFrom)/(float)(LineTo-LineFrom);return 130+(int)(9*4*t*(1-t));}
    static void Washing(Canvas g)
    {
        for(int x=LineFrom-2;x<=LineTo+4;x++)Dab(g,x,LineAt(x),1,1,"d8cbb0");
        void Cloth(int x,int wide,int tall,string light,string mid,string dark,bool sleeves)
        {
            int y=LineAt(x+wide/2)+1;
            if(sleeves){Dab(g,x-4,y+1,wide+8,8,dark);Dab(g,x-3,y+1,wide+6,6,mid);}
            Dab(g,x-1,y,wide+2,tall+1,dark);Dab(g,x,y,wide,tall,mid);Dab(g,x,y,3,tall,light);
            for(int k=3;k<tall;k+=5)Dab(g,x+wide-4,y+k,1,4,dark);
            foreach(int p in new[]{x+1,x+wide-2})Dab(g,p,y-2,1,4,"5b3b22");
        }
        Cloth(1294,13,25,"c9c4b4","a29d93","6a6670",true);
        // A small shirt between two large ones.
        Cloth(1318,8,14,"b4584f","8e3c3c","552634",true);
        Cloth(1334,15,28,"8596a4","627385","3c4658",false);
    }
    void DrawRoad()
    {
        if(road==null)PaintRoad();
        frame.BlitRect(road,new(cx+View.Left,cy+View.Top,View.Width,View.Height),Canvas.Window.Position);
        // Water runs off the washing. Nobody takes it in.
        for(int i=0;i<9;i++){
            float t=(clock*.9f+i*.31f)%1;
            int x=1295+i*6+(i>2?3:0);
            if(t<.7f)Box(x-cx,LineAt(x)+27+(int)(t*t*78)-cy,1,2,"b7d7dc");
        }
        Doorway();
        bool behind=visit.Starving && visit.Feet.Y<Visit.FieldEdge.Y;
        if(behind)Hero();
        if(visit.Starving)RubbingFarmer((int)Visit.FieldEdge.X,(int)Visit.FieldEdge.Y);
        if(!behind)Hero();
        frame.BlendRect(roadFront,new(cx+View.Left,cy+View.Top,View.Width,View.Height),Canvas.Window.Position);
        Evening();Corners();
        if(visit.Feet.X<Woods+90)frame.Vignette(.5f*Math.Clamp((Woods+90-visit.Feet.X)/220f,0,1));
        Sprinkle(false);
        if(visit.Gloom>0){
            // Louder rain, and then nothing to see but rain.
            for(int i=0;i<(int)(420*visit.Gloom);i++){
                int x=View.Left+Hash(i,57)%View.Width,y=View.Top-7+Mathf.PosMod(Hash(i,58)+(int)(clock*(230+i%5*31)),View.Height+8);
                for(int j=0;j<7;j++)frame.Tint(x,y+j,Canvas.Ink("9fb6c8"),.1f+j*.03f);
            }
            frame.Wash(Canvas.Ink("04060c"),.9f*visit.Gloom);
        }
    }
    // Somebody watches through the gap. The gap closes when the traveller comes near.
    void Doorway()
    {
        if(!visit.Starving)return;
        int gap=(int)MathF.Round(11*(1-visit.NextDoorShut));
        if(gap<=0)return;
        int x=(int)Visit.NextDoor.X-13-cx,y=166-cy;
        Box(x+26-gap,y,gap,28,"0b0911");
        Box(x+26-gap-1,y,1,28,"b17a4a");
        if(gap>7){Box(x+21,y+10,3,5,"6d5148");Box(x+22,y+11,1,1,"e9dcc0");Box(x+21,y+15,3,9,"2f2a3a");}
    }
    void RubbingFarmer(int x,int y)
    {
        if(visit.Target=="Farmer")Outline("15",x-24,y-47,new(0,0,48,54));
        Actor("15",x,y,0,0);
        int a=x-24-cx,b=y-47-cy;
        // Empty hands instead of the parcel that this sprite carries in better times.
        Box(a+19,b+18,12,9,"33406b");Box(a+20,b+18,3,9,"46578a");Box(a+24,b+18,1,9,"263055");
        bool telling=visit.Scene==Visit.Beat.Husk;
        float t=telling?visit.Time/1.9f:clock*.19f%1;
        bool open=t>.55f;
        int rub=open?0:(int)(MathF.Sin(clock*11)*1.6f),spread=open?4:0;
        Box(a+18-spread,b+21,3,4,"c4793f");Box(a+20-spread,b+22+rub/2,3,3,"f0b070");
        Box(a+29+spread,b+21,3,4,"a86232");Box(a+27+spread,b+22-rub/2,3,3,"e09a5c");
        if(!open){
            Box(a+24,b+16+rub/2,2,8,"e6b64c");Box(a+24,b+16+rub/2,1,7,"ffe697");Box(a+25,b+13+rub/2,1,3,"f8dc8c");
        }
        // Chaff. No grain falls with it.
        if(t>.3f)for(int i=0;i<9;i++){
            float fall=(t-.3f)*2.1f-i*.09f;
            if(fall is <=0 or >=1)continue;
            Box(a+21+i*13%9+(int)(3*MathF.Sin(fall*7+i)),b+25+(int)(fall*22),i%2==0?2:1,1,i%3==0?"ffe697":"cfa050");
        }
    }
    void HungryBridge()
    {
        void Child(){
            if(!visit.PipWaits || visit.Fetching && visit.Scene==Visit.Beat.Indoors && visit.Time>.3f+Visit.IndoorSeconds)return;
            var feet=visit.PipFeet;
            bool led=visit.Scene==Visit.Beat.Indoors && visit.Time>.3f;
            bool near=System.Numerics.Vector2.Distance(visit.Feet,Visit.PipSeat)<80;
            int x=(int)Math.Round(feet.X),y=(int)Math.Round(feet.Y);
            // Pip is led backwards and keeps looking at the traveller.
            int look=led || visit.Fetching?visit.Feet.X<feet.X?3:9:near?visit.Feet.X<feet.X?3:9:0;
            if(led)Actor("08",x,y,look+1+(int)(clock*4)%2,(int)(clock*14)%12);
            else Person("Pip","08",x,y,look);
        }
        void Keeper(){
            if(!visit.Fetching)return;
            var feet=visit.BramFeet;
            bool walking=visit.Scene==Visit.Beat.Fetch || visit.Scene==Visit.Beat.Indoors && visit.Time<Visit.IndoorSeconds;
            if(visit.Scene==Visit.Beat.Indoors && visit.Time>=Visit.IndoorSeconds)return;
            int row=visit.Scene==Visit.Beat.Indoors?6:visit.Scene==Visit.Beat.Fetch?0:3;
            Actor("02",(int)Math.Round(feet.X),(int)Math.Round(feet.Y),walking?row+1+(int)(clock*2)%2:row,walking?(int)(clock*20)%12:-1);
        }
        if(visit.Fetching){
            // The inn door stands open until both are inside.
            bool shut=visit.Scene==Visit.Beat.Indoors && visit.Time>Visit.IndoorSeconds+.4f;
            if(!shut){Box(533-cx,171-cy,25,29,"120d16");frame.Glow(545-cx,186-cy,16,18,new("ff9a48"),.35f);}
        }
        if(visit.Feet.Y<visit.BramFeet.Y)Hero();
        Keeper();
        if(visit.Feet.Y>=visit.BramFeet.Y && visit.Feet.Y<visit.PipFeet.Y)Hero();
        Child();
        if(visit.Feet.Y>=visit.BramFeet.Y && visit.Feet.Y>=visit.PipFeet.Y)Hero();
    }
    void HungryGreen(Action<int> before)
    {
        before((int)Visit.Post.Y);LeaningPost((int)Visit.Post.X,(int)Visit.Post.Y);
        before(285);Well(704-cx,285-cy);
        if(visit.NellaOut){
            var feet=visit.NellaFeet;
            before((int)feet.Y);
            bool east=visit.Feet.X>=feet.X;
            int row=visit.NellaReturning?6:visit.NellaWalking?0:east?9:3;
            Actor("05",(int)Math.Round(feet.X),(int)Math.Round(feet.Y),visit.NellaWalking?row+1+(int)(clock*2)%2:row,visit.NellaWalking?(int)(clock*20)%12:-1);
        }
        int x=(int)Visit.Offering.X,y=(int)Visit.Offering.Y;
        before(y);
        // He does not move until the traveller is close. After the offer he looks up the river.
        bool turned=visit.Quest || visit.Scene==Visit.Beat.Upstream;
        bool close=System.Numerics.Vector2.Distance(visit.Feet,Visit.Offering)<62;
        var d=visit.Feet-Visit.Offering;
        string way=visit.Speaker!="Stranger" && turned?"back":!close || Math.Abs(d.X)<Math.Abs(d.Y)?d.Y<0 && close?"back":"front":d.X<0?"west":"east";
        Hooded(x,y,way,close);
        before(381);GatePost(true);
        Outfall(530-cx,535-cy);
    }
    // The cloak from the inn, seen from four sides.
    void Hooded(int x,int y,string way,bool stirs)
    {
        const int w=58,h=65;
        if(!art.ContainsKey("mantle-back")){
            foreach(string side in new[]{"front","west","east","back"}){
                var plate=art["mantle"];
                var c=new Canvas(24*w,h);
                for(int n=0;n<24;n++)for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                    var p=plate.GetPixel(n*w+(side=="east"?w-1-i:i),j+(side is "west" or "east"?h:0));
                    // From behind there is no face and no clasp, only cloth.
                    if(side=="back" && p.A>.4f){
                        if(p.R>.5f && p.R>p.B)p=Canvas.Ink(j<16?"5a5078":"1d1830");
                        else if(j<20 && p.R+p.G+p.B<.35f)p=Canvas.Ink(i%5==0?"241d38":"332b4c");
                    }
                    c.SetPixel(n*w+i,j,p);
                }
                art["mantle-"+side]=c.Image;
            }
        }
        string key="mantle-"+way;
        var cell=new Rect2I(stirs?(int)(clock*14)%24*w:0,0,w,h);
        int left=x-w/2,top=y-56;
        if(visit.Target=="Stranger")Outline(key,left,top,cell);
        frame.Cast(art[key],cell,new(left-cx,top-cy),56);
        frame.Contact(x-cx,y-cy,13,4,.5f);
        Stamp(key,left,top,cell);
    }
    /// <summary>The post from the title picture, with Corben's sign, the lantern, and what somebody left in the mud.</summary>
    void LeaningPost(int x,int y)
    {
        x-=cx;y-=cy;
        frame.Contact(x+5,y+1,15,4,.45f);
        Oval(x+13,y+3,17,5,"5a4030");Oval(x+13,y+3,14,3,"47322a");
        for(int k=0;k<52;k++){
            int a=x+k/7;
            Box(a-3,y-k,7,1,"24171a");Box(a-2,y-k,5,1,k%9==0?"5b3b2a":"7a5236");Box(a-2,y-k,1,1,k>38?"7f9a45":"b07a4a");
        }
        int tx=x+7,ty=y-51;
        Box(tx-3,ty-1,22,5,"24171a");Box(tx-2,ty,20,3,"7a5236");Box(tx-2,ty,20,1,"a9b957");
        for(int k=0;k<9;k++)Box(tx+3+k,ty+11-k,2,2,"5b3b2a");
        int lx=tx+15,ly=ty+4;
        Box(lx,ly,1,4,"24171a");Box(lx-3,ly+4,7,2,"3a2a30");Box(lx-4,ly+6,9,10,"24171a");
        Box(lx-3,ly+7,7,8,"ffb648");Box(lx-2,ly+8,5,6,"fff0b8");Box(lx,ly+7,1,8,"6b4a34");Box(lx-3,ly+16,7,2,"3a2a30");
        // The miller painted his own sign.
        string first="CORBEN'S",second="MILL";
        int wide=Width(first)+10,sx=x-wide+1,sy=y-36;
        Box(sx,sy,wide,27,"24171a");Box(sx+1,sy+1,wide-2,25,"8d6244");Box(sx+1,sy+1,wide-2,1,"cf9a63");Box(sx+1,sy+13,wide-2,1,"6b4430");Box(sx+1,sy+24,wide-2,2,"5b3b2a");
        Label(first,sx+5,sy+3);Label(second,sx+(wide-Width(second))/2,sy+15);
        if(!visit.SwordInMud)return;
        bool chosen=visit.Target=="Rusty sword";
        if(chosen){Stroke(x+17,y+3,x+13,y-21,7,"ffdd78");Oval(x+30,y-4,9,11,"ffdd78");}
        Stroke(x+17,y+3,x+14,y-15,4,"24171a");Stroke(x+17,y+2,x+14,y-14,2,"a88a78");Stroke(x+16,y+1,x+14,y-12,1,"d9c3ae");
        Box(x+15,y-6,2,2,"8a4a2c");Box(x+16,y-1,2,2,"8a4a2c");
        Stroke(x+9,y-14,x+19,y-16,3,"24171a");Stroke(x+10,y-14,x+18,y-16,1,"b0673c");
        // One notch in the guard. The sword in the first fight has none.
        Box(x+17,y-16,1,1,"24171a");
        Stroke(x+14,y-16,x+13,y-20,2,"4a2f2b");Oval(x+13,y-22,2,2,"c98a52");
        Oval(x+30,y-4,7,9,"24171a");Oval(x+30,y-4,6,8,"8a5636");Oval(x+29,y-5,4,6,"a86c44");Oval(x+30,y-4,2,2,"d8b08a");
        Box(x+26,y+2,8,2,"5a4030");
    }
    // Laid over the painted town until the wheat has grain in it again.
    void HungryFields(Canvas g)
    {
        // Lit glass and full shelves would tell the wrong story.
        void Dark(int left,int top,int right,int bottom)
        {
            for(int y=top;y<bottom;y++)for(int x=left;x<right;x++)if(g.GetPixel(x,y) is {R:>.74f,G:>.5f,B:<.72f})g.SetPixel(x,y,Canvas.Ink("343a52"));
        }
        Dark(114,184,266,204);Dark(163,226,220,244);Dark(498,177,560,216);Dark(558,235,574,256);
        // The bakery door is shut. In better times it stands open.
        Dab(g,174,230,34,33,"1c1420");
        for(int i=0;i<5;i++){Dab(g,175+i*7-(i>2?1:0),231,i==2?5:6,32,i%2==0?"6b4530":"77503a");Dab(g,175+i*7-(i>2?1:0),231,1,32,"94664a");}
        foreach(int y in new[]{237,254}){Dab(g,174,y,34,3,"2c2433");Dab(g,174,y,34,1,"4a4256");}
        Dab(g,202,247,2,2,"d8a24c");Dab(g,178,271,26,1,"6b6878");
        foreach(var (x,wide) in new[]{(125,42),(221,34)}){
            Dab(g,x,232,wide,20,"17121c");Dab(g,x,240,wide,1,"4a3430");Dab(g,x,251,wide,1,"5b3b30");
            for(int i=0;i<wide;i+=7)Dab(g,x+i,232,1,20,"241b28");
        }
        // Every head bends to the gap where the mill road goes north.
        for(int y=10;y<=140;y+=6)for(int x=-6+Hash(y,5)%5;x<902;x+=3+Hash(x,y)%2){
            bool left=x<356,mine=left?x>286?y<136:y<54:x is >430 and <814 && y<134;
            if(!mine || RiverDepth(x,y)>-12 || y>104 && x is >486 and <628)continue;
            int s=Hash(x*3,y);
            float lean=(left?1:-1)*(15+s%8);
            Stalk(g,x,y+s%4,Math.Min(50+s%11,y+30),lean,s,.04f);
        }
        foreach(var (door,foot) in new[]{(193,276),(588,272),(210,511)})Bowl(g,door+17,foot+4);
    }
}
