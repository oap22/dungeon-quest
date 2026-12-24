using Godot;
using System;
using V=System.Numerics.Vector2;

// Where the wooden copies stand, the real things beside them, and the knock on a door.
public partial class Room
{
    /// <summary>Show the grain of a copy where the Ember Lantern falls on it.</summary>
    void Grain(string name,Pose pose,int side,int x,int y)
    {
        if(!visit.Progress.Taken.Contains("grove:Ember Lantern"))return;
        float near=1-V.Distance(new(x+cx,y+cy),visit.Feet)/96;
        if(near<=0)return;
        near=Math.Min(1,near*2.2f)*(.85f+.15f*MathF.Sin(clock*6));
        var kind=Bestiary.All[name];
        var body=new Canvas(Model(name,pose,side).Body);
        var ink=Canvas.Ink("ffcf6a");
        for(int j=0;j<kind.Height;j++)for(int i=0;i<kind.Width;i++){
            if((j+(int)(2.4f*MathF.Sin(i*.21f+j*.05f)))%5!=0 || body.GetPixel(i,j).A==0)continue;
            frame.Tint(x-kind.Width/2+i,y-kind.Foot+j,ink,.62f*near);
        }
        frame.Glow(x,y-14,34,26,Canvas.Ink("ff9a3c"),.16f*near);
    }
    void Carved(string name,Pose pose,int side,int x,int y)
    {
        if(x<View.Left-60 || x>View.Right+60 || y<View.Top-20 || y>View.Bottom+90)return;
        Pedestal(name,pose,side,x,y);Grain(name,pose,side,x,y);
    }
    void CopyStands(string area,Action<int,Action> stand)
    {
        foreach(var thing in Visit.RealThings)if(thing.Area==area && !visit.Carries(thing.Name))
            stand((int)thing.At.Y,()=>Real(thing.Name,(int)thing.At.X-cx,(int)thing.At.Y-cy,true));
        // A sleeper takes a breath out every few seconds. All of them do it together.
        var breath=new Pose(visit.CopiesStill?2:(int)(clock*2)&7);
        void Put(string name,V at,int side=1,Pose pose=default)=>stand((int)at.Y,()=>Carved(name,pose,side,(int)at.X-cx,(int)at.Y-cy));
        switch(area){
            case "mossroad":
                Put("Door 0",Visit.DoorTree);
                stand((int)Visit.SignOne.Y,()=>SignPost(Visit.SignOne,false));
                stand((int)Visit.SignTwo.Y,()=>SignPost(Visit.SignTwo,true));
                break;
            case "elderhollow":
                Put("Chair",Visit.ChairSpot-new V(16,0));
                if(visit.CopiesStill)Put("Perfect Chair",Visit.ChairSpot+new V(17,1),-1);
                else Put("Odd Chair",Visit.ChairSpot+new V(18,1),-1);
                break;
            case "deepwood":
                for(int i=0;i<Visit.StreetDoors.Length;i++){var (at,lean)=Visit.StreetDoors[i];Put("Door "+i%3,at,lean<0?-1:1);}
                stand((int)Visit.GuestSpot.Y,GuestSits);
                break;
            case "grove":
                foreach(var (at,row) in Visit.SleeperBeds)Put("Bed "+row,at,at.X<410?1:-1,breath);
                Put("Bed 4",Visit.LastSleeper,1,breath);Put("Empty Bed",Visit.LastBed,-1);
                break;
        }
    }
    // The Guest does what the traveller did half a second ago.
    readonly System.Collections.Generic.Queue<(float When,bool Busy)> watched=new();
    bool guestBusy;
    void GuestSits()
    {
        int x=(int)Visit.GuestSpot.X-cx,y=(int)Visit.GuestSpot.Y-cy;
        watched.Enqueue((clock,visit.Hero.SwingTime>0 || visit.Hero.GuardHeld));
        while(watched.Count>0 && (watched.Peek().When<clock-.5f || watched.Peek().When>clock))guestBusy=watched.Dequeue().Busy;
        var pose=visit.CopiesStill?new Pose(2):guestBusy?new Pose(10):new Pose((int)(clock*4)&7);
        Carved("Guest",pose,-1,x,y);
    }

    Canvas oddLetters;
    /// <summary>A signpost. The forest saw the first one and made the second.</summary>
    void SignPost(V at,bool odd)
    {
        const string words="Elderhollow";
        int x=(int)at.X-cx,y=(int)at.Y-cy,w=Width(words)+14;
        if(x<View.Left-60 || x>View.Right+60)return;
        frame.CastBlock(x-3,y,6,3,24);
        if(odd){
            Stroke(x+1,y,x-2,y-38,5,"241419");Stroke(x+1,y,x-2,y-38,3,"85543a");Stroke(x,y,x-3,y-38,1,"cf9a66");
            Stroke(x-1,y-4,x-9,y,2,"583626");Stroke(x+2,y-4,x+10,y+1,2,"583626");
        }else{Box(x-3,y-40,7,41,"2b1b20");Box(x-2,y-39,5,39,"7a5a44");Box(x-2,y-39,1,39,"b08a66");}
        int top=y-38;
        for(int i=0;i<w;i++){
            // The odd board sags, and its ends are torn instead of cut.
            int sag=odd?(int)(3*MathF.Sin(i*MathF.PI/w)):0,torn=odd && (i<3 || i>w-4)?i*7%5:0;
            Box(x-w/2+i,top+sag+torn-1,1,17-2*torn,"2b1b20");
            Box(x-w/2+i,top+sag+torn,1,15-2*torn,odd?i%9==0?"9a6240":"b0764a":"a98a68");
            Box(x-w/2+i,top+sag+torn,1,1,odd?"f0c98f":"dcc09a");
            if(odd && i%4!=0)Box(x-w/2+i,top+sag+9+(int)(1.5f*MathF.Sin(i*.4f)),1,1,"9a6240");
        }
        if(!odd){
            Box(x-w/2-4,top+3,4,9,"2b1b20");Box(x-w/2-6,top+5,3,5,"a98a68"); // It points west.
            foreach(int a in new[]{x-w/2+2,x+w/2-4})Box(a,top+7,2,2,"4a3a34");
            Label(words,x-Width(words)/2,top+4,"dark");
            return;
        }
        if(oddLetters==null){
            // Some letters are mirrored and some stand on their heads.
            var plain=new Canvas(Width(words)+2,GlyphTall+1);
            PrintOn(plain,words,0,0,"dark");
            oddLetters=new(plain.Image.GetWidth(),GlyphTall+1);
            int from=0;
            for(int i=0;i<words.Length;i++){
                int wide=metrics[words[i]].width;
                for(int b=0;b<=GlyphTall;b++)for(int a=0;a<wide;a++){
                    bool side=i is 0 or 3 or 4 or 9,over=i is 2 or 5 or 10;
                    int v=over?9-b:b;
                    if(v<0 || v>GlyphTall)continue;
                    var ink=plain.GetPixel(from+(side?wide-1-a:a),v);
                    if(ink.A>0)oddLetters.SetPixel(from+a,b,ink);
                }
                from+=wide+1;
            }
        }
        frame.BlendRect(oddLetters,new(0,0,Width(words)+2,GlyphTall+1),new(x-Width(words)/2,top+5));
    }
    /// <summary>A small thing that somebody made with their hands.</summary>
    void Real(string name,int x,int y,bool placed=false)
    {
        if(placed && name!="shoe"){
            // The cup stands on a stump, and the key hangs on a post.
            frame.Contact(x,y,8,3,.5f);
            if(name=="cup"){Box(x-7,y-9,15,10,"241c22");Box(x-6,y-8,13,8,"6b4a3a");Oval(x,y-9,7,3,"241c22");Oval(x,y-9,6,2,"b98c5e");y-=9;}
            else{Box(x-2,y-24,5,25,"241c22");Box(x-1,y-23,3,23,"7d5a44");Box(x-1,y-23,1,23,"b58a64");x+=4;y-=9;}
        }else frame.Contact(x,y,6,2,.45f);
        switch(name){
            case "cup":
                Box(x-4,y-9,9,9,"3a3a48");Box(x+5,y-7,3,5,"3a3a48");Box(x+5,y-6,2,3,"dfe6ee");
                Box(x-3,y-8,7,7,"eef2f6");Box(x-3,y-8,2,7,"ffffff");Box(x+2,y-8,2,7,"b9c4d4");Box(x-3,y-8,7,1,"8d99ab");
                break;
            case "key":
                Oval(x,y-9,4,4,"33261c");Oval(x,y-9,3,3,"e8b64c");Oval(x,y-9,1,1,"33261c");
                Box(x-1,y-6,3,8,"33261c");Box(x,y-6,1,7,"ffe08f");Box(x+1,y-1,3,2,"e8b64c");Box(x+1,y-4,2,1,"e8b64c");
                break;
            default:
                Box(x-6,y-4,13,5,"231a20");Box(x-6,y-9,7,6,"231a20");Box(x-5,y-8,5,7,"8a4a3a");Box(x-5,y-3,11,3,"a35c46");
                Box(x-5,y-8,5,1,"c98468");Box(x-5,y,12,1,"4a2c2a");Box(x+1,y-4,2,1,"efe0c0");
                break;
        }
        if((int)(clock*3+x)%9==0)Box(x+3,y-11,1,3,"ffffff");
    }
    /// <summary>Things set down in a fight, and the copy that has stopped to look.</summary>
    void LaidThings()
    {
        foreach(var (name,at) in visit.Laid)Sorted(at.Y,()=>{
            int ox=visit.Chamber!=null?0:cx,oy=visit.Chamber!=null?0:cy;
            frame.Glow((int)at.X-ox,(int)at.Y-oy-5,20,14,Canvas.Ink("fff1c8"),.3f);
            Real(name,(int)at.X-ox,(int)at.Y-oy);
        });
    }

    AudioStreamPlayer knockVoice;
    int heardKnocks;
    /// <summary>Two knocks with the hand, then the answer from the other side: lower, slower, three times.</summary>
    static AudioStreamWav KnockSound(bool answer)
    {
        var samples=new float[SoundRate*2+SoundRate/2];
        void Hit(float at,float pitch,float gain)
        {
            int from=(int)(at*SoundRate);
            for(int i=0;i<SoundRate/4 && from+i<samples.Length;i++){
                float t=i/(float)SoundRate;
                samples[from+i]+=gain*MathF.Exp(-t*26)*(MathF.Sin(t*pitch*MathF.Tau)+.5f*MathF.Sin(t*pitch*2.7f*MathF.Tau)*MathF.Exp(-t*40));
            }
        }
        Hit(.02f,210,.42f);Hit(.26f,205,.38f);
        if(answer)for(int i=0;i<3;i++)Hit(1.02f+i*.42f,92,.5f);
        byte[] pcm=new byte[samples.Length*2];
        for(int i=0;i<samples.Length;i++){
            short sample=(short)(Math.Clamp(samples[i],-1,1)*short.MaxValue);
            pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=SoundRate,Data=pcm};
    }
    void HearKnocks()
    {
        if(visit.Knocks==heardKnocks)return;
        bool fresh=visit.Knocks>heardKnocks;
        heardKnocks=visit.Knocks;
        if(!fresh)return;
        if(knockVoice==null){knockVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(knockVoice);}
        knockVoice.Stream=KnockSound(!visit.CopiesStill);
        knockVoice.Play();
    }
}
