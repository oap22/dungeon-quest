using Godot;
using System;
using V=System.Numerics.Vector2;

// Puts Aldren's fight on the screen. AldrenArt draws him, his door and the warnings.
public partial class Room
{
    void Aldren(Sanctuary s)
    {
        if(s.Phase==Sanctuary.Move.Quiet){
            if(visit.Progress.SevenDream)LongDoor(240,74,false);else AldrenDoor(2,0);
            if(!visit.Progress.Spring)SpringGem(240,115+(int)(Math.Sin(clock*3)*2));
            return;
        }
        for(int i=0;i<4;i++)if(s.Fallen[i])AldrenRubble(Sanctuary.Pillars[i]);
        if(s.Line is {} line)AldrenScratch(line.From,line.To,line.HalfWidth,line.Open,line.Progress);
        if(s.Dust is {} dust)AldrenSwath(dust.X0,dust.X1,dust.Way,dust.Progress);
        if(s.Shadow is {} shade)AldrenShadow(shade.Center,shade.Radius,shade.Progress);
        if(s.Ward is {} ward)AldrenSwath(ward.X0,ward.X1,ward.Way,ward.Progress);
        float release=s.Phase==Sanctuary.Move.Release?1-s.Time/Sanctuary.ReleaseSeconds:0;
        Aldren(Sanctuary.Body,s.Hands,s.Door,s.Knock,Math.Min(1,release/.6f));
        if(release>0)ReturnSpring((int)Sanctuary.Body.X,(int)Sanctuary.Body.Y,release);
        if(s.Glance<=0)return;
        // Cold sparks: the blade did not bite.
        float age=1-s.Glance/Sanctuary.GlanceSeconds;
        for(int i=0;i<9;i++){
            float a=i*MathF.Tau/9+.3f,far=6+age*(12+i%3*6);
            Box((int)(s.GlancePoint.X+far*MathF.Cos(a)),(int)(s.GlancePoint.Y-14+far*MathF.Sin(a)*.8f),2,2,age<.4f?"f4ffff":"8fb4c8");
        }
    }

    AudioStreamPlayer knock;
    int knocksHeard;
    /// <summary>One low knock on thick wood for each knock on the door.</summary>
    void Knocking()
    {
        if(visit.Shrine is not Sanctuary s || visit.Map!=Visit.Place.Mill){knocksHeard=0;return;}
        if(s.Knocks==knocksHeard)return;
        knocksHeard=s.Knocks;
        if(knock==null){
            var pcm=new byte[SoundRate];
            var random=new Random(3);
            float low=0;
            for(int i=0;i<SoundRate/2;i++){
                float t=i/(float)SoundRate;
                low+=((float)random.NextDouble()*2-1-low)*.08f;
                float wave=MathF.Sin(MathF.Tau*(58+30*MathF.Exp(-t*40))*t)*MathF.Exp(-t*13)+low*2*MathF.Exp(-t*45);
                short sample=(short)(Math.Clamp(wave*.8f,-1,1)*short.MaxValue);
                pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
            }
            knock=new AudioStreamPlayer{Bus="Effects",Stream=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=SoundRate,Data=pcm}};
            AddChild(knock);
        }
        knock.VolumeDb=s.Part==1?-8:-3;
        knock.Play();
    }
}
