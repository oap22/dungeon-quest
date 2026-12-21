using System;
using Frost=ThirdTrial.Frost;
using V=System.Numerics.Vector2;

public partial class Room
{
    void DrawWinter(ThirdTrial t,Foe foe)
    {
        float progress=Math.Clamp(t.Clock/t.Duration,0,1);
        bool blizzard=t.Move==Frost.Whiteout;
        bool air=t.Move is Frost.Dive or Frost.Hail or Frost.Run;
        for(int a=Arena.Left+1;a<Arena.Right-3;a+=7)for(int b=Arena.Top+1;b<Arena.Bottom-1;b+=7){
            if(!t.Frozen(new(a,b)))continue;
            Box(a,b,blizzard?2:progress>.8f?5:3,blizzard?1:2,blizzard?"6798b4":progress>.8f?"fff1af":"f28e70");
        }
        Fires(true);Pillars(true);
        int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
        bool hurt=foe.Flash>0,open=t.Window>0;
        string pose=air?"fly":t.Move is Frost.Fall or Frost.Exhausted?"down":t.Move==Frost.Bite && progress>.35f?"bite":"stand";
        int beat=(int)(clock*9)%8,flap=pose=="fly"?(int)(17*Math.Sin(beat*Math.PI/4)):0,tier=t.Tier;
        Form($"dragon{pose}{flap}{hurt}{open}{tier}",98,130,g=>ThirdGuardians.Dragon(g,hurt,pose,flap,tier,open)).Show(frame,x,y,46,air?34+flap/5:0);
        Fires(false);Pillars(false);
        // The warm circles are the only shelter, so nothing may cover them.
        for(int i=0;i<4;i++)if(t.Lit[i])Ring(ThirdTrial.Fires[i],43,"ffc463");
        void Fires(bool behind)
        {
            for(int i=0;i<4;i++){
                var p=ThirdTrial.Fires[i];
                if(p.Y<foe.Enemy.Y!=behind)continue;
                int a=(int)p.X,b=(int)p.Y;
                Form("fires",20,32,ThirdGuardians.Brazier).Show(frame,a,b,15);
                if(!t.Lit[i])continue;
                frame.Glow(a,b-6,56,40,Canvas.Ink("ff9a48"),.55f);
                // Each tongue narrows to a point.
                for(int layer=0;layer<3;layer++)for(int k=-2;k<=2;k++){
                    int h=26+(int)(Math.Sin(clock*8+k*1.7)*5)-Math.Abs(k)*6-layer*8,lean=(int)(Math.Sin(clock*5+k)*2);
                    for(int j=0;j<h;j++){
                        int w=Math.Max(0,(4-layer)*(h-j)/h);
                        Box(a+k*(5-layer)-w+lean*j/h,b-23-j,2*w+1,1,layer==0?"d8502f":layer==1?"f8943d":"ffed8a");
                    }
                }
            }
        }
        void Pillars(bool behind)
        {
            for(int i=0;i<2;i++){
                bool broken=t.Broken[i];
                if(ThirdTrial.Pillars[i].Y<foe.Enemy.Y==behind)
                    Form($"pillar{broken}",30,64,g=>ThirdGuardians.Pillar(g,broken)).Show(frame,(int)ThirdTrial.Pillars[i].X,(int)ThirdTrial.Pillars[i].Y,22);
            }
        }
        if(blizzard || t.Move==Frost.Fall){
            for(int j=0;j<150;j++){
                int a=Arena.Left+(int)((j*47+clock*98)%504),b=Arena.Top+(int)((j*19+clock*41)%264);
                if(!t.Warm(new(a,b)))Box(a,b,5,1,"ebffff");
            }
            Box(169,Foot(236),142,5,"182139");Box(170,Foot(237),(int)(140*(1-progress)),3,"9cf0ff");
        }
    }
}
