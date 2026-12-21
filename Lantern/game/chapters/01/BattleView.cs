using Godot;
using System;
using System.Linq;

public partial class Room
{
    void DrawBattle(int x,int y)
    {
        var fight=visit.Hero.Fight;
        int ox=cx,oy=cy;
        cx=cy=0;
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room==1)MillDetails();
        if(fight==null){DrawEquipped(x,y);cx=ox;cy=oy;return;}
        bool drawn=false;
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room>=4){
            SanctuaryFloor();
            if(visit.Shrine is Sanctuary shrine){
                if(shrine.Phase!=Sanctuary.Move.Quiet && shrine.Stag.Enemy.Y>y){
                    DrawEquipped(x,y);
                    drawn=true;
                }
                Stag(shrine);
            }
            if(visit.NearSpring)Label("A / E    Take the Relic of Spring",160,Foot(244));
        }
        if(visit.Map==Visit.Place.Mill && visit.Mill.Room is 3 or 4 && fight.Cleared)
            Box(224,35,33,32,"141225");
        if(visit.Map==Visit.Place.Mill)MillDetails();
        foreach(var foe in fight.Foes.Where(f=>f.Life>0).OrderBy(f=>f.Enemy.Y)){
            if(!drawn && foe.Enemy.Y-oy>y){DrawEquipped(x,y);drawn=true;}
            if(visit.Map==Visit.Place.Mill && visit.Mill.Room>=4){
                if(visit.Mill.Room==4)Rootling(foe);
                continue;
            }
            bool wing=fight.Gallery, boss=fight.IsBoss(foe);
            bool small=wing && visit.Map==Visit.Place.Riverside;
            string id=small?"riverwing":wing?"gloamwing":boss?"mudbell":"crab";
            int size=small?48:wing||boss?80:52;
            if(!art.ContainsKey(id)){
                Load(id,ProjectSettings.GlobalizePath(wing?"res://art/gloamwing.png":"res://art/mudbell.png"));
                var sheet=art[id];
                sheet.Resize(sheet.GetWidth()/128*size,sheet.GetHeight()/128*size,Image.Interpolation.Nearest);
            }
            float recoil=Math.Clamp((foe.Flash-.06f)/.1f,0,1);
            var feet=foe.Enemy-foe.Recoil*recoil*recoil;
            int px=(int)feet.X-ox,py=(int)feet.Y-oy;
            if(px<View.Left-40 || px>=View.Right+40 || py<View.Top || py>=View.Bottom+60)continue;
            for(int j=-3;j<=3;j++){
                int width=(boss?16:10)-Math.Abs(j)*2;
                Box(px-width,py+j,2*width,1,"121426");
            }
            int pose=(int)(clock*16)%8;
            if(wing){
                if(foe.Attack<Encounter.PauseSeconds)
                    pose=16+Math.Min(15,(int)(16*(1-foe.Attack/Encounter.PauseSeconds)));
            }else if(foe.Attack>Encounter.Recovery)
                pose=8+(int)(11*(1-(foe.Attack-Encounter.Recovery)/Encounter.Windup));
            else if(foe.Attack>0)pose=19+(int)(9*(1-foe.Attack/Encounter.Recovery));
            int rise=wing?size*4/5+(int)(2*Math.Sin(clock*8)):size*4/5;
            Stamp(id,px-size/2,py-rise,new(pose*size,(foe.Facing+2)%8*size,size,size));
            int widthBar=boss?120:wing?44:22;
            int left=(boss?240:px)-widthBar/2,top=boss?Head(29):py-rise+4;
            Box(left-1,top-1,widthBar+2,5,"1c101b");
            Box(left,top,(int)Math.Ceiling(widthBar*foe.Life/(small?3:fight.Stats(foe).Health)),3,
                foe.Flash>0?"ffffbf":boss?"efa549":"f36e54");
        }
        DrawFirstLoot(ox,oy);
        if(!drawn)DrawEquipped(x,y);
        if(fight.Shot is Bolt shot){
            int sx=(int)shot.Position.X-ox,sy=(int)shot.Position.Y-oy-20;
            for(int i=5;i>=0;i--){
                int w=6-i;
                Box(sx-(int)(shot.Direction.X*i*3)-w/2,sy-(int)(shot.Direction.Y*i*3)-w/2,w,w,
                    shot.Reflected?"53cbff":"ff672b");
            }
            Box(sx-2,sy-2,4,4,"fffcc9");
        }
        if(fight.Impact>0){
            for(int i=-6;i<=6;i++){
                float a=fight.GuardFacing*MathF.PI/4+i*.13f;
                Box(x+(int)(22*MathF.Cos(a)),y-20+(int)(18*MathF.Sin(a)),2,2,
                    fight.Blocked?"96f6ff":"ff8c5c");
            }
        }
        cx=ox;cy=oy;
    }

    void DrawHealth()
    {
        for(int i=0;i<StreetRun.MaxHearts;i++){
            int x=View.Left+12+15*i;
            float fill=Math.Clamp(visit.Hero.Hearts-i,0,1);
            for(int row=0;row<10;row++){
                int inset=row<2?1:Math.Max(0,row-4);
                for(int j=inset;j<12-inset;j++){
                    if(row<2 && j is 5 or 6)continue;
                    bool edge=j==inset || j==11-inset || row==0;
                    Box(x+j,Head(12)+row,1,1,edge?"34172a":j<fill*12?(row<3?"ffb18a":"da344d"):"68556a");
                }
            }
        }
        if(visit.Revival>0){
            const string whisper="A whisper draws you back.";
            int width=Width(whisper);
            Box(225-width/2,Head(23),width+30,23,"160f21");
            Box(230-width/2,Head(24),width+20,1,"89435e");
            Label(whisper,240-width/2,Head(30),"gold");
        }
    }
}
