using Godot;
using System;

// The beat under the Peaks, the hammers of Ironhaven, and thirteen picks.
public partial class Room
{
    AudioStreamPlayer beatVoice,pickVoice;
    AudioStreamWav beatSound,lonePick,crewPicks,hammerSound;
    long lastBeat=-1;
    static AudioStreamWav OneShot(float seconds,Action<float[]> fill)
    {
        var samples=new float[(int)(SoundRate*seconds)];
        fill(samples);
        byte[] pcm=new byte[samples.Length*2];
        for(int i=0;i<samples.Length;i++){
            short sample=(short)(Math.Clamp(samples[i],-1,1)*short.MaxValue);
            pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=SoundRate,Data=pcm};
    }
    static void Ring(float[] samples,float at,float pitch,float gain,float fade)
    {
        int from=(int)(at*SoundRate);
        for(int i=0;i<SoundRate/2 && from+i<samples.Length;i++){
            float t=i/(float)SoundRate;
            samples[from+i]+=gain*MathF.Min(1,t*900)*MathF.Exp(-t*fade)*(MathF.Sin(t*pitch*MathF.Tau)+.6f*MathF.Sin(t*pitch*2.76f*MathF.Tau)+.3f*MathF.Sin(t*pitch*5.4f*MathF.Tau));
        }
    }
    static void Thump(float[] samples,float at,float gain)
    {
        int from=(int)(at*SoundRate);
        float turn=0;
        for(int i=0;i<SoundRate/2 && from+i<samples.Length;i++){
            float t=i/(float)SoundRate;
            turn+=(42+30*MathF.Exp(-t*22))/SoundRate;
            samples[from+i]+=gain*MathF.Min(1,t*120)*MathF.Exp(-t*11)*(MathF.Sin(turn*MathF.Tau)+.35f*MathF.Sin(turn*2*MathF.Tau));
        }
    }
    /// <summary>Plays one beat each time the light swells. The deeper, the louder.</summary>
    void HearBeat(string area)
    {
        long beat=(long)(clock/visit.BeatSeconds);
        if(beat==lastBeat)return;
        bool follows=beat==lastBeat+1;
        lastBeat=beat;
        if(!follows || titleActive)return;
        if(beatVoice==null){
            beatVoice=new AudioStreamPlayer{Bus="Effects"};pickVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(beatVoice);AddChild(pickVoice);
            beatSound=OneShot(.95f,s=>{Thump(s,0,.62f);Thump(s,.3f,.36f);});
            lonePick=OneShot(1.2f,s=>Ring(s,.62f,1180,.13f,16));
            // Twelve picks fall together, more or less. One comes after them.
            crewPicks=OneShot(1.5f,s=>{for(int i=0;i<12;i++)Ring(s,.03f+i*37%12*.011f,980+i*61%340,.035f,18);Ring(s,.68f,1180,.12f,16);});
            hammerSound=OneShot(.6f,s=>{Ring(s,.02f,740,.1f,9);Ring(s,.05f,910,.045f,10);});
        }
        float near=area=="pass"?Math.Clamp((visit.Feet.X-300)/900,.02f,.5f):area=="ironhaven"?.4f:area=="mines"?.6f:.62f+.12f*Visit.Depth(area);
        beatVoice.Stream=beatSound;beatVoice.VolumeDb=Mathf.LinearToDb(near);beatVoice.Play();
        bool quiet=visit.MinesQuiet;
        var other=area=="ironhaven"?hammerSound:area is "mines" or "mines/0" or "mines/1" && beat%2==0?quiet?lonePick:crewPicks:null;
        if(other==null)return;
        pickVoice.Stream=other;pickVoice.VolumeDb=area=="mines"?-8:-4;pickVoice.Play();
    }
}
