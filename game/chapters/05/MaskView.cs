using System;
using System.Numerics;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void FifthGround(Fiend one,Horde horde)
    {
        if(one is MaskSewer sewer){
            if(sewer.Patient!=null && sewer.Sewn>0){
                var at=sewer.Patient.Body.Enemy-new V(0,30);
                // The thread goes from the needle to the mask, stitch by stitch.
                for(int i=0;i<24*sewer.Sewn;i++){float a=i*.7f;Ink(at+new V(MathF.Cos(a)*10,MathF.Sin(a)*11),Canvas.Ink("e8d088"),1);}
            }
            if(sewer.Striking || sewer.Warning)for(float i=10;i<sewer.Cover.Far*(sewer.Striking?1:sewer.Ready);i++)
                Ink(sewer.Body.Enemy-new V(0,14)+sewer.Aim*i+new V(0,MathF.Sin(i*.12f+clock*9)*2+14*i/sewer.Cover.Far),Canvas.Ink("e8d088"),.9f);
        }
        if(one is BehindPaper wall && (wall.Striking || wall.Open)){
            // One long arm, with more joints than an arm should have.
            var hand=wall.Body.Enemy;
            var side=new V(-wall.Aim.Y,wall.Aim.X);
            Godot.Color edge=Canvas.Ink("3a2a40"),light=Canvas.Ink("ece0f0"),dim=Canvas.Ink("9c88a8"),skin=Canvas.Ink("cbb8d4");
            float far=V.Distance(wall.Home,hand);
            for(float i=0;i<far;i+=.5f){
                var p=wall.Home+wall.Aim*i+side*MathF.Sin(i*.09f)*5;
                bool joint=(int)i%26<4;
                int r=joint?4:3;
                for(int k=-r;k<=r;k++)Ink(p+side*k-new V(0,4),Math.Abs(k)==r?edge:k<0?light:k>1?dim:skin,1);
            }
        }
    }
    partial void FifthBody(Fiend one,Horde horde,ref bool drawn)
    {
        if(one is HalfForgotten && visit.Hero.Shows(one.Body.Enemy)){
            // The light remembers their colors.
            drawn=true;
            frame.Glow((int)one.Body.Enemy.X-cx,(int)one.Body.Enemy.Y-cy-20,34,34,Canvas.Ink("ffe178"),.35f*DawnLeft);
            Beast(one.Art.Replace("Unwritten","Written"),one.Body,HordePose(one),one.Aim.X>=0?1:-1,one.Lift);
            return;
        }
        if(one is not BehindPaper wall)return;
        drawn=true;
        int side=wall.Aim.X>=0?1:-1;
        // The paper stretches where it pushes.
        Pedestal("Horror",HordePose(wall),side,(int)wall.Home.X-cx,(int)wall.Home.Y-cy+6);
        if(!wall.Bare)return;
        int x=(int)wall.Body.Enemy.X-cx,y=(int)wall.Body.Enemy.Y-cy-4;
        string skin=wall.Body.Flash>.09f?"ffffff":"ece0f0";
        frame.Contact(x,y+5,9,3,.5f);
        for(int i=-2;i<=2;i++){
            float a=MathF.Atan2(wall.Aim.Y,wall.Aim.X)+i*.42f;
            int u=x+(int)(13*MathF.Cos(a)),v=y+(int)(13*MathF.Sin(a));
            Stroke(x,y,u,v,4,"3a2a40");Stroke(x,y,u,v,2,skin);
        }
        Oval(x,y,7,6,"3a2a40");Oval(x,y,6,5,skin);Oval(x+1,y+1,3,2,"9c88a8");
        if(wall.Body.Life<wall.MaxLife){Box(x-13,y-20,26,4,"201420");Box(x-12,y-19,(int)(24*wall.Body.Life/wall.MaxLife),2,"d85a5a");}
    }
    /// <summary>A guard without its mask sits down and waits. Nobody is in there.</summary>
    partial void FifthRest(Fiend one)
    {
        if(one is not MaskedGuard guard)return;
        var kind=Bestiary.All["King's Guard"];
        int x=(int)one.Body.Enemy.X-cx,y=(int)one.Body.Enemy.Y-cy,sunk=(int)(15*Math.Clamp((guard.Sits-MaskedGuard.TouchSeconds)*3,0,1));
        if(!one.Body.Sat)sunk=15;
        frame.Contact(x,y,15,5,.5f);
        frame.BlendRect(Model("King's Guard",new(0,1),one.Aim.X>=0?1:-1).Body,new(0,0,kind.Width,kind.Foot-sunk),new(x-kind.Width/2,y-kind.Foot+sunk));
        if(sunk<15){
            // Both hands go up to the place where the mask was.
            float up=Math.Clamp(guard.Sits*3,0,1);
            foreach(int way in new[]{-1,1}){
                int hx=x+way*(int)(11-7*up),hy=y-22-(int)(17*up);
                Stroke(x+way*9,y-26,hx,hy,4,"150e28");Stroke(x+way*9,y-26,hx,hy,2,"533a86");Oval(hx,hy,3,3,"150e28");Oval(hx,hy,2,2,"dcd2c2");
            }
        }
        if(one.Body.Sat && sunk>7){Stroke(x-24,y+7,x-3,y+9,3,"140f1e");Stroke(x-24,y+7,x-3,y+9,1,"d6e6e2");Box(x-8,y+6,2,6,"e0a451");}
        if(guard.Broken){
            foreach(var (a,b,w) in new[]{(8,6,4),(15,3,5),(20,8,3),(13,9,3)}){Box(x+a-1,y+b-1,w+2,4,"5a4a55");Box(x+a,y+b-1,w,2,"f6f0e0");}
            return;
        }
        // The mask lies in front of it.
        Oval(x+14,y+5,5,3,"7a6a70");Oval(x+14,y+4,5,3,"f6f0e0");Box(x+11,y+3,2,1,"120b1c");Box(x+16,y+3,2,1,"120b1c");
    }
    /// <summary>With a mask on, you see through two holes.</summary>
    partial void FifthVeil(Fiend one)
    {
        if(one is not MaskSewer {Mask:>0} sewer)return;
        float strength=.93f*Math.Min(1,Math.Min(sewer.Mask*2,(MaskSewer.Wears-sewer.Mask)*4));
        int x=(int)visit.Feet.X-cx,y=(int)visit.Feet.Y-cy-22;
        uint dark=Canvas.Bits("0b0710");
        // The two holes are the same on every row but for their height.
        Span<float> across=stackalloc float[View.Width];
        Span<uint> weights=stackalloc uint[View.Width];
        for(int i=0;i<View.Width;i++){
            float a=(i+View.Left-x+58)/62f,b=(i+View.Left-x-58)/62f;
            across[i]=Math.Min(a*a,b*b);
        }
        int wide=Vector<float>.Count;
        Vector<float> one1=Vector<float>.One,none=Vector<float>.Zero,power=new(strength);
        for(int j=0;j<View.Height;j++){
            var row=frame.Pixels.AsSpan(j*View.Width,View.Width);
            float v=(j+View.Top-y)/70f;
            var high=new Vector<float>(v*v);
            for(int i=0;i<View.Width;i+=wide){
                var open=new Vector<float>(across[i..])+high;
                var part=Vector.Min(one1,Vector.Max(none,power*Vector.Min(one1,(open-one1)*4f)))*256f;
                Vector.AsVectorUInt32(Vector.ConvertToInt32(part)).CopyTo(weights[i..]);
            }
            Canvas.Mix(row,dark,dark,weights);
        }
    }
}
