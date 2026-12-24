using Godot;
using System;

public partial class Room
{
    AudioStreamPlayer music;
    bool lastCredits,lastBlessing;
    // Original 16-bar theme. The return uses a single plucked voice before
    // the lower strings and bell descant join it in the credits.
    static AudioStreamWav WillowTheme(bool ensemble)
    {
        const int rate=22050,beat=7350;
        int[] melody={62,66,69,73,71,69, 66,64,62,57,0,0, 59,62,66,69,71,66, 64,61,57,0,0,0,
                      62,66,69,74,73,69, 71,69,66,64,62,59, 57,61,64,67,66,64, 62,0,0,0,0,0,
                      71,74,78,76,74,71, 69,73,76,74,73,69, 67,71,74,73,71,67, 66,64,61,57,0,0,
                      62,64,66,69,73,74, 76,74,71,69,66,64, 62,66,69,64,61,57, 62,0,0,0,0,0};
        int[] bass={38,42,35,33,38,43,33,38,35,33,43,33,38,43,33,38};
        var samples=new float[melody.Length*beat];
        void Pluck(int at,int key,float gain,float decay)
        {
            if(key==0)return;
            double step=Math.Tau*440*Math.Pow(2,(key-69)/12d)/rate;
            for(int i=0;i<beat*6 && at+i<samples.Length;i++){
                double phase=i*step,t=(double)i/rate;
                double tone=Math.Sin(phase)+.22*Math.Sin(phase*2.001)+.12*Math.Sin(phase*3.003);
                samples[at+i]+=(float)(gain*tone*Math.Min(1,t*100)*Math.Exp(-t*decay)*Math.Min(1,(2-t)*4));
            }
        }
        for(int i=0;i<melody.Length;i++){
            Pluck(i*beat,melody[i],.16f,3.7f);
            if(!ensemble)continue;
            if(i%3==0)Pluck(i*beat,bass[i/6]+(i%6==0?0:7),.13f,2);
            if(i%6==2 && melody[i]!=0)Pluck(i*beat,melody[i]+12,.055f,2.6f);
        }
        byte[] pcm=new byte[samples.Length*2];
        for(int i=0;i<samples.Length;i++){
            short sample=(short)(Math.Clamp(samples[i],-1,1)*short.MaxValue);
            pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=pcm};
    }
    void Score()
    {
        bool blessing=visit.Progress.Blessed && visit.Progress.Farewell<5 && !visit.Under && visit.Scene is not (Visit.Beat.Ripple or Visit.Beat.Sink) &&
            !(visit.Progress.Rippled && !visit.Progress.Returned);
        if(visit.Credits==lastCredits && lastBlessing==blessing)return;
        lastCredits=visit.Credits;lastBlessing=blessing;
        if(!blessing){if(!lastCredits && visit.Progress.Farewell!=5)music?.Stop();return;}
        if(music==null){music=new AudioStreamPlayer{Bus="Music"};AddChild(music);}
        music.Stream=WillowTheme(visit.Credits);
        music.Play();
    }
}
