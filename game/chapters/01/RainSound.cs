using Godot;
using System;

// Rain and breathing for the opening. Both are made in code, like the theme.
public partial class Room
{
    AudioStreamPlayer rainVoice,breathVoice,heartVoice;
    float rainLevel,breathLevel,heartLevel;
    const int SoundRate=22050;
    static AudioStreamWav Loop(float[] samples)
    {
        // Fade the end into the start, so the loop has no click.
        int seam=SoundRate/4,length=samples.Length-seam;
        for(int i=0;i<seam;i++){
            float t=i/(float)seam;
            samples[i]=samples[i]*MathF.Sqrt(t)+samples[length+i]*MathF.Sqrt(1-t);
        }
        byte[] pcm=new byte[length*2];
        for(int i=0;i<length;i++){
            short sample=(short)(Math.Clamp(samples[i],-1,1)*short.MaxValue);
            pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=SoundRate,Data=pcm,
            LoopMode=AudioStreamWav.LoopModeEnum.Forward,LoopBegin=0,LoopEnd=length};
    }
    // Work out a long run of samples on every core. No part may need the one before it.
    static float[] Shape(int count,Func<int,float> at)
    {
        var all=new float[count];
        System.Threading.Tasks.Parallel.For(0,(count+4095)/4096,part=>{
            for(int i=part*4096;i<Math.Min(count,part*4096+4096);i++)all[i]=at(i);
        });
        return all;
    }
    static AudioStreamWav RainLoop()
    {
        var random=new Random(7);
        var samples=new float[SoundRate*5];
        float low=0,slow=0;
        for(int i=0;i<samples.Length;i++){
            float white=(float)random.NextDouble()*2-1;
            low+=(white-low)*.2f;slow+=(low-slow)*.02f;
            samples[i]=(low-slow)*.38f;
        }
        // Single drops on stone.
        var drops=new (int At,double Pitch,double Gain)[260];
        for(int n=0;n<260;n++)drops[n]=(random.Next(samples.Length-900),500+random.NextDouble()*1200,.03+random.NextDouble()*.07);
        var fade=new double[800];
        for(int i=0;i<800;i++)fade[i]=Math.Exp(-i/110d);
        var rings=Shape(260*800,k=>{int i=k%800;return (float)(drops[k/800].Gain*Math.Sin(i*drops[k/800].Pitch*Math.Tau/SoundRate)*fade[i]);});
        // Add them one after another, so the sums stay the same.
        for(int n=0;n<260;n++)for(int i=0;i<800;i++)samples[drops[n].At+i]+=rings[n*800+i];
        return Loop(samples);
    }
    // In and out, fast and hard. The breath out is lower and longer.
    static AudioStreamWav BreathLoop()
    {
        var random=new Random(11);
        const float cycle=1.5f;
        var samples=new float[(int)(SoundRate*(cycle*2+.25f))];
        float a=0,b=0;
        var shapes=Shape(samples.Length,i=>{
            float t=i/(float)SoundRate%cycle;
            return t<.55f?MathF.Sin(MathF.PI*t/.55f):t<1.35f?MathF.Sin(MathF.PI*MathF.Pow((t-.55f)/.8f,.6f)):0;
        });
        for(int i=0;i<samples.Length;i++){
            float t=i/(float)SoundRate%cycle,white=(float)random.NextDouble()*2-1;
            bool inward=t<.55f;
            float shape=shapes[i];
            float cut=inward?.24f:.14f;
            a+=(white-a)*cut;b+=(a-b)*(inward?.12f:.05f);
            samples[i]=(a-b)*shape*(inward?1.05f:1.75f);
        }
        return Loop(samples);
    }
    // Three hearts that beat together and seven that do not.
    static AudioStreamWav HeartLoop()
    {
        var samples=new float[(int)(SoundRate*4.25f)];
        // Every heart keeps its own beat, so each sound is made once and laid down many times.
        var made=new System.Collections.Generic.Dictionary<(float,float),float[]>();
        void Thump(float at,float pitch,float gain)
        {
            int from=(int)(at*SoundRate);
            if(!made.TryGetValue((pitch,gain),out var thump))made[(pitch,gain)]=thump=Shape(SoundRate/3,i=>{
                float t=i/(float)SoundRate;
                return gain*MathF.Sin(MathF.Tau*(pitch*t-pitch*.9f*t*t))*MathF.Exp(-t*17)*Math.Min(1,t*220);
            });
            for(int i=0;i<thump.Length && from+i<samples.Length;i++)samples[from+i]+=thump[i];
        }
        for(int beat=0;beat<4;beat++){Thump(beat,62,.42f);Thump(beat+.24f,54,.3f);}
        for(int k=0;k<7;k++){
            float every=.71f+k*.047f;
            for(float t=.09f*k+.05f;t<4;t+=every)Thump(t,70+k*5,.1f);
        }
        return Loop(samples);
    }
    void Weather(float dt)
    {
        float rain=0,breath=0,beats=0;
        if(!titleActive && (visit.Scene==Visit.Beat.Ripple && visit.Time>1.5f || visit.Scene==Visit.Beat.Sink))beats=.9f;
        // The title screen stays quiet.
        if(titleActive)rain=breath=0;
        else if(visit.Vision is {} v){
            rain=v.Raining?.8f:0;
            breath=v.Phase==FirstFight.Move.Black?1:v.Fighting?Math.Clamp(1.1f-v.Fought/9,.18f,1):v.Phase==FirstFight.Move.Still?.18f:0;
            // The rain stops at once, in the middle of a drop.
            if(!v.Raining)rainLevel=breathLevel=0;
        }else if(visit.Under){
            // It breathes. When it holds its breath, there is no sound at all.
            bool held=false,asleep=false;
            Breathing(ref held,ref asleep);
            breath=held || asleep?0:.3f;
            beats=held || asleep?0:.4f;
            if(held)breathLevel=heartLevel=0;
        }else if(visit.Map==Visit.Place.Road && !visit.Restored)rain=.34f+.66f*visit.Gloom;
        else if(visit.Starving && visit.Map is (Visit.Place.Bridge or Visit.Place.Green))rain=.24f;
        SeaBreath(ref breath);
        rainLevel=Toward(rainLevel,rain,dt*.8f);
        breathLevel=Toward(breathLevel,breath,dt*1.2f);
        Play(ref rainVoice,rainLevel,RainLoop,"Rain");
        Rustle(dt);
        Play(ref breathVoice,breathLevel,BreathLoop,"Effects");
        heartLevel=Toward(heartLevel,beats,dt*1.6f);
        Play(ref heartVoice,heartLevel,HeartLoop,"Effects");
    }
    partial void SeaBreath(ref float breath);
    partial void Breathing(ref bool held,ref bool asleep);
    void Play(ref AudioStreamPlayer voice,float level,Func<AudioStreamWav> make,string bus)
    {
        if(level<=.001f){if(voice?.Playing==true)voice.Stop();return;}
        if(voice==null){voice=new AudioStreamPlayer{Stream=make(),Bus=bus};AddChild(voice);}
        voice.VolumeDb=Mathf.LinearToDb(level);
        if(!voice.Playing)voice.Play();
    }
}
