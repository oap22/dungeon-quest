using System;
using V=System.Numerics.Vector2;

// The fight with the Castellan on the screen. CastellanArt has the coat, the star, the weapons and the hall.
public partial class Room
{
    void DrawTheCastellan(Castellan lord)
    {
        ThroneHall();
        if(lord.Past)return;
        var state=lord.State;float p=lord.Part,after=lord.After;
        V at=Shaken(lord.Body),star=at-new V(0,StarHigh);
        bool gone=lord.Beaten,draws=state==Castellan.Do.Draw && !gone;
        float pull=draws?Math.Min(1,lord.T*1.5f):state==Castellan.Do.Mend?1-p:0;
        if(!gone)foreach(var blow in lord.Blows){
            if(blow.Kind=="path"){
                if(blow.Landed)continue;
                LineUp(blow.At,blow.To,blow.Size,blow.Progress);
            }else if(!blow.Landed)MarkGround(blow,blow.Kind=="star"?"b48cff":"ffa53c");
            else if(blow.Age<.4f){float t=blow.Age/.4f;for(int k=0;k<3;k++)Ring(blow.At,blow.Size*(.35f+.65f*t)-k*5,k==0?"ffffff":blow.Kind=="star"?"9a6cf0":"e8c88a");}
        }
        if(!gone)CastellanRing(star+new V(0,18),104,40,false);
        void Weapon(Castellan.Arm arm)
        {
            bool hurt=arm.Body.Flash>.09f,cracked=arm.Body.Life<=Castellan.Hard-1;
            if(arm.Hold==Castellan.Hold.Broken || gone){
                // The star takes the pieces back when it has rested.
                float lift=state==Castellan.Do.Mend && !gone?p*p:0;
                Sorted(arm.At.Y-6,()=>DrawCastellanArm(arm.Name,V.Lerp(arm.At,at,lift*.4f),arm.Angle*(1-lift),2+60*lift,Bestiary.Broken));
                if(arm.Hold==Castellan.Hold.Broken && arm.T<.35f && !gone)nearer.Add(()=>Burst((int)arm.At.X,(int)arm.At.Y-16,1-arm.T/.35f,true));
            }else if(arm.Hold==Castellan.Hold.Stuck)Sorted(arm.At.Y,()=>{
                StuckCastellanArm(arm.Name,arm.At,cracked,hurt);
                if(arm.T<.25f)for(int i=0;i<9;i++){float a=MathF.PI*(1+i/8f),r=8+70*arm.T;Box((int)(arm.At.X+r*MathF.Cos(a)),(int)(arm.At.Y+r*.5f*MathF.Sin(a)),2,2,"c8b490");}
                // It trembles before it leaves the floor.
                if(arm.Lasts-arm.T<.6f && (int)(arm.T*20)%2==0)frame.Glow((int)arm.At.X,(int)arm.At.Y-20,16,22,Canvas.Ink("b48cff"),.4f);
            });
            else{
                bool behind=arm.Hold is Castellan.Hold.Orbit or Castellan.Hold.Back && arm.At.Y<at.Y;
                Sorted(behind?at.Y-1:Math.Max(arm.At.Y,at.Y+1),()=>{
                    if(arm.Hold==Castellan.Hold.Fly)for(int k=1;k<6;k++){V q=V.Lerp(arm.At,lord.Path.At,k*.06f);frame.Glow((int)q.X,(int)(q.Y-arm.High),14,10,Canvas.Ink("d8c4ff"),.3f-.05f*k);}
                    DrawCastellanArm(arm.Name,arm.At,arm.Angle,arm.High,cracked?Bestiary.Splits:Bestiary.Whole);
                });
            }
        }
        foreach(var arm in lord.Arms)Weapon(arm);
        // In the line-up the ones that wait already look along the line.
        int rank=gone?Bestiary.Empty:draws || state==Castellan.Do.Mend?Bestiary.Draws:Bestiary.Waits;
        int step=2+((int)(clock*1.3f)&1);
        if(!gone && state is Castellan.Do.Spear or Castellan.Do.Axe or Castellan.Do.Shield or Castellan.Do.Line){
            var arm=Array.Find(lord.Arms,a=>a.Hold is Castellan.Hold.Aim or Castellan.Hold.Fly);
            if(arm!=null)step=arm.Hold==Castellan.Hold.Fly?11:8+Math.Min(2,(int)(arm.Part*4));
        }
        bool hurt=lord.Body.Flash>.09f && !gone;
        Sorted(at.Y,()=>DrawCastellan(at,lord.Side,new(gone?0:step,rank),hurt));
        nearer.Add(()=>{
            if(gone){
                // Without its hold on the coat the star falls, and then it goes out.
                float t=Math.Min(1,after/1.2f),small=Math.Clamp((after-1.6f)/1.6f,0,1);
                if(small<1)BlackStar(V.Lerp(star,at-new V(0,46),t*t),13-9*t-3.5f*small,1-t);
                else if(after<3.7f)Ring(at-new V(0,46),(int)(4+50*(after-3.2f)),"b48cff");
                return;
            }
            if(draws)StarPull(star,190,.9f*pull);
            BlackStar(star,13,pull);
            CastellanRing(star+new V(0,18),104,40,true);
        });
    }
}
