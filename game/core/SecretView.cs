using Godot;
using System;

public partial class Room
{
    partial void SecretDetails()
    {
        if(visit.Challenge is not SecretTrial)return;
        if(visit.Challenge is Bout bout){DrawBout(bout);return;}
        string hue=visit.Temple.Door switch{"burrow"=>"a4644b","thorncourt"=>"ad4567","blackwake"=>"2e8876",
            "crucible"=>"d76430","armory"=>"7b88a9","khepra"=>"9369a2",_=>"4798ba"};
        DressSecret();
        if(visit.Temple.Door!="armory")SecretLife();
        if(visit.Challenge is SecretTrial {Mechanism:true} mechanism)SecretPost(mechanism);
        if(visit.Challenge is not SecretTrial trial)return;
        var foes=visit.Hero.Fight.Foes;
        // The ring lies on the exact ground that the blow will hit. It fills up, then it lands.
        for(int i=0;i<foes.Length;i++)if(foes[i].Life>0 && trial.Warning(i) is >0 and var full){
            var mark=trial.Mark(i);
            string tone=foes[i].Attack>SecretTrial.Settled?"ffb950":clock%.12f<.06f?"fffbe0":"ff6a3c";
            Ring(mark,trial.Reach,"481833");Ring(mark,trial.Reach-1,tone);Ring(mark,trial.Reach*full,tone);
        }
        for(int i=0;i<foes.Length;i++){
            var foe=foes[i];
            if(foe.Life<=0)continue;
            int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
            Sentinel(x,y,hue,foe.Flash>0,visit.Chamber.Gear!="",trial.Striking(i));
            if(trial.Dazed(i))Stunned(x,y-44);
        }
    }
    // Dazed: three sparks circle the head.
    void Stunned(int x,int y)
    {
        for(int i=0;i<3;i++){
            float turn=clock*6+i*MathF.Tau/3;
            int a=(int)(x+11*MathF.Cos(turn)),b=y+(int)(4*MathF.Sin(turn));
            Box(a-2,b-1,5,3,"5a3428");Box(a-1,b-2,3,5,"5a3428");Box(a-1,b,3,1,"ffe482");Box(a,b-1,1,3,"fffbe0");
        }
    }
}
