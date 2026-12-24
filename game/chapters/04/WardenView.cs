using System;
using V=System.Numerics.Vector2;

// The fight with the Twin Wardens on the screen. WardenArt has the bodies and the shadow.
public partial class Room
{
    partial void FourthBout(Bout bout){if(bout is TwinWardens two)DrawWardens(two);}
    void DrawWardens(TwinWardens two)
    {
        if(two.Past || two.Beaten && two.After>5)return;
        var state=two.State;float p=two.Part,after=two.After;
        V a=Shaken(two.Warden(0)),b=Shaken(two.Warden(1));
        bool gone=two.Beaten;
        float ends=Math.Clamp((after-1.5f)/1.6f,0,1);
        // The shadow is there before they are, and it stays a little longer.
        float thin=gone?ends:state==TwinWardens.Do.Thin?p:state==TwinWardens.Do.Cross?1:state==TwinWardens.Do.Stand && two.T<.25f && two.Swaps>0?1-two.T*4:0;
        float arms=gone?1-ends:state==TwinWardens.Do.Thin?1-.8f*p:state==TwinWardens.Do.Cross?0:state is TwinWardens.Do.Mourn or TwinWardens.Do.Crash?1:.7f;
        if(!gone || after<3.6f)WardenShadow(a,b,thin,arms,!gone || after<1.5f);
        foreach(var blow in two.Blows){
            if(blow.Kind=="path"){if(!blow.Landed)WardenLane(blow.At,blow.To,blow.Size,blow.Progress,two.Who==1);continue;}
            if(!blow.Landed)MarkGround(blow);
            else if(blow.Age<.22f){
                var cut=blow;
                nearer.Add(()=>{for(int k=0;k<4;k++){V last=default;for(int i=0;i<=22;i++){float t=cut.Angle+two.Sides[0]*(-cut.Half+2*cut.Half*i/22f),r=cut.Size-3-k*8;V q=cut.At+new V(MathF.Cos(t)*r,MathF.Sin(t)*r-12);if(i>0)Streak(last.X,last.Y,q.X,q.Y,k==0?3:1,k==0?"ffffff":"bcd0e0");last=q;}}});
            }
        }
        for(int i=0;i<2;i++){
            int who=i;var foe=two.Warden(who);var at=who==0?a:b;
            bool lies=foe.Life<=0,acts=two.Who==who && !gone;
            int rank=lies?Bestiary.Fallen:state==TwinWardens.Do.Crash?Bestiary.Dazed:two.Alone==who?Bestiary.Alone:acts && state==TwinWardens.Do.Glance?Bestiary.Glances:Bestiary.Keeps;
            int step=two.Walks[who]?(int)(clock*8+who*3)&7:2+((int)(clock*1.6f+who*.5f)&1);
            if(acts && state is TwinWardens.Do.Charge or TwinWardens.Do.Glance or TwinWardens.Do.Sweep)step=8+Math.Min(2,(int)(p*4));
            else if(acts && state is TwinWardens.Do.Run or TwinWardens.Do.Lunge or TwinWardens.Do.Swung)step=11;
            else if(acts && state==TwinWardens.Do.Rest && two.T<.18f)step=12;
            if(lies)step=0;
            float sunk=gone?ends:lies?0:two.Sunk;
            bool hurt=foe.Flash>.09f && !gone && !lies;
            Sorted(at.Y,()=>{
                if(sunk<=0)frame.Contact((int)at.X,(int)at.Y,who==0?20:15,5,.5f);
                if(acts && state is TwinWardens.Do.Run or TwinWardens.Do.Lunge)for(int k=1;k<9;k++){
                    // Dust behind his shield, and light behind her blade.
                    var q=V.Lerp(at,two.Blows.Find(x=>x.Kind=="path")?.At??at,k*.07f);
                    if(who==0)frame.Glow((int)q.X,(int)q.Y-6,12+k,7,Canvas.Ink("c9bda4"),.34f-.03f*k);else Box((int)q.X-6,(int)q.Y-34,12,1,k<4?"ffffff":"9fb8e8");
                }
                DrawWarden(who==0?"Aldric":"Lyra",who==0?at:at-new V(0,Hop(two.Poise)),two.Sides[who],new(step,rank),sunk,hurt);
            });
            if(state==TwinWardens.Do.Crash && !lies && !gone)Stars(at.X,at.Y-74,14);
        }
        if(state==TwinWardens.Do.Crash && two.T<.3f && two.Alone<0)nearer.Add(()=>Burst((int)(a.X+b.X)/2,(int)(a.Y+b.Y)/2-30,1-two.T/.3f,true));
    }
}
