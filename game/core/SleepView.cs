using Godot;
using System;

// The stairs, the guest room and the card that names the new day.
public partial class Room
{
    void DrawStairwell()
    {
        const int left=484,right=544,top=16,foot=99;
        if(right-cx<View.Left || left-cx>View.Right)return;
        void Part(int x,int y,int w,int h,string hex)=>Box(x-cx,y-cy,w,h,hex);
        Part(left-3,top-4,right-left+6,foot-top+4,"1d1420");
        Part(left,top,right-left,foot-top,"2a1b22");
        // Each tread is a little narrower and dimmer than the one below it.
        for(int i=0;i<8;i++){
            int y=foot-9-i*9,inset=2+i,w=right-left-inset*2;
            string rise=i<3?"5a3a2c":i<5?"4a2f28":"3a2524",tread=i<3?"b98152":i<5?"94643f":"714a34";
            Part(left+inset,y,w,9,rise);Part(left+inset,y,w,3,tread);Part(left+inset,y,w,1,i<4?"e0aa70":"a87850");
            Part(left+inset+13,y,w-26,9,i<4?"7c2b38":"5f2230");Part(left+inset+13,y,w-26,3,i<4?"a83c48":"7f2f3c");
            Part(left+inset,y+8,w,1,"2a1b22");
        }
        // Handrails lean in towards the landing.
        for(int i=0;i<=62;i++){
            int y=foot-26-i,a=i/8;
            foreach(int x in new[]{left+1+a,right-4-a}){Part(x,y,3,2,"8a5a38");Part(x,y,1,2,"c08a55");if(i%9==0)Part(x+1,y,1,20-i/6,"5b382b");}
        }
        Part(left-5,top-6,5,foot-top+6,"3c2529");Part(left-4,top-6,3,foot-top+6,"8a5a38");Part(left-4,top-6,1,foot-top+6,"c08a55");
        Part(right,top-6,5,foot-top+6,"3c2529");Part(right+1,top-6,3,foot-top+6,"7a4e34");
        Part(left-7,top-9,right-left+14,8,"3c2529");Part(left-6,top-8,right-left+12,5,"8a5a38");Part(left-6,top-8,right-left+12,1,"d09a62");
        // Name board over the opening.
        int wide=Width("Rooms")+12,mid=(left+right)/2;
        Part(mid-wide/2,top-3,wide,15,"2f1f24");Part(mid-wide/2+1,top-2,wide-2,13,"6d4336");Part(mid-wide/2+1,top-2,wide-2,1,"c98f5c");
        Label("Rooms",mid-wide/2+6-cx,top+1-cy,"gold");
        frame.Glow(mid-cx,46-cy,30,30,new("ffb45a"),.35f);
        // A rope closes the stairs until Bram offers a room.
        if(visit.Scene==Visit.Beat.Sleep)return;
        for(int i=0;i<=right-left-4;i++){
            float t=i/(float)(right-left-4);
            int y=foot-20+(int)(28*t*(1-t));
            Part(left+2+i,y,1,3,"2f1f24");Part(left+2+i,y,1,2,i%4<2?"d8b382":"a9814f");
        }
    }

    Canvas bedroom;
    bool bedroomDawn;
    const int BedX=286,BedY=104;
    void PaintBedroom(bool dawn)
    {
        bedroomDawn=dawn;
        var g=bedroom=new Canvas();
        g.Fill(Canvas.Ink("0c0913"));
        const int left=112,right=368,wall=22,floor=92,bottom=214;
        // Upright wall boards in the deeper tone, then floorboards that run across the room.
        for(int x=left;x<right;x++){
            int board=(x-left)/14,at=(x-left)%14;
            string face=(board*5%3) switch{0=>"4b312a",1=>"53372e",_=>"442c28"};
            Dab(g,x,wall,1,floor-wall,at==0?"22151d":at==1?"6b483a":at==13?"38242a":face);
        }
        for(int i=0;i<44;i++){
            // Grain, a few knots and the nails under the ceiling beam.
            int x=left+3+i%19*14+Hash(i,3)%8,y=wall+6+Hash(i,4)%56;
            if(x>=right-2)continue;
            if(i%11==4){Dab(g,x-1,y,3,2,"2f1e22");Dab(g,x,y,1,1,"7a5342");}
            else Dab(g,x,y,1,5+Hash(i,5)%9,i%2==0?"5f4135":"3a2527");
        }
        for(int x=left+7;x<right;x+=14)Dab(g,x,wall+3,1,1,"1f141b");
        for(int y=floor;y<bottom;y++)for(int x=left;x<right;x++){
            int at=(y-floor)%12,row=(y-floor)/12,seam=(x+row*59)%88,tone=(row*7+(x+row*59)/88)%3;
            Dab(g,x,y,1,1,at==11 || seam==0?"3c272c":at==0?"a37050":tone==0?"835843":tone==1?"8a5f47":"7b513e");
        }
        for(int i=0;i<58;i++){
            int row=i%10,y=floor+row*12+3+Hash(i,6)%7,x=left+4+Hash(i,7)%238;
            if((x+row*59)%88<80 && (x+row*59)%88>2)Dab(g,x,y,5+Hash(i,8)%6,1,i%2==0?"95674c":"70493a");
        }
        // Wall and corner post keep the light of the window off the boards.
        var night=Canvas.Ink("14102a");
        for(int x=left;x<right;x++)for(int j=0;j<8;j++)g.Tint(x,floor+j,night,j<3?.52f:j<6?.36f:.18f);
        for(int y=wall;y<bottom;y++)for(int i=0;i<8;i++)if(i<5 || y%12!=11)g.Tint(left+i,y,night,i<3?.42f:i<6?.28f:.14f);
        for(int x=left;x<right;x++)for(int j=0;j<6;j++)g.Tint(x,wall+j,night,j<3?.4f:.2f);
        Dab(g,left,floor-8,right-left,8,"24161e");Dab(g,left,floor-7,right-left,6,"6d4634");Dab(g,left,floor-7,right-left,1,"a87048");Dab(g,left,floor-2,right-left,1,"4c3230");
        foreach(int x in new[]{left-8,right}){Dab(g,x,wall-8,8,bottom-wall+16,"2b1c24");Dab(g,x+1,wall-8,6,bottom-wall+16,"6d4634");Dab(g,x+1,wall-8,2,bottom-wall+16,"a87048");}
        Dab(g,left-8,wall-9,right-left+16,9,"2b1c24");Dab(g,left-7,wall-8,right-left+14,6,"7a5038");Dab(g,left-7,wall-8,right-left+14,1,"c08a55");
        Dab(g,left-8,bottom,right-left+16,8,"2b1c24");Dab(g,left-7,bottom+1,right-left+14,2,"7a5038");
        // Door to the stairs on the left.
        Dab(g,122,34,36,62,"24161e");Dab(g,125,37,30,59,"8a5a38");
        for(int i=0;i<4;i++){Dab(g,125+i*8,37,1,59,"5b382b");Dab(g,126+i*8,37,1,59,"b07a4a");}
        foreach(int y in new[]{44,80}){Dab(g,125,y,30,4,"3a3542");Dab(g,125,y,30,1,"8f8a92");}
        Disc(g,150,67,2,2,"ffc25e");
        // Window with drawn curtains. The panes are drawn each frame.
        Dab(g,184,30,58,46,"24161e");Dab(g,186,32,54,42,"8a5a38");Dab(g,186,32,54,1,"d09a62");
        foreach(int x in new[]{178,236})for(int i=0;i<13;i++){
            int fall=54-(x==178?i:12-i)/2;
            Dab(g,x+i,27,1,fall,i%4==0?"4c1a2c":i%4==1?"a83c48":"7c2b38");
        }
        Dab(g,172,25,86,3,"2f1f24");Dab(g,173,25,84,1,"d09a62");
        // Chest with the traveller's gear folded on it.
        g.CastBlock(326,126,32,14,12,.4f);
        Dab(g,326,104,34,23,"24161e");Dab(g,327,105,32,8,"93613e");Dab(g,327,105,32,1,"d09a62");Dab(g,327,114,32,12,"6d4634");
        foreach(int x in new[]{332,350}){Dab(g,x,105,3,21,"3a3542");Dab(g,x,105,1,21,"8f8a92");}
        Dab(g,341,112,5,5,"ffc25e");Dab(g,343,114,1,2,"24161e");
        Dab(g,334,99,20,6,"5a1624");Dab(g,334,99,20,4,"b02a38");Dab(g,334,99,20,1,"e05a50");
        // Rug.
        for(int y=150;y<200;y++)for(int x=176;x<262;x++){
            bool rim=y<153 || y>=197 || x<179 || x>=259,line=y is 156 or 193 || x is 182 or 255;
            Dab(g,x,y,1,1,rim?"c08a4a":line?"d9a860":(x+y)%14==0 || Math.Abs(x-y)%14==0?"8f3444":"702636");
        }
        // Bed: headboard, frame, mattress. The blanket is drawn over the sleeper.
        g.CastBlock(BedX-24,BedY+88,50,80,18,.45f);
        Dab(g,BedX-25,BedY-24,52,34,"24161e");Dab(g,BedX-24,BedY-23,50,30,"8a5a38");Dab(g,BedX-24,BedY-23,50,2,"d9a268");
        for(int i=0;i<5;i++)Dab(g,BedX-18+i*9,BedY-18,5,20,"6d4634");
        Dab(g,BedX-25,BedY+4,52,84,"24161e");Dab(g,BedX-24,BedY+4,50,82,"7a4e34");
        Dab(g,BedX-21,BedY,44,80,"d9cbb0");Dab(g,BedX-21,BedY,44,2,"f6ecd2");Dab(g,BedX+20,BedY,3,80,"a99a8a");
        Dab(g,BedX-15,BedY+3,32,17,"9c8f86");Dab(g,BedX-15,BedY+2,32,16,"f3ead4");Dab(g,BedX-14,BedY+2,30,2,"fffaf0");Dab(g,BedX-10,BedY+13,24,3,"d3c6b0");
        // Bedside table and lamp.
        g.CastBlock(246,112,16,8,10,.4f);
        Dab(g,243,92,21,21,"24161e");Dab(g,244,93,19,5,"b07a4a");Dab(g,244,93,19,1,"e0aa70");Dab(g,245,98,17,13,"6d4634");Dab(g,252,103,3,2,"ffc25e");
    }
    void DrawBedroom()
    {
        bool dawn=visit.Night is Visit.Nap.Wake or Visit.Nap.Rise;
        if(bedroom==null || bedroomDawn!=dawn)PaintBedroom(dawn);
        cx=cy=0;
        frame.Blit(bedroom);
        // Night and rain, or a grey wet morning, behind the glass.
        bool dry=visit.Progress.Blessed || dawn && visit.StillMorning;
        for(int y=35;y<71;y++){
            float t=(y-35)/36f;
            frame.FillRect(new(191,y,44,1),dawn?Canvas.Ink("6f8ea6").Lerp(Canvas.Ink("c9cdb8"),t):Canvas.Ink("0e1630").Lerp(Canvas.Ink("26415e"),t));
        }
        if(!dry)for(int i=0;i<34;i++){
            int fall=(int)(clock*(64+i%4*13)+i*19)%36,x=191+(i*17+44-fall/5)%44;
            for(int j=0;j<3+i%3 && fall+j<36;j++)frame.Tint(x,35+fall+j,Canvas.Ink("c5e5f2"),dawn?.4f:.55f);
        }
        Box(212,33,3,39,"5b382b");Box(212,33,1,39,"b07a4a");Box(191,52,44,2,"5b382b");Box(186,72,54,4,"5b382b");Box(186,72,54,1,"d09a62");
        // Hold the curtains over the edges of the glass.
        for(int i=0;i<5;i++){Box(187+i,33,1,34-i*2,i%2==0?"7c2b38":"a83c48");Box(234+i,33,1,26+i*2,i%2==0?"7c2b38":"4c1a2c");}
        // Lamp: brass foot, glass and flame.
        Box(249,89,9,3,"8a6a35");Box(249,89,9,1,"ffd98a");Box(251,79,5,10,visit.LampLit?"ffd27a":"51586c");Box(252,77,3,2,"8a6a35");
        if(visit.LampLit){int f=(int)(clock*9)%2;Box(252,82-f,3,6+f,"fff6ae");}
        else if(visit.Night is Visit.Nap.Lamp or Visit.Nap.Dark)for(int i=0;i<5;i++){
            float t=(clock*.5f+i*.2f)%1;
            frame.Tint(253+(int)(3*MathF.Sin(t*7+i)),76-(int)(t*18),Canvas.Ink("b6b3bd"),.5f*(1-t));
        }
        if(visit.InBed){
            // Head on the pillow, then the blanket with a fold and the shape of a sleeper.
            float down=visit.Night==Visit.Nap.Bed?Math.Clamp(visit.NightTime/.45f,0,1):1;
            frame.BlendRect(art["idle-s"],new(15,2,24,13),new(BedX-12,BedY-2-(int)(4*(1-down))));
            int cover=BedY+19+(int)(26*(1-down)),breath=(int)(1.4f+MathF.Sin(clock*1.7f));
            Quilt(cover,breath);
        }else{
            Quilt(BedY+42,0);
            var p=visit.RoomFeet;
            Actor((visit.Moving?"run-":"idle-")+visit.RoomFacing,(int)p.X,(int)p.Y,0,
                visit.Moving?(int)(visit.Distance/1.5f)%24:(int)(clock*12)%48);
        }
        if(visit.LampLit){
            frame.Grade(.74f,.66f,.72f);
            frame.Glow(253,84,150,112,new("ffb45a"),.75f);frame.Glow(253,84,40,32,new("ffd98a"),.5f);
            // Edges that face the lamp catch it.
            void Rim(int x,int y,int w,int h,float ink){for(int b=y;b<y+h;b++)for(int a=x;a<x+w;a++)frame.Tint(a,b,Canvas.Ink("ffcf88"),ink);}
            Rim(BedX-24,BedY-23,1,28,.7f);Rim(BedX-24,BedY-23,26,1,.6f);Rim(BedX-24,BedY+5,1,40,.4f);
            Rim(327,105,1,20,.5f);Rim(327,105,14,1,.5f);Rim(154,38,1,56,.45f);Rim(151,66,1,2,.7f);Rim(178,28,1,46,.2f);Rim(241,33,1,42,.35f);
        }else if(dawn){
            frame.Grade(.98f,.96f,.98f);
            // Daylight falls from the window across the boards.
            for(int y=96;y<196;y++)for(int i=0;i<44;i++)if(i is not(>20 and <25) && y is not(>142 and <147))frame.Tint(191+i+(y-96)/3,y,Canvas.Ink("e8e6cc"),.13f);
        }else{
            frame.Grade(.36f,.4f,.62f);
            frame.Glow(213,56,60,46,new("7f9fd0"),.35f);
        }
    }
    void Quilt(int top,int breath)
    {
        int end=BedY+86;
        bool asleep=visit.InBed;
        for(int y=top;y<end;y++)for(int i=-24;i<=25;i++){
            // The rows of patches climb over the sleeper and sag beside him.
            float across=(i+1)/15f,along=(y-top)/(float)(end-top);
            int bend=asleep?(int)MathF.Round((4+.7f*breath)*MathF.Sqrt(Math.Max(0,1-across*across))*(1-.55f*along)):along<.7f?0:Math.Abs(i)>17?1:0;
            int side=asleep?(int)MathF.Round(1.6f*MathF.Sin(along*5)*Math.Clamp(across,-1,1)):0;
            int p=i+48-side,q=y-BedY+bend,u=p/8,v=q/8;
            bool seam=p%8==0 || q%8==0,ridge=asleep?Math.Abs(i+1)<11+breath && y<end-10 && i<8:i<-8;
            string tone=seam?"35476b":(u+v)%2==0?ridge?"6f8fb5":"5a779c":ridge?"b4524c":"96403f";
            Box(BedX+i,y,1,1,tone);
            // The lit shoulder of the body, then two steps down on the far side of the bed.
            if(asleep && i==-12+(int)(along*3) && y<end-12)frame.Tint(BedX+i,y,Canvas.Ink("f0dcc0"),.32f);
            float fall=i>19?.44f:i>13?.24f:asleep && i is >9 and <=13 && y<end-10?.14f:0;
            if(y>=end-6)fall=Math.Max(fall,y>=end-3?.4f:.2f);
            if(fall>0)frame.Tint(BedX+i,y,Canvas.Ink("14102a"),fall);
        }
        // Two creases pull from the hip to the edge of the bed.
        foreach(var (a,b,n,d) in new[]{(9,30,12,1),(-13,38,9,-1),(6,48,13,1)}){
            if(!asleep || top+b+n/2>=end)continue;
            for(int k=0;k<n;k++){int x=BedX+a+k*d,y=top+b+k/2;frame.Tint(x,y,Canvas.Ink("14102a"),.42f);frame.Tint(x,y-1,Canvas.Ink("f0dcc0"),.2f);}
        }
        // Nobody is in the bed: the corner that was thrown back shows its pale lining and the sheet.
        if(!asleep){
            const int wide=18,deep=14;
            // The corner turned over the fold lands here.
            const float tipX=13.6f,tipY=17.4f;
            bool Flap(int i,int j)
            {
                float over=(i+.5f)/wide+(j+.5f)/deep;
                // Both sides run from an end of the fold to the turned corner.
                return over>=1 && (i+.5f-wide)*tipY-(j+.5f)*(tipX-wide)<=0 && (i+.5f)*(tipY-deep)-(j+.5f-deep)*tipX>=0;
            }
            for(int j=0;j<deep+8;j++)for(int i=0;i<wide+4;i++){
                int x=BedX-24+i,y=top+1+j;
                float over=(i+.5f)/wide+(j+.5f)/deep;
                if(over<1)Box(x,y,1,1,over>.86f?"a99a8a":j<2?"b5a892":"d9cbb0");
                else if(Flap(i,j)){
                    bool rim=!Flap(i+1,j) || !Flap(i,j+1);
                    Box(x,y,1,1,over<1.075f?"f6ecd2":over<1.26f?"a5977f":rim?"b3a58d":"c9bda6");
                }else if(Flap(i-1,j-1) || Flap(i-2,j-2) || Flap(i,j-1) || Flap(i,j-2))frame.Tint(x,y,Canvas.Ink("14102a"),.5f);
            }
        }
        Box(BedX-24,top-4,50,6,"8f8378");Box(BedX-24,top-5,50,5,"f0e6cf");Box(BedX-24,top-5,50,1,"fffaf0");
        Box(BedX-25,top-4,1,end-top+4,"24161e");Box(BedX+26,top-4,1,end-top+4,"24161e");
        Box(BedX-25,end,52,8,"24161e");Box(BedX-24,end,50,6,"8a5a38");Box(BedX-24,end,50,1,"d9a268");
    }

    // The day on a leather plate with a brass rim. It stays readable over black.
    void DrawDayCard()
    {
        float shade=visit.CardShade;
        if(shade<=0)return;
        var under=shade<1?frame.Duplicate():null;
        string rest="Fully rested";
        bool black=visit.Night==Visit.Nap.Card;
        int width=Math.Max(Width(visit.DayCard),Width(rest))+58,x=240-width/2,y=black?104:Head(18);
        Box(x-1,y-1,width+2,48,"0e0b18");Box(x,y,width,46,"8a5a35");Box(x+1,y,width-2,1,"e2ae68");
        Box(x+1,y+1,width-2,44,"2a1f30");Box(x+1,y+1,width-2,1,"150f1e");Box(x+1,y+42,width-2,3,"352739");
        // A low sun between two lines.
        for(int i=0;i<width/2-24;i++){Box(240-14-i,y+22,1,1,"8a5a35");Box(240+14+i,y+22,1,1,"8a5a35");}
        for(int j=0;j<5;j++){int r=(int)MathF.Sqrt(25-j*j);Box(240-r,y+24-j,r*2+1,1,j<2?"ffb45a":"ffd98a");}
        foreach(var (a,b) in new[]{(-9,22),(9,22),(-7,17),(7,17),(0,15)})Box(240+a,y+b,1,1,"ffd98a");
        Label(visit.DayCard,240-Width(visit.DayCard)/2,y+6,"gold");
        Label(rest,240-Width(rest)/2,y+30);
        if(under==null)return;
        for(int j=y-1;j<y+47;j++)for(int i=x-1;i<x+width+1;i++)frame.SetPixel(i,j,under.GetPixel(i,j).Lerp(frame.GetPixel(i,j),shade));
    }
}
