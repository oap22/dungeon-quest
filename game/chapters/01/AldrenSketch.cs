using Godot;
using System;
using V=System.Numerics.Vector2;

// Rough shapes for the fight's playtests. The finished drawing replaces this file.
public partial class Room
{
    void Aldren(Sanctuary s)
    {
        if(s.Phase==Sanctuary.Move.Quiet){
            SketchDoor(s);
            if(!visit.Progress.Spring)SpringGem(240,115+(int)(Math.Sin(clock*3)*2));
            return;
        }
        SketchDoor(s);
        Rubble(s);
        Warnings(s);
        int x=(int)Sanctuary.Body.X,y=(int)Sanctuary.Body.Y;
        float release=s.Phase==Sanctuary.Move.Release?1-s.Time/Sanctuary.ReleaseSeconds:0;
        float bow=s.Phase==Sanctuary.Move.Bow?1-s.Time/Sanctuary.BowSeconds:s.Ending?1:0;
        if(release>0)ReturnSpring(x,y,release);
        if(release>=.48f)return;
        int sink=(int)(bow*10);
        foreach(var hand in s.Hands)if(hand.Grip==Grip.Hold)SketchArm(s,hand,sink);
        Oval(x,y+4,40,9,"10141b");
        for(int j=0;j<44-sink;j++){
            int w=16+j*16/44;
            Box(x-w,y-38+sink+j,w*2,1,"1c2431");Box(x-w+1,y-38+sink+j,w*2-2,1,j%3==0?"7e93a0":"92a6b0");
            for(int k=-3;k<=3;k++)Box(x+k*w/4,y-38+sink+j,1,1,"4d6070");
        }
        Oval(x,y-42+sink,19,12,"1c2431");Oval(x,y-42+sink,18,11,"cfdbe0");
        Oval(x,y-59+sink,9,9,"1c2431");Oval(x,y-59+sink,8,8,"e4ecef");
        for(int j=0;j<6;j++)Box(x-1,y-46+sink+j*7,3,2,"fbf7e2");
        foreach(var hand in s.Hands)if(hand.Grip!=Grip.Hold)SketchArm(s,hand,sink);
        if(s.Vulnerable)foreach(var foe in visit.Hero.Fight.Foes)if(foe.Life>0 && !foe.Below)
            for(int i=0;i<24;i+=1+(int)(clock*6+i)%2)
                Box((int)(foe.Enemy.X+17*Math.Cos(i*Math.Tau/24)),(int)(foe.Enemy.Y+10*Math.Sin(i*Math.Tau/24)),2,1,"ffd25e");
        if(s.Glance>0){
            float age=1-s.Glance/Sanctuary.GlanceSeconds;
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9,far=5+age*14;
                Box((int)(s.GlancePoint.X+far*MathF.Cos(a)),(int)(s.GlancePoint.Y-14+far*MathF.Sin(a)),2,2,"d8f0ff");
            }
        }
    }
    void SketchDoor(Sanctuary s)
    {
        int shake=(int)Math.Round(s.Knock*2*Math.Sin(clock*70));
        Box(192,16,96,66,"262b33");Box(196,18,88,64,"3a4351");
        for(int i=0;i<11;i++)Box(197+i*8+shake,18,1,64,"2a313c");
        int gap=(int)Math.Round(s.Door*5);
        Box(240-gap/2+shake,18,Math.Max(1,gap),64,gap>1?"05060d":"1b2028");
        if(gap>2)frame.Glow(240,54,34,40,Canvas.Ink("6f6ad0"),.18f+.2f*s.Knock);
    }
    void Rubble(Sanctuary s)
    {
        for(int k=0;k<4;k++)if(s.Fallen[k]){
            int x=(int)Sanctuary.Pillars[k].X,y=(int)Sanctuary.Pillars[k].Y;
            for(int i=0;i<15;i++){
                int a=x-20+Hash(i,k+3)%40,b=y-4+Hash(k,i)%11,w=4+Hash(i,i)%6;
                Box(a-1,b-w/2-1,w+2,w+1,"140f18");Box(a,b-w/2,w,w-1,"7b7068");Box(a,b-w/2,w,1,"c0b196");
            }
        }
    }
    void Warnings(Sanctuary s)
    {
        if(s.Line is {} line){
            var way=V.Normalize(line.To-line.From);
            var side=new V(-way.Y,way.X);
            float long_=V.Distance(line.From,line.To);
            void Dots(float off,string ink,int gap,int size){for(float d=0;d<long_;d+=gap){var p=line.From+way*d+side*off;Box((int)p.X,(int)p.Y,size,size,ink);}}
            // Open fingers: five faint scratches. Closed fingers: one path with hard edges.
            if(line.Open)for(int i=-2;i<=2;i++)Dots(i*5,"b9c4d0",7,1);
            else{
                Dots(-line.HalfWidth,"ffbb65",5,2);Dots(line.HalfWidth,"ffbb65",5,2);
                long_*=line.Progress;Dots(0,"ff8959",2,2);
            }
        }
        if(s.Dust is {} dust){
            int a=(int)Math.Min(dust.X0,dust.X1),b=(int)Math.Max(dust.X0,dust.X1);
            for(int y=84;y<224;y+=5){Box(a,y,2,3,"ffbb65");Box(b-1,y,2,3,"ffbb65");}
            for(int i=0;i<70;i++){
                float t=(Hash(i,5)%100/100f+clock*1.3f)%1;
                int x=dust.Way>0?a+(int)((b-a)*t):b-(int)((b-a)*t);
                Box(x,86+Hash(i,9)%134,4,1,dust.Progress>.6f?"ffc882":"a08a70");
            }
        }
        if(s.Shadow is {} shade){
            int r=(int)shade.Radius;
            Oval((int)shade.Center.X,(int)shade.Center.Y,(int)(r*shade.Progress),Math.Max(1,(int)(r*Sanctuary.Shade.Flat*shade.Progress)),"0d0c14");
            for(int i=0;i<60;i++){
                float t=i*MathF.Tau/60;
                Box((int)(shade.Center.X+r*MathF.Cos(t)),(int)(shade.Center.Y+r*Sanctuary.Shade.Flat*MathF.Sin(t)),2,1,"ffbb65");
            }
        }
    }
    void SketchArm(Sanctuary s,AldrenHand hand,int sink)
    {
        int side=hand.Arm%2==0?-1:1,row=hand.Arm/2;
        var from=new V(240+side*14,60+row*5+sink);
        bool hold=hand.Grip==Grip.Hold,broken=hand.Grip==Grip.Broken;
        var to=hold?new V(240+side*(18+row*3),24+row*17):hand.At-new V(0,hand.Height);
        // The top pair bends low, where the sword can reach the forearm.
        var bend=hold?row==0?new V(240+side*38,s.Part==3?88:58):new V(240+side*(44+row*6),46+row*13):
            broken?(from+to)/2+new V(side*10,-4):(from+to)/2+new V(side*16,-34);
        string dark=broken?"39434f":"1c2431",pale=hand.Flash>0?"fff3c8":broken?"66747f":"d5e0e4";
        void Bone(string ink,int size){
            for(int i=0;i<=30;i++){
                float t=i/30f;
                var p=V.Lerp(V.Lerp(from,bend,t),V.Lerp(bend,to,t),t);
                Box((int)p.X-size/2,(int)p.Y-size/2,size,size,ink);
            }
        }
        Bone(dark,8);Bone(pale,6);
        int x=(int)to.X,y=(int)to.Y;
        if(!hold)Oval(x,(int)hand.At.Y+1,10,4,"10141b");
        Oval(x,y,7,5,dark);Oval(x,y,6,4,pale);
        int spread=hand.Grip switch{Grip.Closed or Grip.Pull=>1,Grip.Flat=>6,_=>4},reach=hand.Grip switch{Grip.Closed or Grip.Pull=>8,Grip.Flat=>13,_=>12};
        for(int i=-2;i<=2;i++){
            int down=hold?-1:1;
            Stroke(x+i*2,y,x+i*spread,y+down*(reach-Math.Abs(i)*2),3,dark);
            Stroke(x+i*2,y,x+i*spread,y+down*(reach-Math.Abs(i)*2),1,pale);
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
            knock=new AudioStreamPlayer{Stream=new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=SoundRate,Data=pcm}};
            AddChild(knock);
        }
        knock.VolumeDb=s.Part==1?-8:-3;
        knock.Play();
    }
}
