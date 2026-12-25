using Godot;
using System;

public partial class Room
{
    // Gold or red light circles the traveller, then a label names the gift.
    // An item or a boon is held overhead with its name and one line on what it does.
    void DrawRewards(int x,int y,bool front)
    {
        int lines=0,row=0;
        foreach(var gift in visit.Rewards){
            float t=gift.Age/gift.Seconds,fade=Math.Clamp((1-t)*4,0,1);
            bool life=gift.Kind.StartsWith("life-");
            string[] ink=life?new[]{"fff6d0","ffb06a","d8485a"}:gift.Kind switch{"coin"=>new[]{"fff3b8","ffd25e","c98a2c"},"heart"=>new[]{"ffd0c8","fd5a55","a52342"},_=>new[]{"f2fbff","9fd6f0","4f86b0"}};
            string edge=gift.Kind=="coin"?"6b3d14":gift.Kind=="heart" || life?"4a1026":"1c3350";
            // Several gifts share the ring of the first one.
            if(row==0)Ribbons(x,y,front,gift.Age,t,fade,ink,edge);
            row++;
            if(!front)continue;
            if(t<.5f)frame.Glow(x,y-20,30,30,Canvas.Ink(ink[1]),.5f*(1-t*2));
            int lift=(int)(9*Math.Min(1,gift.Age*2.4f)),top=y-66-lift-lines;
            if(gift.Small){
                string words="+"+gift.Amount;
                int w=Width(words),left=x-(w+16)/2;
                if(fade>.35f){
                    Plaque(left-4,top-4,w+23,16,ink[2]);
                    if(gift.Kind=="heart"){
                        Box(left,top,4,4,"fd5a55");Box(left+5,top,4,4,"fd5a55");
                        for(int j=0;j<5;j++)Box(left+j,top+3+j,9-j*2,1,"fd5a55");
                        Box(left+1,top+1,2,1,"ffd0c8");
                    }else{Oval(left+4,top+4,4,4,"c98a2c");Oval(left+4,top+4,3,3,"ffd25e");Box(left+3,top+2,1,4,"fff3b8");}
                    Label(words,left+14,top,"gold");
                }
                lines+=17;
            }else{
                string name=gift.Title!=""?gift.Title:Inventory.Name(gift.Kind),effect=gift.Title!=""?gift.Effect:Inventory.Description(gift.Kind);
                int w=Math.Max(Width(name),Width(effect))+40;
                // The words stay inside the window when the find lies near a wall.
                int left=Math.Clamp(x-w/2,View.Left+6,View.Right-6-w),high=Math.Max(View.Top+6,top-19);
                if(fade>.35f){
                    Plaque(left,high,w,30,ink[2]);
                    Box(left+3,high+3,24,24,"171019");
                    ItemIcons.Draw(frame,gift.Kind,left+15,high+15);
                    Label(name,left+32,high+5,"gold");
                    Label(effect,left+32,high+17);
                }
                // The first find is raised in both hands. As the light goes out it gathers under it.
                if(lines==0 && gift.Raised){
                    // It starts between the hands at the chest and swings past the side of the face, so the head always shows.
                    float way=Math.Clamp(gift.Age/.38f,0,1);
                    way=way*way*(3-2*way);
                    int hold=y-(int)MathF.Round(22+31*way),beside=x+(int)MathF.Round(17*MathF.Sin(MathF.PI*way));
                    frame.Glow(beside,hold,24,20,Canvas.Ink("fff0b8"),.4f);
                    float last=Math.Clamp((t-.7f)/.12f,0,1)*Math.Clamp((1-t)/.14f,0,1);
                    int wide=(int)(26*last);
                    for(int u=-wide;u<=wide;u++){
                        float near=1-Math.Abs(u)/(wide+1f);
                        frame.Tint(x+u,hold+13,Canvas.Ink(near>.6f?ink[0]:ink[1]),near*last);
                        if(near>.45f)foreach(int v in new[]{12,14})frame.Tint(x+u,hold+v,Canvas.Ink(ink[1]),near*.7f*last);
                    }
                    ItemIcons.Draw(frame,gift.Kind,beside,hold);
                }
                lines+=33;
            }
        }
    }
    readonly System.Collections.Generic.Dictionary<Vector2I,(string Ink,int Rank)> ribbon=new();
    /// <summary>Three ribbons of light that climb round the traveller. Each has a broad head and a thin tail.</summary>
    void Ribbons(int x,int y,bool front,float age,float t,float fade,string[] ink,string edge)
    {
        ribbon.Clear();
        void Put(int a,int b,string hex,int rank)
        {
            var at=new Vector2I(a,b);
            if(!ribbon.TryGetValue(at,out var old) || old.Rank<rank)ribbon[at]=(hex,rank);
        }
        float radius=24-4*t,rise=3+40*Math.Clamp(t*1.2f,0,1);
        for(int arm=0;arm<3;arm++){
            float head=age*7+arm*MathF.Tau/3;
            const int steps=70;
            for(int k=0;k<=steps*fade;k++){
                float s=k/(float)steps,turn=head-s*1.75f;
                if(MathF.Sin(turn)>0!=front)continue;
                int a=x+(int)MathF.Round(MathF.Cos(turn)*radius),b=y+(int)MathF.Round(MathF.Sin(turn)*8-rise+s*9);
                int thick=s<.05f?2:s<.38f?3:s<.7f?2:1;
                Put(a,b,ink[s<.55f?0:1],3);
                for(int j=1;j<thick;j++)Put(a,b+j,ink[s<.3f?1:2],2);
                Put(a,b+thick,edge,1);
            }
            // Single sparks fall from the head and go out.
            for(int i=0;i<3;i++){
                const float life=.42f;
                float beat=age/life+i/3f+arm*.21f,part=beat%1,born=age-part*life;
                if(born<0)continue;
                float turn=born*7+arm*MathF.Tau/3,then=born*(t/Math.Max(.01f,age));
                if(MathF.Sin(turn)>0!=front || part>fade)continue;
                int a=x+(int)(MathF.Cos(turn)*(radius+3*part)),b=y+(int)(MathF.Sin(turn)*8-3-40*Math.Clamp(then*1.2f,0,1)+16*part*part);
                Put(a,b,ink[part<.35f?0:part<.7f?1:2],4);
            }
        }
        // The face and the chest stay clear when the light passes in front of them.
        foreach(var (at,(hex,rank)) in ribbon){
            bool over=front && Math.Abs(at.X-x)<13 && at.Y<y-14 && at.Y>y-48;
            frame.Tint(at.X,at.Y,Canvas.Ink(hex),over?rank==1?.12f:.4f:rank==1?.6f:1);
        }
    }
    void Plaque(int x,int y,int w,int h,string rim)
    {
        Box(x,y,w,h,"2f1f24");Box(x+1,y+1,w-2,h-2,rim);Box(x+2,y+2,w-4,h-4,"2a1826");
    }
}
