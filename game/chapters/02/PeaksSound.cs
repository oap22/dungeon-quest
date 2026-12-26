using Godot;
using System;

// The beat under the Peaks, the hammers of Ironhaven, and thirteen picks.
public partial class Room
{
    AudioStreamPlayer beatVoice,pickVoice;
    Lazy<(AudioStreamWav Beat,AudioStreamWav Lone,AudioStreamWav Crew,AudioStreamWav Hammer)> peakSounds;
    long lastBeat=-1;
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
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
    /// <summary>A soft bell. The start and the end are round and the high part is small, so it never stings or clicks.</summary>
    static void Ring(float[] samples,float at,float pitch,float gain,float fade)
    {
        int from=(int)(at*SoundRate);
        for(int i=0;i<SoundRate/2 && from+i<samples.Length;i++){
            float t=i/(float)SoundRate;
            samples[from+i]+=gain*MathF.Min(1,Math.Min(t*110,(.5f-t)*8))*MathF.Exp(-t*fade)*(MathF.Sin(t*pitch*MathF.Tau)+.16f*MathF.Exp(-t*fade)*MathF.Sin(t*pitch*2.76f*MathF.Tau));
        }
    }
    /// <summary>A pick on rock, heard through a wall. Dull and short, with no ring.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    static void Tap(float[] samples,float at,float pitch,float gain)
    {
        int from=(int)(at*SoundRate);
        var random=new Random((int)pitch);
        float grit=0,low=0;
        for(int i=0;i<SoundRate/5 && from+i<samples.Length;i++){
            float t=i/(float)SoundRate;
            grit+=((float)random.NextDouble()*2-1-grit)*.12f;low+=(grit-low)*.2f;
            samples[from+i]+=gain*MathF.Min(1,t*250)*(MathF.Exp(-t*42)*MathF.Sin(t*pitch*MathF.Tau)+2.2f*MathF.Exp(-t*60)*low);
        }
    }
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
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
    static (AudioStreamWav Beat,AudioStreamWav Lone,AudioStreamWav Crew,AudioStreamWav Hammer) PeakSounds()=>(
        OneShot(.95f,s=>{Thump(s,0,.62f);Thump(s,.3f,.36f);}),
        OneShot(1.2f,s=>Tap(s,.62f,235,.3f)),
        // Twelve picks fall together, more or less. One comes after them.
        OneShot(1.5f,s=>{for(int i=0;i<12;i++)Tap(s,.03f+i*37%12*.011f,190+i*61%90,.08f);Tap(s,.68f,235,.3f);}),
        // The town hammers in time with the heart. Dull blows on hot iron, no ring.
        OneShot(.4f,s=>Tap(s,.03f,165,.28f)));
    /// <summary>Plays one beat each time the light swells. The deeper, the louder.</summary>
    void HearBeat(string area)
    {
        long beat=(long)(clock/visit.BeatSeconds);
        if(beat==lastBeat)return;
        bool follows=beat==lastBeat+1;
        lastBeat=beat;
        if(titleActive)return;
        // Another thread mixes the sounds, because the first beat comes a moment later.
        if(peakSounds==null){
            var mixed=peakSounds=new(PeakSounds);
            if(art.Eager)art.Soon(()=>_=mixed.Value);
        }
        if(!follows)return;
        if(beatVoice==null){
            beatVoice=new AudioStreamPlayer{Bus="Effects"};pickVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(beatVoice);AddChild(pickVoice);
        }
        var (beatSound,lonePick,crewPicks,hammerSound)=peakSounds.Value;
        float near=area=="pass"?Math.Clamp((visit.Feet.X-300)/900,.02f,.5f):area=="ironhaven"?.4f:area=="mines"?.6f:.62f+.12f*Visit.Depth(area);
        beatVoice.Stream=beatSound;beatVoice.VolumeDb=Mathf.LinearToDb(near);beatVoice.Play();
        bool quiet=visit.MinesQuiet;
        // The picks fall only now and then, so that the heart stays the sound of this place.
        var other=area=="ironhaven"?hammerSound:area is "mines" or "mines/0" or "mines/1" && beat%4==0?quiet?lonePick:crewPicks:null;
        if(other==null)return;
        pickVoice.Stream=other;pickVoice.VolumeDb=area=="mines"?-8:-4;pickVoice.Play();
    }
}
