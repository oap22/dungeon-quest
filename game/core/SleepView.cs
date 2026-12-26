using Godot;
using System;

// The stairs, the guest room and the card that names the new day.
public partial class Room
{
    // The stairs with their name board, and the rope that closes them.
    Canvas stairwell,rope;
    void DrawStairwell()
    {
        const int left=484,right=544,top=16,foot=99;
        if(right-cx<View.Left || left-cx>View.Right)return;
        if(stairwell==null)PaintStairwell(left,right,top,foot);
        var all=new Rect2I(left-12,0,right-left+24,112);
        frame.BlendRect(stairwell,all,new(all.Position.X-cx,-cy));
        frame.Glow((left+right)/2-cx,46-cy,30,30,new("ffb45a"),.35f);
        // The rope hangs until Bram offers a room.
        if(visit.Scene!=Visit.Beat.Sleep)frame.BlendRect(rope,all,new(all.Position.X-cx,-cy));
    }
    void PaintStairwell(int left,int right,int top,int foot)
    {
        stairwell=new Canvas(right-left+24,112,12-left);rope=new Canvas(right-left+24,112,12-left);
        var g=stairwell;
        void Part(int x,int y,int w,int h,string hex)=>g.FillRect(x,y,w,h,Canvas.Bits(hex));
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
        PrintOn(g,"Rooms",mid-wide/2+6,top+1,"gold");
        g=rope;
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
        // Plank wall, then floorboards that run towards the viewer.
        for(int y=wall;y<floor;y++)for(int x=left;x<right;x++){
            int row=(y-wall)/10,seam=(x+row*47)%74;
            Dab(g,x,y,1,1,(y-wall)%10==9 || seam==0?"2f1f26":(y-wall)%10==0?"7f5540":row%3==0?"63412f":row%3==1?"6b4733":"5c3c2e");
        }
        for(int y=floor;y<bottom;y++)for(int x=left;x<right;x++){
            int row=(y-floor)/12,seam=(x+row*59)%88;
            Dab(g,x,y,1,1,(y-floor)%12==11 || seam==0?"35222a":(y-floor)%12==0?"8b5c42":row%2==0?"744a37":"6c4434");
        }
        for(int x=left;x<right;x++)for(int j=0;j<7;j++)g.Tint(x,floor+j,Canvas.Ink("14102a"),.5f-j*.06f);
        Dab(g,left,floor-4,right-left,4,"3c2529");Dab(g,left,floor-4,right-left,1,"9c6a48");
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
    // The still parts of the room before and after its light. Only the moving parts are lit again in each frame.
    Canvas roomPlain,roomLit;
    (bool Dawn,bool Lamp,bool InBed,Canvas Room)? roomKey;
    readonly Canvas paneTile=new(54,43,-186,-33),lampTile=new(9,35,-249,-57),bedTile=new(54,104,26-BedX,8-BedY);
    (int,int,int) bedShown;
    void DrawBedroom()
    {
        bool dawn=visit.Night is Visit.Nap.Wake or Visit.Nap.Rise,lamp=visit.LampLit;
        if(bedroom==null || bedroomDawn!=dawn)PaintBedroom(dawn);
        cx=cy=0;
        var key=(dawn,lamp,visit.InBed,bedroom);
        if(roomKey!=key){
            frame.Blit(bedroom);
            Pane(dawn);PaneBars();LampFoot(lamp);
            if(!visit.InBed)Quilt(BedY+42,0);
            roomPlain??=new();roomLit??=new();
            roomPlain.Blit(frame);roomLit.Blit(frame);
            Light(roomLit,dawn,lamp);
            roomKey=key;bedShown=default;
        }
        // Put the unlit room under every part that moves, draw the parts, then light those places again.
        frame.Blit(roomLit);
        bool dry=visit.Progress.Blessed || dawn && visit.StillMorning;
        if(!dry)Bare(paneTile);
        Bare(lampTile);
        Canvas body=null;
        (int Cover,int Breath,int Head) pose=bedShown;
        if(visit.InBed){
            float down=visit.Night==Visit.Nap.Bed?Math.Clamp(visit.NightTime/.45f,0,1):1;
            pose=(BedY+19+(int)(26*(1-down)),(int)(1.4f+MathF.Sin(clock*1.7f)),BedY-2-(int)(4*(1-down)));
            // The sleeper lies still between two breaths.
            if(pose!=bedShown)Bare(bedTile);
        }else Bare(body=new Canvas(90,72,30-(int)visit.RoomFeet.X,50-(int)visit.RoomFeet.Y));
        // Night and rain, or a grey wet morning, behind the glass.
        if(!dry){
            uint drop=Canvas.Bits("c5e5f2");
            int thin=Canvas.Weight(dawn?.4f:.55f);
            for(int i=0;i<34;i++){
                int fall=(int)(clock*(64+i%4*13)+i*19)%36,x=191+(i*17+44-fall/5)%44;
                for(int j=0;j<3+i%3 && fall+j<36;j++)frame.Tint(x,35+fall+j,drop,thin);
            }
            PaneBars();
        }
        if(lamp){int f=(int)(clock*9)%2;Box(252,82-f,3,6+f,"fff6ae");}
        else if(visit.Night is Visit.Nap.Lamp or Visit.Nap.Dark)for(int i=0;i<5;i++){
            float t=(clock*.5f+i*.2f)%1;
            frame.Tint(253+(int)(3*MathF.Sin(t*7+i)),76-(int)(t*18),Canvas.Bits("b6b3bd"),Canvas.Weight(.5f*(1-t)));
        }
        if(body!=null){
            var p=visit.RoomFeet;
            Actor((visit.Moving?"run-":"idle-")+visit.RoomFacing,(int)p.X,(int)p.Y,0,
                visit.Moving?(int)(visit.Distance/1.5f)%24:(int)(clock*12)%48);
        }else if(pose!=bedShown){
            // Head on the pillow, then the blanket with a fold and the shape of a sleeper.
            frame.BlendRect(art["idle-s"],new(15,2,24,13),new(BedX-12,pose.Head));
            Quilt(pose.Cover,pose.Breath);
            Take(bedTile);
            bedShown=pose;
        }
        if(!dry)Take(paneTile);
        Take(lampTile);
        if(body!=null)Take(body);
        // Two places may overlap, so no light goes back before all are taken.
        if(!dry)frame.Blit(paneTile);
        frame.Blit(lampTile);
        frame.Blit(body ?? bedTile);

        void Bare(Canvas tile)=>frame.BlitRect(roomPlain,tile.Bounds,tile.Bounds.Position);
        void Take(Canvas tile){tile.BlitRect(frame,tile.Bounds,tile.Bounds.Position);Light(tile,dawn,lamp);}
    }
    void Pane(bool dawn)
    {
        for(int y=35;y<71;y++){
            float t=(y-35)/36f;
            frame.FillRect(new(191,y,44,1),dawn?Canvas.Ink("6f8ea6").Lerp(Canvas.Ink("c9cdb8"),t):Canvas.Ink("0e1630").Lerp(Canvas.Ink("26415e"),t));
        }
    }
    void PaneBars()
    {
        Box(212,33,3,39,"5b382b");Box(212,33,1,39,"b07a4a");Box(191,52,44,2,"5b382b");Box(186,72,54,4,"5b382b");Box(186,72,54,1,"d09a62");
        // Hold the curtains over the edges of the glass.
        for(int i=0;i<5;i++){Box(187+i,33,1,34-i*2,i%2==0?"7c2b38":"a83c48");Box(234+i,33,1,26+i*2,i%2==0?"7c2b38":"4c1a2c");}
    }
    // Brass foot and glass. The flame is drawn each frame.
    void LampFoot(bool lit)
    {
        Box(249,89,9,3,"8a6a35");Box(249,89,9,1,"ffd98a");Box(251,79,5,10,lit?"ffd27a":"51586c");Box(252,77,3,2,"8a6a35");
    }
    /// <summary>The light of the room on a picture of it, or on a part of that picture.</summary>
    static void Light(Canvas g,bool dawn,bool lamp)
    {
        if(lamp){
            g.Grade(.74f,.66f,.72f);
            g.Glow(253,84,150,112,new("ffb45a"),.75f);g.Glow(253,84,40,32,new("ffd98a"),.5f);
        }else if(dawn){
            g.Grade(.98f,.96f,.98f);
            // Daylight falls from the window across the boards.
            uint day=Canvas.Bits("e8e6cc");
            int thin=Canvas.Weight(.13f);
            for(int y=96;y<196;y++)if(y is not(>142 and <147)){
                int x=191+(y-96)/3;
                g.Shade(x,y,21,1,day,thin);g.Shade(x+25,y,19,1,day,thin);
            }
        }else{
            g.Grade(.36f,.4f,.62f);
            g.Glow(213,56,60,46,new("7f9fd0"),.35f);
        }
    }
    void Quilt(int top,int breath)
    {
        int end=BedY+86;
        uint thread=Canvas.Bits("35476b"),blue=Canvas.Bits("6f8fb5"),deep=Canvas.Bits("5a779c"),red=Canvas.Bits("b4524c"),dark=Canvas.Bits("96403f");
        for(int y=top;y<end;y++){
            var row=frame.Row(BedX-24,y,50);
            for(int i=-24;i<=25;i++){
                int u=(i+48)/8,v=(y-BedY)/8;
                bool seam=(i+48)%8==0 || (y-BedY)%8==0,ridge=Math.Abs(i)<11+breath && y<end-12;
                row[i+24]=seam?thread:(u+v)%2==0?ridge?blue:deep:ridge?red:dark;
            }
        }
        Box(BedX-24,top-4,50,6,"8f8378");Box(BedX-24,top-5,50,5,"f0e6cf");Box(BedX-24,top-5,50,1,"fffaf0");
        Box(BedX-25,top-4,1,end-top+4,"24161e");Box(BedX+26,top-4,1,end-top+4,"24161e");
        frame.Shade(BedX+24,top,1,end-top,Canvas.Bits("14102a"),Canvas.Weight(.4f));
        Box(BedX-25,end,52,8,"24161e");Box(BedX-24,end,50,6,"8a5a38");Box(BedX-24,end,50,1,"d9a268");
    }

    // The day on a leather plate with a brass rim. It stays readable over black.
    void DrawDayCard()
    {
        float shade=visit.CardShade;
        if(shade<=0)return;
        string rest="Fully rested";
        bool black=visit.Night==Visit.Nap.Card;
        int width=Math.Max(Width(visit.DayCard),Width(rest))+58,x=240-width/2,y=black?104:Head(18);
        // Keep what the plate covers while it fades.
        Canvas under=null;
        if(shade<1){under=new Canvas(width+2,48,1-x,1-y);under.BlitRect(frame,under.Bounds,under.Bounds.Position);}
        Box(x-1,y-1,width+2,48,"0e0b18");Box(x,y,width,46,"8a5a35");Box(x+1,y,width-2,1,"e2ae68");
        Box(x+1,y+1,width-2,44,"2a1f30");Box(x+1,y+1,width-2,1,"150f1e");Box(x+1,y+42,width-2,3,"352739");
        // A low sun between two lines.
        Box(240-14-(width/2-25),y+22,width/2-24,1,"8a5a35");Box(240+14,y+22,width/2-24,1,"8a5a35");
        for(int j=0;j<5;j++){int r=(int)MathF.Sqrt(25-j*j);Box(240-r,y+24-j,r*2+1,1,j<2?"ffb45a":"ffd98a");}
        foreach(var (a,b) in new[]{(-9,22),(9,22),(-7,17),(7,17),(0,15)})Box(240+a,y+b,1,1,"ffd98a");
        Label(visit.DayCard,240-Width(visit.DayCard)/2,y+6,"gold");
        Label(rest,240-Width(rest)/2,y+30);
        if(under!=null)for(int j=y-1;j<y+47;j++)Canvas.Lerp(under.Row(x-1,j,width+2),frame.Row(x-1,j,width+2),shade);
    }
}
