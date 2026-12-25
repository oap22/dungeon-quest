using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using V=System.Numerics.Vector2;

// How the creatures of the Weald and the Peaks step on the ground, and what they leave on it.
static partial class Bestiary
{
    /// <summary>A rank that leaves out the parts that a room draws by itself.</summary>
    internal const int Apart=9;
    /// <summary>Pixels of ground for one full cycle of the legs. The feet of the drawing move just as far.</summary>
    internal static readonly Dictionary<string,float> Strides=new(){
        ["Briarwolf"]=34,["Miner"]=22,["Stonebound"]=26,["Briar Knight"]=32,
        ["Rootling"]=20,["Archer"]=20,["Archer Up"]=20,["Archer High"]=20,["Archer Low"]=20,["Archer Down"]=20};
    /// <summary>Walkers of the secret sites. Their legs keep their own time, and stop when they stop.</summary>
    internal static bool Roams(string name)=>name is "Rat" or "Spider" or "Cave Beetle" or "Snake" or "Thornling" or "Bloom" or "Scorpion" || name.StartsWith("Warden ");
    internal static readonly Image[] Swallowed=new Image[4];
    /// <summary>What goes around a dead star: three stones and the lamp of a miner.</summary>
    internal static Image Falling(int i)
    {
        if(Swallowed[i]!=null)return Swallowed[i];
        var c=new Clay(16,16,8);
        if(i==3){
            c.Line(-1,-6,1,-6,"6f8597");
            c.Plate(Steel,2,-3,-4,3,-4,3,5,-3,5);
            c.Dot(-1,-2,3,5,"e0a451");c.Dot(-1,-2,2,3,"ffe28a");c.Dot(-1,-2,1,1,"fffbe0");
        }else if(i==1)c.Plate(Stone,3,-4,0,-1,-4,4,-2,3,2,-1,4);
        else c.Plate(Stone,2,-4,-1,-1,-4+i/2,4,-1,2,3,-2,3);
        return Swallowed[i]=c.Bake();
    }
}

public partial class Room
{
    sealed class Tread { public V At;public float Walked,Moved,Clock,Turn,Struck=-9; }
    readonly ConditionalWeakTable<Foe,Tread> treads=new();
    Wild WildOf(Foe foe)
    {
        var wilds=(visit.Band as WealdBand)?.Wilds ?? (visit.Challenge as RiverTrial)?.Pack;
        return wilds==null?null:Array.Find(wilds.Pack,w=>w.Body==foe);
    }
    Fiend FiendOf(Foe foe)=>(visit.Challenge as RiverTrial)?.Horde?.Of(foe);
    /// <summary>Seconds since a rootling broke the floor, or a large number.</summary>
    float Climbed(Foe foe)
    {
        if(WildOf(foe) is not {Kind:"Rootling",Buried:false,Copy:null} one)return 9;
        // Light throws it out at once, and then there is no blow to count from.
        return foe.Attack>0?Wilds.Strike-foe.Attack:9;
    }
    partial void Alive(string name,Foe foe,ref Pose pose,int side,ref int sunk)
    {
        if(name=="Rootling"){
            // An arm comes first, then the head, then the rest.
            float age=Climbed(foe);
            if(age<.25f){
                pose=new(10,pose.Rank);
                sunk=age<.08f?30:age<.16f?18:7;
                return;
            }
            // The sword comes halfway down once both boots are out.
            if(age<.36f){pose=new(8,pose.Rank);return;}
        }
        if(name=="Sporecap" && WildOf(foe)!=null && foe.Attack is >0 and <=Wilds.Spent){
            // The lid falls shut.
            float spent=Wilds.Spent-foe.Attack;
            if(spent<.17f)pose=new(spent<.09f?12:13,pose.Rank);
        }
        // The pick comes out of the floor first, and then it goes back to the shoulder.
        if(name=="Miner" && pose.Hit<=0 && FiendOf(foe) is {Open:true} worker && worker.Blow.After*.6f-foe.Attack<.1f)pose=new(13,pose.Rank);
        if(name is "Slime" or "Small Slime" or "Beetle")pose=pose with{Rank=Bestiary.Apart};
        // The nerve strains for as long as the eye burns.
        if(name=="Bat" && pose.Frame==11)pose=pose with{Rank=1+(int)(clock*9)%8};
        // A pick or a fist in the floor holds still, and so do the boots behind it.
        if(name=="Miner" && pose.Hit>0 || name=="Stonebound" && pose.Frame==12)pose=pose with{Stands=true};
        bool walks=Bestiary.Strides.TryGetValue(name,out float stride);
        bool roams=Bestiary.Roams(name);
        bool secret=visit.Challenge is SecretTrial;
        if(!walks && !roams && !secret && name!="Beetle")return;
        if(!treads.TryGetValue(foe,out var tread))
            // Nobody saw it before. A creature in the middle of a blow stands, and any other one walks.
            treads.Add(foe,tread=new(){At=foe.Enemy,Walked=foe.Enemy.X*side+foe.Enemy.Y,Clock=clock,Moved=foe.Attack>0?clock-1:clock,Turn=clock*2.6f});
        float gone=clock-tread.Clock;
        if(gone!=0){
            var way=foe.Enemy-tread.At;
            float far=way.Length();
            // A long jump is a new place and not a step.
            if(far is >.02f and <16){
                tread.Moved=clock;
                tread.Walked+=way.X*side<-Math.Abs(way.Y)*.6f?-far:far;
            }
            tread.Turn+=Math.Clamp(gone,0,.1f)*2.6f/Pulled(foe);
            (tread.At,tread.Clock)=(foe.Enemy,clock);
        }
        // In the secret sites a body comes back from its blow before it stands or walks again.
        if(secret && name!="Rat Bow"){
            if(pose.Hit>0)tread.Struck=clock;
            else if(pose.Frame<8 && clock-tread.Struck is >=0 and <.09f){pose=new(13,pose.Rank,true);return;}
        }
        if(!walks && !roams || pose.Frame>7 || pose.Rank is >=10 and <Bestiary.Carries)return;
        // The copy does not even breathe.
        if(clock-tread.Moved>.1f)pose=pose with{Stands=true,Frame=name=="Rootling"?0:pose.Frame};
        else if(walks)pose=pose with{Frame=(int)MathF.Floor(tread.Walked/stride*8)&7};
    }
    /// <summary>How far out the stones fly around a dead star. 1 is their place at rest.</summary>
    float Pulled(Foe foe)
    {
        if(FiendOf(foe) is not HollowStar star)return 1;
        if(star.Warning)return 1-.45f*star.Ready;
        if(star.Striking)return .55f+.95f*Math.Min(1,star.Swept*3);
        return star.Open?1+.5f*foe.Attack/star.Blow.After:1;
    }
    partial void Around(string name,Foe foe,Pose pose,int side,int x,int y,int lift,bool front)
    {
        if(name=="Beetle" && pose.Rank==Bestiary.Apart && treads.TryGetValue(foe,out var tread)){
            float near=Pulled(foe);
            for(int i=0;i<4;i++){
                float turn=tread.Turn+i*MathF.PI/2,deep=MathF.Sin(turn);
                if(deep>0!=front)continue;
                float a=MathF.Cos(turn)*(30-i)*near;
                int u=x+(int)MathF.Round(a*side),v=y-lift-25+(int)MathF.Round(deep*11*near-a*.16f);
                frame.Contact(u+2,y+(int)(deep*8*near),3,1,.34f);
                frame.BlendRect(Bestiary.Falling(i),new(0,0,16,16),new(u-8,v-8));
            }
        }
        if(name=="Rootling")Burst(foe,x,y,front);
        if(name=="Miner" && front && pose.Frame==13 && FiendOf(foe) is {} lifter){
            // Crumbs of stone drop from the point.
            float age=lifter.Blow.After*.6f-foe.Attack;
            for(int i=0;i<3;i++){
                int a=x+side*(29+i*3-2),b=Math.Min(y,y-7+i%2*3+(int)(420*age*age+30*age));
                Box(a,b+1,2,1,"231c2b");Box(a,b,2,1,i==1?"8a7a92":"5a4c66");
            }
        }
        if(name=="Miner" && front && pose.Hit>0 && FiendOf(foe) is {} miner)
            Chipped(x+side*26,y+1,side,miner.Blow.Strike+miner.Blow.After-foe.Attack,"8a7a92","5a4c66");
    }
    /// <summary>A pick or a fist meets the floor: a short crack, and chips that jump and fall.</summary>
    void Chipped(int x,int y,int side,float age,string lit,string dark)
    {
        if(age is <0 or >.42f)return;
        int far=age<.05f?5:9;
        foreach(var (u,v) in new[]{(1f,.1f),(.7f,.45f),(-.6f,.35f),(.5f,-.35f)}){
            int a=x+(int)(side*u*far*.5f),b=y+(int)(v*far*.4f);
            Stroke(x,y,a,b,1,"17131f");Stroke(a,b,x+(int)(side*u*far),y+(int)(v*far),1,"17131f");
        }
        for(int i=0;i<6;i++){
            float way=(i-1.6f)*side*(17+i%3*6),t=age*(1.25f-i%3*.12f),up=(74+i*29%41)*t-250*t*t;
            if(up<0 && t>.1f)continue;
            int a=x+(int)(way*t*2),b=y-(int)up,s=i%2==0?3:2;
            Box(a,b+1,s,s-1,"231c2b");Box(a,b,s,s-1,dark);Box(a,b,s-1,1,lit);
        }
    }
    /// <summary>The earth that a rootling breaks open. It closes again behind it.</summary>
    void Burst(Foe foe,int x,int y,bool front)
    {
        float age=Climbed(foe);
        if(age>.8f)return;
        float left=age<.3f?1:1-MathF.Floor((age-.3f)/.5f*5)/5;
        if(left<=0)return;
        int wide=(int)(8+8*left),deep=(int)(3+5*left);
        if(!front){
            frame.Contact(x+1,y+1,wide,deep-1,.45f);
            Lip(-1);
            Oval(x,y-1,wide*2/3,deep/2,"21171c");
            return;
        }
        Lip(1);
        for(int i=0;i<9;i++){
            // Clods fly out over the rim and drop.
            float t=age-(i%3)*.03f,way=(i%2*2-1)*(16+i*17%23),up=(62+i*37%43)*t-230*t*t;
            if(t<0 || up<-3)continue;
            int a=x+(int)(way*(.35f+t*1.5f)),b=y-4-(int)up+(i%3-1)*3,s=2+(i%4==0?1:0);
            Box(a,b,s+1,s+1,"21171c");Box(a,b,s,s,i%2==0?"5a4236":"4a3530");Box(a,b,s-1,1,"8a6850");
        }
        void Lip(int half)
        {
            // Broken pieces stand in a ring, and lean outward.
            for(int i=0;i<13;i++){
                float a=i*MathF.Tau/13+.2f;
                if(MathF.Sin(a)>0!=half>0)continue;
                int u=x+(int)(wide*.86f*MathF.Cos(a)),v=y-1+(int)(deep*.8f*MathF.Sin(a)),s=1+(int)((2+i*5%3)*left);
                Oval(u,v,s+2,s,"21171c");Oval(u,v-1,s+1,s-1,"5a4236");Box(u-s,v-s,s+1,1,i%3==0?"8a6850":"7d5c46");
            }
        }
    }
}
