using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawCourt(ThirdTrial t,Foe[] foes)
    {
        var king=foes[0];
        if(t.Azhar){
            Ring(new(240,145),40,t.Light>0?"fff8b0":"cc8952");
            Oval(240,146,13,7,"2f1a2a");Oval(240,145,11,6,"c08138");Oval(240,144,8,4,"fbd37e");Oval(239,143,4,2,"fffbc3");
            frame.Glow(240,145,52,36,Canvas.Ink("ffd27a"),t.Light>0?.7f:.3f);
            if(t.Chant>0){
                Box(167,Foot(235),146,7,"371d3e");Box(169,Foot(237),(int)(142*t.Chant/4.5f),3,"d285ea");
                for(int j=0;j<8;j++)Diamond(175+j*18,228,"ffb777");
            }
            // Before the first aim the target still lies at the origin.
            if(t.Clock<1.95f && t.Light<=0 && t.Target!=default){
                int a=(int)t.Target.X,b=(int)t.Target.Y;
                Ring(t.Target,31,"e28e62");
                Oval(a,b,22,8,"2a1628");
                int reach=Math.Clamp((int)(t.Clock*11),2,18);
                for(int j=-2;j<=2;j++){
                    int h=reach-Math.Abs(j)*2;
                    if(h<2)continue;
                    Box(a+8*j-3,b-h,7,h+3,"2a1628");Box(a+8*j-2,b-h+1,5,h+1,"885479");Box(a+8*j-2,b-h+1,2,h,"c489ae");
                }
            }
        }
        string glow=t.Light>0?"fff6b4":t.Chant>0?"e588ff":"";
        if(t.Azhar)for(int i=1;i<=t.Cap;i++)
            Form("coffin"+glow,20,52,g=>ThirdGuardians.Coffin(g,glow)).Show(frame,(int)t.Tomb(i).X,(int)t.Tomb(i).Y,18);
        if(t.Azhar && t.Light>0){
            int u=(int)king.Enemy.X,v=(int)king.Enemy.Y;
            Stroke(240,145,u,v,6,"e0a24c");Stroke(240,145,u,v,2,"fff8b0");
        }
        void Retainers(bool behind)
        {
            for(int i=1;i<=t.Cap;i++){
                var f=foes[i];
                if(f.Life<=0 || f.Enemy.Y<king.Enemy.Y!=behind)continue;
                int x=(int)f.Enemy.X,y=(int)f.Enemy.Y,step=t.Light>0?0:(int)(clock*2.5+i)%2,role=(int)t.Role(i) switch{(int)ThirdTrial.Retainer.Soldier=>1,(int)ThirdTrial.Retainer.Priest=>2,_=>0};
                string wrap=f.Flash>0?ThirdGuardians.Hurt:t.Light>0?"35242f 5c4438 8a6a50 a78264 c9a583":ThirdGuardians.Wrap;
                if(f.Attack<.5f && t.Light<=0)Ring(f.Enemy,38,"ea8156");
                Form($"mummy{role}{step}{wrap}",26,58,g=>ThirdGuardians.Mummy(g,wrap,role,step)).Show(frame,x,y,12);
            }
        }
        Retainers(true);
        if(t.Executioner){
            bool strike=king.Attack>0,hurt=king.Flash>0;
            if(strike)Ring(king.Enemy,78,"ff9f6a");
            Form($"court{strike}{hurt}",58,108,g=>ThirdGuardians.Executioner(g,hurt,strike)).Show(frame,(int)king.Enemy.X,(int)king.Enemy.Y,26);
        }else{
            for(int i=0;i<t.Doubles;i++)Pharaoh(t.Shadow(i),true);
            Pharaoh(king.Enemy,false);
        }
        Retainers(false);
        void Pharaoh(V p,bool shadow)
        {
            bool hurt=king.Flash>0 && !shadow,cracked=t.CourtPhase==2;
            int x=(int)p.X,y=(int)p.Y,lift=t.CourtPhase==1?14+(int)(4*Math.Sin(clock*3)):0;
            string gold=shadow?ThirdGuardians.Dusk:hurt?ThirdGuardians.Hurt:ThirdGuardians.Gold;
            string cloth=shadow?"1c1430 34234f 53397a 7a5aa3 b394cc":ThirdGuardians.Lapis;
            Form($"king{shadow}{hurt}{cracked}",42,100,g=>ThirdGuardians.Pharaoh(g,gold,cloth,cracked)).Show(frame,x,y,30,lift);
            if(t.Window==0)Ring(new(x,y-lift-36),46,"b76cab");
        }
    }
}
