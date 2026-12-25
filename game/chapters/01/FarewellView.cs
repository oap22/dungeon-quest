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

    // A pixel of the traveller counts when it covers more than two fifths of the ground.
    const uint Faint=102;
    static uint Wet(uint p,float red,float green,float blue,float r=0,float g=0,float b=0)
    {
        var c=Canvas.Unpack(p);
        return Canvas.Bits(new Color(c.R*red+r,c.G*green+g,c.B*blue+b));
    }
    /// <summary>The traveller in the puddle. On the first day it does not do what the traveller does.</summary>
    void PuddleGhost(bool alone,float eyes,float rings)
    {
        int px=(int)Visit.Puddle.X-cx+2,py=(int)Visit.Puddle.Y-cy+1;
        var sheet=Canvas.Read(outfit.Strip(idle[2],visit.Gear,2,false));
        uint deep=Canvas.Bits("0a0d18");
        int thick=Canvas.Weight(alone?.92f:.6f),thin=Canvas.Weight(.55f);
        for(int j=-7;j<=7;j++){
            int half=(int)(37*MathF.Sqrt(1-j*j/64f));
            // The puddle is flat, so the whole traveller fits in it, upside down.
            int row=Outfit.Foot-(int)((j+7)*3.4f);
            for(int i=-half;i<=half;i++){
                uint p=Math.Abs(i)<Outfit.Width/2 && row>=0?sheet.Pixels[row*sheet.Width+i+Outfit.Width/2]:0;
                if(p>>24>Faint)frame.Tint(px+i,py+j,Wet(p,.5f,.55f,.75f),thick);
                else if(alone)frame.Tint(px+i,py+j,deep,thin);
            }
        }
        if(eyes>0)foreach(int d in new[]{-1,1}){frame.Tint(px+d*2,py+4,Canvas.Ink("ffb648"),eyes);frame.Glow(px+d*2,py+4,5,3,Canvas.Ink("ff9a3c"),.5f*eyes);}
        if(rings>0 && rings<1)for(int r=0;r<2;r++){
            float far=rings-r*.18f;
            if(far<=0)continue;
            uint foam=Canvas.Bits("e6f6ff");
            int bright=Canvas.Weight(.9f*(1-rings));
            for(int k=0;k<72;k++){
                float a=k*MathF.Tau/72;
                frame.Tint(px+(int)(MathF.Cos(a)*36*far),py+(int)(MathF.Sin(a)*7*far),foam,bright);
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
            var sheet=Canvas.Read(outfit.Strip(idle[2],visit.Gear,2,false));
            int drop=(int)(t*t*62);
            for(int j=0;j+drop<=Outfit.Foot;j++)for(int i=0;i<Outfit.Width;i++){
                uint p=sheet.Pixels[j*sheet.Width+i];
                if(p>>24>Faint)frame.Tint(x-Outfit.Width/2+i,y-Outfit.Foot+j+drop,Canvas.Bits(Canvas.Unpack(p)),256);
            }
            return true;
        }
        if(visit.Progress.Rippled && !visit.Progress.Returned && visit.Progress.Farewell==4)PuddleGhost(true,.5f+.5f*MathF.Sin(clock*1.7f),0);
        else if(visit.Credits)PuddleGhost(false,0,visit.CreditTime%1);
        return false;
    }
    const int RippleEdge=26,RippleSize=5;
    // The water and the wet earth, the same with the still figure in it, and how far each pixel lies from the boots.
    Canvas pool,poolFigure;
    Canvas.Sheet poolSheet;
    uint[] poolInk;
    float[] poolFar,poolTurn;
    void PaintPool()
    {
        pool=new Canvas();
        poolFar=new float[View.Width*View.Height];poolTurn=new float[poolFar.Length];
        var target=pool.Pixels;
        System.Threading.Tasks.Parallel.For(View.Top,View.Bottom,y=>{
            int at=(y-View.Top)*View.Width;
            for(int x=View.Left;x<View.Right;x++,at++){
                float d=poolFar[at]=MathF.Sqrt((x-240)*(x-240)+(y-RippleEdge)*(y-RippleEdge)*2.2f);
                poolTurn[at]=MathF.Sin(d*.3f);
                if(y<RippleEdge+(int)(Noise(x,3,37)*7)){
                    // Wet earth on this side.
                    float mud=Noise(x,y*2,19)*.6f+Noise(x,y*3,5)*.4f,near=Math.Clamp((RippleEdge-y)/40f,0,1);
                    target[at]=Canvas.Bits(new Color(.2f+.2f*mud+.1f*near,.14f+.14f*mud+.07f*near,.09f+.08f*mud));
                    continue;
                }
                float deep=Math.Clamp((y-RippleEdge)/250f,0,1),far=Math.Abs(x-240)/320f,cloud=Noise(x+60,y*3,83);
                float light=.1f+.22f*deep*(1-far*.6f)+.05f*cloud;
                target[at]=Canvas.Bits(new Color(light*.52f,light*.72f,light));
            }
        });
    }
    void PaintPoolFigure(Canvas.Sheet sheet)
    {
        poolSheet=sheet;
        // The one in the water, head down. Zero stands for clear water.
        poolInk=new uint[Outfit.Width*Outfit.Foot];
        for(int j=0;j<Outfit.Foot;j++)for(int i=0;i<Outfit.Width;i++){
            uint p=sheet.Pixels[j*sheet.Width+i];
            if(p>>24>Faint)poolInk[j*Outfit.Width+i]=Wet(p,.42f,.46f,.6f,.02f,.04f,.09f);
        }
        poolFigure??=new Canvas();
        poolFigure.Blit(pool);
        int thick=Canvas.Weight(.94f);
        for(int j=0;j<Outfit.Foot;j++)for(int i=0;i<Outfit.Width;i++)if(poolInk[j*Outfit.Width+i] is not 0 and var ink)
            poolFigure.Shade(240+(i-Outfit.Width/2)*RippleSize,RippleEdge+4+(Outfit.Foot-1-j)*RippleSize,RippleSize,RippleSize,ink,thick);
    }
    // The puddle from close by. The boots walk out of the picture. The one below them does not.
    void WrongRipple(float t)
    {
        const int edge=RippleEdge,size=RippleSize;
        if(pool==null)PaintPool();
        var still=outfit.Strip(idle[2],visit.Gear,2,false);
        var sheet=Canvas.Read(still);
        if(poolSheet!=sheet)PaintPoolFigure(sheet);
        frame.Blit(poolFigure);
        float ring=(t-1.1f)*150;
        // One wave runs out from the boots and bends the figure as it passes.
        if(t<4)System.Threading.Tasks.Parallel.For(edge+4,View.Bottom,y=>{
            const int half=Outfit.Width/2*size+8;
            const float bends=90,shines=23;
            uint foam=Canvas.Bits("dcefff");
            int thick=Canvas.Weight(.94f),j=Outfit.Foot-1-(y-edge-4)/size,line=(y-View.Top)*View.Width;
            uint[] pixels=frame.Pixels,clean=pool.Pixels;
            for(int x=View.Left;x<View.Right;x++){
                int at=line+x-View.Left;
                float away=poolFar[at]-ring;
                // Further off the wave is too weak to move a pixel, except on the line through the middle.
                if(Math.Abs(away)>(x>240-half && x<240+half?bends:shines) && x!=240)continue;
                float wave=MathF.Exp(-away*away/420f);
                int i=(int)MathF.Floor((x-240+7*wave*poolTurn[at])/size)+Outfit.Width/2;
                uint ink=i<0 || i>=Outfit.Width || j<0?0:poolInk[j*Outfit.Width+i],p=clean[at];
                if(ink!=0)p=Canvas.Mix(p,ink,thick);
                if(wave>.3f)p=Canvas.Mix(p,foam,Canvas.Weight(.3f*wave));
                pixels[at]=p;
            }
        });
        float eyes=Math.Clamp((t-4.7f)/.9f,0,1);
        if(eyes>0){
            // Something looks out of it. EyeRow holds the eyes.
            for(int d=-1;d<=1;d+=2){
                int x=240+(d<0?-10:5),y=edge+4+(Outfit.Foot-1-EyeRow)*size;
                frame.Shade(x,y,size,size,Canvas.Bits("ffb648"),Canvas.Weight(eyes));
                frame.Glow(x+2,y+2,26,20,Canvas.Ink("ff9a3c"),.75f*eyes);
            }
        }
        // The boots of the traveller, who steps back at last.
        int gone=(int)(Math.Clamp((t-2.7f)/1.3f,0,1)*470),step=t is >2.7f and <4?(int)(4*Math.Abs(MathF.Sin(t*9))):0;
        bool walks=gone>0 && t<4;
        var walk=walks?Canvas.Read(outfit.Strip(jog[4],visit.Gear,4,true)):sheet;
        int pose=walks?(int)(t*24)%24:0;
        for(int k=0;k<=(edge+5-View.Top)/size;k++)for(int i=0;i<Outfit.Width;i++){
            uint p=walk.Pixels[(Outfit.Foot-1-k)*walk.Width+pose*Outfit.Width+i];
            if(p>>24>Faint)frame.Shade(240-Outfit.Width*size/2+i*size-gone,edge+6-(k+1)*size-step,size,size,Canvas.Bits(Canvas.Unpack(p)),256);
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
            void Dot(int x,int y,int w,int h,string hex)=>second.FillRect(x,y,w,h,Canvas.Bits(hex));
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
        frame.BlendRect(second,SheetPart,SheetPart.Position);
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
