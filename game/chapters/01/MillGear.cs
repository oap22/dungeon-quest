using Godot;
using System;

// The great pit wheel in the cellar. It stands still in the plate and turns again when the mill is free.
partial class Mill
{
    // The middle of the wheel in the plate. Seven spokes and fourteen teeth, so the picture repeats after a seventh of a turn.
    const int GearX=604,GearY=201,GearReach=54,GearPoses=28;
    readonly Canvas[] gears=new Canvas[GearPoses];
    static readonly string[] gearInk={"33201b","402820","472c22","5b3925","664028","70462b"},gearRim={"","","","7d5833","8b6138","9a6b3d"};

    // One picture for every second frame gives the same sixteen seconds for a turn as the wheel outside.
    void PitGear(Canvas img,int f)
    {
        int pose=f/2%GearPoses;
        var gear=gears[pose]??=BakeGear(pose/(float)GearPoses);
        img.BlendRect(gear,new(new(-GearReach,-GearReach),gear.GetSize()),new(GearX-GearReach+View.Left,GearY-GearReach+View.Top));
        TurningShaft(img,f/2/(GearPoses*7f));
    }
    // Drawn with the light of the plate: flat tones that fall off to the lower right, and one lit line on the rim.
    static Canvas BakeGear(float part)
    {
        var g=new Canvas(2*GearReach,2*GearReach,GearReach,GearReach);
        float turn=(part-.98f)*MathF.Tau/7;
        for(int y=-GearReach;y<GearReach;y++)for(int x=-GearReach;x<Math.Min(GearReach,640-GearX);x++){
            float v=y-.2f,r=MathF.Sqrt(x*x+v*v);
            if(r>=GearReach-1 || x+GearX<554 || Shaft(x,y))continue;
            float angle=MathF.Atan2(v,x)-turn,light=r<1?0:(-.75f*x-.5f*v)/r;
            int tone=light>.62f?5:light>.46f?4:light>.02f?3:light>-.3f?2:light>-.62f?1:0;
            string ink=r<38?"100e17":"07070e";
            // Distance from the middle line of the nearest spoke, and from the nearest tooth.
            float spoke=MathF.IEEERemainder(angle,MathF.Tau/7),tooth=MathF.IEEERemainder(angle-MathF.Tau/28,MathF.Tau/14);
            float beside=MathF.Abs(MathF.Sin(spoke)*r);
            bool rim=r is >=37 and <43.6f,cog=r is >=43 and <47.6f && MathF.Abs(tooth)*r<5;
            if(cog)ink=gearInk[Math.Max(0,tone-(tooth*r>3.4f && light<.5f?1:0))];
            if(rim){
                ink=r>41 && r<42.6f && tone>2?gearRim[tone]:gearInk[tone];
                // The rim is built of curved pieces. A dark joint parts them.
                if(MathF.Abs(MathF.IEEERemainder(angle-MathF.Tau/14,MathF.Tau/7))*r<.6f && r<42)ink="2a1a1a";
            }
            if(r<41.6f && beside<2.9f && (r<40.4f || beside<2)){
                // The spokes are let into the rim, with a dark gap around each end.
                bool end=r>36 && (beside>1.9f || r>40.4f);
                if(end)ink="171018";
                else if(beside<1.9f)ink=gearInk[Math.Clamp(3+(int)MathF.Round(light*r/19),1,5)];
            }
            else if(r<44.2f && r>=43.6f && !cog)ink="0f0b14";
            var c=Canvas.Ink(ink);
            // The pier beside the pit keeps its shade.
            g.SetPixel(x,y,x+GearX<561?new(c.R*.48f,c.G*.5f,c.B*.56f):c);
        }
        return g;
    }
    // The shaft, its two iron bands and the iron cap lie before the wheel.
    static bool Shaft(int x,int y)=>x>=-4 && y is >=-7 and <=7 || x is >=4 and <10 or >=26 && y is >=-9 and <=8 || x is >=-6 and <-4 && y is >=-3 and <=3;
    // Nails and seams roll over the shaft while it turns.
    static void TurningShaft(Canvas img,float turn)
    {
        int left=GearX+View.Left,middle=GearY+View.Top;
        foreach(int band in new[]{4,26})img.FillRect(new(left+band+3,middle,1,1),Canvas.Ink("282531"));
        for(int k=0;k<7;k++){
            float angle=(turn+k/7f)*MathF.Tau;
            if(MathF.Sin(angle)<.15f)continue;
            int y=middle-(int)MathF.Round(6.4f*MathF.Cos(angle));
            for(int x=-3;x<36;x++){
                if(x is >=4 and <10 or >=26 and <32)continue;
                if((x+k*5)%13<9)img.SetPixel(left+x,y,img.GetPixel(left+x,y).Darkened(.34f));
            }
            if(k%7==0 || k==3)foreach(int band in new[]{4,26})img.FillRect(new(left+band+3,y,1,1),Canvas.Ink(y<middle-1?"a08c7c":"7a675e"));
        }
    }
}
