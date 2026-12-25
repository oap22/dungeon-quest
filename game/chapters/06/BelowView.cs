using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

public partial class UnderPuddle:CountryLayer
{
    // No road leads here. The last chapter has one floor, and Room draws it.
    internal override Image Terrain(Visit visit,Image tree,Image meadow)=>tree;
}

// Under the puddle: dry black glass, seven lights, and a dark village that hangs upside down below the floor.
public partial class Room
{
    const int GlassHeight=1090,GlassTop=View.Top-30;
    Canvas glass;
    readonly Outfit likeness=new();
    readonly Inventory worn=new(){Slots=new string[Inventory.SlotCount]};
    readonly Canvas[] figures=new Canvas[Below.Count*3];
    float underClock;
    partial void AgeBelow(float dt)=>underClock+=visit.Deep?.Blow is {Kind:Blow.Form.Still}?0:dt;

    partial void Breathing(ref bool held,ref bool asleep)
    {
        held=visit.Deep?.Blow is {Kind:Blow.Form.Still};
        asleep=visit.Deep?.Now==Below.Part.Asleep && visit.Deep.Time>6;
    }

    // ---- The floor ----
    static readonly int[] specks={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
    /// <summary>An even pattern from 0 to 1 that breaks an edge without blur.</summary>
    static float Grid(int x,int y)=>(specks[(y&3)*4+(x&3)]+.5f)/16;
    Canvas Glass()
    {
        if(glass!=null)return glass;
        glass=new Canvas(View.Width,GlassHeight,-View.Left,-GlassTop);
        PlantArt();
        var town=Willowbrook();
        var lane=Roadside();
        foreach(string key in new[]{"west","east"})lane.BlendRect(art[key],new(Vector2I.Zero,art[key].GetSize()),Vector2I.Zero);
        for(int y=GlassTop;y<GlassTop+GlassHeight;y++)for(int x=View.Left;x<View.Right;x++){
            float grain=Noise(x,y*3,41)*.6f+Noise(x+90,y*4,13)*.4f;
            float r=.018f+grain*.014f,g=.02f+grain*.016f,b=.038f+grain*.03f;
            // The inn and the bridge hang under the lights. The green hangs under the way in.
            Color under;float show;
            if(y<368){
                int u=x+190,v=Math.Clamp(352-y,0,359);
                // The bridge breaks off stone by stone. Behind them lies the same meadow as beside it.
                if(u is >300 and <390 && v is >150 and <330 && !Standing(u,v)){
                    if(!Loose(ref u,ref v) && u<374)u=746-u;
                }
                under=lane.GetPixel(Math.Clamp(u,0,719),v);
                show=Math.Clamp((368-y)/50f,0,1);
                // The picture is only so large. Its rim sinks into the dark in broken steps.
                float rim=Math.Min(719-x-190,y+7)/40f;
                if(rim<1)show*=Math.Clamp(MathF.Floor(Math.Max(0,rim)*4+Grid(x,y))/4,0,1);
            }
            else{under=town.GetPixel(x+210,Math.Clamp(980-y,0,639));show=Math.Clamp((y-368)/50f,0,1)*Math.Clamp((1000-y)/90f,0,1);}
            float light=under.R*.3f+under.G*.5f+under.B*.2f;
            // Black water could not be this sharp. It is only dim and blue.
            float haze=show*(.62f+.38f*Noise(x,y,67));
            r+=(light*.13f+under.R*.05f)*haze;g+=(light*.15f+under.G*.06f)*haze;b+=(light*.27f+under.B*.05f)*haze;
            glass.SetPixel(x,y,new Color(r,g,b));
        }
        // Long cracks and seams, far apart.
        for(int k=0;k<9;k++){
            float a=60+k*97%430,c=20+k*173%900,way=k*1.9f;
            for(int i=0;i<150;i++){
                a+=MathF.Cos(way)*1.2f;c+=MathF.Sin(way)*.7f;way+=(Noise(i,k*31,9)-.5f)*.5f;
                glass.Tint((int)a,(int)c,Canvas.Ink("aebbe0"),.13f*(1-i/150f));glass.Tint((int)a,(int)c+1,Colors.Black,.4f*(1-i/150f));
            }
        }
        return glass;
    }
    /// <summary>Whether this part of the reflected bridge still has its stone.</summary>
    static bool Standing(int u,int v)
    {
        int course=v/9,j=v%9;
        // Every course ends at a joint of its own. No two neighbours are equally long.
        int end=315+(course%2==0?0:5)+(int)(Noise(course*37+5,11,3)*4.99f)*11;
        if(u<end-11)return true;
        if(u<end)return j<8 && Grid(u,v)>.38f*(u-end+11)/11f+.1f;
        return false;
    }
    /// <summary>A few stones lie in the meadow. Each is the same whole stone, cut from the bridge.</summary>
    static bool Loose(ref int u,ref int v)
    {
        foreach(var (a,b,w) in looseStones){
            int i=u-a,j=v-b;
            if(i<0 || i>=w || j<0 || j>=9 || (i==0 || i==w-1) && j is 0 or 8)continue;
            u=315+(i<w-3?i:16-w+i);v=220+j;
            return true;
        }
        return false;
    }
    static readonly (int,int,int)[] looseStones={(354,268,15),(372,281,11),(357,240,12),(361,222,16),(352,186,13),(372,197,10)};
    /// <summary>One window is lit in the village below. When it sleeps, the others follow.</summary>
    void Windows(Below deep)
    {
        // Places of the windows on the upside-down inn, in floor coordinates.
        var spots=new[]{(293,205),(321,205),(384,205),(412,205),(353,236),(300,240),(406,240)};
        float dawn=deep.Now==Below.Part.Asleep?deep.Time-5:0;
        for(int i=0;i<spots.Length;i++){
            float on=i==0?1:Math.Clamp(dawn-i*.45f,0,1);
            if(on<=0)continue;
            int x=spots[i].Item1-cx,y=spots[i].Item2-cy;
            on*=.86f+.14f*MathF.Sin(clock*2.3f+i);
            frame.Glow(x,y,26,22,Canvas.Ink("ffa64a"),.42f*on);
            for(int j=-5;j<=5;j++)for(int k=-3;k<=3;k++)frame.Tint(x+k,y+j,Canvas.Ink(k==0 || j==0?"7a4a20":"ffc566"),(k==0 || j==0?.4f:.62f)*on);
        }
    }
    void Rim(float amount)
    {
        for(int i=0;i<420;i++){
            float a=i*MathF.Tau/420,sway=Noise(i*3,7,23);
            int x=240+(int)(MathF.Cos(a)*(Below.FloorX+7))-cx,y=150+(int)(MathF.Sin(a)*(Below.FloorY+6))-cy;
            frame.Tint(x,y,Canvas.Ink("8fa3d6"),amount*(.12f+.3f*sway));
        }
    }
    // The lights keep their places as the traveller comes nearer. They spread out like things far away do.
    void FarLight(int i,float near,float glow)
    {
        var to=Below.Station(i)-new V(cx,cy);
        float x=240+(to.X-240)*(.22f+.78f*near),y=near<1?Head(34)+(Below.Station(i).Y-38)*.2f+(to.Y-Head(34)-(Below.Station(i).Y-38)*.2f)*near:to.Y;
        SmallFlame((int)x,(int)y-(int)(14*near),glow,.45f+.55f*near);
    }
    void SmallFlame(int x,int y,float glow,float size)
    {
        if(glow<=.02f)return;
        float flicker=glow*(.84f+.16f*MathF.Sin(clock*7+x));
        frame.Glow(x,y,(int)(30*size),(int)(24*size),Canvas.Ink("ff9a3c"),.7f*flicker);
        int r=size>.8f?2:1;
        for(int j=-r-1;j<=r;j++)for(int k=-r;k<=r;k++)if(k*k+j*j<=r*r+1)frame.Tint(x+k,y+j,Canvas.Ink(k==0 && j is 0 or 1?"fff0c0":"ffb040"),flicker);
        for(int j=0;j<10*size;j++)frame.Tint(x+(int)MathF.Round(MathF.Sin(j*1.7f+clock*3)),y+(int)(16*size)+j*2,Canvas.Ink("e08a3c"),.4f*flicker*(1-j/(10*size)));
    }

    // ---- Seven figures, for the statues and for the half-made shapes ----
    static readonly string[] stone="0c0b15 23253a 3a3d57 565a78 7c819e a9aec4".Split(' '),
        lit="14121c 34313d 5d5560 8b7c78 c0a98f f4dfae".Split(' '),shade="030308 0a0912 12101f 1d1930 2e2849 5b5186".Split(' ');
    const int FigureWidth=120,FigureHeight=150;
    /// <param name="kind">0 stone, 1 a statue with its heart, 2 a half-made shape.</param>
    Canvas Figure(int who,int kind)
    {
        ref var made=ref figures[who*3+kind];
        if(made!=null)return made;
        var g=made=new Canvas(FigureWidth,FigureHeight,FigureWidth/2,FigureHeight-14);
        float s=kind==2?1.55f:1;
        string[] tones=kind==0?stone:kind==1?lit:shade;
        void Part(float x,float y,float u,float v,float a,float b)=>Carve(g,x*s,y*s,u*s,v*s,a*s,b*s,tones);
        void Edge(float x,float y,float u,float v,int tone)
        {
            int n=(int)(Math.Max(Math.Abs(u-x),Math.Abs(v-y))*s)+1;
            for(int i=0;i<=n;i++)g.SetPixel((int)((x+(u-x)*i/n)*s),(int)((y+(v-y)*i/n)*s),Canvas.Ink(tones[tone]));
        }
        if(kind<2){Part(-15,-2,15,-2,4,4);Part(-11,-6,11,-6,3,3);}
        switch(who){
            case Below.Door:
                // Seen from behind. Long arms and long fingers hold a door shut.
                if(kind<2){Part(-13,-12,-13,-58,3,3);Part(13,-12,13,-58,3,3);Part(-13,-60,13,-60,3,3);Edge(0,-56,0,-12,0);}
                Part(0,-8,0,-28,9,7);Part(0,-36,0,-37,4.5f,4);
                foreach(int d in new[]{-1,1})for(int k=0;k<(kind==2?3:2);k++){
                    float hx=d*(9+k*11),hy=-52+k*13;
                    Part(d*6,-30,d*(14+k*7),-34+k*5,3,2.4f);Part(d*(14+k*7),-34+k*5,hx,hy,2.4f,1.8f);
                    for(int f=-2;f<=2;f++){Edge(hx,hy,hx+f*2.6f,hy-9+Math.Abs(f),3);Edge(hx+f*2.6f,hy-9+Math.Abs(f),hx+f*3,hy-14+Math.Abs(f)*2,4);}
                }
                break;
            case Below.Roots:
                // A hollow trunk that sews.
                Part(-3,-6,2,-36,9,7);Part(2,-36,-9,-52,5,2.5f);Part(3,-34,15,-48,4,2);Part(-9,-52,-3,-62,2.3f,1.2f);Part(15,-48,21,-46,2,1);
                for(int j=-22;j<=0;j++)for(int i=-3;i<=3;i++)if(i*i*5+j*j/3f<46)g.SetPixel((int)((-1+i)*s),(int)((-20+j*.6f)*s),Canvas.Ink(tones[0]));
                for(int k=0;k<4;k++){float x=-20+k*12;Part(x,-4,x+5,-9,1.6f,1.6f);Part(x+5,-9,x+10,-3,1.6f,1.4f);}
                break;
            case Below.Heat:
                // A long body wound around something bright.
                for(int k=0;k<34;k++){float a=k*.37f,b=a+.37f,r=17-k*.12f;Part(MathF.Cos(a)*r,-10-k*.92f+MathF.Sin(a)*5,MathF.Cos(b)*r,-10.9f-k*.92f+MathF.Sin(b)*5,4.4f-k*.05f,4.4f-k*.05f);}
                Part(6,-44,14,-52,4.5f,5);Part(14,-52,23,-49,4,2);Edge(12,-56,6,-63,4);Edge(15,-57,13,-65,4);
                break;
            case Below.Arms:
                // A soft head over arms that press down.
                for(int k=-3;k<=3;k++){Part(k*4,-30,k*9,-20+Math.Abs(k)*2,3.4f,2.8f);Part(k*9,-20+Math.Abs(k)*2,k*8,-5,2.8f,2);}
                Part(0,-36,0,-48,11,13);
                foreach(int d in new[]{-1,1}){Part(d*6,-40,d*6.5f,-40,2.6f,2.4f);Edge(d*6-2,-40,d*6+2,-40,0);Edge(d*4,-47,d*9,-49,0);}
                break;
            case Below.Names:
                // Too tall for his own door.
                if(kind<2){Part(-15,-10,-15,-56,2.5f,2.5f);Part(15,-10,15,-56,2.5f,2.5f);Part(-17,-58,17,-58,2.5f,2.5f);}
                Part(-2,-6,-3,-34,8,5);Part(-3,-34,5,-46,5,3.5f);Part(9,-45,11,-44,4,3.6f);
                for(int k=0;k<3;k++)Edge(8+k*3,-49,9+k*3.4f,-55+k,4);
                Part(-6,-32,-13,-18,2.4f,1.8f);Part(1,-36,14,-28,2.4f,1.8f);Part(14,-28,16,-8,1.8f,1.4f);
                break;
            case Below.Ice:
                Part(0,-6,0,-32,13,5);Part(0,-32,0,-40,5,4);Part(0,-47,0,-48,4.4f,4.2f);
                for(int k=-3;k<=3;k++)Edge(k*2,-51,k*3.6f,-62+Math.Abs(k)*2,k%2==0?5:4);
                Part(-5,-37,-9,-24,2.2f,1.8f);Part(5,-37,9,-24,2.2f,1.8f);Part(-9,-24,0,-20,1.8f,1.6f);Part(9,-24,0,-20,1.8f,1.6f);
                break;
            default:
                // The last lock stands with both hands on his sword.
                Part(-5,-5,-4,-22,4,4.5f);Part(5,-5,4,-22,4,4.5f);Part(0,-22,0,-38,7.5f,8.5f);Part(0,-48,0,-49,5,4.8f);
                Edge(-4,-48,4,-48,0);Edge(-4,-47,4,-47,0);Edge(0,-54,0,-60,4);
                Part(-9,-37,-7,-26,3,2.2f);Part(9,-37,7,-26,3,2.2f);Part(-7,-26,0,-26,2.2f,2);Part(7,-26,0,-26,2.2f,2);
                for(int j=0;j<23;j++){Edge(-1,-26+j,1,-26+j,j<2?5:4);g.SetPixel(0,(int)((-26+j)*s),Canvas.Ink(tones[5]));}
                Edge(-6,-28,6,-28,5);
                break;
        }
        return made;
    }
    /// <summary>Draws a figure that comes out of the floor. Up is 0 to 1.</summary>
    void Rising(Canvas figure,int x,int y,float up,float ghost,bool torn,string rim=null)
    {
        int sunk=(int)((1-up)*92);
        for(int j=-FigureHeight+15;j<=6;j++){
            int row=j+sunk;
            if(row>5)break;
            for(int i=-FigureWidth/2;i<FigureWidth/2;i++){
                if(!figure.Has(i,j))continue;
                var c=figure.GetPixel(i,j);
                if(c.A<.3f)continue;
                // A half-made shape has holes where the memory stops.
                if(torn && Noise(i+400,j*2+(int)(underClock*9),9)<.2f+.42f*Math.Clamp((j+46)/50f,0,1))continue;
                frame.Tint(x+i,y+row,c,ghost);
                if(rim!=null && (!figure.Has(i-1,j) || figure.GetPixel(i-1,j).A<.3f))frame.Tint(x+i,y+row,Canvas.Ink(rim),.8f*ghost);
            }
        }
        // The glass under it holds a short, dim copy.
        for(int j=0;j<34;j+=1)for(int i=-FigureWidth/2;i<FigureWidth/2;i++){
            if(!figure.Has(i,-j*2-sunk))continue;
            var c=figure.GetPixel(i,-j*2-sunk);
            if(c.A>.3f)frame.Tint(x+i,y+5+j,c,.2f*ghost*(1-j/34f));
        }
    }
    void Statue(Below deep,int i)
    {
        var at=Below.Station(i);
        int x=(int)at.X-cx,y=(int)at.Y-cy;
        bool given=deep.Given[i],ready=deep.Ready(i);
        float up=deep.Now==Below.Part.Asleep?1:Math.Clamp(deep.Time*.8f-i*.09f,0,1);
        if(up<=0)return;
        frame.Contact(x,y,19,6,.6f*up);
        Rising(Figure(i,given?1:0),x,y,up*up*(3-2*up),1,false);
        if(given){
            float fresh=i==deep.LastGiven?Math.Clamp(1.6f-deep.SinceGiven,0,1):0;
            frame.Glow(x,y-26,40+(int)(fresh*50),40+(int)(fresh*40),Canvas.Ink("ffae4a"),.34f+.12f*MathF.Sin(clock*2.4f+i)+fresh*.5f);
            Heart(x-5,y-30-(int)(1.5f*MathF.Sin(clock*2.4f)),1);
        }else if(ready){
            // An empty place in the stone, the size of a heart.
            Heart(x-5,y-30,0);
        }
    }
    void PlaceMark(Below deep,int i)
    {
        if(!deep.Ready(i) || deep.Time<1.4f)return;
        var at=Below.Place(i);
        int x=(int)at.X-cx,y=(int)at.Y-cy;
        bool here=deep.Holding==i;
        float beat=.5f+.5f*MathF.Sin(clock*3+i);
        const int rx=21,ry=11,n=88;
        float full=deep.Held/Below.HoldSeconds;
        for(int k=0;k<n;k++){
            float a=k*MathF.Tau/n-MathF.PI/2;
            int u=x+(int)MathF.Round(MathF.Cos(a)*rx),v=y+(int)MathF.Round(MathF.Sin(a)*ry);
            if(here && k<full*n){Box(u-1,v-1,3,2,"ffd98a");frame.Tint(u,v+1,Canvas.Ink("ff9a3c"),.8f);}
            else frame.Tint(u,v,Canvas.Ink("ffcf8a"),(here?.7f:.25f+.25f*beat)*(k%4<3?1:.3f));
        }
    }

    // ---- The likeness ----
    void Wardrobe(Below deep)
    {
        // The traveller's own gear falls off it. Under it is the armor from the first fight.
        int back=deep.Returned;
        string weapon=visit.Gear.Item(Inventory.WeaponSlot),shield=visit.Gear.Item(Inventory.ShieldSlot),clothing=visit.Gear.Item(Inventory.ClothingSlot);
        worn.Slots[Inventory.ClothingSlot]=back>=2?"armor":clothing;
        worn.Slots[Inventory.WeaponSlot]=back>=6?"sword":weapon;
        worn.Slots[Inventory.ShieldSlot]=back>=4 && !Inventory.TwoHanded(worn.Slots[Inventory.WeaponSlot])?"shield":shield;
    }
    void Likeness(Below deep)
    {
        Wardrobe(deep);
        var at=deep.You.Enemy;
        int x=(int)MathF.Round(at.X)-cx,y=(int)MathF.Round(at.Y)-cy,d=deep.Facing,pose=(int)(clock*12)%48;
        bool asleep=deep.Now==Below.Part.Asleep;
        float sunk=deep.Sunk,show=1;
        Image sheet;
        if(asleep){
            d=2;
            sheet=likeness.Strip(idle[d],worn,d,false);
            sunk=Math.Clamp((deep.Time-3.4f)/3.2f,0,1);
            show=1-.5f*sunk;
        }else if(deep.Kneeling){
            sheet=likeness.Strip(idle[d],worn,d,false,3);
            sunk=.2f*Math.Clamp(Math.Min(deep.Kneel,Below.KneelSeconds-deep.Kneel)*5,0,1);
        }else if(deep.Swing>0 && deep.Blow!=null){
            likeness.Strip(idle[d],worn,d,false);
            sheet=likeness.Strike(idle,jog,d,false,0,Math.Clamp(.35f+(1-deep.Swing)*.65f,0,1));pose=0;
        }else if(deep.Stepping){sheet=likeness.Strip(jog[d],worn,d,true);pose=(int)(clock*22)%24;}
        else sheet=likeness.Strip(idle[d],worn,d,false,deep.Blow!=null && !deep.ByShape?2:0);
        float rise=deep.Now==Below.Part.You?Math.Clamp(deep.Time/1.3f,0,1):1;
        sunk=Math.Max(sunk,1-rise);
        if(sunk<.9f)frame.Contact(x,y,10,4,.6f*(1-sunk));
        // It leans before it moves.
        float warn=deep.Blow is {Landed:false} b && !deep.ByShape?Math.Clamp(b.Time/.35f,0,1):0;
        float lean=deep.Lean*7*warn;
        var way=deep.Blow!=null?new V(-deep.Blow.Aim.Y,deep.Blow.Aim.X):V.Zero;
        bool face=asleep && deep.Time is >.8f and <3.2f;
        float hurt=deep.You.Flash/.16f;
        frame.Glow(x,y-20,46,44,Canvas.Ink("7f8dff"),.3f*show*(1-sunk));
        int drop=(int)(sunk*54);
        for(int j=0;j<Outfit.Height;j++){
            int row=j+drop;
            if(row>Outfit.Foot+2)break;
            float high=Math.Clamp((Outfit.Foot-j)/44f,0,1);
            int push=(int)MathF.Round(way.X*lean*high);
            for(int i=0;i<Outfit.Width;i++){
                var c=sheet.GetPixel(pose*Outfit.Width+i,j);
                if(c.A<.35f)continue;
                bool skin=c.R>.5f && c.R>c.B*1.25f && c.R>c.G*1.08f && c.G>c.B && j is >Outfit.Top and <Outfit.Top+20 && Math.Abs(i-Outfit.Width/2)<11;
                Color ink;
                if(face)ink=c;
                else if(skin)ink=new Color(.3f,.32f,.45f); // Smooth, where a face should be.
                else{
                    float light=c.R*.3f+c.G*.55f+c.B*.15f;
                    ink=new Color(.03f+c.R*.4f+light*.2f,.04f+c.G*.42f+light*.26f,.1f+c.B*.5f+light*.42f);
                }
                if(hurt>0)ink=ink.Lerp(Canvas.Ink("fff3c8"),.7f*hurt);
                frame.Tint(x-Outfit.Width/2+i+push,y-Outfit.Foot+row,ink,Math.Min(1,c.A*show));
                // A cold edge keeps it clear of the dark floor.
                if(i>0 && sheet.GetPixel(pose*Outfit.Width+i-1,j).A<.35f)frame.Tint(x-Outfit.Width/2+i+push,y-Outfit.Foot+row,Canvas.Ink(face?"ffd9a0":"b9c6ff"),.85f*show);
            }
        }
        if(hurt>0)Burst(x,y-18,hurt,false);
        if(deep.Kneeling)
            for(int k=0;k<14;k++){
                // Its wounds close: the dark runs back into it.
                float t=(clock*.9f+k*.31f)%1,a=k*2.4f;
                frame.Tint(x+(int)(MathF.Cos(a)*(1-t)*30),y-18+(int)(MathF.Sin(a)*(1-t)*20),Canvas.Ink("b7a6ff"),t);
            }
    }

    // ---- What the floor shows ----
    void FloorSigns(Below deep)
    {
        if(deep.Blow is not {} b)return;
        if(b.Kind==Blow.Form.Still)return;
        float ripe=b.Hand!=null?b.Hand.Progress:Math.Clamp(b.Time/b.Warn,0,1),after=b.Landed?Math.Clamp(1-(b.Time-Math.Max(b.Warn,b.ended))/Blow.After,0,1):0;
        string low=b.False?"8d93b8":b.Grab?"b98cff":"ffb370",high=b.False?"b9c0e6":b.Grab?"e34dff":"ff5149";
        for(int y=52;y<250;y+=6)for(int x=48+(y/6%2)*4;x<436;x+=8){
            var p=new V(x,y);
            if(Below.Round(p)!=p || !b.Covers(p))continue;
            int u=x-cx,v=y-cy;
            if(b.Landed || b.Hand!=null && LongReach.Gap(p,b.Hand.From,b.Hand.Palm)<LongReach.HalfWidth && b.Hand.Palm!=b.Hand.From){
                int h=2+(x*7+y*11)%11;
                Box(u,v-h,2,h,b.Grab?"b98cff":"f17743");Box(u,v-h,2,2,"fff1aa");
                continue;
            }
            // Open fingers leave gaps.
            if(b.False && (x/8+y/6)%3==0)continue;
            float show=Math.Clamp(ripe*5,0,1);
            var ink=Canvas.Ink(ripe>.62f && !b.False?high:low);
            for(int i=0;i<4;i++)for(int j=0;j<2;j++)frame.Tint(u+i,v+j,ink,(b.False?.45f:.9f)*show);
        }
        if(b.Kind==Blow.Form.Disc)Oval2(b.At,b.Radius,ripe,high);
        if(b.Kind==Blow.Form.Ring)Oval2(b.At,b.Radius,ripe,"d6f2ff");
        if(after>0)frame.Wash(Canvas.Ink("ffe0b0"),.08f*after);
    }
    void Oval2(V at,float r,float ripe,string ink)
    {
        for(int i=0;i<96;i++){
            float a=i*MathF.Tau/96;
            frame.Tint((int)(at.X+MathF.Cos(a)*r)-cx,(int)(at.Y+MathF.Sin(a)*r)-cy,Canvas.Ink(ink),.35f+.6f*ripe);
        }
    }
    // Two eyes open under the whole floor. They see only what moves.
    void HeldBreath(Below deep)
    {
        if(deep.Blow is not {Kind:Blow.Form.Still} b)return;
        float open=b.Time<b.Warn?Math.Clamp((b.Time-.3f)/(b.Warn-.3f),0,1):Math.Clamp((b.Warn+Blow.Watch+Blow.After-b.Time)/.2f,0,1);
        frame.Wash(Canvas.Ink("04040c"),.35f*open);
        foreach(int d in new[]{-1,1}){
            int x=240+d*74-cx,y=150-cy;
            float look=Math.Clamp((visit.Feet.X-240)/186,-1,1)*13,down=Math.Clamp((visit.Feet.Y-150)/96,-1,1)*6;
            for(int j=-25;j<=25;j++){
                float half=52*MathF.Sqrt(Math.Max(0,1-j*j/(625f*open*open+.01f)));
                for(int i=-(int)half;i<=half;i++){
                    float u=(i-look)/7f,w=(j-down)/21f,iris=(i-look)*(i-look)/420f+(j-down)*(j-down)/420f;
                    var ink=u*u+w*w<1?Canvas.Ink("050308"):iris<1?Canvas.Ink("d59a34").Lerp(Canvas.Ink("5a2f12"),iris):Canvas.Ink("3d3a55");
                    frame.Tint(x+i,y+j,ink,.8f*open);
                }
            }
        }
    }
    void HalfMade(Below deep)
    {
        if(deep.Shape<0)return;
        var at=deep.ShapeAt;
        int x=(int)at.X-cx,y=(int)at.Y-cy;
        float up=deep.ShapeUp,fall=Math.Clamp(deep.ShapeFall/1.2f,0,1);
        float hurt=deep.Battle.Foes[1].Flash/.16f;
        frame.Contact(x,y,22,7,.6f*up*(1-fall));
        if(deep.Shape==Below.Names && deep.Blow is {Kind:Blow.Form.Cross} cross){
            // The blade goes in at one door and comes out of another.
            foreach(var (u,v) in new[]{(cross.At.X,58f),(56f,cross.At.Y),(424f,cross.At.Y),(cross.At.X,244f)}){
                int a=(int)u-cx,b=(int)v-cy;
                frame.Glow(a,b-14,24,28,Canvas.Ink("ffd27a"),.6f);
                Box(a-9,b-32,18,33,"1a1420");Box(a-7,b-30,14,30,"ffca6a");Box(a-5,b-28,10,28,"fff0c0");
            }
        }
        if(deep.Shape==Below.Ice && deep.Blow is {Kind:Blow.Form.Disc} hand){
            // Her hand under the glass strikes first.
            float t=Math.Clamp(hand.Time/.3f,0,1);
            int a=(int)hand.At.X-cx,b=(int)hand.At.Y-cy;
            frame.Glow(a,b,40,28,Canvas.Ink("bfe8ff"),.5f*t);
            for(int f=-2;f<=2;f++)Stroke(a+f*4,b+4,a+(int)(f*9*t),b-(int)((20-Math.Abs(f)*3)*t),3,"d8f4ff");
            Oval(a,b+6,(int)(11*t)+1,(int)(8*t)+1,"d8f4ff");
        }
        if(deep.Shape==Below.Roots){WoodenYou(deep,x,y,up*(1-fall));return;}
        Rising(Figure(deep.Shape,2),x,y,up,1-fall,true,hurt>0?"fff3c8":deep.Blow!=null?"d6a0ff":"7d74b8");
        if(deep.Shape==Below.Lock && deep.Blow!=null){
            // The edge of his sword always shines.
            for(int j=0;j<34;j++)frame.Tint(x+1,y-4-j,Canvas.Ink("ffffff"),.9f);
            frame.Glow(x,y-20,12,26,Canvas.Ink("dfe8ff"),.6f);
        }
        if(deep.Shape==Below.Heat)for(int k=0;k<9;k++)frame.Tint(x-20+Hash(k,3)%40,y-14-Hash(k,4)%60,Canvas.Ink("eef4ff"),(.5f+.5f*MathF.Sin(clock*3+k))*up*(1-fall));
        if(hurt>0)Burst(x,y-34,hurt,false);
    }
    void WoodenYou(Below deep,int x,int y,float up)
    {
        Wardrobe(deep);
        int d=((int)MathF.Round(MathF.Atan2(visit.Feet.Y-deep.ShapeAt.Y,visit.Feet.X-deep.ShapeAt.X)*4/MathF.PI)+8)%8;
        bool strikes=deep.Blow is {Landed:true};
        likeness.Strip(idle[d],worn,d,false);
        var sheet=strikes?likeness.Strike(idle,jog,d,false,0,.55f):likeness.Strip(idle[d],worn,d,false,deep.Blow!=null?3:0);
        int drop=(int)((1-up)*54);
        for(int j=0;j<Outfit.Height && j+drop<=Outfit.Foot+2;j++)for(int i=0;i<Outfit.Width;i++){
            var c=sheet.GetPixel(i,j);
            if(c.A<.35f || Noise(i+70,j*2,8)<.24f)continue;
            float light=c.R*.35f+c.G*.5f+c.B*.15f,grain=.8f+.3f*Noise(i*3,j,5);
            frame.Tint(x-Outfit.Width/2+i,y-Outfit.Foot+j+drop,new Color(.1f+light*.62f*grain,.07f+light*.42f*grain,.05f+light*.24f*grain),1);
        }
    }

    partial void DrawBelow()
    {
        var deep=visit.Deep;
        if(deep==null){frame.Fill(Colors.Black);return;}
        frame.BlitRect(Glass(),new(cx+View.Left,cy+View.Top,View.Width,View.Height),Canvas.Window.Position);
        Windows(deep);
        bool walk=deep.Now==Below.Part.Walk;
        Rim(walk?.4f:1);
        float near=walk?Math.Clamp(1-(visit.Feet.Y-190)/520,0,1):1;
        near*=near;
        if(walk)for(int i=0;i<Below.Count;i++)FarLight(i,near,Math.Clamp(1-(deep.LightsOut*3-i*.55f),0,1));
        else if(deep.Shape==Below.Lock && deep.ShapeFall<=0)for(int i=0;i<Below.Count;i++)
            if(i!=deep.Candle)FarLight(i,1,deep.ShapeUp*(deep.Candle<0?1:.55f));
            else{
                // Smoke leans the way he went.
                var from=Below.Station(i);var lean=Below.Middle-from;
                for(int j=0;j<22;j++)frame.Tint((int)(from.X+lean.X*.003f*j*j/3)-cx+(int)(2*MathF.Sin(j*.5f+clock*4)),(int)from.Y-cy-14-j,Canvas.Ink("cfd3ea"),.5f*(1-j/22f));
            }
        // Motes hang in the air. In a held breath they stop.
        for(int i=0;i<46;i++){
            float t=(underClock*(.05f+i%5*.012f)+i*.173f)%1;
            int x=View.Left+Hash(i,31)%View.Width,y=View.Bottom-(int)(t*View.Height);
            frame.Tint(x+(int)(5*MathF.Sin(underClock+i)),y,Canvas.Ink("9fb0e8"),.38f*MathF.Sin(t*MathF.PI));
        }
        HeldBreath(deep);
        FloorSigns(deep);
        bool give=deep.Now is Below.Part.Give or Below.Part.Asleep;
        if(deep.Now==Below.Part.Give)for(int i=0;i<Below.Count;i++)PlaceMark(deep,i);
        int hx=(int)MathF.Round(visit.Feet.X-visit.Camera.X),hy=(int)MathF.Round(visit.Feet.Y-visit.Camera.Y);
        // Everything stands in the order of its feet.
        var row=new List<(float Y,Action Draw)>{(visit.Feet.Y,()=>{
            frame.Glow(hx,hy-8,58,40,Canvas.Ink("ffc27a"),.24f);
            DrawEquipped(hx,hy);
            if(deep.OwnFace<=0)return;
            // The needle went into the face of the likeness, and nothing came off. The traveller feels for their own.
            int way=visit.Hero.Facing is 3 or 4 or 5?-1:1;
            float up=Math.Clamp(Math.Min(Below.FaceSeconds-deep.OwnFace,deep.OwnFace)*6,0,1);
            int fx=hx+way*(int)(9-5*up),fy=hy-23-(int)(12*up);
            Stroke(hx+way*7,hy-24,fx,fy+2,4,"171320");Stroke(hx+way*7,hy-24,fx,fy+2,2,"8a4a3c");HeldArt.Fist(new(fx,fy),(x,y,hex)=>Box(x,y,1,1,hex));
        })};
        if(give)for(int i=0;i<Below.Count;i++){int k=i;row.Add((Below.Station(k).Y,()=>Statue(deep,k)));}
        if(deep.YouStands || deep.Now==Below.Part.Asleep)row.Add((deep.You.Enemy.Y,()=>Likeness(deep)));
        if(deep.Shape>=0)row.Add((deep.ShapeAt.Y+.1f,()=>HalfMade(deep)));
        row.Sort((a,b)=>a.Y.CompareTo(b.Y));
        foreach(var one in row)one.Draw();
        if(deep.Held>0){
            // The heart comes loose.
            float t=deep.Held/Below.HoldSeconds;
            frame.Glow(hx,hy-48-(int)(t*12),18,16,Canvas.Ink("ff7a5a"),.6f*t);
            Heart(hx-5,hy-54-(int)(t*12)+(int)(MathF.Sin(clock*18)*t),1);
        }
        if(deep.LastGiven>=0 && deep.SinceGiven<.7f){
            var to=Below.Station(deep.LastGiven)-new V(cx,cy);
            float t=deep.SinceGiven/.7f;
            Heart((int)(hx+(to.X-hx)*t)-5,(int)(hy-66+(to.Y-30-hy+66)*t-18*MathF.Sin(t*MathF.PI)),1);
        }
        if(deep.Battle.Impact>0 && deep.Fall<=0)Clash(hx,hy,deep.Battle);
        frame.Vignette(.38f);
        if(deep.VoiceTime>0){
            float t=Math.Min(deep.VoiceTime,2.6f-deep.VoiceTime);
            if(t>.15f)Label(deep.Voice,240-Width(deep.Voice)/2+(int)(2*MathF.Sin(clock*3)),give?Foot(235):Head(62),t>.5f?"type":"faint");
        }
        if(!walk && deep.Now!=Below.Part.Asleep)DrawHealth();
        if(deep.YouStands && deep.Time>.8f)BossBar(deep.You.Life/(give?Below.GiveLife:Below.YouLife),"8f7fe0",deep.You.Flash>0);
        if(deep.Fall>0){
            frame.Wash(Colors.Black,Math.Clamp(deep.Fall/.8f,0,1));
            if(deep.Fall is >1 and <2.3f)Label("Again.",240-Width("Again.")/2,130,"type");
        }
        if(deep.Now==Below.Part.Asleep){
            // The lights below come on, one after the other. Then it is morning.
            float dawn=Math.Clamp((deep.Time-9)/3.2f,0,1);
            frame.Wash(Canvas.Ink("ffe6b8"),dawn*dawn);
            if(deep.Time>12.2f)frame.Wash(Colors.Black,Math.Clamp((deep.Time-12.2f)/.7f,0,1));
        }
    }
}
