using Godot;
using System;
using V=System.Numerics.Vector2;

// The puddle that answers late, the second jump and the last scene.
public partial class Room
{
    partial void DrawBelow();
    partial void AgeBelow(float dt);
    AudioStreamPlayer step;
    bool stepped;

    /// <summary>The traveller in the puddle. On the first day it does not do what the traveller does.</summary>
    void PuddleGhost(bool alone,float eyes,float rings)
    {
        int px=(int)Visit.Puddle.X-cx+2,py=(int)Visit.Puddle.Y-cy+1;
        var sheet=outfit.Strip(idle[2],visit.Gear,2,false);
        for(int j=-7;j<=7;j++){
            int half=(int)(37*MathF.Sqrt(1-j*j/64f));
            for(int i=-half;i<=half;i++){
                // The puddle is flat, so the whole traveller fits in it, upside down.
                int row=Outfit.Foot-(int)((j+7)*3.4f);
                var c=Math.Abs(i)<Outfit.Width/2 && row>=0?sheet.GetPixel(i+Outfit.Width/2,row):Colors.Transparent;
                if(c.A>.4f)frame.Tint(px+i,py+j,new Color(c.R*.5f,c.G*.55f,c.B*.75f),alone?.92f:.6f);
                else if(alone)frame.Tint(px+i,py+j,Canvas.Ink("0a0d18"),.55f);
            }
        }
        if(eyes>0)foreach(int d in new[]{-1,1}){frame.Tint(px+d*2,py+4,Canvas.Ink("ffb648"),eyes);frame.Glow(px+d*2,py+4,5,3,Canvas.Ink("ff9a3c"),.5f*eyes);}
        if(rings>0 && rings<1)for(int r=0;r<2;r++){
            float far=rings-r*.18f;
            if(far<=0)continue;
            for(int k=0;k<72;k++){
                float a=k*MathF.Tau/72;
                frame.Tint(px+(int)(MathF.Cos(a)*36*far),py+(int)(MathF.Sin(a)*7*far),Canvas.Ink("e6f6ff"),.9f*(1-rings));
            }
        }
    }
    /// <summary>The traveller at the puddle, in the jump and in the way down.</summary>
    bool PuddleScene()
    {
        int x=(int)visit.Feet.X-cx,y=(int)visit.Feet.Y-cy;
        if(visit.Scene==Visit.Beat.Ripple){
            float t=visit.Time;
            // One jump. The water answers too late.
            int lift=t<.9f?(int)(24*MathF.Sin(t/.9f*MathF.PI)):0;
            PuddleGhost(true,0,0);
            DrawEquipped(x,y-lift);
            return true;
        }
        if(visit.Scene==Visit.Beat.Sink){
            float t=visit.Time/Visit.SinkSeconds;
            PuddleGhost(true,1-t,t);
            var sheet=outfit.Strip(idle[2],visit.Gear,2,false);
            int drop=(int)(t*t*62);
            for(int j=0;j+drop<=Outfit.Foot;j++)for(int i=0;i<Outfit.Width;i++){
                var c=sheet.GetPixel(i,j);
                if(c.A>.4f)frame.Tint(x-Outfit.Width/2+i,y-Outfit.Foot+j+drop,c,1);
            }
            return true;
        }
        if(visit.Progress.Rippled && !visit.Progress.Returned && visit.Progress.Farewell==4)PuddleGhost(true,.5f+.5f*MathF.Sin(clock*1.7f),0);
        else if(visit.Credits)PuddleGhost(false,0,visit.CreditTime%1);
        return false;
    }
    // The puddle from close by. The boots walk out of the picture. The one below them does not.
    void WrongRipple(float t)
    {
        // Everything sits on the coarse pixels of the close figures.
        const int edge=26,size=5;
        string[] water={"0b1626","10202f","162c3e","1e3a4d"},mud={"2e2119","3d2c20","4d3828","604834"};
        void Cell(int x,int y,string hex)=>frame.FillRect(new(x,y,size,size),Canvas.Ink(hex));
        float ring=t<4?(t-1.1f)*150:-99;
        // How far a cell lies from the middle of the crest: 2 crest, 1 slope, -1 trough, 0 still water.
        int Wave(int x,int y)
        {
            if(ring<0)return 0;
            float d=MathF.Sqrt((x-240)*(x-240)+(y-edge)*(y-edge)*2.2f)-ring;
            if(d is <-17 or >12)return 0;
            // The ring is broken where the water is slow to answer.
            float a=MathF.Atan2((y-edge)*1.48f,x-240);
            if(Noise((int)(a*40)+400,(int)t,9)<.27f)return 0;
            return d>5?1:d>-5?2:d>-10?1:-1;
        }
        var sheet=outfit.Strip(idle[2],visit.Gear,2,false);
        for(int y=edge-15*size;y<View.Bottom;y+=size)for(int x=View.Left;x<View.Right;x+=size){
            int bank=edge-size+(int)(Noise(x/size,3,8)*3)*size;
            if(y<bank){
                // Wet earth on this side: flat clods, small stones and a dark damp rim.
                float clod=Noise(x/size,y/size*2,5)*.7f+Noise(x/size+9,y/size,2)*.3f;
                Cell(x,y,y>=bank-size?"1d1719":mud[y>=bank-2*size?0:Math.Clamp((int)(clod*3.4f)+(y<edge-40?1:0),0,3)]);
                int s=Hash(x/size,y/size+40);
                if(s%61==0 && y<bank-3*size && (x-View.Left)/size%3==0 || s%131==0 && y<bank-3*size){Cell(x,y,"77706a");frame.FillRect(new(x,y,size,2),Canvas.Ink("a0988c"));Cell(x+size,y,"544e4e");}
                continue;
            }
            if(y==bank){Cell(x,y,Hash(x/size,5)%3==0?"4e7484":"2f5063");continue;}
            int wave=Wave(x,y);
            float deep=Math.Clamp((y-edge)/250f,0,1),far=Math.Abs(x-240)/320f;
            float light=deep*(1-far*.6f)*2.6f+Noise(x/size+60,y/size*2,14)*1.5f;
            Cell(x,y,wave==2?"8fb6c4":wave==1?"4d7488":wave==-1?"080f1c":water[Math.Clamp((int)light,0,3)]);
            // The one in the water, head down. The ring pushes him aside by whole cells.
            int i=(int)MathF.Floor((x-240)/(float)size)+(wave==2?1:wave==-1?-1:0)+Outfit.Width/2,j=Outfit.Foot-1-(y-edge-4)/size;
            if(y<edge+4 || i<0 || i>=Outfit.Width || j<0)continue;
            var c=sheet.GetPixel(i,j);
            if(c.A<=.4f)continue;
            var shown=new Color(c.R*.42f+.02f,c.G*.46f+.04f,c.B*.6f+.09f);
            if(wave>0)shown=shown.Lerp(Canvas.Ink("a9ccd8"),wave==2?.5f:.22f);
            frame.FillRect(new(x,y,size,size),shown);
        }
        float eyes=Math.Clamp((t-4.7f)/.9f,0,1);
        if(eyes>0){
            // Something looks out of it. EyeRow holds the eyes.
            for(int d=-1;d<=1;d+=2){
                int x=240+(d<0?-10:5),y=edge+4+(Outfit.Foot-1-EyeRow)*size;
                for(int v=0;v<size;v++)for(int u=0;u<size;u++)frame.Tint(x+u,y+v,Canvas.Ink("ffb648"),eyes);
                frame.Glow(x+2,y+2,26,20,Canvas.Ink("ff9a3c"),.75f*eyes);
            }
        }
        // The boots of the traveller, who steps back at last.
        int away=(int)(Math.Clamp((t-2.7f)/1.3f,0,1)*470),step=t is >2.7f and <4?(int)(4*Math.Abs(MathF.Sin(t*9))):0;
        var walk=away>0 && t<4?outfit.Strip(jog[4],visit.Gear,4,true):sheet;
        int pose=away>0 && t<4?(int)(t*24)%24:0;
        for(int y=View.Top;y<edge+6;y++)for(int x=0;x<Outfit.Width*size;x++){
            int j=Outfit.Foot-1-(edge+5-y)/size;
            var c=walk.GetPixel(pose*Outfit.Width+x/size,j);
            if(c.A>.4f)frame.Tint(240-Outfit.Width*size/2+x-away,y-step,c,1);
        }
        frame.Vignette(.5f);
        // A cut, not a fade. Dark at both ends.
        frame.Wash(Colors.Black,Math.Max(Math.Clamp(1-t/.25f,0,1),Math.Clamp((t-6.3f)/.4f,0,1)));
    }
    const int EyeRow=Outfit.Top+8;
    void FarewellShade()
    {
        if(visit.Scene==Visit.Beat.Ripple && visit.Time>1.5f)WrongRipple(visit.Time-1.5f);
        if(visit.Scene==Visit.Beat.Sink)frame.Wash(Colors.Black,Math.Clamp((visit.Time-1.2f)/1,0,1));
        if(visit.Scene==Visit.Beat.Last)frame.Wash(Colors.Black,Math.Clamp(1-visit.Time/1.2f,0,1));
        if(visit.SecondDrawing)SecondDrawing();
        if(visit.LastDark)frame.Fill(Colors.Black);
    }
    Canvas second;
    // The same hand as before. One of you sits by the puddle with Pip. One of you stands on the bridge.
    void SecondDrawing()
    {
        if(second==null){
            second=Sheet(new(112,Head(20),256,170));
            int o=Head(20)-10;
            void Line(int x,int y,int u,int v,int size,string hex)=>Limb(second,x,y,u,v,size,hex);
            void Dot(int x,int y,int w,int h,string hex)=>second.FillRect(new(x,y,w,h),Canvas.Ink(hex));
            void Head2(int x,int y,int r,string hex){for(int k=-r;k<=r;k++){int w=(int)Math.Sqrt(r*r+2-k*k);Dot(x-w,y+k,2*w+1,1,hex);}Dot(x-3,y-1,2,2,"4a2d32");Dot(x+2,y-1,2,2,"4a2d32");}
            // Sun, grass and the lane.
            for(int j=0;j<10;j++){float a=j*.63f;Line(340,50+o,340+(int)(17*Math.Cos(a)),50+o+(int)(17*Math.Sin(a)),1,"e0a03a");}
            Head2(340,50+o,8,"f2c04c");
            for(int j=0;j<4;j++)Line(124,158+o+j*3,356,157+o+j*3,1,j%2==0?"7f9a4a":"93ad58");
            // The bridge, high on the left.
            for(int j=0;j<3;j++)Line(126,118+o+j*2,214,118+o+j*2,1,"8a8794");
            for(int i=0;i<=24;i++){float a=MathF.PI*i/24;Dot(170-(int)(26*MathF.Cos(a)),146+o-(int)(22*MathF.Sin(a)),2,2,"6d6a78");}
            for(int i=0;i<8;i++)Line(128+i*12,109+o,128+i*12,117+o,2,"8a8794");
            Line(126,109+o,214,109+o,2,"8a8794");
            // The one on the bridge wears a warrior's armor and holds a sword and a shield. Pip pressed hard.
            Line(172,86+o,172,104+o,8,"6f7686");Line(172,86+o,172,102+o,4,"aab2c2");
            Line(167,106+o,165,114+o,3,"4c5160");Line(177,106+o,179,114+o,3,"4c5160");
            Line(178,90+o,189,82+o,3,"6f7686");Line(189,84+o,199,62+o,2,"dfe4ee");Line(185,84+o,193,87+o,2,"b9762c");
            for(int k=-7;k<=7;k++)Dot(158-(7-Math.Abs(k))/2-2,96+o+k,9-Math.Abs(k)/2,1,k%7==0?"b9762c":"7a4a34");
            Head2(172,76+o,8,"b9683c");
            // No eyes on this one. Pip rubbed them out.
            Dot(167,73+o,11,5,"b9683c");Line(166,74+o,178,77+o,1,"c98a5c");Line(166,77+o,178,74+o,1,"c98a5c");
            // The puddle, Pip and you.
            for(int k=-6;k<=6;k++){int w=(int)(34*Math.Sqrt(1-k*k/42f));Dot(286-w,154+o+k,2*w,1,Math.Abs(k)>4?"4f82a0":"7fb0c4");}
            Line(256,128+o,256,142+o,7,"8a5a3a");Line(256,143+o,268,147+o,4,"5d3d2c");Head2(256,118+o,8,"b9683c");
            Line(311,132+o,311,143+o,5,"a53c36");Line(311,144+o,301,148+o,3,"555b98");Head2(311,123+o,7,"d08a58");
            Line(262,132+o,275,136+o,2,"8a5a3a");Line(306,134+o,296,137+o,2,"a53c36");
            PrintOn(second,"PIP",322,166+o-18,"dark");
        }
        float t=visit.Time-Visit.DrawingFrom;
        if(t<.35f || visit.Time>Visit.DrawingTo-.25f)return;
        frame.Blend(second);
        if(t>3)Prompt("Look up",Foot(249));
    }
    // One boot on old stone, close by.
    static AudioStreamWav Footstep()
    {
        var random=new Random(5);
        var pcm=new byte[SoundRate*2];
        float low=0,mid=0;
        for(int i=0;i<SoundRate;i++){
            float t=i/(float)SoundRate,white=(float)random.NextDouble()*2-1;
            low+=(white-low)*.05f;mid+=(white-mid)*.25f;
            // The heel, then the sole and some grit.
            float s=low*3.2f*MathF.Exp(-t*38)+(float)Math.Sin(t*Math.Tau*72)*.7f*MathF.Exp(-t*30);
            if(t>.085f)s+=low*2.1f*MathF.Exp(-(t-.085f)*30)+mid*.32f*MathF.Exp(-(t-.085f)*17);
            // A short answer from the empty street.
            if(t>.19f)s+=low*.5f*MathF.Exp(-(t-.19f)*16);
            short sample=(short)(Math.Clamp(s*.9f,-1,1)*short.MaxValue);
            pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=SoundRate,Data=pcm};
    }
    /// <summary>The footstep and the title. Returns true when the story has closed.</summary>
    bool CloseStory()
    {
        if(visit.Scene==Visit.Beat.Last && visit.Time>Visit.DarkAt+.8f && !stepped){
            stepped=true;
            if(step==null){step=new AudioStreamPlayer{Bus="Effects",Stream=Footstep()};AddChild(step);}
            step.Play();
        }
        if(visit.Scene!=Visit.Beat.Last && !visit.Ended)stepped=false;
        if(!visit.Ended)return false;
        // Keep the morning after, so Continue opens a village that is whole again.
        if(rehearsal)rehearsal=false;
        else try{WriteSlot(3,visit.Save());lastSave=null;}
        catch(Exception ex) when(ex is System.IO.IOException or UnauthorizedAccessException or System.IO.InvalidDataException){GD.PushWarning(ex.Message);}
        mill=null;
        OpenTitle();
        return true;
    }
}
