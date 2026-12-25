using Godot;
using System;

// The few sounds that belong to one weapon.
public partial class Room
{
    AudioStreamPlayer bladeVoice;
    AudioStreamWav answerNote,longThrust,cleanPoint,dawnChord;
    float heardAnswer=9,heardDawn;
    bool heardThrust,heardPrick;

    void HearBlades()
    {
        var hero=visit.Hero;
        string weapon=visit.Gear.Item(Inventory.WeaponSlot);
        float age=hero.Fight?.AnswerAge ?? 9;
        // One clear note. The bigger the blow, the lower the note.
        if(age<heardAnswer && age<.2f)BladeVoice(ref answerNote,1.5f,s=>Tone(s,0,880,.42f,4.5f),-9,1.5f-.25f*Math.Clamp(hero.Fight.Answer,2,4));
        heardAnswer=age;
        bool thrust=hero.Thrusts(weapon);
        if(thrust && !heardThrust)BladeVoice(ref longThrust,.62f,Rush,-5);
        heardThrust=thrust;
        bool prick=hero.Fight!=null && Array.Exists(hero.Fight.Foes,f=>f.Pricked>Encounter.PrickSeconds*.6f);
        if(prick && !heardPrick)BladeVoice(ref cleanPoint,.8f,s=>{Tone(s,0,1175,.2f,10);Tone(s,.05f,1568,.08f,9);},-5);
        heardPrick=prick;
        if(hero.Dawn>heardDawn+.3f)BladeVoice(ref dawnChord,1.7f,s=>{Tone(s,0,523,.17f,2.4f);Tone(s,.05f,659,.15f,2.2f);Tone(s,.1f,784,.14f,2);},-5);
        heardDawn=hero.Dawn;
    }
    void BladeVoice(ref AudioStreamWav sound,float seconds,Action<float[]> fill,float volume,float pitch=1)
    {
        if(titleActive)return;
        if(bladeVoice==null){bladeVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(bladeVoice);}
        if(sound==null){
            const int rate=22050;
            var samples=new float[(int)(rate*seconds)];
            fill(samples);
            var pcm=new byte[samples.Length*2];
            for(int i=0;i<samples.Length;i++)BitConverter.TryWriteBytes(pcm.AsSpan(2*i),(short)(Math.Clamp(samples[i],-1,1)*short.MaxValue));
            sound=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=pcm};
        }
        bladeVoice.Stream=sound;bladeVoice.VolumeDb=volume;bladeVoice.PitchScale=pitch;bladeVoice.Play();
    }
    static void Tone(float[] samples,float at,float pitch,float gain,float fade)
    {
        const int rate=22050;
        int from=(int)(at*rate);
        // Every sample stands alone, so all cores can share them.
        System.Threading.Tasks.Parallel.For(0,(samples.Length-from+2047)/2048,part=>{for(int i=from+part*2048;i<Math.Min(samples.Length,from+part*2048+2048);i++){
            float t=i/(float)rate-at,end=Math.Min(1,(samples.Length-i)/400f);
            samples[i]+=gain*end*Math.Min(1,t*500)*MathF.Exp(-t*fade)*(MathF.Sin(t*pitch*MathF.Tau)+.25f*MathF.Sin(t*pitch*2*MathF.Tau)+.1f*MathF.Sin(t*pitch*3.01f*MathF.Tau));
        }});
    }
    // Air along a blade that goes straight: it starts low and closes high.
    static void Rush(float[] samples)
    {
        var random=new Random(4);
        float low=0,slow=0;
        for(int i=0;i<samples.Length;i++){
            float t=i/(float)samples.Length,open=.06f+.24f*t;
            low+=((float)random.NextDouble()*2-1-low)*open;slow+=(low-slow)*.06f;
            samples[i]=(low-slow)*.7f*MathF.Sin(MathF.PI*MathF.Pow(t,.55f))*(1-t*.3f);
        }
    }
}
