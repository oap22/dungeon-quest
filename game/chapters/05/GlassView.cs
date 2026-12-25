using System;
using V=System.Numerics.Vector2;

// The fight with the Perfect Knight on the screen. GlassArt has the body, the mirror and the splinters.
public partial class Room
{
    partial void FifthBout(Bout bout)
    {
        if(bout is PerfectKnight glass)DrawPerfectKnight(glass);
        else if(bout is Castellan lord)DrawTheCastellan(lord);
    }
    void DrawPerfectKnight(PerfectKnight glass)
    {
        var state=glass.State;float p=glass.Part,after=glass.After;
        bool within=state==PerfectKnight.Do.Glass && !glass.Beaten;
        float cracked=glass.Past || !within?1:0;
        GreatMirror(PerfectKnight.Mirror,state==PerfectKnight.Do.Step && !glass.Beaten?Math.Min(1,p*3):cracked);
        if(glass.Past || glass.Beaten && after>5)return;
        if(within){
            // First you see your own back. Then it turns round.
            InTheMirror(glass.Weapon,PerfectKnight.Mirror,p<.45f?.1f:Math.Min(1,.1f+(p-.45f)*2),p>.55f);
            return;
        }
        if(state==PerfectKnight.Do.Step && !glass.Beaten)nearer.Add(()=>GlassBreaks(PerfectKnight.Mirror-new V(0,44),34,p,3));
        bool sings=state==PerfectKnight.Do.Sing && !glass.Beaten;
        V at=glass.Body.Flash>0?Shaken(glass.Body):glass.Place;
        foreach(var blow in glass.Blows){
            if(!blow.Landed)MarkGround(blow);
            else if(blow.Age<.24f)nearer.Add(()=>GlassBlow(glass,blow));
        }
        if(state==PerfectKnight.Do.Fade && !glass.Beaten){
            // It walks through glass that nobody else can see. The far side shows where it comes out.
            nearer.Add(()=>GlassBreaks(at-new V(0,34),22,p,5));
            for(int k=0;k<2;k++)Ring(glass.Step-new V(0,k*22),(int)(6+16*p),"d6eefa");
            if(p>.35f)return;
        }
        int rank=glass.Beaten?Bestiary.Shatters:state==PerfectKnight.Do.Crack?Bestiary.Cracks:glass.Guards?Bestiary.Blocks:Bestiary.Reflects;
        int step=glass.Walks?(int)(clock*8)&7:Bestiary.RestFrame(clock);
        if(sings)step=8+Math.Min(2,(int)(p*4));
        else if(state is PerfectKnight.Do.Dash or PerfectKnight.Do.Swung)step=11;
        else if(state==PerfectKnight.Do.Rest && glass.T<.2f)step=12;
        // A blow that goes down ends low, with the sword over the ground that it cut.
        if(step==11 && state==PerfectKnight.Do.Swung && GlassFalls(glass))step=12;
        int lost=glass.Beaten?after<.5f?3:4:glass.Gone;
        if(sings)GlassSings(at,p);
        if(glass.Beaten && after>2.4f){
            float age=Math.Min(1,(after-2.4f)/1.4f);
            nearer.Add(()=>{if(age<1)GlassBreaks(at-new V(0,30),70,age,11);});
            // Only a little night stays on the floor.
            for(int i=0;i<26;i++){float a=i*2.4f,r=26*MathF.Sqrt(i/26f);Box((int)(at.X+r*MathF.Cos(a)),(int)(at.Y+r*.4f*MathF.Sin(a)),1,1,(i+(int)(clock*4))%5==0?"ffffff":i%2==0?"8ab0e8":"b8a8ff");}
            return;
        }
        bool hurt=glass.Body.Flash>.09f && !glass.Beaten;
        float high=glass.High>0?34*MathF.Sin(MathF.PI*glass.High):0;
        Sorted(at.Y,()=>{
            if(high<=0)GlassCast(glass,at,new(step,Bestiary.GlassRank(rank,lost,glass.Shielded)));
            if(state==PerfectKnight.Do.Dash)for(int k=4;k>0;k--){
                var q=V.Lerp(at,glass.From,k*.09f);
                frame.Glow((int)q.X,(int)q.Y-32,16,32,Canvas.Ink("bfe2ff"),.3f-.06f*k);
            }
            Pose pose=new(step,Bestiary.GlassRank(rank,lost,glass.Shielded));
            if(step>=Bestiary.Rests)RestGlass(glass.Weapon,pose,glass.Side);
            DrawGlassKnight(glass.Weapon,at-new V(0,high),glass.Side,pose,hurt);
        });
        if(sings)nearer.Add(()=>GlassGlint(at-new V(0,high),glass.Glint,p));
        if(glass.Broke<.7f)nearer.Add(()=>GlassBreaks(at+new V(glass.Gone==1?glass.Side*18:0,-36),30,glass.Broke/.7f,glass.Gone));
        if(state==PerfectKnight.Do.Crack && !glass.Beaten)Stars(at.X,at.Y-82,13);
    }
    /// <summary>Whether the blow that has just landed goes down: all of it, or the part of a wide cut that its trail has reached.</summary>
    static bool GlassFalls(PerfectKnight glass)
    {
        foreach(var blow in glass.Blows){
            if(!blow.Landed || blow.Age>=.3f || !(blow.Kind is "cut" or "thrust"))continue;
            if(blow.Shape!=Danger.Form.Fan)return V.Normalize(blow.To-blow.At).Y>.3f;
            if(MathF.Sin(blow.Angle)>.3f)return true;
            float turn=glass.Glint*blow.Half,head=blow.Angle+turn*(2*Math.Min(1,blow.Age/.24f*2.4f)-1);
            return MathF.Sin(blow.Angle+turn)>MathF.Sin(blow.Angle-turn) && MathF.Sin(head)>.15f;
        }
        return false;
    }
    /// <summary>Glass throws a thin shadow, and a patch of light goes through its chest.</summary>
    void GlassCast(PerfectKnight glass,V at,Pose pose)
    {
        string name="Glass "+glass.Weapon;
        if(!Bestiary.All.TryGetValue(name,out var kind))kind=Bestiary.All[name="Glass sword"];
        if(pose.Frame>=Bestiary.Rests)RestGlass(glass.Weapon,pose,glass.Side);
        int x=(int)at.X,y=(int)at.Y;
        frame.Cast(Model(name,pose,glass.Side).Body,new(0,0,kind.Width,kind.Height),new(x-kind.Width/2,y-kind.Foot),kind.Foot,.24f,.5f);
        // The patch leans with the shadow, away from the feet. The belt cuts it once.
        var light=Canvas.Ink("bfe2ff");
        int[] half={1,3,4,0,6,7,5,2};
        for(int row=0;row<half.Length;row++)for(int i=-half[row];half[row]>0 && i<=half[row];i++)
            frame.Tint(x+5+(int)((row+5)*2.3f)+i,y+4+row,light,Math.Abs(i)*2<half[row]?.46f:.24f);
    }
    /// <summary>Bakes one frame in which it stands and breathes, from the frames of its walk.</summary>
    void RestGlass(string weapon,Pose pose,int side)
    {
        string name="Glass "+weapon;
        if(!Bestiary.All.TryGetValue(name,out var kind))kind=Bestiary.All[name="Glass sword"];
        if(beasts.ContainsKey((name,pose,side)))return;
        int beat=pose.Frame-Bestiary.Rests;
        var (moving,crown)=Model(name,pose with {Frame=beat},side);
        // In this frame of the walk both feet are on the ground.
        Canvas sways=new(moving),stands=new(Model(name,pose with {Frame=2},side).Body),rest=new(kind.Width,kind.Height);
        int middle=kind.Width/2,waist=kind.Foot-31,neck=kind.Foot-58,chest=beat is >=1 and <=4?1:0,head=beat is >=2 and <=5?1:0;
        for(int y=0;y<kind.Height;y++)for(int x=0;x<kind.Width;x++){
            // One row is repeated at the waist and one at the neck, so nothing stretches.
            int from=Math.Min(kind.Height-1,y+(y<neck?head:y<waist?chest:0)),way=(x-middle)*side;
            bool boots=from>=kind.Foot-15 && way is >-18 and <20;
            var ink=(boots?stands:sways).GetPixel(x,from);
            if(ink.A>0)rest.SetPixel(x,y,ink);
        }
        beasts[(name,pose,side)]=(rest.Image,crown+head);
    }
    /// <summary>The blow itself: a clean white edge on exactly the ground that was marked.</summary>
    void GlassBlow(PerfectKnight glass,Danger blow)
    {
        float t=blow.Age/.24f;
        if(blow.Shape==Danger.Form.Fan || blow.Shape==Danger.Form.Disc && blow.Kind!="slam"){
            float half=blow.Shape==Danger.Form.Fan?blow.Half:MathF.PI;
            for(int k=0;k<5;k++){
                V last=default;
                int far=(int)(40*Math.Min(1,t*2.4f));
                for(int i=Math.Max(0,far-26+k*4);i<=far;i++){
                    float a=blow.Angle+glass.Glint*(-half+2*half*i/40f),r=blow.Size-2-k*6;
                    V q=blow.At+new V(MathF.Cos(a)*r,MathF.Sin(a)*r-(blow.Shape==Danger.Form.Fan?8:4));
                    if(last!=default)Streak(last.X,last.Y,q.X,q.Y,k==0?3:1,k==0?"ffffff":k<3?"d6eefa":"96c0dc");
                    last=q;
                }
            }
            return;
        }
        if(blow.Kind=="slam"){
            GlassBreaks(blow.At,18,t,2);
            Ring(blow.At,blow.Size*(.5f+.5f*t),"ffffff");Ring(blow.At,blow.Size*(.4f+.4f*t),"96c0dc");
            return;
        }
        if(blow.Kind=="path")return;
        V way=V.Normalize(blow.To-blow.At),side=new(-way.Y,way.X);
        float long1=V.Distance(blow.At,blow.To);
        if(blow.Kind=="frost"){
            for(int i=0;i<34;i++){
                float d=long1*i/34;
                if(d>long1*t*1.6f)break;
                V q=blow.At+way*d+side*(Fleck(i,3)-.5f)*2*(blow.Size-4);
                int h=(int)(8+14*Fleck(i,7)*(1-t));
                for(int j=0;j<h;j++)Box((int)q.X-(h-j)/6,(int)q.Y-j,1+(h-j)/3,1,j>h-4?"ffffff":j%3==0?"96c0dc":"d6eefa");
            }
            return;
        }
        if(blow.Kind=="arrow"){
            V tip=V.Lerp(blow.At,blow.To,Math.Min(1,t*1.2f))-new V(0,24),tail=tip-way*46;
            Streak(tail.X,tail.Y,tip.X,tip.Y,3,"96c0dc");Streak(tail.X,tail.Y,tip.X,tip.Y,1,"ffffff");Diamond((int)tip.X,(int)tip.Y,"ffffff");
            return;
        }
        for(int k=-1;k<=1;k++){
            V a=blow.At+side*k*5-new V(0,18),b=blow.At+way*long1*(k==0?1:.8f)+side*k*3-new V(0,k==0?10:14);
            Streak(a.X,a.Y,b.X,b.Y,k==0?3:1,k==0?"ffffff":"96c0dc");
        }
    }
}
